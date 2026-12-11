using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using W;

namespace R;

public  struct RY(float P_0, float P_1) : IEquatable<RY>
{
	[CompilerGenerated]
	private  float BY = P_0;

	[CompilerGenerated]
	private  float BL = P_1;

	public static readonly RY By = new RY(0f, 0f);

	public static readonly RY Br = new RY(1f, 1f);

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return BY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		BY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return BL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		BL = P_0;
	}

	public static RY operator +(RY P_0, RY P_1)
	{
		return new RY(P_0.o() + P_1.o(), P_0.v() + P_1.v());
	}

	public static RY operator -(RY P_0, RY P_1)
	{
		return new RY(P_0.o() - P_1.o(), P_0.v() - P_1.v());
	}

	public static RY operator *(RY P_0, RY P_1)
	{
		return new RY(P_0.o() * P_1.o(), P_0.v() * P_1.v());
	}

	public static RY operator *(RY P_0, float P_1)
	{
		return new RY(P_0.o() * P_1, P_0.v() * P_1);
	}

	public static RY operator *(float P_0, RY P_1)
	{
		return new RY(P_1.o() * P_0, P_1.v() * P_0);
	}

	public static RY operator /(RY P_0, float P_1)
	{
		return new RY(P_0.o() / P_1, P_0.v() / P_1);
	}

	[SpecialName]
	public float R()
	{
		return MathF.Sqrt(o() * o() + v() * v());
	}

	public static RY o(RY P_0, RY P_1, float P_2)
	{
		return new RY(P_0.o() + (P_1.o() - P_0.o()) * P_2, P_0.v() + (P_1.v() - P_0.v()) * P_2);
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eR());
		defaultInterpolatedStringHandler.AppendFormatted(o(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eQ());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM());
		defaultInterpolatedStringHandler.AppendFormatted(v(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eQ());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eE());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[CompilerGenerated]
	private bool o(StringBuilder P_0)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wu());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Zv());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xZ());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RY P_0, RY P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RY P_0, RY P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(BY) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(BL);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RY)
		{
			return Equals((RY)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RY P_0)
	{
		if (EqualityComparer<float>.Default.Equals(BY, P_0.BY))
		{
			return EqualityComparer<float>.Default.Equals(BL, P_0.BL);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public  struct Ry(Wp P_0, Wp P_1) : IEquatable<Ry>
{
	[CompilerGenerated]
	private  Wp Bn = P_0;

	[CompilerGenerated]
	private  Wp BJ = P_1;

	public static readonly Ry Bm = new Ry(new Wp(22, 22, 26), new Wp(245, 245, 247));

	private const int Bz = 12;

	private const double BG = 0.25;

	private const double BP = 0.18;

	[SpecialName]
	[CompilerGenerated]
	public Wp o()
	{
		return Bn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Wp P_0)
	{
		Bn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wp v()
	{
		return BJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Wp P_0)
	{
		BJ = P_0;
	}

	public static Ry o(IReadOnlyList<Wp> P_0)
	{
		if (P_0.Count == 0)
		{
			return Bm;
		}
		double[] array = new double[12];
		double[] array2 = new double[12];
		double[] array3 = new double[12];
		double[] array4 = new double[12];
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (Wp item in P_0)
		{
			num += (double)(int)item.o();
			num2 += (double)(int)item.v();
			num3 += (double)(int)item.R();
			var (num4, num5, num6) = R(item);
			if (!(num5 < 0.25) && !(num6 < 0.2))
			{
				double num7 = num5 * num5 * num6;
				int num8 = (int)(num4 / 360.0 * 12.0) % 12;
				array[num8] += num7;
				array2[num8] += (double)(int)item.o() * num7;
				array3[num8] += (double)(int)item.v() * num7;
				array4[num8] += (double)(int)item.R() * num7;
			}
		}
		int count = P_0.Count;
		Wp wp = new Wp((byte)(num / (double)count), (byte)(num2 / (double)count), (byte)(num3 / (double)count));
		int num9 = Array.IndexOf(array, array.Max());
		bool flag = array[num9] > (double)count * 0.02;
		Wp wp2 = (flag ? new Wp((byte)(array2[num9] / array[num9]), (byte)(array3[num9] / array[num9]), (byte)(array4[num9] / array[num9])) : new Wp(232, 232, 236));
		Wp wp3 = (flag ? o(wp, wp2, 0.35) : wp);
		return new Ry(o(wp3, 0.18 / Math.Max(Q(wp3), 0.18)), v(wp2, 0.72));
	}

	private static (double H, double S, double V) R(Wp P_0)
	{
		double num = (double)(int)P_0.o() / 255.0;
		double num2 = (double)(int)P_0.v() / 255.0;
		double num3 = (double)(int)P_0.R() / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = Math.Min(num, Math.Min(num2, num3));
		double num6 = num4 - num5;
		double item = ((num4 <= 0.0) ? 0.0 : (num6 / num4));
		double num7 = 0.0;
		if (num6 > 0.0)
		{
			if (num4 == num)
			{
				num7 = 60.0 * ((num2 - num3) / num6 % 6.0);
			}
			else
			{
				num7 = ((num4 != num2) ? (60.0 * ((num - num2) / num6 + 4.0)) : (60.0 * ((num3 - num) / num6 + 2.0)));
			}
		}
		if (num7 < 0.0)
		{
			num7 += 360.0;
		}
		return (H: num7, S: item, V: num4);
	}

	private static double Q(Wp P_0)
	{
		return (double)(int)Math.Max(P_0.o(), Math.Max(P_0.v(), P_0.R())) / 255.0;
	}

	private static Wp o(Wp P_0, double P_1)
	{
		return new Wp((byte)Math.Clamp((double)(int)P_0.o() * P_1, 0.0, 255.0), (byte)Math.Clamp((double)(int)P_0.v() * P_1, 0.0, 255.0), (byte)Math.Clamp((double)(int)P_0.R() * P_1, 0.0, 255.0));
	}

	private static Wp o(Wp P_0, Wp P_1, double P_2)
	{
		return new Wp((byte)((double)(int)P_0.o() + (double)(P_1.o() - P_0.o()) * P_2), (byte)((double)(int)P_0.v() + (double)(P_1.v() - P_0.v()) * P_2), (byte)((double)(int)P_0.R() + (double)(P_1.R() - P_0.R()) * P_2));
	}

	private static Wp v(Wp P_0, double P_1)
	{
		double num = Q(P_0);
		if (num >= P_1)
		{
			return P_0;
		}
		if (num <= 0.0)
		{
			return new Wp((byte)(P_1 * 255.0), (byte)(P_1 * 255.0), (byte)(P_1 * 255.0));
		}
		return o(o(P_0, P_1 / num), new Wp(byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.25);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eX());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eZ());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eN());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ry P_0, Ry P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ry P_0, Ry P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Wp>.Default.GetHashCode(Bn) * -1521134295 + EqualityComparer<Wp>.Default.GetHashCode(BJ);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Ry)
		{
			return Equals((Ry)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Ry P_0)
	{
		if (EqualityComparer<Wp>.Default.Equals(Bn, P_0.Bn))
		{
			return EqualityComparer<Wp>.Default.Equals(BJ, P_0.BJ);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out Wp P_0, out Wp P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
