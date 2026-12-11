using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;

namespace Q;

public sealed class QC : IEquatable<QC>
{
	[CompilerGenerated]
	private  ChatPlatform ZU;

	[CompilerGenerated]
	private  string Zc;

	[CompilerGenerated]
	private  string Zh;

	[CompilerGenerated]
	private  string ZI;

	[CompilerGenerated]
	private  uint Zu;

	[CompilerGenerated]
	private  DateTimeOffset ZS;

	[CompilerGenerated]
	private  string ZK;

	[CompilerGenerated]
	private  string ZV;

	[CompilerGenerated]
	private Type QAb
	{
		[CompilerGenerated]
		get
		{
			return typeof(QC);
		}
	}

	public QC(ChatPlatform P_0, string P_1, string P_2, string P_3, uint P_4, DateTimeOffset P_5, string P_6 = "", string P_7 = "")
	{
		ZU = P_0;
		Zc = P_1;
		Zh = P_2;
		ZI = P_3;
		Zu = P_4;
		ZS = P_5;
		ZK = P_6;
		ZV = P_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ChatPlatform v()
	{
		return ZU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ChatPlatform P_0)
	{
		ZU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Zc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Zc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return Zh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Zh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return ZI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		ZI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint W()
	{
		return Zu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(uint P_0)
	{
		Zu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset k()
	{
		return ZS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		ZS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string B()
	{
		return ZK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		ZK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string X()
	{
		return ZV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		ZV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fp());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fg());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fa());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fe());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ft());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xj());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fw());
		P_0.Append((object?)B());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ff());
		P_0.Append((object?)X());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QC? P_0, QC? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QC? P_0, QC? P_1)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(QAb) * -1521134295 + EqualityComparer<ChatPlatform>.Default.GetHashCode(ZU)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zh)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ZI)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Zu)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(ZS)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ZK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ZV);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QC);
	}

	[CompilerGenerated]
	public bool Equals(QC? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAb == P_0.QAb && EqualityComparer<ChatPlatform>.Default.Equals(ZU, P_0.ZU) && EqualityComparer<string>.Default.Equals(Zc, P_0.Zc) && EqualityComparer<string>.Default.Equals(Zh, P_0.Zh) && EqualityComparer<string>.Default.Equals(ZI, P_0.ZI) && EqualityComparer<uint>.Default.Equals(Zu, P_0.Zu) && EqualityComparer<DateTimeOffset>.Default.Equals(ZS, P_0.ZS) && EqualityComparer<string>.Default.Equals(ZK, P_0.ZK))
			{
				return EqualityComparer<string>.Default.Equals(ZV, P_0.ZV);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QC Z()
	{
		return new QC(this);
	}

	[CompilerGenerated]
	private QC(QC P_0)
	{
		ZU = P_0.ZU;
		Zc = P_0.Zc;
		Zh = P_0.Zh;
		ZI = P_0.ZI;
		Zu = P_0.Zu;
		ZS = P_0.ZS;
		ZK = P_0.ZK;
		ZV = P_0.ZV;
	}

	[CompilerGenerated]
	public void o(out ChatPlatform P_0, out string P_1, out string P_2, out string P_3, out uint P_4, out DateTimeOffset P_5, out string P_6, out string P_7)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
		P_7 = X();
	}
}
public static class Qc
{
	public static (int X, int Y, int W, int H) o((int Left, int Top, int Right, int Bottom) shape, (int X, int Y, int W, int H) stage, int P_2, int P_3)
	{
		int num = Math.Max(stage.X, shape.Left - P_2);
		int num2 = Math.Max(stage.Y, shape.Top - P_3);
		int num3 = Math.Min(stage.X + stage.W, shape.Right + P_2);
		int num4 = Math.Min(stage.Y + stage.H, shape.Bottom + P_3);
		return (X: num, Y: num2, W: Math.Max(0, num3 - num), H: Math.Max(0, num4 - num2));
	}
}
