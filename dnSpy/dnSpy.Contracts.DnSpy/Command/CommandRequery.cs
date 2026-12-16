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
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Avalonia.Threading;

namespace dnSpy.Contracts.Command {
	/// <summary>
	/// Tells <see cref="ICommand"/> implementations that their <see cref="ICommand.CanExecute(object?)"/> result
	/// may have changed. Commands raise their <see cref="ICommand.CanExecuteChanged"/> event from <see cref="Requested"/>.
	/// The command service raises it after keyboard and mouse input and focus changes.
	/// </summary>
	public static class CommandRequery {
		static readonly object lockObj = new object();
		static readonly List<Listener> listeners = new List<Listener>();
		// Keeps each handler alive for as long as its target is alive; the listeners only hold weak references to them
		static readonly ConditionalWeakTable<object, List<EventHandler>> targetHandlers = new ConditionalWeakTable<object, List<EventHandler>>();
		static int raisePosted;

		readonly struct Listener {
			readonly WeakReference<EventHandler>? weakHandler;
			readonly EventHandler? staticHandler;

			public Listener(EventHandler handler) {
				if (handler.Target is null) {
					weakHandler = null;
					staticHandler = handler;
				}
				else {
					weakHandler = new WeakReference<EventHandler>(handler);
					staticHandler = null;
				}
			}

			public EventHandler? TryGetHandler() {
				if (staticHandler is not null)
					return staticHandler;
				return weakHandler!.TryGetTarget(out var handler) ? handler : null;
			}
		}

		/// <summary>
		/// Raised on the UI thread when commands should check again whether they can execute. The event only holds
		/// weak references to its handlers' targets: a handler is removed once its target has been garbage collected,
		/// so the subscriber must keep its target alive for as long as it wants to be notified. A lambda whose closure
		/// nothing else references is collected at the next garbage collection and stops being called.
		/// </summary>
		public static event EventHandler? Requested {
			add {
				if (value is null)
					return;
				lock (lockObj) {
					RemoveDeadListeners();
					foreach (var d in value.GetInvocationList()) {
						var handler = (EventHandler)d;
						if (handler.Target is object target)
							targetHandlers.GetOrCreateValue(target).Add(handler);
						listeners.Add(new Listener(handler));
					}
				}
			}
			remove {
				if (value is null)
					return;
				lock (lockObj) {
					foreach (var d in value.GetInvocationList()) {
						var handler = (EventHandler)d;
						for (int i = listeners.Count - 1; i >= 0; i--) {
							if (Equals(listeners[i].TryGetHandler(), handler)) {
								listeners.RemoveAt(i);
								break;
							}
						}
						if (handler.Target is object target && targetHandlers.TryGetValue(target, out var list)) {
							int index = list.LastIndexOf(handler);
							if (index >= 0)
								list.RemoveAt(index);
							if (list.Count == 0)
								targetHandlers.Remove(target);
						}
					}
				}
			}
		}

		/// <summary>
		/// Raises <see cref="Requested"/>. Can be called from any thread: it posts to the UI thread
		/// (<see cref="Dispatcher.UIThread"/>), where the event is raised once at <see cref="DispatcherPriority.Background"/>
		/// priority, however many times this method is called before that.
		/// </summary>
		public static void Raise() {
			if (Interlocked.Exchange(ref raisePosted, 1) == 0)
				Dispatcher.UIThread.Post(RaiseCore, DispatcherPriority.Background);
		}

		static void RaiseCore() {
			Volatile.Write(ref raisePosted, 0);
			var handlers = new List<EventHandler>();
			lock (lockObj)
				RemoveDeadListeners(handlers);
			foreach (var handler in handlers)
				handler(null, EventArgs.Empty);
		}

		static void RemoveDeadListeners(List<EventHandler>? liveHandlers = null) {
			int j = 0;
			for (int i = 0; i < listeners.Count; i++) {
				var handler = listeners[i].TryGetHandler();
				if (handler is null)
					continue;
				liveHandlers?.Add(handler);
				listeners[j++] = listeners[i];
			}
			listeners.RemoveRange(j, listeners.Count - j);
		}
	}
}
