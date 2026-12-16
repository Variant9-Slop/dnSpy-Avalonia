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

using Avalonia.Input;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Handles pointer and drag and drop events of a text view or a margin. Each event is passed to the
	/// <c>Preprocess</c> methods of the processors until one of them handles it, then to the control's own
	/// handling if it's still unhandled, and then to the <c>Postprocess</c> methods of all processors.
	/// See also <see cref="MouseProcessorBase"/>.
	/// <para>
	/// The button-down methods are called for the first button pressed (<see cref="InputElement.PointerPressedEvent"/>).
	/// A second button pressed while another one is down (a chord) only updates the pointer and isn't passed to a
	/// button-down method. The button-up methods are called when a button is released: from
	/// <see cref="InputElement.PointerReleasedEvent"/> for the last button, or from <see cref="InputElement.PointerMovedEvent"/>
	/// with a <see cref="PointerUpdateKind"/> that releases a button while another one stays pressed.
	/// </para>
	/// </summary>
	public interface IMouseProcessor {
		/// <summary>
		/// Called before the control handles a left button press
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseLeftButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Called after the control has handled a left button press
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseLeftButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Called before the control handles a right button press
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseRightButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Called after the control has handled a right button press
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseRightButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Called before the control handles a left button release
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseLeftButtonUp(PointerEventArgs e);

		/// <summary>
		/// Called after the control has handled a left button release
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseLeftButtonUp(PointerEventArgs e);

		/// <summary>
		/// Called before the control handles a right button release
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseRightButtonUp(PointerEventArgs e);

		/// <summary>
		/// Called after the control has handled a right button release
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseRightButtonUp(PointerEventArgs e);

		/// <summary>
		/// Called before the control handles a button release (any button)
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseUp(PointerEventArgs e);

		/// <summary>
		/// Called after the control has handled a button release (any button)
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseUp(PointerEventArgs e);

		/// <summary>
		/// Called before the control handles a button press (any button)
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseDown(PointerPressedEventArgs e);

		/// <summary>
		/// Called after the control has handled a button press (any button)
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseDown(PointerPressedEventArgs e);

		/// <summary>
		/// Called before the control handles a pointer move
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseMove(PointerEventArgs e);

		/// <summary>
		/// Called after the control has handled a pointer move
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseMove(PointerEventArgs e);

		/// <summary>
		/// Called before the control handles a wheel change
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseWheel(PointerWheelEventArgs e);

		/// <summary>
		/// Called after the control has handled a wheel change
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseWheel(PointerWheelEventArgs e);

		/// <summary>
		/// Called before the control handles the pointer entering it
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseEnter(PointerEventArgs e);

		/// <summary>
		/// Called after the control has handled the pointer entering it
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseEnter(PointerEventArgs e);

		/// <summary>
		/// Called before the control handles the pointer leaving it
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessMouseLeave(PointerEventArgs e);

		/// <summary>
		/// Called after the control has handled the pointer leaving it
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessMouseLeave(PointerEventArgs e);

		/// <summary>
		/// Called before the control handles a drag leaving it
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessDragLeave(DragEventArgs e);

		/// <summary>
		/// Called after the control has handled a drag leaving it
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessDragLeave(DragEventArgs e);

		/// <summary>
		/// Called before the control handles a drag over it
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessDragOver(DragEventArgs e);

		/// <summary>
		/// Called after the control has handled a drag over it
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessDragOver(DragEventArgs e);

		/// <summary>
		/// Called before the control handles a drag entering it
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessDragEnter(DragEventArgs e);

		/// <summary>
		/// Called after the control has handled a drag entering it
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessDragEnter(DragEventArgs e);

		/// <summary>
		/// Called before the control handles a drop
		/// </summary>
		/// <param name="e">Event args</param>
		void PreprocessDrop(DragEventArgs e);

		/// <summary>
		/// Called after the control has handled a drop
		/// </summary>
		/// <param name="e">Event args</param>
		void PostprocessDrop(DragEventArgs e);
	}
}
