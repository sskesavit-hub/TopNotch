using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct WX(string P_0, long P_1, double P_2, double P_3) : IEquatable<WX>
{
	[CompilerGenerated]
	private  string gx = P_0;

	[CompilerGenerated]
	private  long gp = P_1;

	[CompilerGenerated]
	private  double gg = P_2;

	[CompilerGenerated]
	private  double ga = P_3;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return gx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		gx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long v()
	{
		return gp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		gp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return gg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		gg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return ga;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		ga = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iN());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xz());
		P_0.Append((object?)o());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cZ());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iR());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.il());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WX P_0, WX P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WX P_0, WX P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<string>.Default.GetHashCode(gx) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(gp)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(gg)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(ga);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WX)
		{
			return Equals((WX)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WX P_0)
	{
		if (EqualityComparer<string>.Default.Equals(gx, P_0.gx) && EqualityComparer<long>.Default.Equals(gp, P_0.gp) && EqualityComparer<double>.Default.Equals(gg, P_0.gg))
		{
			return EqualityComparer<double>.Default.Equals(ga, P_0.ga);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out long P_1, out double P_2, out double P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public static class Wx
{
	public  struct o(string P_0, bool P_1, long? P_2, long? P_3) : IEquatable<o>
	{
		[CompilerGenerated]
		private  string He = P_0;

		[CompilerGenerated]
		private  bool Ht = P_1;

		[CompilerGenerated]
		private  long? Hw = P_2;

		[CompilerGenerated]
		private  long? Hf = P_3;

		[SpecialName]
		[CompilerGenerated]
		public string o__dup395()
		{
			return He;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup396(string P_0)
		{
			He = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool v()
		{
			return Ht;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup397(bool P_0)
		{
			Ht = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long? R()
		{
			return Hw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup398(long? P_0)
		{
			Hw = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long? Q()
		{
			return Hf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(long? P_0)
		{
			Hf = P_0;
		}

		[SpecialName]
		public bool E()
		{
			if (R().HasValue)
			{
				return Q() == 0;
			}
			return false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jH());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup399(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup399(StringBuilder P_0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xz());
			P_0.Append((object?)o__dup395());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ju());
			P_0.Append(v().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QY());
			P_0.Append(R().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jS());
			P_0.Append(Q().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jK());
			P_0.Append(E().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o P_0, o P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o P_0, o P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<string>.Default.GetHashCode(He) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ht)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(Hw)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(Hf);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is o)
			{
				return Equals((o)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(o P_0)
		{
			if (EqualityComparer<string>.Default.Equals(He, P_0.He) && EqualityComparer<bool>.Default.Equals(Ht, P_0.Ht) && EqualityComparer<long?>.Default.Equals(Hw, P_0.Hw))
			{
				return EqualityComparer<long?>.Default.Equals(Hf, P_0.Hf);
			}
			return false;
		}

		[CompilerGenerated]
		public void o__dup400(out string P_0, out bool P_1, out long? P_2, out long? P_3)
		{
			P_0 = o__dup395();
			P_1 = v();
			P_2 = R();
			P_3 = Q();
		}
	}

	public  struct v(string P_0, string P_1) : IEquatable<v>
	{
		[CompilerGenerated]
		private  string HA = P_0;

		[CompilerGenerated]
		private  string Hd = P_1;

		[SpecialName]
		[CompilerGenerated]
		public string o()
		{
			return HA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(string P_0)
		{
			HA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string v__dup409()
		{
			return Hd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup410(string P_0)
		{
			Hd = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jV());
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
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.js());
			P_0.Append((object?)o());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jY());
			P_0.Append((object?)v__dup409());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v P_0, v P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v P_0, v P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<string>.Default.GetHashCode(HA) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Hd);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is v)
			{
				return Equals((v)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(v P_0)
		{
			if (EqualityComparer<string>.Default.Equals(HA, P_0.HA))
			{
				return EqualityComparer<string>.Default.Equals(Hd, P_0.Hd);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out string P_0, out string P_1)
		{
			P_0 = o();
			P_1 = v__dup409();
		}
	}

	public static string? o__dup389(string P_0)
	{
		int num = P_0.LastIndexOf('#');
		if (num < 0 || num == P_0.Length - 1)
		{
			return null;
		}
		return P_0.Substring(num + 1);
	}

	public static bool o__dup390(string P_0, string P_1)
	{
		return string.Equals(P_0, P_1.Replace('\\', '#'), StringComparison.OrdinalIgnoreCase);
	}

	public static bool o__dup391(o P_0, v P_1, Func<string, bool> P_2, Func<string, bool?> P_3)
	{
		if (!P_0.E())
		{
			return false;
		}
		if (P_0.v())
		{
			if (P_1.o().Length > 0 && o__dup390(P_0.o__dup395(), P_1.o()))
			{
				return false;
			}
			if (o__dup389(P_0.o__dup395()) == null)
			{
				return true;
			}
			return P_2(P_0.o__dup395());
		}
		if (P_1.v__dup409().Length > 0 && string.Equals(P_0.o__dup395(), P_1.v__dup409(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return P_3(P_0.o__dup395()) ?? true;
	}
}
