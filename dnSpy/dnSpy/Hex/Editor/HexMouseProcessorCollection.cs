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
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor {
	// Button down methods are raised from PointerPressed (the first button pressed). Button up methods are raised from
	// PointerReleased (the last button released) and from PointerMoved when another button is released.
	sealed class HexMouseProcessorCollection : IDisposable {
		readonly Control mouseElement;
		readonly DefaultHexMouseProcessor defaultMouseProcessor;
		readonly HexMouseProcessor[] mouseProcessors;
		readonly Func<PointerEventArgs, bool> allowEvent;
		static readonly Func<PointerEventArgs, bool> defaultAllowEvent = a => true;

		public HexMouseProcessorCollection(Control mouseElement, DefaultHexMouseProcessor defaultMouseProcessor, HexMouseProcessor[] mouseProcessors, Func<PointerEventArgs, bool>? allowEvent) {
			this.mouseElement = mouseElement ?? throw new ArgumentNullException(nameof(mouseElement));
			this.defaultMouseProcessor = defaultMouseProcessor ?? throw new ArgumentNullException(nameof(defaultMouseProcessor));
			this.mouseProcessors = mouseProcessors ?? throw new ArgumentNullException(nameof(mouseProcessors));
			this.allowEvent = allowEvent ?? defaultAllowEvent;
			mouseElement.AddHandler(InputElement.PointerWheelChangedEvent, MouseElement_MouseWheel, handledEventsToo: true);
			mouseElement.AddHandler(InputElement.PointerReleasedEvent, MouseElement_PointerReleased, handledEventsToo: true);
			mouseElement.AddHandler(InputElement.PointerMovedEvent, MouseElement_PointerMoved, handledEventsToo: true);
			mouseElement.AddHandler(InputElement.PointerExitedEvent, MouseElement_MouseLeave, handledEventsToo: true);
			mouseElement.AddHandler(InputElement.PointerEnteredEvent, MouseElement_MouseEnter, handledEventsToo: true);
			mouseElement.AddHandler(InputElement.PointerPressedEvent, MouseElement_PointerPressed, handledEventsToo: true);
			mouseElement.AddHandler(DragDrop.DropEvent, MouseElement_Drop, handledEventsToo: true);
			mouseElement.AddHandler(DragDrop.DragOverEvent, MouseElement_DragOver, handledEventsToo: true);
			mouseElement.AddHandler(DragDrop.DragLeaveEvent, MouseElement_DragLeave, handledEventsToo: true);
			mouseElement.AddHandler(DragDrop.DragEnterEvent, MouseElement_DragEnter, handledEventsToo: true);
		}

		void MouseElement_DragEnter(object? sender, DragEventArgs e) {
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessDragEnter(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnDragEnter(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessDragEnter(e);
		}

		void MouseElement_DragLeave(object? sender, DragEventArgs e) {
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessDragLeave(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnDragLeave(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessDragLeave(e);
		}

		void MouseElement_DragOver(object? sender, DragEventArgs e) {
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessDragOver(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnDragOver(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessDragOver(e);
		}

		void MouseElement_Drop(object? sender, DragEventArgs e) {
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessDrop(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnDrop(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessDrop(e);
		}

		bool TryFocusMouseElement(bool handled) {
			if (!mouseElement.Focusable)
				return false;
			if (!handled || !mouseElement.IsKeyboardFocusWithin) {
				mouseElement.Focus(NavigationMethod.Pointer);
				return true;
			}
			return false;
		}

		// The left/right button down method is raised before the button down method, as WPF's class handlers did
		void MouseElement_PointerPressed(object? sender, PointerPressedEventArgs e) {
			var updateKind = e.GetCurrentPoint(mouseElement).Properties.PointerUpdateKind;
			if (updateKind == PointerUpdateKind.LeftButtonPressed)
				MouseElement_MouseLeftButtonDown(sender, e);
			else if (updateKind == PointerUpdateKind.RightButtonPressed)
				MouseElement_MouseRightButtonDown(sender, e);
			MouseElement_MouseDown(sender, e, updateKind);
		}

		void MouseElement_PointerReleased(object? sender, PointerReleasedEventArgs e) =>
			OnButtonReleased(sender, e, e.GetCurrentPoint(mouseElement).Properties.PointerUpdateKind);

		void MouseElement_PointerMoved(object? sender, PointerEventArgs e) {
			var updateKind = e.GetCurrentPoint(mouseElement).Properties.PointerUpdateKind;
			switch (updateKind) {
			case PointerUpdateKind.LeftButtonReleased:
			case PointerUpdateKind.MiddleButtonReleased:
			case PointerUpdateKind.RightButtonReleased:
			case PointerUpdateKind.XButton1Released:
			case PointerUpdateKind.XButton2Released:
				OnButtonReleased(sender, e, updateKind);
				break;

			case PointerUpdateKind.LeftButtonPressed:
			case PointerUpdateKind.MiddleButtonPressed:
			case PointerUpdateKind.RightButtonPressed:
			case PointerUpdateKind.XButton1Pressed:
			case PointerUpdateKind.XButton2Pressed:
				// A button pressed while another one is down isn't raised as a button down method
				break;

			default:
				MouseElement_MouseMove(sender, e);
				break;
			}
		}

		void OnButtonReleased(object? sender, PointerEventArgs e, PointerUpdateKind updateKind) {
			if (updateKind == PointerUpdateKind.LeftButtonReleased)
				MouseElement_MouseLeftButtonUp(sender, e);
			else if (updateKind == PointerUpdateKind.RightButtonReleased)
				MouseElement_MouseRightButtonUp(sender, e);
			MouseElement_MouseUp(sender, e);
		}

		void MouseElement_MouseDown(object? sender, PointerPressedEventArgs e, PointerUpdateKind updateKind) {
			if (!allowEvent(e))
				return;
			bool focused = updateKind != PointerUpdateKind.LeftButtonPressed && updateKind != PointerUpdateKind.RightButtonPressed && TryFocusMouseElement(e.Handled);
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseDown(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseDown(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseDown(e);
			e.Handled |= focused;
		}

		void MouseElement_MouseEnter(object? sender, PointerEventArgs e) {
			if (!allowEvent(e))
				return;
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseEnter(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseEnter(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseEnter(e);
		}

		void MouseElement_MouseLeave(object? sender, PointerEventArgs e) {
			if (!allowEvent(e))
				return;
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseLeave(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseLeave(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseLeave(e);
		}

		void MouseElement_MouseLeftButtonDown(object? sender, PointerPressedEventArgs e) {
			if (!allowEvent(e))
				return;
			bool focused = TryFocusMouseElement(e.Handled);
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseLeftButtonDown(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseLeftButtonDown(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseLeftButtonDown(e);
			e.Handled |= focused;
		}

		void MouseElement_MouseLeftButtonUp(object? sender, PointerEventArgs e) {
			if (!allowEvent(e))
				return;
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseLeftButtonUp(e);
			}
			// Always call it, since it captures the mouse
			defaultMouseProcessor.OnMouseLeftButtonUp(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseLeftButtonUp(e);
		}

		void MouseElement_MouseMove(object? sender, PointerEventArgs e) {
			if (!allowEvent(e))
				return;
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseMove(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseMove(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseMove(e);
		}

		void MouseElement_MouseRightButtonDown(object? sender, PointerPressedEventArgs e) {
			if (!allowEvent(e))
				return;
			bool focused = TryFocusMouseElement(e.Handled);
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseRightButtonDown(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseRightButtonDown(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseRightButtonDown(e);
			e.Handled |= focused;
		}

		void MouseElement_MouseRightButtonUp(object? sender, PointerEventArgs e) {
			if (!allowEvent(e))
				return;
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseRightButtonUp(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseRightButtonUp(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseRightButtonUp(e);
		}

		void MouseElement_MouseUp(object? sender, PointerEventArgs e) {
			if (!allowEvent(e))
				return;
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseUp(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseUp(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseUp(e);
		}

		void MouseElement_MouseWheel(object? sender, PointerWheelEventArgs e) {
			if (!allowEvent(e))
				return;
			foreach (var m in mouseProcessors) {
				if (e.Handled)
					break;
				m.PreprocessMouseWheel(e);
			}
			if (!e.Handled)
				defaultMouseProcessor.OnMouseWheel(sender, e);
			foreach (var m in mouseProcessors)
				m.PostprocessMouseWheel(e);
		}

		public void Dispose() {
			mouseElement.RemoveHandler(InputElement.PointerWheelChangedEvent, MouseElement_MouseWheel);
			mouseElement.RemoveHandler(InputElement.PointerReleasedEvent, MouseElement_PointerReleased);
			mouseElement.RemoveHandler(InputElement.PointerMovedEvent, MouseElement_PointerMoved);
			mouseElement.RemoveHandler(InputElement.PointerExitedEvent, MouseElement_MouseLeave);
			mouseElement.RemoveHandler(InputElement.PointerEnteredEvent, MouseElement_MouseEnter);
			mouseElement.RemoveHandler(InputElement.PointerPressedEvent, MouseElement_PointerPressed);
			mouseElement.RemoveHandler(DragDrop.DropEvent, MouseElement_Drop);
			mouseElement.RemoveHandler(DragDrop.DragOverEvent, MouseElement_DragOver);
			mouseElement.RemoveHandler(DragDrop.DragLeaveEvent, MouseElement_DragLeave);
			mouseElement.RemoveHandler(DragDrop.DragEnterEvent, MouseElement_DragEnter);
			foreach (var k in mouseProcessors)
				(k as IDisposable)?.Dispose();
		}
	}
}
