//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;
using System.Collections.ObjectModel;

namespace Microsoft.VisualStudio.Text.Classification {
	/// <summary>
	/// Provides information for the TagsChanged event.
	/// Returns the span of changed tags as a mapping span.
	/// </summary>
	public class FormatItemsEventArgs : EventArgs {
		/// <summary>
		/// Gets the formatting items that have changed.
		/// </summary>
		public ReadOnlyCollection<string> ChangedItems { get; private set; }

		/// <summary>
		/// Initializes a new instance of a <see cref="FormatItemsEventArgs"/>.
		/// </summary>
		/// <param name="items">A collection of the items that have changed.</param>
		/// <exception cref="ArgumentNullException"><paramref name="items"/> is null.</exception>
		public FormatItemsEventArgs(ReadOnlyCollection<string> items) {
			if (items == null)
				throw new ArgumentNullException(nameof(items));

			ChangedItems = items;
		}
	}
}
