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

namespace dnSpy.Hex.Editor {
	class DefaultHexMouseProcessor {
		public virtual void OnDragEnter(object? sender, DragEventArgs e) { }
		public virtual void OnDragLeave(object? sender, DragEventArgs e) { }
		public virtual void OnDragOver(object? sender, DragEventArgs e) { }
		public virtual void OnDrop(object? sender, DragEventArgs e) { }
		public virtual void OnMouseDown(object? sender, PointerPressedEventArgs e) { }
		public virtual void OnMouseEnter(object? sender, PointerEventArgs e) { }
		public virtual void OnMouseLeave(object? sender, PointerEventArgs e) { }
		public virtual void OnMouseLeftButtonDown(object? sender, PointerPressedEventArgs e) { }
		public virtual void OnMouseLeftButtonUp(object? sender, PointerEventArgs e) { }
		public virtual void OnMouseMove(object? sender, PointerEventArgs e) { }
		public virtual void OnMouseRightButtonDown(object? sender, PointerPressedEventArgs e) { }
		public virtual void OnMouseRightButtonUp(object? sender, PointerEventArgs e) { }
		public virtual void OnMouseUp(object? sender, PointerEventArgs e) { }
		public virtual void OnMouseWheel(object? sender, PointerWheelEventArgs e) { }
	}
}
