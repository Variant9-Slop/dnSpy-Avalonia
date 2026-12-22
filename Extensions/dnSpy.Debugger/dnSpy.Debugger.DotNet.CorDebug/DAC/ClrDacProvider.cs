/*
    Copyright (C) 2014-2019 de4dot@gmail.com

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
using System.ComponentModel.Composition;
using System.Diagnostics;
using dnSpy.Debugger.DotNet.Dac;

namespace dnSpy.Debugger.DotNet.CorDebug.DAC {
	abstract class ClrDacProvider {
		public abstract ClrDac Create(int pid, string clrPath, IClrDacDebugger clrDacDebugger);
	}

	[Export(typeof(ClrDacProvider))]
	sealed class ClrDacProviderImpl : ClrDacProvider {
		public override ClrDac Create(int pid, string clrPath, IClrDacDebugger clrDacDebugger) {
			if (clrPath is null)
				throw new ArgumentNullException(nameof(clrPath));
			var clrDac = CreateCore(pid, clrPath, clrDacDebugger);
			Debug2.Assert(clrDac is not null || !OperatingSystem.IsWindows());
			return clrDac ?? NullClrDac.Instance;
		}

		ClrDac? CreateCore(int pid, string clrPath, IClrDacDebugger clrDacDebugger) {
			var dacProcess = DacProcess.TryOpen(pid, clrPath);
			if (dacProcess is null)
				return null;
			return new ClrDacImpl(dacProcess, clrDacDebugger);
		}
	}
}
