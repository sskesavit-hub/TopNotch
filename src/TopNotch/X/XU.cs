using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Q;
using SkiaSharp;
using W;
using WinRT;
using Windows.System;
using Windows.UI;
using Windows.UI.Composition;
using Windows.UI.Composition.Desktop;
using Z;

namespace X;

internal sealed class XU : IDisposable
{
	private struct o
	{
		public int RJq;

		public int RJi;

		public int RJb;
	}

	[ComImport]
	[Guid("29E691FA-4567-4DCA-B319-D0F207EB6807")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface v
	{
		nint o(nint P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1);

		void o(uint P_0);
	}

	private const int vcY = 17;

	private static nint vcL;

	private readonly Compositor vcy;

	private readonly DesktopWindowTarget vcr;

	private readonly SpriteVisual vcT;

	private readonly CompositionRoundedRectangleGeometry vcq;

	private (Vector2 Offset, Vector2 Size, float Radius, bool Visible) vci = (Offset: default, Size: default, Radius: -1f, Visible: false);

	[SpecialName]
	public static bool o__dup102081()
	{
		if (Environment.OSVersion.Version.Build < 22000)
		{
			return v__dup102085();
		}
		return true;
	}

	[SpecialName]
	public static bool v__dup102085()
	{
		return Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBL()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();
	}

	private XU(nint P_0)
	{
		vcy = new Compositor();
		nint num = CastExtensions.As<v>(vcy).o(P_0, false);
		try
		{
			vcr = MarshalInterface<DesktopWindowTarget>.FromAbi(num);
		}
		finally
		{
			Marshal.Release(num);
		}
		vcT = vcy.CreateSpriteVisual();
		vcT.Brush = (v__dup102085() ? ((CompositionBrush)vcy.CreateColorBrush(Color.FromArgb(144, byte.MaxValue, 48, 48))) : ((CompositionBrush)vcy.CreateHostBackdropBrush()));
		vcq = vcy.CreateRoundedRectangleGeometry();
		vcT.Clip = vcy.CreateGeometricClip(vcq);
		vcT.IsVisible = false;
		vcr.Root = vcT;
	}

	public static XU? o__dup102082(nint P_0)
	{
		if (!o__dup102081() || P_0 == 0)
		{
			return null;
		}
		try
		{
			R();
			if (!v__dup102085())
			{
				int num = 1;
				int num2 = ZV.o__dup100928(P_0, 17u, ref num, 4);
				if (num2 != 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBy());
					defaultInterpolatedStringHandler.AppendFormatted(num2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBr());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			return new XU(P_0);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBT() + ex.Message);
			return null;
		}
	}

	public void o__dup102083(SKRect P_0, float P_1, bool P_2, bool P_3)
	{
		float num = (P_2 ? (P_0.Top - P_1) : P_0.Top);
		Vector2 vector = new Vector2(MathF.Round(P_0.Left), MathF.Round(num));
		Vector2 vector2 = new Vector2(MathF.Round(P_0.Width), MathF.Round(P_0.Bottom - num));
		float num2 = MathF.Round(P_1 * 2f) / 2f;
		P_3 &= vector2.X >= 1f && vector2.Y >= 1f;
		Vector2 vector3 = vector2;
		float num3 = num2;
		bool flag = P_3;
		(Vector2, Vector2, float, bool) tuple = vci;
		if (!(vector == tuple.Item1) || !(vector3 == tuple.Item2) || num3 != tuple.Item3 || flag != tuple.Item4)
		{
			vci = (Offset: vector, Size: vector2, Radius: num2, Visible: P_3);
			vcT.IsVisible = P_3;
			if (P_3)
			{
				vcT.Offset = new Vector3(vector, 0f);
				vcT.Size = vector2;
				vcq.Size = vector2;
				vcq.CornerRadius = new Vector2(num2, num2);
			}
		}
	}

	public void Dispose()
	{
		try
		{
			vcr.Root = null;
			vcT.Dispose();
			vcq.Dispose();
			vcr.Dispose();
			vcy.Dispose();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBq() + ex.Message);
		}
	}

	private static void R()
	{
		if ((object)DispatcherQueue.GetForCurrentThread() == null)
		{
			Marshal.ThrowExceptionForHR(o__dup102084(new o
			{
				RJq = Marshal.SizeOf<o>(),
				RJi = 2,
				RJb = 0
			}, out vcL));
		}
	}

	[DllImport("CoreMessaging.dll", EntryPoint = "CreateDispatcherQueueController")]
	private static extern int o__dup102084(o P_0, out nint P_1);
}
internal static class Xu
{
	private static volatile Qd vhO = QO.o(50, 2.2f);

	private static int vhH = 50;

	[SpecialName]
	public static Qd o()
	{
		return vhO;
	}

	public static void o(int P_0)
	{
		P_0 = QO.o(P_0);
		if (P_0 != vhH)
		{
			vhH = P_0;
			vhO = QO.o(P_0, 2.2f);
			Xy.o__dup102324(P_0);
		}
	}
}
