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
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;

namespace dnSpy.Contracts.App {
	/// <summary>
	/// The clipboard. It's the only code that uses Avalonia's clipboard: it waits for Avalonia's asynchronous clipboard
	/// operations with <see cref="ModalLoop"/>, so reads return the data and writes have completed when they return.
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="ContainsText"/> and <see cref="ContainsData(DataFormat)"/> never wait: they're called by
	/// <c>CanExecute</c> during input handling and layout, so they answer from a snapshot of the clipboard's formats.
	/// The snapshot is refreshed when a window is activated, when an element gets the focus, when a text box copies or
	/// cuts, and after each read, and is set by each write. A refresh that changes it raises <see cref="CommandRequery.Raise"/>.
	/// Avalonia has no clipboard change notification, so a change made by another application while a dnSpy window
	/// stays active is seen at the next refresh.
	/// </para>
	/// <para>
	/// Platform clipboard failures are thrown as <see cref="ExternalException"/>, as the OLE clipboard did. So is the
	/// <see cref="InvalidOperationException"/> that <see cref="ModalLoop"/> throws while the dispatcher has suspended
	/// processing (a compositor commit): callers that ignore <see cref="ExternalException"/> then silently don't copy.
	/// </para>
	/// <para>
	/// Each write is flushed (<see cref="IClipboard.FlushAsync"/>), so the data stays on the clipboard after dnSpy exits;
	/// on Windows that renders every format at once (a few milliseconds per copy).
	/// </para>
	/// </remarks>
	public static class DsClipboard {
		static IReadOnlyList<DataFormat> formats = Array.Empty<DataFormat>();
		static int snapshotVersion;
		static WeakReference<Avalonia.Controls.WindowBase>? lastActiveWindow;

		// Windows' HTML Format (CF_HTML: UTF-8 with a header), which dnSpy's HTML builders write
		static readonly DataFormat<byte[]>? windowsHtmlFormat = OperatingSystem.IsWindows() ? DataFormat.CreateBytesPlatformFormat("HTML Format") : null;
		// HTML documents (no header) on macOS and on X11/Wayland, whose string formats are UTF-8 or native strings
		static readonly DataFormat<string>? htmlDocumentFormat =
			OperatingSystem.IsWindows() ? null :
			OperatingSystem.IsMacOS() ? DataFormat.CreateStringPlatformFormat("public.html") :
			DataFormat.CreateStringPlatformFormat("text/html");

		/// <summary>
		/// The platform's HTML clipboard format that <see cref="SetHtml(DataTransferItem, string)"/> writes: Windows'
		/// <c>HTML Format</c>, macOS' <c>public.html</c>, else <c>text/html</c>
		/// </summary>
		public static DataFormat? HtmlFormat => (DataFormat?)windowsHtmlFormat ?? htmlDocumentFormat;

		static DsClipboard() {
			Avalonia.Controls.WindowBase.IsActiveProperty.Changed.AddClassHandler<Avalonia.Controls.WindowBase>((window, e) => {
				if (window.IsActive) {
					lastActiveWindow = new WeakReference<Avalonia.Controls.WindowBase>(window);
					StartRefresh(DispatcherPriority.Default);
				}
			});
			// Eg. text copied in a text box and pasted in an editor
			InputElement.GotFocusEvent.AddClassHandler<Avalonia.Controls.TopLevel>((s, e) => StartRefresh(DispatcherPriority.Default), handledEventsToo: true);
			// After the text box has written to the clipboard
			Avalonia.Controls.TextBox.CopyingToClipboardEvent.AddClassHandler<Avalonia.Controls.TextBox>((s, e) => StartRefresh(DispatcherPriority.Background), handledEventsToo: true);
			Avalonia.Controls.TextBox.CuttingToClipboardEvent.AddClassHandler<Avalonia.Controls.TextBox>((s, e) => StartRefresh(DispatcherPriority.Background), handledEventsToo: true);
			StartRefresh(DispatcherPriority.Default);
		}

		/// <summary>
		/// Adds HTML created by dnSpy's HTML builders (Windows' HTML clipboard format) to <paramref name="item"/>, in the
		/// platform's HTML format (<see cref="HtmlFormat"/>)
		/// </summary>
		/// <param name="item">Clipboard item</param>
		/// <param name="html">HTML clipboard format text</param>
		public static void SetHtml(DataTransferItem item, string html) {
			if (item is null)
				throw new ArgumentNullException(nameof(item));
			if (html is null)
				throw new ArgumentNullException(nameof(html));
			if (windowsHtmlFormat is not null) {
				var bytes = new byte[Encoding.UTF8.GetByteCount(html) + 1];
				Encoding.UTF8.GetBytes(html, 0, html.Length, bytes, 0);
				item.Set(windowsHtmlFormat, bytes);
			}
			else if (htmlDocumentFormat is not null)
				item.Set(htmlDocumentFormat, GetHtmlDocument(html));
		}

		// The HTML document after the header that dnSpy's HtmlClipboardFormatWriter writes: its StartHTML value is the
		// header's length (the header is ASCII, so bytes and characters are the same)
		internal static string GetHtmlDocument(string html) {
			const string startHtmlName = "StartHTML:";
			const int startHtmlDigits = 10;
			int index = html.IndexOf(startHtmlName, StringComparison.Ordinal);
			if (index < 0 || index + startHtmlName.Length + startHtmlDigits > html.Length)
				return html;
			if (!int.TryParse(html.AsSpan(index + startHtmlName.Length, startHtmlDigits), NumberStyles.None, CultureInfo.InvariantCulture, out int start) || start > html.Length)
				return html;
			return html.Substring(start);
		}

		/// <summary>
		/// Checks whether the clipboard has text. It doesn't wait, see <see cref="DsClipboard"/>.
		/// </summary>
		/// <returns></returns>
		public static bool ContainsText() => ContainsData(DataFormat.Text);

		/// <summary>
		/// Checks whether the clipboard has data in format <paramref name="format"/>. It doesn't wait, see <see cref="DsClipboard"/>.
		/// </summary>
		/// <param name="format">Format</param>
		/// <returns></returns>
		public static bool ContainsData(DataFormat format) {
			if (format is null)
				throw new ArgumentNullException(nameof(format));
			return formats.Contains(format);
		}

		/// <summary>
		/// Gets the text on the clipboard or null if it has no text
		/// </summary>
		/// <returns></returns>
		public static string? GetText() => GetData(DataFormat.Text)?.GetValue(DataFormat.Text);

		/// <summary>
		/// Reads the clipboard: its formats and the values of <paramref name="formats"/>. Returns null if the clipboard is
		/// empty.
		/// </summary>
		/// <param name="formats">Formats whose values are read</param>
		/// <returns></returns>
		public static DsClipboardData? GetData(params DataFormat[] formats) {
			if (formats is null)
				throw new ArgumentNullException(nameof(formats));
			return Wait(async clipboard => {
				int version = ++snapshotVersion;
				using var dataTransfer = await clipboard.TryGetDataAsync();
				// dnSpy's own data while it owns the clipboard, with the in-process formats that the platform's data
				// doesn't have. The clipboard keeps it: it isn't disposed.
				var inProcessData = await clipboard.TryGetInProcessDataAsync();
				var available = GetFormats(dataTransfer?.Formats, inProcessData);
				SetSnapshot(version, available);
				if (available.Length == 0)
					return null;
				var values = new Dictionary<DataFormat, object?>();
				foreach (var format in formats) {
					if (values.ContainsKey(format))
						continue;
					var item = dataTransfer?.GetItems(format).FirstOrDefault() ?? inProcessData?.GetItems(format).FirstOrDefault();
					if (item is not null)
						values.Add(format, await item.TryGetRawAsync(format));
				}
				return new DsClipboardData(available, values);
			});
		}

		/// <summary>
		/// Puts <paramref name="text"/> on the clipboard
		/// </summary>
		/// <param name="text">Text</param>
		public static void SetText(string text) {
			if (text is null)
				throw new ArgumentNullException(nameof(text));
			var data = new DataTransfer();
			data.Add(DataTransferItem.CreateText(text));
			SetData(data);
		}

		/// <summary>
		/// Puts <paramref name="data"/> on the clipboard. Unless it has in-process formats
		/// (<see cref="DataFormat.CreateInProcessFormat{T}(string)"/>), the data stays on the clipboard after dnSpy exits.
		/// </summary>
		/// <param name="data">Data, one or more formats</param>
		public static void SetData(DataTransfer data) {
			if (data is null)
				throw new ArgumentNullException(nameof(data));
			var dataFormats = data.Formats.ToArray();
			bool flush = !dataFormats.Any(a => a.Kind == DataFormatKind.InProcess);
			Wait<object?>(async clipboard => {
				int version = ++snapshotVersion;
				await clipboard.SetDataAsync(data);
				if (flush)
					await clipboard.FlushAsync();
				SetSnapshot(version, dataFormats);
				return null;
			});
		}

		static T Wait<T>(Func<IClipboard, Task<T>> operation) {
			try {
				return ModalLoop.Wait(() => {
					var clipboard = TryGetClipboard() ?? throw new ExternalException("There's no window with a clipboard");
					return operation(clipboard);
				});
			}
			catch (Exception ex) when (ex is InvalidOperationException || ex is TimeoutException) {
				throw new ExternalException(ex.Message, ex);
			}
		}

		static IClipboard? TryGetClipboard() {
			if (ModalLoop.GetOwner(null) is { Clipboard: { } clipboard })
				return clipboard;
			if (lastActiveWindow is not null && lastActiveWindow.TryGetTarget(out var window) && window.IsVisible)
				return window.Clipboard;
			return null;
		}

		static DataFormat[] GetFormats(IReadOnlyList<DataFormat>? platformFormats, IAsyncDataTransfer? inProcessData) =>
			(platformFormats ?? Array.Empty<DataFormat>()).Concat(inProcessData?.Formats ?? Array.Empty<DataFormat>()).Distinct().ToArray();

		static void StartRefresh(DispatcherPriority priority) =>
			Dispatcher.UIThread.Post(() => {
				if (TryGetClipboard() is { } clipboard)
					_ = RefreshAsync(clipboard, ++snapshotVersion);
			}, priority);

		static async Task RefreshAsync(IClipboard clipboard, int version) {
			IReadOnlyList<DataFormat> newFormats;
			try {
				var platformFormats = await clipboard.GetDataFormatsAsync();
				newFormats = GetFormats(platformFormats, await clipboard.TryGetInProcessDataAsync());
			}
			catch (Exception ex) when (ex is ExternalException || ex is InvalidOperationException || ex is TimeoutException) {
				return;
			}
			SetSnapshot(version, newFormats);
		}

		// A newer read, write or refresh has started since 'version': its result replaces this one
		static void SetSnapshot(int version, IReadOnlyList<DataFormat> newFormats) {
			if (version != snapshotVersion)
				return;
			var oldFormats = formats;
			formats = newFormats;
			if (!oldFormats.SequenceEqual(newFormats))
				CommandRequery.Raise();
		}
	}

	/// <summary>
	/// Data read from the clipboard by <see cref="DsClipboard.GetData(DataFormat[])"/>
	/// </summary>
	public sealed class DsClipboardData {
		readonly Dictionary<DataFormat, object?> values;

		/// <summary>
		/// All formats on the clipboard
		/// </summary>
		public IReadOnlyList<DataFormat> Formats { get; }

		internal DsClipboardData(IReadOnlyList<DataFormat> formats, Dictionary<DataFormat, object?> values) {
			Formats = formats;
			this.values = values;
		}

		/// <summary>
		/// Checks whether the clipboard had data in format <paramref name="format"/>
		/// </summary>
		/// <param name="format">Format</param>
		/// <returns></returns>
		public bool Contains(DataFormat format) => Formats.Contains(format);

		/// <summary>
		/// Gets the value read in format <paramref name="format"/>, or null if the clipboard had no such data or the format
		/// wasn't passed to <see cref="DsClipboard.GetData(DataFormat[])"/>
		/// </summary>
		/// <typeparam name="T">Type of the value</typeparam>
		/// <param name="format">Format</param>
		/// <returns></returns>
		public T? GetValue<T>(DataFormat<T> format) where T : class => values.TryGetValue(format, out var value) ? value as T : null;
	}
}
