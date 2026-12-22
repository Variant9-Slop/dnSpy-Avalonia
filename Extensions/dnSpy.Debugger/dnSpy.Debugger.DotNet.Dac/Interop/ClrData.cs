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

namespace dnSpy.Debugger.DotNet.Dac.Interop {
	// clrdata.idl. The DAC reads the target process through this interface.
	[Guid("3E11CCEE-D08B-43E5-AF01-32717A64DA03"), GeneratedComInterface]
	unsafe partial interface ICLRDataTarget {
		[PreserveSig]
		int GetMachineType(uint* machineType);
		[PreserveSig]
		int GetPointerSize(uint* pointerSize);
		[PreserveSig]
		int GetImageBase(char* imagePath, ulong* baseAddress);
		[PreserveSig]
		int ReadVirtual(ulong address, byte* buffer, uint bytesRequested, uint* bytesRead);
		[PreserveSig]
		int WriteVirtual(ulong address, byte* buffer, uint bytesRequested, uint* bytesWritten);
		[PreserveSig]
		int GetTLSValue(uint threadID, uint index, ulong* value);
		[PreserveSig]
		int SetTLSValue(uint threadID, uint index, ulong value);
		[PreserveSig]
		int GetCurrentThreadID(uint* threadID);
		[PreserveSig]
		int GetThreadContext(uint threadID, uint contextFlags, uint contextSize, byte* context);
		[PreserveSig]
		int SetThreadContext(uint threadID, uint contextSize, byte* context);
		[PreserveSig]
		int Request(uint reqCode, uint inBufferSize, byte* inBuffer, uint outBufferSize, byte* outBuffer);
	}

	// xclrdata.idl, up to the last method that's called. Interface pointers and CLRDATA_ENUM handles of the methods
	// that aren't called are declared as raw pointers.
	[Guid("5C552AB6-FC09-4CB3-8E36-22FA03C798B7"), GeneratedComInterface]
	unsafe partial interface IXCLRDataProcess {
		[PreserveSig]
		int Flush();
		[PreserveSig]
		int StartEnumTasks(ulong* handle);
		[PreserveSig]
		int EnumTask(ulong* handle, void** task);
		[PreserveSig]
		int EndEnumTasks(ulong handle);
		[PreserveSig]
		int GetTaskByOSThreadID(uint osThreadID, void** task);
		[PreserveSig]
		int GetTaskByUniqueID(ulong taskID, void** task);
		[PreserveSig]
		int GetFlags(uint* flags);
		[PreserveSig]
		int IsSameObject(void* process);
		[PreserveSig]
		int GetManagedObject(void** value);
		[PreserveSig]
		int GetDesiredExecutionState(uint* state);
		[PreserveSig]
		int SetDesiredExecutionState(uint state);
		[PreserveSig]
		int GetAddressType(ulong address, int* type);
		[PreserveSig]
		int GetRuntimeNameByAddress(ulong address, uint flags, uint bufLen, uint* nameLen, char* nameBuf, ulong* displacement);
		[PreserveSig]
		int StartEnumAppDomains(ulong* handle);
		[PreserveSig]
		int EnumAppDomain(ulong* handle, void** appDomain);
		[PreserveSig]
		int EndEnumAppDomains(ulong handle);
		[PreserveSig]
		int GetAppDomainByUniqueID(ulong id, void** appDomain);
		[PreserveSig]
		int StartEnumAssemblies(ulong* handle);
		[PreserveSig]
		int EnumAssembly(ulong* handle, void** assembly);
		[PreserveSig]
		int EndEnumAssemblies(ulong handle);
		[PreserveSig]
		int StartEnumModules(ulong* handle);
		[PreserveSig]
		int EnumModule(ulong* handle, void** mod);
		[PreserveSig]
		int EndEnumModules(ulong handle);
		[PreserveSig]
		int GetModuleByAddress(ulong address, void** mod);
		[PreserveSig]
		int StartEnumMethodInstancesByAddress(ulong address, void* appDomain, ulong* handle);
		[PreserveSig]
		int EnumMethodInstanceByAddress(ulong* handle, void** method);
		[PreserveSig]
		int EndEnumMethodInstancesByAddress(ulong handle);
		[PreserveSig]
		int GetDataByAddress(ulong address, uint flags, void* appDomain, void* tlsTask, uint bufLen, uint* nameLen, char* nameBuf, void** value, ulong* displacement);
		[PreserveSig]
		int GetExceptionStateByExceptionRecord(void* record, void** exState);
		[PreserveSig]
		int TranslateExceptionRecordToNotification(void* record, void* notify);
		[PreserveSig]
		int Request(uint reqCode, uint inBufferSize, byte* inBuffer, uint outBufferSize, byte* outBuffer);
	}
}
