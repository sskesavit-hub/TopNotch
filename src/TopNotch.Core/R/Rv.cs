using System;
using System.Runtime.CompilerServices;
using v;

namespace R;

public static class Rv
{
	public const bool Wo = true;

	public static readonly TimeSpan Wv = TimeSpan.FromDays(31);

	public static Ro o(vP P_0, DateTimeOffset P_1)
	{
		return o(P_0, P_1, true);
	}

	public static Ro o(vP P_0, DateTimeOffset P_1, bool P_2)
	{
		if (!P_2)
		{
			return Ro.EJ;
		}
		if (!P_0.o() || !P_0.v() || !P_0.R() || P_0.B())
		{
			return Ro.EJ;
		}
		if (P_0.E() != true)
		{
			return Ro.EJ;
		}
		if (string.IsNullOrWhiteSpace(P_0.k()))
		{
			return Ro.EJ;
		}
		bool? flag = P_0.Q();
		if (!flag.HasValue)
		{
			return Ro.EJ;
		}
		if (flag != true)
		{
			return Ro.Em;
		}
		return Ro.o(o(P_0.W(), P_1));
	}

	public static Ro o(bool P_0, bool P_1, bool P_2)
	{
		return Ro.EJ;
	}

	public static Ro o(Ro P_0)
	{
		if (!P_0.E())
		{
			return P_0;
		}
		return Ro.EJ;
	}

	private static int? o(DateTimeOffset? P_0, DateTimeOffset P_1)
	{
		if (P_0.HasValue)
		{
			DateTimeOffset valueOrDefault = P_0.GetValueOrDefault();
			if (valueOrDefault.Year < 9999)
			{
				TimeSpan timeSpan = valueOrDefault - P_1;
				if (timeSpan <= TimeSpan.Zero || timeSpan > Wv)
				{
					return null;
				}
				return (int)Math.Ceiling(timeSpan.TotalDays);
			}
		}
		return null;
	}
}
public sealed class RV
{
	private readonly RK BA;

	private readonly RK Bd;

	public RV(Rs P_0, RY P_1)
	{
		BA = new RK(P_0, P_1.o());
		Bd = new RK(P_0, P_1.v());
	}

	[SpecialName]
	public Rs o()
	{
		return BA.o();
	}

	[SpecialName]
	public void o(Rs P_0)
	{
		BA.o(P_0);
		Bd.o(P_0);
	}

	[SpecialName]
	public RY v()
	{
		return new RY(BA.v(), Bd.v());
	}

	[SpecialName]
	public RY R()
	{
		return new RY(BA.R(), Bd.R());
	}

	[SpecialName]
	public bool Q()
	{
		if (BA.Q())
		{
			return Bd.Q();
		}
		return false;
	}

	[SpecialName]
	public RY E()
	{
		return new RY(BA.E(), Bd.E());
	}

	[SpecialName]
	public void o(RY P_0)
	{
		BA.R(P_0.o());
		Bd.R(P_0.v());
	}

	public void v(RY P_0)
	{
		BA.Q(P_0.o());
		Bd.Q(P_0.v());
	}

	public RY o(float P_0)
	{
		BA.E(P_0);
		Bd.E(P_0);
		return v();
	}
}
