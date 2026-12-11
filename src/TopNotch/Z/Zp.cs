using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using N;
using W;

namespace Z;

internal static class Zp
{
	private struct o
	{
		public uint QRd;

		public v QRO;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct v
	{
		[FieldOffset(0)]
		public R QRH;

		[FieldOffset(0)]
		public Q QRU;
	}

	private struct R
	{
		public ushort QRc;

		public ushort QRh;

		public uint QRI;

		public uint QRu;

		public nint QRS;
	}

	private struct Q
	{
		public int QRK;

		public int QRV;

		public uint QRs;

		public uint QRY;

		public uint QRL;

		public nint QRy;
	}

	public const ushort vLn = 91;

	public const ushort vLJ = 16;

	public const ushort vLm = 65;

	public const ushort vLz = 68;

	public const ushort vLG = 78;

	public const ushort vLP = 83;

	private const uint vyo = 1u;

	private const uint vyv = 2u;

	public static bool o__dup100762(params ushort[] keys)
	{
		o[] array = new o[keys.Length * 2];
		for (int i = 0; i < keys.Length; i++)
		{
			array[i] = o__dup100763(keys[i], false);
			array[keys.Length * 2 - 1 - i] = o__dup100763(keys[i], true);
		}
		if (o__dup100764((uint)array.Length, array, Marshal.SizeOf<o>()) == array.Length)
		{
			return true;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCz() + Marshal.GetLastWin32Error() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lU());
		return false;
	}

	private static o o__dup100763(ushort P_0, bool P_1)
	{
		return new o
		{
			QRd = 1u,
			QRO = new v
			{
				QRH = new R
				{
					QRc = P_0,
					QRI = (P_1 ? 2u : 0u)
				}
			}
		};
	}

	[DllImport("user32.dll", EntryPoint = "SendInput", SetLastError = true)]
	private static extern uint o__dup100764(uint P_0, o[] P_1, int P_2);
}
internal static class ZP
{
	public static readonly string vJG = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW());

	private static readonly string vJP = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW());

	[SpecialName]
	public static string o()
	{
		return Path.Combine(vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tD());
	}

	[SpecialName]
	public static string v()
	{
		return Path.Combine(vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHM());
	}

	public static string R()
	{
		try
		{
			if (!ZD.E() || ZD.o().Length == 0)
			{
				return v();
			}
			InlineArray7<string> buffer = default;
			NC.v__dup100016<InlineArray7<string>, string>(ref buffer, 0) = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			NC.v__dup100016<InlineArray7<string>, string>(ref buffer, 1) = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHD();
			NC.v__dup100016<InlineArray7<string>, string>(ref buffer, 2) = ZD.o();
			NC.v__dup100016<InlineArray7<string>, string>(ref buffer, 3) = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHF();
			NC.v__dup100016<InlineArray7<string>, string>(ref buffer, 4) = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHx();
			NC.v__dup100016<InlineArray7<string>, string>(ref buffer, 5) = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW();
			NC.v__dup100016<InlineArray7<string>, string>(ref buffer, 6) = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHM();
			string text = Path.Combine(NC.o__dup100015<InlineArray7<string>, string>(in buffer, 7));
			return File.Exists(text) ? text : v();
		}
		catch (Exception)
		{
			return v();
		}
	}

	public static void Q()
	{
		try
		{
			string text = Path.Combine(vJP, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tD());
			if (!File.Exists(o()) && File.Exists(text))
			{
				Directory.CreateDirectory(vJG);
				File.Copy(text, o());
				File.Delete(text);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHp() + ex.Message);
		}
	}
}
