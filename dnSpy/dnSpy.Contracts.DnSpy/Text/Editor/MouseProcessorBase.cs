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
	/// <see cref="IMouseProcessor"/> whose methods do nothing
	/// </summary>
	public abstract class MouseProcessorBase : IMouseProcessor {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
		protected MouseProcessorBase() { }
		public virtual void PreprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }
		public virtual void PostprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }
		public virtual void PreprocessMouseRightButtonDown(PointerPressedEventArgs e) { }
		public virtual void PostprocessMouseRightButtonDown(PointerPressedEventArgs e) { }
		public virtual void PreprocessMouseLeftButtonUp(PointerEventArgs e) { }
		public virtual void PostprocessMouseLeftButtonUp(PointerEventArgs e) { }
		public virtual void PreprocessMouseRightButtonUp(PointerEventArgs e) { }
		public virtual void PostprocessMouseRightButtonUp(PointerEventArgs e) { }
		public virtual void PreprocessMouseUp(PointerEventArgs e) { }
		public virtual void PostprocessMouseUp(PointerEventArgs e) { }
		public virtual void PreprocessMouseDown(PointerPressedEventArgs e) { }
		public virtual void PostprocessMouseDown(PointerPressedEventArgs e) { }
		public virtual void PreprocessMouseMove(PointerEventArgs e) { }
		public virtual void PostprocessMouseMove(PointerEventArgs e) { }
		public virtual void PreprocessMouseWheel(PointerWheelEventArgs e) { }
		public virtual void PostprocessMouseWheel(PointerWheelEventArgs e) { }
		public virtual void PreprocessMouseEnter(PointerEventArgs e) { }
		public virtual void PostprocessMouseEnter(PointerEventArgs e) { }
		public virtual void PreprocessMouseLeave(PointerEventArgs e) { }
		public virtual void PostprocessMouseLeave(PointerEventArgs e) { }
		public virtual void PreprocessDragLeave(DragEventArgs e) { }
		public virtual void PostprocessDragLeave(DragEventArgs e) { }
		public virtual void PreprocessDragOver(DragEventArgs e) { }
		public virtual void PostprocessDragOver(DragEventArgs e) { }
		public virtual void PreprocessDragEnter(DragEventArgs e) { }
		public virtual void PostprocessDragEnter(DragEventArgs e) { }
		public virtual void PreprocessDrop(DragEventArgs e) { }
		public virtual void PostprocessDrop(DragEventArgs e) { }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
	}
}
