//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

namespace Microsoft.VisualStudio.Language.Intellisense {
	/// <summary>
	/// Describes types of controls to be provided via <see cref="IUIElementProvider&lt;T,V&gt;"/>.
	/// </summary>
	public enum UIElementType {
		/// <summary>
		/// Small control representing the object in question.
		/// </summary>
		/// <remarks>Small controls will most likely be placed in a list alongside other small controls.</remarks>
		Small,

		/// <summary>
		/// Large control representing the object in question.
		/// </summary>
		/// <remarks>
		/// Large controls will most likely be displayed on their own and should present detailed information about the object in
		/// question.
		/// </remarks>
		Large,

		/// <summary>
		/// Control to be hosted in a tooltip representing the object in question.
		/// </summary>
		Tooltip
	}
}
