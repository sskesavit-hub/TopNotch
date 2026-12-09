using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;
using Windows.ApplicationModel;

namespace Z;

internal static class ZD
{
	[CompilerGenerated]
	private static string vLO = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private static string vLH = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private static bool vLU;

	[CompilerGenerated]
	private static bool vLc;

	[CompilerGenerated]
	private static readonly bool vLh = W();

	[SpecialName]
	[CompilerGenerated]
	public static string o()
	{
		return vLO;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void o(string P_0)
	{
		vLO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static string v()
	{
		return vLH;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void v(string P_0)
	{
		vLH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool R()
	{
		return vLU;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void o(bool P_0)
	{
		vLU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool Q()
	{
		return vLc;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void v(bool P_0)
	{
		vLc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool E()
	{
		return vLh;
	}

	private static bool W()
	{
		Package current;
		try
		{
			current = Package.Current;
			o(current.Id.FamilyName);
		}
		catch
		{
			return false;
		}
		try
		{
			PackageVersion version = current.Id.Version;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(version.Major);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			defaultInterpolatedStringHandler.AppendFormatted(version.Minor);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			defaultInterpolatedStringHandler.AppendFormatted(version.Build);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			defaultInterpolatedStringHandler.AppendFormatted(version.Revision);
			v(defaultInterpolatedStringHandler.ToStringAndClear());
			o(current.SignatureKind == PackageSignatureKind.Store);
			v(true);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCn() + ex.Message);
		}
		return true;
	}
}
internal sealed class Zd : IEquatable<Zd>
{
	[CompilerGenerated]
	private  int vrN;

	[CompilerGenerated]
	private  string vrl;

	[CompilerGenerated]
	private  bool vrC;

	[CompilerGenerated]
	private  bool vrM;

	public static readonly Zd vrD = new Zd(0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	[CompilerGenerated]
	private Type QUh
	{
		[CompilerGenerated]
		get
		{
			return typeof(Zd);
		}
	}

	public Zd(int P_0, string P_1, bool P_2 = false, bool P_3 = true)
	{
		vrN = P_0;
		vrl = P_1;
		vrC = P_2;
		vrM = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return vrN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vrN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vrl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vrl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vrC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vrC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vrM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vrM = P_0;
	}

	[SpecialName]
	public bool W()
	{
		return R().Length == 0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMT());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aj());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fZ());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMq());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UX());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMi());
		P_0.Append(W().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Zd? P_0, Zd? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Zd? P_0, Zd? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QUh) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vrN)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vrl)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vrC)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vrM);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Zd);
	}

	[CompilerGenerated]
	public bool Equals(Zd? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QUh == P_0.QUh && EqualityComparer<int>.Default.Equals(vrN, P_0.vrN) && EqualityComparer<string>.Default.Equals(vrl, P_0.vrl) && EqualityComparer<bool>.Default.Equals(vrC, P_0.vrC))
			{
				return EqualityComparer<bool>.Default.Equals(vrM, P_0.vrM);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Zd k()
	{
		return new Zd(this);
	}

	[CompilerGenerated]
	private Zd(Zd P_0)
	{
		vrN = P_0.vrN;
		vrl = P_0.vrl;
		vrC = P_0.vrC;
		vrM = P_0.vrM;
	}

	[CompilerGenerated]
	public void o(out int P_0, out string P_1, out bool P_2, out bool P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
