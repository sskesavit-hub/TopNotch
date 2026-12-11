using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Diagnostics;

namespace E;

public  struct Ep(OverlayItem P_0, bool P_1, float P_2) : IEquatable<Ep>
{
	[CompilerGenerated]
	private  OverlayItem MS = P_0;

	[CompilerGenerated]
	private  bool MK = P_1;

	[CompilerGenerated]
	private  float MV = P_2;

	public static readonly Ep Ms = new Ep(OverlayItem.None, false, 0f);

	[SpecialName]
	[CompilerGenerated]
	public OverlayItem o()
	{
		return MS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(OverlayItem P_0)
	{
		MS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return MK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		MK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return MV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		MV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uN());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UF());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ul());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bp());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ep P_0, Ep P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ep P_0, Ep P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<OverlayItem>.Default.GetHashCode(MS) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(MK)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(MV);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Ep)
		{
			return Equals((Ep)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Ep P_0)
	{
		if (EqualityComparer<OverlayItem>.Default.Equals(MS, P_0.MS) && EqualityComparer<bool>.Default.Equals(MK, P_0.MK))
		{
			return EqualityComparer<float>.Default.Equals(MV, P_0.MV);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out OverlayItem P_0, out bool P_1, out float P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public static class EP
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Oe = new o();

		public static Func<char, bool> Ot;

		internal bool o__dup603(char P_0)
		{
			bool flag = char.IsLetterOrDigit(P_0);
			if (!flag)
			{
				bool flag2;
				switch (P_0)
				{
				case ' ':
				case '-':
				case '.':
				case '_':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			return flag;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string Ow;

		internal bool o(string P_0)
		{
			return string.Equals(P_0, Ow.Trim(), StringComparison.OrdinalIgnoreCase);
		}
	}

	public const int ps = 24;

	public const int pY = 8;

	public static bool o__dup591(string P_0)
	{
		string text = P_0.Trim();
		int length = text.Length;
		if (length > 0 && length <= 24)
		{
			return text.All((char c) =>
			{
				bool flag = char.IsLetterOrDigit(c);
				if (!flag)
				{
					bool flag2;
					switch (c)
					{
					case ' ':
					case '-':
					case '.':
					case '_':
						flag2 = true;
						break;
					default:
						flag2 = false;
						break;
					}
					flag = flag2;
				}
				return flag;
			});
		}
		return false;
	}

	public static string? o__dup592(IReadOnlyList<string> P_0, string P_1)
	{
		return P_0.FirstOrDefault((string a) => string.Equals(a, P_1.Trim(), StringComparison.OrdinalIgnoreCase));
	}

	public static IReadOnlyList<string> o__dup593(IEnumerable<string?>? names)
	{
		if (names == null)
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>(8);
		foreach (string name in names)
		{
			if (name == null || !o__dup591(name))
			{
				continue;
			}
			string text = name.Trim();
			if (o__dup592(list, text) == null)
			{
				list.Add(text);
				if (list.Count == 8)
				{
					break;
				}
			}
		}
		return list;
	}

	public static string o__dup594(string P_0, int P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rQ());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ti());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_0.Trim()));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string v__dup595(string P_0, int P_1)
	{
		if (!o__dup591(P_0))
		{
			throw new ArgumentException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tb(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wj());
		}
		string value = o__dup594(P_0, P_1);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(888, 8);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tj());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Trim());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tn());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TJ());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tm());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tz());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TG());
		defaultInterpolatedStringHandler.AppendFormatted(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.TP());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.qo());
		defaultInterpolatedStringHandler.AppendFormatted(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.qv());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.qR());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Us());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}
