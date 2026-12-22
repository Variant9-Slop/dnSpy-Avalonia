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

#pragma warning disable CS0649 // The DAC writes the struct fields

namespace dnSpy.Debugger.DotNet.Dac.Interop {
	// Request codes of IXCLRDataProcess.Request, used with the DAC of CLR 2 and CLR 4.0 (before 4.5)
	static class DacRequests {
		public const uint VERSION = 0xE0000000;
		public const uint THREAD_STORE_DATA = 0xF0000000;
		public const uint THREAD_DATA = 0xF0000011;
		public const uint METHODDESC_DATA = 0xF0000014;
		public const uint METHODDESC_IP_DATA = 0xF0000015;
		public const uint METHODDESC_NAME = 0xF0000016;
		public const uint CODEHEADER_DATA = 0xF0000018;
		public const uint METHODTABLE_NAME = 0xF000001F;
		public const uint GCHEAP_DATA = 0xF000002A;
		public const uint JIT_HELPER_FUNCTION_NAME = 0xF000003B;
		public const uint CLRTLSDATA_INDEX = 0xF0000045;
	}

	// CLR 2's THREAD_DATA
	struct V2ThreadData {
		public uint CorThreadId;
		public uint OSThreadId;
		public int State;
		public uint PreemptiveGCDisabled;
		public ulong AllocContextPtr;
		public ulong AllocContextLimit;
		public ulong Context;
		public ulong Domain;
		public ulong SharedStaticData;
		public ulong UnsharedStaticData;
		public ulong Frame;
		public uint LockCount;
		public ulong FirstNestedException;
		public ulong Teb;
		public ulong FiberData;
		public ulong LastThrownObjectHandle;
		public ulong NextThread;
	}

	// METHODDESC_DATA and METHODDESC_IP_DATA of CLR 2 builds before 2.0.50727.3053
	struct V2MethodDescData {
		public int HasNativeCode;
		public int IsDynamic;
		public short SlotNumber;
		public ulong NativeCodeAddr;
		public ulong AddressOfNativeCodeSlot;
		public ulong MethodDescPtr;
		public ulong MethodTablePtr;
		public ulong EEClassPtr;
		public ulong ModulePtr;
		public ulong PreStubAddr;
		public uint MDToken;
		public ulong GCInfo;
		public short JITType;
		public ulong GCStressCodeCopy;
		public ulong ManagedDynamicMethodObject;
	}

	// METHODDESC_DATA and METHODDESC_IP_DATA of CLR 4.0 and of CLR 2 builds after 2.0.50727.4016
	struct V35MethodDescData {
		public int HasNativeCode;
		public int IsDynamic;
		public short SlotNumber;
		public ulong NativeCodeAddr;
		public ulong AddressOfNativeCodeSlot;
		public ulong MethodDescPtr;
		public ulong MethodTablePtr;
		public ulong EEClassPtr;
		public ulong ModulePtr;
		public uint MDToken;
		public ulong GCInfo;
		public short JITType;
		public ulong GCStressCodeCopy;
		public ulong ManagedDynamicMethodObject;
	}
}
