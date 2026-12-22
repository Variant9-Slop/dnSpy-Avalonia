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
using System.Collections.Generic;
using System.Diagnostics;
using dnSpy.Contracts.Disassembly;
using dnSpy.Debugger.DotNet.Dac;

namespace dnSpy.Debugger.DotNet.CorDebug.DAC {
	sealed class ClrDacImpl : ClrDac {
		DacProcess dacProcess;
		IClrDacDebugger clrDacDebugger;
		readonly Dictionary<int, DacThread> toClrThread;
		bool toClrThreadInitd;

		public ClrDacImpl(DacProcess dacProcess, IClrDacDebugger clrDacDebugger) {
			this.dacProcess = dacProcess ?? throw new ArgumentNullException(nameof(dacProcess));
			this.clrDacDebugger = clrDacDebugger ?? throw new ArgumentNullException(nameof(clrDacDebugger));
			toClrThread = new Dictionary<int, DacThread>();
			clrDacDebugger.ClrDacPaused += ClrDacDebugger_ClrDacPaused;
			clrDacDebugger.ClrDacRunning += ClrDacDebugger_ClrDacRunning;
			clrDacDebugger.ClrDacTerminated += ClrDacDebugger_ClrDacTerminated;
		}

		void Flush() {
			dacProcess.Flush();
			toClrThread.Clear();
			toClrThreadInitd = false;
		}

		void ClrDacDebugger_ClrDacPaused(object? sender, EventArgs e) => Flush();
		void ClrDacDebugger_ClrDacRunning(object? sender, EventArgs e) => Flush();

		void ClrDacDebugger_ClrDacTerminated(object? sender, EventArgs e) {
			clrDacDebugger.ClrDacPaused -= ClrDacDebugger_ClrDacPaused;
			clrDacDebugger.ClrDacRunning -= ClrDacDebugger_ClrDacRunning;
			clrDacDebugger.ClrDacTerminated -= ClrDacDebugger_ClrDacTerminated;
			Flush();
			dacProcess.Dispose();
			dacProcess = null!;
			clrDacDebugger = null!;
		}

		public override ClrDacThreadInfo? GetThreadInfo(int tid) {
			if (!toClrThreadInitd) {
				toClrThreadInitd = true;
				Debug.Assert(toClrThread.Count == 0);
				foreach (var thread in dacProcess.GetThreads()) {
					Debug.Assert(!toClrThread.ContainsKey(thread.OSThreadId));
					toClrThread[thread.OSThreadId] = thread;
				}
			}
			if (toClrThread.TryGetValue(tid, out var thread2))
				return CreateClrDacThreadInfo(thread2);
			return null;
		}

		ClrDacThreadInfo CreateClrDacThreadInfo(DacThread thread) {
			var flags = ClrDacThreadFlags.None;
			var dacFlags = thread.Flags;
			if ((dacFlags & DacThreadFlags.IsFinalizer) != 0) flags |= ClrDacThreadFlags.IsFinalizer;
			if ((dacFlags & DacThreadFlags.IsAlive) != 0) flags |= ClrDacThreadFlags.IsAlive;
			if (dacProcess.IsServerGC && (dacFlags & DacThreadFlags.IsGC) != 0) flags |= ClrDacThreadFlags.IsGC;
			if ((dacFlags & DacThreadFlags.IsDebuggerHelper) != 0) flags |= ClrDacThreadFlags.IsDebuggerHelper;
			if ((dacFlags & DacThreadFlags.IsThreadpoolTimer) != 0) flags |= ClrDacThreadFlags.IsThreadpoolTimer;
			if ((dacFlags & DacThreadFlags.IsThreadpoolCompletionPort) != 0) flags |= ClrDacThreadFlags.IsThreadpoolCompletionPort;
			if ((dacFlags & DacThreadFlags.IsThreadpoolWorker) != 0) flags |= ClrDacThreadFlags.IsThreadpoolWorker;
			if ((dacFlags & DacThreadFlags.IsThreadpoolWait) != 0) flags |= ClrDacThreadFlags.IsThreadpoolWait;
			if ((dacFlags & DacThreadFlags.IsThreadpoolGate) != 0) flags |= ClrDacThreadFlags.IsThreadpoolGate;
			if ((dacFlags & DacThreadFlags.IsSuspendingEE) != 0) flags |= ClrDacThreadFlags.IsSuspendingEE;
			if ((dacFlags & DacThreadFlags.IsShutdownHelper) != 0) flags |= ClrDacThreadFlags.IsShutdownHelper;
			if ((dacFlags & DacThreadFlags.IsAbortRequested) != 0) flags |= ClrDacThreadFlags.IsAbortRequested;
			if ((dacFlags & DacThreadFlags.IsAborted) != 0) flags |= ClrDacThreadFlags.IsAborted;
			if ((dacFlags & DacThreadFlags.IsGCSuspendPending) != 0) flags |= ClrDacThreadFlags.IsGCSuspendPending;
			if ((dacFlags & DacThreadFlags.IsUserSuspended) != 0) flags |= ClrDacThreadFlags.IsUserSuspended;
			if ((dacFlags & DacThreadFlags.IsDebugSuspended) != 0) flags |= ClrDacThreadFlags.IsDebugSuspended;
			if ((dacFlags & DacThreadFlags.IsBackground) != 0) flags |= ClrDacThreadFlags.IsBackground;
			if ((dacFlags & DacThreadFlags.IsUnstarted) != 0) flags |= ClrDacThreadFlags.IsUnstarted;
			if ((dacFlags & DacThreadFlags.IsCoInitialized) != 0) flags |= ClrDacThreadFlags.IsCoInitialized;
			if ((dacFlags & DacThreadFlags.IsSTA) != 0) flags |= ClrDacThreadFlags.IsSTA;
			if ((dacFlags & DacThreadFlags.IsMTA) != 0) flags |= ClrDacThreadFlags.IsMTA;
			return new ClrDacThreadInfo(thread.ManagedThreadId, flags);
		}

		public override bool TryGetSymbolCore(ulong address, out SymbolResolverResult result) {
			const ulong MIN_ADDR = 0x10000;
			if (address < MIN_ADDR) {
				result = default;
				return false;
			}

			string? name;

			name = dacProcess.GetJitHelperName(address);
			if (name is not null) {
				result = new SymbolResolverResult(SymbolKind.Function, name, address);
				return true;
			}

			name = dacProcess.GetMethodTableName(address);
			if (name is not null) {
				result = new SymbolResolverResult(SymbolKind.Data, "methodtable(" + name + ")", address);
				return true;
			}

			var method = dacProcess.GetMethodByAddress(address);
			if (method is null && (address & ((uint)dacProcess.PointerSize - 1)) == 0) {
				if (dacProcess.TryReadPointer(address, out ulong newAddress) && newAddress >= MIN_ADDR)
					method = dacProcess.GetMethodByAddress(newAddress);
			}
			if (method is not null) {
				result = new SymbolResolverResult(SymbolKind.Function, method.Signature, address);
				return true;
			}

			result = default;
			return false;
		}
	}
}
