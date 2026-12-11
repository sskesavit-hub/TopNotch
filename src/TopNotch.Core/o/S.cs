using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;

public static class S
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<char, bool> ar;
	}

	private static readonly Dictionary<string, string> P = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RD()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RF(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rx()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rp(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rg()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ra(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Re()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rt(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rw()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rf(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RA()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rd(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RO()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RH(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RU()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rc(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rh()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RI()
	};

	public static string? o__dup136(string P_0, string P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		string[] array = P_0.Split('/');
		bool flag = array.Length < 2;
		bool flag2;
		if (!flag)
		{
			string text = array[0];
			if (text != null)
			{
				switch (text.Length)
				{
				case 6:
				{
					char c2 = text[0];
					if (c2 != 'B')
					{
						if (c2 != 'C')
						{
							if (c2 != 'M' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rl()))
							{
								break;
							}
						}
						else if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RZ()))
						{
							break;
						}
					}
					else if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RN()))
					{
						break;
					}
					goto IL_0175;
				}
				case 3:
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rk()))
					{
						break;
					}
					goto IL_0175;
				case 7:
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RB()))
					{
						break;
					}
					goto IL_0175;
				case 2:
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RX()))
					{
						break;
					}
					goto IL_0175;
				case 5:
					{
						if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RC()))
						{
							break;
						}
						goto IL_0175;
					}
					IL_0175:
					flag2 = true;
					goto IL_018c;
				}
			}
			flag2 = false;
			goto IL_018c;
		}
		goto IL_0194;
		IL_0194:
		if (flag)
		{
			return null;
		}
		string text2 = array[^1].Replace('_', ' ').Trim();
		if (text2.Length == 0 || text2.Any(char.IsDigit))
		{
			return null;
		}
		text2 = P.GetValueOrDefault(text2, text2);
		if (!string.IsNullOrWhiteSpace(P_1))
		{
			return text2 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM() + P_1.Trim();
		}
		return text2;
		IL_018c:
		flag = flag2;
		goto IL_0194;
	}
}
public static class s
{
	public const int vk = 6;

	private static readonly ControlTile[] vB = new ControlTile[3]
	{
		ControlTile.Output,
		ControlTile.Microphone,
		ControlTile.Input
	};

	public static IReadOnlyList<ControlTile> o(bool P_0, bool P_1, bool P_2, bool P_3, bool P_4)
	{
		List<ControlTile> list = new List<ControlTile>(6);
		if (P_0)
		{
			list.Add(ControlTile.WiFi);
		}
		if (P_1)
		{
			list.Add(ControlTile.Bluetooth);
		}
		if (P_2)
		{
			list.Add(ControlTile.NightLight);
		}
		if (P_3)
		{
			list.Add(ControlTile.Focus);
		}
		list.Add(ControlTile.Mute);
		if (P_4)
		{
			list.Add(ControlTile.Battery);
		}
		ControlTile[] array = vB;
		foreach (ControlTile item in array)
		{
			if (list.Count < 6)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool o(IReadOnlyList<ControlTile> P_0)
	{
		if (!P_0.Contains(ControlTile.Output))
		{
			return P_0.Contains(ControlTile.Input);
		}
		return true;
	}
}
