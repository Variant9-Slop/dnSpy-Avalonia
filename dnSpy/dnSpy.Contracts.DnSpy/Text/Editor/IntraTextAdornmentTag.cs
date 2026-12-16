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
using Avalonia.Controls;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// A tag that shows a control inside the text
	/// </summary>
	public class IntraTextAdornmentTag : ITag {
		/// <summary>
		/// Gets the adornment
		/// </summary>
		public Control Adornment { get; }

		/// <summary>
		/// Gets the callback that is called when the adornment is removed or null
		/// </summary>
		public AdornmentRemovedCallback? RemovalCallback { get; }

		/// <summary>
		/// Gets the space above the text or null to use the default value
		/// </summary>
		public double? TopSpace { get; }

		/// <summary>
		/// Gets the baseline or null to use the default value
		/// </summary>
		public double? Baseline { get; }

		/// <summary>
		/// Gets the text height or null to use the default value
		/// </summary>
		public double? TextHeight { get; }

		/// <summary>
		/// Gets the space below the text or null to use the default value
		/// </summary>
		public double? BottomSpace { get; }

		/// <summary>
		/// Gets the affinity of the adornment or null to use the default value
		/// </summary>
		public PositionAffinity? Affinity { get; }

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="adornment">Adornment</param>
		/// <param name="removalCallback">Called when the adornment is removed or null</param>
		/// <param name="topSpace">Space above the text or null</param>
		/// <param name="baseline">Baseline or null</param>
		/// <param name="textHeight">Text height or null</param>
		/// <param name="bottomSpace">Space below the text or null</param>
		/// <param name="affinity">Affinity or null</param>
		public IntraTextAdornmentTag(Control adornment, AdornmentRemovedCallback? removalCallback, double? topSpace, double? baseline, double? textHeight, double? bottomSpace, PositionAffinity? affinity) {
			Adornment = adornment ?? throw new ArgumentNullException(nameof(adornment));
			RemovalCallback = removalCallback;
			TopSpace = topSpace;
			Baseline = baseline;
			TextHeight = textHeight;
			BottomSpace = bottomSpace;
			Affinity = affinity;
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="adornment">Adornment</param>
		/// <param name="removalCallback">Called when the adornment is removed or null</param>
		/// <param name="affinity">Affinity or null</param>
		public IntraTextAdornmentTag(Control adornment, AdornmentRemovedCallback? removalCallback, PositionAffinity? affinity)
			: this(adornment, removalCallback, null, null, null, null, affinity) {
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="adornment">Adornment</param>
		/// <param name="removalCallback">Called when the adornment is removed or null</param>
		public IntraTextAdornmentTag(Control adornment, AdornmentRemovedCallback? removalCallback)
			: this(adornment, removalCallback, null, null, null, null, null) {
		}
	}
}
