/*
    Copyright (C) 2026 Variant9

    This file is part of dnSpy

    dnSpy is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    dnSpy is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with dnSpy.  If not, see <http://www.gnu.org/licenses/>.
*/

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace dndbg.Engine {
	/// <summary>
	/// Loads the debugging libraries of more than one .NET runtime. libmscordbi.so imports functions from
	/// libmscordaccore.so, which has the same name in all runtimes, and the dynamic loader resolves that name to the first
	/// loaded library that has it. So with two runtimes, one's libmscordbi.so would use the other's libmscordaccore.so.
	///
	/// The first runtime's libraries are loaded directly. For every other runtime, this class creates and loads a small library
	/// that has no code and only lists that runtime's libmscordaccore.so and libmscordbi.so, with their full paths. The loader
	/// searches the listed libraries in order, so libmscordbi.so gets its functions from the libmscordaccore.so next to it.
	/// </summary>
	static class LinuxDebuggingLibraries {
		static readonly object lockObj = new object();
		static readonly HashSet<string> loadedDirectories = new HashSet<string>(StringComparer.Ordinal);

		/// <summary>
		/// Loads a runtime's debugging libraries. They're never unloaded: threads that have used them call into them when they end.
		/// </summary>
		/// <param name="runtimeDirectory">Directory of the runtime</param>
		/// <returns></returns>
		public static bool TryLoad(string runtimeDirectory) {
			lock (lockObj) {
				if (loadedDirectories.Contains(runtimeDirectory))
					return true;
				var dbiFilename = Path.Combine(runtimeDirectory, "libmscordbi.so");
				var dacFilename = Path.Combine(runtimeDirectory, "libmscordaccore.so");
				bool loaded = loadedDirectories.Count == 0 ?
					NativeLibrary.TryLoad(dbiFilename, out _) :
					TryLoadInOrder(dacFilename, dbiFilename);
				if (loaded)
					loadedDirectories.Add(runtimeDirectory);
				return loaded;
			}
		}

		// The loader looks for an imported function in the libraries needed by the library it was asked to load, in the
		// order they're listed. It's asked to load an empty library that lists the right libmscordaccore.so first.
		static bool TryLoadInOrder(string dacFilename, string dbiFilename) {
			string? filename = null;
			try {
				var library = CreateLibrary(dacFilename, dbiFilename);
				filename = Path.GetTempFileName();
				File.WriteAllBytes(filename, library);
				return NativeLibrary.TryLoad(filename, out _);
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
				return false;
			}
			finally {
				if (filename is not null)
					File.Delete(filename);
			}
		}

		// Creates a 64-bit ELF file that only has a list of needed libraries
		static byte[] CreateLibrary(string dacFilename, string dbiFilename) {
			const int headerSize = 0x40;
			const int programHeaderSize = 0x38;
			const int programHeaderCount = 3;
			const int symbolSize = 0x18;
			const int dynamicOffset = headerSize + programHeaderCount * programHeaderSize;
			const int dynamicSize = 8 * 0x10;
			const int symbolsOffset = dynamicOffset + dynamicSize;
			const int hashOffset = symbolsOffset + symbolSize;
			const int stringsOffset = hashOffset + 4 * 4;

			var dacName = Encoding.UTF8.GetBytes(dacFilename + "\0");
			var dbiName = Encoding.UTF8.GetBytes(dbiFilename + "\0");
			int stringsSize = 1 + dacName.Length + dbiName.Length;
			var data = new byte[stringsOffset + stringsSize];
			int position = 0;
			void Write32(uint value) {
				BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(position), value);
				position += 4;
			}
			void Write64(long value) {
				BinaryPrimitives.WriteInt64LittleEndian(data.AsSpan(position), value);
				position += 8;
			}
			void WriteProgramHeader(uint type, int offset, int size, int alignment) {
				Write32(type);
				Write32(6);// PF_R | PF_W
				Write64(offset);
				Write64(offset);
				Write64(offset);
				Write64(size);
				Write64(size);
				Write64(alignment);
			}
			void WriteDynamic(int tag, long value) {
				Write64(tag);
				Write64(value);
			}

			// The identification, file type, machine and version are the same as in the runtime's library
			using (var stream = File.OpenRead(dbiFilename))
				stream.ReadExactly(data, 0, 0x18);
			position = 0x20;
			Write64(headerSize);// e_phoff
			position = 0x34;
			Write32(headerSize | programHeaderSize << 16);// e_ehsize, e_phentsize
			Write32(programHeaderCount);// e_phnum, e_shentsize

			position = headerSize;
			WriteProgramHeader(1, 0, data.Length, 0x10000);// PT_LOAD
			WriteProgramHeader(2, dynamicOffset, dynamicSize, 8);// PT_DYNAMIC
			// Without it, the loader makes the stacks of all threads executable
			WriteProgramHeader(0x6474E551, 0, 0, 0x10);// PT_GNU_STACK

			WriteDynamic(1, 1);// DT_NEEDED
			WriteDynamic(1, 1 + dacName.Length);// DT_NEEDED
			WriteDynamic(4, hashOffset);// DT_HASH
			WriteDynamic(5, stringsOffset);// DT_STRTAB
			WriteDynamic(6, symbolsOffset);// DT_SYMTAB
			WriteDynamic(10, stringsSize);// DT_STRSZ
			WriteDynamic(11, symbolSize);// DT_SYMENT
			WriteDynamic(0, 0);// DT_NULL

			// The only symbol is the empty one that every symbol table starts with
			position = hashOffset;
			Write32(1);// nbucket
			Write32(1);// nchain

			dacName.CopyTo(data, stringsOffset + 1);
			dbiName.CopyTo(data, stringsOffset + 1 + dacName.Length);
			return data;
		}
	}
}
