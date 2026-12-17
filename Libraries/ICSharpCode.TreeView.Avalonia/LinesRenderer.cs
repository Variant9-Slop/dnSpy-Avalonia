// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace ICSharpCode.TreeView
{
	public class LinesRenderer : Control
	{
		static LinesRenderer()
		{
			AffectsRender<LinesRenderer>(StrokeProperty);
		}

		ImmutablePen pen;

		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
		{
			base.OnPropertyChanged(change);
			if (change.Property == StrokeProperty)
				pen = null;
		}

		public static readonly StyledProperty<IBrush> StrokeProperty =
			AvaloniaProperty.Register<LinesRenderer, IBrush>(nameof(Stroke), Brushes.LightGray);

		/// <summary>
		/// Gets or sets the brush of the tree lines.
		/// </summary>
		public IBrush Stroke
		{
			get { return GetValue(StrokeProperty); }
			set { SetValue(StrokeProperty, value); }
		}

		SharpTreeNodeView NodeView
		{
			get { return TemplatedParent as SharpTreeNodeView; }
		}

		public override void Render(DrawingContext dc)
		{
			if (NodeView?.Node == null || NodeView.ParentTreeView == null) {
				// The row's container isn't bound to a node (yet)
				return;
			}

			pen ??= new ImmutablePen(Stroke?.ToImmutable(), 1);
			var height = Bounds.Height;
			var indent = NodeView.CalculateIndent(NodeView.Node);
			var p = new Point(indent + 4.5, 0);

			if (!NodeView.Node.IsRoot || NodeView.ParentTreeView.ShowRootExpander) {
				dc.DrawLine(pen, new Point(p.X, height / 2), new Point(p.X + 10, height / 2));
			}

			if (NodeView.Node.IsRoot) return;

			if (NodeView.Node.IsLast) {
				dc.DrawLine(pen, p, new Point(p.X, height / 2));
			}
			else {
				dc.DrawLine(pen, p, new Point(p.X, height));
			}

			var current = NodeView.Node;
			while (true) {
				p = p.WithX(p.X - 19);
				current = current.Parent;
				if (p.X < 0) break;
				if (!current.IsLast) {
					dc.DrawLine(pen, p, new Point(p.X, height));
				}
			}
		}
	}
}
