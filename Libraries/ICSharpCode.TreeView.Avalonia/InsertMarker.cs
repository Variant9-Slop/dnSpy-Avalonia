// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using Avalonia.Controls.Primitives;

namespace ICSharpCode.TreeView
{
	/// <summary>
	/// The line that shows where dragged nodes would be inserted.
	/// </summary>
	public class InsertMarker : TemplatedControl
	{
		static InsertMarker()
		{
			IsHitTestVisibleProperty.OverrideDefaultValue<InsertMarker>(false);
		}
	}
}
