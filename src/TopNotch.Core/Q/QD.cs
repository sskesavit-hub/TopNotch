using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;

namespace Q;

public  struct QD(TwitchLineKind P_0, QC? Message = null, string P_2 = "") : IEquatable<QD>
{
	[CompilerGenerated]
	private  TwitchLineKind ZL = P_0;

	[CompilerGenerated]
	private readonly QC? Zy = Message;

	[CompilerGenerated]
	private  string Zr = P_2;

	public QC? QAn
	{
		[CompilerGenerated]
		get
		{
			return Zy;
		}
		[CompilerGenerated]
		init
		{
			Zy = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public TwitchLineKind o()
	{
		return ZL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TwitchLineKind P_0)
	{
		ZL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Zr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Zr = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fO());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fH());
		P_0.Append(QAn);
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QD P_0, QD P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QD P_0, QD P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<TwitchLineKind>.Default.GetHashCode(ZL) * -1521134295 + EqualityComparer<QC>.Default.GetHashCode(Zy)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zr);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is QD)
		{
			return Equals((QD)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(QD P_0)
	{
		if (EqualityComparer<TwitchLineKind>.Default.Equals(ZL, P_0.ZL) && EqualityComparer<QC>.Default.Equals(Zy, P_0.Zy))
		{
			return EqualityComparer<string>.Default.Equals(Zr, P_0.Zr);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out TwitchLineKind P_0, out QC? Message, out string P_2)
	{
		P_0 = o();
		Message = QAn;
		P_2 = R();
	}
}
public sealed class Qd : IEquatable<Qd>
{
	[CompilerGenerated]
	private  float Nt;

	[CompilerGenerated]
	private  float Nw;

	[CompilerGenerated]
	private  float Nf;

	[CompilerGenerated]
	private Type QAP
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qd);
		}
	}

	public Qd(float P_0, float P_1, float P_2)
	{
		Nt = P_0;
		Nw = P_1;
		Nf = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Nt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Nt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return Nw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		Nw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return Nf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float P_0)
	{
		Nf = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OI());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ou());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fD());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OS());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qd? P_0, Qd? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qd? P_0, Qd? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAP) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Nt)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Nw)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Nf);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qd);
	}

	[CompilerGenerated]
	public bool Equals(Qd? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAP == P_0.QAP && EqualityComparer<float>.Default.Equals(Nt, P_0.Nt) && EqualityComparer<float>.Default.Equals(Nw, P_0.Nw))
			{
				return EqualityComparer<float>.Default.Equals(Nf, P_0.Nf);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qd E()
	{
		return new Qd(this);
	}

	[CompilerGenerated]
	private Qd(Qd P_0)
	{
		Nt = P_0.Nt;
		Nw = P_0.Nw;
		Nf = P_0.Nf;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1, out float P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}
