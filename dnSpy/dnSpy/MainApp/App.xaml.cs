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
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Avalonia.VisualTree;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.ETW;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Resources;
using dnSpy.Contracts.Settings;
using dnSpy.Controls;
using dnSpy.Culture;
using dnSpy.Documents.Tabs.Dialogs;
using dnSpy.Documents.TreeView;
using dnSpy.Extension;
using dnSpy.Images;
using dnSpy.Properties;
using dnSpy.Roslyn.Text.Classification;
using dnSpy.Scripting;
using dnSpy.Settings;
using Microsoft.VisualStudio.Composition;

namespace dnSpy.MainApp {
	sealed partial class App : Application {
		static void NotExecuted() {
			// Make sure we have a ref to the assembly. The file is copied to the correct location
			// but unless we have a reference to it in the code (or XAML), it could easily happen
			// that someone accidentally removes the reference. This code makes sure there'll be
			// a compilation error if that ever happens.
			var t = typeof(Images.Dummy);
		}

		static void InstallExceptionHandlers() {
			TaskScheduler.UnobservedTaskException += (s, e) => e.SetObserved();
			if (!System.Diagnostics.Debugger.IsAttached) {
				// Any thread: wait until the message box has been closed
				AppDomain.CurrentDomain.UnhandledException += (s, e) => Dispatcher.UIThread.Invoke(() => ShowException(e.ExceptionObject as Exception));
				// The exception could've been thrown during layout or rendering, where a dialog can't be shown
				Dispatcher.UIThread.UnhandledException += (s, e) => {
					var ex = e.Exception;
					Dispatcher.UIThread.Post(() => ShowException(ex));
					e.Handled = true;
				};
			}
		}

		static void ShowException(Exception? ex) {
			string msg = ex?.ToString() ?? "Unknown exception";
			ShowMessageBox(msg, MsgBoxButton.OK);
		}

		// The message box service needs MEF, so messages shown before it exists (and unhandled exceptions) use the dialog directly
		static MsgBoxButton ShowMessageBox(string message, MsgBoxButton buttons) {
			var win = new MsgBoxDlg();
			var vm = new MsgBoxVM(message, button => win.Close(button));
			vm.HasOKButton = (buttons & MsgBoxButton.OK) != 0;
			vm.HasYesButton = (buttons & MsgBoxButton.Yes) != 0;
			vm.HasNoButton = (buttons & MsgBoxButton.No) != 0;
			win.DataContext = vm;
			ControlCommands.AddFocusHandler(win, FocusCommandId.Copy, new RelayCommand(a => MessageBoxService.CopyText(vm)));
			// Without a main window the box has no owner: keep it in the taskbar so it can't get lost behind other windows
			if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: null })
				win.ShowInTaskbar = true;
			win.ShowDialog();
			return win.ClickedButton;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static void ErrorNotThreadSafe() {
			ShowMessageBox("dnlib wasn't compiled with THREAD_SAFE defined.", MsgBoxButton.OK);
			Environment.Exit(1);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static bool AskReadSettings() {
			var res = ShowMessageBox(dnSpy_Resources.AskReadSettings, MsgBoxButton.Yes | MsgBoxButton.No);
			return res != MsgBoxButton.No;
		}

		readonly ResourceManagerTokenCacheImpl resourceManagerTokenCacheImpl;
		long resourceManagerTokensOffset;
		volatile Assembly[]? mefAssemblies;
		AppWindow? appWindow;
		ExtensionService? extensionService;
		IDsLoaderService? dsLoaderService;
		readonly List<LoadedExtension> loadedExtensions = new List<LoadedExtension>();
		readonly AppCommandLineArgs args;
		ExportProvider? exportProvider;
#if NET
		readonly DotNetAssemblyLoader dotNetAssemblyLoader = new DotNetAssemblyLoader(System.Runtime.Loader.AssemblyLoadContext.Default);
#endif

		Task<ExportProvider>? initializeMEFTask;
		Stopwatch? startupStopwatch;
		public App(Stopwatch startupStopwatch) {
			resourceManagerTokenCacheImpl = new ResourceManagerTokenCacheImpl();
			args = new AppCommandLineArgs();

			// PERF: Init MEF on a BG thread. Results in slightly faster startup, eg. loading the XAML becomes a 'free' call on this UI thread.
			// --no-settings asks whether to read the settings first, which needs this UI thread.
			if (dnlib.Settings.IsThreadSafe && !args.NoSettings)
				initializeMEFTask = Task.Run(() => InitializeMEF(readSettings: true, useCache: true));
			this.startupStopwatch = startupStopwatch;

			resourceManagerTokenCacheImpl.TokensUpdated += ResourceManagerTokenCacheImpl_TokensUpdated;
			ResourceHelper.SetResourceManagerTokenCache(resourceManagerTokenCacheImpl);
			AppDirectories.SetSettingsFilename(args.SettingsFilename);

			InstallExceptionHandlers();
		}

		public override void Initialize() {
			AvaloniaXamlLoader.Load(this);
			ResourceDictionaryLoader.AddResourceFile(Styles, Resources.MergedDictionaries, DataTemplates, new Uri("avares://dnSpy/Themes/styles.templates.xaml"));
			ComboBox.IsDropDownOpenProperty.Changed.AddClassHandler<ComboBox>(ComboBox_IsDropDownOpenChanged);
			InputElement.KeyDownEvent.AddClassHandler<ComboBox>(ComboBox_PreviewKeyDown, RoutingStrategies.Tunnel);
			// A track doesn't resize its thumb by itself when only the viewport size changes
			Track.ViewportSizeProperty.Changed.AddClassHandler<Track>((track, _) => track.InvalidateArrange());
		}

		// Enter and Space don't open a closed combo box: they go to the combo box's parents, so Enter presses the window's
		// default button, and both run a parent's key binding
		static void ComboBox_PreviewKeyDown(ComboBox comboBox, KeyEventArgs e) {
			if (e.Key is not (Key.Enter or Key.Space) || e.KeyModifiers != KeyModifiers.None || comboBox.IsDropDownOpen || comboBox.IsEditable)
				return;
			if (comboBox.GetVisualParent() is not Interactive parent)
				return;
			e.Handled = true;
			parent.RaiseEvent(new KeyEventArgs {
				RoutedEvent = InputElement.KeyDownEvent,
				Key = e.Key,
				KeyModifiers = e.KeyModifiers,
				PhysicalKey = e.PhysicalKey,
				KeySymbol = e.KeySymbol,
				KeyDeviceType = e.KeyDeviceType,
			});
		}

		// Drop-downs may be a third of the screen high (Avalonia's default is 200)
		static void ComboBox_IsDropDownOpenChanged(ComboBox comboBox, AvaloniaPropertyChangedEventArgs e) {
			if (e.NewValue is not true || comboBox.IsSet(ComboBox.MaxDropDownHeightProperty))
				return;
			var screen = TopLevel.GetTopLevel(comboBox)?.Screens?.ScreenFromVisual(comboBox);
			if (screen is not null)
				comboBox.SetCurrentValue(ComboBox.MaxDropDownHeightProperty, screen.Bounds.Height / screen.Scaling / 3);
		}

		ExportProvider InitializeMEF(bool readSettings, bool useCache) {
			mefAssemblies = GetAssemblies();
			var resolver = Resolver.DefaultInstance;

			var factory = TryCreateExportProviderFactoryCached(resolver, useCache, out resourceManagerTokensOffset) ?? CreateExportProviderFactorySlow(resolver);
			var exportProvider = factory.CreateExportProvider();

			exportProvider.GetExportedValue<ServiceLocator>().SetExportProvider(Dispatcher.UIThread, exportProvider);
			if (readSettings) {
				var settingsService = exportProvider.GetExportedValue<ISettingsService>();
				try {
					new XmlSettingsReader(settingsService).Read();
				}
				catch {
				}
			}

			return exportProvider;
		}

		static string GetCachedCompositionConfigurationFilename() {
			var profileDir = BGJitUtils.GetFolder();
			return Path.Combine(profileDir, Constants.DnSpyFile + "-mef-info.bin");
		}

		IExportProviderFactory? TryCreateExportProviderFactoryCached(Resolver resolver, bool useCache, out long resourceManagerTokensOffset) {
			resourceManagerTokensOffset = -1;
			if (!useCache)
				return null;
			try {
				return TryCreateExportProviderFactoryCachedCore(resolver, out resourceManagerTokensOffset);
			}
			catch (Exception ex) {
				Debug.Fail(ex.ToString());
				return null;
			}
		}

		IExportProviderFactory? TryCreateExportProviderFactoryCachedCore(Resolver resolver, out long resourceManagerTokensOffset) {
			Debug2.Assert(mefAssemblies is not null);
			resourceManagerTokensOffset = -1;
			var filename = GetCachedCompositionConfigurationFilename();
			if (!File.Exists(filename))
				return null;

			Stream? cachedStream = null;
			try {
				try {
					cachedStream = File.OpenRead(filename);
					if (!new CachedMefInfo(mefAssemblies, cachedStream).CheckFile(resourceManagerTokenCacheImpl, out resourceManagerTokensOffset))
						return null;
				}
				catch (Exception ex) when (IsFileIOException(ex)) {
					return null;
				}
				try {
					return new CachedComposition().LoadExportProviderFactoryAsync(cachedStream, resolver).Result;
				}
				catch (AggregateException ex) when (ex.InnerExceptions.Count == 1 && IsFileIOException(ex.InnerExceptions[0])) {
					return null;
				}
			}
			finally {
				cachedStream?.Dispose();
			}

			static bool IsFileIOException(Exception ex) => ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException;
		}

		IExportProviderFactory CreateExportProviderFactorySlow(Resolver resolver) {
			Debug2.Assert(mefAssemblies is not null);
			var discovery = new AttributedPartDiscoveryV1(resolver);
			var parts = discovery.CreatePartsAsync(mefAssemblies).Result;
			Debug.Assert(parts.ThrowOnErrors() == parts);

			var catalog = ComposableCatalog.Create(resolver).AddParts(parts);
			var config = CompositionConfiguration.Create(catalog);
			// If this fails/throws, one of the following is probably true:
			//	- you didn't build all projects or all files aren't in the same output dir
			//	- netcoreapp: dnSpy isn't the startup project (eg. dnSpy-x86 is)
			Debug.Assert(config.ThrowOnErrors() == config);

			writingCachedMefFile = true;
			Task.Run(() => SaveMefStateAsync(config)).ContinueWith(t => {
				var ex = t.Exception;
				Debug2.Assert(ex is null);
				writingCachedMefFile = false;
			}, CancellationToken.None);

			return config.CreateExportProviderFactory();
		}

		bool writingCachedMefFile;
		async Task SaveMefStateAsync(CompositionConfiguration config) {
			Debug2.Assert(mefAssemblies is not null);
			string filename = GetCachedCompositionConfigurationFilename();
			bool fileCreated = false;
			bool deleteFile = true;
			try {
				using (var cachedStream = File.Create(filename)) {
					fileCreated = true;
					long resourceManagerTokensOffsetTmp;
					new CachedMefInfo(mefAssemblies, cachedStream).WriteFile(resourceManagerTokenCacheImpl.GetTokens(mefAssemblies), out resourceManagerTokensOffsetTmp);
					await new CachedComposition().SaveAsync(config, cachedStream);
					resourceManagerTokensOffset = resourceManagerTokensOffsetTmp;
					deleteFile = false;
				}
			}
			catch (IOException) {
			}
			catch (UnauthorizedAccessException) {
			}
			catch (SecurityException) {
			}
			finally {
				if (fileCreated && deleteFile) {
					try {
						File.Delete(filename);
					}
					catch { }
				}
			}
		}

		void ResourceManagerTokenCacheImpl_TokensUpdated(object? sender, EventArgs e) => OnTokensUpdated();

		void OnTokensUpdated() {
			if (writingCachedMefFile)
				Dispatcher.UIThread.Post(OnTokensUpdated, DispatcherPriority.Background);
			else
				UpdateResourceManagerTokens();
		}

		void UpdateResourceManagerTokens() {
			Debug2.Assert(mefAssemblies is not null);
			var tokensOffset = resourceManagerTokensOffset;
			if (tokensOffset < 0)
				return;
			string filename = GetCachedCompositionConfigurationFilename();
			if (!File.Exists(filename))
				return;
			bool deleteFile = true;
			try {
				using (var cachedStream = File.OpenWrite(filename)) {
					new CachedMefInfo(mefAssemblies, cachedStream).UpdateResourceManagerTokens(tokensOffset, resourceManagerTokenCacheImpl);
					deleteFile = false;
				}
			}
			catch (IOException) {
			}
			catch (UnauthorizedAccessException) {
			}
			catch (SecurityException) {
			}
			if (deleteFile) {
				try {
					File.Delete(filename);
				}
				catch { }
			}
		}

		Assembly[] GetAssemblies() {
#if NET
			dotNetAssemblyLoader.AddSearchPath(AppDirectories.BinDirectory);
#endif
			var list = new List<Assembly>();
			list.Add(GetType().Assembly);
			// dnSpy.Contracts.DnSpy
			list.Add(typeof(MetroWindow).Assembly);
			// dnSpy.Roslyn
			list.Add(typeof(RoslynClassifier).Assembly);
			// Microsoft.VisualStudio.Text.Logic (needed for the editor option definitions)
			list.Add(typeof(Microsoft.VisualStudio.Text.Editor.ConvertTabsToSpaces).Assembly);
			// Microsoft.VisualStudio.Text.UI (needed for the editor option definitions)
			list.Add(typeof(Microsoft.VisualStudio.Text.Editor.AutoScrollEnabled).Assembly);
			// dnSpy.Microsoft.VisualStudio.Text.UI.Avalonia (needed for the editor option definitions)
			list.Add(typeof(Microsoft.VisualStudio.Text.Editor.HighlightCurrentLineOption).Assembly);
			// dnSpy.Roslyn.EditorFeatures
			list.Add(typeof(Roslyn.EditorFeatures.Dummy).Assembly);
			// dnSpy.Roslyn.CSharp.EditorFeatures
			list.Add(typeof(Roslyn.CSharp.EditorFeatures.Dummy).Assembly);
			// dnSpy.Roslyn.VisualBasic.EditorFeatures
			list.Add(typeof(Roslyn.VisualBasic.EditorFeatures.Dummy).Assembly);
			foreach (var asm in LoadExtensionAssemblies())
				list.Add(asm);
			return list.ToArray();
		}

		Assembly[] LoadExtensionAssemblies() {
			var dir = AppDirectories.BinDirectory;
			var unsortedFiles = GetExtensionFiles(dir);
			if (!string.IsNullOrEmpty(args.ExtraExtensionDirectory))
				unsortedFiles = unsortedFiles.Concat(GetExtensionFiles(args.ExtraExtensionDirectory));

			// Load the modules in a predictable order or multicore-JIT could stop recording. See
			// "Understanding Background JIT compilation -> What can go wrong with background JIT compilation"
			// in the PerfView docs for more info.
			var files = unsortedFiles.OrderBy(a => a, StringComparer.OrdinalIgnoreCase).ToArray();
#if NET
			foreach (var file in files)
				dotNetAssemblyLoader.AddSearchPath(Path.GetDirectoryName(file)!);
#endif
			var asms = new List<Assembly>();
			foreach (var file in files) {
				try {
					if (!File.Exists(file))
						continue;
					if (!CanLoadExtension(file))
						continue;
					var asm = Assembly.LoadFrom(file);
					if (!CanLoadExtension(asm)) {
						Debug.WriteLine($"Old extension detected ({file})");
						continue;
					}
					asms.Add(asm);
					loadedExtensions.Add(new LoadedExtension(asm));
				}
				catch (Exception ex) {
					Debug.WriteLine($"Failed to load file '{file}', msg: {ex.Message}");
				}
			}
			return asms.ToArray();
		}

		IEnumerable<string> GetExtensionFiles(string baseDir) {
			const string EXTENSION_SEARCH_PATTERN = "*.x.dll";
			const string EXTENSIONS_SUBDIR = "Extensions";
			foreach (var f in GetFiles(baseDir, EXTENSION_SEARCH_PATTERN))
				yield return f;
			var extensionsSubDir = Path.Combine(baseDir, EXTENSIONS_SUBDIR);
			if (Directory.Exists(extensionsSubDir)) {
				foreach (var f in GetFiles(extensionsSubDir, EXTENSION_SEARCH_PATTERN))
					yield return f;
				foreach (var d in GetDirectories(extensionsSubDir)) {
					foreach (var f in GetFiles(d, EXTENSION_SEARCH_PATTERN))
						yield return f;
				}
			}
		}

		static string[] GetFiles(string dir, string searchPattern) {
			try {
				return Directory.GetFiles(dir, searchPattern);
			}
			catch {
				return Array.Empty<string>();
			}
		}

		static string[] GetDirectories(string dir) {
			try {
				return Directory.GetDirectories(dir);
			}
			catch {
				return Array.Empty<string>();
			}
		}

		bool CanLoadExtension(string file) {
			var xmlFile = file + ".xml";
			var config = ExtensionConfigReader.Read(xmlFile);
			return config.IsSupportedOSversion(Environment.OSVersion.Version) &&
				config.IsSupportedFrameworkVersion(Environment.Version) &&
				config.IsSupportedAppVersion(GetType().Assembly.GetName().Version!);
		}

		bool CanLoadExtension(Assembly asm) {
			var ourPublicKeyToken = GetType().Assembly.GetName().GetPublicKeyToken();
			var minimumVersion = new Version(5, 0, 0, 0);
			foreach (var a in asm.GetReferencedAssemblies()) {
				if (!Equals(ourPublicKeyToken, a.GetPublicKeyToken()))
					continue;
				if (a.Version < minimumVersion)
					return false;
			}
			return true;
		}

		static bool Equals(byte[]? a, byte[]? b) {
			if (a is null || b is null || a.Length != b.Length)
				return false;
			for (int i = 0; i < a.Length; i++) {
				if (a[i] != b[i])
					return false;
			}
			return true;
		}

		[return: MarshalAs(UnmanagedType.Bool)]
		[DllImport("user32")]
		static extern bool SetForegroundWindow(IntPtr hWnd);
		[DllImport("user32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
		[return: MarshalAs(UnmanagedType.Bool)]
		delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
		[DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
		static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
		[DllImport("user32", CharSet = CharSet.Auto)]
		static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, ref COPYDATASTRUCT lParam);
		[StructLayout(LayoutKind.Sequential)]
		struct COPYDATASTRUCT {
			public IntPtr dwData;
			public int cbData;
			public IntPtr lpData;
		}
		static readonly IntPtr COPYDATASTRUCT_dwData = new IntPtr(0x11C9B152);
		static readonly IntPtr COPYDATASTRUCT_result = new IntPtr(0x615F9D6E);
		const string COPYDATASTRUCT_HEADER = Constants.DnSpy;	// One line only

		void SwitchToOtherInstance() => EnumWindows(EnumWindowsHandler, IntPtr.Zero);

		unsafe bool EnumWindowsHandler(IntPtr hWnd, IntPtr lParam) {
			var sb = new StringBuilder(256);
			GetWindowText(hWnd, sb, sb.Capacity);
			if (sb.ToString().StartsWith(Constants.DnSpy + " ", StringComparison.Ordinal)) {
				var args = Environment.GetCommandLineArgs();
				args[0] = COPYDATASTRUCT_HEADER;
				var msg = string.Join(Environment.NewLine, args);
				COPYDATASTRUCT data;
				data.dwData = COPYDATASTRUCT_dwData;
				data.cbData = msg.Length * 2;
				fixed (void* pmsg = msg) {
					data.lpData = new IntPtr(pmsg);
					var res = SendMessage(hWnd, 0x4A, IntPtr.Zero, ref data);
					if (res == COPYDATASTRUCT_result) {
						if (this.args.Activate)
							SetForegroundWindow(hWnd);
						Environment.Exit(0);
					}
				}
			}

			return true;
		}

		unsafe IntPtr WndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam, ref bool handled) {
			if (msg != 0x4A)
				return IntPtr.Zero;

			var data = *(COPYDATASTRUCT*)lParam;
			if (data.dwData != COPYDATASTRUCT_dwData)
				return IntPtr.Zero;

			var argsString = new string((char*)data.lpData, 0, data.cbData / 2);
			var args = argsString.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
			if (args[0] != COPYDATASTRUCT_HEADER)
				return IntPtr.Zero;

			HandleAppArgs(new AppCommandLineArgs(args.Skip(1).ToArray()));
			handled = true;
			return COPYDATASTRUCT_result;
		}

		void App_Exit(object? sender, ControlledApplicationLifetimeExitEventArgs e) {
			extensionService?.OnAppExit();
			dsLoaderService?.Save();
			try {
				var settingsService = exportProvider?.GetExportedValue<SettingsService>();
				if (settingsService is not null)
					new XmlSettingsWriter(settingsService).Write();
			}
			catch {
			}
		}

		public override void OnFrameworkInitializationCompleted() {
			if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
				desktop.Exit += App_Exit;
				OnStartup(desktop);
			}
			base.OnFrameworkInitializationCompleted();
		}

		void OnStartup(IClassicDesktopStyleApplicationLifetime desktop) {
			if (!dnlib.Settings.IsThreadSafe)
				ErrorNotThreadSafe();

			if (initializeMEFTask is null) {
				bool readSettings = AskReadSettings();
				initializeMEFTask = Task.Run(() => InitializeMEF(readSettings, useCache: readSettings));
			}
			exportProvider = initializeMEFTask.GetAwaiter().GetResult();
			MetroWindow.UseCustomChrome = exportProvider.GetExportedValue<AvaloniaSettingsImpl>().UseCustomChrome;

			// The hand-off to a running instance uses Win32 window messages
			if (OperatingSystem.IsWindows() && args.SingleInstance && !exportProvider.GetExportedValue<AppSettingsImpl>().AllowMoreThanOneInstance)
				SwitchToOtherInstance();

			var cultureService = exportProvider.GetExportedValue<CultureService>();
			cultureService.Initialize(args);

			// Make sure IDpiService gets created before any MetroWindows
			exportProvider.GetExportedValue<IDpiService>();

			// It's needed very early, and an IAutoLoaded can't be used (it gets called too late for the first 64x64 image request)
			DsImageConverter.imageService = exportProvider.GetExportedValue<IImageService>();

			appWindow = exportProvider.GetExportedValue<AppWindow>();
			extensionService = exportProvider.GetExportedValue<ExtensionService>();
			dsLoaderService = exportProvider.GetExportedValue<IDsLoaderService>();

			extensionService.LoadedExtensions = loadedExtensions;
			appWindow.CommandLineArgs = args;

			var win = appWindow.InitializeMainWindow();
			desktop.MainWindow = win;
			if (OperatingSystem.IsWindows())
				Win32Properties.AddWndProcHookCallback(win, WndProc);
			dsLoaderService.OnAppLoaded += DsLoaderService_OnAppLoaded;
			dsLoaderService.Initialize(appWindow, win, args);
			extensionService.LoadExtensions(Styles, Resources.MergedDictionaries, DataTemplates);
			win.Show();
		}

		void DsLoaderService_OnAppLoaded(object? sender, EventArgs e) {
			startupStopwatch!.Stop();
			DnSpyEventSource.Log.StartupStop();
			var sw = startupStopwatch;
			startupStopwatch = null;

			if (args.ShowStartupTime)
				ShowElapsedTime(sw);

			dsLoaderService!.OnAppLoaded -= DsLoaderService_OnAppLoaded;
			appWindow!.AppLoaded = true;
			extensionService!.OnAppLoaded();
			HandleAppArgs(args);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static void ShowElapsedTime(Stopwatch sw) => MsgBox.Instance.Show($"{sw.ElapsedMilliseconds} ms, {sw.ElapsedTicks} ticks");

		void HandleAppArgs(IAppCommandLineArgs appArgs) {
			Debug2.Assert(exportProvider is not null);
			Debug2.Assert(appWindow is not null);
			if (appArgs.Activate && appWindow.MainWindow.WindowState == WindowState.Minimized)
				appWindow.MainWindow.WindowState = WindowState.Normal;

			var decompiler = GetDecompiler(appArgs.Language);
			if (decompiler is not null)
				exportProvider.GetExportedValue<IDecompilerService>().Decompiler = decompiler;

			if (appArgs.FullScreen is not null)
				appWindow.MainWindow.IsFullScreen = appArgs.FullScreen.Value;

			if (appArgs.NewTab)
				exportProvider.GetExportedValue<IDocumentTabService>().OpenEmptyTab();

			var files = appArgs.Filenames.ToArray();
			if (files.Length > 0) {
				var mruList = exportProvider.GetExportedValue<AssemblyExplorerMostRecentlyUsedList>();
				OpenDocumentsHelper.OpenDocuments(exportProvider.GetExportedValue<IDocumentTabService>().DocumentTreeView, appWindow.MainWindow, mruList, files, false);
			}

			// The files were lazily added to the treeview. Make sure they've been added to the TV
			// before we process the remaining command line args.
			if (files.Length > 0)
				Dispatcher.UIThread.Post(() => HandleAppArgs2(appArgs), DispatcherPriority.Background);
			else
				HandleAppArgs2(appArgs);
		}

		void HandleAppArgs2(IAppCommandLineArgs appArgs) {
			Debug2.Assert(exportProvider is not null);
			foreach (var handler in exportProvider.GetExports<IAppCommandLineArgsHandler>().OrderBy(a => a.Value.Order))
				handler.Value.OnNewArgs(appArgs);
		}

		IDecompiler? GetDecompiler(string language) {
			Debug2.Assert(exportProvider is not null);
			if (string.IsNullOrEmpty(language))
				return null;

			var decompilerService = exportProvider.GetExportedValue<IDecompilerService>();
			if (Guid.TryParse(language, out var guid)) {
				var lang = decompilerService.Find(guid);
				if (lang is not null)
					return lang;
			}

			return decompilerService.AllDecompilers.FirstOrDefault(a => StringComparer.OrdinalIgnoreCase.Equals(a.UniqueNameUI, language)) ??
				decompilerService.AllDecompilers.FirstOrDefault(a => StringComparer.OrdinalIgnoreCase.Equals(a.GenericNameUI, language));
		}
	}
}
