using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;

namespace E;

public sealed class Et : IEquatable<Et>
{
	[CompilerGenerated]
	private string Do;

	[CompilerGenerated]
	private DateTimeOffset? Dv;

	[CompilerGenerated]
	private DateTimeOffset? DR;

	[CompilerGenerated]
	private DateTimeOffset? DQ;

	[CompilerGenerated]
	private IReadOnlyList<DateTimeOffset> DE;

	[CompilerGenerated]
	private string DW;

	[CompilerGenerated]
	private Type QdN
	{
		[CompilerGenerated]
		get
		{
			return typeof(Et);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return Do;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Do = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset? R()
	{
		return Dv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset? P_0)
	{
		Dv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset? Q()
	{
		return DR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(DateTimeOffset? P_0)
	{
		DR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset? E()
	{
		return DQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(DateTimeOffset? P_0)
	{
		DQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<DateTimeOffset> W()
	{
		return DE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<DateTimeOffset> P_0)
	{
		DE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string k()
	{
		return DW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		DW = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ux());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.up());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ug());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ua());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ue());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ut());
		P_0.Append(W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uw());
		P_0.Append((object?)k());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Et? P_0, Et? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Et? P_0, Et? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(QdN) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Do)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(Dv)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(DR)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(DQ)) * -1521134295 + EqualityComparer<IReadOnlyList<DateTimeOffset>>.Default.GetHashCode(DE)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DW);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Et);
	}

	[CompilerGenerated]
	public bool Equals(Et? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdN == P_0.QdN && EqualityComparer<string>.Default.Equals(Do, P_0.Do) && EqualityComparer<DateTimeOffset?>.Default.Equals(Dv, P_0.Dv) && EqualityComparer<DateTimeOffset?>.Default.Equals(DR, P_0.DR) && EqualityComparer<DateTimeOffset?>.Default.Equals(DQ, P_0.DQ) && EqualityComparer<IReadOnlyList<DateTimeOffset>>.Default.Equals(DE, P_0.DE))
			{
				return EqualityComparer<string>.Default.Equals(DW, P_0.DW);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Et B()
	{
		return new Et(this);
	}

	[CompilerGenerated]
	private Et(Et P_0)
	{
		Do = P_0.Do;
		Dv = P_0.Dv;
		DR = P_0.DR;
		DQ = P_0.DQ;
		DE = P_0.DE;
		DW = P_0.DW;
	}

	public Et()
	{
		Do = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		DE = Array.Empty<DateTimeOffset>();
		DW = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}
}
public static class ET
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<char, bool> da;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v de = new v();

		public static Func<char, bool> dt;

		public static Func<char, bool> dw;

		internal bool o(char P_0)
		{
			return !ET.o__dup630(P_0);
		}

		internal bool v__dup648(char P_0)
		{
			return !ET.o__dup630(P_0);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct R
	{
		public JsonElement df;

		public IReadOnlyDictionary<string, string> dA;
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string dd;

		public JsonElement dO;

		public int? dH;

		internal EL o(AgentSignalKind P_0, string P_1 = "")
		{
			return new EL(AgentKind.Claude, dd, ET.o__dup629(dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yM()), P_0, B(P_1), dH, ET.o__dup629(dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rv()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct E
	{
		public string dU;

		public JsonElement dc;

		public int? dh;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct W
	{
		public string dI;

		public JsonElement du;

		public int? dS;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct k
	{
		public string dK;

		public string dV;

		public int? ds;

		public JsonElement dY;
	}

	private const int xG = 60;

	private const int xP = 260;

	public static EL? o__dup623(AgentKind P_0, string P_1, int? P_2)
	{
		if (string.IsNullOrWhiteSpace(P_1))
		{
			return null;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_1);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			return P_0 switch
			{
				AgentKind.Claude => o__dup624(jsonDocument.RootElement, P_2), 
				AgentKind.Codex => v__dup636(jsonDocument.RootElement, P_2), 
				AgentKind.Antigravity => Q__dup642(jsonDocument.RootElement, P_2), 
				AgentKind.Hermes => R__dup639(jsonDocument.RootElement, P_2), 
				_ => null, 
			};
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static EL? o__dup624(JsonElement P_0, int? P_1)
	{
		Q CS_0024_003C_003E8__locals29 = new Q();
		CS_0024_003C_003E8__locals29.dO = P_0;
		CS_0024_003C_003E8__locals29.dH = P_1;
		CS_0024_003C_003E8__locals29.dd = o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YN());
		bool flag = o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yl()).Length > 0;
		string text = o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YC());
		if (text != null)
		{
			switch (text.Length)
			{
			case 12:
				switch (text[0])
				{
				case 'S':
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YM()))
					{
						break;
					}
					return CS_0024_003C_003E8__locals29.o(AgentSignalKind.Start, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				case 'N':
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YD()))
					{
						break;
					}
					return o__dup625(CS_0024_003C_003E8__locals29.dO, (AgentSignalKind agentSignalKind, string text2 = "") => new EL(AgentKind.Claude, CS_0024_003C_003E8__locals29.dd, o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yM()), agentSignalKind, B(text2), CS_0024_003C_003E8__locals29.dH, o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rv()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
				}
				break;
			case 10:
				switch (text[0])
				{
				case 'S':
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YF()))
					{
						break;
					}
					return CS_0024_003C_003E8__locals29.o(AgentSignalKind.End, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				case 'P':
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yx()))
					{
						break;
					}
					return CS_0024_003C_003E8__locals29.o(AgentSignalKind.Tool, v__dup637(o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YH()), R__dup641(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YU())));
				}
				break;
			case 16:
			{
				char c = text[0];
				if (c != 'P')
				{
					if (c != 'U' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yp()))
					{
						break;
					}
					return CS_0024_003C_003E8__locals29.o(AgentSignalKind.Prompt, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YO());
				}
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yg()))
				{
					break;
				}
				goto IL_03b0;
			}
			case 11:
			{
				char c = text[0];
				if (c != 'E')
				{
					if (c != 'P')
					{
						if (c != 'S' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yt()))
						{
							break;
						}
						return CS_0024_003C_003E8__locals29.o(AgentSignalKind.Error, v__dup635(o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IB())));
					}
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ya()))
					{
						break;
					}
					goto IL_03b0;
				}
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ye()))
				{
					break;
				}
				return CS_0024_003C_003E8__locals29.o(AgentSignalKind.Waiting, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yh());
			}
			case 17:
			{
				char c = text[0];
				if (c != 'E')
				{
					if (c != 'P' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yf()))
					{
						break;
					}
					return flag ? null : CS_0024_003C_003E8__locals29.o(AgentSignalKind.Waiting, W__dup646(o__dup629(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YH())));
				}
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yw()))
				{
					break;
				}
				goto IL_03b0;
			}
			case 18:
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YA()))
				{
					break;
				}
				return v__dup638(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yc()) ? CS_0024_003C_003E8__locals29.o(AgentSignalKind.Idle, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()) : CS_0024_003C_003E8__locals29.o(AgentSignalKind.Tool, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			case 4:
				{
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yd()))
					{
						break;
					}
					return (Q__dup644(CS_0024_003C_003E8__locals29.dO, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YI()) > 0) ? CS_0024_003C_003E8__locals29.o(AgentSignalKind.Tool, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yu()) : CS_0024_003C_003E8__locals29.o(AgentSignalKind.Done, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				}
				IL_03b0:
				return CS_0024_003C_003E8__locals29.o(AgentSignalKind.Tool, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			}
		}
		return null;
	}

	private static EL? o__dup625(JsonElement P_0, Func<AgentSignalKind, string, EL> P_1)
	{
		string text = o__dup629(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YS());
		if (text != null)
		{
			string text2;
			switch (text.Length)
			{
			case 17:
			{
				char c = text[0];
				if (c != 'a')
				{
					if (c != 'p' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YK()))
					{
						break;
					}
					return P_1(AgentSignalKind.Waiting, o__dup626(o__dup629(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm())));
				}
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YV()))
				{
					break;
				}
				goto IL_01ff;
			}
			case 23:
			{
				char c = text[18];
				if (c != 'f')
				{
					if (c != 's' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YL()))
					{
						break;
					}
					goto IL_01ff;
				}
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yy()))
				{
					break;
				}
				goto IL_0252;
			}
			case 20:
			{
				char c = text[12];
				if (c != 'c')
				{
					if (c != 'r' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YT()))
					{
						break;
					}
				}
				else if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yr()))
				{
					break;
				}
				goto IL_0252;
			}
			case 18:
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ys()))
				{
					break;
				}
				goto IL_01ff;
			case 22:
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YY()))
				{
					break;
				}
				goto IL_01ff;
			case 26:
				{
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yq()))
					{
						break;
					}
					return P_1(AgentSignalKind.Error, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yb());
				}
				IL_0252:
				return P_1(AgentSignalKind.Tool, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				IL_01ff:
				text2 = o__dup629(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm());
				return P_1(AgentSignalKind.Waiting, (text2 != null && text2.Length > 0) ? text2 : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yi());
			}
		}
		return null;
	}

	private static string o__dup626(string P_0)
	{
		int num = P_0.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yj(), StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			return W__dup646(P_0.Substring(num + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yj().Length).Trim().TrimEnd('.'));
		}
		if (P_0.Length <= 0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yn();
		}
		return P_0;
	}

	private static string v__dup635(string P_0)
	{
		if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YJ()))
		{
			if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ym()))
			{
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yz()))
				{
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YG()))
					{
						if (P_0 != null && P_0.Length == 0)
						{
							return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LQ();
						}
						return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LE() + P_0.Replace('_', ' ');
					}
					return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LR();
				}
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lv();
			}
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lo();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YP();
	}

	private static EL? v__dup636(JsonElement P_0, int? P_1)
	{
		E e = default;
		e.dc = P_0;
		e.dh = P_1;
		string text = o__dup629(e.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YN());
		e.dU = ((text != null && text.Length > 0) ? text : o__dup629(e.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LW()));
		if (e.dU.Length == 0)
		{
			e.dU = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OC();
		}
		if (o__dup629(e.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe()) == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lk())
		{
			return o__dup631(AgentSignalKind.Done, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref e);
		}
		string text2 = o__dup629(e.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YC());
		if (text2 != null)
		{
			switch (text2.Length)
			{
			case 10:
				switch (text2[0])
				{
				case 'S':
					if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YF()))
					{
						break;
					}
					return o__dup631(AgentSignalKind.End, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref e);
				case 'P':
					if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yx()))
					{
						break;
					}
					return o__dup631(AgentSignalKind.Tool, v__dup637(o__dup629(e.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YH()), R__dup641(e.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YU())), ref e);
				}
				break;
			case 12:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YM()))
				{
					break;
				}
				return o__dup631(AgentSignalKind.Start, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref e);
			case 16:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yp()))
				{
					break;
				}
				return o__dup631(AgentSignalKind.Prompt, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YO(), ref e);
			case 11:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ya()))
				{
					break;
				}
				return o__dup631(AgentSignalKind.Tool, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref e);
			case 17:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yf()))
				{
					break;
				}
				return o__dup631(AgentSignalKind.Waiting, W__dup646(o__dup629(e.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YH())), ref e);
			case 4:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yd()))
				{
					break;
				}
				return o__dup631(AgentSignalKind.Done, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref e);
			case 9:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LB()))
				{
					break;
				}
				return o__dup631(AgentSignalKind.Idle, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref e);
			}
		}
		return null;
	}

	private static EL? R__dup639(JsonElement P_0, int? P_1)
	{
		W w = default;
		w.du = P_0;
		w.dS = P_1;
		JsonElement jsonElement = R__dup641(w.du, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LX());
		string text = o__dup629(w.du, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YN());
		w.dI = ((text != null && text.Length > 0) ? text : o__dup629(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LZ()));
		if (w.dI.Length == 0)
		{
			w.dI = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LN();
		}
		string text2 = o__dup629(w.du, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YC());
		if (text2 != null)
		{
			switch (text2.Length)
			{
			case 16:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ll()))
				{
					break;
				}
				return o__dup632(AgentSignalKind.Start, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref w);
			case 12:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LC()))
				{
					break;
				}
				goto IL_01da;
			case 23:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LM()))
				{
					break;
				}
				goto IL_01da;
			case 13:
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LD()))
				{
					break;
				}
				return o__dup632(AgentSignalKind.Tool, v__dup637(o__dup629(w.du, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YH()), R__dup641(w.du, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YU())), ref w);
			case 22:
			{
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LF()))
				{
					break;
				}
				string text3 = o__dup629(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lg());
				string text4;
				if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.La())
				{
					text4 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Le();
				}
				else
				{
					text4 = ((!(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OM())) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yh() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lt());
				}
				return o__dup632(AgentSignalKind.Waiting, text4, ref w);
			}
			case 14:
			{
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lx()))
				{
					break;
				}
				EL result;
				if (v__dup638(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lw()))
				{
					result = o__dup632(AgentSignalKind.Done, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref w);
				}
				else
				{
					result = (v__dup638(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lf()) ? o__dup632(AgentSignalKind.Idle, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref w) : o__dup632(AgentSignalKind.Error, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LA(), ref w));
				}
				return result;
			}
			case 18:
				{
					if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lp()))
					{
						break;
					}
					return o__dup632(AgentSignalKind.Idle, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref w);
				}
				IL_01da:
				return o__dup632(AgentSignalKind.Prompt, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YO(), ref w);
			}
		}
		return null;
	}

	private static EL? Q__dup642(JsonElement P_0, int? P_1)
	{
		k k2 = default;
		k2.ds = P_1;
		k2.dY = P_0;
		k2.dK = o__dup629(k2.dY, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ld());
		if (k2.dK.Length == 0)
		{
			return null;
		}
		JsonElement value2;
		object dV;
		if (k2.dY.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LO(), out var value) && value.ValueKind == JsonValueKind.Array && value.GetArrayLength() > 0)
		{
			value2 = value[0];
			if (value2.ValueKind == JsonValueKind.String)
			{
				value2 = value[0];
				dV = value2.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
				goto IL_00e7;
			}
		}
		dV = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		goto IL_00e7;
		IL_00e7:
		k2.dV = (string)dV;
		JsonElement jsonElement = R__dup641(k2.dY, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LH());
		if (jsonElement.ValueKind == JsonValueKind.Object)
		{
			return o__dup633(AgentSignalKind.Tool, o__dup627(o__dup629(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wj()), R__dup641(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LU())), ref k2);
		}
		if (k2.dY.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lc(), out value2) || k2.dY.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lh(), out value2))
		{
			string text = o__dup629(k2.dY, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IB());
			if (text != null && text.Length > 0)
			{
				return o__dup633(AgentSignalKind.Error, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LE() + text, ref k2);
			}
			if (!k2.dY.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LI(), out var value3) || value3.ValueKind != JsonValueKind.False)
			{
				return o__dup633(AgentSignalKind.Done, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), ref k2);
			}
			return o__dup633(AgentSignalKind.Tool, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yu(), ref k2);
		}
		if (k2.dY.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lu(), out value2))
		{
			return o__dup633(AgentSignalKind.Tool, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YO(), ref k2);
		}
		return null;
	}

	private static string o__dup627(string P_0, JsonElement P_1)
	{
		string text = o__dup629(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LS());
		string text2 = k__dup647((text != null && text.Length > 0) ? text : o__dup629(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LK()));
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 11:
			{
				char c = P_0[0];
				if (c != 'g')
				{
					if (c != 'r' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LV()))
					{
						break;
					}
					goto IL_0292;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ls()))
				{
					break;
				}
				goto IL_0308;
			}
			case 16:
			{
				char c = P_0[0];
				if (c != 'b')
				{
					if (c != 'r' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lm()))
					{
						break;
					}
				}
				else if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lz()))
				{
					break;
				}
				goto IL_0316;
			}
			case 18:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LY()))
				{
					break;
				}
				goto IL_0292;
			case 9:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LL()))
				{
					break;
				}
				goto IL_02a0;
			case 17:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ly()))
				{
					break;
				}
				goto IL_02a0;
			case 14:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lr()))
				{
					break;
				}
				goto IL_02a0;
			case 13:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LT()))
				{
					break;
				}
				goto IL_02d4;
			case 20:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lq()))
				{
					break;
				}
				goto IL_02d4;
			case 26:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Li()))
				{
					break;
				}
				goto IL_02d4;
			case 12:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lb()))
				{
					break;
				}
				goto IL_0308;
			case 8:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lj()))
				{
					break;
				}
				goto IL_0308;
			case 15:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ln()))
				{
					break;
				}
				goto IL_0308;
			case 10:
				{
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LJ()))
					{
						break;
					}
					goto IL_0316;
				}
				IL_02d4:
				return (text2.Length > 0) ? (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yR() + text2) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yv();
				IL_02a0:
				return (text2.Length > 0) ? (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yo() + text2) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LP();
				IL_0292:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LG();
				IL_0316:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yE();
				IL_0308:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yQ();
			}
		}
		return v__dup637(P_0, P_1);
	}

	public static EL? o__dup628(string P_0, string P_1, IReadOnlyDictionary<string, string> P_2, int? P_3)
	{
		R r = default;
		r.dA = P_2;
		r.df = default;
		JsonDocument jsonDocument = null;
		try
		{
			if (!string.IsNullOrWhiteSpace(P_1))
			{
				jsonDocument = JsonDocument.Parse(P_1);
				if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
				{
					r.df = jsonDocument.RootElement;
				}
			}
			if (o__dup629(r.df, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YC()).Length > 0)
			{
				EL eL = o__dup624(r.df, P_3);
				object obj;
				if ((object)eL == null)
				{
					obj = null;
				}
				else
				{
					obj = eL.Z();
					((EL)obj).o(AgentKind.Custom);
					((EL)obj).o(P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ac() + R__dup640(eL.R()));
					((EL)obj).v(Q__dup643(eL.Q()));
					((EL)obj).Q(E__dup645(eL.B()));
					((EL)obj).E(P_0);
				}
				return (EL?)obj;
			}
			string text = o__dup634(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Er(), ref r).ToLowerInvariant();
			if (text == null)
			{
				goto IL_037e;
			}
			switch (text.Length)
			{
			case 5:
				break;
			case 7:
				goto IL_01c0;
			case 4:
				goto IL_01f3;
			case 8:
				goto IL_0256;
			case 3:
				goto IL_02ce;
			default:
				goto IL_037e;
			}
			char c = text[0];
			AgentSignalKind? agentSignalKind;
			if (c != 'e')
			{
				if (c != 's' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yW()))
				{
					goto IL_037e;
				}
				agentSignalKind = AgentSignalKind.Start;
			}
			else
			{
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IB()))
				{
					goto IL_037e;
				}
				agentSignalKind = AgentSignalKind.Error;
			}
			goto IL_0390;
			IL_01f3:
			c = text[0];
			if (c != 'd')
			{
				if (c != 'i' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yN()))
				{
					goto IL_037e;
				}
				agentSignalKind = AgentSignalKind.Idle;
			}
			else
			{
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yZ()))
				{
					goto IL_037e;
				}
				agentSignalKind = AgentSignalKind.Done;
			}
			goto IL_0390;
			IL_0256:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yk()))
			{
				goto IL_037e;
			}
			agentSignalKind = AgentSignalKind.Prompt;
			goto IL_0390;
			IL_037e:
			agentSignalKind = null;
			goto IL_0390;
			IL_0390:
			AgentSignalKind? agentSignalKind2 = agentSignalKind;
			if (!agentSignalKind2.HasValue)
			{
				return null;
			}
			string text2 = o__dup634(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hP(), ref r);
			if (text2.Length == 0 && agentSignalKind2 == AgentSignalKind.Prompt)
			{
				text2 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YO();
			}
			return new EL(AgentKind.Custom, P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ac() + R__dup640(o__dup634(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yC(), ref r)), Q__dup643(o__dup634(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yM(), ref r)), agentSignalKind2.Value, B(text2), P_3, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), P_0);
			IL_01c0:
			c = text[1];
			if (c != 'a')
			{
				if (c != 'o' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yB()))
				{
					goto IL_037e;
				}
				agentSignalKind = AgentSignalKind.Tool;
			}
			else
			{
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yX()))
				{
					goto IL_037e;
				}
				agentSignalKind = AgentSignalKind.Waiting;
			}
			goto IL_0390;
			IL_02ce:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yl()))
			{
				goto IL_037e;
			}
			agentSignalKind = AgentSignalKind.End;
			goto IL_0390;
		}
		catch (JsonException)
		{
			return null;
		}
		finally
		{
			jsonDocument?.Dispose();
		}
	}

	private static string R__dup640(string P_0)
	{
		string text = new string(new ReadOnlySpan<char>(P_0.Where((char c) => !o__dup630(c)).ToArray())).Trim();
		if (text.Length != 0)
		{
			return text.Substring(0, Math.Min(text.Length, 260));
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yD();
	}

	private static string Q__dup643(string P_0)
	{
		if (P_0.Length <= 260 && !P_0.Any(o__dup630))
		{
			return P_0.Trim();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	private static string E__dup645(string P_0)
	{
		int length = P_0.Length;
		if (length <= 0 || length > 260 || P_0.Any(o__dup630) || !Path.IsPathFullyQualified(P_0) || !P_0.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yF(), StringComparison.OrdinalIgnoreCase))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		return P_0;
	}

	internal static string v__dup637(string P_0, JsonElement P_1)
	{
		string text = o__dup629(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yx());
		string text2 = k__dup647((text != null && text.Length > 0) ? text : o__dup629(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yp()));
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 4:
			{
				char c = P_0[3];
				if ((uint)c <= 104u)
				{
					if (c != 'b')
					{
						if (c != 'd')
						{
							if (c != 'h' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ye()))
							{
								break;
							}
							goto IL_0613;
						}
						if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ya()))
						{
							break;
						}
						goto IL_05df;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yw()))
					{
						break;
					}
				}
				else
				{
					if ((uint)c <= 111u)
					{
						if (c != 'k')
						{
							if (c != 'o' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yA()))
							{
								break;
							}
							goto IL_064b;
						}
						if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yf()))
						{
							break;
						}
						goto IL_063d;
					}
					if (c != 'p')
					{
						if (c != 't' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yg()))
						{
							break;
						}
						goto IL_05ab;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yt()))
					{
						break;
					}
				}
				goto IL_0621;
			}
			case 9:
			{
				char c = P_0[0];
				if ((uint)c <= 84u)
				{
					if (c != 'M')
					{
						if (c != 'T' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yU()))
						{
							break;
						}
						goto IL_064b;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yd()))
					{
						break;
					}
					goto IL_05ab;
				}
				if (c != 'W')
				{
					if (c != 'r' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yO()))
					{
						break;
					}
					goto IL_05df;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yH()))
				{
					break;
				}
				goto IL_062f;
			}
			case 5:
			{
				char c = P_0[0];
				if ((uint)c <= 87u)
				{
					if (c == 'A')
					{
						if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yu()))
						{
							break;
						}
						goto IL_063d;
					}
					if (c != 'W' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yc()))
					{
						break;
					}
				}
				else
				{
					if (c != 'p')
					{
						if (c != 's' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yI()))
						{
							break;
						}
						goto IL_0613;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yh()))
					{
						break;
					}
				}
				goto IL_05ab;
			}
			case 12:
			{
				char c = P_0[0];
				if (c != 'N')
				{
					if (c != 'e')
					{
						if (c != 's' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yV()))
						{
							break;
						}
						goto IL_0621;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yK()))
					{
						break;
					}
					goto IL_0613;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yS()))
				{
					break;
				}
				goto IL_05ab;
			}
			case 11:
			{
				char c = P_0[0];
				if (c != 'a')
				{
					if (c != 'l')
					{
						if (c != 'w' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yL()))
						{
							break;
						}
						goto IL_062f;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yY()))
					{
						break;
					}
					goto IL_0613;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ys()))
				{
					break;
				}
				goto IL_05ab;
			}
			case 10:
			{
				char c = P_0[1];
				if (c != 'e')
				{
					if (c != 'o')
					{
						if (c != 'r' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yy()))
						{
							break;
						}
						goto IL_05ab;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yr()))
					{
						break;
					}
					goto IL_0613;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yT()))
				{
					break;
				}
				goto IL_062f;
			}
			case 8:
			{
				char c = P_0[0];
				if (c != 'W')
				{
					if (c != 't' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yq()))
					{
						break;
					}
					goto IL_0613;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yi()))
				{
					break;
				}
				goto IL_062f;
			}
			case 2:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yb()))
				{
					break;
				}
				goto IL_0621;
			case 13:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yj()))
				{
					break;
				}
				goto IL_063d;
			case 0:
				{
					return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ym();
				}
				IL_062f:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yE();
				IL_05df:
				return (text2.Length > 0) ? (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yo() + text2) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LP();
				IL_064b:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yJ();
				IL_063d:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yn();
				IL_0613:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LG();
				IL_05ab:
				return (text2.Length > 0) ? (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yR() + text2) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yv();
				IL_0621:
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yQ();
			}
		}
		if (P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yz(), StringComparison.Ordinal))
		{
			string[] array = P_0.Split(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eC());
			if (array != null && array.Length >= 2)
			{
				string text3 = array[1];
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yG() + text3;
			}
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yG() + P_0;
	}

	private static string W__dup646(string P_0)
	{
		if (P_0.Length <= 0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yn();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yP() + P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ro();
	}

	private static string k__dup647(string P_0)
	{
		if (P_0.Length == 0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		string text = P_0.TrimEnd(new char[2] { '\\', '/' });
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num < 0)
		{
			return text;
		}
		return text.Substring(num + 1);
	}

	private static string o__dup629(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		return value.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	private static bool v__dup638(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}

	private static JsonElement R__dup641(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Object)
		{
			return default;
		}
		return value;
	}

	private static int Q__dup644(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return 0;
		}
		return value.GetArrayLength();
	}

	private static string B(string P_0)
	{
		string text = new string(new ReadOnlySpan<char>((from c in P_0.ReplaceLineEndings(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw())
			where !o__dup630(c)
			select c).ToArray())).Trim();
		if (text.Length > 60)
		{
			return text.Substring(0, 59) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.df();
		}
		return text;
	}

	private static bool o__dup630(char P_0)
	{
		if (!char.IsControl(P_0))
		{
			return char.GetUnicodeCategory(P_0) == UnicodeCategory.Format;
		}
		return true;
	}

	[CompilerGenerated]
	internal static EL o__dup631(AgentSignalKind P_0, string P_1, ref E P_2)
	{
		return new EL(AgentKind.Codex, P_2.dU, o__dup629(P_2.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yM()), P_0, B(P_1), P_2.dh, o__dup629(P_2.dc, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rv()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
	}

	[CompilerGenerated]
	internal static EL o__dup632(AgentSignalKind P_0, string P_1, ref W P_2)
	{
		return new EL(AgentKind.Hermes, P_2.dI, o__dup629(P_2.du, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yM()), P_0, B(P_1), P_2.dS, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
	}

	[CompilerGenerated]
	internal static EL o__dup633(AgentSignalKind P_0, string P_1, ref k P_2)
	{
		return new EL(AgentKind.Antigravity, P_2.dK, P_2.dV, P_0, B(P_1), P_2.ds, o__dup629(P_2.dY, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rR()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
	}

	[CompilerGenerated]
	internal static string o__dup634(string P_0, ref R P_1)
	{
		string text = o__dup629(P_1.df, P_0);
		if (text == null || text.Length <= 0)
		{
			if (!P_1.dA.TryGetValue(P_0, out string value))
			{
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
			}
			return value;
		}
		return text;
	}
}
