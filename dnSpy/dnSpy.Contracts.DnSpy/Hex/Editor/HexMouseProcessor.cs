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

using Avalonia.Input;

namespace dnSpy.Contracts.Hex.Editor {
	/// <summary>
	/// Mouse processor
	/// </summary>
	/// <remarks>
	/// <para>The methods are called as those of <see cref="Microsoft.VisualStudio.Text.Editor.IMouseProcessor"/>. Button down
	/// methods are raised from <see cref="InputElement.PointerPressed"/>, which Avalonia raises for the first button pressed only.</para>
	/// <para>Button up methods get <see cref="PointerEventArgs"/> because a button released while another one is still down is
	/// reported by <see cref="InputElement.PointerMoved"/>.</para>
	/// <para>Wheel methods get Avalonia's <see cref="PointerWheelEventArgs.Delta"/>: 1.0 per notch, X for horizontal scrolling.</para>
	/// </remarks>
	public abstract class HexMouseProcessor {
		/// <summary>
		/// Constructor
		/// </summary>
		protected HexMouseProcessor() { }

		/// <summary>
		/// Mouse left button down preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Mouse left button down postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Mouse right button down preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseRightButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Mouse right button down postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseRightButtonDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Mouse left button up preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseLeftButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Mouse left button up postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseLeftButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Right button up preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseRightButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Right button up postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseRightButtonUp(PointerEventArgs e) { }

		/// <summary>
		/// Mouse up preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseUp(PointerEventArgs e) { }

		/// <summary>
		/// Mouse up postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseUp(PointerEventArgs e) { }

		/// <summary>
		/// Mouse down preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Mouse down postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseDown(PointerPressedEventArgs e) { }

		/// <summary>
		/// Mouse move preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseMove(PointerEventArgs e) { }

		/// <summary>
		/// Mouse move postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseMove(PointerEventArgs e) { }

		/// <summary>
		/// Mouse wheel preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseWheel(PointerWheelEventArgs e) { }

		/// <summary>
		/// Mouse wheel postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseWheel(PointerWheelEventArgs e) { }

		/// <summary>
		/// Mouse enter preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseEnter(PointerEventArgs e) { }

		/// <summary>
		/// Mouse enter postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseEnter(PointerEventArgs e) { }

		/// <summary>
		/// Mouse leave preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessMouseLeave(PointerEventArgs e) { }

		/// <summary>
		/// Mouse leave postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessMouseLeave(PointerEventArgs e) { }

		/// <summary>
		/// Drag leave preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessDragLeave(DragEventArgs e) { }

		/// <summary>
		/// Drag leave postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessDragLeave(DragEventArgs e) { }

		/// <summary>
		/// Drag over preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessDragOver(DragEventArgs e) { }

		/// <summary>
		/// Drag over postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessDragOver(DragEventArgs e) { }

		/// <summary>
		/// Drag enter preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessDragEnter(DragEventArgs e) { }

		/// <summary>
		/// Drag enter postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessDragEnter(DragEventArgs e) { }

		/// <summary>
		/// Drop preprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PreprocessDrop(DragEventArgs e) { }

		/// <summary>
		/// Drop postprocess handler
		/// </summary>
		/// <param name="e">Event args</param>
		public virtual void PostprocessDrop(DragEventArgs e) { }
	}
}
