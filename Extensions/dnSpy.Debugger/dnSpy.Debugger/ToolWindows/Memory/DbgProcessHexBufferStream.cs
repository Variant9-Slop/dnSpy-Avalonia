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
using dnSpy.Contracts.Hex;
using dnSpy.Debugger.Impl;

namespace dnSpy.Debugger.ToolWindows.Memory {
	/// <summary>
	/// Reads and writes the memory of a debugged process through its debug engine
	/// </summary>
	sealed unsafe class DbgProcessHexBufferStream : HexSimpleBufferStream {
		public override bool IsVolatile => true;
		public override bool IsReadOnly => false;
		public override HexSpan Span { get; }
		public override string Name { get; }
		public override ulong PageSize => (ulong)Environment.SystemPageSize;

		readonly DbgProcessImpl process;
		readonly LinuxMemoryAreas memoryAreas;

		public DbgProcessHexBufferStream(DbgProcessImpl process) {
			this.process = process ?? throw new ArgumentNullException(nameof(process));
			// User mode addresses are at most 48 bits
			Span = HexSpan.FromBounds(HexPosition.Zero, process.Bitness == 32 ? uint.MaxValue + 1UL : 1UL << 48);
			Name = $"<MEMORY: pid {process.Id}>";
			memoryAreas = new LinuxMemoryAreas(process.Id, Span.End);
		}

		// If the memory areas aren't known, all of the address space is data. Read() returns 0 if a page can't be read.
		public override HexSpanInfo GetSpanInfo(HexPosition position) {
			if (position < Span.End && memoryAreas.TryGetSpanInfo(position) is HexSpanInfo info)
				return info;
			return GetSpanInfo(position, Span);
		}

		public override HexPosition Read(HexPosition position, byte[] destination, long destinationIndex, long length) {
			long total = 0;
			while (total < length && position < Span.End) {
				int size = GetSizeInPage(position, length - total);
				int read;
				fixed (byte* p = &destination[destinationIndex + total])
					read = process.TryReadMemory(position.ToUInt64(), p, size);
				total += read;
				position += (ulong)read;
				if (read != size)
					break;
			}
			return total;
		}

		public override HexPosition Write(HexPosition position, byte[] source, long sourceIndex, long length) {
			long total = 0;
			while (total < length && position < Span.End) {
				int size = GetSizeInPage(position, length - total);
				int written;
				fixed (byte* p = &source[sourceIndex + total])
					written = process.TryWriteMemory(position.ToUInt64(), p, size);
				total += written;
				position += (ulong)written;
				if (written != size)
					break;
			}
			return total;
		}

		int GetSizeInPage(HexPosition position, long length) =>
			(int)Math.Min(length, (long)(PageSize - (position.ToUInt64() & (PageSize - 1))));
	}
}
