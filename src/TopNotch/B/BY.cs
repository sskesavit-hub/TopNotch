using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using N;
using Q;
using W;
using Z;
using v;

namespace B;

internal sealed class BY : IDisposable
{
	private struct o
	{
		public byte RyL;

		public byte Ryy;

		public byte Ryr;

		public byte RyT;

		public int Ryq;

		public int Ryi;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v Ryb = new v();

		public static Func<int, bool> Ryj;

		public static Func<(string Name, double Value), (string Name, double Value)> Ryn;

		public static Func<EF, string> RyJ;

		public static Func<(string Name, double Value), double> Rym;

		internal bool o(int P_0)
		{
			return P_0 > 0;
		}

		internal (string Name, double Value) o((string Name, double Value) i)
		{
			return (Name: i.Name, Value: i.Value);
		}

		internal string o(EF P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AT());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		internal double v__dup101283((string Name, double Value) i)
		{
			return i.Value;
		}

		internal bool o()
		{
			int num;
			if (BY.o__dup101280(out o o2))
			{
				num = (vl.o(o2.Ryy) ? 1 : 0);
				if (num == 0)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSb());
				}
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}
	}

	public const double vlO = 0.9;

	public const double vlH = 0.1;

	private readonly Stopwatch vlU = Stopwatch.StartNew();

	private double vlc = -10.0;

	private ulong vlh;

	private ulong vlI;

	private ulong vlu;

	private IReadOnlyList<QY> vlS = Array.Empty<QY>();

	private double vlK;

	private nint vlV;

	private nint vls;

	private nint vlY;

	private nint vlL;

	private readonly ZB vly = new ZB();

	private bool vlr;

	private int vlT;

	private bool vlq;

	private bool vli;

	private long? vlb;

	private bool vlj;

	private string vln = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private volatile int[] vlJ = Array.Empty<int>();

	private int vlm;

	private volatile bool vlz;

	[CompilerGenerated]
	private Bs vlG = Bs.vld;

	private static readonly Lazy<bool> vlP = new Lazy<bool>(() =>
	{
		int num;
		if (o__dup101280(out var o2))
		{
			num = (vl.o(o2.Ryy) ? 1 : 0);
			if (num == 0)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSb());
			}
		}
		else
		{
			num = 1;
		}
		return (byte)num != 0;
	});

	[SpecialName]
	[CompilerGenerated]
	public Bs o__dup101274()
	{
		return vlG;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101275(Bs P_0)
	{
		vlG = P_0;
	}

	public void o__dup101276(int P_0, int P_1, int P_2)
	{
		if (!o__dup101277(vlJ, P_0, P_1, P_2))
		{
			vlJ = new int[3] { P_0, P_1, P_2 }.Where((int num) => num > 0).Distinct().ToArray();
		}
	}

	private static bool o__dup101277(int[] P_0, int P_1, int P_2, int P_3)
	{
		InlineArray3<int> buffer = default;
		NC.v__dup100016<InlineArray3<int>, int>(ref buffer, 0) = P_1;
		NC.v__dup100016<InlineArray3<int>, int>(ref buffer, 1) = P_2;
		NC.v__dup100016<InlineArray3<int>, int>(ref buffer, 2) = P_3;
		ReadOnlySpan<int> readOnlySpan = NC.o__dup100015<InlineArray3<int>, int>(in buffer, 3);
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			int num = readOnlySpan[i];
			if (num > 0 && Array.IndexOf(P_0, num) < 0)
			{
				return false;
			}
		}
		foreach (int num2 in P_0)
		{
			if (num2 != P_1 && num2 != P_2 && num2 != P_3)
			{
				return false;
			}
		}
		return true;
	}

	public void o__dup101278(double P_0)
	{
		double totalSeconds = vlU.Elapsed.TotalSeconds;
		if (totalSeconds - vlc < P_0 || vlz || Interlocked.CompareExchange(ref vlm, 1, 0) != 0)
		{
			return;
		}
		vlc = totalSeconds;
		Task.Run(() =>
		{
			try
			{
				v__dup101281();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VH() + ex.Message);
			}
			finally
			{
				if (vlz)
				{
					N();
				}
				Volatile.Write(ref vlm, 0);
			}
		});
	}

	private void v__dup101281()
	{
		k();
		float num = R();
		(float Percent, double UsedGb, double TotalGb) tuple = E();
		float item = tuple.Percent;
		double item2 = tuple.UsedGb;
		double item3 = tuple.TotalGb;
		(double Down, double Up) tuple2 = W();
		double item4 = tuple2.Down;
		double item5 = tuple2.Up;
		float? num2 = B();
		o__dup101275(new Bs(num, num2, item, item4, item5, item2, item3, X(), Z()));
		if (!vlr && vlq && ++vlT >= 3)
		{
			vlr = true;
			string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vx();
			float? num3 = o__dup101274().B();
			string text2;
			if (num3.HasValue)
			{
				float valueOrDefault = num3.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vg());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vp();
			}
			string text3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Va();
			num3 = o__dup101274().X();
			string text4;
			if (num3.HasValue)
			{
				float valueOrDefault2 = num3.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vg());
				text4 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				text4 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vp();
			}
			WA.o__dup100001(text + text2 + text3 + text4);
		}
	}

	private float R()
	{
		float? num = Q();
		if (vli && vls != 0)
		{
			List<(string, double)> list = ZV.h(vls);
			if (list != null && list.Count >= 1)
			{
				double? num2 = Ef.o(list[0].Item2);
				if (num2.HasValue)
				{
					double valueOrDefault = num2.GetValueOrDefault();
					return (float)valueOrDefault;
				}
			}
		}
		return num ?? o__dup101274().o();
	}

	private float? Q()
	{
		if (!ZV.o__dup100952(out var zL, out var zL2, out var zL3))
		{
			return null;
		}
		bool flag = vlI == 0;
		double? num = Ef.o(zL.o() - vlh, zL2.o() - vlI, zL3.o() - vlu);
		vlh = zL.o();
		vlI = zL2.o();
		vlu = zL3.o();
		if (!flag && num.HasValue)
		{
			return (float)num.Value;
		}
		return null;
	}

	private static (float Percent, double UsedGb, double TotalGb) E()
	{
		Zy zy = new Zy
		{
			vbh = (uint)Marshal.SizeOf<Zy>()
		};
		if (!ZV.o__dup100953(ref zy))
		{
			return (Percent: 0f, UsedGb: 0.0, TotalGb: 0.0);
		}
		ulong num = ((zy.vbu > zy.vbS) ? (zy.vbu - zy.vbS) : 0);
		return (Percent: (float)Ef.o(zy.vbu, zy.vbS), UsedGb: (double)num / 1073741824.0, TotalGb: (double)zy.vbu / 1073741824.0);
	}

	private (double Down, double Up) W()
	{
		IReadOnlyList<QY> readOnlyList = QL.o__dup316(ZN.o());
		double totalSeconds = vlU.Elapsed.TotalSeconds;
		(double Down, double Up) result = QL.o__dup317(vlS, readOnlyList, totalSeconds - vlK);
		vlS = readOnlyList;
		vlK = totalSeconds;
		return result;
	}

	private void k()
	{
		vli = false;
		if (!vlq)
		{
			vlq = true;
			if (ZV.o__dup100955(0, 0, out vlV) != 0)
			{
				vlV = 0;
				return;
			}
			if (ZV.o__dup100956(vlV, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ve(), 0, out vls) != 0)
			{
				vls = 0;
			}
			if (ZV.o__dup100956(vlV, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vt(), 0, out vlY) != 0)
			{
				vlY = 0;
			}
			if (ZV.o__dup100956(vlV, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vw(), 0, out vlL) != 0)
			{
				vlL = 0;
			}
			if (vls == 0 && vlY == 0 && vlL == 0)
			{
				ZV.H(vlV);
				vlV = 0;
			}
			else
			{
				ZV.O(vlV);
			}
		}
		else if (vlV != 0)
		{
			vli = ZV.O(vlV) == 0;
		}
	}

	private float? B()
	{
		if (vlV == 0 || vlY == 0)
		{
			return null;
		}
		if (!vli)
		{
			return o__dup101274().v();
		}
		IReadOnlyList<EF> readOnlyList = Ex.o__dup680(from i in ZV.h(vlY)
			select (Name: i.Name, Value: i.Value), vlJ);
		o__dup101279(readOnlyList);
		EF? eF = Ex.o__dup681(readOnlyList, vlb);
		if (eF.HasValue)
		{
			EF valueOrDefault = eF.GetValueOrDefault();
			vlb = valueOrDefault.o();
			vlj = valueOrDefault.R() > 0.0;
			return (float)valueOrDefault.v();
		}
		return o__dup101274().v();
	}

	private void o__dup101279(IReadOnlyList<EF> P_0)
	{
		string text = string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), P_0.Select((EF eF) =>
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AT());
			defaultInterpolatedStringHandler.AppendFormatted(eF.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
		if (!(text == vln))
		{
			vln = text;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vf() + text);
		}
	}

	private float? X()
	{
		if (vlV == 0 || vlL == 0 || !vli || !vlP.Value)
		{
			return null;
		}
		double? num = vl.o(from i in ZV.h(vlL)
			select i.Value);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			return (float)valueOrDefault;
		}
		return null;
	}

	[DllImport("kernel32.dll", EntryPoint = "GetSystemPowerStatus")]
	private static extern bool o__dup101280(out o P_0);

	private float? Z()
	{
		try
		{
			ulong num = vly.o__dup100147(vlb);
			if (num == 0L && !vlj)
			{
				num = vly.o__dup100147();
			}
			double? num2 = vl.o(num);
			float? result;
			if (num2.HasValue)
			{
				double valueOrDefault = num2.GetValueOrDefault();
				result = (float)valueOrDefault;
			}
			else
			{
				result = null;
			}
			return result;
		}
		catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException) ? true : false)
		{
			return null;
		}
	}

	public static string v__dup101282(double P_0)
	{
		if (!(P_0 >= 1048576.0))
		{
			if (P_0 >= 1024.0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler.AppendFormatted(P_0 / 1024.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vd());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VO());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler3.AppendFormatted(P_0 / 1048576.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
		defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VA());
		return defaultInterpolatedStringHandler3.ToStringAndClear();
	}

	public void Dispose()
	{
		vlz = true;
		if (Interlocked.CompareExchange(ref vlm, 1, 0) == 0)
		{
			N();
		}
	}

	private void N()
	{
		if (vlV != 0)
		{
			ZV.H(vlV);
		}
		vlV = 0;
		vly.Dispose();
	}

	[CompilerGenerated]
	private void l()
	{
		try
		{
			v__dup101281();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VH() + ex.Message);
		}
		finally
		{
			if (vlz)
			{
				N();
			}
			Volatile.Write(ref vlm, 0);
		}
	}
}
internal static class By
{
	public const string vCa = "9MXCRL0XBGPH";

	public const string vCe = "ms-windows-store://pdp/?ProductId=9MXCRL0XBGPH&cid=trial-app";

	public const string vCt = "ms-windows-store://review/?ProductId=9MXCRL0XBGPH";

	public const string vCw = "mailto:info@notchpixel.com";

	public const string vCf = "https://discord.gg/jyW4jdk8Kz";

	public const string vCA = "https://notchpixel.com/partners";

	public const string vCd = "https://notchpixel.com/deck?get=app";

	public const string vCO = "https://apps.apple.com/app/id6832439046";

	public const string vCH = "https://play.google.com/store/apps/details?id=com.notchpixel.deck";

	public const string vCU = "https://notchpixel.com/?ref=app-share";
}
