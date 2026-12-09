using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public  struct vv(byte P_0, byte P_1, byte P_2) : IEquatable<vv>
{
	[CompilerGenerated]
	private  byte Rw = P_0;

	[CompilerGenerated]
	private  byte Rf = P_1;

	[CompilerGenerated]
	private  byte RA = P_2;

	[SpecialName]
	[CompilerGenerated]
	public byte o()
	{
		return Rw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte P_0)
	{
		Rw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte v()
	{
		return Rf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(byte P_0)
	{
		Rf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte R()
	{
		return RA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(byte P_0)
	{
		RA = P_0;
	}

	[SpecialName]
	public string Q()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rr());
		defaultInterpolatedStringHandler.AppendFormatted(o(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		defaultInterpolatedStringHandler.AppendFormatted(v(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		defaultInterpolatedStringHandler.AppendFormatted(R(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[SpecialName]
	public string E()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
		defaultInterpolatedStringHandler.AppendFormatted(o());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM());
		defaultInterpolatedStringHandler.AppendFormatted(v());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM());
		defaultInterpolatedStringHandler.AppendFormatted(R());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[SpecialName]
	public string W()
	{
		double num = (double)(int)o() / 255.0;
		double num2 = (double)(int)v() / 255.0;
		double num3 = (double)(int)R() / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = Math.Min(num, Math.Min(num2, num3));
		double num6 = (num4 + num5) / 2.0;
		double a = 0.0;
		double num7 = 0.0;
		if (num4 > num5)
		{
			double num8 = num4 - num5;
			num7 = ((num6 > 0.5) ? (num8 / (2.0 - num4 - num5)) : (num8 / (num4 + num5)));
			if (num4 == num)
			{
				a = (num2 - num3) / num8 + (double)((num2 < num3) ? 6 : 0);
			}
			else
			{
				a = ((num4 == num2) ? ((num3 - num) / num8 + 2.0) : ((num - num2) / num8 + 4.0));
			}
			a *= 60.0;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 3);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bv());
		defaultInterpolatedStringHandler.AppendFormatted(Math.Round(a));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM());
		defaultInterpolatedStringHandler.AppendFormatted(Math.Round(num7 * 100.0));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BR());
		defaultInterpolatedStringHandler.AppendFormatted(Math.Round(num6 * 100.0));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BQ());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[SpecialName]
	public bool k()
	{
		return 0.2126 * (double)(int)o() + 0.7152 * (double)(int)v() + 0.0722 * (double)(int)R() > 140.0;
	}

	public static vv o(uint P_0)
	{
		return new vv((byte)(P_0 & 0xFF), (byte)((P_0 >> 8) & 0xFF), (byte)((P_0 >> 16) & 0xFF));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BE());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BW());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bk());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BB());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BX());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BZ());
		P_0.Append((object?)E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BN());
		P_0.Append((object?)W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bl());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vv P_0, vv P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vv P_0, vv P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<byte>.Default.GetHashCode(Rw) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(Rf)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(RA);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vv)
		{
			return Equals((vv)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vv P_0)
	{
		if (EqualityComparer<byte>.Default.Equals(Rw, P_0.Rw) && EqualityComparer<byte>.Default.Equals(Rf, P_0.Rf))
		{
			return EqualityComparer<byte>.Default.Equals(RA, P_0.RA);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out byte P_0, out byte P_1, out byte P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public sealed class vV : IEquatable<vV>
{
	[CompilerGenerated]
	private  IReadOnlyList<string> Qj;

	[CompilerGenerated]
	private  IReadOnlyList<string> Qn;

	[CompilerGenerated]
	private  IReadOnlyList<string> QJ;

	[CompilerGenerated]
	private Type QAc
	{
		[CompilerGenerated]
		get
		{
			return typeof(vV);
		}
	}

	public vV(IReadOnlyList<string> P_0, IReadOnlyList<string> P_1, IReadOnlyList<string> P_2)
	{
		Qj = P_0;
		Qn = P_1;
		QJ = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> v()
	{
		return Qj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<string> P_0)
	{
		Qj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> R()
	{
		return Qn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(IReadOnlyList<string> P_0)
	{
		Qn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> Q()
	{
		return QJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(IReadOnlyList<string> P_0)
	{
		QJ = P_0;
	}

	[SpecialName]
	public bool E()
	{
		if (v().Count <= 0)
		{
			return R().Count > 0;
		}
		return true;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xM());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xD());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xF());
		P_0.Append(R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xx());
		P_0.Append(Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xp());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vV? P_0, vV? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vV? P_0, vV? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAc) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Qj)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Qn)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(QJ);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vV);
	}

	[CompilerGenerated]
	public bool Equals(vV? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAc == P_0.QAc && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Qj, P_0.Qj) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Qn, P_0.Qn))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(QJ, P_0.QJ);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vV W()
	{
		return new vV(this);
	}

	[CompilerGenerated]
	private vV(vV P_0)
	{
		Qj = P_0.Qj;
		Qn = P_0.Qn;
		QJ = P_0.QJ;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<string> P_0, out IReadOnlyList<string> P_1, out IReadOnlyList<string> P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}
