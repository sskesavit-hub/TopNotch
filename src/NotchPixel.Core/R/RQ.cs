using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Store;

namespace R;

public static class RQ
{
	public const int WZ = 5;

	public const int WN = 5;

	public const int Wl = 20;

	public static readonly TimeSpan WC = TimeSpan.FromDays(90);

	public static bool o(RR P_0, DateTimeOffset P_1)
	{
		return v(P_0, P_1) == RatingPromptDecision.Show;
	}

	public static RatingPromptDecision v(RR P_0, DateTimeOffset P_1)
	{
		if (P_0.k())
		{
			return RatingPromptDecision.AlreadyRated;
		}
		if (string.IsNullOrWhiteSpace(P_0.Q()))
		{
			return RatingPromptDecision.UnknownVersion;
		}
		if (o(P_0.Q(), P_0.QAs))
		{
			return RatingPromptDecision.SameVersion;
		}
		DateTimeOffset? dateTimeOffset = P_0.W();
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			if (P_1 - valueOrDefault < WC)
			{
				return RatingPromptDecision.TooSoon;
			}
		}
		if (P_0.o() < 5)
		{
			return RatingPromptDecision.TooFewDays;
		}
		if (P_0.v() == RatingWin.None)
		{
			return RatingPromptDecision.NoWin;
		}
		if (!P_0.R())
		{
			return RatingPromptDecision.Busy;
		}
		return RatingPromptDecision.Show;
	}

	public static RatingWin o(int P_0)
	{
		if (P_0 < 5)
		{
			return RatingWin.None;
		}
		return RatingWin.FilesSentToPhone;
	}

	public static RatingWin v(int P_0)
	{
		if (P_0 < 20)
		{
			return RatingWin.None;
		}
		return RatingWin.IslandOpens;
	}

	private static bool o(string P_0, string? last)
	{
		if (string.IsNullOrWhiteSpace(last))
		{
			return false;
		}
		string text = P_0.Trim();
		string text2 = last.Trim();
		if (Version.TryParse(text, out Version result) && Version.TryParse(text2, out Version result2))
		{
			return o(result) == o(result2);
		}
		return string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
	}

	private static Version o(Version P_0)
	{
		return new Version(P_0.Major, P_0.Minor, Math.Max(0, P_0.Build), Math.Max(0, P_0.Revision));
	}
}
public sealed class Rq : IEquatable<Rq>
{
	[CompilerGenerated]
	private  TimeSpan Xv;

	[CompilerGenerated]
	private  string XR;

	[CompilerGenerated]
	private Type QAY
	{
		[CompilerGenerated]
		get
		{
			return typeof(Rq);
		}
	}

	public Rq(TimeSpan P_0, string P_1)
	{
		Xv = P_0;
		XR = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan v()
	{
		return Xv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TimeSpan P_0)
	{
		Xv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return XR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		XR = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ee());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.et());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Rq? P_0, Rq? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Rq? P_0, Rq? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAY) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(Xv)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(XR);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Rq);
	}

	[CompilerGenerated]
	public bool Equals(Rq? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAY == P_0.QAY && EqualityComparer<TimeSpan>.Default.Equals(Xv, P_0.Xv))
			{
				return EqualityComparer<string>.Default.Equals(XR, P_0.XR);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Rq Q()
	{
		return new Rq(this);
	}

	[CompilerGenerated]
	private Rq(Rq P_0)
	{
		Xv = P_0.Xv;
		XR = P_0.XR;
	}

	[CompilerGenerated]
	public void o(out TimeSpan P_0, out string P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
