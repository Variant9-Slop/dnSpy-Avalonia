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
using System.Runtime.InteropServices;
using System.Text;
using dnSpy.Debugger.DotNet.Dac.Interop;

namespace dnSpy.Debugger.DotNet.Dac.Impl {
	// The DAC of CLR 2 (.NET Framework 2.0-3.5) and CLR 4.0, through IXCLRDataProcess.Request()
	sealed unsafe class LegacyDacBackend : IDacBackend {
		// The private DAC API version that CLR 2 and CLR 4.0 report
		const int SupportedDacVersion = 8;

		readonly IXCLRDataProcess process;
		readonly bool isClr2;
		// The last part of the runtime's file version, e.g. 3053 in 2.0.50727.3053
		readonly int build;
		// Names are returned in this buffer. Type names can be several thousand chars long.
		readonly byte[] nameBuffer = new byte[32 * 1024];

		LegacyDacBackend(IXCLRDataProcess process, Version runtimeVersion) {
			this.process = process;
			isClr2 = runtimeVersion.Major == 2;
			build = runtimeVersion.Revision;
		}

		public static LegacyDacBackend? TryCreate(DacLibrary library, Version runtimeVersion) {
			var backend = new LegacyDacBackend(library.Process, runtimeVersion);
			int version;
			if (!backend.Request(DacRequests.VERSION, &version, sizeof(int)) || version != SupportedDacVersion)
				return null;
			return backend;
		}

		bool Request(uint code, void* output, int outputSize) =>
			process.Request(code, 0, null, (uint)outputSize, (byte*)output) >= 0;

		bool Request(uint code, ulong input, void* output, int outputSize) =>
			process.Request(code, sizeof(ulong), (byte*)&input, (uint)outputSize, (byte*)output) >= 0;

		public bool TryGetGCHeapData(out DacpGcHeapData data) {
			DacpGcHeapData result;
			bool ok = Request(DacRequests.GCHEAP_DATA, &result, sizeof(DacpGcHeapData));
			data = ok ? result : default;
			return ok;
		}

		public bool TryGetThreadStoreData(out DacpThreadStoreData data) {
			DacpThreadStoreData result;
			bool ok = Request(DacRequests.THREAD_STORE_DATA, &result, sizeof(DacpThreadStoreData));
			data = ok ? result : default;
			return ok;
		}

		public bool TryGetThreadData(ulong thread, out DacThreadData data) {
			// The thread's address followed by 8 zero bytes
			ulong* input = stackalloc ulong[2] { thread, 0 };
			if (isClr2) {
				V2ThreadData result;
				if (process.Request(DacRequests.THREAD_DATA, 2 * sizeof(ulong), (byte*)input, (uint)sizeof(V2ThreadData), (byte*)&result) >= 0) {
					data = new DacThreadData(result.OSThreadId, result.CorThreadId, result.State, result.Teb, result.NextThread);
					return true;
				}
			}
			else {
				DacpThreadData result;
				if (process.Request(DacRequests.THREAD_DATA, 2 * sizeof(ulong), (byte*)input, (uint)sizeof(DacpThreadData), (byte*)&result) >= 0) {
					data = new DacThreadData(result.OSThreadId, result.CorThreadId, result.State, result.Teb, result.NextThread);
					return true;
				}
			}
			data = default;
			return false;
		}

		public bool TryGetTlsIndex(out uint tlsIndex) {
			uint result;
			bool ok = Request(DacRequests.CLRTLSDATA_INDEX, &result, sizeof(uint));
			tlsIndex = ok ? result : 0;
			return ok;
		}

		public uint ThreadTypeIndex => isClr2 ? (IntPtr.Size == 4 ? 12U : 13U) : 11;

		public string? GetJitHelperFunctionName(ulong ip) {
			if (!RequestName(DacRequests.JIT_HELPER_FUNCTION_NAME, ip))
				return null;
			int length = Array.IndexOf(nameBuffer, (byte)0);
			return length < 0 ? null : Encoding.ASCII.GetString(nameBuffer, 0, length);
		}

		public string? GetMethodTableName(ulong methodTable) => RequestUnicodeName(DacRequests.METHODTABLE_NAME, methodTable);

		public string? GetMethodDescName(ulong methodDesc) => RequestUnicodeName(DacRequests.METHODDESC_NAME, methodDesc);

		bool RequestName(uint code, ulong input) {
			Array.Clear(nameBuffer);
			fixed (byte* p = nameBuffer)
				return Request(code, input, p, nameBuffer.Length);
		}

		string? RequestUnicodeName(uint code, ulong input) {
			if (!RequestName(code, input))
				return null;
			var chars = MemoryMarshal.Cast<byte, char>(nameBuffer);
			int length = chars.IndexOf('\0');
			return new string(length < 0 ? chars : chars.Slice(0, length));
		}

		public bool TryGetMethodDescFromIP(ulong ip, out ulong methodDesc) {
			if (TryGetMethodDescData(DacRequests.METHODDESC_IP_DATA, ip, out methodDesc))
				return true;
			DacpCodeHeaderData codeHeader;
			if (Request(DacRequests.CODEHEADER_DATA, ip, &codeHeader, sizeof(DacpCodeHeaderData)))
				return TryGetMethodDescData(DacRequests.METHODDESC_DATA, codeHeader.MethodDescPtr, out methodDesc);
			methodDesc = 0;
			return false;
		}

		// The layout of the method desc data depends on the CLR 2 build. It isn't known for the builds from 3053 to
		// 4016, so both layouts are tried there.
		bool TryGetMethodDescData(uint code, ulong address, out ulong methodDesc) {
			methodDesc = 0;
			if (address == 0)
				return false;
			bool tryV35 = !isClr2 || build >= 3053;
			bool tryV2 = isClr2 && build <= 4016;
			if (tryV35) {
				V35MethodDescData data;
				if (Request(code, address, &data, sizeof(V35MethodDescData))) {
					methodDesc = data.MethodDescPtr;
					return true;
				}
			}
			if (tryV2) {
				V2MethodDescData data;
				if (Request(code, address, &data, sizeof(V2MethodDescData))) {
					methodDesc = data.MethodDescPtr;
					return true;
				}
			}
			return false;
		}
	}
}
