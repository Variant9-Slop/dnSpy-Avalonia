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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using dnSpy.Contracts.Images;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// The window class used by all dnSpy windows
	/// </summary>
	public class MetroWindow : Window {
		/// <summary>
		/// Raised when a new <see cref="MetroWindow"/> instance has been created
		/// </summary>
		internal static event EventHandler<MetroWindowCreatedEventArgs>? MetroWindowCreated;

		/// <summary>
		/// true if windows have dnSpy's own caption row and border, false if they have the platform's. It's set from the
		/// settings before the main window is created and doesn't change after that.
		/// </summary>
		internal static bool UseCustomChrome { get; set; } = true;

		/// <inheritdoc/>
		protected override Type StyleKeyOverride => typeof(MetroWindow);

		/// <summary>
		/// Constructor
		/// </summary>
		public MetroWindow() {
			PseudoClasses.Set(":custom-chrome", UseCustomChrome);
			// A cancel button without a command closes a modal dialog after its click handlers have run, even if
			// they handled the click, unless they closed it
			AddHandler(Button.ClickEvent, Button_Click, RoutingStrategies.Bubble, handledEventsToo: true);
			ScalingChanged += (s, e) => UpdateWindowDpi();
			UpdateWindowDpi();
			MetroWindowCreated?.Invoke(this, new MetroWindowCreatedEventArgs(this));
		}

		/// <inheritdoc/>
		protected override void OnOpened(EventArgs e) {
			UpdateWindowDpi();
			base.OnOpened(e);
		}

		void UpdateWindowDpi() => WindowDpi = new Size(96.0 * RenderScaling, 96.0 * RenderScaling);

		/// <summary>
		/// Gets the DPI
		/// </summary>
		public Size WindowDpi {
			get => windowDpi;
			private set {
				if (windowDpi != value) {
					windowDpi = value;
					WindowDpiChanged?.Invoke(this, EventArgs.Empty);
					DsImage.SetDpi(this, windowDpi.Width);
				}
			}
		}
		Size windowDpi;

		/// <summary>
		/// Raised when the DPI (<see cref="WindowDpi"/>) has changed
		/// </summary>
		public event EventHandler? WindowDpiChanged;

		/// <summary>
		/// Raised when full screen state has changed
		/// </summary>
		public event EventHandler? IsFullScreenChanged;

		/// <summary>
		/// Is full screen property
		/// </summary>
		public static readonly StyledProperty<bool> IsFullScreenProperty =
			AvaloniaProperty.Register<MetroWindow, bool>(nameof(IsFullScreen));

		/// <summary>
		/// Gets/sets the full screen state. It's <see cref="Window.WindowState"/> <see cref="WindowState.FullScreen"/>;
		/// leaving full screen restores the previous window state.
		/// </summary>
		public bool IsFullScreen {
			get => GetValue(IsFullScreenProperty);
			set => SetValue(IsFullScreenProperty, value);
		}
		WindowState windowStateBeforeFullScreen;

		/// <inheritdoc/>
		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) {
			base.OnPropertyChanged(change);
			if (change.Property == IsFullScreenProperty) {
				if (IsFullScreen) {
					if (WindowState != WindowState.FullScreen) {
						windowStateBeforeFullScreen = WindowState;
						WindowState = WindowState.FullScreen;
					}
				}
				else if (WindowState == WindowState.FullScreen)
					WindowState = windowStateBeforeFullScreen;
				IsFullScreenChanged?.Invoke(this, EventArgs.Empty);
			}
			else if (change.Property == WindowStateProperty)
				SetCurrentValue(IsFullScreenProperty, WindowState == WindowState.FullScreen);
		}

		/// <summary>
		/// Is debugging property
		/// </summary>
		public static readonly StyledProperty<bool> IsDebuggingProperty =
			AvaloniaProperty.Register<MetroWindow, bool>(nameof(IsDebugging));

		/// <summary>
		/// Gets/sets whether debugging mode is enabled
		/// </summary>
		public bool IsDebugging {
			get => GetValue(IsDebuggingProperty);
			set => SetValue(IsDebuggingProperty, value);
		}

		/// <summary>
		/// System menu image property
		/// </summary>
		public static readonly StyledProperty<ImageReference> SystemMenuImageProperty =
			AvaloniaProperty.Register<MetroWindow, ImageReference>(nameof(SystemMenuImage));

		/// <summary>
		/// Gets/sets the system menu image
		/// </summary>
		public ImageReference SystemMenuImage {
			get => GetValue(SystemMenuImageProperty);
			set => SetValue(SystemMenuImageProperty, value);
		}

		/// <summary>
		/// Gets/sets the window that owns the dialog box shown by <see cref="ShowDialog()"/>, or null. See
		/// <see cref="ModalLoop.ShowDialog(Window, Window?)"/> for the window that owns it.
		/// </summary>
		public Window? DialogOwner { get; set; }

		bool? dialogResult;
		bool showingAsDialog;
		bool isClosed;

		/// <summary>
		/// Shows the window as a modal dialog box owned by <see cref="DialogOwner"/> and returns when it has been
		/// closed. Returns the result passed to <see cref="Close(bool?)"/>, or false if it was closed without one.
		/// </summary>
		/// <returns></returns>
		public bool? ShowDialog() {
			dialogResult = null;
			showingAsDialog = true;
			try {
				ModalLoop.ShowDialog(this, DialogOwner);
			}
			finally {
				showingAsDialog = false;
			}
			return dialogResult ?? false;
		}

		/// <summary>
		/// Closes the window. <see cref="ShowDialog()"/> returns <paramref name="dialogResult"/>, unless closing is
		/// canceled, which resets the result.
		/// </summary>
		/// <param name="dialogResult">Dialog result</param>
		public void Close(bool? dialogResult) {
			this.dialogResult = dialogResult;
			Close((object?)dialogResult);
			if (!isClosed)
				this.dialogResult = null;
		}

		/// <inheritdoc/>
		protected override void OnClosed(EventArgs e) {
			isClosed = true;
			base.OnClosed(e);
		}

		void Button_Click(object? sender, RoutedEventArgs e) {
			if (showingAsDialog && !isClosed && e.Source is Button { IsCancel: true, Command: null })
				Close(false);
		}
	}
}
