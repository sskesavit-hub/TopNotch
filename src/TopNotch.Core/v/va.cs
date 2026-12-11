using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace v;

public sealed class va : IEquatable<va>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o tD = new o();

		public static Func<vg, bool> tF;

		internal bool o__dup20(vg P_0)
		{
			return P_0.v();
		}
	}

	[CompilerGenerated]
	private  Uri Qx;

	[CompilerGenerated]
	private  IReadOnlyList<vg> Qp;

	public const int Qg = 60;

	[CompilerGenerated]
	private Type QAA
	{
		[CompilerGenerated]
		get
		{
			return typeof(va);
		}
	}

	public vg? QAd
	{
		get
		{
			if (R().Count <= 0)
			{
				return null;
			}
			IReadOnlyList<vg> readOnlyList = R();
			return readOnlyList[readOnlyList.Count - 1];
		}
	}

	public va(Uri P_0, IReadOnlyList<vg> P_1)
	{
		Qx = P_0;
		Qp = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Uri v()
	{
		return Qx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup15(Uri P_0)
	{
		Qx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vg> R()
	{
		return Qp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup16(IReadOnlyList<vg> P_0)
	{
		Qp = P_0;
	}

	public va o__dup17(vg P_0)
	{
		va va2 = W();
		List<vg> list = new List<vg>();
		list.AddRange(R().Skip(Math.Max(0, R().Count + 1 - 60)));
		list.Add(P_0);
		va2.o__dup16(new _003C_003Ez__ReadOnlyList<vg>(list));
		return va2;
	}

	[SpecialName]
	public double? E()
	{
		if (R().Count != 0)
		{
			return 100.0 * (double)Enumerable.Count(R(), (vg P_0) => P_0.v()) / (double)R().Count;
		}
		return null;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xn());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup18(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup18(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XJ());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xm());
		P_0.Append(R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wy());
		P_0.Append(QAd);
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xz());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(va? P_0, va? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(va? P_0, va? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAA) * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(Qx)) * -1521134295 + EqualityComparer<IReadOnlyList<vg>>.Default.GetHashCode(Qp);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as va);
	}

	[CompilerGenerated]
	public bool Equals(va? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAA == P_0.QAA && EqualityComparer<Uri>.Default.Equals(Qx, P_0.Qx))
			{
				return EqualityComparer<IReadOnlyList<vg>>.Default.Equals(Qp, P_0.Qp);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public va W()
	{
		return new va(this);
	}

	[CompilerGenerated]
	private va(va P_0)
	{
		Qx = P_0.Qx;
		Qp = P_0.Qp;
	}

	[CompilerGenerated]
	public void o__dup19(out Uri P_0, out IReadOnlyList<vg> P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
public  struct vA(WidgetTiles P_0, vf P_1) : IEquatable<vA>
{
	[CompilerGenerated]
	private  WidgetTiles QU = P_0;

	[CompilerGenerated]
	private  vf Qc = P_1;

	[SpecialName]
	[CompilerGenerated]
	public WidgetTiles o()
	{
		return QU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(WidgetTiles P_0)
	{
		QU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public vf v()
	{
		return Qc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(vf P_0)
	{
		Qc = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZR());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZQ());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZE());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vA P_0, vA P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vA P_0, vA P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<WidgetTiles>.Default.GetHashCode(QU) * -1521134295 + EqualityComparer<vf>.Default.GetHashCode(Qc);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vA)
		{
			return Equals((vA)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vA P_0)
	{
		if (EqualityComparer<WidgetTiles>.Default.Equals(QU, P_0.QU))
		{
			return EqualityComparer<vf>.Default.Equals(Qc, P_0.Qc);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out WidgetTiles P_0, out vf P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
