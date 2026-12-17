//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;

namespace Microsoft.VisualStudio.Language.Intellisense {
	/// <summary>
	/// Extends <see cref="IQuickInfoSession"/> with support for an interactive Quick Info content.
	/// </summary>
	public interface IQuickInfoSession2 : IQuickInfoSession {
		/// <summary>
		/// This <see cref="IQuickInfoSession"/> contains an interactive content.
		/// </summary>
		bool HasInteractiveContent { get; }
	}
}
