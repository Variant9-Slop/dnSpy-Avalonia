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
using System.Text;
using dnSpy.Debugger.DotNet.Dac.Interop;

namespace dnSpy.Debugger.DotNet.Dac.Impl {
	// The DAC of .NET Framework 4.5+ and .NET, through ISOSDacInterface
	sealed class SosDacBackend : IDacBackend {
		const int S_OK = 0;

		readonly ISOSDacInterface sos;

		SosDacBackend(ISOSDacInterface sos) => this.sos = sos;

		public static SosDacBackend? TryCreate(DacLibrary library) =>
			library.DataAccess is ISOSDacInterface sos ? new SosDacBackend(sos) : null;

		public bool TryGetGCHeapData(out DacpGcHeapData data) => sos.GetGCHeapData(out data) >= 0;

		public bool TryGetThreadStoreData(out DacpThreadStoreData data) => sos.GetThreadStoreData(out data) == S_OK;

		public bool TryGetThreadData(ulong thread, out DacThreadData data) {
			if (sos.GetThreadData(thread, out var result) < 0) {
				data = default;
				return false;
			}
			data = new DacThreadData(result.OSThreadId, result.CorThreadId, result.State, result.Teb, result.NextThread);
			return true;
		}

		// S_FALSE if the runtime has no TLS index
		public bool TryGetTlsIndex(out uint tlsIndex) => sos.GetTLSIndex(out tlsIndex) == S_OK;

		public uint ThreadTypeIndex => 11;

		public unsafe string? GetJitHelperFunctionName(ulong ip) {
			if (sos.GetJitHelperFunctionName(ip, 0, null, out uint needed) != S_OK)
				return null;
			if (needed == 0)
				return string.Empty;
			var buffer = new byte[needed];
			fixed (byte* p = buffer) {
				if (sos.GetJitHelperFunctionName(ip, (uint)buffer.Length, p, out needed) != S_OK)
					return null;
			}
			int length = Array.IndexOf(buffer, (byte)0);
			return Encoding.ASCII.GetString(buffer, 0, length >= 0 ? length : buffer.Length);
		}

		public unsafe string? GetMethodTableName(ulong methodTable) {
			if (sos.GetMethodTableName(methodTable, 0, null, out uint needed) != S_OK)
				return null;
			if (needed == 0)
				return string.Empty;
			var buffer = new char[needed];
			fixed (char* p = buffer) {
				if (sos.GetMethodTableName(methodTable, (uint)buffer.Length, p, out needed) != S_OK)
					return null;
				return new string(p, 0, GetStringLength(needed, buffer.Length));
			}
		}

		public unsafe bool TryGetMethodDescFromIP(ulong ip, out ulong methodDesc) {
			if (sos.GetMethodDescPtrFromIP(ip, out methodDesc) != S_OK)
				methodDesc = 0;
			if (methodDesc == 0) {
				if (ip == 0 || sos.GetCodeHeaderData(ip, out var codeHeader) != S_OK || codeHeader.MethodDescPtr == 0)
					return false;
				methodDesc = codeHeader.MethodDescPtr;
			}
			uint neededRejitData;
			if (sos.GetMethodDescData(methodDesc, 0, out var data, 0, null, &neededRejitData) < 0) {
				methodDesc = 0;
				return false;
			}
			methodDesc = data.MethodDescPtr;
			return true;
		}

		public unsafe string? GetMethodDescName(ulong methodDesc) {
			if (methodDesc == 0)
				return null;
			if (sos.GetMethodDescName(methodDesc, 0, null, out uint needed) < 0)
				return null;
			var name = GetMethodDescName(methodDesc, needed, out uint actuallyNeeded);
			// The first call can return a wrong size for methods with generic parameter types. The size the second
			// call returns is right.
			if (name is not null && actuallyNeeded != needed)
				name = GetMethodDescName(methodDesc, actuallyNeeded, out _);
			return name;
		}

		unsafe string? GetMethodDescName(ulong methodDesc, uint count, out uint needed) {
			var buffer = new char[Math.Max(count, 1)];
			fixed (char* p = buffer) {
				if (sos.GetMethodDescName(methodDesc, (uint)buffer.Length, p, out needed) < 0)
					return null;
				return new string(p, 0, GetStringLength(needed, buffer.Length));
			}
		}

		// needed counts the terminating null char
		static int GetStringLength(uint needed, int bufferLength) => (int)Math.Min(Math.Max(needed, 1) - 1, (uint)bufferLength);
	}
}
