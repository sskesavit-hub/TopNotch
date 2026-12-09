using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using v;

namespace W;

internal static class Wm
{
	private delegate bool o(nint P_0, nint P_1);

	[CompilerGenerated]
	private sealed class v
	{
		public StringBuilder ReD;

		public StringBuilder ReF;

		public List<nint> Rex;

		internal bool o(nint P_0, nint P_1)
		{
			ReD.Clear();
			ReF.Clear();
			Wm.o__dup100211(P_0, ReD, ReD.Capacity);
			v__dup100214(P_0, ReF, ReF.Capacity);
			if (!vm.o(ReD.ToString(), ReF.ToString()))
			{
				Rex.Add(P_0);
			}
			return true;
		}
	}

	private static readonly uint mW = o__dup100213(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tB());

	public static int o__dup100207(IEnumerable<nint> P_0)
	{
		int num = 0;
		foreach (nint item in P_0.Distinct())
		{
			if (item != 0 && v__dup100215(item) && o__dup100212(item, mW, 0, 0))
			{
				num++;
			}
		}
		return num;
	}

	public static bool o__dup100208(nint P_0)
	{
		if (P_0 == 0 || !v__dup100215(P_0))
		{
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder(256);
		StringBuilder stringBuilder2 = new StringBuilder(256);
		o__dup100211(P_0, stringBuilder, stringBuilder.Capacity);
		v__dup100214(P_0, stringBuilder2, stringBuilder2.Capacity);
		if (!vm.o(stringBuilder.ToString(), stringBuilder2.ToString()))
		{
			return o__dup100212(P_0, mW, 0, 0);
		}
		return false;
	}

	public static int o__dup100209()
	{
		List<nint> Rex = new List<nint>();
		StringBuilder ReD = new StringBuilder(256);
		StringBuilder ReF = new StringBuilder(256);
		o__dup100210((nint P_0, nint P_1) =>
		{
			ReD.Clear();
			ReF.Clear();
			o__dup100211(P_0, ReD, ReD.Capacity);
			v__dup100214(P_0, ReF, ReF.Capacity);
			if (!vm.o(ReD.ToString(), ReF.ToString()))
			{
				Rex.Add(P_0);
			}
			return true;
		}, 0);
		return o__dup100207(Rex);
	}

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	private static extern bool o__dup100210(o P_0, nint P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassNameW")]
	private static extern int o__dup100211(nint P_0, StringBuilder P_1, int P_2);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetWindowTextW")]
	private static extern int v__dup100214(nint P_0, StringBuilder P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "IsWindow")]
	private static extern bool v__dup100215(nint P_0);

	[DllImport("user32.dll", EntryPoint = "SendNotifyMessage")]
	private static extern bool o__dup100212(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterWindowMessage")]
	private static extern uint o__dup100213(string P_0);
}
