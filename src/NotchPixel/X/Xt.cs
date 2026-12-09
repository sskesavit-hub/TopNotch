using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Integrations;
using Q;
using SkiaSharp;
using W;
using k;

namespace X;

public  struct Xt(IReadOnlyList<kr> P_0, bool P_1, bool P_2, Func<CaptureKind, IReadOnlyList<QX>>? Captures = null, Func<string, SKImage?>? Thumbnail = null) : IEquatable<Xt>
{
	[CompilerGenerated]
	private  IReadOnlyList<kr> vUS = P_0;

	[CompilerGenerated]
	private  bool vUK = P_1;

	[CompilerGenerated]
	private  bool vUV = P_2;

	[CompilerGenerated]
	private readonly Func<CaptureKind, IReadOnlyList<QX>>? vUs = Captures;

	[CompilerGenerated]
	private readonly Func<string, SKImage?>? vUY = Thumbnail;

	public Func<CaptureKind, IReadOnlyList<QX>>? QUe
	{
		[CompilerGenerated]
		get
		{
			return vUs;
		}
		[CompilerGenerated]
		init
		{
			vUs = value;
		}
	}

	public Func<string, SKImage?>? QUt
	{
		[CompilerGenerated]
		get
		{
			return vUY;
		}
		[CompilerGenerated]
		init
		{
			vUY = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<kr> o()
	{
		return vUS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<kr> P_0)
	{
		vUS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vUK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vUK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vUV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vUV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkF());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkx());
		P_0.Append(o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkp());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkg());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vka());
		P_0.Append(QUe);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vke());
		P_0.Append(QUt);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xt P_0, Xt P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xt P_0, Xt P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<IReadOnlyList<kr>>.Default.GetHashCode(vUS) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUK)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUV)) * -1521134295 + EqualityComparer<Func<CaptureKind, IReadOnlyList<QX>>>.Default.GetHashCode(vUs)) * -1521134295 + EqualityComparer<Func<string, SKImage>>.Default.GetHashCode(vUY);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xt)
		{
			return Equals((Xt)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xt P_0)
	{
		if (EqualityComparer<IReadOnlyList<kr>>.Default.Equals(vUS, P_0.vUS) && EqualityComparer<bool>.Default.Equals(vUK, P_0.vUK) && EqualityComparer<bool>.Default.Equals(vUV, P_0.vUV) && EqualityComparer<Func<CaptureKind, IReadOnlyList<QX>>>.Default.Equals(vUs, P_0.vUs))
		{
			return EqualityComparer<Func<string, SKImage>>.Default.Equals(vUY, P_0.vUY);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<kr> P_0, out bool P_1, out bool P_2, out Func<CaptureKind, IReadOnlyList<QX>>? Captures, out Func<string, SKImage?>? Thumbnail)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		Captures = QUe;
		Thumbnail = QUt;
	}
}
internal static class XT
{
	private enum ActivateOptions
	{
		None
	}

	[ComImport]
	[Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C")]
	private class v
	{
	}

	[ComImport]
	[Guid("2e941141-7f97-4756-ba1d-9decde894a3d")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface R
	{
		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, [MarshalAs(UnmanagedType.LPWStr)] string? arguments, ActivateOptions P_2, out uint P_3);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1, [MarshalAs(UnmanagedType.LPWStr)] string P_2, out uint P_3);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1, out uint P_2);
	}

	private const int vuz = -1;

	public static void o(Qr P_0, string P_1)
	{
		if (!P_0.R())
		{
			return;
		}
		o(-1);
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZE() + P_1 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZW());
		if (P_0.o() == NoticeLaunchKind.Packaged && o(P_0.v()))
		{
			return;
		}
		try
		{
			using (Process.Start(new ProcessStartInfo
			{
				FileName = P_0.Q(),
				UseShellExecute = true
			}))
			{
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZk() + P_1 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
	}

	private static bool o(string P_0)
	{
		try
		{
			R r = (R)new v();
			try
			{
				int num = r.o(P_0, null, ActivateOptions.None, out var _);
				if (num >= 0)
				{
					return true;
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZB());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZX());
				defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZZ());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			finally
			{
				Marshal.ReleaseComObject(r);
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(45, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZB());
			defaultInterpolatedStringHandler2.AppendFormatted(P_0);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cf());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZN());
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
			return false;
		}
	}

	[DllImport("user32.dll", EntryPoint = "AllowSetForegroundWindow")]
	private static extern bool o(int P_0);
}
