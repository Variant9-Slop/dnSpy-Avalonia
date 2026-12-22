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
using Microsoft.Win32.SafeHandles;

namespace dnSpy.Debugger.DotNet.Dac.Interop {
	static unsafe partial class NativeMethods {
		public const uint PROCESS_VM_READ = 0x0010;
		public const uint PROCESS_QUERY_INFORMATION = 0x0400;
		public const uint THREAD_GET_CONTEXT = 0x0008;

		[LibraryImport("kernel32", SetLastError = true)]
		public static partial SafeKernelHandle OpenProcess(uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwProcessId);

		[LibraryImport("kernel32", SetLastError = true)]
		public static partial SafeKernelHandle OpenThread(uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, uint dwThreadId);

		[LibraryImport("kernel32", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static partial bool CloseHandle(nint hObject);

		[LibraryImport("kernel32", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static partial bool ReadProcessMemory(SafeKernelHandle hProcess, nint lpBaseAddress, void* lpBuffer, nint nSize, out nint lpNumberOfBytesRead);

		[LibraryImport("kernel32", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static partial bool GetThreadContext(SafeKernelHandle hThread, void* lpContext);

		[LibraryImport("psapi", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static partial bool EnumProcessModules(SafeKernelHandle hProcess, nint* lphModule, uint cb, out uint lpcbNeeded);

		[LibraryImport("psapi", EntryPoint = "GetModuleFileNameExW", SetLastError = true)]
		public static partial uint GetModuleFileNameEx(SafeKernelHandle hProcess, nint hModule, char* lpFilename, uint nSize);
	}

	sealed class SafeKernelHandle : SafeHandleZeroOrMinusOneIsInvalid {
		public SafeKernelHandle() : base(true) { }
		protected override bool ReleaseHandle() => NativeMethods.CloseHandle(handle);
	}
}
