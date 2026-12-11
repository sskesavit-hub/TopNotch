using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public sealed class QS : IEquatable<QS>
{
	[CompilerGenerated]
	private  string Nj;

	[CompilerGenerated]
	private  string Nn;

	[CompilerGenerated]
	private  IReadOnlyDictionary<string, string> NJ;

	[CompilerGenerated]
	private  IReadOnlyDictionary<string, string> Nm;

	[CompilerGenerated]
	private Type Qdo
	{
		[CompilerGenerated]
		get
		{
			return typeof(QS);
		}
	}

	public QS(string P_0, string P_1, IReadOnlyDictionary<string, string> P_2, IReadOnlyDictionary<string, string> P_3)
	{
		Nj = P_0;
		Nn = P_1;
		NJ = P_2;
		Nm = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return Nj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Nj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Nn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Nn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyDictionary<string, string> Q()
	{
		return NJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyDictionary<string, string> P_0)
	{
		NJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyDictionary<string, string> E()
	{
		return Nm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(IReadOnlyDictionary<string, string> P_0)
	{
		Nm = P_0;
	}

	[SpecialName]
	public long W()
	{
		if (!E().TryGetValue(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Om(), out string value) || !long.TryParse(value, out var result))
		{
			return 0L;
		}
		return result;
	}

	[SpecialName]
	public string k()
	{
		if (!E().TryGetValue(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oz(), out string value))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		return value;
	}

	public string? B()
	{
		string text = k();
		if (!text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OG(), StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		int num = text.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OP(), StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return null;
		}
		string text2 = text.Substring(num + 9).Trim();
		if (text2.StartsWith('"'))
		{
			text2 = text2.Trim('"');
		}
		int num2 = text2.IndexOf(';');
		if (num2 >= 0)
		{
			text2 = text2.Substring(0, num2).Trim();
		}
		if (text2.Length <= 0 || text2.Length > 70)
		{
			return null;
		}
		return text2;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ho());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hv());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HR());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HQ());
		P_0.Append(Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HE());
		P_0.Append(E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HW());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hk());
		P_0.Append((object?)k());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QS? P_0, QS? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QS? P_0, QS? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(Qdo) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Nj)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Nn)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(NJ)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(Nm);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QS);
	}

	[CompilerGenerated]
	public bool Equals(QS? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdo == P_0.Qdo && EqualityComparer<string>.Default.Equals(Nj, P_0.Nj) && EqualityComparer<string>.Default.Equals(Nn, P_0.Nn) && EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(NJ, P_0.NJ))
			{
				return EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(Nm, P_0.Nm);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QS X()
	{
		return new QS(this);
	}

	[CompilerGenerated]
	private QS(QS P_0)
	{
		Nj = P_0.Nj;
		Nn = P_0.Nn;
		NJ = P_0.NJ;
		Nm = P_0.Nm;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out IReadOnlyDictionary<string, string> P_2, out IReadOnlyDictionary<string, string> P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
public static class Qs
{
	public static string o(double P_0, bool P_1)
	{
		if (!P_1)
		{
			if (!(P_0 >= 1048576.0))
			{
				if (P_0 >= 1024.0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
					defaultInterpolatedStringHandler.AppendFormatted(P_0 / 1024.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
					defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HJ());
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
				defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hm());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler3.AppendFormatted(P_0 / 1048576.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hj());
			defaultInterpolatedStringHandler3.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hn());
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		double num = P_0 * 8.0;
		if (!(num >= 1000000.0))
		{
			if (num >= 1000.0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler4.AppendFormatted(num / 1000.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
				defaultInterpolatedStringHandler4.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HG());
				return defaultInterpolatedStringHandler4.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler5.AppendFormatted(num, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
			defaultInterpolatedStringHandler5.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HP());
			return defaultInterpolatedStringHandler5.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler6.AppendFormatted(num / 1000000.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hj());
		defaultInterpolatedStringHandler6.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hz());
		return defaultInterpolatedStringHandler6.ToStringAndClear();
	}
}
