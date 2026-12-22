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
using dnSpy.Contracts.Hex;

namespace dnSpy.Debugger.ToolWindows.Memory {
	/// <summary>
	/// The readable memory areas of a Linux process
	/// </summary>
	sealed class LinuxMemoryAreas {
		// A search asks for every area it reads
		const int MaxAgeMilliseconds = 1000;

		readonly string filename;
		readonly HexPosition endAddress;
		readonly object lockObj;
		List<HexSpan>? areas;
		long? lastReadTime;

		public LinuxMemoryAreas(int pid, HexPosition endAddress) {
			filename = $"/proc/{pid}/maps";
			this.endAddress = endAddress;
			lockObj = new object();
		}

		/// <summary>
		/// Gets the readable area or the gap that contains <paramref name="position"/>. Returns null if the areas
		/// can't be read, eg. if the process has exited.
		/// </summary>
		/// <param name="position">Position, less than the end address</param>
		/// <returns></returns>
		public HexSpanInfo? TryGetSpanInfo(HexPosition position) {
			var areas = GetAreas();
			if (areas is null)
				return null;

			// Find the first area that ends after the position
			int lo = 0, hi = areas.Count;
			while (lo < hi) {
				int mid = (lo + hi) / 2;
				if (areas[mid].End <= position)
					lo = mid + 1;
				else
					hi = mid;
			}
			if (lo < areas.Count && areas[lo].Contains(position))
				return new HexSpanInfo(areas[lo], HexSpanInfoFlags.HasData);
			var start = lo == 0 ? HexPosition.Zero : areas[lo - 1].End;
			var end = lo == areas.Count ? endAddress : areas[lo].Start;
			return new HexSpanInfo(HexSpan.FromBounds(start, end), HexSpanInfoFlags.None);
		}

		List<HexSpan>? GetAreas() {
			lock (lockObj) {
				if (lastReadTime is null || Environment.TickCount64 - lastReadTime >= MaxAgeMilliseconds) {
					areas = ReadAreas();
					lastReadTime = Environment.TickCount64;
				}
				return areas;
			}
		}

		List<HexSpan>? ReadAreas() {
			var result = new List<HexSpan>();
			try {
				// Sorted by address, eg. "7f0c5a000000-7f0c5a021000 rw-p 00000000 00:00 0"
				foreach (var line in File.ReadLines(filename)) {
					int dash = line.IndexOf('-');
					int space = line.IndexOf(' ');
					HexPosition start = ulong.Parse(line.AsSpan(0, dash), NumberStyles.HexNumber);
					HexPosition end = ulong.Parse(line.AsSpan(dash + 1, space - dash - 1), NumberStyles.HexNumber);
					if (start >= endAddress)
						break;
					if (line[space + 1] != 'r')
						continue;
					end = HexPosition.Min(end, endAddress);
					// An area that grows while the file is read can overlap the previous line
					if (result.Count > 0 && start <= result[^1].End)
						result[^1] = HexSpan.FromBounds(result[^1].Start, HexPosition.Max(result[^1].End, end));
					else
						result.Add(HexSpan.FromBounds(start, end));
				}
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
				return null;
			}
			return result;
		}
	}
}
