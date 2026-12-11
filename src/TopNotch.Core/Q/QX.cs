using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;

namespace Q;

public sealed class QX : IEquatable<QX>
{
	[CompilerGenerated]
	private  string ZD;

	[CompilerGenerated]
	private  CaptureKind ZF;

	[CompilerGenerated]
	private  DateTime Zx;

	[CompilerGenerated]
	private Type QAi
	{
		[CompilerGenerated]
		get
		{
			return typeof(QX);
		}
	}

	public QX(string P_0, CaptureKind P_1, DateTime P_2)
	{
		ZD = P_0;
		ZF = P_1;
		Zx = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return ZD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		ZD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public CaptureKind R()
	{
		return ZF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(CaptureKind P_0)
	{
		ZF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTime Q()
	{
		return Zx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTime P_0)
	{
		Zx = P_0;
	}

	[SpecialName]
	public bool E()
	{
		return R() == CaptureKind.Recording;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wz());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wG());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wP());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fo());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fv());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QX? P_0, QX? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QX? P_0, QX? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAi) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ZD)) * -1521134295 + EqualityComparer<CaptureKind>.Default.GetHashCode(ZF)) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(Zx);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QX);
	}

	[CompilerGenerated]
	public bool Equals(QX? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAi == P_0.QAi && EqualityComparer<string>.Default.Equals(ZD, P_0.ZD) && EqualityComparer<CaptureKind>.Default.Equals(ZF, P_0.ZF))
			{
				return EqualityComparer<DateTime>.Default.Equals(Zx, P_0.Zx);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QX W()
	{
		return new QX(this);
	}

	[CompilerGenerated]
	private QX(QX P_0)
	{
		ZD = P_0.ZD;
		ZF = P_0.ZF;
		Zx = P_0.Zx;
	}

	[CompilerGenerated]
	public void o(out string P_0, out CaptureKind P_1, out DateTime P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}
public static class Qx
{
	private static readonly long Zi = DateTimeOffset.MinValue.ToUnixTimeMilliseconds();

	private static readonly long Zb = DateTimeOffset.MaxValue.ToUnixTimeMilliseconds();

	public static DateTimeOffset o(long P_0, DateTimeOffset P_1)
	{
		if (P_0 >= Zi && P_0 <= Zb)
		{
			return DateTimeOffset.FromUnixTimeMilliseconds(P_0);
		}
		return P_1;
	}
}
