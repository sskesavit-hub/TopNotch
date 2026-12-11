using System;
using System.Runtime.InteropServices;

namespace Z;

internal static class ZR
{
	[StructLayout(LayoutKind.Explicit, Size = 448)]
	public struct o
	{
		[FieldOffset(0)]
		public nint QoK;

		[FieldOffset(8)]
		public nint QoV;

		[FieldOffset(28)]
		public uint Qos;

		[FieldOffset(424)]
		public nint QoY;

		[FieldOffset(440)]
		public nint QoL;
	}

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void v(nint P_0);

	private struct R
	{
		public ulong Qoy;

		public uint Qor;

		public uint QoT;
	}

	private struct Q
	{
		public uint Qoq;

		public uint Qoi;

		public uint Qob;

		public Guid Qoj;

		public nint Qon;

		public uint QoJ;
	}

	public const uint vKT = 0u;

	public const uint vKq = 5u;

	public const uint vKi = 87u;

	public const uint vKb = 183u;

	public const uint vKj = 4201u;

	public const uint vKn = 131072u;

	public const uint vKJ = 256u;

	public const uint vKm = 1u;

	public const uint vKz = 1u;

	public const byte vKG = 4;

	public const uint vKP = 256u;

	public const uint vVo = 268435456u;

	public const uint vVv = 4096u;

	private const uint vVR = 2147484160u;

	private const uint vVQ = 2u;

	public const ulong vVE = ulong.MaxValue;

	private const int vVW = 120;

	private const int vVk = 2048;

	private const int vVB = 0;

	private const int vVX = 40;

	private const int vVZ = 44;

	private const int vVN = 48;

	private const int vVl = 52;

	private const int vVC = 56;

	private const int vVM = 64;

	private const int vVD = 68;

	private const int vVF = 112;

	private const int vVx = 116;

	public const int vVp = 100;

	private const uint vVg = 16u;

	public const int vVa = 12;

	public const int vVe = 16;

	public const int vVt = 24;

	public const int vVw = 40;

	public const int vVf = 4;

	public const ushort vVA = 32;

	public const int vVd = 86;

	public const int vVO = 96;

	public static nint o__dup100781(bool P_0 = true)
	{
		int num = 4216;
		nint num2 = Marshal.AllocHGlobal(num);
		for (int i = 0; i < num; i += 8)
		{
			Marshal.WriteInt64(num2, i, 0L);
		}
		Marshal.WriteInt32(num2, 0, num);
		Marshal.WriteInt32(num2, 40, 1);
		Marshal.WriteInt32(num2, 44, 131072);
		Marshal.WriteInt32(num2, 48, 64);
		Marshal.WriteInt32(num2, 52, 8);
		Marshal.WriteInt32(num2, 56, 32);
		Marshal.WriteInt32(num2, 64, 0x100 | (P_0 ? 16 : 0));
		Marshal.WriteInt32(num2, 68, (!P_0) ? 1 : 100);
		Marshal.WriteInt32(num2, 116, 120);
		Marshal.WriteInt32(num2, 112, 2168);
		return num2;
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "StartTraceW")]
	public static extern uint o__dup100782(out ulong P_0, string P_1, nint P_2);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "ControlTraceW")]
	public static extern uint o__dup100783(ulong P_0, string? P_1, nint P_2, uint P_3);

	[DllImport("advapi32.dll", EntryPoint = "EnableTraceEx2")]
	public static extern uint o__dup100784(ulong P_0, ref Guid P_1, uint P_2, byte P_3, ulong P_4, ulong P_5, uint P_6, nint P_7);

	public static uint o__dup100785(ulong P_0, Guid P_1, byte P_2, ReadOnlySpan<ushort> P_3)
	{
		int num = 4 + 2 * P_3.Length;
		nint num2 = Marshal.AllocHGlobal(num);
		nint num3 = Marshal.AllocHGlobal(Marshal.SizeOf<R>());
		nint num4 = Marshal.AllocHGlobal(Marshal.SizeOf<Q>());
		try
		{
			Marshal.WriteByte(num2, 0, 1);
			Marshal.WriteByte(num2, 1, 0);
			Marshal.WriteInt16(num2, 2, (short)P_3.Length);
			for (int i = 0; i < P_3.Length; i++)
			{
				Marshal.WriteInt16(num2, 4 + 2 * i, (short)P_3[i]);
			}
			Marshal.StructureToPtr(new R
			{
				Qoy = (ulong)num2,
				Qor = (uint)num,
				QoT = 2147484160u
			}, num3, fDeleteOld: false);
			Marshal.StructureToPtr(new Q
			{
				Qoq = 2u,
				Qon = num3,
				QoJ = 1u
			}, num4, fDeleteOld: false);
			return o__dup100784(P_0, ref P_1, 1u, P_2, 0uL, 0uL, 0u, num4);
		}
		finally
		{
			Marshal.FreeHGlobal(num4);
			Marshal.FreeHGlobal(num3);
			Marshal.FreeHGlobal(num2);
		}
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenTraceW", SetLastError = true)]
	public static extern ulong o__dup100786(ref o P_0);

	[DllImport("advapi32.dll", EntryPoint = "ProcessTrace")]
	public static extern uint o__dup100787(ulong[] P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("advapi32.dll", EntryPoint = "CloseTrace")]
	public static extern uint o__dup100788(ulong P_0);
}
internal struct Zr
{
	public uint vby;

	public uint vbr;

	public nuint vbT;

	public nuint vbq;

	public nuint vbi;

	public nuint vbb;

	public nuint vbj;

	public nuint vbn;

	public nuint vbJ;

	public nuint vbm;

	public nuint vbz;

	public nuint vbG;

	public ulong vbP;
}
