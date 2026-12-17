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

using System;
using System.IO;
using System.Text;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace WpfIconsToAvalonia {
	/// <summary>
	/// Converts WPF vector icons to Avalonia XAML files, see <see cref="WpfIconConverter"/>
	/// </summary>
	public sealed class WpfIconsToAvalonia : Task {
		const string ErrorCode = "DSIMG001";

#pragma warning disable CS8618 // Non-nullable field is uninitialized.
		/// <summary>
		/// WPF icon files. Each item's <c>Link</c> metadata is its output path relative to <see cref="OutputDirectory"/>.
		/// </summary>
		[Required]
		public ITaskItem[] Icons { get; set; }

		[Required]
		public string OutputDirectory { get; set; }
#pragma warning restore CS8618 // Non-nullable field is uninitialized.

		public override bool Execute() {
			var encoding = new UTF8Encoding(false);
			foreach (var icon in Icons) {
				var inputPath = icon.GetMetadata("FullPath");
				var link = icon.GetMetadata("Link");
				if (link.Length == 0) {
					Log.LogError(null, ErrorCode, null, inputPath, 0, 0, 0, 0, "The icon item has no Link metadata");
					continue;
				}
				string avaloniaXaml;
				try {
					avaloniaXaml = WpfIconConverter.Convert(File.ReadAllText(inputPath), Path.GetFileName(inputPath));
				}
				catch (WpfIconConversionException ex) {
					Log.LogError(null, ErrorCode, null, inputPath, ex.Line, ex.Column, 0, 0, "Can't convert the WPF icon: " + ex.Message);
					continue;
				}
				// Link is a relative path written with either separator
				var outputPath = Path.Combine(OutputDirectory, link.Replace('\\', '/').Replace('/', Path.DirectorySeparatorChar));
				Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
				File.WriteAllText(outputPath, avaloniaXaml, encoding);
			}
			return !Log.HasLoggedErrors;
		}
	}
}
