using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;

namespace W;

internal static class Wz
{
	private const string mk = "Control Panel\\NotifyIconSettings";

	public static HashSet<string> o()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tX());
			if (registryKey == null)
			{
				return hashSet;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name);
				object obj = registryKey2?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tZ());
				if (obj is int && (int)obj != 0 && registryKey2.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tN()) is string path)
				{
					hashSet.Add(Path.GetFileName(path).ToLowerInvariant());
				}
			}
		}
		catch (Exception ex) when ((ex is SecurityException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tl() + ex.Message);
		}
		return hashSet;
	}
}
