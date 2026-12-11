using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;
using NotchPixel.Core.Media;

namespace Q;

public  struct QR(string P_0, PlaybackState P_1, bool P_2, bool P_3, bool P_4) : IEquatable<QR>
{
	[CompilerGenerated]
	private  string ZE = P_0;

	[CompilerGenerated]
	private  PlaybackState ZW = P_1;

	[CompilerGenerated]
	private  bool Zk = P_2;

	[CompilerGenerated]
	private  bool ZB = P_3;

	[CompilerGenerated]
	private  bool ZX = P_4;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return ZE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		ZE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public PlaybackState v()
	{
		return ZW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(PlaybackState P_0)
	{
		ZW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return Zk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Zk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return ZB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		ZB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return ZX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		ZX = P_0;
	}

	[SpecialName]
	public bool W()
	{
		PlaybackState playbackState = v();
		if (playbackState == PlaybackState.Closed || playbackState == PlaybackState.Stopped)
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	public int k()
	{
		return (R() ? 4 : 0) + (Q() ? 2 : 0) + (E() ? 1 : 0);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wh());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
		P_0.Append((object?)o());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wI());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wu());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wS());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wK());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wV());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ws());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QR P_0, QR P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QR P_0, QR P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<string>.Default.GetHashCode(ZE) * -1521134295 + EqualityComparer<PlaybackState>.Default.GetHashCode(ZW)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Zk)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ZB)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ZX);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is QR)
		{
			return Equals((QR)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(QR P_0)
	{
		if (EqualityComparer<string>.Default.Equals(ZE, P_0.ZE) && EqualityComparer<PlaybackState>.Default.Equals(ZW, P_0.ZW) && EqualityComparer<bool>.Default.Equals(Zk, P_0.Zk) && EqualityComparer<bool>.Default.Equals(ZB, P_0.ZB))
		{
			return EqualityComparer<bool>.Default.Equals(ZX, P_0.ZX);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out PlaybackState P_1, out bool P_2, out bool P_3, out bool P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}
public  struct Qr(NoticeLaunchKind P_0, string P_1) : IEquatable<Qr>
{
	[CompilerGenerated]
	private  NoticeLaunchKind lD = P_0;

	[CompilerGenerated]
	private  string lF = P_1;

	public const int lx = 129;

	public const string lp = "Windows.SystemToast.";

	public static readonly Qr lg = new Qr(NoticeLaunchKind.None, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());

	private static readonly char[] la = new char[8] { '/', ':', '"', '<', '>', '|', '*', '?' };

	[SpecialName]
	[CompilerGenerated]
	public NoticeLaunchKind o()
	{
		return lD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(NoticeLaunchKind P_0)
	{
		lD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return lF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		lF = P_0;
	}

	[SpecialName]
	public bool R()
	{
		return o() != NoticeLaunchKind.None;
	}

	[SpecialName]
	public string Q()
	{
		if (!R())
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xs() + v();
	}

	public static Qr o(string? P_0, string? P_1 = null)
	{
		string text = (P_0 ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim();
		if (!v(text))
		{
			return lg;
		}
		string text2 = (P_1 ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim();
		int num = text.IndexOf('!');
		return new Qr((text2.Length > 0 || (num > 0 && num < text.Length - 1 && text.Substring(0, num).Contains('_') && !text.Contains('\\'))) ? NoticeLaunchKind.Packaged : NoticeLaunchKind.Desktop, text);
	}

	private static bool v(string P_0)
	{
		if (P_0.Length == 0 || P_0.Length > 129)
		{
			return false;
		}
		if (P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UX(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (P_0.IndexOfAny(la) >= 0 || P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UZ(), StringComparison.Ordinal))
		{
			return false;
		}
		if (P_0[0] != '\\')
		{
			if (P_0[P_0.Length - 1] != '\\')
			{
				for (int i = 0; i < P_0.Length; i++)
				{
					if (char.IsControl(P_0[i]))
					{
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UN());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xK());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ul());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UC());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UM());
		P_0.Append((object?)Q());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qr P_0, Qr P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qr P_0, Qr P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<NoticeLaunchKind>.Default.GetHashCode(lD) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(lF);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Qr)
		{
			return Equals((Qr)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Qr P_0)
	{
		if (EqualityComparer<NoticeLaunchKind>.Default.Equals(lD, P_0.lD))
		{
			return EqualityComparer<string>.Default.Equals(lF, P_0.lF);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out NoticeLaunchKind P_0, out string P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
