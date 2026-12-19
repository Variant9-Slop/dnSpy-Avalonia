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
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Styling;
using dnSpy.AsmEditor.Properties;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;
using WindowBase = dnSpy.Contracts.Controls.WindowBase;

namespace dnSpy.AsmEditor.Compiler {
	partial class EditCodeDlg : WindowBase {
		static readonly Animation decompilingControlFadeIn = new Animation {
			Duration = TimeSpan.FromSeconds(0.5),
			Children = {
				new KeyFrame { Cue = new Cue(0), Setters = { new Setter(OpacityProperty, 0.0) } },
				new KeyFrame { Cue = new Cue(1), Setters = { new Setter(OpacityProperty, 1.0) } },
			},
		};

		public EditCodeDlg() {
			InitializeComponent();

			_ = decompilingControlFadeIn.RunAsync(decompilingControl);

			DataContextChanged += (s, e) => {
				if (DataContext is EditCodeVM vm) {
					vm.PropertyChanged += EditCodeVM_PropertyChanged;
					vm.OwnerWindow = this;
					vm.CodeCompiled += EditCodeVM_CodeCompiled;
					if (vm.HasDecompiled)
						RemoveProgressBar();
					else {
						vm.PropertyChanged += (s2, e2) => {
							if (e2.PropertyName == nameof(vm.HasDecompiled) && vm.HasDecompiled)
								RemoveProgressBar();
						};
					}
					ControlCommands.AddKey(this, vm.AddGacReferenceCommand, KeyModifiers.Control | KeyModifiers.Shift, Key.O);
					ControlCommands.AddKey(this, vm.AddAssemblyReferenceCommand, KeyModifiers.Control, Key.O);
					ControlCommands.AddKey(this, vm.AddDocumentsCommand, KeyModifiers.Control | KeyModifiers.Shift, Key.A);
					ControlCommands.AddKey(this, vm.GoToNextDiagnosticCommand, KeyModifiers.None, Key.F4);
					ControlCommands.AddKey(this, vm.GoToNextDiagnosticCommand, KeyModifiers.None, Key.F8);
					ControlCommands.AddKey(this, vm.GoToPreviousDiagnosticCommand, KeyModifiers.Shift, Key.F4);
					ControlCommands.AddKey(this, vm.GoToPreviousDiagnosticCommand, KeyModifiers.Shift, Key.F8);
				}
			};
			ControlCommands.AddFocusHandler(diagnosticsListView, FocusCommandId.Copy, new RelayCommand(
				a => CopyToClipboard(diagnosticsListView.SelectedItems!.OfType<CompilerDiagnosticVM>().ToArray()),
				a => diagnosticsListView.SelectedItems?.Count > 0));
			diagnosticsListView.SelectionChanged += DiagnosticsListView_SelectionChanged;
		}

		void EditCodeVM_CodeCompiled(object? sender, EventArgs e) {
			((EditCodeVM)sender!).CodeCompiled -= EditCodeVM_CodeCompiled;
			ClickOK();
		}

		protected override void OnClosed(EventArgs e) {
			progressBar.IsIndeterminate = false;
			base.OnClosed(e);
			if (DataContext is EditCodeVM vm)
				vm.CodeCompiled -= EditCodeVM_CodeCompiled;
		}

		void RemoveProgressBar() {
			// An indeterminate progress bar that is hidden keeps its animation so make sure
			// it's not in the tree at all.
			decompilingControl.Child = null;
			decompilingControl.IsVisible = false;
		}

		void diagnosticsListView_MouseDoubleClick(object? sender, TappedEventArgs e) {
			if (!UIUtilities.IsLeftDoubleClick<TableViewRow>(diagnosticsListView, e))
				return;

			var vm = DataContext as EditCodeVM;
			var diag = diagnosticsListView.SelectedItem as CompilerDiagnosticVM;
			Debug2.Assert(vm is not null && diag is not null);
			if (vm is null || diag is null)
				return;

			vm.MoveTo(diag);
		}

		void EditCodeVM_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
			var vm = (EditCodeVM)sender!;
			if (e.PropertyName == nameof(vm.SelectedDocument))
				UIUtilities.Focus(vm.SelectedDocument?.TextView.VisualElement);
		}

		void DiagnosticsListView_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
			var item = diagnosticsListView.SelectedItem;
			if (item is null)
				return;
			diagnosticsListView.ScrollIntoView(item);
		}

		void CopyToClipboard(CompilerDiagnosticVM[] diags) {
			if (diags.Length == 0)
				return;

			var sb = new StringBuilder();

			foreach (var header in viewHeaders) {
				if (sb.Length > 0)
					sb.Append('\t');
				sb.Append(header);
			}
			sb.AppendLine();

			foreach (var d in diags) {
				d.WriteTo(sb);
				sb.AppendLine();
			}

			if (sb.Length > 0) {
				try {
					DsClipboard.SetText(sb.ToString());
				}
				catch (ExternalException) { }
			}
		}
		static readonly string[] viewHeaders = new string[] {
			dnSpy_AsmEditor_Resources.CompileDiagnostics_Header_Severity,
			dnSpy_AsmEditor_Resources.CompileDiagnostics_Header_Code,
			dnSpy_AsmEditor_Resources.CompileDiagnostics_Header_Description,
			dnSpy_AsmEditor_Resources.CompileDiagnostics_Header_File,
			dnSpy_AsmEditor_Resources.CompileDiagnostics_Header_Line,
		};
	}
}
