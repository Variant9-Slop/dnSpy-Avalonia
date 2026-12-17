//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using Avalonia.Input;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Provides a base implementation for mouse bindings, so that clients can
	/// override only the the methods they need.
	/// </summary>
	public abstract class MouseProcessorBase : IMouseProcessor {
		/// <summary>
		/// Handles the mouse left button down event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Handles the mouse left button down event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Handles the mouse right button down event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseRightButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Handles the mouse right button down event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseRightButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Handles the mouse left button up event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseLeftButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse left button up event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseLeftButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse right button up event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseRightButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse right button up event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseRightButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse up event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseUp(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse up event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseUp(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse down event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Handles the mouse down event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Handles the mouse move event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseMove(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse move event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseMove(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse wheel event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseWheel(PointerWheelEventArgs e) { }

		/// <summary>
		/// Handles the mouse wheel event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseWheel(PointerWheelEventArgs e) { }

		/// <summary>
		/// Handles the mouse enter event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseEnter(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse enter event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseEnter(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse leave event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessMouseLeave(PointerEventArgs e) { }

		/// <summary>
		/// Handles the mouse leave event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessMouseLeave(PointerEventArgs e) { }

		/// <summary>
		/// Handles the drag leave event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessDragLeave(DragEventArgs e) { }

		/// <summary>
		/// Handles the drag leave event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessDragLeave(DragEventArgs e) { }

		/// <summary>
		/// Handles the drag over event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessDragOver(DragEventArgs e) { }

		/// <summary>
		/// Handles the drag over event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessDragOver(DragEventArgs e) { }

		/// <summary>
		/// Handles the drag enter event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessDragEnter(DragEventArgs e) { }

		/// <summary>
		/// Handles the drag enter event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessDragEnter(DragEventArgs e) { }

		/// <summary>
		/// Handles the drop event before the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PreprocessDrop(DragEventArgs e) { }

		/// <summary>
		/// Handles the drop event after the default handler.
		/// </summary>
		/// <param name="e">The event arguments.</param>
		public virtual void PostprocessDrop(DragEventArgs e) { }
	}
}
