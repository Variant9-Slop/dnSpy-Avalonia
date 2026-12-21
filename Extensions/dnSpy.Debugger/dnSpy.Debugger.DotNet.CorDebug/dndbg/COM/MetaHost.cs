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

#nullable disable
using System;
using System.Runtime.InteropServices;
using System.Security;
using dndbg.COM.CorDebug;

namespace dndbg.COM.MetaHost {
	enum METAHOST_POLICY_FLAGS {
		METAHOST_POLICY_HIGHCOMPAT,
		METAHOST_POLICY_APPLY_UPGRADE_POLICY = 8,
		METAHOST_POLICY_EMULATE_EXE_LAUNCH = 16,
		METAHOST_POLICY_SHOW_ERROR_DIALOG = 32,
		METAHOST_POLICY_USE_PROCESS_IMAGE_PATH = 64,
		METAHOST_POLICY_ENSURE_SKU_SUPPORTED = 128,
		METAHOST_POLICY_IGNORE_ERROR_MODE = 4096
	}
	[Guid("00000100-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport, SuppressUnmanagedCodeSecurity]
	interface IEnumUnknown {
		[PreserveSig]
		int Next(uint celt, [MarshalAs(UnmanagedType.Interface)] out object rgelt, out uint pceltFetched);
		void Skip(uint celt);
		void Reset();
		void Clone([MarshalAs(UnmanagedType.Interface)] out IEnumUnknown ppenum);
	}
	[Guid("D332DB9E-B9B3-4125-8207-A14884F53216"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport, SuppressUnmanagedCodeSecurity]
	interface ICLRMetaHost {
		[return: MarshalAs(UnmanagedType.Interface)]
		object GetRuntime([MarshalAs(UnmanagedType.LPWStr)] string pwzVersion, ref Guid riid);
		void GetVersionFromFile([MarshalAs(UnmanagedType.LPWStr)] string pwzFilePath, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] char[] pwzBuffer, ref uint pcchBuffer);
		[PreserveSig]
		int EnumerateInstalledRuntimes([MarshalAs(UnmanagedType.Interface)] out IEnumUnknown ppEnumerator);
		[PreserveSig]
		int EnumerateLoadedRuntimes(IntPtr hndProcess, [MarshalAs(UnmanagedType.Interface)] out IEnumUnknown ppEnumerator);
		void RequestRuntimeLoadedNotification([MarshalAs(UnmanagedType.Interface)] ICLRMetaHost pCallbackFunction);
		IntPtr QueryLegacyV2RuntimeBinding(ref Guid riid);
		void ExitProcess(int iExitCode);
	}
	[Guid("BD39D1D2-BA2F-486A-89B0-B4B0CB466891"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport, SuppressUnmanagedCodeSecurity]
	interface ICLRRuntimeInfo {
		[PreserveSig]
		int GetVersionString([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] char[] pwzBuffer, ref uint pcchBuffer);
		[PreserveSig]
		int GetRuntimeDirectory([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] char[] pwzBuffer, ref uint pcchBuffer);
		int IsLoaded(IntPtr hndProcess);
		void LoadErrorString(uint iResourceID, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] char[] pwzBuffer, ref uint pcchBuffer, int iLocaleID);
		IntPtr LoadLibrary([MarshalAs(UnmanagedType.LPWStr)] string pwzDllName);
		IntPtr GetProcAddress([MarshalAs(UnmanagedType.LPStr)] string pszProcName);
		[return: MarshalAs(UnmanagedType.Interface)]
		object GetInterface(ref Guid rclsid, ref Guid riid);
		int IsLoadable();
		void SetDefaultStartupFlags(uint dwStartupFlags, [MarshalAs(UnmanagedType.LPWStr)] string pwzHostConfigFile);
		void GetDefaultStartupFlags(out uint pdwStartupFlags, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] char[] pwzHostConfigFile, ref uint pcchHostConfigFile);
		void BindAsLegacyV2Runtime();
		void IsStarted(out int pbStarted, out uint pdwStartupFlags);
	}
	[Guid("E2190695-77B2-492E-8E14-C4B3A7FDD593"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport, SuppressUnmanagedCodeSecurity]
	interface ICLRMetaHostPolicy {
		[return: MarshalAs(UnmanagedType.Interface)]
		object GetRequestedRuntime(METAHOST_POLICY_FLAGS dwPolicyFlags, [MarshalAs(UnmanagedType.LPWStr)] string pwzBinary, [MarshalAs(UnmanagedType.Interface)] IStream pCfgStream, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] [Out] char[] pwzVersion, ref uint pcchVersion, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 6)] [Out] char[] pwzImageVersion, ref uint pcchImageVersion, out uint pdwConfigFlags, ref Guid riid);
	}
	[Guid("E04E2FF1-DCFD-45D5-BCD1-16FFF2FAF7BA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport, SuppressUnmanagedCodeSecurity]
	interface ICLRDebuggingLibraryProvider2 {
		[PreserveSig]
		int ProvideLibrary2([MarshalAs(UnmanagedType.LPWStr)] string pwszFileName, int dwTimestamp, int dwSizeOfImage, out IntPtr ppResolvedModulePath);
	}
	[Guid("DE3AAB18-46A0-48B4-BF0D-2C336E69EA1B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport, SuppressUnmanagedCodeSecurity]
	interface ICLRDebuggingLibraryProvider3 {
		[PreserveSig]
		int ProvideWindowsLibrary([MarshalAs(UnmanagedType.LPWStr)] string pwszFileName, [MarshalAs(UnmanagedType.LPWStr)] string pwszRuntimeModule, LIBRARY_PROVIDER_INDEX_TYPE indexType, int dwTimestamp, int dwSizeOfImage, out IntPtr ppResolvedModulePath);
		[PreserveSig]
		int ProvideUnixLibrary([MarshalAs(UnmanagedType.LPWStr)] string pwszFileName, [MarshalAs(UnmanagedType.LPWStr)] string pwszRuntimeModule, LIBRARY_PROVIDER_INDEX_TYPE indexType, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] byte[] pbBuildId, int iBuildIdSize, out IntPtr ppResolvedModulePath);
	}
	enum LIBRARY_PROVIDER_INDEX_TYPE {
		Unknown,
		Identity,
		Runtime,
	}
}
