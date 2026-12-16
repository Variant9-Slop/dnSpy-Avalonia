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
using Avalonia.Media.Imaging;

namespace dnSpy.Contracts.Images {
	/// <summary>
	/// Image using <see cref="IImageService"/> to load the correct image depending
	/// on DPI, zoom and background color. It must be in the logical tree: its image comes from
	/// dnSpy's theme, and <see cref="ZoomProperty"/>, <see cref="DpiProperty"/> and the background
	/// properties are inherited from its logical ancestors.
	/// </summary>
	public sealed class DsImage : Image {
		/// <summary>
		/// Constructor
		/// </summary>
		public DsImage() => UpdateBitmapInterpolationMode();

		/// <inheritdoc/>
		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) {
			base.OnPropertyChanged(change);
			if (change.Property == ZoomProperty || change.Property == DpiProperty)
				UpdateBitmapInterpolationMode();
		}

		// Smooth scaling when zoom * DPI / 96 is less than 0.05 above a whole number, else nearest neighbor
		void UpdateBitmapInterpolationMode() {
			var scale = GetZoom(this) * GetDpi(this) / 96;
			RenderOptions.SetBitmapInterpolationMode(this, scale % 1 < 0.05 ? BitmapInterpolationMode.HighQuality : BitmapInterpolationMode.None);
		}

		/// <summary>
		/// <see cref="ImageReference"/> styled property
		/// </summary>
		public static readonly StyledProperty<ImageReference> ImageReferenceProperty =
			AvaloniaProperty.Register<DsImage, ImageReference>(nameof(ImageReference));

		/// <summary>
		/// Gets/sets the image reference, eg. <see cref="DsImages.Assembly"/>
		/// </summary>
		public ImageReference ImageReference {
			get => (ImageReference)GetValue(ImageReferenceProperty);
			set => SetValue(ImageReferenceProperty, value);
		}

		/// <summary>
		/// Background color attached property
		/// </summary>
		public static readonly AttachedProperty<Color?> BackgroundColorProperty =
			AvaloniaProperty.RegisterAttached<DsImage, AvaloniaObject, Color?>("BackgroundColor", inherits: true);

		/// <summary>
		/// Gets the background color
		/// </summary>
		/// <param name="depo">Object</param>
		/// <returns></returns>
		public static Color? GetBackgroundColor(AvaloniaObject depo) => depo.GetValue(BackgroundColorProperty);

		/// <summary>
		/// Sets the background color
		/// </summary>
		/// <param name="depo">Object</param>
		/// <param name="value">Value</param>
		/// <returns></returns>
		public static void SetBackgroundColor(AvaloniaObject depo, Color? value) => depo.SetValue(BackgroundColorProperty, value);

		/// <summary>
		/// Background brush attached property
		/// </summary>
		public static readonly AttachedProperty<IBrush?> BackgroundBrushProperty =
			AvaloniaProperty.RegisterAttached<DsImage, AvaloniaObject, IBrush?>("BackgroundBrush", inherits: true);

		/// <summary>
		/// Gets the background brush
		/// </summary>
		/// <param name="depo">Object</param>
		/// <returns></returns>
		public static IBrush? GetBackgroundBrush(AvaloniaObject depo) => depo.GetValue(BackgroundBrushProperty);

		/// <summary>
		/// Sets the background brush
		/// </summary>
		/// <param name="depo">Object</param>
		/// <param name="value">Value</param>
		/// <returns></returns>
		public static void SetBackgroundBrush(AvaloniaObject depo, IBrush? value) => depo.SetValue(BackgroundBrushProperty, value);

		/// <summary>
		/// Zoom attached property
		/// </summary>
		public static readonly AttachedProperty<double> ZoomProperty =
			AvaloniaProperty.RegisterAttached<DsImage, AvaloniaObject, double>("Zoom", 0.0, inherits: true);

		/// <summary>
		/// Gets the zoom (1.0 == 100%)
		/// </summary>
		/// <param name="depo">Object</param>
		/// <returns></returns>
		public static double GetZoom(AvaloniaObject depo) => depo.GetValue(ZoomProperty);

		/// <summary>
		/// Sets the zoom (1.0 == 100%)
		/// </summary>
		/// <param name="depo">Object</param>
		/// <param name="value">Value</param>
		/// <returns></returns>
		public static void SetZoom(AvaloniaObject depo, double value) => depo.SetValue(ZoomProperty, value);

		/// <summary>
		/// Dpi attached property
		/// </summary>
		public static readonly AttachedProperty<double> DpiProperty =
			AvaloniaProperty.RegisterAttached<DsImage, AvaloniaObject, double>("Dpi", 0.0, inherits: true);

		/// <summary>
		/// Gets the dpi
		/// </summary>
		/// <param name="depo">Object</param>
		/// <returns></returns>
		public static double GetDpi(AvaloniaObject depo) => depo.GetValue(DpiProperty);

		/// <summary>
		/// Sets the dpi
		/// </summary>
		/// <param name="depo">Object</param>
		/// <param name="value">Value</param>
		/// <returns></returns>
		public static void SetDpi(AvaloniaObject depo, double value) => depo.SetValue(DpiProperty, value);
	}
}
