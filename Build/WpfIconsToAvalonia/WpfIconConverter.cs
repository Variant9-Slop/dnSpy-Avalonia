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
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace WpfIconsToAvalonia {
	/// <summary>
	/// Converts a WPF vector icon (<c>Viewbox</c> › <c>Rectangle</c> › <c>DrawingBrush</c> › <c>DrawingGroup</c>s of
	/// <c>GeometryDrawing</c>s, with the brushes and opacities as local resources) to an Avalonia XAML file whose root
	/// is a <c>DrawingImage</c>. Only the constructs the icons use are accepted; anything else throws
	/// <see cref="WpfIconConversionException"/>.
	/// </summary>
	public static class WpfIconConverter {
		const string WpfNamespace = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
		const string XamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";
		const string SystemNamespace = "clr-namespace:System;assembly=mscorlib";
		const string AvaloniaNamespace = "https://github.com/avaloniaui";

		static readonly XNamespace wpf = WpfNamespace;
		static readonly XNamespace xaml = XamlNamespace;
		static readonly XNamespace system = SystemNamespace;
		static readonly XNamespace avalonia = AvaloniaNamespace;

		static readonly XName xKey = xaml + "Key";
		static readonly XName xName = xaml + "Name";

		// WPF's default SolidColorBrush.Color (Colors.Transparent)
		const string WpfDefaultBrushColor = "#00FFFFFF";

		static readonly Regex dynamicResourceRegex = new Regex(@"^\{DynamicResource\s+([^\s{}=,]+)\s*\}$");
		static readonly Regex colorRegex = new Regex(@"^#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{8})$");

		abstract class Resource {
			public readonly XElement Element;
			protected Resource(XElement element) => Element = element;
		}

		sealed class BrushResource : Resource {
			public readonly string Color;
			public readonly double? Opacity;
			public BrushResource(XElement element, string color, double? opacity) : base(element) {
				Color = color;
				Opacity = opacity;
			}
		}

		sealed class DoubleResource : Resource {
			public readonly double Value;
			public DoubleResource(XElement element, double value) : base(element) => Value = value;
		}

		/// <summary>
		/// Converts a WPF icon
		/// </summary>
		/// <param name="wpfXaml">Contents of the WPF XAML file</param>
		/// <param name="sourceName">Name of the WPF XAML file, written into a comment in the output</param>
		/// <returns>Contents of the Avalonia XAML file</returns>
		public static string Convert(string wpfXaml, string sourceName) {
			if (wpfXaml is null)
				throw new ArgumentNullException(nameof(wpfXaml));
			if (sourceName is null)
				throw new ArgumentNullException(nameof(sourceName));

			XDocument doc;
			try {
				doc = XDocument.Parse(wpfXaml, LoadOptions.SetLineInfo);
			}
			catch (XmlException ex) {
				throw new WpfIconConversionException("Invalid XML: " + ex.Message, ex.LineNumber, ex.LinePosition, ex);
			}
			foreach (var node in doc.Nodes()) {
				if (node is not XElement && node is not XComment)
					throw Error(node, $"Unexpected {node.NodeType} node");
			}

			var viewbox = doc.Root!;
			CheckElement(viewbox, wpf + "Viewbox");
			CheckAttributes(viewbox, "Width", "Height");
			double width = GetLength(viewbox, "Width");
			double height = GetLength(viewbox, "Height");

			var rectangle = GetSingleChild(viewbox, wpf + "Rectangle");
			CheckAttributes(rectangle, "Width", "Height");
			if (GetLength(rectangle, "Width") != width || GetLength(rectangle, "Height") != height)
				throw Error(rectangle, "<Rectangle> and <Viewbox> must have the same Width and Height");

			var rectangleChildren = GetChildElements(rectangle);
			var resources = new Dictionary<string, Resource>(StringComparer.Ordinal);
			int fillIndex = 0;
			if (rectangleChildren.Count == 2) {
				CheckElement(rectangleChildren[0], wpf + "FrameworkElement.Resources");
				ReadResources(rectangleChildren[0], resources);
				fillIndex = 1;
			}
			else if (rectangleChildren.Count != 1)
				throw Error(rectangle, "<Rectangle> must contain an optional <FrameworkElement.Resources> followed by <Shape.Fill>");
			var fill = rectangleChildren[fillIndex];
			CheckElement(fill, wpf + "Shape.Fill");
			CheckAttributes(fill);

			var drawingBrush = GetSingleChild(fill, wpf + "DrawingBrush");
			CheckAttributes(drawingBrush, "Stretch");
			if (GetRequiredAttribute(drawingBrush, "Stretch") != "None")
				throw Error(drawingBrush, "<DrawingBrush> must have Stretch=\"None\"");
			var drawingProperty = GetSingleChild(drawingBrush, wpf + "DrawingBrush.Drawing");
			CheckAttributes(drawingProperty);
			var rootGroup = GetSingleChild(drawingProperty, wpf + "DrawingGroup");

			bool hasFrame = false;
			var avaloniaRootGroup = ConvertDrawingGroup(rootGroup, resources, width, height, ref hasFrame);
			// WPF centers the drawing's bounds in the rectangle (Stretch="None"). A drawing that covers exactly the
			// rectangle keeps its own coordinates, which is what the DrawingImage's Viewbox below reproduces. The
			// icons have a transparent "canvas" drawing for this.
			if (!hasFrame)
				throw Error(rootGroup, FormattableString.Invariant($"The drawing has no rectangle covering 0,0,{width},{height} (the transparent canvas), so its placement in the icon isn't fixed"));

			var drawingImage = new XElement(avalonia + "DrawingImage",
				new XAttribute("xmlns", AvaloniaNamespace),
				new XAttribute("Viewbox", FormattableString.Invariant($"0,0,{FormatDouble(width)},{FormatDouble(height)}")),
				avaloniaRootGroup);

			var settings = new XmlWriterSettings {
				Indent = true,
				IndentChars = "  ",
				NewLineChars = "\n",
				OmitXmlDeclaration = true,
			};
			var sb = new StringBuilder();
			using (var writer = XmlWriter.Create(new StringWriter(sb, CultureInfo.InvariantCulture), settings)) {
				writer.WriteComment($" Generated by WpfIconsToAvalonia from {sourceName}. Don't edit. ");
				drawingImage.WriteTo(writer);
			}
			sb.Append('\n');
			return sb.ToString();
		}

		static void ReadResources(XElement resourcesElement, Dictionary<string, Resource> resources) {
			CheckAttributes(resourcesElement);
			foreach (var elem in GetChildElements(resourcesElement)) {
				Resource resource;
				if (elem.Name == wpf + "SolidColorBrush") {
					CheckAttributes(elem, xKey, "Color", "Opacity");
					var colorAttr = elem.Attribute("Color");
					string color;
					if (colorAttr is null)
						color = WpfDefaultBrushColor;
					else {
						var match = colorRegex.Match(colorAttr.Value);
						if (!match.Success)
							throw Error(colorAttr, $"Unsupported color \"{colorAttr.Value}\" (only #RRGGBB and #AARRGGBB are supported)");
						var hex = match.Groups[1].Value.ToUpperInvariant();
						color = "#" + (hex.Length == 6 ? "FF" + hex : hex);
					}
					var opacityAttr = elem.Attribute("Opacity");
					double? opacity = opacityAttr is null ? null : ParseOpacity(opacityAttr, opacityAttr.Value);
					CheckNoChildren(elem);
					resource = new BrushResource(elem, color, opacity);
				}
				else if (elem.Name == system + "Double") {
					CheckAttributes(elem, xKey);
					double value = ParseOpacity(elem, GetText(elem));
					resource = new DoubleResource(elem, value);
				}
				else
					throw Error(elem, $"Unsupported resource <{elem.Name.LocalName}> ({elem.Name.NamespaceName})");

				var key = GetRequiredAttribute(elem, xKey);
				if (resources.ContainsKey(key))
					throw Error(elem, $"Duplicate resource key \"{key}\"");
				resources.Add(key, resource);
			}
		}

		static XElement ConvertDrawingGroup(XElement group, Dictionary<string, Resource> resources, double width, double height, ref bool hasFrame) {
			CheckElement(group, wpf + "DrawingGroup");
			// x:Name is only a label from the icon editor; nothing refers to it
			CheckAttributes(group, xName, "Opacity");
			var result = new XElement(avalonia + "DrawingGroup");
			var opacityAttr = group.Attribute("Opacity");
			if (opacityAttr is not null) {
				var resource = GetResource<DoubleResource>(opacityAttr, resources, "Double");
				result.Add(new XAttribute("Opacity", FormatDouble(resource.Value)));
			}
			foreach (var child in GetChildElements(group)) {
				if (child.Name == wpf + "DrawingGroup")
					result.Add(ConvertDrawingGroup(child, resources, width, height, ref hasFrame));
				else if (child.Name == wpf + "GeometryDrawing")
					result.Add(ConvertGeometryDrawing(child, resources, width, height, ref hasFrame));
				else
					throw Error(child, $"Unsupported drawing <{child.Name.LocalName}> ({child.Name.NamespaceName})");
			}
			return result;
		}

		static XElement ConvertGeometryDrawing(XElement drawing, Dictionary<string, Resource> resources, double width, double height, ref bool hasFrame) {
			CheckAttributes(drawing, "Brush", "Geometry");
			CheckNoChildren(drawing);
			var brush = GetResource<BrushResource>(GetRequiredAttributeNode(drawing, "Brush"), resources, "SolidColorBrush");
			var geometryAttr = GetRequiredAttributeNode(drawing, "Geometry");
			var geometry = geometryAttr.Value;
			if (!PathMarkup.TryParse(geometry, out var pathError, out var polygons))
				throw Error(geometryAttr, $"Unsupported geometry \"{geometry}\": {pathError}");
			if (PathMarkup.IsRectangle(polygons, width, height))
				hasFrame = true;

			var avaloniaBrush = new XElement(avalonia + "SolidColorBrush", new XAttribute("Color", brush.Color));
			if (brush.Opacity is double opacity)
				avaloniaBrush.Add(new XAttribute("Opacity", FormatDouble(opacity)));
			return new XElement(avalonia + "GeometryDrawing",
				new XAttribute("Geometry", geometry),
				new XElement(avalonia + "GeometryDrawing.Brush", avaloniaBrush));
		}

		static T GetResource<T>(XAttribute attr, Dictionary<string, Resource> resources, string expectedType) where T : Resource {
			var match = dynamicResourceRegex.Match(attr.Value);
			if (!match.Success)
				throw Error(attr, $"Unsupported value \"{attr.Value}\" for {attr.Name.LocalName} (only {{DynamicResource key}} referring to a local resource is supported)");
			var key = match.Groups[1].Value;
			if (!resources.TryGetValue(key, out var resource))
				throw Error(attr, $"Resource \"{key}\" isn't defined in the icon");
			if (resource is not T result)
				throw Error(attr, $"Resource \"{key}\" must be a {expectedType}, but it's a <{resource.Element.Name.LocalName}>");
			return result;
		}

		static double ParseOpacity(XObject node, string text) {
			if (!TryParseDouble(text, out double value) || value < 0 || value > 1)
				throw Error(node, $"Unsupported opacity \"{text}\" (must be a number from 0 to 1)");
			return value;
		}

		static double GetLength(XElement elem, string name) {
			var attr = GetRequiredAttributeNode(elem, name);
			if (!TryParseDouble(attr.Value, out double value) || value <= 0)
				throw Error(attr, $"Unsupported {name} \"{attr.Value}\" (must be a positive number without a unit)");
			return value;
		}

		static bool TryParseDouble(string text, out double value) =>
			double.TryParse(text.Trim(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out value) &&
			!double.IsNaN(value) && !double.IsInfinity(value);

		static string FormatDouble(double value) => value.ToString("R", CultureInfo.InvariantCulture);

		static string GetText(XElement elem) {
			var sb = new StringBuilder();
			foreach (var node in elem.Nodes()) {
				if (node is XText text)
					sb.Append(text.Value);
				else if (node is not XComment)
					throw Error(node, $"<{elem.Name.LocalName}> may only contain text");
			}
			return sb.ToString();
		}

		static void CheckElement(XElement elem, XName expected) {
			if (elem.Name != expected)
				throw Error(elem, $"Expected <{expected.LocalName}> ({expected.NamespaceName}), found <{elem.Name.LocalName}> ({elem.Name.NamespaceName})");
		}

		static void CheckAttributes(XElement elem, params XName[] allowed) {
			foreach (var attr in elem.Attributes()) {
				if (attr.IsNamespaceDeclaration) {
					if (attr.Value != WpfNamespace && attr.Value != XamlNamespace && attr.Value != SystemNamespace)
						throw Error(attr, $"Unsupported XML namespace \"{attr.Value}\"");
				}
				else if (!allowed.Contains(attr.Name))
					throw Error(attr, $"Unsupported attribute {FormatName(attr.Name)} on <{elem.Name.LocalName}>");
			}
		}

		static string FormatName(XName name) =>
			name.Namespace == XNamespace.None ? name.LocalName :
			name.Namespace == xaml ? "x:" + name.LocalName :
			"{" + name.NamespaceName + "}" + name.LocalName;

		static string GetRequiredAttribute(XElement elem, XName name) => GetRequiredAttributeNode(elem, name).Value;

		static XAttribute GetRequiredAttributeNode(XElement elem, XName name) =>
			elem.Attribute(name) ?? throw Error(elem, $"<{elem.Name.LocalName}> is missing the {FormatName(name)} attribute");

		static XElement GetSingleChild(XElement parent, XName expected) {
			var children = GetChildElements(parent);
			if (children.Count != 1)
				throw Error(parent, $"<{parent.Name.LocalName}> must contain exactly one <{expected.LocalName}>");
			CheckElement(children[0], expected);
			return children[0];
		}

		static void CheckNoChildren(XElement elem) {
			if (GetChildElements(elem).Count != 0)
				throw Error(elem, $"<{elem.Name.LocalName}> must not have child elements");
		}

		static List<XElement> GetChildElements(XElement elem) {
			var list = new List<XElement>();
			foreach (var node in elem.Nodes()) {
				switch (node) {
				case XElement child:
					list.Add(child);
					break;
				case XText text when string.IsNullOrWhiteSpace(text.Value):
				case XComment:
					break;
				default:
					throw Error(node, $"Unexpected {node.NodeType} node in <{elem.Name.LocalName}>");
				}
			}
			return list;
		}

		static WpfIconConversionException Error(XObject node, string message) {
			var lineInfo = (IXmlLineInfo)node;
			return new WpfIconConversionException(message, lineInfo.LineNumber, lineInfo.LinePosition);
		}
	}
}
