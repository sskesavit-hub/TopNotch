using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using Z;
using v;

namespace W;

internal static class Wq
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<string, string> ReZ;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v ReN = new v();

		public static Func<string, bool> Rel;

		internal bool o(string P_0)
		{
			return P_0.Length > 0;
		}
	}

	private const string nn = "shell:AppsFolder\\";

	private const string nJ = "HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Taskband";

	private static ulong nm;

	private static bool nz;

	[SpecialName]
	public static string o__dup100248()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ed());
	}

	public static IReadOnlyList<Wc> v__dup100252()
	{
		try
		{
			string[] array = (Directory.Exists(o__dup100248()) ? Directory.GetFiles(o__dup100248(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zo()).Select(Path.GetFileName).OfType<string>()
				.ToArray() : Array.Empty<string>());
			List<Wc> list = new List<Wc>();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (vz item in vG.o__dup371(R(), array))
			{
				Wc wc = (item.R() ? new Wc(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO() + item.v(), Zg.o__dup100257(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO() + item.v()) ?? o__dup100249(item.v()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) : new Wc(Path.Combine(o__dup100248(), item.v()), Path.GetFileNameWithoutExtension(item.v()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				string text = o__dup100251(wc);
				if (text == null || text.Length <= 0 || hashSet.Add(text))
				{
					list.Add(wc);
				}
			}
			return list;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eH() + ex.Message);
			return Array.Empty<Wc>();
		}
	}

	private static byte[]? R()
	{
		try
		{
			return Registry.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ec(), null) as byte[];
		}
		catch (Exception ex) when ((ex is SecurityException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return null;
		}
	}

	public static bool Q()
	{
		byte[]? obj = R() ?? Array.Empty<byte>();
		ulong num = 14695981039346656037uL;
		byte[] array = obj;
		foreach (byte b in array)
		{
			num = (num ^ b) * 1099511628211L;
		}
		bool result = nz && num != nm;
		nm = num;
		nz = true;
		return result;
	}

	private static string o__dup100249(string P_0)
	{
		string text = P_0.Split('!')[0];
		return text.Substring(0, Math.Max(0, text.LastIndexOf('_'))).Split('.').LastOrDefault((string text2) => text2.Length > 0) ?? P_0;
	}

	public static (IReadOnlyList<vy> Pins, IReadOnlyDictionary<string, string> Aliases) o__dup100250(IReadOnlyList<Wc> P_0)
	{
		List<vy> list = new List<vy>(P_0.Count);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (Wc item in P_0)
		{
			var (text, text2) = v__dup100253(item.v());
			if (item.Q().Length > 0)
			{
				text = vq.o__dup535(item.Q(), null);
			}
			if (text.Length != 0)
			{
				list.Add(new vy(text, item.v(), item.R()));
				string text3 = vq.o__dup535(null, text2);
				if (text3.Length > 0 && text3 != text)
				{
					dictionary.TryAdd(text3, text);
				}
			}
		}
		return (Pins: list, Aliases: dictionary);
	}

	public static string o__dup100251(Wc P_0)
	{
		return o__dup100250(new _003C_003Ez__ReadOnlySingleElementList<Wc>(P_0)).Pins.FirstOrDefault()?.v() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
	}

	private static (string Key, string Program) v__dup100253(string P_0)
	{
		if (P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO(), StringComparison.OrdinalIgnoreCase))
		{
			return (Key: vq.o__dup535(P_0.Substring(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO().Length), null), Program: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		if (!P_0.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eh(), StringComparison.OrdinalIgnoreCase))
		{
			return (Key: vq.o__dup535(null, P_0), Program: P_0);
		}
		(string Target, string AppId) tuple = Ze.o__dup100245(P_0);
		var (text, _) = tuple;
		return (Key: vq.o__dup535(tuple.AppId, (text.Length > 0) ? text : P_0), Program: text);
	}
}
