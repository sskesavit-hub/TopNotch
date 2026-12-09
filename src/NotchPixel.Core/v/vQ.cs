using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Taskbar;

namespace v;

public  struct vQ(float P_0, float P_1, float P_2, float P_3) : IEquatable<vQ>
{
	[CompilerGenerated]
	private  float Rd = P_0;

	[CompilerGenerated]
	private  float RO = P_1;

	[CompilerGenerated]
	private  float RH = P_2;

	[CompilerGenerated]
	private  float RU = P_3;

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return Rd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Rd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return RO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		RO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return RH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float P_0)
	{
		RH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return RU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(float P_0)
	{
		RU = P_0;
	}

	[SpecialName]
	public float E()
	{
		return R() - o();
	}

	[SpecialName]
	public float W()
	{
		return Q() - v();
	}

	[SpecialName]
	public float k()
	{
		return (o() + R()) / 2f;
	}

	[SpecialName]
	public float B()
	{
		return (v() + Q()) / 2f;
	}

	public bool o(float P_0, float P_1)
	{
		if (P_0 >= o() && P_0 < R() && P_1 >= v())
		{
			return P_1 < Q();
		}
		return false;
	}

	public bool o(vQ P_0)
	{
		if (P_0.o() >= o() && P_0.v() >= v() && P_0.R() <= R())
		{
			return P_0.Q() <= Q();
		}
		return false;
	}

	public vQ v(vQ P_0)
	{
		return new vQ(MathF.Max(o(), P_0.o()), MathF.Max(v(), P_0.v()), MathF.Min(R(), P_0.R()), MathF.Min(Q(), P_0.Q()));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BC());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BM());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BD());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BF());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bx());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bp());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bg());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ba());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Be());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vQ P_0, vQ P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vQ P_0, vQ P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<float>.Default.GetHashCode(Rd) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RO)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RH)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RU);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vQ)
		{
			return Equals((vQ)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vQ P_0)
	{
		if (EqualityComparer<float>.Default.Equals(Rd, P_0.Rd) && EqualityComparer<float>.Default.Equals(RO, P_0.RO) && EqualityComparer<float>.Default.Equals(RH, P_0.RH))
		{
			return EqualityComparer<float>.Default.Equals(RU, P_0.RU);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1, out float P_2, out float P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public static class vq
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o tL = new o();

		public static Func<vL, bool> ty;

		internal bool o__dup541(vL P_0)
		{
			return !P_0.W();
		}
	}

	private const string EF = "shell:AppsFolder\\";

	public static string o__dup535(string? P_0, string? P_1)
	{
		return v(string.IsNullOrWhiteSpace(P_0) ? P_1 : P_0);
	}

	public static string? o__dup536(string? P_0, string? P_1, string? P_2)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xs() + P_0;
		}
		if (o__dup537(P_2) && !string.IsNullOrWhiteSpace(P_1))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xs() + P_1.Trim();
		}
		return P_2;
	}

	public static bool o__dup537(string? P_0)
	{
		return string.Equals(Path.GetFileName(P_0), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xY(), StringComparison.OrdinalIgnoreCase);
	}

	public static IReadOnlyList<vr> o__dup538(IReadOnlyList<vy> P_0, IReadOnlyList<vL> P_1)
	{
		Dictionary<string, List<vL>> dictionary = new Dictionary<string, List<vL>>();
		List<string> list = new List<string>();
		foreach (vL item in P_1)
		{
			string text = v(item.R());
			if (!dictionary.TryGetValue(text, out var value))
			{
				value = (dictionary[text] = new List<vL>());
				list.Add(text);
			}
			value.Add(item);
		}
		List<vr> list3 = new List<vr>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (vy item2 in P_0)
		{
			string text2 = v(item2.v());
			if (hashSet.Add(text2))
			{
				list3.Add(new vr(text2, item2.Q(), item2.R(), dictionary.GetValueOrDefault(text2) ?? new List<vL>(), true));
			}
		}
		foreach (string item3 in list)
		{
			if (!hashSet.Contains(item3))
			{
				List<vL> list4 = dictionary[item3];
				list3.Add(new vr(item3, list4[0].Q(), null, list4, false));
			}
		}
		return list3;
	}

	public static vT o__dup539(vr P_0)
	{
		IReadOnlyList<vL> readOnlyList = P_0.E();
		if (readOnlyList.Count == 0)
		{
			return new vT(TaskbarAppActionKind.Launch, 0);
		}
		int num = o__dup540(readOnlyList);
		if (num >= 0)
		{
			if (readOnlyList.Count != 1)
			{
				return new vT(TaskbarAppActionKind.Activate, readOnlyList[(num + 1) % readOnlyList.Count].v());
			}
			return new vT(TaskbarAppActionKind.Minimize, readOnlyList[0].v());
		}
		vL vL2 = readOnlyList.FirstOrDefault((vL vL3) => !vL3.W()) ?? readOnlyList[0];
		return new vT(TaskbarAppActionKind.Activate, vL2.v());
	}

	private static int o__dup540(IReadOnlyList<vL> P_0)
	{
		for (int i = 0; i < P_0.Count; i++)
		{
			if (P_0[i].E() && !P_0[i].W())
			{
				return i;
			}
		}
		return -1;
	}

	private static string v(string? key)
	{
		return (key ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim().ToLowerInvariant();
	}
}
