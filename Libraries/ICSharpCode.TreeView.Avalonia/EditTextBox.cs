// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Controls;

namespace ICSharpCode.TreeView
{
	public class EditTextBox : TextBox
	{
		public ISharpTreeViewItem Item { get; set; }

		public SharpTreeNode Node {
			get { return Item?.Node; }
		}

		protected override void OnLoaded(RoutedEventArgs e)
		{
			base.OnLoaded(e);
			Init();
		}

		void Init()
		{
			if (Node != null)
				Text = Node.LoadEditText();
			Focus();
			SelectAll();
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			// Enter and Escape end editing and continue to the tree view and its owner unhandled.
			if (e.Key == Key.Enter) {
				Commit();
			} else if (e.Key == Key.Escape) {
				if (Node != null)
					Node.IsEditing = false;
			} else {
				base.OnKeyDown(e);
				// The caret and deletion keys stay in the text box even where it can't move the caret
				// (e.g. Right at the end), so they don't reach the tree view's selection.
				if ((e.KeyModifiers & KeyModifiers.Alt) == 0) {
					switch (e.Key) {
					case Key.Left:
					case Key.Right:
					case Key.Up:
					case Key.Down:
					case Key.Home:
					case Key.End:
					case Key.PageUp:
					case Key.PageDown:
					case Key.Back:
					case Key.Delete:
						e.Handled = true;
						break;
					}
				}
			}
		}

		protected override void OnLostFocus(FocusChangedEventArgs e)
		{
			base.OnLostFocus(e);
			if (Node != null && Node.IsEditing) {
				Commit();
			}
		}

		bool committing;

		void Commit()
		{
			if (!committing) {
				committing = true;

				if (Node != null) {
					Node.IsEditing = false;
					if (!Node.SaveEditText(Text)) {
						(Item as InputElement)?.Focus();
					}
					Node.RaisePropertyChanged("Text");
				}

				//if (Node.SaveEditText(Text)) {
				//    Node.IsEditing = false;
				//    Node.RaisePropertyChanged("Text");
				//}
				//else {
				//    Init();
				//}

				committing = false;
			}
		}
	}
}
