using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;
using o;

namespace Q;

public static class QF
{
	public const string ZT = "wss://irc-ws.chat.twitch.tv:443";

	private static readonly string[] Zq = new string[4]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Av(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AR(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AQ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AE()
	};

	private static Regex o()
	{
		return global::o.v.v__dup353;
	}

	public static string? o(string P_0)
	{
		string text = P_0.Trim().TrimStart('#');
		if (text.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fU(), StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(text.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fU(), StringComparison.OrdinalIgnoreCase) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fU().Length);
			string[] array = text.Split('?', '#')[0].Split('/', StringSplitOptions.RemoveEmptyEntries);
			int num;
			for (num = 0; num < array.Length - 1 && Zq.Contains(array[num], StringComparer.OrdinalIgnoreCase); num++)
			{
			}
			text = ((num < array.Length) ? array[num] : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
		else if (text.Contains('/') || text.Contains('.'))
		{
			return null;
		}
		text = text.ToLowerInvariant();
		if (!o().IsMatch(text))
		{
			return null;
		}
		return text;
	}

	public static IReadOnlyList<string> o(string P_0, int P_1)
	{
		string[] array = new string[4]
		{
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fc(),
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fh(),
			null,
			null
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fI());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		array[2] = defaultInterpolatedStringHandler.ToStringAndClear();
		array[3] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fu() + P_0;
		return new _003C_003Ez__ReadOnlyArray<string>(array);
	}

	public static string v(string P_0)
	{
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fS() + P_0.Substring(4);
	}

	public static QD o(string P_0, DateTimeOffset P_1)
	{
		if (P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fK(), StringComparison.Ordinal))
		{
			return new QD(TwitchLineKind.Ping, null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
		string text = P_0;
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		if (text.StartsWith('@'))
		{
			int num = text.IndexOf(' ');
			if (num < 0)
			{
				return default;
			}
			string[] array = text.Substring(1, num - 1).Split(';');
			foreach (string text2 in array)
			{
				int num3 = text2.IndexOf('=');
				if (num3 > 0)
				{
					dictionary[text2.Substring(0, num3)] = R(text2.Substring(num3 + 1));
				}
			}
			text = text.Substring(num + 1);
		}
		string text3 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		if (text.StartsWith(':'))
		{
			int num4 = text.IndexOf(' ');
			if (num4 < 0)
			{
				return default;
			}
			text3 = text.Substring(1, num4 - 1);
			text = text.Substring(num4 + 1);
		}
		int num5 = text.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fV(), StringComparison.Ordinal);
		string obj = ((num5 >= 0) ? text.Substring(0, num5) : text);
		string text4 = ((num5 >= 0) ? text.Substring(num5 + 2) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		string text5 = obj.Split(' ')[0];
		if (text5 != null)
		{
			switch (text5.Length)
			{
			case 9:
				switch (text5[1])
				{
				case 'L':
					if (!(text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fy()))
					{
						break;
					}
					if (text4.Length <= 0)
					{
						return new QD(TwitchLineKind.ClearAll, null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
					}
					return new QD(TwitchLineKind.ClearUser, null, text4.ToLowerInvariant());
				case 'O':
					if (!(text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fr()))
					{
						break;
					}
					return new QD(TwitchLineKind.Joined, null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				case 'E':
					if (!(text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fT()))
					{
						break;
					}
					return new QD(TwitchLineKind.Reconnect, null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				}
				break;
			case 7:
			{
				if (!(text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fs()))
				{
					break;
				}
				string text6 = text4;
				if (text6.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fi(), StringComparison.Ordinal))
				{
					text6 = text6.Substring(8).TrimEnd('\u0001');
				}
				string valueOrDefault = dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fb(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				return new QD(TwitchLineKind.Message, o(dictionary, text3, text6, P_1, (valueOrDefault.Length > 0) ? (valueOrDefault + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fj()) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			}
			case 10:
			{
				if (!(text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fY()))
				{
					break;
				}
				string valueOrDefault2 = dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fn(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				string text7;
				if (valueOrDefault2.Length != 0)
				{
					text7 = ((text4.Length == 0) ? valueOrDefault2 : (valueOrDefault2 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fJ() + text4));
				}
				else
				{
					text7 = text4;
				}
				if (text7.Length != 0)
				{
					return new QD(TwitchLineKind.Message, o(dictionary, text3, text7, P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				}
				return default;
			}
			case 8:
				if (!(text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fL()))
				{
					break;
				}
				return new QD(TwitchLineKind.Delete, null, dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fm(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
			case 6:
				if (!(text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fq()))
				{
					break;
				}
				return new QD(TwitchLineKind.Notice, null, text4);
			}
		}
		return default;
	}

	private static QC o(Dictionary<string, string> P_0, string P_1, string P_2, DateTimeOffset P_3, string P_4)
	{
		string text = P_0.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fz(), P_1.Split('!')[0]).ToLowerInvariant();
		string text2 = P_0.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fG(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		if (text2.Length == 0)
		{
			text2 = text;
		}
		string valueOrDefault = P_0.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fP(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		uint num = ((valueOrDefault.Length == 7 && uint.TryParse(valueOrDefault.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result)) ? result : 0u);
		DateTimeOffset dateTimeOffset = ((P_0.TryGetValue(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ao(), out string value) && long.TryParse(value, CultureInfo.InvariantCulture, out var result2)) ? Qx.o(result2, P_3) : P_3);
		return new QC(ChatPlatform.Twitch, P_0.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kH(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()), text2, P_2, num, dateTimeOffset, P_4, text);
	}

	private static string R(string P_0)
	{
		if (!P_0.Contains('\\'))
		{
			return P_0;
		}
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		for (int num = 0; num < P_0.Length; num++)
		{
			if (P_0[num] != '\\' || num + 1 >= P_0.Length)
			{
				stringBuilder.Append(P_0[num]);
				continue;
			}
			StringBuilder stringBuilder2 = stringBuilder;
			char c2 = P_0[++num];
			stringBuilder2.Append(c2 switch
			{
				's' => ' ', 
				':' => ';', 
				'r' => '\r', 
				'n' => '\n', 
				_ => c2, 
			});
		}
		return stringBuilder.ToString();
	}
}
public  struct Qf(ClipType P_0, string P_1, uint P_2 = 0u) : IEquatable<Qf>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o wJ = new o();

		public static Func<char, bool> wm;

		public static Func<char, string> wz;

		internal bool o__dup273(char P_0)
		{
			switch (P_0)
			{
			case '(':
			case ')':
			case ';':
			case '<':
			case '=':
			case '>':
			case '{':
			case '}':
				return true;
			default:
				return false;
			}
		}

		internal string v(char P_0)
		{
			return $"{P_0}{P_0}";
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public Match wG;

		internal int o(int P_0)
		{
			return Math.Clamp(int.Parse(wG.Groups[P_0].Value, CultureInfo.InvariantCulture), 0, 255);
		}
	}

	[CompilerGenerated]
	private  ClipType NN = P_0;

	[CompilerGenerated]
	private  string Nl = P_1;

	[CompilerGenerated]
	private  uint NC = P_2;

	private static readonly Regex NM = new Regex(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dq(), RegexOptions.CultureInvariant);

	private static readonly Regex ND = new Regex(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.di(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private static readonly Regex NF = new Regex(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.db(), RegexOptions.CultureInvariant);

	private static readonly string[] Nx = new string[23]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dj(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dn(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dJ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dm(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dz(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dG(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dP(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oo(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ov(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OR(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OQ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OE(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OW(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ok(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OB(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OX(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OZ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ON(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ol(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OC(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OM(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OD(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OF()
	};

	[SpecialName]
	[CompilerGenerated]
	public ClipType o__dup249()
	{
		return NN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup250(ClipType P_0)
	{
		NN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v__dup255()
	{
		return Nl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup251(string P_0)
	{
		Nl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint R()
	{
		return NC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup252(uint P_0)
	{
		NC = P_0;
	}

	public static Qf v__dup256(string P_0)
	{
		string text = P_0.Trim();
		if (text.Length == 0)
		{
			return new Qf(ClipType.Text, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
		}
		if (!text.Contains('\n') && !text.Contains(' '))
		{
			if (Uri.TryCreate(text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xr(), StringComparison.OrdinalIgnoreCase) ? (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.i() + text) : text, UriKind.Absolute, out Uri result) && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps) && result.Host.Contains('.'))
			{
				return new Qf(ClipType.Link, result.Host.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xr(), StringComparison.OrdinalIgnoreCase) ? result.Host.Substring(4) : result.Host);
			}
			if (NM.IsMatch(text))
			{
				return new Qf(ClipType.Colour, text.ToUpperInvariant(), Q(text.Substring(1)));
			}
		}
		Match wG = ND.Match(text);
		if (wG != null && wG.Success)
		{
			int[] array = (from groupnum in Enumerable.Range(1, 3)
				select Math.Clamp(int.Parse(wG.Groups[groupnum].Value, CultureInfo.InvariantCulture), 0, 255)).ToArray();
			return new Qf(ClipType.Colour, text, (uint)((array[0] << 16) | (array[1] << 8) | array[2]));
		}
		if (!text.Contains('\n') && NF.IsMatch(text))
		{
			string fileName = Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetDirectoryName(text) ?? text));
			return new Qf(ClipType.Path, (fileName.Length > 0) ? fileName : text.Substring(0, Math.Min(3, text.Length)));
		}
		if (R(text))
		{
			return new Qf(ClipType.Code, text.Contains('\n') ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dL() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dY());
		}
		return new Qf(ClipType.Text, text.Length.ToString(CultureInfo.InvariantCulture));
	}

	private static bool R(string P_0)
	{
		string value = P_0.Split(new char[3] { ' ', '\n', '\t' }, 2)[0].ToLowerInvariant();
		if (Nx.Contains(value))
		{
			return true;
		}
		if (!P_0.Contains('\n'))
		{
			return false;
		}
		int num = P_0.Count((char c2) =>
		{
			switch (c2)
			{
			case '(':
			case ')':
			case ';':
			case '<':
			case '=':
			case '>':
			case '{':
			case '}':
				return true;
			default:
				return false;
			}
		});
		if (num >= 4)
		{
			return num * 25 >= P_0.Length;
		}
		return false;
	}

	private static uint Q(string P_0)
	{
		if (P_0.Length == 3)
		{
			P_0 = string.Concat(P_0.Select((char value) => $"{value}{value}"));
		}
		return uint.Parse(P_0.Substring(0, 6), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dy());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup253(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup253(StringBuilder P_0)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dr());
		P_0.Append(o__dup249().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dT());
		P_0.Append((object?)v__dup255());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BZ());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qf P_0, Qf P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qf P_0, Qf P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<ClipType>.Default.GetHashCode(NN) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Nl)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(NC);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Qf)
		{
			return Equals((Qf)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Qf P_0)
	{
		if (EqualityComparer<ClipType>.Default.Equals(NN, P_0.NN) && EqualityComparer<string>.Default.Equals(Nl, P_0.Nl))
		{
			return EqualityComparer<uint>.Default.Equals(NC, P_0.NC);
		}
		return false;
	}

	[CompilerGenerated]
	public void o__dup254(out ClipType P_0, out string P_1, out uint P_2)
	{
		P_0 = o__dup249();
		P_1 = v__dup255();
		P_2 = R();
	}
}
