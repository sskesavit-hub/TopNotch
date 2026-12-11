using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public static class vZ
{
	public static int o(DateOnly P_0, DateOnly P_1)
	{
		return P_0.DayNumber - P_1.DayNumber;
	}

	public static DateOnly? o(string? P_0)
	{
		if (!DateOnly.TryParseExact(P_0?.Trim(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Br(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return null;
		}
		return result;
	}
}
public sealed class vz : IEquatable<vz>
{
	[CompilerGenerated]
	private  string EK;

	[CompilerGenerated]
	private  bool EV;

	[CompilerGenerated]
	private Type QAV
	{
		[CompilerGenerated]
		get
		{
			return typeof(vz);
		}
	}

	public vz(string P_0, bool P_1)
	{
		EK = P_0;
		EV = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return EK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		EK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return EV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		EV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xm());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xz());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xG());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vz? P_0, vz? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vz? P_0, vz? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAV) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EK)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(EV);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vz);
	}

	[CompilerGenerated]
	public bool Equals(vz? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAV == P_0.QAV && EqualityComparer<string>.Default.Equals(EK, P_0.EK))
			{
				return EqualityComparer<bool>.Default.Equals(EV, P_0.EV);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vz Q()
	{
		return new vz(this);
	}

	[CompilerGenerated]
	private vz(vz P_0)
	{
		EK = P_0.EK;
		EV = P_0.EV;
	}

	[CompilerGenerated]
	public void o(out string P_0, out bool P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
