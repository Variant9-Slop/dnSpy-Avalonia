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

namespace dnSpy.Contracts.Images {
	/// <summary>
	/// Image source info
	/// </summary>
	public struct ImageSourceInfo {
		/// <summary>
		/// Any size
		/// </summary>
		public static readonly Size AnySize = new Size(0, 0);

		/// <summary>
		/// URI of image, eg. <c>avares://dnSpy.Images/Images/Add.16.16.png</c>
		/// </summary>
		public string Uri { get; set; }

		/// <summary>
		/// Size of image in pixels or <see cref="AnySize"/>
		/// </summary>
		public Size Size { get; set; }
	}
}
