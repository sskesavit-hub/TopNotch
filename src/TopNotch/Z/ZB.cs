using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Vortice.DXGI;
using W;

namespace Z;

internal sealed class ZB : IDisposable
{
	private struct o
	{
		public uint QvC;

		public int QvM;
	}

	private struct v
	{
		public o QvD;

		public uint QvF;
	}

	private struct R
	{
		public uint Qvx;
	}

	private struct Q
	{
		public uint Qvp;

		public int Qvg;

		public nint Qva;

		public uint Qve;
	}

	private struct E
	{
		public uint Qvt;

		public ulong Qvw;

		public ulong Qvf;

		public ulong QvA;

		public ulong Qvd;

		public ulong QvO;

		public uint QvH;

		public uint QvU;

		public uint Qvc;

		public byte Qvh;
	}

	[CompilerGenerated]
	private sealed class W
	{
		public long QvI;

		internal bool o((uint Handle, long Luid) a)
		{
			return a.Luid == QvI;
		}

		internal bool v((uint Handle, long Luid) a)
		{
			return a.Luid == QvI;
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public uint Qvu;

		internal bool o((uint Handle, long Luid) a)
		{
			return a.Handle == Qvu;
		}
	}

	private const int vsK = 62;

	private readonly List<(uint Handle, long Luid)> vsV = new List<(uint, long)>();

	private bool vss;

	private readonly HashSet<uint> vsY = new HashSet<uint>();

	public ulong o__dup100147(long? P_0 = null)
	{
		if (!vss)
		{
			o__dup100149();
		}
		if (P_0.HasValue)
		{
			long QvI = P_0.GetValueOrDefault();
			if (vsV.Exists(((uint Handle, long Luid) a) => a.Luid == QvI))
			{
				return o__dup100148(vsV.Find(((uint Handle, long Luid) a) => a.Luid == QvI).Handle);
			}
		}
		ulong num = 0uL;
		foreach (var item2 in vsV)
		{
			uint item = item2.Handle;
			num = Math.Max(num, o__dup100148(item));
		}
		return num;
	}

	private ulong o__dup100148(uint P_0)
	{
		E structure = default;
		int num = Marshal.SizeOf<E>();
		nint num2 = Marshal.AllocHGlobal(num);
		try
		{
			Marshal.StructureToPtr(structure, num2, fDeleteOld: false);
			Q q = new Q
			{
				Qvp = P_0,
				Qvg = 62,
				Qva = num2,
				Qve = (uint)num
			};
			int num3 = o__dup100152(ref q);
			if (num3 == 0)
			{
				structure = Marshal.PtrToStructure<E>(num2);
			}
			if (vsY.Add(P_0))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 5);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCl());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCC());
				defaultInterpolatedStringHandler.AppendFormatted(vsV.Find(((uint Handle, long Luid) a) => a.Handle == P_0).Luid, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCM());
				defaultInterpolatedStringHandler.AppendFormatted(num3, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
				defaultInterpolatedStringHandler.AppendFormatted((double)structure.Qvc / 10.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCD());
				defaultInterpolatedStringHandler.AppendFormatted(structure.QvH);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCF());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return (num3 == 0) ? structure.Qvc : 0u;
		}
		finally
		{
			Marshal.FreeHGlobal(num2);
		}
	}

	private void o__dup100149()
	{
		vss = true;
		try
		{
			using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
			IDXGIAdapter1 adapterOut;
			for (uint num = 0u; iDXGIFactory.EnumAdapters1(num, out adapterOut).Success; num++)
			{
				using (adapterOut)
				{
					AdapterDescription1 description = adapterOut.Description1;
					if ((description.Flags & AdapterFlags.Software) == 0)
					{
						v v2 = new v
						{
							QvD = new o
							{
								QvC = description.Luid.LowPart,
								QvM = description.Luid.HighPart
							}
						};
						long item = (long)(((ulong)(uint)description.Luid.HighPart << 32) | description.Luid.LowPart);
						if (o__dup100150(ref v2) == 0)
						{
							vsV.Add((v2.QvF, item));
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCx() + ex.Message);
		}
	}

	public void Dispose()
	{
		foreach (var item2 in vsV)
		{
			uint item = item2.Handle;
			R r = new R
			{
				Qvx = item
			};
			o__dup100151(ref r);
		}
		vsV.Clear();
	}

	[DllImport("gdi32.dll", EntryPoint = "D3DKMTOpenAdapterFromLuid")]
	private static extern int o__dup100150(ref v P_0);

	[DllImport("gdi32.dll", EntryPoint = "D3DKMTCloseAdapter")]
	private static extern int o__dup100151(ref R P_0);

	[DllImport("gdi32.dll", EntryPoint = "D3DKMTQueryAdapterInfo")]
	private static extern int o__dup100152(ref Q P_0);
}
[ComImport]
[Guid("00000122-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface Zb
{
	[PreserveSig]
	int o(IDataObject P_0, uint P_1, Zi P_2, ref uint P_3);

	[PreserveSig]
	int o(uint P_0, Zi P_1, ref uint P_2);

	[PreserveSig]
	int o();

	[PreserveSig]
	int v(IDataObject P_0, uint P_1, Zi P_2, ref uint P_3);
}
