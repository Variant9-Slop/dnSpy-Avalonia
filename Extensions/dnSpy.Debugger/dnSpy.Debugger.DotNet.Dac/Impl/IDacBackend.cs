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

using dnSpy.Debugger.DotNet.Dac.Interop;

namespace dnSpy.Debugger.DotNet.Dac.Impl {
	// The DAC calls DacProcess makes, on top of IXCLRDataProcess. A member returns false or null if the DAC call fails.
	interface IDacBackend {
		bool TryGetGCHeapData(out DacpGcHeapData data);
		bool TryGetThreadStoreData(out DacpThreadStoreData data);
		bool TryGetThreadData(ulong thread, out DacThreadData data);
		// The TLS slot of the runtime's thread-local block. False if the runtime has none.
		bool TryGetTlsIndex(out uint tlsIndex);
		// The index of the thread type in the runtime's thread-local block
		uint ThreadTypeIndex { get; }
		string? GetJitHelperFunctionName(ulong ip);
		string? GetMethodTableName(ulong methodTable);
		bool TryGetMethodDescFromIP(ulong ip, out ulong methodDesc);
		string? GetMethodDescName(ulong methodDesc);
	}

	// The thread data both backends read
	readonly struct DacThreadData {
		public readonly uint OSThreadId;
		public readonly uint ManagedThreadId;
		public readonly int State;
		public readonly ulong Teb;
		public readonly ulong NextThread;

		public DacThreadData(uint osThreadId, uint managedThreadId, int state, ulong teb, ulong nextThread) {
			OSThreadId = osThreadId;
			ManagedThreadId = managedThreadId;
			State = state;
			Teb = teb;
			NextThread = nextThread;
		}
	}
}
