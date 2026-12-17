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

namespace Microsoft.VisualStudio.Text.Classification {
	/// <summary>
	/// Gets <see cref="IClassificationFormatMap"/>s. This is a MEF component part, import it.
	/// </summary>
	public interface IClassificationFormatMapService {
		/// <summary>
		/// Gets the classification format map of a text view. It follows the view's appearance category option.
		/// </summary>
		/// <param name="textView">Text view</param>
		/// <returns></returns>
		IClassificationFormatMap GetClassificationFormatMap(ITextView textView);

		/// <summary>
		/// Gets the classification format map of an appearance category
		/// </summary>
		/// <param name="category">Appearance category</param>
		/// <returns></returns>
		IClassificationFormatMap GetClassificationFormatMap(string category);
	}
}
