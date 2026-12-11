using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;

namespace B;

internal static class BM
{
	[CompilerGenerated]
	private sealed class o
	{
		public Guid RKJ;

		internal bool o__dup100526((Guid Id, string Name) m)
		{
			return m.Id == RKJ;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public Guid RKm;

		internal bool o((Guid Id, string Name) m)
		{
			return m.Id == RKm;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string RKz;

		internal bool o((Guid Id, string Name) m)
		{
			return m.Name == RKz;
		}
	}

	private static readonly Guid vBV = Guid.Empty;

	private static readonly Guid vBs = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sw());

	private static readonly Guid vBY = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sf());

	private static readonly Guid vBL = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SA());

	private static readonly (Guid Id, string Name)[] vBy = new (Guid, string)[4]
	{
		(vBs, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qo()),
		(vBV, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.St()),
		(vBY, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sd()),
		(vBL, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SO())
	};

	public static readonly (string Name, string Label)[] vBr = new (string, string)[3]
	{
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qo(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SH()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.St(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.St()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SO(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SU())
	};

	public static string? o__dup100521()
	{
		try
		{
			if (o__dup100523(out var RKJ) != 0)
			{
				return null;
			}
			return vBy.FirstOrDefault(((Guid Id, string Name) m) => m.Id == RKJ).Name ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.St();
		}
		catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException) ? true : false)
		{
			return null;
		}
	}

	public static string? v__dup100524()
	{
		try
		{
			if (o__dup100523(out var RKm) != 0)
			{
				return null;
			}
			int val = Array.FindIndex(vBy, ((Guid Id, string Name) m) => m.Id == RKm);
			for (int num = 1; num <= vBy.Length; num++)
			{
				(Guid, string) tuple = vBy[(Math.Max(val, 0) + num) % vBy.Length];
				var (guid, _) = tuple;
				if (v__dup100525(ref guid) == 0)
				{
					return tuple.Item2;
				}
			}
			return null;
		}
		catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException) ? true : false)
		{
			return null;
		}
	}

	public static bool o__dup100522(string P_0)
	{
		try
		{
			(Guid, string) tuple = vBy.FirstOrDefault(((Guid Id, string Name) m) => m.Name == P_0);
			if (tuple.Item2 == null)
			{
				return false;
			}
			var (guid, _) = tuple;
			return v__dup100525(ref guid) == 0;
		}
		catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException) ? true : false)
		{
			return false;
		}
	}

	[DllImport("powrprof.dll", EntryPoint = "PowerGetActualOverlayScheme")]
	private static extern uint o__dup100523(out Guid P_0);

	[DllImport("powrprof.dll", EntryPoint = "PowerSetActiveOverlayScheme")]
	private static extern uint v__dup100525(ref Guid P_0);
}
public sealed class Bm : IEquatable<Bm>
{
	[CompilerGenerated]
	private  BJ vxX;

	[CompilerGenerated]
	private readonly SKImage? vxZ;

	[CompilerGenerated]
	private  bool vxN;

	[CompilerGenerated]
	private Type QHs
	{
		[CompilerGenerated]
		get
		{
			return typeof(Bm);
		}
	}

	public SKImage? QHY
	{
		[CompilerGenerated]
		get
		{
			return vxZ;
		}
		[CompilerGenerated]
		init
		{
			vxZ = value;
		}
	}

	public Bm(BJ P_0, SKImage? Icon, bool P_2)
	{
		vxX = P_0;
		vxZ = Icon;
		vxN = P_2;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public BJ v()
	{
		return vxX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(BJ P_0)
	{
		vxX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vxN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vxN = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LT());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lq());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
		P_0.Append(QHY);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fj());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Bm? P_0, Bm? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Bm? P_0, Bm? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(QHs) * -1521134295 + EqualityComparer<BJ>.Default.GetHashCode(vxX)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(vxZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vxN);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Bm);
	}

	[CompilerGenerated]
	public bool Equals(Bm? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHs == P_0.QHs && EqualityComparer<BJ>.Default.Equals(vxX, P_0.vxX) && EqualityComparer<SKImage>.Default.Equals(vxZ, P_0.vxZ))
			{
				return EqualityComparer<bool>.Default.Equals(vxN, P_0.vxN);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Bm E()
	{
		return new Bm(this);
	}

	[CompilerGenerated]
	private Bm(Bm P_0)
	{
		vxX = P_0.vxX;
		vxZ = P_0.vxZ;
		vxN = P_0.vxN;
	}

	[CompilerGenerated]
	public void o(out BJ P_0, out SKImage? Icon, out bool P_2)
	{
		P_0 = v();
		Icon = QHY;
		P_2 = Q();
	}
}
