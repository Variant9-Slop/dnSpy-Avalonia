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

namespace dnSpy.Text.Formatting {
	/// <summary>
	/// Wrap opportunities in addition to the text formatter's. The formatter follows the current Unicode line breaking rules,
	/// which keep code without spaces together (eg. <c>a.Method(b).Method(c)</c>); code also wraps before an opening bracket,
	/// after a closing bracket and at a few other symbols.
	/// </summary>
	static class WordWrapUtilities {
		// Ideographic text can wrap at almost every character, which the formatter does
		const char FirstIdeographicCharacter = '\u2E80';

		public static bool CanWrapBetween(char prev, char next) {
			switch (next) {
			case '(':
			case '[':
			case '{':
				return IsWordCharacter(prev) || prev == '%';
			case '\\':
			case '$':
			case '+':
				return IsWordCharacter(prev) || ",./:;)]}\\$+".Contains(prev);
			case '%':
				return (IsWordCharacter(prev) && !char.IsDigit(prev)) || ",./:;\\$+".Contains(prev);
			default:
				return prev is ')' or ']' or '%' && IsWordCharacter(next);
			}
		}

		/// <summary>
		/// Returns true if the formatter can wrap between the characters even if the text before them fits on a line
		/// </summary>
		/// <param name="prev">Previous character, or 0 if it's an adornment</param>
		/// <param name="next">Next character, or 0 if it's an adornment</param>
		/// <returns></returns>
		public static bool CanFormatterWrapBetween(char prev, char next) {
			if (char.IsWhiteSpace(prev) || prev == '\0' || next == '\0')
				return true;
			if (next >= FirstIdeographicCharacter || next == '\u2014')
				return !"([{\\$+\"'".Contains(prev);
			bool isPrefix = "([{\\$+%".Contains(next);
			if ("!/?}|-\u2013\u2014\u2026".Contains(prev) || prev >= FirstIdeographicCharacter)
				return isPrefix || (IsWordCharacter(next) && !(prev == '-' && char.IsDigit(next)));
			return isPrefix && ",.:;)]%\\$+".Contains(prev);
		}

		static bool IsWordCharacter(char c) =>
			c < FirstIdeographicCharacter && (char.IsLetterOrDigit(c) || "#&*<=>@^_`~".Contains(c));
	}
}
