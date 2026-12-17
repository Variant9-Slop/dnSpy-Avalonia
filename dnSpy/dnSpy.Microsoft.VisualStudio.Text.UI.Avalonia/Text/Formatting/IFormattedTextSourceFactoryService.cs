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

using Microsoft.VisualStudio.Text.Classification;

namespace Microsoft.VisualStudio.Text.Formatting {
	/// <summary>
	/// Creates <see cref="IFormattedLineSource"/>s. This is a MEF component part, import it.
	/// </summary>
	public interface IFormattedTextSourceFactoryService {
		/// <summary>
		/// Creates an <see cref="IFormattedLineSource"/>
		/// </summary>
		/// <param name="sourceTextSnapshot">Snapshot of the source buffer</param>
		/// <param name="visualBufferSnapshot">Snapshot of the visual buffer</param>
		/// <param name="tabSize">Tab size, in columns</param>
		/// <param name="baseIndent">Indentation added to every line</param>
		/// <param name="wordWrapWidth">Width at which lines are word wrapped, or 0 to not wrap</param>
		/// <param name="maxAutoIndent">Maximum indentation of a word wrapped line's continuation lines</param>
		/// <param name="useDisplayMode">true to format for display (pixel aligned), false for ideal layout</param>
		/// <param name="aggregateClassifier">Classifier of the text</param>
		/// <param name="sequencer">Sequencer that interleaves the text with intra-text adornments</param>
		/// <param name="classificationFormatMap">Format map that turns classifications into text properties</param>
		/// <returns></returns>
		IFormattedLineSource Create(ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, IClassifier aggregateClassifier, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap);

		/// <summary>
		/// Creates an <see cref="IFormattedLineSource"/>
		/// </summary>
		/// <param name="sourceTextSnapshot">Snapshot of the source buffer</param>
		/// <param name="visualBufferSnapshot">Snapshot of the visual buffer</param>
		/// <param name="tabSize">Tab size, in columns</param>
		/// <param name="baseIndent">Indentation added to every line</param>
		/// <param name="wordWrapWidth">Width at which lines are word wrapped, or 0 to not wrap</param>
		/// <param name="maxAutoIndent">Maximum indentation of a word wrapped line's continuation lines</param>
		/// <param name="useDisplayMode">true to format for display (pixel aligned), false for ideal layout</param>
		/// <param name="aggregateClassifier">Classifier of the text</param>
		/// <param name="sequencer">Sequencer that interleaves the text with intra-text adornments</param>
		/// <param name="classificationFormatMap">Format map that turns classifications into text properties</param>
		/// <param name="isViewWrapEnabled">true if the view wraps words</param>
		/// <returns></returns>
		IFormattedLineSource Create(ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, IClassifier aggregateClassifier, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap, bool isViewWrapEnabled);

		/// <summary>
		/// Creates an <see cref="IFormattedLineSource"/> for text without classifications
		/// </summary>
		/// <param name="sourceTextSnapshot">Snapshot of the source buffer</param>
		/// <param name="visualBufferSnapshot">Snapshot of the visual buffer</param>
		/// <param name="tabSize">Tab size, in columns</param>
		/// <param name="baseIndent">Indentation added to every line</param>
		/// <param name="wordWrapWidth">Width at which lines are word wrapped, or 0 to not wrap</param>
		/// <param name="maxAutoIndent">Maximum indentation of a word wrapped line's continuation lines</param>
		/// <param name="useDisplayMode">true to format for display (pixel aligned), false for ideal layout</param>
		/// <param name="sequencer">Sequencer that interleaves the text with intra-text adornments</param>
		/// <param name="classificationFormatMap">Format map that provides the default text properties</param>
		/// <returns></returns>
		IFormattedLineSource Create(ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap);
	}
}
