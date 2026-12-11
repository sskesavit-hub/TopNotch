using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public  struct QI(bool P_0, double P_1, double? P_2 = null, bool P_3 = false) : IEquatable<QI>
{
	[CompilerGenerated]
	private  bool Nr = P_0;

	[CompilerGenerated]
	private  double NT = P_1;

	[CompilerGenerated]
	private  double? Nq = P_2;

	[CompilerGenerated]
	private  bool Ni = P_3;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return Nr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Nr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v()
	{
		return NT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		NT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double? R()
	{
		return Nq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double? P_0)
	{
		Nq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return Ni;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		Ni = P_0;
	}

	[SpecialName]
	public static QI E()
	{
		return default;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oi());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ob());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oj());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.On());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OJ());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QI P_0, QI P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QI P_0, QI P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<bool>.Default.GetHashCode(Nr) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(NT)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Nq)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ni);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is QI)
		{
			return Equals((QI)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(QI P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(Nr, P_0.Nr) && EqualityComparer<double>.Default.Equals(NT, P_0.NT) && EqualityComparer<double?>.Default.Equals(Nq, P_0.Nq))
		{
			return EqualityComparer<bool>.Default.Equals(Ni, P_0.Ni);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out double P_1, out double? P_2, out bool P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public sealed class Qi : IEquatable<Qi>
{
	[CompilerGenerated]
	private  string ld;

	[CompilerGenerated]
	private  IReadOnlyList<string> lO;

	public const int lH = 24;

	public const int lU = 1000;

	public const string lc = "  ";

	public static readonly Qi lh = new Qi(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), Array.Empty<string>());

	private static readonly char[] lI = new char[4] { '\r', '\n', '\u2028', '\u2029' };

	private static readonly char[] lu;

	[CompilerGenerated]
	private Type QdQ
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qi);
		}
	}

	public Qi(string P_0, IReadOnlyList<string> P_1)
	{
		ld = P_0;
		lO = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return ld;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		ld = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> R()
	{
		return lO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<string> P_0)
	{
		lO = P_0;
	}

	[SpecialName]
	public string Q()
	{
		return string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rb(), R());
	}

	public static Qi o(IEnumerable<string?> elements, string P_1)
	{
		string text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		List<string> list = new List<string>();
		foreach (string item in elements ?? Array.Empty<string>())
		{
			if (string.IsNullOrWhiteSpace(item))
			{
				continue;
			}
			if (text.Length == 0)
			{
				text = R(item);
				continue;
			}
			foreach (string item2 in v(item))
			{
				if (list.Count == 24)
				{
					break;
				}
				list.Add(item2);
			}
		}
		return new Qi((text.Length > 0) ? text : (P_1 ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim(), list);
	}

	public static IReadOnlyList<string> v(string? body)
	{
		if (string.IsNullOrWhiteSpace(body))
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		string[] array = body.Split(lI, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			if (list.Count == 24)
			{
				break;
			}
			list.Add(Q(text));
		}
		return list;
	}

	private static string R(string P_0)
	{
		return Q(string.Join(' ', P_0.Split(lu, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)));
	}

	private static string Q(string P_0)
	{
		if (P_0.Length <= 1000)
		{
			return P_0;
		}
		return P_0[..(char.IsHighSurrogate(P_0[999]) ? 999 : 1000)].TrimEnd() + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.df();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ue());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qs());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ut());
		P_0.Append(R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uw());
		P_0.Append((object?)Q());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qi? P_0, Qi? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qi? P_0, Qi? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(QdQ) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ld)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(lO);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qi);
	}

	[CompilerGenerated]
	public bool Equals(Qi? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdQ == P_0.QdQ && EqualityComparer<string>.Default.Equals(ld, P_0.ld))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(lO, P_0.lO);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qi E()
	{
		return new Qi(this);
	}

	[CompilerGenerated]
	private Qi(Qi P_0)
	{
		ld = P_0.ld;
		lO = P_0.lO;
	}

	[CompilerGenerated]
	public void o(out string P_0, out IReadOnlyList<string> P_1)
	{
		P_0 = v();
		P_1 = R();
	}

	static Qi()
	{
		char[] array = lI;
		int num = 0;
		char[] array2 = new char[1 + array.Length];
		ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(array);
		readOnlySpan.CopyTo(new Span<char>(array2).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		array2[num] = '\t';
		lu = array2;
	}
}
