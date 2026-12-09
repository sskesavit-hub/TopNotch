using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using E;
using N;
using NotchPixel.Scene;
using SkiaSharp;
using W;
using Z;
using k;
using v;

namespace X;

public  struct Xv(HudKind P_0, kR P_1, BD P_2, kB P_3, kW P_4, BQ? Notification, string P_6 = "", vv P_7 = default(vv), Ek P_8 = default(Ek), int P_9 = 0, int P_10 = 0) : IEquatable<Xv>
{
	[CompilerGenerated]
	private  HudKind vxc = P_0;

	[CompilerGenerated]
	private  kR vxh = P_1;

	[CompilerGenerated]
	private  BD vxI = P_2;

	[CompilerGenerated]
	private  kB vxu = P_3;

	[CompilerGenerated]
	private  kW vxS = P_4;

	[CompilerGenerated]
	private readonly BQ? vxK = Notification;

	[CompilerGenerated]
	private  string vxV = P_6;

	[CompilerGenerated]
	private  vv vxs = P_7;

	[CompilerGenerated]
	private  Ek vxY = P_8;

	[CompilerGenerated]
	private  int vxL = P_9;

	[CompilerGenerated]
	private  int vxy = P_10;

	public BQ? QHy
	{
		[CompilerGenerated]
		get
		{
			return vxK;
		}
		[CompilerGenerated]
		init
		{
			vxK = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public HudKind o()
	{
		return vxc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(HudKind P_0)
	{
		vxc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kR v()
	{
		return vxh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kR P_0)
	{
		vxh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public BD R()
	{
		return vxI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(BD P_0)
	{
		vxI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kB Q()
	{
		return vxu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kB P_0)
	{
		vxu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kW E()
	{
		return vxS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kW P_0)
	{
		vxS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string k()
	{
		return vxV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vxV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public vv B()
	{
		return vxs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(vv P_0)
	{
		vxs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Ek X()
	{
		return vxY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Ek P_0)
	{
		vxY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Z()
	{
		return vxL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vxL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int N()
	{
		return vxy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		vxy = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yR());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hK());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eq());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yQ());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yE());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yW());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yk());
		P_0.Append(QHy);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yB());
		P_0.Append((object?)k());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fy());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yX());
		P_0.Append(X().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yZ());
		P_0.Append(Z().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yN());
		P_0.Append(N().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xv P_0, Xv P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xv P_0, Xv P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((EqualityComparer<HudKind>.Default.GetHashCode(vxc) * -1521134295 + EqualityComparer<kR>.Default.GetHashCode(vxh)) * -1521134295 + EqualityComparer<BD>.Default.GetHashCode(vxI)) * -1521134295 + EqualityComparer<kB>.Default.GetHashCode(vxu)) * -1521134295 + EqualityComparer<kW>.Default.GetHashCode(vxS)) * -1521134295 + EqualityComparer<BQ>.Default.GetHashCode(vxK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vxV)) * -1521134295 + EqualityComparer<vv>.Default.GetHashCode(vxs)) * -1521134295 + EqualityComparer<Ek>.Default.GetHashCode(vxY)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vxL)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vxy);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xv)
		{
			return Equals((Xv)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xv P_0)
	{
		if (EqualityComparer<HudKind>.Default.Equals(vxc, P_0.vxc) && EqualityComparer<kR>.Default.Equals(vxh, P_0.vxh) && EqualityComparer<BD>.Default.Equals(vxI, P_0.vxI) && EqualityComparer<kB>.Default.Equals(vxu, P_0.vxu) && EqualityComparer<kW>.Default.Equals(vxS, P_0.vxS) && EqualityComparer<BQ>.Default.Equals(vxK, P_0.vxK) && EqualityComparer<string>.Default.Equals(vxV, P_0.vxV) && EqualityComparer<vv>.Default.Equals(vxs, P_0.vxs) && EqualityComparer<Ek>.Default.Equals(vxY, P_0.vxY) && EqualityComparer<int>.Default.Equals(vxL, P_0.vxL))
		{
			return EqualityComparer<int>.Default.Equals(vxy, P_0.vxy);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out HudKind P_0, out kR P_1, out BD P_2, out kB P_3, out kW P_4, out BQ? Notification, out string P_6, out vv P_7, out Ek P_8, out int P_9, out int P_10)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		Notification = QHy;
		P_6 = k();
		P_7 = B();
		P_8 = X();
		P_9 = Z();
		P_10 = N();
	}
}
internal static class XV
{
	private sealed class o : IDisposable
	{
		[CompilerGenerated]
		private sealed class o__dup102401
		{
			public XV.o Qfu;

			public int QfS;

			internal void o__dup102429()
			{
				Qfu.o__dup102417(QfS);
			}
		}

		[CompilerGenerated]
		private sealed class v
		{
			public XV.o QfK;

			public int QfV;

			internal void o()
			{
				QfK.o__dup102417(QfV);
			}
		}

		[CompilerGenerated]
		private sealed class R
		{
			public XV.o Qfs;

			public float QfY;

			public float QfL;

			internal void o(SKCanvas P_0)
			{
				Qfs.o__dup102419(P_0, QfY, QfL);
			}
		}

		private const double Rmi = 0.52;

		private const double Rmb = 0.4;

		private const double Rmj = 0.08;

		private const double Rmn = 0.14;

		private const uint RmJ = 250u;

		private const int Rmm = 24;

		private const float Rmz = 12f;

		private Zo? RmG;

		private XS? RmP;

		private readonly Stopwatch Rzo = new Stopwatch();

		private Zc Rzv;

		private Zc RzR;

		private Zc RzQ;

		private float RzE;

		private bool RzW;

		private bool Rzk;

		private Action? RzB;

		private double RzX = -1.0;

		private int RzZ;

		private bool RzN;

		private bool Rzl;

		private const string RzC = "uniform float4 islandBox;   // centre x, centre y, half width, half height\nuniform float islandRadius;\nuniform float4 dropBox;\nuniform float dropRadius;\nuniform float goo;          // how far apart the two still join\nuniform float4 fill;        // straight colour, alpha = opacity\nuniform float fade;\nuniform float underIsland;  // 1: the island's window covers this one, so its shape is filled too\n\nfloat box(float2 p, float4 b, float r) {\n    float2 q = abs(p - b.xy) - b.zw + r;\n    return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;\n}\n\nfloat join(float a, float b, float k) {\n    if (k < 0.001) return min(a, b);\n    float h = max(k - abs(a - b), 0.0) / k;\n    return min(a, b) - h * h * k * 0.25;\n}\n\nhalf4 main(float2 p) {\n    float di = box(p, islandBox, islandRadius);\n    float dd = box(p, dropBox, dropRadius);\n    float d = join(di, dd, goo);\n    float a = clamp(0.5 - d, 0.0, 1.0);\n    // Over the island (no window to sit under): only what lies outside it is drawn here,\n    // starting just off its edge, so its outline is never traced over.\n    a *= mix(smoothstep(0.75, 2.0, di), 1.0, underIsland);\n    // a little light along the liquid's edge\n    float rim = clamp(1.0 - abs(d + 1.5) / 1.5, 0.0, 1.0) * 0.16;\n    half alpha = half(a * fill.a * fade);\n    return half4(half3(fill.rgb + rim) * alpha, alpha);\n}";

		private static SKRuntimeEffect? RzM;

		[SpecialName]
		public bool o__dup102415()
		{
			return Rzk;
		}

		public void o__dup102416(Zc P_0, Zc P_1, float P_2, bool P_3, Action? P_4)
		{
			Action? rzB = RzB;
			RzB = null;
			rzB?.Invoke();
			RzR = P_0;
			RzQ = P_1;
			RzE = P_2;
			RzW = P_3;
			RzB = P_4;
			RzX = -1.0;
			Rzv = o__dup102422(P_0, P_1, 24);
			v__dup102426();
			bool flag = vIr.Alpha < byte.MaxValue && !Xr.vun;
			if (flag != RzN)
			{
				RzN = flag;
				Xn.o(RmG.o(), flag);
			}
			else
			{
				Xn.o(RmG.o());
			}
			RmG.v(Rzv.vrd, Rzv.vrO, Rzv.vrH - Rzv.vrd, Rzv.vrU - Rzv.vrO);
			RmP.o__dup102367(Rzv.vrH - Rzv.vrd, Rzv.vrU - Rzv.vrO);
			Rzo.Restart();
			nint num = XV.R__dup102413();
			Rzl = num != 0;
			R__dup102428();
			RmG.o(true, false);
			if (Rzl && !ZV.o__dup100901(RmG.o(), num, 0, 0, 0, 0, 531u))
			{
				Rzl = false;
				R__dup102428();
			}
			vIY = true;
			if (!Rzk)
			{
				Rzk = true;
				int QfS = ++RzZ;
				Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Render, (Action)(() =>
				{
					o__dup102417(QfS);
				}));
			}
		}

		private void v__dup102426()
		{
			if (RmG == null)
			{
				Zo zo = new Zo();
				zo.v(true);
				Zo zo2 = zo;
				zo2.o(0, 0, 64, 64);
				zo2.R(true);
				RmG = zo2;
				XS xS = new XS();
				xS.o__dup102364(250u);
				RmP = xS;
				RmP.o__dup102354(zo2.o(), 64, 64);
			}
		}

		private void o__dup102417(int P_0)
		{
			if (P_0 != RzZ || RmG == null)
			{
				return;
			}
			double totalSeconds = Rzo.Elapsed.TotalSeconds;
			try
			{
				R__dup102428();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYA() + ex.Message);
				Q();
				XV.o__dup102410(ex);
				return;
			}
			if (Rzk)
			{
				if (Rzo.Elapsed.TotalSeconds - totalSeconds < 0.006)
				{
					Thread.Sleep(6);
				}
				Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Render, (Action)(() =>
				{
					o__dup102417(P_0);
				}));
			}
		}

		private void R__dup102428()
		{
			double totalSeconds = Rzo.Elapsed.TotalSeconds;
			double num = (RzW ? 0.52 : 0.4);
			float QfY = (float)Math.Clamp(totalSeconds / num, 0.0, 1.0);
			float QfL = 1f;
			if (QfY >= 1f)
			{
				if (!RzW)
				{
					Q();
					return;
				}
				if (RzX < 0.0)
				{
					RzX = totalSeconds;
					Action? rzB = RzB;
					RzB = null;
					rzB?.Invoke();
				}
				QfL = 1f - (float)Math.Clamp((totalSeconds - RzX - 0.08) / 0.14, 0.0, 1.0);
				if (QfL <= 0f)
				{
					Q();
					return;
				}
			}
			RmP.v((SKCanvas P_0) =>
			{
				o__dup102419(P_0, QfY, QfL);
			});
		}

		private void Q()
		{
			Rzk = false;
			RzZ++;
			Action rzB = RzB;
			RzB = null;
			try
			{
				rzB?.Invoke();
			}
			finally
			{
				try
				{
					RmG?.o(false);
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYd() + ex.Message);
				}
				vIY = false;
			}
		}

		public void o__dup102418(Action P_0)
		{
			if (Rzk && RzW && (object)RzB == P_0)
			{
				RzB = null;
				Q();
			}
		}

		private void o__dup102419(SKCanvas P_0, float P_1, float P_2)
		{
			SKPoint sKPoint = new SKPoint(Rzv.vrd, Rzv.vrO);
			Zc zc = XV.v__dup102411();
			SKRect sKRect = o__dup102421(XV.v__dup102412(zc) ? RzR : zc, sKPoint);
			SKRect sKRect2 = o__dup102421(RzQ, sKPoint);
			float num;
			float num2;
			if (RzW)
			{
				num = o__dup102423(P_1);
				num2 = o__dup102423(Math.Clamp((P_1 - 0.08f) / 0.92f, 0f, 1f));
			}
			else
			{
				num2 = Math.Clamp((num = 1f - P_1 * P_1 * (3f - 2f * P_1)) * 1.1f, 0f, 1f);
			}
			float num3 = MathF.Min(sKRect.Height, 44f);
			SKSize sKSize = new SKSize(MathF.Min(MathF.Min(sKRect.Width, sKRect2.Width) * 0.32f, num3 * 1.6f), num3 * 0.38f);
			SKPoint sKPoint2 = new SKPoint(sKRect.MidX, sKRect.Bottom - sKSize.Height * 0.6f);
			float num4 = MathF.Min(sKSize.Width, sKSize.Height);
			SKPoint sKPoint3 = new SKPoint(v__dup102427(sKPoint2.X, sKRect2.MidX, num), v__dup102427(sKPoint2.Y, sKRect2.MidY, num));
			SKSize sKSize2 = new SKSize(v__dup102427(sKSize.Width, sKRect2.Width / 2f, num2), v__dup102427(sKSize.Height, sKRect2.Height / 2f, num2));
			float num5 = 1f + 0.16f * MathF.Sin(MathF.PI * Math.Clamp(RzW ? (P_1 * 1.3f) : (1f - P_1), 0f, 1f));
			sKSize2 = new SKSize(sKSize2.Width / MathF.Sqrt(num5), sKSize2.Height * num5);
			float x = v__dup102427(num4, RzE, num2);
			x = MathF.Min(x, MathF.Min(sKSize2.Width, sKSize2.Height));
			float num6 = Math.Clamp(sKRect.Height * 1.6f, 36f, 96f);
			float num7 = (RzW ? (1f - o__dup102424(0.3f, 0.72f, P_1)) : o__dup102424(0.25f, 0.7f, P_1));
			float num8 = num6 * num7;
			SKRect sKRect3 = sKRect;
			float num9 = o__dup102420(sKRect);
			if (Rzl)
			{
				float num10 = MathF.Min(12f, sKRect.Height / 4f);
				sKRect3 = SKRect.Inflate(sKRect, 0f - num10, 0f - num10);
				num9 = MathF.Max(0f, num9 - num10);
			}
			using SKShader sKShader = o__dup102425(sKRect3, num9, sKPoint3, sKSize2, x, num8, P_2, Rzl);
			if (sKShader == null)
			{
				return;
			}
			using SKPaint paint = new SKPaint
			{
				Shader = sKShader,
				IsAntialias = true
			};
			P_0.DrawRect(SKRect.Create(0f, 0f, Rzv.vrH - Rzv.vrd, Rzv.vrU - Rzv.vrO), paint);
		}

		private static float o__dup102420(SKRect P_0)
		{
			return MathF.Min(P_0.Height / 2f, MathF.Max(18f, P_0.Height * 0.2f));
		}

		private static SKRect o__dup102421(Zc P_0, SKPoint P_1)
		{
			return new SKRect((float)P_0.vrd - P_1.X, (float)P_0.vrO - P_1.Y, (float)P_0.vrH - P_1.X, (float)P_0.vrU - P_1.Y);
		}

		private static Zc o__dup102422(Zc P_0, Zc P_1, int P_2)
		{
			return new Zc
			{
				vrd = Math.Min(P_0.vrd, P_1.vrd) - P_2,
				vrO = Math.Min(P_0.vrO, P_1.vrO) - P_2,
				vrH = Math.Max(P_0.vrH, P_1.vrH) + P_2,
				vrU = Math.Max(P_0.vrU, P_1.vrU) + P_2
			};
		}

		private static float o__dup102423(float P_0)
		{
			if (!(P_0 >= 1f))
			{
				return 1f - MathF.Exp(-6.2f * P_0) * MathF.Cos(5.2f * P_0);
			}
			return 1f;
		}

		private static float o__dup102424(float P_0, float P_1, float P_2)
		{
			float num = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0f, 1f);
			return num * num * (3f - 2f * num);
		}

		private static float v__dup102427(float P_0, float P_1, float P_2)
		{
			return P_0 + (P_1 - P_0) * P_2;
		}

		private static SKShader? o__dup102425(SKRect P_0, float P_1, SKPoint P_2, SKSize P_3, float P_4, float P_5, float P_6, bool P_7)
		{
			if (RzM == null)
			{
				RzM = SKRuntimeEffect.CreateShader(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYO(), out var errors) ?? throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYH() + errors);
			}
			SKColor vIr = XV.vIr;
			SKRuntimeShaderBuilder sKRuntimeShaderBuilder = new SKRuntimeShaderBuilder(RzM);
			using (sKRuntimeShaderBuilder.Uniforms)
			{
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYU()] = new float[4]
				{
					P_0.MidX,
					P_0.MidY,
					P_0.Width / 2f,
					P_0.Height / 2f
				};
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYc()] = P_1;
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYh()] = new float[4] { P_2.X, P_2.Y, P_3.Width, P_3.Height };
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYI()] = P_4;
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYu()] = P_5;
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYS()] = new float[4]
				{
					(float)(int)vIr.Red / 255f,
					(float)(int)vIr.Green / 255f,
					(float)(int)vIr.Blue / 255f,
					(float)(int)vIr.Alpha / 255f
				};
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYK()] = P_6;
				sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYV()] = (P_7 ? 1f : 0f);
				return sKRuntimeShaderBuilder.Build();
			}
		}

		public void Dispose()
		{
			RzZ++;
			RmP?.Dispose();
			RmP = null;
			RmG?.Dispose();
			RmG = null;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RzD = new v();

		public static EventHandler RzF;

		internal void o(object? _, EventArgs P_1)
		{
			vIy.Stop();
			o vIb = XV.vIb;
			if (vIb != null && !vIb.o__dup102415())
			{
				XV.vIb.Dispose();
				XV.vIb = null;
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Zc Rzx;

		public Action Rzp;

		public float Rzg;

		internal void o()
		{
			Zc zc = v__dup102411();
			if (!vIV || vIs || v__dup102412(zc) || v__dup102412(Rzx))
			{
				Rzp();
				return;
			}
			try
			{
				(vIb ?? (vIb = new o())).o__dup102416(zc, Rzx, Rzg, true, Rzp);
			}
			catch (Exception ex)
			{
				XV.o__dup102410(ex);
				Rzp();
			}
			Q__dup102414();
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public Action Rza;

		internal void o()
		{
			vIb?.o__dup102418(Rza);
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Zc Rze;

		public float Rzt;

		internal void o()
		{
			Zc zc = v__dup102411();
			if (vIV && !vIs && !v__dup102412(zc) && !v__dup102412(Rze))
			{
				try
				{
					(vIb ?? (vIb = new o())).o__dup102416(zc, Rze, Rzt, false, null);
				}
				catch (Exception ex)
				{
					XV.o__dup102410(ex);
				}
				Q__dup102414();
			}
		}
	}

	public static volatile bool vIV = true;

	public static volatile bool vIs;

	private static volatile bool vIY;

	private static readonly TimeSpan vIL = TimeSpan.FromSeconds(20L);

	private static DispatcherTimer? vIy;

	public static SKColor vIr = new SKColor(11, 11, 12);

	private static readonly object vIT = new object();

	private static Zc vIq;

	private static nint vIi;

	private static o? vIb;

	[SpecialName]
	public static bool o__dup102404()
	{
		return vIY;
	}

	[SpecialName]
	public static Zc v__dup102411()
	{
		lock (vIT)
		{
			return vIq;
		}
	}

	[SpecialName]
	public static void o__dup102405(Zc P_0)
	{
		lock (vIT)
		{
			vIq = P_0;
		}
	}

	[SpecialName]
	public static nint R__dup102413()
	{
		lock (vIT)
		{
			return vIi;
		}
	}

	[SpecialName]
	public static void o__dup102406(nint P_0)
	{
		lock (vIT)
		{
			vIi = P_0;
		}
	}

	public static void o__dup102407(Zc P_0, float P_1, Action P_2)
	{
		Nl.o__dup100519(() =>
		{
			Zc zc = v__dup102411();
			if (!vIV || vIs || v__dup102412(zc) || v__dup102412(P_0))
			{
				P_2();
			}
			else
			{
				try
				{
					(vIb ?? (vIb = new o())).o__dup102416(zc, P_0, P_1, true, P_2);
				}
				catch (Exception ex)
				{
					o__dup102410(ex);
					P_2();
				}
				Q__dup102414();
			}
		});
	}

	public static void o__dup102408(Action P_0)
	{
		Nl.o__dup100519(() =>
		{
			vIb?.o__dup102418(P_0);
		});
	}

	public static void o__dup102409(Zc P_0, float P_1)
	{
		Nl.o__dup100519(() =>
		{
			Zc zc = v__dup102411();
			if (vIV && !vIs && !v__dup102412(zc) && !v__dup102412(P_0))
			{
				try
				{
					(vIb ?? (vIb = new o())).o__dup102416(zc, P_0, P_1, false, null);
				}
				catch (Exception ex)
				{
					o__dup102410(ex);
				}
				Q__dup102414();
			}
		});
	}

	private static void Q__dup102414()
	{
		if (vIy == null)
		{
			vIy = new DispatcherTimer
			{
				Interval = vIL
			};
			vIy.Tick += delegate
			{
				vIy.Stop();
				o o2 = vIb;
				if (o2 != null && !o2.o__dup102415())
				{
					vIb.Dispose();
					vIb = null;
				}
			};
		}
		vIy.Stop();
		vIy.Start();
	}

	private static bool v__dup102412(Zc P_0)
	{
		if (P_0.vrH - P_0.vrd >= 4)
		{
			return P_0.vrU - P_0.vrO < 4;
		}
		return true;
	}

	private static void o__dup102410(Exception P_0)
	{
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXi() + P_0.Message);
		vIb?.Dispose();
		vIb = null;
		vIY = false;
	}
}
