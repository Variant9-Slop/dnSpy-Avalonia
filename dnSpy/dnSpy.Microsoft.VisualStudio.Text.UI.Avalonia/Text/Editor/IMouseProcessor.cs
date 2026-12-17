//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using Avalonia.Input;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Provides extensions for mouse bindings.
	/// </summary>
	/// <remarks>
	/// <para>The methods keep the names of the mouse events they handle. Button down methods are raised from
	/// <see cref="InputElement.PointerPressed"/>, which Avalonia raises for the first button pressed only; a second
	/// button pressed while another one is down isn't raised as a down method.</para>
	/// <para>Button up methods take <see cref="PointerEventArgs"/> because they are raised both from
	/// <see cref="InputElement.PointerReleased"/> (the last button released) and from <see cref="InputElement.PointerMoved"/>
	/// when its <see cref="PointerPointProperties.PointerUpdateKind"/> is a button release (any other button released).</para>
	/// <para>Wheel methods get Avalonia's <see cref="PointerWheelEventArgs.Delta"/>: 1.0 per notch, X for horizontal scrolling.</para>
	/// </remarks>
	public interface IMouseProcessor {
		/// <summary>
		/// Handles a mouse left button down event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseLeftButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Handles a mouse left button down event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseLeftButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Handles a mouse right button down event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseRightButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Handles a mouse right button down event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseRightButtonDown(PointerPressedEventArgs e);

		/// <summary>
		/// Handles a mouse left button up event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseLeftButtonUp(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse left button up event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseLeftButtonUp(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse right button up event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseRightButtonUp(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse right button up event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseRightButtonUp(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse up event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseUp(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse up event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseUp(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse down event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseDown(PointerPressedEventArgs e);

		/// <summary>
		/// Handles a mouse down event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseDown(PointerPressedEventArgs e);

		/// <summary>
		/// Handles a mouse move event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseMove(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse move event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseMove(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse wheel event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseWheel(PointerWheelEventArgs e);

		/// <summary>
		/// Handles a mouse wheel event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseWheel(PointerWheelEventArgs e);

		/// <summary>
		/// Handles a mouse enter event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseEnter(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse enter event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseEnter(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse leave event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessMouseLeave(PointerEventArgs e);

		/// <summary>
		/// Handles a mouse leave event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessMouseLeave(PointerEventArgs e);

		/// <summary>
		/// Handles a drag leave event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessDragLeave(DragEventArgs e);

		/// <summary>
		/// Handles a drag leave event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessDragLeave(DragEventArgs e);

		/// <summary>
		/// Handles a drag over event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessDragOver(DragEventArgs e);

		/// <summary>
		/// Handles a drag over event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessDragOver(DragEventArgs e);

		/// <summary>
		/// Handles a drag enter event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessDragEnter(DragEventArgs e);

		/// <summary>
		/// Handles a drag enter event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessDragEnter(DragEventArgs e);

		/// <summary>
		/// Handles a drop event before the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PreprocessDrop(DragEventArgs e);

		/// <summary>
		/// Handles a drop event after the default handler.
		/// </summary>
		/// <param name="e">
		/// Event arguments that describe the event.
		/// </param>
		void PostprocessDrop(DragEventArgs e);
	}
}
