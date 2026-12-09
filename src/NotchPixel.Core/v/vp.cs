using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public static class vp
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<string, bool> tB;

		public static Func<char, bool> tX;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v tZ = new v();

		public static Func<string, string> tN;

		internal string o(string P_0)
		{
			return P_0.ToUpperInvariant();
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public List<string> tl;

		internal bool o(string P_0)
		{
			return P_0 != tl[0];
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public Uri tC;

		internal bool o(Uri P_0)
		{
			return P_0 != tC;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public string tM;

		internal bool o(vH P_0)
		{
			return string.Equals(P_0.v(), tM.Trim(), StringComparison.OrdinalIgnoreCase);
		}
	}

	public const int QZ = 3;

	public const int QN = 3;

	public const int Ql = 3;

	public static (string Base, IReadOnlyList<string> Targets) o__dup520(string? P_0)
	{
		List<string> tl = (from text in Q__dup526(P_0?.Replace(':', ','))
			select text.ToUpperInvariant()).Where(v__dup524).ToList();
		if (tl.Count == 0)
		{
			return (Base: AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XY(), Targets: Array.Empty<string>());
		}
		string item = tl[0];
		List<string> list = new List<string>();
		list.AddRange((from text in tl.Skip(1)
			where text != tl[0]
			select text).Distinct().Take(3));
		return (Base: item, Targets: new _003C_003Ez__ReadOnlyList<string>(list));
	}

	public static string o__dup521(string P_0, IReadOnlyList<string> P_1)
	{
		if (P_1.Count != 0)
		{
			return P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XL() + string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM(), P_1);
		}
		return P_0;
	}

	private static bool v__dup524(string P_0)
	{
		if (P_0.Length == 3)
		{
			return P_0.All(char.IsAsciiLetter);
		}
		return false;
	}

	public static IReadOnlyList<Uri> R__dup525(string? text)
	{
		List<Uri> list = new List<Uri>();
		foreach (string item in Q__dup526(text))
		{
			if (Uri.TryCreate(item.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xy(), StringComparison.Ordinal) ? item : (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.i() + item), UriKind.Absolute, out Uri tC) && (tC.Scheme == Uri.UriSchemeHttps || tC.Scheme == Uri.UriSchemeHttp) && tC.Host.Contains('.') && list.All((Uri P_0) => P_0 != tC))
			{
				list.Add(tC);
			}
			if (list.Count == 3)
			{
				break;
			}
		}
		return list;
	}

	public static string o__dup522(Uri P_0)
	{
		if (!P_0.Host.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xr(), StringComparison.OrdinalIgnoreCase))
		{
			return P_0.Host;
		}
		return P_0.Host.Substring(4);
	}

	public static IReadOnlyList<vH> o__dup523(IEnumerable<string?> names, TimeSpan P_1)
	{
		List<vH> list = new List<vH>();
		foreach (string tM in names)
		{
			if (!string.IsNullOrWhiteSpace(tM))
			{
				vH vH2 = vU.QY.FirstOrDefault((vH vH3) => string.Equals(vH3.v(), tM.Trim(), StringComparison.OrdinalIgnoreCase));
				if ((object)vH2 != null && !list.Contains(vH2))
				{
					list.Add(vH2);
				}
				if (list.Count == 3)
				{
					break;
				}
			}
		}
		if (list.Count <= 0)
		{
			int num = 1;
			List<vH> list2 = new List<vH>(num);
			CollectionsMarshal.SetCount(list2, num);
			CollectionsMarshal.AsSpan(list2)[0] = vU.o__dup586(P_1);
			return list2;
		}
		return list;
	}

	private static IEnumerable<string> Q__dup526(string? text)
	{
		return (text ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Split(new char[6] { ',', ';', ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}
}
public  struct vP(bool P_0, bool P_1, bool P_2, bool? P_3, bool? P_4, DateTimeOffset? P_5, string? P_6, bool P_7) : IEquatable<vP>
{
	[CompilerGenerated]
	private  bool Es = P_0;

	[CompilerGenerated]
	private  bool EY = P_1;

	[CompilerGenerated]
	private  bool EL = P_2;

	[CompilerGenerated]
	private  bool? Ey = P_3;

	[CompilerGenerated]
	private  bool? Er = P_4;

	[CompilerGenerated]
	private  DateTimeOffset? ET = P_5;

	[CompilerGenerated]
	private  string? Eq = P_6;

	[CompilerGenerated]
	private  bool Ei = P_7;

	public static readonly vP Eb = new vP(false, false, false, null, null, null, null, false);

	public static readonly vP Ej = new vP(true, false, false, null, null, null, null, false);

	public static readonly vP En = new vP(true, true, false, null, null, null, null, true);

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return Es;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Es = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return EY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		EY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return EL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		EL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? Q()
	{
		return Ey;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool? P_0)
	{
		Ey = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? E()
	{
		return Er;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool? P_0)
	{
		Er = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset? W()
	{
		return ET;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset? P_0)
	{
		ET = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string? k()
	{
		return Eq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string? P_0)
	{
		Eq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return Ei;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		Ei = P_0;
	}

	public static vP o(bool P_0, bool P_1, DateTimeOffset P_2, string P_3)
	{
		return new vP(true, true, true, P_0, P_1, P_2, P_3, false);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xP());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.po());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pv());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pR());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xw());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pQ());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pE());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pW());
		P_0.Append((object?)k());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pk());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vP P_0, vP P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vP P_0, vP P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<bool>.Default.GetHashCode(Es) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(EY)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(EL)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(Ey)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(Er)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(ET)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Eq)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ei);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vP)
		{
			return Equals((vP)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vP P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(Es, P_0.Es) && EqualityComparer<bool>.Default.Equals(EY, P_0.EY) && EqualityComparer<bool>.Default.Equals(EL, P_0.EL) && EqualityComparer<bool?>.Default.Equals(Ey, P_0.Ey) && EqualityComparer<bool?>.Default.Equals(Er, P_0.Er) && EqualityComparer<DateTimeOffset?>.Default.Equals(ET, P_0.ET) && EqualityComparer<string>.Default.Equals(Eq, P_0.Eq))
		{
			return EqualityComparer<bool>.Default.Equals(Ei, P_0.Ei);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out bool P_2, out bool? P_3, out bool? P_4, out DateTimeOffset? P_5, out string? P_6, out bool P_7)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		P_5 = W();
		P_6 = k();
		P_7 = B();
	}
}
