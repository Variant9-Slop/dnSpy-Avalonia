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
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.MainApp.Settings {
	[Export(typeof(IAppSettingsPageProvider))]
	sealed class AvaloniaAppSettingsPageProvider : IAppSettingsPageProvider {
		readonly AvaloniaSettingsImpl avaloniaSettings;

		[ImportingConstructor]
		AvaloniaAppSettingsPageProvider(AvaloniaSettingsImpl avaloniaSettings) => this.avaloniaSettings = avaloniaSettings;

		public IEnumerable<AppSettingsPage> Create() {
			yield return new AvaloniaAppSettingsPage(avaloniaSettings);
		}
	}

	sealed class AvaloniaAppSettingsPage : AppSettingsPage {
		readonly AvaloniaSettingsImpl _global_settings;

		public override Guid Guid => new Guid("2AC34CA8-4F35-4B77-BECA-E154B5699E13");
		public AvaloniaSettings Settings { get; }
		public override double Order => AppSettingsConstants.ORDER_AVALONIA;
		public override string Title => dnSpy_Resources.AvaloniaOptDlgTab;
		public override object? UIObject => this;

		public AvaloniaAppSettingsPage(AvaloniaSettingsImpl avaloniaSettings) {
			_global_settings = avaloniaSettings;
			Settings = avaloniaSettings.Clone();
		}

		public override void OnApply() => Settings.CopyTo(_global_settings);
	}
}
