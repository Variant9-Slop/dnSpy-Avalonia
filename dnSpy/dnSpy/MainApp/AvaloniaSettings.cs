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
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings;

namespace dnSpy.MainApp {
	class AvaloniaSettings : ViewModelBase {
		public bool UseCustomChrome {
			get => useCustomChrome;
			set {
				if (useCustomChrome != value) {
					useCustomChrome = value;
					OnPropertyChanged(nameof(UseCustomChrome));
				}
			}
		}
		bool useCustomChrome = true;

		public AvaloniaSettings Clone() => CopyTo(new AvaloniaSettings());

		public AvaloniaSettings CopyTo(AvaloniaSettings other) {
			other.UseCustomChrome = UseCustomChrome;
			return other;
		}
	}

	[Export]
	sealed class AvaloniaSettingsImpl : AvaloniaSettings {
		static readonly Guid SETTINGS_GUID = new Guid("F33E5B82-3BCF-42F9-BC42-B6C7D0CDEF16");

		readonly ISettingsService settingsService;

		[ImportingConstructor]
		AvaloniaSettingsImpl(ISettingsService settingsService) {
			this.settingsService = settingsService;

			var sect = settingsService.GetOrCreateSection(SETTINGS_GUID);
			UseCustomChrome = sect.Attribute<bool?>(nameof(UseCustomChrome)) ?? UseCustomChrome;
			PropertyChanged += AvaloniaSettingsImpl_PropertyChanged;
		}

		void AvaloniaSettingsImpl_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
			var sect = settingsService.RecreateSection(SETTINGS_GUID);
			sect.Attribute(nameof(UseCustomChrome), UseCustomChrome);
		}
	}
}
