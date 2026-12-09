using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;
using NotchPixel.Core.Diagnostics;

namespace E;

public static class Eg
{
	[CompilerGenerated]
	private sealed class o
	{
		public bool fy;

		public bool fr;

		public bool fT;

		internal float o__dup272(OverlayItem P_0)
		{
			return Eg.o__dup262(P_0, fy, fr, fT);
		}
	}

	public const float MY = 76f;

	public const float ML = 14f;

	public const float My = 12f;

	public const float Mr = 30f;

	public static readonly OverlayItem[] MT = new OverlayItem[7]
	{
		OverlayItem.Fps,
		OverlayItem.Cpu,
		OverlayItem.Gpu,
		OverlayItem.Ram,
		OverlayItem.Network,
		OverlayItem.Upload,
		OverlayItem.Clock
	};

	public static readonly OverlayItem[] Mq = new OverlayItem[7]
	{
		OverlayItem.Upload,
		OverlayItem.Network,
		OverlayItem.Clock,
		OverlayItem.Ram,
		OverlayItem.Gpu,
		OverlayItem.Cpu,
		OverlayItem.Fps
	};

	private static readonly (OverlayItem Item, float Width)[] Mi = new (OverlayItem, float)[7]
	{
		(OverlayItem.Fps, 48f),
		(OverlayItem.Cpu, 58f),
		(OverlayItem.Gpu, 58f),
		(OverlayItem.Ram, 60f),
		(OverlayItem.Network, 84f),
		(OverlayItem.Upload, 84f),
		(OverlayItem.Clock, 36f)
	};

	private const float Mb = 36f;

	private const float Mj = 22f;

	public static bool o__dup257(OverlayItem P_0)
	{
		if (P_0 == OverlayItem.Cpu || P_0 == OverlayItem.Gpu || P_0 == OverlayItem.Ram)
		{
			return true;
		}
		return false;
	}

	public static float o__dup258(OverlayItem P_0, bool P_1 = false, bool P_2 = false, bool P_3 = false, bool P_4 = false)
	{
		return o__dup260(P_0, P_4, (OverlayItem overlayItem) => o__dup262(overlayItem, P_1, P_2, P_3));
	}

	public static float o__dup259(OverlayItem P_0, bool P_1)
	{
		return o__dup258(P_0, true, true, true, P_1);
	}

	public static float o__dup260(OverlayItem P_0, bool P_1, Func<OverlayItem, float> P_2)
	{
		if (!v(P_0))
		{
			return 0f;
		}
		float num = 28f;
		int num2 = 0;
		OverlayItem[] mT = MT;
		foreach (OverlayItem overlayItem in mT)
		{
			if (P_0.HasFlag(overlayItem))
			{
				num += P_2(overlayItem) + ((P_1 && o__dup257(overlayItem)) ? 30f : 0f);
				num2++;
			}
		}
		num += 12f * (float)Math.Max(0, num2 - 1);
		return MathF.Max(76f, num);
	}

	public static Ep o__dup261(OverlayItem P_0, bool P_1, Func<OverlayItem, float> P_2, float P_3)
	{
		P_0 &= OverlayItem.All;
		if (!v(P_0))
		{
			return Ep.Ms;
		}
		if (P_1 && o__dup260(P_0, true, P_2) <= P_3 + 0.5f)
		{
			return new Ep(P_0, true, o__dup260(P_0, true, P_2));
		}
		OverlayItem overlayItem = P_0;
		OverlayItem[] mq = Mq;
		foreach (OverlayItem overlayItem2 in mq)
		{
			float num = o__dup260(overlayItem, false, P_2);
			if (num <= P_3 + 0.5f)
			{
				return new Ep(overlayItem, false, num);
			}
			OverlayItem overlayItem3 = overlayItem & ~overlayItem2;
			if (!v(overlayItem3))
			{
				break;
			}
			overlayItem = overlayItem3;
		}
		return new Ep(overlayItem, false, o__dup260(overlayItem, false, P_2));
	}

	private static float o__dup262(OverlayItem P_0, bool P_1, bool P_2, bool P_3)
	{
		float num = 0f;
		(OverlayItem, float)[] mi = Mi;
		for (int i = 0; i < mi.Length; i++)
		{
			var (overlayItem, num2) = mi[i];
			if (overlayItem == P_0)
			{
				num = num2;
			}
		}
		if ((P_0 == OverlayItem.Cpu) & P_1)
		{
			num += 36f;
		}
		if ((P_0 == OverlayItem.Gpu) & P_2)
		{
			num += 36f;
		}
		if ((P_0 == OverlayItem.Clock) & P_3)
		{
			num += 22f;
		}
		return num;
	}

	public static bool v(OverlayItem P_0)
	{
		return P_0 != OverlayItem.None;
	}

	public static bool R(OverlayItem P_0)
	{
		return (P_0 & (OverlayItem.Cpu | OverlayItem.Gpu | OverlayItem.Ram | OverlayItem.Network | OverlayItem.Upload)) != 0;
	}

	public static OverlayItem o__dup263(bool P_0, bool P_1, bool P_2, bool P_3, bool P_4, bool P_5, bool P_6 = false)
	{
		return (OverlayItem)((P_0 ? 1 : 0) | (P_1 ? 2 : 0) | (P_2 ? 4 : 0) | (P_3 ? 8 : 0) | (P_4 ? 16 : 0) | (P_6 ? 64 : 0) | (P_5 ? 32 : 0));
	}
}
public static class EG
{
	internal sealed class o
	{
		public string OQ = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();

		public string OE = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();

		public string OW = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();

		public string Ok = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();

		public bool OB;

		public readonly List<string> OX = new List<string>();

		public readonly List<Em> OZ = new List<Em>();

		public int ON;

		public int Ol;

		public int OC;

		public int OM;

		public int OD;

		public int OF;

		public int Ox;

		public void o__dup294(string P_0)
		{
			OB = true;
			if (OW.Length == 0)
			{
				OW = EG.o__dup282(P_0, 80);
			}
			OE = EG.o__dup282(P_0, 400);
			Ok = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
			OX.Clear();
			OZ.Clear();
			ON = (Ol = (OC = (OM = (OD = 0))));
		}

		public void o__dup295(string P_0, string P_1, string P_2 = "")
		{
			List<Em> oZ = OZ;
			AgentToolKind agentToolKind = R__dup284(P_0);
			string text;
			if (P_2.Length > 0)
			{
				text = P_2;
			}
			else
			{
				text = ((P_1.Length > 0) ? E(P_1) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			}
			oZ.Add(new Em(agentToolKind, EG.o__dup282(text, 60)));
			if (OZ.Count > 12)
			{
				OZ.RemoveAt(0);
			}
			switch (Q(P_0))
			{
			case ToolKind.Edit:
			{
				string text2 = ((P_1.Length > 0) ? E(P_1) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				if (text2.Length > 0 && !OX.Contains(text2))
				{
					OX.Add(text2);
				}
				else if (text2.Length == 0)
				{
					OD++;
				}
				break;
			}
			case ToolKind.Command:
				ON++;
				break;
			case ToolKind.Read:
				Ol++;
				break;
			case ToolKind.Search:
				OC++;
				break;
			case ToolKind.Web:
				OM++;
				break;
			default:
				OD++;
				break;
			}
		}

		public EJ o__dup296()
		{
			return new EJ(OQ, OE, Ok, new En(new _003C_003Ez__ReadOnlyArray<string>(OX.ToArray()), ON, Ol, OC, OM, OD), OW, new _003C_003Ez__ReadOnlyArray<Em>(OZ.ToArray()), OF, Ox);
		}
	}

	private enum ToolKind
	{
		Edit,
		Command,
		Read,
		Search,
		Web,
		Other
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R Op = new R();

		public static Func<string, string> Og;

		public static Func<string, bool> Oa;

		internal string o(string P_0)
		{
			return P_0.Trim().TrimStart(new char[5] { '#', '>', '-', '*', ' ' });
		}

		internal bool v(string P_0)
		{
			return P_0.Length > 0;
		}
	}

	private const int pu = 400;

	private const int pS = 1200;

	private const int pK = 12;

	private const int pV = 60;

	public static EJ o__dup274(IEnumerable<string> P_0)
	{
		Ez ez = new Ez();
		ez.o(P_0);
		return ez.o();
	}

	public static bool o__dup275(string P_0)
	{
		o o2 = new o();
		o__dup276(P_0, o2);
		return o2.OB;
	}

	internal static void o__dup276(string P_0, o P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
			{
				o__dup277(jsonDocument.RootElement, P_1);
			}
		}
		catch (JsonException)
		{
		}
	}

	private static void o__dup277(JsonElement P_0, o P_1)
	{
		string text = v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe());
		if (text == null)
		{
			return;
		}
		switch (text.Length)
		{
		case 9:
			switch (text[0])
			{
			case 'a':
				if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TW() && !R__dup285(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TN()))
				{
					v(Q(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm()), P_1);
				}
				break;
			case 'e':
				if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tk())
				{
					Q(Q(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TC()), P_1);
				}
				break;
			}
			break;
		case 12:
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TR())
			{
				o__dup281(ref P_1.OQ, v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TX()));
			}
			break;
		case 10:
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TQ() && P_1.OQ.Length == 0)
			{
				o__dup281(ref P_1.OQ, v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TZ()));
			}
			break;
		case 7:
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TE() && P_1.OQ.Length == 0)
			{
				o__dup281(ref P_1.OQ, v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TE()));
			}
			break;
		case 4:
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AU() && !R__dup285(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TN()) && !R__dup285(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tl()))
			{
				string text2 = o__dup278(Q(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm()));
				if (text2 != null)
				{
					P_1.o__dup294(text2);
				}
			}
			break;
		case 13:
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TB())
			{
				R__dup283(Q(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TC()), P_1);
			}
			break;
		case 5:
		case 6:
		case 8:
		case 11:
			break;
		}
	}

	private static string? o__dup278(JsonElement P_0)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TM(), out var value))
		{
			return null;
		}
		string text;
		if (value.ValueKind == JsonValueKind.String)
		{
			text = value.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		else
		{
			if (value.ValueKind != JsonValueKind.Array)
			{
				return null;
			}
			List<string> list = new List<string>();
			foreach (JsonElement item in value.EnumerateArray())
			{
				string text2 = v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe());
				if (text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TD())
				{
					return null;
				}
				if (text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dF())
				{
					list.Add(v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dF()));
				}
			}
			text = string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw(), list);
		}
		return v(text);
	}

	private static string? v(string P_0)
	{
		string text = P_0.Trim();
		if (text.Length == 0 || text.StartsWith('<') || text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TF(), StringComparison.Ordinal))
		{
			return null;
		}
		return text;
	}

	private static void v(JsonElement P_0, o P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TM(), out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return;
		}
		foreach (JsonElement item in value.EnumerateArray())
		{
			string text = v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe());
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dF()))
			{
				if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tx())
				{
					JsonElement jsonElement = Q(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tp());
					string text2 = v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wj());
					if (text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yU())
					{
						E(jsonElement, P_1);
					}
					string text3 = v(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yx());
					P_1.o__dup295(text2, (text3 != null && text3.Length > 0) ? text3 : v(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yp()), o__dup279(text2, jsonElement));
				}
			}
			else
			{
				string text4 = v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dF()).Trim();
				if (text4 != null && text4.Length > 0)
				{
					P_1.Ok = o__dup282(text4, 1200);
				}
			}
		}
	}

	private static void R__dup283(JsonElement P_0, o P_1)
	{
		string text = v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe());
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm()))
		{
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tg() || text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ta() || text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Te())
			{
				string text2 = v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wj());
				P_1.o__dup295((text2 != null && text2.Length > 0) ? text2 : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yI(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			}
		}
		else if (v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tt()) == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TW())
		{
			string text3 = o__dup280(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TM());
			if (text3 != null && text3.Length > 0)
			{
				P_1.Ok = o__dup282(text3, 1200);
			}
		}
	}

	private static void Q(JsonElement P_0, o P_1)
	{
		string text = v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe());
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tw()))
		{
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tf()))
			{
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TA()))
				{
					return;
				}
				JsonElement jsonElement = Q(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dW());
				string text2 = v(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe());
				if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Td()))
				{
					if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TO()))
					{
						if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TH()))
						{
							if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TU()))
							{
								if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tc()))
								{
									if (!(text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Th()))
									{
										return;
									}
								}
								else if (v(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lg()).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TI(), StringComparison.Ordinal))
								{
									P_1.o__dup295(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yT(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
									return;
								}
								P_1.o__dup295(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tu(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
							}
							else
							{
								P_1.o__dup295(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ys(), v(jsonElement), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
							}
						}
						else
						{
							P_1.o__dup295(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yI(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
						}
					}
					else
					{
						string text3 = o__dup280(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TM());
						if (text3 != null && text3.Length > 0)
						{
							P_1.Ok = o__dup282(text3, 1200);
						}
					}
				}
				else
				{
					string text4 = v(o__dup280(jsonElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TM()));
					if (text4 != null)
					{
						P_1.o__dup294(text4);
					}
				}
			}
			else
			{
				string text5 = v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm()).Trim();
				if (text5 != null && text5.Length > 0)
				{
					P_1.Ok = o__dup282(text5, 1200);
				}
			}
		}
		else
		{
			string text6 = v(v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm()));
			if (text6 != null)
			{
				P_1.o__dup294(text6);
			}
		}
	}

	private static string o__dup279(string P_0, JsonElement P_1)
	{
		switch (R__dup284(P_0))
		{
		case AgentToolKind.Command:
		{
			string text3 = v(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TS());
			if (text3 == null || text3.Length <= 0)
			{
				return v(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dY());
			}
			return text3;
		}
		case AgentToolKind.Searching:
			return v(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TK());
		case AgentToolKind.Web:
		{
			if (!Uri.TryCreate(v(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rZ()), UriKind.Absolute, out Uri result))
			{
				return v(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TV());
			}
			return result.Host;
		}
		case AgentToolKind.Subagent:
			return v(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TS());
		case AgentToolKind.Other:
			if (P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yz(), StringComparison.Ordinal))
			{
				string[] array = P_0.Split(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eC());
				if (array != null && array.Length >= 3)
				{
					string text = array[1];
					string text2 = array[2];
					return text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XL() + text2;
				}
			}
			return P_0;
		default:
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
	}

	private static void E(JsonElement P_0, o P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ts(), out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (JsonElement item in value.EnumerateArray())
		{
			num2++;
			if (v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TY()) == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lw())
			{
				num++;
			}
		}
		P_1.OF = num;
		P_1.Ox = num2;
	}

	private static AgentToolKind R__dup284(string P_0)
	{
		if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yf()) && !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yu()) && !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yj()))
		{
			if (P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yU() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yA() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TL())
			{
				return AgentToolKind.Planning;
			}
			return Q(P_0) switch
			{
				ToolKind.Edit => AgentToolKind.Editing, 
				ToolKind.Command => AgentToolKind.Command, 
				ToolKind.Read => AgentToolKind.Reading, 
				ToolKind.Search => AgentToolKind.Searching, 
				ToolKind.Web => AgentToolKind.Web, 
				_ => AgentToolKind.Other, 
			};
		}
		return AgentToolKind.Subagent;
	}

	private static string v(JsonElement P_0)
	{
		if (P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ty(), out var value))
		{
			if (value.ValueKind == JsonValueKind.Object)
			{
				using JsonElement.ObjectEnumerator objectEnumerator = value.EnumerateObject().GetEnumerator();
				if (objectEnumerator.MoveNext())
				{
					return objectEnumerator.Current.Name;
				}
			}
			if (value.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item in value.EnumerateArray())
				{
					string text = v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yp());
					if (text != null && text.Length > 0)
					{
						return text;
					}
				}
			}
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	private static string o__dup280(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		List<string> list = new List<string>();
		foreach (JsonElement item in value.EnumerateArray())
		{
			string text = v(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dF());
			if (text != null && text.Length > 0)
			{
				list.Add(text);
			}
		}
		return string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw(), list).Trim();
	}

	private static ToolKind Q(string P_0)
	{
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 4:
				switch (P_0[1])
				{
				case 'd':
					break;
				case 'a':
					goto IL_025d;
				case 'x':
					goto IL_0275;
				case 'e':
					goto IL_028d;
				case 'r':
					goto IL_02a5;
				case 'l':
					goto IL_02bd;
				default:
					goto end_IL_0020;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yg()))
				{
					break;
				}
				goto IL_0485;
			case 9:
			{
				char c = P_0[0];
				if (c != 'M')
				{
					if (c != 'W')
					{
						if (c != 'r' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yO()))
						{
							break;
						}
						goto IL_04a1;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yH()))
					{
						break;
					}
					goto IL_04bd;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yd()))
				{
					break;
				}
				goto IL_0485;
			}
			case 5:
			{
				char c = P_0[0];
				if (c != 'W')
				{
					if (c != 'p')
					{
						if (c != 's' || !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yI()))
						{
							break;
						}
						goto IL_0493;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yh()))
					{
						break;
					}
				}
				else if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yc()))
				{
					break;
				}
				goto IL_0485;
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
						goto IL_04af;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yK()))
					{
						break;
					}
					goto IL_0493;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yS()))
				{
					break;
				}
				goto IL_0485;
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
						goto IL_04bd;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yY()))
					{
						break;
					}
					goto IL_0493;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ys()))
				{
					break;
				}
				goto IL_0485;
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
						goto IL_0485;
					}
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yr()))
					{
						break;
					}
					goto IL_0493;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yT()))
				{
					break;
				}
				goto IL_04bd;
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
					goto IL_0493;
				}
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yi()))
				{
					break;
				}
				goto IL_04bd;
			}
			case 2:
				{
					if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yb()))
					{
						break;
					}
					goto IL_04af;
				}
				IL_025d:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ye()))
				{
					break;
				}
				goto IL_0493;
				IL_0275:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tr()))
				{
					break;
				}
				goto IL_0493;
				IL_0493:
				return ToolKind.Command;
				IL_04bd:
				return ToolKind.Web;
				IL_02a5:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yt()))
				{
					break;
				}
				goto IL_04af;
				IL_0485:
				return ToolKind.Edit;
				IL_028d:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ya()))
				{
					break;
				}
				goto IL_04a1;
				IL_02bd:
				if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yw()))
				{
					break;
				}
				goto IL_04af;
				IL_04a1:
				return ToolKind.Read;
				IL_04af:
				return ToolKind.Search;
				end_IL_0020:
				break;
			}
		}
		return ToolKind.Other;
	}

	private static void o__dup281(ref string P_0, string P_1)
	{
		if (P_1.Trim().Length > 0)
		{
			P_0 = o__dup282(P_1, 80);
		}
	}

	private static string E(string P_0)
	{
		string text = P_0.TrimEnd(new char[2] { '\\', '/' });
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num < 0)
		{
			return text;
		}
		return text.Substring(num + 1);
	}

	private static string o__dup282(string P_0, int P_1)
	{
		string text = string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw(), from text2 in P_0.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
			select text2.Trim().TrimStart(new char[5] { '#', '>', '-', '*', ' ' }) into text2
			where text2.Length > 0
			select text2);
		text = text.Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TT(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tq(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		if (text.Length > P_1)
		{
			return text.Substring(0, P_1 - 1).TrimEnd() + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.df();
		}
		return text;
	}

	private static string v(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		return value.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	private static bool R__dup285(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}

	private static JsonElement Q(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Object)
		{
			return default;
		}
		return value;
	}
}
