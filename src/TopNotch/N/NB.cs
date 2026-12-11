using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using W;
using X;
using Z;

namespace N;

internal static class NB
{
	private static readonly object vGE = new object();

	private static Et vGW = new Et();

	private static volatile bool vGk;

	private static long vGB;

	[SpecialName]
	private static string o()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dc());
	}

	public static WI o(WI P_0)
	{
		lock (vGE)
		{
			vGW = E();
			Ew.o o = Ew.o__dup597(vGW, P_0.p(), DateTimeOffset.Now);
			vGW = o.R();
			vGk = false;
			vGB = 0L;
			NB.o(vGW);
			if (!o.Q())
			{
				return P_0;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHz());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.p());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHG());
			defaultInterpolatedStringHandler.AppendFormatted(o.v());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHP());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			string text = XH.v(P_0.p());
			bool flag = text != null && text == P_0.g();
			WI wI = P_0.Qa();
			wI.v__dup100294(o.v());
			wI.R__dup100300(flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY() : P_0.g());
			wI.Qp();
			return wI;
		}
	}

	public static void o(string P_0)
	{
		lock (vGE)
		{
			vGW = Ew.v__dup600(vGW, P_0, DateTimeOffset.Now);
			vGk = vGW.v().Length > 0;
			o(vGW);
		}
	}

	public static void v()
	{
		long tickCount = Environment.TickCount64;
		if (!vGk && tickCount < vGB)
		{
			return;
		}
		lock (vGE)
		{
			DateTimeOffset now = DateTimeOffset.Now;
			Et et = (vGk ? Ew.o__dup598(vGW, now) : vGW);
			et = Ew.v__dup601(et, now);
			vGB = tickCount + (long)Ew.Dl.TotalMilliseconds;
			if ((object)et != vGW)
			{
				vGW = et;
				vGk = vGW.v().Length > 0;
				o(vGW);
			}
		}
	}

	public static void R()
	{
		lock (vGE)
		{
			vGW = Ew.v__dup602(vGW);
			vGk = false;
			vGB = long.MaxValue;
			o(vGW);
		}
	}

	public static string? Q()
	{
		lock (vGE)
		{
			if (vGW.k().Length == 0)
			{
				return null;
			}
			string result = vGW.k();
			vGW = Ew.R(vGW);
			o(vGW);
			return result;
		}
	}

	private static Et E()
	{
		try
		{
			if (File.Exists(o()))
			{
				return JsonSerializer.Deserialize(File.ReadAllText(o()), NX.W().QUT) ?? new Et();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUo() + ex.Message);
		}
		return new Et();
	}

	private static void o(Et P_0)
	{
		try
		{
			Directory.CreateDirectory(ZP.vJG);
			string text = o() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lB();
			File.WriteAllText(text, JsonSerializer.Serialize(P_0, NX.W().QUT));
			File.Move(text, o(), overwrite: true);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUv() + ex.Message);
		}
	}
}
