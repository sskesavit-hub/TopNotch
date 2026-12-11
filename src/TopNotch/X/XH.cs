using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using SkiaSharp;
using W;

namespace X;

public sealed class XH : IEquatable<XH>
{
	[CompilerGenerated]
	private  string vcO;

	[CompilerGenerated]
	private  SKColor vcH;

	[CompilerGenerated]
	private  bool vcU;

	[CompilerGenerated]
	private  SKColor vcc;

	[CompilerGenerated]
	private  SKColor? vch;

	[CompilerGenerated]
	private readonly Wa vcI;

	public const string vcu = "black";

	public const string vcS = "white";

	public static readonly IReadOnlyList<(string Key, string Label)> vcK = new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[5]
	{
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBp()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ii(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBg()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ib(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBa()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iT(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBe()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ij(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBt())
	});

	public static readonly IReadOnlyList<(string Key, string Label)> vcV;

	public static readonly IReadOnlyList<(string Key, string Label)> vcs;

	[CompilerGenerated]
	private Type QUf
	{
		[CompilerGenerated]
		get
		{
			return typeof(XH);
		}
	}

	public XH(string P_0, SKColor P_1, bool P_2, SKColor P_3, SKColor? P_4 = null)
	{
		vcO = P_0;
		vcH = P_1;
		vcU = P_2;
		vcc = P_3;
		vch = P_4;
		vcI = Wa.o(R(P_3), R(P_1));
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vcO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vcO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKColor R()
	{
		return vcH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKColor P_0)
	{
		vcH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vcU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vcU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKColor E()
	{
		return vcc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(SKColor P_0)
	{
		vcc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKColor? W()
	{
		return vch;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKColor? P_0)
	{
		vch = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wa k()
	{
		return vcI;
	}

	[SpecialName]
	public SKColor B()
	{
		return o(k().v());
	}

	public static Wp R(SKColor P_0)
	{
		return new Wp(P_0.Red, P_0.Green, P_0.Blue);
	}

	public static SKColor o(Wp P_0)
	{
		return new SKColor(P_0.o(), P_0.v(), P_0.R());
	}

	public static string? v(string P_0)
	{
		if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iq()) && !(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ij()))
		{
			if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ii()))
			{
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ib()))
				{
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iT())
					{
						return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iT();
					}
					return null;
				}
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ib();
			}
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkG();
		}
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkz();
	}

	public static bool R(string P_0)
	{
		if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkP() || P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ij())
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	public bool X()
	{
		return v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xq();
	}

	public static XH o(string P_0, string P_1)
	{
		if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xq() && !XU.o__dup102081())
		{
			P_0 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds();
		}
		if (P_0 == null)
		{
			goto IL_03be;
		}
		switch (P_0.Length)
		{
		case 8:
			break;
		case 5:
			goto IL_009f;
		case 9:
			goto IL_0102;
		case 7:
			goto IL_014a;
		case 4:
			goto IL_0162;
		case 6:
			goto IL_017a;
		case 10:
			goto IL_0192;
		default:
			goto IL_03be;
		}
		char c = P_0[0];
		(SKColor, bool, SKColor?) tuple;
		if (c != 'g')
		{
			if (c != 'l' || !(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ii()))
			{
				goto IL_03be;
			}
			tuple = (new SKColor(39, 29, 64), false, new SKColor(195, 166, byte.MaxValue));
		}
		else
		{
			if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBo()))
			{
				goto IL_03be;
			}
			tuple = (new SKColor(28, 28, 30), false, null);
		}
		goto IL_03ee;
		IL_0102:
		if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBv()))
		{
			goto IL_03be;
		}
		tuple = (SKColors.Black, false, null);
		goto IL_03ee;
		IL_014a:
		if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xq()))
		{
			goto IL_03be;
		}
		tuple = (new SKColor(18, 18, 20, 158), true, null);
		goto IL_03ee;
		IL_03ee:
		var (sKColor, flag, sKColor2) = tuple;
		return new XH(P_0, sKColor, flag, Q(P_1), sKColor2);
		IL_03be:
		tuple = (new SKColor(11, 11, 12), false, null);
		goto IL_03ee;
		IL_0162:
		if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iq()))
		{
			goto IL_03be;
		}
		tuple = (new SKColor(58, 23, 43), false, new SKColor(232, 180, 160));
		goto IL_03ee;
		IL_017a:
		if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iT()))
		{
			goto IL_03be;
		}
		tuple = (new SKColor(44, 21, 34), false, new SKColor(byte.MaxValue, 196, 210));
		goto IL_03ee;
		IL_009f:
		c = P_0[0];
		if (c != 'g')
		{
			if (c != 'p' || !(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ib()))
			{
				goto IL_03be;
			}
			tuple = (new SKColor(58, 34, 28), false, new SKColor(byte.MaxValue, 200, 168));
		}
		else
		{
			if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkP()))
			{
				goto IL_03be;
			}
			tuple = (new SKColor(20, 20, 22, 210), true, null);
		}
		goto IL_03ee;
		IL_0192:
		if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ij()))
		{
			goto IL_03be;
		}
		tuple = (new SKColor(58, 22, 44, 200), true, new SKColor(byte.MaxValue, 183, 213));
		goto IL_03ee;
	}

	public static SKColor Q(string P_0)
	{
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 6:
				switch (P_0[1])
				{
				case 'y':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dm()))
					{
						break;
					}
					return Z();
				case 'u':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBR()))
					{
						break;
					}
					return new SKColor(191, 90, 242);
				case 'r':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBQ()))
					{
						break;
					}
					return new SKColor(byte.MaxValue, 159, 10);
				case 'a':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iT()))
					{
						break;
					}
					return new SKColor(byte.MaxValue, 183, 197);
				}
				break;
			case 4:
				switch (P_0[0])
				{
				case 'b':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBE()))
					{
						break;
					}
					return new SKColor(10, 132, byte.MaxValue);
				case 'p':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBW()))
					{
						break;
					}
					return new SKColor(byte.MaxValue, 55, 95);
				case 't':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBk()))
					{
						break;
					}
					return new SKColor(100, 210, byte.MaxValue);
				}
				break;
			case 5:
				switch (P_0[0])
				{
				case 'g':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBB()))
					{
						break;
					}
					return new SKColor(48, 209, 88);
				case 'b':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkz()))
					{
						break;
					}
					return new SKColor(byte.MaxValue, 143, 177);
				case 'l':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkG()))
					{
						break;
					}
					return new SKColor(195, 166, byte.MaxValue);
				case 'p':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ib()))
					{
						break;
					}
					return new SKColor(byte.MaxValue, 179, 138);
				}
				break;
			}
		}
		return SKColors.White;
	}

	private static SKColor Z()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBX());
			if (registryKey?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBZ()) is int num)
			{
				return new SKColor((byte)(num & 0xFF), (byte)((num >> 8) & 0xFF), (byte)((num >> 16) & 0xFF));
			}
		}
		catch
		{
		}
		return SKColors.White;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBN());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NL());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBl());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBC());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ln());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBM());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBD());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBF());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBx());
		P_0.Append(X().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XH? P_0, XH? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XH? P_0, XH? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(QUf) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vcO)) * -1521134295 + EqualityComparer<SKColor>.Default.GetHashCode(vcH)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vcU)) * -1521134295 + EqualityComparer<SKColor>.Default.GetHashCode(vcc)) * -1521134295 + EqualityComparer<SKColor?>.Default.GetHashCode(vch)) * -1521134295 + EqualityComparer<Wa>.Default.GetHashCode(vcI);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as XH);
	}

	[CompilerGenerated]
	public bool Equals(XH? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QUf == P_0.QUf && EqualityComparer<string>.Default.Equals(vcO, P_0.vcO) && EqualityComparer<SKColor>.Default.Equals(vcH, P_0.vcH) && EqualityComparer<bool>.Default.Equals(vcU, P_0.vcU) && EqualityComparer<SKColor>.Default.Equals(vcc, P_0.vcc) && EqualityComparer<SKColor?>.Default.Equals(vch, P_0.vch))
			{
				return EqualityComparer<Wa>.Default.Equals(vcI, P_0.vcI);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public XH N()
	{
		return new XH(this);
	}

	[CompilerGenerated]
	private XH(XH P_0)
	{
		vcO = P_0.vcO;
		vcH = P_0.vcH;
		vcU = P_0.vcU;
		vcc = P_0.vcc;
		vch = P_0.vch;
		vcI = P_0.vcI;
	}

	[CompilerGenerated]
	public void o(out string P_0, out SKColor P_1, out bool P_2, out SKColor P_3, out SKColor? P_4)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
	}

	static XH()
	{
		List<(string, string)> list = new List<(string, string)>();
		list.Add((A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBw()));
		list.Add((A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBf()));
		list.Add((A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBo(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBA()));
		list.Add((A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBd()));
		list.AddRange((!XU.o__dup102081()) ? Array.Empty<(string, string)>() : new (string, string)[1] { (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBO()) });
		list.AddRange(vcK);
		vcV = new _003C_003Ez__ReadOnlyList<(string, string)>(list);
		vcs = new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[12]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBH()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dm(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBU()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBc()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBh()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBI()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBQ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBu()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBS()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBk(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBK()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkz(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBV()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkG(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBs()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ib(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBa()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iT(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBY())
		});
	}
}
internal readonly struct Xh(XI? P_0, Xc? P_1) : IDisposable
{
	[CompilerGenerated]
	private readonly XI? vcm = P_0;

	[CompilerGenerated]
	private readonly Xc? vcz = P_1;

	[SpecialName]
	[CompilerGenerated]
	public Xc? o()
	{
		return vcz;
	}

	public void Dispose()
	{
		vcm?.o__dup101109(o());
	}
}
