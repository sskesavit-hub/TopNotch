using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public  struct RC(uint P_0, uint P_1) : IEquatable<RC>
{
	[CompilerGenerated]
	private  uint WK = P_0;

	[CompilerGenerated]
	private  uint WV = P_1;

	public const uint Ws = 1u;

	public const uint WY = 2u;

	public const uint WL = 4u;

	public const uint Wy = 8u;

	private static readonly Dictionary<string, uint> Wr = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase)
	{
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pm()] = 32u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pz()] = 13u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pG()] = 13u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pP()] = 9u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.go()] = 27u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gv()] = 27u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gR()] = 8u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gQ()] = 46u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gE()] = 45u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gW()] = 36u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gk()] = 35u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gB()] = 33u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gX()] = 34u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gZ()] = 37u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gN()] = 38u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gl()] = 39u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gC()] = 40u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gM()] = 19u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gD()] = 44u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gF()] = 145u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gx()] = 187u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gp()] = 189u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gg()] = 188u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ga()] = 190u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ge()] = 191u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gt()] = 192u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gw()] = 186u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bq()] = 222u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gf()] = 219u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gA()] = 221u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gd()] = 220u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gO()] = 20u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gH()] = 144u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gU()] = 93u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gc()] = 96u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gh()] = 97u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gI()] = 98u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gu()] = 99u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gS()] = 100u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gK()] = 101u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gV()] = 102u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gs()] = 103u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gY()] = 104u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gL()] = 105u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gy()] = 107u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gr()] = 109u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gT()] = 106u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gq()] = 111u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gi()] = 110u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gb()] = 179u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gj()] = 176u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gn()] = 177u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gJ()] = 178u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gm()] = 173u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gz()] = 174u,
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.gG()] = 175u
	};

	[SpecialName]
	[CompilerGenerated]
	public uint o()
	{
		return WK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(uint P_0)
	{
		WK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint v()
	{
		return WV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(uint P_0)
	{
		WV = P_0;
	}

	public static bool o(string? P_0, out RC P_1)
	{
		P_1 = default;
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		uint num = 0u;
		uint num2 = 0u;
		string[] array = P_0.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			string text2 = text.ToLowerInvariant();
			if (text2 != null)
			{
				switch (text2.Length)
				{
				case 4:
				{
					char c = text2[0];
					if (c != 'c')
					{
						if (c != 'm' || !(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BJ()))
						{
							break;
						}
						goto IL_0227;
					}
					if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pK()))
					{
						break;
					}
					goto IL_01ee;
				}
				case 7:
				{
					char c = text2[0];
					if (c != 'c')
					{
						if (c != 'w' || !(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ps()))
						{
							break;
						}
						goto IL_0227;
					}
					if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pV()))
					{
						break;
					}
					goto IL_01ee;
				}
				case 3:
				{
					char c = text2[0];
					if (c != 'a')
					{
						if (c != 'w' || !(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pL()))
						{
							break;
						}
						goto IL_0227;
					}
					if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pY()))
					{
						break;
					}
					num |= 1;
					continue;
				}
				case 5:
					{
						if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.py()))
						{
							break;
						}
						num |= 4;
						continue;
					}
					IL_0227:
					num |= 8;
					continue;
					IL_01ee:
					num |= 2;
					continue;
				}
			}
			if (num2 != 0)
			{
				return false;
			}
			if (!o(text, out num2))
			{
				return false;
			}
		}
		if (num2 == 0 || num == 0)
		{
			return false;
		}
		P_1 = new RC(num, num2);
		return true;
	}

	private static bool o(string P_0, out uint P_1)
	{
		if (Wr.TryGetValue(P_0, out P_1))
		{
			return true;
		}
		bool flag;
		if (P_0.Length == 1)
		{
			char c = char.ToUpperInvariant(P_0[0]);
			switch (c)
			{
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				P_1 = c;
				return true;
			}
		}
		int length = P_0.Length;
		flag = (uint)(length - 2) <= 1u;
		if (flag && (P_0[0] == 'F' || P_0[0] == 'f') && int.TryParse(P_0.Substring(1), out var result) && result >= 1 && result <= 24)
		{
			P_1 = (uint)(112 + (result - 1));
			return true;
		}
		if (P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pr(), StringComparison.OrdinalIgnoreCase) && uint.TryParse(P_0.Substring(2), NumberStyles.HexNumber, null, out P_1))
		{
			uint num = P_1;
			if (num != 0 && num < 255)
			{
				return true;
			}
		}
		P_1 = 0u;
		return false;
	}

	public override string ToString()
	{
		List<string> list = new List<string>(4);
		if ((o() & 2) != 0)
		{
			list.Add(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pT());
		}
		if ((o() & 1) != 0)
		{
			list.Add(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pq());
		}
		if ((o() & 4) != 0)
		{
			list.Add(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pi());
		}
		if ((o() & 8) != 0)
		{
			list.Add(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pb());
		}
		list.Add(R(v()));
		return string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pj(), list);
	}

	public static string R(uint P_0)
	{
		foreach (var (result, num2) in Wr)
		{
			if (num2 == P_0)
			{
				return result;
			}
		}
		bool flag;
		switch (P_0)
		{
		case 48u:
		case 49u:
		case 50u:
		case 51u:
		case 52u:
		case 53u:
		case 54u:
		case 55u:
		case 56u:
		case 57u:
		case 65u:
		case 66u:
		case 67u:
		case 68u:
		case 69u:
		case 70u:
		case 71u:
		case 72u:
		case 73u:
		case 74u:
		case 75u:
		case 76u:
		case 77u:
		case 78u:
		case 79u:
		case 80u:
		case 81u:
		case 82u:
		case 83u:
		case 84u:
		case 85u:
		case 86u:
		case 87u:
		case 88u:
		case 89u:
		case 90u:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return ((char)P_0).ToString();
		}
		if (P_0 >= 112 && P_0 <= 135)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vg() + (P_0 - 112 + 1);
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pr() + P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
	}

	[CompilerGenerated]
	private bool o(StringBuilder P_0)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pn());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pJ());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RC P_0, RC P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RC P_0, RC P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<uint>.Default.GetHashCode(WK) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(WV);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RC)
		{
			return Equals((RC)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RC P_0)
	{
		if (EqualityComparer<uint>.Default.Equals(WK, P_0.WK))
		{
			return EqualityComparer<uint>.Default.Equals(WV, P_0.WV);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out uint P_0, out uint P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public  struct Rc(RU P_0, bool P_1, float P_2, float? P_3 = null, RU? P_4 = null) : IEquatable<Rc>
{
	[CompilerGenerated]
	private  RU Bo = P_0;

	[CompilerGenerated]
	private  bool Bv = P_1;

	[CompilerGenerated]
	private  float BR = P_2;

	[CompilerGenerated]
	private  float? BQ = P_3;

	[CompilerGenerated]
	private  RU? BE = P_4;

	[SpecialName]
	[CompilerGenerated]
	public RU o()
	{
		return Bo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(RU P_0)
	{
		Bo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return Bv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Bv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return BR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		BR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float? Q()
	{
		return BQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float? P_0)
	{
		BQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public RU? E()
	{
		return BE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(RU? P_0)
	{
		BE = P_0;
	}

	public bool o(float P_0, float P_1)
	{
		float num = (v() ? R() : 0f);
		float? num2 = Q();
		float num3;
		if (num2.HasValue)
		{
			float valueOrDefault = num2.GetValueOrDefault();
			num3 = o().v() + valueOrDefault;
		}
		else
		{
			num3 = o().Q();
		}
		float num4 = num3;
		float num5 = (v() ? MathF.Min(o().v(), 0f) : o().v());
		if (new RU(o().o(), num5, o().R(), num4).E(num).o(P_0, P_1))
		{
			return true;
		}
		return E()?.E(num).o(P_0, P_1) ?? false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aY());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aL());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ay());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ar());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aT());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aq());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Rc P_0, Rc P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Rc P_0, Rc P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<RU>.Default.GetHashCode(Bo) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Bv)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(BR)) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(BQ)) * -1521134295 + EqualityComparer<RU?>.Default.GetHashCode(BE);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Rc)
		{
			return Equals((Rc)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Rc P_0)
	{
		if (EqualityComparer<RU>.Default.Equals(Bo, P_0.Bo) && EqualityComparer<bool>.Default.Equals(Bv, P_0.Bv) && EqualityComparer<float>.Default.Equals(BR, P_0.BR) && EqualityComparer<float?>.Default.Equals(BQ, P_0.BQ))
		{
			return EqualityComparer<RU?>.Default.Equals(BE, P_0.BE);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out RU P_0, out bool P_1, out float P_2, out float? P_3, out RU? P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}
