using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Widgets;
using R;
using X;

namespace N;

internal sealed class Nk : IEquatable<Nk>
{
	[CompilerGenerated]
	private  bool vzy;

	[CompilerGenerated]
	private  bool vzr;

	[CompilerGenerated]
	private  Func<bool> vzT;

	[CompilerGenerated]
	private  Func<bool, bool> vzq;

	[CompilerGenerated]
	private  int vzi;

	[CompilerGenerated]
	private  Func<bool> vzb;

	[CompilerGenerated]
	private  Func<bool> vzj;

	[CompilerGenerated]
	private  Func<bool> vzn;

	[CompilerGenerated]
	private  Func<Ro> vzJ;

	[CompilerGenerated]
	private  Func<string> vzm;

	[CompilerGenerated]
	private  Action vzz;

	[CompilerGenerated]
	private  Action vzG;

	[CompilerGenerated]
	private readonly Func<WidgetTiles, Task<XZ?>>? vzP;

	[CompilerGenerated]
	private readonly Action? vGo;

	[CompilerGenerated]
	private readonly Func<IReadOnlyList<string>>? vGv;

	[CompilerGenerated]
	private readonly Func<IReadOnlyList<string>>? vGR;

	[CompilerGenerated]
	private readonly Func<bool>? vGQ;

	[CompilerGenerated]
	private Type QUV
	{
		[CompilerGenerated]
		get
		{
			return typeof(Nk);
		}
	}

	public Func<WidgetTiles, Task<XZ?>>? QUs
	{
		[CompilerGenerated]
		get
		{
			return vzP;
		}
		[CompilerGenerated]
		init
		{
			vzP = value;
		}
	}

	public Action? QUY
	{
		[CompilerGenerated]
		get
		{
			return vGo;
		}
		[CompilerGenerated]
		init
		{
			vGo = value;
		}
	}

	public Func<IReadOnlyList<string>>? QUL
	{
		[CompilerGenerated]
		get
		{
			return vGv;
		}
		[CompilerGenerated]
		init
		{
			vGv = value;
		}
	}

	public Func<IReadOnlyList<string>>? QUy
	{
		[CompilerGenerated]
		get
		{
			return vGR;
		}
		[CompilerGenerated]
		init
		{
			vGR = value;
		}
	}

	public Func<bool>? QUr
	{
		[CompilerGenerated]
		get
		{
			return vGQ;
		}
		[CompilerGenerated]
		init
		{
			vGQ = value;
		}
	}

	public Nk(bool P_0, bool P_1, Func<bool> P_2, Func<bool, bool> P_3, int P_4, Func<bool> P_5, Func<bool> P_6, Func<bool> P_7, Func<Ro> P_8, Func<string> P_9, Action P_10, Action P_11, Func<WidgetTiles, Task<XZ?>>? WidgetPreview = null, Action? ClearDesktopWidgets = null, Func<IReadOnlyList<string>>? MediaApps = null, Func<IReadOnlyList<string>>? PrivacyApps = null, Func<bool>? IsVolumeFlyoutHidden = null)
	{
		vzy = P_0;
		vzr = P_1;
		vzT = P_2;
		vzq = P_3;
		vzi = P_4;
		vzb = P_5;
		vzj = P_6;
		vzn = P_7;
		vzJ = P_8;
		vzm = P_9;
		vzz = P_10;
		vzG = P_11;
		vzP = WidgetPreview;
		vGo = ClearDesktopWidgets;
		vGv = MediaApps;
		vGR = PrivacyApps;
		vGQ = IsVolumeFlyoutHidden;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vzy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vzy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vzr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vzr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<bool> Q()
	{
		return vzT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Func<bool> P_0)
	{
		vzT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<bool, bool> E()
	{
		return vzq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Func<bool, bool> P_0)
	{
		vzq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int W()
	{
		return vzi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vzi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<bool> k()
	{
		return vzb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Func<bool> P_0)
	{
		vzb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<bool> B()
	{
		return vzj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Func<bool> P_0)
	{
		vzj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<bool> X()
	{
		return vzn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Func<bool> P_0)
	{
		vzn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<Ro> Z()
	{
		return vzJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Func<Ro> P_0)
	{
		vzJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<string> N()
	{
		return vzm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Func<string> P_0)
	{
		vzm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Action l()
	{
		return vzz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action P_0)
	{
		vzz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Action C()
	{
		return vzG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action P_0)
	{
		vzG = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHu());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHS());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHK());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHV());
		P_0.Append(Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHs());
		P_0.Append(E());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHY());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHL());
		P_0.Append(k());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHy());
		P_0.Append(B());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHr());
		P_0.Append(X());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHT());
		P_0.Append(Z());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHq());
		P_0.Append(N());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHi());
		P_0.Append(l());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHb());
		P_0.Append(C());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHj());
		P_0.Append(QUs);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHn());
		P_0.Append(QUY);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHJ());
		P_0.Append(QUL);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWs());
		P_0.Append(QUy);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHm());
		P_0.Append(QUr);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Nk? P_0, Nk? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Nk? P_0, Nk? P_1)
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
		return ((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(QUV) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vzy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vzr)) * -1521134295 + EqualityComparer<Func<bool>>.Default.GetHashCode(vzT)) * -1521134295 + EqualityComparer<Func<bool, bool>>.Default.GetHashCode(vzq)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vzi)) * -1521134295 + EqualityComparer<Func<bool>>.Default.GetHashCode(vzb)) * -1521134295 + EqualityComparer<Func<bool>>.Default.GetHashCode(vzj)) * -1521134295 + EqualityComparer<Func<bool>>.Default.GetHashCode(vzn)) * -1521134295 + EqualityComparer<Func<Ro>>.Default.GetHashCode(vzJ)) * -1521134295 + EqualityComparer<Func<string>>.Default.GetHashCode(vzm)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(vzz)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(vzG)) * -1521134295 + EqualityComparer<Func<WidgetTiles, Task<XZ>>>.Default.GetHashCode(vzP)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(vGo)) * -1521134295 + EqualityComparer<Func<IReadOnlyList<string>>>.Default.GetHashCode(vGv)) * -1521134295 + EqualityComparer<Func<IReadOnlyList<string>>>.Default.GetHashCode(vGR)) * -1521134295 + EqualityComparer<Func<bool>>.Default.GetHashCode(vGQ);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Nk);
	}

	[CompilerGenerated]
	public bool Equals(Nk? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QUV == P_0.QUV && EqualityComparer<bool>.Default.Equals(vzy, P_0.vzy) && EqualityComparer<bool>.Default.Equals(vzr, P_0.vzr) && EqualityComparer<Func<bool>>.Default.Equals(vzT, P_0.vzT) && EqualityComparer<Func<bool, bool>>.Default.Equals(vzq, P_0.vzq) && EqualityComparer<int>.Default.Equals(vzi, P_0.vzi) && EqualityComparer<Func<bool>>.Default.Equals(vzb, P_0.vzb) && EqualityComparer<Func<bool>>.Default.Equals(vzj, P_0.vzj) && EqualityComparer<Func<bool>>.Default.Equals(vzn, P_0.vzn) && EqualityComparer<Func<Ro>>.Default.Equals(vzJ, P_0.vzJ) && EqualityComparer<Func<string>>.Default.Equals(vzm, P_0.vzm) && EqualityComparer<Action>.Default.Equals(vzz, P_0.vzz) && EqualityComparer<Action>.Default.Equals(vzG, P_0.vzG) && EqualityComparer<Func<WidgetTiles, Task<XZ>>>.Default.Equals(vzP, P_0.vzP) && EqualityComparer<Action>.Default.Equals(vGo, P_0.vGo) && EqualityComparer<Func<IReadOnlyList<string>>>.Default.Equals(vGv, P_0.vGv) && EqualityComparer<Func<IReadOnlyList<string>>>.Default.Equals(vGR, P_0.vGR))
			{
				return EqualityComparer<Func<bool>>.Default.Equals(vGQ, P_0.vGQ);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Nk g()
	{
		return new Nk(this);
	}

	[CompilerGenerated]
	private Nk(Nk P_0)
	{
		vzy = P_0.vzy;
		vzr = P_0.vzr;
		vzT = P_0.vzT;
		vzq = P_0.vzq;
		vzi = P_0.vzi;
		vzb = P_0.vzb;
		vzj = P_0.vzj;
		vzn = P_0.vzn;
		vzJ = P_0.vzJ;
		vzm = P_0.vzm;
		vzz = P_0.vzz;
		vzG = P_0.vzG;
		vzP = P_0.vzP;
		vGo = P_0.vGo;
		vGv = P_0.vGv;
		vGR = P_0.vGR;
		vGQ = P_0.vGQ;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out Func<bool> P_2, out Func<bool, bool> P_3, out int P_4, out Func<bool> P_5, out Func<bool> P_6, out Func<bool> P_7, out Func<Ro> P_8, out Func<string> P_9, out Action P_10, out Action P_11, out Func<WidgetTiles, Task<XZ?>>? WidgetPreview, out Action? ClearDesktopWidgets, out Func<IReadOnlyList<string>>? MediaApps, out Func<IReadOnlyList<string>>? PrivacyApps, out Func<bool>? IsVolumeFlyoutHidden)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
		P_7 = X();
		P_8 = Z();
		P_9 = N();
		P_10 = l();
		P_11 = C();
		WidgetPreview = QUs;
		ClearDesktopWidgets = QUY;
		MediaApps = QUL;
		PrivacyApps = QUy;
		IsVolumeFlyoutHidden = QUr;
	}
}
