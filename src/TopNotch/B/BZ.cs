using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using W;
using X;

namespace B;

internal sealed class BZ : IEquatable<BZ>
{
	[CompilerGenerated]
	private  Xf vkV;

	[CompilerGenerated]
	private  IReadOnlyList<BU> vks;

	public static readonly BZ vkY = new BZ(Xf.vcl, Array.Empty<BU>());

	[CompilerGenerated]
	private Type QHw
	{
		[CompilerGenerated]
		get
		{
			return typeof(BZ);
		}
	}

	public BZ(Xf P_0, IReadOnlyList<BU> P_1)
	{
		vkV = P_0;
		vks = P_1;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public Xf v()
	{
		return vkV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xf P_0)
	{
		vkV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<BU> R()
	{
		return vks;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<BU> P_0)
	{
		vks = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ux());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.up());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ug());
		P_0.Append(R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BZ? P_0, BZ? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BZ? P_0, BZ? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QHw) * -1521134295 + EqualityComparer<Xf>.Default.GetHashCode(vkV)) * -1521134295 + EqualityComparer<IReadOnlyList<BU>>.Default.GetHashCode(vks);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as BZ);
	}

	[CompilerGenerated]
	public bool Equals(BZ? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHw == P_0.QHw && EqualityComparer<Xf>.Default.Equals(vkV, P_0.vkV))
			{
				return EqualityComparer<IReadOnlyList<BU>>.Default.Equals(vks, P_0.vks);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public BZ Q()
	{
		return new BZ(this);
	}

	[CompilerGenerated]
	private BZ(BZ P_0)
	{
		vkV = P_0.vkV;
		vks = P_0.vks;
	}

	[CompilerGenerated]
	public void o(out Xf P_0, out IReadOnlyList<BU> P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
internal sealed class Bz : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Rjh = new o();

		public static Func<BJ, Bm> RjI;

		public static Func<BJ, Bm> Rju;

		internal Bm o__dup101852(BJ P_0)
		{
			return new Bm(P_0, null, false);
		}

		internal Bm v(BJ P_0)
		{
			return new Bm(P_0, null, false);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public HashSet<string> RjS;

		public Func<string, bool> RjK;

		internal bool o(string P_0)
		{
			return !RjS.Contains(P_0);
		}
	}

	private readonly Dictionary<string, SKImage?> vxl = new Dictionary<string, SKImage>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private IReadOnlyList<Bm> vxC;

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Bm> o__dup101847()
	{
		return vxC;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101848(IReadOnlyList<Bm> P_0)
	{
		vxC = P_0;
	}

	public void o__dup101849(IReadOnlyList<WU> P_0)
	{
		List<Bm> list = new List<Bm>(Bn.vDH.Select((BJ bJ) => new Bm(bJ, null, false)));
		HashSet<string> RjS = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		for (int num = 0; num < P_0.Count; num++)
		{
			WU wU = P_0[num];
			RjS.Add(wU.Q());
			list.Add(new Bm(new BJ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Li() + wU.R(), wU.v(), wU.R(), wU.Q()), o__dup101851(wU.Q()), true));
		}
		string[] array = vxl.Keys.Where((string item) => !RjS.Contains(item)).ToArray();
		foreach (string key in array)
		{
			vxl[key]?.Dispose();
			vxl.Remove(key);
		}
		list.Add(new Bm(Bn.vDU, null, false));
		o__dup101848(list);
	}

	public int o__dup101850(WU P_0)
	{
		SKImage sKImage = o__dup101851(P_0.Q());
		if (sKImage == null)
		{
			return 0;
		}
		return Math.Min(sKImage.Width, sKImage.Height);
	}

	private SKImage? o__dup101851(string P_0)
	{
		if (P_0.Length == 0)
		{
			return null;
		}
		if (vxl.TryGetValue(P_0, out SKImage value))
		{
			return value;
		}
		SKImage sKImage = null;
		try
		{
			if (File.Exists(P_0))
			{
				sKImage = SKImage.FromEncodedData(P_0);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lb() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
		vxl[P_0] = sKImage;
		return sKImage;
	}

	public void Dispose()
	{
		foreach (SKImage value in vxl.Values)
		{
			value?.Dispose();
		}
		vxl.Clear();
	}

	public Bz()
	{
		List<Bm> list = new List<Bm>();
		list.AddRange(Bn.vDH.Select((BJ P_0) => new Bm(P_0, null, false)));
		list.Add(new Bm(Bn.vDU, null, false));
		vxC = new _003C_003Ez__ReadOnlyList<Bm>(list);
		
	}
}
