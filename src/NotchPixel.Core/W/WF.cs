using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Activities;

namespace W;

public static class WF
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o HN = new o();

		public static Func<WD, bool> Hl;

		public static Func<WD, bool> HC;

		public static Func<WD, bool> HM;

		public static Func<WD, string> HD;

		internal bool o__dup158(WD P_0)
		{
			return P_0.o() == Sensor.Microphone;
		}

		internal bool v(WD P_0)
		{
			return P_0.o() == Sensor.Camera;
		}

		internal bool R(WD P_0)
		{
			return P_0.o() == Sensor.Screen;
		}

		internal string Q(WD P_0)
		{
			return P_0.v();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string HF;

		internal bool o(string P_0)
		{
			return v__dup154(P_0) == HF;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public IReadOnlyCollection<string> Hx;

		internal bool o(WD P_0)
		{
			return !WF.o__dup147(Hx, P_0.v());
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public Func<string, string> Hp;

		public Func<string, string> Hg;

		internal string o(string P_0)
		{
			string text = Hp(P_0);
			if (text == null || text.Length <= 0)
			{
				return R__dup155(P_0);
			}
			return text;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Sensor Ha;

		internal bool o(WD P_0)
		{
			return P_0.o() == Ha;
		}
	}

	public static readonly TimeSpan gY = TimeSpan.FromDays(30);

	public static string o__dup146(string P_0)
	{
		return P_0.Replace('#', '\\');
	}

	public static string v__dup154(string P_0)
	{
		string text = P_0.Trim();
		int num = text.LastIndexOfAny(new char[3] { '\\', '/', '#' });
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		text = text.ToLowerInvariant();
		if (!text.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pA(), StringComparison.Ordinal))
		{
			return text;
		}
		string text2 = text;
		return text2.Substring(0, text2.Length - 4);
	}

	public static bool o__dup147(IReadOnlyCollection<string> P_0, string P_1)
	{
		if (P_0.Count == 0)
		{
			return false;
		}
		string HF = v__dup154(P_1);
		if (HF.Length > 0)
		{
			return P_0.Any((string text) => v__dup154(text) == HF);
		}
		return false;
	}

	public static IReadOnlyList<WD> o__dup148(IReadOnlyList<WD> P_0, IReadOnlyCollection<string> P_1)
	{
		if (P_1.Count != 0)
		{
			return P_0.Where((WD wD) => !o__dup147(P_1, wD.v())).ToArray();
		}
		return P_0;
	}

	public static int o__dup149(IReadOnlyList<string> P_0, IReadOnlyCollection<string> P_1)
	{
		for (int i = 0; i < P_0.Count; i++)
		{
			if (!o__dup147(P_1, P_0[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public static WM o__dup150(IReadOnlyList<WD> P_0)
	{
		return new WM(P_0.Any((WD wD) => wD.o() == Sensor.Microphone), P_0.Any((WD wD) => wD.o() == Sensor.Camera), P_0.Any((WD wD) => wD.o() == Sensor.Screen));
	}

	public static IReadOnlyList<(Sensor Sensor, IReadOnlyList<string> Apps)> o__dup151(IReadOnlyList<WD> P_0, Func<string, string> P_1)
	{
		List<(Sensor, IReadOnlyList<string>)> list = new List<(Sensor, IReadOnlyList<string>)>();
		Sensor[] array = new Sensor[3]
		{
			Sensor.Screen,
			Sensor.Camera,
			Sensor.Microphone
		};
		foreach (Sensor Ha in array)
		{
			string[] array2 = o__dup152(from wD in P_0
				where wD.o() == Ha
				select wD.v()).Select((string text2) =>
			{
				string text = P_1(text2);
				return (text == null || text.Length <= 0) ? R__dup155(text2) : text;
			}).Distinct(StringComparer.CurrentCultureIgnoreCase).ToArray();
			if (array2.Length != 0)
			{
				list.Add((Ha, array2));
			}
		}
		return list;
	}

	public static IReadOnlyList<string> o__dup152(IEnumerable<string> P_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		List<string> list = new List<string>();
		foreach (string item in P_0)
		{
			string text = v__dup154(item);
			if (text.Length > 0 && hashSet.Add(text))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool o__dup153(long P_0, DateTimeOffset P_1)
	{
		if (P_0 == 0L)
		{
			return true;
		}
		if (P_0 < 0 || P_0 > DateTime.MaxValue.ToFileTime())
		{
			return false;
		}
		DateTimeOffset dateTimeOffset = DateTimeOffset.FromFileTime(P_0);
		if (dateTimeOffset <= P_1)
		{
			return P_1 - dateTimeOffset <= gY;
		}
		return false;
	}

	public static string R__dup155(string P_0)
	{
		string text = P_0.Trim();
		int num = text.LastIndexOfAny(new char[3] { '\\', '/', '#' });
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		if (text.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pA(), StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text;
			return E__dup157(text2.Substring(0, text2.Length - 4));
		}
		if (num >= 0 || !text.Contains('_'))
		{
			return E__dup157(text);
		}
		string text3 = text.Split('_')[0];
		int num2 = text3.LastIndexOf('.');
		return Q__dup156((num2 >= 0 && num2 < text3.Length - 1) ? text3.Substring(num2 + 1) : text3);
	}

	private static string Q__dup156(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length + 4);
		for (int i = 0; i < P_0.Length; i++)
		{
			if (i > 0 && char.IsUpper(P_0[i]) && char.IsLower(P_0[i - 1]))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(P_0[i]);
		}
		return E__dup157(stringBuilder.ToString());
	}

	private static string E__dup157(string P_0)
	{
		if (P_0.Length != 0)
		{
			return char.ToUpperInvariant(P_0[0]) + P_0.Substring(1);
		}
		return P_0;
	}
}
