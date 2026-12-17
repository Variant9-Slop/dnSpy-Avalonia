//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

namespace Microsoft.VisualStudio.Language.Intellisense {
	/// <summary>
	/// Defines a custom IntelliSense presenter.
	/// </summary>
	public interface ICustomIntellisensePresenter : IIntellisensePresenter {
		/// <summary>
		/// Renders the IntelliSense session.
		/// </summary>
		void Render ( );
	}
}
