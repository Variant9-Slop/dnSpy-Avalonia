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

namespace dnSpy.Contracts.Documents.TreeView.Resources {
	/// <summary>
	/// Color depth of an image list. The values are the number of bits per pixel and equal the
	/// <c>System.Windows.Forms.ColorDepth</c> values.
	/// </summary>
	public enum ImageListColorDepth {
		/// <summary>4 bits per pixel</summary>
		Depth4Bit = 4,
		/// <summary>8 bits per pixel</summary>
		Depth8Bit = 8,
		/// <summary>16 bits per pixel</summary>
		Depth16Bit = 16,
		/// <summary>24 bits per pixel</summary>
		Depth24Bit = 24,
		/// <summary>32 bits per pixel</summary>
		Depth32Bit = 32,
	}
}
