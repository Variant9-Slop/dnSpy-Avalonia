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
using System.Diagnostics.CodeAnalysis;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.DnSpy.Properties;

namespace dnSpy.Contracts.Documents.TreeView.Resources {
	/// <summary>
	/// Serialized image list streamer utilities
	/// </summary>
	public static class SerializedImageListStreamerUtilities {
		/// <summary>
		/// Gets the image data
		/// </summary>
		/// <param name="module">Module</param>
		/// <param name="typeName">Name of type</param>
		/// <param name="serializedData">Serialized data</param>
		/// <param name="imageData">Updated with image data</param>
		/// <returns></returns>
		public static bool GetImageData(ModuleDef? module, string typeName, byte[] serializedData, [NotNullWhen(true)] out byte[]? imageData) {
			imageData = null;
			if (!SerializedImageUtilities.CheckType(module, typeName, SystemWindowsFormsImageListStreamer))
				return false;

			imageData = SerializationUtilities.DeserializeToByteArray(serializedData, "System.Windows.Forms.ImageListStreamer", "Data");
			return imageData is not null;
		}

		static readonly AssemblyRef SystemWindowsForms = new AssemblyRefUser(new AssemblyNameInfo("System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"));
		static readonly TypeRef SystemWindowsFormsImageListStreamer = new TypeRefUser(null, "System.Windows.Forms", "ImageListStreamer", SystemWindowsForms);

		/// <summary>
		/// Serialize an image list
		/// </summary>
		/// <param name="opts">Options</param>
		/// <returns></returns>
		/// <exception cref="NotSupportedException">Always: image lists aren't supported</exception>
		public static ResourceElement Serialize(ImageListOptions opts) =>
			throw new NotSupportedException(ImageListsNotSupported);

		/// <summary>
		/// Checks whether the data can be updated
		/// </summary>
		/// <param name="module">Module</param>
		/// <param name="newResElem">New data</param>
		/// <returns></returns>
		public static string CheckCanUpdateData(ModuleDef? module, ResourceElement newResElem) {
			var binData = (BinaryResourceData)newResElem.ResourceData;
			if (!GetImageData(module, binData.TypeName, binData.Data, out var imageData))
				return dnSpy_Contracts_DnSpy_Resources.NewDataNotImageList;

			try {
				ReadImageData(imageData);
			}
			catch {
				return dnSpy_Contracts_DnSpy_Resources.NewDataNotImageList;
			}

			return string.Empty;
		}

		/// <summary>
		/// Reads an image list
		/// </summary>
		/// <param name="imageData">Serialized image list</param>
		/// <returns></returns>
		/// <exception cref="NotSupportedException">Always: image lists aren't supported</exception>
		public static ImageListOptions ReadImageData(byte[] imageData) =>
			throw new NotSupportedException(ImageListsNotSupported);

		// Reading and writing the serialized ImageListStreamer format needs WinForms' native image list
		// (comctl32), which isn't available on all platforms
		const string ImageListsNotSupported = "Image list resources aren't supported";
	}
}
