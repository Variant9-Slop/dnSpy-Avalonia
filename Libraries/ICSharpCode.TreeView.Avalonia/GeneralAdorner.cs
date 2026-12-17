// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace ICSharpCode.TreeView
{
	/// <summary>
	/// Hosts <see cref="Decorator.Child"/> in an <see cref="AdornerLayer"/> over the adorned element.
	/// It covers the adorned element's bounds without clipping its child.
	/// </summary>
	public class GeneralAdorner : Decorator
	{
		static GeneralAdorner()
		{
			IsHitTestVisibleProperty.OverrideDefaultValue<GeneralAdorner>(false);
		}

		public GeneralAdorner(Visual target)
		{
			AdornerLayer.SetAdornedElement(this, target);
			AdornerLayer.SetIsClipEnabled(this, false);
		}
	}
}
