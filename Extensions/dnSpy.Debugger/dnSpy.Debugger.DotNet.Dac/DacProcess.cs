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
using System.Collections.Generic;
using dnSpy.Debugger.DotNet.Dac.Impl;

namespace dnSpy.Debugger.DotNet.Dac {
	/// <summary>
	/// The data access component (DAC) of one .NET runtime in a live process. It reads the process while it runs;
	/// call <see cref="Flush"/> whenever the process pauses or resumes. Not thread-safe.
	/// When a DAC call fails, and after <see cref="Dispose"/>, members return null, false or an empty list.
	/// </summary>
	public sealed class DacProcess : IDisposable {
		WindowsDataTarget? dataTarget;
		DacLibrary? library;
		IDacBackend? backend;

		/// <summary>
		/// Size of a pointer in the process, in bytes
		/// </summary>
		public int PointerSize => IntPtr.Size;

		/// <summary>
		/// true if the runtime uses the server GC. It's read when the DAC is opened.
		/// </summary>
		public bool IsServerGC { get; }

		DacProcess(WindowsDataTarget dataTarget, DacLibrary library, IDacBackend backend) {
			this.dataTarget = dataTarget;
			this.library = library;
			this.backend = backend;
			IsServerGC = backend.TryGetGCHeapData(out var gcHeapData) && gcHeapData.ServerMode != 0;
		}

		/// <summary>
		/// Opens the DAC of a runtime in a process. Works on Windows, with a process of the same architecture as the
		/// current process.
		/// </summary>
		/// <param name="processId">Id of the process</param>
		/// <param name="runtimePath">Full path of the runtime the process has loaded: clr.dll, mscorwks.dll or
		/// coreclr.dll. The DAC is loaded from the same folder.</param>
		/// <returns>null if the process can't be read, if the runtime isn't loaded in it, or if the runtime's folder
		/// has no DAC of the same version that can be loaded</returns>
		public static DacProcess? TryOpen(int processId, string runtimePath) {
			if (runtimePath is null)
				throw new ArgumentNullException(nameof(runtimePath));
			if (!OperatingSystem.IsWindows())
				return null;
			var runtime = RuntimeInfo.TryCreate(runtimePath);
			if (runtime is null)
				return null;
			var dataTarget = WindowsDataTarget.TryOpen(processId, runtimePath, runtime.Machine);
			if (dataTarget is null)
				return null;
			var library = DacLibrary.TryLoad(runtime.DacPath, dataTarget);
			var backend = library is null ? null : CreateBackend(library, runtime);
			if (library is null || backend is null) {
				library?.Dispose();
				dataTarget.Dispose();
				return null;
			}
			return new DacProcess(dataTarget, library, backend);
		}

		// CLR 2 and CLR 4.0 have no ISOSDacInterface. .NET Framework 4.5+ updates clr.dll to 4.0.30319 builds from
		// 17000 up; ClrMD 1.1 draws the line at 10000 too.
		static IDacBackend? CreateBackend(DacLibrary library, RuntimeInfo runtime) {
			var version = runtime.Version;
			bool isLegacy = runtime.Kind == RuntimeKind.DotNetFramework &&
				(version.Major == 2 || (version.Major == 4 && version.Minor == 0 && version.Revision < 10000));
			return isLegacy ? LegacyDacBackend.TryCreate(library, version) : SosDacBackend.TryCreate(library);
		}

		/// <summary>
		/// Drops the data the DAC has cached. Call it whenever the process pauses or resumes.
		/// </summary>
		public void Flush() => library?.Process.Flush();

		/// <summary>
		/// Gets the runtime's threads that have an OS thread. If a thread in the runtime's thread list can't be read,
		/// the list ends before it.
		/// </summary>
		/// <returns>The threads</returns>
		public IReadOnlyList<DacThread> GetThreads() => backend is null ? Array.Empty<DacThread>() : ThreadReader.GetThreads(this, backend);

		/// <summary>
		/// Gets the name of the JIT helper function at an address
		/// </summary>
		/// <param name="address">Address of the function</param>
		/// <returns>The name, or null if there's no JIT helper function at the address</returns>
		public string? GetJitHelperName(ulong address) => backend?.GetJitHelperFunctionName(address);

		/// <summary>
		/// Gets the name of the type whose method table is at an address
		/// </summary>
		/// <param name="address">Address of the method table</param>
		/// <returns>The type name, or null if there's no method table at the address</returns>
		public string? GetMethodTableName(ulong address) => backend?.GetMethodTableName(address);

		/// <summary>
		/// Gets the managed method whose native code contains an address
		/// </summary>
		/// <param name="address">An address in the method's native code</param>
		/// <returns>The method, or null if there's no managed code at the address or its name can't be read</returns>
		public DacMethod? GetMethodByAddress(ulong address) {
			if (backend is null || !backend.TryGetMethodDescFromIP(address, out ulong methodDesc))
				return null;
			var signature = backend.GetMethodDescName(methodDesc);
			return signature is null ? null : new DacMethod(signature);
		}

		/// <summary>
		/// Reads a pointer (<see cref="PointerSize"/> bytes) from the process
		/// </summary>
		/// <param name="address">Address</param>
		/// <param name="value">The pointer, or 0 if it can't be read</param>
		/// <returns>true if the pointer was read</returns>
		public unsafe bool TryReadPointer(ulong address, out ulong value) {
			ulong result = 0;
			// Little-endian: a 4-byte pointer fills the low half
			if (dataTarget is null || !dataTarget.TryRead(address, &result, PointerSize)) {
				value = 0;
				return false;
			}
			value = result;
			return true;
		}

		/// <summary>
		/// Releases the DAC and unloads it, and closes the process handle
		/// </summary>
		public void Dispose() {
			backend = null;
			library?.Dispose();
			library = null;
			dataTarget?.Dispose();
			dataTarget = null;
		}
	}
}
