using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace E;

public  struct EW(bool P_0, bool P_1, bool P_2) : IEquatable<EW>
{
	[CompilerGenerated]
	private  bool CL = P_0;

	[CompilerGenerated]
	private  bool Cy = P_1;

	[CompilerGenerated]
	private  bool Cr = P_2;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return CL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		CL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return Cy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		Cy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return Cr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		Cr = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Iu());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IS());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IK());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IV());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EW P_0, EW P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EW P_0, EW P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<bool>.Default.GetHashCode(CL) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Cy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Cr);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is EW)
		{
			return Equals((EW)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(EW P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(CL, P_0.CL) && EqualityComparer<bool>.Default.Equals(Cy, P_0.Cy))
		{
			return EqualityComparer<bool>.Default.Equals(Cr, P_0.Cr);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out bool P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public static class Ew
{
	public sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string fq;

		[CompilerGenerated]
		private  Et fi;

		[CompilerGenerated]
		private  bool fb;

		[CompilerGenerated]
		private Type Qdh
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(string P_0, Et P_1, bool P_2)
		{
			fq = P_0;
			fi = P_1;
			fb = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return fq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup607(string P_0)
		{
			fq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Et R()
		{
			return fi;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup608(Et P_0)
		{
			fi = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Q()
		{
			return fb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup609(bool P_0)
		{
			fb = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jE());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup610(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup610(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jW());
			P_0.Append((object?)v());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wI());
			P_0.Append(R());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jk());
			P_0.Append(Q().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(Qdh) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(fq)) * -1521134295 + EqualityComparer<Et>.Default.GetHashCode(fi)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(fb);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o);
		}

		[CompilerGenerated]
		public bool Equals(o? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qdh == P_0.Qdh && EqualityComparer<string>.Default.Equals(fq, P_0.fq) && EqualityComparer<Et>.Default.Equals(fi, P_0.fi))
				{
					return EqualityComparer<bool>.Default.Equals(fb, P_0.fb);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o E()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			fq = P_0.fq;
			fi = P_0.fi;
			fb = P_0.fb;
		}

		[CompilerGenerated]
		public void o__dup611(out string P_0, out Et P_1, out bool P_2)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public DateTimeOffset fj;

		internal bool o(DateTimeOffset P_0)
		{
			if (P_0 <= fj)
			{
				return fj - P_0 <= DX;
			}
			return false;
		}
	}

	public const string Dk = "black";

	public static readonly TimeSpan DB = TimeSpan.FromSeconds(20L);

	public static readonly TimeSpan DX = TimeSpan.FromMinutes(5L);

	public const int DZ = 2;

	public static readonly TimeSpan DN = TimeSpan.FromMinutes(3L);

	public static readonly TimeSpan Dl = TimeSpan.FromMinutes(1L);

	public static bool o__dup596(string P_0)
	{
		if (P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.af() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uf() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uA())
		{
			return true;
		}
		return false;
	}

	public static o o__dup597(Et P_0, string P_1, DateTimeOffset P_2)
	{
		if (!o__dup596(P_1))
		{
			Et et = P_0.B();
			et.o(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			et.o((DateTimeOffset?)null);
			et.v((DateTimeOffset?)null);
			et.R(null);
			et.o(Array.Empty<DateTimeOffset>());
			return new o(P_1, et, false);
		}
		bool flag = P_0.v().Length > 0;
		bool flag2 = o__dup599(P_0);
		List<DateTimeOffset> list = (from dateTimeOffset in P_0.W()
			where dateTimeOffset <= P_2 && P_2 - dateTimeOffset <= DX
			select dateTimeOffset).ToList();
		if (flag | flag2)
		{
			list.Add(P_2);
		}
		if (flag || list.Count >= 2)
		{
			string text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QR();
			Et et2 = new Et();
			et2.v(P_1);
			return new o(text, et2, true);
		}
		Et et3 = P_0.B();
		et3.o(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		et3.o((DateTimeOffset?)null);
		et3.v(P_2);
		et3.R(null);
		et3.o(list);
		return new o(P_1, et3, false);
	}

	public static Et v__dup600(Et P_0, string P_1, DateTimeOffset P_2)
	{
		if (!o__dup596(P_1))
		{
			Et et = P_0.B();
			et.o(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			et.o((DateTimeOffset?)null);
			et.v((DateTimeOffset?)null);
			et.R(null);
			et.o(Array.Empty<DateTimeOffset>());
			return et;
		}
		Et et2 = P_0.B();
		et2.o(P_1);
		et2.o(P_2);
		et2.v(P_0.Q() ?? P_2);
		et2.v(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		return et2;
	}

	public static Et o__dup598(Et P_0, DateTimeOffset P_1)
	{
		if (P_0.v().Length == 0)
		{
			return P_0;
		}
		DateTimeOffset? dateTimeOffset = P_0.R();
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			if (P_1 >= valueOrDefault && P_1 - valueOrDefault < DB)
			{
				return P_0;
			}
		}
		Et et = P_0.B();
		et.o(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		et.o((DateTimeOffset?)null);
		return et;
	}

	public static Et v__dup601(Et P_0, DateTimeOffset P_1)
	{
		if (!P_0.Q().HasValue)
		{
			return P_0;
		}
		DateTimeOffset? dateTimeOffset = P_0.E();
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			if (P_1 >= valueOrDefault && P_1 - valueOrDefault < Dl)
			{
				return P_0;
			}
		}
		Et et = P_0.B();
		et.R(P_1);
		return et;
	}

	private static bool o__dup599(Et P_0)
	{
		DateTimeOffset? dateTimeOffset = P_0.Q();
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			return (P_0.E() ?? valueOrDefault) - valueOrDefault < DN;
		}
		return false;
	}

	public static Et v__dup602(Et P_0)
	{
		Et et = P_0.B();
		et.o(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		et.o((DateTimeOffset?)null);
		et.v((DateTimeOffset?)null);
		et.R(null);
		return et;
	}

	public static Et R(Et P_0)
	{
		if (P_0.k().Length != 0)
		{
			Et et = P_0.B();
			et.v(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			return et;
		}
		return P_0;
	}
}
