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
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Manages the space reserved by <see cref="ISpaceReservationAgent"/>s around the text of an <see cref="IAvaloniaTextView"/>
	/// </summary>
	public interface ISpaceReservationManager {
		/// <summary>
		/// Creates an agent that shows <paramref name="content"/> in a popup. It must be added with <see cref="AddAgent(ISpaceReservationAgent)"/>.
		/// </summary>
		/// <param name="visualSpan">Span the popup is positioned relative to</param>
		/// <param name="style">Popup style</param>
		/// <param name="content">Content</param>
		/// <returns></returns>
		ISpaceReservationAgent CreatePopupAgent(ITrackingSpan visualSpan, PopupStyles style, Control content);

		/// <summary>
		/// Updates an agent created by <see cref="CreatePopupAgent(ITrackingSpan, PopupStyles, Control)"/>
		/// </summary>
		/// <param name="agent">Agent</param>
		/// <param name="visualSpan">New span</param>
		/// <param name="styles">New popup style</param>
		void UpdatePopupAgent(ISpaceReservationAgent agent, ITrackingSpan visualSpan, PopupStyles styles);

		/// <summary>
		/// Adds an agent
		/// </summary>
		/// <param name="agent">Agent</param>
		void AddAgent(ISpaceReservationAgent agent);

		/// <summary>
		/// Removes an agent. Returns false if it wasn't added.
		/// </summary>
		/// <param name="agent">Agent</param>
		/// <returns></returns>
		bool RemoveAgent(ISpaceReservationAgent agent);

		/// <summary>
		/// Gets all agents
		/// </summary>
		ReadOnlyCollection<ISpaceReservationAgent> Agents { get; }

		/// <summary>
		/// true if the mouse is over any agent's content
		/// </summary>
		bool IsMouseOver { get; }

		/// <summary>
		/// true if any agent's content has keyboard focus
		/// </summary>
		bool HasAggregateFocus { get; }

		/// <summary>
		/// Raised when an agent has been added or removed
		/// </summary>
		event EventHandler<SpaceReservationAgentChangedEventArgs> AgentChanged;

		/// <summary>
		/// Raised when the agents have lost keyboard focus
		/// </summary>
		event EventHandler LostAggregateFocus;

		/// <summary>
		/// Raised when an agent has got keyboard focus
		/// </summary>
		event EventHandler GotAggregateFocus;
	}
}
