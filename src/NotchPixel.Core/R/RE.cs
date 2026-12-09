using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public  struct RE(int P_0, DateOnly? P_1) : IEquatable<RE>
{
	[CompilerGenerated]
	private  int WM = P_0;

	[CompilerGenerated]
	private  DateOnly? WD = P_1;

	public static readonly RE WF = new RE(0, null);

	[SpecialName]
	[CompilerGenerated]
	public int o()
	{
		return WM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		WM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateOnly? v()
	{
		return WD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateOnly? P_0)
	{
		WD = P_0;
	}

	public RE o(DateOnly P_0)
	{
		DateOnly? dateOnly = v();
		if (dateOnly.HasValue)
		{
			DateOnly valueOrDefault = dateOnly.GetValueOrDefault();
			if (P_0 <= valueOrDefault)
			{
				return this;
			}
		}
		return new RE(Math.Max(0, o()) + 1, P_0);
	}

	public RE o(DateTimeOffset P_0)
	{
		return o(DateOnly.FromDateTime(P_0.DateTime));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pt());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pw());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pf());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RE P_0, RE P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RE P_0, RE P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(WM) * -1521134295 + EqualityComparer<DateOnly?>.Default.GetHashCode(WD);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RE)
		{
			return Equals((RE)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RE P_0)
	{
		if (EqualityComparer<int>.Default.Equals(WM, P_0.WM))
		{
			return EqualityComparer<DateOnly?>.Default.Equals(WD, P_0.WD);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out int P_0, out DateOnly? P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public sealed class Re
{
	private readonly int kl;

	private readonly int kC;

	private readonly float[] kM;

	private long kD;

	public Re(int P_0, int P_1)
	{
		if (P_0 <= 0)
		{
			throw new ArgumentOutOfRangeException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ad());
		}
		if (P_1 <= 0)
		{
			throw new ArgumentOutOfRangeException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aO());
		}
		kl = P_0;
		kC = P_1;
		kM = new float[P_0 * P_1];
	}

	public void o(long P_0, ReadOnlySpan<float> P_1)
	{
		int num = P_1.Length / kl;
		for (int i = 0; i < num; i++)
		{
			long num2 = P_0 + i;
			if (num2 >= kD)
			{
				if (num2 >= kD + kC)
				{
					break;
				}
				int num3 = v(num2);
				for (int j = 0; j < kl; j++)
				{
					kM[num3 + j] += P_1[i * kl + j];
				}
			}
		}
	}

	public float[] o(long P_0, int P_1)
	{
		float[] array = new float[P_1 * kl];
		for (int i = 0; i < P_1; i++)
		{
			long num = P_0 + i;
			if (num >= kD && num < kD + kC)
			{
				int num2 = v(num);
				for (int j = 0; j < kl; j++)
				{
					array[i * kl + j] = Math.Clamp(kM[num2 + j], -1f, 1f);
				}
			}
		}
		o(P_0 + P_1);
		return array;
	}

	private void o(long P_0)
	{
		if (P_0 > kD)
		{
			long num = Math.Min(P_0 - kD, kC);
			for (long num2 = 0L; num2 < num; num2++)
			{
				Array.Clear(kM, v(kD + num2), kl);
			}
			kD = P_0;
		}
	}

	private int v(long P_0)
	{
		return (int)(P_0 % kC) * kl;
	}
}
