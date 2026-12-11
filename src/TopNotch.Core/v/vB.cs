using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public static class vB
{
	public const double RT = 29.530588853;

	private static readonly DateTimeOffset Rq = new DateTimeOffset(2000, 1, 6, 18, 14, 0, TimeSpan.Zero);

	public static vk o(DateTimeOffset P_0)
	{
		double num = (P_0 - Rq).TotalDays / 29.530588853 % 1.0;
		if (num < 0.0)
		{
			num++;
		}
		double num2 = (1.0 - Math.Cos(Math.PI * 2.0 * num)) / 2.0;
		return new vk(num, num2, o(num));
	}

	private static string o(double P_0)
	{
		return (int)Math.Floor((P_0 * 8.0 + 0.5) % 8.0) switch
		{
			0 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BU(), 
			1 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bc(), 
			2 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bh(), 
			3 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BI(), 
			4 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bu(), 
			5 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BS(), 
			6 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BK(), 
			_ => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BV(), 
		};
	}
}
public  struct vb(vi P_0, float P_1) : IEquatable<vb>
{
	[CompilerGenerated]
	private  vi Ea = P_0;

	[CompilerGenerated]
	private  float Ee = P_1;

	[SpecialName]
	[CompilerGenerated]
	public vi o()
	{
		return Ea;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(vi P_0)
	{
		Ea = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Ee;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Ee = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xr());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xT());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xq());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vb P_0, vb P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vb P_0, vb P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<vi>.Default.GetHashCode(Ea) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Ee);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vb)
		{
			return Equals((vb)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vb P_0)
	{
		if (EqualityComparer<vi>.Default.Equals(Ea, P_0.Ea))
		{
			return EqualityComparer<float>.Default.Equals(Ee, P_0.Ee);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out vi P_0, out float P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
