using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;

namespace Z;

internal sealed class Zk
{
	private struct o
	{
		public uint Qvo;

		public uint Qvv;

		public int QvR;

		public uint QvQ;

		public int QvE;
	}

	private struct v
	{
		public uint QvW;

		public unsafe o* Qvk;
	}

	private struct R
	{
		public uint QvB;
	}

	private struct Q
	{
		public uint QvX;

		public int QvZ;

		public nint QvN;

		public uint Qvl;
	}

	private static readonly TimeSpan vst = TimeSpan.FromMinutes(1L);

	private readonly object vsw = new object();

	private (uint Low, int High, uint[] Nodes)[] vsf = Array.Empty<(uint, int, uint[])>();

	private DateTime vsA = DateTime.MinValue;

	private const int vsd = 808;

	private const int vsO = 24;

	private const int vsH = 800;

	private const int vsU = 0;

	private const int vsc = 6;

	private const int vsh = 25;

	private const int vsI = 78;

	private const int vsu = 3;

	private const uint vsS = 1024u;

	public long o__dup100457(int P_0)
	{
		(uint, int, uint[])[] array = o__dup100458();
		if (array.Length == 0)
		{
			return 0L;
		}
		nint num = o__dup100466(1024u, false, (uint)P_0);
		if (num == 0)
		{
			return -1L;
		}
		try
		{
			long num2 = 0L;
			bool flag = false;
			(uint, int, uint[])[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(uint, int, uint[]) tuple = array2[i];
				uint item = tuple.Item1;
				int item2 = tuple.Item2;
				uint[] item3 = tuple.Item3;
				foreach (uint num3 in item3)
				{
					long? num4 = o__dup100460(num, item, item2, num3);
					if (num4.HasValue)
					{
						long valueOrDefault = num4.GetValueOrDefault();
						num2 += valueOrDefault;
						flag = true;
					}
				}
			}
			return flag ? num2 : 0;
		}
		finally
		{
			o__dup100467(num);
		}
	}

	private (uint Low, int High, uint[] Nodes)[] o__dup100458()
	{
		lock (vsw)
		{
			if (DateTime.UtcNow - vsA < vst)
			{
				return vsf;
			}
			vsA = DateTime.UtcNow;
			try
			{
				vsf = v__dup100468();
			}
			catch (Exception ex) when ((ex is EntryPointNotFoundException || ex is DllNotFoundException) ? true : false)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCN() + ex.Message);
				vsf = Array.Empty<(uint, int, uint[])>();
			}
			return vsf;
		}
	}

	private unsafe static (uint Low, int High, uint[] Nodes)[] v__dup100468()
	{
		v v2 = default;
		if (o__dup100462(ref v2) != 0 || v2.QvW == 0)
		{
			return Array.Empty<(uint, int, uint[])>();
		}
		o[] array = new o[v2.QvW];
		fixed (o* qvk = array)
		{
			v2.Qvk = qvk;
			if (o__dup100462(ref v2) != 0)
			{
				return Array.Empty<(uint, int, uint[])>();
			}
		}
		List<(uint, int, uint[])> list = new List<(uint, int, uint[])>();
		Span<o> span = array.AsSpan(0, (int)v2.QvW);
		for (int i = 0; i < span.Length; i++)
		{
			o o2 = span[i];
			try
			{
				List<uint> list2 = new List<uint>();
				uint num = o__dup100459(o2);
				for (uint num2 = 0u; num2 < num; num2++)
				{
					if (o__dup100461(o2.Qvo, num2) == 3)
					{
						list2.Add(num2);
					}
				}
				if (list2.Count > 0)
				{
					list.Add((o2.Qvv, o2.QvR, list2.ToArray()));
				}
			}
			finally
			{
				R r = new R
				{
					QvB = o2.Qvo
				};
				o__dup100463(ref r);
			}
		}
		return list.ToArray();
	}

	private unsafe static uint o__dup100459(o P_0)
	{
		byte* ptr = stackalloc byte[808];
		new Span<byte>(ptr, 808).Clear();
		*(int*)ptr = 0;
		((int*)ptr)[1] = (int)P_0.Qvv;
		((int*)ptr)[2] = P_0.QvR;
		if (o__dup100465(ptr) != 0)
		{
			return 0u;
		}
		return ((uint*)(ptr + 24))[1];
	}

	private unsafe static long? o__dup100460(nint P_0, uint P_1, int P_2, uint P_3)
	{
		byte* ptr = stackalloc byte[808];
		new Span<byte>(ptr, 808).Clear();
		*(int*)ptr = 6;
		((int*)ptr)[1] = (int)P_1;
		((int*)ptr)[2] = P_2;
		*(nint*)(ptr + 16) = P_0;
		((int*)ptr)[200] = (int)P_3;
		if (o__dup100465(ptr) != 0)
		{
			return null;
		}
		return ((long*)ptr)[3];
	}

	private unsafe static int o__dup100461(uint P_0, uint P_1)
	{
		byte* ptr = stackalloc byte[78];
		new Span<byte>(ptr, 78).Clear();
		*(uint*)ptr = P_1;
		Q q = new Q
		{
			QvX = P_0,
			QvZ = 25,
			QvN = (nint)ptr,
			Qvl = 78u
		};
		if (o__dup100464(ref q) != 0)
		{
			return -1;
		}
		return ((int*)ptr)[1];
	}

	[DllImport("gdi32.dll", EntryPoint = "D3DKMTEnumAdapters2")]
	private static extern int o__dup100462(ref v P_0);

	[DllImport("gdi32.dll", EntryPoint = "D3DKMTCloseAdapter")]
	private static extern int o__dup100463(ref R P_0);

	[DllImport("gdi32.dll", EntryPoint = "D3DKMTQueryAdapterInfo")]
	private static extern int o__dup100464(ref Q P_0);

	[DllImport("gdi32.dll", EntryPoint = "D3DKMTQueryStatistics")]
	private unsafe static extern int o__dup100465(byte* P_0);

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess", SetLastError = true)]
	private static extern nint o__dup100466(uint P_0, bool P_1, uint P_2);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
	private static extern bool o__dup100467(nint P_0);
}
internal struct ZK
{
	public uint vTE;

	public uint vTW;

	public nint vTk;

	public uint vTB;
}
