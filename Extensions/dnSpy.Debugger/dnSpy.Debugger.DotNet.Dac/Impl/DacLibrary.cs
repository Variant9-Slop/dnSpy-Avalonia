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
using System.Runtime.InteropServices.Marshalling;
using dnSpy.Debugger.DotNet.Dac.Interop;

namespace dnSpy.Debugger.DotNet.Dac.Impl {
	// A loaded DAC (mscordacwks.dll or mscordaccore.dll) and the data access object it created for one process
	sealed unsafe class DacLibrary : IDisposable {
		static readonly StrategyBasedComWrappers comWrappers = new StrategyBasedComWrappers();

		nint library;
		// A unique instance, so Dispose() can release it before the DAC is unloaded
		ComObject? dataAccess;

		// IXCLRDataProcess and ISOSDacInterface are interfaces of the same object
		public object DataAccess => dataAccess ?? throw new ObjectDisposedException(nameof(DacLibrary));
		public IXCLRDataProcess Process { get; }

		DacLibrary(nint library, ComObject dataAccess, IXCLRDataProcess process) {
			this.library = library;
			this.dataAccess = dataAccess;
			Process = process;
		}

		public static DacLibrary? TryLoad(string dacPath, WindowsDataTarget dataTarget) {
			if (!NativeLibrary.TryLoad(dacPath, out var library))
				return null;
			object? dataAccess = null;
			if (NativeLibrary.TryGetExport(library, "CLRDataCreateInstance", out var createInstance))
				dataAccess = TryCreateInstance(createInstance, dataTarget);
			if (dataAccess is ComObject comObject && dataAccess is IXCLRDataProcess process)
				return new DacLibrary(library, comObject, process);
			(dataAccess as ComObject)?.FinalRelease();
			NativeLibrary.Free(library);
			return null;
		}

		static object? TryCreateInstance(nint createInstance, WindowsDataTarget dataTarget) {
			nint unknown = comWrappers.GetOrCreateComInterfaceForObject(dataTarget, CreateComInterfaceFlags.None);
			nint target = 0;
			nint instance = 0;
			try {
				var targetIid = typeof(ICLRDataTarget).GUID;
				if (Marshal.QueryInterface(unknown, in targetIid, out target) < 0)
					return null;
				var processIid = typeof(IXCLRDataProcess).GUID;
				// HRESULT CLRDataCreateInstance(REFIID iid, ICLRDataTarget* target, void** iface)
				var create = (delegate* unmanaged[Stdcall]<Guid*, nint, nint*, int>)createInstance;
				if (create(&processIid, target, &instance) < 0 || instance == 0)
					return null;
				return comWrappers.GetOrCreateObjectForComInstance(instance, CreateObjectFlags.UniqueInstance);
			}
			finally {
				if (instance != 0)
					Marshal.Release(instance);
				if (target != 0)
					Marshal.Release(target);
				Marshal.Release(unknown);
			}
		}

		public void Dispose() {
			if (dataAccess is null)
				return;
			dataAccess.FinalRelease();
			dataAccess = null;
			NativeLibrary.Free(library);
			library = 0;
		}
	}
}
