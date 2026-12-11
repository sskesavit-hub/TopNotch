using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;

namespace Z;

[ComImport]
[Guid("00000121-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface Zj
{
	[PreserveSig]
	int o([MarshalAs(UnmanagedType.Bool)] bool P_0, uint P_1);

	[PreserveSig]
	int o(uint P_0);
}
internal static class ZJ
{
	private const int vjN = 9;

	private const uint vjl = 274u;

	private const nint vjC = 61472;

	private const nint vjM = 61728;

	private const int vjD = 6;

	private const int vjF = -1;

	[CompilerGenerated]
	private static readonly bool vjx = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ev()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private const uint vjp = 3u;

	public static void o(nint P_0)
	{
		bool flag = k(P_0);
		nint num = Q();
		if (flag && !o(P_0, 274u, 61728, 0))
		{
			o(P_0, 9);
		}
		nint num2 = X(P_0);
		nint num3 = ((num2 != 0 && B(num2)) ? num2 : P_0);
		bool flag2 = Z(num3);
		if (!flag2)
		{
			o(num3, true);
		}
		if (o())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 10);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDE());
			defaultInterpolatedStringHandler.AppendFormatted(R(P_0));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
			defaultInterpolatedStringHandler.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			string value;
			if (num3 == P_0)
			{
				value = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(16, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDW());
				defaultInterpolatedStringHandler2.AppendFormatted(num3, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				value = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDk());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDB());
			defaultInterpolatedStringHandler.AppendFormatted(R(num));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
			defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			defaultInterpolatedStringHandler.AppendFormatted((num != 0 && o(num, out var num4) != 0 && num4 == (uint)Environment.ProcessId) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDX() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDZ());
			defaultInterpolatedStringHandler.AppendFormatted(flag2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDN());
			defaultInterpolatedStringHandler.AppendFormatted(R(Q()));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDl());
			defaultInterpolatedStringHandler.AppendFormatted(k(P_0));
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (!flag2 && Q() != num3)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDC());
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool o()
	{
		return vjx;
	}

	public static bool o(nint P_0, nint P_1)
	{
		if (P_1 != 0)
		{
			if (P_1 != P_0)
			{
				return o(P_1, 3u) == P_0;
			}
			return true;
		}
		return false;
	}

	public static bool v(nint P_0)
	{
		string text = R(P_0);
		if (!text.Equals(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNd(), StringComparison.OrdinalIgnoreCase))
		{
			return text.Equals(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNO(), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static string R(nint P_0)
	{
		if (P_0 == 0 || o(P_0, out var num) == 0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return Path.GetFileNameWithoutExtension(ZW.v((int)num));
	}

	public static bool Q(nint P_0)
	{
		return k(P_0);
	}

	public static nint v()
	{
		nint num = Q();
		if (num == 0 || o(num, out var num2) == 0 || num2 == (uint)Environment.ProcessId)
		{
			return 0;
		}
		return num;
	}

	public static bool E(nint P_0)
	{
		if (P_0 != 0 && o(P_0, out var num) != 0)
		{
			return num != (uint)Environment.ProcessId;
		}
		return false;
	}

	public static void W(nint P_0)
	{
		if (!o(P_0, 274u, 61472, 0))
		{
			o(P_0, 6);
		}
	}

	public static void R()
	{
		o(-1);
	}

	[DllImport("user32.dll", EntryPoint = "IsIconic")]
	private static extern bool k(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	private static extern nint Q();

	[DllImport("user32.dll", EntryPoint = "GetAncestor")]
	private static extern nint o(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	private static extern bool B(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindowAsync")]
	private static extern bool o(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "GetLastActivePopup")]
	private static extern nint X(nint P_0);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	private static extern bool Z(nint P_0);

	[DllImport("user32.dll", EntryPoint = "SwitchToThisWindow")]
	private static extern void o(nint P_0, bool P_1);

	[DllImport("user32.dll", EntryPoint = "AllowSetForegroundWindow")]
	private static extern bool o(int P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "PostMessageW")]
	private static extern bool o(nint P_0, uint P_1, nint P_2, nint P_3);
}
