using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel;
using NotchPixel.Core.Widgets;
using Q;
using o;
using v;

namespace W;

public sealed class WU : IEquatable<WU>
{
	[CompilerGenerated]
	private  string sd;

	[CompilerGenerated]
	private  string sO;

	[CompilerGenerated]
	private  string sH;

	[CompilerGenerated]
	private Type Qdy
	{
		[CompilerGenerated]
		get
		{
			return typeof(WU);
		}
	}

	public WU(string P_0, string P_1, string P_2 = "")
	{
		sd = P_0;
		sO = P_1;
		sH = P_2;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return sd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		sd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return sO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		sO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return sH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		sH = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NY());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NL());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ny());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
		P_0.Append((object?)Q());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WU? P_0, WU? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WU? P_0, WU? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(Qdy) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sd)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sO)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sH);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WU);
	}

	[CompilerGenerated]
	public bool Equals(WU? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdy == P_0.Qdy && EqualityComparer<string>.Default.Equals(sd, P_0.sd) && EqualityComparer<string>.Default.Equals(sO, P_0.sO))
			{
				return EqualityComparer<string>.Default.Equals(sH, P_0.sH);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WU E()
	{
		return new WU(this);
	}

	[CompilerGenerated]
	private WU(WU P_0)
	{
		sd = P_0.sd;
		sO = P_0.sO;
		sH = P_0.sH;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}
[JsonSourceGenerationOptions(WriteIndented = true, UseStringEnumConverter = true)]
[JsonSerializable(typeof(WI))]
[JsonSerializable(typeof(WO))]
[JsonSerializable(typeof(WH))]
[JsonSerializable(typeof(WU))]
[JsonSerializable(typeof(P))]
[JsonSerializable(typeof(vF))]
[JsonSerializable(typeof(WS))]
[JsonSerializable(typeof(Wh))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class Wu : JsonSerializerContext, IJsonTypeInfoResolver
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<JsonParameterInfoValues[]> RBA;

		public static Func<JsonParameterInfoValues[]> RBd;

		public static Func<JsonParameterInfoValues[]> RBO;

		public static Func<JsonParameterInfoValues[]> RBH;

		public static Func<JsonParameterInfoValues[]> RBU;

		public static Func<JsonParameterInfoValues[]> RBc;

		public static Func<JsonParameterInfoValues[]> RBh;

		public static Func<JsonParameterInfoValues[]> RBI;

		public static Func<JsonParameterInfoValues[]> RBu;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RBS = new v();

		public static Func<object[], WO> RBK;

		public static Func<ICustomAttributeProvider> RBV;

		public static Func<object, string?> RBs;

		public static Action<object, string?> RBY;

		public static Func<ICustomAttributeProvider> RBL;

		public static Func<object, AppBehaviour> RBy;

		public static Action<object, AppBehaviour> RBr;

		public static Func<ICustomAttributeProvider> RBT;

		public static Func<object[], QE> RBq;

		public static Func<ICustomAttributeProvider> RBi;

		public static Func<object, string?> RBb;

		public static Action<object, string?> RBj;

		public static Func<ICustomAttributeProvider> RBn;

		public static Func<object, string?> RBJ;

		public static Action<object, string?> RBm;

		public static Func<ICustomAttributeProvider> RBz;

		public static Func<object, string?> RBG;

		public static Action<object, string?> RBP;

		public static Func<ICustomAttributeProvider> RXo;

		public static Func<object, bool> RXv;

		public static Action<object, bool> RXR;

		public static Func<ICustomAttributeProvider> RXQ;

		public static Func<object, bool> RXE;

		public static Action<object, bool> RXW;

		public static Func<ICustomAttributeProvider> RXk;

		public static Func<object[], Qt> RXB;

		public static Func<ICustomAttributeProvider> RXX;

		public static Func<object, string?> RXZ;

		public static Action<object, string?> RXN;

		public static Func<ICustomAttributeProvider> RXl;

		public static Func<object, string?> RXC;

		public static Action<object, string?> RXM;

		public static Func<ICustomAttributeProvider> RXD;

		public static Func<object[], P> RXF;

		public static Func<ICustomAttributeProvider> RXx;

		public static Func<object, string?> RXp;

		public static Action<object, string?> RXg;

		public static Func<ICustomAttributeProvider> RXa;

		public static Func<object, string?> RXe;

		public static Action<object, string?> RXt;

		public static Func<ICustomAttributeProvider> RXw;

		public static Func<object, DateTimeOffset> RXf;

		public static Action<object, DateTimeOffset> RXA;

		public static Func<ICustomAttributeProvider> RXd;

		public static Func<object, ReminderRepeat> RXO;

		public static Action<object, ReminderRepeat> RXH;

		public static Func<ICustomAttributeProvider> RXU;

		public static Func<object[], vF> RXc;

		public static Func<ICustomAttributeProvider> RXh;

		public static Func<object, string?> RXI;

		public static Action<object, string?> RXu;

		public static Func<ICustomAttributeProvider> RXS;

		public static Func<object, string?> RXK;

		public static Action<object, string?> RXV;

		public static Func<ICustomAttributeProvider> RXs;

		public static Func<object, bool> RXY;

		public static Action<object, bool> RXL;

		public static Func<ICustomAttributeProvider> RXy;

		public static Func<object[], WS> RXr;

		public static Func<ICustomAttributeProvider> RXT;

		public static Func<object, string?> RXq;

		public static Action<object, string?> RXi;

		public static Func<ICustomAttributeProvider> RXb;

		public static Func<object, double> RXj;

		public static Action<object, double> RXn;

		public static Func<ICustomAttributeProvider> RXJ;

		public static Func<object, double> RXm;

		public static Action<object, double> RXz;

		public static Func<ICustomAttributeProvider> RXG;

		public static Func<object[], WH> RXP;

		public static Func<ICustomAttributeProvider> RZo;

		public static Func<object, string?> RZv;

		public static Action<object, string?> RZR;

		public static Func<ICustomAttributeProvider> RZQ;

		public static Func<object, string?> RZE;

		public static Action<object, string?> RZW;

		public static Func<ICustomAttributeProvider> RZk;

		public static Func<Wh> RZB;

		public static Func<ICustomAttributeProvider> RZX;

		public static Func<object, int> RZZ;

		public static Action<object, int> RZN;

		public static Func<ICustomAttributeProvider> RZl;

		public static Func<object, DateOnly?> RZC;

		public static Action<object, DateOnly?> RZM;

		public static Func<ICustomAttributeProvider> RZD;

		public static Func<object, int> RZF;

		public static Action<object, int> RZx;

		public static Func<ICustomAttributeProvider> RZp;

		public static Func<object, int> RZg;

		public static Action<object, int> RZa;

		public static Func<ICustomAttributeProvider> RZe;

		public static Func<object, string?> RZt;

		public static Action<object, string?> RZw;

		public static Func<ICustomAttributeProvider> RZf;

		public static Func<object, DateTimeOffset?> RZA;

		public static Action<object, DateTimeOffset?> RZd;

		public static Func<ICustomAttributeProvider> RZO;

		public static Func<object, bool> RZH;

		public static Action<object, bool> RZU;

		public static Func<ICustomAttributeProvider> RZc;

		public static Func<WI> RZh;

		public static Func<ICustomAttributeProvider> RZI;

		public static Func<object, bool> RZu;

		public static Action<object, bool> RZS;

		public static Func<ICustomAttributeProvider> RZK;

		public static Func<object, bool> RZV;

		public static Action<object, bool> RZs;

		public static Func<ICustomAttributeProvider> RZY;

		public static Func<object, bool> RZL;

		public static Action<object, bool> RZy;

		public static Func<ICustomAttributeProvider> RZr;

		public static Func<object, bool> RZT;

		public static Action<object, bool> RZq;

		public static Func<ICustomAttributeProvider> RZi;

		public static Func<object, bool> RZb;

		public static Action<object, bool> RZj;

		public static Func<ICustomAttributeProvider> RZn;

		public static Func<object, bool> RZJ;

		public static Action<object, bool> RZm;

		public static Func<ICustomAttributeProvider> RZz;

		public static Func<object, bool> RZG;

		public static Action<object, bool> RZP;

		public static Func<ICustomAttributeProvider> RNo;

		public static Func<object, bool> RNv;

		public static Action<object, bool> RNR;

		public static Func<ICustomAttributeProvider> RNQ;

		public static Func<object, bool> RNE;

		public static Action<object, bool> RNW;

		public static Func<ICustomAttributeProvider> RNk;

		public static Func<object, bool> RNB;

		public static Action<object, bool> RNX;

		public static Func<ICustomAttributeProvider> RNZ;

		public static Func<object, int> RNN;

		public static Action<object, int> RNl;

		public static Func<ICustomAttributeProvider> RNC;

		public static Func<object, bool> RNM;

		public static Action<object, bool> RND;

		public static Func<ICustomAttributeProvider> RNF;

		public static Func<object, bool> RNx;

		public static Action<object, bool> RNp;

		public static Func<ICustomAttributeProvider> RNg;

		public static Func<object, string?> RNa;

		public static Action<object, string?> RNe;

		public static Func<ICustomAttributeProvider> RNt;

		public static Func<object, bool> RNw;

		public static Action<object, bool> RNf;

		public static Func<ICustomAttributeProvider> RNA;

		public static Func<object, string?> RNd;

		public static Action<object, string?> RNO;

		public static Func<ICustomAttributeProvider> RNH;

		public static Func<object, string?> RNU;

		public static Action<object, string?> RNc;

		public static Func<ICustomAttributeProvider> RNh;

		public static Func<object, int> RNI;

		public static Action<object, int> RNu;

		public static Func<ICustomAttributeProvider> RNS;

		public static Func<object, IslandPosition> RNK;

		public static Action<object, IslandPosition> RNV;

		public static Func<ICustomAttributeProvider> RNs;

		public static Func<object, IslandShape> RNY;

		public static Action<object, IslandShape> RNL;

		public static Func<ICustomAttributeProvider> RNy;

		public static Func<object, int> RNr;

		public static Action<object, int> RNT;

		public static Func<ICustomAttributeProvider> RNq;

		public static Func<object, int> RNi;

		public static Action<object, int> RNb;

		public static Func<ICustomAttributeProvider> RNj;

		public static Func<object, int> RNn;

		public static Action<object, int> RNJ;

		public static Func<ICustomAttributeProvider> RNm;

		public static Func<object, string?> RNz;

		public static Action<object, string?> RNG;

		public static Func<ICustomAttributeProvider> RNP;

		public static Func<object, string?> Rlo;

		public static Action<object, string?> Rlv;

		public static Func<ICustomAttributeProvider> RlR;

		public static Func<object, string?> RlQ;

		public static Action<object, string?> RlE;

		public static Func<ICustomAttributeProvider> RlW;

		public static Func<object, string?> Rlk;

		public static Action<object, string?> RlB;

		public static Func<ICustomAttributeProvider> RlX;

		public static Func<object, string?> RlZ;

		public static Action<object, string?> RlN;

		public static Func<ICustomAttributeProvider> Rll;

		public static Func<object, bool> RlC;

		public static Action<object, bool> RlM;

		public static Func<ICustomAttributeProvider> RlD;

		public static Func<object, bool?> RlF;

		public static Action<object, bool?> Rlx;

		public static Func<ICustomAttributeProvider> Rlp;

		public static Func<object, bool> Rlg;

		public static Action<object, bool> Rla;

		public static Func<ICustomAttributeProvider> Rle;

		public static Func<object, bool> Rlt;

		public static Action<object, bool> Rlw;

		public static Func<ICustomAttributeProvider> Rlf;

		public static Func<object, IReadOnlyList<string>?> RlA;

		public static Action<object, IReadOnlyList<string>?> Rld;

		public static Func<ICustomAttributeProvider> RlO;

		public static Func<object, float> RlH;

		public static Func<ICustomAttributeProvider> RlU;

		public static Func<object, double> Rlc;

		public static Action<object, double> Rlh;

		public static Func<ICustomAttributeProvider> RlI;

		public static Func<object, bool?> Rlu;

		public static Action<object, bool?> RlS;

		public static Func<ICustomAttributeProvider> RlK;

		public static Func<object, bool?> RlV;

		public static Action<object, bool?> Rls;

		public static Func<ICustomAttributeProvider> RlY;

		public static Func<object, bool> RlL;

		public static Action<object, bool> Rly;

		public static Func<ICustomAttributeProvider> Rlr;

		public static Func<object, int> RlT;

		public static Action<object, int> Rlq;

		public static Func<ICustomAttributeProvider> Rli;

		public static Func<object, int> Rlb;

		public static Action<object, int> Rlj;

		public static Func<ICustomAttributeProvider> Rln;

		public static Func<object, float> RlJ;

		public static Func<ICustomAttributeProvider> Rlm;

		public static Func<object, int> Rlz;

		public static Action<object, int> RlG;

		public static Func<ICustomAttributeProvider> RlP;

		public static Func<object, int> RCo;

		public static Func<ICustomAttributeProvider> RCv;

		public static Func<object, bool> RCR;

		public static Action<object, bool> RCQ;

		public static Func<ICustomAttributeProvider> RCE;

		public static Func<object, bool> RCW;

		public static Action<object, bool> RCk;

		public static Func<ICustomAttributeProvider> RCB;

		public static Func<object, bool> RCX;

		public static Action<object, bool> RCZ;

		public static Func<ICustomAttributeProvider> RCN;

		public static Func<object, bool> RCl;

		public static Action<object, bool> RCC;

		public static Func<ICustomAttributeProvider> RCM;

		public static Func<object, bool> RCD;

		public static Action<object, bool> RCF;

		public static Func<ICustomAttributeProvider> RCx;

		public static Func<object, IReadOnlyList<Wc>?> RCp;

		public static Action<object, IReadOnlyList<Wc>?> RCg;

		public static Func<ICustomAttributeProvider> RCa;

		public static Func<object, bool> RCe;

		public static Action<object, bool> RCt;

		public static Func<ICustomAttributeProvider> RCw;

		public static Func<object, IReadOnlyList<string>?> RCf;

		public static Action<object, IReadOnlyList<string>?> RCA;

		public static Func<ICustomAttributeProvider> RCd;

		public static Func<object, string?> RCO;

		public static Action<object, string?> RCH;

		public static Func<ICustomAttributeProvider> RCU;

		public static Func<object, int> RCc;

		public static Action<object, int> RCh;

		public static Func<ICustomAttributeProvider> RCI;

		public static Func<object, bool> RCu;

		public static Action<object, bool> RCS;

		public static Func<ICustomAttributeProvider> RCK;

		public static Func<object, bool> RCV;

		public static Action<object, bool> RCs;

		public static Func<ICustomAttributeProvider> RCY;

		public static Func<object, bool> RCL;

		public static Action<object, bool> RCy;

		public static Func<ICustomAttributeProvider> RCr;

		public static Func<object, bool> RCT;

		public static Action<object, bool> RCq;

		public static Func<ICustomAttributeProvider> RCi;

		public static Func<object, string?> RCb;

		public static Action<object, string?> RCj;

		public static Func<ICustomAttributeProvider> RCn;

		public static Func<object, string?> RCJ;

		public static Action<object, string?> RCm;

		public static Func<ICustomAttributeProvider> RCz;

		public static Func<object, string?> RCG;

		public static Action<object, string?> RCP;

		public static Func<ICustomAttributeProvider> RMo;

		public static Func<object, IReadOnlyList<string>?> RMv;

		public static Action<object, IReadOnlyList<string>?> RMR;

		public static Func<ICustomAttributeProvider> RMQ;

		public static Func<object, string?> RME;

		public static Action<object, string?> RMW;

		public static Func<ICustomAttributeProvider> RMk;

		public static Func<object, string?> RMB;

		public static Action<object, string?> RMX;

		public static Func<ICustomAttributeProvider> RMZ;

		public static Func<object, bool> RMN;

		public static Action<object, bool> RMl;

		public static Func<ICustomAttributeProvider> RMC;

		public static Func<object, bool> RMM;

		public static Action<object, bool> RMD;

		public static Func<ICustomAttributeProvider> RMF;

		public static Func<object, bool> RMx;

		public static Action<object, bool> RMp;

		public static Func<ICustomAttributeProvider> RMg;

		public static Func<object, int> RMa;

		public static Action<object, int> RMe;

		public static Func<ICustomAttributeProvider> RMt;

		public static Func<object, int> RMw;

		public static Action<object, int> RMf;

		public static Func<ICustomAttributeProvider> RMA;

		public static Func<object, bool> RMd;

		public static Action<object, bool> RMO;

		public static Func<ICustomAttributeProvider> RMH;

		public static Func<object, IReadOnlyList<Qt>?> RMU;

		public static Action<object, IReadOnlyList<Qt>?> RMc;

		public static Func<ICustomAttributeProvider> RMh;

		public static Func<object, string?> RMI;

		public static Action<object, string?> RMu;

		public static Func<ICustomAttributeProvider> RMS;

		public static Func<object, string?> RMK;

		public static Action<object, string?> RMV;

		public static Func<ICustomAttributeProvider> RMs;

		public static Func<object, double?> RMY;

		public static Action<object, double?> RML;

		public static Func<ICustomAttributeProvider> RMy;

		public static Func<object, double?> RMr;

		public static Action<object, double?> RMT;

		public static Func<ICustomAttributeProvider> RMq;

		public static Func<object, bool> RMi;

		public static Action<object, bool> RMb;

		public static Func<ICustomAttributeProvider> RMj;

		public static Func<object, string?> RMn;

		public static Action<object, string?> RMJ;

		public static Func<ICustomAttributeProvider> RMm;

		public static Func<object, string?> RMz;

		public static Action<object, string?> RMG;

		public static Func<ICustomAttributeProvider> RMP;

		public static Func<object, bool> RDo;

		public static Action<object, bool> RDv;

		public static Func<ICustomAttributeProvider> RDR;

		public static Func<object, bool> RDQ;

		public static Action<object, bool> RDE;

		public static Func<ICustomAttributeProvider> RDW;

		public static Func<object, bool> RDk;

		public static Action<object, bool> RDB;

		public static Func<ICustomAttributeProvider> RDX;

		public static Func<object, bool> RDZ;

		public static Action<object, bool> RDN;

		public static Func<ICustomAttributeProvider> RDl;

		public static Func<object, IReadOnlyList<string>?> RDC;

		public static Action<object, IReadOnlyList<string>?> RDM;

		public static Func<ICustomAttributeProvider> RDD;

		public static Func<object, bool> RDF;

		public static Action<object, bool> RDx;

		public static Func<ICustomAttributeProvider> RDp;

		public static Func<object, IReadOnlyList<string>?> RDg;

		public static Action<object, IReadOnlyList<string>?> RDa;

		public static Func<ICustomAttributeProvider> RDe;

		public static Func<object, string?> RDt;

		public static Action<object, string?> RDw;

		public static Func<ICustomAttributeProvider> RDf;

		public static Func<object, string?> RDA;

		public static Action<object, string?> RDd;

		public static Func<ICustomAttributeProvider> RDO;

		public static Func<object, string?> RDH;

		public static Action<object, string?> RDU;

		public static Func<ICustomAttributeProvider> RDc;

		public static Func<object, string?> RDh;

		public static Action<object, string?> RDI;

		public static Func<ICustomAttributeProvider> RDu;

		public static Func<object, string?> RDS;

		public static Action<object, string?> RDK;

		public static Func<ICustomAttributeProvider> RDV;

		public static Func<object, string?> RDs;

		public static Action<object, string?> RDY;

		public static Func<ICustomAttributeProvider> RDL;

		public static Func<object, string?> RDy;

		public static Action<object, string?> RDr;

		public static Func<ICustomAttributeProvider> RDT;

		public static Func<object, string?> RDq;

		public static Action<object, string?> RDi;

		public static Func<ICustomAttributeProvider> RDb;

		public static Func<object, string?> RDj;

		public static Action<object, string?> RDn;

		public static Func<ICustomAttributeProvider> RDJ;

		public static Func<object, string?> RDm;

		public static Action<object, string?> RDz;

		public static Func<ICustomAttributeProvider> RDG;

		public static Func<object, string?> RDP;

		public static Action<object, string?> RFo;

		public static Func<ICustomAttributeProvider> RFv;

		public static Func<object, int> RFR;

		public static Action<object, int> RFQ;

		public static Func<ICustomAttributeProvider> RFE;

		public static Func<object, string?> RFW;

		public static Action<object, string?> RFk;

		public static Func<ICustomAttributeProvider> RFB;

		public static Func<object, IReadOnlyList<vF>?> RFX;

		public static Action<object, IReadOnlyList<vF>?> RFZ;

		public static Func<ICustomAttributeProvider> RFN;

		public static Func<object, string?> RFl;

		public static Action<object, string?> RFC;

		public static Func<ICustomAttributeProvider> RFM;

		public static Func<object, IReadOnlyList<WS>?> RFD;

		public static Action<object, IReadOnlyList<WS>?> RFF;

		public static Func<ICustomAttributeProvider> RFx;

		public static Func<object, int> RFp;

		public static Action<object, int> RFg;

		public static Func<ICustomAttributeProvider> RFa;

		public static Func<object, int> RFe;

		public static Action<object, int> RFt;

		public static Func<ICustomAttributeProvider> RFw;

		public static Func<object, IReadOnlyList<WO>?> RFf;

		public static Action<object, IReadOnlyList<WO>?> RFA;

		public static Func<ICustomAttributeProvider> RFd;

		public static Func<object, IReadOnlyList<WH>?> RFO;

		public static Action<object, IReadOnlyList<WH>?> RFH;

		public static Func<ICustomAttributeProvider> RFU;

		public static Func<object, bool> RFc;

		public static Action<object, bool> RFh;

		public static Func<ICustomAttributeProvider> RFI;

		public static Func<object, bool> RFu;

		public static Action<object, bool> RFS;

		public static Func<ICustomAttributeProvider> RFK;

		public static Func<object, bool> RFV;

		public static Action<object, bool> RFs;

		public static Func<ICustomAttributeProvider> RFY;

		public static Func<object, bool> RFL;

		public static Action<object, bool> RFy;

		public static Func<ICustomAttributeProvider> RFr;

		public static Func<object, bool> RFT;

		public static Action<object, bool> RFq;

		public static Func<ICustomAttributeProvider> RFi;

		public static Func<object, bool> RFb;

		public static Action<object, bool> RFj;

		public static Func<ICustomAttributeProvider> RFn;

		public static Func<object, bool> RFJ;

		public static Action<object, bool> RFm;

		public static Func<ICustomAttributeProvider> RFz;

		public static Func<object, bool> RFG;

		public static Action<object, bool> RFP;

		public static Func<ICustomAttributeProvider> Rxo;

		public static Func<object, bool> Rxv;

		public static Action<object, bool> RxR;

		public static Func<ICustomAttributeProvider> RxQ;

		public static Func<object, bool> RxE;

		public static Action<object, bool> RxW;

		public static Func<ICustomAttributeProvider> Rxk;

		public static Func<object, bool> RxB;

		public static Action<object, bool> RxX;

		public static Func<ICustomAttributeProvider> RxZ;

		public static Func<object, string?> RxN;

		public static Action<object, string?> Rxl;

		public static Func<ICustomAttributeProvider> RxC;

		public static Func<ICustomAttributeProvider> RxM;

		public static Func<object, bool> RxD;

		public static Action<object, bool> RxF;

		public static Func<ICustomAttributeProvider> Rxx;

		public static Func<object, bool> Rxp;

		public static Action<object, bool> Rxg;

		public static Func<ICustomAttributeProvider> Rxa;

		public static Func<object, bool> Rxe;

		public static Action<object, bool> Rxt;

		public static Func<ICustomAttributeProvider> Rxw;

		public static Func<object, int> Rxf;

		public static Action<object, int> RxA;

		public static Func<ICustomAttributeProvider> Rxd;

		public static Func<object, bool> RxO;

		public static Action<object, bool> RxH;

		public static Func<ICustomAttributeProvider> RxU;

		public static Func<object, string?> Rxc;

		public static Action<object, string?> Rxh;

		public static Func<ICustomAttributeProvider> RxI;

		public static Func<ICustomAttributeProvider> Rxu;

		public static Func<object, bool> RxS;

		public static Action<object, bool> RxK;

		public static Func<ICustomAttributeProvider> RxV;

		public static Func<object, int> Rxs;

		public static Action<object, int> RxY;

		public static Func<ICustomAttributeProvider> RxL;

		public static Func<object, bool> Rxy;

		public static Action<object, bool> Rxr;

		public static Func<ICustomAttributeProvider> RxT;

		public static Func<object, bool> Rxq;

		public static Action<object, bool> Rxi;

		public static Func<ICustomAttributeProvider> Rxb;

		public static Func<object, bool> Rxj;

		public static Action<object, bool> Rxn;

		public static Func<ICustomAttributeProvider> RxJ;

		public static Func<object, string?> Rxm;

		public static Action<object, string?> Rxz;

		public static Func<ICustomAttributeProvider> RxG;

		public static Func<object, bool> RxP;

		public static Action<object, bool> Rpo;

		public static Func<ICustomAttributeProvider> Rpv;

		public static Func<object, IReadOnlyList<WU>?> RpR;

		public static Action<object, IReadOnlyList<WU>?> RpQ;

		public static Func<ICustomAttributeProvider> RpE;

		public static Func<object, IReadOnlyList<QE>?> RpW;

		public static Action<object, IReadOnlyList<QE>?> Rpk;

		public static Func<ICustomAttributeProvider> RpB;

		public static Func<object, string?> RpX;

		public static Action<object, string?> RpZ;

		public static Func<ICustomAttributeProvider> RpN;

		public static Func<object, IReadOnlyList<P>?> Rpl;

		public static Action<object, IReadOnlyList<P>?> RpC;

		public static Func<ICustomAttributeProvider> RpM;

		public static Func<object, bool> RpD;

		public static Action<object, bool> RpF;

		public static Func<ICustomAttributeProvider> Rpx;

		public static Func<object, bool> Rpp;

		public static Action<object, bool> Rpg;

		public static Func<ICustomAttributeProvider> Rpa;

		public static Func<object, bool> Rpe;

		public static Action<object, bool> Rpt;

		public static Func<ICustomAttributeProvider> Rpw;

		public static Func<object, IReadOnlyList<string>?> Rpf;

		public static Action<object, IReadOnlyList<string>?> RpA;

		public static Func<ICustomAttributeProvider> Rpd;

		public static Func<object, bool> RpO;

		public static Action<object, bool> RpH;

		public static Func<ICustomAttributeProvider> RpU;

		public static Func<object, bool> Rpc;

		public static Action<object, bool> Rph;

		public static Func<ICustomAttributeProvider> RpI;

		public static Func<object, IReadOnlyList<string>?> Rpu;

		public static Action<object, IReadOnlyList<string>?> RpS;

		public static Func<ICustomAttributeProvider> RpK;

		public static Func<object, string?> RpV;

		public static Action<object, string?> Rps;

		public static Func<ICustomAttributeProvider> RpY;

		public static Func<object, bool> RpL;

		public static Action<object, bool> Rpy;

		public static Func<ICustomAttributeProvider> Rpr;

		public static Func<object, bool> RpT;

		public static Action<object, bool> Rpq;

		public static Func<ICustomAttributeProvider> Rpi;

		public static Func<object, string?> Rpb;

		public static Action<object, string?> Rpj;

		public static Func<ICustomAttributeProvider> Rpn;

		public static Func<object, bool> RpJ;

		public static Action<object, bool> Rpm;

		public static Func<ICustomAttributeProvider> Rpz;

		public static Func<object, bool> RpG;

		public static Action<object, bool> RpP;

		public static Func<ICustomAttributeProvider> Rgo;

		public static Func<object, bool> Rgv;

		public static Action<object, bool> RgR;

		public static Func<ICustomAttributeProvider> RgQ;

		public static Func<object, bool> RgE;

		public static Action<object, bool> RgW;

		public static Func<ICustomAttributeProvider> Rgk;

		public static Func<object, IReadOnlyList<string>?> RgB;

		public static Action<object, IReadOnlyList<string>?> RgX;

		public static Func<ICustomAttributeProvider> RgZ;

		public static Func<object, bool> RgN;

		public static Action<object, bool> Rgl;

		public static Func<ICustomAttributeProvider> RgC;

		public static Func<object, string?> RgM;

		public static Action<object, string?> RgD;

		public static Func<ICustomAttributeProvider> RgF;

		public static Func<object, string?> Rgx;

		public static Action<object, string?> Rgp;

		public static Func<ICustomAttributeProvider> Rgg;

		public static Func<object, bool> Rga;

		public static Action<object, bool> Rge;

		public static Func<ICustomAttributeProvider> Rgt;

		public static Func<object, bool> Rgw;

		public static Action<object, bool> Rgf;

		public static Func<ICustomAttributeProvider> RgA;

		public static Func<object, string?> Rgd;

		public static Action<object, string?> RgO;

		public static Func<ICustomAttributeProvider> RgH;

		public static Func<object, int> RgU;

		public static Action<object, int> Rgc;

		public static Func<ICustomAttributeProvider> Rgh;

		public static Func<object, string?> RgI;

		public static Action<object, string?> Rgu;

		public static Func<ICustomAttributeProvider> RgS;

		public static Func<object, int> RgK;

		public static Action<object, int> RgV;

		public static Func<ICustomAttributeProvider> Rgs;

		public static Func<object, string?> RgY;

		public static Action<object, string?> RgL;

		public static Func<ICustomAttributeProvider> Rgy;

		public static Func<object, Wh?> Rgr;

		public static Action<object, Wh?> RgT;

		public static Func<ICustomAttributeProvider> Rgq;

		public static Func<object[], Wc> Rgi;

		public static Func<ICustomAttributeProvider> Rgb;

		public static Func<object, string?> Rgj;

		public static Action<object, string?> Rgn;

		public static Func<ICustomAttributeProvider> RgJ;

		public static Func<object, string?> Rgm;

		public static Action<object, string?> Rgz;

		public static Func<ICustomAttributeProvider> RgG;

		public static Func<object, string?> RgP;

		public static Action<object, string?> Rao;

		public static Func<ICustomAttributeProvider> Rav;

		public static Func<object[], WU> RaR;

		public static Func<ICustomAttributeProvider> RaQ;

		public static Func<object, string?> RaE;

		public static Action<object, string?> RaW;

		public static Func<ICustomAttributeProvider> Rak;

		public static Func<object, string?> RaB;

		public static Action<object, string?> RaX;

		public static Func<ICustomAttributeProvider> RaZ;

		public static Func<object, string?> RaN;

		public static Action<object, string?> Ral;

		public static Func<ICustomAttributeProvider> RaC;

		internal WO o(object[] P_0)
		{
			return new WO((string)P_0[0], (AppBehaviour)P_0[1]);
		}

		internal ICustomAttributeProvider o()
		{
			return typeof(WO).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
			{
				typeof(string),
				typeof(AppBehaviour)
			}, null);
		}

		internal string? o(object P_0)
		{
			return ((WO)P_0).v();
		}

		internal void o(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider v__dup101985()
		{
			return typeof(WO).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal AppBehaviour v__dup101986(object P_0)
		{
			return ((WO)P_0).R();
		}

		internal void o(object P_0, AppBehaviour P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider R()
		{
			return typeof(WO).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(AppBehaviour), Array.Empty<Type>(), null);
		}

		internal QE v__dup101987(object[] P_0)
		{
			return new QE((string)P_0[0], (string)P_0[1], (string)P_0[2], (bool)P_0[3], (bool)P_0[4]);
		}

		internal ICustomAttributeProvider Q()
		{
			return typeof(QE).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[5]
			{
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(bool),
				typeof(bool)
			}, null);
		}

		internal string? R(object P_0)
		{
			return ((QE)P_0).v();
		}

		internal void v__dup101988(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider E()
		{
			return typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Q(object P_0)
		{
			return ((QE)P_0).R();
		}

		internal void R(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider W()
		{
			return typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? E(object P_0)
		{
			return ((QE)P_0).Q();
		}

		internal void Q(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider k()
		{
			return typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool W(object P_0)
		{
			return ((QE)P_0).E();
		}

		internal void o(object P_0, bool P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider B()
		{
			return typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fa(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool k(object P_0)
		{
			return ((QE)P_0).W();
		}

		internal void v__dup101989(object P_0, bool P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider X()
		{
			return typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fe(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal Qt R(object[] P_0)
		{
			return new Qt((string)P_0[0], (string)P_0[1]);
		}

		internal ICustomAttributeProvider Z()
		{
			return typeof(Qt).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
			{
				typeof(string),
				typeof(string)
			}, null);
		}

		internal string? B(object P_0)
		{
			return ((Qt)P_0).v();
		}

		internal void E(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider N()
		{
			return typeof(Qt).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? X(object P_0)
		{
			return ((Qt)P_0).R();
		}

		internal void W(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider l()
		{
			return typeof(Qt).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal P Q(object[] P_0)
		{
			return new P((string)P_0[0], (string)P_0[1], (DateTimeOffset)P_0[2], (ReminderRepeat)P_0[3]);
		}

		internal ICustomAttributeProvider C()
		{
			return typeof(P).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[4]
			{
				typeof(string),
				typeof(string),
				typeof(DateTimeOffset),
				typeof(ReminderRepeat)
			}, null);
		}

		internal string? Z(object P_0)
		{
			return ((P)P_0).v();
		}

		internal void k(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider M()
		{
			return typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? N(object P_0)
		{
			return ((P)P_0).R();
		}

		internal void B(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider D()
		{
			return typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal DateTimeOffset l(object P_0)
		{
			return ((P)P_0).Q();
		}

		internal void o(object P_0, DateTimeOffset P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider F()
		{
			return typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset), Array.Empty<Type>(), null);
		}

		internal ReminderRepeat C(object P_0)
		{
			return ((P)P_0).E();
		}

		internal void o(object P_0, ReminderRepeat P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider x()
		{
			return typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ff(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ReminderRepeat), Array.Empty<Type>(), null);
		}

		internal vF E(object[] P_0)
		{
			return new vF((string)P_0[0], (string)P_0[1], (bool)P_0[2]);
		}

		internal ICustomAttributeProvider p()
		{
			return typeof(vF).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
			{
				typeof(string),
				typeof(string),
				typeof(bool)
			}, null);
		}

		internal string? M(object P_0)
		{
			return ((vF)P_0).v();
		}

		internal void X(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider g()
		{
			return typeof(vF).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? D(object P_0)
		{
			return ((vF)P_0).R();
		}

		internal void Z(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider a()
		{
			return typeof(vF).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool F(object P_0)
		{
			return ((vF)P_0).Q();
		}

		internal void R(object P_0, bool P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider e()
		{
			return typeof(vF).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal WS W(object[] P_0)
		{
			return new WS((string)P_0[0], (double)P_0[1], (double)P_0[2]);
		}

		internal ICustomAttributeProvider t()
		{
			return typeof(WS).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
			{
				typeof(string),
				typeof(double),
				typeof(double)
			}, null);
		}

		internal string? x(object P_0)
		{
			return ((WS)P_0).v();
		}

		internal void N(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider w()
		{
			return typeof(WS).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal double p(object P_0)
		{
			return ((WS)P_0).R();
		}

		internal void o(object P_0, double P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider f()
		{
			return typeof(WS).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null);
		}

		internal double g(object P_0)
		{
			return ((WS)P_0).Q();
		}

		internal void v__dup101990(object P_0, double P_1)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider A()
		{
			return typeof(WS).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null);
		}

		internal WH k(object[] P_0)
		{
			return new WH((string)P_0[0], (string)P_0[1]);
		}

		internal ICustomAttributeProvider d()
		{
			return typeof(WH).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
			{
				typeof(string),
				typeof(string)
			}, null);
		}

		internal string? a(object P_0)
		{
			return ((WH)P_0).v();
		}

		internal void l(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider O()
		{
			return typeof(WH).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? e(object P_0)
		{
			return ((WH)P_0).R();
		}

		internal void C(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider H()
		{
			return typeof(WH).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal Wh U()
		{
			return new Wh();
		}

		internal ICustomAttributeProvider c()
		{
			return typeof(Wh).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null);
		}

		internal int t(object P_0)
		{
			return ((Wh)P_0).v();
		}

		internal void o(object P_0, int P_1)
		{
			((Wh)P_0).o(P_1);
		}

		internal ICustomAttributeProvider h()
		{
			return typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal DateOnly? w(object P_0)
		{
			return ((Wh)P_0).R();
		}

		internal void o(object P_0, DateOnly? P_1)
		{
			((Wh)P_0).o(P_1);
		}

		internal ICustomAttributeProvider I()
		{
			return typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fh(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateOnly?), Array.Empty<Type>(), null);
		}

		internal int f(object P_0)
		{
			return ((Wh)P_0).Q();
		}

		internal void v__dup101991(object P_0, int P_1)
		{
			((Wh)P_0).v(P_1);
		}

		internal ICustomAttributeProvider u()
		{
			return typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal int A(object P_0)
		{
			return ((Wh)P_0).E();
		}

		internal void R(object P_0, int P_1)
		{
			((Wh)P_0).R(P_1);
		}

		internal ICustomAttributeProvider S()
		{
			return typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal string? d(object P_0)
		{
			return ((Wh)P_0).W();
		}

		internal void M(object P_0, string? value)
		{
			((Wh)P_0).o(value);
		}

		internal ICustomAttributeProvider K()
		{
			return typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal DateTimeOffset? O(object P_0)
		{
			return ((Wh)P_0).k();
		}

		internal void o(object P_0, DateTimeOffset? P_1)
		{
			((Wh)P_0).o(P_1);
		}

		internal ICustomAttributeProvider V()
		{
			return typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null);
		}

		internal bool H(object P_0)
		{
			return ((Wh)P_0).B();
		}

		internal void Q(object P_0, bool P_1)
		{
			((Wh)P_0).o(P_1);
		}

		internal ICustomAttributeProvider s()
		{
			return typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal WI Y()
		{
			return new WI();
		}

		internal ICustomAttributeProvider L()
		{
			return typeof(WI).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null);
		}

		internal bool U(object P_0)
		{
			return ((WI)P_0).R__dup100298();
		}

		internal void E(object P_0, bool P_1)
		{
			((WI)P_0).o__dup100304(P_1);
		}

		internal ICustomAttributeProvider y()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fs(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool c(object P_0)
		{
			return ((WI)P_0).Q();
		}

		internal void W(object P_0, bool P_1)
		{
			((WI)P_0).v__dup100293(P_1);
		}

		internal ICustomAttributeProvider r()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool h(object P_0)
		{
			return ((WI)P_0).E();
		}

		internal void k(object P_0, bool P_1)
		{
			((WI)P_0).R__dup100299(P_1);
		}

		internal ICustomAttributeProvider T()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool I(object P_0)
		{
			return ((WI)P_0).W();
		}

		internal void B(object P_0, bool P_1)
		{
			((WI)P_0).Q(P_1);
		}

		internal ICustomAttributeProvider q()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fy(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool u(object P_0)
		{
			return ((WI)P_0).k();
		}

		internal void X(object P_0, bool P_1)
		{
			((WI)P_0).E(P_1);
		}

		internal ICustomAttributeProvider i()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool S(object P_0)
		{
			return ((WI)P_0).B();
		}

		internal void Z(object P_0, bool P_1)
		{
			((WI)P_0).W(P_1);
		}

		internal ICustomAttributeProvider b()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool K(object P_0)
		{
			return ((WI)P_0).X();
		}

		internal void N(object P_0, bool P_1)
		{
			((WI)P_0).k(P_1);
		}

		internal ICustomAttributeProvider j()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool V(object P_0)
		{
			return ((WI)P_0).Z();
		}

		internal void l(object P_0, bool P_1)
		{
			((WI)P_0).B(P_1);
		}

		internal ICustomAttributeProvider n()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool s(object P_0)
		{
			return ((WI)P_0).N();
		}

		internal void C(object P_0, bool P_1)
		{
			((WI)P_0).X(P_1);
		}

		internal ICustomAttributeProvider J()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Y(object P_0)
		{
			return ((WI)P_0).l();
		}

		internal void M(object P_0, bool P_1)
		{
			((WI)P_0).Z(P_1);
		}

		internal ICustomAttributeProvider m()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal int L(object P_0)
		{
			return ((WI)P_0).C();
		}

		internal void Q(object P_0, int P_1)
		{
			((WI)P_0).o__dup100305(P_1);
		}

		internal ICustomAttributeProvider z()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fn(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal bool y(object P_0)
		{
			return ((WI)P_0).M();
		}

		internal void D(object P_0, bool P_1)
		{
			((WI)P_0).N(P_1);
		}

		internal ICustomAttributeProvider G()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FJ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool r(object P_0)
		{
			return ((WI)P_0).D();
		}

		internal void F(object P_0, bool P_1)
		{
			((WI)P_0).l(P_1);
		}

		internal ICustomAttributeProvider P()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fm(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? T(object P_0)
		{
			return ((WI)P_0).F();
		}

		internal void D(object P_0, string? value)
		{
			((WI)P_0).o__dup100306(value);
		}

		internal ICustomAttributeProvider vo()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fz(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool q(object P_0)
		{
			return ((WI)P_0).x();
		}

		internal void x(object P_0, bool P_1)
		{
			((WI)P_0).C(P_1);
		}

		internal ICustomAttributeProvider vv()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FG(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? i(object P_0)
		{
			return ((WI)P_0).p();
		}

		internal void F(object P_0, string? value)
		{
			((WI)P_0).v__dup100294(value);
		}

		internal ICustomAttributeProvider vR()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FP(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? b(object P_0)
		{
			return ((WI)P_0).g();
		}

		internal void x(object P_0, string? value)
		{
			((WI)P_0).R__dup100300(value);
		}

		internal ICustomAttributeProvider vQ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xo(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal int j(object P_0)
		{
			return ((WI)P_0).a();
		}

		internal void E(object P_0, int P_1)
		{
			((WI)P_0).v__dup100295(P_1);
		}

		internal ICustomAttributeProvider vE()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xv(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal IslandPosition n(object P_0)
		{
			return ((WI)P_0).e();
		}

		internal void o(object P_0, IslandPosition P_1)
		{
			((WI)P_0).o__dup100307(P_1);
		}

		internal ICustomAttributeProvider vW()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IslandPosition), Array.Empty<Type>(), null);
		}

		internal IslandShape J(object P_0)
		{
			return ((WI)P_0).t();
		}

		internal void o(object P_0, IslandShape P_1)
		{
			((WI)P_0).o__dup100308(P_1);
		}

		internal ICustomAttributeProvider vk()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IslandShape), Array.Empty<Type>(), null);
		}

		internal int m(object P_0)
		{
			return ((WI)P_0).w();
		}

		internal void W(object P_0, int P_1)
		{
			((WI)P_0).R__dup100301(P_1);
		}

		internal ICustomAttributeProvider vB()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal int z(object P_0)
		{
			return ((WI)P_0).f();
		}

		internal void k(object P_0, int P_1)
		{
			((WI)P_0).Q(P_1);
		}

		internal ICustomAttributeProvider vX()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal int G(object P_0)
		{
			return ((WI)P_0).A();
		}

		internal void B(object P_0, int P_1)
		{
			((WI)P_0).E(P_1);
		}

		internal ICustomAttributeProvider vZ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal string? P(object P_0)
		{
			return ((WI)P_0).d();
		}

		internal void p(object P_0, string? value)
		{
			((WI)P_0).Q(value);
		}

		internal ICustomAttributeProvider vN()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vo(object P_0)
		{
			return ((WI)P_0).O();
		}

		internal void g(object P_0, string? value)
		{
			((WI)P_0).E(value);
		}

		internal ICustomAttributeProvider vl()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xX(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vv(object P_0)
		{
			return ((WI)P_0).H();
		}

		internal void a(object P_0, string? value)
		{
			((WI)P_0).W(value);
		}

		internal ICustomAttributeProvider vC()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xZ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vR(object P_0)
		{
			return ((WI)P_0).U();
		}

		internal void e(object P_0, string? value)
		{
			((WI)P_0).k(value);
		}

		internal ICustomAttributeProvider vM()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xN(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vQ(object P_0)
		{
			return ((WI)P_0).c();
		}

		internal void t(object P_0, string? value)
		{
			((WI)P_0).B(value);
		}

		internal ICustomAttributeProvider vD()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xl(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool vE(object P_0)
		{
			return ((WI)P_0).h();
		}

		internal void p(object P_0, bool P_1)
		{
			((WI)P_0).M(P_1);
		}

		internal ICustomAttributeProvider vF()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xC(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool? vW(object P_0)
		{
			return ((WI)P_0).I();
		}

		internal void o(object P_0, bool? P_1)
		{
			((WI)P_0).o__dup100309(P_1);
		}

		internal ICustomAttributeProvider vx()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xM(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null);
		}

		internal bool vk(object P_0)
		{
			return ((WI)P_0).u();
		}

		internal void g(object P_0, bool P_1)
		{
			((WI)P_0).D(P_1);
		}

		internal ICustomAttributeProvider vp()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vB(object P_0)
		{
			return ((WI)P_0).S();
		}

		internal void a(object P_0, bool P_1)
		{
			((WI)P_0).F(P_1);
		}

		internal ICustomAttributeProvider vg()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? vX(object P_0)
		{
			return ((WI)P_0).K();
		}

		internal void o(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).o__dup100310(value);
		}

		internal ICustomAttributeProvider va()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal float vZ(object P_0)
		{
			return ((WI)P_0).V();
		}

		internal ICustomAttributeProvider ve()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null);
		}

		internal double vN(object P_0)
		{
			return ((WI)P_0).s();
		}

		internal void R(object P_0, double P_1)
		{
			((WI)P_0).o__dup100311(P_1);
		}

		internal ICustomAttributeProvider vt()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null);
		}

		internal bool? vl(object P_0)
		{
			return ((WI)P_0).Y();
		}

		internal void v__dup101992(object P_0, bool? P_1)
		{
			((WI)P_0).v__dup100296(P_1);
		}

		internal ICustomAttributeProvider vw()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xa(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null);
		}

		internal bool? vC(object P_0)
		{
			return ((WI)P_0).L();
		}

		internal void R(object P_0, bool? P_1)
		{
			((WI)P_0).R__dup100302(P_1);
		}

		internal ICustomAttributeProvider vf()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xe(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null);
		}

		internal bool vM(object P_0)
		{
			return ((WI)P_0).y();
		}

		internal void e(object P_0, bool P_1)
		{
			((WI)P_0).x(P_1);
		}

		internal ICustomAttributeProvider vA()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xt(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal int vD(object P_0)
		{
			return ((WI)P_0).r();
		}

		internal void X(object P_0, int P_1)
		{
			((WI)P_0).W(P_1);
		}

		internal ICustomAttributeProvider vd()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal int vF(object P_0)
		{
			return ((WI)P_0).T();
		}

		internal void Z(object P_0, int P_1)
		{
			((WI)P_0).k(P_1);
		}

		internal ICustomAttributeProvider vO()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xf(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal float vx(object P_0)
		{
			return ((WI)P_0).q();
		}

		internal ICustomAttributeProvider vH()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null);
		}

		internal int vp(object P_0)
		{
			return ((WI)P_0).i();
		}

		internal void N(object P_0, int P_1)
		{
			((WI)P_0).B(P_1);
		}

		internal ICustomAttributeProvider vU()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal int vg(object P_0)
		{
			return ((WI)P_0).b();
		}

		internal ICustomAttributeProvider vc()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal bool va(object P_0)
		{
			return ((WI)P_0).j();
		}

		internal void t(object P_0, bool P_1)
		{
			((WI)P_0).p(P_1);
		}

		internal ICustomAttributeProvider vh()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool ve(object P_0)
		{
			return ((WI)P_0).n();
		}

		internal void w(object P_0, bool P_1)
		{
			((WI)P_0).g(P_1);
		}

		internal ICustomAttributeProvider vI()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vt(object P_0)
		{
			return ((WI)P_0).J();
		}

		internal void f(object P_0, bool P_1)
		{
			((WI)P_0).a(P_1);
		}

		internal ICustomAttributeProvider vu()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vw(object P_0)
		{
			return ((WI)P_0).m();
		}

		internal void A(object P_0, bool P_1)
		{
			((WI)P_0).e(P_1);
		}

		internal ICustomAttributeProvider vS()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xh(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vf(object P_0)
		{
			return ((WI)P_0).z();
		}

		internal void d(object P_0, bool P_1)
		{
			((WI)P_0).t(P_1);
		}

		internal ICustomAttributeProvider vK()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<Wc>? vA(object P_0)
		{
			return ((WI)P_0).Qdi;
		}

		internal void o(object P_0, IReadOnlyList<Wc>? value)
		{
			((WI)P_0).Qdi = value;
		}

		internal ICustomAttributeProvider vV()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<Wc>), Array.Empty<Type>(), null);
		}

		internal bool vd(object P_0)
		{
			return ((WI)P_0).P();
		}

		internal void O(object P_0, bool P_1)
		{
			((WI)P_0).w(P_1);
		}

		internal ICustomAttributeProvider vs()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? vO(object P_0)
		{
			return ((WI)P_0).Qdb;
		}

		internal void v__dup101993(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).Qdb = value;
		}

		internal ICustomAttributeProvider vY()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal string? vH(object P_0)
		{
			return ((WI)P_0).vv();
		}

		internal void w(object P_0, string? value)
		{
			((WI)P_0).X(value);
		}

		internal ICustomAttributeProvider vL()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal int vU(object P_0)
		{
			return ((WI)P_0).vR();
		}

		internal void l(object P_0, int P_1)
		{
			((WI)P_0).X(P_1);
		}

		internal ICustomAttributeProvider vy()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xs(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal bool vc(object P_0)
		{
			return ((WI)P_0).vQ();
		}

		internal void H(object P_0, bool P_1)
		{
			((WI)P_0).f(P_1);
		}

		internal ICustomAttributeProvider vr()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vh(object P_0)
		{
			return ((WI)P_0).vE();
		}

		internal void U(object P_0, bool P_1)
		{
			((WI)P_0).A(P_1);
		}

		internal ICustomAttributeProvider vT()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vI(object P_0)
		{
			return ((WI)P_0).vW();
		}

		internal void c(object P_0, bool P_1)
		{
			((WI)P_0).d(P_1);
		}

		internal ICustomAttributeProvider vq()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xy(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vu(object P_0)
		{
			return ((WI)P_0).vk();
		}

		internal void h(object P_0, bool P_1)
		{
			((WI)P_0).O(P_1);
		}

		internal ICustomAttributeProvider vi()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? vS(object P_0)
		{
			return ((WI)P_0).vB();
		}

		internal void f(object P_0, string? value)
		{
			((WI)P_0).Z(value);
		}

		internal ICustomAttributeProvider vb()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vK(object P_0)
		{
			return ((WI)P_0).vX();
		}

		internal void A(object P_0, string? value)
		{
			((WI)P_0).N(value);
		}

		internal ICustomAttributeProvider vj()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vV(object P_0)
		{
			return ((WI)P_0).vZ();
		}

		internal void d(object P_0, string? value)
		{
			((WI)P_0).l(value);
		}

		internal ICustomAttributeProvider vn()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? vs(object P_0)
		{
			return ((WI)P_0).vN();
		}

		internal void R(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).R__dup100303(value);
		}

		internal ICustomAttributeProvider vJ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal string? vY(object P_0)
		{
			return ((WI)P_0).vl();
		}

		internal void O(object P_0, string? value)
		{
			((WI)P_0).C(value);
		}

		internal ICustomAttributeProvider vm()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vL(object P_0)
		{
			return ((WI)P_0).vC();
		}

		internal void H(object P_0, string? value)
		{
			((WI)P_0).M(value);
		}

		internal ICustomAttributeProvider vz()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xn(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool vy(object P_0)
		{
			return ((WI)P_0).vM();
		}

		internal void I(object P_0, bool P_1)
		{
			((WI)P_0).H(P_1);
		}

		internal ICustomAttributeProvider vG()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xJ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vr(object P_0)
		{
			return ((WI)P_0).vD();
		}

		internal void u(object P_0, bool P_1)
		{
			((WI)P_0).U(P_1);
		}

		internal ICustomAttributeProvider vP()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xm(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool vT(object P_0)
		{
			return ((WI)P_0).vF();
		}

		internal void S(object P_0, bool P_1)
		{
			((WI)P_0).c(P_1);
		}

		internal ICustomAttributeProvider Ro()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xz(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal int vq(object P_0)
		{
			return ((WI)P_0).vx();
		}

		internal void C(object P_0, int P_1)
		{
			((WI)P_0).Z(P_1);
		}

		internal ICustomAttributeProvider Rv()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xG(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal int vi(object P_0)
		{
			return ((WI)P_0).vp();
		}

		internal void M(object P_0, int P_1)
		{
			((WI)P_0).N(P_1);
		}

		internal ICustomAttributeProvider RR()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xP(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal bool vb(object P_0)
		{
			return ((WI)P_0).vg();
		}

		internal void K(object P_0, bool P_1)
		{
			((WI)P_0).h(P_1);
		}

		internal ICustomAttributeProvider RQ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.po(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<Qt>? vj(object P_0)
		{
			return ((WI)P_0).va();
		}

		internal void o(object P_0, IReadOnlyList<Qt>? value)
		{
			((WI)P_0).o__dup100312(value);
		}

		internal ICustomAttributeProvider RE()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pv(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<Qt>), Array.Empty<Type>(), null);
		}

		internal string? vn(object P_0)
		{
			return ((WI)P_0).ve();
		}

		internal void U(object P_0, string? value)
		{
			((WI)P_0).D(value);
		}

		internal ICustomAttributeProvider RW()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? vJ(object P_0)
		{
			return ((WI)P_0).vt();
		}

		internal void c(object P_0, string? value)
		{
			((WI)P_0).F(value);
		}

		internal ICustomAttributeProvider Rk()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal double? vm(object P_0)
		{
			return ((WI)P_0).vw();
		}

		internal void o(object P_0, double? P_1)
		{
			((WI)P_0).o__dup100313(P_1);
		}

		internal ICustomAttributeProvider RB()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null);
		}

		internal double? vz(object P_0)
		{
			return ((WI)P_0).vf();
		}

		internal void v__dup101994(object P_0, double? P_1)
		{
			((WI)P_0).v__dup100297(P_1);
		}

		internal ICustomAttributeProvider RX()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null);
		}

		internal bool vG(object P_0)
		{
			return ((WI)P_0).vA();
		}

		internal void V(object P_0, bool P_1)
		{
			((WI)P_0).I(P_1);
		}

		internal ICustomAttributeProvider RZ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? vP(object P_0)
		{
			return ((WI)P_0).vd();
		}

		internal void h(object P_0, string? value)
		{
			((WI)P_0).x(value);
		}

		internal ICustomAttributeProvider RN()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Ro(object P_0)
		{
			return ((WI)P_0).vO();
		}

		internal void I(object P_0, string? value)
		{
			((WI)P_0).p(value);
		}

		internal ICustomAttributeProvider Rl()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pX(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool Rv(object P_0)
		{
			return ((WI)P_0).vH();
		}

		internal void s(object P_0, bool P_1)
		{
			((WI)P_0).u(P_1);
		}

		internal ICustomAttributeProvider RC()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pZ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RR(object P_0)
		{
			return ((WI)P_0).vU();
		}

		internal void Y(object P_0, bool P_1)
		{
			((WI)P_0).S(P_1);
		}

		internal ICustomAttributeProvider RM()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pN(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RQ(object P_0)
		{
			return ((WI)P_0).vc();
		}

		internal void L(object P_0, bool P_1)
		{
			((WI)P_0).K(P_1);
		}

		internal ICustomAttributeProvider RD()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pl(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RE(object P_0)
		{
			return ((WI)P_0).vh();
		}

		internal void y(object P_0, bool P_1)
		{
			((WI)P_0).V(P_1);
		}

		internal ICustomAttributeProvider RF()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pC(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? RW(object P_0)
		{
			return ((WI)P_0).Qdj;
		}

		internal void Q(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).Qdj = value;
		}

		internal ICustomAttributeProvider Rx()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pM(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal bool Rk(object P_0)
		{
			return ((WI)P_0).vu();
		}

		internal void r(object P_0, bool P_1)
		{
			((WI)P_0).s(P_1);
		}

		internal ICustomAttributeProvider Rp()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? RB(object P_0)
		{
			return ((WI)P_0).vS();
		}

		internal void E(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).E(value);
		}

		internal ICustomAttributeProvider Rg()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal string? RX(object P_0)
		{
			return ((WI)P_0).vV();
		}

		internal void u(object P_0, string? value)
		{
			((WI)P_0).g(value);
		}

		internal ICustomAttributeProvider Ra()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.px(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? RZ(object P_0)
		{
			return ((WI)P_0).vs();
		}

		internal void S(object P_0, string? value)
		{
			((WI)P_0).a(value);
		}

		internal ICustomAttributeProvider Re()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? RN(object P_0)
		{
			return ((WI)P_0).vY();
		}

		internal void K(object P_0, string? value)
		{
			((WI)P_0).e(value);
		}

		internal ICustomAttributeProvider Rt()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Rl(object P_0)
		{
			return ((WI)P_0).vL();
		}

		internal void V(object P_0, string? value)
		{
			((WI)P_0).t(value);
		}

		internal ICustomAttributeProvider Rw()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pa(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? RC(object P_0)
		{
			return ((WI)P_0).vy();
		}

		internal void s(object P_0, string? value)
		{
			((WI)P_0).w(value);
		}

		internal ICustomAttributeProvider Rf()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pe(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? RM(object P_0)
		{
			return ((WI)P_0).vr();
		}

		internal void Y(object P_0, string? value)
		{
			((WI)P_0).f(value);
		}

		internal ICustomAttributeProvider RA()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pt(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? RD(object P_0)
		{
			return ((WI)P_0).vT();
		}

		internal void L(object P_0, string? value)
		{
			((WI)P_0).A(value);
		}

		internal ICustomAttributeProvider Rd()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? RF(object P_0)
		{
			return ((WI)P_0).vq();
		}

		internal void y(object P_0, string? value)
		{
			((WI)P_0).d(value);
		}

		internal ICustomAttributeProvider RO()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pf(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Rx(object P_0)
		{
			return ((WI)P_0).vi();
		}

		internal void r(object P_0, string? value)
		{
			((WI)P_0).O(value);
		}

		internal ICustomAttributeProvider RH()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Rp(object P_0)
		{
			return ((WI)P_0).vb();
		}

		internal void T(object P_0, string? value)
		{
			((WI)P_0).H(value);
		}

		internal ICustomAttributeProvider RU()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Rg(object P_0)
		{
			return ((WI)P_0).vj();
		}

		internal void q(object P_0, string? value)
		{
			((WI)P_0).U(value);
		}

		internal ICustomAttributeProvider Rc()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal int Ra(object P_0)
		{
			return ((WI)P_0).vn();
		}

		internal void D(object P_0, int P_1)
		{
			((WI)P_0).l(P_1);
		}

		internal ICustomAttributeProvider Rh()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal string? Re(object P_0)
		{
			return ((WI)P_0).vJ();
		}

		internal void i(object P_0, string? value)
		{
			((WI)P_0).c(value);
		}

		internal ICustomAttributeProvider RI()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<vF>? Rt(object P_0)
		{
			return ((WI)P_0).vm();
		}

		internal void o(object P_0, IReadOnlyList<vF>? value)
		{
			((WI)P_0).o__dup100314(value);
		}

		internal ICustomAttributeProvider Ru()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<vF>), Array.Empty<Type>(), null);
		}

		internal string? Rw(object P_0)
		{
			return ((WI)P_0).vz();
		}

		internal void b(object P_0, string? value)
		{
			((WI)P_0).h(value);
		}

		internal ICustomAttributeProvider RS()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ph(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<WS>? Rf(object P_0)
		{
			return ((WI)P_0).vG();
		}

		internal void o(object P_0, IReadOnlyList<WS>? value)
		{
			((WI)P_0).o__dup100315(value);
		}

		internal ICustomAttributeProvider RK()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WS>), Array.Empty<Type>(), null);
		}

		internal int RA(object P_0)
		{
			return ((WI)P_0).vP();
		}

		internal void F(object P_0, int P_1)
		{
			((WI)P_0).C(P_1);
		}

		internal ICustomAttributeProvider RV()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal int Rd(object P_0)
		{
			return ((WI)P_0).Ro();
		}

		internal void x(object P_0, int P_1)
		{
			((WI)P_0).M(P_1);
		}

		internal ICustomAttributeProvider Rs()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<WO>? RO(object P_0)
		{
			return ((WI)P_0).Rv();
		}

		internal void o(object P_0, IReadOnlyList<WO>? value)
		{
			((WI)P_0).o__dup100316(value);
		}

		internal ICustomAttributeProvider RY()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WO>), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<WH>? RH(object P_0)
		{
			return ((WI)P_0).RR();
		}

		internal void o(object P_0, IReadOnlyList<WH>? value)
		{
			((WI)P_0).o__dup100317(value);
		}

		internal ICustomAttributeProvider RL()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WH>), Array.Empty<Type>(), null);
		}

		internal bool RU(object P_0)
		{
			return ((WI)P_0).RQ();
		}

		internal void T(object P_0, bool P_1)
		{
			((WI)P_0).Y(P_1);
		}

		internal ICustomAttributeProvider Ry()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ps(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Rc(object P_0)
		{
			return ((WI)P_0).RE();
		}

		internal void q(object P_0, bool P_1)
		{
			((WI)P_0).L(P_1);
		}

		internal ICustomAttributeProvider Rr()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Rh(object P_0)
		{
			return ((WI)P_0).RW();
		}

		internal void i(object P_0, bool P_1)
		{
			((WI)P_0).y(P_1);
		}

		internal ICustomAttributeProvider RT()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RI(object P_0)
		{
			return ((WI)P_0).Rk();
		}

		internal void b(object P_0, bool P_1)
		{
			((WI)P_0).r(P_1);
		}

		internal ICustomAttributeProvider Rq()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.py(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Ru(object P_0)
		{
			return ((WI)P_0).RB();
		}

		internal void j(object P_0, bool P_1)
		{
			((WI)P_0).T(P_1);
		}

		internal ICustomAttributeProvider Ri()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RS(object P_0)
		{
			return ((WI)P_0).RX();
		}

		internal void n(object P_0, bool P_1)
		{
			((WI)P_0).q(P_1);
		}

		internal ICustomAttributeProvider Rb()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RK(object P_0)
		{
			return ((WI)P_0).RZ();
		}

		internal void J(object P_0, bool P_1)
		{
			((WI)P_0).i(P_1);
		}

		internal ICustomAttributeProvider Rj()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RV(object P_0)
		{
			return ((WI)P_0).RN();
		}

		internal void m(object P_0, bool P_1)
		{
			((WI)P_0).b(P_1);
		}

		internal ICustomAttributeProvider Rn()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Rs(object P_0)
		{
			return ((WI)P_0).Rl();
		}

		internal void z(object P_0, bool P_1)
		{
			((WI)P_0).j(P_1);
		}

		internal ICustomAttributeProvider RJ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RY(object P_0)
		{
			return ((WI)P_0).RC();
		}

		internal void G(object P_0, bool P_1)
		{
			((WI)P_0).n(P_1);
		}

		internal ICustomAttributeProvider Rm()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RL(object P_0)
		{
			return ((WI)P_0).RM();
		}

		internal void P(object P_0, bool P_1)
		{
			((WI)P_0).J(P_1);
		}

		internal ICustomAttributeProvider Rz()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pn(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? Ry(object P_0)
		{
			return ((WI)P_0).RD();
		}

		internal void j(object P_0, string? value)
		{
			((WI)P_0).I(value);
		}

		internal ICustomAttributeProvider RG()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pJ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal ICustomAttributeProvider RP()
		{
			return null;
		}

		internal bool Rr(object P_0)
		{
			return ((WI)P_0).Rx();
		}

		internal void vo(object P_0, bool P_1)
		{
			((WI)P_0).m(P_1);
		}

		internal ICustomAttributeProvider Qo()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pz(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RT(object P_0)
		{
			return ((WI)P_0).Rp();
		}

		internal void vv(object P_0, bool P_1)
		{
			((WI)P_0).z(P_1);
		}

		internal ICustomAttributeProvider Qv()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pG(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Rq(object P_0)
		{
			return ((WI)P_0).Rg();
		}

		internal void vR(object P_0, bool P_1)
		{
			((WI)P_0).G(P_1);
		}

		internal ICustomAttributeProvider QR()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pP(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal int Ri(object P_0)
		{
			return ((WI)P_0).Ra();
		}

		internal void p(object P_0, int P_1)
		{
			((WI)P_0).D(P_1);
		}

		internal ICustomAttributeProvider QQ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.go(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal bool Rb(object P_0)
		{
			return ((WI)P_0).Re();
		}

		internal void vQ(object P_0, bool P_1)
		{
			((WI)P_0).P(P_1);
		}

		internal ICustomAttributeProvider QE()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gv(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? Rj(object P_0)
		{
			return ((WI)P_0).Rt();
		}

		internal void n(object P_0, string? value)
		{
			((WI)P_0).u(value);
		}

		internal ICustomAttributeProvider QW()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal ICustomAttributeProvider Qk()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool Rn(object P_0)
		{
			return ((WI)P_0).Rf();
		}

		internal void vE(object P_0, bool P_1)
		{
			((WI)P_0).vo(P_1);
		}

		internal ICustomAttributeProvider QB()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal int RJ(object P_0)
		{
			return ((WI)P_0).RA();
		}

		internal void g(object P_0, int P_1)
		{
			((WI)P_0).F(P_1);
		}

		internal ICustomAttributeProvider QX()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal bool Rm(object P_0)
		{
			return ((WI)P_0).Rd();
		}

		internal void vW(object P_0, bool P_1)
		{
			((WI)P_0).vv(P_1);
		}

		internal ICustomAttributeProvider QZ()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Rz(object P_0)
		{
			return ((WI)P_0).RO();
		}

		internal void vk(object P_0, bool P_1)
		{
			((WI)P_0).vR(P_1);
		}

		internal ICustomAttributeProvider QN()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool RG(object P_0)
		{
			return ((WI)P_0).RH();
		}

		internal void vB(object P_0, bool P_1)
		{
			((WI)P_0).vQ(P_1);
		}

		internal ICustomAttributeProvider Ql()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gX(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? RP(object P_0)
		{
			return ((WI)P_0).RU();
		}

		internal void J(object P_0, string? value)
		{
			((WI)P_0).K(value);
		}

		internal ICustomAttributeProvider QC()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool Qo(object P_0)
		{
			return ((WI)P_0).Rc();
		}

		internal void vX(object P_0, bool P_1)
		{
			((WI)P_0).vE(P_1);
		}

		internal ICustomAttributeProvider QM()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gN(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<WU>? Qv(object P_0)
		{
			return ((WI)P_0).Rh();
		}

		internal void o(object P_0, IReadOnlyList<WU>? value)
		{
			((WI)P_0).o__dup100318(value);
		}

		internal ICustomAttributeProvider QD()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gl(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WU>), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<QE>? QR(object P_0)
		{
			return ((WI)P_0).RI();
		}

		internal void o(object P_0, IReadOnlyList<QE>? value)
		{
			((WI)P_0).o__dup100319(value);
		}

		internal ICustomAttributeProvider QF()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gC(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<QE>), Array.Empty<Type>(), null);
		}

		internal string? QQ(object P_0)
		{
			return ((WI)P_0).Ru();
		}

		internal void m(object P_0, string? value)
		{
			((WI)P_0).V(value);
		}

		internal ICustomAttributeProvider Qx()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gM(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<P>? QE(object P_0)
		{
			return ((WI)P_0).RS();
		}

		internal void o(object P_0, IReadOnlyList<P>? value)
		{
			((WI)P_0).o__dup100320(value);
		}

		internal ICustomAttributeProvider Qp()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<P>), Array.Empty<Type>(), null);
		}

		internal bool QW(object P_0)
		{
			return ((WI)P_0).RK();
		}

		internal void vZ(object P_0, bool P_1)
		{
			((WI)P_0).vW(P_1);
		}

		internal ICustomAttributeProvider Qg()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Qk(object P_0)
		{
			return ((WI)P_0).RV();
		}

		internal void vN(object P_0, bool P_1)
		{
			((WI)P_0).vk(P_1);
		}

		internal ICustomAttributeProvider Qa()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool QB(object P_0)
		{
			return ((WI)P_0).Rs();
		}

		internal void vl(object P_0, bool P_1)
		{
			((WI)P_0).vB(P_1);
		}

		internal ICustomAttributeProvider Qe()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? QX(object P_0)
		{
			return ((WI)P_0).Qdm;
		}

		internal void W(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).Qdm = value;
		}

		internal ICustomAttributeProvider Qt()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal bool QZ(object P_0)
		{
			return ((WI)P_0).RL();
		}

		internal void vC(object P_0, bool P_1)
		{
			((WI)P_0).vX(P_1);
		}

		internal ICustomAttributeProvider Qw()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ga(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool QN(object P_0)
		{
			return ((WI)P_0).Ry();
		}

		internal void vM(object P_0, bool P_1)
		{
			((WI)P_0).vZ(P_1);
		}

		internal ICustomAttributeProvider Qf()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ge(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? Ql(object P_0)
		{
			return ((WI)P_0).Rr();
		}

		internal void k(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).k(value);
		}

		internal ICustomAttributeProvider QA()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gt(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal string? QC(object P_0)
		{
			return ((WI)P_0).RT();
		}

		internal void z(object P_0, string? value)
		{
			((WI)P_0).s(value);
		}

		internal ICustomAttributeProvider Qd()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool QM(object P_0)
		{
			return ((WI)P_0).Rq();
		}

		internal void vD(object P_0, bool P_1)
		{
			((WI)P_0).vN(P_1);
		}

		internal ICustomAttributeProvider QO()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gf(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool QD(object P_0)
		{
			return ((WI)P_0).Ri();
		}

		internal void vF(object P_0, bool P_1)
		{
			((WI)P_0).vl(P_1);
		}

		internal ICustomAttributeProvider QH()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? QF(object P_0)
		{
			return ((WI)P_0).Rb();
		}

		internal void G(object P_0, string? value)
		{
			((WI)P_0).Y(value);
		}

		internal ICustomAttributeProvider QU()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool Qx(object P_0)
		{
			return ((WI)P_0).Rj();
		}

		internal void vx(object P_0, bool P_1)
		{
			((WI)P_0).vC(P_1);
		}

		internal ICustomAttributeProvider Qc()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Qp(object P_0)
		{
			return ((WI)P_0).Rn();
		}

		internal void vp(object P_0, bool P_1)
		{
			((WI)P_0).vM(P_1);
		}

		internal ICustomAttributeProvider Qh()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Qg(object P_0)
		{
			return ((WI)P_0).RJ();
		}

		internal void vg(object P_0, bool P_1)
		{
			((WI)P_0).vD(P_1);
		}

		internal ICustomAttributeProvider QI()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Qa(object P_0)
		{
			return ((WI)P_0).Rm();
		}

		internal void va(object P_0, bool P_1)
		{
			((WI)P_0).vF(P_1);
		}

		internal ICustomAttributeProvider Qu()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<string>? Qe(object P_0)
		{
			return ((WI)P_0).Rz();
		}

		internal void B(object P_0, IReadOnlyList<string>? value)
		{
			((WI)P_0).B(value);
		}

		internal ICustomAttributeProvider QS()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gh(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null);
		}

		internal bool Qt(object P_0)
		{
			return ((WI)P_0).RG();
		}

		internal void ve(object P_0, bool P_1)
		{
			((WI)P_0).vx(P_1);
		}

		internal ICustomAttributeProvider QK()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? Qw(object P_0)
		{
			return ((WI)P_0).RP();
		}

		internal void P(object P_0, string? value)
		{
			((WI)P_0).L(value);
		}

		internal ICustomAttributeProvider QV()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Qf(object P_0)
		{
			return ((WI)P_0).Qo();
		}

		internal void vo(object P_0, string? value)
		{
			((WI)P_0).y(value);
		}

		internal ICustomAttributeProvider Qs()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal bool QA(object P_0)
		{
			return ((WI)P_0).Qv();
		}

		internal void vt(object P_0, bool P_1)
		{
			((WI)P_0).vp(P_1);
		}

		internal ICustomAttributeProvider QY()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal bool Qd(object P_0)
		{
			return ((WI)P_0).QR();
		}

		internal void vw(object P_0, bool P_1)
		{
			((WI)P_0).vg(P_1);
		}

		internal ICustomAttributeProvider QL()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null);
		}

		internal string? QO(object P_0)
		{
			return ((WI)P_0).QQ();
		}

		internal void vv(object P_0, string? value)
		{
			((WI)P_0).r(value);
		}

		internal ICustomAttributeProvider Qy()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gs(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal int QH(object P_0)
		{
			return ((WI)P_0).QE();
		}

		internal void a(object P_0, int P_1)
		{
			((WI)P_0).x(P_1);
		}

		internal ICustomAttributeProvider Qr()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal string? QU(object P_0)
		{
			return ((WI)P_0).QW();
		}

		internal void vR(object P_0, string? value)
		{
			((WI)P_0).T(value);
		}

		internal ICustomAttributeProvider QT()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal int Qc(object P_0)
		{
			return ((WI)P_0).Qk();
		}

		internal void e(object P_0, int P_1)
		{
			((WI)P_0).p(P_1);
		}

		internal ICustomAttributeProvider Qq()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gy(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null);
		}

		internal string? Qh(object P_0)
		{
			return ((WI)P_0).QB();
		}

		internal void vQ(object P_0, string? value)
		{
			((WI)P_0).q(value);
		}

		internal ICustomAttributeProvider Qi()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal Wh? QI(object P_0)
		{
			return ((WI)P_0).QX();
		}

		internal void o(object P_0, Wh? value)
		{
			((WI)P_0).o__dup100321(value);
		}

		internal ICustomAttributeProvider Qb()
		{
			return typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Wh), Array.Empty<Type>(), null);
		}

		internal Wc B(object[] P_0)
		{
			return new Wc((string)P_0[0], (string)P_0[1], (string)P_0[2]);
		}

		internal ICustomAttributeProvider Qj()
		{
			return typeof(Wc).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
			{
				typeof(string),
				typeof(string),
				typeof(string)
			}, null);
		}

		internal string? Qu(object P_0)
		{
			return ((Wc)P_0).v();
		}

		internal void vE(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider Qn()
		{
			return typeof(Wc).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? QS(object P_0)
		{
			return ((Wc)P_0).R();
		}

		internal void vW(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider QJ()
		{
			return typeof(Wc).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? QK(object P_0)
		{
			return ((Wc)P_0).Q();
		}

		internal void vk(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider Qm()
		{
			return typeof(Wc).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal WU X(object[] P_0)
		{
			return new WU((string)P_0[0], (string)P_0[1], (string)P_0[2]);
		}

		internal ICustomAttributeProvider Qz()
		{
			return typeof(WU).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
			{
				typeof(string),
				typeof(string),
				typeof(string)
			}, null);
		}

		internal string? QV(object P_0)
		{
			return ((WU)P_0).v();
		}

		internal void vB(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider QG()
		{
			return typeof(WU).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? Qs(object P_0)
		{
			return ((WU)P_0).R();
		}

		internal void vX(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider QP()
		{
			return typeof(WU).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal string? QY(object P_0)
		{
			return ((WU)P_0).Q();
		}

		internal void vZ(object P_0, string? value)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
		}

		internal ICustomAttributeProvider Eo()
		{
			return typeof(WU).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public JsonSerializerOptions RaM;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return U(RaM);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public JsonSerializerOptions RaD;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return h(RaD);
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public JsonSerializerOptions RaF;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return B__dup101325(RaF);
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public JsonSerializerOptions Rax;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return Z__dup101328(Rax);
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public JsonSerializerOptions Rap;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return l__dup101331(Rap);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public JsonSerializerOptions Rag;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return M(Rag);
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public JsonSerializerOptions Raa;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return x(Raa);
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public JsonSerializerOptions Rae;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return g(Rae);
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public JsonSerializerOptions Rat;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return e(Rat);
		}
	}

	[CompilerGenerated]
	private sealed class l
	{
		public JsonSerializerOptions Raw;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return A(Raw);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public JsonSerializerOptions Raf;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return O(Raf);
		}
	}

	private JsonTypeInfo<bool>? rB;

	private JsonTypeInfo<bool?>? rX;

	private JsonTypeInfo<double>? rZ;

	private JsonTypeInfo<double?>? rN;

	private JsonTypeInfo<float>? rl;

	private JsonTypeInfo<AppBehaviour>? rC;

	private JsonTypeInfo<WO>? rM;

	private JsonTypeInfo<QE>? rD;

	private JsonTypeInfo<Qt>? rF;

	private JsonTypeInfo<P>? rx;

	private JsonTypeInfo<ReminderRepeat>? rp;

	private JsonTypeInfo<vF>? rg;

	private JsonTypeInfo<WS>? ra;

	private JsonTypeInfo<WH>? re;

	private JsonTypeInfo<IslandPosition>? rt;

	private JsonTypeInfo<IslandShape>? rw;

	private JsonTypeInfo<Wh>? rf;

	private JsonTypeInfo<WI>? rA;

	private JsonTypeInfo<Wc>? rd;

	private JsonTypeInfo<WU>? rO;

	private JsonTypeInfo<IReadOnlyList<WO>>? rH;

	private JsonTypeInfo<IReadOnlyList<QE>>? rU;

	private JsonTypeInfo<IReadOnlyList<Qt>>? rc;

	private JsonTypeInfo<IReadOnlyList<P>>? rh;

	private JsonTypeInfo<IReadOnlyList<vF>>? rI;

	private JsonTypeInfo<IReadOnlyList<WS>>? ru;

	private JsonTypeInfo<IReadOnlyList<WH>>? rS;

	private JsonTypeInfo<IReadOnlyList<Wc>>? rK;

	private JsonTypeInfo<IReadOnlyList<WU>>? rV;

	private JsonTypeInfo<IReadOnlyList<string>>? rs;

	private JsonTypeInfo<DateOnly>? rY;

	private JsonTypeInfo<DateOnly?>? rL;

	private JsonTypeInfo<DateTimeOffset>? ry;

	private JsonTypeInfo<DateTimeOffset?>? rr;

	private JsonTypeInfo<int>? rT;

	private JsonTypeInfo<string>? rq;

	private static readonly JsonSerializerOptions ri = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private const BindingFlags rb = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	[CompilerGenerated]
	private static readonly Wu rj = new Wu(new JsonSerializerOptions(ri));

	[CompilerGenerated]
	private readonly JsonSerializerOptions? rn = ri;

	private static readonly JsonEncodedText rJ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FD());

	private static readonly JsonEncodedText rm = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FF());

	private static readonly JsonEncodedText rz = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx());

	private static readonly JsonEncodedText rG = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp());

	private static readonly JsonEncodedText rP = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fg());

	private static readonly JsonEncodedText To = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fa());

	private static readonly JsonEncodedText Tv = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fe());

	private static readonly JsonEncodedText TR = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft());

	private static readonly JsonEncodedText TQ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fw());

	private static readonly JsonEncodedText TE = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ff());

	private static readonly JsonEncodedText TW = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA());

	private static readonly JsonEncodedText Tk = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fd());

	private static readonly JsonEncodedText TB = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());

	private static readonly JsonEncodedText TX = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FO());

	private static readonly JsonEncodedText TZ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FH());

	private static readonly JsonEncodedText TN = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FU());

	private static readonly JsonEncodedText Tl = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fc());

	private static readonly JsonEncodedText TC = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fh());

	private static readonly JsonEncodedText TM = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FI());

	private static readonly JsonEncodedText TD = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fu());

	private static readonly JsonEncodedText TF = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FS());

	private static readonly JsonEncodedText Tx = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FK());

	private static readonly JsonEncodedText Tp = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FV());

	private static readonly JsonEncodedText Tg = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fs());

	private static readonly JsonEncodedText Ta = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FY());

	private static readonly JsonEncodedText Te = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FL());

	private static readonly JsonEncodedText Tt = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fy());

	private static readonly JsonEncodedText Tw = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fr());

	private static readonly JsonEncodedText Tf = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FT());

	private static readonly JsonEncodedText TA = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fq());

	private static readonly JsonEncodedText Td = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fi());

	private static readonly JsonEncodedText TO = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fb());

	private static readonly JsonEncodedText TH = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fj());

	private static readonly JsonEncodedText TU = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fn());

	private static readonly JsonEncodedText Tc = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FJ());

	private static readonly JsonEncodedText Th = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fm());

	private static readonly JsonEncodedText TI = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fz());

	private static readonly JsonEncodedText Tu = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FG());

	private static readonly JsonEncodedText TS = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FP());

	private static readonly JsonEncodedText TK = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xo());

	private static readonly JsonEncodedText TV = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xv());

	private static readonly JsonEncodedText Ts = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xR());

	private static readonly JsonEncodedText TY = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xQ());

	private static readonly JsonEncodedText TL = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xE());

	private static readonly JsonEncodedText Ty = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xW());

	private static readonly JsonEncodedText Tr = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xk());

	private static readonly JsonEncodedText TT = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xB());

	private static readonly JsonEncodedText Tq = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xX());

	private static readonly JsonEncodedText Ti = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xZ());

	private static readonly JsonEncodedText Tb = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xN());

	private static readonly JsonEncodedText Tj = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xl());

	private static readonly JsonEncodedText Tn = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xC());

	private static readonly JsonEncodedText TJ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xM());

	private static readonly JsonEncodedText Tm = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xD());

	private static readonly JsonEncodedText Tz = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xF());

	private static readonly JsonEncodedText TG = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xx());

	private static readonly JsonEncodedText TP = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xp());

	private static readonly JsonEncodedText qo = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xg());

	private static readonly JsonEncodedText qv = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xa());

	private static readonly JsonEncodedText qR = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xe());

	private static readonly JsonEncodedText qQ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xt());

	private static readonly JsonEncodedText qE = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xw());

	private static readonly JsonEncodedText qW = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xf());

	private static readonly JsonEncodedText qk = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xA());

	private static readonly JsonEncodedText qB = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xd());

	private static readonly JsonEncodedText qX = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xO());

	private static readonly JsonEncodedText qZ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xH());

	private static readonly JsonEncodedText qN = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xU());

	private static readonly JsonEncodedText ql = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xc());

	private static readonly JsonEncodedText qC = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xh());

	private static readonly JsonEncodedText qM = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xI());

	private static readonly JsonEncodedText qD = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xu());

	private static readonly JsonEncodedText qF = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xS());

	private static readonly JsonEncodedText qx = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xK());

	private static readonly JsonEncodedText qp = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xV());

	private static readonly JsonEncodedText qg = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xs());

	private static readonly JsonEncodedText qa = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xY());

	private static readonly JsonEncodedText qe = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xL());

	private static readonly JsonEncodedText qt = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xy());

	private static readonly JsonEncodedText qw = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xr());

	private static readonly JsonEncodedText qf = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xT());

	private static readonly JsonEncodedText qA = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xq());

	private static readonly JsonEncodedText qd = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xi());

	private static readonly JsonEncodedText qO = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xb());

	private static readonly JsonEncodedText qH = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xj());

	private static readonly JsonEncodedText qU = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xn());

	private static readonly JsonEncodedText qc = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xJ());

	private static readonly JsonEncodedText qh = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xm());

	private static readonly JsonEncodedText qI = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xz());

	private static readonly JsonEncodedText qu = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xG());

	private static readonly JsonEncodedText qS = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xP());

	private static readonly JsonEncodedText qK = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.po());

	private static readonly JsonEncodedText qV = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pv());

	private static readonly JsonEncodedText qs = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pR());

	private static readonly JsonEncodedText qY = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pQ());

	private static readonly JsonEncodedText qL = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pE());

	private static readonly JsonEncodedText qy = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pW());

	private static readonly JsonEncodedText qr = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pk());

	private static readonly JsonEncodedText qT = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pB());

	private static readonly JsonEncodedText qq = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pX());

	private static readonly JsonEncodedText qi = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pZ());

	private static readonly JsonEncodedText qb = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pN());

	private static readonly JsonEncodedText qj = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pl());

	private static readonly JsonEncodedText qn = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pC());

	private static readonly JsonEncodedText qJ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pM());

	private static readonly JsonEncodedText qm = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pD());

	private static readonly JsonEncodedText qz = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pF());

	private static readonly JsonEncodedText qG = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.px());

	private static readonly JsonEncodedText qP = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pp());

	private static readonly JsonEncodedText io = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pg());

	private static readonly JsonEncodedText iv = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pa());

	private static readonly JsonEncodedText iR = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pe());

	private static readonly JsonEncodedText iQ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pt());

	private static readonly JsonEncodedText iE = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pw());

	private static readonly JsonEncodedText iW = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pf());

	private static readonly JsonEncodedText ik = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pA());

	private static readonly JsonEncodedText iB = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pd());

	private static readonly JsonEncodedText iX = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pO());

	private static readonly JsonEncodedText iZ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pH());

	private static readonly JsonEncodedText iN = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pU());

	private static readonly JsonEncodedText il = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pc());

	private static readonly JsonEncodedText iC = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ph());

	private static readonly JsonEncodedText iM = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pI());

	private static readonly JsonEncodedText iD = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pu());

	private static readonly JsonEncodedText iF = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pS());

	private static readonly JsonEncodedText ix = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pK());

	private static readonly JsonEncodedText ip = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pV());

	private static readonly JsonEncodedText ig = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ps());

	private static readonly JsonEncodedText ia = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pY());

	private static readonly JsonEncodedText ie = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pL());

	private static readonly JsonEncodedText it = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.py());

	private static readonly JsonEncodedText iw = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pr());

	private static readonly JsonEncodedText @if = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pT());

	private static readonly JsonEncodedText iA = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pq());

	private static readonly JsonEncodedText id = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pi());

	private static readonly JsonEncodedText iO = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pb());

	private static readonly JsonEncodedText iH = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pj());

	private static readonly JsonEncodedText iU = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pn());

	private static readonly JsonEncodedText ic = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pJ());

	private static readonly JsonEncodedText ih = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pz());

	private static readonly JsonEncodedText iI = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pG());

	private static readonly JsonEncodedText iu = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pP());

	private static readonly JsonEncodedText iS = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.go());

	private static readonly JsonEncodedText iK = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gv());

	private static readonly JsonEncodedText iV = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gR());

	private static readonly JsonEncodedText @is = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gE());

	private static readonly JsonEncodedText iY = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gW());

	private static readonly JsonEncodedText iL = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gk());

	private static readonly JsonEncodedText iy = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gB());

	private static readonly JsonEncodedText ir = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gX());

	private static readonly JsonEncodedText iT = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ());

	private static readonly JsonEncodedText iq = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gN());

	private static readonly JsonEncodedText ii = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gl());

	private static readonly JsonEncodedText ib = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gC());

	private static readonly JsonEncodedText ij = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gM());

	private static readonly JsonEncodedText @in = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gD());

	private static readonly JsonEncodedText iJ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gF());

	private static readonly JsonEncodedText im = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gx());

	private static readonly JsonEncodedText iz = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gp());

	private static readonly JsonEncodedText iG = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gg());

	private static readonly JsonEncodedText iP = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ga());

	private static readonly JsonEncodedText bo = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ge());

	private static readonly JsonEncodedText bv = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gt());

	private static readonly JsonEncodedText bR = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gw());

	private static readonly JsonEncodedText bQ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gf());

	private static readonly JsonEncodedText bE = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gA());

	private static readonly JsonEncodedText bW = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gd());

	private static readonly JsonEncodedText bk = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gO());

	private static readonly JsonEncodedText bB = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gH());

	private static readonly JsonEncodedText bX = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gU());

	private static readonly JsonEncodedText bZ = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gc());

	private static readonly JsonEncodedText bN = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gh());

	private static readonly JsonEncodedText bl = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gI());

	private static readonly JsonEncodedText bC = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gu());

	private static readonly JsonEncodedText bM = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gS());

	private static readonly JsonEncodedText bD = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gK());

	private static readonly JsonEncodedText bF = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gV());

	private static readonly JsonEncodedText bx = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gs());

	private static readonly JsonEncodedText bp = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gY());

	private static readonly JsonEncodedText bg = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gL());

	private static readonly JsonEncodedText ba = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gy());

	private static readonly JsonEncodedText be = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gr());

	private static readonly JsonEncodedText bt = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gT());

	private static readonly JsonEncodedText bw = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gq());

	private static readonly JsonEncodedText bf = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gi());

	private static readonly JsonEncodedText bA = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gb());

	private static readonly JsonEncodedText bd = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gj());

	public JsonTypeInfo<bool> Qdz => rB ?? (rB = (JsonTypeInfo<bool>)Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<bool?> QdG => rX ?? (rX = (JsonTypeInfo<bool?>)Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<double> QdP => rZ ?? (rZ = (JsonTypeInfo<double>)Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<double?> QOo => rN ?? (rN = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<float> QOv => rl ?? (rl = (JsonTypeInfo<float>)Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<AppBehaviour> QOR => rC ?? (rC = (JsonTypeInfo<AppBehaviour>)Options.GetTypeInfo(typeof(AppBehaviour)));

	public JsonTypeInfo<WO> QOQ => rM ?? (rM = (JsonTypeInfo<WO>)Options.GetTypeInfo(typeof(WO)));

	public JsonTypeInfo<QE> QOE => rD ?? (rD = (JsonTypeInfo<QE>)Options.GetTypeInfo(typeof(QE)));

	public JsonTypeInfo<Qt> QOW => rF ?? (rF = (JsonTypeInfo<Qt>)Options.GetTypeInfo(typeof(Qt)));

	public JsonTypeInfo<P> QOk => rx ?? (rx = (JsonTypeInfo<P>)Options.GetTypeInfo(typeof(P)));

	public JsonTypeInfo<ReminderRepeat> QOB => rp ?? (rp = (JsonTypeInfo<ReminderRepeat>)Options.GetTypeInfo(typeof(ReminderRepeat)));

	public JsonTypeInfo<vF> QOX => rg ?? (rg = (JsonTypeInfo<vF>)Options.GetTypeInfo(typeof(vF)));

	public JsonTypeInfo<WS> QOZ => ra ?? (ra = (JsonTypeInfo<WS>)Options.GetTypeInfo(typeof(WS)));

	public JsonTypeInfo<WH> QON => re ?? (re = (JsonTypeInfo<WH>)Options.GetTypeInfo(typeof(WH)));

	public JsonTypeInfo<IslandPosition> QOl => rt ?? (rt = (JsonTypeInfo<IslandPosition>)Options.GetTypeInfo(typeof(IslandPosition)));

	public JsonTypeInfo<IslandShape> QOC => rw ?? (rw = (JsonTypeInfo<IslandShape>)Options.GetTypeInfo(typeof(IslandShape)));

	public JsonTypeInfo<Wh> QOM => rf ?? (rf = (JsonTypeInfo<Wh>)Options.GetTypeInfo(typeof(Wh)));

	public JsonTypeInfo<WI> QOD => rA ?? (rA = (JsonTypeInfo<WI>)Options.GetTypeInfo(typeof(WI)));

	public JsonTypeInfo<Wc> QOF => rd ?? (rd = (JsonTypeInfo<Wc>)Options.GetTypeInfo(typeof(Wc)));

	public JsonTypeInfo<WU> QOx => rO ?? (rO = (JsonTypeInfo<WU>)Options.GetTypeInfo(typeof(WU)));

	public JsonTypeInfo<IReadOnlyList<WO>> QOp => rH ?? (rH = (JsonTypeInfo<IReadOnlyList<WO>>)Options.GetTypeInfo(typeof(IReadOnlyList<WO>)));

	public JsonTypeInfo<IReadOnlyList<QE>> QOg => rU ?? (rU = (JsonTypeInfo<IReadOnlyList<QE>>)Options.GetTypeInfo(typeof(IReadOnlyList<QE>)));

	public JsonTypeInfo<IReadOnlyList<Qt>> QOa => rc ?? (rc = (JsonTypeInfo<IReadOnlyList<Qt>>)Options.GetTypeInfo(typeof(IReadOnlyList<Qt>)));

	public JsonTypeInfo<IReadOnlyList<P>> QOe => rh ?? (rh = (JsonTypeInfo<IReadOnlyList<P>>)Options.GetTypeInfo(typeof(IReadOnlyList<P>)));

	public JsonTypeInfo<IReadOnlyList<vF>> QOt => rI ?? (rI = (JsonTypeInfo<IReadOnlyList<vF>>)Options.GetTypeInfo(typeof(IReadOnlyList<vF>)));

	public JsonTypeInfo<IReadOnlyList<WS>> QOw => ru ?? (ru = (JsonTypeInfo<IReadOnlyList<WS>>)Options.GetTypeInfo(typeof(IReadOnlyList<WS>)));

	public JsonTypeInfo<IReadOnlyList<WH>> QOf => rS ?? (rS = (JsonTypeInfo<IReadOnlyList<WH>>)Options.GetTypeInfo(typeof(IReadOnlyList<WH>)));

	public JsonTypeInfo<IReadOnlyList<Wc>> QOA => rK ?? (rK = (JsonTypeInfo<IReadOnlyList<Wc>>)Options.GetTypeInfo(typeof(IReadOnlyList<Wc>)));

	public JsonTypeInfo<IReadOnlyList<WU>> QOd => rV ?? (rV = (JsonTypeInfo<IReadOnlyList<WU>>)Options.GetTypeInfo(typeof(IReadOnlyList<WU>)));

	public JsonTypeInfo<IReadOnlyList<string>> QOO => rs ?? (rs = (JsonTypeInfo<IReadOnlyList<string>>)Options.GetTypeInfo(typeof(IReadOnlyList<string>)));

	public JsonTypeInfo<DateOnly> QOH => rY ?? (rY = (JsonTypeInfo<DateOnly>)Options.GetTypeInfo(typeof(DateOnly)));

	public JsonTypeInfo<DateOnly?> QOU => rL ?? (rL = (JsonTypeInfo<DateOnly?>)Options.GetTypeInfo(typeof(DateOnly?)));

	public JsonTypeInfo<DateTimeOffset> QOc => ry ?? (ry = (JsonTypeInfo<DateTimeOffset>)Options.GetTypeInfo(typeof(DateTimeOffset)));

	public JsonTypeInfo<DateTimeOffset?> QOh => rr ?? (rr = (JsonTypeInfo<DateTimeOffset?>)Options.GetTypeInfo(typeof(DateTimeOffset?)));

	public JsonTypeInfo<int> QOI => rT ?? (rT = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<string> QOu => rq ?? (rq = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	protected override JsonSerializerOptions? GeneratedSerializerOptions
	{
		[CompilerGenerated]
		get
		{
			return rn;
		}
	}

	private JsonTypeInfo<bool> o__dup101293(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(P_0, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<bool?> v__dup101318(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<bool?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<bool>(P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool?>(P_0, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double> R__dup101320(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(P_0, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double?> Q__dup101321(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<double?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<double>(P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double?>(P_0, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float> E__dup101322(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<float> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float>(P_0, JsonMetadataServices.SingleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<AppBehaviour> W__dup101323(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<AppBehaviour> jsonTypeInfo))
		{
			JsonConverter converter = o__dup101317(typeof(AppBehaviour), new JsonStringEnumConverter<AppBehaviour>(), P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<AppBehaviour>(P_0, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<WO> k__dup101324(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<WO> jsonTypeInfo))
		{
			JsonObjectInfoValues<WO> objectInfo = new JsonObjectInfoValues<WO>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new WO((string)array[0], (AppBehaviour)array[1]),
				PropertyMetadataInitializer = delegate
				{
					return B__dup101325(P_0);
				},
				ConstructorParameterMetadataInitializer = B__dup101326,
				ConstructorAttributeProviderFactory = () => typeof(WO).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(string),
					typeof(AppBehaviour)
				}, null),
				SerializeHandler = o__dup101294
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] B__dup101325(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WO),
			Converter = null,
			Getter = (object obj) => ((WO)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FD(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WO).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<AppBehaviour> propertyInfo2 = new JsonPropertyInfoValues<AppBehaviour>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WO),
			Converter = null,
			Getter = (object obj) => ((WO)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FF(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WO).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(AppBehaviour), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		return array;
	}

	private void o__dup101294(Utf8JsonWriter P_0, WO? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(rJ, value.v());
		P_0.WritePropertyName(rm);
		JsonSerializer.Serialize(P_0, value.R(), QOR);
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] B__dup101326()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FD(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FF(),
				ParameterType = typeof(AppBehaviour),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<QE> X__dup101327(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<QE> jsonTypeInfo))
		{
			JsonObjectInfoValues<QE> objectInfo = new JsonObjectInfoValues<QE>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new QE((string)array[0], (string)array[1], (string)array[2], (bool)array[3], (bool)array[4]),
				PropertyMetadataInitializer = delegate
				{
					return Z__dup101328(P_0);
				},
				ConstructorParameterMetadataInitializer = Z__dup101329,
				ConstructorAttributeProviderFactory = () => typeof(QE).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[5]
				{
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(bool),
					typeof(bool)
				}, null),
				SerializeHandler = o__dup101295
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Z__dup101328(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QE),
			Converter = null,
			Getter = (object obj) => ((QE)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QE),
			Converter = null,
			Getter = (object obj) => ((QE)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QE),
			Converter = null,
			Getter = (object obj) => ((QE)obj).Q(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fg(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QE),
			Converter = null,
			Getter = (object obj) => ((QE)obj).E(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fa(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fa(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QE),
			Converter = null,
			Getter = (object obj) => ((QE)obj).W(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fe(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QE).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fe(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		return array;
	}

	private void o__dup101295(Utf8JsonWriter P_0, QE? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(rz, value.v());
		P_0.WriteString(rG, value.R());
		P_0.WriteString(rP, value.Q());
		P_0.WriteBoolean(To, value.E());
		P_0.WriteBoolean(Tv, value.W());
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] Z__dup101329()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fg(),
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fa(),
				ParameterType = typeof(bool),
				Position = 3,
				HasDefaultValue = true,
				DefaultValue = true,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fe(),
				ParameterType = typeof(bool),
				Position = 4,
				HasDefaultValue = true,
				DefaultValue = false,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<Qt> N__dup101330(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<Qt> jsonTypeInfo))
		{
			JsonObjectInfoValues<Qt> objectInfo = new JsonObjectInfoValues<Qt>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new Qt((string)array[0], (string)array[1]),
				PropertyMetadataInitializer = delegate
				{
					return l__dup101331(P_0);
				},
				ConstructorParameterMetadataInitializer = l__dup101332,
				ConstructorAttributeProviderFactory = () => typeof(Qt).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = o__dup101296
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] l__dup101331(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Qt),
			Converter = null,
			Getter = (object obj) => ((Qt)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Qt).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Qt),
			Converter = null,
			Getter = (object obj) => ((Qt)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Qt).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private void o__dup101296(Utf8JsonWriter P_0, Qt? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(rG, value.v());
		P_0.WriteString(TR, value.R());
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] l__dup101332()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(),
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<P> C__dup101333(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<P> jsonTypeInfo))
		{
			JsonObjectInfoValues<P> objectInfo = new JsonObjectInfoValues<P>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new P((string)array[0], (string)array[1], (DateTimeOffset)array[2], (ReminderRepeat)array[3]),
				PropertyMetadataInitializer = delegate
				{
					return M(P_0);
				},
				ConstructorParameterMetadataInitializer = M,
				ConstructorAttributeProviderFactory = () => typeof(P).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[4]
				{
					typeof(string),
					typeof(string),
					typeof(DateTimeOffset),
					typeof(ReminderRepeat)
				}, null),
				SerializeHandler = o__dup101297
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] M(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(P),
			Converter = null,
			Getter = (object obj) => ((P)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(P),
			Converter = null,
			Getter = (object obj) => ((P)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<DateTimeOffset> propertyInfo3 = new JsonPropertyInfoValues<DateTimeOffset>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(P),
			Converter = null,
			Getter = (object obj) => ((P)obj).Q(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fw(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<ReminderRepeat> propertyInfo4 = new JsonPropertyInfoValues<ReminderRepeat>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(P),
			Converter = null,
			Getter = (object obj) => ((P)obj).E(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ff(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(P).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ff(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ReminderRepeat), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void o__dup101297(Utf8JsonWriter P_0, P? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(rz, value.v());
		P_0.WriteString(TR, value.R());
		P_0.WriteString(TQ, value.Q());
		P_0.WritePropertyName(TE);
		JsonSerializer.Serialize(P_0, value.E(), QOB);
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] M()
	{
		return new JsonParameterInfoValues[4]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(),
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fw(),
				ParameterType = typeof(DateTimeOffset),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ff(),
				ParameterType = typeof(ReminderRepeat),
				Position = 3,
				HasDefaultValue = true,
				DefaultValue = ReminderRepeat.None,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<ReminderRepeat> D(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<ReminderRepeat> jsonTypeInfo))
		{
			JsonConverter converter = o__dup101317(typeof(ReminderRepeat), new JsonStringEnumConverter<ReminderRepeat>(), P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ReminderRepeat>(P_0, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<vF> F(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<vF> jsonTypeInfo))
		{
			JsonObjectInfoValues<vF> objectInfo = new JsonObjectInfoValues<vF>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new vF((string)array[0], (string)array[1], (bool)array[2]),
				PropertyMetadataInitializer = delegate
				{
					return x(P_0);
				},
				ConstructorParameterMetadataInitializer = x,
				ConstructorAttributeProviderFactory = () => typeof(vF).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(bool)
				}, null),
				SerializeHandler = o__dup101298
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] x(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(vF),
			Converter = null,
			Getter = (object obj) => ((vF)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(vF).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(vF),
			Converter = null,
			Getter = (object obj) => ((vF)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(vF).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(vF),
			Converter = null,
			Getter = (object obj) => ((vF)obj).Q(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(vF).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void o__dup101298(Utf8JsonWriter P_0, vF? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(rz, value.v());
		P_0.WriteString(TR, value.R());
		P_0.WriteBoolean(TW, value.Q());
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] x()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fx(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft(),
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA(),
				ParameterType = typeof(bool),
				Position = 2,
				HasDefaultValue = true,
				DefaultValue = false,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<WS> p(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<WS> jsonTypeInfo))
		{
			JsonObjectInfoValues<WS> objectInfo = new JsonObjectInfoValues<WS>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new WS((string)array[0], (double)array[1], (double)array[2]),
				PropertyMetadataInitializer = delegate
				{
					return g(P_0);
				},
				ConstructorParameterMetadataInitializer = g,
				ConstructorAttributeProviderFactory = () => typeof(WS).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(double),
					typeof(double)
				}, null),
				SerializeHandler = o__dup101299
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] g(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WS),
			Converter = null,
			Getter = (object obj) => ((WS)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fd(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WS).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WS),
			Converter = null,
			Getter = (object obj) => ((WS)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WS).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<double> propertyInfo3 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WS),
			Converter = null,
			Getter = (object obj) => ((WS)obj).Q(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FO(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WS).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void o__dup101299(Utf8JsonWriter P_0, WS? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(Tk, value.v());
		P_0.WriteNumber(TB, value.R());
		P_0.WriteNumber(TX, value.Q());
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] g()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fd(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB(),
				ParameterType = typeof(double),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FO(),
				ParameterType = typeof(double),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<WH> a(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<WH> jsonTypeInfo))
		{
			JsonObjectInfoValues<WH> objectInfo = new JsonObjectInfoValues<WH>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new WH((string)array[0], (string)array[1]),
				PropertyMetadataInitializer = delegate
				{
					return e(P_0);
				},
				ConstructorParameterMetadataInitializer = e,
				ConstructorAttributeProviderFactory = () => typeof(WH).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = o__dup101300
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] e(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WH),
			Converter = null,
			Getter = (object obj) => ((WH)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FH(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WH).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WH),
			Converter = null,
			Getter = (object obj) => ((WH)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FU(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WH).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private void o__dup101300(Utf8JsonWriter P_0, WH? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(TZ, value.v());
		P_0.WriteString(TN, value.R());
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] e()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FH(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FU(),
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<IslandPosition> t(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IslandPosition> jsonTypeInfo))
		{
			JsonConverter converter = o__dup101317(typeof(IslandPosition), new JsonStringEnumConverter<IslandPosition>(), P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<IslandPosition>(P_0, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<IslandShape> w(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IslandShape> jsonTypeInfo))
		{
			JsonConverter converter = o__dup101317(typeof(IslandShape), new JsonStringEnumConverter<IslandShape>(), P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<IslandShape>(P_0, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Wh> f(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<Wh> jsonTypeInfo))
		{
			JsonObjectInfoValues<Wh> objectInfo = new JsonObjectInfoValues<Wh>
			{
				ObjectCreator = () => new Wh(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = delegate
				{
					return A(P_0);
				},
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Wh).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = o__dup101301
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] A(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wh),
			Converter = null,
			Getter = (object obj) => ((Wh)obj).v(),
			Setter = (object obj, int num) =>
			{
				((Wh)obj).o(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fc(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<DateOnly?> propertyInfo2 = new JsonPropertyInfoValues<DateOnly?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wh),
			Converter = null,
			Getter = (object obj) => ((Wh)obj).R(),
			Setter = (object obj, DateOnly? dateOnly) =>
			{
				((Wh)obj).o(dateOnly);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fh(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fh(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateOnly?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wh),
			Converter = null,
			Getter = (object obj) => ((Wh)obj).Q(),
			Setter = (object obj, int num) =>
			{
				((Wh)obj).v(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FI(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wh),
			Converter = null,
			Getter = (object obj) => ((Wh)obj).E(),
			Setter = (object obj, int num) =>
			{
				((Wh)obj).R(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fu(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wh),
			Converter = null,
			Getter = (object obj) => ((Wh)obj).W(),
			Setter = (object obj, string? value) =>
			{
				((Wh)obj).o(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FS(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<DateTimeOffset?> propertyInfo6 = new JsonPropertyInfoValues<DateTimeOffset?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wh),
			Converter = null,
			Getter = (object obj) => ((Wh)obj).k(),
			Setter = (object obj, DateTimeOffset? dateTimeOffset) =>
			{
				((Wh)obj).o(dateTimeOffset);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FK(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wh),
			Converter = null,
			Getter = (object obj) => ((Wh)obj).B(),
			Setter = (object obj, bool flag) =>
			{
				((Wh)obj).o(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FV(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wh).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		return array;
	}

	private void o__dup101301(Utf8JsonWriter P_0, Wh? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(Tl, value.v());
		P_0.WritePropertyName(TC);
		JsonSerializer.Serialize(P_0, value.R(), QOU);
		P_0.WriteNumber(TM, value.Q());
		P_0.WriteNumber(TD, value.E());
		P_0.WriteString(TF, value.W());
		P_0.WritePropertyName(Tx);
		JsonSerializer.Serialize(P_0, value.k(), QOh);
		P_0.WriteBoolean(Tp, value.B());
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<WI> d(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<WI> jsonTypeInfo))
		{
			JsonObjectInfoValues<WI> objectInfo = new JsonObjectInfoValues<WI>
			{
				ObjectCreator = () => new WI(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = delegate
				{
					return O(P_0);
				},
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(WI).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = o__dup101302
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] O(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[162];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).R__dup100298(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).o__dup100304(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fs(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fs(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Q(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).v__dup100293(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FY(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).E(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).R__dup100299(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FL(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).W(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).Q(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fy(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fy(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).k(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).E(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fr(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).B(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).W(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FT(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).X(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).k(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fq(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Z(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).B(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fi(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).N(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).X(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fb(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).l(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).Z(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fj(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).C(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).o__dup100305(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fn(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fn(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<bool> propertyInfo12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).M(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).N(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FJ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FJ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).D(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).l(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fm(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fm(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).F(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).o__dup100306(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fz(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fz(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo15 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).x(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).C(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FG(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FG(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<string> propertyInfo16 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).p(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).v__dup100294(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FP(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FP(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		array[15].IsGetNullable = false;
		array[15].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).g(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).R__dup100300(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xo(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xo(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		array[16].IsGetNullable = false;
		array[16].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo18 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).a(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).v__dup100295(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xv(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xv(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<IslandPosition> propertyInfo19 = new JsonPropertyInfoValues<IslandPosition>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).e(),
			Setter = (object obj, IslandPosition islandPosition) =>
			{
				((WI)obj).o__dup100307(islandPosition);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xR(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IslandPosition), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		JsonPropertyInfoValues<IslandShape> propertyInfo20 = new JsonPropertyInfoValues<IslandShape>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).t(),
			Setter = (object obj, IslandShape islandShape) =>
			{
				((WI)obj).o__dup100308(islandShape);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xQ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IslandShape), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo20);
		JsonPropertyInfoValues<int> propertyInfo21 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).w(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).R__dup100301(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xE(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo21);
		JsonPropertyInfoValues<int> propertyInfo22 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).f(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).Q(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xW(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo22);
		JsonPropertyInfoValues<int> propertyInfo23 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).A(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).E(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xk(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo23);
		JsonPropertyInfoValues<string> propertyInfo24 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).d(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).Q(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xB(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo24);
		array[23].IsGetNullable = false;
		array[23].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo25 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).O(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).E(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xX(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xX(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo25);
		array[24].IsGetNullable = false;
		array[24].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo26 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).H(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).W(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xZ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xZ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo26);
		array[25].IsGetNullable = false;
		array[25].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo27 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).U(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).k(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xN(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xN(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo27);
		array[26].IsGetNullable = false;
		array[26].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo28 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).c(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).B(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xl(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xl(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo28);
		array[27].IsGetNullable = false;
		array[27].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo29 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).h(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).M(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xC(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xC(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo29);
		JsonPropertyInfoValues<bool?> propertyInfo30 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).I(),
			Setter = (object obj, bool? flag) =>
			{
				((WI)obj).o__dup100309(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xM(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xM(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo30);
		JsonPropertyInfoValues<bool> propertyInfo31 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).u(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).D(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xD(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo31);
		JsonPropertyInfoValues<bool> propertyInfo32 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).S(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).F(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xF(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo32);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo33 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).K(),
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).o__dup100310(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xx(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo33);
		array[32].IsGetNullable = false;
		array[32].IsSetNullable = false;
		JsonPropertyInfoValues<float> propertyInfo34 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).V(),
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xp(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo34);
		JsonPropertyInfoValues<double> propertyInfo35 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).s(),
			Setter = (object obj, double num) =>
			{
				((WI)obj).o__dup100311(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xg(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo35);
		JsonPropertyInfoValues<bool?> propertyInfo36 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Y(),
			Setter = (object obj, bool? flag) =>
			{
				((WI)obj).v__dup100296(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xa(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xa(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo36);
		JsonPropertyInfoValues<bool?> propertyInfo37 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).L(),
			Setter = (object obj, bool? flag) =>
			{
				((WI)obj).R__dup100302(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xe(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xe(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo37);
		JsonPropertyInfoValues<bool> propertyInfo38 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).y(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).x(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xt(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xt(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo38);
		JsonPropertyInfoValues<int> propertyInfo39 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).r(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).W(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xw(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo39);
		JsonPropertyInfoValues<int> propertyInfo40 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).T(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).k(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xf(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xf(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo40);
		JsonPropertyInfoValues<float> propertyInfo41 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).q(),
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xA(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo41);
		JsonPropertyInfoValues<int> propertyInfo42 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).i(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).B(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xd(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo42);
		JsonPropertyInfoValues<int> propertyInfo43 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).b(),
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xO(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo43);
		JsonPropertyInfoValues<bool> propertyInfo44 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).j(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).p(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xH(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[43] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo44);
		JsonPropertyInfoValues<bool> propertyInfo45 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).n(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).g(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xU(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[44] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo45);
		JsonPropertyInfoValues<bool> propertyInfo46 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).J(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).a(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xc(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[45] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo46);
		JsonPropertyInfoValues<bool> propertyInfo47 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).m(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).e(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xh(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xh(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[46] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo47);
		JsonPropertyInfoValues<bool> propertyInfo48 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).z(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).t(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xI(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[47] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo48);
		JsonPropertyInfoValues<IReadOnlyList<Wc>> propertyInfo49 = new JsonPropertyInfoValues<IReadOnlyList<Wc>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Qdi,
			Setter = (object obj, IReadOnlyList<Wc>? value) =>
			{
				((WI)obj).Qdi = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xu(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<Wc>), Array.Empty<Type>(), null)
		};
		array[48] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo49);
		JsonPropertyInfoValues<bool> propertyInfo50 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).P(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).w(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xS(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[49] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo50);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo51 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Qdb,
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).Qdb = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xK(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[50] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo51);
		JsonPropertyInfoValues<string> propertyInfo52 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vv(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).X(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xV(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[51] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo52);
		array[51].IsGetNullable = false;
		array[51].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo53 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vR(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).X(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xs(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xs(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[52] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo53);
		JsonPropertyInfoValues<bool> propertyInfo54 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vQ(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).f(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xY(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[53] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo54);
		JsonPropertyInfoValues<bool> propertyInfo55 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vE(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).A(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xL(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[54] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo55);
		JsonPropertyInfoValues<bool> propertyInfo56 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vW(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).d(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xy(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xy(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[55] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo56);
		JsonPropertyInfoValues<bool> propertyInfo57 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vk(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).O(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xr(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[56] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo57);
		JsonPropertyInfoValues<string> propertyInfo58 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vB(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).Z(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xT(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[57] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo58);
		array[57].IsGetNullable = false;
		array[57].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo59 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vX(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).N(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xq(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[58] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo59);
		array[58].IsGetNullable = false;
		array[58].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo60 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vZ(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).l(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xi(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[59] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo60);
		array[59].IsGetNullable = false;
		array[59].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo61 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vN(),
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).R__dup100303(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xb(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[60] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo61);
		array[60].IsGetNullable = false;
		array[60].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo62 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vl(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).C(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xj(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[61] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo62);
		array[61].IsGetNullable = false;
		array[61].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo63 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vC(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).M(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xn(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xn(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[62] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo63);
		array[62].IsGetNullable = false;
		array[62].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo64 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vM(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).H(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xJ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xJ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[63] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo64);
		JsonPropertyInfoValues<bool> propertyInfo65 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vD(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).U(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xm(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xm(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[64] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo65);
		JsonPropertyInfoValues<bool> propertyInfo66 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vF(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).c(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xz(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xz(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[65] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo66);
		JsonPropertyInfoValues<int> propertyInfo67 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vx(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).Z(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xG(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xG(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[66] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo67);
		JsonPropertyInfoValues<int> propertyInfo68 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vp(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).N(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xP(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xP(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[67] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo68);
		JsonPropertyInfoValues<bool> propertyInfo69 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vg(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).h(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.po(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.po(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[68] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo69);
		JsonPropertyInfoValues<IReadOnlyList<Qt>> propertyInfo70 = new JsonPropertyInfoValues<IReadOnlyList<Qt>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).va(),
			Setter = (object obj, IReadOnlyList<Qt>? value) =>
			{
				((WI)obj).o__dup100312(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pv(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pv(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<Qt>), Array.Empty<Type>(), null)
		};
		array[69] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo70);
		array[69].IsGetNullable = false;
		array[69].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo71 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).ve(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).D(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pR(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[70] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo71);
		array[70].IsGetNullable = false;
		array[70].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo72 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vt(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).F(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pQ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[71] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo72);
		array[71].IsGetNullable = false;
		array[71].IsSetNullable = false;
		JsonPropertyInfoValues<double?> propertyInfo73 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vw(),
			Setter = (object obj, double? num) =>
			{
				((WI)obj).o__dup100313(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pE(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[72] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo73);
		JsonPropertyInfoValues<double?> propertyInfo74 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vf(),
			Setter = (object obj, double? num) =>
			{
				((WI)obj).v__dup100297(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pW(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[73] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo74);
		JsonPropertyInfoValues<bool> propertyInfo75 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vA(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).I(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pk(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[74] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo75);
		JsonPropertyInfoValues<string> propertyInfo76 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vd(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).x(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pB(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[75] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo76);
		array[75].IsGetNullable = false;
		array[75].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo77 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vO(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).p(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pX(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pX(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[76] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo77);
		array[76].IsGetNullable = false;
		array[76].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo78 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vH(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).u(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pZ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pZ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[77] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo78);
		JsonPropertyInfoValues<bool> propertyInfo79 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vU(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).S(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pN(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pN(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[78] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo79);
		JsonPropertyInfoValues<bool> propertyInfo80 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vc(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).K(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pl(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pl(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[79] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo80);
		JsonPropertyInfoValues<bool> propertyInfo81 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vh(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).V(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pC(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pC(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[80] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo81);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo82 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Qdj,
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).Qdj = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pM(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pM(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[81] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo82);
		JsonPropertyInfoValues<bool> propertyInfo83 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vu(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).s(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pD(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[82] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo83);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo84 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vS(),
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).E(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pF(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[83] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo84);
		array[83].IsGetNullable = false;
		array[83].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo85 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vV(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).g(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.px(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.px(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[84] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo85);
		array[84].IsGetNullable = false;
		array[84].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo86 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vs(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).a(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pp(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[85] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo86);
		array[85].IsGetNullable = false;
		array[85].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo87 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vY(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).e(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pg(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[86] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo87);
		array[86].IsGetNullable = false;
		array[86].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo88 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vL(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).t(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pa(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pa(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[87] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo88);
		array[87].IsGetNullable = false;
		array[87].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo89 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vy(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).w(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pe(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pe(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[88] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo89);
		array[88].IsGetNullable = false;
		array[88].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo90 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vr(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).f(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pt(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pt(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[89] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo90);
		array[89].IsGetNullable = false;
		array[89].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo91 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vT(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).A(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pw(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[90] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo91);
		array[90].IsGetNullable = false;
		array[90].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo92 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vq(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).d(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pf(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pf(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[91] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo92);
		array[91].IsGetNullable = false;
		array[91].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo93 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vi(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).O(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pA(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[92] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo93);
		array[92].IsGetNullable = false;
		array[92].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo94 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vb(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).H(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pd(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[93] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo94);
		array[93].IsGetNullable = false;
		array[93].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo95 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vj(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).U(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pO(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[94] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo95);
		array[94].IsGetNullable = false;
		array[94].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo96 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vn(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).l(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pH(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[95] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo96);
		JsonPropertyInfoValues<string> propertyInfo97 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vJ(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).c(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pU(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[96] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo97);
		array[96].IsGetNullable = false;
		array[96].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<vF>> propertyInfo98 = new JsonPropertyInfoValues<IReadOnlyList<vF>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vm(),
			Setter = (object obj, IReadOnlyList<vF>? value) =>
			{
				((WI)obj).o__dup100314(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pc(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<vF>), Array.Empty<Type>(), null)
		};
		array[97] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo98);
		array[97].IsGetNullable = false;
		array[97].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo99 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vz(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).h(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ph(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ph(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[98] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo99);
		array[98].IsGetNullable = false;
		array[98].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<WS>> propertyInfo100 = new JsonPropertyInfoValues<IReadOnlyList<WS>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vG(),
			Setter = (object obj, IReadOnlyList<WS>? value) =>
			{
				((WI)obj).o__dup100315(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pI(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WS>), Array.Empty<Type>(), null)
		};
		array[99] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo100);
		array[99].IsGetNullable = false;
		array[99].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo101 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).vP(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).C(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pu(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[100] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo101);
		JsonPropertyInfoValues<int> propertyInfo102 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Ro(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).M(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pS(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[101] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo102);
		JsonPropertyInfoValues<IReadOnlyList<WO>> propertyInfo103 = new JsonPropertyInfoValues<IReadOnlyList<WO>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rv(),
			Setter = (object obj, IReadOnlyList<WO>? value) =>
			{
				((WI)obj).o__dup100316(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pK(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WO>), Array.Empty<Type>(), null)
		};
		array[102] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo103);
		array[102].IsGetNullable = false;
		array[102].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<WH>> propertyInfo104 = new JsonPropertyInfoValues<IReadOnlyList<WH>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RR(),
			Setter = (object obj, IReadOnlyList<WH>? value) =>
			{
				((WI)obj).o__dup100317(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pV(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WH>), Array.Empty<Type>(), null)
		};
		array[103] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo104);
		array[103].IsGetNullable = false;
		array[103].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo105 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RQ(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).Y(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ps(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ps(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[104] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo105);
		JsonPropertyInfoValues<bool> propertyInfo106 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RE(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).L(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pY(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[105] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo106);
		JsonPropertyInfoValues<bool> propertyInfo107 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RW(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).y(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pL(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[106] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo107);
		JsonPropertyInfoValues<bool> propertyInfo108 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rk(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).r(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.py(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.py(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[107] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo108);
		JsonPropertyInfoValues<bool> propertyInfo109 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RB(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).T(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pr(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[108] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo109);
		JsonPropertyInfoValues<bool> propertyInfo110 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RX(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).q(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pT(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[109] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo110);
		JsonPropertyInfoValues<bool> propertyInfo111 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RZ(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).i(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pq(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[110] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo111);
		JsonPropertyInfoValues<bool> propertyInfo112 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RN(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).b(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pi(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[111] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo112);
		JsonPropertyInfoValues<bool> propertyInfo113 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rl(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).j(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pb(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[112] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo113);
		JsonPropertyInfoValues<bool> propertyInfo114 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RC(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).n(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pj(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[113] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo114);
		JsonPropertyInfoValues<bool> propertyInfo115 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RM(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).J(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pn(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pn(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[114] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo115);
		JsonPropertyInfoValues<string> propertyInfo116 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RD(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).I(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pJ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pJ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[115] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo116);
		array[115].IsGetNullable = false;
		array[115].IsSetNullable = false;
		JsonPropertyInfoValues<object> propertyInfo117 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pm(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[116] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo117);
		JsonPropertyInfoValues<bool> propertyInfo118 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rx(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).m(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pz(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pz(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[117] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo118);
		JsonPropertyInfoValues<bool> propertyInfo119 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rp(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).z(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pG(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pG(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[118] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo119);
		JsonPropertyInfoValues<bool> propertyInfo120 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rg(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).G(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pP(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pP(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[119] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo120);
		JsonPropertyInfoValues<int> propertyInfo121 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Ra(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).D(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.go(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.go(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[120] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo121);
		JsonPropertyInfoValues<bool> propertyInfo122 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Re(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).P(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gv(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gv(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[121] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo122);
		JsonPropertyInfoValues<string> propertyInfo123 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rt(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).u(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gR(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[122] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo123);
		array[122].IsGetNullable = false;
		array[122].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo124 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gQ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[123] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo124);
		array[123].IsGetNullable = false;
		array[123].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo125 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rf(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vo(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gE(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[124] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo125);
		JsonPropertyInfoValues<int> propertyInfo126 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RA(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).F(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gW(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[125] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo126);
		JsonPropertyInfoValues<bool> propertyInfo127 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rd(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vv(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gk(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[126] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo127);
		JsonPropertyInfoValues<bool> propertyInfo128 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RO(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vR(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gB(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[127] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo128);
		JsonPropertyInfoValues<bool> propertyInfo129 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RH(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vQ(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gX(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gX(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[128] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo129);
		JsonPropertyInfoValues<string> propertyInfo130 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RU(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).K(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[129] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo130);
		array[129].IsGetNullable = false;
		array[129].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo131 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rc(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vE(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gN(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gN(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[130] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo131);
		JsonPropertyInfoValues<IReadOnlyList<WU>> propertyInfo132 = new JsonPropertyInfoValues<IReadOnlyList<WU>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rh(),
			Setter = (object obj, IReadOnlyList<WU>? value) =>
			{
				((WI)obj).o__dup100318(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gl(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gl(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<WU>), Array.Empty<Type>(), null)
		};
		array[131] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo132);
		array[131].IsGetNullable = false;
		array[131].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<QE>> propertyInfo133 = new JsonPropertyInfoValues<IReadOnlyList<QE>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RI(),
			Setter = (object obj, IReadOnlyList<QE>? value) =>
			{
				((WI)obj).o__dup100319(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gC(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gC(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<QE>), Array.Empty<Type>(), null)
		};
		array[132] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo133);
		array[132].IsGetNullable = false;
		array[132].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo134 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Ru(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).V(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gM(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gM(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[133] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo134);
		array[133].IsGetNullable = false;
		array[133].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<P>> propertyInfo135 = new JsonPropertyInfoValues<IReadOnlyList<P>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RS(),
			Setter = (object obj, IReadOnlyList<P>? value) =>
			{
				((WI)obj).o__dup100320(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gD(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gD(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<P>), Array.Empty<Type>(), null)
		};
		array[134] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo135);
		array[134].IsGetNullable = false;
		array[134].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo136 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RK(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vW(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gF(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gF(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[135] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo136);
		JsonPropertyInfoValues<bool> propertyInfo137 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RV(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vk(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gx(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gx(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[136] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo137);
		JsonPropertyInfoValues<bool> propertyInfo138 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rs(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vB(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gp(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[137] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo138);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo139 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Qdm,
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).Qdm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gg(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gg(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[138] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo139);
		JsonPropertyInfoValues<bool> propertyInfo140 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RL(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vX(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ga(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ga(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[139] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo140);
		JsonPropertyInfoValues<bool> propertyInfo141 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Ry(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vZ(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ge(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ge(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[140] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo141);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo142 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rr(),
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).k(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gt(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gt(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[141] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo142);
		array[141].IsGetNullable = false;
		array[141].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo143 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RT(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).s(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gw(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gw(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[142] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo143);
		array[142].IsGetNullable = false;
		array[142].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo144 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rq(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vN(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gf(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gf(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[143] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo144);
		JsonPropertyInfoValues<bool> propertyInfo145 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Ri(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vl(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gA(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gA(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[144] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo145);
		JsonPropertyInfoValues<string> propertyInfo146 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rb(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).Y(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gd(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gd(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[145] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo146);
		array[145].IsGetNullable = false;
		array[145].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo147 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rj(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vC(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gO(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gO(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[146] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo147);
		JsonPropertyInfoValues<bool> propertyInfo148 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rn(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vM(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gH(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gH(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[147] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo148);
		JsonPropertyInfoValues<bool> propertyInfo149 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RJ(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vD(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gU(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gU(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[148] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo149);
		JsonPropertyInfoValues<bool> propertyInfo150 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rm(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vF(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gc(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gc(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[149] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo150);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo151 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Rz(),
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				((WI)obj).B(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gh(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gh(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[150] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo151);
		array[150].IsGetNullable = false;
		array[150].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo152 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RG(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vx(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gI(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gI(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[151] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo152);
		JsonPropertyInfoValues<string> propertyInfo153 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).RP(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).L(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gu(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gu(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[152] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo153);
		array[152].IsGetNullable = false;
		array[152].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo154 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Qo(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).y(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gS(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gS(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[153] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo154);
		array[153].IsGetNullable = false;
		array[153].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo155 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Qv(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vp(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gK(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gK(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[154] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo155);
		JsonPropertyInfoValues<bool> propertyInfo156 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).QR(),
			Setter = (object obj, bool flag) =>
			{
				((WI)obj).vg(flag);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gV(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gV(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[155] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo156);
		JsonPropertyInfoValues<string> propertyInfo157 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).QQ(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).r(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gs(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gs(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[156] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo157);
		array[156].IsGetNullable = false;
		array[156].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo158 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).QE(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).x(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gY(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gY(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[157] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo158);
		JsonPropertyInfoValues<string> propertyInfo159 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).QW(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).T(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gL(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gL(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[158] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo159);
		array[158].IsGetNullable = false;
		array[158].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo160 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).Qk(),
			Setter = (object obj, int num) =>
			{
				((WI)obj).p(num);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gy(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gy(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[159] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo160);
		JsonPropertyInfoValues<string> propertyInfo161 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).QB(),
			Setter = (object obj, string? value) =>
			{
				((WI)obj).q(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gr(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gr(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[160] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo161);
		array[160].IsGetNullable = false;
		array[160].IsSetNullable = false;
		JsonPropertyInfoValues<Wh> propertyInfo162 = new JsonPropertyInfoValues<Wh>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WI),
			Converter = null,
			Getter = (object obj) => ((WI)obj).QX(),
			Setter = (object obj, Wh? value) =>
			{
				((WI)obj).o__dup100321(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gT(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WI).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gT(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Wh), Array.Empty<Type>(), null)
		};
		array[161] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo162);
		array[161].IsGetNullable = false;
		array[161].IsSetNullable = false;
		return array;
	}

	private void o__dup101302(Utf8JsonWriter P_0, WI? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteBoolean(Tg, value.R__dup100298());
		P_0.WriteBoolean(Ta, value.Q());
		P_0.WriteBoolean(Te, value.E());
		P_0.WriteBoolean(Tt, value.W());
		P_0.WriteBoolean(Tw, value.k());
		P_0.WriteBoolean(Tf, value.B());
		P_0.WriteBoolean(TA, value.X());
		P_0.WriteBoolean(Td, value.Z());
		P_0.WriteBoolean(TO, value.N());
		P_0.WriteBoolean(TH, value.l());
		P_0.WriteNumber(TU, value.C());
		P_0.WriteBoolean(Tc, value.M());
		P_0.WriteBoolean(Th, value.D());
		P_0.WriteString(TI, value.F());
		P_0.WriteBoolean(Tu, value.x());
		P_0.WriteString(TS, value.p());
		P_0.WriteString(TK, value.g());
		P_0.WriteNumber(TV, value.a());
		P_0.WritePropertyName(Ts);
		JsonSerializer.Serialize(P_0, value.e(), QOl);
		P_0.WritePropertyName(TY);
		JsonSerializer.Serialize(P_0, value.t(), QOC);
		P_0.WriteNumber(TL, value.w());
		P_0.WriteNumber(Ty, value.f());
		P_0.WriteNumber(Tr, value.A());
		P_0.WriteString(TT, value.d());
		P_0.WriteString(Tq, value.O());
		P_0.WriteString(Ti, value.H());
		P_0.WriteString(Tb, value.U());
		P_0.WriteString(Tj, value.c());
		P_0.WriteBoolean(Tn, value.h());
		P_0.WritePropertyName(TJ);
		JsonSerializer.Serialize(P_0, value.I(), QdG);
		P_0.WriteBoolean(Tm, value.u());
		P_0.WriteBoolean(Tz, value.S());
		P_0.WritePropertyName(TG);
		o__dup101314(P_0, value.K());
		P_0.WriteNumber(TP, value.V());
		P_0.WriteNumber(qo, value.s());
		P_0.WritePropertyName(qv);
		JsonSerializer.Serialize(P_0, value.Y(), QdG);
		P_0.WritePropertyName(qR);
		JsonSerializer.Serialize(P_0, value.L(), QdG);
		P_0.WriteBoolean(qQ, value.y());
		P_0.WriteNumber(qE, value.r());
		P_0.WriteNumber(qW, value.T());
		P_0.WriteNumber(qk, value.q());
		P_0.WriteNumber(qB, value.i());
		P_0.WriteNumber(qX, value.b());
		P_0.WriteBoolean(qZ, value.j());
		P_0.WriteBoolean(qN, value.n());
		P_0.WriteBoolean(ql, value.J());
		P_0.WriteBoolean(qC, value.m());
		P_0.WriteBoolean(qM, value.z());
		P_0.WritePropertyName(qD);
		o__dup101312(P_0, value.Qdi);
		P_0.WriteBoolean(qF, value.P());
		P_0.WritePropertyName(qx);
		o__dup101314(P_0, value.Qdb);
		P_0.WriteString(qp, value.vv());
		P_0.WriteNumber(qg, value.vR());
		P_0.WriteBoolean(qa, value.vQ());
		P_0.WriteBoolean(qe, value.vE());
		P_0.WriteBoolean(qt, value.vW());
		P_0.WriteBoolean(qw, value.vk());
		P_0.WriteString(qf, value.vB());
		P_0.WriteString(qA, value.vX());
		P_0.WriteString(qd, value.vZ());
		P_0.WritePropertyName(qO);
		o__dup101314(P_0, value.vN());
		P_0.WriteString(qH, value.vl());
		P_0.WriteString(qU, value.vC());
		P_0.WriteBoolean(qc, value.vM());
		P_0.WriteBoolean(qh, value.vD());
		P_0.WriteBoolean(qI, value.vF());
		P_0.WriteNumber(qu, value.vx());
		P_0.WriteNumber(qS, value.vp());
		P_0.WriteBoolean(qK, value.vg());
		P_0.WritePropertyName(qV);
		o__dup101307(P_0, value.va());
		P_0.WriteString(qs, value.ve());
		P_0.WriteString(qY, value.vt());
		P_0.WritePropertyName(qL);
		JsonSerializer.Serialize(P_0, value.vw(), QOo);
		P_0.WritePropertyName(qy);
		JsonSerializer.Serialize(P_0, value.vf(), QOo);
		P_0.WriteBoolean(qr, value.vA());
		P_0.WriteString(qT, value.vd());
		P_0.WriteString(qq, value.vO());
		P_0.WriteBoolean(qi, value.vH());
		P_0.WriteBoolean(qb, value.vU());
		P_0.WriteBoolean(qj, value.vc());
		P_0.WriteBoolean(qn, value.vh());
		P_0.WritePropertyName(qJ);
		o__dup101314(P_0, value.Qdj);
		P_0.WriteBoolean(qm, value.vu());
		P_0.WritePropertyName(qz);
		o__dup101314(P_0, value.vS());
		P_0.WriteString(qG, value.vV());
		P_0.WriteString(qP, value.vs());
		P_0.WriteString(io, value.vY());
		P_0.WriteString(iv, value.vL());
		P_0.WriteString(iR, value.vy());
		P_0.WriteString(iQ, value.vr());
		P_0.WriteString(iE, value.vT());
		P_0.WriteString(iW, value.vq());
		P_0.WriteString(ik, value.vi());
		P_0.WriteString(iB, value.vb());
		P_0.WriteString(iX, value.vj());
		P_0.WriteNumber(iZ, value.vn());
		P_0.WriteString(iN, value.vJ());
		P_0.WritePropertyName(il);
		o__dup101309(P_0, value.vm());
		P_0.WriteString(iC, value.vz());
		P_0.WritePropertyName(iM);
		o__dup101310(P_0, value.vG());
		P_0.WriteNumber(iD, value.vP());
		P_0.WriteNumber(iF, value.Ro());
		P_0.WritePropertyName(ix);
		o__dup101305(P_0, value.Rv());
		P_0.WritePropertyName(ip);
		o__dup101311(P_0, value.RR());
		P_0.WriteBoolean(ig, value.RQ());
		P_0.WriteBoolean(ia, value.RE());
		P_0.WriteBoolean(ie, value.RW());
		P_0.WriteBoolean(it, value.Rk());
		P_0.WriteBoolean(iw, value.RB());
		P_0.WriteBoolean(@if, value.RX());
		P_0.WriteBoolean(iA, value.RZ());
		P_0.WriteBoolean(id, value.RN());
		P_0.WriteBoolean(iO, value.Rl());
		P_0.WriteBoolean(iH, value.RC());
		P_0.WriteBoolean(iU, value.RM());
		P_0.WriteString(ic, value.RD());
		P_0.WriteBoolean(ih, value.Rx());
		P_0.WriteBoolean(iI, value.Rp());
		P_0.WriteBoolean(iu, value.Rg());
		P_0.WriteNumber(iS, value.Ra());
		P_0.WriteBoolean(iK, value.Re());
		P_0.WriteString(iV, value.Rt());
		P_0.WriteBoolean(@is, value.Rf());
		P_0.WriteNumber(iY, value.RA());
		P_0.WriteBoolean(iL, value.Rd());
		P_0.WriteBoolean(iy, value.RO());
		P_0.WriteBoolean(ir, value.RH());
		P_0.WriteString(iT, value.RU());
		P_0.WriteBoolean(iq, value.Rc());
		P_0.WritePropertyName(ii);
		o__dup101313(P_0, value.Rh());
		P_0.WritePropertyName(ib);
		o__dup101306(P_0, value.RI());
		P_0.WriteString(ij, value.Ru());
		P_0.WritePropertyName(@in);
		o__dup101308(P_0, value.RS());
		P_0.WriteBoolean(iJ, value.RK());
		P_0.WriteBoolean(im, value.RV());
		P_0.WriteBoolean(iz, value.Rs());
		P_0.WritePropertyName(iG);
		o__dup101314(P_0, value.Qdm);
		P_0.WriteBoolean(iP, value.RL());
		P_0.WriteBoolean(bo, value.Ry());
		P_0.WritePropertyName(bv);
		o__dup101314(P_0, value.Rr());
		P_0.WriteString(bR, value.RT());
		P_0.WriteBoolean(bQ, value.Rq());
		P_0.WriteBoolean(bE, value.Ri());
		P_0.WriteString(bW, value.Rb());
		P_0.WriteBoolean(bk, value.Rj());
		P_0.WriteBoolean(bB, value.Rn());
		P_0.WriteBoolean(bX, value.RJ());
		P_0.WriteBoolean(bZ, value.Rm());
		P_0.WritePropertyName(bN);
		o__dup101314(P_0, value.Rz());
		P_0.WriteBoolean(bl, value.RG());
		P_0.WriteString(bC, value.RP());
		P_0.WriteString(bM, value.Qo());
		P_0.WriteBoolean(bD, value.Qv());
		P_0.WriteBoolean(bF, value.QR());
		P_0.WriteString(bx, value.QQ());
		P_0.WriteNumber(bp, value.QE());
		P_0.WriteString(bg, value.QW());
		P_0.WriteNumber(ba, value.Qk());
		P_0.WriteString(be, value.QB());
		P_0.WritePropertyName(bt);
		o__dup101301(P_0, value.QX());
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Wc> H(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<Wc> jsonTypeInfo))
		{
			JsonObjectInfoValues<Wc> objectInfo = new JsonObjectInfoValues<Wc>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new Wc((string)array[0], (string)array[1], (string)array[2]),
				PropertyMetadataInitializer = delegate
				{
					return U(P_0);
				},
				ConstructorParameterMetadataInitializer = O,
				ConstructorAttributeProviderFactory = () => typeof(Wc).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = o__dup101303
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] U(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wc),
			Converter = null,
			Getter = (object obj) => ((Wc)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gq(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wc).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gq(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wc),
			Converter = null,
			Getter = (object obj) => ((Wc)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wc).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Wc),
			Converter = null,
			Getter = (object obj) => ((Wc)obj).Q(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gi(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Wc).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gi(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		return array;
	}

	private void o__dup101303(Utf8JsonWriter P_0, Wc? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(bw, value.v());
		P_0.WriteString(rG, value.R());
		P_0.WriteString(bf, value.Q());
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] O()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gq(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gi(),
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = true,
				DefaultValue = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<WU> c(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<WU> jsonTypeInfo))
		{
			JsonObjectInfoValues<WU> objectInfo = new JsonObjectInfoValues<WU>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] array) => new WU((string)array[0], (string)array[1], (string)array[2]),
				PropertyMetadataInitializer = delegate
				{
					return h(P_0);
				},
				ConstructorParameterMetadataInitializer = U,
				ConstructorAttributeProviderFactory = () => typeof(WU).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = o__dup101304
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] h(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WU),
			Converter = null,
			Getter = (object obj) => ((WU)obj).v(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WU).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WU),
			Converter = null,
			Getter = (object obj) => ((WU)obj).R(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gb(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WU).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gb(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WU),
			Converter = null,
			Getter = (object obj) => ((WU)obj).Q(),
			Setter = delegate
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcU());
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gj(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WU).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gj(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		return array;
	}

	private void o__dup101304(Utf8JsonWriter P_0, WU? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(rG, value.v());
		P_0.WriteString(bA, value.R());
		P_0.WriteString(bd, value.Q());
		P_0.WriteEndObject();
	}

	private static JsonParameterInfoValues[] U()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(),
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gb(),
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gj(),
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = true,
				DefaultValue = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<IReadOnlyList<WO>> I(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<WO>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<WO>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<WO>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101305
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<WO>, WO>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101305(Utf8JsonWriter P_0, IReadOnlyList<WO>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (WO item in value)
		{
			o__dup101294(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<QE>> u(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<QE>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<QE>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<QE>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101306
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<QE>, QE>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101306(Utf8JsonWriter P_0, IReadOnlyList<QE>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (QE item in value)
		{
			o__dup101295(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<Qt>> S(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<Qt>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<Qt>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<Qt>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101307
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<Qt>, Qt>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101307(Utf8JsonWriter P_0, IReadOnlyList<Qt>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (Qt item in value)
		{
			o__dup101296(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<P>> K(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<P>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<P>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<P>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101308
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<P>, P>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101308(Utf8JsonWriter P_0, IReadOnlyList<P>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (P item in value)
		{
			o__dup101297(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<vF>> V(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<vF>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<vF>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<vF>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101309
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<vF>, vF>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101309(Utf8JsonWriter P_0, IReadOnlyList<vF>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (vF item in value)
		{
			o__dup101298(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<WS>> s(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<WS>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<WS>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<WS>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101310
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<WS>, WS>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101310(Utf8JsonWriter P_0, IReadOnlyList<WS>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (WS item in value)
		{
			o__dup101299(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<WH>> Y(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<WH>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<WH>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<WH>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101311
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<WH>, WH>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101311(Utf8JsonWriter P_0, IReadOnlyList<WH>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (WH item in value)
		{
			o__dup101300(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<Wc>> L(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<Wc>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<Wc>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<Wc>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101312
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<Wc>, Wc>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101312(Utf8JsonWriter P_0, IReadOnlyList<Wc>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (Wc item in value)
		{
			o__dup101303(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<WU>> y(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<WU>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<WU>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<WU>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101313
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<WU>, WU>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101313(Utf8JsonWriter P_0, IReadOnlyList<WU>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (WU item in value)
		{
			o__dup101304(P_0, item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<string>> r(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<IReadOnlyList<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<string>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<string>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup101314
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<string>, string>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101314(Utf8JsonWriter P_0, IReadOnlyList<string>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (string item in value)
		{
			P_0.WriteStringValue(item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<DateOnly> T(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<DateOnly> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateOnly>(P_0, JsonMetadataServices.DateOnlyConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DateOnly?> q(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<DateOnly?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<DateOnly>(P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateOnly?>(P_0, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DateTimeOffset> i(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<DateTimeOffset> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTimeOffset>(P_0, JsonMetadataServices.DateTimeOffsetConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DateTimeOffset?> b(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<DateTimeOffset?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<DateTimeOffset>(P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTimeOffset?>(P_0, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> j(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(P_0, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> n(JsonSerializerOptions P_0)
	{
		if (!o__dup101315(P_0, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(P_0, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	[SpecialName]
	[CompilerGenerated]
	public static Wu j()
	{
		return rj;
	}

	public Wu()
		: base(null)
	{
	}

	public Wu(JsonSerializerOptions P_0)
		: base(P_0)
	{
	}

	private static bool o__dup101315<TJsonMetadataType>(JsonSerializerOptions P_0, out JsonTypeInfo<TJsonMetadataType> P_1)
	{
		JsonConverter jsonConverter = o__dup101316(typeof(TJsonMetadataType), P_0);
		if (jsonConverter != null)
		{
			P_1 = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(P_0, jsonConverter);
			return true;
		}
		P_1 = null;
		return false;
	}

	private static JsonConverter? o__dup101316(Type P_0, JsonSerializerOptions P_1)
	{
		for (int num = 0; num < P_1.Converters.Count; num++)
		{
			JsonConverter jsonConverter = P_1.Converters[num];
			if (jsonConverter != null && jsonConverter.CanConvert(P_0))
			{
				return o__dup101317(P_0, jsonConverter, P_1, false);
			}
		}
		return null;
	}

	private static JsonConverter o__dup101317(Type P_0, JsonConverter P_1, JsonSerializerOptions P_2, bool P_3 = true)
	{
		if (P_3 && !P_1.CanConvert(P_0))
		{
			throw new InvalidOperationException(string.Format(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gn(), P_1.GetType(), P_0));
		}
		if (P_1 is JsonConverterFactory jsonConverterFactory)
		{
			P_1 = jsonConverterFactory.CreateConverter(P_0, P_2);
			if (P_1 == null || P_1 is JsonConverterFactory)
			{
				throw new InvalidOperationException(string.Format(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gJ(), jsonConverterFactory.GetType()));
			}
		}
		return P_1;
	}

	public override JsonTypeInfo? GetTypeInfo(Type P_0)
	{
		Options.TryGetTypeInfo(P_0, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	private JsonTypeInfo? v__dup101319(Type P_0, JsonSerializerOptions P_1)
	{
		if (P_0 == typeof(bool))
		{
			return o__dup101293(P_1);
		}
		if (P_0 == typeof(bool?))
		{
			return v__dup101318(P_1);
		}
		if (P_0 == typeof(double))
		{
			return R__dup101320(P_1);
		}
		if (P_0 == typeof(double?))
		{
			return Q__dup101321(P_1);
		}
		if (P_0 == typeof(float))
		{
			return E__dup101322(P_1);
		}
		if (P_0 == typeof(AppBehaviour))
		{
			return W__dup101323(P_1);
		}
		if (P_0 == typeof(WO))
		{
			return k__dup101324(P_1);
		}
		if (P_0 == typeof(QE))
		{
			return X__dup101327(P_1);
		}
		if (P_0 == typeof(Qt))
		{
			return N__dup101330(P_1);
		}
		if (P_0 == typeof(P))
		{
			return C__dup101333(P_1);
		}
		if (P_0 == typeof(ReminderRepeat))
		{
			return D(P_1);
		}
		if (P_0 == typeof(vF))
		{
			return F(P_1);
		}
		if (P_0 == typeof(WS))
		{
			return p(P_1);
		}
		if (P_0 == typeof(WH))
		{
			return a(P_1);
		}
		if (P_0 == typeof(IslandPosition))
		{
			return t(P_1);
		}
		if (P_0 == typeof(IslandShape))
		{
			return w(P_1);
		}
		if (P_0 == typeof(Wh))
		{
			return f(P_1);
		}
		if (P_0 == typeof(WI))
		{
			return d(P_1);
		}
		if (P_0 == typeof(Wc))
		{
			return H(P_1);
		}
		if (P_0 == typeof(WU))
		{
			return c(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<WO>))
		{
			return I(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<QE>))
		{
			return u(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<Qt>))
		{
			return S(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<P>))
		{
			return K(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<vF>))
		{
			return V(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<WS>))
		{
			return s(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<WH>))
		{
			return Y(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<Wc>))
		{
			return L(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<WU>))
		{
			return y(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<string>))
		{
			return r(P_1);
		}
		if (P_0 == typeof(DateOnly))
		{
			return T(P_1);
		}
		if (P_0 == typeof(DateOnly?))
		{
			return q(P_1);
		}
		if (P_0 == typeof(DateTimeOffset))
		{
			return i(P_1);
		}
		if (P_0 == typeof(DateTimeOffset?))
		{
			return b(P_1);
		}
		if (P_0 == typeof(int))
		{
			return j(P_1);
		}
		if (P_0 == typeof(string))
		{
			return n(P_1);
		}
		return null;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type P_0, JsonSerializerOptions P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in v
		return this.v__dup101319(P_0, P_1);
	}
}
