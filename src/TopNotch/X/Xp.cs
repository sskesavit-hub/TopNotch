using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using W;

namespace X;

public  struct Xp(Er P_0, DateTimeOffset P_1, bool P_2, Ey? Open = null, EJ? Summary = null, bool? P_5 = null, IReadOnlyDictionary<string, string>? Names = null, string P_7 = "", IReadOnlyCollection<string>? Unseen = null, int P_9 = 0) : IEquatable<Xp>
{
	[CompilerGenerated]
	private  Er vUC = P_0;

	[CompilerGenerated]
	private  DateTimeOffset vUM = P_1;

	[CompilerGenerated]
	private  bool vUD = P_2;

	[CompilerGenerated]
	private  Ey? vUF = Open;

	[CompilerGenerated]
	private  EJ? vUx = Summary;

	[CompilerGenerated]
	private  bool? vUp = P_5;

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<string, string>? vUg = Names;

	[CompilerGenerated]
	private  string vUa = P_7;

	[CompilerGenerated]
	private readonly IReadOnlyCollection<string>? vUe = Unseen;

	[CompilerGenerated]
	private  int vUt = P_9;

	public static readonly Xp vUw = new Xp(Er.xm, DateTimeOffset.MinValue, false, null, null, null, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	public Ey? QUF
	{
		[CompilerGenerated]
		get
		{
			return vUF;
		}
		[CompilerGenerated]
		set
		{
			vUF = value;
		}
	}

	public EJ? QUx
	{
		[CompilerGenerated]
		get
		{
			return vUx;
		}
		[CompilerGenerated]
		set
		{
			vUx = value;
		}
	}

	public IReadOnlyDictionary<string, string>? QUp
	{
		[CompilerGenerated]
		get
		{
			return vUg;
		}
		[CompilerGenerated]
		init
		{
			vUg = value;
		}
	}

	public IReadOnlyCollection<string>? QUg
	{
		[CompilerGenerated]
		get
		{
			return vUe;
		}
		[CompilerGenerated]
		init
		{
			vUe = value;
		}
	}

	public Ey? QUa => o().Qda;

	[SpecialName]
	[CompilerGenerated]
	public Er o()
	{
		return vUC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Er P_0)
	{
		vUC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset v()
	{
		return vUM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		vUM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vUD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vUD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? W()
	{
		return vUp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool? P_0)
	{
		vUp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string B()
	{
		return vUa;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vUa = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Z()
	{
		return vUt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vUt = P_0;
	}

	[SpecialName]
	public IReadOnlyList<Ey> N()
	{
		return o().o__dup514(QUg);
	}

	public bool v(Ey P_0)
	{
		return QUg?.Contains(P_0.l()) ?? false;
	}

	public string R(Ey P_0)
	{
		if (P_0.Z().Length > 0)
		{
			string text = QUp?.GetValueOrDefault(P_0.Z());
			if (text != null)
			{
				return text;
			}
		}
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
	}

	[SpecialName]
	public IReadOnlyList<Ey> l()
	{
		return o().o__dup513();
	}

	[SpecialName]
	public IReadOnlyList<Ey> C()
	{
		return o().v__dup518();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWb());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWj());
		P_0.Append(o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tW());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWn());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWJ());
		P_0.Append(QUF);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWm());
		P_0.Append(QUx);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWz());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWG());
		P_0.Append(QUp);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWP());
		P_0.Append((object?)B());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vko());
		P_0.Append(QUg);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkv());
		P_0.Append(Z().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkR());
		P_0.Append(N());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkQ());
		P_0.Append(l());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkE());
		P_0.Append(C());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkW());
		P_0.Append(QUa);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xp P_0, Xp P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xp P_0, Xp P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((EqualityComparer<Er>.Default.GetHashCode(vUC) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(vUM)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUD)) * -1521134295 + EqualityComparer<Ey>.Default.GetHashCode(vUF)) * -1521134295 + EqualityComparer<EJ>.Default.GetHashCode(vUx)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(vUp)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(vUg)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vUa)) * -1521134295 + EqualityComparer<IReadOnlyCollection<string>>.Default.GetHashCode(vUe)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vUt);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xp)
		{
			return Equals((Xp)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xp P_0)
	{
		if (EqualityComparer<Er>.Default.Equals(vUC, P_0.vUC) && EqualityComparer<DateTimeOffset>.Default.Equals(vUM, P_0.vUM) && EqualityComparer<bool>.Default.Equals(vUD, P_0.vUD) && EqualityComparer<Ey>.Default.Equals(vUF, P_0.vUF) && EqualityComparer<EJ>.Default.Equals(vUx, P_0.vUx) && EqualityComparer<bool?>.Default.Equals(vUp, P_0.vUp) && EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(vUg, P_0.vUg) && EqualityComparer<string>.Default.Equals(vUa, P_0.vUa) && EqualityComparer<IReadOnlyCollection<string>>.Default.Equals(vUe, P_0.vUe))
		{
			return EqualityComparer<int>.Default.Equals(vUt, P_0.vUt);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out Er P_0, out DateTimeOffset P_1, out bool P_2, out Ey? Open, out EJ? Summary, out bool? P_5, out IReadOnlyDictionary<string, string>? Names, out string P_7, out IReadOnlyCollection<string>? Unseen, out int P_9)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		Open = QUF;
		Summary = QUx;
		P_5 = W();
		Names = QUp;
		P_7 = B();
		Unseen = QUg;
		P_9 = Z();
	}
}
internal static class XP
{
	private struct o
	{
		public uint QoQ;

		public int QoE;
	}

	private struct v
	{
		public o QoW;

		public uint Qok;

		public uint QoB;

		public uint QoX;

		public o QoZ;

		public uint QoN;

		public uint Qol;

		public uint QoC;

		public uint QoM;

		public uint QoD;

		public uint QoF;

		public uint Qox;

		public uint Qop;

		public int Qog;

		public uint Qoa;

		public uint Qoe;
	}

	[StructLayout(LayoutKind.Sequential, Size = 64)]
	private struct R
	{
		public uint Qot;

		public uint Qow;

		public o Qof;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct Q
	{
		public uint QoA;

		public uint Qod;

		public o QoO;

		public uint QoH;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string QoU;
	}

	private const uint vKk = 2u;

	private const uint vKB = 1u;

	public static string? o__dup102071()
	{
		try
		{
			if (o__dup102072(2u, out var num, out var num2) != 0 || num == 0)
			{
				return null;
			}
			v[] array = new v[num];
			R[] array2 = new R[num2];
			if (o__dup102073(2u, ref num, array, ref num2, array2, 0) != 0)
			{
				return null;
			}
			for (int i = 0; i < num; i++)
			{
				if (EZ.o(array[i].QoC))
				{
					Q q = new Q
					{
						QoA = 1u,
						Qod = (uint)Marshal.SizeOf<Q>(),
						QoO = array[i].QoW,
						QoH = array[i].Qok
					};
					if (o__dup102074(ref q) == 0 && !string.IsNullOrEmpty(q.QoU))
					{
						return q.QoU;
					}
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNW() + ex.Message);
		}
		return null;
	}

	[DllImport("user32.dll", EntryPoint = "GetDisplayConfigBufferSizes")]
	private static extern int o__dup102072(uint P_0, out uint P_1, out uint P_2);

	[DllImport("user32.dll", EntryPoint = "QueryDisplayConfig")]
	private static extern int o__dup102073(uint P_0, ref uint P_1, [Out] v[] P_2, ref uint P_3, [Out] R[] P_4, nint P_5);

	[DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo")]
	private static extern int o__dup102074(ref Q P_0);
}
