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
using System.Diagnostics;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;

namespace dnSpy.Debugger.DotNet.Dac.Impl {
	enum RuntimeKind {
		// clr.dll (.NET Framework 4.x) or mscorwks.dll (.NET Framework 2.0-3.5)
		DotNetFramework,
		// coreclr.dll
		DotNet,
	}

	// What TryOpen() needs to know about a runtime file and its DAC
	sealed class RuntimeInfo {
		public RuntimeKind Kind { get; }
		// The file version, e.g. 2.0.50727.9151. Its last part (Revision) tells CLR 2 and CLR 4.0 builds apart.
		public Version Version { get; }
		public Machine Machine { get; }
		public string DacPath { get; }

		RuntimeInfo(RuntimeKind kind, Version version, Machine machine, string dacPath) {
			Kind = kind;
			Version = version;
			Machine = machine;
			DacPath = dacPath;
		}

		// Returns null if the file isn't a runtime of this process's architecture or if its folder has no DAC of the
		// same version
		public static RuntimeInfo? TryCreate(string runtimePath) {
			RuntimeKind kind;
			string dacName;
			switch (Path.GetFileNameWithoutExtension(runtimePath).ToLowerInvariant()) {
			case "clr":
			case "mscorwks":
				kind = RuntimeKind.DotNetFramework;
				dacName = "mscordacwks.dll";
				break;
			case "coreclr":
				kind = RuntimeKind.DotNet;
				dacName = "mscordaccore.dll";
				break;
			default:
				return null;
			}

			var directory = Path.GetDirectoryName(runtimePath);
			if (string.IsNullOrEmpty(directory))
				return null;
			var dacPath = Path.Combine(directory, dacName);
			if (!File.Exists(dacPath))
				return null;

			var machine = TryGetMachine(runtimePath);
			if (machine is null || machine != GetProcessMachine())
				return null;

			var version = TryGetFileVersion(runtimePath);
			if (version is null || version != TryGetFileVersion(dacPath))
				return null;

			return new RuntimeInfo(kind, version, machine.Value, dacPath);
		}

		static Machine? GetProcessMachine() =>
			RuntimeInformation.ProcessArchitecture switch {
				Architecture.X86 => Machine.I386,
				Architecture.X64 => Machine.Amd64,
				Architecture.Arm64 => Machine.Arm64,
				_ => null,
			};

		static Machine? TryGetMachine(string filename) {
			try {
				using var reader = new PEReader(File.OpenRead(filename));
				return reader.PEHeaders.CoffHeader.Machine;
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is BadImageFormatException) {
				return null;
			}
		}

		static Version? TryGetFileVersion(string filename) {
			try {
				var info = FileVersionInfo.GetVersionInfo(filename);
				return new Version(info.FileMajorPart, info.FileMinorPart, info.FileBuildPart, info.FilePrivatePart);
			}
			catch (FileNotFoundException) {
				return null;
			}
		}
	}
}
