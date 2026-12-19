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
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Styling;
using dnSpy.AsmEditor.Converters;
using dnSpy.Contracts.MVVM;

namespace dnSpy.AsmEditor.MethodBody {
	sealed class InstructionOperandControl : ContentControl {
		public static readonly StyledProperty<InstructionOperandVM?> InstructionOperandVMProperty =
			AvaloniaProperty.Register<InstructionOperandControl, InstructionOperandVM?>(nameof(InstructionOperandVM));
		public static readonly StyledProperty<ControlTheme?> TextBoxStyleProperty =
			AvaloniaProperty.Register<InstructionOperandControl, ControlTheme?>(nameof(TextBoxStyle));
		public static readonly StyledProperty<ControlTheme?> ComboBoxStyleProperty =
			AvaloniaProperty.Register<InstructionOperandControl, ControlTheme?>(nameof(ComboBoxStyle));
		public static readonly StyledProperty<IDataTemplate?> ComboBoxItemTemplateProperty =
			AvaloniaProperty.Register<InstructionOperandControl, IDataTemplate?>(nameof(ComboBoxItemTemplate));
		public static readonly StyledProperty<IDataTemplate?> ComboBoxSelectionBoxItemTemplateProperty =
			AvaloniaProperty.Register<InstructionOperandControl, IDataTemplate?>(nameof(ComboBoxSelectionBoxItemTemplate));
		public static readonly StyledProperty<ControlTheme?> ButtonStyleProperty =
			AvaloniaProperty.Register<InstructionOperandControl, ControlTheme?>(nameof(ButtonStyle));
		public static readonly StyledProperty<ICommand?> ButtonCommandProperty =
			AvaloniaProperty.Register<InstructionOperandControl, ICommand?>(nameof(ButtonCommand));

		public InstructionOperandVM? InstructionOperandVM {
			get => GetValue(InstructionOperandVMProperty);
			set => SetValue(InstructionOperandVMProperty, value);
		}

		public ControlTheme? TextBoxStyle {
			get => GetValue(TextBoxStyleProperty);
			set => SetValue(TextBoxStyleProperty, value);
		}

		public ControlTheme? ComboBoxStyle {
			get => GetValue(ComboBoxStyleProperty);
			set => SetValue(ComboBoxStyleProperty, value);
		}

		public IDataTemplate? ComboBoxItemTemplate {
			get => GetValue(ComboBoxItemTemplateProperty);
			set => SetValue(ComboBoxItemTemplateProperty, value);
		}

		public IDataTemplate? ComboBoxSelectionBoxItemTemplate {
			get => GetValue(ComboBoxSelectionBoxItemTemplateProperty);
			set => SetValue(ComboBoxSelectionBoxItemTemplateProperty, value);
		}

		public ControlTheme? ButtonStyle {
			get => GetValue(ButtonStyleProperty);
			set => SetValue(ButtonStyleProperty, value);
		}

		public ICommand? ButtonCommand {
			get => GetValue(ButtonCommandProperty);
			set => SetValue(ButtonCommandProperty, value);
		}

		protected override Type StyleKeyOverride => typeof(ContentControl);

		static InstructionOperandControl() =>
			InstructionOperandVMProperty.Changed.AddClassHandler<InstructionOperandControl>((self, e) =>
				self.OnInstructionOperandVMChanged((InstructionOperandVM?)e.OldValue, (InstructionOperandVM?)e.NewValue));

		void OnInstructionOperandVMChanged(InstructionOperandVM? oldValue, InstructionOperandVM? newValue) {
			if (oldValue is not null)
				oldValue.PropertyChanged -= instructionOperandVM_PropertyChanged;
			if (newValue is not null) {
				newValue.PropertyChanged += instructionOperandVM_PropertyChanged;
				InitializeOperandType(newValue);
			}
			UpdateButtonErrors();
		}

		void instructionOperandVM_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
			if (e.PropertyName == nameof(MethodBody.InstructionOperandVM.InstructionOperandType))
				InitializeOperandType((InstructionOperandVM)sender!);
			else if (e.PropertyName == nameof(MethodBody.InstructionOperandVM.Other))
				UpdateButtonErrors();
		}

		// The bindings of the current editor. A replaced editor's bindings are disposed so that it doesn't stay referenced
		// by this control and its view model bindings stop.
		readonly List<IDisposable> editorBindings = new List<IDisposable>();

		void ClearEditor() {
			Content = null;
			for (int i = editorBindings.Count - 1; i >= 0; i--)
				editorBindings[i].Dispose();
			editorBindings.Clear();
		}

		// A button's content isn't validated by its binding, so the operand's error is shown on the button here
		void UpdateButtonErrors() {
			if (Content is not FastClickButton button)
				return;
			var errors = (InstructionOperandVM as INotifyDataErrorInfo)?.GetErrors(nameof(MethodBody.InstructionOperandVM.Other)).Cast<object>().ToArray();
			DataValidationErrors.SetErrors(button, errors?.Length > 0 ? errors : null);
		}

		void InitializeOperandType(InstructionOperandVM instructionOperandVM) {
			switch (instructionOperandVM.InstructionOperandType) {
			case InstructionOperandType.None:
				ClearEditor();
				break;

			case InstructionOperandType.SByte:
			case InstructionOperandType.Byte:
			case InstructionOperandType.Int32:
			case InstructionOperandType.Int64:
			case InstructionOperandType.Single:
			case InstructionOperandType.Double:
			case InstructionOperandType.String:
				// Don't cache the TextBox as a field in this class. The error border disappears when
				// switching from a textbox opcode to a non-textbox opcode and back to the textbox
				// again. Only solution seems to be to create a new textbox.
				var textBox = Content as TextBox;
				if (textBox is null) {
					ClearEditor();
					textBox = new TextBox();
					editorBindings.Add(textBox.Bind(TextBox.TextProperty, CompiledBinding.Create<InstructionOperandControl, string?>(a => a.InstructionOperandVM!.Text!.StringValue, source: this)));
					editorBindings.Add(textBox.Bind(ThemeProperty, this.GetObservable(TextBoxStyleProperty)));
					Content = textBox;
				}
				break;

			case InstructionOperandType.Field:
			case InstructionOperandType.Method:
			case InstructionOperandType.Token:
			case InstructionOperandType.Type:
			case InstructionOperandType.MethodSig:
			case InstructionOperandType.SwitchTargets:
				var button = Content as FastClickButton;
				if (button is null) {
					ClearEditor();
					button = new FastClickButton();
					editorBindings.Add(button.Bind(ContentProperty, CompiledBinding.Create<InstructionOperandControl, object?>(a => a.InstructionOperandVM!.Other, source: this, converter: CilObjectConverter.Instance, mode: BindingMode.OneWay)));
					editorBindings.Add(button.Bind(ThemeProperty, this.GetObservable(ButtonStyleProperty)));
					editorBindings.Add(button.Bind(Button.CommandProperty, this.GetObservable(ButtonCommandProperty)));
					button.CommandParameter = button;
					Content = button;
				}
				break;

			case InstructionOperandType.BranchTarget:
			case InstructionOperandType.Local:
			case InstructionOperandType.Parameter:
				var comboBox = Content as ComboBox;
				if (comboBox is null) {
					ClearEditor();
					comboBox = new ComboBox();
					comboBox.ItemTemplate = ComboBoxItemTemplate;
					comboBox.SelectionBoxItemTemplate = ComboBoxSelectionBoxItemTemplate;
					// The list is the combo box's data context so that a new operand (e.g. a recycled row) updates its items
					// and selection together; otherwise the old selection, missing from the new items, is written back
					editorBindings.Add(comboBox.Bind(DataContextProperty, CompiledBinding.Create<InstructionOperandControl, ListVM<object>?>(a => a.InstructionOperandVM!.OperandListVM, source: this)));
					editorBindings.Add(comboBox.Bind(ItemsControl.ItemsSourceProperty, CompiledBinding.Create<ListVM<object>, IEnumerable?>(a => a.Items)));
					// Avalonia's selection commit breaks if the items are replaced meanwhile (it then uses the old index with the
					// new items), and a new branch target replaces them, so the selection is written after the commit. Only the
					// current editor's selection is written, and only if it differs from the list's: the list's own changes
					// raise SelectionChanged too.
					var selectedItemBinding = comboBox.Bind(SelectingItemsControl.SelectedItemProperty, CompiledBinding.Create<ListVM<object>, object?>(a => a.SelectedItem, mode: BindingMode.TwoWay, updateSourceTrigger: UpdateSourceTrigger.Explicit));
					editorBindings.Add(selectedItemBinding);
					comboBox.SelectionChanged += (s, e) => {
						if (Content == comboBox && comboBox.DataContext is ListVM<object> list && !Equals(list.SelectedItem, comboBox.SelectedItem))
							selectedItemBinding.UpdateSource();
					};
					editorBindings.Add(comboBox.Bind(ThemeProperty, this.GetObservable(ComboBoxStyleProperty)));
					editorBindings.Add(comboBox.Bind(ItemsControl.ItemTemplateProperty, this.GetObservable(ComboBoxItemTemplateProperty)));
					editorBindings.Add(comboBox.Bind(ComboBox.SelectionBoxItemTemplateProperty, this.GetObservable(ComboBoxSelectionBoxItemTemplateProperty)));
					Content = comboBox;
				}
				break;

			default:
				throw new InvalidOperationException();
			}
		}
	}
}
