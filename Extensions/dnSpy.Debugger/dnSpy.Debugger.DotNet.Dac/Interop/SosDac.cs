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

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

#pragma warning disable CS0649 // The DAC writes the struct fields

namespace dnSpy.Debugger.DotNet.Dac.Interop {
	// sospriv.idl. The structs and interfaces of the methods that aren't called are declared as void*. The DAC of
	// .NET Framework 4.5+ and .NET implements it.
	[Guid("436F00F2-B42A-4B9F-870C-E73DB66AE930"), GeneratedComInterface]
	unsafe partial interface ISOSDacInterface {
		// ThreadStore
		[PreserveSig]
		int GetThreadStoreData(out DacpThreadStoreData data);

		// AppDomains
		[PreserveSig]
		int GetAppDomainStoreData(void* data);
		[PreserveSig]
		int GetAppDomainList(uint count, ulong* values, uint* pNeeded);
		[PreserveSig]
		int GetAppDomainData(ulong addr, void* data);
		[PreserveSig]
		int GetAppDomainName(ulong addr, uint count, char* name, uint* pNeeded);
		[PreserveSig]
		int GetDomainFromContext(ulong context, ulong* domain);

		// Assemblies
		[PreserveSig]
		int GetAssemblyList(ulong appDomain, int count, ulong* values, int* pNeeded);
		[PreserveSig]
		int GetAssemblyData(ulong baseDomainPtr, ulong assembly, void* data);
		[PreserveSig]
		int GetAssemblyName(ulong assembly, uint count, char* name, uint* pNeeded);

		// Modules
		[PreserveSig]
		int GetModule(ulong addr, void** mod);
		[PreserveSig]
		int GetModuleData(ulong moduleAddr, void* data);
		[PreserveSig]
		int TraverseModuleMap(int mmt, ulong moduleAddr, void* pCallback, void* token);
		[PreserveSig]
		int GetAssemblyModuleList(ulong assembly, uint count, ulong* modules, uint* pNeeded);
		[PreserveSig]
		int GetILForModule(ulong moduleAddr, uint rva, ulong* il);

		// Threads
		[PreserveSig]
		int GetThreadData(ulong thread, out DacpThreadData data);
		[PreserveSig]
		int GetThreadFromThinlockID(uint thinLockId, ulong* pThread);
		[PreserveSig]
		int GetStackLimits(ulong threadPtr, ulong* lower, ulong* upper, ulong* fp);

		// MethodDescs
		[PreserveSig]
		int GetMethodDescData(ulong methodDesc, ulong ip, out DacpMethodDescData data, uint cRevertedRejitVersions, DacpReJitData* rgRevertedRejitData, uint* pcNeededRevertedRejitData);
		[PreserveSig]
		int GetMethodDescPtrFromIP(ulong ip, out ulong ppMD);
		[PreserveSig]
		int GetMethodDescName(ulong methodDesc, uint count, char* name, out uint pNeeded);
		[PreserveSig]
		int GetMethodDescPtrFromFrame(ulong frameAddr, ulong* ppMD);
		[PreserveSig]
		int GetMethodDescFromToken(ulong moduleAddr, uint token, ulong* methodDesc);
		[PreserveSig]
		int GetMethodDescTransparencyData(ulong methodDesc, void* data);

		// JIT Data
		[PreserveSig]
		int GetCodeHeaderData(ulong ip, out DacpCodeHeaderData data);
		[PreserveSig]
		int GetJitManagerList(uint count, void* managers, uint* pNeeded);
		[PreserveSig]
		int GetJitHelperFunctionName(ulong ip, uint count, byte* name, out uint pNeeded);
		[PreserveSig]
		int GetJumpThunkTarget(void* ctx, ulong* targetIP, ulong* targetMD);

		// ThreadPool
		[PreserveSig]
		int GetThreadpoolData(void* data);
		[PreserveSig]
		int GetWorkRequestData(ulong addrWorkRequest, void* data);
		[PreserveSig]
		int GetHillClimbingLogEntry(ulong addr, void* data);

		// Objects
		[PreserveSig]
		int GetObjectData(ulong objAddr, void* data);
		[PreserveSig]
		int GetObjectStringData(ulong obj, uint count, char* stringData, uint* pNeeded);
		[PreserveSig]
		int GetObjectClassName(ulong obj, uint count, char* className, uint* pNeeded);

		// MethodTable
		[PreserveSig]
		int GetMethodTableName(ulong mt, uint count, char* mtName, out uint pNeeded);
		[PreserveSig]
		int GetMethodTableData(ulong mt, void* data);
		[PreserveSig]
		int GetMethodTableSlot(ulong mt, uint slot, ulong* value);
		[PreserveSig]
		int GetMethodTableFieldData(ulong mt, void* data);
		[PreserveSig]
		int GetMethodTableTransparencyData(ulong mt, void* data);

		// EEClass
		[PreserveSig]
		int GetMethodTableForEEClass(ulong eeClass, ulong* value);

		// FieldDesc
		[PreserveSig]
		int GetFieldDescData(ulong fieldDesc, void* data);

		// Frames
		[PreserveSig]
		int GetFrameName(ulong vtable, uint count, char* frameName, uint* pNeeded);

		// PEFiles
		[PreserveSig]
		int GetPEFileBase(ulong addr, ulong* @base);
		[PreserveSig]
		int GetPEFileName(ulong addr, uint count, char* fileName, uint* pNeeded);

		// GC
		[PreserveSig]
		int GetGCHeapData(out DacpGcHeapData data);
		[PreserveSig]
		int GetGCHeapList(uint count, ulong* heaps, uint* pNeeded);
		[PreserveSig]
		int GetGCHeapDetails(ulong heap, void* details);
		[PreserveSig]
		int GetGCHeapStaticData(void* data);
		[PreserveSig]
		int GetHeapSegmentData(ulong seg, void* data);
		[PreserveSig]
		int GetOOMData(ulong oomAddr, void* data);
		[PreserveSig]
		int GetOOMStaticData(void* data);
		[PreserveSig]
		int GetHeapAnalyzeData(ulong addr, void* data);
		[PreserveSig]
		int GetHeapAnalyzeStaticData(void* data);

		// DomainLocal
		[PreserveSig]
		int GetDomainLocalModuleData(ulong addr, void* data);
		[PreserveSig]
		int GetDomainLocalModuleDataFromAppDomain(ulong appDomainAddr, int moduleID, void* data);
		[PreserveSig]
		int GetDomainLocalModuleDataFromModule(ulong moduleAddr, void* data);

		// ThreadLocal
		[PreserveSig]
		int GetThreadLocalModuleData(ulong thread, uint index, void* data);

		// SyncBlock
		[PreserveSig]
		int GetSyncBlockData(uint number, void* data);
		[PreserveSig]
		int GetSyncBlockCleanupData(ulong addr, void* data);

		// Handles
		[PreserveSig]
		int GetHandleEnum(void** ppHandleEnum);
		[PreserveSig]
		int GetHandleEnumForTypes(uint* types, uint count, void** ppHandleEnum);
		[PreserveSig]
		int GetHandleEnumForGC(uint gen, void** ppHandleEnum);

		// EH
		[PreserveSig]
		int TraverseEHInfo(ulong ip, void* pCallback, void* token);
		[PreserveSig]
		int GetNestedExceptionData(ulong exception, ulong* exceptionObject, ulong* nextNestedException);

		// StressLog
		[PreserveSig]
		int GetStressLogAddress(ulong* stressLog);

		// Heaps
		[PreserveSig]
		int TraverseLoaderHeap(ulong loaderHeapAddr, void* pCallback);
		[PreserveSig]
		int GetCodeHeapList(ulong jitManager, uint count, void* codeHeaps, uint* pNeeded);
		[PreserveSig]
		int TraverseVirtCallStubHeap(ulong pAppDomain, int heaptype, void* pCallback);

		// Other
		[PreserveSig]
		int GetUsefulGlobals(void* data);
		[PreserveSig]
		int GetClrWatsonBuckets(ulong thread, void* pGenericModeBlock);
		[PreserveSig]
		int GetTLSIndex(out uint pIndex);
		[PreserveSig]
		int GetDacModuleHandle(void** phModule);

		// COM
		[PreserveSig]
		int GetRCWData(ulong addr, void* data);
		[PreserveSig]
		int GetRCWInterfaces(ulong rcw, uint count, void* interfaces, uint* pNeeded);
		[PreserveSig]
		int GetCCWData(ulong ccw, void* data);
		[PreserveSig]
		int GetCCWInterfaces(ulong ccw, uint count, void* interfaces, uint* pNeeded);
		[PreserveSig]
		int TraverseRCWCleanupList(ulong cleanupListPtr, void* pCallback, void* token);

		// GC Reference Functions
		[PreserveSig]
		int GetStackReferences(uint osThreadID, void** ppEnum);
		[PreserveSig]
		int GetRegisterName(int regName, uint count, char* buffer, uint* pNeeded);

		[PreserveSig]
		int GetThreadAllocData(ulong thread, void* data);
		[PreserveSig]
		int GetHeapAllocData(uint count, void* data, uint* pNeeded);

		// For BindingDisplay plugin
		[PreserveSig]
		int GetFailedAssemblyList(ulong appDomain, int count, ulong* values, uint* pNeeded);
		[PreserveSig]
		int GetPrivateBinPaths(ulong appDomain, int count, char* paths, uint* pNeeded);
		[PreserveSig]
		int GetAssemblyLocation(ulong assembly, int count, char* location, uint* pNeeded);
		[PreserveSig]
		int GetAppDomainConfigFile(ulong appDomain, int count, char* configFile, uint* pNeeded);
		[PreserveSig]
		int GetApplicationBase(ulong appDomain, int count, char* @base, uint* pNeeded);
		[PreserveSig]
		int GetFailedAssemblyData(ulong assembly, uint* pContext, int* pResult);
		[PreserveSig]
		int GetFailedAssemblyLocation(ulong assembly, uint count, char* location, uint* pNeeded);
		[PreserveSig]
		int GetFailedAssemblyDisplayName(ulong assembly, uint count, char* name, uint* pNeeded);
	}

	// dacprivate.h
	struct DacpThreadStoreData {
		public int ThreadCount;
		public int UnstartedThreadCount;
		public int BackgroundThreadCount;
		public int PendingThreadCount;
		public int DeadThreadCount;
		public ulong FirstThread;
		public ulong FinalizerThread;
		public ulong GCThread;
		public uint HostConfig;
	}

	// dacprivate.h. CLR 4.0's legacy THREAD_DATA request returns the same layout.
	struct DacpThreadData {
		public uint CorThreadId;
		public uint OSThreadId;
		public int State;
		public uint PreemptiveGCDisabled;
		public ulong AllocContextPtr;
		public ulong AllocContextLimit;
		public ulong Context;
		public ulong Domain;
		public ulong Frame;
		public uint LockCount;
		public ulong FirstNestedException;
		public ulong Teb;
		public ulong FiberData;
		public ulong LastThrownObjectHandle;
		public ulong NextThread;
	}

	// dacprivate.h. The legacy GCHEAP_DATA request returns the same layout.
	struct DacpGcHeapData {
		public int ServerMode;
		public int GCStructuresValid;
		public uint HeapCount;
		public uint MaxGeneration;
	}

	// dacprivate.h
	struct DacpReJitData {
		public ulong RejitID;
		public int Flags;
		public ulong NativeCodeAddr;
	}

	// dacprivate.h
	struct DacpMethodDescData {
		public int HasNativeCode;
		public int IsDynamic;
		public ushort SlotNumber;
		public ulong NativeCodeAddr;
		public ulong AddressOfNativeCodeSlot;
		public ulong MethodDescPtr;
		public ulong MethodTablePtr;
		public ulong ModulePtr;
		public uint MDToken;
		public ulong GCInfo;
		public ulong GCStressCodeCopy;
		public ulong ManagedDynamicMethodObject;
		public ulong RequestedIP;
		public DacpReJitData RejitDataCurrent;
		public DacpReJitData RejitDataRequested;
		public uint JittedRejitVersions;
	}

	// dacprivate.h. The legacy CODEHEADER_DATA request returns the same layout.
	struct DacpCodeHeaderData {
		public ulong GCInfo;
		public uint JITType;
		public ulong MethodDescPtr;
		public ulong MethodStart;
		public uint MethodSize;
		public ulong ColdRegionStart;
		public uint ColdRegionSize;
		public uint HotRegionSize;
	}
}
