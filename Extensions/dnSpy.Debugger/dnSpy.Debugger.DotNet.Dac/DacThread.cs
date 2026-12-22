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

namespace dnSpy.Debugger.DotNet.Dac {
	/// <summary>
	/// A managed thread
	/// </summary>
	public readonly struct DacThread {
		/// <summary>
		/// The OS thread id
		/// </summary>
		public int OSThreadId { get; }

		/// <summary>
		/// The managed thread id
		/// </summary>
		public int ManagedThreadId { get; }

		/// <summary>
		/// What the thread is and does
		/// </summary>
		public DacThreadFlags Flags { get; }

		internal DacThread(int osThreadId, int managedThreadId, DacThreadFlags flags) {
			OSThreadId = osThreadId;
			ManagedThreadId = managedThreadId;
			Flags = flags;
		}
	}

	/// <summary>
	/// What a thread is and does. <see cref="IsGC"/>, <see cref="IsDebuggerHelper"/>, <see cref="IsThreadpoolTimer"/>,
	/// <see cref="IsThreadpoolWait"/>, <see cref="IsThreadpoolGate"/>, <see cref="IsSuspendingEE"/> and
	/// <see cref="IsShutdownHelper"/> come only from the thread type the runtime keeps in the thread's TLS, so they're
	/// never set with a runtime whose DAC reports no TLS index (newer .NET).
	/// </summary>
	[Flags]
	public enum DacThreadFlags {
		/// <summary>
		/// No flags
		/// </summary>
		None						= 0,

		/// <summary>
		/// The finalizer thread
		/// </summary>
		IsFinalizer					= 0x00000001,

		/// <summary>
		/// The thread has started and hasn't died
		/// </summary>
		IsAlive						= 0x00000002,

		/// <summary>
		/// A GC thread
		/// </summary>
		IsGC						= 0x00000004,

		/// <summary>
		/// The debugger helper thread
		/// </summary>
		IsDebuggerHelper			= 0x00000008,

		/// <summary>
		/// A thread pool timer thread
		/// </summary>
		IsThreadpoolTimer			= 0x00000010,

		/// <summary>
		/// A thread pool I/O completion port thread
		/// </summary>
		IsThreadpoolCompletionPort	= 0x00000020,

		/// <summary>
		/// A thread pool worker thread
		/// </summary>
		IsThreadpoolWorker			= 0x00000040,

		/// <summary>
		/// A thread pool wait thread
		/// </summary>
		IsThreadpoolWait			= 0x00000080,

		/// <summary>
		/// The thread pool gate thread
		/// </summary>
		IsThreadpoolGate			= 0x00000100,

		/// <summary>
		/// The thread is suspending the runtime (execution engine)
		/// </summary>
		IsSuspendingEE				= 0x00000200,

		/// <summary>
		/// The runtime's shutdown helper thread
		/// </summary>
		IsShutdownHelper			= 0x00000400,

		/// <summary>
		/// An abort of the thread has been requested
		/// </summary>
		IsAbortRequested			= 0x00000800,

		/// <summary>
		/// The thread has been aborted
		/// </summary>
		IsAborted					= 0x00001000,

		/// <summary>
		/// The thread is waiting to reach a safe point for a GC
		/// </summary>
		IsGCSuspendPending			= 0x00002000,

		/// <summary>
		/// The thread is to be suspended at the next opportunity
		/// </summary>
		IsUserSuspended				= 0x00004000,

		/// <summary>
		/// The debugger is suspending the thread
		/// </summary>
		IsDebugSuspended			= 0x00008000,

		/// <summary>
		/// A background thread
		/// </summary>
		IsBackground				= 0x00010000,

		/// <summary>
		/// The thread hasn't been started
		/// </summary>
		IsUnstarted					= 0x00020000,

		/// <summary>
		/// CoInitialize has been called on the thread
		/// </summary>
		IsCoInitialized				= 0x00040000,

		/// <summary>
		/// The thread is in a single-threaded apartment
		/// </summary>
		IsSTA						= 0x00080000,

		/// <summary>
		/// The thread is in the multithreaded apartment
		/// </summary>
		IsMTA						= 0x00100000,
	}
}
