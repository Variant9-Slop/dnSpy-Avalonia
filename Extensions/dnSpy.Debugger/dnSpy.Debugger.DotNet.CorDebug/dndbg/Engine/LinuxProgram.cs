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
using System.ComponentModel;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace dndbg.Engine {
	/// <summary>
	/// A program started on Linux with dbgshim's CreateProcessForLaunch(). dbgshim can start a program suspended, but it
	/// has no parameters for its output and doesn't return its exit code, so this class gets both.
	/// </summary>
	sealed partial class LinuxProgram {
		// The time to wait for the exit code and the rest of the output after the program has ended. The output stays open
		// if the program has started another program that still runs.
		const int exitTimeoutMilliseconds = 1000;

		static readonly object standardStreamsLock = new object();

		readonly Task<int?> exitCodeTask;
		readonly Task readOutputTask;
		readonly List<RedirectedOutputEventArgs> earlyOutput;
		Action<RedirectedOutputEventArgs>? outputHandler;

		/// <summary>
		/// Completes when the program has ended
		/// </summary>
		public Task Exited => exitCodeTask;

		LinuxProgram(int processId, Stream output, Stream error) {
			earlyOutput = new List<RedirectedOutputEventArgs>();
			// It must be opened before the program can end: only an open descriptor keeps the exit code
			int processDescriptor = (int)Libc.syscall(Libc.SYS_pidfd_open, processId, 0);
			// These block until the program has ended, so each one gets its own thread
			exitCodeTask = Task.Factory.StartNew(() => WaitForExitCode(processId, processDescriptor), TaskCreationOptions.LongRunning);
			readOutputTask = Task.WhenAll(
				Task.Factory.StartNew(() => ReadOutput(output, isStandardOutput: true), TaskCreationOptions.LongRunning),
				Task.Factory.StartNew(() => ReadOutput(error, isStandardOutput: false), TaskCreationOptions.LongRunning));
		}

		/// <summary>
		/// Starts a program with redirected output and an empty standard input
		/// </summary>
		/// <param name="createProcess">Creates the suspended process and returns its process id. The process must inherit
		/// this process' standard streams.</param>
		/// <returns></returns>
		public static LinuxProgram Start(Func<int> createProcess) {
			var output = new AnonymousPipeServerStream(PipeDirection.In);
			var error = new AnonymousPipeServerStream(PipeDirection.In);
			try {
				int processId;
				using (var input = File.OpenHandle("/dev/null"))
					processId = RunWithStandardStreams(new SafeHandle[] { input, output.ClientSafePipeHandle, error.ClientSafePipeHandle }, createProcess);
				return new LinuxProgram(processId, output, error);
			}
			catch {
				output.Dispose();
				error.Dispose();
				throw;
			}
			finally {
				// The output only ends when nobody has these open
				output.DisposeLocalCopyOfClientHandle();
				error.DisposeLocalCopyOfClientHandle();
			}
		}

		// Replaces this process' standard input, output and error (descriptors 0-2) while func runs. A process that is
		// created meanwhile inherits the replacements. The copies are close-on-exec, so it doesn't inherit those.
		static int RunWithStandardStreams(SafeHandle[] streams, Func<int> func) {
			// Console copies descriptors 1 and 2 when it's first used and keeps the copies. That must not happen while they're replaced.
			_ = (Console.Out, Console.Error);
			lock (standardStreamsLock) {
				var newStreams = new int[] { -1, -1, -1 };
				var oldStreams = new int[] { -1, -1, -1 };
				int replaced = 0;
				try {
					// If this process was started without one of its standard streams, a handle in streams can have its number.
					// The copies never do.
					for (int fd = 0; fd < 3; fd++) {
						newStreams[fd] = Libc.fcntl((int)streams[fd].DangerousGetHandle(), Libc.F_DUPFD_CLOEXEC, 3);
						if (newStreams[fd] < 0)
							throw new Win32Exception();
					}
					for (int fd = 0; fd < 3; fd++) {
						oldStreams[fd] = Libc.fcntl(fd, Libc.F_DUPFD_CLOEXEC, 3);
						if (oldStreams[fd] < 0 && Marshal.GetLastPInvokeError() != Libc.EBADF)
							throw new Win32Exception();
						replaced++;
						if (Libc.dup2(newStreams[fd], fd) < 0)
							throw new Win32Exception();
					}
					return func();
				}
				finally {
					for (int fd = 0; fd < replaced; fd++) {
						if (oldStreams[fd] < 0)
							Libc.close(fd);
						else {
							Libc.dup2(oldStreams[fd], fd);
							Libc.close(oldStreams[fd]);
						}
					}
					foreach (int fd in newStreams) {
						if (fd >= 0)
							Libc.close(fd);
					}
				}
			}
		}

		// Returns null if the exit code isn't known
		static int? WaitForExitCode(int processId, int processDescriptor) {
			try {
				int result, status;
				do {
					result = Libc.waitpid(processId, out status, 0);
				} while (result < 0 && Marshal.GetLastPInvokeError() == Libc.EINTR);

				// mscordbi, which is loaded in this process, also calls waitpid(), and only one call gets the exit code.
				// The descriptor has it too, but only since Linux 6.15.
				if (result < 0 && !TryGetExitStatus(processDescriptor, out status))
					return null;

				// The same exit codes as in a shell: 128 + signal number if the program was killed by a signal
				int signal = status & 0x7F;
				return signal == 0 ? (status >> 8) & 0xFF : 128 + signal;
			}
			finally {
				if (processDescriptor >= 0)
					Libc.close(processDescriptor);
			}
		}

		static bool TryGetExitStatus(int processDescriptor, out int status) {
			// waitpid() can fail a moment before the descriptor has the exit code
			for (int i = 0; i < 10; i++) {
				var info = new Libc.pidfd_info { mask = Libc.PIDFD_INFO_EXIT };
				if (Libc.ioctl(processDescriptor, Libc.PIDFD_GET_INFO, ref info) == 0) {
					if ((info.mask & Libc.PIDFD_INFO_EXIT) != 0) {
						status = info.exit_code;
						return true;
					}
				}
				else if (Marshal.GetLastPInvokeError() != Libc.ESRCH)
					break;
				Thread.Sleep(1);
			}
			status = 0;
			return false;
		}

		void ReadOutput(Stream stream, bool isStandardOutput) {
			using (stream) {
				// Not a StreamReader: it can hold back text until the program writes more
				var decoder = Encoding.UTF8.GetDecoder();
				var bytes = new byte[0x1000];
				var chars = new char[Encoding.UTF8.GetMaxCharCount(bytes.Length)];
				int size;
				do {
					size = stream.Read(bytes, 0, bytes.Length);
					int length = decoder.GetChars(bytes, 0, size, chars, 0, flush: size == 0);
					if (length != 0)
						AddOutput(new RedirectedOutputEventArgs(new string(chars, 0, length), isStandardOutput));
				} while (size != 0);
			}
		}

		void AddOutput(RedirectedOutputEventArgs e) {
			lock (earlyOutput) {
				if (outputHandler is null)
					earlyOutput.Add(e);
				else
					outputHandler(e);
			}
		}

		/// <summary>
		/// Sets the handler that gets the program's output, on any thread. It also gets the output that the program has
		/// already written.
		/// </summary>
		public void SetOutputHandler(Action<RedirectedOutputEventArgs> handler) {
			lock (earlyOutput) {
				foreach (var e in earlyOutput)
					handler(e);
				earlyOutput.Clear();
				outputHandler = handler;
			}
		}

		/// <summary>
		/// Call it when the program has ended. Waits until all its output has been read, but not longer than
		/// <see cref="exitTimeoutMilliseconds"/>.
		/// </summary>
		/// <returns>The exit code, or null if it isn't known</returns>
		public int? WaitForExit() {
			if (!exitCodeTask.Wait(exitTimeoutMilliseconds))
				return null;
			// Unlike Wait(), this doesn't throw if the output handler has thrown
			Task.WaitAny(new[] { readOutputTask }, exitTimeoutMilliseconds);
			return exitCodeTask.Result;
		}

		/// <summary>
		/// Describes why the program ended before its runtime started
		/// </summary>
		public string GetStartupError() {
			var withExitCode = WaitForExit() is int exitCode ? $" with exit code {exitCode}" : string.Empty;
			lock (earlyOutput)
				return $"The program ended{withExitCode} before .NET was started. {string.Concat(earlyOutput.Select(a => a.Text))}".TrimEnd();
		}

		// The numbers and the struct are the same on x64 and arm64
		static partial class Libc {
			public const int ESRCH = 3;
			public const int EINTR = 4;
			public const int EBADF = 9;

			// Copies a descriptor to the lowest free number that is at least minimum, and makes the copy close-on-exec
			[LibraryImport("libc", SetLastError = true)]
			public static partial int fcntl(int fd, int command, int minimum);
			public const int F_DUPFD_CLOEXEC = 1030;

			// Makes newFd refer to the same file as oldFd. The new descriptor isn't close-on-exec.
			[LibraryImport("libc", SetLastError = true)]
			public static partial int dup2(int oldFd, int newFd);

			[LibraryImport("libc")]
			public static partial int close(int fd);

			// Waits until a child process has ended, and removes it from the process list
			[LibraryImport("libc", SetLastError = true)]
			public static partial int waitpid(int pid, out int status, int options);

			// pidfd_open(pid, flags): returns a descriptor of a process, close-on-exec. Not all C libraries have a function for it.
			[LibraryImport("libc")]
			public static partial nint syscall(nint number, nint pid, nint flags);
			public const int SYS_pidfd_open = 434;

			[LibraryImport("libc", SetLastError = true)]
			public static partial int ioctl(int fd, nuint request, ref pidfd_info info);
			// _IOWR(0xFF, 11, struct pidfd_info)
			public const uint PIDFD_GET_INFO = 0xC040FF0B;
			public const ulong PIDFD_INFO_EXIT = 8;

			// linux/pidfd.h, the 64 bytes of its first version
			[StructLayout(LayoutKind.Explicit, Size = 64)]
			public struct pidfd_info {
				[FieldOffset(0)] public ulong mask;
				[FieldOffset(60)] public int exit_code;
			}
		}
	}
}
