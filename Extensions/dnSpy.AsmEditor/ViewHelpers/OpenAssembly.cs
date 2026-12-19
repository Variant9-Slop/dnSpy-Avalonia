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
using System.Linq;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.MVVM;

namespace dnSpy.AsmEditor.ViewHelpers {
	sealed class OpenAssembly : IOpenAssembly {
		readonly IDsDocumentService documentService;

		public OpenAssembly(IDsDocumentService documentService) => this.documentService = documentService;

		public IDsDocument? Open() => Open(false).FirstOrDefault();
		public IDsDocument[] OpenMany() => Open(true);

		IDsDocument[] Open(bool many) {
			var pickFilename = new PickFilename();
			string[] fileNames;
			if (many)
				fileNames = pickFilename.GetFilenames(null, null, PickFilenameConstants.DotNetAssemblyOrModuleFilter);
			else {
				var fileName = pickFilename.GetFilename(null, null, PickFilenameConstants.DotNetAssemblyOrModuleFilter);
				fileNames = fileName is null ? Array.Empty<string>() : new[] { fileName };
			}
			if (fileNames.Length == 0)
				return Array.Empty<IDsDocument>();

			var list = new List<IDsDocument>(fileNames.Length);
			foreach (var filename in fileNames) {
				var info = DsDocumentInfo.CreateDocument(filename);
				var file = documentService.TryGetOrCreate(info);
				if (file is not null)
					list.Add(file);
			}
			return list.ToArray();
		}
	}
}
