using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;
using NotchPixel.Core.Input;

namespace E;

public static class EB
{
	public static Ek? o(EW? P_0, EW P_1)
	{
		if (P_0.HasValue)
		{
			EW valueOrDefault = P_0.GetValueOrDefault();
			if (valueOrDefault.o() != P_1.o())
			{
				return new Ek(LockKey.CapsLock, P_1.o());
			}
			if (valueOrDefault.v() != P_1.v())
			{
				return new Ek(LockKey.NumLock, P_1.v());
			}
			if (valueOrDefault.R() != P_1.R())
			{
				return new Ek(LockKey.ScrollLock, P_1.R());
			}
			return null;
		}
		return null;
	}
}
public static class Eb
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o dP = new o();

		public static Func<string, string> Oo;

		public static Func<string, bool> Ov;

		public static Func<char, bool> OR;

		internal string o__dup51(string P_0)
		{
			return P_0.Trim();
		}

		internal bool v(string P_0)
		{
			return P_0.Length > 0;
		}

		internal bool o__dup52(char P_0)
		{
			return !char.IsControl(P_0);
		}
	}

	public const int pC = 4000;

	public static string? o__dup47(AgentKind P_0)
	{
		return P_0 switch
		{
			AgentKind.Claude => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rc(), 
			AgentKind.Codex => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rh(), 
			_ => null, 
		};
	}

	public static bool v(AgentKind P_0)
	{
		if ((uint)P_0 <= 1u)
		{
			return true;
		}
		return false;
	}

	public static IReadOnlyList<Ei> o__dup48(string P_0)
	{
		string source = string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw(), from text in P_0.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
			select text.Trim() into text
			where text.Length > 0
			select text);
		source = new string(new ReadOnlySpan<char>(source.Where((char c) => !char.IsControl(c)).ToArray()));
		if (source.Length > 4000)
		{
			source = source.Substring(0, 4000);
		}
		if (source.Length == 0)
		{
			return Array.Empty<Ei>();
		}
		return new _003C_003Ez__ReadOnlyArray<Ei>(new Ei[3]
		{
			Ei.v(source),
			Ei.v(o__dup50(source.Length)),
			Ei.pN
		});
	}

	public static IReadOnlyList<Ei> R(AgentKind P_0)
	{
		if (!v(P_0))
		{
			return Array.Empty<Ei>();
		}
		return new _003C_003Ez__ReadOnlySingleElementList<Ei>(Ei.pl);
	}

	public static IReadOnlyList<Ei> o__dup49(AgentKind P_0, bool P_1)
	{
		string text = o__dup47(P_0);
		if (text == null)
		{
			return Array.Empty<Ei>();
		}
		List<Ei> list = new List<Ei>();
		if (P_1 && v(P_0))
		{
			list.AddRange(new _003C_003Ez__ReadOnlyArray<Ei>(new Ei[2]
			{
				Ei.pl,
				Ei.v(600)
			}));
		}
		list.AddRange(new _003C_003Ez__ReadOnlyArray<Ei>(new Ei[3]
		{
			Ei.v(text),
			Ei.v(o__dup50(text.Length)),
			Ei.pN
		}));
		return list;
	}

	internal static int o__dup50(int P_0)
	{
		return Math.Min(3000, 900 + P_0 * 5);
	}
}
