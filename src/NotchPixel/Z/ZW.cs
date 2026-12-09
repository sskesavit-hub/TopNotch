using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using R;
using W;
using WinRT;
using Windows.Foundation;

namespace Z;

internal static class ZW
{
	private static readonly string[] vsx = new string[15]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlv(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlE(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlW(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlk(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlB(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlZ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlN(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vll(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlC(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlM(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlD(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlF()
	};

	private static readonly HashSet<string> vsp = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlx(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlp(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlg(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vla(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vle(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlt(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlw(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vld(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlO(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlH(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlU(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlc(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlh(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlu(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlS(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlK(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlV(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vls(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlY(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlL(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vly(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlT(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlq()
	};

	private static readonly string[] vsg = new string[19]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vli(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlj(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vln(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlJ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlm(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlz(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlG(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlP(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCo(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCv(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCE(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCW(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCk(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCB(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCZ()
	};

	private static readonly Dictionary<(int Pid, string Name), bool> vsa = new Dictionary<(int, string), bool>();

	private static readonly object vse = new object();

	public static bool o(int P_0, string P_1, nint P_2 = 0)
	{
		if (P_0 <= 0)
		{
			return false;
		}
		if (Rp.o(P_1))
		{
			if (P_2 != 0)
			{
				return o(P_2);
			}
			return false;
		}
		lock (vse)
		{
			if (vsa.TryGetValue((P_0, P_1), out var value))
			{
				return value;
			}
			bool flag = o(P_0, P_1);
			if (vsa.Count > 256)
			{
				vsa.Clear();
			}
			vsa[(P_0, P_1)] = flag;
			return flag;
		}
	}

	private static bool o(int P_0, string P_1)
	{
		if (vsp.Contains(P_1))
		{
			return true;
		}
		string text = o(P_0).ToLowerInvariant();
		if (text.Length == 0)
		{
			return false;
		}
		if (vsg.Any(text.Contains))
		{
			return false;
		}
		if (text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vlo()))
		{
			return true;
		}
		return vsx.Any(text.Contains);
	}

	private static bool o(nint P_0)
	{
		char[] array = new char[128];
		int num = ZV.o__dup100943(P_0, array, array.Length);
		string text = ((num > 0) ? new string(array, 0, num) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		int num2 = ZV.v__dup100969(P_0, array, array.Length);
		string text2 = ((num2 > 0) ? new string(array, 0, num2) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		return Rp.o(text, text2);
	}

	private static string o(int P_0)
	{
		return v(P_0);
	}

	internal static string v(int P_0)
	{
		nint num = ZV.o__dup100924(4096u, false, (uint)P_0);
		if (num == 0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		try
		{
			char[] array = new char[1024];
			uint length = (uint)array.Length;
			return ZV.o__dup100925(num, 0u, array, ref length) ? new string(array, 0, (int)length) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		finally
		{
			ZV.k__dup100992(num);
		}
	}
}
internal sealed class Zw(string P_0)
{
	private enum Readiness
	{
		Unusable,
		Settling,
		Ready
	}

	private readonly ref struct v
	{
		[CompilerGenerated]
		private readonly nint QRG;

		[SpecialName]
		[CompilerGenerated]
		public nint o()
		{
			return QRG;
		}

		public v(string P_0)
		{
			Marshal.ThrowExceptionForHR(Zw.o(P_0, P_0.Length, out nint qRG));
			QRG = qRG;
		}

		public void v__dup100872()
		{
			Zw.o(o());
		}
	}

	[CompilerGenerated]
	private string vyx = P_0;

	private static readonly Guid vyp = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMA());

	private const int vyg = 3;

	private const long vya = 2000L;

	private const long vye = 30000L;

	private const int vyt = 7;

	private const int vyw = 9;

	private const int vyf = 10;

	private const int vyA = 12;

	private const int vyd = 13;

	private const int vyO = 14;

	private nint vyH;

	private long vyU;

	private long vyc;

	private bool? vyh;

	private bool vyI;

	private bool vyu;

	private bool vyS;

	public bool? o()
	{
		try
		{
			return R() switch
			{
				Readiness.Ready => vyh = v__dup100870() ?? vyh, 
				Readiness.Settling => vyh, 
				_ => vyh = null, 
			};
		}
		catch (Exception ex) when ((ex is COMException || ex is InvalidCastException || ex is ArgumentException || ex is OutOfMemoryException) ? true : false)
		{
			o(ex);
			return vyh = null;
		}
	}

	public unsafe bool o(bool P_0)
	{
		try
		{
			if (R() != Readiness.Ready)
			{
				return false;
			}
			v v2 = new v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMN());
			try
			{
				nint num = MarshalInspectable<object>.FromManaged(PropertyValue.CreateBoolean(P_0));
				try
				{
					int num2 = ((delegate* unmanaged[Stdcall]<nint, nint, nint, int>)o(14))(vyH, v2.o(), num);
					if (num2 < 0)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
						defaultInterpolatedStringHandler.AppendFormatted(vyx);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMl());
						defaultInterpolatedStringHandler.AppendFormatted(num2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
						WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
						return false;
					}
					vyh = P_0;
					return true;
				}
				finally
				{
					Marshal.Release(num);
				}
			}
			finally
			{
				v2.v__dup100872();
			}
		}
		catch (Exception ex) when ((ex is COMException || ex is InvalidCastException || ex is ArgumentException || ex is OutOfMemoryException) ? true : false)
		{
			o(ex);
			return false;
		}
	}

	private unsafe bool? v__dup100870()
	{
		v v2 = new v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMN());
		try
		{
			nint num = default;
			if (((delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)o(13))(vyH, v2.o(), &num) < 0 || num == 0)
			{
				return null;
			}
			try
			{
				return MarshalInspectable<object>.FromAbi(num) as bool?;
			}
			finally
			{
				Marshal.Release(num);
			}
		}
		finally
		{
			v2.v__dup100872();
		}
	}

	private Readiness R()
	{
		long tickCount = Environment.TickCount64;
		if (vyH == 0)
		{
			if (tickCount < vyc)
			{
				return Readiness.Unusable;
			}
			vyH = Q();
			vyU = tickCount;
			if (vyH == 0)
			{
				vyc = tickCount + 30000;
				return Readiness.Unusable;
			}
		}
		if (v__dup100871(12))
		{
			return Readiness.Settling;
		}
		if (v__dup100871(9) && v__dup100871(10))
		{
			return Readiness.Ready;
		}
		if (tickCount - vyU <= 2000)
		{
			return Readiness.Settling;
		}
		if (!vyu)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 3);
			defaultInterpolatedStringHandler.AppendFormatted(vyx);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMC());
			defaultInterpolatedStringHandler.AppendFormatted(v__dup100871(9));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMM());
			defaultInterpolatedStringHandler.AppendFormatted(v__dup100871(10));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		vyu = true;
		return Readiness.Unusable;
	}

	private void o(Exception P_0)
	{
		if (!vyS)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendFormatted(vyx);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Message);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		vyS = true;
	}

	private unsafe nint Q()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMD() + vyx);
			string text = registryKey?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMF()) as string;
			if (text == null || !string.Equals(Path.GetDirectoryName(text), Environment.SystemDirectory, StringComparison.OrdinalIgnoreCase))
			{
				return o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMx() + ((text == null) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMp()));
			}
			if (!NativeLibrary.TryGetExport(NativeLibrary.Load(text), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMg(), out var address))
			{
				return o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMa());
			}
			delegate* unmanaged[Stdcall]<nint, nint*, uint, int> obj = (delegate* unmanaged[Stdcall]<nint, nint*, uint, int>)address;
			v v2 = new v(vyx);
			nint num2 = default;
			try
			{
				int num = obj(v2.o(), &num2, 0u);
				if (num < 0 || num2 == 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMe());
					defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
					return o(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			finally
			{
				v2.v__dup100872();
			}
			Guid iid = vyp;
			int num3 = Marshal.QueryInterface(num2, in iid, out var ppv);
			Marshal.Release(num2);
			if (num3 < 0)
			{
				return o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMt());
			}
			int num4 = default;
			if (((delegate* unmanaged[Stdcall]<nint, int*, int>)(*(IntPtr*)((nint)(*(IntPtr*)ppv) + (nint)7 * (nint)sizeof(nint))))(ppv, &num4) < 0 || num4 != 3)
			{
				Marshal.Release(ppv);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(29, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMw());
				defaultInterpolatedStringHandler2.AppendFormatted(num4);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				return o(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			return ppv;
		}
		catch (Exception ex) when ((ex is DllNotFoundException || ex is BadImageFormatException || ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException || ex is COMException || ex is ArgumentException || ex is OutOfMemoryException) ? true : false)
		{
			return o(ex.Message);
		}
	}

	private nint o(string P_0)
	{
		if (!vyI)
		{
			WA.o__dup100001(vyx + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMf() + P_0);
		}
		vyI = true;
		return 0;
	}

	private unsafe nint o(int P_0)
	{
		return *(nint*)((nint)(*(IntPtr*)vyH) + (nint)P_0 * (nint)sizeof(nint));
	}

	private unsafe bool v__dup100871(int P_0)
	{
		byte b = 0;
		if (((delegate* unmanaged[Stdcall]<nint, byte*, int>)o(P_0))(vyH, &b) >= 0)
		{
			return b != 0;
		}
		return false;
	}

	[DllImport("combase.dll", CharSet = CharSet.Unicode, EntryPoint = "WindowsCreateString")]
	private static extern int o(string P_0, int P_1, out nint P_2);

	[DllImport("combase.dll", EntryPoint = "WindowsDeleteString")]
	private static extern int o(nint P_0);
}
