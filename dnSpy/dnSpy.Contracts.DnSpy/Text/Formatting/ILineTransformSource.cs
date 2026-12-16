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

using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Contracts.Text.Formatting {
	/// <summary>
	/// Gives the transforms of formatted lines
	/// </summary>
	public interface ILineTransformSource {
		/// <summary>
		/// Gets the transform of a line
		/// </summary>
		/// <param name="line">Line</param>
		/// <param name="yPosition">Y position of the line</param>
		/// <param name="placement">How the line is placed relative to <paramref name="yPosition"/></param>
		/// <returns></returns>
		LineTransform GetLineTransform(ITextViewLine line, double yPosition, ViewRelativePosition placement);
	}
}
