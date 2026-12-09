using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using W;
using Z;

namespace B;

public sealed class Bg : IEquatable<Bg>
{
	[CompilerGenerated]
	private  string vXc;

	[CompilerGenerated]
	private  double vXh;

	[CompilerGenerated]
	private  double? vXI;

	[CompilerGenerated]
	private  IReadOnlyList<double> vXu;

	[CompilerGenerated]
	private Type QHd
	{
		[CompilerGenerated]
		get
		{
			return typeof(Bg);
		}
	}

	public Bg(string P_0, double P_1, double? P_2, IReadOnlyList<double> P_3)
	{
		vXc = P_0;
		vXh = P_1;
		vXI = P_2;
		vXu = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vXc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vXc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return vXh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		vXh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double? Q()
	{
		return vXI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double? P_0)
	{
		vXI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<double> E()
	{
		return vXu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<double> P_0)
	{
		vXu = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sz());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SG());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SP());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ko());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kv());
		P_0.Append(E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Bg? P_0, Bg? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Bg? P_0, Bg? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QHd) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vXc)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vXh)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(vXI)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(vXu);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Bg);
	}

	[CompilerGenerated]
	public bool Equals(Bg? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHd == P_0.QHd && EqualityComparer<string>.Default.Equals(vXc, P_0.vXc) && EqualityComparer<double>.Default.Equals(vXh, P_0.vXh) && EqualityComparer<double?>.Default.Equals(vXI, P_0.vXI))
			{
				return EqualityComparer<IReadOnlyList<double>>.Default.Equals(vXu, P_0.vXu);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Bg W()
	{
		return new Bg(this);
	}

	[CompilerGenerated]
	private Bg(Bg P_0)
	{
		vXc = P_0.vXc;
		vXh = P_0.vXh;
		vXI = P_0.vXI;
		vXu = P_0.vXu;
	}

	[CompilerGenerated]
	public void o(out string P_0, out double P_1, out double? P_2, out IReadOnlyList<double> P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
internal static class BG
{
	private static readonly Dictionary<string, SKTypeface?> vxM = new Dictionary<string, SKTypeface>();

	private static readonly object vxD = new object();

	public static string QHL => Path.Combine(AppContext.BaseDirectory, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LG(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LP());

	public static SKTypeface? o(SKFontStyleWeight P_0)
	{
		string text;
		if (P_0 >= SKFontStyleWeight.SemiBold)
		{
			text = ((P_0 < SKFontStyleWeight.Bold) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YA() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lj());
		}
		else
		{
			text = ((P_0 < SKFontStyleWeight.Medium) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yw() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yf());
		}
		return o(text);
	}

	public static SKTypeface? v(SKFontStyleWeight P_0)
	{
		SKTypeface sKTypeface = o(P_0);
		if (sKTypeface == null || (Zm.v__dup100568() != 65 && !sKTypeface.ContainsGlyph(Zm.v__dup100568())))
		{
			return null;
		}
		return sKTypeface;
	}

	public static SKTypeface? R(SKFontStyleWeight P_0)
	{
		return o((P_0 >= SKFontStyleWeight.Medium) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LJ() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ln());
	}

	public static SKTypeface? o()
	{
		return o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lm());
	}

	public static SKTypeface? v()
	{
		return o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lz());
	}

	private static SKTypeface? o(string P_0)
	{
		lock (vxD)
		{
			if (vxM.TryGetValue(P_0, out SKTypeface value))
			{
				return value;
			}
			string path = Path.Combine(QHL, P_0);
			try
			{
				value = (File.Exists(path) ? SKTypeface.FromFile(path) : null);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yo() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
				value = null;
			}
			if (value == null)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yo() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yv());
			}
			vxM[P_0] = value;
			return value;
		}
	}
}
