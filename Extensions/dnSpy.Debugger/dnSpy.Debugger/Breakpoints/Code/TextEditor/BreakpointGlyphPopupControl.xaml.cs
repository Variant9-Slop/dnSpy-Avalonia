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
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Styling;
using Avalonia.Threading;

namespace dnSpy.Debugger.Breakpoints.Code.TextEditor {
	sealed partial class BreakpointGlyphPopupControl : UserControl {
		static readonly Animation fadeOutAnimation = new Animation {
			Duration = TimeSpan.FromSeconds(1),
			// Keeps the popup transparent until it's closed
			FillMode = FillMode.Forward,
			Children = {
				new KeyFrame { Cue = new Cue(0), Setters = { new Setter(OpacityProperty, 1.0) } },
				new KeyFrame { Cue = new Cue(1), Setters = { new Setter(OpacityProperty, 0.0) } },
			},
		};

		readonly BreakpointGlyphPopupVM vm;
		readonly Control glyphMargin;
		readonly InputElement? focusedElement;
		bool loaded;
		DispatcherTimer? timer;
		CancellationTokenSource? fadeOutCancellation;

		public BreakpointGlyphPopupControl(BreakpointGlyphPopupVM vm, Control glyphMargin) {
			InitializeComponent();
			DataContext = vm;
			this.vm = vm;
			this.glyphMargin = glyphMargin;
			focusedElement = TopLevel.GetTopLevel(glyphMargin)?.FocusManager?.GetFocusedElement() as InputElement;
			Loaded += BreakpointGlyphPopupControl_Loaded;
			Unloaded += BreakpointGlyphPopupControl_Unloaded;
		}

		void RemoveFadeOut() {
			if (fadeOutCancellation is not null) {
				fadeOutCancellation.Cancel();
				fadeOutCancellation.Dispose();
				fadeOutCancellation = null;
				// A cancelled fade-out keeps the opacity it reached
				ClearValue(OpacityProperty);
			}
		}

		void FadeOut() {
			StopTimer();
			fadeOutCancellation = new CancellationTokenSource();
			_ = FadeOutAsync(fadeOutCancellation.Token);
		}

		async Task FadeOutAsync(CancellationToken cancellationToken) {
			await fadeOutAnimation.RunAsync(this, cancellationToken);
			if (!cancellationToken.IsCancellationRequested)
				ClosePopup();
		}

		void BreakpointGlyphPopupControl_Loaded(object? sender, RoutedEventArgs e) {
			if (loaded)
				return;
			loaded = true;
			if (focusedElement is not null)
				focusedElement.LostFocus += FocusedElement_LostFocus;
			glyphMargin.PointerEntered += GlyphMargin_PointerEntered;
			glyphMargin.PointerExited += GlyphMargin_PointerExited;
			vm.BeforeExecuteCommand += BreakpointGlyphPopupVM_BeforeExecuteCommand;
			StartTimerIfNeeded();
		}

		void BreakpointGlyphPopupControl_Unloaded(object? sender, RoutedEventArgs e) => ClosePopup();
		void FocusedElement_LostFocus(object? sender, FocusChangedEventArgs e) => ClosePopup();
		void BreakpointGlyphPopupVM_BeforeExecuteCommand(object? sender, EventArgs e) => ClosePopup();
		void Timer_Tick(object? sender, EventArgs e) => FadeOut();
		void GlyphMargin_PointerEntered(object? sender, PointerEventArgs e) => StopTimer();
		void GlyphMargin_PointerExited(object? sender, PointerEventArgs e) => StartTimerIfNeeded();

		protected override void OnPointerEntered(PointerEventArgs e) {
			base.OnPointerEntered(e);
			StopTimer();
		}

		protected override void OnPointerExited(PointerEventArgs e) {
			base.OnPointerExited(e);
			StartTimerIfNeeded();
		}

		bool IsMouseWithinControls => glyphMargin.IsPointerOver || IsPointerOver;

		void StopTimer() {
			RemoveFadeOut();
			if (timer is null)
				return;
			timer.Stop();
			timer.Tick -= Timer_Tick;
			timer = null;
		}

		void StartTimerIfNeeded() {
			if (IsMouseWithinControls)
				return;
			if (timer is not null)
				return;
			timer = new DispatcherTimer(DispatcherPriority.Normal);
			timer.Tick += Timer_Tick;
			timer.Interval = TimeSpan.FromSeconds(1);
			timer.Start();
		}

		void ClosePopup() {
			StopTimer();
			// The popup's child is the control that zooms its content with the text view, its grandchild is this control
			if (this.FindLogicalAncestorOfType<Popup>() is Popup popup)
				popup.IsOpen = false;

			if (focusedElement is not null)
				focusedElement.LostFocus -= FocusedElement_LostFocus;
			glyphMargin.PointerEntered -= GlyphMargin_PointerEntered;
			glyphMargin.PointerExited -= GlyphMargin_PointerExited;
			vm.BeforeExecuteCommand -= BreakpointGlyphPopupVM_BeforeExecuteCommand;
			Loaded -= BreakpointGlyphPopupControl_Loaded;
			Unloaded -= BreakpointGlyphPopupControl_Unloaded;
		}
	}
}
