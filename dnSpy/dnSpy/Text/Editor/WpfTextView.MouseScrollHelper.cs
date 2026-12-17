/*
    Copyright (C) 2023 ElektroKill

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

using Avalonia.Controls;
using Avalonia.Input;

namespace dnSpy.Text.Editor {
	sealed partial class WpfTextView {
		// Scrolls horizontally when the mouse wheel is tilted over the view or its container (host)
		sealed class MouseScrollHelper {
			readonly WpfTextView owner;
			Control target;

			public MouseScrollHelper(WpfTextView owner) {
				this.owner = owner;
				target = owner;
				target.AddHandler(PointerWheelChangedEvent, Target_PointerWheelChanged);
			}

			public void OnContainerChanged() {
				target.RemoveHandler(PointerWheelChangedEvent, Target_PointerWheelChanged);
				target = owner.container ?? owner;
				target.AddHandler(PointerWheelChangedEvent, Target_PointerWheelChanged);
			}

			public void OnClosed() => target.RemoveHandler(PointerWheelChangedEvent, Target_PointerWheelChanged);

			// Delta is 1.0 per wheel notch; a positive X delta scrolls left
			void Target_PointerWheelChanged(object? sender, PointerWheelEventArgs e) {
				if (owner.IsClosed)
					return;
				if (e.Delta.X == 0 || e.Delta.Y != 0)
					return;
				e.Handled = true;
				owner.ViewScroller.ScrollViewportHorizontallyByPixels(-owner.FormattedLineSource!.ColumnWidth * 10D * e.Delta.X);
			}
		}
	}
}
