using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public static class RI
{
	public const int BB = 120;

	public static float o(float P_0, float P_1)
	{
		return MathF.Max(0f, P_0 - P_1);
	}

	public static bool v(float P_0, float P_1)
	{
		return o(P_0, P_1) > 0.5f;
	}

	public static float o(float P_0, float P_1, float P_2)
	{
		if (!float.IsFinite(P_0))
		{
			return 0f;
		}
		return Math.Clamp(P_0, 0f, o(P_1, P_2));
	}

	public static float o(float P_0, int P_1, float P_2, float P_3, float P_4)
	{
		return o(o(P_0, P_3, P_4) - (float)P_1 / 120f * P_2, P_3, P_4);
	}

	public static float o(float P_0, float P_1, float P_2, float P_3, float P_4)
	{
		P_0 = o(P_0, P_3, P_4);
		if (P_2 - P_1 >= P_4 || P_1 < P_0)
		{
			return o(P_1, P_3, P_4);
		}
		if (P_2 > P_0 + P_4)
		{
			return o(P_2 - P_4, P_3, P_4);
		}
		return P_0;
	}

	public static Rh v(float P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = o(P_1, P_2);
		if (P_3 <= 0f || num <= 0f)
		{
			return new Rh(0f, MathF.Max(0f, P_3));
		}
		float num2 = Math.Clamp(P_3 * P_2 / P_1, MathF.Min(P_4, P_3), P_3);
		return new Rh((P_3 - num2) * o(P_0, P_1, P_2) / num, num2);
	}

	public static float o(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5)
	{
		float num = P_4 - v(P_0, P_2, P_3, P_4, P_5).v();
		if (num <= 0f)
		{
			return o(P_0, P_2, P_3);
		}
		return o(o(P_0, P_2, P_3) + P_1 * o(P_2, P_3) / num, P_2, P_3);
	}

	public static float o(float P_0, bool P_1, float P_2, float P_3)
	{
		return o(o(P_0, P_2, P_3) + (P_1 ? 1f : (-1f)) * P_3 * 0.85f, P_2, P_3);
	}

	public static (int First, int Last) o(IReadOnlyList<float> P_0, IReadOnlyList<float> P_1, float P_2, float P_3)
	{
		int num = -1;
		int item = -1;
		int num2 = Math.Min(P_0.Count, P_1.Count);
		for (int i = 0; i < num2; i++)
		{
			if (!(MathF.Min(P_0[i] + P_1[i], P_2 + P_3) - MathF.Max(P_0[i], P_2) < P_1[i] / 2f))
			{
				if (num < 0)
				{
					num = i;
				}
				item = i;
			}
		}
		if (num >= 0 || num2 == 0)
		{
			return (First: num, Last: item);
		}
		for (int j = 0; j < num2; j++)
		{
			if (P_0[j] + P_1[j] > P_2)
			{
				return (First: j, Last: j);
			}
		}
		return (First: num2 - 1, Last: num2 - 1);
	}
}
public sealed class Ri : IEquatable<Ri>
{
	[CompilerGenerated]
	private  IReadOnlyList<Rq> XQ;

	[CompilerGenerated]
	private  bool XE;

	[CompilerGenerated]
	private Type QAL
	{
		[CompilerGenerated]
		get
		{
			return typeof(Ri);
		}
	}

	public Ri(IReadOnlyList<Rq> P_0, bool P_1)
	{
		XQ = P_0;
		XE = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Rq> v()
	{
		return XQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<Rq> P_0)
	{
		XQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return XE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		XE = P_0;
	}

	public int o(TimeSpan P_0)
	{
		if (!R() || v().Count == 0)
		{
			return -1;
		}
		int num = 0;
		int num2 = v().Count - 1;
		int result = -1;
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			if (v()[num3].v() <= P_0)
			{
				result = num3;
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return result;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ew());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ef());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eA());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ri? P_0, Ri? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ri? P_0, Ri? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAL) * -1521134295 + EqualityComparer<IReadOnlyList<Rq>>.Default.GetHashCode(XQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(XE);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Ri);
	}

	[CompilerGenerated]
	public bool Equals(Ri? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAL == P_0.QAL && EqualityComparer<IReadOnlyList<Rq>>.Default.Equals(XQ, P_0.XQ))
			{
				return EqualityComparer<bool>.Default.Equals(XE, P_0.XE);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Ri Q()
	{
		return new Ri(this);
	}

	[CompilerGenerated]
	private Ri(Ri P_0)
	{
		XQ = P_0.XQ;
		XE = P_0.XE;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<Rq> P_0, out bool P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
