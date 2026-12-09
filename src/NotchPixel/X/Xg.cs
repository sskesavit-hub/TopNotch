using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using Z;

namespace X;

public  struct Xg(bool P_0, bool P_1, IReadOnlyList<string> P_2) : IEquatable<Xg>
{
	[CompilerGenerated]
	private  bool vUf = P_0;

	[CompilerGenerated]
	private  bool vUA = P_1;

	[CompilerGenerated]
	private  IReadOnlyList<string> vUd = P_2;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return vUf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vUf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vUA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vUA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> R()
	{
		return vUd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<string> P_0)
	{
		vUd = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkk());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkB());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkX());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fx());
		P_0.Append(R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xg P_0, Xg P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xg P_0, Xg P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<bool>.Default.GetHashCode(vUf) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUA)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(vUd);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xg)
		{
			return Equals((Xg)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xg P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(vUf, P_0.vUf) && EqualityComparer<bool>.Default.Equals(vUA, P_0.vUA))
		{
			return EqualityComparer<IReadOnlyList<string>>.Default.Equals(vUd, P_0.vUd);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out IReadOnlyList<string> P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
internal static class XG
{
	private struct o
	{
		public uint RPy;

		public v RPr;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct v
	{
		[FieldOffset(0)]
		public R RPT;

		[FieldOffset(0)]
		public Q RPq;
	}

	private struct R
	{
		public int RPi;

		public int RPb;

		public uint RPj;

		public uint RPn;

		public uint RPJ;

		public nuint RPm;
	}

	private struct Q
	{
		public ushort RPz;

		public ushort RPG;

		public uint RPP;

		public uint Qoo;

		public nuint Qov;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class E
	{
		public static readonly E QoR = new E();

		internal bool o()
		{
			return XG.o__dup100818(Environment.ProcessId);
		}
	}

	private const uint vSn = 0u;

	private const uint vSJ = 1u;

	private const uint vSm = 2u;

	private const uint vSz = 4u;

	private const uint vSG = 1u;

	private const uint vSP = 2048u;

	private const int vKo = 120;

	private const string vKv = "30";

	private const uint vKR = 4096u;

	private const uint vKQ = 8u;

	private const int vKE = 20;

	private static readonly Lazy<bool> vKW = new Lazy<bool>(() => o__dup100818(Environment.ProcessId));

	private static (uint Down, uint Up) o__dup100816(string button)
	{
		if (!(button == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZb()))
		{
			if (button == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZj())
			{
				return (Down: 32u, Up: 64u);
			}
			return (Down: 2u, Up: 4u);
		}
		return (Down: 8u, Up: 16u);
	}

	public static bool o__dup100817()
	{
		nint num = B();
		if (num == 0)
		{
			return false;
		}
		o__dup100825(num, out var num2);
		if (num2 != 0 && !vKW.Value)
		{
			return o__dup100818((int)num2);
		}
		return false;
	}

	private static bool o__dup100818(int P_0)
	{
		nint num = o__dup100827(4096u, false, (uint)P_0);
		if (num == 0)
		{
			return true;
		}
		try
		{
			if (!o__dup100829(num, 8u, out var num2))
			{
				return true;
			}
			try
			{
				uint num3;
				int num4;
				return !o__dup100830(num2, 20, out num3, 4, out num4) || num3 != 0;
			}
			finally
			{
				o__dup100828(num2);
			}
		}
		finally
		{
			o__dup100828(num);
		}
	}

	public static void v__dup100831()
	{
		if (o__dup100817())
		{
			throw new Eu();
		}
	}

	public static void o__dup100819(int P_0, int P_1)
	{
		o__dup100823(o__dup100821(1u, P_0, P_1));
	}

	public static void v__dup100832(string P_0)
	{
		var (num, num2) = o__dup100816(P_0);
		o__dup100823(o__dup100821(num), o__dup100821(num2));
	}

	public static void R__dup100835(string P_0)
	{
		o__dup100823(o__dup100821(o__dup100816(P_0).Down));
	}

	public static void Q__dup100837(string P_0)
	{
		v__dup100834(o__dup100821(o__dup100816(P_0).Up));
	}

	public static void v__dup100833(int P_0)
	{
		o__dup100823(o__dup100821(2048u, 0, 0, (uint)(P_0 * 120)));
	}

	public static void E__dup100839(string P_0)
	{
		o[] array = new o[P_0.Length * 2];
		for (int i = 0; i < P_0.Length; i++)
		{
			array[i * 2] = o__dup100822(P_0[i], 4u);
			array[i * 2 + 1] = o__dup100822(P_0[i], 6u);
		}
		o__dup100823(array);
	}

	public static void R__dup100836()
	{
		if (!o__dup100817())
		{
			Zp.o__dup100762(91, 68);
		}
		else
		{
			o__dup100820(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZu(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZJ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZm());
		}
	}

	public static void Q__dup100838()
	{
		if (!X())
		{
			throw new IOException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZz());
		}
	}

	public static void E__dup100840()
	{
		if (!o__dup100826(false, false, false))
		{
			throw new IOException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZG());
		}
	}

	public static void W()
	{
		o__dup100820(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNo(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNR());
	}

	public static void k()
	{
		o__dup100820(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNQ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNR());
	}

	private static void o__dup100820(string P_0, params string[] arguments)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(P_0)
		{
			CreateNoWindow = true,
			UseShellExecute = false
		};
		foreach (string item in arguments)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		using (Process.Start(processStartInfo))
		{
		}
	}

	private static o o__dup100821(uint P_0, int P_1 = 0, int P_2 = 0, uint P_3 = 0u)
	{
		return new o
		{
			RPy = 0u,
			RPr = new v
			{
				RPT = new R
				{
					RPi = P_1,
					RPb = P_2,
					RPj = P_3,
					RPn = P_0
				}
			}
		};
	}

	private static o o__dup100822(char P_0, uint P_1)
	{
		return new o
		{
			RPy = 1u,
			RPr = new v
			{
				RPq = new Q
				{
					RPG = P_0,
					RPP = P_1
				}
			}
		};
	}

	private static void o__dup100823(params o[] inputs)
	{
		v__dup100831();
		v__dup100834(inputs);
	}

	private static void v__dup100834(params o[] inputs)
	{
		if (o__dup100824((uint)inputs.Length, inputs, Marshal.SizeOf<o>()) != inputs.Length)
		{
			throw new IOException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNE());
		}
	}

	[DllImport("user32.dll", EntryPoint = "SendInput", SetLastError = true)]
	private static extern uint o__dup100824(uint P_0, [In] o[] P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	private static extern nint B();

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o__dup100825(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "LockWorkStation")]
	private static extern bool X();

	[DllImport("powrprof.dll", EntryPoint = "SetSuspendState")]
	private static extern bool o__dup100826(bool P_0, bool P_1, bool P_2);

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess")]
	private static extern nint o__dup100827(uint P_0, bool P_1, uint P_2);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
	private static extern bool o__dup100828(nint P_0);

	[DllImport("advapi32.dll", EntryPoint = "OpenProcessToken")]
	private static extern bool o__dup100829(nint P_0, uint P_1, out nint P_2);

	[DllImport("advapi32.dll", EntryPoint = "GetTokenInformation")]
	private static extern bool o__dup100830(nint P_0, int P_1, out uint P_2, int P_3, out int P_4);
}
