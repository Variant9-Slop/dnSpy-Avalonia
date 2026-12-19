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
using System.Runtime.InteropServices;
using Avalonia.Input;
using dnSpy.Contracts.App;

namespace dnSpy.AsmEditor.Commands {
	// This class helps copying non-serializable data within this process. The method body editor
	// uses classes that aren't easy to serialize.
	static class ClipboardDataHolder {
		// Contains the data in the clipboard. It's put there in an in-process format, which never leaves this
		// process, and the clipboard has a strong reference to it as long as our data is in the clipboard.
		static WeakReference weakRefData = new WeakReference(null);

		static DataFormat<T> GetDataFormat<T>() where T : class => DataFormat.CreateInProcessFormat<T>(typeof(T).FullName!);

		static bool IsInClipboard<T>() where T : class => DsClipboard.ContainsData(GetDataFormat<T>());

		public static void Add<T>(T data) where T : class {
			var dataTransfer = new DataTransfer();
			dataTransfer.Add(DataTransferItem.Create(GetDataFormat<T>(), data));
			try {
				DsClipboard.SetData(dataTransfer);
			}
			catch (ExternalException) {
				return;
			}
			weakRefData = new WeakReference(data);
		}

		public static T? TryGet<T>() where T : class {
			if (!IsInClipboard<T>())
				return null;
			return weakRefData.Target as T;
		}
	}
}
