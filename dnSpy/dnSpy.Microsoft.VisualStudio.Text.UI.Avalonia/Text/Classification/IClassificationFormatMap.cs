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
using Microsoft.VisualStudio.Text.Formatting;

namespace Microsoft.VisualStudio.Text.Classification {
	/// <summary>
	/// Maps classification types to the text properties used to format text of that classification
	/// </summary>
	public interface IClassificationFormatMap {
		/// <summary>
		/// Gets the text properties of a classification type, merged with the properties of its base types and
		/// <see cref="DefaultTextProperties"/>
		/// </summary>
		/// <param name="classificationType">Classification type</param>
		/// <returns></returns>
		TextFormattingRunProperties GetTextProperties(IClassificationType classificationType);

		/// <summary>
		/// Gets the text properties defined by the classification type itself, without the properties it inherits
		/// </summary>
		/// <param name="classificationType">Classification type</param>
		/// <returns></returns>
		TextFormattingRunProperties GetExplicitTextProperties(IClassificationType classificationType);

		/// <summary>
		/// Gets the key of the classification type's properties in the <see cref="IEditorFormatMap"/>
		/// </summary>
		/// <param name="classificationType">Classification type</param>
		/// <returns></returns>
		string GetEditorFormatMapKey(IClassificationType classificationType);

		/// <summary>
		/// Adds explicit text properties for a classification type, with the lowest priority
		/// </summary>
		/// <param name="classificationType">Classification type</param>
		/// <param name="properties">Text properties</param>
		void AddExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties);

		/// <summary>
		/// Adds explicit text properties for a classification type, with a priority just above <paramref name="priority"/>
		/// </summary>
		/// <param name="classificationType">Classification type</param>
		/// <param name="properties">Text properties</param>
		/// <param name="priority">Classification type whose priority is just below the added one</param>
		void AddExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties, IClassificationType priority);

		/// <summary>
		/// Sets the text properties of a classification type
		/// </summary>
		/// <param name="classificationType">Classification type</param>
		/// <param name="properties">Text properties</param>
		void SetTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties);

		/// <summary>
		/// Sets the explicit text properties of a classification type
		/// </summary>
		/// <param name="classificationType">Classification type</param>
		/// <param name="properties">Text properties</param>
		void SetExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties);

		/// <summary>
		/// Swaps the priorities of two classification types
		/// </summary>
		/// <param name="firstType">First classification type</param>
		/// <param name="secondType">Second classification type</param>
		void SwapPriorities(IClassificationType firstType, IClassificationType secondType);

		/// <summary>
		/// Gets the classification types, lowest priority first
		/// </summary>
		ReadOnlyCollection<IClassificationType> CurrentPriorityOrder { get; }

		/// <summary>
		/// Gets or sets the default text properties, the base of every classification type's properties
		/// </summary>
		TextFormattingRunProperties DefaultTextProperties { get; set; }

		/// <summary>
		/// Raised when any text properties change
		/// </summary>
		event EventHandler<EventArgs> ClassificationFormatMappingChanged;

		/// <summary>
		/// Starts a batch update: <see cref="ClassificationFormatMappingChanged"/> is raised once, when <see cref="EndBatchUpdate"/> is called
		/// </summary>
		void BeginBatchUpdate();

		/// <summary>
		/// Ends a batch update started by <see cref="BeginBatchUpdate"/>
		/// </summary>
		void EndBatchUpdate();

		/// <summary>
		/// true if a batch update is in progress
		/// </summary>
		bool IsInBatchUpdate { get; }
	}
}
