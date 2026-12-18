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
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime;
using Avalonia;
using Avalonia.Controls;
using dnSpy.Contracts.ETW;

namespace dnSpy.MainApp {
	public static class StartUpClass {
		[STAThread]
		public static void Main() {
			DnSpyEventSource.Log.StartupStart();
			var sw = Stopwatch.StartNew();

			// Use multicore JIT.
			// Simple test: x86: ~18% faster startup, x64: ~12% faster startup.
			try {
				var profileDir = BGJitUtils.GetFolder();
				Directory.CreateDirectory(profileDir);
				ProfileOptimization.SetProfileRoot(profileDir);
				ProfileOptimization.StartProfile("startup.profile");
			}
			catch {
			}

			BuildAvaloniaApp(sw).StartWithClassicDesktopLifetime(Environment.GetCommandLineArgs().Skip(1).ToArray(), ShutdownMode.OnMainWindowClose);
		}

		static AppBuilder BuildAvaloniaApp(Stopwatch sw) =>
			AppBuilder.Configure(() => new App(sw))
				.UsePlatformDetect()
				.LogToTrace();
	}
}
