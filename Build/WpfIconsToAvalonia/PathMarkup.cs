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
using System.Text.RegularExpressions;

namespace WpfIconsToAvalonia {
	/// <summary>
	/// Checks path markup (<c>F1 M 0,0 L 16,0 …</c>), the geometry syntax WPF and Avalonia share
	/// </summary>
	static class PathMarkup {
		static readonly Regex tokenRegex = new Regex(@"\G[\s,]*(?:([A-Za-z])|([+\-]?(?:\d+\.?\d*|\.\d+)(?:[eE][+\-]?\d+)?))");
		static readonly Regex trailingRegex = new Regex(@"\G[\s,]*$");

		readonly struct Token {
			public readonly char Command;
			public readonly double Number;
			public readonly string Text;
			public bool IsCommand => Command != '\0';
			public Token(char command, double number, string text) {
				Command = command;
				Number = number;
				Text = text;
			}
		}

		/// <summary>
		/// Parses path markup
		/// </summary>
		/// <param name="markup">Path markup</param>
		/// <param name="error">Set to the reason the markup is invalid</param>
		/// <param name="polygons">Set to each figure's vertices if every figure is made of straight lines and closed, else null</param>
		/// <returns>true if it's valid path markup</returns>
		public static bool TryParse(string markup, out string? error, out List<List<(double X, double Y)>>? polygons) {
			polygons = null;
			if (!TryTokenize(markup, out var tokens, out error))
				return false;

			int index = 0;
			if (index < tokens.Count && tokens[index].Command == 'F') {
				index++;
				if (index >= tokens.Count || tokens[index].IsCommand || (tokens[index].Text != "0" && tokens[index].Text != "1")) {
					error = "F must be followed by 0 or 1";
					return false;
				}
				index++;
			}
			if (index >= tokens.Count || char.ToUpperInvariant(tokens[index].Command) != 'M') {
				error = "The path must start with a move (M or m)";
				return false;
			}

			var figures = new List<List<(double X, double Y)>>();
			List<(double X, double Y)>? figure = null;
			bool allPolygons = true;
			bool figureClosed = true;
			double x = 0, y = 0, startX = 0, startY = 0;
			while (index < tokens.Count) {
				var commandToken = tokens[index++];
				if (!commandToken.IsCommand) {
					error = $"Expected a command, found \"{commandToken.Text}\"";
					return false;
				}
				char command = commandToken.Command;
				char upper = char.ToUpperInvariant(command);
				bool relative = command != upper;
				int argCount = upper switch {
					'M' or 'L' or 'T' => 2,
					'H' or 'V' => 1,
					'C' => 6,
					'Q' or 'S' => 4,
					'A' => 7,
					'Z' => 0,
					_ => -1,
				};
				if (argCount < 0) {
					error = $"Unknown command '{command}'";
					return false;
				}

				if (upper == 'Z') {
					figureClosed = true;
					x = startX;
					y = startY;
					continue;
				}

				bool first = true;
				do {
					var args = new double[argCount];
					for (int i = 0; i < argCount; i++) {
						if (index >= tokens.Count || tokens[index].IsCommand) {
							error = $"Command '{command}' needs {argCount} numbers";
							return false;
						}
						if (upper == 'A' && (i == 3 || i == 4) && tokens[index].Text != "0" && tokens[index].Text != "1") {
							error = $"Arc flag \"{tokens[index].Text}\" must be 0 or 1";
							return false;
						}
						args[i] = tokens[index++].Number;
					}

					// Coordinate pairs after a move are lines
					char segment = upper == 'M' && !first ? 'L' : upper;
					double newX = x, newY = y;
					switch (segment) {
					case 'H':
						newX = relative ? x + args[0] : args[0];
						break;
					case 'V':
						newY = relative ? y + args[0] : args[0];
						break;
					default:
						newX = relative ? x + args[argCount - 2] : args[argCount - 2];
						newY = relative ? y + args[argCount - 1] : args[argCount - 1];
						break;
					}

					if (segment == 'M') {
						if (!figureClosed)
							allPolygons = false;
						figure = new List<(double X, double Y)> { (newX, newY) };
						figures.Add(figure);
						figureClosed = false;
						startX = newX;
						startY = newY;
					}
					else if (segment == 'L' || segment == 'H' || segment == 'V')
						figure!.Add((newX, newY));
					else
						allPolygons = false;
					x = newX;
					y = newY;
					first = false;
				} while (index < tokens.Count && !tokens[index].IsCommand);
			}
			if (!figureClosed)
				allPolygons = false;

			error = null;
			if (allPolygons) {
				foreach (var f in figures) {
					if (f.Count > 1 && f[f.Count - 1] == f[0])
						f.RemoveAt(f.Count - 1);
				}
				polygons = figures;
			}
			return true;
		}

		/// <summary>
		/// true if the markup is a single closed rectangle with the corners 0,0 and <paramref name="width"/>,<paramref name="height"/>
		/// </summary>
		public static bool IsRectangle(List<List<(double X, double Y)>>? polygons, double width, double height) {
			if (polygons is null || polygons.Count != 1 || polygons[0].Count != 4)
				return false;
			var points = polygons[0];
			var corners = new[] { (0d, 0d), (width, 0d), (width, height), (0d, height) };
			if (!corners.All(c => points.Contains(c)))
				return false;
			for (int i = 0; i < points.Count; i++) {
				var a = points[i];
				var b = points[(i + 1) % points.Count];
				// Each edge is horizontal or vertical, so the corners are visited in order around the rectangle
				if ((a.X == b.X) == (a.Y == b.Y))
					return false;
			}
			return true;
		}

		static bool TryTokenize(string markup, out List<Token> tokens, out string? error) {
			tokens = new List<Token>();
			int pos = 0;
			while (true) {
				if (trailingRegex.Match(markup, pos).Success)
					break;
				var match = tokenRegex.Match(markup, pos);
				if (!match.Success) {
					error = $"Unexpected character '{markup[SkipSeparators(markup, pos)]}' at offset {SkipSeparators(markup, pos)}";
					return false;
				}
				if (match.Groups[1].Success)
					tokens.Add(new Token(match.Groups[1].Value[0], 0, match.Groups[1].Value));
				else {
					var text = match.Groups[2].Value;
					var number = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
					if (double.IsInfinity(number)) {
						error = $"Number \"{text}\" is out of range";
						return false;
					}
					tokens.Add(new Token('\0', number, text));
				}
				pos = match.Index + match.Length;
			}
			error = null;
			return true;
		}

		static int SkipSeparators(string s, int pos) {
			while (pos < s.Length && (char.IsWhiteSpace(s[pos]) || s[pos] == ','))
				pos++;
			return pos;
		}
	}
}
