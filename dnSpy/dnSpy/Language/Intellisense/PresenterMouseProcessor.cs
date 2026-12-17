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
using System.ComponentModel.Composition;
using Avalonia.Input;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense {
	[Export(typeof(IMouseProcessorProvider))]
	[Name(PredefinedDsMouseProcessorProviders.IntellisensePresenter)]
	[ContentType(ContentTypes.Any)]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	sealed class PresenterMouseProcessorProvider : IMouseProcessorProvider {
		readonly IIntellisenseSessionStackMapService intellisenseSessionStackMapService;

		[ImportingConstructor]
		PresenterMouseProcessorProvider(IIntellisenseSessionStackMapService intellisenseSessionStackMapService) => this.intellisenseSessionStackMapService = intellisenseSessionStackMapService;

		public IMouseProcessor GetAssociatedProcessor(IAvaloniaTextView wpfTextView) =>
			wpfTextView.Properties.GetOrCreateSingletonProperty(typeof(PresenterMouseProcessor), () => new PresenterMouseProcessor(intellisenseSessionStackMapService.GetStackForTextView(wpfTextView)));
	}

	sealed class PresenterMouseProcessor : IMouseProcessor {
		readonly IIntellisenseSessionStack intellisenseSessionStack;

		IMouseProcessor? MouseProcessor => intellisenseSessionStack.TopSession?.Presenter as IMouseProcessor;

		public PresenterMouseProcessor(IIntellisenseSessionStack intellisenseSessionStack) => this.intellisenseSessionStack = intellisenseSessionStack ?? throw new ArgumentNullException(nameof(intellisenseSessionStack));

		void IMouseProcessor.PreprocessMouseLeftButtonDown(PointerPressedEventArgs e) => intellisenseSessionStack.CollapseAllSessions();
		void IMouseProcessor.PostprocessMouseLeftButtonDown(PointerPressedEventArgs e) => MouseProcessor?.PostprocessMouseLeftButtonDown(e);
		void IMouseProcessor.PreprocessMouseRightButtonDown(PointerPressedEventArgs e) => MouseProcessor?.PreprocessMouseRightButtonDown(e);
		void IMouseProcessor.PostprocessMouseRightButtonDown(PointerPressedEventArgs e) => MouseProcessor?.PostprocessMouseRightButtonDown(e);
		void IMouseProcessor.PreprocessMouseLeftButtonUp(PointerEventArgs e) => MouseProcessor?.PreprocessMouseLeftButtonUp(e);
		void IMouseProcessor.PostprocessMouseLeftButtonUp(PointerEventArgs e) => MouseProcessor?.PostprocessMouseLeftButtonUp(e);
		void IMouseProcessor.PreprocessMouseRightButtonUp(PointerEventArgs e) => MouseProcessor?.PreprocessMouseRightButtonUp(e);
		void IMouseProcessor.PostprocessMouseRightButtonUp(PointerEventArgs e) => MouseProcessor?.PostprocessMouseRightButtonUp(e);
		void IMouseProcessor.PreprocessMouseUp(PointerEventArgs e) => MouseProcessor?.PreprocessMouseUp(e);
		void IMouseProcessor.PostprocessMouseUp(PointerEventArgs e) => MouseProcessor?.PostprocessMouseUp(e);
		void IMouseProcessor.PreprocessMouseDown(PointerPressedEventArgs e) => MouseProcessor?.PreprocessMouseDown(e);
		void IMouseProcessor.PostprocessMouseDown(PointerPressedEventArgs e) => MouseProcessor?.PostprocessMouseDown(e);
		void IMouseProcessor.PreprocessMouseMove(PointerEventArgs e) => MouseProcessor?.PreprocessMouseMove(e);
		void IMouseProcessor.PostprocessMouseMove(PointerEventArgs e) => MouseProcessor?.PostprocessMouseMove(e);
		void IMouseProcessor.PreprocessMouseWheel(PointerWheelEventArgs e) => MouseProcessor?.PreprocessMouseWheel(e);
		void IMouseProcessor.PostprocessMouseWheel(PointerWheelEventArgs e) => MouseProcessor?.PostprocessMouseWheel(e);
		void IMouseProcessor.PreprocessMouseEnter(PointerEventArgs e) => MouseProcessor?.PreprocessMouseEnter(e);
		void IMouseProcessor.PostprocessMouseEnter(PointerEventArgs e) => MouseProcessor?.PostprocessMouseEnter(e);
		void IMouseProcessor.PreprocessMouseLeave(PointerEventArgs e) => MouseProcessor?.PreprocessMouseLeave(e);
		void IMouseProcessor.PostprocessMouseLeave(PointerEventArgs e) => MouseProcessor?.PostprocessMouseLeave(e);
		void IMouseProcessor.PreprocessDragLeave(DragEventArgs e) => MouseProcessor?.PreprocessDragLeave(e);
		void IMouseProcessor.PostprocessDragLeave(DragEventArgs e) => MouseProcessor?.PostprocessDragLeave(e);
		void IMouseProcessor.PreprocessDragOver(DragEventArgs e) => MouseProcessor?.PreprocessDragOver(e);
		void IMouseProcessor.PostprocessDragOver(DragEventArgs e) => MouseProcessor?.PostprocessDragOver(e);
		void IMouseProcessor.PreprocessDragEnter(DragEventArgs e) => MouseProcessor?.PreprocessDragEnter(e);
		void IMouseProcessor.PostprocessDragEnter(DragEventArgs e) => MouseProcessor?.PostprocessDragEnter(e);
		void IMouseProcessor.PreprocessDrop(DragEventArgs e) => MouseProcessor?.PreprocessDrop(e);
		void IMouseProcessor.PostprocessDrop(DragEventArgs e) => MouseProcessor?.PostprocessDrop(e);
	}
}
