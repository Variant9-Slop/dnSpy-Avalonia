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

using Avalonia.Controls;
using dnlib.DotNet;
using dnSpy.AsmEditor.Properties;
using dnSpy.Contracts.App;
using dnSpy.Contracts.MVVM;

namespace dnSpy.AsmEditor.ViewHelpers {
	sealed class OpenPublicKeyFile : IOpenPublicKeyFile {
		readonly Window? ownerWindow;

		public OpenPublicKeyFile()
			: this(null) {
		}

		public OpenPublicKeyFile(Window? ownerWindow) => this.ownerWindow = ownerWindow;

		public PublicKey? Open() {
			var fileName = new PickFilename().GetFilename(null, null, PickFilenameConstants.StrongNameKeyFilter);
			if (string.IsNullOrEmpty(fileName))
				return null;

			try {
				var snk = new StrongNameKey(fileName);
				return new PublicKey(snk.PublicKey);
			}
			catch {
			}

			try {
				var snk = new StrongNamePublicKey(fileName);
				return new PublicKey(snk.CreatePublicKey());
			}
			catch {
			}

			MsgBox.Instance.Show(string.Format(dnSpy_AsmEditor_Resources.Error_NotSNKFile, fileName), MsgBoxButton.OK, ownerWindow);
			return null;
		}
	}
}
