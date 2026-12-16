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
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// Waits synchronously for asynchronous UI operations (modal dialogs, file pickers, the clipboard) by running a
	/// nested dispatcher frame until they complete. Input, rendering and posted work keep being processed while it
	/// waits, as during WPF's <c>ShowDialog()</c>, so a caller can be re-entered before the wait returns.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is the only place that runs a nested <see cref="DispatcherFrame"/>.
	/// </para>
	/// <para>
	/// Don't wait from a layout or render pass. A nested frame started during layout re-enters the dispatcher inside
	/// the layout pass (input, posted work and rendering run before the pass has finished), and while the compositor
	/// commits, the dispatcher has suspended processing and <see cref="Dispatcher.PushFrame(DispatcherFrame)"/> throws
	/// <see cref="InvalidOperationException"/>. Code that shows a dialog from those passes (only exception reporting
	/// does) posts it instead of showing it, eg. <c>Dispatcher.UIThread.Post(() => MsgBox.Instance.Show(ex))</c>, and
	/// doesn't use its result.
	/// </para>
	/// <para>
	/// Called from another thread, the operation is started and waited for on the UI thread
	/// (<see cref="Dispatcher.Invoke{TResult}(Func{TResult}, DispatcherPriority)"/>), and the calling thread is blocked
	/// until it completes. Windows only exist on the UI thread, so a service that creates a window on behalf of
	/// another thread (eg. a message box) marshals its whole body with <see cref="Dispatcher.Invoke(Action, DispatcherPriority)"/>.
	/// </para>
	/// </remarks>
	public static class ModalLoop {
		/// <summary>
		/// Starts <paramref name="operation"/> on the UI thread and waits until the task it returns completes. Exceptions
		/// thrown by the task are rethrown.
		/// </summary>
		/// <param name="operation">Starts the asynchronous operation</param>
		/// <exception cref="OperationCanceledException">The dispatcher asked all frames to exit (eg. it's shutting down)
		/// before the operation completed</exception>
		public static void Wait(Func<Task> operation) {
			if (operation is null)
				throw new ArgumentNullException(nameof(operation));
			var dispatcher = Dispatcher.UIThread;
			if (!dispatcher.CheckAccess()) {
				dispatcher.Invoke(() => Wait(operation));
				return;
			}

			Task task;
			// Awaits in the operation continue on the UI thread, also when it's called from outside the dispatcher's loop
			using (AvaloniaSynchronizationContext.Ensure(dispatcher, DispatcherPriority.Normal))
				task = operation();
			WaitForCompletion(task);
			task.GetAwaiter().GetResult();
		}

		/// <summary>
		/// Starts <paramref name="operation"/> on the UI thread, waits until the task it returns completes and returns
		/// its result. Exceptions thrown by the task are rethrown.
		/// </summary>
		/// <typeparam name="T">Type of the result</typeparam>
		/// <param name="operation">Starts the asynchronous operation</param>
		/// <returns></returns>
		/// <exception cref="OperationCanceledException">The dispatcher asked all frames to exit (eg. it's shutting down)
		/// before the operation completed</exception>
		public static T Wait<T>(Func<Task<T>> operation) {
			if (operation is null)
				throw new ArgumentNullException(nameof(operation));
			var dispatcher = Dispatcher.UIThread;
			if (!dispatcher.CheckAccess())
				return dispatcher.Invoke(() => Wait(operation));

			Task<T> task;
			// Awaits in the operation continue on the UI thread, also when it's called from outside the dispatcher's loop
			using (AvaloniaSynchronizationContext.Ensure(dispatcher, DispatcherPriority.Normal))
				task = operation();
			WaitForCompletion(task);
			return task.GetAwaiter().GetResult();
		}

		static void WaitForCompletion(Task task) {
			if (task.IsCompleted)
				return;
			var frame = new DispatcherFrame();
			task.ContinueWith((_, state) => ((DispatcherFrame)state!).Continue = false, frame, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
			Dispatcher.UIThread.PushFrame(frame);
			// The frame also exits when the dispatcher asks all frames to exit (Dispatcher.ExitAllFrames(), shutdown)
			if (!task.IsCompleted)
				throw new OperationCanceledException("The dispatcher exited all frames before the operation completed");
		}

		/// <summary>
		/// Shows a modal dialog box and returns when it has been closed.
		/// </summary>
		/// <remarks>
		/// The dialog is owned by <paramref name="owner"/> if it's visible, unless the active window is a dialog that
		/// <paramref name="owner"/> owns (directly or through other dialogs): then the active window owns it, so a dialog
		/// opened from inside a dialog keeps that dialog disabled. Without a visible <paramref name="owner"/>, the active
		/// window owns it, else the visible main window, else the last visible window. Without any visible window
		/// (startup), the dialog is shown as a normal window, which is modal too since there's no other window.
		/// </remarks>
		/// <param name="window">Dialog box, created on the UI thread</param>
		/// <param name="owner">Owner window or null</param>
		public static void ShowDialog(Window window, Window? owner) {
			if (window is null)
				throw new ArgumentNullException(nameof(window));
			window.VerifyAccess();
			Wait(() => {
				var dialogOwner = GetOwner(owner);
				if (dialogOwner is not null)
					return window.ShowDialog(dialogOwner);

				var tcs = new TaskCompletionSource();
				EventHandler? closed = null;
				// Raised synchronously by Close() (or the platform's close), after which the window is gone
				closed = (s, e) => {
					window.Closed -= closed;
					tcs.TrySetResult();
				};
				window.Closed += closed;
				try {
					window.Show();
				}
				catch {
					window.Closed -= closed;
					throw;
				}
				return tcs.Task;
			});
		}

		/// <summary>
		/// Gets the window that owns a dialog box or picker: <paramref name="owner"/> if it's visible (or the active
		/// window if <paramref name="owner"/> owns it, directly or through other windows), else the active window, else the
		/// visible main window, else the last visible window, else null
		/// </summary>
		/// <param name="owner">Owner window or null</param>
		/// <returns></returns>
		internal static Window? GetOwner(Window? owner) {
			var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
			Window? activeWindow = null;
			if (lifetime is not null) {
				foreach (var window in lifetime.Windows) {
					if (window.IsActive && window.IsVisible) {
						activeWindow = window;
						break;
					}
				}
			}

			if (owner is { IsVisible: true })
				return activeWindow is not null && IsOwnedBy(activeWindow, owner) ? activeWindow : owner;
			if (lifetime is null)
				return null;
			if (activeWindow is not null)
				return activeWindow;
			if (lifetime.MainWindow is { IsVisible: true } mainWindow)
				return mainWindow;
			var windows = lifetime.Windows;
			for (int i = windows.Count - 1; i >= 0; i--) {
				if (windows[i].IsVisible)
					return windows[i];
			}
			return null;
		}

		static bool IsOwnedBy(Window window, Window owner) {
			for (Avalonia.Controls.WindowBase? w = window; w is not null; w = w.Owner) {
				if (w == owner)
					return true;
			}
			return false;
		}
	}
}
