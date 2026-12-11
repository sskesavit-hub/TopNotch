using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using o;

namespace v;

public static class vD
{
	[CompilerGenerated]
	private sealed class o
	{
		public string em;

		internal bool o__dup297(string P_0)
		{
			return R__dup292(P_0, em);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string ez;

		internal bool o(string P_0)
		{
			return R__dup292(P_0, ez);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string eG;

		internal bool o(string P_0)
		{
			return !string.Equals(P_0, eG, StringComparison.OrdinalIgnoreCase);
		}
	}

	public const int QR = 20;

	private static readonly char[] QQ = new char[6] { ',', ' ', ';', '\t', '\r', '\n' };

	private static Regex o__dup286()
	{
		return H.H__dup46;
	}

	public static IReadOnlyList<string> o__dup287(string P_0)
	{
		List<string> list = new List<string>();
		string[] array = (P_0 ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Split(QQ, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			string em = text.ToUpperInvariant();
			if (!list.Any((string text2) => R__dup292(text2, em)))
			{
				list.Add(em);
			}
		}
		return list;
	}

	public static string o__dup288(string P_0, string P_1)
	{
		List<string> list = o__dup287(P_0).ToList();
		string[] array = (P_1 ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Split(QQ, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			if (list.Count >= 20)
			{
				break;
			}
			string ez = text.ToUpperInvariant();
			if (v__dup291(ez) && !list.Any((string text2) => R__dup292(text2, ez)))
			{
				list.Add(ez);
			}
		}
		return o__dup289(list);
	}

	public static string v__dup290(string P_0, string P_1)
	{
		return o__dup289(from text in o__dup287(P_0)
			where !string.Equals(text, P_1, StringComparison.OrdinalIgnoreCase)
			select text);
	}

	public static bool v__dup291(string P_0)
	{
		return o__dup286().IsMatch(P_0.ToUpperInvariant());
	}

	private static string o__dup289(IEnumerable<string> P_0)
	{
		return string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM(), P_0);
	}

	private static bool R__dup292(string P_0, string P_1)
	{
		return string.Equals(R__dup293(P_0), R__dup293(P_1), StringComparison.OrdinalIgnoreCase);
	}

	private static string R__dup293(string P_0)
	{
		int num = P_0.IndexOfAny(new char[2] { '<', '>' });
		if (num <= 0)
		{
			return P_0;
		}
		return P_0.Substring(0, num);
	}
}
public sealed class vd : IEquatable<vd>
{
	[CompilerGenerated]
	private  IReadOnlyList<vA> Qh;

	[CompilerGenerated]
	private  float QI;

	[CompilerGenerated]
	private  float Qu;

	[CompilerGenerated]
	private  int QS;

	[CompilerGenerated]
	private Type QAO
	{
		[CompilerGenerated]
		get
		{
			return typeof(vd);
		}
	}

	public vd(IReadOnlyList<vA> P_0, float P_1, float P_2, int P_3)
	{
		Qh = P_0;
		QI = P_1;
		Qu = P_2;
		QS = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vA> v()
	{
		return Qh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<vA> P_0)
	{
		Qh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return QI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		QI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return Qu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		Qu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return QS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		QS = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZW());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Zk());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZB());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZX());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZZ());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vd? P_0, vd? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vd? P_0, vd? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QAO) * -1521134295 + EqualityComparer<IReadOnlyList<vA>>.Default.GetHashCode(Qh)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(QI)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Qu)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(QS);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vd);
	}

	[CompilerGenerated]
	public bool Equals(vd? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAO == P_0.QAO && EqualityComparer<IReadOnlyList<vA>>.Default.Equals(Qh, P_0.Qh) && EqualityComparer<float>.Default.Equals(QI, P_0.QI) && EqualityComparer<float>.Default.Equals(Qu, P_0.Qu))
			{
				return EqualityComparer<int>.Default.Equals(QS, P_0.QS);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vd W()
	{
		return new vd(this);
	}

	[CompilerGenerated]
	private vd(vd P_0)
	{
		Qh = P_0.Qh;
		QI = P_0.QI;
		Qu = P_0.Qu;
		QS = P_0.QS;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<vA> P_0, out float P_1, out float P_2, out int P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
