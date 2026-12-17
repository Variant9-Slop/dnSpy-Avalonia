using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace dnSpy.Images {
	// Fixes the VS2013 images to work with any theme. Same algo as VS2015 itself uses...
	static class ThemedImageCreator {
		readonly struct HslColor {
			public readonly double Hue;
			public readonly double Saturation;
			public readonly double Luminosity;
			public readonly double Alpha;

			public HslColor(double hue, double saturation, double luminosity, double alpha) {
				Hue = hue < 0 ? 0 : hue > 360 ? 360 : hue;
				Saturation = saturation < 0 ? 0 : saturation > 1 ? 1 : saturation;
				Luminosity = luminosity < 0 ? 0 : luminosity > 1 ? 1 : luminosity;
				Alpha = alpha < 0 ? 0 : alpha > 1 ? 1 : alpha;
			}

			public static HslColor FromColor(Color color) {
				unchecked {
					byte n1 = Math.Max(color.R, Math.Max(color.G, color.B));
					byte n2 = Math.Min(color.R, Math.Min(color.G, color.B));
					double n3 = (double)(n1 - n2);
					double n4 = (double)n1 / 255.0;
					double n5 = (double)n2 / 255.0;
					double hue;
					if (n1 == n2)
						hue = 0.0;
					else if (n1 == color.R)
						hue = (double)((int)(60.0 * (double)(color.G - color.B) / n3 + 360.0) % 360);
					else if (n1 == color.G)
						hue = 60.0 * (double)(color.B - color.R) / n3 + 120.0;
					else
						hue = 60.0 * (double)(color.R - color.G) / n3 + 240.0;
					double alpha = (double)color.A / 255.0;
					double luminosity = 0.5 * (n4 + n5);
					double saturation;
					if (n1 == n2)
						saturation = 0.0;
					else if (luminosity <= 0.5)
						saturation = (n4 - n5) / (2.0 * luminosity);
					else
						saturation = (n4 - n5) / (2.0 - 2.0 * luminosity);
					return new HslColor(hue, saturation, luminosity, alpha);
				}
			}

			public Color ToColor() {
				unchecked {
					double n1 = (Luminosity < 0.5) ? (Luminosity * (1.0 + Saturation)) : (Luminosity + Saturation - Luminosity * Saturation);
					double p = 2.0 * Luminosity - n1;
					double tC2 = Hue / 360.0;
					double tC = HslColor.ModOne(tC2 + 1.0 / 3.0);
					double tC3 = HslColor.ModOne(tC2 - 1.0 / 3.0);
					byte r = (byte)(HslColor.ComputeRGBComponent(p, n1, tC) * 255.0);
					byte g = (byte)(HslColor.ComputeRGBComponent(p, n1, tC2) * 255.0);
					byte b = (byte)(HslColor.ComputeRGBComponent(p, n1, tC3) * 255.0);
					return Color.FromArgb((byte)(Alpha * 255.0), r, g, b);
				}
			}

			static double ModOne(double value) {
				unchecked {
					if (value < 0.0)
						return value + 1.0;
					if (value > 1.0)
						return value - 1.0;
					return value;
				}
			}

			static double ComputeRGBComponent(double p, double q, double tC) {
				unchecked {
					if (tC < 1.0 / 6.0)
						return p + (q - p) * 6.0 * tC;
					if (tC < 0.5)
						return q;
					if (tC < 2.0 / 3.0)
						return p + (q - p) * 6.0 * (2.0 / 3.0 - tC);
					return p;
				}
			}
		}

		public static Bitmap CreateThemedBitmapSource(Bitmap src, Color bgColor, bool isHighContrast) {
			unchecked {
				// The algorithm works on straight (not premultiplied) alpha
				var newImage = new WriteableBitmap(src.PixelSize, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Unpremul);
				using var buffer = newImage.Lock();
				src.CopyPixels(buffer);
				int rowSize = buffer.Size.Width * 4;
				var pixels = new byte[rowSize * buffer.Size.Height];
				for (int y = 0; y < buffer.Size.Height; y++)
					Marshal.Copy(buffer.Address + y * buffer.RowBytes, pixels, y * rowSize, rowSize);

				var bg = HslColor.FromColor(bgColor);
				int offs = 0;
				while (offs + 4 <= pixels.Length) {
					var hslColor = HslColor.FromColor(Color.FromRgb(pixels[offs + 2], pixels[offs + 1], pixels[offs]));
					double hue = hslColor.Hue;
					double saturation = hslColor.Saturation;
					double luminosity = hslColor.Luminosity;
					double n1 = Math.Abs(0.96470588235294119 - luminosity);
					double n2 = Math.Max(0.0, 1.0 - saturation * 4.0) * Math.Max(0.0, 1.0 - n1 * 4.0);
					double n3 = Math.Max(0.0, 1.0 - saturation * 4.0);
					luminosity = TransformLuminosity(hue, saturation, luminosity, bg.Luminosity);
					hue = hue * (1.0 - n3) + bg.Hue * n3;
					saturation = saturation * (1.0 - n2) + bg.Saturation * n2;
					if (isHighContrast)
						luminosity = ((luminosity <= 0.3) ? 0.0 : ((luminosity >= 0.7) ? 1.0 : ((luminosity - 0.3) / 0.4))) * (1.0 - saturation) + luminosity * saturation;
					var color = new HslColor(hue, saturation, luminosity, 1.0).ToColor();
					pixels[offs + 2] = color.R;
					pixels[offs + 1] = color.G;
					pixels[offs] = color.B;
					offs += 4;
				}

				for (int y = 0; y < buffer.Size.Height; y++)
					Marshal.Copy(pixels, y * rowSize, buffer.Address + y * buffer.RowBytes, rowSize);
				return newImage;
			}
		}

		static double TransformLuminosity(double hue, double sat, double lum, double bgLum) {
			unchecked {
				if (bgLum < 0.5) {
					if (lum >= 0.96470588235294119)
						return bgLum * (lum - 1.0) / -0.035294117647058809;
					double val = sat < 0.2 ? 1.0 :
								sat > 0.3 ? 0.0 :
								1.0 - (sat - 0.2) / 0.099999999999999978;
					double n1 = Math.Max(Math.Min(1.0, Math.Abs(hue - 37.0) / 20.0), val);
					double n2 = ((bgLum - 1.0) * 0.66 / 0.96470588235294119 + 1.0) * n1 + 0.66 * (1.0 - n1);
					return lum < 0.66 ?
							(n2 - 1.0) / 0.66 * lum + 1.0 :
							(n2 - bgLum) / -0.30470588235294116 * (lum - 0.96470588235294119) + bgLum;
				}
				else {
					return lum < 0.96470588235294119 ?
						lum * bgLum / 0.96470588235294119 :
						(1.0 - bgLum) * (lum - 1.0) / 0.035294117647058809 + 1.0;
				}
			}
		}
	}
}
