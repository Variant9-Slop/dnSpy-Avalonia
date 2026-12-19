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
using System.IO;
using Avalonia.Controls;
using dnSpy.AsmEditor.Properties;
using dnSpy.Contracts.App;
using dnSpy.Contracts.MVVM;

namespace dnSpy.AsmEditor.ViewHelpers {
	sealed class OpenFile : IOpenFile {
		readonly Window? ownerWindow;

		public OpenFile()
			: this(null) {
		}

		public OpenFile(Window? ownerWindow) => this.ownerWindow = ownerWindow;

		public byte[]? Open(string? filter) {
			var fileName = new PickFilename().GetFilename(null, null, filter ?? PickFilenameConstants.AnyFilenameFilter);
			if (string.IsNullOrEmpty(fileName))
				return null;

			try {
				return File.ReadAllBytes(fileName);
			}
			catch (Exception ex) {
				MsgBox.Instance.Show(string.Format(dnSpy_AsmEditor_Resources.Error_OpenFile, ex.Message), MsgBoxButton.OK, ownerWindow);
			}

			return null;
		}
	}
}
