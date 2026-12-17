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

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace dnSpy.Controls {
	class TabButton : Button {
		public static readonly StyledProperty<IBrush?> GlyphForegroundProperty =
			AvaloniaProperty.Register<TabButton, IBrush?>(nameof(GlyphForeground));
		public static readonly StyledProperty<IBrush?> HoverBackgroundProperty =
			AvaloniaProperty.Register<TabButton, IBrush?>(nameof(HoverBackground));
		public static readonly StyledProperty<IBrush?> HoverBorderBrushProperty =
			AvaloniaProperty.Register<TabButton, IBrush?>(nameof(HoverBorderBrush));
		public static readonly StyledProperty<IBrush?> HoverForegroundProperty =
			AvaloniaProperty.Register<TabButton, IBrush?>(nameof(HoverForeground));
		public static readonly StyledProperty<IBrush?> PressedBackgroundProperty =
			AvaloniaProperty.Register<TabButton, IBrush?>(nameof(PressedBackground));
		public static readonly StyledProperty<IBrush?> PressedBorderBrushProperty =
			AvaloniaProperty.Register<TabButton, IBrush?>(nameof(PressedBorderBrush));
		public static readonly StyledProperty<IBrush?> PressedForegroundProperty =
			AvaloniaProperty.Register<TabButton, IBrush?>(nameof(PressedForeground));
		public static readonly StyledProperty<Thickness> HoverBorderThicknessProperty =
			AvaloniaProperty.Register<TabButton, Thickness>(nameof(HoverBorderThickness));
		public static readonly StyledProperty<Thickness> PressedBorderThicknessProperty =
			AvaloniaProperty.Register<TabButton, Thickness>(nameof(PressedBorderThickness));

		public IBrush? GlyphForeground {
			get => GetValue(GlyphForegroundProperty);
			set => SetValue(GlyphForegroundProperty, value);
		}

		public IBrush? HoverBackground {
			get => GetValue(HoverBackgroundProperty);
			set => SetValue(HoverBackgroundProperty, value);
		}

		public IBrush? HoverBorderBrush {
			get => GetValue(HoverBorderBrushProperty);
			set => SetValue(HoverBorderBrushProperty, value);
		}

		public IBrush? HoverForeground {
			get => GetValue(HoverForegroundProperty);
			set => SetValue(HoverForegroundProperty, value);
		}

		public IBrush? PressedBackground {
			get => GetValue(PressedBackgroundProperty);
			set => SetValue(PressedBackgroundProperty, value);
		}

		public IBrush? PressedBorderBrush {
			get => GetValue(PressedBorderBrushProperty);
			set => SetValue(PressedBorderBrushProperty, value);
		}

		public IBrush? PressedForeground {
			get => GetValue(PressedForegroundProperty);
			set => SetValue(PressedForegroundProperty, value);
		}

		public Thickness HoverBorderThickness {
			get => GetValue(HoverBorderThicknessProperty);
			set => SetValue(HoverBorderThicknessProperty, value);
		}

		public Thickness PressedBorderThickness {
			get => GetValue(PressedBorderThicknessProperty);
			set => SetValue(PressedBorderThicknessProperty, value);
		}

		public TabButton() {
		}
	}
}
