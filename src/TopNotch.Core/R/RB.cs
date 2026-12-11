using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Media;
using o;

namespace R;

public  struct RB(bool P_0, bool P_1) : IEquatable<RB>
{
	[CompilerGenerated]
	private  bool We = P_0;

	[CompilerGenerated]
	private  bool Wt = P_1;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return We;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		We = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return Wt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		Wt = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pd());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o(StringBuilder P_0)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pO());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pH());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RB P_0, RB P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RB P_0, RB P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(We) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Wt);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RB)
		{
			return Equals((RB)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RB P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(We, P_0.We))
		{
			return EqualityComparer<bool>.Default.Equals(Wt, P_0.Wt);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public static class Rb
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o tn = new o();

		public static Func<Rq, TimeSpan> tJ;

		public static Func<string, Rq> tm;

		public static Func<Rq, bool> tz;

		public static Func<Rq, bool> tG;

		public static Func<Rq, bool> tP;

		public static MatchEvaluator wo;

		public static Func<Rj, bool> wv;

		public static Func<Rj, string> wR;

		internal TimeSpan o__dup74(Rq P_0)
		{
			return P_0.v();
		}

		internal Rq o__dup75(string P_0)
		{
			return new Rq(TimeSpan.Zero, P_0.Trim());
		}

		internal bool v(Rq P_0)
		{
			return P_0.R().Length > 0;
		}

		internal bool R(Rq P_0)
		{
			return P_0.R().Length > 0;
		}

		internal bool Q(Rq P_0)
		{
			return P_0.R().Length > 0;
		}

		internal string o__dup76(Match P_0)
		{
			if (!Rb.Q().IsMatch(P_0.Value) && !E().IsMatch(P_0.Value))
			{
				return P_0.Value;
			}
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}

		internal bool o__dup77(Rj P_0)
		{
			return P_0.B();
		}

		internal string v(Rj P_0)
		{
			return P_0.X();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public TimeSpan wQ;

		internal Rq o(Rq P_0)
		{
			Rq rq = P_0.Q();
			rq.o((P_0.v() - wQ < TimeSpan.Zero) ? TimeSpan.Zero : (P_0.v() - wQ));
			return rq;
		}
	}

	private static readonly string[] XW = new string[3]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.er(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eT(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eq()
	};

	private const int Xk = 300;

	public const int XB = 4;

	public static readonly TimeSpan XX = TimeSpan.FromSeconds(3L);

	public static readonly TimeSpan XZ = TimeSpan.FromSeconds(1.5);

	public static readonly TimeSpan XN = TimeSpan.FromSeconds(20L);

	public static readonly TimeSpan Xl = TimeSpan.FromSeconds(3L);

	private static readonly string[] XC = new string[5]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ei(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eb(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ej(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.en(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eJ()
	};

	private static readonly string[] XM = new string[11]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.em(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ez(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eG(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ej(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.en(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ei(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eb(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eJ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eI(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eP()
	};

	private static Regex o__dup60()
	{
		return D.D__dup42;
	}

	private static Regex v__dup70()
	{
		return F.F__dup32;
	}

	private static Regex R()
	{
		return x.x__dup231;
	}

	private static Regex Q()
	{
		return p.p__dup128;
	}

	private static Regex E()
	{
		return g.g__dup35;
	}

	private static Regex W()
	{
		return a.a__dup3;
	}

	private static Regex k()
	{
		return e.e__dup27;
	}

	private static Regex B()
	{
		return t.t__dup191;
	}

	private static Regex X()
	{
		return w.w__dup198;
	}

	private static Regex Z()
	{
		return f.f__dup39;
	}

	public static Ri? o__dup61(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		TimeSpan wQ = TimeSpan.Zero;
		List<Rq> list = new List<Rq>();
		string[] array = P_0.Split('\n');
		for (int num = 0; num < array.Length; num++)
		{
			string text = array[num].Trim();
			Match match = v__dup70().Match(text);
			if (match.Success)
			{
				if (long.TryParse(match.Groups[1].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
				{
					wQ = TimeSpan.FromMilliseconds(Math.Clamp(result, -60000L, 60000L));
				}
				continue;
			}
			List<TimeSpan> list2 = new List<TimeSpan>();
			int num2 = 0;
			Match match2;
			while ((match2 = o__dup60().Match(text, num2)).Success)
			{
				list2.Add(o__dup62(match2));
				num2 = match2.Index + match2.Length;
			}
			if (list2.Count == 0)
			{
				continue;
			}
			string text2 = text.Substring(num2);
			if (text2.Contains('<'))
			{
				text2 = Z().Replace(text2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rb(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw());
			}
			text2 = text2.Trim();
			foreach (TimeSpan item in list2)
			{
				list.Add(new Rq(item, text2));
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return new Ri((from rq in list.Select((Rq rq2) =>
			{
				Rq rq = rq2.Q();
				rq.o((rq2.v() - wQ < TimeSpan.Zero) ? TimeSpan.Zero : (rq2.v() - wQ));
				return rq;
			})
			orderby rq.v()
			select rq).ToArray(), true);
	}

	private static TimeSpan o__dup62(Match P_0)
	{
		int minutes = int.Parse(P_0.Groups[1].Value, CultureInfo.InvariantCulture);
		int seconds = int.Parse(P_0.Groups[2].Value, CultureInfo.InvariantCulture);
		string text = (P_0.Groups[3].Success ? P_0.Groups[3].Value : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		int milliseconds = ((text.Length != 0) ? int.Parse(text.PadRight(3, '0'), CultureInfo.InvariantCulture) : 0);
		return new TimeSpan(0, 0, minutes, seconds, milliseconds);
	}

	public static Ri? v__dup71(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			if (rootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ed(), out var value) && value.ValueKind == JsonValueKind.True)
			{
				return null;
			}
			if (rootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eO(), out var value2) && value2.ValueKind == JsonValueKind.String)
			{
				Ri ri = o__dup61(value2.GetString());
				if ((object)ri != null)
				{
					return ri;
				}
			}
			if (rootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eH(), out var value3) && value3.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value3.GetString()))
			{
				return new Ri((from text in value3.GetString().Split('\n')
					select new Rq(TimeSpan.Zero, text.Trim())).ToArray(), false);
			}
			return null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public static TimeSpan o__dup63(TimeSpan P_0, TimeSpan P_1)
	{
		if (!(P_0 > TimeSpan.Zero) || !(P_1 > TimeSpan.Zero) || !((P_0 - P_1).Duration() < XZ))
		{
			return P_1;
		}
		return P_0;
	}

	public static bool o__dup64(Ri? P_0)
	{
		if ((object)P_0 != null && P_0.R())
		{
			return Enumerable.Count(P_0.v(), (Rq rq) => rq.R().Length > 0) >= 4;
		}
		return false;
	}

	public static TimeSpan o__dup65(Ri P_0, TimeSpan P_1)
	{
		if (P_1 <= TimeSpan.Zero)
		{
			return TimeSpan.Zero;
		}
		Rq rq = P_0.v().LastOrDefault((Rq rq2) => rq2.R().Length > 0);
		if ((object)rq != null)
		{
			return P_1 - rq.v();
		}
		return P_1;
	}

	public static bool v__dup72(Ri P_0, TimeSpan P_1)
	{
		return o__dup65(P_0, P_1) > XN;
	}

	public static bool R(Ri? P_0, TimeSpan P_1)
	{
		if (!o__dup64(P_0))
		{
			return false;
		}
		if (P_1 <= TimeSpan.Zero)
		{
			return true;
		}
		Rq rq = P_0.v().LastOrDefault((Rq rq2) => rq2.R().Length > 0);
		if ((object)rq != null)
		{
			return rq.v() <= P_1 + Xl;
		}
		return true;
	}

	public static Ri? o__dup66(string? P_0, TimeSpan P_1, string title = "")
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Array)
			{
				return null;
			}
			Ri result = null;
			double num = double.MaxValue;
			double num2 = double.MaxValue;
			foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
			{
				if (item.ValueKind != JsonValueKind.Object || (title.Length > 0 && (!item.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eU(), out var value) || value.ValueKind != JsonValueKind.String || !o__dup68(value.GetString(), title))))
				{
					continue;
				}
				Ri ri = v__dup71(item.GetRawText());
				if ((object)ri == null || !R(ri, P_1))
				{
					continue;
				}
				if (P_1 <= TimeSpan.Zero)
				{
					return ri;
				}
				if (!item.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ec(), out var value2) || value2.ValueKind != JsonValueKind.Number)
				{
					continue;
				}
				double num3 = Math.Abs(value2.GetDouble() - P_1.TotalSeconds);
				if (!(num3 > XX.TotalSeconds))
				{
					double totalSeconds = o__dup65(ri, P_1).TotalSeconds;
					if (!(totalSeconds > num2 + 0.5) && (!(Math.Abs(totalSeconds - num2) <= 0.5) || !(num3 >= num)))
					{
						result = ri;
						num = num3;
						num2 = totalSeconds;
					}
				}
			}
			return result;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public static string R(string P_0)
	{
		return E(Q(P_0));
	}

	private static string Q(string P_0)
	{
		if (P_0.Length > 300)
		{
			P_0 = P_0.Substring(0, 300);
		}
		P_0 = P_0.Trim();
		int num = P_0.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eh(), StringComparison.Ordinal);
		if (num > 0)
		{
			P_0 = P_0.Substring(0, num);
		}
		string text = X().Replace(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		if (num > 0 || text.Length != P_0.Length)
		{
			P_0 = B().Replace(text, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
		try
		{
			P_0 = R().Replace(P_0, (Match match) => (!Q().IsMatch(match.Value) && !E().IsMatch(match.Value)) ? match.Value : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
		catch (RegexMatchTimeoutException)
		{
		}
		string[] xC = XC;
		foreach (string value in xC)
		{
			int num3 = P_0.IndexOf(value, StringComparison.OrdinalIgnoreCase);
			if (num3 > 0)
			{
				(int, int)? tuple = o__dup67(P_0.Substring(num3), false);
				string text2;
				if (tuple.HasValue)
				{
					(int, int) valueOrDefault = tuple.GetValueOrDefault();
					text2 = P_0.Substring(0, num3) + P_0.Substring(num3 + valueOrDefault.Item1);
				}
				else
				{
					text2 = P_0.Substring(0, num3);
				}
				P_0 = text2;
			}
		}
		return P_0.Trim();
	}

	private static string E(string P_0)
	{
		while (true)
		{
			(int, int)? tuple = o__dup67(P_0, true);
			if (!tuple.HasValue)
			{
				break;
			}
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			string text = P_0.Substring(valueOrDefault.Item1 + valueOrDefault.Item2).Trim();
			if (!k(text) && !k().IsMatch(text))
			{
				break;
			}
			P_0 = P_0.Substring(0, valueOrDefault.Item1).TrimEnd();
		}
		return P_0;
	}

	private static (int At, int Length)? o__dup67(string text, bool P_1)
	{
		(int, int)? result = null;
		string[] xW = XW;
		foreach (string text2 in xW)
		{
			int num2 = (P_1 ? text.LastIndexOf(text2, StringComparison.Ordinal) : text.IndexOf(text2, StringComparison.Ordinal));
			if (num2 > 0 && (!result.HasValue || (P_1 ? (num2 > result.Value.Item1) : (num2 < result.Value.Item1))))
			{
				result = (num2, text2.Length);
			}
		}
		return result;
	}

	public static bool o__dup68(string P_0, string P_1)
	{
		string text = W(R(P_0));
		string text2 = W(R(P_1));
		if (text.Length > 0)
		{
			return text == text2;
		}
		return false;
	}

	private static string W(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		foreach (char c2 in P_0)
		{
			if (char.IsLetterOrDigit(c2))
			{
				stringBuilder.Append(char.ToLowerInvariant(c2));
			}
		}
		return stringBuilder.ToString();
	}

	public static bool k(string P_0)
	{
		P_0 = P_0.Trim();
		int length = P_0.Length;
		if ((length > 80 || length == 0) ? true : false)
		{
			return false;
		}
		try
		{
			return W().IsMatch(P_0);
		}
		catch (RegexMatchTimeoutException)
		{
			return false;
		}
	}

	public static string B(string P_0)
	{
		string text = Z(P_0.Trim());
		int num = text.Length;
		string[] xM = XM;
		foreach (string text2 in xM)
		{
			int num3 = text.IndexOf(text2, (text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eI()) ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
			if (num3 > 0 && num3 < num)
			{
				num = num3;
			}
		}
		return text.Substring(0, num).Trim();
	}

	public static bool X(string P_0)
	{
		if (!P_0.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eu(), StringComparison.OrdinalIgnoreCase))
		{
			return P_0.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eS(), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static string Z(string P_0)
	{
		if (!P_0.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eS(), StringComparison.OrdinalIgnoreCase))
		{
			return P_0;
		}
		int length = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eS().Length;
		return P_0.Substring(0, P_0.Length - length).Trim();
	}

	public static (string Artist, string Title) v__dup73(string P_0, string P_1)
	{
		string text = Q(P_1);
		(int, int)? tuple = o__dup67(text, false);
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 + valueOrDefault.Item2 < text.Length)
			{
				string text2 = text.Substring(valueOrDefault.Item1 + valueOrDefault.Item2);
				tuple = o__dup67(text2, false);
				if (!k((!tuple.HasValue) ? text2 : text2.Substring(0, tuple.GetValueOrDefault().Item1)))
				{
					return (Artist: text.Substring(0, valueOrDefault.Item1).Trim(), Title: R(text2));
				}
			}
		}
		return (Artist: Z(P_0), Title: E(text));
	}

	public static IReadOnlyList<Rj> o__dup69(string P_0, string P_1, string P_2)
	{
		P_0 = P_0.Trim();
		P_1 = P_1.Trim();
		P_2 = P_2.Trim();
		string text = R(P_1);
		string text2 = B(P_0);
		(string Artist, string Title) tuple = v__dup73(P_0, P_1);
		string item = tuple.Artist;
		string item2 = tuple.Title;
		List<Rj> list = new List<Rj>();
		if (X(P_0))
		{
			list.Add(new Rj(LyricsQueryKind.Get, item, item2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eK(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
			list.Add(new Rj(LyricsQueryKind.Search, item, item2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eK(), (item.Length == 0) ? item2 : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		}
		list.Add(new Rj(LyricsQueryKind.Get, P_0, P_1, P_2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eV(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		list.Add(new Rj(LyricsQueryKind.Get, P_0, text, P_2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.es(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		list.Add(new Rj(LyricsQueryKind.Search, P_0, text, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eY(), (P_0.Length == 0) ? text : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		list.Add(new Rj(LyricsQueryKind.Search, text2, text, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eL(), (text2.Length == 0) ? text : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		list.Add(new Rj(LyricsQueryKind.Get, item, item2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eK(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		list.Add(new Rj(LyricsQueryKind.Search, item, item2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eK(), (item.Length == 0) ? item2 : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		list.Add(new Rj(LyricsQueryKind.Anywhere, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), (text2 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw() + text).Trim(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ey(), text));
		return list.Where((Rj rj) => rj.B()).DistinctBy((Rj rj) => rj.X()).ToArray();
	}
}
