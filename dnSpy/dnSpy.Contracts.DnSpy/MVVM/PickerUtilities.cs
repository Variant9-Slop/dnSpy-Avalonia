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
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using dnSpy.Contracts.Controls;

namespace dnSpy.Contracts.MVVM {
	/// <summary>
	/// Helpers shared by the file and folder pickers
	/// </summary>
	static class PickerUtilities {
		/// <summary>
		/// Gets the storage provider of the window that owns the picker: the active window, else the main window
		/// </summary>
		/// <returns></returns>
		public static IStorageProvider GetStorageProvider() =>
			ModalLoop.GetOwner(null)?.StorageProvider ?? throw new InvalidOperationException("There's no window to show the picker on");

		/// <summary>
		/// Converts a filter in the <c>"Description|*.ext1;*.ext2|Description|*.*"</c> format to file types, in the
		/// same order, so the first one is selected
		/// </summary>
		/// <param name="filter">Filter</param>
		/// <returns></returns>
		public static IReadOnlyList<FilePickerFileType> GetFileTypes(string filter) {
			var parts = filter.Split('|');
			if (parts.Length % 2 != 0)
				throw new ArgumentException("Invalid filter: " + filter, nameof(filter));
			var fileTypes = new FilePickerFileType[parts.Length / 2];
			for (int i = 0; i < fileTypes.Length; i++) {
				var patterns = parts[i * 2 + 1].Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
				for (int j = 0; j < patterns.Length; j++) {
					// "*.*" matches all files on Windows, but only names with a period in glob patterns
					if (patterns[j] == "*.*")
						patterns[j] = "*";
				}
				fileTypes[i] = new FilePickerFileType(parts[i * 2]) { Patterns = patterns };
			}
			return fileTypes;
		}

		/// <summary>
		/// Gets a folder to start in, or null if it doesn't exist
		/// </summary>
		/// <param name="storageProvider">Storage provider</param>
		/// <param name="path">Path of the folder</param>
		/// <returns></returns>
		public static async Task<IStorageFolder?> TryGetFolderAsync(IStorageProvider storageProvider, string? path) {
			if (string.IsNullOrEmpty(path))
				return null;
			try {
				return await storageProvider.TryGetFolderFromPathAsync(Path.GetFullPath(path));
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) {
				return null;
			}
		}
	}
}
