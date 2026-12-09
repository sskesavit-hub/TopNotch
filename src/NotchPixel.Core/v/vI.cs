using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Taskbar;

namespace v;

public static class vI
{
	public const double Qq = 0.6;

	public static bool o(bool P_0, bool P_1, bool P_2)
	{
		if (!P_1)
		{
			return P_0 & P_2;
		}
		return true;
	}

	public static bool o(bool P_0, bool P_1, double P_2)
	{
		if (P_0 & P_1)
		{
			return P_2 >= 0.6;
		}
		return false;
	}
}
public  struct vi(TaskbarSlotKind P_0, float P_1, int P_2 = -1) : IEquatable<vi>
{
	[CompilerGenerated]
	private  TaskbarSlotKind Ex = P_0;

	[CompilerGenerated]
	private  float Ep = P_1;

	[CompilerGenerated]
	private  int Eg = P_2;

	[SpecialName]
	[CompilerGenerated]
	public TaskbarSlotKind o()
	{
		return Ex;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TaskbarSlotKind P_0)
	{
		Ex = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Ep;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Ep = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return Eg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		Eg = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xL());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xK());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bp());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xy());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vi P_0, vi P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vi P_0, vi P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<TaskbarSlotKind>.Default.GetHashCode(Ex) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Ep)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Eg);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vi)
		{
			return Equals((vi)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vi P_0)
	{
		if (EqualityComparer<TaskbarSlotKind>.Default.Equals(Ex, P_0.Ex) && EqualityComparer<float>.Default.Equals(Ep, P_0.Ep))
		{
			return EqualityComparer<int>.Default.Equals(Eg, P_0.Eg);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out TaskbarSlotKind P_0, out float P_1, out int P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
