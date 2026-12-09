using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using v;

namespace W;

public sealed class WY : IEquatable<WY>
{
	[CompilerGenerated]
	private  string jh;

	[CompilerGenerated]
	private  string jI;

	[CompilerGenerated]
	private readonly SKImage? ju;

	[CompilerGenerated]
	private  bool jS;

	[CompilerGenerated]
	private Type QOV
	{
		[CompilerGenerated]
		get
		{
			return typeof(WY);
		}
	}

	public SKImage? QOs
	{
		[CompilerGenerated]
		get
		{
			return ju;
		}
		[CompilerGenerated]
		init
		{
			ju = value;
		}
	}

	public WY(string P_0, string P_1, SKImage? Icon, bool P_3)
	{
		jh = P_0;
		jI = P_1;
		ju = Icon;
		jS = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return jh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		jh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return jI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		jI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return jS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		jS = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ab());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aj());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.an());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
		P_0.Append(QOs);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aJ());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WY? P_0, WY? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WY? P_0, WY? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QOV) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(jh)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(jI)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(ju)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(jS);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WY);
	}

	[CompilerGenerated]
	public bool Equals(WY? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOV == P_0.QOV && EqualityComparer<string>.Default.Equals(jh, P_0.jh) && EqualityComparer<string>.Default.Equals(jI, P_0.jI) && EqualityComparer<SKImage>.Default.Equals(ju, P_0.ju))
			{
				return EqualityComparer<bool>.Default.Equals(jS, P_0.jS);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WY W()
	{
		return new WY(this);
	}

	[CompilerGenerated]
	private WY(WY P_0)
	{
		jh = P_0.jh;
		jI = P_0.jI;
		ju = P_0.ju;
		jS = P_0.jS;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out SKImage? Icon, out bool P_3)
	{
		P_0 = v();
		P_1 = R();
		Icon = QOs;
		P_3 = E();
	}
}
public sealed class Wy : IEquatable<Wy>
{
	[CompilerGenerated]
	private  IReadOnlyList<vL> js;

	[CompilerGenerated]
	private  IReadOnlyList<WY> jY;

	[CompilerGenerated]
	private  IReadOnlyDictionary<string, SKImage> jL;

	[CompilerGenerated]
	private  IReadOnlyDictionary<string, WL> jy;

	[CompilerGenerated]
	private  IReadOnlySet<string> jr;

	[CompilerGenerated]
	private  bool jT;

	public static readonly IReadOnlySet<string> jq = new HashSet<string>();

	public static readonly Wy ji = new Wy(Array.Empty<vL>(), Array.Empty<WY>(), new Dictionary<string, SKImage>(), new Dictionary<string, WL>(), jq, true);

	[CompilerGenerated]
	private Type QOL
	{
		[CompilerGenerated]
		get
		{
			return typeof(Wy);
		}
	}

	public Wy(IReadOnlyList<vL> P_0, IReadOnlyList<WY> P_1, IReadOnlyDictionary<string, SKImage> P_2, IReadOnlyDictionary<string, WL> P_3, IReadOnlySet<string> P_4, bool P_5 = false)
	{
		js = P_0;
		jY = P_1;
		jL = P_2;
		jy = P_3;
		jr = P_4;
		jT = P_5;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vL> v()
	{
		return js;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<vL> P_0)
	{
		js = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WY> R()
	{
		return jY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<WY> P_0)
	{
		jY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyDictionary<string, SKImage> Q()
	{
		return jL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyDictionary<string, SKImage> P_0)
	{
		jL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyDictionary<string, WL> E()
	{
		return jy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyDictionary<string, WL> P_0)
	{
		jy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlySet<string> W()
	{
		return jr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlySet<string> P_0)
	{
		jr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return jT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		jT = P_0;
	}

	public bool o(string P_0)
	{
		if (!k())
		{
			return W().Contains(P_0);
		}
		return true;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aG());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aP());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eo());
		P_0.Append(R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ev());
		P_0.Append(Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eR());
		P_0.Append(E());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eQ());
		P_0.Append(W());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eE());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wy? P_0, Wy? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wy? P_0, Wy? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(QOL) * -1521134295 + EqualityComparer<IReadOnlyList<vL>>.Default.GetHashCode(js)) * -1521134295 + EqualityComparer<IReadOnlyList<WY>>.Default.GetHashCode(jY)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, SKImage>>.Default.GetHashCode(jL)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, WL>>.Default.GetHashCode(jy)) * -1521134295 + EqualityComparer<IReadOnlySet<string>>.Default.GetHashCode(jr)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(jT);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Wy);
	}

	[CompilerGenerated]
	public bool Equals(Wy? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOL == P_0.QOL && EqualityComparer<IReadOnlyList<vL>>.Default.Equals(js, P_0.js) && EqualityComparer<IReadOnlyList<WY>>.Default.Equals(jY, P_0.jY) && EqualityComparer<IReadOnlyDictionary<string, SKImage>>.Default.Equals(jL, P_0.jL) && EqualityComparer<IReadOnlyDictionary<string, WL>>.Default.Equals(jy, P_0.jy) && EqualityComparer<IReadOnlySet<string>>.Default.Equals(jr, P_0.jr))
			{
				return EqualityComparer<bool>.Default.Equals(jT, P_0.jT);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Wy B()
	{
		return new Wy(this);
	}

	[CompilerGenerated]
	private Wy(Wy P_0)
	{
		js = P_0.js;
		jY = P_0.jY;
		jL = P_0.jL;
		jy = P_0.jy;
		jr = P_0.jr;
		jT = P_0.jT;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<vL> P_0, out IReadOnlyList<WY> P_1, out IReadOnlyDictionary<string, SKImage> P_2, out IReadOnlyDictionary<string, WL> P_3, out IReadOnlySet<string> P_4, out bool P_5)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
	}
}
