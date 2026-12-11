using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Services;
using W;
using Z;
using o;

namespace B;

internal sealed class BB : IEquatable<BB>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct o
	{
		public JsonElement RuL;
	}

	[CompilerGenerated]
	private  bool vkg;

	[CompilerGenerated]
	private  bool vka;

	[CompilerGenerated]
	private  int vke;

	[CompilerGenerated]
	private  bool vkt;

	[CompilerGenerated]
	private  string vkw;

	public static readonly BB vkf = new BB(false, false, 4455, false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	[CompilerGenerated]
	private Type QHt
	{
		[CompilerGenerated]
		get
		{
			return typeof(BB);
		}
	}

	public BB(bool P_0, bool P_1, int P_2, bool P_3, string P_4)
	{
		vkg = P_0;
		vka = P_1;
		vke = P_2;
		vkt = P_3;
		vkw = P_4;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vkg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100188(bool P_0)
	{
		vkg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vka;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vka = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return vke;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100189(int P_0)
	{
		vke = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vkt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vkt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return vkw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100190(string P_0)
	{
		vkw = P_0;
	}

	[SpecialName]
	private static string k()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Im());
	}

	[SpecialName]
	private static string B()
	{
		return Path.Combine(k(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iz(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IG(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IP());
	}

	public static BB X()
	{
		try
		{
			if (!Directory.Exists(k()))
			{
				return vkf;
			}
			if (!File.Exists(B()))
			{
				return new BB(true, false, 4455, false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(B()));
			o o2 = default;
			o2.RuL = jsonDocument.RootElement;
			int num = ((o2.RuL.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uo(), out var value) && value.TryGetInt32(out var value2)) ? value2 : 4455);
			string text = ((o2.RuL.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uv(), out var value3) && value3.ValueKind == JsonValueKind.String) ? (value3.GetString() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return new BB(true, o__dup100193(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uR(), ref o2), num, o__dup100193(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uQ(), ref o2), text);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uE() + ex.Message);
			return new BB(true, false, 4455, false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
	}

	public string Z()
	{
		if (v())
		{
			if (R())
			{
				return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uW(), Q());
			}
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uk());
		}
		return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uB());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uX());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
		if (o__dup100191(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup100191(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uZ());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uN());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ul());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uC());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uM());
		P_0.Append((object?)W());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BB? P_0, BB? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BB? P_0, BB? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(QHt) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vkg)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vka)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vke)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vkt)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vkw);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as BB);
	}

	[CompilerGenerated]
	public bool Equals(BB? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHt == P_0.QHt && EqualityComparer<bool>.Default.Equals(vkg, P_0.vkg) && EqualityComparer<bool>.Default.Equals(vka, P_0.vka) && EqualityComparer<int>.Default.Equals(vke, P_0.vke) && EqualityComparer<bool>.Default.Equals(vkt, P_0.vkt))
			{
				return EqualityComparer<string>.Default.Equals(vkw, P_0.vkw);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public BB N()
	{
		return new BB(this);
	}

	[CompilerGenerated]
	private BB(BB P_0)
	{
		vkg = P_0.vkg;
		vka = P_0.vka;
		vke = P_0.vke;
		vkt = P_0.vkt;
		vkw = P_0.vkw;
	}

	[CompilerGenerated]
	public void o__dup100192(out bool P_0, out bool P_1, out int P_2, out bool P_3, out string P_4)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
	}

	[CompilerGenerated]
	internal static bool o__dup100193(string P_0, ref o P_1)
	{
		if (P_1.RuL.TryGetProperty(P_0, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}
}
public sealed class Bb : IEquatable<Bb>
{
	[CompilerGenerated]
	private  string vMg;

	[CompilerGenerated]
	private  double vMa;

	[CompilerGenerated]
	private  double vMe;

	[CompilerGenerated]
	private  double vMt;

	[CompilerGenerated]
	private  WeatherIcon vMw;

	[CompilerGenerated]
	private  bool vMf;

	[CompilerGenerated]
	private  DateTimeOffset vMA;

	[CompilerGenerated]
	private  bool vMd;

	[CompilerGenerated]
	private  string vMO;

	[CompilerGenerated]
	private  int vMH;

	[CompilerGenerated]
	private  bool vMU;

	[CompilerGenerated]
	private  DateTime? vMc;

	[CompilerGenerated]
	private  DateTime? vMh;

	[CompilerGenerated]
	private  TimeSpan vMI;

	[CompilerGenerated]
	private  int? vMu;

	[CompilerGenerated]
	private  double? vMS;

	public static readonly Bb vMK = new Bb(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 0.0, 0.0, 0.0, WeatherIcon.Cloud, false, default, false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	[CompilerGenerated]
	private Type QHI
	{
		[CompilerGenerated]
		get
		{
			return typeof(Bb);
		}
	}

	public Bb(string P_0, double P_1, double P_2, double P_3, WeatherIcon P_4, bool P_5, DateTimeOffset P_6, bool P_7 = false, string P_8 = "", int P_9 = -1, bool P_10 = true, DateTime? P_11 = null, DateTime? P_12 = null, TimeSpan P_13 = default(TimeSpan), int? P_14 = null, double? P_15 = null)
	{
		vMg = P_0;
		vMa = P_1;
		vMe = P_2;
		vMt = P_3;
		vMw = P_4;
		vMf = P_5;
		vMA = P_6;
		vMd = P_7;
		vMO = P_8;
		vMH = P_9;
		vMU = P_10;
		vMc = P_11;
		vMh = P_12;
		vMI = P_13;
		vMu = P_14;
		vMS = P_15;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vMg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vMg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return vMa;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		vMa = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return vMe;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		vMe = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double E()
	{
		return vMt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(double P_0)
	{
		vMt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public WeatherIcon W()
	{
		return vMw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(WeatherIcon P_0)
	{
		vMw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return vMf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vMf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset B()
	{
		return vMA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		vMA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool X()
	{
		return vMd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vMd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Z()
	{
		return vMO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vMO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int N()
	{
		return vMH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vMH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool l()
	{
		return vMU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vMU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTime? C()
	{
		return vMc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTime? P_0)
	{
		vMc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTime? M()
	{
		return vMh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(DateTime? P_0)
	{
		vMh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan D()
	{
		return vMI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TimeSpan P_0)
	{
		vMI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? F()
	{
		return vMu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int? P_0)
	{
		vMu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double? x()
	{
		return vMS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double? P_0)
	{
		vMS = P_0;
	}

	[SpecialName]
	public bool p()
	{
		return v().Length > 0;
	}

	public WeatherIcon v(DateTimeOffset P_0)
	{
		if (N() >= 0)
		{
			return Bj.o__dup100448(N(), L.o(L.o(P_0, D()), C(), M(), l()));
		}
		return W();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sB());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sX());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sZ());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sN());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sl());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sC());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fb());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sM());
		P_0.Append(X().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KW());
		P_0.Append((object?)Z());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sD());
		P_0.Append(N().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sF());
		P_0.Append(l().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sx());
		P_0.Append(C().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sp());
		P_0.Append(M().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sg());
		P_0.Append(D().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sa());
		P_0.Append(F().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.se());
		P_0.Append(x().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.st());
		P_0.Append(p().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Bb? P_0, Bb? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Bb? P_0, Bb? P_1)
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
		return (((((((((((((((EqualityComparer<Type>.Default.GetHashCode(QHI) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vMg)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vMa)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vMe)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vMt)) * -1521134295 + EqualityComparer<WeatherIcon>.Default.GetHashCode(vMw)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vMf)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(vMA)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vMd)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vMO)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vMH)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vMU)) * -1521134295 + EqualityComparer<DateTime?>.Default.GetHashCode(vMc)) * -1521134295 + EqualityComparer<DateTime?>.Default.GetHashCode(vMh)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(vMI)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(vMu)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(vMS);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Bb);
	}

	[CompilerGenerated]
	public bool Equals(Bb? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHI == P_0.QHI && EqualityComparer<string>.Default.Equals(vMg, P_0.vMg) && EqualityComparer<double>.Default.Equals(vMa, P_0.vMa) && EqualityComparer<double>.Default.Equals(vMe, P_0.vMe) && EqualityComparer<double>.Default.Equals(vMt, P_0.vMt) && EqualityComparer<WeatherIcon>.Default.Equals(vMw, P_0.vMw) && EqualityComparer<bool>.Default.Equals(vMf, P_0.vMf) && EqualityComparer<DateTimeOffset>.Default.Equals(vMA, P_0.vMA) && EqualityComparer<bool>.Default.Equals(vMd, P_0.vMd) && EqualityComparer<string>.Default.Equals(vMO, P_0.vMO) && EqualityComparer<int>.Default.Equals(vMH, P_0.vMH) && EqualityComparer<bool>.Default.Equals(vMU, P_0.vMU) && EqualityComparer<DateTime?>.Default.Equals(vMc, P_0.vMc) && EqualityComparer<DateTime?>.Default.Equals(vMh, P_0.vMh) && EqualityComparer<TimeSpan>.Default.Equals(vMI, P_0.vMI) && EqualityComparer<int?>.Default.Equals(vMu, P_0.vMu))
			{
				return EqualityComparer<double?>.Default.Equals(vMS, P_0.vMS);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Bb g()
	{
		return new Bb(this);
	}

	[CompilerGenerated]
	private Bb(Bb P_0)
	{
		vMg = P_0.vMg;
		vMa = P_0.vMa;
		vMe = P_0.vMe;
		vMt = P_0.vMt;
		vMw = P_0.vMw;
		vMf = P_0.vMf;
		vMA = P_0.vMA;
		vMd = P_0.vMd;
		vMO = P_0.vMO;
		vMH = P_0.vMH;
		vMU = P_0.vMU;
		vMc = P_0.vMc;
		vMh = P_0.vMh;
		vMI = P_0.vMI;
		vMu = P_0.vMu;
		vMS = P_0.vMS;
	}

	[CompilerGenerated]
	public void o(out string P_0, out double P_1, out double P_2, out double P_3, out WeatherIcon P_4, out bool P_5, out DateTimeOffset P_6, out bool P_7, out string P_8, out int P_9, out bool P_10, out DateTime? P_11, out DateTime? P_12, out TimeSpan P_13, out int? P_14, out double? P_15)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
		P_7 = X();
		P_8 = Z();
		P_9 = N();
		P_10 = l();
		P_11 = C();
		P_12 = M();
		P_13 = D();
		P_14 = F();
		P_15 = x();
	}
}
