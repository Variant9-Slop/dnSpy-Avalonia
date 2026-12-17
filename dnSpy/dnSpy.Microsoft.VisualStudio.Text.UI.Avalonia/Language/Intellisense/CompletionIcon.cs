//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;
using Avalonia.Media;

namespace Microsoft.VisualStudio.Language.Intellisense {
	/// <summary>
	/// Represents an icon used in the completion.
	/// </summary>
	public class CompletionIcon : IComparable<CompletionIcon> {
		/// <summary>
		/// Gets or sets the icon.
		/// </summary>
		public virtual IImage IconSource { get; set; }

		/// <summary>
		/// Gets or sets the automation name for the icon.
		/// </summary>
		public virtual string AutomationName { get; set; }

		/// <summary>
		/// Gets or sets the automation id for the icon.
		/// </summary>
		public virtual string AutomationId { get; set; }

		/// <summary>
		/// Gets or sets the display position of the icon.
		/// </summary>
		public virtual int Position { get; set; }

		/// <summary>
		/// Initializes a new instance of <see cref="CompletionIcon"/>.
		/// </summary>
		public CompletionIcon() {
		}

		/// <summary>
		/// Initializes a new instance of <see cref="CompletionIcon"/> with the given image, automation values, and position.
		/// </summary>
		/// <param name="imageSource">The icon to describe the completion item.</param>
		/// <param name="automationName">The automation name for the icon.</param>
		/// <param name="automationId">The automation id for the icon.</param>
		/// <param name="position">The display position of the icon. If no value is provided this will be zero.</param>
		public CompletionIcon(IImage imageSource, string automationName, string automationId, int position=0) {
			this.IconSource = imageSource ?? throw new ArgumentNullException(nameof(imageSource));
			this.AutomationName = automationName;
			this.AutomationId = automationId;
			this.Position = position;
		}

		/// <summary>
		/// Compares the icons by <see cref="Position"/>, then by <see cref="AutomationName"/> if both have one.
		/// </summary>
		/// <param name="obj">The other icon.</param>
		/// <returns></returns>
		public int CompareTo(CompletionIcon obj) {
			// Sort CompletionIcons by position.
			int x = this.Position.CompareTo(obj.Position);

			if (x == 0 && this.AutomationName != null && obj.AutomationName != null) {
				x = string.Compare(this.AutomationName, obj.AutomationName, StringComparison.Ordinal);
			}

			return x;
		}
	}
}
