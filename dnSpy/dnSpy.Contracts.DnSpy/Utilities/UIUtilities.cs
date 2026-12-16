/*
    Copyright (C) 2014-2019 de4dot@gmail.com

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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using dnSpy.Contracts.Text;

namespace dnSpy.Contracts.Utilities {
	/// <summary>
	/// UI utilities
	/// </summary>
	public static class UIUtilities {
		/// <summary>
		/// Gets the parent
		/// </summary>
		/// <param name="depo">Object</param>
		/// <returns></returns>
		public static Visual? GetParent(Visual depo) => depo.GetVisualParent();

		static T? GetItem<T>(Visual view, object? o) where T : class {
			var depo = o as Visual;
			while (depo is not null && !(depo is T) && depo != view)
				depo = GetParent(depo);
			return depo as T;
		}

		/// <summary>
		/// Checks if a left double click (<see cref="InputElement.DoubleTappedEvent"/>, which is only raised
		/// for the left button) was on a <typeparamref name="T"/> inside <paramref name="view"/>
		/// </summary>
		/// <typeparam name="T">Type of element</typeparam>
		/// <param name="view">View</param>
		/// <param name="e">Event args</param>
		/// <returns></returns>
		public static bool IsLeftDoubleClick<T>(Visual view, TappedEventArgs e) where T : class =>
			GetItem<T>(view, e.Source) is not null;

		/// <summary>
		/// Escapes text for <see cref="MenuItem"/> headers
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string EscapeMenuItemHeader(string s) => NameUtilities.CleanName(s).Replace("_", "__");

		/// <summary>
		/// Truncates the string after <paramref name="length"/> characters and adds an elipsis at the end.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="length"></param>
		/// <returns></returns>
		public static string TruncateWithElipsis(string s, int length = 50) => (s.Length > length ? s.Substring(0, length) + "..." : s);

		/// <summary>
		/// Gives a <see cref="SelectingItemsControl"/> focus
		/// </summary>
		/// <param name="selector"></param>
		public static void FocusSelector(SelectingItemsControl selector) {
			if (!IsVisible(selector))
				new IsVisibleHelper(selector, () => FocusSelectorInternal(selector));
			else
				FocusSelectorInternal(selector);
		}

		static void FocusSelectorInternal(SelectingItemsControl selector) {
			bool focused = false;
			var item = selector.SelectedItem as IInputElement;
			if (item is null && selector.SelectedItem is not null)
				item = selector.ContainerFromItem(selector.SelectedItem) as IInputElement;
			if (item is not null)
				focused = item.Focus();
			if (!focused) {
				selector.Focus();
				// Needed by eg. locals window. We have to wait until the item is visible.
				if (item is InputElement ui && !IsVisible(ui))
					new IsVisibleHelper(ui, () => ui.Focus());
			}
		}

		// Visible and shown: the element and its ancestors are visible, and it's in a window or popup
		static bool IsVisible(Visual visual) => visual.IsEffectivelyVisible && TopLevel.GetTopLevel(visual) is not null;

		// Calls an action after the first layout pass that ends with the element visible
		sealed class IsVisibleHelper {
			readonly Layoutable element;
			readonly Action action;

			public IsVisibleHelper(Layoutable element, Action action) {
				this.element = element;
				this.action = action;
				element.LayoutUpdated += Element_LayoutUpdated;
			}

			void Element_LayoutUpdated(object? sender, EventArgs e) {
				if (!IsVisible(element))
					return;
				element.LayoutUpdated -= Element_LayoutUpdated;
				action();
			}
		}

		/// <summary>
		/// Focuses <paramref name="element"/>
		/// </summary>
		/// <param name="element">Element to focus</param>
		/// <param name="calledAfterFocus">Delegate that gets called once the element has gotten focus. Can be null.</param>
		public static void Focus(IInputElement? element, Action? calledAfterFocus = null) {
			var uiElem = element as InputElement;
			var fwkElem = element as Control;
			if (uiElem is null || (fwkElem is not null && fwkElem.IsLoaded && IsVisible(fwkElem)) || (fwkElem is null && IsVisible(uiElem))) {
				element?.Focus();
				calledAfterFocus?.Invoke();
				return;
			}

			new FocusHelper(uiElem, calledAfterFocus);
		}

		sealed class FocusHelper {
			readonly Action? calledAfterFocus;
			readonly InputElement element;

			public FocusHelper(InputElement element, Action? calledAfterFocus) {
				this.element = element;
				var fwkElem = element as Control;
				this.calledAfterFocus = calledAfterFocus;
				if (fwkElem is null || fwkElem.IsLoaded)
					new IsVisibleHelper(element, Focus);
				else
					fwkElem.Loaded += FrameworkElement_Loaded;
			}

			void FrameworkElement_Loaded(object? sender, RoutedEventArgs e) {
				if (sender != element)
					return;
				var fwkElem = (Control)element;
				fwkElem.Loaded -= FrameworkElement_Loaded;
				Focus();
			}

			void Focus() {
				element.Focus();
				calledAfterFocus?.Invoke();
			}
		}
	}
}
