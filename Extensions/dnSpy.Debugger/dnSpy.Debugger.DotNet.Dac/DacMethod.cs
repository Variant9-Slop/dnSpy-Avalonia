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

namespace dnSpy.Debugger.DotNet.Dac {
	/// <summary>
	/// A managed method
	/// </summary>
	public sealed class DacMethod {
		/// <summary>
		/// The method's full signature as the DAC formats it, e.g. <c>System.String.Concat(System.String, System.String)</c>
		/// </summary>
		public string Signature { get; }

		internal DacMethod(string signature) => Signature = signature;
	}
}
