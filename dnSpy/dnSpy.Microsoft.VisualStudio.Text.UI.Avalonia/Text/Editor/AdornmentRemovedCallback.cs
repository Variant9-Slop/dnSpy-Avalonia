//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using Avalonia.Controls;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Defines the behavior when a <see cref="Control"/> is removed from an <see cref="IAdornmentLayer"/>.
	/// </summary>
	/// <param name="tag">The tag associated with <paramref name="element"/>.</param>
	/// <param name="element">The <see cref="Control"/> removed from the view.</param>
	public delegate void AdornmentRemovedCallback(object tag, Control element);
}
