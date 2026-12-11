using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Q;

namespace k;

public  struct kW(string P_0, string P_1, int? P_2, bool P_3) : IEquatable<kW>
{
	[CompilerGenerated]
	private  string mS = P_0;

	[CompilerGenerated]
	private  string mK = P_1;

	[CompilerGenerated]
	private  int? mV = P_2;

	[CompilerGenerated]
	private  bool ms = P_3;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return mS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		mS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return mK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		mK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? R()
	{
		return mV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int? P_0)
	{
		mV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return ms;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		ms = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wB());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aj());
		P_0.Append((object?)o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ej());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wX());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kW P_0, kW P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kW P_0, kW P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<string>.Default.GetHashCode(mS) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(mK)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(mV)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ms);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is kW)
		{
			return Equals((kW)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(kW P_0)
	{
		if (EqualityComparer<string>.Default.Equals(mS, P_0.mS) && EqualityComparer<string>.Default.Equals(mK, P_0.mK) && EqualityComparer<int?>.Default.Equals(mV, P_0.mV))
		{
			return EqualityComparer<bool>.Default.Equals(ms, P_0.ms);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out int? P_2, out bool P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public sealed class kw : IEquatable<kw>
{
	[CompilerGenerated]
	private  string PI;

	[CompilerGenerated]
	private  string Pu;

	[CompilerGenerated]
	private  DateTimeOffset PS;

	[CompilerGenerated]
	private  bool PK;

	[CompilerGenerated]
	private readonly string? PV;

	[CompilerGenerated]
	private  int Ps;

	[CompilerGenerated]
	private  int PY;

	[CompilerGenerated]
	private readonly IReadOnlyList<string>? PL;

	[CompilerGenerated]
	private readonly IReadOnlyList<string>? Py;

	[CompilerGenerated]
	private Type QOz
	{
		[CompilerGenerated]
		get
		{
			return typeof(kw);
		}
	}

	public string? QOG
	{
		[CompilerGenerated]
		get
		{
			return PV;
		}
		[CompilerGenerated]
		init
		{
			PV = value;
		}
	}

	public IReadOnlyList<string>? QOP
	{
		[CompilerGenerated]
		get
		{
			return PL;
		}
		[CompilerGenerated]
		init
		{
			PL = value;
		}
	}

	public IReadOnlyList<string>? QHo
	{
		[CompilerGenerated]
		get
		{
			return Py;
		}
		[CompilerGenerated]
		init
		{
			Py = value;
		}
	}

	public string? QHv
	{
		get
		{
			string text = QOG;
			if (text == null)
			{
				IReadOnlyList<string> readOnlyList = QOP;
				if (readOnlyList != null && readOnlyList.Count == 1)
				{
					string text2 = readOnlyList[0];
					if (Qw.v__dup529(text2))
					{
						text = text2;
						goto IL_005f;
					}
				}
				return null;
			}
			goto IL_005f;
			IL_005f:
			return text;
		}
	}

	public kw(string P_0, string P_1, DateTimeOffset P_2, bool P_3 = false, string? ImagePath = null, int P_5 = 0, int P_6 = 0, IReadOnlyList<string>? Files = null, IReadOnlyList<string>? Folders = null)
	{
		PI = P_0;
		Pu = P_1;
		PS = P_2;
		PK = P_3;
		PV = ImagePath;
		Ps = P_5;
		PY = P_6;
		PL = Files;
		Py = Folders;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return PI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		PI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Pu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Pu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset Q()
	{
		return PS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		PS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return PK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		PK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int k()
	{
		return Ps;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		Ps = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int B()
	{
		return PY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		PY = P_0;
	}

	[SpecialName]
	public bool N()
	{
		return QOG != null;
	}

	[SpecialName]
	public bool l()
	{
		IReadOnlyList<string> readOnlyList = QOP;
		if (readOnlyList != null)
		{
			return readOnlyList.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fT());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fq());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fi());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fb());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fj());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fn());
		P_0.Append((object?)QOG);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fJ());
		P_0.Append(QOP);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fm());
		P_0.Append(QHo);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fz());
		P_0.Append(N().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fG());
		P_0.Append(l().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fP());
		P_0.Append((object?)QHv);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kw? P_0, kw? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kw? P_0, kw? P_1)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(QOz) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PI)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Pu)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(PS)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(PK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PV)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Ps)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(PY)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(PL)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Py);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as kw);
	}

	[CompilerGenerated]
	public bool Equals(kw? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOz == P_0.QOz && EqualityComparer<string>.Default.Equals(PI, P_0.PI) && EqualityComparer<string>.Default.Equals(Pu, P_0.Pu) && EqualityComparer<DateTimeOffset>.Default.Equals(PS, P_0.PS) && EqualityComparer<bool>.Default.Equals(PK, P_0.PK) && EqualityComparer<string>.Default.Equals(PV, P_0.PV) && EqualityComparer<int>.Default.Equals(Ps, P_0.Ps) && EqualityComparer<int>.Default.Equals(PY, P_0.PY) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(PL, P_0.PL))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(Py, P_0.Py);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public kw M()
	{
		return new kw(this);
	}

	[CompilerGenerated]
	private kw(kw P_0)
	{
		PI = P_0.PI;
		Pu = P_0.Pu;
		PS = P_0.PS;
		PK = P_0.PK;
		PV = P_0.PV;
		Ps = P_0.Ps;
		PY = P_0.PY;
		PL = P_0.PL;
		Py = P_0.Py;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out DateTimeOffset P_2, out bool P_3, out string? ImagePath, out int P_5, out int P_6, out IReadOnlyList<string>? Files, out IReadOnlyList<string>? Folders)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		ImagePath = QOG;
		P_5 = k();
		P_6 = B();
		Files = QOP;
		Folders = QHo;
	}
}
