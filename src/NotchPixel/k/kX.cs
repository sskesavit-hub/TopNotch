using System;
using System.Collections.Generic;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using NotchPixel.Core.Displays;
using SkiaSharp;
using W;
using X;

namespace k;

public sealed class kX : IDisposable
{
	[CompilerGenerated]
	private sealed class o
	{
		public kX Rec;

		public string Reh;

		public int ReI;

		internal void o__dup101951()
		{
			try
			{
				int? num = Rec.mG?.o__dup100874(Reh);
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					if (Volatile.Read(in Rec.zk) == ReI && !(Rec.v__dup101948().v() != Reh))
					{
						Rec.o__dup101941(new kB(true, Math.Clamp(valueOrDefault, 0, 100)));
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcI() + ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public kX Reu;

		public EX ReS;

		internal void o()
		{
			try
			{
				int? num = Reu.mG?.o__dup100874(ReS.v());
				if (!num.HasValue)
				{
					return;
				}
				int valueOrDefault = num.GetValueOrDefault();
				if (Volatile.Read(in Reu.zl) == 0 && !(Reu.v__dup101948().v() != ReS.v()))
				{
					valueOrDefault = Math.Clamp(valueOrDefault, 0, 100);
					if (valueOrDefault != Reu.o__dup101940().v())
					{
						Reu.o__dup101941(new kB(true, valueOrDefault));
						Reu.zZ?.Invoke();
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcI() + ex.Message);
			}
			finally
			{
				Volatile.Write(ref Reu.zW, 0);
			}
		}
	}

	private const string mm = "root\\WMI";

	private ManagementEventWatcher? mz;

	private kH? mG;

	private bool mP;

	private volatile string? zo;

	private volatile string? zv;

	private readonly object zR = new object();

	private EX zQ = EX.Cj;

	private int zE;

	private int zW;

	private int zk;

	private const long zB = 2000L;

	[CompilerGenerated]
	private kB zX = new kB(false, 0);

	[CompilerGenerated]
	private Action? zZ;

	private int zN = -1;

	private int zl;

	private long zC;

	private const long zM = 800L;

	[SpecialName]
	[CompilerGenerated]
	public kB o__dup101940()
	{
		return zX;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101941(kB P_0)
	{
		zX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101942(Action? P_0)
	{
		Action action = zZ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref zZ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101947(Action? P_0)
	{
		Action action = zZ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref zZ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	private EX v__dup101948()
	{
		lock (zR)
		{
			return zQ;
		}
	}

	public void R()
	{
		try
		{
			int? num = k();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				mP = true;
				zE = valueOrDefault;
				zo = XP.o__dup102071();
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wp() + (zo ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wg()));
				Q();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wa() + ex.Message + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
		}
		o__dup101944(false);
		E();
	}

	private void Q()
	{
		mz = new ManagementEventWatcher(new ManagementScope(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.we()), new EventQuery(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wt()));
		mz.EventArrived += (object P_0, EventArrivedEventArgs P_1) =>
		{
			try
			{
				if (Environment.TickCount64 - Volatile.Read(in zC) >= 800)
				{
					int num = Math.Clamp(Convert.ToInt32(P_1.NewEvent[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wH()]), 0, 100);
					Volatile.Write(ref zE, num);
					if (v__dup101948().o__dup670() == BrightnessWay.Panel)
					{
						o__dup101941(new kB(true, num));
						zZ?.Invoke();
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wU() + ex.Message);
			}
		};
		mz.Start();
	}

	public void o__dup101943(string? P_0)
	{
		if (!string.IsNullOrEmpty(P_0) && !string.Equals(P_0, zv, StringComparison.OrdinalIgnoreCase))
		{
			zv = P_0;
			o__dup101944(true);
		}
	}

	private void o__dup101944(bool P_0)
	{
		IReadOnlyList<string> monitorScreens = mG?.v__dup100883() ?? Array.Empty<string>();
		EX eX;
		lock (zR)
		{
			eX = (zQ = EX.o__dup673(zv, mP, zo, monitorScreens));
		}
		switch (eX.o__dup670())
		{
		case BrightnessWay.Panel:
			o__dup101941(new kB(true, Volatile.Read(in zE)));
			break;
		case BrightnessWay.Monitor:
			if (!o__dup101940().o())
			{
				o__dup101941(new kB(true, 50));
			}
			if (P_0)
			{
				v__dup101949(eX.v());
			}
			break;
		default:
			o__dup101941(new kB(false, 0));
			break;
		}
	}

	private void v__dup101949(string P_0)
	{
		int ReI = Volatile.Read(in zk);
		Task.Run(() =>
		{
			try
			{
				int? num = mG?.o__dup100874(P_0);
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					if (Volatile.Read(in zk) == ReI && !(v__dup101948().v() != P_0))
					{
						o__dup101941(new kB(true, Math.Clamp(valueOrDefault, 0, 100)));
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcI() + ex.Message);
			}
		});
	}

	public void E()
	{
		if (Interlocked.CompareExchange(ref zW, 1, 0) != 0)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				if (mP)
				{
					zo = XP.o__dup102071();
				}
				kH kH2 = kH.R__dup100884();
				Interlocked.Exchange(ref mG, (kH2.o__dup100873() > 0) ? kH2 : null)?.Dispose();
				if (kH2.o__dup100873() == 0)
				{
					kH2.Dispose();
				}
				o__dup101944(true);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wc() + ex.Message);
			}
			finally
			{
				Volatile.Write(ref zW, 0);
			}
		});
	}

	public void W()
	{
		EX ReS = v__dup101948();
		if (ReS.o__dup670() != BrightnessWay.Monitor || mG == null || Volatile.Read(in zl) != 0 || Environment.TickCount64 - Volatile.Read(in zC) < 2000 || Interlocked.CompareExchange(ref zW, 1, 0) != 0)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				int? num = mG?.o__dup100874(ReS.v());
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					if (Volatile.Read(in zl) == 0 && !(v__dup101948().v() != ReS.v()))
					{
						valueOrDefault = Math.Clamp(valueOrDefault, 0, 100);
						if (valueOrDefault != o__dup101940().v())
						{
							o__dup101941(new kB(true, valueOrDefault));
							zZ?.Invoke();
						}
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcI() + ex.Message);
			}
			finally
			{
				Volatile.Write(ref zW, 0);
			}
		});
	}

	public void o__dup101945(int P_0)
	{
		P_0 = Math.Clamp(P_0, 0, 100);
		Interlocked.Increment(ref zk);
		Volatile.Write(ref zC, Environment.TickCount64);
		if (o__dup101940().o())
		{
			o__dup101941(new kB(true, P_0));
		}
		Volatile.Write(ref zN, P_0);
		if (Interlocked.CompareExchange(ref zl, 1, 0) != 0)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				int num;
				while ((num = Interlocked.Exchange(ref zN, -1)) >= 0)
				{
					v__dup101950(num);
				}
			}
			finally
			{
				Interlocked.Exchange(ref zl, 0);
				int num2 = Volatile.Read(in zN);
				if (num2 >= 0)
				{
					o__dup101945(num2);
				}
			}
		});
	}

	private void v__dup101950(int P_0)
	{
		EX eX = v__dup101948();
		if (eX.o__dup670() == BrightnessWay.Monitor)
		{
			mG?.o__dup100875(eX.v(), P_0);
			o__dup101941(new kB(true, P_0));
		}
		else
		{
			if (eX.o__dup670() != BrightnessWay.Panel)
			{
				return;
			}
			try
			{
				using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.we(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ww());
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
					using (managementObject)
					{
						managementObject.InvokeMethod(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wf(), new object[2]
						{
							1u,
							(byte)P_0
						});
					}
					Volatile.Write(ref zE, P_0);
					o__dup101941(new kB(true, P_0));
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wA() + ex.Message);
			}
		}
	}

	private static int? k()
	{
		using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.we(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wd());
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementBaseObject current = managementObjectEnumerator.Current;
				using (current)
				{
					return Math.Clamp(Convert.ToInt32(current[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wO()]), 0, 100);
				}
			}
		}
		return null;
	}

	public void Dispose()
	{
		try
		{
			mz?.Stop();
		}
		catch
		{
		}
		mz?.Dispose();
		Interlocked.Exchange(ref mG, null)?.Dispose();
	}

	[CompilerGenerated]
	private void o__dup101946(object P_0, EventArrivedEventArgs P_1)
	{
		try
		{
			if (Environment.TickCount64 - Volatile.Read(in zC) >= 800)
			{
				int num = Math.Clamp(Convert.ToInt32(P_1.NewEvent[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wH()]), 0, 100);
				Volatile.Write(ref zE, num);
				if (v__dup101948().o__dup670() == BrightnessWay.Panel)
				{
					o__dup101941(new kB(true, num));
					zZ?.Invoke();
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wU() + ex.Message);
		}
	}

	[CompilerGenerated]
	private void B()
	{
		try
		{
			if (mP)
			{
				zo = XP.o__dup102071();
			}
			kH kH2 = kH.R__dup100884();
			Interlocked.Exchange(ref mG, (kH2.o__dup100873() > 0) ? kH2 : null)?.Dispose();
			if (kH2.o__dup100873() == 0)
			{
				kH2.Dispose();
			}
			o__dup101944(true);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wc() + ex.Message);
		}
		finally
		{
			Volatile.Write(ref zW, 0);
		}
	}

	[CompilerGenerated]
	private void X()
	{
		try
		{
			int num;
			while ((num = Interlocked.Exchange(ref zN, -1)) >= 0)
			{
				v__dup101950(num);
			}
		}
		finally
		{
			Interlocked.Exchange(ref zl, 0);
			int num2 = Volatile.Read(in zN);
			if (num2 >= 0)
			{
				o__dup101945(num2);
			}
		}
	}
}
internal sealed class kx : IEquatable<kx>
{
	[CompilerGenerated]
	private  SKColor GS;

	[CompilerGenerated]
	private  byte GK;

	[CompilerGenerated]
	private  SKColor GV;

	[CompilerGenerated]
	private  float Gs;

	[CompilerGenerated]
	private  SKColor GY;

	[CompilerGenerated]
	private  float GL;

	public static readonly kx Gy = new kx(new SKColor(11, 11, 12), 235, new SKColor(245, 245, 247), 14f, new SKColor(10, 132, byte.MaxValue), 22f);

	[CompilerGenerated]
	private Type QOJ
	{
		[CompilerGenerated]
		get
		{
			return typeof(kx);
		}
	}

	public kx(SKColor P_0, byte P_1, SKColor P_2, float P_3, SKColor P_4, float P_5)
	{
		GS = P_0;
		GK = P_1;
		GV = P_2;
		Gs = P_3;
		GY = P_4;
		GL = P_5;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public SKColor v()
	{
		return GS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKColor P_0)
	{
		GS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte R()
	{
		return GK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte P_0)
	{
		GK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKColor Q()
	{
		return GV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(SKColor P_0)
	{
		GV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float E()
	{
		return Gs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Gs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKColor W()
	{
		return GY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(SKColor P_0)
	{
		GY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float k()
	{
		return GL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		GL = P_0;
	}

	[SpecialName]
	public bool B()
	{
		return R() < 90;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fk());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fB());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fX());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fZ());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fN());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ln());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fl());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fC());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kx? P_0, kx? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kx? P_0, kx? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(QOJ) * -1521134295 + EqualityComparer<SKColor>.Default.GetHashCode(GS)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(GK)) * -1521134295 + EqualityComparer<SKColor>.Default.GetHashCode(GV)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Gs)) * -1521134295 + EqualityComparer<SKColor>.Default.GetHashCode(GY)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(GL);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as kx);
	}

	[CompilerGenerated]
	public bool Equals(kx? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOJ == P_0.QOJ && EqualityComparer<SKColor>.Default.Equals(GS, P_0.GS) && EqualityComparer<byte>.Default.Equals(GK, P_0.GK) && EqualityComparer<SKColor>.Default.Equals(GV, P_0.GV) && EqualityComparer<float>.Default.Equals(Gs, P_0.Gs) && EqualityComparer<SKColor>.Default.Equals(GY, P_0.GY))
			{
				return EqualityComparer<float>.Default.Equals(GL, P_0.GL);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public kx X()
	{
		return new kx(this);
	}

	[CompilerGenerated]
	private kx(kx P_0)
	{
		GS = P_0.GS;
		GK = P_0.GK;
		GV = P_0.GV;
		Gs = P_0.Gs;
		GY = P_0.GY;
		GL = P_0.GL;
	}

	[CompilerGenerated]
	public void o(out SKColor P_0, out byte P_1, out SKColor P_2, out float P_3, out SKColor P_4, out float P_5)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
	}
}
