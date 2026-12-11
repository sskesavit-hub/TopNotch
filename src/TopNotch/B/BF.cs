using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Services;
using W;
using Z;

namespace B;

public sealed class BF : IDisposable
{
	private struct o
	{
		public byte RKG;

		public byte RKP;

		public byte RVo;

		public byte RVv;

		public int RVR;

		public int RVQ;
	}

	private const int vBn = 20;

	private const int vBJ = 10;

	private static readonly TimeSpan vBm = TimeSpan.FromSeconds(60L);

	private readonly Timer vBz;

	private bool vBG;

	private bool vBP;

	[CompilerGenerated]
	private BD vXo;

	[CompilerGenerated]
	private Action<PowerEvent>? vXv;

	private readonly object vXR = new object();

	private bool vXQ;

	private bool vXE;

	[SpecialName]
	[CompilerGenerated]
	public BD o__dup100335()
	{
		return vXo;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100336(BD P_0)
	{
		vXo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100337(Action<PowerEvent>? P_0)
	{
		Action<PowerEvent> action = vXv;
		Action<PowerEvent> action2;
		do
		{
			action2 = action;
			Action<PowerEvent> value = (Action<PowerEvent>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vXv, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<PowerEvent>? P_0)
	{
		Action<PowerEvent> action = vXv;
		Action<PowerEvent> action2;
		do
		{
			action2 = action;
			Action<PowerEvent> value = (Action<PowerEvent>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vXv, value, action2);
		}
		while ((object)action != action2);
	}

	public BF()
	{
		o__dup100336(o__dup100339(out bool flag));
		vBG = o__dup100335().v() <= 20 && !o__dup100335().R();
		vBP = o__dup100335().v() <= 10 && !o__dup100335().R();
		vXQ = !flag;
		vBz = new Timer(delegate
		{
			v();
		}, null, vXQ ? vBm : Timeout.InfiniteTimeSpan, vXQ ? vBm : Timeout.InfiniteTimeSpan);
	}

	private void v()
	{
		try
		{
			R();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SK() + ex.Message);
		}
	}

	public void R()
	{
		BD bD = o__dup100335();
		BD bD2 = o__dup100339(out bool flag);
		o__dup100336(bD2);
		o__dup100338(!flag);
		if (!bD2.o())
		{
			return;
		}
		PowerEvent powerEvent = PowerEvent.None;
		if (bD2.R() && !bD.R())
		{
			powerEvent = PowerEvent.PluggedIn;
			vBG = (vBP = false);
		}
		else if (!bD2.R() && bD.R())
		{
			powerEvent = PowerEvent.Unplugged;
		}
		else if (!bD2.R() && bD2.v() <= 10 && !vBP)
		{
			powerEvent = PowerEvent.CriticalBattery;
			vBP = true;
		}
		else if (!bD2.R() && bD2.v() <= 20 && !vBG)
		{
			powerEvent = PowerEvent.LowBattery;
			vBG = true;
		}
		if (powerEvent == PowerEvent.None && bD2.v() == bD.v())
		{
			return;
		}
		try
		{
			vXv?.Invoke(powerEvent);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SV() + ex.Message);
		}
	}

	private void o__dup100338(bool P_0)
	{
		lock (vXR)
		{
			if (!vXE && vXQ != P_0)
			{
				vXQ = P_0;
				TimeSpan timeSpan = (P_0 ? vBm : Timeout.InfiniteTimeSpan);
				vBz.Change(timeSpan, timeSpan);
			}
		}
	}

	private static BD o__dup100339(out bool P_0)
	{
		P_0 = false;
		if (!o__dup100340(out o o2))
		{
			return new BD(false, 0, true, false);
		}
		P_0 = (o2.RKP & 0x80) != 0 && o2.RKP != byte.MaxValue;
		bool num = (o2.RKP & 0x80) == 0 && o2.RKP != byte.MaxValue;
		int num2 = ((o2.RVo != byte.MaxValue) ? o2.RVo : 0);
		bool flag = o2.RKG == 1;
		bool flag2 = (o2.RKP & 8) != 0;
		int rVR = o2.RVR;
		return new BD(num, num2, flag, flag2, flag ? (-1) : rVR);
	}

	public void Dispose()
	{
		lock (vXR)
		{
			vXE = true;
			vBz.Dispose();
		}
	}

	[DllImport("kernel32.dll", EntryPoint = "GetSystemPowerStatus")]
	private static extern bool o__dup100340(out o P_0);

	[CompilerGenerated]
	private void o__dup100341(object? P_0)
	{
		v();
	}
}
internal static class Bf
{
	private const int vZS = 76;

	private const int vZK = 77;

	private const int vZV = 78;

	private const int vZs = 79;

	public static string o(string P_0)
	{
		Directory.CreateDirectory(P_0);
		int sourceX = o(76);
		int sourceY = o(77);
		int width = Math.Max(1, o(78));
		int height = Math.Max(1, o(79));
		using Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.CopyFromScreen(sourceX, sourceY, 0, 0, bitmap.Size);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KH());
		defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KA());
		string text = Path.Combine(P_0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text2 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AC();
		int num = 2;
		while (File.Exists(text2))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(text);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KU());
			text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			num++;
		}
		bitmap.Save(text2, ImageFormat.Png);
		return text2;
	}

	public static void o()
	{
		Zp.o__dup100762(91, 16, 83);
	}

	[DllImport("user32.dll", EntryPoint = "GetSystemMetrics")]
	private static extern int o(int P_0);
}
