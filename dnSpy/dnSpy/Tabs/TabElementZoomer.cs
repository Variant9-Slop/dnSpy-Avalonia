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
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Controls;

namespace dnSpy.Tabs {
	sealed class TabElementZoomer : IDisposable {
		readonly List<(ICommand command, KeyModifiers modifiers, Key key)> keyBindings;
		Control? zoomElement;
		IUIObjectProvider? uiObjectProvider;
		IZoomable? zoomable;

		// The zoom as a scale transform, null at 100%. The host that shows the element applies it as the layout
		// transform of the content it shows (a LayoutTransformControl).
		public ITransform? ZoomTransform { get; private set; }
		public event EventHandler? ZoomTransformChanged;

		public TabElementZoomer() {
			keyBindings = new List<(ICommand command, KeyModifiers modifiers, Key key)>();
			ResetBindings();
		}

		void ResetBindings() {
			keyBindings.Clear();

			ICommand cmd;
			cmd = new RelayCommand(a => ZoomIncrease());
			keyBindings.Add((cmd, KeyModifiers.Control, Key.OemPlus));
			keyBindings.Add((cmd, KeyModifiers.Control, Key.Add));
			cmd = new RelayCommand(a => ZoomDecrease());
			keyBindings.Add((cmd, KeyModifiers.Control, Key.OemMinus));
			keyBindings.Add((cmd, KeyModifiers.Control, Key.Subtract));
			cmd = new RelayCommand(a => ZoomReset());
			keyBindings.Add((cmd, KeyModifiers.Control, Key.D0));
			keyBindings.Add((cmd, KeyModifiers.Control, Key.NumPad0));
		}

		public void InstallZoom(IUIObjectProvider provider, Control? elem) {
			var zoomable = (provider as IZoomableProvider)?.Zoomable ?? provider as IZoomable;
			if (zoomable is not null)
				InstallScaleCore(provider, zoomable);
			else
				InstallScaleCore(provider, elem);
		}

		void InstallScaleCore(IUIObjectProvider provider, IZoomable zoomable) {
			UninstallScale();
			if (zoomable is null)
				return;
			this.zoomable = zoomable;
			SetZoomValue(zoomable.ZoomValue, force: true);
		}

		void InstallScaleCore(IUIObjectProvider provider, Control? elem) {
			UninstallScale();
			zoomElement = elem;
			uiObjectProvider = provider;
			if (zoomElement is null)
				return;
			zoomElement.AddHandler(InputElement.PointerWheelChangedEvent, ZoomElement_PreviewMouseWheel, RoutingStrategies.Tunnel);
			foreach (var b in keyBindings)
				ControlCommands.AddKey(zoomElement, b.command, b.modifiers, b.key);
			SetZoomValue(ZoomValue, force: true);
		}

		void UninstallScale() {
			zoomable = null;
			uiObjectProvider = null;
			if (zoomElement is null)
				return;
			zoomElement.RemoveHandler(InputElement.PointerWheelChangedEvent, ZoomElement_PreviewMouseWheel);
			foreach (var b in keyBindings)
				ControlCommands.RemoveKey(zoomElement, b.command, b.modifiers, b.key);
			zoomElement = null;
			SetZoomTransform(null);
			ResetBindings();
		}

		void ZoomElement_PreviewMouseWheel(object? sender, PointerWheelEventArgs e) {
			if (e.KeyModifiers != KeyModifiers.Control)
				return;

			ZoomMouseWheel(e.Delta.Y);
			e.Handled = true;
		}

		void ZoomMouseWheel(double delta) {
			if (delta > 0)
				ZoomIncrease();
			else if (delta < 0)
				ZoomDecrease();
		}

		void ZoomIncrease() => ZoomValue = ZoomSelector.ZoomIn(ZoomValue * 100) / 100;
		void ZoomDecrease() => ZoomValue = ZoomSelector.ZoomOut(ZoomValue * 100) / 100;
		void ZoomReset() => ZoomValue = 1;

		public double ZoomValue {
			get => zoomable?.ZoomValue ?? currentZoomValue;
			set => SetZoomValue(value, force: false);
		}
		double currentZoomValue = 1;

		void SetZoomValue(double value, bool force) {
			var newZoomValue = value;
			if (double.IsNaN(newZoomValue) || Math.Abs(newZoomValue - 1.0) < 0.05)
				newZoomValue = 1.0;

			if (newZoomValue < ZoomSelector.MinZoomLevel / 100)
				newZoomValue = ZoomSelector.MinZoomLevel / 100;
			else if (newZoomValue > ZoomSelector.MaxZoomLevel / 100)
				newZoomValue = ZoomSelector.MaxZoomLevel / 100;

			if (!force && currentZoomValue == newZoomValue)
				return;

			currentZoomValue = newZoomValue;

			if (zoomElement is not null)
				AddScaleTransform();
		}

		void AddScaleTransform() {
			Debug2.Assert(zoomElement is not null);
			SetZoomTransform(currentZoomValue == 1 ? null : new ImmutableTransform(Matrix.CreateScale(currentZoomValue, currentZoomValue)));
			DsImage.SetZoom(zoomElement, currentZoomValue);
		}

		void SetZoomTransform(ITransform? transform) {
			if (ZoomTransform == transform)
				return;
			ZoomTransform = transform;
			ZoomTransformChanged?.Invoke(this, EventArgs.Empty);
		}

		public void Dispose() => UninstallScale();
	}
}
