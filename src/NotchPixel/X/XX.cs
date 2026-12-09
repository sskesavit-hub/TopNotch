using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NotchPixel.Core.Widgets;
using SkiaSharp;
using k;
using o;
using v;

namespace X;

public  struct XX(IReadOnlyList<vF>? Todos, vH? City, SKImage? Photo, string P_3, IReadOnlyList<kW>? Devices, string P_5 = "", string P_6 = "", DateOnly? P_7 = null, string P_8 = "", string P_9 = "", Ba? Rates = null, IReadOnlyList<va>? Sites = null, m? Ping = null, string P_13 = "", h? Screen = null, IReadOnlyList<vH>? Cities = null) : IEquatable<XX>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<vF>? vOX = Todos;

	[CompilerGenerated]
	private readonly vH? vOZ = City;

	[CompilerGenerated]
	private readonly SKImage? vON = Photo;

	[CompilerGenerated]
	private  string vOl = P_3;

	[CompilerGenerated]
	private readonly IReadOnlyList<kW>? vOC = Devices;

	[CompilerGenerated]
	private  string vOM = P_5;

	[CompilerGenerated]
	private  string vOD = P_6;

	[CompilerGenerated]
	private  DateOnly? vOF = P_7;

	[CompilerGenerated]
	private  string vOx = P_8;

	[CompilerGenerated]
	private  string vOp = P_9;

	[CompilerGenerated]
	private readonly Ba? vOg = Rates;

	[CompilerGenerated]
	private readonly IReadOnlyList<va>? vOa = Sites;

	[CompilerGenerated]
	private readonly m? vOe = Ping;

	[CompilerGenerated]
	private  string vOt = P_13;

	[CompilerGenerated]
	private readonly h? vOw = Screen;

	[CompilerGenerated]
	private readonly IReadOnlyList<vH>? vOf = Cities;

	public IReadOnlyList<vF>? QHm
	{
		[CompilerGenerated]
		get
		{
			return vOX;
		}
		[CompilerGenerated]
		init
		{
			vOX = value;
		}
	}

	public vH? QHz
	{
		[CompilerGenerated]
		get
		{
			return vOZ;
		}
		[CompilerGenerated]
		init
		{
			vOZ = value;
		}
	}

	public SKImage? QHG
	{
		[CompilerGenerated]
		get
		{
			return vON;
		}
		[CompilerGenerated]
		init
		{
			vON = value;
		}
	}

	public IReadOnlyList<kW>? QHP
	{
		[CompilerGenerated]
		get
		{
			return vOC;
		}
		[CompilerGenerated]
		init
		{
			vOC = value;
		}
	}

	public Ba? QUo
	{
		[CompilerGenerated]
		get
		{
			return vOg;
		}
		[CompilerGenerated]
		init
		{
			vOg = value;
		}
	}

	public IReadOnlyList<va>? QUv
	{
		[CompilerGenerated]
		get
		{
			return vOa;
		}
		[CompilerGenerated]
		init
		{
			vOa = value;
		}
	}

	public m? QUR
	{
		[CompilerGenerated]
		get
		{
			return vOe;
		}
		[CompilerGenerated]
		init
		{
			vOe = value;
		}
	}

	public h? QUQ
	{
		[CompilerGenerated]
		get
		{
			return vOw;
		}
		[CompilerGenerated]
		init
		{
			vOw = value;
		}
	}

	public IReadOnlyList<vH>? QUE
	{
		[CompilerGenerated]
		get
		{
			return vOf;
		}
		[CompilerGenerated]
		init
		{
			vOf = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return vOl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vOl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return vOM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vOM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string k()
	{
		return vOD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		vOD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateOnly? B()
	{
		return vOF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateOnly? P_0)
	{
		vOF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string X()
	{
		return vOx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		vOx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Z()
	{
		return vOp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		vOp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string M()
	{
		return vOt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(string P_0)
	{
		vOt = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gf());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GA());
		P_0.Append(QHm);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gd());
		P_0.Append(QHz);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GO());
		P_0.Append(QHG);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GH());
		P_0.Append((object?)Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GU());
		P_0.Append(QHP);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KW());
		P_0.Append((object?)W());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MD());
		P_0.Append((object?)k());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MF());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mx());
		P_0.Append((object?)X());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mp());
		P_0.Append((object?)Z());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gc());
		P_0.Append(QUo);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gh());
		P_0.Append(QUv);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GI());
		P_0.Append(QUR);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Me());
		P_0.Append((object?)M());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gu());
		P_0.Append(QUQ);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GS());
		P_0.Append(QUE);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XX P_0, XX P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XX P_0, XX P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((((((((EqualityComparer<IReadOnlyList<vF>>.Default.GetHashCode(vOX) * -1521134295 + EqualityComparer<vH>.Default.GetHashCode(vOZ)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(vON)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vOl)) * -1521134295 + EqualityComparer<IReadOnlyList<kW>>.Default.GetHashCode(vOC)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vOM)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vOD)) * -1521134295 + EqualityComparer<DateOnly?>.Default.GetHashCode(vOF)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vOx)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vOp)) * -1521134295 + EqualityComparer<Ba>.Default.GetHashCode(vOg)) * -1521134295 + EqualityComparer<IReadOnlyList<va>>.Default.GetHashCode(vOa)) * -1521134295 + EqualityComparer<m>.Default.GetHashCode(vOe)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vOt)) * -1521134295 + EqualityComparer<h>.Default.GetHashCode(vOw)) * -1521134295 + EqualityComparer<IReadOnlyList<vH>>.Default.GetHashCode(vOf);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is XX)
		{
			return Equals((XX)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(XX P_0)
	{
		if (EqualityComparer<IReadOnlyList<vF>>.Default.Equals(vOX, P_0.vOX) && EqualityComparer<vH>.Default.Equals(vOZ, P_0.vOZ) && EqualityComparer<SKImage>.Default.Equals(vON, P_0.vON) && EqualityComparer<string>.Default.Equals(vOl, P_0.vOl) && EqualityComparer<IReadOnlyList<kW>>.Default.Equals(vOC, P_0.vOC) && EqualityComparer<string>.Default.Equals(vOM, P_0.vOM) && EqualityComparer<string>.Default.Equals(vOD, P_0.vOD) && EqualityComparer<DateOnly?>.Default.Equals(vOF, P_0.vOF) && EqualityComparer<string>.Default.Equals(vOx, P_0.vOx) && EqualityComparer<string>.Default.Equals(vOp, P_0.vOp) && EqualityComparer<Ba>.Default.Equals(vOg, P_0.vOg) && EqualityComparer<IReadOnlyList<va>>.Default.Equals(vOa, P_0.vOa) && EqualityComparer<m>.Default.Equals(vOe, P_0.vOe) && EqualityComparer<string>.Default.Equals(vOt, P_0.vOt) && EqualityComparer<h>.Default.Equals(vOw, P_0.vOw))
		{
			return EqualityComparer<IReadOnlyList<vH>>.Default.Equals(vOf, P_0.vOf);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<vF>? Todos, out vH? City, out SKImage? Photo, out string P_3, out IReadOnlyList<kW>? Devices, out string P_5, out string P_6, out DateOnly? P_7, out string P_8, out string P_9, out Ba? Rates, out IReadOnlyList<va>? Sites, out m? Ping, out string P_13, out h? Screen, out IReadOnlyList<vH>? Cities)
	{
		Todos = QHm;
		City = QHz;
		Photo = QHG;
		P_3 = Q();
		Devices = QHP;
		P_5 = W();
		P_6 = k();
		P_7 = B();
		P_8 = X();
		P_9 = Z();
		Rates = QUo;
		Sites = QUv;
		Ping = QUR;
		P_13 = M();
		Screen = QUQ;
		Cities = QUE;
	}
}
public  struct Xx(IdleFaceKind P_0, PetKind P_1, n P_2) : IEquatable<Xx>
{
	[CompilerGenerated]
	private  IdleFaceKind vUZ = P_0;

	[CompilerGenerated]
	private  PetKind vUN = P_1;

	[CompilerGenerated]
	private  n vUl = P_2;

	[SpecialName]
	[CompilerGenerated]
	public IdleFaceKind o()
	{
		return vUZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IdleFaceKind P_0)
	{
		vUZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public PetKind v()
	{
		return vUN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(PetKind P_0)
	{
		vUN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public n R()
	{
		return vUl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(n P_0)
	{
		vUl = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWr());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWT());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWq());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWi());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xx P_0, Xx P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xx P_0, Xx P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<IdleFaceKind>.Default.GetHashCode(vUZ) * -1521134295 + EqualityComparer<PetKind>.Default.GetHashCode(vUN)) * -1521134295 + EqualityComparer<n>.Default.GetHashCode(vUl);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xx)
		{
			return Equals((Xx)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xx P_0)
	{
		if (EqualityComparer<IdleFaceKind>.Default.Equals(vUZ, P_0.vUZ) && EqualityComparer<PetKind>.Default.Equals(vUN, P_0.vUN))
		{
			return EqualityComparer<n>.Default.Equals(vUl, P_0.vUl);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out IdleFaceKind P_0, out PetKind P_1, out n P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
