using Avalonia.Controls;
using Avalonia.Input;

namespace dnSpy.Hex.Editor {
	sealed partial class WpfHexViewImpl {
		// Scrolls horizontally when the mouse wheel is tilted over the view or its container (host)
		sealed class MouseScrollHelper {
			readonly WpfHexViewImpl owner;
			Control target;

			public MouseScrollHelper(WpfHexViewImpl owner) {
				this.owner = owner;
				target = owner.VisualElement;
				target.AddHandler(InputElement.PointerWheelChangedEvent, Target_PointerWheelChanged);
			}

			public void OnContainerChanged() {
				target.RemoveHandler(InputElement.PointerWheelChangedEvent, Target_PointerWheelChanged);
				target = owner.container ?? owner.VisualElement;
				target.AddHandler(InputElement.PointerWheelChangedEvent, Target_PointerWheelChanged);
			}

			public void OnClosed() => target.RemoveHandler(InputElement.PointerWheelChangedEvent, Target_PointerWheelChanged);

			// Delta is 1.0 per wheel notch; a positive X delta scrolls left
			void Target_PointerWheelChanged(object? sender, PointerWheelEventArgs e) {
				if (owner.IsClosed)
					return;
				if (e.Delta.X == 0 || e.Delta.Y != 0)
					return;
				e.Handled = true;
				owner.ViewScroller.ScrollViewportHorizontallyByPixels(-owner.FormattedLineSource.ColumnWidth * 10D * e.Delta.X);
			}
		}
	}
}
