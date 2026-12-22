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
using System.IO;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using dnSpy.Debugger.DotNet.Dac.Interop;

namespace dnSpy.Debugger.DotNet.Dac.Impl {
	// Gives the DAC read access to a live Windows process
	[GeneratedComClass]
	sealed unsafe partial class WindowsDataTarget : ICLRDataTarget, IDisposable {
		const int S_OK = 0;
		const int E_NOTIMPL = unchecked((int)0x80004001);
		const int E_FAIL = unchecked((int)0x80004005);

		readonly SafeKernelHandle process;
		readonly Machine machine;
		// The runtime's module comes first so GetImageBase() finds it before a module with the same name
		readonly (string fileName, ulong imageBase)[] modules;
		bool disposed;

		WindowsDataTarget(SafeKernelHandle process, Machine machine, (string fileName, ulong imageBase)[] modules) {
			this.process = process;
			this.machine = machine;
			this.modules = modules;
		}

		// Returns null if the process can't be opened or if runtimePath isn't one of its modules
		public static WindowsDataTarget? TryOpen(int processId, string runtimePath, Machine machine) {
			var process = NativeMethods.OpenProcess(NativeMethods.PROCESS_VM_READ | NativeMethods.PROCESS_QUERY_INFORMATION, false, processId);
			if (process.IsInvalid) {
				process.Dispose();
				return null;
			}
			var modules = TryGetModules(process);
			int runtimeIndex = modules is null ? -1 : Array.FindIndex(modules, a => StringComparer.OrdinalIgnoreCase.Equals(a.fileName, runtimePath));
			if (modules is null || runtimeIndex < 0) {
				process.Dispose();
				return null;
			}
			(modules[0], modules[runtimeIndex]) = (modules[runtimeIndex], modules[0]);
			return new WindowsDataTarget(process, machine, modules);
		}

		static (string fileName, ulong imageBase)[]? TryGetModules(SafeKernelHandle process) {
			var handles = new nint[256];
			uint needed;
			for (;;) {
				fixed (nint* p = handles) {
					if (!NativeMethods.EnumProcessModules(process, p, (uint)(handles.Length * IntPtr.Size), out needed))
						return null;
				}
				if (needed <= (uint)(handles.Length * IntPtr.Size))
					break;
				handles = new nint[needed / (uint)IntPtr.Size];
			}

			int count = (int)(needed / (uint)IntPtr.Size);
			var modules = new (string fileName, ulong imageBase)[count];
			var buffer = new char[32768];
			fixed (char* p = buffer) {
				for (int i = 0; i < count; i++) {
					uint length = NativeMethods.GetModuleFileNameEx(process, handles[i], p, (uint)buffer.Length);
					modules[i] = (new string(p, 0, (int)length), (ulong)(nuint)handles[i]);
				}
			}
			return modules;
		}

		// CLRDATA_ADDRESS values are sign-extended in a 32-bit process; the cast drops the upper half there
		static nint ToPointer(ulong address) => (nint)(nuint)address;

		public bool TryRead(ulong address, void* buffer, int size) {
			if (disposed)
				return false;
			return NativeMethods.ReadProcessMemory(process, ToPointer(address), buffer, size, out nint read) && read == size;
		}

		public void Dispose() {
			disposed = true;
			process.Dispose();
		}

		int ICLRDataTarget.GetMachineType(uint* machineType) {
			*machineType = (uint)machine;
			return S_OK;
		}

		int ICLRDataTarget.GetPointerSize(uint* pointerSize) {
			*pointerSize = (uint)IntPtr.Size;
			return S_OK;
		}

		// A name with a path is compared with the whole path, a name without a path with the file names, without
		// their extensions
		int ICLRDataTarget.GetImageBase(char* imagePath, ulong* baseAddress) {
			var name = new string(imagePath);
			bool hasPath = !string.IsNullOrEmpty(Path.GetDirectoryName(name));
			var nameNoExt = Path.GetFileNameWithoutExtension(name);
			foreach (var module in modules) {
				if (hasPath ? StringComparer.OrdinalIgnoreCase.Equals(module.fileName, name) :
					StringComparer.OrdinalIgnoreCase.Equals(Path.GetFileNameWithoutExtension(module.fileName), nameNoExt)) {
					*baseAddress = module.imageBase;
					return S_OK;
				}
			}
			*baseAddress = 0;
			return E_FAIL;
		}

		int ICLRDataTarget.ReadVirtual(ulong address, byte* buffer, uint bytesRequested, uint* bytesRead) {
			if (disposed || !NativeMethods.ReadProcessMemory(process, ToPointer(address), buffer, (nint)bytesRequested, out nint read)) {
				*bytesRead = 0;
				return E_FAIL;
			}
			*bytesRead = (uint)read;
			return S_OK;
		}

		// Writes are dropped but reported as done, as ClrMD does: none of the DAC calls made here changes the target,
		// but the DAC's memory barriers write to it
		int ICLRDataTarget.WriteVirtual(ulong address, byte* buffer, uint bytesRequested, uint* bytesWritten) {
			*bytesWritten = bytesRequested;
			return S_OK;
		}

		int ICLRDataTarget.GetTLSValue(uint threadID, uint index, ulong* value) {
			*value = 0;
			return E_FAIL;
		}

		int ICLRDataTarget.SetTLSValue(uint threadID, uint index, ulong value) => E_FAIL;

		int ICLRDataTarget.GetCurrentThreadID(uint* threadID) {
			*threadID = 0;
			return E_FAIL;
		}

		int ICLRDataTarget.GetThreadContext(uint threadID, uint contextFlags, uint contextSize, byte* context) {
			// Offset of CONTEXT.ContextFlags, which tells GetThreadContext() which registers to read
			uint flagsOffset = machine == Machine.Amd64 ? 0x30U : 0;
			if (disposed || contextSize < flagsOffset + sizeof(uint))
				return E_FAIL;
			using var thread = NativeMethods.OpenThread(NativeMethods.THREAD_GET_CONTEXT, false, threadID);
			if (thread.IsInvalid)
				return E_FAIL;
			*(uint*)(context + flagsOffset) = contextFlags;
			return NativeMethods.GetThreadContext(thread, context) ? S_OK : E_FAIL;
		}

		int ICLRDataTarget.SetThreadContext(uint threadID, uint contextSize, byte* context) => E_NOTIMPL;

		int ICLRDataTarget.Request(uint reqCode, uint inBufferSize, byte* inBuffer, uint outBufferSize, byte* outBuffer) => E_NOTIMPL;
	}
}
