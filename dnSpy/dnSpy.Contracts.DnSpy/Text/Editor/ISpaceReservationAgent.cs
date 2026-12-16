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

using System;
using Avalonia.Media;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Shows something (eg. a popup) in the space reserved by an <see cref="ISpaceReservationManager"/>
	/// </summary>
	public interface ISpaceReservationAgent {
		/// <summary>
		/// Positions and shows the content. Returns the space it uses or null if it can't be shown, in which
		/// case it's removed from its manager.
		/// </summary>
		/// <param name="reservedSpace">Space already used by other agents</param>
		/// <returns></returns>
		Geometry? PositionAndDisplay(Geometry reservedSpace);

		/// <summary>
		/// Hides the content
		/// </summary>
		void Hide();

		/// <summary>
		/// true if the mouse is over the content
		/// </summary>
		bool IsMouseOver { get; }

		/// <summary>
		/// true if the content has keyboard focus
		/// </summary>
		bool HasFocus { get; }

		/// <summary>
		/// Raised when the content has lost keyboard focus
		/// </summary>
		event EventHandler LostFocus;

		/// <summary>
		/// Raised when the content has got keyboard focus
		/// </summary>
		event EventHandler GotFocus;
	}
}
