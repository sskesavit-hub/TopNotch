using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using W;
using Windows.Devices.Radios;

namespace B;

internal sealed class Bp(RadioKind P_0) : IDisposable
{
	[CompilerGenerated]
	private sealed class v
	{
		public Radio RVU;

		public RadioState RVc;

		public Bp RVh;

		internal async Task? o()
		{
			try
			{
				RadioAccessStatus radioAccessStatus = await RVU.SetStateAsync(RVc);
				if (radioAccessStatus != RadioAccessStatus.Allowed)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
					defaultInterpolatedStringHandler.AppendFormatted(RVh.vXA);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTx());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear() + radioAccessStatus);
				}
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(RVh.vXA);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTp());
				WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear() + ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private RadioKind vXA = P_0;

	private Radio? vXd;

	[CompilerGenerated]
	private bool vXO;

	[CompilerGenerated]
	private bool vXH;

	[CompilerGenerated]
	private Action? vXU;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return vXO;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(bool P_0)
	{
		vXO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v__dup101057()
	{
		return vXH;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup101058(bool P_0)
	{
		vXH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vXU;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vXU, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101059(Action? P_0)
	{
		Action action = vXU;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vXU, value, action2);
		}
		while ((object)action != action2);
	}

	public void R()
	{
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				if (await Radio.RequestAccessAsync() == RadioAccessStatus.Allowed)
				{
					vXd = (await Radio.GetRadiosAsync()).FirstOrDefault((Radio P_0) => P_0.Kind == vXA);
					if ((object)vXd != null)
					{
						v__dup101058(vXd.State == RadioState.On);
						o(true);
						vXd.StateChanged += (Radio P_0, object P_1) =>
						{
							v__dup101058(P_0.State == RadioState.On);
							vXU?.Invoke();
						};
						vXU?.Invoke();
					}
				}
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
				defaultInterpolatedStringHandler.AppendFormatted(vXA);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vui());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear() + ex.Message);
			}
		});
	}

	public void Q()
	{
		Radio RVU = vXd;
		if ((object)RVU == null)
		{
			return;
		}
		RadioState RVc = ((!v__dup101057()) ? RadioState.On : RadioState.Off);
		Task.Run(async () =>
		{
			try
			{
				RadioAccessStatus radioAccessStatus = await RVU.SetStateAsync(RVc);
				if (radioAccessStatus != RadioAccessStatus.Allowed)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
					defaultInterpolatedStringHandler.AppendFormatted(vXA);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTx());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear() + radioAccessStatus);
				}
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(vXA);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTp());
				WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear() + ex.Message);
			}
		});
	}

	public void Dispose()
	{
		vXd = null;
	}

	[CompilerGenerated]
	private async Task? E()
	{
		_ = 1;
		try
		{
			if (await Radio.RequestAccessAsync() != RadioAccessStatus.Allowed)
			{
				return;
			}
			vXd = (await Radio.GetRadiosAsync()).FirstOrDefault((Radio P_0) => P_0.Kind == vXA);
			if ((object)vXd != null)
			{
				v__dup101058(vXd.State == RadioState.On);
				o(true);
				vXd.StateChanged += (Radio P_0, object P_1) =>
				{
					v__dup101058(P_0.State == RadioState.On);
					vXU?.Invoke();
				};
				vXU?.Invoke();
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
			defaultInterpolatedStringHandler.AppendFormatted(vXA);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vui());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear() + ex.Message);
		}
	}

	[CompilerGenerated]
	private bool o(Radio P_0)
	{
		return P_0.Kind == vXA;
	}

	[CompilerGenerated]
	private void o(Radio P_0, object P_1)
	{
		v__dup101058(P_0.State == RadioState.On);
		vXU?.Invoke();
	}
}
public static class BP
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RjV = new o();

		public static Func<char, float> Rjs;

		internal float o__dup101095(char P_0)
		{
			return BP.o__dup101084(P_0).Width;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct v
	{
		public SKPath RjY;

		public List<SKPath> RjL;
	}

	private const float vxF = 0.145f;

	private const float vxx = 0.172f;

	private const float vxp = 0.06f;

	private const float vxg = 0.17f;

	private const float vxa = 0.0725f;

	private const float vxe = 0.9275f;

	private const float vxt = 0.5f;

	private const float vxw = 0.21375f;

	private static readonly Dictionary<char, (SKPath Path, float Width)> vxf = new Dictionary<char, (SKPath, float)>();

	public static (SKPath Path, float Width) o__dup101084(char P_0)
	{
		lock (vxf)
		{
			if (vxf.TryGetValue(P_0, out (SKPath, float) value))
			{
				return value;
			}
			using SKPath sKPath = new SKPath();
			List<SKPath> list = new List<SKPath>();
			float num = o__dup101088(P_0, sKPath, list);
			using SKPaint sKPaint = new SKPaint
			{
				Style = SKPaintStyle.Stroke,
				StrokeWidth = 0.145f,
				StrokeCap = SKStrokeCap.Butt,
				StrokeJoin = SKStrokeJoin.Miter,
				StrokeMiter = 12f,
				IsAntialias = true
			};
			using SKPath sKPath2 = new SKPath();
			sKPaint.GetFillPath(sKPath, sKPath2);
			SKPath sKPath3 = sKPath2.Simplify() ?? new SKPath(sKPath2);
			foreach (SKPath item2 in list)
			{
				SKPath sKPath4 = sKPath3.Op(item2, SKPathOp.Union) ?? sKPath3;
				if (sKPath4 != sKPath3)
				{
					sKPath3.Dispose();
				}
				sKPath3 = sKPath4;
				item2.Dispose();
			}
			using SKPath sKPath5 = new SKPath();
			sKPath5.AddRect(new SKRect(-1f, 0f, num + 1f, 1f));
			SKPath item = sKPath3.Op(sKPath5, SKPathOp.Intersect) ?? new SKPath();
			sKPath3.Dispose();
			return vxf[P_0] = (item, num);
		}
	}

	public static float o__dup101085(string P_0, float P_1, float P_2)
	{
		return P_0.Sum((char c) => o__dup101084(c).Width) * P_1 + P_2 * (float)Math.Max(0, P_0.Length - 1);
	}

	public static void o__dup101086(SKCanvas P_0, string P_1, float P_2, float P_3, float P_4, float P_5, SKPaint P_6)
	{
		for (int i = 0; i < P_1.Length; i++)
		{
			var (path, num) = o__dup101084(P_1[i]);
			P_0.Save();
			P_0.Translate(P_2, P_3 - P_4);
			P_0.Scale(P_4);
			P_0.DrawPath(path, P_6);
			P_0.Restore();
			P_2 += num * P_4 + P_5;
		}
	}

	public static void o__dup101087(SKPath P_0, string P_1, float P_2, float P_3, float P_4, float P_5)
	{
		for (int i = 0; i < P_1.Length; i++)
		{
			var (other, num) = o__dup101084(P_1[i]);
			P_0.AddPath(other, SKMatrix.CreateScaleTranslation(P_4, P_4, P_2, P_3 - P_4));
			P_2 += num * P_4 + P_5;
		}
	}

	private static float o__dup101088(char P_0, SKPath P_1, List<SKPath> P_2)
	{
		v v2 = default;
		v2.RjY = P_1;
		v2.RjL = P_2;
		switch (P_0)
		{
		case 'I':
			o__dup101090(0.0725f, ref v2);
			return 0.145f;
		case 'T':
			o__dup101092(new float[8] { 0f, 0f, 0.88f, 0f, 0.71f, 0.145f, 0.17f, 0.145f }, ref v2);
			o__dup101089(0.44f, 0.0725f, 0.44f, 1.1f, ref v2);
			return 0.88f;
		case 'H':
			o__dup101090(0.8075f, ref v2);
			o__dup101089(0.0725f, 0.4275f, 0.0725f, 1.1f, ref v2);
			o__dup101089(0.0725f, 0.5f, 0.8075f, 0.5f, ref v2);
			return 0.88f;
		case 'E':
			o__dup101089(0f, 0.0725f, 0.68f, 0.0725f, ref v2);
			o__dup101089(0.03f, 0.5f, 0.68f, 0.5f, ref v2);
			v__dup101094(0f, 0.68f, 0.855f, ref v2);
			return 0.68f;
		case 'F':
			o__dup101093(0f, 0.72f, 0f, ref v2);
			o__dup101089(0f, 0.5f, 0.6048f, 0.5f, ref v2);
			o__dup101089(0.0725f, 0.4275f, 0.0725f, 1.1f, ref v2);
			return 0.72f;
		case 'O':
			v2.RjY.AddCircle(0.5f, 0.5f, 0.4275f);
			return 1f;
		case 'D':
			o__dup101093(0f, 0.33999997f, 0f, ref v2);
			v__dup101094(0f, 0.33999997f, 0.855f, ref v2);
			o__dup101091(0.33999997f, 0.5f, 0.4275f, -90f, 180f, false, ref v2);
			return 0.84f;
		case 'U':
			v2.RjY.MoveTo(0.0725f, -0.1f);
			v2.RjY.LineTo(0.0725f, 0.57f);
			o__dup101091(0.43f, 0.57f, 0.35750002f, 180f, -180f, true, ref v2);
			v2.RjY.LineTo(0.7875f, 0.36f);
			return 0.86f;
		case 'S':
			v2.RjY.MoveTo(0.51625f, 0.0725f);
			v2.RjY.LineTo(0.29625002f, 0.0725f);
			o__dup101091(0.29625002f, 0.29625002f, 0.22375001f, -90f, -180f, true, ref v2);
			v2.RjY.LineTo(87f / 160f, 0.48000002f);
			o__dup101091(87f / 160f, 0.70375f, 0.22375001f, -90f, 180f, true, ref v2);
			v2.RjY.LineTo(0.32375f, 0.9275f);
			return 0.84f;
		case 'R':
			o__dup101093(0f, 0.58375f, 0f, ref v2);
			o__dup101091(0.58375f, 0.28625f, 0.21375f, -90f, 180f, false, ref v2);
			v2.RjY.LineTo(0.0725f, 0.5f);
			o__dup101089(0.0725f, 0.4275f, 0.0725f, 1.1f, ref v2);
			o__dup101092(new float[8] { 0.38f, 0.5f, 0.552f, 0.5f, 0.9f, 1f, 0.728f, 1f }, ref v2);
			return 0.9f;
		case 'A':
			o__dup101092(new float[8] { 0f, 1f, 0.172f, 1f, 0.572f, 0f, 0.4f, 0f }, ref v2);
			o__dup101092(new float[8] { 0.4f, 0f, 0.572f, 0f, 0.804f, 0.58f, 0.63199997f, 0.58f }, ref v2);
			o__dup101092(new float[8] { 0.688f, 0.72f, 0.86f, 0.72f, 1f, 1f, 0.828f, 1f }, ref v2);
			return 1f;
		case 'Y':
			o__dup101092(new float[8] { 0.808f, 0f, 0.98f, 0f, 0.39200002f, 1f, 0.22f, 1f }, ref v2);
			o__dup101092(new float[8] { 0f, 0f, 0.172f, 0f, 0.472f, 0.5f, 0.3f, 0.5f }, ref v2);
			return 0.98f;
		case 'N':
			o__dup101090(0.7875f, ref v2);
			o__dup101092(new float[8] { 0f, 0f, 0.25f, 0f, 0.7875f, 0.68f, 0.7875f, 1f }, ref v2);
			return 0.86f;
		case 'M':
			o__dup101090(1.0875f, ref v2);
			v2.RjY.MoveTo(0.01461111f, -0.1f);
			v2.RjY.LineTo(0.6f, 0.72f);
			v2.RjY.LineTo(1.0875f, 0f);
			v2.RjY.LineTo(1.1552083f, -0.1f);
			return 1.16f;
		case 'W':
			o__dup101092(new float[8] { 0f, 0f, 0.172f, 0f, 0.672f, 1f, 0.5f, 1f }, ref v2);
			o__dup101092(new float[8] { 0.54399997f, 0.3f, 0.716f, 0.3f, 1.066f, 1f, 0.894f, 1f }, ref v2);
			o__dup101092(new float[8] { 1.3939999f, 0f, 1.566f, 0f, 1.066f, 1f, 0.894f, 1f }, ref v2);
			return 1.566f;
		default:
			return 0.5f;
		}
	}

	[CompilerGenerated]
	internal static void o__dup101089(float P_0, float P_1, float P_2, float P_3, ref v P_4)
	{
		P_4.RjY.MoveTo(P_0, P_1);
		P_4.RjY.LineTo(P_2, P_3);
	}

	[CompilerGenerated]
	internal static void o__dup101090(float P_0, ref v P_1)
	{
		o__dup101089(P_0, -0.1f, P_0, 1.1f, ref P_1);
	}

	[CompilerGenerated]
	internal static void o__dup101091(float P_0, float P_1, float P_2, float P_3, float P_4, bool P_5, ref v P_6)
	{
		P_6.RjY.ArcTo(new SKRect(P_0 - P_2, P_1 - P_2, P_0 + P_2, P_1 + P_2), P_3, P_4, !P_5);
	}

	[CompilerGenerated]
	internal static void o__dup101092(float[] xy, ref v P_1)
	{
		SKPath sKPath = new SKPath();
		sKPath.MoveTo(xy[0], xy[1]);
		for (int i = 2; i < xy.Length; i += 2)
		{
			sKPath.LineTo(xy[i], xy[i + 1]);
		}
		sKPath.Close();
		P_1.RjL.Add(sKPath);
	}

	[CompilerGenerated]
	internal static void o__dup101093(float P_0, float P_1, float P_2, ref v P_3)
	{
		o__dup101092(new float[8]
		{
			P_0,
			P_2,
			P_1,
			P_2,
			P_1,
			P_2 + 0.145f,
			P_0 + 0.17f,
			P_2 + 0.145f
		}, ref P_3);
	}

	[CompilerGenerated]
	internal static void v__dup101094(float P_0, float P_1, float P_2, ref v P_3)
	{
		o__dup101092(new float[8]
		{
			P_0 + 0.17f,
			P_2,
			P_1,
			P_2,
			P_1,
			P_2 + 0.145f,
			P_0,
			P_2 + 0.145f
		}, ref P_3);
	}
}
