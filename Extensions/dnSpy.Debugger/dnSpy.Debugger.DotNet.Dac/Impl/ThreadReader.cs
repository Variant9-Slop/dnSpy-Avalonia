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

namespace dnSpy.Debugger.DotNet.Dac.Impl {
	static class ThreadReader {
		// Thread::ThreadState bits
		const int TS_AbortRequested = 0x00000001;
		const int TS_GCSuspendPending = 0x00000002;
		const int TS_UserSuspendPending = 0x00000004;
		const int TS_DebugSuspendPending = 0x00000008;
		const int TS_Background = 0x00000200;
		const int TS_Unstarted = 0x00000400;
		const int TS_Dead = 0x00000800;
		const int TS_CoInitialized = 0x00002000;
		const int TS_InSTA = 0x00004000;
		const int TS_InMTA = 0x00008000;
		const int TS_Aborted = 0x00800000;
		const int TS_TPWorkerThread = 0x01000000;
		const int TS_CompletionPortThread = 0x08000000;

		// The thread types the runtime stores in its thread-local block
		const int ThreadType_GC = 0x00000001;
		const int ThreadType_Timer = 0x00000002;
		const int ThreadType_Gate = 0x00000004;
		const int ThreadType_DbgHelper = 0x00000008;
		const int ThreadType_DynamicSuspendEE = 0x00000020;
		const int ThreadType_ShutdownHelper = 0x00000400;
		const int ThreadType_Threadpool_IOCompletion = 0x00000800;
		const int ThreadType_Threadpool_Worker = 0x00001000;
		const int ThreadType_Wait = 0x00002000;

		// TEB fields: the first 64 TLS slots, then a pointer to the other slots
		const int TlsMinimumAvailable = 64;
		static readonly uint TebTlsSlotsOffset = PointerSize == 4 ? 0xE10U : 0x1480;
		static readonly uint TebTlsExpansionSlotsOffset = PointerSize == 4 ? 0xF94U : 0x1780;

		static int PointerSize => IntPtr.Size;

		// CLRDATA_ADDRESS values are sign-extended in a 32-bit process
		static ulong ToPointer(ulong address) => PointerSize == 4 ? (uint)address : address;

		// The runtime's thread list, without the threads that have no OS thread. The walk stops at the first thread it
		// can't read and at a thread it has seen.
		public static List<DacThread> GetThreads(DacProcess process, IDacBackend backend) {
			var threads = new List<DacThread>();
			if (!backend.TryGetThreadStoreData(out var threadStore))
				return threads;
			ulong finalizerThread = ToPointer(threadStore.FinalizerThread);
			uint? tlsIndex = backend.TryGetTlsIndex(out uint index) && index != uint.MaxValue ? index : null;
			var seen = new HashSet<ulong>();
			for (ulong thread = ToPointer(threadStore.FirstThread); thread != 0 && seen.Add(thread); ) {
				if (!backend.TryGetThreadData(thread, out var data))
					break;
				if (data.OSThreadId != 0) {
					int threadType = tlsIndex is uint slot ? GetThreadType(process, ToPointer(data.Teb), slot, backend.ThreadTypeIndex) : 0;
					var flags = GetFlags(data, threadType, thread == finalizerThread);
					threads.Add(new DacThread((int)data.OSThreadId, (int)data.ManagedThreadId, flags));
				}
				thread = ToPointer(data.NextThread);
			}
			return threads;
		}

		static DacThreadFlags GetFlags(in DacThreadData data, int threadType, bool isFinalizer) {
			var flags = DacThreadFlags.None;
			if (isFinalizer)
				flags |= DacThreadFlags.IsFinalizer;
			if ((data.State & (TS_Unstarted | TS_Dead)) == 0)
				flags |= DacThreadFlags.IsAlive;
			if ((threadType & ThreadType_GC) != 0)
				flags |= DacThreadFlags.IsGC;
			if ((threadType & ThreadType_DbgHelper) != 0)
				flags |= DacThreadFlags.IsDebuggerHelper;
			if ((threadType & ThreadType_Timer) != 0)
				flags |= DacThreadFlags.IsThreadpoolTimer;
			if ((threadType & ThreadType_Threadpool_IOCompletion) != 0 || (data.State & TS_CompletionPortThread) != 0)
				flags |= DacThreadFlags.IsThreadpoolCompletionPort;
			if ((threadType & ThreadType_Threadpool_Worker) != 0 || (data.State & TS_TPWorkerThread) != 0)
				flags |= DacThreadFlags.IsThreadpoolWorker;
			if ((threadType & ThreadType_Wait) != 0)
				flags |= DacThreadFlags.IsThreadpoolWait;
			if ((threadType & ThreadType_Gate) != 0)
				flags |= DacThreadFlags.IsThreadpoolGate;
			if ((threadType & ThreadType_DynamicSuspendEE) != 0)
				flags |= DacThreadFlags.IsSuspendingEE;
			if ((threadType & ThreadType_ShutdownHelper) != 0)
				flags |= DacThreadFlags.IsShutdownHelper;
			if ((data.State & TS_AbortRequested) != 0)
				flags |= DacThreadFlags.IsAbortRequested;
			if ((data.State & TS_Aborted) != 0)
				flags |= DacThreadFlags.IsAborted;
			if ((data.State & TS_GCSuspendPending) != 0)
				flags |= DacThreadFlags.IsGCSuspendPending;
			if ((data.State & TS_UserSuspendPending) != 0)
				flags |= DacThreadFlags.IsUserSuspended;
			if ((data.State & TS_DebugSuspendPending) != 0)
				flags |= DacThreadFlags.IsDebugSuspended;
			if ((data.State & TS_Background) != 0)
				flags |= DacThreadFlags.IsBackground;
			if ((data.State & TS_Unstarted) != 0)
				flags |= DacThreadFlags.IsUnstarted;
			if ((data.State & TS_CoInitialized) != 0)
				flags |= DacThreadFlags.IsCoInitialized;
			if ((data.State & TS_InSTA) != 0)
				flags |= DacThreadFlags.IsSTA;
			if ((data.State & TS_InMTA) != 0)
				flags |= DacThreadFlags.IsMTA;
			return flags;
		}

		// Reads the thread type from the runtime's thread-local block, which is in TLS slot tlsIndex. 0 if it can't
		// be read.
		static int GetThreadType(DacProcess process, ulong teb, uint tlsIndex, uint threadTypeIndex) {
			uint pointerSize = (uint)PointerSize;
			ulong slotAddress;
			if (tlsIndex < TlsMinimumAvailable)
				slotAddress = teb + TebTlsSlotsOffset + pointerSize * tlsIndex;
			else {
				if (!process.TryReadPointer(teb + TebTlsExpansionSlotsOffset, out ulong expansionSlots) || expansionSlots == 0)
					return 0;
				slotAddress = expansionSlots + pointerSize * (tlsIndex - TlsMinimumAvailable);
			}
			if (!process.TryReadPointer(slotAddress, out ulong threadLocalBlock))
				return 0;
			if (!process.TryReadPointer(threadLocalBlock + pointerSize * threadTypeIndex, out ulong threadType))
				return 0;
			return (int)threadType;
		}
	}
}
