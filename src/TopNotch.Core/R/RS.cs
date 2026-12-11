using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Motion;
using Q;

namespace R;

public static class RS
{
	public const int BM = 50;

	private const int BD = 2;

	public static IslandEdge o(IslandEdge P_0, QH P_1, IReadOnlyList<QH> P_2)
	{
		if (P_0 == IslandEdge.Top)
		{
			return P_0;
		}
		foreach (QH item in P_2)
		{
			if (!(item == P_1) && item.v() < P_1.W() && item.W() > P_1.v())
			{
				if (P_0 == IslandEdge.Left && Math.Abs(item.E() - P_1.o()) <= 2)
				{
					return IslandEdge.Top;
				}
				if (P_0 == IslandEdge.Right && Math.Abs(item.o() - P_1.E()) <= 2)
				{
					return IslandEdge.Top;
				}
			}
		}
		return P_0;
	}

	public static (int X, int Y, int CentreY) o(IslandEdge P_0, QH P_1, int P_2, int P_3, int P_4, int P_5)
	{
		int num = P_1.v() + (int)Math.Round((double)(P_1.Q() * Math.Clamp(P_5, 0, 100)) / 100.0);
		int num2 = Math.Clamp(num - P_3 / 2, P_1.v(), Math.Max(P_1.v(), P_1.W() - P_3));
		return (X: (P_0 == IslandEdge.Left) ? (P_1.o() - P_4) : (P_1.E() - P_2 + P_4), Y: num2, CentreY: num - num2);
	}

	public static float o(float P_0, float P_1, float P_2, float P_3)
	{
		return Math.Clamp(P_0 - P_1 / 2f, P_3, Math.Max(P_3, P_2 - P_3 - P_1));
	}
}
public  struct Rs(float P_0, float P_1, float P_2 = 1f) : IEquatable<Rs>
{
	[CompilerGenerated]
	private  float BO = P_0;

	[CompilerGenerated]
	private  float BH = P_1;

	[CompilerGenerated]
	private  float BU = P_2;

	public static readonly Rs Bc = o(0.42f, 0.8f);

	public static readonly Rs Bh = o(0.45f, 1f);

	public static readonly Rs BI = o(0.38f, 0.8f);

	public static readonly Rs Bu = o(0.4f, 0.7f);

	public static readonly Rs BS = o(0.4f, 0.85f);

	public static readonly Rs BK = o(0.4f, 1f);

	public static readonly Rs BV = o(0.55f, 0.825f);

	public static readonly Rs Bs = o(0.3f, 1f);

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return BO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		BO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return BH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		BH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return BU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float P_0)
	{
		BU = P_0;
	}

	public static Rs o(float P_0, float P_1, float P_2 = 1f)
	{
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(P_0, 0f, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.an());
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(P_1, 0f, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aJ());
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(P_2, 0f, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vV());
		float num = MathF.PI * 2f / P_0;
		return new Rs(P_2 * num * num, 2f * P_2 * num * P_1, P_2);
	}

	[SpecialName]
	public float Q()
	{
		return v() / (2f * MathF.Sqrt(o() * R()));
	}

	[SpecialName]
	public float E()
	{
		return MathF.PI * 2f / MathF.Sqrt(o() / R());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.am());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.az());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aG());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aP());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eo());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ev());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Rs P_0, Rs P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Rs P_0, Rs P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<float>.Default.GetHashCode(BO) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(BH)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(BU);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Rs)
		{
			return Equals((Rs)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Rs P_0)
	{
		if (EqualityComparer<float>.Default.Equals(BO, P_0.BO) && EqualityComparer<float>.Default.Equals(BH, P_0.BH))
		{
			return EqualityComparer<float>.Default.Equals(BU, P_0.BU);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1, out float P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
