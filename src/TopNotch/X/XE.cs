using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using E;
using NotchPixel.Core.Activities;
using NotchPixel.Core.Agents;
using NotchPixel.Core.Deck;
using NotchPixel.Core.Diagnostics;
using NotchPixel.Core.Input;
using NotchPixel.Core.Integrations;
using NotchPixel.Core.Rules;
using NotchPixel.Core.Widgets;
using NotchPixel.Scene;
using NotchPixel.Services;
using Q;
using R;
using SkiaSharp;
using SkiaSharp.HarfBuzz;
using W;
using Z;
using k;
using o;
using v;

namespace X;

public sealed class XE : IDisposable
{
	private sealed class o(string P_0)
	{
		[CompilerGenerated]
		private readonly string Rjy = P_0;

		[CompilerGenerated]
		private string? Rjr;

		public string? Qct
		{
			[CompilerGenerated]
			get
			{
				return Rjr;
			}
			[CompilerGenerated]
			set
			{
				Rjr = value;
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public string o__dup101828()
		{
			return Rjy;
		}
	}

	private  struct v(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5) : IEquatable<v>
	{
		[CompilerGenerated]
		private  float RjT = P_0;

		[CompilerGenerated]
		private  float Rjq = P_1;

		[CompilerGenerated]
		private  float Rji = P_2;

		[CompilerGenerated]
		private  float Rjb = P_3;

		[CompilerGenerated]
		private  float Rjj = P_4;

		[CompilerGenerated]
		private  float Rjn = P_5;

		[SpecialName]
		[CompilerGenerated]
		public float o()
		{
			return RjT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			RjT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float v__dup101892()
		{
			return Rjq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup101893(float P_0)
		{
			Rjq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float R()
		{
			return Rji;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(float P_0)
		{
			Rji = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float Q()
		{
			return Rjb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(float P_0)
		{
			Rjb = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float E()
		{
			return Rjj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void E(float P_0)
		{
			Rjj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float W()
		{
			return Rjn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void W(float P_0)
		{
			Rjn = P_0;
		}

		public float o(float P_0, float P_1)
		{
			return (P_0 * Q() + W() * P_1) % Q();
		}

		public float v__dup101894(float P_0, float P_1)
		{
			return o() + ((P_0 * R() + P_1) % (R() + 20f) + R() + 20f) % (R() + 20f) - 10f;
		}

		public bool k(float P_0)
		{
			if (!(P_0 > E() + 10f))
			{
				return P_0 < v__dup101892() - 14f;
			}
			return true;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsO());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsH());
			P_0.Append(o().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsU());
			P_0.Append(v__dup101892().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsc());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsh());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsI());
			P_0.Append(W().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v P_0, v P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v P_0, v P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<float>.Default.GetHashCode(RjT) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rjq)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rji)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rjb)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rjj)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rjn);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is v)
			{
				return Equals((v)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(v P_0)
		{
			if (EqualityComparer<float>.Default.Equals(RjT, P_0.RjT) && EqualityComparer<float>.Default.Equals(Rjq, P_0.Rjq) && EqualityComparer<float>.Default.Equals(Rji, P_0.Rji) && EqualityComparer<float>.Default.Equals(Rjb, P_0.Rjb) && EqualityComparer<float>.Default.Equals(Rjj, P_0.Rjj))
			{
				return EqualityComparer<float>.Default.Equals(Rjn, P_0.Rjn);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out float P_0, out float P_1, out float P_2, out float P_3, out float P_4, out float P_5)
		{
			P_0 = o();
			P_1 = v__dup101892();
			P_2 = R();
			P_3 = Q();
			P_4 = E();
			P_5 = W();
		}
	}

	private struct R
	{
		public float RjJ;

		public float Rjm;

		public float Rjz;

		public float RjG;

		public float RjP;
	}

	private  struct Q(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4, float P_5, SKColor P_6, float P_7, float P_8, float P_9, float P_10) : IEquatable<Q>
	{
		[CompilerGenerated]
		private  SKCanvas Rno = P_0;

		[CompilerGenerated]
		private  float Rnv = P_1;

		[CompilerGenerated]
		private  float RnR = P_2;

		[CompilerGenerated]
		private  float RnQ = P_3;

		[CompilerGenerated]
		private  float RnE = P_4;

		[CompilerGenerated]
		private  float RnW = P_5;

		[CompilerGenerated]
		private  SKColor Rnk = P_6;

		[CompilerGenerated]
		private  float RnB = P_7;

		[CompilerGenerated]
		private  float RnX = P_8;

		[CompilerGenerated]
		private  float RnZ = P_9;

		[CompilerGenerated]
		private  float RnN = P_10;

		[SpecialName]
		[CompilerGenerated]
		public SKCanvas o()
		{
			return Rno;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(SKCanvas P_0)
		{
			Rno = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float v()
		{
			return Rnv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			Rnv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float R()
		{
			return RnR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(float P_0)
		{
			RnR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float Q__dup101913()
		{
			return RnQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(float P_0)
		{
			RnQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float E()
		{
			return RnE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q__dup101914(float P_0)
		{
			RnE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float W()
		{
			return RnW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void E(float P_0)
		{
			RnW = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKColor k()
		{
			return Rnk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(SKColor P_0)
		{
			Rnk = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float B()
		{
			return RnB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void W(float P_0)
		{
			RnB = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float X()
		{
			return RnX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void k(float P_0)
		{
			RnX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float Z()
		{
			return RnZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void B(float P_0)
		{
			RnZ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float N()
		{
			return RnN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void X(float P_0)
		{
			RnN = P_0;
		}

		[SpecialName]
		public float l()
		{
			return v() + R();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsu());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsS());
			P_0.Append(o());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsK());
			P_0.Append(v().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsV());
			P_0.Append(Q__dup101913().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vss());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsY());
			P_0.Append(W().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fy());
			P_0.Append(k().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUg());
			P_0.Append(B().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsL());
			P_0.Append(X().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsy());
			P_0.Append(Z().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsr());
			P_0.Append(N().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsT());
			P_0.Append(l().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Q P_0, Q P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Q P_0, Q P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((((((EqualityComparer<SKCanvas>.Default.GetHashCode(Rno) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rnv)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnR)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnQ)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnE)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnW)) * -1521134295 + EqualityComparer<SKColor>.Default.GetHashCode(Rnk)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnB)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnX)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnZ)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnN);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Q)
			{
				return Equals((Q)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Q P_0)
		{
			if (EqualityComparer<SKCanvas>.Default.Equals(Rno, P_0.Rno) && EqualityComparer<float>.Default.Equals(Rnv, P_0.Rnv) && EqualityComparer<float>.Default.Equals(RnR, P_0.RnR) && EqualityComparer<float>.Default.Equals(RnQ, P_0.RnQ) && EqualityComparer<float>.Default.Equals(RnE, P_0.RnE) && EqualityComparer<float>.Default.Equals(RnW, P_0.RnW) && EqualityComparer<SKColor>.Default.Equals(Rnk, P_0.Rnk) && EqualityComparer<float>.Default.Equals(RnB, P_0.RnB) && EqualityComparer<float>.Default.Equals(RnX, P_0.RnX) && EqualityComparer<float>.Default.Equals(RnZ, P_0.RnZ))
			{
				return EqualityComparer<float>.Default.Equals(RnN, P_0.RnN);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out SKCanvas P_0, out float P_1, out float P_2, out float P_3, out float P_4, out float P_5, out SKColor P_6, out float P_7, out float P_8, out float P_9, out float P_10)
		{
			P_0 = o();
			P_1 = v();
			P_2 = R();
			P_3 = Q__dup101913();
			P_4 = E();
			P_5 = W();
			P_6 = k();
			P_7 = B();
			P_8 = X();
			P_9 = Z();
			P_10 = N();
		}
	}

	private  struct E(IReadOnlyList<string> P_0, IReadOnlyList<string> P_1, float P_2) : IEquatable<E>
	{
		[CompilerGenerated]
		private  IReadOnlyList<string> Rnl = P_0;

		[CompilerGenerated]
		private  IReadOnlyList<string> RnC = P_1;

		[CompilerGenerated]
		private  float RnM = P_2;

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<string> o()
		{
			return Rnl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(IReadOnlyList<string> P_0)
		{
			Rnl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<string> v()
		{
			return RnC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(IReadOnlyList<string> P_0)
		{
			RnC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float R()
		{
			return RnM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			RnM = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsq());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsi());
			P_0.Append(o());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hm());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
			P_0.Append(R().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(E P_0, E P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(E P_0, E P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Rnl) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(RnC)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RnM);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is E)
			{
				return Equals((E)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(E P_0)
		{
			if (EqualityComparer<IReadOnlyList<string>>.Default.Equals(Rnl, P_0.Rnl) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(RnC, P_0.RnC))
			{
				return EqualityComparer<float>.Default.Equals(RnM, P_0.RnM);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out IReadOnlyList<string> P_0, out IReadOnlyList<string> P_1, out float P_2)
		{
			P_0 = o();
			P_1 = v();
			P_2 = R();
		}
	}

	private sealed class W : IEquatable<W>
	{
		[CompilerGenerated]
		private  string[] RnD;

		[CompilerGenerated]
		private  string[] RnF;

		[CompilerGenerated]
		private  string[] Rnx;

		[CompilerGenerated]
		private  string[] Rnp;

		[CompilerGenerated]
		private  string[] Rng;

		[CompilerGenerated]
		private Type Qcw
		{
			[CompilerGenerated]
			get
			{
				return typeof(W);
			}
		}

		public W(string[] P_0, string[] P_1, string[] P_2, string[] P_3, string[] P_4)
		{
			RnD = P_0;
			RnF = P_1;
			Rnx = P_2;
			Rnp = P_3;
			Rng = P_4;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string[] v()
		{
			return RnD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(string[] P_0)
		{
			RnD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string[] R()
		{
			return RnF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(string[] P_0)
		{
			RnF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string[] Q()
		{
			return Rnx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(string[] P_0)
		{
			Rnx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string[] E()
		{
			return Rnp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(string[] P_0)
		{
			Rnp = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string[] W__dup102046()
		{
			return Rng;
		}

		[SpecialName]
		[CompilerGenerated]
		public void E(string[] P_0)
		{
			Rng = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsb());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsj());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsn());
			P_0.Append(R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsJ());
			P_0.Append(Q());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsm());
			P_0.Append(E());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsz());
			P_0.Append(W__dup102046());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(W? P_0, W? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(W? P_0, W? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(Qcw) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(RnD)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(RnF)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(Rnx)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(Rnp)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(Rng);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as W);
		}

		[CompilerGenerated]
		public bool Equals(W? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qcw == P_0.Qcw && EqualityComparer<string[]>.Default.Equals(RnD, P_0.RnD) && EqualityComparer<string[]>.Default.Equals(RnF, P_0.RnF) && EqualityComparer<string[]>.Default.Equals(Rnx, P_0.Rnx) && EqualityComparer<string[]>.Default.Equals(Rnp, P_0.Rnp))
				{
					return EqualityComparer<string[]>.Default.Equals(Rng, P_0.Rng);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public W k()
		{
			return new W(this);
		}

		[CompilerGenerated]
		private W(W P_0)
		{
			RnD = P_0.RnD;
			RnF = P_0.RnF;
			Rnx = P_0.Rnx;
			Rnp = P_0.Rnp;
			Rng = P_0.Rng;
		}

		[CompilerGenerated]
		public void o(out string[] P_0, out string[] P_1, out string[] P_2, out string[] P_3, out string[] P_4)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
			P_4 = W__dup102046();
		}
	}

	private  struct k(SKTextBlob? P_0, float P_1) : IEquatable<k>
	{
		[CompilerGenerated]
		private  SKTextBlob? Rna = P_0;

		[CompilerGenerated]
		private  float Rne = P_1;

		[SpecialName]
		[CompilerGenerated]
		public SKTextBlob? o()
		{
			return Rna;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(SKTextBlob? P_0)
		{
			Rna = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float v()
		{
			return Rne;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			Rne = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsG());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsP());
			P_0.Append(o());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
			P_0.Append(v().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(k P_0, k P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(k P_0, k P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<SKTextBlob>.Default.GetHashCode(Rna) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rne);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is k)
			{
				return Equals((k)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(k P_0)
		{
			if (EqualityComparer<SKTextBlob>.Default.Equals(Rna, P_0.Rna))
			{
				return EqualityComparer<float>.Default.Equals(Rne, P_0.Rne);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out SKTextBlob? P_0, out float P_1)
		{
			P_0 = o();
			P_1 = v();
		}
	}

	[CompilerGenerated]
	private static class B
	{
		public static Func<string, string> Rnt;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class X
	{
		public static readonly X Rnw = new X();

		public static Func<Ey, bool> Rnf;

		public static Predicate<ko> RnA;

		public static ConditionalWeakTable<kw, o>.CreateValueCallback Rnd;

		public static ConditionalWeakTable<Qt, string>.CreateValueCallback RnO;

		public static Func<SKPath> RnH;

		public static Func<SKPath> RnU;

		public static Action<Task<XD>> Rnc;

		public static Func<double?, bool> Rnh;

		public static Func<double?, double> RnI;

		public static Func<y, DateTimeOffset> Rnu;

		public static Func<vF, bool> RnS;

		public static Action<Task<XD>> RnK;

		public static Func<Bg, string> RnV;

		internal bool o(Ey P_0)
		{
			AgentState agentState = P_0.E();
			if (agentState == AgentState.Listening || (uint)(agentState - 3) <= 1u)
			{
				return true;
			}
			return false;
		}

		internal bool o(ko P_0)
		{
			return P_0.Q();
		}

		internal o o(kw P_0)
		{
			return new o(P_0.v().Trim());
		}

		internal string o(Qt P_0)
		{
			return P_0.R().Trim();
		}

		internal SKPath o()
		{
			return SKPath.ParseSvgPathData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYo());
		}

		internal SKPath v()
		{
			return SKPath.ParseSvgPathData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYv());
		}

		internal void o(Task<XD> P_0)
		{
			if (P_0.Status == TaskStatus.RanToCompletion)
			{
				P_0.Result.Dispose();
			}
		}

		internal bool o(double? P_0)
		{
			return P_0.HasValue;
		}

		internal double v(double? P_0)
		{
			return P_0.Value;
		}

		internal DateTimeOffset o(y P_0)
		{
			return P_0.R();
		}

		internal bool o(vF P_0)
		{
			return !P_0.Q();
		}

		internal void v(Task<XD> P_0)
		{
			if (P_0.Status == TaskStatus.RanToCompletion)
			{
				P_0.Result.Dispose();
			}
		}

		internal string o(Bg P_0)
		{
			if (!(P_0.R() >= 100.0))
			{
				return P_0.R().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKe(), CultureInfo.CurrentCulture);
			}
			return P_0.R().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYR(), CultureInfo.CurrentCulture);
		}

		internal SKPath R()
		{
			return N__dup101801(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYQ());
		}

		internal SKPath Q()
		{
			return N__dup101801(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYE());
		}

		internal SKPath E()
		{
			return N__dup101801(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYW());
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public kw Rns;

		internal bool o(Qt P_0)
		{
			return P_0.R() == Rns.v();
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public XE RnY;

		public IReadOnlyList<string> RnL;

		internal string o(string P_0)
		{
			return RnY.o__dup101404(P_0, RnL).R();
		}
	}

	[CompilerGenerated]
	private sealed class l
	{
		public kw Rny;

		internal bool o(Qt P_0)
		{
			return P_0.R() == Rny.v();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct C
	{
		public float Rnr;

		public float RnT;

		public SKRect Rnq;

		public float Rni;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct M
	{
		public SKCanvas Rnb;

		public LucideIcon Rnj;

		public SKRect Rnn;

		public float RnJ;

		public float Rnm;

		public XE Rnz;

		public string RnG;

		public bool RnP;
	}

	[CompilerGenerated]
	private sealed class D
	{
		public Xp RJo;

		internal bool o(Ey P_0)
		{
			if (P_0.E() == AgentState.Listening)
			{
				return RJo.v(P_0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public DateTimeOffset RJv;

		internal bool o(y P_0)
		{
			if (!P_0.E() && P_0.Q() > RJv)
			{
				return P_0.R().Date == RJv.Date;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class x
	{
		public SKImage RJR;

		internal XD o()
		{
			using (RJR)
			{
				return XD.Q(RJR);
			}
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public HashSet<Bv> RJQ;

		public Func<Bv, bool> RJE;

		internal bool o(Bv P_0)
		{
			return !RJQ.Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public XE RJW;

		public bool RJk;

		public bool RJB;

		internal float o(OverlayItem P_0)
		{
			return RJW.o__dup101556(P_0, true, true);
		}

		internal float v(OverlayItem P_0)
		{
			return RJW.o__dup101556(P_0, RJk, RJB);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public vW RJX;

		internal bool o(BU P_0)
		{
			return RJX.o(P_0.v());
		}
	}

	private static readonly SKColor vaH = new SKColor(52, 199, 89);

	private static readonly SKColor vaU = new SKColor(byte.MaxValue, 69, 58);

	private static readonly SKColor vac = new SKColor(byte.MaxValue, 159, 10);

	private SKImage? vah;

	private long vaI = -1L;

	[CompilerGenerated]
	private bool vau;

	private const float vaS = 22f;

	private static readonly SKColor vaK = new SKColor(byte.MaxValue, 179, 64);

	[CompilerGenerated]
	private int vaV;

	[CompilerGenerated]
	private int vas = 3;

	private static readonly SKColor vaY = new SKColor(100, 210, byte.MaxValue);

	private static readonly SKColor vaL = new SKColor(217, 119, 87);

	private static readonly SKColor vay = new SKColor(16, 163, 127);

	private static readonly SKColor var = new SKColor(191, 90, 242);

	private static readonly SKColor vaT = new SKColor(66, 133, 244);

	private static readonly SKColor[] vaq = new SKColor[6]
	{
		new SKColor(90, 200, 250),
		new SKColor(byte.MaxValue, 159, 10),
		new SKColor(48, 209, 88),
		new SKColor(byte.MaxValue, 55, 95),
		new SKColor(byte.MaxValue, 214, 10),
		new SKColor(100, 210, byte.MaxValue)
	};

	private const double vai = 10.0;

	private readonly Dictionary<(float Width, float Height, float Radius), (SKPath Path, SKPathMeasure Measure)> vab = new Dictionary<(float, float, float), (SKPath, SKPathMeasure)>();

	private readonly SKPathBuilder vaj = new SKPathBuilder();

	private readonly Dictionary<(string Text, SKFont Font, int Width, int MaxLines), string[]> van = new Dictionary<(string, SKFont, int, int), string[]>();

	private float vaJ;

	private float vam;

	private const float vaz = 22f;

	private const float vaG = 24f;

	private const float vaP = 38f;

	private const float veo = 212f;

	private const int vev = 4;

	private const float veR = 6f;

	[CompilerGenerated]
	private float veQ;

	[CompilerGenerated]
	private float veE = 60f;

	private static readonly (LucideIcon Icon, string Label, IslandHit Hit)[] veW = new (LucideIcon, string, IslandHit)[3]
	{
		(LucideIcon.Copy, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mJ(), IslandHit.CaptureCopy),
		(LucideIcon.Folder, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fg(), IslandHit.CaptureFolder),
		(LucideIcon.ExternalLink, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xe(), IslandHit.CaptureOpen)
	};

	[CompilerGenerated]
	private bool vek;

	private const float veB = 22f;

	private const float veX = 4f;

	private const float veZ = 18f;

	private static readonly SKColor veN = new SKColor(byte.MaxValue, 159, 10);

	private static readonly SKColor vel = new SKColor(48, 209, 88);

	private static readonly SKColor veC = new SKColor(99, 230, 190);

	private readonly List<int> veM = new List<int>();

	private readonly int[] veD = new int[Qw.NB.Count];

	private readonly Dictionary<string, BU> veF = new Dictionary<string, BU>();

	private ClipFilter vex;

	[CompilerGenerated]
	private int vep;

	private readonly ConditionalWeakTable<kw, o> veg = new ConditionalWeakTable<kw, o>();

	private readonly ConditionalWeakTable<Qt, string> vea = new ConditionalWeakTable<Qt, string>();

	private kw[] vee = Array.Empty<kw>();

	private const float vet = 36f;

	private const float vew = 6f;

	private const float vef = 8f;

	private const float veA = 24f;

	[CompilerGenerated]
	private bool ved;

	private const float veO = 7f;

	private static readonly SKColor veH = new SKColor(byte.MaxValue, 159, 10);

	private static readonly SKColor veU = new SKColor(191, 90, 242);

	private static readonly SKColor vec = new SKColor(10, 132, byte.MaxValue);

	private static readonly HashSet<IslandHit> veh = new HashSet<IslandHit>
	{
		IslandHit.BrightnessSlider,
		IslandHit.VolumeSlider
	};

	private float veI = -1f;

	public static readonly SKColor veu = new SKColor(239, 237, 232);

	public static readonly SKColor veS = new SKColor(12, 12, 14);

	private static readonly SKColor veK = veu;

	private static readonly SKColor veV = veu.WithAlpha(153);

	[CompilerGenerated]
	private bool ves;

	[CompilerGenerated]
	private bool veY;

	[CompilerGenerated]
	private bool veL;

	[CompilerGenerated]
	private bool vey;

	[CompilerGenerated]
	private bool ver;

	[CompilerGenerated]
	private bool veT;

	private static readonly SKColor veq = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 51);

	private static readonly SKColor vei = new SKColor(11, 11, 12);

	private static readonly SKSamplingOptions veb = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);

	private readonly XR vej;

	private readonly SKPaint ven = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint veJ;

	private readonly SKPaint vem = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint vez = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke,
		StrokeCap = SKStrokeCap.Round,
		StrokeJoin = SKStrokeJoin.Round
	};

	private readonly SKPaint veG = new SKPaint();

	private readonly SKPaint veP = new SKPaint
	{
		IsAntialias = true
	};

	private readonly Dictionary<int, SKMaskFilter> vto = new Dictionary<int, SKMaskFilter>();

	private readonly List<(XW Hit, SKRect Rect)> vtv = new List<(XW, SKRect)>();

	[CompilerGenerated]
	private bool vtR;

	private double vtQ;

	[CompilerGenerated]
	private XH vtE = XH.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY());

	[CompilerGenerated]
	private kW? vtW;

	[CompilerGenerated]
	private bool vtk;

	[CompilerGenerated]
	private bool vtB;

	[CompilerGenerated]
	private float vtX = 1f;

	private float vtZ = 1f;

	private SKPoint vtN;

	[CompilerGenerated]
	private IslandSide vtl;

	[CompilerGenerated]
	private float vtC;

	[CompilerGenerated]
	private float vtM;

	[CompilerGenerated]
	private bool vtD;

	[CompilerGenerated]
	private StripBackground vtF;

	private bool vtx;

	private float vtp = 1f;

	private readonly HashSet<(string Part, Type Error)> vtg = new HashSet<(string, Type)>();

	private SKPath? vta;

	private SKPath? vte;

	private (SKRect Rect, float Radius, float Flare, IslandSide Side) vtt;

	private (SKRect Rect, float Radius, float Flare, IslandSide Side) vtw;

	private readonly SKPaint vtf = new SKPaint
	{
		IsAntialias = true
	};

	private SKShader? vtA;

	private (SKRect Rect, IslandSide Side) vtd;

	private const float vtO = 24f;

	private readonly CardPanel[] vtH = new CardPanel[XQ.vgM.Length];

	private float vtU;

	private static readonly SKPath vtc = h();

	private const float vth = 1.8f;

	private double vtI = double.NegativeInfinity;

	private bool vtu;

	private const float vtS = 43f;

	private const float vtK = 44f;

	private const float vtV = 18.666666f;

	private const float vts = 19f;

	private const float vtY = 75f;

	private const float vtL = 120f;

	private const float vty = 10f;

	private SKFont? vtr;

	private SKFont? vtT;

	private float vtq = -1f;

	private SKSurface? vti;

	private (float Size, float Width) vtb;

	private static readonly byte[] vtj = new byte[3] { 230, 153, 92 };

	private const float vtn = 164f;

	private const float vtJ = 8f;

	private const float vtm = 38f;

	private const float vtz = 26f;

	private const int vtG = 3;

	[CompilerGenerated]
	private bool vtP;

	[CompilerGenerated]
	private SKPoint? vwo;

	[CompilerGenerated]
	private XW vwv = XW.vdm;

	[CompilerGenerated]
	private bool vwR;

	[CompilerGenerated]
	private bool vwQ;

	private readonly Dictionary<(IslandHit Kind, int Index), float> vwE = new Dictionary<(IslandHit, int), float>();

	private readonly Dictionary<(IslandHit Kind, int Index), float> vwW = new Dictionary<(IslandHit, int), float>();

	private double vwk = double.NaN;

	private float vwB;

	private CardPanel vwX;

	[CompilerGenerated]
	private Xc? vwZ;

	[CompilerGenerated]
	private SKPointI vwN;

	private static readonly SKColor vwl = new SKColor(10, 132, byte.MaxValue);

	private static readonly SKColor vwC = new SKColor(48, 209, 88);

	private static readonly SKColor vwM = new SKColor(byte.MaxValue, 159, 10);

	private static readonly SKColor vwD = new SKColor(byte.MaxValue, 69, 58);

	private static readonly SKColor vwF = new SKColor(byte.MaxValue, 214, 10);

	private static readonly Lazy<SKImage?> vwx = new Lazy<SKImage>(i);

	private BQ? vwp;

	private int vwg;

	private float vwa;

	private const float vwe = 18f;

	private const int vwt = 5;

	private readonly ConditionalWeakTable<SKImage, StrongBox<SKColor>> vww = new ConditionalWeakTable<SKImage, StrongBox<SKColor>>();

	private const int vwf = 2;

	private bool vwA;

	private const int vwd = 3;

	private static readonly SKSamplingOptions vwO = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None);

	private readonly SKImage?[] vwH = new SKImage[2];

	private readonly (SKImage? Source, int Width, int Height)[] vwU = new (SKImage, int, int)[2];

	private readonly Dictionary<(int Width, int Height, SKPixelGeometry Stripes), SKSurface> vwc = new Dictionary<(int, int, SKPixelGeometry), SKSurface>();

	[CompilerGenerated]
	private Xc? vwh;

	[CompilerGenerated]
	private SKPointI vwI;

	private const float vwu = 112f;

	private const float vwS = 44f;

	private const float vwK = 18f;

	private const float vwV = 46f;

	private const float vws = 36f;

	private const float vwY = 48f;

	private const float vwL = 4f;

	private const float vwy = 24f;

	private const float vwr = 7f;

	private const float vwT = 14f;

	private const float vwq = 260f;

	private const double vwi = 0.18;

	private const double vwb = 0.26;

	private const double vwj = 0.2;

	private const double vwn = 0.32;

	[CompilerGenerated]
	private bool vwJ = true;

	[CompilerGenerated]
	private string vwm = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dr();

	[CompilerGenerated]
	private SKImage? vwz;

	[CompilerGenerated]
	private Xl vwG;

	private int vwP = 1;

	private double vfo = double.NegativeInfinity;

	private readonly Dictionary<IslandHit, double> vfv = new Dictionary<IslandHit, double>();

	private float vfR;

	private float vfQ = 1f;

	private float vfE = 1f;

	private double vfW;

	private double vfk;

	private string vfB = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private string vfX = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private string vfZ = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private bool vfN;

	private string vfl = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private string vfC = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double vfM = double.NegativeInfinity;

	private int vfD = 1;

	private SKImage? vfF;

	private XD? vfx;

	private Task<XD>? vfp;

	private SKColor vfg = veu.WithAlpha(153);

	private SKColor vfa = SKColors.White;

	private bool vfe;

	private string vft = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private float vfw;

	private readonly SKPaint vff = new SKPaint();

	private SKShader? vfA;

	private SKShader? vfd;

	private SKRect vfO;

	private readonly Lazy<SKPath> vfH = new Lazy<SKPath>(() => SKPath.ParseSvgPathData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYo()));

	private readonly Lazy<SKPath> vfU = new Lazy<SKPath>(() => SKPath.ParseSvgPathData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYv()));

	private static readonly SKPoint[][] vfc = new SKPoint[2][]
	{
		new SKPoint[4]
		{
			new SKPoint(6f, 4.5f),
			new SKPoint(10.5f, 4.5f),
			new SKPoint(10.5f, 19.5f),
			new SKPoint(6f, 19.5f)
		},
		new SKPoint[4]
		{
			new SKPoint(13.5f, 4.5f),
			new SKPoint(18f, 4.5f),
			new SKPoint(18f, 19.5f),
			new SKPoint(13.5f, 19.5f)
		}
	};

	private static readonly SKPoint[][] vfh = new SKPoint[2][]
	{
		new SKPoint[4]
		{
			new SKPoint(6.5f, 3.8f),
			new SKPoint(13f, 7.9f),
			new SKPoint(13f, 16.1f),
			new SKPoint(6.5f, 20.2f)
		},
		new SKPoint[4]
		{
			new SKPoint(13f, 7.9f),
			new SKPoint(20f, 12f),
			new SKPoint(20f, 12f),
			new SKPoint(13f, 16.1f)
		}
	};

	private static readonly (float X, float Y)[] vfI = new (float, float)[4]
	{
		(13.5f, 6.5f),
		(17.5f, 10.5f),
		(8.5f, 7.5f),
		(6.5f, 12.5f)
	};

	private const float vfu = 22f;

	private const float vfS = 126f;

	private const float vfK = 153f;

	private readonly List<R> vfV = new List<R>();

	private float vfs;

	private string vfY = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private float[] vfL = Array.Empty<float>();

	private const float vfy = 44f;

	private const float vfr = 7f;

	private const int vfT = 2;

	private const int vfq = 6;

	private const float vfi = 16f;

	private const float vfb = 15f;

	private const float vfj = 20f;

	private const float vfn = 18f;

	private const float vfJ = 46f;

	private const float vfm = 10f;

	private double vfz = double.NegativeInfinity;

	private DateTimeOffset vfG = DateTimeOffset.MinValue;

	private DateTimeOffset vfP = DateTimeOffset.MinValue;

	private float vAo = float.NaN;

	private readonly Dictionary<Bv, float> vAv = new Dictionary<Bv, float>(ReferenceEqualityComparer.Instance);

	private readonly List<Bv> vAR = new List<Bv>();

	private readonly List<float> vAQ = new List<float>();

	private readonly HashSet<Bv> vAE = new HashSet<Bv>(ReferenceEqualityComparer.Instance);

	private float vAW;

	private SKRect vAk;

	[CompilerGenerated]
	private (float Content, float Viewport) vAB;

	private static readonly SKColor[] vAX = new SKColor[8]
	{
		new SKColor(10, 132, byte.MaxValue),
		new SKColor(48, 209, 88),
		new SKColor(byte.MaxValue, 159, 10),
		new SKColor(191, 90, 242),
		new SKColor(byte.MaxValue, 55, 95),
		new SKColor(100, 210, byte.MaxValue),
		new SKColor(byte.MaxValue, 214, 10),
		new SKColor(94, 92, 230)
	};

	private const float vAZ = 16f;

	private const float vAN = 28f;

	private const float vAl = 22f;

	private static readonly SKColor vAC = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 20);

	private static readonly SKColor vAM = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 31);

	[CompilerGenerated]
	private float vAD;

	[CompilerGenerated]
	private Ep vAF;

	private const string vAx = "–";

	private static readonly Ee vAp = new Ee();

	private static Bs vAg = Bs.vld;

	private static readonly DateTimeOffset vAa = new DateTimeOffset(2000, 1, 1, 11, 58, 0, TimeSpan.Zero);

	private static readonly DateTimeOffset vAe = new DateTimeOffset(2000, 1, 1, 23, 58, 0, TimeSpan.Zero);

	private static readonly SKImageFilter vAt = SKImageFilter.CreateDropShadow(0f, 0f, 3f, 3f, SKColors.Black.WithAlpha(176), SKImageFilter.CreateDropShadow(0f, 0.5f, 0.9f, 0.9f, SKColors.Black.WithAlpha(byte.MaxValue)));

	private const float vAw = 2f;

	private const int vAf = 14;

	private const int vAA = 10;

	private static readonly W vAd = new W(new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mm(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mz(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mG(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mP(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zo(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zv(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zE(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zE()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mm(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mz(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mG(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mP(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zo(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zv(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zW(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zW()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zk(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zB(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zZ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zN(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zl(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zC(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zM(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zD()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zk(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zB(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zN(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zl(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zC(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zM(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zD()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zx(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zp(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zg(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.za()
	});

	private static readonly W vAO = new W(new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ze(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zt(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zw(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zO(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zO()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zH(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zt(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zU(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zc(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zc()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zh(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zu(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zS(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zK(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zV(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zs(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zh(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zl(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zS(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zK(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zV(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zs(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zY(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zL(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zy(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.za()
	});

	private static readonly W vAH = new W(new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zT(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zq(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zi(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zj(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zn()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zJ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zJ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zm(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zz(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zG(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zj(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zP(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Go(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gv()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zT(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zq(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GE(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GW(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zb()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zr(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zT(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GE(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GW(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zb()
	}, new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gk(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GB(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zs(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.zd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GX()
	});

	private static readonly int[] vAU = new int[4] { 0, 1, 2, 1 };

	public static readonly IReadOnlyList<int> vAc = new _003C_003Ez__ReadOnlyArray<int>(new int[3] { 15, 60, -1 });

	private const float vAh = 21f;

	[CompilerGenerated]
	private string vAI = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private const float vAu = 64f;

	private const float vAS = 12f;

	private const float vAK = 112f;

	private const float vAV = 10f;

	private const float vAs = 22f;

	private readonly Dictionary<(long Ticks, int Length), Qf> vAY = new Dictionary<(long, int), Qf>();

	private readonly Dictionary<(string Text, int Width, int Lines, SKFont Font), string[]> vAL = new Dictionary<(string, int, int, SKFont), string[]>();

	private readonly List<(SKRect Rect, int Index)> vAy = new List<(SKRect, int)>();

	private float vAr = float.NaN;

	private float vAT = float.NaN;

	[CompilerGenerated]
	private int vAq = 3;

	[CompilerGenerated]
	private int vAi = 4;

	private SKFont vAb;

	private SKFont vAj;

	private SKFont vAn;

	private SKFont vAJ;

	private SKShaper? vAm;

	private bool vAz;

	private readonly Dictionary<(int Codepoint, string Family, int Weight), SKTypeface?> vAG = new Dictionary<(int, string, int), SKTypeface>();

	private readonly Dictionary<(string Family, int Weight, float Size), SKFont> vAP = new Dictionary<(string, int, float), SKFont>();

	private readonly Dictionary<SKTypeface, SKShaper> vdo = new Dictionary<SKTypeface, SKShaper>();

	private readonly Dictionary<(string Text, SKTypeface Face), bool> vdv = new Dictionary<(string, SKTypeface), bool>();

	private SKFont vdR;

	private SKFont vdQ;

	private SKFont vdE;

	private const int vdW = 768;

	private readonly Dictionary<(string Text, SKFont Font), k> vdk = new Dictionary<(string, SKFont), k>();

	private const int vdB = 240;

	private readonly Dictionary<(string Text, SKFont Font, int Width), string> vdX = new Dictionary<(string, SKFont, int), string>();

	private static readonly SKColor vdZ = new SKColor(52, 199, 89);

	private static readonly SKColor vdN = new SKColor(byte.MaxValue, 69, 58);

	private static readonly SKColor vdl = new SKColor(76, 217, 100);

	private static readonly SKColor vdC = new SKColor(byte.MaxValue, 184, 46);

	private static readonly SKColor vdM = new SKColor(byte.MaxValue, 90, 90);

	private readonly Dictionary<string, (string Before, string Now, double At)> vdD = new Dictionary<string, (string, string, double)>();

	private const float vdF = 0.35f;

	private const float vdx = 18f;

	private const float vdp = 26f;

	private const float vdg = 14f;

	private const float vda = 8f;

	[CompilerGenerated]
	private string vde = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private bool vdt;

	private static readonly SKColor vdw = new SKColor(byte.MaxValue, 0, 51);

	private static readonly SKColor vdf = new SKColor(30, 215, 96);

	private const int vdA = 48;

	private static readonly Lazy<SKPath> vdd = new Lazy<SKPath>(() => N__dup101801(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYQ()));

	private static readonly Lazy<SKPath> vdO = new Lazy<SKPath>(() => N__dup101801(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYE()));

	private static readonly Lazy<SKPath> vdH = new Lazy<SKPath>(() => N__dup101801(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYW()));

	private const float vdU = 16f;

	private static readonly SKColor vdc = new SKColor(10, 132, byte.MaxValue);

	private static readonly SKColor vdh = new SKColor(191, 90, 242);

	private const int vdI = 40;

	private readonly float[][] vdu = new float[3][]
	{
		new float[40],
		new float[40],
		new float[40]
	};

	private int vdS;

	private double vdK = double.NegativeInfinity;

	private int vdV = -1;

	private double vds = double.NegativeInfinity;

	private SKRect vdY;

	private const float vdL = 1.3f;

	private float vdy;

	private double vdr = double.NegativeInfinity;

	private double vdT = double.NegativeInfinity;

	private const double vdq = 12.0;

	private const int vdi = 3;

	private const int vdb = 3;

	private const int vdj = 3;

	public Xc? QHT
	{
		[CompilerGenerated]
		get
		{
			return vwZ;
		}
		[CompilerGenerated]
		set
		{
			vwZ = value;
		}
	}

	public Xc? QHq
	{
		[CompilerGenerated]
		get
		{
			return vwh;
		}
		[CompilerGenerated]
		set
		{
			vwh = value;
		}
	}

	public SKImage? QHi
	{
		[CompilerGenerated]
		get
		{
			return vwz;
		}
		[CompilerGenerated]
		set
		{
			vwz = value;
		}
	}

	public (float Content, float Viewport) QHb
	{
		[CompilerGenerated]
		get
		{
			return vAB;
		}
		[CompilerGenerated]
		private set
		{
			vAB = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool o__dup101334()
	{
		return vau;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101335(bool P_0)
	{
		vau = P_0;
	}

	private void o__dup101336(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		XA xA = P_3.t();
		float num = P_1.Left + 20f;
		float midY = P_1.MidY;
		o__dup101339(P_0, num, midY, 9f, xA.R(), P_2);
		o__dup101440(IslandHit.MicToggle, SKRect.Create(P_1.Left, P_1.Top, 40f, P_1.Height));
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		o__dup101595(P_0, Wv.o(xA.v()), num + 16f, midY + 5f, SKTextAlign.Left, vAj, vem);
		vem.Color = (xA.R() ? vaU : vaH).WithAlpha((byte)(204f * P_2));
		string text = (xA.R() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eo()));
		o__dup101595(P_0, text, P_1.Right - 14f, midY + 4f, SKTextAlign.Right, vAn, vem);
		if (xA.Q().Length > 0)
		{
			float num2 = o__dup101596(vAn, text);
			float num3 = num + 16f + o__dup101596(vAj, Wv.o(xA.v())) + 10f;
			float num4 = P_1.Right - 14f - num2 - 10f;
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, v__dup101690(xA.Q(), vAn, num4 - num3), num3, midY + 4f, SKTextAlign.Left, vAn, vem);
		}
	}

	private void o__dup101337(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, double P_4)
	{
		Qj qj = P_3.w();
		float num = P_1.Left + 20f;
		float midY = P_1.MidY;
		bool flag = qj.R();
		double num2 = (flag ? qj.E() : qj.Q());
		float num3 = (N__dup101798() ? 1f : (0.7f + 0.3f * (float)Math.Abs(Math.Sin(P_4 * Math.PI))));
		ven.Color = vaU.WithAlpha((byte)(255f * P_2 * num3));
		P_0.DrawCircle(num, midY, 5f, ven);
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		string text = (flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rL() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rY());
		o__dup101595(P_0, text, num + 12f, midY + 5f, SKTextAlign.Left, vAj, vem);
		string text2 = Wv.o(TimeSpan.FromSeconds(Math.Max(0.0, P_4 - num2)));
		float num4 = o__dup101596(vAj, text);
		o__dup101595(P_0, text2, num + 12f + num4 + 8f, midY + 5f, SKTextAlign.Left, vAj, vem);
		if (qj.W().Length > 0)
		{
			float num5 = num + 12f + num4 + 8f + o__dup101596(vAj, text2) + 10f;
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, v__dup101690(qj.W(), vAn, P_1.Right - 14f - num5), P_1.Right - 14f, midY + 4f, SKTextAlign.Right, vAn, vem);
		}
	}

	private void v__dup101627(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		if (P_3.c().Count != 0)
		{
			WW wW = P_3.c()[0];
			float num = P_1.Left + 20f;
			float midY = P_1.MidY;
			o__dup101338(P_0, num, midY, 8f, P_2);
			string text = (wW.Q() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ry()) : BY.v__dup101282(wW.R()));
			vem.Color = o__dup101429(153, P_2);
			float num2 = o__dup101596(vAn, text);
			o__dup101595(P_0, text, P_1.Right - 14f, midY + 4f, SKTextAlign.Right, vAn, vem);
			string text2;
			if (P_3.c().Count <= 1)
			{
				text2 = wW.o();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler.AppendFormatted(P_3.c().Count);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AN());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text3 = text2;
			float num3 = num + 14f;
			vem.Color = veu.WithAlpha((byte)(255f * P_2));
			o__dup101595(P_0, v__dup101690(text3, vAj, P_1.Right - 22f - num2 - num3), num3, midY + 5f, SKTextAlign.Left, vAj, vem);
		}
	}

	private void o__dup101338(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4)
	{
		XM.o__dup101902(P_0, LucideIcon.Download, P_1, P_2, P_3 * 2.1f, t().WithAlpha((byte)(240f * P_4)));
	}

	private void o__dup101339(SKCanvas P_0, float P_1, float P_2, float P_3, bool P_4, float P_5)
	{
		XM.o__dup101902(P_0, P_4 ? LucideIcon.MicOff : LucideIcon.Mic, P_1, P_2, P_3 * 2.1f, (P_4 ? vaU : vaH).WithAlpha((byte)(240f * P_5)));
	}

	private void o__dup101340(SKCanvas P_0, SKRect P_1, float P_2, WM P_3)
	{
		if (P_3.Q())
		{
			ven.Color = ((P_3.v() || P_3.R()) ? vaU : vac).WithAlpha((byte)(240f * P_2));
			P_0.DrawCircle(P_1.Right - 12f, P_1.MidY, vej.vQ(), ven);
		}
	}

	private void R__dup101697(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		WM wM = P_3.I();
		if (!wM.Q() || P_2 < 0.01f)
		{
			return;
		}
		float num = P_1.Top + vej.b() + vej.j() / 2f;
		float num2 = P_1.Left + 22f;
		if (!(num2 + vej.n() / 2f > vtU))
		{
			bool flag = wM.v() || wM.R();
			ven.Color = (flag ? vaU : vac).WithAlpha((byte)(240f * P_2));
			P_0.DrawCircle(num2, num, vej.vQ(), ven);
			SKRect sKRect = SKRect.Create(num2 - vej.n() / 2f, P_1.Top, vej.n(), vej.b() + vej.j() + 8f);
			o__dup101440(IslandHit.PrivacyDot, sKRect);
			float num3 = o__dup101486(IslandHit.PrivacyDot, o__dup101484(y(), sKRect));
			if (!(num3 <= 0.003f))
			{
				o__dup101341(P_0, P_1, num2, num + vej.j() / 2f + 8f, P_2 * num3, wM, P_3.QUM ?? Array.Empty<WD>());
			}
		}
	}

	private void o__dup101341(SKCanvas P_0, SKRect P_1, float P_2, float P_3, float P_4, WM P_5, IReadOnlyList<WD> P_6)
	{
		List<string> list = new List<string>(3);
		foreach (var item3 in WF.o__dup151(P_6, BO.o))
		{
			Sensor item = item3.Sensor;
			IReadOnlyList<string> item2 = item3.Apps;
			string text = item switch
			{
				Sensor.Screen => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rr()), 
				Sensor.Camera => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rT()), 
				_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rq()), 
			};
			list.Add(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ri(), text, string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), item2)));
		}
		if (list.Count == 0)
		{
			list.Add(Zm.v__dup100570(P_5.Qdd));
		}
		float num = P_1.Width - 2f * (P_2 - P_1.Left - 8f);
		float num2 = 0f;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			list[num3] = v__dup101690(list[num3], vAn, num - 20f);
			num2 = MathF.Max(num2, o__dup101596(vAn, list[num3]));
		}
		SKRect rect = SKRect.Create(P_2 - 8f, P_3, num2 + 20f, (float)list.Count * 16f + 14f - 4f);
		ven.Color = new SKColor(22, 22, 24).WithAlpha((byte)(242f * P_4));
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(9f)), ven);
		vez.StrokeWidth = 1f;
		vez.Color = SKColors.White.WithAlpha((byte)(36f * P_4));
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(rect, -0.5f, -0.5f), k__dup101774(8.5f)), vez);
		vem.Color = veu.WithAlpha((byte)(240f * P_4));
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			o__dup101595(P_0, list[num4], rect.Left + 10f, rect.Top + 7f + 9f + (float)num4 * 16f, SKTextAlign.Left, vAn, vem);
		}
	}

	private void o__dup101342(SKCanvas P_0, SKRect P_1, float P_2, string P_3)
	{
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, v__dup101690(P_3, vAn, P_1.Width - 20f), P_1.MidX, P_1.MidY + 4f, SKTextAlign.Center, vAn, vem);
	}

	private SKImage? o__dup101343(kl? P_0)
	{
		if ((object)P_0 == null)
		{
			vah?.Dispose();
			vah = null;
			vaI = -1L;
			return null;
		}
		if (P_0.W() == vaI)
		{
			return vah;
		}
		SKImage sKImage = SKImage.FromPixelCopy(new SKImageInfo(P_0.R(), P_0.Q(), SKColorType.Bgra8888, SKAlphaType.Opaque), P_0.v(), P_0.E());
		if (sKImage == null)
		{
			return vah;
		}
		vah?.Dispose();
		vah = sKImage;
		vaI = P_0.W();
		return vah;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v__dup101628()
	{
		return vaV;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101344(int P_0)
	{
		vaV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R__dup101698()
	{
		return vas;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup101629(int P_0)
	{
		vas = P_0;
	}

	internal static string o__dup101345(AgentKind P_0)
	{
		return P_0 switch
		{
			AgentKind.Claude => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rb(), 
			AgentKind.Codex => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rj(), 
			AgentKind.Antigravity => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rn(), 
			AgentKind.Custom => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rJ()), 
			_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rm(), 
		};
	}

	internal static string o__dup101346(Ey P_0)
	{
		if (P_0.N().Length <= 0)
		{
			return o__dup101345(P_0.v());
		}
		return P_0.N();
	}

	private static string v__dup101630(Ey P_0)
	{
		return P_0.E() switch
		{
			AgentState.Working => (P_0.W().Length > 0) ? P_0.W() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rz()), 
			AgentState.Waiting => (P_0.W().Length > 0) ? P_0.W() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rG()), 
			AgentState.Done => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA()), 
			AgentState.Error => (P_0.W().Length > 0) ? P_0.W() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rP()), 
			AgentState.Unknown => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.To()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tv()), 
		};
	}

	private SKColor o__dup101347(AgentState P_0, float P_1)
	{
		return P_0 switch
		{
			AgentState.Working => vaY.WithAlpha((byte)(255f * P_1)), 
			AgentState.Waiting => vaK.WithAlpha((byte)(255f * P_1)), 
			AgentState.Error => vaU.WithAlpha((byte)(255f * P_1)), 
			AgentState.Done => vaH.WithAlpha((byte)(255f * P_1)), 
			_ => veu.WithAlpha((byte)(102f * P_1)), 
		};
	}

	private void v__dup101631(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, double P_4)
	{
		Xp xp = P_3.y();
		Ey ey = xp.QUa;
		if ((object)ey == null)
		{
			return;
		}
		float midY = P_1.MidY;
		float num = P_1.Left + 20f;
		o__dup101355(P_0, SKRect.Create(num - 8f, midY - 8f, 16f, 16f), ey, false, P_2, false, xp.v(), true);
		float num2 = P_1.Right - 14f;
		string text = o__dup101365(xp.v() - ey.k());
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, text, num2, midY + 4f, SKTextAlign.Right, vdR, vem);
		num2 -= o__dup101596(vdR, text) + 8f;
		int num3 = 0;
		foreach (Ey item in xp.N())
		{
			bool flag = (object)item == ey;
			if (!flag)
			{
				AgentState agentState = item.E();
				bool flag2 = (((uint)(agentState - 1) <= 1u || agentState == AgentState.Error) ? true : false);
				flag = !flag2;
			}
			if (!flag && ++num3 <= 4)
			{
				ven.Color = o__dup101347(item.E(), P_2);
				P_0.DrawCircle(num2 - 3f, midY, 3f, ven);
				num2 -= 9f;
			}
		}
		if (num3 > 4)
		{
			string text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR() + (num3 - 4);
			vem.Color = o__dup101429(128, P_2);
			o__dup101595(P_0, text2, num2, midY + 4f, SKTextAlign.Right, vdR, vem);
			num2 -= o__dup101596(vdR, text2) + 4f;
		}
		if (num3 > 0)
		{
			num2 -= 4f;
		}
		float num4 = num + 17f;
		string text3 = ((ey.C().Length > 0) ? ey.C() : o__dup101346(ey));
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		string text4 = v__dup101690(text3, vAn, MathF.Min(110f, num2 - num4));
		o__dup101595(P_0, text4, num4, midY + 4f, SKTextAlign.Left, vAn, vem);
		num4 += o__dup101596(vAn, text4) + 7f;
		if (num2 - num4 > 24f)
		{
			vem.Color = ((ey.E() == AgentState.Waiting) ? vaK.WithAlpha((byte)(255f * P_2)) : o__dup101429(166, P_2));
			o__dup101595(P_0, v__dup101690(v__dup101630(ey), vAn, num2 - num4), num4, midY + 4f, SKTextAlign.Left, vAn, vem);
		}
		o__dup101440(IslandHit.AgentPill, P_1);
	}

	private void Q__dup101728(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		Xp xp = P_3.y();
		o__dup101344(0);
		Ey ey = xp.QUF;
		if ((object)ey != null)
		{
			o__dup101359(P_0, P_1, sKRect, ey, xp, P_2);
			return;
		}
		IReadOnlyList<Ey> readOnlyList = xp.N();
		o__dup101344(readOnlyList.Count);
		if (readOnlyList.Count == 0)
		{
			o__dup101348(P_0, sKRect, xp.R(), P_2);
			return;
		}
		SKPoint? sKPoint = y();
		float num = sKRect.Top + 8f;
		float num2 = o__dup101349(P_0, sKRect.Left, num, readOnlyList, xp, P_2);
		float num3 = sKRect.Right;
		if (readOnlyList.Any((Ey ey3) =>
		{
			AgentState agentState = ey3.E();
			return (agentState == AgentState.Listening || (uint)(agentState - 3) <= 1u) ? true : false;
		}))
		{
			num3 = o__dup101350(P_0, sKRect.Right, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TQ()), IslandHit.AgentsClear, P_2, sKPoint);
		}
		float num4 = sKRect.Top + 22f;
		int num5 = Math.Max(1, (int)((sKRect.Bottom - num4 + 5f) / 47f));
		v__dup101629(num5);
		int num6 = Math.Clamp(xp.Z(), 0, Math.Max(0, readOnlyList.Count - num5));
		int num7 = Math.Min(num5, readOnlyList.Count - num6);
		string text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TE(), num6 + 1, num6 + num7, readOnlyList.Count);
		if (readOnlyList.Count > num5 && num2 + 8f + o__dup101596(vAn, text) < num3 - 6f)
		{
			vem.Color = o__dup101429(128, P_2);
			o__dup101595(P_0, text, num2 + 8f, num + 4f, SKTextAlign.Left, vAn, vem);
		}
		for (int num8 = 0; num8 < num7; num8++)
		{
			Ey ey2 = readOnlyList[num6 + num8];
			bool flag = ey2.E() == AgentState.Done || (ey2.E() == AgentState.Listening && xp.v(ey2));
			o__dup101352(P_0, SKRect.Create(sKRect.Left, num4 + (float)num8 * 47f, sKRect.Width, 42f), ey2, xp.R(ey2), flag, num6 + num8, P_2, xp.v());
		}
	}

	private void o__dup101348(SKCanvas P_0, SKRect P_1, bool P_2, float P_3)
	{
		float num = P_1.MidY - 18f;
		AgentKind[] array = new AgentKind[4]
		{
			AgentKind.Claude,
			AgentKind.Codex,
			AgentKind.Antigravity,
			AgentKind.Hermes
		};
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			SKRect rect = SKRect.Create(P_1.MidX - 14f - (float)(array.Length - 1) * 18f + (float)num2 * 36f, num - 14f, 28f, 28f);
			SKColor sKColor = v__dup101632(array[num2]);
			ven.Color = sKColor.WithAlpha((byte)(36f * P_3));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(8.5f)), ven);
			o__dup101358(P_0, array[num2], rect.MidX, rect.MidY, sKColor.WithAlpha(176), P_3, 1f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		vem.Color = veu.WithAlpha((byte)(230f * P_3));
		o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TW()), P_1.MidX, num + 36f, SKTextAlign.Center, vAj, vem);
		vem.Color = o__dup101429(153, P_3);
		string text = (P_2 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TB()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tk()));
		o__dup101595(P_0, v__dup101690(text, vAn, P_1.Width), P_1.MidX, num + 53f, SKTextAlign.Center, vAn, vem);
	}

	private float o__dup101349(SKCanvas P_0, float P_1, float P_2, IReadOnlyList<Ey> P_3, Xp P_4, float P_5)
	{
		(int Working, int Waiting, int Done, int Errors) tuple = Ej.o(P_3);
		int item = tuple.Working;
		int item2 = tuple.Waiting;
		int item3 = tuple.Done;
		int item4 = tuple.Errors;
		item3 += Enumerable.Count(P_3, (Ey ey) => ey.E() == AgentState.Listening && P_4.v(ey));
		List<(string, SKColor)> list = new List<(string, SKColor)>();
		if (item2 > 0)
		{
			list.Add((Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.g(), item2), vaK));
		}
		if (item4 > 0)
		{
			list.Add(((item4 == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TZ()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TX(), item4), vaU));
		}
		if (item > 0)
		{
			list.Add((Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TN(), item), vaY));
		}
		if (item3 > 0)
		{
			list.Add((Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tl(), item3), vaH));
		}
		if (list.Count == 0)
		{
			vem.Color = o__dup101429(153, P_5);
			string text = ((P_3.Count == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TM()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TC(), P_3.Count));
			o__dup101595(P_0, text, P_1 + 2f, P_2 + 4f, SKTextAlign.Left, vAn, vem);
			return P_1 + 2f + o__dup101596(vAn, text);
		}
		float num = P_1;
		foreach (var item7 in list)
		{
			string item5 = item7.Item1;
			SKColor item6 = item7.Item2;
			float width = o__dup101596(vAn, item5) + 24f;
			SKRect rect = SKRect.Create(num, P_2 - 9f, width, 18f);
			ven.Color = item6.WithAlpha((byte)(36f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(9f)), ven);
			ven.Color = item6.WithAlpha((byte)(255f * P_5));
			P_0.DrawCircle(rect.Left + 9f, P_2, 3f, ven);
			vem.Color = v__dup101679(item6, SKColors.White, 0.35f).WithAlpha((byte)(255f * P_5));
			o__dup101595(P_0, item5, rect.Left + 16f, P_2 + 4f, SKTextAlign.Left, vAn, vem);
			num = rect.Right + 5f;
		}
		return num - 5f;
	}

	private float o__dup101350(SKCanvas P_0, float P_1, float P_2, string P_3, IslandHit P_4, float P_5, SKPoint? P_6)
	{
		float num = o__dup101596(vAn, P_3) + 16f;
		SKRect sKRect = SKRect.Create(P_1 - num, P_2 - 10f, num, 20f);
		float num2 = o__dup101486(P_4, o__dup101484(P_6, sKRect));
		v__dup101661(P_0, sKRect, 8f, num2 * 0.6f, P_5);
		vem.Color = veu.WithAlpha((byte)((144f + 111f * num2) * P_5));
		o__dup101595(P_0, P_3, sKRect.MidX, P_2 + 4f, SKTextAlign.Center, vAn, vem);
		o__dup101440(P_4, sKRect);
		return sKRect.Left;
	}

	private static SKColor v__dup101632(AgentKind P_0)
	{
		return P_0 switch
		{
			AgentKind.Claude => vaL, 
			AgentKind.Codex => vay, 
			AgentKind.Antigravity => vaT, 
			AgentKind.Custom => vaq[0], 
			_ => var, 
		};
	}

	private static SKColor R__dup101699(Ey P_0)
	{
		if (P_0.v() != AgentKind.Custom || P_0.N().Length <= 0)
		{
			return v__dup101632(P_0.v());
		}
		return vaq[(uint)W__dup101768(P_0.N().ToLowerInvariant()) % (uint)vaq.Length];
	}

	private static LucideIcon o__dup101351(AgentToolKind P_0)
	{
		return P_0 switch
		{
			AgentToolKind.Editing => LucideIcon.SquarePen, 
			AgentToolKind.Reading => LucideIcon.File, 
			AgentToolKind.Command => LucideIcon.Terminal, 
			AgentToolKind.Searching => LucideIcon.Search, 
			AgentToolKind.Web => LucideIcon.Globe, 
			AgentToolKind.Subagent => LucideIcon.Rocket, 
			AgentToolKind.Planning => LucideIcon.Clipboard, 
			AgentToolKind.Asking => LucideIcon.Bell, 
			AgentToolKind.Thinking => LucideIcon.Cpu, 
			_ => LucideIcon.Puzzle, 
		};
	}

	private static string v__dup101633(AgentToolKind P_0)
	{
		return P_0 switch
		{
			AgentToolKind.Editing => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TD()), 
			AgentToolKind.Reading => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TF()), 
			AgentToolKind.Command => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tx()), 
			AgentToolKind.Searching => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tp()), 
			AgentToolKind.Web => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tg()), 
			AgentToolKind.Subagent => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ta()), 
			AgentToolKind.Planning => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Te()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tt()), 
		};
	}

	private void o__dup101352(SKCanvas P_0, SKRect P_1, Ey P_2, string P_3, bool P_4, int P_5, float P_6, DateTimeOffset P_7)
	{
		SKPoint? sKPoint = y();
		float num = o__dup101486(IslandHit.AgentRow, o__dup101484(sKPoint, P_1), P_5);
		float num2 = v__dup101660(IslandHit.AgentRow, o__dup101485(IslandHit.AgentRow, sKPoint, P_1, P_5), P_5);
		o__dup101440(IslandHit.AgentRow, P_1, P_5);
		SKColor sKColor = R__dup101699(P_2);
		bool flag = P_2.E() == AgentState.Waiting;
		P_0.Save();
		float num3 = 1f - 0.03f * num2;
		P_0.Scale(num3, num3, P_1.MidX, P_1.MidY);
		SKRoundRect sKRoundRect = new SKRoundRect(P_1, k__dup101774(13f));
		SKPaint sKPaint = ven;
		SKColor color;
		if (flag)
		{
			color = vaK.WithAlpha((byte)((28f + 10f * num) * P_6));
		}
		else
		{
			color = ((P_2.E() == AgentState.Error) ? vaU.WithAlpha((byte)((22f + 10f * num) * P_6)) : SKColors.White.WithAlpha((byte)((16f + 10f * num) * P_6)));
		}
		sKPaint.Color = color;
		P_0.DrawRoundRect(sKRoundRect, ven);
		if (flag)
		{
			vez.StrokeWidth = 1f;
			vez.Color = vaK.WithAlpha((byte)(140f * P_6));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.5f, -0.5f), k__dup101774(12.5f)), vez);
		}
		if (P_2.E() == AgentState.Working)
		{
			o__dup101354(P_0, P_1, sKRoundRect, sKColor, P_6);
		}
		SKRect sKRect = SKRect.Create(P_1.Left + 8f, P_1.MidY - 14f, 28f, 28f);
		o__dup101355(P_0, sKRect, P_2, P_4, P_6, true, P_7);
		float num4 = P_1.Right - 11f;
		string text = o__dup101365(P_7 - P_2.k());
		vem.Color = o__dup101429(140, P_6);
		o__dup101595(P_0, text, num4, P_1.Top + 17f, SKTextAlign.Right, vdR, vem);
		float num5 = 0f;
		if (P_2.C().Length > 0)
		{
			string text2 = v__dup101690(P_2.C(), vAn, 92f);
			num5 = o__dup101596(vAn, text2) + 14f;
			vem.Color = o__dup101429(115, P_6);
			o__dup101595(P_0, text2, num4, P_1.Top + 32f, SKTextAlign.Right, vAn, vem);
			XM.o__dup101902(P_0, LucideIcon.Folder, num4 - num5 + 5f, P_1.Top + 28f, 10f, veu.WithAlpha((byte)(96f * P_6)));
		}
		float num6 = sKRect.Right + 11f;
		string text3;
		if (P_3.Length > 0)
		{
			text3 = P_3;
		}
		else
		{
			text3 = ((P_2.C().Length > 0) ? P_2.C() : o__dup101346(P_2));
		}
		vem.Color = veu.WithAlpha((byte)(242f * P_6));
		o__dup101595(P_0, v__dup101690(text3, vAj, num4 - o__dup101596(vdR, text) - 10f - num6), num6, P_1.Top + 17f, SKTextAlign.Left, vAj, vem);
		var (lucideIcon, text4, sKColor2) = o__dup101353(P_2, P_4, sKColor, P_6);
		XM.o__dup101902(P_0, lucideIcon, num6 + 5f, P_1.Top + 28f, 11f, sKColor2);
		vem.Color = sKColor2;
		o__dup101595(P_0, v__dup101690(text4, vAn, num4 - num5 - 8f - (num6 + 15f)), num6 + 15f, P_1.Top + 32f, SKTextAlign.Left, vAn, vem);
		P_0.Restore();
	}

	private (LucideIcon Icon, string Line, SKColor Ink) o__dup101353(Ey P_0, bool P_1, SKColor P_2, float P_3)
	{
		if (P_1)
		{
			return (Icon: LucideIcon.Check, Line: (P_0.E() == AgentState.Done) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tf()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tw()), Ink: vaH.WithAlpha((byte)(240f * P_3)));
		}
		return P_0.E() switch
		{
			AgentState.Working => (Icon: o__dup101351(Ej.o(P_0.E(), P_0.W())), Line: v__dup101630(P_0), Ink: v__dup101679(P_2, SKColors.White, 0.45f).WithAlpha((byte)(240f * P_3))), 
			AgentState.Waiting => (Icon: LucideIcon.Bell, Line: v__dup101630(P_0), Ink: vaK.WithAlpha((byte)(240f * P_3))), 
			AgentState.Error => (Icon: LucideIcon.AlertTriangle, Line: v__dup101630(P_0), Ink: vaU.WithAlpha((byte)(240f * P_3))), 
			AgentState.Unknown => (Icon: LucideIcon.Clock, Line: v__dup101630(P_0), Ink: o__dup101429(153, P_3)), 
			_ => (Icon: LucideIcon.Message, Line: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TA()), Ink: o__dup101429(140, P_3)), 
		};
	}

	private void o__dup101354(SKCanvas P_0, SKRect P_1, SKRoundRect P_2, SKColor P_3, float P_4)
	{
		P_0.Save();
		P_0.ClipRoundRect(P_2, SKClipOperation.Intersect, antialias: true);
		SKRect rect = new SKRect(P_1.Left, P_1.Bottom - 2f, P_1.Right, P_1.Bottom);
		ven.Color = P_3.WithAlpha((byte)(48f * P_4));
		P_0.DrawRect(rect, ven);
		float num = (N__dup101798() ? 0.5f : ((float)(vtQ * 0.45 % 1.0)));
		float num2 = P_1.Left - 90f + (P_1.Width + 180f) * num;
		using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(num2 - 90f, 0f), new SKPoint(num2 + 90f, 0f), new SKColor[3]
		{
			P_3.WithAlpha(0),
			P_3.WithAlpha((byte)(255f * P_4)),
			P_3.WithAlpha(0)
		}, SKShaderTileMode.Clamp);
		ven.Color = SKColors.White;
		ven.Shader = shader;
		P_0.DrawRect(rect, ven);
		ven.Shader = null;
		P_0.Restore();
		if (!N__dup101798())
		{
			Y();
		}
	}

	private void o__dup101355(SKCanvas P_0, SKRect P_1, Ey P_2, bool P_3, float P_4, bool P_5, DateTimeOffset P_6, bool P_7 = false)
	{
		SKColor sKColor = R__dup101699(P_2);
		float num = P_1.Width * 0.3f;
		ven.Color = sKColor.WithAlpha((byte)(48f * P_4));
		P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(num)), ven);
		o__dup101358(P_0, P_2.v(), P_1.MidX, P_1.MidY, sKColor, P_4, P_1.Width / 26f, P_2.N());
		SKRoundRect sKRoundRect = new SKRoundRect(SKRect.Inflate(P_1, 2.5f, 2.5f), k__dup101774(num + 2.5f));
		SKStrokeCap strokeCap = vez.StrokeCap;
		vez.StrokeWidth = 1.6f;
		int num3;
		float num4;
		float num5;
		switch (P_2.E())
		{
		case AgentState.Working:
		{
			vez.Color = sKColor.WithAlpha((byte)(56f * P_4));
			P_0.DrawRoundRect(sKRoundRect, vez);
			SKPathMeasure sKPathMeasure = o__dup101356(sKRoundRect);
			float length = sKPathMeasure.Length;
			float num2 = (N__dup101798() ? 0.3f : (P_7 ? ((float)(Math.Floor(vtQ) * 0.125 % 1.0)) : ((float)(vtQ * 0.6 % 1.0)))) * length;
			vez.StrokeCap = SKStrokeCap.Round;
			P_0.Save();
			P_0.Translate(sKRoundRect.Rect.Left, sKRoundRect.Rect.Top);
			o__dup101357(P_0, sKPathMeasure, num2 - length * 0.34f, num2, length, sKColor.WithAlpha((byte)(112f * P_4)));
			o__dup101357(P_0, sKPathMeasure, num2 - length * 0.14f, num2, length, v__dup101679(sKColor, SKColors.White, 0.3f).WithAlpha((byte)(255f * P_4)));
			P_0.Restore();
			if (!P_7)
			{
				Y();
			}
			break;
		}
		case AgentState.Waiting:
			if (!N__dup101798())
			{
				num3 = (((P_6 - P_2.k()).TotalSeconds < 10.0) ? 1 : 0);
				if (num3 != 0)
				{
					num4 = 0.5f + 0.5f * (0.5f + 0.5f * MathF.Sin((float)vtQ * 5f));
					goto IL_0381;
				}
			}
			else
			{
				num3 = 0;
			}
			num4 = 1f;
			goto IL_0381;
		case AgentState.Error:
			vez.Color = vaU.WithAlpha((byte)(224f * P_4));
			P_0.DrawRoundRect(sKRoundRect, vez);
			break;
		case AgentState.Unknown:
		{
			using (SKPathEffect pathEffect = SKPathEffect.CreateDash(new float[2] { 3f, 3f }, 0f))
			{
				vez.PathEffect = pathEffect;
				vez.Color = veu.WithAlpha((byte)(80f * P_4));
				P_0.DrawRoundRect(sKRoundRect, vez);
				vez.PathEffect = null;
			}
			break;
		}
		default:
			{
				if (P_3)
				{
					vez.Color = vaH.WithAlpha((byte)(192f * P_4));
					P_0.DrawRoundRect(sKRoundRect, vez);
				}
				break;
			}
			IL_0381:
			num5 = num4;
			vez.Color = vaK.WithAlpha((byte)(255f * num5 * P_4));
			P_0.DrawRoundRect(sKRoundRect, vez);
			if (num3 != 0)
			{
				Y();
			}
			break;
		}
		vez.StrokeCap = strokeCap;
		if (!P_5)
		{
			return;
		}
		var (sKColor2, c2) = P_2.E() switch
		{
			AgentState.Waiting => (vaK, '!'), 
			AgentState.Error => (vaU, '!'), 
			_ => (!P_3) ? (SKColors.Transparent, ' ') : (vaH, '✓'), 
		};
		if (c2 != ' ')
		{
			SKPoint sKPoint = new SKPoint(P_1.Right + 1f, P_1.Bottom + 1f);
			ven.Color = v__dup101679(p__dup101821().R(), SKColors.White, 0.06f).WithAlpha((byte)(255f * P_4));
			P_0.DrawCircle(sKPoint, 7.5f, ven);
			ven.Color = sKColor2.WithAlpha((byte)(255f * P_4));
			P_0.DrawCircle(sKPoint, 6f, ven);
			if (c2 == '✓')
			{
				XM.o__dup101902(P_0, LucideIcon.Check, sKPoint.X, sKPoint.Y, 8.5f, veS.WithAlpha((byte)(255f * P_4)));
				return;
			}
			vez.StrokeWidth = 1.7f;
			vez.StrokeCap = SKStrokeCap.Round;
			vez.Color = veS.WithAlpha((byte)(255f * P_4));
			P_0.DrawLine(sKPoint.X, sKPoint.Y - 3f, sKPoint.X, sKPoint.Y + 0.6f, vez);
			P_0.DrawPoint(sKPoint.X, sKPoint.Y + 3f, vez);
			vez.StrokeCap = strokeCap;
		}
	}

	private SKPathMeasure o__dup101356(SKRoundRect P_0)
	{
		(float, float, float) key = (P_0.Rect.Width, P_0.Rect.Height, P_0.GetRadii(SKRoundRectCorner.UpperLeft).X);
		if (vab.TryGetValue(key, out (SKPath, SKPathMeasure) value))
		{
			return value.Item2;
		}
		if (vab.Count >= 8)
		{
			Q__dup101729();
		}
		vaj.Reset();
		vaj.AddRoundRect(new SKRoundRect(SKRect.Create(0f, 0f, key.Item1, key.Item2), key.Item3));
		SKPath sKPath = vaj.Detach();
		SKPathMeasure sKPathMeasure = new SKPathMeasure(sKPath);
		vab[key] = (sKPath, sKPathMeasure);
		return sKPathMeasure;
	}

	private void Q__dup101729()
	{
		foreach (var value in vab.Values)
		{
			var (sKPath, _) = value;
			value.Measure.Dispose();
			sKPath.Dispose();
		}
		vab.Clear();
	}

	private void o__dup101357(SKCanvas P_0, SKPathMeasure P_1, float P_2, float P_3, float P_4, SKColor P_5)
	{
		vaj.Reset();
		if (P_2 < 0f)
		{
			P_1.GetSegment(P_4 + P_2, P_4, vaj, startWithMoveTo: true);
			P_1.GetSegment(0f, P_3, vaj, startWithMoveTo: true);
		}
		else
		{
			P_1.GetSegment(P_2, P_3, vaj, startWithMoveTo: true);
		}
		using SKPath path = vaj.Detach();
		vez.Color = P_5;
		P_0.DrawPath(path, vez);
	}

	private void o__dup101358(SKCanvas P_0, AgentKind P_1, float P_2, float P_3, SKColor P_4, float P_5, float P_6, string P_7 = "")
	{
		SKColor sKColor = P_4.WithAlpha((byte)((float)(int)P_4.Alpha * P_5));
		switch (P_1)
		{
		case AgentKind.Claude:
		{
			vez.StrokeWidth = 2f * P_6;
			vez.Color = sKColor;
			for (int num = 0; num < 6; num++)
			{
				float num2 = (float)num * MathF.PI / 6f * 2f + MathF.PI / 12f;
				P_0.DrawLine(P_2, P_3, P_2 + MathF.Cos(num2) * 7f * P_6, P_3 + MathF.Sin(num2) * 7f * P_6, vez);
			}
			break;
		}
		case AgentKind.Codex:
			XM.o__dup101902(P_0, LucideIcon.Terminal, P_2, P_3, 15f * P_6, sKColor);
			break;
		case AgentKind.Antigravity:
			XM.o__dup101902(P_0, LucideIcon.Rocket, P_2, P_3, 14f * P_6, sKColor);
			break;
		case AgentKind.Custom:
		{
			vem.Color = sKColor;
			string text = ((P_7.Length > 0) ? StringInfo.GetNextTextElement(P_7).ToUpperInvariant() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.X());
			P_0.Save();
			P_0.Scale(P_6, P_6, P_2, P_3);
			o__dup101595(P_0, text, P_2, P_3 + 5f, SKTextAlign.Center, vAj, vem);
			P_0.Restore();
			break;
		}
		default:
			XM.o__dup101902(P_0, LucideIcon.Zap, P_2, P_3, 14f * P_6, sKColor, true);
			break;
		}
	}

	private void o__dup101359(SKCanvas P_0, SKRect P_1, SKRect P_2, Ey P_3, Xp P_4, float P_5)
	{
		EJ eJ = P_4.QUx;
		float top = P_2.Top;
		SKColor sKColor = R__dup101699(P_3);
		XM.o__dup101902(P_0, LucideIcon.ChevronLeft, P_2.Left + 6f, top + 13f, 16f, veu.WithAlpha((byte)(204f * P_5)));
		o__dup101440(IslandHit.AgentBack, SKRect.Create(P_2.Left - 6f, top - 2f, 26f, 30f));
		SKRect sKRect = SKRect.Create(P_2.Left + 22f, top + 1f, 24f, 24f);
		o__dup101355(P_0, sKRect, P_3, false, P_5, false, P_4.v());
		float right = P_2.Right;
		string text = o__dup101365(P_4.v() - P_3.k());
		vem.Color = o__dup101429(140, P_5);
		o__dup101595(P_0, text, right, top + 10f, SKTextAlign.Right, vdR, vem);
		float num = o__dup101596(vdR, text);
		if ((object)eJ != null && eJ.X() > 0)
		{
			EJ eJ2 = eJ;
			num = MathF.Max(num, o__dup101360(P_0, right, top + 22f, eJ2.B(), eJ2.X(), sKColor, P_5));
		}
		float num2 = sKRect.Right + 10f;
		string text2 = eJ?.Z();
		object obj;
		if (text2 == null || text2.Length <= 0)
		{
			string text3 = P_4.R(P_3);
			if (text3 != null && text3.Length > 0)
			{
				obj = text3;
			}
			else
			{
				obj = ((P_3.C().Length > 0) ? P_3.C() : o__dup101346(P_3));
			}
		}
		else
		{
			obj = text2;
		}
		string text4 = (string)obj;
		vem.Color = veu.WithAlpha((byte)(242f * P_5));
		o__dup101595(P_0, v__dup101690(text4, vAj, right - num - 12f - num2), num2, top + 11f, SKTextAlign.Left, vAj, vem);
		(LucideIcon Icon, string Line, SKColor Ink) tuple = o__dup101353(P_3, false, sKColor, P_5);
		LucideIcon item = tuple.Icon;
		string item2 = tuple.Line;
		SKColor item3 = tuple.Ink;
		string text5 = ((P_3.C().Length > 0) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Td() + P_3.C()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		XM.o__dup101902(P_0, item, num2 + 5f, top + 21.5f, 10.5f, item3);
		float num3 = right - num - 12f - (num2 + 15f);
		string text6 = v__dup101690(item2, vAn, num3);
		vem.Color = item3;
		o__dup101595(P_0, text6, num2 + 15f, top + 25.5f, SKTextAlign.Left, vAn, vem);
		float num4 = num3 - o__dup101596(vAn, text6);
		if (text5.Length > 0 && num4 > 30f)
		{
			vem.Color = o__dup101429(115, P_5);
			o__dup101595(P_0, v__dup101690(text5, vAn, num4), num2 + 15f + o__dup101596(vAn, text6), top + 25.5f, SKTextAlign.Left, vAn, vem);
		}
		float num5 = top + 38f;
		float num6 = P_1.Bottom - 46f;
		IReadOnlyList<Em> readOnlyList = eJ?.Qdf ?? Array.Empty<Em>();
		float num7 = ((readOnlyList.Count > 0) ? (P_2.Left + MathF.Round(P_2.Width * 0.6f)) : P_2.Right);
		float num8 = num5;
		string text7 = eJ?.R();
		if (text7 != null && text7.Length > 0)
		{
			string text8 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TO());
			SKRect rect = SKRect.Create(P_2.Left, num8, num7 - P_2.Left, 20f);
			ven.Color = SKColors.White.WithAlpha((byte)(16f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(10f)), ven);
			vem.Color = o__dup101429(128, P_5);
			o__dup101595(P_0, text8, rect.Left + 9f, rect.MidY + 4f, SKTextAlign.Left, vdR, vem);
			float num9 = rect.Left + 9f + o__dup101596(vdR, text8) + 7f;
			vem.Color = o__dup101429(184, P_5);
			o__dup101595(P_0, v__dup101690(text7, vAn, rect.Right - 9f - num9), num9, rect.MidY + 4f, SKTextAlign.Left, vAn, vem);
			num8 = rect.Bottom + 7f;
		}
		string text9 = eJ?.Q();
		string text10;
		if (text9 != null && text9.Length > 0)
		{
			text10 = text9;
		}
		else
		{
			string text11;
			if ((object)eJ == null && P_3.Z().Length == 0)
			{
				text11 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TH());
			}
			else
			{
				AgentState agentState = P_3.E();
				bool flag = (uint)(agentState - 1) <= 1u;
				if (flag)
				{
					text11 = v__dup101630(P_3);
				}
				else
				{
					text11 = (((object)eJ == null) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TU()));
				}
			}
			text10 = text11;
		}
		string text12 = text10;
		string text13 = ((readOnlyList.Count == 0) ? o__dup101363(eJ?.E()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		float num10 = num6 - ((text13.Length > 0) ? 14f : 0f);
		IReadOnlyList<string> readOnlyList2 = o__dup101364(text12, vAn, num7 - P_2.Left - 2f, Math.Max(1, (int)((num10 - num8) / 15f)));
		vem.Color = (((object)eJ != null && eJ.Q().Length > 0) ? veu.WithAlpha((byte)(230f * P_5)) : o__dup101429(153, P_5));
		foreach (string item4 in readOnlyList2)
		{
			num8 += 12f;
			o__dup101595(P_0, item4, P_2.Left + 1f, num8, SKTextAlign.Left, vAn, vem);
			num8 += 3f;
		}
		if (text13.Length > 0)
		{
			vem.Color = o__dup101429(128, P_5);
			o__dup101595(P_0, v__dup101690(text13, vdR, P_2.Width), P_2.Left, num6, SKTextAlign.Left, vdR, vem);
		}
		if (readOnlyList.Count > 0)
		{
			o__dup101361(P_0, new SKRect(num7 + 14f, num5, P_2.Right, num6), readOnlyList, P_3.E() == AgentState.Working, sKColor, P_5);
		}
		o__dup101362(P_0, P_1, P_2, P_3, P_4.W(), P_4.B(), P_5);
	}

	private float o__dup101360(SKCanvas P_0, float P_1, float P_2, int P_3, int P_4, SKColor P_5, float P_6)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(P_3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew());
		defaultInterpolatedStringHandler.AppendFormatted(P_4);
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		vem.Color = o__dup101429(166, P_6);
		o__dup101595(P_0, text, P_1, P_2 + 4f, SKTextAlign.Right, vdR, vem);
		SKRect rect = SKRect.Create(P_1 - o__dup101596(vdR, text) - 6f - 30f, P_2 - 1.5f, 30f, 3f);
		ven.Color = SKColors.White.WithAlpha((byte)(28f * P_6));
		P_0.DrawRoundRect(new SKRoundRect(rect, 1.5f), ven);
		ven.Color = P_5.WithAlpha((byte)(255f * P_6));
		P_0.DrawRoundRect(new SKRoundRect(new SKRect(rect.Left, rect.Top, rect.Left + 30f * (float)P_3 / (float)Math.Max(1, P_4), rect.Bottom), 1.5f), ven);
		return o__dup101596(vdR, text) + 6f + 30f;
	}

	private void o__dup101361(SKCanvas P_0, SKRect P_1, IReadOnlyList<Em> P_2, bool P_3, SKColor P_4, float P_5)
	{
		int num = Math.Max(1, (int)((P_1.Height + 2f) / 15f));
		List<Em> list = P_2.Skip(Math.Max(0, P_2.Count - num)).ToList();
		float num2 = P_1.Left + 6f;
		float num3 = P_1.Top + 7.5f;
		float num4 = num3 + (float)(list.Count - 1) * 15f;
		if (list.Count > 1)
		{
			ven.Color = SKColors.White.WithAlpha((byte)(24f * P_5));
			P_0.DrawRect(SKRect.Create(num2 - 0.5f, num3, 1f, num4 - num3), ven);
		}
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			Em em = list[num5];
			bool flag = num5 == list.Count - 1;
			float num6 = num3 + (float)num5 * 15f;
			float num7 = (flag ? 1f : (0.45f + 0.4f * (float)num5 / (float)Math.Max(1, list.Count - 1)));
			ven.Color = v__dup101679(p__dup101821().R(), SKColors.White, 0.05f).WithAlpha((byte)(255f * P_5));
			P_0.DrawCircle(num2, num6, 6.5f, ven);
			float num8 = (((flag & P_3) && !N__dup101798()) ? (0.6f + 0.4f * (0.5f + 0.5f * MathF.Sin((float)vtQ * 5f))) : 1f);
			SKColor sKColor = (flag ? v__dup101679(P_4, SKColors.White, 0.35f).WithAlpha((byte)(255f * P_5 * num8)) : veu.WithAlpha((byte)(176f * num7 * P_5)));
			XM.o__dup101902(P_0, o__dup101351(em.v()), num2, num6, 10f, sKColor);
			vem.Color = (flag ? veu.WithAlpha((byte)(240f * P_5)) : o__dup101429((int)(byte)(192f * num7), P_5));
			string text = ((em.R().Length > 0) ? em.R() : v__dup101633(em.v()));
			o__dup101595(P_0, v__dup101690(text, vAn, P_1.Right - (num2 + 11f)), num2 + 11f, num6 + 4f, SKTextAlign.Left, flag ? vAn : vAn, vem);
		}
		if (P_3 && !N__dup101798())
		{
			Y();
		}
	}

	private void o__dup101362(SKCanvas P_0, SKRect P_1, SKRect P_2, Ey P_3, bool? P_4, string P_5, float P_6)
	{
		bool flag = P_3.E() == AgentState.Waiting;
		List<(LucideIcon, string, IslandHit, bool)> list = new List<(LucideIcon, string, IslandHit, bool)>();
		if (P_4 != false)
		{
			if (!flag)
			{
				list.Add((LucideIcon.Reply, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tc()), IslandHit.AgentReply, true));
			}
			bool flag2 = Eb.v(P_3.v());
			if (flag2)
			{
				AgentState agentState = P_3.E();
				bool flag3 = (((uint)(agentState - 1) <= 1u || agentState == AgentState.Unknown) ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				list.Add((LucideIcon.Square, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Th()), IslandHit.AgentStop, false));
			}
			if (!flag && Eb.o__dup47(P_3.v()) != null)
			{
				list.Add((LucideIcon.SquarePen, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TI()), IslandHit.AgentNew, false));
			}
		}
		if (P_3.X().HasValue)
		{
			if (P_4 == false)
			{
				list.Add((LucideIcon.ExternalLink, (P_5.Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TS(), P_5) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tu()), IslandHit.AgentTerminal, true));
			}
			else
			{
				list.Add((LucideIcon.Terminal, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TK()), IslandHit.AgentTerminal, flag));
			}
		}
		float[] array = list.Select(((LucideIcon Icon, string Label, IslandHit Hit, bool Primary) tuple2) => 32f + o__dup101596(vAn, tuple2.Label) + 12f).ToArray();
		string text = (((P_4 != false) & flag) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TV()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		float num = ((text.Length > 0) ? MathF.Min(o__dup101596(vAn, text), P_2.Width - array.Sum() - 16f) : 0f);
		float num2 = array.Sum() + 8f * (float)Math.Max(0, list.Count - 1) + ((num > 0f) ? (num + 14f) : 0f);
		float num3 = P_2.MidX - num2 / 2f;
		float num4 = P_1.Bottom - 12f - 26f;
		if (num > 0f)
		{
			vem.Color = o__dup101429(128, P_6);
			o__dup101595(P_0, v__dup101690(text, vAn, num), num3, num4 + 13f + 4f, SKTextAlign.Left, vAn, vem);
			num3 += num + 14f;
		}
		float num5 = ((!P_4.HasValue) ? 0.5f : 1f);
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			(LucideIcon, string, IslandHit, bool) tuple = list[num6];
			LucideIcon item = tuple.Item1;
			string item2 = tuple.Item2;
			IslandHit item3 = tuple.Item3;
			bool item4 = tuple.Item4;
			SKRect sKRect = SKRect.Create(num3, num4, array[num6], 26f);
			if (item4)
			{
				ven.Color = veu.WithAlpha((byte)(255f * P_6 * num5));
				P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(13f)), ven);
			}
			else
			{
				o__dup101424(P_0, sKRect, 13f, P_6 * num5);
			}
			SKColor sKColor = (item4 ? veS : veu).WithAlpha((byte)((float)(item4 ? 255 : 230) * P_6 * num5));
			XM.o__dup101902(P_0, item, sKRect.Left + 12f + 7f, sKRect.MidY, 14f, sKColor);
			vem.Color = sKColor;
			o__dup101595(P_0, item2, sKRect.Left + 12f + 14f + 6f, sKRect.MidY + 4f, SKTextAlign.Left, vAn, vem);
			if (P_4.HasValue || item3 == IslandHit.AgentTerminal)
			{
				o__dup101440(item3, sKRect);
			}
			num3 += array[num6] + 8f;
		}
	}

	private static string o__dup101363(En? activity)
	{
		if ((object)activity == null || activity.B())
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		List<string> list = new List<string>();
		int count = activity.v().Count;
		if (count > 0)
		{
			list.Add((count <= 2) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TY(), string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), activity.v())) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ts(), count));
		}
		if (activity.R() > 0)
		{
			list.Add((activity.R() == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ty()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TL(), activity.R()));
		}
		if (activity.Q() > 0)
		{
			list.Add((activity.Q() == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TT()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tr(), activity.Q()));
		}
		if (activity.E() > 0)
		{
			list.Add((activity.E() == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ti()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tq(), activity.E()));
		}
		if (activity.W() > 0)
		{
			list.Add((activity.W() == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tj()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tb(), activity.W()));
		}
		return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a(), list);
	}

	private IReadOnlyList<string> o__dup101364(string P_0, SKFont P_1, float P_2, int P_3)
	{
		(string, SKFont, int, int) key = (P_0, P_1, (int)P_2, P_3);
		if (van.TryGetValue(key, out string[] value))
		{
			return value;
		}
		string[] array = v__dup101634(P_0, P_1, P_2, P_3);
		if (van.Count >= 64)
		{
			van.Clear();
		}
		van[key] = array;
		return array;
	}

	private string[] v__dup101634(string P_0, SKFont P_1, float P_2, int P_3)
	{
		List<string> list = new List<string>();
		string text = P_0.Trim();
		while (text.Length > 0 && list.Count < P_3)
		{
			if (list.Count == P_3 - 1 || o__dup101596(P_1, text) <= P_2)
			{
				list.Add(v__dup101690(text, P_1, P_2));
				break;
			}
			int num = 1;
			int num2 = text.Length;
			while (num < num2)
			{
				int num3 = (num + num2 + 1) / 2;
				if (o__dup101596(P_1, text.Substring(0, num3)) <= P_2)
				{
					num = num3;
				}
				else
				{
					num2 = num3 - 1;
				}
			}
			int num4 = num;
			int num5 = text.LastIndexOf(' ', Math.Min(num4, text.Length - 1));
			if (num5 > num4 / 2)
			{
				num4 = num5;
			}
			if (num4 > 1 && char.IsHighSurrogate(text[num4 - 1]))
			{
				num4--;
			}
			list.Add(text.Substring(0, num4).TrimEnd());
			text = text.Substring(num4).TrimStart();
		}
		return list.ToArray();
	}

	internal static string o__dup101365(TimeSpan P_0)
	{
		if (P_0 < TimeSpan.Zero)
		{
			P_0 = TimeSpan.Zero;
		}
		if (P_0.TotalSeconds < 60.0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)P_0.TotalSeconds);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tn());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (P_0.TotalMinutes < 60.0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((int)P_0.TotalMinutes);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TJ());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler3.AppendFormatted((int)P_0.TotalHours);
		defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tm());
		defaultInterpolatedStringHandler3.AppendFormatted(P_0.Minutes);
		defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TJ());
		return defaultInterpolatedStringHandler3.ToStringAndClear();
	}

	private void E__dup101747(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		XA xA = P_3.t();
		SKPoint? sKPoint = y();
		vaJ = o__dup101366(vaJ, xA.R() ? 0f : xA.W());
		vam = o__dup101366(vam, xA.k());
		if (xA.o() || xA.B() || xA.W() > 0.003f || xA.k() > 0.003f || vaJ > 0.003f || vam > 0.003f)
		{
			Y();
		}
		SKRect sKRect2 = new SKRect(sKRect.Left, sKRect.Top, sKRect.Left + 128f, sKRect.Bottom);
		if (P_3.K())
		{
			o__dup101368(P_0, sKRect2, xA, P_2, P_3, sKPoint);
		}
		else
		{
			o__dup101367(P_0, sKRect2, xA, P_2, sKPoint);
		}
		float num = sKRect2.Right + 14f;
		if (P_3.Y().o() != DevicePickerKind.None)
		{
			o__dup101375(P_0, new SKRect(num, sKRect.Top, sKRect.Right, sKRect.Bottom), P_3.Y(), P_2);
			return;
		}
		SKRect sKRect3 = new SKRect(num, sKRect.Top, sKRect.Right, sKRect.Bottom);
		if (xA.o())
		{
			o__dup101369(P_0, sKRect3, xA, P_2);
		}
		else
		{
			(y, int)? tuple = o__dup101370(P_3.M());
			if (tuple.HasValue)
			{
				var (y2, num2) = tuple.GetValueOrDefault();
				o__dup101371(P_0, sKRect3, y2, num2, P_2, sKPoint);
			}
			else
			{
				vem.Color = veu.WithAlpha((byte)(240f * P_2));
				o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tz()), num, sKRect.Top + 14f, SKTextAlign.Left, vAj, vem);
				vem.Color = o__dup101429(153, P_2);
				o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TG()), vAn, sKRect3.Width), num, sKRect.Top + 31f, SKTextAlign.Left, vAn, vem);
			}
		}
		SKRect sKRect4 = SKRect.Create(num, sKRect.Top + 44f, sKRect3.Width, 27f);
		o__dup101372(P_0, sKRect4, LucideIcon.Headphones, (P_3.V().Length > 0) ? P_3.V() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TP()), vam, vaY, IslandHit.CallOutput, IslandHit.CallTestSound, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qo()), false, P_2, sKPoint);
		SKRect sKRect5 = SKRect.Create(num, sKRect4.Bottom + 6f, sKRect3.Width, 27f);
		o__dup101372(P_0, sKRect5, xA.R() ? LucideIcon.MicOff : LucideIcon.Mic, (P_3.s().Length > 0) ? P_3.s() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rq()), vaJ, vwC, IslandHit.CallInput, IslandHit.CallTestMic, xA.B() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qv()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qo()), xA.B(), P_2, sKPoint);
		float num3 = sKRect.Bottom - 13f;
		o__dup101373(P_0, num, num3, LucideIcon.Camera, P_3.K() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qQ()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qR()), P_3.K() ? new SKColor?(veu) : ((SKColor?)null), IslandHit.CallPreview, P_2, sKPoint);
		if (xA.B())
		{
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qE()), sKRect.Right, num3 + 4f, SKTextAlign.Right, vAn, vem);
		}
	}

	private float o__dup101366(float P_0, float P_1)
	{
		P_1 = Math.Clamp(P_1, 0f, 1f);
		if (N__dup101798())
		{
			return P_1;
		}
		if (!(P_1 > P_0))
		{
			return MathF.Max(P_1, P_0 - vwB * 1.6f);
		}
		return P_0 + (P_1 - P_0) * MathF.Min(1f, vwB * 30f);
	}

	private void o__dup101367(SKCanvas P_0, SKRect P_1, XA P_2, float P_3, SKPoint? P_4)
	{
		SKPoint sKPoint = new SKPoint(P_1.MidX, P_1.Top + 50f);
		SKRect sKRect = SKRect.Create(sKPoint.X - 32f - 6f, sKPoint.Y - 32f - 6f, 76f, 76f);
		float num = o__dup101486(IslandHit.MicToggle, o__dup101484(P_4, sKRect));
		float num2 = v__dup101660(IslandHit.MicToggle, o__dup101485(IslandHit.MicToggle, P_4, sKRect));
		float num3 = MathF.Sqrt(vaJ);
		if (!P_2.R() && num3 > 0.02f)
		{
			for (int num4 = 2; num4 >= 0; num4--)
			{
				float radius = 36f + (float)(num4 + 1) * 6f * num3;
				ven.Color = vwC.WithAlpha((byte)((float)(48 - num4 * 12) * num3 * P_3));
				P_0.DrawCircle(sKPoint, radius, ven);
			}
		}
		float num5 = 32f * (1f + 0.04f * num - 0.06f * num2);
		ven.Color = (P_2.R() ? vaU.WithAlpha((byte)(255f * P_3)) : SKColors.White.WithAlpha((byte)((24f + 16f * num) * P_3)));
		P_0.DrawCircle(sKPoint, num5, ven);
		if (!P_2.R() && num3 > 0.02f)
		{
			vez.StrokeWidth = 2f;
			vez.Color = vwC.WithAlpha((byte)(255f * MathF.Min(1f, num3 * 1.5f) * P_3));
			P_0.DrawCircle(sKPoint, num5 - 1f, vez);
		}
		XM.o__dup101902(P_0, P_2.R() ? LucideIcon.MicOff : LucideIcon.Mic, sKPoint.X, sKPoint.Y, 26f, veu.WithAlpha((byte)(255f * P_3)));
		o__dup101440(IslandHit.MicToggle, sKRect);
		SKColor sKColor2;
		string text2;
		if (!P_2.R())
		{
			if (!(num3 > 0.15f))
			{
				string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qW());
				SKColor sKColor = veu.WithAlpha(192);
				sKColor2 = sKColor;
				text2 = text;
			}
			else
			{
				string text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qk());
				SKColor sKColor = vwC;
				sKColor2 = sKColor;
				text2 = text3;
			}
		}
		else
		{
			string text4 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr());
			SKColor sKColor = vaU;
			sKColor2 = sKColor;
			text2 = text4;
		}
		vem.Color = sKColor2.WithAlpha((byte)((float)(int)sKColor2.Alpha * P_3));
		o__dup101595(P_0, text2, sKPoint.X, P_1.Top + 102f, SKTextAlign.Center, vAn, vem);
		vem.Color = o__dup101429(115, P_3);
		string[] array = R__dup101722(P_2.R() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qX()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qB()), vAn, P_1.Width - 6f, 2);
		for (int num6 = 0; num6 < array.Length; num6++)
		{
			o__dup101595(P_0, array[num6], sKPoint.X, P_1.Top + 116f + (float)num6 * 13f, SKTextAlign.Center, vAn, vem);
		}
	}

	private void o__dup101368(SKCanvas P_0, SKRect P_1, XA P_2, float P_3, XF P_4, SKPoint? P_5)
	{
		float height = MathF.Round(P_1.Width * 9f / 16f);
		SKRect sKRect = SKRect.Create(P_1.Left, P_1.Top + 8f, P_1.Width, height);
		o__dup101376(P_0, sKRect, P_3, P_4, true);
		o__dup101440(IslandHit.CallPreview, sKRect);
		string text = (P_2.R() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qZ()));
		float num = o__dup101596(vAn, text) + 40f;
		o__dup101373(P_0, P_1.MidX - num / 2f, sKRect.Bottom + 24f, P_2.R() ? LucideIcon.MicOff : LucideIcon.Mic, text, P_2.R() ? new SKColor?(vaU) : ((SKColor?)null), IslandHit.MicToggle, P_3, P_5);
	}

	private void o__dup101369(SKCanvas P_0, SKRect P_1, XA P_2, float P_3)
	{
		byte alpha = (byte)(255f * P_3);
		string text = v__dup101635(P_2.v());
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, text, P_1.Left, P_1.Top + 20f, SKTextAlign.Left, vdQ, vem);
		string text2 = (P_2.R() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qN()));
		SKRect rect = SKRect.Create(P_1.Left + o__dup101596(vdQ, text) + 10f, P_1.Top + 6f, o__dup101596(vAn, text2) + 22f, 18f);
		SKColor sKColor = (P_2.R() ? vaU : vwC);
		ven.Color = sKColor.WithAlpha((byte)(46f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(9f)), ven);
		float num = ((P_2.R() || N__dup101798()) ? 1f : (0.55f + 0.45f * MathF.Sin((float)vtQ * 4f)));
		ven.Color = sKColor.WithAlpha((byte)(255f * num * P_3));
		P_0.DrawCircle(rect.Left + 9f, rect.MidY, 3f, ven);
		vem.Color = sKColor.WithAlpha(alpha);
		o__dup101595(P_0, text2, rect.Left + 16f, rect.MidY + 4f, SKTextAlign.Left, vAn, vem);
		float num2 = P_1.Left;
		(bool, LucideIcon, string)[] array = new (bool, LucideIcon, string)[2]
		{
			(P_2.X(), LucideIcon.Camera, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qQ())),
			(P_2.Z(), LucideIcon.Monitor, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ql()))
		};
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			var (flag, lucideIcon, text3) = array[num3];
			if (flag)
			{
				SKRect rect2 = SKRect.Create(num2, P_1.Top + 25f, o__dup101596(vAn, text3) + 26f, 15f);
				ven.Color = vaK.WithAlpha((byte)(38f * P_3));
				P_0.DrawRoundRect(new SKRoundRect(rect2, k__dup101774(7.5f)), ven);
				XM.o__dup101902(P_0, lucideIcon, rect2.Left + 9f, rect2.MidY, 9f, vaK.WithAlpha(alpha));
				vem.Color = vaK.WithAlpha(alpha);
				o__dup101595(P_0, text3, rect2.Left + 17f, rect2.MidY + 3.5f, SKTextAlign.Left, vAn, vem);
				num2 = rect2.Right + 5f;
			}
		}
		string text4;
		if (P_2.Q().Length > 0)
		{
			text4 = P_2.Q();
		}
		else
		{
			text4 = ((P_2.E().Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qC(), P_2.E()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		if (text4.Length > 0 && P_1.Right - num2 > 30f)
		{
			vem.Color = o__dup101429(160, P_3);
			o__dup101595(P_0, v__dup101690(text4, vAn, P_1.Right - num2), num2, P_1.Top + 36f, SKTextAlign.Left, vAn, vem);
		}
	}

	private static (y Meeting, int Index)? o__dup101370(IReadOnlyList<y> P_0)
	{
		DateTimeOffset now = DateTimeOffset.Now;
		for (int num = 0; num < P_0.Count; num++)
		{
			y y2 = P_0[num];
			if (!y2.E() && y2.Q() > now && y2.R() - now < TimeSpan.FromHours(12))
			{
				return (y2, num);
			}
		}
		return null;
	}

	private void o__dup101371(SKCanvas P_0, SKRect P_1, y P_2, int P_3, float P_4, SKPoint? P_5)
	{
		DateTimeOffset now = DateTimeOffset.Now;
		float num = P_1.Right;
		string text = ((P_2.W().Length > 0) ? global::o.q.o(P_2.W()) : null);
		if (P_2.W().Length > 0)
		{
			string text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qM());
			SKRect sKRect = SKRect.Create(num - o__dup101596(vAn, text2) - 34f, P_1.Top + 4f, o__dup101596(vAn, text2) + 34f, 28f);
			float num2 = o__dup101486(IslandHit.CallJoin, o__dup101484(P_5, sKRect));
			float num3 = v__dup101660(IslandHit.CallJoin, o__dup101485(IslandHit.CallJoin, P_5, sKRect));
			P_0.Save();
			float num4 = 1f - 0.06f * num3;
			P_0.Scale(num4, num4, sKRect.MidX, sKRect.MidY);
			ven.Color = v__dup101679(vwC, SKColors.White, 0.12f * num2).WithAlpha((byte)(255f * P_4));
			P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(14f)), ven);
			XM.o__dup101902(P_0, LucideIcon.Video, sKRect.Left + 15f, sKRect.MidY, 13f, veS.WithAlpha((byte)(255f * P_4)));
			vem.Color = veS.WithAlpha((byte)(255f * P_4));
			o__dup101595(P_0, text2, sKRect.Left + 26f, sKRect.MidY + 4f, SKTextAlign.Left, vAn, vem);
			P_0.Restore();
			o__dup101440(IslandHit.CallJoin, sKRect, P_3);
			num = sKRect.Left - 8f;
		}
		vem.Color = veu.WithAlpha((byte)(240f * P_4));
		o__dup101595(P_0, v__dup101690(P_2.v(), vAj, num - P_1.Left), P_1.Left, P_1.Top + 14f, SKTextAlign.Left, vAj, vem);
		bool flag = P_2.R() <= now;
		TimeSpan timeSpan = P_2.R() - now;
		string text3;
		if (flag)
		{
			text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qx());
		}
		else if (timeSpan < TimeSpan.FromMinutes(1L))
		{
			text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qF());
		}
		else
		{
			text3 = ((timeSpan < TimeSpan.FromHours(1)) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qD(), (int)Math.Ceiling(timeSpan.TotalMinutes)) : global::o.K.o__dup110(P_2.R().ToLocalTime()));
		}
		bool flag2 = flag || timeSpan < TimeSpan.FromMinutes(5L);
		XM.o__dup101902(P_0, LucideIcon.Calendar, P_1.Left + 5f, P_1.Top + 27f, 10f, (flag2 ? vwC : veu.WithAlpha(144)).WithAlpha((byte)(255f * P_4)));
		string text4 = ((text == null) ? text3 : (text3 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Td() + text));
		vem.Color = (flag2 ? vwC.WithAlpha((byte)(255f * P_4)) : o__dup101429(153, P_4));
		o__dup101595(P_0, v__dup101690(text4, vAn, num - P_1.Left - 15f), P_1.Left + 15f, P_1.Top + 31f, SKTextAlign.Left, vAn, vem);
	}

	private void o__dup101372(SKCanvas P_0, SKRect P_1, LucideIcon P_2, string P_3, float P_4, SKColor P_5, IslandHit P_6, IslandHit P_7, string P_8, bool P_9, float P_10, SKPoint? P_11)
	{
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(9f));
		float num = o__dup101596(vAn, P_8) + 18f;
		SKRect sKRect = SKRect.Create(P_1.Right - num - 4f, P_1.Top + 4f, num, P_1.Height - 8f);
		float num2 = o__dup101486(P_6, o__dup101484(P_11, P_1) && !o__dup101484(P_11, sKRect));
		ven.Color = SKColors.White.WithAlpha((byte)((16f + 10f * num2) * P_10));
		P_0.DrawRoundRect(rect, ven);
		float num3 = MathF.Sqrt(Math.Clamp(P_4, 0f, 1f));
		if (num3 > 0.01f)
		{
			P_0.Save();
			P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
			ven.Color = P_5.WithAlpha((byte)(42f * P_10));
			P_0.DrawRect(new SKRect(P_1.Left, P_1.Top, P_1.Left + P_1.Width * num3, P_1.Bottom), ven);
			ven.Color = P_5.WithAlpha((byte)(224f * P_10));
			P_0.DrawRect(new SKRect(P_1.Left, P_1.Bottom - 2f, P_1.Left + P_1.Width * num3, P_1.Bottom), ven);
			P_0.Restore();
		}
		o__dup101440(P_6, P_1);
		XM.o__dup101902(P_0, P_2, P_1.Left + 14f, P_1.MidY, 13f, veu.WithAlpha((byte)(200f * P_10)));
		float num4 = sKRect.Left - 22f - (P_1.Left + 27f);
		string text = v__dup101690(P_3, vAn, num4);
		vem.Color = veu.WithAlpha((byte)(236f * P_10));
		o__dup101595(P_0, text, P_1.Left + 27f, P_1.MidY + 4f, SKTextAlign.Left, vAn, vem);
		XM.o__dup101902(P_0, LucideIcon.ChevronDown, P_1.Left + 27f + o__dup101596(vAn, text) + 9f, P_1.MidY + 0.5f, 10f, veu.WithAlpha((byte)((112f + 80f * num2) * P_10)));
		float num5 = o__dup101486(P_7, o__dup101484(P_11, sKRect));
		ven.Color = (P_9 ? P_5.WithAlpha((byte)(230f * P_10)) : SKColors.White.WithAlpha((byte)((20f + 20f * num5) * P_10)));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(sKRect.Height / 2f)), ven);
		vem.Color = (P_9 ? veS : veu).WithAlpha((byte)(240f * P_10));
		o__dup101595(P_0, P_8, sKRect.MidX, sKRect.MidY + 4f, SKTextAlign.Center, vAn, vem);
		o__dup101440(P_7, sKRect);
	}

	private float o__dup101373(SKCanvas P_0, float P_1, float P_2, LucideIcon P_3, string P_4, SKColor? P_5, IslandHit P_6, float P_7, SKPoint? P_8)
	{
		SKRect sKRect = SKRect.Create(P_1, P_2 - 14f, o__dup101596(vAn, P_4) + 40f, 28f);
		float num = o__dup101486(P_6, o__dup101484(P_8, sKRect));
		float num2 = v__dup101660(P_6, o__dup101485(P_6, P_8, sKRect));
		P_0.Save();
		float num3 = 1f - 0.07f * num2;
		P_0.Scale(num3, num3, sKRect.MidX, sKRect.MidY);
		ven.Color = P_5?.WithAlpha((byte)(255f * P_7)) ?? SKColors.White.WithAlpha((byte)((23f + 23f * num) * P_7));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(14f)), ven);
		SKColor sKColor;
		if (P_5.HasValue)
		{
			SKColor valueOrDefault = P_5.GetValueOrDefault();
			if (valueOrDefault == veu)
			{
				sKColor = veS;
				goto IL_0199;
			}
		}
		sKColor = veu;
		goto IL_0199;
		IL_0199:
		SKColor sKColor2 = sKColor;
		XM.o__dup101902(P_0, P_3, sKRect.Left + 17f, sKRect.MidY, 14f, sKColor2.WithAlpha((byte)(255f * P_7)));
		vem.Color = sKColor2.WithAlpha((byte)(255f * P_7));
		o__dup101595(P_0, P_4, sKRect.Left + 30f, sKRect.MidY + 4f, SKTextAlign.Left, vAn, vem);
		P_0.Restore();
		o__dup101440(P_6, sKRect);
		return sKRect.Right;
	}

	private static void o__dup101374(SKCanvas P_0, float P_1, float P_2, SKColor P_3)
	{
		XM.o__dup101902(P_0, LucideIcon.Check, P_1, P_2, 13f, P_3);
	}

	private void o__dup101375(SKCanvas P_0, SKRect P_1, Xd P_2, float P_3)
	{
		byte alpha = (byte)(255f * P_3);
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, (P_2.o() == DevicePickerKind.Output) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qg()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qp()), P_1.Left, P_1.Top + 14f, SKTextAlign.Left, vAn, vem);
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA());
		float num = o__dup101596(vAn, text);
		vem.Color = t().WithAlpha(alpha);
		o__dup101595(P_0, text, P_1.Right, P_1.Top + 14f, SKTextAlign.Right, vAn, vem);
		o__dup101440(IslandHit.DevicePickerClose, SKRect.Create(P_1.Right - num - 8f, P_1.Top, num + 12f, 20f));
		float num2 = P_1.Top + 24f;
		int num3 = Math.Max(1, (int)((P_1.Bottom - num2) / 22f));
		if (P_2.v().Count == 0)
		{
			vem.Color = o__dup101429(255, P_3);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qa()), P_1.Left, num2 + 15f, SKTextAlign.Left, vAn, vem);
			return;
		}
		int num4 = ((P_2.v().Count <= num3) ? 1 : 2);
		List<int> list = Enumerable.Range(0, Math.Min(P_2.v().Count, num3 * num4)).ToList();
		int num5 = P_2.v().ToList().FindIndex((ko ko3) => ko3.Q());
		if (num5 >= 0 && !list.Contains(num5))
		{
			list[list.Count - 1] = num5;
		}
		float num6 = (P_1.Width - (float)(num4 - 1) * 6f) / (float)num4;
		for (int num7 = 0; num7 < list.Count; num7++)
		{
			int num8 = list[num7];
			ko ko2 = P_2.v()[num8];
			SKRect sKRect = SKRect.Create(P_1.Left + (float)(num7 / num3) * (num6 + 6f), num2 + (float)(num7 % num3) * 22f, num6, 20f);
			ven.Color = vAM.WithAlpha((byte)((float)(ko2.Q() ? 46 : 20) * P_3));
			P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(8f)), ven);
			if (ko2.Q())
			{
				o__dup101374(P_0, sKRect.Left + 11f, sKRect.MidY, t().WithAlpha(alpha));
			}
			vem.Color = (ko2.Q() ? veu.WithAlpha(alpha) : o__dup101429(255, P_3));
			string text2 = ((ko2.E().Length > 0) ? ko2.E() : ko2.R());
			o__dup101595(P_0, v__dup101690(text2, vAn, sKRect.Width - 30f), sKRect.Left + 22f, sKRect.MidY + 4f, SKTextAlign.Left, vAn, vem);
			o__dup101440(IslandHit.DevicePick, sKRect, num8);
		}
	}

	private void o__dup101376(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, bool P_4)
	{
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(12f));
		ven.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(20f * P_2));
		P_0.DrawRoundRect(rect, ven);
		SKImage sKImage = (P_4 ? o__dup101343(P_3.QUZ) : o__dup101343((kl?)null));
		if (sKImage == null)
		{
			SKRect sKRect = P_1;
			string text = (P_4 ? (P_3.S() switch
			{
				CameraState.Denied => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qt()), 
				CameraState.NoCamera => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qw()), 
				CameraState.Failed => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qf()), 
				_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qA()), 
			}) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qe()));
			o__dup101342(P_0, sKRect, P_2, text);
			return;
		}
		P_0.Save();
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		float num = Math.Max(P_1.Width / (float)sKImage.Width, P_1.Height / (float)sKImage.Height);
		float num2 = (float)sKImage.Width * num;
		float num3 = (float)sKImage.Height * num;
		SKRect dest = SKRect.Create(P_1.MidX - num2 / 2f, P_1.MidY - num3 / 2f, num2, num3);
		P_0.Translate(dest.MidX, dest.MidY);
		P_0.Scale(-1f, 1f);
		P_0.Translate(0f - dest.MidX, 0f - dest.MidY);
		ven.Color = veu.WithAlpha((byte)(255f * P_2));
		P_0.DrawImage(sKImage, dest, veb, ven);
		P_0.Restore();
		ven.Color = veu;
	}

	private static string v__dup101635(TimeSpan P_0)
	{
		if (!(P_0.TotalHours >= 1.0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Minutes);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Seconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler2.AppendFormatted((int)P_0.TotalHours);
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0.Minutes, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd());
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0.Seconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	[SpecialName]
	[CompilerGenerated]
	public float E__dup101748()
	{
		return veQ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101377(float P_0)
	{
		veQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float W__dup101762()
	{
		return veE;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup101636(float P_0)
	{
		veE = P_0;
	}

	private static string o__dup101378(CaptureKind P_0)
	{
		return P_0 switch
		{
			CaptureKind.Screenshot => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wJ()), 
			CaptureKind.Snip => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qO()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qH()), 
		};
	}

	private void o__dup101379(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, XQ P_4, CaptureKind P_5)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		IReadOnlyList<QX> readOnlyList = P_3.U().QUe?.Invoke(P_5) ?? Array.Empty<QX>();
		o__dup101380(P_0, sKRect, P_5, P_4.vQ(), P_2);
		SKRect sKRect2 = new SKRect(sKRect.Left, sKRect.Top + 24f + 6f, sKRect.Right, sKRect.Bottom - 38f);
		if (readOnlyList.Count == 0)
		{
			o__dup101381(P_0, sKRect2, P_5, P_2);
		}
		else if (P_4.vQ())
		{
			v__dup101637(P_0, P_1, sKRect2, readOnlyList, P_3, P_4, P_2);
		}
		else
		{
			o__dup101382(P_0, P_1, sKRect2, readOnlyList, P_3, P_4, P_2);
		}
		o__dup101386(P_0, sKRect, P_5, readOnlyList.Count, P_4, P_3.U(), P_2);
	}

	private void o__dup101380(SKCanvas P_0, SKRect P_1, CaptureKind P_2, bool P_3, float P_4)
	{
		float num = P_1.Top + 12f;
		XM.o__dup101902(P_0, LucideIcon.ChevronLeft, P_1.Left + 7f, num, 16f, veu.WithAlpha((byte)(204f * P_4)));
		o__dup101440(IslandHit.CaptureBack, SKRect.Create(P_1.Left - 6f, P_1.Top - 2f, 30f, 28f));
		XM.o__dup101902(P_0, P_3 ? LucideIcon.GalleryHorizontal : LucideIcon.LayoutGrid, P_1.Right - 9f, num, 15f, veu.WithAlpha((byte)(204f * P_4)));
		o__dup101440(IslandHit.CaptureGridToggle, SKRect.Create(P_1.Right - 24f, P_1.Top - 2f, 30f, 28f));
		CaptureKind[] array = new CaptureKind[3]
		{
			CaptureKind.Screenshot,
			CaptureKind.Snip,
			CaptureKind.Recording
		};
		float[] array2 = array.Select((CaptureKind captureKind) => o__dup101596(vAn, o__dup101378(captureKind)) + 20f).ToArray();
		float num2 = P_1.MidX - (array2.Sum() + 4f * (float)(array.Length - 1)) / 2f;
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			SKRect sKRect = SKRect.Create(num2, num - 11f, array2[num3], 22f);
			bool flag = array[num3] == P_2;
			if (flag)
			{
				ven.Color = veu.WithAlpha((byte)(31f * P_4));
				P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(11f)), ven);
			}
			vem.Color = (flag ? veu.WithAlpha((byte)(242f * P_4)) : o__dup101429(140, P_4));
			o__dup101595(P_0, o__dup101378(array[num3]), sKRect.MidX, num + 4f, SKTextAlign.Center, vAn, vem);
			o__dup101440(IslandHit.CaptureTab, sKRect, (int)array[num3]);
			num2 += array2[num3] + 4f;
		}
	}

	private void o__dup101381(SKCanvas P_0, SKRect P_1, CaptureKind P_2, float P_3)
	{
		XM.o__dup101902(P_0, P_2 switch
		{
			CaptureKind.Screenshot => LucideIcon.Camera, 
			CaptureKind.Snip => LucideIcon.Scissors, 
			_ => LucideIcon.Video, 
		}, P_1.MidX, P_1.MidY - 22f, 24f, veu.WithAlpha((byte)(128f * P_3)));
		vem.Color = veu.WithAlpha((byte)(204f * P_3));
		o__dup101595(P_0, P_2 switch
		{
			CaptureKind.Screenshot => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qU()), 
			CaptureKind.Snip => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qc()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qh()), 
		}, P_1.MidX, P_1.MidY + 10f, SKTextAlign.Center, vAb, vem);
		vem.Color = o__dup101429(153, P_3);
		o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qI()), P_1.MidX, P_1.MidY + 28f, SKTextAlign.Center, vAj, vem);
	}

	private void o__dup101382(SKCanvas P_0, SKRect P_1, SKRect P_2, IReadOnlyList<QX> P_3, XF P_4, XQ P_5, float P_6)
	{
		float num = P_5.vW();
		float num2 = MathF.Min(212f, P_2.Width * 0.58f);
		float num3 = MathF.Min(num2 * 9f / 16f, P_2.Height - 6f);
		if (num3 < 12f)
		{
			return;
		}
		num2 = num3 * 16f / 9f;
		float num4 = num2 * 1.7f;
		P_0.Save();
		P_0.ClipRect(new SKRect(P_1.Left + 6f, P_2.Top - 4f, P_1.Right - 6f, P_2.Bottom + 4f));
		foreach (int item in Ql.o__dup310(P_3.Count, num))
		{
			QN qN = Ql.o__dup309((float)item - num);
			if (!(qN.Q() <= 0.01f))
			{
				float num5 = P_2.MidX + qN.o() * num2;
				float midY = P_2.MidY;
				float num6 = qN.R() * 50f * MathF.PI / 180f;
				bool flag = item == P_5.vk();
				P_0.Save();
				P_0.Translate(num5, midY);
				P_0.Concat(new SKMatrix(MathF.Cos(num6), 0f, 0f, 0f, 1f, 0f, MathF.Sin(num6) / num4, 0f, 1f));
				P_0.Scale(qN.v());
				SKRect sKRect = SKRect.Create((0f - num2) / 2f, (0f - num3) / 2f, num2, num3);
				o__dup101384(P_0, sKRect, P_3[item], P_4, P_6 * qN.Q(), flag && P_5.vE() == item, true);
				P_0.Restore();
				float num7 = num2 * qN.v() * MathF.Max(MathF.Cos(num6), 0.45f) / 2f;
				SKRect sKRect2 = new SKRect(num5 - num7, midY - num3 * qN.v() / 2f, num5 + num7, midY + num3 * qN.v() / 2f);
				o__dup101440(IslandHit.CaptureCard, sKRect2, item);
				if (flag && P_5.vE() == item)
				{
					v__dup101639(new SKRect(num5 - num2 / 2f, midY - num3 / 2f, num5 + num2 / 2f, midY + num3 / 2f), true);
				}
			}
		}
		P_0.Restore();
		int num8 = Math.Clamp(P_5.vk(), 0, P_3.Count - 1);
		if (num8 > 0)
		{
			o__dup101383(P_0, new SKPoint(P_2.Left + 14f, P_2.MidY), LucideIcon.ChevronLeft, IslandHit.CapturePrevious, P_6);
		}
		if (num8 < P_3.Count - 1)
		{
			o__dup101383(P_0, new SKPoint(P_2.Right - 14f, P_2.MidY), LucideIcon.ChevronRight, IslandHit.CaptureNext, P_6);
		}
	}

	private void o__dup101383(SKCanvas P_0, SKPoint P_1, LucideIcon P_2, IslandHit P_3, float P_4)
	{
		ven.Color = SKColors.Black.WithAlpha((byte)(166f * P_4));
		P_0.DrawCircle(P_1, 14f, ven);
		vez.StrokeWidth = 1f;
		vez.Color = veu.WithAlpha((byte)(51f * P_4));
		P_0.DrawCircle(P_1, 14f, vez);
		XM.o__dup101902(P_0, P_2, P_1.X, P_1.Y, 16f, veu.WithAlpha((byte)(242f * P_4)));
		o__dup101440(P_3, SKRect.Create(P_1.X - 14f - 4f, P_1.Y - 14f - 4f, 36f, 36f));
	}

	private void v__dup101637(SKCanvas P_0, SKRect P_1, SKRect P_2, IReadOnlyList<QX> P_3, XF P_4, XQ P_5, float P_6)
	{
		float num = (P_2.Width - 18f) / 4f;
		float num2 = num * 9f / 16f;
		int num3 = (P_3.Count + 4 - 1) / 4;
		v__dup101636(num2 + 6f);
		o__dup101377(MathF.Max(0f, (float)num3 * W__dup101762() - 6f - P_2.Height));
		float num4 = P_5.vB();
		P_0.Save();
		P_0.ClipRect(P_2);
		for (int num5 = 0; num5 < P_3.Count; num5++)
		{
			float num6 = P_2.Top + (float)(num5 / 4) * W__dup101762() - num4;
			if (!(num6 > P_2.Bottom) && !(num6 + num2 < P_2.Top))
			{
				SKRect sKRect = SKRect.Create(P_2.Left + (float)(num5 % 4) * (num + 6f), num6, num, num2);
				bool flag = P_5.vE() == num5;
				o__dup101384(P_0, sKRect, P_3[num5], P_4, P_6, flag, false);
				SKRect sKRect2 = SKRect.Intersect(sKRect, P_2);
				if (!sKRect2.IsEmpty)
				{
					o__dup101440(IslandHit.CaptureCard, sKRect2, num5);
				}
				if (flag && sKRect.Top >= P_2.Top - 1f && sKRect.Bottom <= P_2.Bottom + 1f)
				{
					v__dup101639(sKRect, false);
				}
			}
		}
		P_0.Restore();
		if (E__dup101748() > 0f)
		{
			float height = P_2.Height;
			float num7 = MathF.Max(18f, height * P_2.Height / (P_2.Height + E__dup101748()));
			float num8 = P_2.Top + (height - num7) * (Math.Clamp(num4, 0f, E__dup101748()) / E__dup101748());
			ven.Color = veu.WithAlpha((byte)(64f * P_6));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(P_1.Right - 7f, num8, 2f, num7), 1f), ven);
			if (P_5.vX() > 0.5f)
			{
				o__dup101383(P_0, new SKPoint(P_2.MidX, P_2.Top + 15f), LucideIcon.ChevronUp, IslandHit.CapturePrevious, P_6);
			}
			if (P_5.vX() < E__dup101748() - 0.5f)
			{
				o__dup101383(P_0, new SKPoint(P_2.MidX, P_2.Bottom - 15f), LucideIcon.ChevronDown, IslandHit.CaptureNext, P_6);
			}
		}
	}

	private void o__dup101384(SKCanvas P_0, SKRect P_1, QX P_2, XF P_3, float P_4, bool P_5, bool P_6)
	{
		float num = (P_6 ? 12f : 7f);
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(num));
		P_0.Save();
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		SKImage sKImage = P_3.U().QUt?.Invoke(P_2.v());
		if (sKImage != null)
		{
			float num2 = MathF.Max(P_1.Width / (float)sKImage.Width, P_1.Height / (float)sKImage.Height);
			float num3 = P_1.Width / num2;
			float num4 = P_1.Height / num2;
			SKRect source = SKRect.Create(((float)sKImage.Width - num3) / 2f, ((float)sKImage.Height - num4) / 2f, num3, num4);
			using SKPaint paint = new SKPaint
			{
				IsAntialias = true,
				Color = SKColors.White.WithAlpha((byte)(255f * P_4))
			};
			P_0.DrawImage(sKImage, source, P_1, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), paint);
		}
		else
		{
			ven.Color = veu.WithAlpha((byte)(20f * P_4));
			P_0.DrawRect(P_1, ven);
			XM.o__dup101902(P_0, P_2.E() ? LucideIcon.Video : LucideIcon.Image, P_1.MidX, P_1.MidY, P_6 ? 22f : 14f, veu.WithAlpha((byte)(96f * P_4)));
		}
		if (P_2.E() && !P_5)
		{
			float num5 = (P_6 ? 15f : 9f);
			ven.Color = SKColors.Black.WithAlpha((byte)(140f * P_4));
			P_0.DrawCircle(P_1.MidX, P_1.MidY, num5, ven);
			XM.o__dup101902(P_0, LucideIcon.Play, P_1.MidX + num5 * 0.08f, P_1.MidY, num5 * 0.95f, veu.WithAlpha((byte)(242f * P_4)));
		}
		if (P_5)
		{
			ven.Color = SKColors.Black.WithAlpha((byte)(158f * P_4));
			P_0.DrawRect(P_1, ven);
			v__dup101638(P_0, P_1, P_6, P_4);
		}
		P_0.Restore();
		vez.StrokeWidth = 1f;
		vez.Color = veu.WithAlpha((byte)((float)(P_5 ? 153 : 38) * P_4));
		P_0.DrawRoundRect(rect, vez);
	}

	private static IEnumerable<SKRect> o__dup101385(SKRect P_0, bool P_1)
	{
		SKSize sKSize = (P_1 ? new SKSize(58f, 44f) : new SKSize(MathF.Min(24f, (P_0.Width - 8f) / 3f), MathF.Min(24f, P_0.Height - 6f)));
		float num = (P_1 ? 6f : 3f);
		float num2 = P_0.MidX - (sKSize.Width * 3f + num * 2f) / 2f;
		for (int num3 = 0; num3 < 3; num3++)
		{
			yield return SKRect.Create(num2 + (float)num3 * (sKSize.Width + num), P_0.MidY - sKSize.Height / 2f, sKSize.Width, sKSize.Height);
		}
	}

	private void v__dup101638(SKCanvas P_0, SKRect P_1, bool P_2, float P_3)
	{
		int num = 0;
		foreach (SKRect item in o__dup101385(P_1, P_2))
		{
			var (lucideIcon, text, _) = veW[num++];
			ven.Color = veu.WithAlpha((byte)(36f * P_3));
			P_0.DrawRoundRect(new SKRoundRect(item, k__dup101774(P_2 ? 10f : (item.Height / 2f))), ven);
			SKColor sKColor = veu.WithAlpha((byte)(242f * P_3));
			if (P_2)
			{
				XM.o__dup101902(P_0, lucideIcon, item.MidX, item.Top + 16f, 15f, sKColor);
				vem.Color = sKColor;
				o__dup101595(P_0, Zm.v__dup100570(text), item.MidX, item.Bottom - 8f, SKTextAlign.Center, vAn, vem);
			}
			else
			{
				XM.o__dup101902(P_0, lucideIcon, item.MidX, item.MidY, 12f, sKColor);
			}
		}
	}

	private void v__dup101639(SKRect P_0, bool P_1)
	{
		int num = 0;
		foreach (SKRect item in o__dup101385(P_0, P_1))
		{
			o__dup101440(veW[num++].Hit, item);
		}
	}

	private void o__dup101386(SKCanvas P_0, SKRect P_1, CaptureKind P_2, int P_3, XQ P_4, Xt P_5, float P_6)
	{
		float num = P_1.Bottom - 19f + 6f;
		if (P_3 > 0)
		{
			vem.Color = o__dup101429(128, P_6);
			string text;
			if (!P_4.vQ())
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted(Math.Clamp(P_4.vk(), 0, P_3 - 1) + 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qu());
				defaultInterpolatedStringHandler.AppendFormatted(P_3);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text = P_3.ToString();
			}
			string text2 = text;
			o__dup101595(P_0, text2, P_1.Left, num + 4f, SKTextAlign.Left, vdR, vem);
		}
		XM.o__dup101902(P_0, LucideIcon.Folder, P_1.Right - 9f, num, 15f, veu.WithAlpha((byte)(179f * P_6)));
		o__dup101440(IslandHit.CaptureFolder, SKRect.Create(P_1.Right - 24f, num - 13f, 30f, 26f), -1);
		bool flag = P_2 == CaptureKind.Recording && P_5.v();
		(LucideIcon, string) tuple = P_2 switch
		{
			CaptureKind.Screenshot => (LucideIcon.Camera, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qS())), 
			CaptureKind.Snip => (LucideIcon.Scissors, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qK())), 
			_ => (LucideIcon.Record, flag ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qs()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qV())), 
		};
		LucideIcon item = tuple.Item1;
		string item2 = tuple.Item2;
		bool num2 = P_2 != CaptureKind.Recording || P_5.R();
		float num3 = 35f + o__dup101596(vAn, item2) + 16f;
		SKRect sKRect = SKRect.Create(P_1.MidX - num3 / 2f, num - 14f, num3, 28f);
		float num4 = (num2 ? 1f : 0.4f);
		ven.Color = (flag ? vaU : veu).WithAlpha((byte)(255f * P_6 * num4));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(14f)), ven);
		SKColor sKColor = (flag ? veu : veS).WithAlpha((byte)(255f * P_6 * num4));
		float num5 = sKRect.Left + 14f + 7f;
		if (P_2 == CaptureKind.Recording)
		{
			ven.Color = (flag ? veu : vaU).WithAlpha((byte)(255f * P_6 * num4));
			if (flag)
			{
				P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num5 - 4.5f, num - 4.5f, 9f, 9f), 2f), ven);
			}
			else
			{
				P_0.DrawCircle(num5, num, 5f, ven);
			}
		}
		else
		{
			XM.o__dup101902(P_0, item, num5, num, 14f, sKColor);
		}
		vem.Color = sKColor;
		o__dup101595(P_0, item2, num5 + 7f + 7f, num + 4f, SKTextAlign.Left, vAn, vem);
		if (num2)
		{
			o__dup101440(IslandHit.CaptureTake, sKRect);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k__dup101771()
	{
		return vek;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101640(bool P_0)
	{
		vek = P_0;
	}

	private void W__dup101763(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		Xg xg = P_3.L();
		SKPoint? sKPoint = y();
		IReadOnlyList<string> readOnlyList2;
		if (xg.o())
		{
			if (xg.R().Count <= 0)
			{
				IReadOnlyList<string> readOnlyList = new _003C_003Ez__ReadOnlySingleElementList<string>(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qY()));
				readOnlyList2 = readOnlyList;
			}
			else
			{
				readOnlyList2 = xg.R();
			}
		}
		else
		{
			IReadOnlyList<string> readOnlyList = new _003C_003Ez__ReadOnlySingleElementList<string>(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qL()));
			readOnlyList2 = readOnlyList;
		}
		IReadOnlyList<string> readOnlyList3 = readOnlyList2;
		SKRect rect = new SKRect(sKRect.Left, sKRect.Top, sKRect.Right, sKRect.Bottom - 40f);
		ven.Color = SKColors.White.WithAlpha((byte)(16f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(16f)), ven);
		SKPoint sKPoint2 = new SKPoint(rect.Left + 28f, rect.MidY);
		if (xg.o())
		{
			float num = (N__dup101798() ? 0.5f : ((float)(vtQ % 1.6 / 1.6)));
			ven.Color = vaU.WithAlpha((byte)(96f * (1f - num) * P_2));
			P_0.DrawCircle(sKPoint2, 9f + 9f * num, ven);
			ven.Color = vaU.WithAlpha((byte)(255f * P_2));
			P_0.DrawCircle(sKPoint2, 8f, ven);
			if (!N__dup101798())
			{
				Y();
			}
		}
		else
		{
			vez.StrokeWidth = 1.5f;
			vez.Color = veu.WithAlpha((byte)(85f * P_2));
			P_0.DrawCircle(sKPoint2, 8f, vez);
		}
		float num2 = rect.Left + 50f;
		float num3 = rect.MidY - (float)(Math.Min(readOnlyList3.Count, 3) - 1) * 8.5f + 4f;
		for (int num4 = 0; num4 < Math.Min(readOnlyList3.Count, 3); num4++)
		{
			vem.Color = ((num4 == 0) ? veu.WithAlpha((byte)(240f * P_2)) : o__dup101429(153, P_2));
			o__dup101595(P_0, v__dup101690(readOnlyList3[num4], (num4 == 0) ? vAj : vAn, rect.Right - 12f - num2), num2, num3, SKTextAlign.Left, (num4 == 0) ? vAj : vAn, vem);
			num3 += 17f;
		}
		float num5 = sKRect.Bottom - 14f;
		float num6 = sKRect.Left;
		if (xg.o())
		{
			num6 = o__dup101583(P_0, num6, num5, xg.v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qr()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qy()), LucideIcon.Message, !xg.v(), IslandHit.ChatShow, P_2, sKPoint) + 6f;
		}
		o__dup101583(P_0, num6, num5, xg.o() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Th()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XH()), xg.o() ? LucideIcon.Square : LucideIcon.Play, !xg.o(), IslandHit.ChatStop, P_2, sKPoint);
	}

	private void v__dup101641(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = ((N__dup101798() || ((int)vtQ & 1) == 0) ? 1f : 0.45f);
		ven.Color = vaU.WithAlpha((byte)(255f * P_4 * num));
		P_0.DrawCircle(P_1 + P_3 * 0.5f, P_2 - P_3 * 0.42f, 3.2f, ven);
	}

	[SpecialName]
	[CompilerGenerated]
	public int B__dup101780()
	{
		return vep;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R__dup101700(int P_0)
	{
		vep = P_0;
	}

	private Qf o__dup101387(kw P_0)
	{
		(long, int) key = (P_0.Q().UtcTicks, P_0.v().Length);
		if (vAY.TryGetValue(key, out var value))
		{
			return value;
		}
		value = Qf.v__dup256((P_0.v().Length > 4000) ? P_0.v().Substring(0, 4000) : P_0.v());
		if (vAY.Count > 256)
		{
			vAY.Clear();
		}
		vAY[key] = value;
		return value;
	}

	private static (SKColor Tint, LucideIcon Icon, string Word) o__dup101388(Qf P_0)
	{
		return P_0.o__dup249() switch
		{
			ClipType.Link => (Tint: new SKColor(90, 200, 250), Icon: LucideIcon.Globe, Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qT())), 
			ClipType.Colour => (Tint: new SKColor(byte.MaxValue, 55, 95), Icon: LucideIcon.Palette, Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wa())), 
			ClipType.Path => (Tint: new SKColor(byte.MaxValue, 196, 61), Icon: LucideIcon.Folder, Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gq())), 
			ClipType.Code => (Tint: new SKColor(218, 143, byte.MaxValue), Icon: LucideIcon.Terminal, Word: (P_0.v__dup255() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qq()) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qb()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qi())), 
			_ => (Tint: new SKColor(201, 198, 190), Icon: LucideIcon.Type, Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft())), 
		};
	}

	private o v__dup101642(kw P_0)
	{
		return veg.GetValue(P_0, (kw kw2) => new o(kw2.v().Trim()));
	}

	private string o__dup101389(Qt P_0)
	{
		return vea.GetValue(P_0, (Qt qt) => qt.R().Trim());
	}

	private bool o__dup101390(ClipFilter P_0, kw P_1)
	{
		return Qw.o__dup527(P_0, (!P_1.N() && !P_1.l()) ? o__dup101387(P_1).o__dup249() : ClipType.Text, P_1.N(), P_1.QOP, P_1.E());
	}

	private void k__dup101772(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKPoint? sKPoint = y();
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f - 2f, P_1.Right - 16f, P_1.Bottom - 12f);
		IReadOnlyList<kw> readOnlyList = P_3.R();
		IReadOnlyList<Qt> readOnlyList2 = P_3.QUl ?? Array.Empty<Qt>();
		ClipFilter clipFilter = P_3.q();
		float num = sKRect.Top + 11f;
		int num2;
		float num3;
		if (clipFilter == ClipFilter.All)
		{
			num2 = ((readOnlyList.Count > 0) ? 1 : 0);
			if (num2 != 0)
			{
				num3 = o__dup101596(vAn, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TQ())) + 24f;
				goto IL_00f3;
			}
		}
		else
		{
			num2 = 0;
		}
		num3 = 0f;
		goto IL_00f3;
		IL_00f3:
		float num4 = num3;
		float num5 = sKRect.Right - 28f;
		o__dup101391(P_0, sKRect.Left, num5 - num4, num, readOnlyList, clipFilter, P_2, sKPoint);
		if (num2 != 0)
		{
			o__dup101396(P_0, num5, num, P_2, sKPoint);
		}
		v__dup101646(P_0, sKRect.Right, num, P_2, sKPoint);
		SKRect sKRect2 = new SKRect(sKRect.Left, sKRect.Top + 22f + 8f, sKRect.Right, sKRect.Bottom);
		if (clipFilter != vex)
		{
			vex = clipFilter;
			vAT = float.NaN;
		}
		veM.Clear();
		if (clipFilter == ClipFilter.Snippets)
		{
			for (int num6 = 0; num6 < readOnlyList2.Count; num6++)
			{
				if (!string.IsNullOrWhiteSpace(readOnlyList2[num6].R()))
				{
					veM.Add(num6);
				}
			}
		}
		else
		{
			for (int num7 = 0; num7 < readOnlyList.Count; num7++)
			{
				if (o__dup101390(clipFilter, readOnlyList[num7]))
				{
					veM.Add(num7);
				}
			}
		}
		R__dup101700(veM.Count);
		if (veM.Count == 0)
		{
			o__dup101397(P_0, sKRect2, clipFilter, readOnlyList.Count == 0, P_2);
			return;
		}
		if (X__dup101787())
		{
			o__dup101410(P_0, sKRect2, P_3, readOnlyList, readOnlyList2, clipFilter, P_2, sKPoint);
			return;
		}
		float num8 = 122f;
		B__dup101785(Math.Max(1, (int)((sKRect2.Width + 10f) / num8)));
		float num9 = Math.Clamp(P_3.Q(), 0f, Math.Max(0, veM.Count - vZ()));
		float num10 = o__dup101567(ref vAT, num9 * num8);
		bool flag = (float)veM.Count * num8 - 10f - num10 > sKRect2.Width + 1f;
		SKRect sKRect3 = new SKRect(sKRect2.Left - 4f, sKRect2.Top - 6f, sKRect2.Right + 4f, sKRect2.Bottom + 2f);
		P_0.Save();
		P_0.ClipRect(sKRect3);
		P_0.SaveLayer(sKRect3, null);
		for (int num11 = 0; num11 < veM.Count; num11++)
		{
			float num12 = sKRect2.Left + (float)num11 * num8 - num10;
			if (num12 > sKRect2.Right || num12 + 112f < sKRect2.Left)
			{
				continue;
			}
			SKRect sKRect4 = SKRect.Create(num12, sKRect2.Top, 112f, sKRect2.Height);
			int num13 = veM[num11];
			if (clipFilter == ClipFilter.Snippets)
			{
				o__dup101402(P_0, sKRect4, readOnlyList2[num13], num13, P_2, sKPoint, readOnlyList2[num13].R() == P_3.QUX);
				continue;
			}
			kw Rns = readOnlyList[num13];
			o__dup101400(P_0, sKRect4, Rns, num13, P_2, sKPoint, P_3.QUN, Rns.v() == P_3.QUB, Rns.v() == P_3.QUX, !Rns.N() && !Rns.l() && readOnlyList2.Any((Qt qt) => qt.R() == Rns.v()));
		}
		v__dup101684(P_0, sKRect3, num10 > 1f, flag);
		P_0.Restore();
		P_0.Restore();
		o__dup101568(P_0, sKRect2, num10 > 1f, flag, P_2, sKPoint);
	}

	private void o__dup101391(SKCanvas P_0, float P_1, float P_2, float P_3, IReadOnlyList<kw> P_4, ClipFilter P_5, float P_6, SKPoint? P_7)
	{
		o__dup101392(P_4);
		float num = 0f;
		int num2 = 0;
		for (int num3 = 0; num3 < veD.Length; num3++)
		{
			if (o__dup101393(Qw.NB[num3], num3, P_5))
			{
				num += o__dup101596(vAn, o__dup101394(Qw.NB[num3])) + 18f;
				num2++;
			}
		}
		bool flag = num + (float)(num2 - 1) * 4f > P_2 - P_1;
		float num4 = P_1;
		for (int num5 = 0; num5 < veD.Length; num5++)
		{
			ClipFilter clipFilter = Qw.NB[num5];
			if (o__dup101393(clipFilter, num5, P_5))
			{
				bool flag2 = clipFilter == P_5;
				float num6 = o__dup101596(vAn, o__dup101394(clipFilter));
				float num7;
				if (flag)
				{
					num7 = (flag2 ? (num6 + 18f + 13f) : 26f);
				}
				else
				{
					num7 = num6 + 18f;
				}
				o__dup101395(P_0, SKRect.Create(num4, P_3 - 11f, num7, 22f), clipFilter, !flag | flag2, flag & flag2, flag2, P_6, P_7);
				num4 += num7 + 4f;
			}
		}
	}

	private void o__dup101392(IReadOnlyList<kw> P_0)
	{
		bool flag = P_0.Count == vee.Length;
		int num = 0;
		while (flag && num < P_0.Count)
		{
			flag = (object)P_0[num] == vee[num];
			num++;
		}
		if (flag)
		{
			return;
		}
		Array.Clear(veD);
		foreach (kw item in P_0)
		{
			for (int num2 = 0; num2 < veD.Length; num2++)
			{
				ClipFilter clipFilter = Qw.NB[num2];
				bool flag2 = ((clipFilter == ClipFilter.All || clipFilter == ClipFilter.Snippets) ? true : false);
				if (!flag2 && o__dup101390(Qw.NB[num2], item))
				{
					veD[num2]++;
				}
			}
		}
		vee = P_0.ToArray();
	}

	private bool o__dup101393(ClipFilter P_0, int P_1, ClipFilter P_2)
	{
		bool flag = ((P_0 == ClipFilter.All || P_0 == ClipFilter.Snippets) ? true : false);
		if (!flag && P_0 != P_2)
		{
			return veD[P_1] > 0;
		}
		return true;
	}

	private static string o__dup101394(ClipFilter P_0)
	{
		return P_0 switch
		{
			ClipFilter.All => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qj()), 
			ClipFilter.Text => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ft()), 
			ClipFilter.Links => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qn()), 
			ClipFilter.Images => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qJ()), 
			ClipFilter.Files => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qm()), 
			ClipFilter.Pinned => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fe()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pv()), 
		};
	}

	private static LucideIcon v__dup101643(ClipFilter P_0)
	{
		return P_0 switch
		{
			ClipFilter.All => LucideIcon.Clipboard, 
			ClipFilter.Text => LucideIcon.Type, 
			ClipFilter.Links => LucideIcon.Globe, 
			ClipFilter.Images => LucideIcon.Image, 
			ClipFilter.Files => LucideIcon.Folder, 
			ClipFilter.Pinned => LucideIcon.Pin, 
			_ => LucideIcon.Bookmark, 
		};
	}

	private void o__dup101395(SKCanvas P_0, SKRect P_1, ClipFilter P_2, bool P_3, bool P_4, bool P_5, float P_6, SKPoint? P_7)
	{
		float num = o__dup101486(IslandHit.ClipboardFilter, o__dup101484(P_7, P_1), (int)P_2);
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(P_1.Height / 2f));
		ven.Color = (P_5 ? veu.WithAlpha((byte)(238f * P_6)) : SKColors.White.WithAlpha((byte)((14f + 20f * num) * P_6)));
		P_0.DrawRoundRect(rect, ven);
		SKColor sKColor = (P_5 ? veS.WithAlpha((byte)(255f * P_6)) : veu.WithAlpha((byte)((168f + 80f * num) * P_6)));
		if (!P_3)
		{
			XM.o__dup101902(P_0, v__dup101643(P_2), P_1.MidX, P_1.MidY, 12f, sKColor);
		}
		else
		{
			if (P_4)
			{
				XM.o__dup101902(P_0, v__dup101643(P_2), P_1.Left + 14f, P_1.MidY, 11f, sKColor);
			}
			vem.Color = sKColor;
			o__dup101595(P_0, o__dup101394(P_2), P_4 ? (P_1.Left + 22f) : (P_1.Left + 9f), P_1.MidY + 4f, SKTextAlign.Left, vAn, vem);
		}
		o__dup101440(IslandHit.ClipboardFilter, P_1, (int)P_2);
	}

	private void o__dup101396(SKCanvas P_0, float P_1, float P_2, float P_3, SKPoint? P_4)
	{
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TQ());
		float num = o__dup101596(vAn, text) + 16f;
		SKRect sKRect = SKRect.Create(P_1 - num, P_2 - 11f, num, 22f);
		float num2 = o__dup101486(IslandHit.ClipboardClear, o__dup101484(P_4, sKRect));
		v__dup101661(P_0, sKRect, 8f, num2 * 0.6f, P_3);
		vem.Color = v__dup101679(veu.WithAlpha(160), vwD, num2).WithAlpha((byte)((160f + 95f * num2) * P_3));
		o__dup101595(P_0, text, sKRect.MidX, P_2 + 4f, SKTextAlign.Center, vAn, vem);
		o__dup101440(IslandHit.ClipboardClear, sKRect);
	}

	private void o__dup101397(SKCanvas P_0, SKRect P_1, ClipFilter P_2, bool P_3, float P_4)
	{
		LucideIcon lucideIcon;
		string text;
		string text2;
		if (!P_3 || P_2 != ClipFilter.All)
		{
			(lucideIcon, text, text2) = P_2 switch
			{
				ClipFilter.Text => (LucideIcon.Type, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qP()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.io())), 
				ClipFilter.Links => (LucideIcon.Globe, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iv()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iR())), 
				ClipFilter.Images => (LucideIcon.Image, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iQ()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iE())), 
				ClipFilter.Files => (LucideIcon.Folder, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iW()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ik())), 
				ClipFilter.Pinned => (LucideIcon.Pin, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iB()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iX())), 
				ClipFilter.Snippets => (LucideIcon.Bookmark, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iZ()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iN())), 
				_ => (LucideIcon.Copy, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qz()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qG())), 
			};
		}
		else
		{
			string text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qz());
			string text4 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qG());
			text2 = text4;
			text = text3;
			lucideIcon = LucideIcon.Copy;
		}
		float num = P_1.Left + 64f;
		float midY = P_1.MidY;
		using SKPathEffect pathEffect = SKPathEffect.CreateDash(new float[2] { 5f, 4f }, 0f);
		vez.StrokeWidth = 1.2f;
		vez.PathEffect = pathEffect;
		(float, float, int)[] array = new (float, float, int)[3]
		{
			(-9f, -18f, 38),
			(9f, 18f, 38),
			(0f, 0f, 72)
		};
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			var (degrees, num3, num4) = array[num2];
			P_0.Save();
			P_0.RotateDegrees(degrees, num + num3, midY + 30f);
			vez.Color = veu.WithAlpha((byte)((float)num4 * P_4));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num + num3 - 26f, midY - 34f, 52f, 64f), 9f), vez);
			P_0.Restore();
		}
		vez.PathEffect = null;
		XM.o__dup101902(P_0, lucideIcon, num, midY - 2f, 18f, veu.WithAlpha((byte)(160f * P_4)));
		float num5 = P_1.Left + 128f;
		vem.Color = veu.WithAlpha((byte)(230f * P_4));
		o__dup101595(P_0, text, num5, midY - 2f, SKTextAlign.Left, vAj, vem);
		vem.Color = o__dup101429(128, P_4);
		string[] array2 = R__dup101722(text2, vAn, P_1.Right - 4f - num5, 2);
		for (int num6 = 0; num6 < array2.Length; num6++)
		{
			o__dup101595(P_0, array2[num6], num5, midY + 14f + (float)num6 * 13f, SKTextAlign.Left, vAn, vem);
		}
	}

	private void o__dup101398(SKCanvas P_0, SKRect P_1, float P_2, float P_3, SKColor P_4, LucideIcon P_5, string P_6, float P_7)
	{
		P_0.Save();
		P_0.Translate(0f, -2f * P_2);
		float num = 1f - 0.04f * P_3;
		P_0.Scale(num, num, P_1.MidX, P_1.MidY);
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(14f));
		if (P_2 > 0.01f)
		{
			R__dup101721(P_0, P_1, 14f, P_7 * P_2, P_2);
		}
		ven.Color = v__dup101679(p__dup101821().R(), SKColors.White, 0.07f + 0.03f * P_2).WithAlpha((byte)(255f * P_7));
		P_0.DrawRoundRect(rect, ven);
		P_0.Save();
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		SKRect rect2 = new SKRect(P_1.Left, P_1.Top, P_1.Right, P_1.Top + 22f);
		ven.Color = P_4.WithAlpha((byte)((46f + 20f * P_2) * P_7));
		P_0.DrawRect(rect2, ven);
		XM.o__dup101902(P_0, P_5, rect2.Left + 13f, rect2.MidY, 11.5f, P_4.WithAlpha((byte)(255f * P_7)));
		vem.Color = P_4.WithAlpha((byte)(255f * P_7));
		o__dup101595(P_0, P_6, rect2.Left + 23f, rect2.MidY + 4f, SKTextAlign.Left, vAn, vem);
	}

	private void o__dup101399(SKCanvas P_0, SKRect P_1, string P_2, bool P_3, float P_4, float P_5 = 1f)
	{
		P_4 *= Math.Clamp(P_5, 0f, 1f);
		if (!(P_4 <= 0.01f))
		{
			float num = P_1.Bottom - 7f;
			if (P_3)
			{
				XM.o__dup101902(P_0, LucideIcon.Check, P_1.Left + 15f, num - 4f, 12f, vwC.WithAlpha((byte)(255f * P_4)));
				vem.Color = vwC.WithAlpha((byte)(255f * P_4));
				o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), P_1.Left + 24f, num, SKTextAlign.Left, vAn, vem);
			}
			else
			{
				vem.Color = o__dup101429(102, P_4);
				o__dup101595(P_0, v__dup101690(P_2, vAn, P_1.Width - 18f), P_1.Left + 9f, num, SKTextAlign.Left, vAn, vem);
			}
		}
	}

	private void o__dup101400(SKCanvas P_0, SKRect P_1, kw P_2, int P_3, float P_4, SKPoint? P_5, Func<string, SKImage?>? thumbnail, bool P_7, bool P_8, bool P_9)
	{
		bool flag = o__dup101484(P_5, P_1);
		float num = o__dup101486(IslandHit.ClipboardItem, flag, P_3);
		float num2 = v__dup101660(IslandHit.ClipboardItem, o__dup101485(IslandHit.ClipboardItem, P_5, P_1, P_3), P_3);
		o__dup101440(IslandHit.ClipboardItem, P_1, P_3);
		Qf qf = o__dup101387(P_2);
		SKColor sKColor;
		LucideIcon lucideIcon;
		string text;
		if (!P_2.N())
		{
			IReadOnlyList<string> readOnlyList = P_2.QOP;
			(sKColor, lucideIcon, text) = ((readOnlyList != null && readOnlyList.Count > 0) ? o__dup101403(readOnlyList, P_2.QHo) : o__dup101388(qf));
		}
		else
		{
			SKColor sKColor2 = vel;
			string text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iC());
			text = text2;
			lucideIcon = LucideIcon.Image;
			sKColor = sKColor2;
		}
		o__dup101398(P_0, P_1, num, num2, sKColor, lucideIcon, text, P_4);
		float num3 = P_1.Top + 11f;
		if (P_7)
		{
			ven.Color = t().WithAlpha((byte)(255f * P_4));
			P_0.DrawCircle(P_1.Right - 8f - o__dup101596(vAn, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qx())) - 6f, num3, 2.6f, ven);
			vem.Color = veu.WithAlpha((byte)(240f * P_4));
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qx()), P_1.Right - 8f, num3 + 4f, SKTextAlign.Right, vAn, vem);
		}
		else
		{
			vem.Color = o__dup101429(128, P_4);
			o__dup101595(P_0, v__dup101680(P_2.Q()), P_1.Right - 8f, num3 + 4f, SKTextAlign.Right, vdR, vem);
		}
		float num4 = (1f - num) * P_4;
		if (num4 > 0.01f)
		{
			float num5 = P_1.Right - 8f - (P_7 ? (o__dup101596(vAn, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qx())) + 14f) : o__dup101596(vdR, v__dup101680(P_2.Q()))) - 9f;
			if (P_2.E())
			{
				XM.o__dup101902(P_0, LucideIcon.Pin, num5, num3, 10f, vwM.WithAlpha((byte)(255f * num4)), true);
				num5 -= 13f;
			}
			if (P_9)
			{
				XM.o__dup101902(P_0, LucideIcon.Bookmark, num5, num3, 10f, veC.WithAlpha((byte)(255f * num4)), true);
			}
		}
		SKRect sKRect = new SKRect(P_1.Left + 9f, P_1.Top + 29f, P_1.Right - 9f, P_1.Bottom - 20f);
		string text3 = P_2.QOG;
		string text4;
		if (text3 != null)
		{
			o__dup101407(P_0, P_1, thumbnail?.Invoke(text3), P_4);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_2.k());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ax());
			defaultInterpolatedStringHandler.AppendFormatted(P_2.B());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			IReadOnlyList<string> readOnlyList2 = P_2.QOP;
			if (readOnlyList2 != null && readOnlyList2.Count > 0)
			{
				text4 = o__dup101405(P_0, P_1, sKRect, readOnlyList2, P_2.QHo, thumbnail, P_4);
			}
			else
			{
				o__dup101409(P_0, P_1, sKRect, P_2, qf, P_4);
				text4 = ((qf.o__dup249() == ClipType.Link) ? qf.v__dup255() : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iM(), P_2.v().Length));
			}
		}
		o__dup101399(P_0, P_1, text4, P_8, P_4, P_8 ? 1f : (1f - num));
		P_0.Restore();
		if (P_7)
		{
			vez.StrokeWidth = 1.5f;
			vez.Color = t().WithAlpha((byte)(230f * P_4));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.75f, -0.75f), k__dup101774(13.25f)), vez);
		}
		P_0.Restore();
		o__dup101401(P_0, P_1, P_2, P_3, P_4, P_5, flag, num, P_9);
	}

	private void o__dup101401(SKCanvas P_0, SKRect P_1, kw P_2, int P_3, float P_4, SKPoint? P_5, bool P_6, float P_7, bool P_8)
	{
		SKRect sKRect = SKRect.Create(P_1.Right - 68f, P_1.Bottom - 22f, 20f, 20f);
		SKRect sKRect2 = SKRect.Create(P_1.Right - 46f, P_1.Bottom - 22f, 20f, 20f);
		SKRect sKRect3 = SKRect.Create(P_1.Right - 24f, P_1.Bottom - 22f, 20f, 20f);
		bool flag = !P_2.N() && !P_2.l();
		bool num = P_6 || P_7 > 0.02f;
		float num2 = MathF.Max(P_7, 0.4f);
		if (num)
		{
			v__dup101661(P_0, sKRect2, 7f, o__dup101486(IslandHit.ClipboardPin, o__dup101484(P_5, sKRect2), P_3), P_4);
			v__dup101661(P_0, sKRect3, 7f, o__dup101486(IslandHit.ClipboardRemove, o__dup101484(P_5, sKRect3), P_3), P_4);
			Q__dup101744(P_0, sKRect3.MidX, sKRect3.MidY, 2.5f, veu.WithAlpha((byte)(192f * num2 * P_4)));
			if (flag)
			{
				v__dup101661(P_0, sKRect, 7f, o__dup101486(IslandHit.ClipboardSnippet, o__dup101484(P_5, sKRect), P_3), P_4);
			}
		}
		if (num)
		{
			XM.o__dup101902(P_0, LucideIcon.Pin, sKRect2.MidX, sKRect2.MidY, 12f, (P_2.E() ? vwM : veu).WithAlpha((byte)((P_2.E() ? (255f * P_7) : (192f * num2)) * P_4)), P_2.E());
			if (flag)
			{
				XM.o__dup101902(P_0, LucideIcon.Bookmark, sKRect.MidX, sKRect.MidY, 12f, (P_8 ? veC : veu).WithAlpha((byte)((P_8 ? (255f * P_7) : (192f * num2)) * P_4)), P_8);
			}
		}
		if (P_6)
		{
			if (P_2.QHv != null)
			{
				o__dup101408(P_0, P_1, P_3, P_4, P_5, MathF.Max(P_7, 0.5f));
			}
			o__dup101440(IslandHit.ClipboardPin, SKRect.Inflate(sKRect2, 1f, 1f), P_3);
			o__dup101440(IslandHit.ClipboardRemove, SKRect.Inflate(sKRect3, 1f, 1f), P_3);
			if (flag)
			{
				o__dup101440(IslandHit.ClipboardSnippet, SKRect.Inflate(sKRect, 1f, 1f), P_3);
			}
		}
	}

	private void o__dup101402(SKCanvas P_0, SKRect P_1, Qt P_2, int P_3, float P_4, SKPoint? P_5, bool P_6)
	{
		bool flag = o__dup101484(P_5, P_1);
		float num = o__dup101486(IslandHit.SnippetItem, flag, P_3);
		float num2 = v__dup101660(IslandHit.SnippetItem, o__dup101485(IslandHit.SnippetItem, P_5, P_1, P_3), P_3);
		o__dup101440(IslandHit.SnippetItem, P_1, P_3);
		string text = ((P_2.v().Trim().Length > 0) ? P_2.v().Trim() : Qw.R__dup530(P_2.R()));
		o__dup101398(P_0, P_1, num, num2, veC, LucideIcon.Bookmark, v__dup101690(text, vAn, P_1.Width - 32f), P_4);
		SKRect sKRect = new SKRect(P_1.Left + 9f, P_1.Top + 29f, P_1.Right - 9f, P_1.Bottom - 20f);
		string[] array = R__dup101722(o__dup101389(P_2), vAn, sKRect.Width, 5);
		vem.Color = veu.WithAlpha((byte)(230f * P_4));
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			o__dup101595(P_0, array[num3], sKRect.Left, sKRect.Top + 10f + (float)num3 * 13.5f, SKTextAlign.Left, vAn, vem);
		}
		o__dup101399(P_0, P_1, Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iM(), P_2.R().Length), P_6, P_4, P_6 ? 1f : (1f - num));
		P_0.Restore();
		P_0.Restore();
		if (flag || !(num <= 0.02f))
		{
			SKRect sKRect2 = SKRect.Create(P_1.Right - 24f, P_1.Bottom - 22f, 20f, 20f);
			v__dup101661(P_0, sKRect2, 7f, o__dup101486(IslandHit.SnippetRemove, o__dup101484(P_5, sKRect2), P_3), P_4);
			Q__dup101744(P_0, sKRect2.MidX, sKRect2.MidY, 2.5f, veu.WithAlpha((byte)(192f * MathF.Max(num, 0.4f) * P_4)));
			if (flag)
			{
				o__dup101440(IslandHit.SnippetRemove, SKRect.Inflate(sKRect2, 1f, 1f), P_3);
			}
		}
	}

	private (SKColor Tint, LucideIcon Icon, string Word) o__dup101403(IReadOnlyList<string> P_0, IReadOnlyList<string>? folders)
	{
		if (P_0.Count > 1)
		{
			return (Tint: veN, Icon: LucideIcon.Copy, Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qm()));
		}
		BU bU = o__dup101404(P_0[0], folders);
		if (bU.E())
		{
			return (Tint: new SKColor(byte.MaxValue, 196, 61), Icon: LucideIcon.Folder, Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fg()));
		}
		if (Qw.v__dup529(P_0[0]))
		{
			return (Tint: vel, Icon: LucideIcon.Image, Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iC()));
		}
		return (Tint: veN, Icon: o__dup101582(bU), Word: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iD()));
	}

	private BU o__dup101404(string P_0, IReadOnlyList<string>? folders)
	{
		if (veF.TryGetValue(P_0, out BU value))
		{
			return value;
		}
		string text = P_0.TrimEnd(new char[2] { '\\', '/' });
		string fileName = Path.GetFileName(text);
		value = new BU(P_0, (fileName.Length > 0) ? fileName : text, Path.GetExtension(text).TrimStart('.'), folders?.Contains(P_0) ?? false);
		if (veF.Count > 256)
		{
			veF.Clear();
		}
		veF[P_0] = value;
		return value;
	}

	private string o__dup101405(SKCanvas P_0, SKRect P_1, SKRect P_2, IReadOnlyList<string> P_3, IReadOnlyList<string>? folders, Func<string, SKImage?>? thumbnail, float P_6)
	{
		string directoryName = Path.GetDirectoryName(P_3[0].TrimEnd(new char[2] { '\\', '/' }));
		string text;
		if (directoryName != null)
		{
			string fileName = Path.GetFileName(directoryName);
			text = ((fileName != null && fileName.Length > 0) ? fileName : directoryName);
		}
		else
		{
			text = P_3[0];
		}
		string result = text;
		if (P_3.Count == 1)
		{
			BU bU = o__dup101404(P_3[0], folders);
			if (Qw.v__dup529(P_3[0]))
			{
				o__dup101407(P_0, P_1, thumbnail?.Invoke(P_3[0]), P_6);
				return bU.R();
			}
			o__dup101406(P_0, SKRect.Create(P_2.Left, P_2.Top, 30f, 30f), bU, null, false, P_6);
			vem.Color = veu.WithAlpha((byte)(240f * P_6));
			string[] array = R__dup101722(bU.R(), vAn, P_2.Width, 2);
			for (int num = 0; num < array.Length; num++)
			{
				o__dup101595(P_0, array[num], P_2.Left, P_2.Top + 46f + (float)num * 13f, SKTextAlign.Left, vAn, vem);
			}
			return result;
		}
		for (int num2 = Math.Min(3, P_3.Count) - 1; num2 >= 0; num2--)
		{
			string text2 = P_3[num2];
			SKRect sKRect = SKRect.Create(P_2.Left + 2f + (float)num2 * 18f, P_2.Top + 1f, 28f, 28f);
			o__dup101406(P_0, sKRect, o__dup101404(text2, folders), Qw.v__dup529(text2) ? thumbnail?.Invoke(text2) : null, true, P_6);
		}
		vem.Color = veu.WithAlpha((byte)(240f * P_6));
		o__dup101595(P_0, Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iF(), P_3.Count), P_2.Left, P_2.Top + 48f, SKTextAlign.Left, vAj, vem);
		vem.Color = o__dup101429(128, P_6);
		o__dup101595(P_0, v__dup101690(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), from text3 in P_3.Take(3)
			select o__dup101404(text3, folders).R()), vAn, P_2.Width), P_2.Left, P_2.Top + 62f, SKTextAlign.Left, vAn, vem);
		return result;
	}

	private void o__dup101406(SKCanvas P_0, SKRect P_1, BU P_2, SKImage? picture, bool P_4, float P_5)
	{
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(7f));
		if (P_4)
		{
			ven.Color = v__dup101679(p__dup101821().R(), SKColors.White, 0.08f).WithAlpha((byte)(255f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, 2f, 2f), k__dup101774(9f)), ven);
		}
		if (picture != null)
		{
			P_0.Save();
			P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
			P_0.DrawImage(picture, o__dup101449(picture, P_1), veb, o__dup101430(SKColors.White.WithAlpha((byte)(255f * P_5))));
			P_0.Restore();
			return;
		}
		var (sKColor, sKColor2) = v__dup101687(P_2);
		using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(P_1.Left, P_1.Top), new SKPoint(P_1.Right, P_1.Bottom), new SKColor[2]
		{
			sKColor.WithAlpha((byte)(255f * P_5)),
			sKColor2.WithAlpha((byte)(255f * P_5))
		}, SKShaderTileMode.Clamp);
		ven.Color = SKColors.White;
		ven.Shader = shader;
		P_0.DrawRoundRect(rect, ven);
		ven.Shader = null;
		XM.o__dup101902(P_0, o__dup101582(P_2), P_1.MidX, P_1.MidY, P_1.Width * 0.5f, SKColors.White.WithAlpha((byte)(240f * P_5)));
	}

	private void o__dup101407(SKCanvas P_0, SKRect P_1, SKImage? image, float P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left, P_1.Top + 22f, P_1.Right, P_1.Bottom - 18f);
		if (image == null)
		{
			ven.Color = SKColors.White.WithAlpha((byte)(12f * P_3));
			P_0.DrawRect(sKRect, ven);
			XM.o__dup101902(P_0, LucideIcon.Image, sKRect.MidX, sKRect.MidY, 22f, veu.WithAlpha((byte)(96f * P_3)));
		}
		else
		{
			P_0.Save();
			P_0.ClipRect(sKRect);
			P_0.DrawImage(image, o__dup101449(image, sKRect), veb, o__dup101430(SKColors.White.WithAlpha((byte)(255f * P_3))));
			P_0.Restore();
		}
	}

	private void o__dup101408(SKCanvas P_0, SKRect P_1, int P_2, float P_3, SKPoint? P_4, float P_5)
	{
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ix());
		SKRect sKRect = SKRect.Create(P_1.Left + 8f, P_1.Bottom - 46f, o__dup101596(vAn, text) + 30f, 22f);
		float num = o__dup101486(IslandHit.ClipboardText, o__dup101484(P_4, sKRect), P_2);
		ven.Color = SKColors.Black.WithAlpha((byte)((176f + 48f * num) * P_5 * P_3));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(11f)), ven);
		XM.o__dup101902(P_0, LucideIcon.Type, sKRect.Left + 13f, sKRect.MidY, 12f, veu.WithAlpha((byte)(255f * P_5 * P_3)));
		vem.Color = veu.WithAlpha((byte)(255f * P_5 * P_3));
		o__dup101595(P_0, text, sKRect.Left + 23f, sKRect.MidY + 4f, SKTextAlign.Left, vAn, vem);
		o__dup101440(IslandHit.ClipboardText, sKRect, P_2);
	}

	private void o__dup101409(SKCanvas P_0, SKRect P_1, SKRect P_2, kw P_3, Qf P_4, float P_5)
	{
		o o2 = v__dup101642(P_3);
		string text = o2.o__dup101828();
		switch (P_4.o__dup249())
		{
		case ClipType.Colour:
		{
			SKColor sKColor = new SKColor((byte)(P_4.R() >> 16), (byte)(P_4.R() >> 8), (byte)P_4.R());
			SKRect rect = new SKRect(P_1.Left, P_1.Top + 22f, P_1.Right, P_1.Bottom - 18f);
			ven.Color = sKColor.WithAlpha((byte)(255f * P_5));
			P_0.DrawRect(rect, ven);
			bool flag = 0.2126f * (float)(int)sKColor.Red + 0.7152f * (float)(int)sKColor.Green + 0.0722f * (float)(int)sKColor.Blue > 150f;
			vem.Color = (flag ? veS : SKColors.White).WithAlpha((byte)(240f * P_5));
			o__dup101595(P_0, P_4.v__dup255(), rect.Left + 10f, rect.Bottom - 10f, SKTextAlign.Left, vdR, vem);
			return;
		}
		case ClipType.Link:
		{
			vem.Color = veu.WithAlpha((byte)(240f * P_5));
			o__dup101595(P_0, v__dup101690(P_4.v__dup255(), vAj, P_2.Width), P_2.Left, P_2.Top + 12f, SKTextAlign.Left, vAj, vem);
			o o3 = o2;
			string text2 = o3.Qct ?? (o3.Qct = (Uri.TryCreate(text.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ip(), StringComparison.OrdinalIgnoreCase) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu() + text) : text, UriKind.Absolute, out Uri result) ? result.PathAndQuery.TrimEnd('/') : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
			string[] array2 = R__dup101722((text2.Length > 1) ? text2 : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew(), vAn, P_2.Width, 3);
			vem.Color = o__dup101429(128, P_5);
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				o__dup101595(P_0, array2[num2], P_2.Left, P_2.Top + 28f + (float)num2 * 13f, SKTextAlign.Left, vAn, vem);
			}
			return;
		}
		case ClipType.Code:
		{
			string[] array3 = R__dup101722(text, vdR, P_2.Width - 2f, 4);
			for (int num3 = 0; num3 < array3.Length; num3++)
			{
				string text4 = array3[num3];
				int num4 = ((num3 == 0 && P_4.v__dup255() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qq()) ? text4.IndexOf(' ') : (-1));
				float num5 = P_2.Top + 10f + (float)num3 * 14f;
				if (num4 > 0)
				{
					vem.Color = new SKColor(218, 143, byte.MaxValue).WithAlpha((byte)(255f * P_5));
					o__dup101595(P_0, text4.Substring(0, num4), P_2.Left, num5, SKTextAlign.Left, vdR, vem);
					vem.Color = veu.WithAlpha((byte)(224f * P_5));
					o__dup101595(P_0, text4.Substring(num4), P_2.Left + o__dup101596(vdR, text4.Substring(0, num4)), num5, SKTextAlign.Left, vdR, vem);
				}
				else
				{
					vem.Color = veu.WithAlpha((byte)(224f * P_5));
					o__dup101595(P_0, text4, P_2.Left, num5, SKTextAlign.Left, vdR, vem);
				}
			}
			return;
		}
		case ClipType.Path:
		{
			string fileName = Path.GetFileName(text.TrimEnd(new char[2] { '\\', '/' }));
			XM.o__dup101902(P_0, LucideIcon.Folder, P_2.Left + 8f, P_2.Top + 8f, 15f, new SKColor(byte.MaxValue, 196, 61).WithAlpha((byte)(255f * P_5)));
			vem.Color = veu.WithAlpha((byte)(240f * P_5));
			string[] array = R__dup101722((fileName.Length > 0) ? fileName : text, vAn, P_2.Width, 2);
			for (int num = 0; num < array.Length; num++)
			{
				o__dup101595(P_0, array[num], P_2.Left, P_2.Top + 32f + (float)num * 13f, SKTextAlign.Left, vAn, vem);
			}
			vem.Color = o__dup101429(115, P_5);
			o__dup101595(P_0, v__dup101690(P_4.v__dup255(), vAn, P_2.Width), P_2.Left, P_2.Top + 34f + (float)array.Length * 13f, SKTextAlign.Left, vAn, vem);
			return;
		}
		}
		if (text.Length <= 28 && !text.Contains('\n'))
		{
			string[] array4 = R__dup101722(text, vAj, P_2.Width, 3);
			vem.Color = veu.WithAlpha((byte)(240f * P_5));
			for (int num6 = 0; num6 < array4.Length; num6++)
			{
				o__dup101595(P_0, array4[num6], P_2.Left, P_2.Top + 13f + (float)num6 * 17f, SKTextAlign.Left, vAj, vem);
			}
		}
		else
		{
			string[] array5 = R__dup101722(text, vAn, P_2.Width, 5);
			vem.Color = veu.WithAlpha((byte)(230f * P_5));
			for (int num7 = 0; num7 < array5.Length; num7++)
			{
				o__dup101595(P_0, array5[num7], P_2.Left, P_2.Top + 10f + (float)num7 * 13.5f, SKTextAlign.Left, vAn, vem);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool X__dup101787()
	{
		return ved;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup101701(bool P_0)
	{
		ved = P_0;
	}

	private void o__dup101410(SKCanvas P_0, SKRect P_1, XF P_2, IReadOnlyList<kw> P_3, IReadOnlyList<Qt> P_4, ClipFilter P_5, float P_6, SKPoint? P_7)
	{
		int num = (veM.Count + 1) / 2;
		float num2 = 42f;
		R__dup101700(num);
		B__dup101785(Math.Max(1, (int)((P_1.Height + 6f) / num2)));
		float num3 = Math.Clamp(P_2.Q(), 0f, Math.Max(0, num - vZ()));
		float num4 = o__dup101567(ref vAT, num3 * num2);
		bool flag = (float)num * num2 - 6f - num4 > P_1.Height + 1f;
		float num5 = (P_1.Width - 8f) / 2f;
		SKRect sKRect = new SKRect(P_1.Left - 4f, P_1.Top - 4f, P_1.Right + 4f, P_1.Bottom + 2f);
		P_0.Save();
		P_0.ClipRect(sKRect);
		P_0.SaveLayer(sKRect, null);
		for (int num6 = 0; num6 < veM.Count; num6++)
		{
			float num7 = P_1.Top + (float)(num6 / 2) * num2 - num4;
			if (num7 > P_1.Bottom || num7 + 36f < P_1.Top)
			{
				continue;
			}
			SKRect sKRect2 = SKRect.Create(P_1.Left + (float)(num6 % 2) * (num5 + 8f), num7, num5, 36f);
			int num8 = veM[num6];
			if (P_5 == ClipFilter.Snippets)
			{
				v__dup101645(P_0, sKRect2, P_4[num8], num8, P_6, P_7, P_4[num8].R() == P_2.QUX);
				continue;
			}
			kw Rny = P_3[num8];
			v__dup101644(P_0, sKRect2, Rny, num8, P_6, P_7, P_2.QUN, Rny.v() == P_2.QUB, Rny.v() == P_2.QUX, !Rny.N() && !Rny.l() && P_4.Any((Qt qt) => qt.R() == Rny.v()));
		}
		o__dup101411(P_0, sKRect, num4 > 1f, flag);
		P_0.Restore();
		P_0.Restore();
	}

	private static void o__dup101411(SKCanvas P_0, SKRect P_1, bool P_2, bool P_3)
	{
		if (!P_2 && !P_3)
		{
			return;
		}
		using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, P_1.Top), new SKPoint(0f, P_1.Bottom), new SKColor[4]
		{
			P_2 ? SKColors.Transparent : SKColors.Black,
			SKColors.Black,
			SKColors.Black,
			P_3 ? SKColors.Transparent : SKColors.Black
		}, new float[4]
		{
			0f,
			14f / P_1.Height,
			1f - 14f / P_1.Height,
			1f
		}, SKShaderTileMode.Clamp);
		using SKPaint paint = new SKPaint
		{
			Shader = shader,
			BlendMode = SKBlendMode.DstIn
		};
		P_0.DrawRect(P_1, paint);
	}

	private void o__dup101412(SKCanvas P_0, SKRect P_1, float P_2, float P_3, float P_4)
	{
		P_0.Save();
		float num = 1f - 0.03f * P_3;
		P_0.Scale(num, num, P_1.MidX, P_1.MidY);
		ven.Color = v__dup101679(p__dup101821().R(), SKColors.White, 0.07f + 0.04f * P_2).WithAlpha((byte)(255f * P_4));
		P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(10f)), ven);
	}

	private void o__dup101413(SKCanvas P_0, SKRect P_1, SKColor P_2, LucideIcon P_3, SKImage? picture, SKColor? P_5, float P_6)
	{
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(7f));
		if (picture != null)
		{
			P_0.Save();
			P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
			P_0.DrawImage(picture, o__dup101449(picture, P_1), veb, o__dup101430(SKColors.White.WithAlpha((byte)(255f * P_6))));
			P_0.Restore();
			return;
		}
		ven.Color = (P_5 ?? P_2.WithAlpha(46)).WithAlpha((byte)((float)((!P_5.HasValue) ? 46 : 255) * P_6));
		P_0.DrawRoundRect(rect, ven);
		if (!P_5.HasValue)
		{
			XM.o__dup101902(P_0, P_3, P_1.MidX, P_1.MidY, 13f, P_2.WithAlpha((byte)(255f * P_6)));
		}
	}

	private void v__dup101644(SKCanvas P_0, SKRect P_1, kw P_2, int P_3, float P_4, SKPoint? P_5, Func<string, SKImage?>? thumbnail, bool P_7, bool P_8, bool P_9)
	{
		bool flag = o__dup101484(P_5, P_1);
		float num = o__dup101486(IslandHit.ClipboardItem, flag, P_3);
		float num2 = v__dup101660(IslandHit.ClipboardItem, o__dup101485(IslandHit.ClipboardItem, P_5, P_1, P_3), P_3);
		o__dup101440(IslandHit.ClipboardItem, P_1, P_3);
		Qf qf = ((P_2.N() || P_2.l()) ? default(Qf) : o__dup101387(P_2));
		SKColor sKColor;
		LucideIcon lucideIcon;
		string text;
		if (!P_2.N())
		{
			IReadOnlyList<string> readOnlyList = P_2.QOP;
			(sKColor, lucideIcon, text) = ((readOnlyList != null && readOnlyList.Count > 0) ? o__dup101403(readOnlyList, P_2.QHo) : o__dup101388(qf));
		}
		else
		{
			SKColor sKColor2 = vel;
			string text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iC());
			text = text2;
			lucideIcon = LucideIcon.Image;
			sKColor = sKColor2;
		}
		o__dup101412(P_0, P_1, num, num2, P_4);
		SKRect sKRect = SKRect.Create(P_1.Left + 6f, P_1.MidY - 12f, 24f, 24f);
		object obj = P_2.QOG;
		if (obj == null)
		{
			IReadOnlyList<string> readOnlyList2 = P_2.QOP;
			obj = ((readOnlyList2 != null && readOnlyList2.Count == 1 && Qw.v__dup529(readOnlyList2[0])) ? readOnlyList2[0] : null);
		}
		string text3 = (string)obj;
		SKColor? sKColor3 = ((!P_2.N() && !P_2.l() && qf.o__dup249() == ClipType.Colour) ? new SKColor?(new SKColor((byte)(qf.R() >> 16), (byte)(qf.R() >> 8), (byte)qf.R())) : ((SKColor?)null));
		o__dup101413(P_0, sKRect, sKColor, lucideIcon, (text3 == null) ? null : thumbnail?.Invoke(text3), sKColor3, P_4);
		bool flag2 = flag || num > 0.02f;
		bool flag3 = !P_2.N() && !P_2.l();
		float num3 = (flag3 ? 66f : 44f) + 4f;
		string text4 = (P_7 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qx()) : v__dup101680(P_2.Q()));
		float num4 = sKRect.Right + 8f;
		float num5 = P_1.Right - 8f - (flag2 ? num3 : (P_2.E() ? 16f : 0f));
		vem.Color = veu.WithAlpha((byte)(240f * P_4));
		o__dup101595(P_0, v__dup101690(o__dup101414(P_2, qf), vAn, Math.Max(10f, num5 - num4)), num4, P_1.Top + 15f, SKTextAlign.Left, vAn, vem);
		if (P_8)
		{
			vem.Color = vwC.WithAlpha((byte)(255f * P_4));
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), num4, P_1.Top + 29f, SKTextAlign.Left, vAn, vem);
		}
		else
		{
			vem.Color = (P_7 ? t().WithAlpha((byte)(255f * P_4)) : o__dup101429(128, P_4));
			o__dup101595(P_0, v__dup101690(text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + text4, vAn, Math.Max(10f, num5 - num4)), num4, P_1.Top + 29f, SKTextAlign.Left, vAn, vem);
		}
		if (P_2.E() && !flag2)
		{
			XM.o__dup101902(P_0, LucideIcon.Pin, P_1.Right - 13f, P_1.MidY, 10f, vwM.WithAlpha((byte)(255f * P_4)), true);
		}
		P_0.Restore();
		if (P_7)
		{
			vez.StrokeWidth = 1.5f;
			vez.Color = t().WithAlpha((byte)(230f * P_4));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.75f, -0.75f), k__dup101774(9.25f)), vez);
		}
		if (flag2)
		{
			o__dup101416(P_0, P_1, P_2, P_3, P_4, P_5, flag, num, P_9, flag3);
		}
	}

	private string o__dup101414(kw P_0, Qf P_1)
	{
		if (P_0.QOG != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.k());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ax());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.B());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		IReadOnlyList<string> readOnlyList = P_0.QOP;
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			if (readOnlyList.Count != 1)
			{
				return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iF(), readOnlyList.Count);
			}
			return o__dup101404(readOnlyList[0], P_0.QHo).R();
		}
		string text = v__dup101642(P_0).o__dup101828();
		switch (P_1.o__dup249())
		{
		case ClipType.Link:
			return P_1.v__dup255();
		case ClipType.Colour:
			return P_1.v__dup255();
		case ClipType.Path:
		{
			string fileName = Path.GetFileName(text.TrimEnd(new char[2] { '\\', '/' }));
			if (fileName != null && fileName.Length > 0)
			{
				return fileName;
			}
			break;
		}
		}
		return o__dup101415(text);
	}

	private static string o__dup101415(string P_0)
	{
		int num = P_0.IndexOfAny(new char[2] { '\r', '\n' });
		return ((num < 0) ? P_0 : P_0.Substring(0, num)).Trim();
	}

	private void o__dup101416(SKCanvas P_0, SKRect P_1, kw P_2, int P_3, float P_4, SKPoint? P_5, bool P_6, float P_7, bool P_8, bool P_9)
	{
		float num = MathF.Max(P_7, 0.4f);
		SKRect sKRect = SKRect.Create(P_1.Right - 26f, P_1.MidY - 10f, 20f, 20f);
		SKRect sKRect2 = SKRect.Create(sKRect.Left - 22f, sKRect.Top, 20f, 20f);
		SKRect sKRect3 = SKRect.Create(sKRect2.Left - 22f, sKRect.Top, 20f, 20f);
		v__dup101661(P_0, sKRect2, 7f, o__dup101486(IslandHit.ClipboardPin, o__dup101484(P_5, sKRect2), P_3), P_4);
		v__dup101661(P_0, sKRect, 7f, o__dup101486(IslandHit.ClipboardRemove, o__dup101484(P_5, sKRect), P_3), P_4);
		Q__dup101744(P_0, sKRect.MidX, sKRect.MidY, 2.5f, veu.WithAlpha((byte)(192f * num * P_4)));
		XM.o__dup101902(P_0, LucideIcon.Pin, sKRect2.MidX, sKRect2.MidY, 12f, (P_2.E() ? vwM : veu).WithAlpha((byte)((P_2.E() ? 255f : (192f * num)) * P_4)), P_2.E());
		if (P_9)
		{
			v__dup101661(P_0, sKRect3, 7f, o__dup101486(IslandHit.ClipboardSnippet, o__dup101484(P_5, sKRect3), P_3), P_4);
			XM.o__dup101902(P_0, LucideIcon.Bookmark, sKRect3.MidX, sKRect3.MidY, 12f, (P_8 ? veC : veu).WithAlpha((byte)((P_8 ? 255f : (192f * num)) * P_4)), P_8);
		}
		if (P_6)
		{
			o__dup101440(IslandHit.ClipboardPin, SKRect.Inflate(sKRect2, 1f, 1f), P_3);
			o__dup101440(IslandHit.ClipboardRemove, SKRect.Inflate(sKRect, 1f, 1f), P_3);
			if (P_9)
			{
				o__dup101440(IslandHit.ClipboardSnippet, SKRect.Inflate(sKRect3, 1f, 1f), P_3);
			}
		}
	}

	private void v__dup101645(SKCanvas P_0, SKRect P_1, Qt P_2, int P_3, float P_4, SKPoint? P_5, bool P_6)
	{
		bool flag = o__dup101484(P_5, P_1);
		float num = o__dup101486(IslandHit.SnippetItem, flag, P_3);
		float num2 = v__dup101660(IslandHit.SnippetItem, o__dup101485(IslandHit.SnippetItem, P_5, P_1, P_3), P_3);
		o__dup101440(IslandHit.SnippetItem, P_1, P_3);
		o__dup101412(P_0, P_1, num, num2, P_4);
		SKRect sKRect = SKRect.Create(P_1.Left + 6f, P_1.MidY - 12f, 24f, 24f);
		o__dup101413(P_0, sKRect, veC, LucideIcon.Bookmark, null, null, P_4);
		bool flag2 = flag || num > 0.02f;
		float num3 = sKRect.Right + 8f;
		float num4 = Math.Max(10f, P_1.Right - 8f - (flag2 ? 28f : 0f) - num3);
		string text = ((P_2.v().Trim().Length > 0) ? P_2.v().Trim() : Qw.R__dup530(P_2.R()));
		vem.Color = veu.WithAlpha((byte)(240f * P_4));
		o__dup101595(P_0, v__dup101690(text, vAn, num4), num3, P_1.Top + 15f, SKTextAlign.Left, vAn, vem);
		vem.Color = (P_6 ? vwC.WithAlpha((byte)(255f * P_4)) : o__dup101429(128, P_4));
		o__dup101595(P_0, P_6 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()) : v__dup101690(o__dup101415(o__dup101389(P_2)), vAn, num4), num3, P_1.Top + 29f, SKTextAlign.Left, vAn, vem);
		P_0.Restore();
		if (flag2)
		{
			SKRect sKRect2 = SKRect.Create(P_1.Right - 26f, P_1.MidY - 10f, 20f, 20f);
			v__dup101661(P_0, sKRect2, 7f, o__dup101486(IslandHit.SnippetRemove, o__dup101484(P_5, sKRect2), P_3), P_4);
			Q__dup101744(P_0, sKRect2.MidX, sKRect2.MidY, 2.5f, veu.WithAlpha((byte)(192f * MathF.Max(num, 0.4f) * P_4)));
			if (flag)
			{
				o__dup101440(IslandHit.SnippetRemove, SKRect.Inflate(sKRect2, 1f, 1f), P_3);
			}
		}
	}

	private void v__dup101646(SKCanvas P_0, float P_1, float P_2, float P_3, SKPoint? P_4)
	{
		SKRect sKRect = SKRect.Create(P_1 - 24f, P_2 - 11f, 24f, 22f);
		float num = o__dup101486(IslandHit.ClipboardLayout, o__dup101484(P_4, sKRect));
		v__dup101661(P_0, sKRect, 8f, num, P_3);
		XM.o__dup101902(P_0, X__dup101787() ? LucideIcon.GalleryHorizontal : LucideIcon.LayoutGrid, sKRect.MidX, sKRect.MidY, 14f, veu.WithAlpha((byte)((168f + 80f * num) * P_3)));
		o__dup101440(IslandHit.ClipboardLayout, sKRect);
	}

	private void B__dup101781(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		C c2 = default;
		c2.Rnq = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		Xw xw = P_3.H();
		SKPoint? sKPoint = y();
		SKRect sKRect = SKRect.Create(c2.Rnq.Left, c2.Rnq.Top, 56f, 120f);
		SKRect sKRect2 = sKRect;
		float num = (xw.o().o() ? ((float)xw.o().v() / 100f) : 0f);
		bool flag = xw.o().o();
		string text;
		if (!xw.o().o())
		{
			text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ig());
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(xw.o().v());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		o__dup101418(P_0, sKRect2, IslandHit.BrightnessSlider, num, flag, false, LucideIcon.Sun, text, P_2, sKPoint);
		float num2 = Math.Clamp(xw.v().o(), 0f, 1f);
		LucideIcon lucideIcon;
		if (xw.v().v() || num2 <= 0.01f)
		{
			lucideIcon = LucideIcon.VolumeX;
		}
		else
		{
			lucideIcon = ((num2 > 0.5f) ? LucideIcon.Volume : LucideIcon.Volume1);
		}
		SKRect sKRect3 = SKRect.Create(sKRect.Right + 8f, c2.Rnq.Top, 56f, 120f);
		bool flag2 = xw.v().v();
		string text2;
		if (!xw.v().v())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((int)MathF.Round(num2 * 100f));
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
			text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr());
		}
		o__dup101418(P_0, sKRect3, IslandHit.VolumeSlider, num2, true, flag2, lucideIcon, text2, P_2, sKPoint);
		c2.Rnr = sKRect.Right + 8f + 56f + 8f;
		c2.RnT = (c2.Rnq.Right - c2.Rnr - 16f) / 3f;
		c2.Rni = 56f;
		if (P_3.Y().o() != DevicePickerKind.None)
		{
			o__dup101375(P_0, new SKRect(c2.Rnr, c2.Rnq.Top, c2.Rnq.Right, c2.Rnq.Top + 120f), P_3.Y(), P_2);
		}
		else
		{
			IReadOnlyList<ControlTile> readOnlyList = xw.QUw ?? global::o.s.o(xw.B(), xw.W(), xw.Q(), xw.Z(), xw.N().o());
			for (int num3 = 0; num3 < readOnlyList.Count; num3++)
			{
				o__dup101417(P_0, o__dup101622(num3, ref c2), readOnlyList[num3], xw, P_2, sKPoint);
			}
		}
		o__dup101421(P_0, new SKRect(c2.Rnq.Left, c2.Rnq.Top + 120f + 8f, c2.Rnq.Right, c2.Rnq.Top + 120f + 8f + 32f), xw, P_2, sKPoint);
	}

	private void o__dup101417(SKCanvas P_0, SKRect P_1, ControlTile P_2, Xw P_3, float P_4, SKPoint? P_5)
	{
		switch (P_2)
		{
		case ControlTile.WiFi:
			o__dup101419(P_0, P_1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xs()), o__dup101623(P_3.k(), P_3.B()), P_3.k() ? LucideIcon.Wifi : LucideIcon.WifiOff, vec, P_3.k(), P_3.B(), IslandHit.WiFiToggle, P_4, P_5);
			break;
		case ControlTile.Bluetooth:
			o__dup101419(P_0, P_1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ia()), o__dup101623(P_3.E(), P_3.W()), LucideIcon.Bluetooth, vec, P_3.E(), P_3.W(), IslandHit.BluetoothToggle, P_4, P_5);
			break;
		case ControlTile.NightLight:
			o__dup101419(P_0, P_1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ie()), o__dup101623(P_3.R(), P_3.Q()), LucideIcon.Moon, veH, P_3.R(), P_3.Q(), IslandHit.NightLightToggle, P_4, P_5);
			break;
		case ControlTile.Focus:
			o__dup101419(P_0, P_1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.it()), o__dup101623(P_3.X(), P_3.Z()), LucideIcon.BellOff, veU, P_3.X(), P_3.Z(), IslandHit.FocusToggle, P_4, P_5);
			break;
		case ControlTile.Mute:
			o__dup101419(P_0, P_1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qZ()), P_3.v().v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iw()), P_3.v().v() ? LucideIcon.VolumeX : LucideIcon.Volume, vwD, P_3.v().v(), true, IslandHit.MuteToggle, P_4, P_5);
			break;
		case ControlTile.Battery:
			o__dup101420(P_0, P_1, P_3, P_4);
			break;
		case ControlTile.Output:
			o__dup101419(P_0, P_1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.@if()), (P_3.D().Length > 0) ? P_3.D() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iA()), LucideIcon.Headphones, vec, false, true, IslandHit.CallOutput, P_4, P_5);
			break;
		case ControlTile.Microphone:
		{
			XE xE = this;
			SKCanvas sKCanvas = P_0;
			SKRect sKRect = P_1;
			string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.id());
			string text2;
			if (P_3.x().R())
			{
				text2 = (P_3.x().v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iO()));
			}
			else
			{
				text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iH());
			}
			xE.o__dup101419(sKCanvas, sKRect, text, text2, P_3.x().v() ? LucideIcon.MicOff : LucideIcon.Mic, vwD, P_3.x().v(), P_3.x().R(), IslandHit.MicToggle, P_4, P_5);
			break;
		}
		case ControlTile.Input:
			o__dup101419(P_0, P_1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iU()), (P_3.F().Length > 0) ? P_3.F() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iA()), LucideIcon.Mic, vec, false, true, IslandHit.CallInput, P_4, P_5);
			break;
		}
	}

	private void o__dup101418(SKCanvas P_0, SKRect P_1, IslandHit P_2, float P_3, bool P_4, bool P_5, LucideIcon P_6, string P_7, float P_8, SKPoint? P_9)
	{
		M m2 = default;
		m2.Rnb = P_0;
		m2.Rnj = P_6;
		m2.Rnn = P_1;
		m2.RnJ = P_8;
		m2.Rnz = this;
		m2.RnG = P_7;
		float num = (P_4 ? o__dup101486(P_2, K().o() == P_2 || o__dup101484(P_9, m2.Rnn)) : 0f);
		m2.Rnm = (P_4 ? 1f : 0.35f);
		SKRoundRect rect = new SKRoundRect(m2.Rnn, k__dup101774(18f));
		ven.Color = SKColors.White.WithAlpha((byte)((20f + 8f * num) * m2.RnJ * m2.Rnm));
		m2.Rnb.DrawRoundRect(rect, ven);
		float num2 = m2.Rnn.Bottom - m2.Rnn.Height * Math.Clamp(P_3, 0f, 1f);
		if (P_3 > 0.001f)
		{
			m2.Rnb.Save();
			m2.Rnb.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
			ven.Color = (P_5 ? SKColors.White.WithAlpha((byte)(85f * m2.RnJ * m2.Rnm)) : veu.WithAlpha((byte)(255f * m2.RnJ * m2.Rnm)));
			m2.Rnb.DrawRect(new SKRect(m2.Rnn.Left, num2, m2.Rnn.Right, m2.Rnn.Bottom), ven);
			m2.Rnb.Restore();
		}
		m2.RnP = m2.RnG.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od(), StringComparison.Ordinal);
		bool num3 = P_3 > 0.001f && !P_5;
		m2.Rnb.Save();
		if (num3)
		{
			m2.Rnb.ClipRect(new SKRect(m2.Rnn.Left, m2.Rnn.Top - 4f, m2.Rnn.Right, num2));
		}
		o__dup101624(veu, ref m2);
		m2.Rnb.Restore();
		if (num3)
		{
			m2.Rnb.Save();
			m2.Rnb.ClipRect(new SKRect(m2.Rnn.Left, num2, m2.Rnn.Right, m2.Rnn.Bottom + 4f));
			o__dup101624(veS, ref m2);
			m2.Rnb.Restore();
		}
		if (P_4)
		{
			o__dup101440(P_2, m2.Rnn);
		}
	}

	private void o__dup101419(SKCanvas P_0, SKRect P_1, string P_2, string P_3, LucideIcon P_4, SKColor P_5, bool P_6, bool P_7, IslandHit P_8, float P_9, SKPoint? P_10)
	{
		float num = (P_7 ? o__dup101486(P_8, o__dup101484(P_10, P_1)) : 0f);
		float num2 = (P_7 ? v__dup101660(P_8, o__dup101485(P_8, P_10, P_1)) : 0f);
		float num3 = (P_7 ? 1f : 0.35f);
		P_0.Save();
		float num4 = 1f - 0.05f * num2;
		P_0.Scale(num4, num4, P_1.MidX, P_1.MidY);
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(16f));
		ven.Color = SKColors.White.WithAlpha((byte)((18f + 10f * num) * P_9 * num3));
		P_0.DrawRoundRect(rect, ven);
		if (P_6)
		{
			ven.Color = P_5.WithAlpha((byte)(48f * P_9 * num3));
			P_0.DrawRoundRect(rect, ven);
		}
		SKPoint sKPoint = new SKPoint(P_1.Left + 19f, P_1.Top + 18f);
		ven.Color = (P_6 ? P_5.WithAlpha((byte)(255f * P_9 * num3)) : SKColors.White.WithAlpha((byte)(26f * P_9 * num3)));
		P_0.DrawCircle(sKPoint, 11.5f, ven);
		XM.o__dup101902(P_0, P_4, sKPoint.X, sKPoint.Y, 13f, (P_6 ? SKColors.White : veu).WithAlpha((byte)(255f * P_9 * num3)));
		vem.Color = veu.WithAlpha((byte)(240f * P_9 * num3));
		o__dup101595(P_0, v__dup101690(P_2, vAn, P_1.Width - 16f), P_1.Left + 9f, P_1.Bottom - 17f, SKTextAlign.Left, vAn, vem);
		vem.Color = o__dup101429(128, P_9 * num3);
		o__dup101595(P_0, v__dup101690(P_3, vAn, P_1.Width - 16f), P_1.Left + 9f, P_1.Bottom - 6f, SKTextAlign.Left, vAn, vem);
		P_0.Restore();
		if (P_7)
		{
			o__dup101440(P_8, P_1);
		}
	}

	private void o__dup101420(SKCanvas P_0, SKRect P_1, Xw P_2, float P_3)
	{
		ven.Color = SKColors.White.WithAlpha((byte)(18f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(16f)), ven);
		SKPoint sKPoint = new SKPoint(P_1.Left + 19f, P_1.Top + 18f);
		if (!P_2.N().o())
		{
			ven.Color = SKColors.White.WithAlpha((byte)(26f * P_3));
			P_0.DrawCircle(sKPoint, 11.5f, ven);
			XM.o__dup101902(P_0, LucideIcon.Zap, sKPoint.X, sKPoint.Y, 13f, veu.WithAlpha((byte)(224f * P_3)));
			vem.Color = veu.WithAlpha((byte)(240f * P_3));
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RP()), P_1.Left + 9f, P_1.Bottom - 17f, SKTextAlign.Left, vAn, vem);
			vem.Color = o__dup101429(128, P_3);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ic()), P_1.Left + 9f, P_1.Bottom - 6f, SKTextAlign.Left, vAn, vem);
		}
		else
		{
			bool flag = P_2.N().Q() || P_2.N().R();
			SKColor sKColor = o__dup101490(P_2.N().v(), flag);
			ven.Color = sKColor.WithAlpha((byte)(51f * P_3));
			P_0.DrawCircle(sKPoint, 11.5f, ven);
			XM.o__dup101902(P_0, flag ? LucideIcon.BatteryCharging : LucideIcon.Battery, sKPoint.X, sKPoint.Y, 14f, sKColor.WithAlpha((byte)(255f * P_3)));
			vem.Color = veu.WithAlpha((byte)(240f * P_3));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(P_2.N().v());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
			o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), P_1.Left + 9f, P_1.Bottom - 17f, SKTextAlign.Left, vdR, vem);
			string text;
			if (P_2.N().R())
			{
				text = (P_2.N().Q() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iu()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iI()));
			}
			else
			{
				text = ((P_2.C().Length > 0) ? P_2.C() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ih()));
			}
			vem.Color = o__dup101429(128, P_3);
			o__dup101595(P_0, v__dup101690(text, vAn, P_1.Width - 16f), P_1.Left + 9f, P_1.Bottom - 6f, SKTextAlign.Left, vAn, vem);
		}
	}

	private void o__dup101421(SKCanvas P_0, SKRect P_1, Xw P_2, float P_3, SKPoint? P_4)
	{
		if (P_2.l().Length == 0)
		{
			return;
		}
		int num = BM.vBr.Length;
		int num2 = 0;
		for (int num3 = 0; num3 < num; num3++)
		{
			if (P_2.l() == BM.vBr[num3].Name || (P_2.l() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sd() && BM.vBr[num3].Name == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.St()))
			{
				num2 = num3;
			}
		}
		if (veI < 0f)
		{
			veI = num2;
		}
		veI = v__dup101668(veI, num2, 14f, vwB);
		if (Q__dup101741(veI, num2))
		{
			F__dup101816(true);
		}
		else
		{
			veI = num2;
		}
		ven.Color = SKColors.White.WithAlpha((byte)(16f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(13f)), ven);
		float num4 = P_1.Width / (float)num;
		SKRect rect = SKRect.Create(P_1.Left + veI * num4 + 3f, P_1.Top + 3f, num4 - 6f, P_1.Height - 6f);
		ven.Color = veu.WithAlpha((byte)(255f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(10f)), ven);
		for (int num5 = 0; num5 < num; num5++)
		{
			SKRect sKRect = SKRect.Create(P_1.Left + (float)num5 * num4, P_1.Top, num4, P_1.Height);
			bool flag = MathF.Abs((float)num5 - veI) < 0.5f;
			if (!flag)
			{
				v__dup101661(P_0, SKRect.Inflate(sKRect, -3f, -3f), 10f, o__dup101486(IslandHit.PowerModeChip, o__dup101484(P_4, sKRect), num5) * 0.6f, P_3);
			}
			vem.Color = (flag ? veS : veu).WithAlpha((byte)((float)(flag ? 255 : 176) * P_3));
			o__dup101595(P_0, Zm.v__dup100570(BM.vBr[num5].Label), sKRect.MidX, sKRect.MidY + 4f, SKTextAlign.Center, vAn, vem);
			o__dup101440(IslandHit.PowerModeChip, sKRect, num5);
		}
	}

	private void o__dup101422(SKCanvas P_0, IslandHit P_1, float P_2, float P_3, float P_4, float P_5, bool P_6, float P_7, bool P_8 = false)
	{
		float num;
		if (P_6)
		{
			num = (P_8 ? 0.45f : 1f);
		}
		else
		{
			num = 0.35f;
		}
		SKRect rect = new SKRect(P_2, P_4 - 2.5f, P_3, P_4 + 2.5f);
		ven.Color = veq.WithAlpha((byte)(51f * P_7 * num));
		P_0.DrawRoundRect(new SKRoundRect(rect, 2.5f), ven);
		float num2 = P_2 + (P_3 - P_2) * Math.Clamp(P_5, 0f, 1f);
		if (num2 > P_2)
		{
			ven.Color = veu.WithAlpha((byte)(255f * P_7 * num));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(P_2, rect.Top, num2, rect.Bottom), 2.5f), ven);
		}
		ven.Color = p__dup101821().R().WithAlpha((byte)(255f * P_7 * num));
		P_0.DrawCircle(num2, P_4, 9.5f, ven);
		ven.Color = veu.WithAlpha((byte)(255f * P_7 * num));
		P_0.DrawCircle(num2, P_4, 7f, ven);
		if (P_6)
		{
			o__dup101440(P_1, new SKRect(P_2 - 7f, P_4 - 14f, P_3 + 7f, P_4 + 14f));
		}
	}

	private void o__dup101423(SKCanvas P_0, SKRect P_1, string P_2, bool P_3, bool P_4, IslandHit P_5, float P_6)
	{
		v__dup101647(P_0, P_1, P_2, P_3, P_4 ? 1f : 0.35f, P_6);
		if (P_4)
		{
			o__dup101440(P_5, P_1);
		}
	}

	private void v__dup101647(SKCanvas P_0, SKRect P_1, string P_2, bool P_3, float P_4, float P_5)
	{
		float num = MathF.Min(P_1.Height / 2f, 12f);
		if (P_3)
		{
			ven.Color = veu.WithAlpha((byte)(255f * P_5 * P_4));
			P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(num)), ven);
		}
		else
		{
			o__dup101424(P_0, P_1, num, P_5 * P_4);
		}
		vem.Color = (P_3 ? veS : veu).WithAlpha((byte)((float)(P_3 ? 255 : 230) * P_5 * P_4));
		o__dup101595(P_0, P_2, P_1.MidX, P_1.MidY + 4f, SKTextAlign.Center, vAn, vem);
	}

	private void o__dup101424(SKCanvas P_0, SKRect P_1, float P_2, float P_3)
	{
		vez.StrokeWidth = 1f;
		vez.Color = veu.WithAlpha((byte)(46f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.5f, -0.5f), k__dup101774(P_2)), vez);
	}

	private void o__dup101425(SKCanvas P_0, float P_1, float P_2, float P_3)
	{
		XM.o__dup101902(P_0, LucideIcon.Sun, P_1, P_2, 18f, veu.WithAlpha((byte)(255f * P_3)));
	}

	private void o__dup101426(SKCanvas P_0, float P_1, float P_2, bool P_3, float P_4, float P_5)
	{
		LucideIcon lucideIcon;
		if (P_3)
		{
			lucideIcon = LucideIcon.VolumeX;
		}
		else if (P_4 > 0.66f)
		{
			lucideIcon = LucideIcon.Volume;
		}
		else
		{
			lucideIcon = ((P_4 > 0.01f) ? LucideIcon.Volume1 : LucideIcon.VolumeX);
		}
		XM.o__dup101902(P_0, lucideIcon, P_1 + 7f, P_2, 18f, veu.WithAlpha((byte)(255f * P_5)));
	}

	public float o__dup101427(IslandHit P_0, float P_1, float P_2)
	{
		SKPoint sKPoint = v__dup101649(P_1, P_2);
		foreach (var (xW, sKRect) in vtv)
		{
			if (xW.o() == P_0)
			{
				if (veh.Contains(P_0))
				{
					return Math.Clamp(1f - (sKPoint.Y - sKRect.Top) / sKRect.Height, 0f, 1f);
				}
				return Math.Clamp((sKPoint.X - (sKRect.Left + 7f)) / (sKRect.Width - 14f), 0f, 1f);
			}
		}
		return -1f;
	}

	private void X__dup101788(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		if (P_3.h().Count != 0)
		{
			WX wX = P_3.h()[0];
			float num = P_1.Left + 20f;
			float midY = P_1.MidY;
			R__dup101702(P_0, num, midY, 8f, P_2);
			string text = ((wX.R() > 0.0) ? (BY.v__dup101282(wX.R()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Af() + WN.o__dup212(wX.Q())) : WN.o__dup212(wX.Q()));
			vem.Color = o__dup101429(153, P_2);
			float num2 = o__dup101596(vAn, text);
			o__dup101595(P_0, text, P_1.Right - 14f, midY + 4f, SKTextAlign.Right, vAn, vem);
			string text2;
			if (P_3.h().Count <= 1)
			{
				text2 = wX.o();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler.AppendFormatted(P_3.h().Count);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iS());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text3 = text2;
			float num3 = num + 14f;
			vem.Color = veu.WithAlpha((byte)(255f * P_2));
			string text4 = Wk.o__dup165(wX.v());
			float num4 = o__dup101596(vAn, text4);
			o__dup101595(P_0, v__dup101690(text3, vAj, P_1.Right - 22f - num2 - num4 - 8f - num3), num3, midY + 5f, SKTextAlign.Left, vAj, vem);
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, text4, P_1.Right - 22f - num2, midY + 4f, SKTextAlign.Right, vAn, vem);
		}
	}

	private void R__dup101702(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4)
	{
		XM.o__dup101902(P_0, LucideIcon.Video, P_1, P_2, P_3 * 2.1f, t().WithAlpha((byte)(240f * P_4)));
	}

	private void o__dup101428(SKCanvas P_0, SKRect P_1, float P_2, Xv P_3)
	{
		byte alpha = (byte)(255f * P_2);
		vv vv2 = P_3.B();
		float midY = P_1.MidY;
		SKRect rect = SKRect.Create(P_1.Left + 12f, midY - 9f, 18f, 18f);
		ven.Color = new SKColor(vv2.o(), vv2.v(), vv2.R(), alpha);
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(6f)), ven);
		vez.StrokeWidth = 1f;
		vez.Color = veu.WithAlpha((byte)(80f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(6f)), vez);
		vem.Color = t().WithAlpha((byte)(192f * P_2));
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iK());
		float num = o__dup101596(vAn, text);
		o__dup101595(P_0, text, P_1.Right - 14f, midY + 4f, SKTextAlign.Right, vAn, vem);
		float num2 = rect.Right + 10f;
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, vv2.Q(), num2, midY + 5f, SKTextAlign.Left, vAj, vem);
		num2 += o__dup101596(vAj, vv2.Q()) + 10f;
		vem.Color = o__dup101429(160, P_2);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iV());
		defaultInterpolatedStringHandler.AppendFormatted(vv2.o());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(vv2.v());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(vv2.R());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
		o__dup101595(P_0, v__dup101690(defaultInterpolatedStringHandler.ToStringAndClear(), vAn, P_1.Right - 22f - num - num2), num2, midY + 4f, SKTextAlign.Left, vAn, vem);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Z__dup101793()
	{
		return ves;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q__dup101730(bool P_0)
	{
		ves = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool N__dup101798()
	{
		return veY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E__dup101749(bool P_0)
	{
		veY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool l__dup101802()
	{
		return veL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W__dup101764(bool P_0)
	{
		veL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool C__dup101806()
	{
		return vey;
	}

	[SpecialName]
	[CompilerGenerated]
	public void k__dup101773(bool P_0)
	{
		vey = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool M__dup101809()
	{
		return ver;
	}

	[SpecialName]
	[CompilerGenerated]
	public void B__dup101782(bool P_0)
	{
		ver = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool D__dup101812()
	{
		return veT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void X__dup101789(bool P_0)
	{
		veT = P_0;
	}

	private SKColor o__dup101429(int P_0, float P_1)
	{
		return veV.WithAlpha((byte)((float)(Z__dup101793() ? Math.Max(P_0, 224) : P_0) * P_1));
	}

	private SKPaint o__dup101430(SKColor P_0)
	{
		veG.Color = P_0;
		return veG;
	}

	private SKPaint o__dup101431(float P_0, SKColor P_1)
	{
		int num = Math.Max(1, (int)MathF.Round(P_0 * 4f));
		if (!vto.TryGetValue(num, out SKMaskFilter value))
		{
			if (vto.Count >= 64)
			{
				F__dup101815();
			}
			value = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, (float)num / 4f);
			vto[num] = value;
		}
		veP.MaskFilter = value;
		veP.Color = P_1;
		return veP;
	}

	private void F__dup101815()
	{
		veP.MaskFilter = null;
		foreach (SKMaskFilter value in vto.Values)
		{
			value.Dispose();
		}
		vto.Clear();
	}

	public XE(XR P_0)
	{
		vej = P_0;
		vl();
		veJ = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = 1f,
			Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 20)
		};
	}

	[SpecialName]
	[CompilerGenerated]
	public bool x__dup101818()
	{
		return vtR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Z__dup101794(bool P_0)
	{
		vtR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public XH p__dup101821()
	{
		return vtE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101432(XH P_0)
	{
		vtE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kW? g__dup101824()
	{
		return vtW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101433(kW? P_0)
	{
		vtW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool a__dup101827()
	{
		return vtk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void N__dup101799(bool P_0)
	{
		vtk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool e()
	{
		return vtB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void l__dup101803(bool P_0)
	{
		vtB = P_0;
	}

	[SpecialName]
	private SKColor t()
	{
		return p__dup101821().E();
	}

	[SpecialName]
	[CompilerGenerated]
	public float w()
	{
		return vtX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup101703(float P_0)
	{
		vtX = P_0;
	}

	private float o__dup101434(XQ P_0)
	{
		return 1f + (w() - 1f) * P_0.T();
	}

	[SpecialName]
	[CompilerGenerated]
	public IslandSide f()
	{
		return vtl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101435(IslandSide P_0)
	{
		vtl = P_0;
	}

	[SpecialName]
	public float A()
	{
		return vej.Q();
	}

	[SpecialName]
	[CompilerGenerated]
	public float d()
	{
		return vtC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q__dup101731(float P_0)
	{
		vtC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float O()
	{
		return vtM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E__dup101750(float P_0)
	{
		vtM = P_0;
	}

	[SpecialName]
	private bool H()
	{
		return f() != IslandSide.Top;
	}

	private static SKRect o__dup101436(SKRect P_0)
	{
		return P_0;
	}

	private SKPoint o__dup101437(SKRect P_0, float P_1)
	{
		return f() switch
		{
			IslandSide.Left => new SKPoint(P_0.Left, P_0.MidY), 
			IslandSide.Right => new SKPoint(P_0.Right, P_0.MidY), 
			_ => new SKPoint(P_1 / 2f, P_0.Top), 
		};
	}

	public SKRect o__dup101438(XQ P_0, float P_1)
	{
		SKRect sKRect = R__dup101704(P_0, P_1);
		float num = o__dup101434(P_0);
		if (num == 1f)
		{
			return sKRect;
		}
		SKPoint sKPoint = o__dup101437(sKRect, P_1);
		return new SKRect(sKPoint.X + (sKRect.Left - sKPoint.X) * num, sKPoint.Y + (sKRect.Top - sKPoint.Y) * num, sKPoint.X + (sKRect.Right - sKPoint.X) * num, sKPoint.Y + (sKRect.Bottom - sKPoint.Y) * num);
	}

	public SKRect o__dup101439(float P_0, float P_1, float P_2, float P_3)
	{
		if (!H())
		{
			return SKRect.Create((P_3 - P_0) / 2f, 0f, P_0, P_2 + P_1);
		}
		float num = RS.o(d(), P_1, O(), vej.vA());
		if (f() != IslandSide.Left)
		{
			return SKRect.Create(P_3 - vej.Q() - P_2 - P_0, num, P_2 + P_0, P_1);
		}
		return SKRect.Create(vej.Q(), num, P_2 + P_0, P_1);
	}

	public (SKRect Rect, float Radius, bool Notch, bool Visible) v__dup101648(XQ model, float P_1)
	{
		SKRect sKRect = o__dup101438(model, P_1);
		bool item = model.o() != IslandMode.Hidden || !v__dup101653(sKRect);
		float item2 = MathF.Min(model.r() * o__dup101434(model), MathF.Min(sKRect.Width, sKRect.Height) / 2f);
		return (Rect: sKRect, Radius: item2, Notch: Q__dup101732(model) > 0.01f, Visible: item);
	}

	private SKPoint v__dup101649(float P_0, float P_1)
	{
		if (vtZ != 1f)
		{
			return new SKPoint(vtN.X + (P_0 - vtN.X) / vtZ, vtN.Y + (P_1 - vtN.Y) / vtZ);
		}
		return new SKPoint(P_0, P_1);
	}

	private SKRect R__dup101704(XQ P_0, float P_1)
	{
		float num = P_0.S() * P_0.z();
		float num2 = P_0.K() * P_0.z();
		float num3 = ((P_0.s() && P_0.V() < 1f) ? 0f : P_0.V());
		if (H())
		{
			float num4 = RS.o(d(), num2, O(), vej.vA());
			float num5 = ((f() == IslandSide.Left) ? (vej.Q() + num3) : (P_1 - vej.Q() - num3 - num));
			return new SKRect(num5, num4, num5 + num, num4 + num2);
		}
		float num6 = (P_1 - num) / 2f;
		return new SKRect(num6, num3, num6 + num, num3 + num2);
	}

	public XW R__dup101705(float P_0, float P_1)
	{
		SKPoint sKPoint = v__dup101649(P_0, P_1);
		float num = sKPoint.X;
		P_1 = sKPoint.Y;
		P_0 = num;
		XW result = XW.vdm;
		for (int num2 = vtv.Count - 1; num2 >= 0; num2--)
		{
			var (xW, sKRect) = vtv[num2];
			if (sKRect.Contains(P_0, P_1))
			{
				if (xW.o() != IslandHit.Body)
				{
					return xW;
				}
				result = xW;
			}
		}
		return result;
	}

	public double W__dup101765(float P_0)
	{
		P_0 = v__dup101649(P_0, 0f).X;
		foreach (var (xW, sKRect) in vtv)
		{
			if (xW.o() == IslandHit.Progress)
			{
				return Math.Clamp((P_0 - sKRect.Left) / sKRect.Width, 0f, 1f);
			}
		}
		return -1.0;
	}

	private void o__dup101440(IslandHit P_0, SKRect P_1, int P_2 = 0)
	{
		vtv.Add((new XW(P_0, P_2), P_1));
	}

	[SpecialName]
	[CompilerGenerated]
	public bool U()
	{
		return vtD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void C__dup101807(bool P_0)
	{
		vtD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public StripBackground c()
	{
		return vtF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101441(StripBackground P_0)
	{
		vtF = P_0;
	}

	private IslandSurface v__dup101650(XQ P_0)
	{
		return Ra.o(c(), p__dup101821().Q(), P_0.W(), P_0.o() == IslandMode.Overlay, U());
	}

	public void R__dup101706(XQ P_0)
	{
		vtx = v__dup101650(P_0) == IslandSurface.Clear;
	}

	private float k__dup101774(float P_0)
	{
		return P_0 * vtp;
	}

	public void o__dup101442(SKCanvas P_0, float P_1, float P_2, XQ P_3, kj P_4, SKImage? artwork, Xv P_6, XF P_7, DateTimeOffset P_8, double P_9)
	{
		o__dup101483(P_9);
		o__dup101482(P_3.B());
		vtp = Math.Clamp(P_3.y(), 0f, 1f);
		vtv.Clear();
		int count = P_0.Save();
		try
		{
			v__dup101651(P_0, P_1, P_2, P_3, P_4, artwork, P_6, P_7, P_8, P_9);
		}
		finally
		{
			P_0.RestoreToCount(count);
			ven.Shader = null;
			vez.PathEffect = null;
		}
	}

	private void v__dup101651(SKCanvas P_0, float P_1, float P_2, XQ P_3, kj P_4, SKImage? artwork, Xv P_6, XF P_7, DateTimeOffset P_8, double P_9)
	{
		P_0.Scale(P_1);
		SKRect sKRect = R__dup101704(P_3, P_2);
		vtZ = o__dup101434(P_3);
		vtN = o__dup101437(sKRect, P_2);
		if (vtZ != 1f)
		{
			P_0.Scale(vtZ, vtZ, vtN.X, vtN.Y);
		}
		if (P_3.o() == IslandMode.Hidden && v__dup101653(sKRect))
		{
			return;
		}
		float num = P_3.r();
		float num2 = Q__dup101732(P_3);
		SKRect sKRect2 = o__dup101436(sKRect);
		SKPath sKPath = o__dup101444(ref vta, ref vtt, sKRect2, num, num2, f());
		o__dup101440(IslandHit.Body, sKRect);
		IslandSurface islandSurface = v__dup101650(P_3);
		vtx = islandSurface == IslandSurface.Clear;
		bool flag = islandSurface == IslandSurface.Black;
		bool flag2 = p__dup101821().Q() && islandSurface == IslandSurface.Theme;
		if (!vtx && (!flag2 || !o__dup101489(P_0, sKPath, sKRect2, num, num2)))
		{
			ven.Color = (flag ? vei : p__dup101821().R());
			P_0.DrawPath(sKPath, ven);
			if (flag2)
			{
				o__dup101447(P_0, sKPath, sKRect2);
			}
		}
		P_0.Save();
		P_0.ClipPath(sKPath, SKClipOperation.Intersect, antialias: true);
		if (P_3.o() == IslandMode.Expanded)
		{
			o__dup101461(P_0, sKRect, P_3.T());
		}
		o__dup101458(P_3, P_6);
		bool flag3 = P_3.B() == CardPanel.Media || P_3.o() != IslandMode.Expanded;
		if (P_3.c())
		{
			if (P_3.b() > 0.001f && P_3.o() == IslandMode.Compact)
			{
				if (H())
				{
					E__dup101759(P_0, sKRect, P_3.b());
				}
				else
				{
					k__dup101778(P_0, sKRect, P_3.b());
				}
			}
		}
		else if (P_3.o() == IslandMode.Overlay || (P_3.o() != IslandMode.Expanded && P_3.W() && P_3.i() < 0.999f))
		{
			o__dup101558(P_0, sKRect, P_3, P_7, P_8, P_2 - vej.Q() * 2f);
		}
		else if (P_4.v() && P_3.i() < 0.999f)
		{
			bool flag4 = P_3.Q() && P_7.J().o() != IdleFaceKind.Empty;
			float num3 = RT.o(flag4, P_3.B() == CardPanel.Media, flag3, P_3.T(), P_3.b(), P_3.i());
			o__dup101522(P_3, P_4, artwork);
			o__dup101525(P_0, sKRect, P_3, flag3, flag4);
			if (num3 > 0.001f)
			{
				o__dup101448(P_0, sKRect, P_3, artwork, num3);
			}
			if (P_3.b() > 0.001f)
			{
				if (flag4)
				{
					o__dup101499(P_0, sKRect, P_3.b(), P_7, P_8);
				}
				else
				{
					o__dup101450(P_0, sKRect, P_3, P_4, P_7, P_9);
				}
			}
			if ((P_3.j() > 0.001f) & flag3)
			{
				o__dup101528(P_0, sKRect, P_3, P_4, P_8);
			}
		}
		else if (!P_4.v() && P_3.b() > 0.001f && P_3.o() == IslandMode.Idle && P_3.k() == LiveActivity.None && !P_7.l().k() && P_7.J().o() != IdleFaceKind.Empty)
		{
			o__dup101499(P_0, sKRect, P_3.b(), P_7, P_8);
		}
		else
		{
			bool flag5 = !P_4.v() && P_3.b() > 0.001f;
			if (flag5)
			{
				IslandMode islandMode = P_3.o();
				bool flag6 = (uint)islandMode <= 1u;
				flag5 = flag6;
			}
			if (flag5 && H())
			{
				o__dup101585(P_0, sKRect, P_3.b(), P_3.k(), P_7, P_9);
			}
			else
			{
				flag5 = !P_4.v() && P_3.b() > 0.001f;
				if (flag5)
				{
					IslandMode islandMode = P_3.o();
					bool flag6 = (uint)islandMode <= 1u;
					flag5 = flag6;
				}
				if (flag5)
				{
					switch (P_3.k())
					{
					case LiveActivity.Call:
						o__dup101336(P_0, sKRect, P_3.b(), P_7);
						break;
					case LiveActivity.Download:
						v__dup101627(P_0, sKRect, P_3.b(), P_7);
						break;
					case LiveActivity.Export:
						X__dup101788(P_0, sKRect, P_3.b(), P_7);
						break;
					case LiveActivity.Recording:
						o__dup101337(P_0, sKRect, P_3.b(), P_7, P_9);
						break;
					case LiveActivity.Agent:
						v__dup101631(P_0, sKRect, P_3.b(), P_7, P_9);
						break;
					default:
						if (P_7.l().k())
						{
							M__dup101811(P_0, sKRect, P_3.b(), P_7);
						}
						break;
					}
				}
			}
		}
		if (P_3.o() == IslandMode.Idle && P_3.k() == LiveActivity.None && P_3.b() > 0.001f)
		{
			o__dup101340(P_0, H() ? SKRect.Create(sKRect.Left, sKRect.Bottom - sKRect.Width, sKRect.Width + 12f - sKRect.Width / 2f, sKRect.Width) : sKRect, P_3.b(), P_7.I());
		}
		if (P_3.o() == IslandMode.Expanded && P_3.j() > 0.001f)
		{
			int count = P_0.Save();
			try
			{
				switch (P_3.B())
				{
				case CardPanel.Shelf:
					D__dup101814(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Clipboard:
					k__dup101772(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Notifications:
					C__dup101808(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Web:
					p__dup101823(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Widgets:
					Q__dup101746(P_0, sKRect, P_3.j(), P_7, P_8);
					break;
				case CardPanel.Call:
					E__dup101747(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Tiles:
					x__dup101820(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Controls:
					B__dup101781(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Launcher:
				{
					CaptureKind? captureKind = P_3.vR();
					if (captureKind.HasValue)
					{
						CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
						o__dup101379(P_0, sKRect, P_3.j(), P_7, P_3, valueOrDefault);
					}
					else
					{
						N__dup101800(P_0, sKRect, P_3.j(), P_7);
					}
					break;
				}
				case CardPanel.Chat:
					W__dup101763(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Agents:
					Q__dup101728(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Deck:
					Z__dup101795(P_0, sKRect, P_3.j(), P_7);
					break;
				case CardPanel.Phone:
					break;
				}
			}
			catch (Exception ex)
			{
				o__dup101443(P_3.B().ToString(), ex);
			}
			finally
			{
				P_0.RestoreToCount(count);
			}
			o__dup101453(P_0, sKRect, P_3, P_3.j(), P_7.U().v());
			R__dup101697(P_0, sKRect, P_3.j(), P_7);
		}
		if (P_3.i() > 0.001f)
		{
			int count2 = P_0.Save();
			try
			{
				if (P_3.I())
				{
					W__dup101769(P_0, sKRect, P_3.i());
				}
				else
				{
					v__dup101652(P_0, sKRect, P_3.i(), P_6);
				}
			}
			catch (Exception ex2)
			{
				o__dup101443(P_3.I() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iL() : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.@is() + P_6.o().ToString() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iY()), ex2);
			}
			finally
			{
				P_0.RestoreToCount(count2);
			}
		}
		P_0.Restore();
		if (vtx)
		{
			o__dup101459(P_0, sKRect);
			return;
		}
		float num4 = (flag2 ? (R__dup101711(sKRect) * ((H() && (object)QHT != null) ? 0.4f : 1f)) : 1f);
		SKPaint sKPaint = veJ;
		SKColor? sKColor = p__dup101821().W();
		SKColor color;
		if (sKColor.HasValue)
		{
			SKColor valueOrDefault2 = sKColor.GetValueOrDefault();
			if (flag2 || !p__dup101821().Q())
			{
				color = valueOrDefault2.WithAlpha((byte)((float)(flag2 ? 102 : 76) * num4));
				goto IL_0dfe;
			}
		}
		color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)((float)(flag2 ? 46 : 20) * num4));
		goto IL_0dfe;
		IL_0dfe:
		sKPaint.Color = color;
		SKPath path = o__dup101444(ref vte, ref vtw, SKRect.Inflate(sKRect2, -0.5f, -0.5f), MathF.Max(0f, num - 0.5f), num2, f());
		if (num2 > 0f)
		{
			float num5 = MathF.Min(num2, ((H() ? sKRect.Width : sKRect.Height) - 1f) / 2f);
			P_0.Save();
			P_0.ClipRect(f() switch
			{
				IslandSide.Left => new SKRect(sKRect.Left, sKRect.Top + 0.5f - num5 + 1f, sKRect.Right + 2f, sKRect.Bottom - 0.5f + num5 - 1f), 
				IslandSide.Right => new SKRect(sKRect.Left - 2f, sKRect.Top + 0.5f - num5 + 1f, sKRect.Right, sKRect.Bottom - 0.5f + num5 - 1f), 
				_ => new SKRect(sKRect.Left + 0.5f - num5 + 1f, sKRect.Top, sKRect.Right - 0.5f + num5 - 1f, sKRect.Bottom + 2f), 
			});
			P_0.DrawPath(path, veJ);
			P_0.Restore();
		}
		else
		{
			P_0.DrawPath(path, veJ);
		}
		o__dup101459(P_0, sKRect);
	}

	private void v__dup101652(SKCanvas P_0, SKRect P_1, float P_2, Xv P_3)
	{
		bool flag = H() && P_1.Height > P_1.Width;
		switch (P_3.o())
		{
		case HudKind.Volume:
			if (flag)
			{
				float num = (P_3.v().v() ? 0f : Math.Clamp(P_3.v().o(), 0f, 1f));
				XE xE = this;
				SKCanvas sKCanvas = P_0;
				SKRect sKRect = P_1;
				float num2 = P_2;
				LucideIcon lucideIcon;
				if (num <= 0.01f)
				{
					lucideIcon = LucideIcon.VolumeX;
				}
				else
				{
					lucideIcon = ((num > 0.66f) ? LucideIcon.Volume : LucideIcon.Volume1);
				}
				xE.o__dup101587(sKCanvas, sKRect, num2, lucideIcon, num);
			}
			else
			{
				o__dup101491(P_0, P_1, P_2, P_3.v());
			}
			break;
		case HudKind.Brightness:
			if (flag)
			{
				o__dup101587(P_0, P_1, P_2, LucideIcon.Sun, (float)Math.Clamp(P_3.Q().v(), 0, 100) / 100f);
			}
			else
			{
				o__dup101492(P_0, P_1, P_2, P_3.Q());
			}
			break;
		case HudKind.DeviceConnected:
		case HudKind.DeviceDisconnected:
			E__dup101753(P_0, P_1, P_2, P_3);
			break;
		case HudKind.Notification:
			R__dup101712(P_0, P_1, P_2, P_3);
			break;
		case HudKind.Welcome:
			v__dup101662(P_0, P_1, P_2);
			break;
		case HudKind.Reminder:
			k__dup101777(P_0, P_1, P_2, P_3);
			break;
		case HudKind.TimerDone:
		case HudKind.Copied:
		case HudKind.DownloadDone:
			Q__dup101738(P_0, P_1, P_2, P_3);
			break;
		case HudKind.MicMuted:
		case HudKind.MicLive:
			o__dup101497(P_0, P_1, P_2, P_3.o() == HudKind.MicMuted);
			break;
		case HudKind.Color:
			o__dup101428(P_0, P_1, P_2, P_3);
			break;
		case HudKind.LockKey:
			o__dup101498(P_0, P_1, P_2, P_3.X());
			break;
		default:
			W__dup101766(P_0, P_1, P_2, P_3);
			break;
		}
	}

	private void o__dup101443(string P_0, Exception P_1)
	{
		ven.Shader = null;
		vez.PathEffect = null;
		if (vtg.Add((P_0, P_1.GetType())))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iy());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cf());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static SKPath o__dup101444(ref SKPath? path, ref (SKRect Rect, float Radius, float Flare, IslandSide Side) madeFor, SKRect P_2, float P_3, float P_4, IslandSide P_5)
	{
		if (path != null)
		{
			(SKRect, float, float, IslandSide) tuple = madeFor;
			if (tuple.Item1 == P_2 && tuple.Item2 == P_3 && tuple.Item3 == P_4 && tuple.Item4 == P_5)
			{
				return path;
			}
		}
		path?.Dispose();
		path = o__dup101445(P_2, P_3, P_4, P_5);
		madeFor = (Rect: P_2, Radius: P_3, Flare: P_4, Side: P_5);
		return path;
	}

	private bool v__dup101653(SKRect P_0)
	{
		return (H() ? P_0.Width : P_0.Height) < 0.75f;
	}

	private static SKPath o__dup101445(SKRect P_0, float P_1, float P_2, IslandSide P_3)
	{
		if (P_3 == IslandSide.Top || P_2 <= 0.01f)
		{
			return o__dup101446(P_0, P_1, P_2);
		}
		SKPath sKPath = o__dup101446(SKRect.Create(0f, 0f, P_0.Height, P_0.Width), P_1, P_2);
		sKPath.Transform(in ILSpyHelper_AsRefReadOnly((P_3 == IslandSide.Left) ? new SKMatrix(0f, 1f, P_0.Left, 1f, 0f, P_0.Top, 0f, 0f, 1f) : new SKMatrix(0f, -1f, P_0.Right, 1f, 0f, P_0.Top, 0f, 0f, 1f)));
		return sKPath;
		static ref readonly T ILSpyHelper_AsRefReadOnly<T>(in T temp)
		{
			//ILSpy generated this function to help ensure overload resolution can pick the overload using 'in'
			return ref temp;
		}
	}

	private float Q__dup101732(XQ P_0)
	{
		if (!P_0.s())
		{
			return 0f;
		}
		float num = 1f - Math.Clamp(P_0.V() / MathF.Max(1f, P_0.Y()), 0f, 1f);
		return vej.R() * num;
	}

	private static SKPath o__dup101446(SKRect P_0, float P_1, float P_2)
	{
		SKPath sKPath = new SKPath();
		if (P_2 <= 0.01f)
		{
			sKPath.AddRoundRect(new SKRoundRect(P_0, P_1));
			return sKPath;
		}
		float left = P_0.Left;
		float top = P_0.Top;
		float right = P_0.Right;
		float bottom = P_0.Bottom;
		float num = right;
		float num2 = top;
		float num3 = left;
		float num4 = MathF.Min(P_1, MathF.Min(P_0.Width, P_0.Height) / 2f);
		float num5 = MathF.Min(P_2, (bottom - num2) / 2f);
		sKPath.MoveTo(num3 - num5, num2 - 4f);
		sKPath.LineTo(num3 - num5, num2);
		sKPath.ArcTo(new SKRect(num3 - 2f * num5, num2, num3, num2 + 2f * num5), -90f, 90f, forceMoveTo: false);
		sKPath.LineTo(num3, bottom - num4);
		sKPath.ArcTo(new SKRect(num3, bottom - 2f * num4, num3 + 2f * num4, bottom), 180f, -90f, forceMoveTo: false);
		sKPath.LineTo(num - num4, bottom);
		sKPath.ArcTo(new SKRect(num - 2f * num4, bottom - 2f * num4, num, bottom), 90f, -90f, forceMoveTo: false);
		sKPath.LineTo(num, num2 + num5);
		sKPath.ArcTo(new SKRect(num, num2, num + 2f * num5, num2 + 2f * num5), 180f, 90f, forceMoveTo: false);
		sKPath.LineTo(num + num5, num2 - 4f);
		sKPath.Close();
		return sKPath;
	}

	private void o__dup101447(SKCanvas P_0, SKPath P_1, SKRect P_2, bool P_3 = false)
	{
		IslandSide islandSide = ((!P_3) ? f() : IslandSide.Top);
		if (vtA != null)
		{
			(SKRect, IslandSide) tuple = vtd;
			SKRect sKRect = P_2;
			IslandSide islandSide2 = islandSide;
			if (!(tuple.Item1 != sKRect) && tuple.Item2 == islandSide2)
			{
				goto IL_0291;
			}
		}
		SKShader sKShader = vtA;
		(SKPoint, SKPoint) tuple2 = islandSide switch
		{
			IslandSide.Left => (new SKPoint(P_2.Left, P_2.Top), new SKPoint(P_2.Left + P_2.Width * 0.55f, P_2.Top)), 
			IslandSide.Right => (new SKPoint(P_2.Right, P_2.Top), new SKPoint(P_2.Right - P_2.Width * 0.55f, P_2.Top)), 
			_ => (new SKPoint(P_2.Left, P_2.Top), new SKPoint(P_2.Left, P_2.Top + P_2.Height * 0.55f)), 
		};
		SKPoint item = tuple2.Item1;
		SKPoint item2 = tuple2.Item2;
		float num = ((islandSide == IslandSide.Top) ? P_2.Height : P_2.Width);
		byte alpha = (byte)(38f * Math.Clamp((num - 4f) / 16f, 0.2f, 1f));
		vtA = SKShader.CreateLinearGradient(item, item2, new SKColor[2]
		{
			new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, alpha),
			new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0)
		}, SKShaderTileMode.Clamp);
		vtf.Shader = vtA;
		sKShader?.Dispose();
		vtd = (Rect: P_2, Side: islandSide);
		goto IL_0291;
		IL_0291:
		P_0.DrawPath(P_1, vtf);
	}

	private void o__dup101448(SKCanvas P_0, SKRect P_1, XQ P_2, SKImage? artwork, float P_4)
	{
		float num = P_2.J();
		RY rY = P_2.n();
		SKRect sKRect = new SKRect(P_1.Left + rY.o(), P_1.Top + rY.v(), P_1.Left + rY.o() + num, P_1.Top + rY.v() + num);
		SKRoundRect rect = new SKRoundRect(sKRect, k__dup101774(P_2.m()));
		P_0.Save();
		o__dup101527(P_0, sKRect, P_2);
		if (artwork == null)
		{
			ven.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(31f * P_4));
			P_0.DrawRoundRect(rect, ven);
			P_0.Restore();
			return;
		}
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		if (P_4 < 0.999f)
		{
			P_0.DrawImage(artwork, o__dup101449(artwork, sKRect), veb, o__dup101430(veu.WithAlpha((byte)(255f * P_4))));
		}
		else
		{
			P_0.DrawImage(artwork, o__dup101449(artwork, sKRect), veb);
		}
		float num2 = E__dup101755(P_2);
		if (num2 > 0.003f)
		{
			ven.Color = SKColors.Black.WithAlpha((byte)(255f * num2 * P_4));
			P_0.DrawRect(sKRect, ven);
		}
		P_0.Restore();
	}

	private static SKRect o__dup101449(SKImage P_0, SKRect P_1)
	{
		float num = MathF.Max(P_1.Width / (float)P_0.Width, P_1.Height / (float)P_0.Height);
		float num2 = (float)P_0.Width * num;
		float num3 = (float)P_0.Height * num;
		float num4 = P_1.MidX - num2 / 2f;
		float num5 = P_1.MidY - num3 / 2f;
		return new SKRect(num4, num5, num4 + num2, num5 + num3);
	}

	private void o__dup101450(SKCanvas P_0, SKRect P_1, XQ P_2, kj P_3, XF P_4, double P_5)
	{
		if (H())
		{
			v__dup101688(P_0, P_1, P_2, P_3, P_4, P_5);
			return;
		}
		float num = P_2.b();
		float num2 = P_1.Right - vej.vB() - 4f;
		if (P_2.F())
		{
			float num3 = (P_4.l().k() ? o__dup101554(P_4) : 24f);
			o__dup101452(P_0, P_1, P_3, num, P_2.vt(), num2 - num3 - 10f);
		}
		if (P_4.l().k())
		{
			o__dup101553(P_0, num2, P_1.MidY, num, P_4, true);
		}
		else if (l__dup101802())
		{
			v__dup101654(P_0, P_1, num2, num, P_3, P_5);
		}
		else
		{
			o__dup101451(P_0, P_1, num2, num, P_3, P_5);
		}
	}

	private void o__dup101451(SKCanvas P_0, SKRect P_1, float P_2, float P_3, kj P_4, double P_5)
	{
		float num = P_1.MidY + 8.25f;
		ven.Color = vv().WithAlpha((byte)(255f * P_3));
		for (int num2 = 0; num2 < 4; num2++)
		{
			double num3 = P_5 * (1.6 + (double)num2 * 0.37) + (double)num2 * 1.3;
			int num4 = Math.Clamp((int)MathF.Round(((!P_4.R()) ? 0f : (N__dup101798() ? (0.45f + 0.15f * (float)(num2 % 2)) : (0.35f + 0.65f * (float)(0.5 + 0.5 * Math.Sin(num3) * Math.Cos(num3 * 0.53))))) * 4f), 1, 4);
			float num5 = P_2 - (float)(4 - num2) * 5.5f;
			for (int num6 = 0; num6 < num4; num6++)
			{
				float num7 = num - (float)(num6 + 1) * 3f - (float)num6 * 1.5f;
				P_0.DrawRect(SKRect.Create(num5, num7, 3f, 3f), ven);
			}
		}
	}

	private void o__dup101452(SKCanvas P_0, SKRect P_1, kj P_2, float P_3, float P_4, float P_5)
	{
		float num = P_1.Left + P_4 + vej.vk() + 8f;
		float num2 = P_5 - num;
		if (!(num2 < 36f) && P_2.Q().Length != 0)
		{
			float num3 = P_1.MidY + 4.5f;
			string text = v__dup101690(P_2.Q(), vAj, num2);
			vem.Color = veu.WithAlpha((byte)(240f * P_3));
			o__dup101595(P_0, text, num, num3, SKTextAlign.Left, vAj, vem);
			float num4 = o__dup101596(vAj, text);
			float num5 = num2 - num4 - 7f;
			if (P_2.E().Length != 0 && !(text != P_2.Q()) && !(num5 < 36f))
			{
				vem.Color = o__dup101429(140, P_3);
				o__dup101595(P_0, v__dup101690(P_2.E(), vAj, num5), num + num4 + 7f, num3, SKTextAlign.Left, vAj, vem);
			}
		}
	}

	private void v__dup101654(SKCanvas P_0, SKRect P_1, float P_2, float P_3, kj P_4, double P_5)
	{
		float midY = P_1.MidY;
		ven.Color = vv().WithAlpha((byte)(255f * P_3));
		for (int num = 0; num < 4; num++)
		{
			double num2 = P_5 * (1.6 + (double)num * 0.37) + (double)num * 1.3;
			float num3;
			if (P_4.R())
			{
				num3 = (N__dup101798() ? (0.45f + 0.15f * (float)(num % 2)) : (0.35f + 0.65f * (float)(0.5 + 0.5 * Math.Sin(num2) * Math.Cos(num2 * 0.53))));
			}
			else
			{
				num3 = 0.18f;
			}
			float num4 = MathF.Max(3f, 16f * num3);
			float num5 = P_2 - (float)(4 - num) * 6f;
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(num5, midY - num4 / 2f, num5 + 3f, midY + num4 / 2f), 1.5f), ven);
		}
	}

	private void o__dup101453(SKCanvas P_0, SKRect P_1, XQ P_2, float P_3, bool P_4)
	{
		vtU = P_1.MidX;
		int num = 0;
		CardPanel[] vgM = XQ.vgM;
		foreach (CardPanel cardPanel in vgM)
		{
			if (P_2.Q(cardPanel))
			{
				vtH[num++] = cardPanel;
			}
		}
		if (num < 2 && !P_4)
		{
			return;
		}
		CardPanel[] array = vtH;
		float num3 = vej.j();
		float num4 = (P_4 ? (vej.n() + 10f) : 0f);
		float num5 = num4 + (float)num * vej.n() + 10f + vej.n() + 10f;
		float num6 = P_1.MidX - num5 / 2f + num4;
		vtU = num6 - num4 - vej.n() / 2f;
		float num7 = P_1.Top + vej.b() + num3 / 2f;
		if (P_4)
		{
			float num8 = num6 - num4;
			Q__dup101733(P_0, num8, num7, num3, P_3);
			ven.Color = veu.WithAlpha((byte)(46f * P_3));
			P_0.DrawRect(SKRect.Create(num8 + vej.n() / 2f + 5f - 0.5f, num7 - num3 * 0.45f, 1f, num3 * 0.9f), ven);
			o__dup101440(IslandHit.StopRecording, SKRect.Create(num8 - vej.n() / 2f, P_1.Top, vej.n(), vej.b() + num3 + 8f));
		}
		for (int num9 = 0; num9 < num; num9++)
		{
			float num10 = num6 + (float)num9 * vej.n();
			bool flag = array[num9] == P_2.B();
			SKColor sKColor = veu.WithAlpha((byte)((float)(flag ? 255 : 102) * P_3));
			o__dup101455(P_0, array[num9], num10, num7, num3, sKColor);
			if (flag)
			{
				float num11 = MathF.Max(2f, num3 * 0.22f);
				ven.Color = t().WithAlpha((byte)(255f * P_3));
				P_0.DrawRect(SKRect.Create(num10 - num11 / 2f, num7 + num3 * 0.5f + num3 * 0.32f, num11, num11), ven);
			}
			if (array[num9] == CardPanel.Chat && k__dup101771())
			{
				v__dup101641(P_0, num10, num7, num3, P_3);
			}
			if (array[num9] == CardPanel.Deck && u())
			{
				v__dup101641(P_0, num10, num7, num3, P_3);
			}
			o__dup101440(IslandHit.Tab, SKRect.Create(num10 - vej.n() / 2f, P_1.Top, vej.n(), vej.b() + num3 + 8f), (int)array[num9]);
		}
		float num12 = num6 + (float)num * vej.n() + 10f;
		float num13 = num12 + vej.n() + 10f;
		ven.Color = veu.WithAlpha((byte)(46f * P_3));
		P_0.DrawRect(SKRect.Create(num13 - vej.n() / 2f - 5f - 0.5f, num7 - num3 * 0.45f, 1f, num3 * 0.9f), ven);
		XM.o__dup101902(P_0, LucideIcon.Gear, num12, num7, num3 * 1.15f, veu.WithAlpha((byte)(102f * P_3)));
		o__dup101440(IslandHit.Settings, SKRect.Create(num12 - vej.n() / 2f, P_1.Top, vej.n(), vej.b() + num3 + 8f));
		XM.o__dup101902(P_0, LucideIcon.Image, num13, num7, num3 * 1.15f, veu.WithAlpha((byte)(102f * P_3)));
		o__dup101440(IslandHit.Wallpaper, SKRect.Create(num13 - vej.n() / 2f, P_1.Top, vej.n(), vej.b() + num3 + 8f));
	}

	private void Q__dup101733(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = P_3 * 0.62f;
		SKColor sKColor = new SKColor(byte.MaxValue, 69, 58);
		float num2 = (N__dup101798() ? 0.5f : (0.5f + 0.5f * MathF.Sin((float)(Environment.TickCount64 % 100000) / 1000f * MathF.PI)));
		ven.Color = sKColor.WithAlpha((byte)((48f + 48f * num2) * P_4));
		P_0.DrawCircle(P_1, P_2, num + 3f, ven);
		ven.Color = sKColor.WithAlpha((byte)(255f * P_4));
		P_0.DrawCircle(P_1, P_2, num, ven);
		float num3 = num * 0.72f;
		ven.Color = SKColors.White.WithAlpha((byte)(255f * P_4));
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(P_1 - num3 / 2f, P_2 - num3 / 2f, num3, num3), num3 * 0.18f), ven);
	}

	private void o__dup101454(SKCanvas P_0, SKRect P_1, SKRect P_2, float P_3, string P_4, string P_5, IslandHit P_6)
	{
		float num = ((P_4.Length > 0) ? o__dup101596(vAn, P_4) : 0f);
		float num2 = o__dup101596(vAn, P_5);
		float num3 = num + ((num > 0f) ? 14f : 0f) + num2;
		float num4 = P_2.MidX - num3 / 2f;
		float num5 = P_1.Bottom - 8f;
		if (num > 0f)
		{
			vem.Color = o__dup101429(128, P_3);
			o__dup101595(P_0, P_4, num4, num5, SKTextAlign.Left, vAn, vem);
			num4 += num + 14f;
		}
		vem.Color = o__dup101429(153, P_3);
		o__dup101595(P_0, P_5, num4, num5, SKTextAlign.Left, vAn, vem);
		o__dup101440(P_6, SKRect.Create(num4 - 8f, P_1.Bottom - 20f, num2 + 16f, 18f));
	}

	private static void o__dup101455(SKCanvas P_0, CardPanel P_1, float P_2, float P_3, float P_4, SKColor P_5)
	{
		XM.o__dup101902(P_0, P_1 switch
		{
			CardPanel.Media => LucideIcon.Music, 
			CardPanel.Shelf => LucideIcon.Folder, 
			CardPanel.Web => LucideIcon.Globe, 
			CardPanel.Notifications => LucideIcon.Bell, 
			CardPanel.Clipboard => LucideIcon.Clipboard, 
			CardPanel.Call => LucideIcon.Headphones, 
			CardPanel.Phone => LucideIcon.Smartphone, 
			CardPanel.Controls => LucideIcon.Sliders, 
			CardPanel.Launcher => LucideIcon.GripHorizontal, 
			CardPanel.Chat => LucideIcon.Message, 
			CardPanel.Agents => LucideIcon.Terminal, 
			CardPanel.Deck => LucideIcon.Smartphone, 
			CardPanel.Tiles => LucideIcon.Gauge, 
			_ => LucideIcon.LayoutGrid, 
		}, P_2, P_3, P_4 * 1.25f, P_5);
	}

	public void Dispose()
	{
		vx();
		vC();
		vAm?.Dispose();
		vAm = null;
		vM();
		ven.Dispose();
		veJ.Dispose();
		vem.Dispose();
		vez.Dispose();
		veG.Dispose();
		F__dup101815();
		veP.Dispose();
		vtf.Dispose();
		vtA?.Dispose();
		vta?.Dispose();
		vte?.Dispose();
		Q__dup101729();
		vaj.Dispose();
		vR();
		n();
		j();
		M__dup101810(true);
		if (vfH.IsValueCreated)
		{
			vfH.Value.Dispose();
		}
		if (vfU.IsValueCreated)
		{
			vfU.Value.Dispose();
		}
		vah?.Dispose();
		vfx?.Dispose();
		vfp?.ContinueWith((Task<XD> P_0) =>
		{
			if (P_0.Status == TaskStatus.RanToCompletion)
			{
				P_0.Result.Dispose();
			}
		}, TaskScheduler.Default);
		vfp = null;
	}

	private static SKPath h()
	{
		SKPath sKPath = SKPath.ParseSvgPathData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ir());
		sKPath.Transform(in ILSpyHelper_AsRefReadOnly(SKMatrix.CreateTranslation(-12f, -12f)));
		_ = sKPath.Bounds;
		_ = sKPath.TightBounds;
		return sKPath;
		static ref readonly T ILSpyHelper_AsRefReadOnly<T>(in T temp)
		{
			//ILSpy generated this function to help ensure overload resolution can pick the overload using 'in'
			return ref temp;
		}
	}

	private void o__dup101456(SKCanvas P_0, float P_1, float P_2, float P_3, SKColor P_4, bool P_5)
	{
		P_0.Save();
		P_0.Translate(P_1, P_2);
		P_0.Scale(P_3 / 24f);
		if (P_5)
		{
			ven.Shader = null;
			ven.Color = P_4;
			P_0.DrawPath(vtc, ven);
		}
		else
		{
			vez.StrokeWidth = 2.2f;
			vez.Color = P_4;
			P_0.DrawPath(vtc, vez);
		}
		P_0.Restore();
	}

	private void o__dup101457(Q P_0)
	{
		SKCanvas sKCanvas = P_0.o();
		int num = Math.Max(2, (int)(P_0.R() / 11f));
		float num2 = P_0.R() / (float)(num - 1);
		int num3 = (int)MathF.Round(P_0.E() * (float)(num - 1));
		for (int num4 = 0; num4 < num; num4++)
		{
			float num5 = P_0.v() + (float)num4 * num2;
			float num6 = ((P_0.Z() >= 0f) ? (MathF.Exp(0f - MathF.Pow((num5 - P_0.v() - P_0.Z()) / 16f, 2f)) * P_0.X()) : 0f);
			bool flag = num4 < num3;
			float num7 = (flag ? (MathF.Sin(P_0.B() * 4f - (float)num4 * 0.5f) * 1.4f * vfQ) : 0f);
			float num8 = 1f + num6 * 0.6f;
			if (num4 == num3)
			{
				float num9 = 1f + 0.18f * MathF.Max(0f, MathF.Sin(P_0.B() * 7.5f)) * vfQ;
				o__dup101456(sKCanvas, num5, P_0.Q__dup101913(), 10.5f * num9 * num8, veu.WithAlpha((byte)(255f * P_0.N())), true);
			}
			else if (flag)
			{
				o__dup101456(sKCanvas, num5, P_0.Q__dup101913() + num7, 7.5f * num8, P_0.k(), true);
			}
			else
			{
				o__dup101456(sKCanvas, num5, P_0.Q__dup101913(), 7.5f * num8, o__dup101537((byte)(64f + 64f * num6), P_0.N()), false);
			}
		}
	}

	private void o__dup101458(XQ P_0, Xv P_1)
	{
		bool flag = P_0.i() > 0.05f;
		if (flag)
		{
			HudKind hudKind = P_1.o();
			bool flag2 = ((hudKind == HudKind.TimerDone || hudKind == HudKind.Reminder) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag;
		if (flag3 && !vtu)
		{
			vtI = vtQ;
		}
		vtu = flag3;
	}

	private void o__dup101459(SKCanvas P_0, SKRect P_1)
	{
		float num = (float)(vtQ - vtI);
		if (N__dup101798() || num < 0f || num > 1.8f)
		{
			return;
		}
		F__dup101816(true);
		for (int num2 = 0; num2 < 12; num2++)
		{
			float num3 = Q__dup101735(num2 * 7 + 3);
			float num4 = ((float)num2 + num3 * 0.6f) / 12f * MathF.PI * 2f;
			float num5 = 10f + 14f * Q__dup101735(num2 * 13 + 5);
			float num6 = P_1.MidX + MathF.Cos(num4) * (P_1.Width / 2f + num5);
			float num7 = P_1.MidY + MathF.Sin(num4) * (P_1.Height / 2f + num5 * 0.7f);
			if (num7 < P_1.Top - 2f)
			{
				num7 = P_1.Bottom + num5 * 0.5f;
			}
			float num8 = Q__dup101735(num2 * 31 + 11) * 0.7f;
			float num9 = (num - num8) / 0.9f;
			if ((!(num9 <= 0f) && !(num9 >= 1f)) || 1 == 0)
			{
				float num10 = MathF.Sin(num9 * MathF.PI);
				SKColor sKColor = ((num2 % 3 == 0) ? veu : t()).WithAlpha((byte)(230f * num10));
				o__dup101460(P_0, num6, num7 + (1f - num9) * 3f, (3f + 4f * Q__dup101735(num2 * 5 + 1)) * num10, sKColor);
			}
		}
	}

	private void o__dup101460(SKCanvas P_0, float P_1, float P_2, float P_3, SKColor P_4)
	{
		if (P_3 < 0.3f)
		{
			return;
		}
		using SKPath sKPath = new SKPath();
		float num = P_3 * 0.28f;
		sKPath.MoveTo(P_1, P_2 - P_3);
		sKPath.QuadTo(P_1 + num, P_2 - num, P_1 + P_3, P_2);
		sKPath.QuadTo(P_1 + num, P_2 + num, P_1, P_2 + P_3);
		sKPath.QuadTo(P_1 - num, P_2 + num, P_1 - P_3, P_2);
		sKPath.QuadTo(P_1 - num, P_2 - num, P_1, P_2 - P_3);
		sKPath.Close();
		ven.Shader = null;
		ven.Color = P_4;
		P_0.DrawPath(sKPath, ven);
	}

	private void o__dup101461(SKCanvas P_0, SKRect P_1, float P_2)
	{
		if (P_2 < 0.05f || N__dup101798())
		{
			return;
		}
		v v2 = new v(P_1.MidX - vej.f() / 2f, P_1.Top, vej.f(), vej.i() + 24f, P_1.Bottom, (float)vtQ);
		string text = p__dup101821().v();
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iT()))
		{
			if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iq()))
			{
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ii()))
				{
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ib()))
					{
						if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ij()))
						{
							return;
						}
						E__dup101751(P_0, v2, P_2);
					}
					else
					{
						Q__dup101734(P_0, v2, P_2);
					}
				}
				else
				{
					R__dup101707(P_0, v2, P_2);
				}
			}
			else
			{
				v__dup101655(P_0, v2, P_2);
			}
		}
		else
		{
			o__dup101462(P_0, v2, P_2);
		}
		Y();
	}

	private void o__dup101462(SKCanvas P_0, v P_1, float P_2)
	{
		for (int num = 0; num < 11; num++)
		{
			float num2 = P_1.o(Q__dup101735(num * 3 + 7), 9f + 7f * Q__dup101735(num * 17 + 2));
			float num3 = P_1.v__dup101892() - 12f + num2;
			if (!P_1.k(num3))
			{
				float num4 = MathF.Sin(P_1.W() * (0.6f + 0.5f * Q__dup101735(num * 9 + 4)) + (float)num) * 14f;
				float dx = P_1.v__dup101894(Q__dup101735(num * 23 + 1), num4 + num2 * 0.25f);
				float num5 = 4.6f + 2.6f * Q__dup101735(num * 29 + 8);
				P_0.Save();
				P_0.Translate(dx, num3);
				P_0.RotateDegrees(P_1.W() * (40f + 50f * Q__dup101735(num * 11 + 6)) + (float)num * 40f);
				ven.Shader = null;
				ven.Color = new SKColor(byte.MaxValue, 196, 210, (byte)(112f * P_2));
				P_0.DrawOval(0f, 0f, num5, num5 * 0.62f, ven);
				P_0.Restore();
			}
		}
	}

	private void v__dup101655(SKCanvas P_0, v P_1, float P_2)
	{
		for (int num = 0; num < 9; num++)
		{
			float num2 = P_1.o(Q__dup101735(num * 5 + 3), 7f + 6f * Q__dup101735(num * 13 + 1));
			float num3 = P_1.v__dup101892() + P_1.Q() - 12f - num2;
			if (!P_1.k(num3))
			{
				float num4 = P_1.v__dup101894(Q__dup101735(num * 19 + 2), MathF.Sin(P_1.W() * 0.9f + (float)num * 1.7f) * 10f);
				float num5 = MathF.Min(1f, num2 / 40f);
				float num6 = 9f + 6f * Q__dup101735(num * 7 + 9);
				o__dup101456(P_0, num4, num3, num6, new SKColor(byte.MaxValue, 143, 177, (byte)(140f * P_2 * num5)), true);
			}
		}
	}

	private void R__dup101707(SKCanvas P_0, v P_1, float P_2)
	{
		for (int num = 0; num < 16; num++)
		{
			float num2 = P_1.v__dup101892() + P_1.o(Q__dup101735(num * 7 + 2), 2.5f);
			if (!P_1.k(num2))
			{
				float num3 = P_1.v__dup101894(Q__dup101735(num * 31 + 5), P_1.W() * 1.5f);
				float num4 = MathF.Pow(0.5f + 0.5f * MathF.Sin(P_1.W() * (0.9f + 1.4f * Q__dup101735(num * 3 + 1)) + (float)num * 2.1f), 2f);
				SKColor sKColor = ((num % 4 == 0) ? veu : new SKColor(195, 166, byte.MaxValue)).WithAlpha((byte)((32f + 128f * num4) * P_2));
				o__dup101460(P_0, num3, num2, 2.2f + 2.6f * num4 * Q__dup101735(num * 11 + 4) + 1f, sKColor);
			}
		}
	}

	private void Q__dup101734(SKCanvas P_0, v P_1, float P_2)
	{
		for (int num = 0; num < 7; num++)
		{
			float num2 = P_1.v__dup101892() + Q__dup101735(num * 13 + 6) * P_1.Q() + MathF.Sin(P_1.W() * 0.4f + (float)num) * 8f;
			if (!P_1.k(num2))
			{
				float cx = P_1.v__dup101894(Q__dup101735(num * 17 + 3), P_1.W() * (4f + 4f * Q__dup101735(num * 5 + 2)));
				float radius = 18f + 16f * Q__dup101735(num * 23 + 7);
				SKColor sKColor = ((Q__dup101735(num * 2 + 9) > 0.5f) ? new SKColor(byte.MaxValue, 179, 138) : new SKColor(byte.MaxValue, 214, 168));
				byte b2 = (byte)((68f + 24f * MathF.Sin(P_1.W() * 0.7f + (float)num * 1.3f)) * P_2);
				using SKShader shader = SKShader.CreateRadialGradient(new SKPoint(cx, num2), radius, new SKColor[3]
				{
					sKColor.WithAlpha(b2),
					sKColor.WithAlpha((byte)(b2 / 3)),
					sKColor.WithAlpha(0)
				}, new float[3] { 0f, 0.65f, 1f }, SKShaderTileMode.Clamp);
				ven.Color = SKColors.White;
				ven.Shader = shader;
				P_0.DrawCircle(cx, num2, radius, ven);
				ven.Shader = null;
			}
		}
	}

	private void E__dup101751(SKCanvas P_0, v P_1, float P_2)
	{
		for (int num = 0; num < 12; num++)
		{
			float num2 = P_1.o(Q__dup101735(num * 3 + 5), 11f + 9f * Q__dup101735(num * 7 + 3));
			float num3 = P_1.v__dup101892() + P_1.Q() - 10f - num2;
			if (!P_1.k(num3))
			{
				float num4 = P_1.v__dup101894(Q__dup101735(num * 29 + 4), MathF.Sin(P_1.W() * 1.3f + (float)num * 2.3f) * 6f);
				float num5 = 2.4f + 3.6f * Q__dup101735(num * 17 + 1);
				float num6 = MathF.Min(1f, num2 / 30f);
				vez.StrokeWidth = 1f;
				vez.Color = new SKColor(byte.MaxValue, 228, 240, (byte)(128f * P_2 * num6));
				P_0.DrawCircle(num4, num3, num5, vez);
				ven.Shader = null;
				ven.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(144f * P_2 * num6));
				P_0.DrawCircle(num4 - num5 * 0.35f, num3 - num5 * 0.35f, MathF.Max(0.8f, num5 * 0.22f), ven);
			}
		}
	}

	private static float Q__dup101735(int P_0)
	{
		int num = P_0 * -1640531535;
		int num2 = (num ^ (num >>> 15)) * -2048144777;
		return (float)(uint)((num2 ^ (num2 >>> 13)) & 0xFFFFFF) / 16777216f;
	}

	private static SKTypeface I()
	{
		return BG.v() ?? BG.o(SKFontStyleWeight.Medium) ?? SKTypeface.Default;
	}

	private void B__dup101783(float P_0)
	{
		if (vtr == null || vtq != P_0)
		{
			vtr?.Dispose();
			vtr = new SKFont(I(), 18.666666f * P_0)
			{
				Subpixel = true,
				Edging = SKFontEdging.Antialias
			};
			vtq = P_0;
		}
	}

	public unsafe XZ? o__dup101463(DateTimeOffset P_0, float P_1, int P_2, string P_3)
	{
		float num = (float)global::o.Y.o__dup240(P_2) / 100f;
		B__dup101783(num);
		SKFont sKFont = vtr;
		Y.o o2 = global::o.Y.o__dup239(P_0, global::o.K.o__dup104(), CultureInfo.CurrentCulture);
		float num2 = 43f * num;
		float num3 = 19f * num;
		float num4 = 10f * num;
		float num5 = o__dup101464(num2, sKFont, num3, o2.R()) + num4 * 2f;
		float num6 = num4 + 44f * num;
		float num7 = num4 + 75f * num - sKFont.Metrics.Ascent;
		float num8 = num4 + 120f * num - sKFont.Metrics.Ascent;
		float num9 = num8 + sKFont.Metrics.Descent + num4;
		SKImageInfo sKImageInfo = new SKImageInfo(Math.Max(1, (int)MathF.Ceiling(num5 * P_1)), Math.Max(1, (int)MathF.Ceiling(num9 * P_1)), SKColorType.Bgra8888, SKAlphaType.Premul);
		if (vti == null || vti.Canvas.DeviceClipBounds.Width != sKImageInfo.Width || vti.Canvas.DeviceClipBounds.Height != sKImageInfo.Height)
		{
			vti?.Dispose();
			vti = SKSurface.Create(sKImageInfo);
			if (vti == null)
			{
				return null;
			}
		}
		SKCanvas canvas = vti.Canvas;
		canvas.Clear(new SKColor(0, 0, 0, 1));
		int count = canvas.Save();
		canvas.Scale(P_1);
		try
		{
			float num10 = num5 / 2f;
			vem.Color = v__dup101656(P_3);
			BP.o__dup101086(canvas, o2.o__dup245(), num10 - BP.o__dup101085(o2.o__dup245(), num2, num3) / 2f, num6, num2, num3, vem);
			o__dup101465(canvas, o2.v(), num10, num7, sKFont, 0f);
			o__dup101465(canvas, o2.R(), num10, num8, sKFont, 0f);
		}
		finally
		{
			canvas.RestoreToCount(count);
		}
		byte[] array = ArrayPool<byte>.Shared.Rent(sKImageInfo.BytesSize);
		fixed (byte* dstPixels = array)
		{
			if (!vti.ReadPixels(sKImageInfo, (nint)dstPixels, sKImageInfo.RowBytes, 0, 0))
			{
				ArrayPool<byte>.Shared.Return(array);
				return null;
			}
		}
		return new XZ(array, sKImageInfo.Width, sKImageInfo.Height, (float)sKImageInfo.Width / P_1, (float)sKImageInfo.Height / P_1, Array.Empty<XN>());
	}

	private float o__dup101464(float P_0, SKFont P_1, float P_2, string P_3)
	{
		if (Math.Abs(vtb.Size - P_0) > 0.01f)
		{
			float num = 0f;
			for (int num2 = 0; num2 < 7; num2++)
			{
				num = Math.Max(num, BP.o__dup101085(global::o.Y.o__dup239(new DateTimeOffset(2026, 11, 2 + num2, 12, 0, 0, TimeSpan.Zero), TimeFormatMode.Hour24, CultureInfo.InvariantCulture).o__dup245(), P_0, P_2));
			}
			for (int num3 = 1; num3 <= 12; num3++)
			{
				num = Math.Max(num, o__dup101466(P_1, global::o.Y.o__dup239(new DateTimeOffset(2026, num3, 28, 12, 0, 0, TimeSpan.Zero), TimeFormatMode.Hour24, CultureInfo.InvariantCulture).v(), 0f));
			}
			vtb = (Size: P_0, Width: num);
		}
		return Math.Max(vtb.Width, o__dup101466(P_1, P_3, 0f));
	}

	private SKColor v__dup101656(string P_0)
	{
		string text = global::o.Y.v__dup244(P_0);
		if (text == null || !SKColor.TryParse(text, out var color))
		{
			return t();
		}
		return color;
	}

	private void o__dup101465(SKCanvas P_0, string P_1, float P_2, float P_3, SKFont P_4, float P_5)
	{
		float num = P_2 - o__dup101466(P_4, P_1, P_5) / 2f;
		foreach (string item in R__dup101708(P_1))
		{
			P_0.DrawText(item, num, P_3, SKTextAlign.Left, P_4, vem);
			num += P_4.MeasureText(item) + P_5;
		}
	}

	private static float o__dup101466(SKFont P_0, string P_1, float P_2)
	{
		float num = 0f;
		int num2 = 0;
		foreach (string item in R__dup101708(P_1))
		{
			num += P_0.MeasureText(item);
			num2++;
		}
		return num + P_2 * (float)Math.Max(0, num2 - 1);
	}

	private static IEnumerable<string> R__dup101708(string P_0)
	{
		TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(P_0);
		while (textElementEnumerator.MoveNext())
		{
			yield return textElementEnumerator.GetTextElement();
		}
	}

	private void M__dup101810(bool P_0)
	{
		vtr?.Dispose();
		vtT?.Dispose();
		vtr = (vtT = null);
		vtq = -1f;
		vtb = default;
		if (P_0)
		{
			vti?.Dispose();
			vti = null;
		}
	}

	private void o__dup101467(SKCanvas P_0, SKRect P_1, float P_2, DateTimeOffset P_3)
	{
		Y.o o2 = global::o.Y.o__dup239(P_3, global::o.K.o__dup104(), CultureInfo.CurrentCulture);
		if (vtT == null)
		{
			vtT = new SKFont(I(), 10.5f)
			{
				Subpixel = true,
				Edging = SKFontEdging.SubpixelAntialias
			};
		}
		SKFont sKFont = vtT;
		float num = P_1.Width - 20f;
		float num2 = BP.o__dup101085(o2.o__dup245(), 17.7f, 7.8f);
		float num3 = ((num2 > num) ? (num / num2) : 1f);
		float midX = P_1.MidX;
		P_0.Save();
		P_0.Translate(midX, P_1.Top + 29f);
		P_0.Scale(num3, num3);
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		BP.o__dup101086(P_0, o2.o__dup245(), (0f - num2) / 2f, 0f, 17.7f, 7.8f, vem);
		P_0.Restore();
		vem.Color = o__dup101429(176, P_2);
		o__dup101465(P_0, o2.v(), midX, P_1.Top + 47f, sKFont, 0f);
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101465(P_0, o2.R(), midX, P_1.Bottom - 9f, sKFont, 0f);
	}

	private void o__dup101468(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		m m2 = P_3.QUR ?? global::o.m.RR;
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		o__dup101616(P_0, v__dup101690(P_3.M(), vAn, 80f), num2, P_1, P_2);
		if (!m2.R())
		{
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.@in()), num, P_1.Top + 31f, SKTextAlign.Left, vAn, vem);
			return;
		}
		double? num3 = m2.Q();
		string text;
		if (num3.HasValue)
		{
			double valueOrDefault = num3.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iJ();
		}
		string text2 = text;
		vem.Color = ((m2.X() == PingQuality.Lost) ? vwD : veu).WithAlpha((byte)(255f * P_2));
		o__dup101595(P_0, text2, num, P_1.Top + 31f, SKTextAlign.Left, vdQ, vem);
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, (!m2.Q().HasValue) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iz()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.im(), num + o__dup101596(vdQ, text2) + 4f, P_1.Top + 31f, SKTextAlign.Left, vAn, vem);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 3);
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iG());
		defaultInterpolatedStringHandler2.AppendFormatted(m2.k().GetValueOrDefault(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Td());
		defaultInterpolatedStringHandler2.AppendFormatted(m2.B(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iP());
		defaultInterpolatedStringHandler2.AppendFormatted(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iz()));
		string text3 = defaultInterpolatedStringHandler2.ToStringAndClear();
		o__dup101595(P_0, text3, num2, P_1.Top + 34f, SKTextAlign.Right, vAn, vem);
		SKRect sKRect = new SKRect(num, P_1.Bottom - 22f, num2, P_1.Bottom - 7f);
		IReadOnlyList<double?> readOnlyList = m2.v();
		double num4 = Math.Max(60.0, (from num9 in readOnlyList
			where num9.HasValue
			select num9.Value).DefaultIfEmpty(0.0).Max());
		float num5 = sKRect.Width / 30f;
		for (int num6 = 0; num6 < readOnlyList.Count; num6++)
		{
			float num7 = sKRect.Right - (float)(readOnlyList.Count - num6) * num5;
			num3 = readOnlyList[num6];
			if (num3.HasValue)
			{
				double valueOrDefault2 = num3.GetValueOrDefault();
				float num8 = MathF.Max(1.5f, sKRect.Height * (float)(valueOrDefault2 / num4));
				ven.Color = veu.WithAlpha((byte)((float)((valueOrDefault2 >= 100.0) ? 230 : 115) * P_2));
				P_0.DrawRect(num7 + 0.5f, sKRect.Bottom - num8, num5 - 1f, num8, ven);
			}
			else
			{
				ven.Color = vwD.WithAlpha((byte)(255f * P_2));
				P_0.DrawRect(num7 + 0.5f, sKRect.Top, num5 - 1f, 3f, ven);
			}
		}
	}

	private void v__dup101657(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		h h2 = P_3.QUQ;
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		XM.o__dup101902(P_0, LucideIcon.Gamepad, num2 - 7f, P_1.Top + 15f, 14f, o__dup101429(153, P_2));
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		o__dup101595(P_0, global::o.h.o__dup88(h2?.E() ?? TimeSpan.Zero), num, P_1.Top + 31f, SKTextAlign.Left, vAJ, vem);
		IReadOnlyList<c> readOnlyList = h2?.v__dup83(2) ?? Array.Empty<c>();
		if (readOnlyList.Count == 0)
		{
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bo()), num, P_1.Bottom - 12f, SKTextAlign.Left, vAn, vem);
			return;
		}
		for (int num3 = 0; num3 < readOnlyList.Count; num3++)
		{
			o__dup101469(P_0, num, num2, P_1.Bottom - 26f + (float)num3 * 15f, readOnlyList[num3], num3, P_2, false);
		}
	}

	private void R__dup101709(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		h? h2 = P_3.QUQ;
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		XM.o__dup101902(P_0, LucideIcon.Monitor, num2 - 7f, P_1.Top + 15f, 14f, o__dup101429(153, P_2));
		TimeSpan timeSpan = h2?.Q() ?? TimeSpan.Zero;
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		o__dup101595(P_0, global::o.h.o__dup88(timeSpan), num, P_1.Top + 31f, SKTextAlign.Left, vAJ, vem);
		IReadOnlyList<c> readOnlyList = h2?.o__dup87(vtj.Length) ?? Array.Empty<c>();
		if (readOnlyList.Count == 0 || timeSpan <= TimeSpan.Zero)
		{
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bv()), num, P_1.Bottom - 12f, SKTextAlign.Left, vAn, vem);
			return;
		}
		SKRect rect = new SKRect(num, P_1.Top + 39f, num2, P_1.Top + 43f);
		ven.Color = SKColors.White.WithAlpha((byte)(38f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(rect, 2f), ven);
		float num3 = rect.Left;
		P_0.Save();
		P_0.ClipRoundRect(new SKRoundRect(rect, 2f), SKClipOperation.Intersect, antialias: true);
		for (int num4 = 0; num4 < readOnlyList.Count; num4++)
		{
			float num5 = rect.Width * (float)(readOnlyList[num4].R() / timeSpan);
			ven.Color = veu.WithAlpha((byte)((float)(int)vtj[num4] * P_2));
			P_0.DrawRect(num3, rect.Top, num5, rect.Height, ven);
			num3 += num5;
		}
		P_0.Restore();
		o__dup101469(P_0, num, num2, P_1.Bottom - 10f, readOnlyList[0], 0, P_2, true);
	}

	private void o__dup101469(SKCanvas P_0, float P_1, float P_2, float P_3, c P_4, int P_5, float P_6, bool P_7)
	{
		string text = global::o.h.o__dup88(P_4.R());
		float num = P_1;
		if (P_7)
		{
			ven.Color = veu.WithAlpha((byte)((float)(int)vtj[P_5 % vtj.Length] * P_6));
			P_0.DrawCircle(P_1 + 3f, P_3 - 4f, 3f, ven);
			num += 10f;
		}
		vem.Color = o__dup101429(176, P_6);
		o__dup101595(P_0, text, P_2, P_3, SKTextAlign.Right, vAn, vem);
		vem.Color = veu.WithAlpha((byte)(230f * P_6));
		o__dup101595(P_0, v__dup101690(P_4.v(), vAn, P_2 - o__dup101596(vAn, text) - 8f - num), num, P_3, SKTextAlign.Left, vAn, vem);
	}

	private void o__dup101470(SKCanvas P_0, SKRect P_1, float P_2, Bb P_3)
	{
		int? num = P_3.F();
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			float num2 = P_1.Left + 12f;
			float num3 = P_1.Right - 12f;
			AirBand airBand = global::v.vN.o(valueOrDefault);
			o__dup101616(P_0, v__dup101690(P_3.v(), vAn, 90f), num3, P_1, P_2);
			vem.Color = veu.WithAlpha((byte)(255f * P_2));
			o__dup101595(P_0, valueOrDefault.ToString(), num2, P_1.Top + 31f, SKTextAlign.Left, vdQ, vem);
			vem.Color = veu.WithAlpha((byte)(230f * P_2));
			o__dup101595(P_0, v__dup101690(o__dup101471(airBand), vAn, num3 - num2 - o__dup101596(vdQ, valueOrDefault.ToString()) - 10f), num3, P_1.Top + 34f, SKTextAlign.Right, vAn, vem);
			double? num4 = P_3.x();
			if (num4.HasValue)
			{
				double valueOrDefault2 = num4.GetValueOrDefault();
				vem.Color = o__dup101429(153, P_2);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bQ());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bE());
				o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), num2, P_1.Bottom - 8f, SKTextAlign.Left, vAn, vem);
			}
			SKRect rect = new SKRect(num2, P_1.Bottom - 26f, num3, P_1.Bottom - 22f);
			ven.Color = SKColors.White.WithAlpha((byte)(31f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(rect, 2f), ven);
			float cx = rect.Left + rect.Width * Math.Clamp((float)valueOrDefault / 350f, 0f, 1f);
			ven.Color = veu.WithAlpha((byte)(255f * P_2));
			P_0.DrawCircle(cx, rect.MidY, 3.5f, ven);
		}
		else
		{
			o__dup101617(P_0, P_1, LucideIcon.Wind, (P_3.p() || P_3.Z() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KB()) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bR()) : o__dup101612(P_3), P_2);
		}
	}

	private static string o__dup101471(AirBand P_0)
	{
		return P_0 switch
		{
			AirBand.Good => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bW()), 
			AirBand.Moderate => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bk()), 
			AirBand.SensitiveGroups => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bB()), 
			AirBand.Unhealthy => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bX()), 
			AirBand.VeryUnhealthy => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bZ()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bN()), 
		};
	}

	private void o__dup101472(SKCanvas P_0, SKRect P_1, float P_2, Bb P_3, DateTimeOffset P_4)
	{
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		vk vk2 = global::v.vB.o(P_4);
		SKPoint sKPoint = new SKPoint(num2 - 16f, P_1.Top + 26f);
		o__dup101474(P_0, sKPoint, 13f, vk2, P_2);
		vem.Color = o__dup101429(176, P_2);
		o__dup101595(P_0, v__dup101690(Q__dup101736(vk2.R()), vAn, 92f), num2, P_1.Bottom - 10f, SKTextAlign.Right, vAn, vem);
		DateTime? dateTime = P_3.C();
		if (dateTime.HasValue)
		{
			DateTime valueOrDefault = dateTime.GetValueOrDefault();
			dateTime = P_3.M();
			if (dateTime.HasValue)
			{
				DateTime valueOrDefault2 = dateTime.GetValueOrDefault();
				DateTimeOffset dateTimeOffset = new DateTimeOffset(valueOrDefault, P_3.D());
				DateTimeOffset dateTimeOffset2 = new DateTimeOffset(valueOrDefault2, P_3.D());
				o__dup101473(P_0, LucideIcon.Sunrise, global::o.K.o__dup110(dateTimeOffset.ToOffset(P_4.Offset)), num, P_1.Top + 26f, P_2);
				o__dup101473(P_0, LucideIcon.Sunset, global::o.K.o__dup110(dateTimeOffset2.ToOffset(P_4.Offset)), num, P_1.Top + 50f, P_2);
				return;
			}
		}
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bl()), vAn, num2 - num - 100f), num, P_1.MidY + 4f, SKTextAlign.Left, vAn, vem);
	}

	private static string Q__dup101736(string P_0)
	{
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 15:
				switch (P_0[2])
				{
				case 'x':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bM()))
					{
						break;
					}
					return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bM());
				case 'n':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bD()))
					{
						break;
					}
					return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bD());
				}
				break;
			case 14:
				switch (P_0[2])
				{
				case 'x':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bx()))
					{
						break;
					}
					return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bx());
				case 'n':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bp()))
					{
						break;
					}
					return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bp());
				}
				break;
			case 8:
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bC()))
				{
					break;
				}
				return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bC());
			case 13:
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bF()))
				{
					break;
				}
				return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bF());
			case 9:
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bg()))
				{
					break;
				}
				return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bg());
			case 12:
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ba()))
				{
					break;
				}
				return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ba());
			}
		}
		return P_0;
	}

	private void o__dup101473(SKCanvas P_0, LucideIcon P_1, string P_2, float P_3, float P_4, float P_5)
	{
		XM.o__dup101902(P_0, P_1, P_3 + 6f, P_4 - 4f, 13f, o__dup101429(176, P_5));
		vem.Color = veu.WithAlpha((byte)(230f * P_5));
		o__dup101595(P_0, P_2, P_3 + 17f, P_4, SKTextAlign.Left, vdR, vem);
	}

	private void o__dup101474(SKCanvas P_0, SKPoint P_1, float P_2, vk P_3, float P_4)
	{
		ven.Color = SKColors.White.WithAlpha((byte)(34f * P_4));
		P_0.DrawCircle(P_1, P_2, ven);
		bool flag = P_3.o() < 0.5;
		float num = (float)Math.Cos(Math.PI * 2.0 * P_3.o()) * P_2;
		using SKPath sKPath = new SKPath();
		SKPoint point = new SKPoint(P_1.X, P_1.Y - P_2);
		sKPath.MoveTo(point);
		sKPath.ArcTo(new SKRect(P_1.X - P_2, P_1.Y - P_2, P_1.X + P_2, P_1.Y + P_2), -90f, flag ? 180f : (-180f), forceMoveTo: false);
		float num2 = Math.Abs(num);
		SKRect oval = new SKRect(P_1.X - num2, P_1.Y - P_2, P_1.X + num2, P_1.Y + P_2);
		bool flag2 = num > 0f;
		float sweepAngle = ((flag == flag2) ? (-180f) : 180f);
		if (num2 > 0.01f)
		{
			sKPath.ArcTo(oval, 90f, sweepAngle, forceMoveTo: false);
		}
		else
		{
			sKPath.LineTo(point);
		}
		sKPath.Close();
		ven.Color = veu.WithAlpha((byte)(240f * P_4));
		P_0.DrawPath(sKPath, ven);
	}

	private void v__dup101658(SKCanvas P_0, SKRect P_1, float P_2, DateTimeOffset P_3)
	{
		vX vX2 = global::v.vX.o(P_3.DateTime, CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);
		(string, double)[] array = new (string, double)[4]
		{
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.be()), vX2.o()),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bt()), vX2.v()),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bw()), vX2.R()),
			(P_3.Year.ToString(), vX2.Q())
		};
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		float num3 = array.Max(((string Label, double Share) tuple2) => o__dup101596(vAn, tuple2.Label)) + 8f;
		float num4 = o__dup101596(vAn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bf()) + 6f;
		float num5 = (P_1.Height - 16f) / (float)array.Length;
		for (int num6 = 0; num6 < array.Length; num6++)
		{
			(string, double) tuple = array[num6];
			string item = tuple.Item1;
			double item2 = tuple.Item2;
			float num7 = P_1.Top + 8f + num5 * ((float)num6 + 0.5f);
			vem.Color = o__dup101429(176, P_2);
			o__dup101595(P_0, item, num, num7 + 4f, SKTextAlign.Left, vAn, vem);
			vem.Color = veu.WithAlpha((byte)(230f * P_2));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(item2 * 100.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
			o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), num2, num7 + 4f, SKTextAlign.Right, vAn, vem);
			SKRect rect = new SKRect(num + num3, num7 - 2f, num2 - num4, num7 + 2f);
			ven.Color = SKColors.White.WithAlpha((byte)(31f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(rect, 2f), ven);
			ven.Color = veu.WithAlpha((byte)(208f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(rect.Left, rect.Top, rect.Left + rect.Width * (float)Math.Clamp(item2, 0.0, 1.0), rect.Bottom), 2f), ven);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool u()
	{
		return vtP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void D__dup101813(bool P_0)
	{
		vtP = P_0;
	}

	private void Z__dup101795(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		XB xB = P_3.m();
		DeckPendingPhone deckPendingPhone = xB.QHj;
		if ((object)deckPendingPhone != null)
		{
			o__dup101479(P_0, sKRect, deckPendingPhone, P_2);
			return;
		}
		bool[][] array = xB.QHJ;
		if (array != null && array.Length > 0)
		{
			R__dup101710(P_0, sKRect, xB, P_2);
			return;
		}
		array = xB.v();
		if (array != null && array.Length > 0)
		{
			v__dup101659(P_0, sKRect, xB, P_2);
		}
		else if (xB.o() == DeckState.On)
		{
			Q__dup101737(P_0, sKRect, xB, P_2);
		}
		else
		{
			o__dup101476(P_0, sKRect, xB, P_2);
		}
	}

	private void o__dup101475(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4, string P_5, params string[] lines)
	{
		vem.Color = veu.WithAlpha((byte)(240f * P_4));
		o__dup101595(P_0, v__dup101690(P_5, vAj, P_3), P_1, P_2, SKTextAlign.Left, vAj, vem);
		vem.Color = o__dup101429(153, P_4);
		foreach (string text in lines)
		{
			P_2 += 17f;
			o__dup101595(P_0, v__dup101690(text, vAn, P_3), P_1, P_2, SKTextAlign.Left, vAn, vem);
		}
	}

	private void o__dup101476(SKCanvas P_0, SKRect P_1, XB P_2, float P_3)
	{
		SKPoint? sKPoint = y();
		float num = P_1.Bottom - 14f;
		switch (P_2.o())
		{
		case DeckState.Starting:
			o__dup101475(P_0, P_1.Left, P_1.Top + 26f, P_1.Width, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bA()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bd()));
			break;
		case DeckState.NoNetwork:
			o__dup101475(P_0, P_1.Left, P_1.Top + 26f, P_1.Width, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bO()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bH()));
			o__dup101583(P_0, P_1.Left, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bU()), LucideIcon.Refresh, true, IslandHit.DeckToggle, P_3, sKPoint);
			break;
		case DeckState.PublicNetwork:
		{
			o__dup101475(P_0, P_1.Left, P_1.Top + 26f, P_1.Width, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bc()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bh()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bI()));
			float num3 = o__dup101583(P_0, P_1.Left, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bu()), LucideIcon.Settings, false, IslandHit.DeckNetwork, P_3, sKPoint) + 6f;
			o__dup101583(P_0, num3, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bU()), LucideIcon.Refresh, true, IslandHit.DeckToggle, P_3, sKPoint);
			break;
		}
		case DeckState.Failed:
			o__dup101475(P_0, P_1.Left, P_1.Top + 26f, P_1.Width, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bS()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bK()));
			o__dup101583(P_0, P_1.Left, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bU()), LucideIcon.Refresh, true, IslandHit.DeckToggle, P_3, sKPoint);
			break;
		default:
		{
			o__dup101475(P_0, P_1.Left, P_1.Top + 26f, P_1.Width, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bV()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bs()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bY()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bL()));
			float num2 = o__dup101583(P_0, P_1.Left, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LX()), LucideIcon.Power, true, IslandHit.DeckToggle, P_3, sKPoint) + 6f;
			o__dup101583(P_0, num2, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.by()), LucideIcon.Smartphone, false, IslandHit.DeckGetApp, P_3, sKPoint);
			break;
		}
		}
	}

	private void v__dup101659(SKCanvas P_0, SKRect P_1, XB P_2, float P_3)
	{
		SKRect sKRect = SKRect.Create(P_1.Right - 164f, P_1.Top + (P_1.Height - 164f) / 2f, 164f, 164f);
		o__dup101478(P_0, P_2.v(), sKRect, P_3);
		float num = sKRect.Left - P_1.Left - 12f;
		o__dup101475(P_0, P_1.Left, P_1.Top + 18f, num, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.br()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bT()));
		vem.Color = o__dup101429(153, P_3);
		o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bq()), vAn, num), P_1.Left, P_1.Top + 62f, SKTextAlign.Left, vAn, vem);
		o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bi()), vAn, num), P_1.Left, P_1.Top + 79f, SKTextAlign.Left, vAn, vem);
		string text = P_2.QHn;
		if (text != null && text.Length > 3)
		{
			o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bb()), vAn, num), P_1.Left, P_1.Top + 104f, SKTextAlign.Left, vAn, vem);
			vem.Color = veu.WithAlpha((byte)(240f * P_3));
			o__dup101595(P_0, text.Substring(0, 3) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + text.Substring(3), P_1.Left, P_1.Top + 131f, SKTextAlign.Left, vdQ, vem);
		}
		SKPoint? sKPoint = y();
		float num2 = P_1.Bottom - 14f;
		float num3 = o__dup101583(P_0, P_1.Left, num2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LZ()), LucideIcon.Power, false, IslandHit.DeckToggle, P_3, sKPoint) + 6f;
		if (P_2.Q().Count > 0)
		{
			num3 = o__dup101583(P_0, num3, num2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA()), null, false, IslandHit.DeckCancelCode, P_3, sKPoint) + 6f;
		}
		string text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.by());
		if (num3 + o__dup101596(vAn, text2) + 38f <= sKRect.Left - 6f)
		{
			num3 = o__dup101583(P_0, num3, num2, text2, LucideIcon.Smartphone, false, IslandHit.DeckGetApp, P_3, sKPoint) + 6f;
		}
	}

	private void R__dup101710(SKCanvas P_0, SKRect P_1, XB P_2, float P_3)
	{
		SKRect sKRect = SKRect.Create(P_1.Right - 164f, P_1.Top + (P_1.Height - 164f) / 2f, 164f, 164f);
		v__dup101700(P_0, P_2.QHJ, sKRect, P_3);
		float num = sKRect.Left - P_1.Left - 12f;
		o__dup101475(P_0, P_1.Left, P_1.Top + 18f, num, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bj()), "Download TopNotch Deck", "from GitHub.", "Scan the QR code or open the", "GitHub page on your phone.", "Then install and pair here.");
		SKPoint? sKPoint = y();
		float num2 = P_1.Bottom - 14f;
		o__dup101583(P_0, P_1.Left, num2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jo()), null, false, IslandHit.DeckAppBack, P_3, sKPoint);
	}

	private void o__dup101478(SKCanvas P_0, bool[][] P_1, SKRect P_2, float P_3)
	{
		float scaleX = P_0.TotalMatrix.ScaleX;
		ven.Color = SKColors.White.WithAlpha((byte)(255f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(P_2, k__dup101774(12f)), ven);
		int num = P_1.Length;
		float num2 = MathF.Max(1f, MathF.Floor((P_2.Width - 16f) * scaleX / (float)num)) / scaleX;
		float num3 = MathF.Round((P_2.Left + (P_2.Width - num2 * (float)num) / 2f) * scaleX) / scaleX;
		float num4 = MathF.Round((P_2.Top + (P_2.Height - num2 * (float)num) / 2f) * scaleX) / scaleX;
		ven.Color = SKColors.Black.WithAlpha((byte)(255f * P_3));
		ven.IsAntialias = false;
		for (int num5 = 0; num5 < num; num5++)
		{
			for (int num6 = 0; num6 < num; num6++)
			{
				if (P_1[num5][num6])
				{
					P_0.DrawRect(num3 + (float)num6 * num2, num4 + (float)num5 * num2, num2, num2, ven);
				}
			}
		}
		ven.IsAntialias = true;
	}

	private static SKImage? v__dup101699;

	private static SKImage? v__dup101698()
	{
		if (v__dup101699 != null)
		{
			return v__dup101699;
		}
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "Assets", "qr-code.png");
			if (!File.Exists(path))
			{
				return null;
			}
			using Stream stream = File.OpenRead(path);
			using SKData data = SKData.Create(stream);
			v__dup101699 = SKImage.FromEncodedData(data);
		}
		catch (Exception ex)
		{
			WA.o__dup100001("Deck QR image: " + ex.Message);
		}
		return v__dup101699;
	}

	private void v__dup101700(SKCanvas P_0, bool[][] P_1, SKRect P_2, float P_3)
	{
		SKImage sKImage = v__dup101698();
		if (sKImage == null)
		{
			o__dup101478(P_0, P_1, P_2, P_3);
			return;
		}
		ven.Color = SKColors.White.WithAlpha((byte)(255f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(P_2, k__dup101774(12f)), ven);
		float num = 8f;
		SKRect dest = SKRect.Create(P_2.Left + num, P_2.Top + num, P_2.Width - num * 2f, P_2.Height - num * 2f);
		P_0.DrawImage(sKImage, dest, veb, o__dup101430(SKColors.White.WithAlpha((byte)(255f * P_3))));
	}

	private void o__dup101479(SKCanvas P_0, SKRect P_1, DeckPendingPhone P_2, float P_3)
	{
		o__dup101475(P_0, P_1.Left, P_1.Top + 26f, P_1.Width, P_3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jR()), P_2.Name + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + P_2.Address, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jQ()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jE()));
		SKPoint? sKPoint = y();
		float num = P_1.Bottom - 14f;
		float num2 = o__dup101583(P_0, P_1.Left, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jW()), LucideIcon.Check, true, IslandHit.DeckAllow, P_3, sKPoint) + 6f;
		o__dup101583(P_0, num2, num, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jk()), LucideIcon.X, false, IslandHit.DeckRefuse, P_3, sKPoint);
	}

	private void Q__dup101737(SKCanvas P_0, SKRect P_1, XB P_2, float P_3)
	{
		SKPoint? sKPoint = y();
		float num = P_1.Top + 18f;
		vem.Color = veu.WithAlpha((byte)(240f * P_3));
		o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jB()), P_1.Left, num, SKTextAlign.Left, vAj, vem);
		num += 12f;
		if (P_2.Q().Count == 0)
		{
			vem.Color = o__dup101429(153, P_3);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jX()), P_1.Left, num + 16f, SKTextAlign.Left, vAn, vem);
		}
		int num2 = Math.Min(P_2.Q().Count, 3);
		for (int num3 = 0; num3 < num2; num3++)
		{
			Xk xk = P_2.Q()[num3];
			float num4 = num + 26f * ((float)num3 + 0.5f);
			ven.Color = (xk.R() ? t() : veu.WithAlpha(64)).WithAlpha((byte)((float)(xk.R() ? 255 : 64) * P_3));
			P_0.DrawRect(SKRect.Create(P_1.Left + 1f, num4 - 2.5f, 5f, 5f), ven);
			vem.Color = veu.WithAlpha((byte)(224f * P_3));
			o__dup101595(P_0, v__dup101690(xk.v(), vAn, P_1.Width - 130f), P_1.Left + 14f, num4 + 4f, SKTextAlign.Left, vAn, vem);
			vem.Color = o__dup101429(128, P_3);
			o__dup101595(P_0, xk.R() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XY()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jZ()), P_1.Right - 32f, num4 + 4f, SKTextAlign.Right, vAn, vem);
			SKRect sKRect = SKRect.Create(P_1.Right - 24f, num4 - 12f, 24f, 24f);
			XM.o__dup101902(P_0, LucideIcon.X, sKRect.MidX, sKRect.MidY, 12f, o__dup101429(o__dup101484(sKPoint, sKRect) ? 255 : 128, P_3));
			o__dup101440(IslandHit.DeckRemovePhone, sKRect, num3);
		}
		float num5 = P_1.Bottom - 14f;
		float num6 = o__dup101583(P_0, P_1.Left, num5, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LZ()), LucideIcon.Power, false, IslandHit.DeckToggle, P_3, sKPoint) + 6f;
		num6 = o__dup101583(P_0, num6, num5, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jN()), LucideIcon.Plus, true, IslandHit.DeckAddPhone, P_3, sKPoint) + 6f;
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.by());
		if (num6 + o__dup101596(vAn, text) + 38f <= P_1.Right)
		{
			num6 = o__dup101583(P_0, num6, num5, text, LucideIcon.Smartphone, false, IslandHit.DeckGetApp, P_3, sKPoint) + 6f;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public SKPoint? S()
	{
		return vwo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101480(SKPoint? P_0)
	{
		vwo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public XW K()
	{
		return vwv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101481(XW P_0)
	{
		vwv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool V()
	{
		return vwR;
	}

	[SpecialName]
	[CompilerGenerated]
	private void F__dup101816(bool P_0)
	{
		vwR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool s()
	{
		return vwQ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void x__dup101819(bool P_0)
	{
		vwQ = P_0;
	}

	private void o__dup101482(CardPanel P_0)
	{
		if (P_0 != vwX)
		{
			vwX = P_0;
			vwE.Clear();
			vwW.Clear();
		}
	}

	private void o__dup101483(double P_0)
	{
		vwB = (double.IsNaN(vwk) ? 0f : ((float)Math.Clamp(P_0 - vwk, 0.0, 0.1)));
		vwk = P_0;
		vtQ = P_0;
		F__dup101816(false);
		x__dup101819(false);
	}

	private void Y()
	{
		if (!N__dup101798())
		{
			x__dup101819(true);
		}
	}

	private void L()
	{
		x__dup101819(true);
	}

	[SpecialName]
	private SKPoint? y()
	{
		SKPoint? sKPoint = S();
		if (sKPoint.HasValue)
		{
			SKPoint valueOrDefault = sKPoint.GetValueOrDefault();
			return v__dup101649(valueOrDefault.X, valueOrDefault.Y);
		}
		return null;
	}

	private static bool o__dup101484(SKPoint? P_0, SKRect P_1)
	{
		if (P_0.HasValue)
		{
			SKPoint valueOrDefault = P_0.GetValueOrDefault();
			return P_1.Contains(valueOrDefault);
		}
		return false;
	}

	private bool o__dup101485(IslandHit P_0, SKPoint? P_1, SKRect P_2, int P_3 = 0)
	{
		if (K().o() == P_0 && K().v() == P_3)
		{
			return o__dup101484(P_1, P_2);
		}
		return false;
	}

	private float o__dup101486(IslandHit P_0, bool P_1, int P_2 = 0)
	{
		return o__dup101487(vwE, (P_0, P_2), P_1, 12f);
	}

	private float v__dup101660(IslandHit P_0, bool P_1, int P_2 = 0)
	{
		return o__dup101487(vwW, (P_0, P_2), P_1, 22f);
	}

	private float o__dup101487(Dictionary<(IslandHit, int), float> table, (IslandHit, int) P_1, bool P_2, float P_3)
	{
		float num = (P_2 ? 1f : 0f);
		if (vwA)
		{
			return num;
		}
		float num2 = v__dup101668(table.GetValueOrDefault(P_1), num, P_3, vwB);
		if (Q__dup101741(num2, num))
		{
			F__dup101816(true);
		}
		else
		{
			num2 = num;
		}
		table[P_1] = num2;
		return num2;
	}

	private void v__dup101661(SKCanvas P_0, SKRect P_1, float P_2, float P_3, float P_4)
	{
		if (!(P_3 <= 0.003f))
		{
			ven.Color = SKColors.White.WithAlpha((byte)(46f * P_3 * P_4));
			P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(P_2)), ven);
		}
	}

	[SpecialName]
	public bool T()
	{
		if (!vtx)
		{
			if (p__dup101821().R().Alpha != byte.MaxValue)
			{
				if (p__dup101821().Q())
				{
					if ((object)QHT == null)
					{
						return U();
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKPointI q()
	{
		return vwN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101488(SKPointI P_0)
	{
		vwN = P_0;
	}

	private float R__dup101711(SKRect P_0)
	{
		return Math.Clamp(((H() ? P_0.Width : P_0.Height) - 4f) / 16f, 0.2f, 1f);
	}

	private bool o__dup101489(SKCanvas P_0, SKPath P_1, SKRect P_2, float P_3, float P_4)
	{
		Xc xc = QHT;
		if ((object)xc == null)
		{
			return false;
		}
		SKMatrix totalMatrix = P_0.TotalMatrix;
		SKRect sKRect = totalMatrix.MapRect(P_2);
		float scaleX = totalMatrix.ScaleX;
		float num = P_3 * scaleX;
		bool flag = P_4 > 0.01f;
		float num2 = f() switch
		{
			IslandSide.Left => sKRect.Left, 
			IslandSide.Right => sKRect.Right, 
			_ => sKRect.Top, 
		};
		float num3 = (flag ? (MathF.Min(P_4, (H() ? P_2.Width : P_2.Height) / 2f) * scaleX) : 0f);
		SKRect sKRect2 = (flag ? (f() switch
		{
			IslandSide.Left => new SKRect(sKRect.Left - num, sKRect.Top, sKRect.Right, sKRect.Bottom), 
			IslandSide.Right => new SKRect(sKRect.Left, sKRect.Top, sKRect.Right + num, sKRect.Bottom), 
			_ => new SKRect(sKRect.Left, sKRect.Top - num, sKRect.Right, sKRect.Bottom), 
		}) : sKRect);
		sKRect = sKRect2;
		using SKShader sKShader = XC.o(xc, sKRect, num, scaleX, p__dup101821().R(), q(), num3, num2, f(), R__dup101711(P_2) * (H() ? 0.5f : 1f));
		if (sKShader == null)
		{
			return false;
		}
		P_0.Save();
		P_0.ClipPath(P_1, SKClipOperation.Intersect, antialias: true);
		P_0.ResetMatrix();
		using SKPaint paint = new SKPaint
		{
			Shader = sKShader,
			IsAntialias = true
		};
		P_0.DrawRect(H() ? SKRect.Inflate(sKRect, 2f, 2f + num3) : SKRect.Inflate(sKRect, 2f + num3, 2f), paint);
		P_0.Restore();
		return true;
	}

	internal static SKColor o__dup101490(int P_0, bool P_1)
	{
		if (!P_1 && P_0 <= 50)
		{
			if (P_0 <= 20)
			{
				return vwD;
			}
			return vwF;
		}
		return vwC;
	}

	private void o__dup101491(SKCanvas P_0, SKRect P_1, float P_2, kR P_3)
	{
		byte alpha = (byte)(255f * P_2);
		float midY = P_1.MidY;
		float num = P_1.Left + 16f;
		float num2 = (P_3.v() ? 0f : Math.Clamp(P_3.o(), 0f, 1f));
		LucideIcon lucideIcon;
		if (P_3.v())
		{
			lucideIcon = LucideIcon.VolumeX;
		}
		else if (num2 > 0.66f)
		{
			lucideIcon = LucideIcon.Volume;
		}
		else
		{
			lucideIcon = ((num2 > 0.01f) ? LucideIcon.Volume1 : LucideIcon.VolumeX);
		}
		XM.o__dup101902(P_0, lucideIcon, num + 9f, midY, 22f, veu.WithAlpha(alpha));
		o__dup101493(P_0, num + 34f, P_1.Right - 16f, midY, num2, P_2);
	}

	private void o__dup101492(SKCanvas P_0, SKRect P_1, float P_2, kB P_3)
	{
		byte alpha = (byte)(255f * P_2);
		float midY = P_1.MidY;
		float num = P_1.Left + 27f;
		float num2 = (float)Math.Clamp(P_3.v(), 0, 100) / 100f;
		XM.o__dup101902(P_0, LucideIcon.Sun, num, midY, 22f, veu.WithAlpha(alpha));
		o__dup101493(P_0, P_1.Left + 50f, P_1.Right - 16f, midY, num2, P_2);
	}

	private void o__dup101493(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4, float P_5)
	{
		SKRect rect = new SKRect(P_1, P_3 - 3f, P_2, P_3 + 3f);
		ven.Color = veq.WithAlpha((byte)(51f * P_5));
		P_0.DrawRoundRect(new SKRoundRect(rect, 3f), ven);
		if (P_4 > 0f)
		{
			ven.Color = t().WithAlpha((byte)(255f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(P_1, rect.Top, P_1 + rect.Width * P_4, rect.Bottom), 3f), ven);
		}
	}

	private static SKImage? i()
	{
		try
		{
			using Stream stream = typeof(XE).Assembly.GetManifestResourceStream(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oh());
			if (stream == null)
			{
				return null;
			}
			using SKData data = SKData.Create(stream);
			return SKImage.FromEncodedData(data);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jl() + ex.Message);
			return null;
		}
	}

	private void v__dup101662(SKCanvas P_0, SKRect P_1, float P_2)
	{
		byte alpha = (byte)(255f * P_2);
		SKRect dest = SKRect.Create(P_1.Left + 16f, P_1.MidY - 20f, 40f, 40f);
		SKImage value = vwx.Value;
		if (value != null)
		{
			P_0.DrawImage(value, dest, veb, o__dup101430(veu.WithAlpha(alpha)));
		}
		float num = dest.Right + 12f;
		float num2 = P_1.Right - 18f - num;
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jC()), vAb, num2), num, P_1.MidY - 4f, SKTextAlign.Left, vAb, vem);
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jM()), vAj, num2), num, P_1.MidY + 16f, SKTextAlign.Left, vAj, vem);
	}

	private void R__dup101712(SKCanvas P_0, SKRect P_1, float P_2, Xv P_3)
	{
		BQ bQ = P_3.QHy;
		if ((object)bQ != null)
		{
			o__dup101440(IslandHit.Notification, P_1);
			bool flag = P_3.N() > 1;
			int num = Math.Clamp(P_3.Z(), 0, Math.Max(0, P_3.N() - 1));
			if ((object)bQ != vwp)
			{
				bool flag2 = (object)vwp != null && P_2 > 0.5f;
				ref float reference = ref vwa;
				float num2;
				if (flag2)
				{
					num2 = ((num > vwg) ? 1f : (-1f));
				}
				else
				{
					num2 = 0f;
				}
				reference = num2;
				vwp = bQ;
			}
			vwg = num;
			vwa = v__dup101668(vwa, 0f, 16f, vwB);
			if (MathF.Abs(vwa) > 0.01f)
			{
				F__dup101816(true);
			}
			else
			{
				vwa = 0f;
			}
			if (flag)
			{
				o__dup101495(P_0, P_1, P_2, P_3.N() - 1 - num);
				o__dup101494(P_0, P_1, P_2, num, P_3.N());
			}
			P_0.Save();
			P_0.Translate(0f, vwa * 18f);
			o__dup101496(P_0, P_1, P_2 * (1f - MathF.Abs(vwa) * 0.8f), bQ, flag ? E__dup101752(P_3.N()) : 0f);
			P_0.Restore();
		}
	}

	private float E__dup101752(int P_0)
	{
		if (P_0 > 5)
		{
			return o__dup101596(vdR, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jD()) + 6f;
		}
		return 12f;
	}

	private void o__dup101494(SKCanvas P_0, SKRect P_1, float P_2, int P_3, int P_4)
	{
		float num = P_1.Right - 16f;
		if (P_4 > 5)
		{
			vem.Color = o__dup101429(153, P_2);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_3 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew());
			defaultInterpolatedStringHandler.AppendFormatted(P_4);
			o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), num + 2f, P_1.MidY + 4f, SKTextAlign.Right, vdR, vem);
			return;
		}
		float num2 = (float)(P_4 - 1) * 8f + 10f;
		float num3 = P_1.MidY - num2 / 2f;
		for (int num4 = 0; num4 < P_4; num4++)
		{
			float num5 = ((num4 == P_3) ? 10f : 4f);
			ven.Color = ((num4 == P_3) ? t().WithAlpha((byte)(230f * P_2)) : veu.WithAlpha((byte)(76f * P_2)));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num - 2f, num3, 4f, num5), 2f), ven);
			num3 += num5 + 4f;
		}
	}

	private void o__dup101495(SKCanvas P_0, SKRect P_1, float P_2, int P_3)
	{
		if (P_3 > 0)
		{
			ven.Color = SKColors.White.WithAlpha((byte)(28f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(P_1.Left + 44f, P_1.Bottom - 7f, P_1.Right - 44f, P_1.Bottom + 6f), k__dup101774(6f)), ven);
		}
	}

	private void o__dup101496(SKCanvas P_0, SKRect P_1, float P_2, BQ P_3, float P_4)
	{
		byte alpha = (byte)(255f * P_2);
		float num = 36f;
		SKRect sKRect = SKRect.Create(P_1.Left + 18f, P_1.MidY - num / 2f, num, num);
		SKRoundRect rect = new SKRoundRect(sKRect, k__dup101774(9f));
		if (P_3.QHp != null)
		{
			P_0.Save();
			P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
			P_0.DrawImage(P_3.QHp, o__dup101449(P_3.QHp, sKRect), veb, o__dup101430(veu.WithAlpha(alpha)));
			P_0.Restore();
		}
		else
		{
			ven.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(31f * P_2));
			P_0.DrawRoundRect(rect, ven);
			if (P_3.B() != NoticeGlyph.None)
			{
				o__dup101540(P_0, P_3.B(), sKRect.MidX, sKRect.MidY, num * 0.5f, veu.WithAlpha((byte)(224f * P_2)));
			}
			else
			{
				vem.Color = veu.WithAlpha((byte)(204f * P_2));
				string text = ((P_3.R().Length > 0) ? P_3.R().Substring(0, 1).ToUpperInvariant() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jF());
				o__dup101595(P_0, text, sKRect.MidX, sKRect.MidY + 6f, SKTextAlign.Center, vAb, vem);
			}
		}
		float num2 = sKRect.Right + 14f;
		float num3 = P_1.Right - 18f - P_4 - num2;
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, v__dup101690(P_3.E(), vAb, num3), num2, P_1.MidY - 4f, SKTextAlign.Left, vAb, vem);
		vem.Color = o__dup101429(153, P_2);
		string text2 = ((P_3.W().Length > 0) ? P_3.W() : P_3.R());
		o__dup101595(P_0, v__dup101690(text2, vAj, num3), num2, P_1.MidY + 16f, SKTextAlign.Left, vAj, vem);
	}

	private void Q__dup101738(SKCanvas P_0, SKRect P_1, float P_2, Xv P_3)
	{
		byte alpha = (byte)(255f * P_2);
		float midY = P_1.MidY;
		float num = P_1.Left + 22f;
		ven.Color = t().WithAlpha(alpha);
		P_0.DrawCircle(num, midY, 8f, ven);
		vez.StrokeWidth = 2f;
		vez.Color = p__dup101821().R().WithAlpha(alpha);
		P_0.DrawLine(num - 3.5f, midY, num - 1f, midY + 2.8f, vez);
		P_0.DrawLine(num - 1f, midY + 2.8f, num + 4f, midY - 2.8f, vez);
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, v__dup101690(P_3.k(), vAj, P_1.Right - 16f - (num + 16f)), num + 16f, midY + 5f, SKTextAlign.Left, vAj, vem);
	}

	private void o__dup101497(SKCanvas P_0, SKRect P_1, float P_2, bool P_3)
	{
		float midY = P_1.MidY;
		float num = P_1.Left + 24f;
		o__dup101339(P_0, num, midY, 11f, P_3, P_2);
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, P_3 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jp()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jx()), num + 20f, midY + 5f, SKTextAlign.Left, vAj, vem);
	}

	private void o__dup101498(SKCanvas P_0, SKRect P_1, float P_2, Ek P_3)
	{
		byte alpha = (byte)(255f * P_2);
		float midY = P_1.MidY;
		float num = P_1.Left + 24f;
		XM.o__dup101902(P_0, P_3.o() switch
		{
			LockKey.CapsLock => LucideIcon.ArrowBigUpDash, 
			LockKey.NumLock => LucideIcon.Hash, 
			_ => LucideIcon.ArrowDownUp, 
		}, num, midY, 22f, P_3.v() ? t().WithAlpha(alpha) : veu.WithAlpha((byte)(160f * P_2)));
		LockKey lockKey = P_3.o();
		bool flag = P_3.v();
		string text = lockKey switch
		{
			LockKey.CapsLock => (!flag) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ja()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jg()), 
			LockKey.NumLock => (!flag) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jt()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.je()), 
			_ => (!flag) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jf()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jw()), 
		};
		float num2 = P_1.Right - 20f;
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, v__dup101690(text, vAj, num2 - 12f - (num + 20f)), num + 20f, midY + 5f, SKTextAlign.Left, vAj, vem);
		if (P_3.v())
		{
			ven.Color = t().WithAlpha(alpha);
			P_0.DrawCircle(num2, midY, 4f, ven);
		}
		else
		{
			vez.StrokeWidth = 1.5f;
			vez.Color = veu.WithAlpha((byte)(102f * P_2));
			P_0.DrawCircle(num2, midY, 3.5f, vez);
		}
	}

	private void E__dup101753(SKCanvas P_0, SKRect P_1, float P_2, Xv P_3)
	{
		byte alpha = (byte)(255f * P_2);
		float midY = P_1.MidY;
		bool flag = P_3.o() == HudKind.DeviceConnected;
		R__dup101717(P_0, P_1.Left + 24f, midY, 1f, (flag ? vwl : veu).WithAlpha(alpha));
		float num = P_1.Right - 16f;
		string text = P_3.E().v();
		string text2 = (flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jA());
		float num2 = num - (P_1.Left + 46f) - ((flag && P_3.E().R().HasValue) ? 44f : 0f);
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, v__dup101690(text + text2, vAj, num2), P_1.Left + 46f, midY + 5f, SKTextAlign.Left, vAj, vem);
		if (flag)
		{
			int? num3 = P_3.E().R();
			if (num3.HasValue)
			{
				int valueOrDefault = num3.GetValueOrDefault();
				SKColor sKColor = o__dup101490(valueOrDefault, false);
				vem.Color = sKColor.WithAlpha(alpha);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), num, midY + 5f, SKTextAlign.Right, vAj, vem);
			}
		}
	}

	private void W__dup101766(SKCanvas P_0, SKRect P_1, float P_2, Xv P_3)
	{
		byte alpha = (byte)(255f * P_2);
		float midY = P_1.MidY;
		int num = Math.Clamp(P_3.R().v(), 0, 100);
		SKColor sKColor = o__dup101490(num, P_3.o() == HudKind.Charging);
		float num2 = P_1.Left + 14f;
		SKRect sKRect = SKRect.Create(num2, midY - 14f, 28f, 28f);
		bool flag = P_3.o() == HudKind.Charging;
		XM.o__dup101901(P_0, flag ? LucideIcon.BatteryCharging : LucideIcon.Battery, sKRect, (flag ? vwC : veu).WithAlpha((byte)(208f * P_2)));
		if (!flag)
		{
			float num3 = sKRect.Width / 24f;
			ven.Color = sKColor.WithAlpha(alpha);
			SKRect rect = SKRect.Create(sKRect.Left + 4f * num3, sKRect.Top + 9f * num3, 12f * num3 * (float)num / 100f, 6f * num3);
			if (rect.Width > 0.5f)
			{
				P_0.DrawRoundRect(new SKRoundRect(rect, 1f), ven);
			}
		}
		string text = P_3.o() switch
		{
			HudKind.Charging => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iu()), 
			HudKind.Unplugged => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ih()), 
			HudKind.LowBattery => (num <= 10) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jO()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jd()), 
			_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 
		};
		if (P_3.k().Length > 0)
		{
			text = ((text.Length > 0) ? (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C() + P_3.k()) : P_3.k());
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
		string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		float num4 = o__dup101596(vdR, text2);
		vem.Color = veu.WithAlpha((byte)(204f * P_2));
		o__dup101595(P_0, v__dup101690(text, vAj, P_1.Right - 16f - num4 - 10f - (num2 + 40f)), num2 + 40f, midY + 5f, SKTextAlign.Left, vAj, vem);
		vem.Color = sKColor.WithAlpha(alpha);
		o__dup101595(P_0, text2, P_1.Right - 16f, midY + 5f, SKTextAlign.Right, vdR, vem);
	}

	private void o__dup101499(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, DateTimeOffset P_4)
	{
		if (H())
		{
			R__dup101713(P_0, P_1, P_2, P_3, P_4);
		}
		else
		{
			v__dup101663(P_0, P_1, P_2, P_3, P_4);
		}
	}

	private void v__dup101663(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, DateTimeOffset P_4)
	{
		float num = P_1.Left + 14f;
		float num2 = P_1.Right - (P_3.I().Q() ? 24f : 14f);
		float num3 = (num + num2) / 2f;
		float num4 = P_1.MidY + 4.5f;
		byte alpha = (byte)(255f * P_2);
		switch (P_3.J().o())
		{
		case IdleFaceKind.Time:
			o__dup101501(P_0, num3, num4, SKTextAlign.Center, P_4, P_2);
			break;
		case IdleFaceKind.Date:
			vem.Color = veu.WithAlpha(alpha);
			o__dup101595(P_0, o__dup101502(P_4), num3, num4, SKTextAlign.Center, vAn, vem);
			break;
		case IdleFaceKind.Weather:
			o__dup101503(P_0, num3, P_1.MidY, num4, P_3.F(), P_4, P_2, true);
			break;
		case IdleFaceKind.TimeWeather:
			o__dup101501(P_0, num + 2f, num4, SKTextAlign.Left, P_4, P_2);
			o__dup101503(P_0, num2 - 2f, P_1.MidY, num4, P_3.F(), P_4, P_2, false);
			break;
		case IdleFaceKind.Battery:
			o__dup101504(P_0, num3, P_1.MidY, num4, P_3, P_4, P_2);
			break;
		case IdleFaceKind.Computer:
			o__dup101505(P_0, num + 2f, num2 - 2f, num4, P_3.p(), P_2);
			break;
		case IdleFaceKind.NextEvent:
			o__dup101506(P_0, num, num2, P_1.MidY, num4, P_3.M(), P_4, P_2);
			break;
		case IdleFaceKind.Pet:
			o__dup101560(P_0, P_1, P_3.J(), P_2);
			break;
		}
	}

	private void R__dup101713(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, DateTimeOffset P_4)
	{
		float midX = P_1.MidX;
		float num = P_1.Top + P_1.Width / 2f;
		byte alpha = (byte)(255f * P_2);
		switch (P_3.J().o())
		{
		case IdleFaceKind.Time:
		case IdleFaceKind.TimeWeather:
			o__dup101586(P_0, P_1, global::o.K.v(P_4).Digits, P_2);
			break;
		case IdleFaceKind.Date:
			XM.o__dup101902(P_0, LucideIcon.Calendar, midX, num, 16f, veu.WithAlpha(alpha));
			o__dup101500(P_0, P_1, P_4.Day.ToString(), P_4.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jH()).ToUpperInvariant(), P_2);
			break;
		case IdleFaceKind.Weather:
			if (P_3.F().p())
			{
				XM.o__dup101902(P_0, R__dup101726(P_3.F().v(P_4)), midX, num, 16f, veu.WithAlpha(alpha));
				o__dup101500(P_0, P_1, v__dup101664(P_3.F().R()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_2);
			}
			break;
		case IdleFaceKind.Battery:
			if (P_3.H().N().o())
			{
				BD bD = P_3.H().N();
				XM.o__dup101902(P_0, bD.Q() ? LucideIcon.BatteryCharging : LucideIcon.Battery, midX, num, 16f, veu.WithAlpha(alpha));
				o__dup101500(P_0, P_1, bD.v().ToString(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od(), P_2);
			}
			break;
		case IdleFaceKind.Computer:
		{
			XM.o__dup101902(P_0, LucideIcon.Cpu, midX, num, 16f, veu.WithAlpha(alpha));
			SKRect sKRect = P_1;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
			defaultInterpolatedStringHandler.AppendFormatted(P_3.p().o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			o__dup101500(P_0, sKRect, defaultInterpolatedStringHandler.ToStringAndClear(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od(), P_2);
			break;
		}
		case IdleFaceKind.NextEvent:
		{
			y y2 = o__dup101507(P_3.M(), P_4);
			if ((object)y2 != null)
			{
				XM.o__dup101902(P_0, LucideIcon.Calendar, midX, num, 16f, t().WithAlpha(alpha));
				o__dup101500(P_0, P_1, o__dup101508(y2.R(), P_4), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_2);
			}
			break;
		}
		case IdleFaceKind.Pet:
			v__dup101682(P_0, P_1, P_3.J(), P_2);
			break;
		}
	}

	private void o__dup101500(SKCanvas P_0, SKRect P_1, string P_2, string P_3, float P_4)
	{
		float num = P_1.MidY + 10f;
		vem.Color = veu.WithAlpha((byte)(255f * P_4));
		o__dup101595(P_0, P_2, P_1.MidX, num, SKTextAlign.Center, vdR, vem);
		if (P_3.Length != 0)
		{
			vem.Color = o__dup101429(153, P_4);
			o__dup101595(P_0, P_3, P_1.MidX, num + 15f, SKTextAlign.Center, vAn, vem);
		}
	}

	private void o__dup101501(SKCanvas P_0, float P_1, float P_2, SKTextAlign P_3, DateTimeOffset P_4, float P_5)
	{
		(string Digits, string Suffix) tuple = global::o.K.v(P_4);
		string item = tuple.Digits;
		string item2 = tuple.Suffix;
		float num = o__dup101596(vdR, item);
		float num2 = ((item2.Length > 0) ? (3f + o__dup101596(vAn, item2)) : 0f);
		float num3 = P_3 switch
		{
			SKTextAlign.Center => P_1 - (num + num2) / 2f, 
			SKTextAlign.Right => P_1 - num - num2, 
			_ => P_1, 
		};
		vem.Color = veu.WithAlpha((byte)(255f * P_5));
		o__dup101595(P_0, item, num3, P_2, SKTextAlign.Left, vdR, vem);
		if (item2.Length != 0)
		{
			vem.Color = o__dup101429(153, P_5);
			o__dup101595(P_0, item2, num3 + num + 3f, P_2, SKTextAlign.Left, vAn, vem);
		}
	}

	private static string o__dup101502(DateTimeOffset P_0)
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		string text = currentCulture.DateTimeFormat.MonthDayPattern.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jc());
		return (P_0.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jH(), currentCulture) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + P_0.ToString(text, currentCulture)).ToUpper(currentCulture);
	}

	private static string v__dup101664(double P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted((int)Math.Round(P_0));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jh());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void o__dup101503(SKCanvas P_0, float P_1, float P_2, float P_3, Bb P_4, DateTimeOffset P_5, float P_6, bool P_7)
	{
		if (!P_4.p())
		{
			XM.o__dup101902(P_0, LucideIcon.Cloud, P_7 ? P_1 : (P_1 - 8f), P_2, 15f, o__dup101429(128, P_6));
			return;
		}
		string text = v__dup101664(P_4.R());
		float num = o__dup101596(vdR, text);
		float num2 = (P_7 ? (P_1 - (20f + num) / 2f) : (P_1 - 15f - 5f - num));
		XM.o__dup101902(P_0, R__dup101726(P_4.v(P_5)), num2 + 7.5f, P_2, 15f, veu.WithAlpha((byte)(230f * P_6)));
		vem.Color = veu.WithAlpha((byte)(255f * P_6));
		o__dup101595(P_0, text, num2 + 15f + 5f, P_3, SKTextAlign.Left, vdR, vem);
	}

	private void o__dup101504(SKCanvas P_0, float P_1, float P_2, float P_3, XF P_4, DateTimeOffset P_5, float P_6)
	{
		BD bD = P_4.H().N();
		if (!bD.o())
		{
			o__dup101501(P_0, P_1, P_3, SKTextAlign.Center, P_5, P_6);
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(bD.v());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		float num = o__dup101596(vdR, text);
		float num2 = P_1 - (23f + num) / 2f;
		SKColor sKColor;
		if (bD.Q())
		{
			sKColor = vwC;
		}
		else
		{
			sKColor = ((bD.v() <= 20) ? vwD : veu);
		}
		XM.o__dup101902(P_0, bD.Q() ? LucideIcon.BatteryCharging : LucideIcon.Battery, num2 + 9f, P_2, 18f, sKColor.WithAlpha((byte)(255f * P_6)));
		vem.Color = veu.WithAlpha((byte)(255f * P_6));
		o__dup101595(P_0, text, num2 + 18f + 5f, P_3, SKTextAlign.Left, vdR, vem);
	}

	private void o__dup101505(SKCanvas P_0, float P_1, float P_2, float P_3, Bs P_4, float P_5)
	{
		vem.Color = o__dup101429(153, P_5);
		o__dup101595(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OH(), P_1, P_3, SKTextAlign.Left, vAn, vem);
		vem.Color = veu.WithAlpha((byte)(255f * P_5));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(P_4.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
		o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), P_1 + o__dup101596(vAn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OH()) + 5f, P_3, SKTextAlign.Left, vdR, vem);
		float? num = P_4.B();
		string text2;
		string text3;
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			string text = global::v.vl.o(valueOrDefault, M__dup101809());
			text2 = text;
			text3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(P_4.R(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
			string text = defaultInterpolatedStringHandler2.ToStringAndClear();
			text2 = text;
			text3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jI();
		}
		o__dup101595(P_0, text2, P_2, P_3, SKTextAlign.Right, vdR, vem);
		if (text3.Length != 0)
		{
			vem.Color = o__dup101429(153, P_5);
			o__dup101595(P_0, text3, P_2 - o__dup101596(vdR, text2) - 5f, P_3, SKTextAlign.Right, vAn, vem);
		}
	}

	private void o__dup101506(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4, IReadOnlyList<y> P_5, DateTimeOffset P_6, float P_7)
	{
		y y2 = o__dup101507(P_5, P_6);
		if ((object)y2 == null)
		{
			vem.Color = o__dup101429(128, P_7);
			o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ju()), vAn, P_2 - P_1), (P_1 + P_2) / 2f, P_4, SKTextAlign.Center, vAn, vem);
			return;
		}
		string text = ((y2.R() <= P_6) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jS()) : o__dup101508(y2.R(), P_6));
		float num = o__dup101596(vdR, text);
		ven.Color = t().WithAlpha((byte)(255f * P_7));
		P_0.DrawCircle(P_1 + 3f, P_3, 3f, ven);
		vem.Color = veu.WithAlpha((byte)(255f * P_7));
		o__dup101595(P_0, v__dup101690(y2.v(), vAn, P_2 - P_1 - num - 18f), P_1 + 11f, P_4, SKTextAlign.Left, vAn, vem);
		vem.Color = t().WithAlpha((byte)(255f * P_7));
		o__dup101595(P_0, text, P_2, P_4, SKTextAlign.Right, vdR, vem);
	}

	private static y? o__dup101507(IReadOnlyList<y> P_0, DateTimeOffset P_1)
	{
		return (from y2 in P_0
			where !y2.E() && y2.Q() > P_1 && y2.R().Date == P_1.Date
			orderby y2.R()
			select y2).FirstOrDefault();
	}

	private static string o__dup101508(DateTimeOffset P_0, DateTimeOffset P_1)
	{
		TimeSpan timeSpan = P_0 - P_1;
		if (timeSpan <= TimeSpan.Zero)
		{
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jS());
		}
		if (!(timeSpan.TotalMinutes < 60.0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)Math.Round(timeSpan.TotalHours));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jK());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler2.AppendFormatted((int)Math.Ceiling(timeSpan.TotalMinutes));
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TJ());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	private SKColor o__dup101509(SKImage? P_0, SKColor P_1)
	{
		if (P_0 == null)
		{
			return P_1;
		}
		if (vww.TryGetValue(P_0, out StrongBox<SKColor> value))
		{
			return value.Value;
		}
		SKColor sKColor = P_1;
		try
		{
			using SKBitmap sKBitmap = new SKBitmap(12, 12, SKColorType.Rgba8888, SKAlphaType.Unpremul);
			using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
			{
				sKCanvas.Clear(SKColors.Transparent);
				sKCanvas.DrawImage(P_0, new SKRect(0f, 0f, 12f, 12f), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
			}
			List<Wp> list = new List<Wp>();
			for (int num = 0; num < 12; num++)
			{
				for (int num2 = 0; num2 < 12; num2++)
				{
					SKColor pixel = sKBitmap.GetPixel(num2, num);
					if (pixel.Alpha > 160)
					{
						list.Add(new Wp(pixel.Red, pixel.Green, pixel.Blue));
					}
				}
			}
			RL? rL = RL.o(list);
			if (rL.HasValue)
			{
				RL valueOrDefault = rL.GetValueOrDefault();
				sKColor = new SKColor(valueOrDefault.v().o(), valueOrDefault.v().v(), valueOrDefault.v().R());
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jV() + ex.Message);
		}
		vww.AddOrUpdate(P_0, new StrongBox<SKColor>(sKColor));
		return sKColor;
	}

	private void N__dup101800(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		Xt xt = P_3.U();
		SKPoint? sKPoint = y();
		float num = (sKRect.Width - 16f) / 3f;
		o__dup101510(P_0, SKRect.Create(sKRect.Left, sKRect.Top, num, 36f), LucideIcon.Camera, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.js()), IslandHit.Screenshot, true, false, P_2, sKPoint);
		o__dup101510(P_0, SKRect.Create(sKRect.Left + num + 8f, sKRect.Top, num, 36f), LucideIcon.Scissors, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jY()), IslandHit.Snip, true, false, P_2, sKPoint);
		o__dup101510(P_0, SKRect.Create(sKRect.Left + (num + 8f) * 2f, sKRect.Top, num, 36f), null, xt.v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Th()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jL()), IslandHit.ScreenRecord, xt.R(), xt.v(), P_2, sKPoint);
		float num2 = sKRect.Top + 36f + 12f;
		float num3 = (sKRect.Width - 30f) / 6f;
		for (int num4 = 0; num4 < 6; num4++)
		{
			kr kr2 = ((num4 < xt.o().Count) ? xt.o()[num4] : kr.vQo);
			o__dup101511(P_0, SKRect.Create(sKRect.Left + (float)num4 * (num3 + 6f), num2, num3, sKRect.Bottom - num2), kr2, num4, P_2, sKPoint);
		}
	}

	private void o__dup101510(SKCanvas P_0, SKRect P_1, LucideIcon? P_2, string P_3, IslandHit P_4, bool P_5, bool P_6, float P_7, SKPoint? P_8)
	{
		float num = (P_5 ? 1f : 0.35f);
		float num2 = (P_5 ? o__dup101486(P_4, o__dup101484(P_8, P_1)) : 0f);
		float num3 = (P_5 ? v__dup101660(P_4, o__dup101485(P_4, P_8, P_1)) : 0f);
		P_0.Save();
		float num4 = 1f - 0.05f * num3;
		P_0.Scale(num4, num4, P_1.MidX, P_1.MidY);
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(13f));
		ven.Color = (P_6 ? vaU.WithAlpha((byte)(64f * P_7)) : SKColors.White.WithAlpha((byte)((18f + 12f * num2) * P_7 * num)));
		P_0.DrawRoundRect(rect, ven);
		float num5 = o__dup101596(vAn, P_3);
		float num6 = P_1.MidX - num5 / 2f - 9f;
		if (P_2.HasValue)
		{
			LucideIcon valueOrDefault = P_2.GetValueOrDefault();
			XM.o__dup101902(P_0, valueOrDefault, num6, P_1.MidY, 15f, veu.WithAlpha((byte)(230f * P_7 * num)));
		}
		else
		{
			if (P_6 && !N__dup101798())
			{
				float num7 = (float)(vtQ % 1.2 / 1.2);
				ven.Color = vaU.WithAlpha((byte)(128f * (1f - num7) * P_7));
				P_0.DrawCircle(num6, P_1.MidY, 5f + 6f * num7, ven);
				Y();
			}
			ven.Color = (P_6 ? veu : vaU).WithAlpha((byte)(255f * P_7 * num));
			if (P_6)
			{
				P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num6 - 4f, P_1.MidY - 4f, 8f, 8f), 1.5f), ven);
			}
			else
			{
				P_0.DrawCircle(num6, P_1.MidY, 5f, ven);
			}
		}
		vem.Color = veu.WithAlpha((byte)(240f * P_7 * num));
		o__dup101595(P_0, P_3, num6 + 11f, P_1.MidY + 4f, SKTextAlign.Left, vAn, vem);
		P_0.Restore();
		if (P_5)
		{
			o__dup101440(P_4, P_1);
		}
	}

	private void o__dup101511(SKCanvas P_0, SKRect P_1, kr P_2, int P_3, float P_4, SKPoint? P_5)
	{
		float num = o__dup101486(IslandHit.LaunchSlot, o__dup101484(P_5, P_1), P_3);
		float num2 = v__dup101660(IslandHit.LaunchSlot, o__dup101485(IslandHit.LaunchSlot, P_5, P_1, P_3), P_3);
		SKRect rect = SKRect.Create(P_1.MidX - 21f, P_1.Top + 4f - 3f * num, 42f, 42f);
		P_0.Save();
		float num3 = 1f + 0.06f * num - 0.1f * num2;
		P_0.Scale(num3, num3, rect.MidX, rect.MidY);
		if (P_2.E())
		{
			using SKPathEffect pathEffect = SKPathEffect.CreateDash(new float[2] { 4f, 4f }, 0f);
			vez.StrokeWidth = 1.2f;
			vez.PathEffect = pathEffect;
			vez.Color = veu.WithAlpha((byte)((64f + 48f * num) * P_4));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(12f)), vez);
			vez.PathEffect = null;
			XM.o__dup101902(P_0, LucideIcon.Plus, rect.MidX, rect.MidY, 16f, veu.WithAlpha((byte)((112f + 80f * num) * P_4)));
		}
		else
		{
			SKColor sKColor = o__dup101509(P_2.QHZ, t());
			if (num > 0.01f)
			{
				using SKMaskFilter maskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 8f);
				using SKPaint paint = new SKPaint
				{
					IsAntialias = true,
					Color = sKColor.WithAlpha((byte)(128f * num * P_4)),
					MaskFilter = maskFilter
				};
				P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(rect.Left + 4f, rect.Top + 10f, rect.Width - 8f, rect.Height - 6f), k__dup101774(12f)), paint);
			}
			ven.Color = p__dup101821().R().WithAlpha((byte)(255f * P_4));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(12f)), ven);
			ven.Color = sKColor.WithAlpha((byte)((42f + 26f * num) * P_4));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(12f)), ven);
			SKRect dest = SKRect.Inflate(rect, -8f, -8f);
			SKImage sKImage = P_2.QHZ;
			if (sKImage != null)
			{
				using SKPaint paint2 = new SKPaint
				{
					IsAntialias = true,
					Color = SKColors.White.WithAlpha((byte)(255f * P_4))
				};
				P_0.DrawImage(sKImage, dest, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), paint2);
			}
			else
			{
				XM.o__dup101902(P_0, LucideIcon.AppWindow, rect.MidX, rect.MidY, 20f, veu.WithAlpha((byte)(224f * P_4)));
			}
		}
		P_0.Restore();
		string text = (P_2.E() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jy()) : P_2.R());
		float num4 = P_1.Width - 4f;
		if (!P_2.E() || o__dup101596(vAn, text) <= num4)
		{
			vem.Color = (P_2.E() ? o__dup101429(128, P_4) : veu.WithAlpha((byte)((176f + 79f * num) * P_4)));
			o__dup101595(P_0, v__dup101690(text, vAn, num4), P_1.MidX, P_1.Top + 42f + 20f, SKTextAlign.Center, vAn, vem);
		}
		o__dup101440(IslandHit.LaunchSlot, P_1, P_3);
	}

	private void o__dup101512(SKCanvas P_0, SKRect P_1, float P_2, XX P_3, DateTimeOffset P_4)
	{
		byte alpha = (byte)(255f * P_2);
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		var (text, text2) = global::o.K.v(P_4);
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, text, num, P_1.Top + 31f, SKTextAlign.Left, vAJ, vem);
		if (text2.Length > 0)
		{
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, text2, num + o__dup101596(vAJ, text) + 4f, P_1.Top + 31f, SKTextAlign.Left, vAn, vem);
		}
		vem.Color = t().WithAlpha(alpha);
		o__dup101595(P_0, P_4.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jH()).ToUpperInvariant(), num2, P_1.Top + 19f, SKTextAlign.Right, vAn, vem);
		vH vH2 = P_3.QHz ?? vU.o__dup586(P_4.Offset);
		DateTimeOffset dateTimeOffset = vU.o__dup588(vH2, P_4);
		float num3 = P_1.Bottom - 14f;
		string text3 = global::o.K.o__dup110(dateTimeOffset);
		string text4 = o__dup101513(dateTimeOffset.Offset - P_4.Offset, dateTimeOffset.Date.CompareTo(P_4.Date));
		float num4 = o__dup101596(vAn, text3);
		float num5 = o__dup101596(vAn, text4) + 8f;
		bool flag = num2 - (num + 16f) - num4 - num5 >= 56f;
		float num6 = (flag ? (num2 - num5) : num2);
		XM.o__dup101902(P_0, LucideIcon.Globe, num + 5f, num3 - 4f, 11f, o__dup101429(176, P_2));
		vem.Color = o__dup101429(176, P_2);
		o__dup101595(P_0, v__dup101690(Zm.v__dup100570(vH2.v()), vAn, num6 - num4 - 6f - (num + 16f)), num + 16f, num3, SKTextAlign.Left, vAn, vem);
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, text3, num6, num3, SKTextAlign.Right, vAn, vem);
		if (flag)
		{
			vem.Color = o__dup101429(128, P_2);
			o__dup101595(P_0, text4, num2, num3, SKTextAlign.Right, vAn, vem);
		}
	}

	private static string o__dup101513(TimeSpan P_0, int P_1)
	{
		if (P_1 > 0)
		{
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jr());
		}
		if (P_1 < 0)
		{
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jT());
		}
		if (P_0 == TimeSpan.Zero)
		{
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jq());
		}
		string value = ((P_0 < TimeSpan.Zero) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ji() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR());
		TimeSpan timeSpan = P_0.Duration();
		if (timeSpan.Minutes != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendFormatted((int)timeSpan.TotalHours);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tm());
			defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Minutes);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TJ());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler2.AppendFormatted(value);
		defaultInterpolatedStringHandler2.AppendFormatted((int)timeSpan.TotalHours);
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jK());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	private void o__dup101514(SKCanvas P_0, SKRect P_1, float P_2, XX P_3, SKPoint? P_4)
	{
		byte alpha = (byte)(255f * P_2);
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		IReadOnlyList<vF> readOnlyList = global::v.vx.v__dup688(P_3.QHm ?? Array.Empty<vF>());
		int num3 = Enumerable.Count(readOnlyList, (vF vF3) => !vF3.Q());
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jb()), num, P_1.Top + 19f, SKTextAlign.Left, vAn, vem);
		if (num3 > 0)
		{
			vem.Color = t().WithAlpha(alpha);
			o__dup101595(P_0, num3.ToString(), num + o__dup101596(vAn, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jb())) + 6f, P_1.Top + 19f, SKTextAlign.Left, vAn, vem);
		}
		SKRect sKRect = SKRect.Create(num2 - 20f, P_1.Top + 6f, 20f, 20f);
		float num4 = o__dup101486(IslandHit.TodoAdd, o__dup101484(P_4, sKRect));
		ven.Color = SKColors.White.WithAlpha((byte)((20f + 24f * num4) * P_2));
		P_0.DrawCircle(sKRect.MidX, sKRect.MidY, 10f, ven);
		XM.o__dup101902(P_0, LucideIcon.Plus, sKRect.MidX, sKRect.MidY, 12f, veu.WithAlpha((byte)(208f * P_2)));
		o__dup101440(IslandHit.TodoAdd, SKRect.Inflate(sKRect, 4f, 4f));
		if (readOnlyList.Count > 0)
		{
			o__dup101515(P_0, sKRect, readOnlyList.Count - 2, P_2, P_4);
		}
		if (readOnlyList.Count == 0)
		{
			vem.Color = o__dup101429(128, P_2);
			o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jj()), vAn, num2 - num), num, P_1.Top + 48f, SKTextAlign.Left, vAn, vem);
			return;
		}
		for (int num5 = 0; num5 < Math.Min(2, readOnlyList.Count); num5++)
		{
			vF vF2 = readOnlyList[num5];
			float num6 = P_1.Top + 38f + (float)num5 * 18f;
			SKRect sKRect2 = new SKRect(num - 4f, num6 - 9f, num2 + 4f, num6 + 9f);
			float num7 = o__dup101486(IslandHit.TodoToggle, o__dup101484(P_4, sKRect2), num5);
			vez.StrokeWidth = 1.4f;
			vez.Color = (vF2.Q() ? t() : veu).WithAlpha((byte)((vF2.Q() ? 255f : (144f + 80f * num7)) * P_2));
			P_0.DrawCircle(num + 6f, num6, 5.5f, vez);
			if (vF2.Q())
			{
				ven.Color = t().WithAlpha(alpha);
				P_0.DrawCircle(num + 6f, num6, 5.5f, ven);
				XM.o__dup101902(P_0, LucideIcon.Check, num + 6f, num6, 8f, p__dup101821().B().WithAlpha(alpha));
			}
			vem.Color = (vF2.Q() ? o__dup101429(112, P_2) : veu.WithAlpha((byte)(230f * P_2)));
			string text = v__dup101690(vF2.R(), vAn, num2 - num - 18f);
			o__dup101595(P_0, text, num + 17f, num6 + 4f, SKTextAlign.Left, vAn, vem);
			if (vF2.Q())
			{
				ven.Color = o__dup101429(112, P_2);
				P_0.DrawRect(SKRect.Create(num + 17f, num6, o__dup101596(vAn, text), 1f), ven);
			}
			o__dup101440(IslandHit.TodoToggle, sKRect2, num5);
		}
	}

	private void o__dup101515(SKCanvas P_0, SKRect P_1, int P_2, float P_3, SKPoint? P_4)
	{
		string text;
		if (P_2 <= 0)
		{
			text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qj());
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR());
			defaultInterpolatedStringHandler.AppendFormatted(P_2);
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text2 = text;
		SKRect sKRect = SKRect.Create(P_1.Left - 8f - (o__dup101596(vAn, text2) + 24f), P_1.Top, o__dup101596(vAn, text2) + 24f, P_1.Height);
		float num = o__dup101486(IslandHit.TodoAdd, o__dup101484(P_4, sKRect), 1);
		ven.Color = SKColors.White.WithAlpha((byte)((20f + 24f * num) * P_3));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, sKRect.Height / 2f), ven);
		vem.Color = ((P_2 > 0) ? t() : veu).WithAlpha((byte)(224f * P_3));
		o__dup101595(P_0, text2, sKRect.Left + 9f, sKRect.MidY + 4f, SKTextAlign.Left, vAn, vem);
		XM.o__dup101902(P_0, LucideIcon.ChevronDown, sKRect.Right - 9f, sKRect.MidY, 10f, veu.WithAlpha((byte)(192f * P_3)));
		o__dup101440(IslandHit.TodoAdd, SKRect.Inflate(sKRect, 2f, 4f));
	}

	private void Q__dup101739(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		SKImage sKImage = P_3.QHG;
		if (sKImage == null)
		{
			XM.o__dup101902(P_0, LucideIcon.Image, P_1.MidX, P_1.MidY - 8f, 18f, o__dup101429(153, P_2));
			vem.Color = o__dup101429(153, P_2);
			string text = ((P_3.Q().Length > 0) ? P_3.Q() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jn()));
			o__dup101595(P_0, v__dup101690(text, vAn, P_1.Width - 20f), P_1.MidX, P_1.MidY + 16f, SKTextAlign.Center, vAn, vem);
			return;
		}
		SKImage sKImage2 = o__dup101516(sKImage, P_1, P_0.TotalMatrix.ScaleX);
		if (sKImage2 != null)
		{
			P_0.DrawImage(sKImage2, P_1, vwO, o__dup101430(SKColors.White.WithAlpha((byte)(255f * P_2))));
		}
		o__dup101440(IslandHit.PhotoOpen, P_1, 64);
	}

	private SKImage? o__dup101516(SKImage P_0, SKRect P_1, float P_2)
	{
		int num = (vwA ? 1 : 0);
		int num2 = Math.Max(32, (int)MathF.Ceiling(P_1.Width * P_2 / 32f) * 32);
		int num3 = Math.Max(32, (int)MathF.Ceiling(P_1.Height * P_2 / 32f) * 32);
		(SKImage, int, int) tuple = vwU[num];
		SKImage sKImage = vwH[num];
		if (sKImage != null && tuple.Item1 == P_0 && tuple.Item2 == num2 && tuple.Item3 == num3)
		{
			return sKImage;
		}
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(num2, num3, SKColorType.Bgra8888, SKAlphaType.Premul));
		if (sKSurface == null)
		{
			return vwH[num];
		}
		SKRect sKRect = SKRect.Create(0f, 0f, num2, num3);
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(SKColors.Transparent);
		canvas.ClipRoundRect(new SKRoundRect(sKRect, k__dup101774(16f * (float)num2 / P_1.Width)), SKClipOperation.Intersect, antialias: true);
		canvas.DrawImage(P_0, o__dup101449(P_0, sKRect), new SKSamplingOptions(SKCubicResampler.Mitchell));
		vwH[num]?.Dispose();
		vwH[num] = sKSurface.Snapshot();
		vwU[num] = (Source: P_0, Width: num2, Height: num3);
		return vwH[num];
	}

	private void l__dup101804(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		List<(LucideIcon, string, int, bool)> list = new List<(LucideIcon, string, int, bool)>();
		BD bD = P_3.H().N();
		if (bD.o())
		{
			list.Add((bD.Q() ? LucideIcon.BatteryCharging : LucideIcon.Battery, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jJ()), bD.v(), bD.Q()));
		}
		foreach (kW item5 in P_3.b().QHP ?? Array.Empty<kW>())
		{
			int? num = item5.R();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				list.Add((item5.Q() ? LucideIcon.Headphones : LucideIcon.Bluetooth, item5.v(), valueOrDefault, false));
			}
		}
		float num2 = P_1.Left + 12f;
		float num3 = P_1.Right - 12f;
		if (list.Count == 0)
		{
			XM.o__dup101902(P_0, LucideIcon.Battery, P_1.MidX, P_1.MidY - 8f, 18f, o__dup101429(153, P_2));
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jm()), vAn, P_1.Width - 20f), P_1.MidX, P_1.MidY + 16f, SKTextAlign.Center, vAn, vem);
			return;
		}
		int num4 = Math.Min(3, list.Count);
		float num5 = ((list.Count == 1) ? 0f : MathF.Min(20f, (P_1.Height - 22f) / (float)(num4 - 1)));
		float num6 = P_1.MidY - num5 * (float)(num4 - 1) / 2f;
		for (int num7 = 0; num7 < num4; num7++)
		{
			(LucideIcon, string, int, bool) tuple = list[num7];
			LucideIcon item = tuple.Item1;
			string item2 = tuple.Item2;
			int item3 = tuple.Item3;
			bool item4 = tuple.Item4;
			float num8 = num6 + (float)num7 * num5;
			SKColor sKColor = o__dup101490(item3, item4);
			XM.o__dup101902(P_0, item, num2 + 6f, num8, 12f, veu.WithAlpha((byte)(192f * P_2)));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			float num9 = o__dup101596(vAn, text);
			float num10 = MathF.Min(46f, (num3 - num2) * 0.25f);
			SKRect rect = new SKRect(num3 - num9 - 8f - num10, num8 - 2f, num3 - num9 - 8f, num8 + 2f);
			ven.Color = SKColors.White.WithAlpha((byte)(26f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(rect, 2f), ven);
			ven.Color = sKColor.WithAlpha((byte)(255f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(rect.Left, rect.Top, rect.Left + rect.Width * (float)Math.Clamp(item3, 0, 100) / 100f, rect.Bottom), 2f), ven);
			vem.Color = veu.WithAlpha((byte)(230f * P_2));
			o__dup101595(P_0, v__dup101690(item2, vAn, rect.Left - 8f - (num2 + 18f)), num2 + 18f, num8 + 4f, SKTextAlign.Left, vAn, vem);
			vem.Color = sKColor.WithAlpha((byte)(255f * P_2));
			o__dup101595(P_0, text, num3, num8 + 4f, SKTextAlign.Right, vAn, vem);
		}
	}

	public SKSize b()
	{
		float width = (vej.f() - 32f - 8f) / 2f;
		float height = (vej.S() - 12f - 28f - 8f) / 2f;
		return new SKSize(width, height);
	}

	public unsafe XZ? o__dup101517(WidgetTiles P_0, XF P_1, DateTimeOffset P_2, float P_3, float P_4 = 1f)
	{
		SKSize sKSize = b();
		float num = sKSize.Width * P_4;
		float num2 = sKSize.Height * P_4;
		SKImageInfo sKImageInfo = new SKImageInfo(Math.Max(1, (int)MathF.Ceiling(num * P_3)), Math.Max(1, (int)MathF.Ceiling(num2 * P_3)), SKColorType.Bgra8888, SKAlphaType.Premul);
		bool flag = (p__dup101821().Q() ? ((object)QHq != null) : (p__dup101821().R().Alpha == byte.MaxValue));
		SKSurface sKSurface = o__dup101518(sKImageInfo, flag ? XL.o() : SKPixelGeometry.Unknown);
		if (sKSurface == null)
		{
			return null;
		}
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(SKColors.Transparent);
		int count = canvas.Save();
		canvas.Scale(P_3 * P_4);
		int count2 = vtv.Count;
		SKPoint? sKPoint = S();
		double num3 = vtQ;
		o__dup101480((SKPoint?)null);
		vwA = true;
		vtQ = Math.Max(vtQ, P_1.C());
		List<XN> list = new List<XN>();
		try
		{
			SKRect sKRect = SKRect.Create(0f, 0f, sKSize.Width, sKSize.Height);
			v__dup101665(canvas, sKRect);
			o__dup101519(canvas, P_0, sKRect, 1f, P_1, P_2, null);
			Q__dup101740(canvas, sKRect);
			for (int num4 = count2; num4 < vtv.Count; num4++)
			{
				var (xW, sKRect2) = vtv[num4];
				list.Add(new XN(xW, new SKRect(sKRect2.Left * P_4, sKRect2.Top * P_4, sKRect2.Right * P_4, sKRect2.Bottom * P_4)));
			}
		}
		finally
		{
			canvas.RestoreToCount(count);
			vwA = false;
			o__dup101480(sKPoint);
			vtQ = num3;
			if (vtv.Count > count2)
			{
				vtv.RemoveRange(count2, vtv.Count - count2);
			}
		}
		byte[] array = ArrayPool<byte>.Shared.Rent(sKImageInfo.BytesSize);
		fixed (byte* dstPixels = array)
		{
			if (!sKSurface.ReadPixels(sKImageInfo, (nint)dstPixels, sKImageInfo.RowBytes, 0, 0))
			{
				ArrayPool<byte>.Shared.Return(array);
				return null;
			}
		}
		return new XZ(array, sKImageInfo.Width, sKImageInfo.Height, num, num2, list);
	}

	private SKSurface? o__dup101518(SKImageInfo P_0, SKPixelGeometry P_1)
	{
		if (vwc.TryGetValue((P_0.Width, P_0.Height, P_1), out SKSurface value))
		{
			return value;
		}
		if (vwc.Count >= 4)
		{
			j();
		}
		SKSurface sKSurface = SKSurface.Create(P_0, new SKSurfaceProperties(P_1));
		if (sKSurface != null)
		{
			vwc[(P_0.Width, P_0.Height, P_1)] = sKSurface;
		}
		return sKSurface;
	}

	private void j()
	{
		foreach (SKSurface value in vwc.Values)
		{
			value.Dispose();
		}
		vwc.Clear();
	}

	private void n()
	{
		for (int num = 0; num < vwH.Length; num++)
		{
			vwH[num]?.Dispose();
			vwH[num] = null;
		}
	}

	private void v__dup101665(SKCanvas P_0, SKRect P_1)
	{
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(16f));
		if (p__dup101821().Q() && R__dup101714(P_0, P_1))
		{
			return;
		}
		SKColor sKColor = p__dup101821().R();
		SKPaint sKPaint = ven;
		SKColor color;
		if (p__dup101821().Q())
		{
			color = sKColor.WithAlpha(Math.Max(sKColor.Alpha, (byte)192));
		}
		else
		{
			color = ((p__dup101821().v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds()) ? new SKColor(22, 22, 24) : sKColor);
		}
		sKPaint.Color = color;
		P_0.DrawRoundRect(rect, ven);
		if (p__dup101821().Q())
		{
			using SKPath sKPath = new SKPath();
			sKPath.AddRoundRect(rect);
			o__dup101447(P_0, sKPath, P_1, true);
		}
		ven.Color = vAC;
		P_0.DrawRoundRect(rect, ven);
	}

	[SpecialName]
	[CompilerGenerated]
	public SKPointI m()
	{
		return vwI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101666(SKPointI P_0)
	{
		vwI = P_0;
	}

	private bool R__dup101714(SKCanvas P_0, SKRect P_1)
	{
		Xc xc = QHq;
		if ((object)xc == null)
		{
			return false;
		}
		SKMatrix totalMatrix = P_0.TotalMatrix;
		SKRect sKRect = totalMatrix.MapRect(P_1);
		float scaleX = totalMatrix.ScaleX;
		P_0.Save();
		P_0.ResetMatrix();
		bool result = XC.o(P_0, sKRect, k__dup101774(16f) * scaleX, scaleX, xc, p__dup101821().R(), m());
		P_0.Restore();
		return result;
	}

	private void Q__dup101740(SKCanvas P_0, SKRect P_1)
	{
		if (!p__dup101821().Q() || (object)QHq == null || p__dup101821().W().HasValue)
		{
			vez.StrokeWidth = 1f;
			vez.Color = p__dup101821().W()?.WithAlpha((byte)(p__dup101821().Q() ? 102 : 76)) ?? SKColors.White.WithAlpha((byte)(p__dup101821().Q() ? 46 : 31));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.5f, -0.5f), k__dup101774(15.5f)), vez);
		}
	}

	private void o__dup101519(SKCanvas P_0, WidgetTiles P_1, SKRect P_2, float P_3, XF P_4, DateTimeOffset P_5, SKPoint? P_6)
	{
		switch (P_1)
		{
		case WidgetTiles.Date:
			E__dup101760(P_0, P_2, P_3, P_4, P_5);
			break;
		case WidgetTiles.Timer:
			o__dup101607(P_0, P_2, P_3, P_4, P_6);
			break;
		case WidgetTiles.Weather:
			v__dup101693(P_0, P_2, P_3, P_4.F());
			break;
		case WidgetTiles.Stats:
			g__dup101826(P_0, P_2, P_3, P_4);
			break;
		case WidgetTiles.Clock:
		{
			IReadOnlyList<vH> readOnlyList = P_4.b().QUE;
			if (readOnlyList != null && readOnlyList.Count > 1)
			{
				o__dup101620(P_0, P_2, P_3, readOnlyList, P_5);
			}
			else
			{
				o__dup101512(P_0, P_2, P_3, P_4.b(), P_5);
			}
			break;
		}
		case WidgetTiles.Todo:
			o__dup101514(P_0, P_2, P_3, P_4.b(), P_6);
			break;
		case WidgetTiles.Photos:
			Q__dup101739(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.Battery:
			l__dup101804(P_0, P_2, P_3, P_4);
			break;
		case WidgetTiles.DayClock:
			o__dup101467(P_0, P_2, P_3, P_5);
			break;
		case WidgetTiles.Note:
			E__dup101761(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.Countdown:
			v__dup101695(P_0, P_2, P_3, P_4.b(), P_5);
			break;
		case WidgetTiles.Calculator:
			W__dup101770(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.Currency:
			k__dup101779(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.Website:
			B__dup101786(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.Ping:
			o__dup101468(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.PlayTime:
			v__dup101657(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.ScreenTime:
			R__dup101709(P_0, P_2, P_3, P_4.b());
			break;
		case WidgetTiles.Air:
			o__dup101470(P_0, P_2, P_3, P_4.F());
			break;
		case WidgetTiles.Sun:
			o__dup101472(P_0, P_2, P_3, P_4.F(), P_5);
			break;
		case WidgetTiles.Progress:
			v__dup101658(P_0, P_2, P_3, P_5);
			break;
		default:
			vem.Color = o__dup101429(153, P_3);
			o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jz()), vAn, P_2.Width - 24f), P_2.MidX, P_2.MidY + 4f, SKTextAlign.Center, vAn, vem);
			break;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool z()
	{
		return vwJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void p__dup101822(bool P_0)
	{
		vwJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string G()
	{
		return vwm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E__dup101754(string P_0)
	{
		vwm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xl vo()
	{
		return vwG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101520(Xl P_0)
	{
		vwG = P_0;
	}

	public void W__dup101767(int P_0)
	{
		vwP = P_0;
		vfo = vtQ;
	}

	public void o__dup101521(IslandHit P_0)
	{
		vfv[P_0] = vtQ;
	}

	[SpecialName]
	private SKColor vv()
	{
		if (!(vfx?.R()).HasValue)
		{
			return t();
		}
		return vfa;
	}

	private void o__dup101522(XQ P_0, kj P_1, SKImage? artwork)
	{
		float num = vwB;
		bool flag = P_0.j() > 0.001f;
		if (!vfN || !string.Equals(P_1.W(), vfB, StringComparison.Ordinal) || !string.Equals(P_1.Q(), vfX, StringComparison.Ordinal) || !string.Equals(P_1.E(), vfZ, StringComparison.Ordinal))
		{
			if ((vfN & flag) && !N__dup101798())
			{
				vfM = vtQ;
				vfD = ((!(vtQ - vfo < 4.0)) ? 1 : vwP);
			}
			vfo = double.NegativeInfinity;
			vfW = 0.0;
			string text = P_1.W();
			string text2 = P_1.Q();
			string text3 = P_1.E();
			vfB = text;
			vfX = text2;
			vfZ = text3;
			vfN = true;
		}
		if (vtQ - vfM >= 0.2)
		{
			vfl = P_1.Q();
			vfC = P_1.E();
		}
		v__dup101667(artwork);
		RL? rL = vfx?.R();
		SKColor sKColor;
		if (rL.HasValue)
		{
			RL valueOrDefault = rL.GetValueOrDefault();
			sKColor = new SKColor(valueOrDefault.o().o(), valueOrDefault.o().v(), valueOrDefault.o().R());
		}
		else
		{
			sKColor = o__dup101429(153, 1f);
		}
		SKColor sKColor2 = sKColor;
		if (rL.HasValue && z())
		{
			sKColor2 = v__dup101679(sKColor2, veu, 0.5f);
		}
		SKColor sKColor3;
		if (rL.HasValue)
		{
			RL valueOrDefault2 = rL.GetValueOrDefault();
			sKColor3 = new SKColor(valueOrDefault2.v().o(), valueOrDefault2.v().v(), valueOrDefault2.v().R());
		}
		else
		{
			sKColor3 = t();
		}
		SKColor sKColor4 = sKColor3;
		if (!vfe || N__dup101798())
		{
			vfg = sKColor2;
			vfa = sKColor4;
			vfe = true;
		}
		else
		{
			float num2 = 1f - MathF.Exp((0f - num) * 8f);
			vfg = o__dup101523(vfg, sKColor2, num2);
			vfa = o__dup101523(vfa, sKColor4, num2);
		}
		bool flag2 = P_1.R();
		vfQ = v__dup101668(vfQ, flag2 ? 1f : 0f, 8f, num);
		vfR = v__dup101668(vfR, flag2 ? 0f : 1f, 14f, num);
		vfE = v__dup101668(vfE, z() ? 1f : 0f, 5f, num);
		if (flag2)
		{
			vfW += num;
			vfk += num;
		}
		if (flag && (Q__dup101741(vfQ, flag2 ? 1f : 0f) || Q__dup101741(vfR, flag2 ? 0f : 1f) || Q__dup101741(vfE, z() ? 1f : 0f) || vfg != sKColor2 || vfa != sKColor4 || vtQ - vfM < 0.52))
		{
			F__dup101816(true);
		}
	}

	private void v__dup101667(SKImage? P_0)
	{
		if (P_0 != vfF)
		{
			vfF = P_0;
			vfp?.ContinueWith((Task<XD> task2) =>
			{
				if (task2.Status == TaskStatus.RanToCompletion)
				{
					task2.Result.Dispose();
				}
			}, TaskScheduler.Default);
			vfp = null;
			if (P_0 == null)
			{
				vfx?.Dispose();
				vfx = null;
			}
			else
			{
				SKImage RJR = XD.R(P_0);
				if (RJR != null)
				{
					vfp = Task.Run(() =>
					{
						using (RJR)
						{
							return XD.Q(RJR);
						}
					});
				}
			}
		}
		Task<XD> task = vfp;
		if (task != null && task.IsCompleted)
		{
			vfp = null;
			if (task.Status == TaskStatus.RanToCompletion)
			{
				vfx?.Dispose();
				vfx = task.Result;
			}
		}
		if (vfp != null)
		{
			L();
		}
	}

	private float v__dup101668(float P_0, float P_1, float P_2, float P_3)
	{
		if (!N__dup101798())
		{
			return P_0 + (P_1 - P_0) * (1f - MathF.Exp((0f - P_3) * P_2));
		}
		return P_1;
	}

	private static bool Q__dup101741(float P_0, float P_1)
	{
		return MathF.Abs(P_0 - P_1) > 0.004f;
	}

	private static SKColor o__dup101523(SKColor P_0, SKColor P_1, float P_2)
	{
		return new SKColor(o__dup101524(P_0.Red, P_1.Red, P_2), o__dup101524(P_0.Green, P_1.Green, P_2), o__dup101524(P_0.Blue, P_1.Blue, P_2), o__dup101524(P_0.Alpha, P_1.Alpha, P_2));
	}

	private static byte o__dup101524(byte P_0, byte P_1, float P_2)
	{
		if (P_0 == P_1)
		{
			return P_1;
		}
		int num = (int)MathF.Round((float)(int)P_0 + (float)(P_1 - P_0) * P_2);
		if (num == P_0)
		{
			num += Math.Sign(P_1 - P_0);
		}
		return (byte)Math.Clamp(num, 0, 255);
	}

	private float v__dup101669(IslandHit P_0)
	{
		if (N__dup101798() || !vfv.TryGetValue(P_0, out var value))
		{
			return 0f;
		}
		float num = (float)(vtQ - value);
		if (num < 0f || num > 0.45f)
		{
			return 0f;
		}
		F__dup101816(true);
		if (!(num < 0.06f))
		{
			return MathF.Exp((0f - (num - 0.06f)) / 0.09f) * MathF.Cos((num - 0.06f) * 18f);
		}
		return num / 0.06f;
	}

	private void o__dup101525(SKCanvas P_0, SKRect P_1, XQ P_2, bool P_3, bool P_4 = false)
	{
		if (vfx == null)
		{
			return;
		}
		float num = (P_3 ? P_2.j() : 0f);
		float num2 = (P_4 ? 0f : P_2.b());
		float num3 = MathF.Max(num, num2);
		if (num3 <= 0.001f)
		{
			return;
		}
		float num4 = num3 * vfE;
		float num5 = num * 0.55f * vfQ * vfE;
		if (num4 <= 0.003f && num5 <= 0.003f)
		{
			return;
		}
		float num6 = Q__dup101732(P_2);
		SKRect rect = (H() ? SKRect.Inflate(P_1, num6 + 6f, num6 + 2f) : new SKRect(P_1.Left - num6 - 2f, P_1.Top - 6f, P_1.Right + num6 + 2f, P_1.Bottom));
		P_0.Save();
		if (num4 > 0.003f)
		{
			SKImage sKImage = vfx.o();
			if (sKImage != null)
			{
				float num7 = (N__dup101798() ? 0f : (MathF.Sin((float)(vfk / 2.6)) * 0.8f));
				float num8 = (P_1.Width + 40f) / 5.4f;
				float num9 = P_1.Left - 20f - (0.2f + num7 * 0.3f) * num8;
				SKRect dest = new SKRect(num9, P_1.Top - 20f, num9 + 6f * num8, P_1.Bottom + 20f);
				P_0.DrawImage(sKImage, dest, new SKSamplingOptions(SKFilterMode.Linear), o__dup101430(SKColors.White.WithAlpha((byte)(255f * num4))));
				Q__dup101742(P_1);
				vff.Color = SKColors.White.WithAlpha((byte)(255f * num4));
				vff.Shader = vfA;
				P_0.DrawRect(rect, vff);
				vff.Shader = vfd;
				P_0.DrawRect(rect, vff);
				vff.Shader = null;
				float num10 = num2 / (num + num2 + 0.0001f);
				if (num10 > 0.003f)
				{
					vff.Color = SKColors.Black.WithAlpha((byte)(80f * num10 * num4));
					P_0.DrawRect(rect, vff);
				}
			}
		}
		if (num5 > 0.003f)
		{
			SKImage sKImage2 = vfx.v();
			if (sKImage2 != null)
			{
				SKRect sKRect = o__dup101526(P_1, P_2);
				float num11 = 260f * sKRect.Width / 74f;
				P_0.DrawImage(sKImage2, SKRect.Create(sKRect.MidX - num11 / 2f, sKRect.MidY - num11 / 2f, num11, num11), new SKSamplingOptions(SKFilterMode.Linear), o__dup101430(SKColors.White.WithAlpha((byte)(255f * num5))));
			}
		}
		P_0.Restore();
	}

	private void Q__dup101742(SKRect P_0)
	{
		if (vfA == null || vfd == null || !(vfO == P_0))
		{
			vfA?.Dispose();
			vfd?.Dispose();
			vfA = SKShader.CreateLinearGradient(new SKPoint(P_0.Left, 0f), new SKPoint(P_0.Right, 0f), new SKColor[3]
			{
				new SKColor(0, 0, 0, 176),
				new SKColor(0, 0, 0, 96),
				new SKColor(0, 0, 0, 133)
			}, new float[3] { 0f, 0.45f, 1f }, SKShaderTileMode.Clamp);
			vfd = SKShader.CreateLinearGradient(new SKPoint(0f, P_0.Bottom), new SKPoint(0f, P_0.Bottom - P_0.Height * 0.45f), new SKColor[2]
			{
				new SKColor(0, 0, 0, 160),
				new SKColor(0, 0, 0, 0)
			}, SKShaderTileMode.Clamp);
			vfO = P_0;
		}
	}

	private void vR()
	{
		vff.Dispose();
		vfA?.Dispose();
		vfd?.Dispose();
	}

	private static SKRect o__dup101526(SKRect P_0, XQ P_1)
	{
		RY rY = P_1.n();
		return SKRect.Create(P_0.Left + rY.o(), P_0.Top + rY.v(), P_1.J(), P_1.J());
	}

	private void o__dup101527(SKCanvas P_0, SKRect P_1, XQ P_2)
	{
		float num = ((P_2.B() == CardPanel.Media) ? P_2.j() : 0f);
		if (!(num <= 0.001f))
		{
			float num2 = 1f - 0.14f * (1f - vfQ) * num;
			float num3 = vQ() * num;
			float midX = P_1.MidX;
			float midY = P_1.MidY;
			float num4 = num3 * MathF.PI / 180f;
			SKMatrix matrix = new SKMatrix(MathF.Cos(num4), 0f, 0f, 0f, 1f, 0f, (0f - MathF.Sin(num4)) / 260f, 0f, 1f);
			P_0.Concat(SKMatrix.CreateTranslation(midX, midY).PreConcat(matrix).PreConcat(SKMatrix.CreateScale(num2, num2))
				.PreConcat(SKMatrix.CreateTranslation(0f - midX, 0f - midY)));
		}
	}

	private float E__dup101755(XQ P_0)
	{
		if (P_0.B() != CardPanel.Media)
		{
			return 0f;
		}
		return 0.45f * (1f - vfQ) * P_0.j();
	}

	private float vQ()
	{
		double num = vtQ - vfM;
		if (num < 0.0 || num >= 0.44)
		{
			return 0f;
		}
		if (num < 0.18)
		{
			float num2 = (float)(num / 0.18);
			return (float)vfD * 90f * num2 * num2;
		}
		float num3 = (float)((num - 0.18) / 0.26);
		return (float)(-vfD) * 90f * (1f - X__dup101790(num3));
	}

	private static float X__dup101790(float P_0)
	{
		float num = P_0 - 1f;
		return 1f + 2.1f * num * num * num + 1.1f * num * num;
	}

	private void o__dup101528(SKCanvas P_0, SKRect P_1, XQ P_2, kj P_3, DateTimeOffset P_4)
	{
		float num = P_2.j();
		SKPoint? sKPoint = y();
		SKRect sKRect = o__dup101526(P_1, P_2);
		R__dup101715(P_0, sKRect, num);
		o__dup101440(IslandHit.MusicSource, sKRect);
		o__dup101529(P_0, P_1, P_3, num);
		o__dup101531(P_0, P_1, P_3, num, sKPoint);
		o__dup101535(P_0, P_1, P_3, P_4, num, sKPoint);
		v__dup101671(P_0, P_1, P_3, num, sKPoint);
		float num2 = R__dup101716(P_0, P_1, P_3, num, sKPoint);
		v__dup101674(P_0, P_1, num, num2 - 8f);
	}

	private void R__dup101715(SKCanvas P_0, SKRect P_1, float P_2)
	{
		float num = (1f - 0.15f * (1f - vfQ)) * (P_1.Width / vej.vZ());
		float num2 = 24f * num;
		SKRect rect = SKRect.Create(P_1.Right + 7f * num - num2, P_1.Bottom + 7f * num - num2, num2, num2);
		byte alpha = (byte)(255f * P_2);
		ven.Color = p__dup101821().R().WithAlpha((byte)((float)Math.Max((int)p__dup101821().R().Alpha, 224) * P_2));
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(rect, 2.5f, 2.5f), k__dup101774(8f * num + 2.5f)), ven);
		SKRoundRect rect2 = new SKRoundRect(rect, k__dup101774(8f * num));
		SKImage sKImage = QHi;
		if (sKImage != null)
		{
			ven.Color = new SKColor(38, 38, 42, alpha);
			P_0.DrawRoundRect(rect2, ven);
			P_0.DrawImage(sKImage, SKRect.Inflate(rect, -3f * num, -3f * num), veb, o__dup101430(SKColors.White.WithAlpha(alpha)));
		}
		else
		{
			ven.Color = vv().WithAlpha(alpha);
			P_0.DrawRoundRect(rect2, ven);
			XM.o__dup101902(P_0, LucideIcon.Music, rect.MidX, rect.MidY, 14f * num, veS.WithAlpha(alpha));
		}
	}

	private void o__dup101529(SKCanvas P_0, SKRect P_1, kj P_2, float P_3)
	{
		float num = P_1.Left + 112f;
		float num2 = E__dup101756(P_1) - 6f - num;
		o__dup101440(IslandHit.MusicSource, SKRect.Create(num, P_1.Top + 44f - 2f, num2, 42f));
		float num3 = (float)(vtQ - vfM);
		int num4;
		float value;
		float num7;
		if (num3 >= 0f)
		{
			num4 = (((double)num3 < 0.2) ? 1 : 0);
			if (num4 != 0)
			{
				float num5 = -10f * (num3 / 0.2f) * (num3 / 0.2f);
				float num6 = 1f - num3 / 0.2f;
				value = num6;
				num7 = num5;
				goto IL_0175;
			}
		}
		else
		{
			num4 = 0;
		}
		if (!((double)num3 >= 0.2) || !((double)num3 < 0.52))
		{
			float num6 = 1f;
			value = num6;
			num7 = 0f;
		}
		else
		{
			float num8 = 12f * (1f - X__dup101790((num3 - 0.2f) / 0.32f));
			float num6 = (num3 - 0.2f) / 0.32f;
			value = num6;
			num7 = num8;
		}
		goto IL_0175;
		IL_0175:
		string text = ((num4 != 0) ? vfl : P_2.Q());
		string text2 = ((num4 != 0) ? vfC : P_2.E());
		if (text.Length == 0)
		{
			text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jG());
		}
		float num9 = P_3 * Math.Clamp(value, 0f, 1f);
		vem.Color = veK.WithAlpha((byte)(255f * num9));
		o__dup101530(P_0, text, num, P_1.Top + 44f + 16f + num7, num2, num9);
		vem.Color = vfg.WithAlpha((byte)((float)(int)vfg.Alpha * num9));
		o__dup101595(P_0, v__dup101690(text2, vAj, num2), num, P_1.Top + 44f + 36f + num7, SKTextAlign.Left, vAj, vem);
	}

	private void o__dup101530(SKCanvas P_0, string P_1, float P_2, float P_3, float P_4, float P_5)
	{
		if (P_1 != vft)
		{
			vft = P_1;
			vfw = o__dup101596(vAb, P_1);
		}
		float num = vfw;
		if (num <= P_4 || N__dup101798())
		{
			o__dup101595(P_0, v__dup101690(P_1, vAb, P_4), P_2, P_3, SKTextAlign.Left, vAb, vem);
			return;
		}
		float num2 = (num + 22f) / 30f;
		float num3 = (float)(vfW % (double)(3f + num2));
		float num4 = ((num3 < 3f) ? 0f : ((num3 - 3f) * 30f));
		SKRect sKRect = new SKRect(P_2, P_3 - 20f, P_2 + P_4, P_3 + 8f);
		P_0.SaveLayer(sKRect, null);
		o__dup101595(P_0, P_1, P_2 - num4, P_3, SKTextAlign.Left, vAb, vem);
		o__dup101595(P_0, P_1, P_2 - num4 + num + 22f, P_3, SKTextAlign.Left, vAb, vem);
		float num5 = Math.Clamp(num4 / 10f, 0f, 1f);
		using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(sKRect.Left, 0f), new SKPoint(sKRect.Right, 0f), new SKColor[4]
		{
			SKColors.Black.WithAlpha((byte)(255f * (1f - num5))),
			SKColors.Black,
			SKColors.Black,
			SKColors.Transparent
		}, new float[4]
		{
			0f,
			10f / P_4,
			1f - 12f / P_4,
			1f
		}, SKShaderTileMode.Clamp);
		using SKPaint paint = new SKPaint
		{
			Shader = shader,
			BlendMode = SKBlendMode.DstIn
		};
		P_0.DrawRect(sKRect, paint);
		P_0.Restore();
	}

	private static float E__dup101756(SKRect P_0)
	{
		return P_0.Right - 18f - 128f;
	}

	private void o__dup101531(SKCanvas P_0, SKRect P_1, kj P_2, float P_3, SKPoint? P_4)
	{
		float num = P_1.Top + 46f + 24f;
		SKRect sKRect = SKRect.Create(E__dup101756(P_1), num - 18f, 36f, 36f);
		SKRect sKRect2 = SKRect.Create(sKRect.Right + 4f, num - 24f, 48f, 48f);
		SKRect sKRect3 = SKRect.Create(sKRect2.Right + 4f, num - 18f, 36f, 36f);
		o__dup101532(P_0, sKRect, IslandHit.Previous, P_2.Z(), -1, P_3, P_4);
		o__dup101532(P_0, sKRect3, IslandHit.Next, P_2.X(), 1, P_3, P_4);
		float num2 = o__dup101486(IslandHit.PlayPause, o__dup101484(P_4, sKRect2));
		float num3 = v__dup101660(IslandHit.PlayPause, o__dup101485(IslandHit.PlayPause, P_4, sKRect2) || v__dup101669(IslandHit.PlayPause) > 0.3f);
		v__dup101661(P_0, sKRect2, 16f, num2, P_3);
		P_0.Save();
		float num4 = 1f - 0.12f * num3;
		P_0.Scale(num4, num4, sKRect2.MidX, sKRect2.MidY);
		v__dup101670(P_0, sKRect2.MidX, sKRect2.MidY, 30f, veu.WithAlpha((byte)(255f * P_3)));
		P_0.Restore();
		o__dup101440(IslandHit.PlayPause, sKRect2);
	}

	private void o__dup101532(SKCanvas P_0, SKRect P_1, IslandHit P_2, bool P_3, int P_4, float P_5, SKPoint? P_6)
	{
		float num = (P_3 ? o__dup101486(P_2, o__dup101484(P_6, P_1)) : o__dup101486(P_2, false));
		v__dup101661(P_0, P_1, 12f, num, P_5);
		float num2 = v__dup101669(P_2) * 7f * (float)P_4;
		SKColor sKColor = veu.WithAlpha((byte)((float)(P_3 ? 255 : 90) * P_5));
		o__dup101533(P_0, (P_4 < 0) ? vfH.Value : vfU.Value, P_1.MidX + num2, P_1.MidY, 20f, sKColor);
		o__dup101440(P_2, P_1);
	}

	private void o__dup101533(SKCanvas P_0, SKPath P_1, float P_2, float P_3, float P_4, SKColor P_5)
	{
		P_0.Save();
		P_0.Translate(P_2 - P_4 / 2f, P_3 - P_4 / 2f);
		P_0.Scale(P_4 / 24f);
		using SKPaint paint = new SKPaint
		{
			IsAntialias = true,
			Color = P_5,
			Style = SKPaintStyle.StrokeAndFill,
			StrokeWidth = 1.2f,
			StrokeJoin = SKStrokeJoin.Round
		};
		P_0.DrawPath(P_1, paint);
		P_0.Restore();
	}

	private void v__dup101670(SKCanvas P_0, float P_1, float P_2, float P_3, SKColor P_4)
	{
		float num = vfR * vfR * (3f - 2f * vfR);
		float num2 = P_3 / 24f;
		using SKPath sKPath = new SKPath();
		for (int num3 = 0; num3 < 2; num3++)
		{
			for (int num4 = 0; num4 < 4; num4++)
			{
				SKPoint sKPoint = vfc[num3][num4];
				SKPoint sKPoint2 = vfh[num3][num4];
				SKPoint point = new SKPoint(P_1 + (sKPoint.X + (sKPoint2.X - sKPoint.X) * num - 12f) * num2, P_2 + (sKPoint.Y + (sKPoint2.Y - sKPoint.Y) * num - 12f) * num2);
				if (num4 == 0)
				{
					sKPath.MoveTo(point);
				}
				else
				{
					sKPath.LineTo(point);
				}
			}
			sKPath.Close();
		}
		using SKPaint paint = new SKPaint
		{
			IsAntialias = true,
			Color = P_4,
			Style = SKPaintStyle.StrokeAndFill,
			StrokeWidth = 1.2f * num2,
			StrokeJoin = SKStrokeJoin.Round
		};
		P_0.DrawPath(sKPath, paint);
	}

	private void v__dup101671(SKCanvas P_0, SKRect P_1, kj P_2, float P_3, SKPoint? P_4)
	{
		Xl xl = vo();
		bool flag = P_2.v() && (e() || a__dup101827());
		float num = P_1.Top + 153f - 4f;
		float num2 = (flag ? (24f + (xl.o() ? 10f : 0f)) : 0f) + (xl.o() ? 108f : 0f);
		if (num2 <= 0f)
		{
			return;
		}
		float num3 = P_1.MidX - num2 / 2f;
		if (flag)
		{
			SKRect sKRect = SKRect.Create(num3, num - 11f, 24f, 22f);
			float num4 = o__dup101486(IslandHit.Lyrics, o__dup101484(P_4, sKRect));
			ven.Color = (a__dup101827() ? t().WithAlpha((byte)(56f * P_3)) : SKColors.White.WithAlpha((byte)(46f * num4 * P_3)));
			if (a__dup101827() || num4 > 0.003f)
			{
				P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(7f)), ven);
			}
			v__dup101673(P_0, sKRect.MidX, sKRect.MidY + 0.5f, P_3);
			o__dup101440(IslandHit.Lyrics, SKRect.Inflate(sKRect, 2f, 2f));
			num3 = sKRect.Right + 10f;
		}
		if (!xl.o())
		{
			return;
		}
		SKRect rect = SKRect.Create(num3, num - 9f, 18f, 18f);
		SKRect sKRect2 = new SKRect(num3 + 24f, num - 7f, num3 + 108f, num + 7f);
		float num5 = (xl.R() ? 0f : Math.Clamp(xl.v(), 0f, 1f));
		float num6 = o__dup101486(IslandHit.MusicMute, o__dup101484(P_4, SKRect.Inflate(rect, 3f, 2f)));
		LucideIcon lucideIcon;
		if (num5 <= 0.001f)
		{
			lucideIcon = LucideIcon.VolumeX;
		}
		else
		{
			lucideIcon = ((num5 > 0.5f) ? LucideIcon.Volume : LucideIcon.Volume1);
		}
		XM.o__dup101902(P_0, lucideIcon, rect.MidX, rect.MidY, 15f, veu.WithAlpha((byte)((176f + 79f * num6) * P_3)));
		o__dup101440(IslandHit.MusicMute, SKRect.Inflate(rect, 3f, 2f));
		SKRect sKRect3 = new SKRect(sKRect2.Left - 7f, num - 9f, sKRect2.Right + 7f, num + 9f);
		bool flag2 = K().o() == IslandHit.MusicVolume;
		float num7 = o__dup101486(IslandHit.MusicVolume, flag2 || o__dup101484(P_4, sKRect3));
		float num8 = 3f + 3f * num7;
		SKRect rect2 = new SKRect(sKRect2.Left, num - num8 / 2f, sKRect2.Right, num + num8 / 2f);
		ven.Color = SKColors.White.WithAlpha((byte)(38f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(rect2, num8 / 2f), ven);
		if (num5 > 0f)
		{
			ven.Color = veu.WithAlpha((byte)(255f * P_3));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(rect2.Left, rect2.Top, rect2.Left + MathF.Max(num8, rect2.Width * num5), rect2.Bottom), num8 / 2f), ven);
		}
		o__dup101440(IslandHit.MusicVolume, sKRect3);
		bool flag3 = flag2 || xl.Q() > vtQ;
		float num9 = o__dup101486(IslandHit.None, flag3);
		if (num9 > 0.01f)
		{
			string text;
			if (!xl.R())
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted((int)MathF.Round(xl.v() * 100f));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr());
			}
			string text2 = text;
			vem.Color = veu.WithAlpha((byte)(230f * num9 * P_3));
			float num10 = P_1.Right - 22f - o__dup101596(vdR, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jP()) - 8f - (sKRect2.Right + 8f);
			o__dup101595(P_0, v__dup101690(text2, vdR, MathF.Max(24f, num10)), sKRect2.Right + 8f, num + 4f, SKTextAlign.Left, vdR, vem);
		}
		if (flag3)
		{
			L();
		}
	}

	private void o__dup101534(SKCanvas P_0, string P_1, float P_2, float P_3, float P_4)
	{
		float num = o__dup101596(vdR, P_1) + 12f;
		SKRect rect = new SKRect(P_2 - num / 2f, P_3 - 17f, P_2 + num / 2f, P_3);
		ven.Color = veu.WithAlpha((byte)(255f * P_4));
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(6f)), ven);
		vem.Color = veS.WithAlpha((byte)(255f * P_4));
		o__dup101595(P_0, P_1, rect.MidX, rect.Bottom - 5f, SKTextAlign.Center, vdR, vem);
	}

	private float R__dup101716(SKCanvas P_0, SKRect P_1, kj P_2, float P_3, SKPoint? P_4)
	{
		SKRect sKRect = SKRect.Create(P_1.Right - 14f - 24f, P_1.Top + 7f, 24f, 24f);
		bool flag = z();
		float num = o__dup101486(IslandHit.AlbumBackground, o__dup101484(P_4, sKRect));
		float num2 = v__dup101660(IslandHit.AlbumBackground, o__dup101485(IslandHit.AlbumBackground, P_4, sKRect));
		P_0.Save();
		float num3 = 1f - 0.12f * num2;
		P_0.Scale(num3, num3, sKRect.MidX, sKRect.MidY);
		SKRoundRect rect = new SKRoundRect(sKRect, k__dup101774(8f));
		if (flag)
		{
			ven.Color = SKColors.White.WithAlpha((byte)((31f + 25f * num) * P_3));
			P_0.DrawRoundRect(rect, ven);
		}
		else
		{
			if (num > 0.003f)
			{
				ven.Color = SKColors.White.WithAlpha((byte)(31f * num * P_3));
				P_0.DrawRoundRect(rect, ven);
			}
			vez.StrokeWidth = 1f;
			vez.Color = SKColors.White.WithAlpha((byte)(42f * P_3));
			P_0.DrawRoundRect(SKRect.Inflate(sKRect, -0.5f, -0.5f), k__dup101774(7.5f), k__dup101774(7.5f), vez);
		}
		v__dup101672(P_0, sKRect.MidX, sKRect.MidY, 15f, flag, P_3);
		P_0.Restore();
		o__dup101440(IslandHit.AlbumBackground, sKRect);
		return sKRect.Left;
	}

	private void v__dup101672(SKCanvas P_0, float P_1, float P_2, float P_3, bool P_4, float P_5)
	{
		SKColor sKColor = veu.WithAlpha((byte)((float)(P_4 ? 255 : 128) * P_5));
		XM.o__dup101902(P_0, LucideIcon.Palette, P_1, P_2, P_3, sKColor);
		float num = P_3 / 24f;
		ven.Color = (P_4 ? vv() : veu.WithAlpha(128)).WithAlpha((byte)((float)(P_4 ? 255 : 128) * P_5));
		(float, float)[] array = vfI;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			var (num3, num4) = array[num2];
			P_0.DrawCircle(P_1 + (num3 - 12f) * num, P_2 + (num4 - 12f) * num, 1.7f * num, ven);
		}
	}

	private void v__dup101673(SKCanvas P_0, float P_1, float P_2, float P_3)
	{
		SKColor color = (a__dup101827() ? t() : veu).WithAlpha((byte)((float)(a__dup101827() ? 255 : 192) * P_3));
		SKRect rect = SKRect.Create(P_1 - 7f, P_2 - 6f, 14f, 10f);
		vez.StrokeWidth = 1.4f;
		vez.Color = color;
		P_0.DrawRoundRect(rect, 3f, 3f, vez);
		P_0.DrawLine(P_1 - 3f, rect.Bottom, P_1 - 5f, rect.Bottom + 3f, vez);
		P_0.DrawLine(P_1 - 4f, P_2 - 2.6f, P_1 + 4f, P_2 - 2.6f, vez);
		P_0.DrawLine(P_1 - 4f, P_2 + 0.6f, P_1 + 1.5f, P_2 + 0.6f, vez);
	}

	private void v__dup101674(SKCanvas P_0, SKRect P_1, float P_2, float P_3)
	{
		kW? kW2 = g__dup101824();
		if (kW2.HasValue)
		{
			int? num = kW2.GetValueOrDefault().R();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				byte alpha = (byte)(255f * P_2);
				float num2 = P_1.Top + 7f + 12f;
				vem.Color = ((valueOrDefault <= 20) ? vwM.WithAlpha(alpha) : o__dup101429(153, P_2));
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), P_3, num2 + 4f, SKTextAlign.Right, vAn, vem);
				SKFont sKFont = vAn;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				float num3 = P_3 - o__dup101596(sKFont, defaultInterpolatedStringHandler2.ToStringAndClear()) - 8f;
				R__dup101717(P_0, num3, num2, 0.8f, vwl.WithAlpha(alpha));
			}
		}
	}

	private void R__dup101717(SKCanvas P_0, float P_1, float P_2, float P_3, SKColor P_4)
	{
		vez.StrokeWidth = 1.6f;
		vez.Color = P_4;
		using SKPathBuilder sKPathBuilder = new SKPathBuilder();
		sKPathBuilder.MoveTo(P_1 - 4f * P_3, P_2 - 4.5f * P_3);
		sKPathBuilder.LineTo(P_1 + 4f * P_3, P_2 + 4f * P_3);
		sKPathBuilder.LineTo(P_1, P_2 + 8f * P_3);
		sKPathBuilder.LineTo(P_1, P_2 - 8f * P_3);
		sKPathBuilder.LineTo(P_1 + 4f * P_3, P_2 - 4f * P_3);
		sKPathBuilder.LineTo(P_1 - 4f * P_3, P_2 + 4.5f * P_3);
		using SKPath path = sKPathBuilder.Detach();
		P_0.DrawPath(path, vez);
	}

	private void o__dup101535(SKCanvas P_0, SKRect P_1, kj P_2, DateTimeOffset P_3, float P_4, SKPoint? P_5)
	{
		float num = P_1.Left + 22f;
		float num2 = P_1.Width - 44f;
		float num3 = P_1.Top + 126f;
		SKRect sKRect = new SKRect(num, num3 - 8f, num + num2, num3 + 7f);
		o__dup101440(IslandHit.Progress, sKRect);
		Rm rm = P_2.k();
		bool flag = K().o() == IslandHit.Progress && P_5.HasValue;
		float num4 = o__dup101486(IslandHit.Progress, flag || o__dup101484(P_5, sKRect));
		float num5 = (flag ? Math.Clamp((P_5.Value.X - num) / num2, 0f, 1f) : ((float)rm.R(P_3)));
		float num6 = num + num2 * num5;
		float num7 = ((o__dup101484(P_5, sKRect) | flag) ? (P_5.Value.X - num) : (-1f));
		SKColor sKColor = vfa.WithAlpha((byte)(255f * P_4));
		float num8 = (N__dup101798() ? 0f : ((float)vtQ));
		Q q2 = new Q(P_0, num, num2, num3, num5, num6, sKColor, num8, num4, num7, P_4);
		string text = Qv.o__dup509(G());
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dy()))
		{
			if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.no()))
			{
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nv()))
				{
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nR()))
					{
						if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nQ())
						{
							o__dup101457(q2);
						}
						else
						{
							R__dup101718(q2);
						}
					}
					else
					{
						v__dup101675(q2);
					}
				}
				else
				{
					o__dup101539(q2, P_2.Q());
				}
			}
			else
			{
				o__dup101538(q2, P_2.R());
			}
		}
		else
		{
			Q__dup101743(q2);
		}
		vem.Color = o__dup101429(160, P_4);
		TimeSpan timeSpan = ((flag && rm.W()) ? (rm.v() * num5) : rm.v(P_3));
		o__dup101595(P_0, Rm.R(timeSpan), num, P_1.Top + 153f, SKTextAlign.Left, vdR, vem);
		if (rm.W())
		{
			o__dup101595(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ji() + Rm.R(rm.v() - timeSpan), num + num2, P_1.Top + 153f, SKTextAlign.Right, vdR, vem);
		}
		if (num4 > 0.01f && num7 >= 0f && rm.W())
		{
			float num9 = num + Math.Clamp(num7, 0f, num2);
			o__dup101534(P_0, Rm.R(rm.v() * Math.Clamp(num7 / num2, 0f, 1f)), num9, num3 - 9f, num4 * P_4);
		}
	}

	private void o__dup101536(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4, SKColor P_5)
	{
		ven.Color = P_5;
		ven.Shader = null;
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(P_1, P_2, P_3, P_4), MathF.Min(P_3, P_4) / 2f), ven);
	}

	private SKColor o__dup101537(byte P_0, float P_1)
	{
		return SKColors.White.WithAlpha((byte)((float)(int)P_0 * P_1));
	}

	private void v__dup101675(Q P_0)
	{
		float num = 4f + 4f * P_0.X();
		o__dup101536(P_0.o(), P_0.v(), P_0.Q__dup101913() - num / 2f, P_0.R(), num, o__dup101537((byte)38, P_0.N()));
		if (P_0.E() > 0f)
		{
			o__dup101536(P_0.o(), P_0.v(), P_0.Q__dup101913() - num / 2f, MathF.Max(num, P_0.W() - P_0.v()), num, P_0.k());
		}
	}

	private void R__dup101718(Q P_0)
	{
		SKCanvas sKCanvas = P_0.o();
		float strokeWidth = 2.6f + 1.4f * P_0.X();
		float num = 2.8f * vfQ;
		vez.StrokeWidth = strokeWidth;
		if (P_0.W() + 7f < P_0.l())
		{
			vez.Color = o__dup101537((byte)46, P_0.N());
			sKCanvas.DrawLine(P_0.W() + 7f, P_0.Q__dup101913(), P_0.l(), P_0.Q__dup101913(), vez);
		}
		if (P_0.W() > P_0.v() + 1f)
		{
			using SKPath sKPath = new SKPath();
			for (float num2 = P_0.v(); num2 <= P_0.W(); num2 += 0.75f)
			{
				float num3 = MathF.Min(1f, (P_0.W() - num2) / 10f);
				float num4 = P_0.Q__dup101913() + MathF.Sin((num2 - P_0.v()) / 20f * MathF.PI * 2f - P_0.B() * 4.4f) * num * num3;
				if (num2 == P_0.v())
				{
					sKPath.MoveTo(num2, num4);
				}
				else
				{
					sKPath.LineTo(num2, num4);
				}
			}
			sKPath.LineTo(P_0.W(), P_0.Q__dup101913());
			vez.Color = P_0.k();
			sKCanvas.DrawPath(sKPath, vez);
		}
		float num5 = 11f + 3f * P_0.X();
		float num6 = 3.4f + P_0.X();
		o__dup101536(sKCanvas, P_0.W() - num6 / 2f, P_0.Q__dup101913() - num5 / 2f, num6, num5, veu.WithAlpha((byte)(255f * P_0.N())));
	}

	private void Q__dup101743(Q P_0)
	{
		SKCanvas sKCanvas = P_0.o();
		int num = (int)(P_0.R() / 4.5f) + 1;
		int num2 = -1;
		int num3 = 1;
		for (int num4 = 0; num4 < num; num4++)
		{
			float num5 = P_0.v() + (float)num4 * 4.5f;
			float num6 = num5 + 1.5f;
			bool flag = num6 <= P_0.W();
			float num7 = ((P_0.Z() >= 0f) ? (MathF.Exp(0f - MathF.Pow((num6 - P_0.v() - P_0.Z()) / 15f, 2f)) * P_0.X()) : 0f);
			int num8 = 1 + (int)MathF.Round(num7 * 2.4f);
			if (flag && num6 + 4.5f > P_0.W())
			{
				num2 = num4;
				num3 = num8;
				continue;
			}
			float value = (flag ? (0.62f + 0.38f * (0.5f + 0.5f * MathF.Sin(P_0.B() * 5f - (float)num4 * 0.45f)) * vfQ + 0.2f * (1f - vfQ)) : (0.17f + num7 * 0.3f));
			ven.Color = (flag ? P_0.k() : SKColors.White.WithAlpha((byte)(255f * P_0.N()))).WithAlpha((byte)(Math.Clamp(value, 0f, 1f) * (flag ? ((float)(int)P_0.k().Alpha) : (255f * P_0.N()))));
			for (int num9 = 0; num9 < num8; num9++)
			{
				sKCanvas.DrawRect(SKRect.Create(num5, P_0.Q__dup101913() + 1.5f - 3f - (float)num9 * 4.5f, 3f, 3f), ven);
			}
		}
		if (num2 >= 0)
		{
			float num10 = P_0.v() + (float)num2 * 4.5f - 0.5f;
			float num11 = 7f + 4f * (0.5f + 0.5f * MathF.Sin(P_0.B() * 4f)) * vfQ;
			SKPaint paint = o__dup101431(num11 / 2f, E__dup101757(P_0));
			for (int num12 = 0; num12 < num3; num12++)
			{
				sKCanvas.DrawRect(SKRect.Create(num10, P_0.Q__dup101913() + 2f - 4f - (float)num12 * 4.5f, 4f, 4f), paint);
			}
			ven.Color = veu.WithAlpha((byte)(255f * P_0.N()));
			for (int num13 = 0; num13 < num3; num13++)
			{
				sKCanvas.DrawRect(SKRect.Create(num10, P_0.Q__dup101913() + 2f - 4f - (float)num13 * 4.5f, 4f, 4f), ven);
			}
		}
	}

	private static SKColor E__dup101757(Q P_0)
	{
		return P_0.k().WithAlpha((byte)((float)(int)P_0.k().Alpha * P_0.N()));
	}

	private void o__dup101538(Q P_0, bool P_1)
	{
		SKCanvas sKCanvas = P_0.o();
		float num = 3f + 3f * P_0.X();
		o__dup101536(sKCanvas, P_0.v(), P_0.Q__dup101913() - num / 2f, P_0.R(), num, o__dup101537((byte)31, P_0.N()));
		if (P_0.W() > P_0.v() + 1f)
		{
			using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(P_0.v(), 0f), new SKPoint(P_0.W(), 0f), new SKColor[3]
			{
				P_0.k().WithAlpha((byte)(20f * P_0.N())),
				P_0.k().WithAlpha((byte)(144f * P_0.N())),
				P_0.k()
			}, new float[3] { 0f, 0.75f, 1f }, SKShaderTileMode.Clamp);
			ven.Color = SKColors.White;
			ven.Shader = shader;
			sKCanvas.DrawRoundRect(new SKRoundRect(new SKRect(P_0.v(), P_0.Q__dup101913() - num / 2f, P_0.W(), P_0.Q__dup101913() + num / 2f), num / 2f), ven);
			ven.Shader = null;
		}
		float num2 = vwB;
		if (P_1 && !N__dup101798())
		{
			vfs += num2 * 24f;
			while (vfs > 1f)
			{
				vfs--;
				vfV.Add(new R
				{
					RjJ = P_0.W() - P_0.v(),
					Rjm = 0f,
					Rjz = 0f - (8f + Random.Shared.NextSingle() * 24f),
					RjG = (Random.Shared.NextSingle() - 0.5f) * 18f,
					RjP = 1f
				});
			}
		}
		for (int num3 = vfV.Count - 1; num3 >= 0; num3--)
		{
			R value = vfV[num3];
			value.RjP -= num2 * 1.5f;
			if (value.RjP <= 0f)
			{
				vfV.RemoveAt(num3);
			}
			else
			{
				value.RjJ += value.Rjz * num2;
				value.Rjm += value.RjG * num2;
				value.RjG *= 0.95f;
				vfV[num3] = value;
				float num4 = 0.5f + 1.6f * value.RjP;
				ven.Color = P_0.k().WithAlpha((byte)((float)(int)P_0.k().Alpha * value.RjP * 0.9f));
				sKCanvas.DrawRect(SKRect.Create(P_0.v() + value.RjJ - num4 / 2f, P_0.Q__dup101913() + value.Rjm - num4 / 2f, num4, num4), ven);
			}
		}
		if (!P_1 && vfV.Count > 0)
		{
			F__dup101816(true);
		}
		float num5 = (N__dup101798() ? 0f : (MathF.Pow(MathF.Max(0f, MathF.Sin(P_0.B() * MathF.PI * 2f)), 10f) * vfQ));
		float radius = (3.4f + 1.6f * P_0.X()) * (1f + 0.3f * num5);
		float num6 = (10f + 8f * num5) / 2f;
		sKCanvas.DrawCircle(P_0.W(), P_0.Q__dup101913(), radius, o__dup101431(num6, E__dup101757(P_0)));
		ven.Shader = null;
		ven.Color = SKColors.White.WithAlpha((byte)(255f * P_0.N()));
		sKCanvas.DrawCircle(P_0.W(), P_0.Q__dup101913(), radius, ven);
	}

	private void o__dup101539(Q P_0, string P_1)
	{
		if (vfY != P_1 || vfL.Length != 96)
		{
			vfY = P_1;
			vfL = Qv.o__dup510(P_1, 96);
		}
		float num = P_0.R() / 96f;
		float num2 = MathF.Max(1.6f, num - 1.4f);
		float num3 = ((P_0.Z() >= 0f) ? (P_0.v() + P_0.Z()) : (-1f));
		for (int num4 = 0; num4 < 96; num4++)
		{
			float num5 = P_0.v() + (float)num4 * num;
			float num6 = num5 + num2 / 2f;
			float num7 = MathF.Max(0f, 1f - MathF.Abs(num6 - P_0.W()) / 9f) * 0.4f * MathF.Abs(MathF.Sin(P_0.B() * 9f + (float)num4)) * vfQ;
			float num8 = MathF.Max(2.2f, (vfL[num4] + num7) * (12f + 4f * P_0.X()));
			SKColor sKColor;
			if (num6 <= P_0.W())
			{
				sKColor = P_0.k();
			}
			else
			{
				sKColor = ((num6 <= num3) ? P_0.k().WithAlpha((byte)(112f * P_0.N())) : o__dup101537((byte)56, P_0.N()));
			}
			o__dup101536(P_0.o(), num5, P_0.Q__dup101913() - num8 / 2f, num2, num8, sKColor);
		}
	}

	private void o__dup101540(SKCanvas P_0, NoticeGlyph P_1, float P_2, float P_3, float P_4, SKColor P_5)
	{
		LucideIcon? lucideIcon = P_1 switch
		{
			NoticeGlyph.Files => (LucideIcon?)LucideIcon.Folder, 
			NoticeGlyph.Phone => LucideIcon.Smartphone, 
			NoticeGlyph.Message => LucideIcon.Message, 
			NoticeGlyph.Script => LucideIcon.Terminal, 
			NoticeGlyph.Media => LucideIcon.Video, 
			NoticeGlyph.Chart => LucideIcon.TrendingUp, 
			NoticeGlyph.Audio => LucideIcon.Volume, 
			NoticeGlyph.Power => LucideIcon.Zap, 
			NoticeGlyph.Colour => LucideIcon.Palette, 
			NoticeGlyph.Reminder => LucideIcon.Bell, 
			NoticeGlyph.Camera => LucideIcon.Camera, 
			NoticeGlyph.Download => LucideIcon.Download, 
			NoticeGlyph.Web => LucideIcon.Globe, 
			NoticeGlyph.Warning => LucideIcon.AlertTriangle, 
			_ => null, 
		};
		if (lucideIcon.HasValue)
		{
			LucideIcon valueOrDefault = lucideIcon.GetValueOrDefault();
			XM.o__dup101902(P_0, valueOrDefault, P_2, P_3, P_4, P_5);
		}
	}

	private void C__dup101808(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		if (vtQ - vfz > 0.5)
		{
			vfP = vfG;
			vAo = float.NaN;
			vAv.Clear();
		}
		vfz = vtQ;
		vfG = DateTimeOffset.Now;
		vAR.Clear();
		vAQ.Clear();
		vAE.Clear();
		if (P_3.k().Count == 0)
		{
			QHb = default;
			vAk = SKRect.Empty;
			XM.o__dup101902(P_0, LucideIcon.Bell, sKRect.MidX, sKRect.MidY - 26f, 22f, veu.WithAlpha((byte)(128f * P_2)));
			vem.Color = veu.WithAlpha((byte)(216f * P_2));
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nE()), sKRect.MidX, sKRect.MidY + 4f, SKTextAlign.Center, vAj, vem);
			vem.Color = o__dup101429(128, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nW()), sKRect.MidX, sKRect.MidY + 20f, SKTextAlign.Center, vAn, vem);
			return;
		}
		List<(int, int)> list = new List<(int, int)>();
		for (int num = 0; num < P_3.k().Count; num++)
		{
			if (list.Count > 0)
			{
				if (o__dup101541(P_3.k()[list[list.Count - 1].Item1], P_3.k()[num]))
				{
					list[list.Count - 1] = (list[list.Count - 1].Item1, list[list.Count - 1].Item2 + 1);
					continue;
				}
			}
			list.Add((num, 0));
		}
		SKRect sKRect2 = new SKRect(sKRect.Left, sKRect.Top, sKRect.Right, sKRect.Bottom - 22f);
		vAW = sKRect2.Width;
		float[] array = new float[list.Count];
		float[] array2 = new float[list.Count];
		E?[] array3 = new E?[list.Count];
		float num2 = 0f;
		float num3 = 0f;
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			Bv bv = P_3.k()[list[num4].Item1];
			vAR.Add(bv);
			if ((object)bv == P_3.QUC)
			{
				array3[num4] = o__dup101543(bv, sKRect2.Width, sKRect2.Height);
			}
			float num5 = array3[num4]?.R() ?? 44f;
			array[num4] = num2;
			array2[num4] = o__dup101542(bv, num5);
			float num6 = k__dup101775(list[num4].Item2);
			vAQ.Add(num6);
			num2 += array2[num4] + num6 + 7f;
			num3 += num5 + num6 + 7f;
		}
		if (vAv.Count > list.Count * 2)
		{
			vW();
		}
		float num7 = num2 - 7f;
		QHb = (Content: num3 - 7f, Viewport: sKRect2.Height);
		bool flag = K().o() == IslandHit.NoticeScrollbar;
		float num8 = RI.o(P_3.B(), num7, sKRect2.Height);
		float num9 = (flag ? (vAo = num8) : o__dup101567(ref vAo, num8));
		bool flag2 = RI.v(num7, sKRect2.Height);
		SKPoint? sKPoint = y();
		SKRect sKRect3 = new SKRect(sKRect2.Left - 4f, sKRect2.Top - 2f, sKRect2.Right + 4f, sKRect2.Bottom + 3f);
		P_0.Save();
		P_0.ClipRect(sKRect3);
		if (flag2)
		{
			P_0.SaveLayer(sKRect3, null);
		}
		for (int num10 = 0; num10 < list.Count; num10++)
		{
			float num11 = sKRect2.Top + array[num10] - num9;
			if (!(num11 > sKRect3.Bottom) && !(num11 + array2[num10] + 8f < sKRect3.Top))
			{
				SKRect sKRect4 = SKRect.Create(sKRect2.Left, num11, sKRect2.Width, array2[num10]);
				var (num12, num13) = list[num10];
				o__dup101545(P_0, sKRect4, sKRect2, P_3.k()[num12], num12, num13, P_2, sKPoint, array3[num10]);
			}
		}
		if (flag2)
		{
			o__dup101411(P_0, sKRect3, num9 > 1f, num9 < RI.o(num7, sKRect2.Height) - 1f);
			P_0.Restore();
		}
		P_0.Restore();
		vAk = SKRect.Empty;
		if (flag2)
		{
			o__dup101550(P_0, sKRect2, num9, num7, P_2, sKPoint, flag);
		}
		int num14 = Enumerable.Count(P_3.k(), (Bv bv2) => bv2.R() > vfP);
		(int First, int Last) tuple2 = RI.o(array, array2, num9, sKRect2.Height);
		int item = tuple2.First;
		int item2 = tuple2.Last;
		string text;
		if (flag2)
		{
			text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nN(), item + 1, item2 + 1, list.Count);
		}
		else if (P_3.k().Count != 1)
		{
			text = ((num14 > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nB(), P_3.k().Count, num14) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nk(), P_3.k().Count));
		}
		else
		{
			text = ((num14 > 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nZ()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nX()));
		}
		o__dup101454(P_0, P_1, sKRect, P_2, text, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nl()), IslandHit.NoticeClear);
	}

	private static float k__dup101775(int P_0)
	{
		if (P_0 <= 1)
		{
			if (P_0 <= 0)
			{
				return 0f;
			}
			return 4f;
		}
		return 7f;
	}

	private static bool o__dup101541(Bv P_0, Bv P_1)
	{
		if (P_0.v().R() == P_1.v().R() && P_0.v().E() == P_1.v().E())
		{
			return P_0.v().E().Length > 0;
		}
		return false;
	}

	private float o__dup101542(Bv P_0, float P_1)
	{
		if (!vAv.TryGetValue(P_0, out var value) || N__dup101798())
		{
			value = P_1;
		}
		value = v__dup101668(value, P_1, 16f, vwB);
		if (MathF.Abs(value - P_1) > 0.25f)
		{
			F__dup101816(true);
		}
		else
		{
			value = P_1;
		}
		vAv[P_0] = value;
		return value;
	}

	private void vW()
	{
		HashSet<Bv> RJQ = new HashSet<Bv>(vAR, ReferenceEqualityComparer.Instance);
		Bv[] array = vAv.Keys.Where((Bv P_0) => !RJQ.Contains(P_0)).ToArray();
		foreach (Bv key in array)
		{
			vAv.Remove(key);
		}
	}

	private E o__dup101543(Bv P_0, float P_1, float P_2)
	{
		BQ bQ = P_0.v();
		(float Title, float Body) tuple = v__dup101677(P_0, P_1);
		float item = tuple.Title;
		float item2 = tuple.Body;
		IReadOnlyList<string> readOnlyList = o__dup101364(o__dup101544(bQ), vAj, item, 2);
		int num = Math.Clamp((int)((P_2 - (18f + 16f * (float)(readOnlyList.Count - 1)) - 6f - 20f - 8f) / 15f), 1, 6);
		List<string> list = new List<string>(num);
		IReadOnlyList<string> readOnlyList2 = bQ.N();
		bool flag = false;
		for (int num2 = 0; num2 < readOnlyList2.Count; num2++)
		{
			if (list.Count == num)
			{
				flag = true;
				break;
			}
			list.AddRange(o__dup101364(readOnlyList2[num2], vAn, item2, num - list.Count));
		}
		if (flag)
		{
			if (!list[list.Count - 1].EndsWith('…'))
			{
				list[list.Count - 1] = v__dup101690(list[list.Count - 1] + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E(), vAn, item2);
			}
		}
		float num3 = 18f + 16f * (float)(readOnlyList.Count - 1) + 15f * (float)list.Count;
		return new E(readOnlyList, list, MathF.Max(44f, num3 + 6f + 20f + 8f));
	}

	private static string o__dup101544(BQ P_0)
	{
		if (P_0.E().Length <= 0)
		{
			return P_0.R();
		}
		return P_0.E();
	}

	private static string v__dup101676(BQ P_0)
	{
		string text = ((P_0.QHg == null) ? P_0.W().Replace('\n', ' ') : P_0.W());
		if (text.Length <= 0)
		{
			return P_0.R();
		}
		return text;
	}

	private (float Title, float Body) v__dup101677(Bv entry, float P_1)
	{
		float num = P_1 - 46f - 10f;
		return (Title: num - o__dup101596(vdR, v__dup101680(entry.R())) - 10f, Body: num - 26f);
	}

	private void o__dup101545(SKCanvas P_0, SKRect P_1, SKRect P_2, Bv P_3, int P_4, int P_5, float P_6, SKPoint? P_7, E? P_8)
	{
		byte alpha = (byte)(255f * P_6);
		SKRect sKRect = SKRect.Intersect(P_1, P_2);
		bool flag = !sKRect.IsEmpty && o__dup101484(P_7, sKRect);
		float num = o__dup101486(IslandHit.NoticeItem, flag, P_4);
		if (P_5 > 0)
		{
			ven.Color = SKColors.White.WithAlpha((byte)(10f * P_6));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(P_1.Left + 8f, P_1.Bottom - 8f, P_1.Right - 8f, P_1.Bottom + 4f), k__dup101774(10f)), ven);
			if (P_5 > 1)
			{
				P_0.DrawRoundRect(new SKRoundRect(new SKRect(P_1.Left + 16f, P_1.Bottom - 6f, P_1.Right - 16f, P_1.Bottom + 7f), k__dup101774(9f)), ven);
			}
		}
		ven.Color = p__dup101821().R().WithAlpha(alpha);
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(14f));
		P_0.DrawRoundRect(rect, ven);
		ven.Color = SKColors.White.WithAlpha((byte)((20f + 10f * num) * P_6));
		P_0.DrawRoundRect(rect, ven);
		if (!sKRect.IsEmpty)
		{
			o__dup101440(IslandHit.NoticeItem, sKRect, P_4);
		}
		P_0.Save();
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		BQ bQ = P_3.v();
		SKRect sKRect2 = SKRect.Create(P_1.Left + 8f, P_1.Top + 8f, 28f, 28f);
		o__dup101548(P_0, sKRect2, bQ, P_6);
		if (o__dup101546(P_3) && !sKRect.IsEmpty)
		{
			o__dup101547(P_0, sKRect2, P_2, P_4, P_6, P_7);
		}
		if (P_3.R() > vfP)
		{
			ven.Color = p__dup101821().R().WithAlpha(alpha);
			P_0.DrawCircle(sKRect2.Right - 1f, sKRect2.Top + 1f, 5.5f, ven);
			ven.Color = t().WithAlpha(alpha);
			P_0.DrawCircle(sKRect2.Right - 1f, sKRect2.Top + 1f, 3.8f, ven);
		}
		float num2 = P_1.Right - 10f;
		string text = v__dup101680(P_3.R());
		vem.Color = o__dup101429(115, P_6);
		o__dup101595(P_0, text, num2, P_1.Top + 17f, SKTextAlign.Right, vdR, vem);
		float num3 = P_1.Left + 46f;
		var (num4, num5) = v__dup101677(P_3, P_1.Width);
		if (P_8.HasValue)
		{
			E valueOrDefault = P_8.GetValueOrDefault();
			o__dup101549(P_0, P_1, num3, valueOrDefault, P_3, P_4, P_6, P_7, P_2);
			goto IL_06ab;
		}
		string text2 = o__dup101544(bQ);
		string text3 = v__dup101676(bQ);
		int num6;
		if (!(v__dup101690(text2, vAj, num4) != text2))
		{
			num6 = ((v__dup101690(text3, vAn, num5) != text3) ? 1 : 0);
			if (num6 == 0)
			{
				goto IL_0563;
			}
		}
		else
		{
			num6 = 1;
		}
		vAE.Add(P_3);
		num5 -= 14f;
		goto IL_0563;
		IL_06ab:
		P_0.Restore();
		if (P_5 > 0 && !flag && !P_8.HasValue)
		{
			vem.Color = t().WithAlpha((byte)(230f * P_6));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR());
			defaultInterpolatedStringHandler.AppendFormatted(P_5);
			o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), num2, P_1.Top + 32f, SKTextAlign.Right, vdR, vem);
		}
		else if (flag || num > 0.02f)
		{
			SKRect rect2 = SKRect.Create(num2 - 18f, P_1.Top + 21f, 18f, 18f);
			Q__dup101744(P_0, rect2.MidX, rect2.MidY, 2.6f, veu.WithAlpha((byte)(176f * MathF.Max(num, 0.4f) * P_6)));
			SKRect sKRect3 = SKRect.Intersect(SKRect.Inflate(rect2, 3f, 3f), P_2);
			if (flag && !sKRect3.IsEmpty)
			{
				o__dup101440(IslandHit.NoticeRemove, sKRect3, P_4);
			}
		}
		return;
		IL_0563:
		vem.Color = veu.WithAlpha((byte)(240f * P_6));
		o__dup101595(P_0, v__dup101690(text2, vAj, num4), num3, P_1.Top + 18f, SKTextAlign.Left, vAj, vem);
		vem.Color = o__dup101429(153, P_6);
		o__dup101595(P_0, v__dup101690(text3, vAn, num5), num3, P_1.Top + 33f, SKTextAlign.Left, vAn, vem);
		if (num6 != 0 && num > 0.02f)
		{
			XM.o__dup101902(P_0, LucideIcon.ChevronDown, num3 + num5 + 8f, P_1.Top + 29f, 12f, veu.WithAlpha((byte)(160f * num * P_6)));
		}
		goto IL_06ab;
	}

	private static bool o__dup101546(Bv P_0)
	{
		if (P_0.QHF == null)
		{
			return P_0.v().l().R();
		}
		return true;
	}

	private void o__dup101547(SKCanvas P_0, SKRect P_1, SKRect P_2, int P_3, float P_4, SKPoint? P_5)
	{
		SKRect sKRect = SKRect.Intersect(SKRect.Inflate(P_1, 3f, 3f), P_2);
		float num = o__dup101486(IslandHit.NoticeIcon, !sKRect.IsEmpty && o__dup101484(P_5, sKRect), P_3);
		if (num > 0.02f)
		{
			float num2 = v__dup101660(IslandHit.NoticeIcon, o__dup101485(IslandHit.NoticeIcon, P_5, sKRect, P_3), P_3);
			ven.Color = SKColors.Black.WithAlpha((byte)((128f + 32f * num2) * num * P_4));
			P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(8f)), ven);
			XM.o__dup101902(P_0, LucideIcon.ExternalLink, P_1.MidX, P_1.MidY, 14f - num2, veu.WithAlpha((byte)(240f * num * P_4)));
		}
		if (!sKRect.IsEmpty)
		{
			o__dup101440(IslandHit.NoticeIcon, sKRect, P_3);
		}
	}

	private void o__dup101548(SKCanvas P_0, SKRect P_1, BQ P_2, float P_3)
	{
		byte alpha = (byte)(255f * P_3);
		SKImage sKImage = P_2.QHp;
		if (sKImage != null)
		{
			ven.Color = SKColors.White.WithAlpha((byte)(20f * P_3));
			P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(8f)), ven);
			P_0.Save();
			P_0.ClipRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -3f, -3f), k__dup101774(6f)), SKClipOperation.Intersect, antialias: true);
			P_0.DrawImage(sKImage, o__dup101449(sKImage, SKRect.Inflate(P_1, -3f, -3f)), veb, o__dup101430(SKColors.White.WithAlpha(alpha)));
			P_0.Restore();
			return;
		}
		SKColor sKColor = vAX[(uint)W__dup101768(P_2.R()) % (uint)vAX.Length];
		using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(P_1.Left, P_1.Top), new SKPoint(P_1.Right, P_1.Bottom), new SKColor[2]
		{
			sKColor.WithAlpha(alpha),
			v__dup101679(sKColor, SKColors.Black, 0.35f).WithAlpha(alpha)
		}, SKShaderTileMode.Clamp))
		{
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(8f)), ven);
			ven.Shader = null;
		}
		if (P_2.B() != NoticeGlyph.None)
		{
			o__dup101540(P_0, P_2.B(), P_1.MidX, P_1.MidY, 15f, SKColors.White.WithAlpha(alpha));
			return;
		}
		vem.Color = SKColors.White.WithAlpha(alpha);
		o__dup101595(P_0, (P_2.R().Length > 0) ? P_2.R().Substring(0, 1).ToUpperInvariant() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jF(), P_1.MidX, P_1.MidY + 5f, SKTextAlign.Center, vAj, vem);
	}

	private void o__dup101549(SKCanvas P_0, SKRect P_1, float P_2, E P_3, Bv P_4, int P_5, float P_6, SKPoint? P_7, SKRect P_8)
	{
		float num = P_1.Top + 18f;
		vem.Color = veu.WithAlpha((byte)(240f * P_6));
		foreach (string item in P_3.o())
		{
			o__dup101595(P_0, item, P_2, num, SKTextAlign.Left, vAj, vem);
			num += 16f;
		}
		num += -1f;
		vem.Color = o__dup101429(184, P_6);
		foreach (string item2 in P_3.v())
		{
			o__dup101595(P_0, item2, P_2, num, SKTextAlign.Left, vAn, vem);
			num += 15f;
		}
		SKRect sKRect = SKRect.Create(P_2, P_1.Top + P_3.R() - 8f - 20f, P_1.Right - 10f - P_2, 20f);
		bool flag = o__dup101546(P_4);
		float num2 = 0f;
		if (flag)
		{
			string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xe());
			num2 = o__dup101596(vAn, text) + 20f;
			SKRect sKRect2 = new SKRect(sKRect.Right - num2, sKRect.Top, sKRect.Right, sKRect.Bottom);
			SKRect sKRect3 = SKRect.Intersect(sKRect2, P_8);
			float num3 = o__dup101486(IslandHit.NoticeOpen, !sKRect3.IsEmpty && o__dup101484(P_7, sKRect3), P_5);
			float num4 = v__dup101660(IslandHit.NoticeOpen, o__dup101485(IslandHit.NoticeOpen, P_7, sKRect2, P_5), P_5);
			P_0.Save();
			float num5 = 1f - 0.04f * num4;
			P_0.Scale(num5, num5, sKRect2.MidX, sKRect2.MidY);
			ven.Color = v__dup101679(p__dup101821().R(), SKColors.White, 0.16f + 0.08f * num3).WithAlpha((byte)(255f * P_6));
			P_0.DrawRoundRect(new SKRoundRect(sKRect2, k__dup101774(sKRect2.Height / 2f)), ven);
			vem.Color = veu.WithAlpha((byte)(255f * P_6));
			o__dup101595(P_0, text, sKRect2.MidX, sKRect2.MidY + 4f, SKTextAlign.Center, vAn, vem);
			P_0.Restore();
			if (!sKRect3.IsEmpty)
			{
				o__dup101440(IslandHit.NoticeOpen, sKRect3, P_5);
			}
		}
		XM.o__dup101902(P_0, LucideIcon.ChevronUp, sKRect.Right - num2 - (flag ? 14f : 6f), sKRect.MidY, 12f, veu.WithAlpha((byte)(128f * P_6)));
		vem.Color = o__dup101429(128, P_6);
		o__dup101595(P_0, v__dup101690(P_4.v().R(), vAn, sKRect.Width - num2 - 30f), P_2, sKRect.MidY + 4f, SKTextAlign.Left, vAn, vem);
	}

	private void o__dup101550(SKCanvas P_0, SKRect P_1, float P_2, float P_3, float P_4, SKPoint? P_5, bool P_6)
	{
		vAk = new SKRect(P_1.Right + 5f, P_1.Top + 4f, P_1.Right + 8f, P_1.Bottom - 4f);
		SKRect sKRect = new SKRect(P_1.Right + 1f, P_1.Top, P_1.Right + 13f, P_1.Bottom);
		float num = o__dup101486(IslandHit.NoticeScrollbar, P_6 || o__dup101484(P_5, sKRect));
		Rh rh = RI.v(P_2, P_3, P_1.Height, vAk.Height, 18f);
		float num2 = 3f + 2f * num;
		float num3 = vAk.MidX - num2 / 2f;
		if (num > 0.01f)
		{
			ven.Color = SKColors.White.WithAlpha((byte)(18f * num * P_4));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num3, vAk.Top, num2, vAk.Height), num2 / 2f), ven);
		}
		ven.Color = veu.WithAlpha((byte)((69f + 85f * num) * P_4));
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num3, vAk.Top + rh.o(), num2, rh.v()), num2 / 2f), ven);
		o__dup101440(IslandHit.NoticeScrollbar, sKRect);
	}

	public bool v__dup101678(Bv P_0)
	{
		return vAE.Contains(P_0);
	}

	public float? R__dup101719(Bv P_0, float P_1)
	{
		float item = QHb.Viewport;
		float num = 0f;
		float num2 = -1f;
		float num3 = 0f;
		for (int num4 = 0; num4 < vAR.Count; num4++)
		{
			Bv bv = vAR[num4];
			float num5 = (((object)bv == P_0) ? o__dup101543(bv, vAW, item).R() : 44f);
			float num6 = ((num4 < vAQ.Count) ? vAQ[num4] : 0f);
			if ((object)bv == P_0)
			{
				float num7 = num;
				num3 = num + num5 + num6;
				num2 = num7;
			}
			num += num5 + num6 + 7f;
		}
		if (!(num2 < 0f))
		{
			return RI.o(P_1, num2, num3, num - 7f, item);
		}
		return null;
	}

	public float o__dup101551(float P_0, float P_1, float P_2)
	{
		(float Content, float Viewport) tuple = QHb;
		float item = tuple.Content;
		float item2 = tuple.Viewport;
		float num = v__dup101649(0f, P_1).Y - v__dup101649(0f, P_0).Y;
		return RI.o(P_2, num, item, item2, vAk.Height, 18f);
	}

	public float E__dup101758(float P_0, float P_1)
	{
		var (num, num2) = QHb;
		if (vAk.IsEmpty)
		{
			return P_1;
		}
		float num3 = v__dup101649(0f, P_0).Y - vAk.Top;
		Rh rh = RI.v(P_1, num, num2, vAk.Height, 18f);
		if (num3 < rh.o())
		{
			return RI.o(P_1, false, num, num2);
		}
		if (num3 > rh.o() + rh.v())
		{
			return RI.o(P_1, true, num, num2);
		}
		return RI.o(P_1, num, num2);
	}

	private static int W__dup101768(string P_0)
	{
		int num = 17;
		foreach (char c2 in P_0)
		{
			num = num * 31 + c2;
		}
		return num;
	}

	private static SKColor v__dup101679(SKColor P_0, SKColor P_1, float P_2)
	{
		return new SKColor((byte)((float)(int)P_0.Red + (float)(P_1.Red - P_0.Red) * P_2), (byte)((float)(int)P_0.Green + (float)(P_1.Green - P_0.Green) * P_2), (byte)((float)(int)P_0.Blue + (float)(P_1.Blue - P_0.Blue) * P_2), P_0.Alpha);
	}

	private void Q__dup101744(SKCanvas P_0, float P_1, float P_2, float P_3, SKColor P_4)
	{
		XM.o__dup101902(P_0, LucideIcon.X, P_1, P_2, P_3 * 3.6f, P_4);
	}

	private static string v__dup101680(DateTimeOffset P_0)
	{
		TimeSpan timeSpan = DateTimeOffset.Now - P_0;
		if (timeSpan.TotalMinutes < 1.0)
		{
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jS());
		}
		if (timeSpan.TotalHours < 1.0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)timeSpan.TotalMinutes);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TJ());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (timeSpan.TotalDays < 1.0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((int)timeSpan.TotalHours);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jK());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler3.AppendFormatted((int)timeSpan.TotalDays);
		defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.A());
		return defaultInterpolatedStringHandler3.ToStringAndClear();
	}

	private void o__dup101552(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4, float P_5, bool P_6)
	{
		vez.StrokeWidth = 3f;
		vez.Color = veq.WithAlpha((byte)(51f * P_5));
		P_0.DrawCircle(P_1, P_2, P_3, vez);
		if (P_4 > 0.001f)
		{
			vez.Color = (P_6 ? vwC : t()).WithAlpha((byte)(255f * P_5));
			P_0.DrawArc(SKRect.Create(P_1 - P_3, P_2 - P_3, P_3 * 2f, P_3 * 2f), -90f, 360f * Math.Clamp(P_4, 0f, 1f), useCenter: false, vez);
		}
	}

	private void v__dup101681(SKCanvas P_0, float P_1, float P_2, float P_3, float P_4, float P_5, bool P_6)
	{
		SKRect rect = new SKRect(P_1, P_3 - 2f, P_2, P_3 + 2f);
		ven.Color = veq.WithAlpha((byte)(51f * P_5));
		P_0.DrawRoundRect(new SKRoundRect(rect, 2f), ven);
		if (!P_6 && !(P_4 <= 0.005f))
		{
			SKColor sKColor;
			if (P_4 > 0.9f)
			{
				sKColor = vwD;
			}
			else
			{
				sKColor = ((P_4 > 0.7f) ? vwM : t());
			}
			ven.Color = sKColor.WithAlpha((byte)(255f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(P_1, rect.Top, P_1 + rect.Width * Math.Clamp(P_4, 0f, 1f), rect.Bottom), 2f), ven);
		}
	}

	private void M__dup101811(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		z z2 = P_3.l();
		float num = P_1.Left + 18f;
		o__dup101552(P_0, num, P_1.MidY, 9f, z2.E(P_3.C()), P_2, z2.o() == TimerPhase.Break);
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		o__dup101595(P_0, global::o.z.k(z2.Q(P_3.C())), num + 18f, P_1.MidY + 5f, SKTextAlign.Left, vdR, vem);
		vem.Color = o__dup101429(153, P_2);
		XE xE = this;
		SKCanvas sKCanvas = P_0;
		string text;
		if (z2.v())
		{
			text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nD());
		}
		else
		{
			text = ((z2.o() == TimerPhase.Break) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nM()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nC()));
		}
		xE.o__dup101595(sKCanvas, text, P_1.Right - 14f, P_1.MidY + 4f, SKTextAlign.Right, vAn, vem);
	}

	private void o__dup101553(SKCanvas P_0, float P_1, float P_2, float P_3, XF P_4, bool P_5)
	{
		z z2 = P_4.l();
		string text = global::o.z.k(z2.Q(P_4.C()));
		vem.Color = veu.WithAlpha((byte)(255f * P_3));
		o__dup101595(P_0, text, P_1 - 2f, P_2 + 4f, SKTextAlign.Right, vdR, vem);
		float num = o__dup101596(vdR, text);
		o__dup101552(P_0, P_1 - num - 12f, P_2, 7f, z2.E(P_4.C()), P_3, z2.o() == TimerPhase.Break);
	}

	private float o__dup101554(XF P_0)
	{
		return 2f + o__dup101596(vdR, global::o.z.k(P_0.l().Q(P_0.C()))) + 12f + 7f;
	}

	[SpecialName]
	[CompilerGenerated]
	public float vk()
	{
		return vAD;
	}

	[SpecialName]
	[CompilerGenerated]
	private void Z__dup101796(float P_0)
	{
		vAD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Ep vB()
	{
		return vAF;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101555(Ep P_0)
	{
		vAF = P_0;
	}

	private float k__dup101776(string P_0)
	{
		return o__dup101596(vAn, P_0) + 4f;
	}

	private float o__dup101556(OverlayItem P_0, bool P_1, bool P_2)
	{
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + global::v.vl.o(100.0, M__dup101809());
		return P_0 switch
		{
			OverlayItem.Fps => k__dup101776(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nF()) + o__dup101596(vdR, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nx()), 
			OverlayItem.Cpu => k__dup101776(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OH()) + o__dup101596(vdR, P_1 ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bf() + text) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bf()), 
			OverlayItem.Gpu => k__dup101776(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.np()) + o__dup101596(vdR, P_2 ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bf() + text) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bf()), 
			OverlayItem.Ram => k__dup101776(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jI()) + o__dup101596(vdR, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bf()), 
			OverlayItem.Network => k__dup101776(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ng()) + o__dup101596(vdR, Qs.o(104857600.0, C__dup101806())), 
			OverlayItem.Upload => k__dup101776(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.na()) + o__dup101596(vdR, Qs.o(104857600.0, C__dup101806())), 
			OverlayItem.Clock => MathF.Max(o__dup101596(vdR, global::o.K.o__dup110(vAa)), o__dup101596(vdR, global::o.K.o__dup110(vAe))), 
			_ => 0f, 
		};
	}

	private (string Label, string Value, float? Level) o__dup101557(OverlayItem P_0, XF P_1, Bs P_2)
	{
		bool flag = !P_2.Equals(Bs.vld);
		switch (P_0)
		{
		case OverlayItem.Fps:
		{
			string item = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nF();
			float? num = P_1.a();
			string item2;
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				item2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				item2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ne();
			}
			return (Label: item, Value: item2, Level: null);
		}
		case OverlayItem.Cpu:
			return (Label: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OH(), Value: flag ? o__dup101626(P_2.o(), P_2.B()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ne(), Level: flag ? new float?(P_2.o()) : ((float?)null));
		case OverlayItem.Gpu:
		{
			string item5 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.np();
			float? num = P_2.v();
			string item6;
			if (num.HasValue)
			{
				float valueOrDefault2 = num.GetValueOrDefault();
				item6 = o__dup101626(valueOrDefault2, P_2.X());
			}
			else
			{
				item6 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ne();
			}
			return (Label: item5, Value: item6, Level: P_2.v());
		}
		case OverlayItem.Ram:
		{
			string item3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jI();
			string item4;
			if (!flag)
			{
				item4 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ne();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(P_2.R(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				item4 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			return (Label: item3, Value: item4, Level: flag ? new float?(P_2.R()) : ((float?)null));
		}
		case OverlayItem.Network:
			return (Label: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ng(), Value: flag ? Qs.o(P_2.Q(), C__dup101806()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ne(), Level: null);
		case OverlayItem.Upload:
			return (Label: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.na(), Value: flag ? Qs.o(P_2.E(), C__dup101806()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ne(), Level: null);
		default:
			return (Label: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Value: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Level: null);
		}
	}

	private void o__dup101558(SKCanvas P_0, SKRect P_1, XQ P_2, XF P_3, DateTimeOffset P_4, float P_5)
	{
		g CS_0024_003C_003E8__locals8 = new g();
		CS_0024_003C_003E8__locals8.RJW = this;
		float num = 1f - P_2.i();
		if (num <= 0.001f)
		{
			return;
		}
		Bs bs = P_3.p();
		if (!bs.Equals(Bs.vld) && !bs.Equals(vAg))
		{
			vAg = bs;
			vAp.o(bs.B().HasValue, bs.X().HasValue);
		}
		Ep ep = Eg.o__dup261(P_3.e(), D__dup101812(), (OverlayItem overlayItem2) => CS_0024_003C_003E8__locals8.RJW.o__dup101556(overlayItem2, true, true), P_5);
		bool rJk = vAp.o();
		bool rJB = vAp.v();
		CS_0024_003C_003E8__locals8.RJB = rJB;
		CS_0024_003C_003E8__locals8.RJk = rJk;
		float num2 = Eg.o__dup260(ep.o(), ep.v(), (OverlayItem overlayItem2) => CS_0024_003C_003E8__locals8.RJW.o__dup101556(overlayItem2, CS_0024_003C_003E8__locals8.RJk, CS_0024_003C_003E8__locals8.RJB));
		Ep ep2 = ep;
		ep2.o(num2);
		o__dup101555(ep2);
		Z__dup101796(num2);
		if (!Eg.v(ep.o()))
		{
			return;
		}
		float num3 = f() switch
		{
			IslandSide.Left => P_1.Left, 
			IslandSide.Right => P_1.Right - num2, 
			_ => P_1.MidX - num2 / 2f, 
		};
		float midY = P_1.MidY;
		float num4 = num3 + 14f;
		P_0.Save();
		P_0.ClipRect(vtx ? SKRect.Inflate(P_1, 4f, 4f) : P_1);
		if (vtx)
		{
			vem.ImageFilter = vAt;
		}
		byte b2 = (byte)(vtx ? 208 : 153);
		OverlayItem[] mT = Eg.MT;
		foreach (OverlayItem overlayItem in mT)
		{
			if (!ep.o().HasFlag(overlayItem))
			{
				continue;
			}
			bool flag = ep.v() && Eg.o__dup257(overlayItem);
			float num6 = num4 + CS_0024_003C_003E8__locals8.v(overlayItem) + (flag ? 30f : 0f);
			if (overlayItem == OverlayItem.Clock)
			{
				vem.Color = veu.WithAlpha((byte)(240f * num));
				o__dup101595(P_0, global::o.K.o__dup110(P_4), num6, midY + 4f, SKTextAlign.Right, vdR, vem);
			}
			else
			{
				var (text, text2, num7) = o__dup101557(overlayItem, P_3, bs);
				vem.Color = o__dup101429((int)b2, num);
				o__dup101595(P_0, text, num4, midY + 4f, SKTextAlign.Left, vAn, vem);
				num4 += k__dup101776(text);
				if (flag)
				{
					v__dup101681(P_0, num4, num4 + 30f - 4f, midY, num7.GetValueOrDefault() / 100f, num, !num7.HasValue);
					num4 += 30f;
				}
				vem.Color = veu.WithAlpha((byte)(240f * num));
				o__dup101595(P_0, text2, num4, midY + 4f, SKTextAlign.Left, vdR, vem);
			}
			num4 = num6 + 12f;
		}
		vem.ImageFilter = null;
		P_0.Restore();
	}

	private static W o__dup101559(PetKind P_0)
	{
		return P_0 switch
		{
			PetKind.Dog => vAO, 
			PetKind.Bunny => vAH, 
			_ => vAd, 
		};
	}

	private void o__dup101560(SKCanvas P_0, SKRect P_1, Xx P_2, float P_3)
	{
		float num = 28f;
		float num2 = P_1.Bottom - 5f;
		float num3 = P_1.Height / 2f;
		float num4 = Math.Max(0f, P_1.Width - num3 * 2f - num);
		float num5 = P_1.Left + num3 + num4 * P_2.R().o();
		o__dup101561(P_0, num5, num2, P_2.v(), P_2.R(), P_3);
	}

	private void v__dup101682(SKCanvas P_0, SKRect P_1, Xx P_2, float P_3)
	{
		n n2 = P_2.R();
		n2.o(f() == IslandSide.Left);
		n2.o((P_2.R().R() != PetAction.Walk) ? P_2.R().R() : PetAction.Sit);
		n n3 = n2;
		o__dup101561(P_0, P_1.MidX - 14f, P_1.MidY + 10f, P_2.v(), n3, P_3);
	}

	private void o__dup101561(SKCanvas P_0, float P_1, float P_2, PetKind P_3, n P_4, float P_5)
	{
		W w2 = o__dup101559(P_3);
		int num = 0;
		string[] array = P_4.R() switch
		{
			PetAction.Walk => (P_3 != PetKind.Bunny) ? ((P_4.Q() % 2 == 0) ? w2.v() : w2.R()) : o__dup101562(w2, P_4.Q(), out num), 
			PetAction.Sleep => w2.W__dup102046(), 
			_ => (P_4.Q() == 1) ? w2.E() : w2.Q(), 
		};
		float scaleX = P_0.TotalMatrix.ScaleX;
		float num2 = MathF.Max(1f, MathF.Round(2f * scaleX)) / scaleX;
		float num3 = MathF.Round(P_1 * scaleX) / scaleX;
		float num4 = MathF.Round((P_2 - (float)(10 + num) * num2) * scaleX) / scaleX;
		ven.Color = veu.WithAlpha((byte)(240f * P_5));
		bool isAntialias = ven.IsAntialias;
		ven.IsAntialias = false;
		try
		{
			for (int num5 = 0; num5 < 10; num5++)
			{
				string text = array[num5];
				for (int num6 = 0; num6 < 14; num6++)
				{
					if (text[P_4.v() ? num6 : (13 - num6)] == '#')
					{
						P_0.DrawRect(num3 + (float)num6 * num2, num4 + (float)num5 * num2, num2, num2, ven);
					}
				}
			}
			if (P_4.R() == PetAction.Sleep)
			{
				o__dup101563(P_0, num3, num4, num2, P_4, P_5);
			}
		}
		finally
		{
			ven.IsAntialias = isAntialias;
		}
	}

	private static string[] o__dup101562(W P_0, int P_1, out int P_2)
	{
		P_2 = vAU[P_1 % vAU.Length];
		if (P_2 <= 0)
		{
			return P_0.v();
		}
		return P_0.R();
	}

	private void o__dup101563(SKCanvas P_0, float P_1, float P_2, float P_3, n P_4, float P_5)
	{
		int num = ((!P_4.v()) ? 1 : 12);
		float num2 = P_1 + (float)num * P_3;
		float num3 = P_3 * 0.5f;
		for (int num4 = 0; num4 < 2; num4++)
		{
			int num5 = (P_4.Q() + num4 * 2) % 3;
			ven.Color = veu.WithAlpha((byte)((float)(208 - num5 * 64) * P_5));
			float num6 = num2 + (float)((P_4.v() ? 1 : (-1)) * (num4 * 3 + num5)) * num3;
			float num7 = P_2 + 2f * P_3 - (float)num5 * P_3 - (float)(num4 * 3) * num3;
			P_0.DrawRect(num6, num7, num3 * 3f, num3, ven);
			P_0.DrawRect(num6 + num3, num7 + num3, num3, num3, ven);
			P_0.DrawRect(num6, num7 + num3 * 2f, num3 * 3f, num3, ven);
		}
	}

	private void o__dup101564(SKCanvas P_0, float P_1, float P_2, float P_3, Xa P_4)
	{
		byte alpha = (byte)(255f * P_3);
		ven.Color = p__dup101821().R().WithAlpha(alpha);
		P_0.DrawCircle(P_1, P_2, 21f, ven);
		ven.Color = vAC.WithAlpha((byte)(31f * P_3));
		P_0.DrawCircle(P_1, P_2, 19.5f, ven);
		vez.StrokeWidth = 1.2f;
		vez.Color = ((P_4.o().Count > 0) ? t() : veu).WithAlpha((byte)((float)((P_4.o().Count > 0) ? 204 : 51) * P_3));
		P_0.DrawCircle(P_1, P_2, 19.5f, vez);
		if (P_4.o().Count == 0)
		{
			R__dup101720(P_0, P_1, P_2, P_3);
		}
		else
		{
			TimeSpan timeSpan = P_4.o()[0].Q() - P_4.R();
			vem.Color = veu.WithAlpha(alpha);
			o__dup101595(P_0, global::v.vo.o__dup444(timeSpan), P_1, P_2 + 4f, SKTextAlign.Center, vAn, vem);
			if (P_4.o().Count > 1)
			{
				vem.Color = o__dup101429(204, P_3);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR());
				defaultInterpolatedStringHandler.AppendFormatted(P_4.o().Count - 1);
				o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), P_1, P_2 + 15f, SKTextAlign.Center, vAj, vem);
			}
		}
		o__dup101440(IslandHit.RemindersOpen, SKRect.Create(P_1 - 21f, P_2 - 21f, 42f, 42f));
	}

	private void R__dup101720(SKCanvas P_0, float P_1, float P_2, float P_3)
	{
		XM.o__dup101902(P_0, LucideIcon.Bell, P_1, P_2, 15f, veu.WithAlpha((byte)(204f * P_3)));
	}

	private void o__dup101565(SKCanvas P_0, SKRect P_1, SKRect P_2, float P_3, Xa P_4)
	{
		byte alpha = (byte)(255f * P_3);
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gD()), P_2.Left, P_2.Top + 12f, SKTextAlign.Left, vAb, vem);
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nt());
		float num = o__dup101596(vAn, text);
		vem.Color = o__dup101429(153, P_3);
		o__dup101595(P_0, text, P_2.Right, P_2.Top + 12f, SKTextAlign.Right, vAn, vem);
		o__dup101440(IslandHit.RemindersClose, SKRect.Create(P_2.Right - num - 10f, P_2.Top, num + 20f, 20f));
		float num2 = P_2.Top + 22f;
		float num3 = P_1.Bottom - 22f - 4f;
		int num4 = (int)((num3 - 6f - num2) / 24f);
		if (P_4.o().Count == 0)
		{
			vem.Color = o__dup101429(153, P_3);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nw()), P_2.MidX, num2 + 22f, SKTextAlign.Center, vAj, vem);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nf()), P_2.MidX, num2 + 40f, SKTextAlign.Center, vAj, vem);
		}
		for (int num5 = 0; num5 < P_4.o().Count && num5 < num4; num5++)
		{
			P p2 = P_4.o()[num5];
			SKRect rect = SKRect.Create(P_2.Left, num2 + (float)num5 * 24f, P_2.Width, 21f);
			ven.Color = vAC.WithAlpha((byte)(20f * P_3));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(8f)), ven);
			string text2 = v__dup101683(p2.Q(), P_4.R());
			float num6 = o__dup101596(vAn, text2);
			vem.Color = ((p2.Q() - P_4.R() < TimeSpan.FromMinutes(15L)) ? t() : veu).WithAlpha(alpha);
			o__dup101595(P_0, text2, rect.Left + 10f, rect.MidY + 4f, SKTextAlign.Left, vAn, vem);
			bool flag = p2.E() != ReminderRepeat.None;
			if (flag)
			{
				XM.o__dup101902(P_0, LucideIcon.Refresh, rect.Left + num6 + 19f, rect.MidY, 10f, o__dup101429(160, P_3));
			}
			float num7 = rect.Left + num6 + (flag ? 31f : 18f);
			vem.Color = veu.WithAlpha((byte)(230f * P_3));
			o__dup101595(P_0, v__dup101690(p2.R(), vAn, rect.Right - 34f - num7), num7, rect.MidY + 4f, SKTextAlign.Left, vAn, vem);
			SKPoint sKPoint = new SKPoint(rect.Right - 16f, rect.MidY);
			vez.StrokeWidth = 1.6f;
			vez.Color = veu.WithAlpha((byte)(180f * P_3));
			P_0.DrawLine(sKPoint.X - 4f, sKPoint.Y, sKPoint.X - 1f, sKPoint.Y + 3.2f, vez);
			P_0.DrawLine(sKPoint.X - 1f, sKPoint.Y + 3.2f, sKPoint.X + 4.5f, sKPoint.Y - 3.5f, vez);
			o__dup101440(IslandHit.ReminderDone, SKRect.Create(rect.Right - 30f, rect.Top, 30f, rect.Height), num5);
		}
		string text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HH());
		SKRect sKRect = SKRect.Create(P_2.Left, num3, o__dup101596(vAn, text3) + 26f, 22f);
		ven.Color = t().WithAlpha((byte)(255f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(11f)), ven);
		vem.Color = p__dup101821().B().WithAlpha((byte)(255f * P_3));
		o__dup101595(P_0, text3, sKRect.MidX, sKRect.MidY + 4f, SKTextAlign.Center, vAn, vem);
		o__dup101440(IslandHit.ReminderNew, sKRect);
		float num8 = sKRect.Right + 6f;
		for (int num9 = 0; num9 < vAc.Count; num9++)
		{
			string text4 = vAc[num9] switch
			{
				15 => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nA()), 
				60 => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nd()), 
				_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nO()), 
			};
			float width = o__dup101596(vAn, text4) + 20f;
			SKRect sKRect2 = SKRect.Create(num8, num3, width, 22f);
			if (!(sKRect2.Right > P_2.Right))
			{
				ven.Color = vAM.WithAlpha((byte)(38f * P_3));
				P_0.DrawRoundRect(new SKRoundRect(sKRect2, k__dup101774(11f)), ven);
				vem.Color = veu.WithAlpha((byte)(230f * P_3));
				o__dup101595(P_0, text4, sKRect2.MidX, sKRect2.MidY + 4f, SKTextAlign.Center, vAn, vem);
				o__dup101440(IslandHit.ReminderAdd, sKRect2, num9);
				num8 = sKRect2.Right + 6f;
				continue;
			}
			break;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string vX()
	{
		return vAI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void B__dup101784(string P_0)
	{
		vAI = P_0;
	}

	private void k__dup101777(SKCanvas P_0, SKRect P_1, float P_2, Xv P_3)
	{
		byte alpha = (byte)(255f * P_2);
		SKPoint? sKPoint = y();
		SKRect rect = SKRect.Create(P_1.Left + 16f, P_1.MidY - 18f, 36f, 36f);
		ven.Color = t().WithAlpha((byte)(56f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(11f)), ven);
		XM.o__dup101902(P_0, LucideIcon.Bell, rect.MidX, rect.MidY, 18f, t().WithAlpha(alpha));
		SKRect sKRect = o__dup101566(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA()), P_1.Right - 16f, P_1.MidY, IslandHit.ReminderDismiss, true, P_2, sKPoint);
		SKRect sKRect2 = o__dup101566(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nH()), sKRect.Left - 6f, P_1.MidY, IslandHit.ReminderSnooze, false, P_2, sKPoint);
		float num = rect.Right + 12f;
		float num2 = sKRect2.Left - 10f - num;
		string[] array = R__dup101722(P_3.k(), vAb, num2, 2);
		float num3 = ((array.Length > 1) ? (P_1.MidY - 12f) : (P_1.MidY - 3f));
		vem.Color = veu.WithAlpha(alpha);
		for (int num4 = 0; num4 < array.Length; num4++)
		{
			o__dup101595(P_0, array[num4], num, num3 + (float)num4 * 17f, SKTextAlign.Left, vAb, vem);
		}
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, v__dup101690((vX().Length > 0) ? vX() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ry()), vAj, num2), num, num3 + (float)(array.Length - 1) * 17f + 18f, SKTextAlign.Left, vAj, vem);
	}

	private SKRect o__dup101566(SKCanvas P_0, string P_1, float P_2, float P_3, IslandHit P_4, bool P_5, float P_6, SKPoint? P_7)
	{
		float num = o__dup101596(vAn, P_1) + 24f;
		SKRect sKRect = SKRect.Create(P_2 - num, P_3 - 14f, num, 28f);
		float num2 = o__dup101486(P_4, o__dup101484(P_7, sKRect));
		ven.Color = (P_5 ? t().WithAlpha((byte)((224f + 31f * num2) * P_6)) : SKColors.White.WithAlpha((byte)((28f + 24f * num2) * P_6)));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(sKRect.Height / 2f)), ven);
		vem.Color = (P_5 ? p__dup101821().B() : veu).WithAlpha((byte)(255f * P_6));
		o__dup101595(P_0, P_1, sKRect.MidX, sKRect.MidY + 4f, SKTextAlign.Center, vAn, vem);
		o__dup101440(P_4, SKRect.Inflate(sKRect, 2f, 6f));
		return sKRect;
	}

	private static string v__dup101683(DateTimeOffset P_0, DateTimeOffset P_1)
	{
		TimeSpan timeSpan = P_0 - P_1;
		if (timeSpan < TimeSpan.FromHours(1))
		{
			return global::v.vo.o__dup444(timeSpan);
		}
		return global::o.K.o__dup111(P_0.ToLocalTime(), P_1.ToLocalTime());
	}

	[SpecialName]
	[CompilerGenerated]
	public int vZ()
	{
		return vAq;
	}

	[SpecialName]
	[CompilerGenerated]
	private void B__dup101785(int P_0)
	{
		vAq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int vN()
	{
		return vAi;
	}

	[SpecialName]
	[CompilerGenerated]
	private void X__dup101791(int P_0)
	{
		vAi = P_0;
	}

	private float o__dup101567(ref float P_0, float P_1)
	{
		if (float.IsNaN(P_0) || N__dup101798())
		{
			P_0 = P_1;
		}
		P_0 = v__dup101668(P_0, P_1, 14f, vwB);
		if (Q__dup101741(P_0, P_1))
		{
			F__dup101816(true);
		}
		else
		{
			P_0 = P_1;
		}
		return P_0;
	}

	private void o__dup101568(SKCanvas P_0, SKRect P_1, bool P_2, bool P_3, float P_4, SKPoint? P_5)
	{
		if (P_2)
		{
			o__dup101569(P_0, new SKPoint(P_1.Left + 12f, P_1.MidY), LucideIcon.ChevronLeft, IslandHit.StripPrevious, P_4, P_5);
		}
		if (P_3)
		{
			o__dup101569(P_0, new SKPoint(P_1.Right - 12f, P_1.MidY), LucideIcon.ChevronRight, IslandHit.StripNext, P_4, P_5);
		}
	}

	private void o__dup101569(SKCanvas P_0, SKPoint P_1, LucideIcon P_2, IslandHit P_3, float P_4, SKPoint? P_5)
	{
		SKRect sKRect = SKRect.Create(P_1.X - 13f - 4f, P_1.Y - 13f - 4f, 34f, 34f);
		float num = o__dup101486(P_3, o__dup101484(P_5, sKRect));
		float num2 = v__dup101660(P_3, o__dup101485(P_3, P_5, sKRect));
		float num3 = 13f * (1f + 0.12f * num - 0.1f * num2);
		R__dup101721(P_0, SKRect.Create(P_1.X - num3, P_1.Y - num3, num3 * 2f, num3 * 2f), num3, P_4, 0f);
		ven.Color = v__dup101679(p__dup101821().R(), SKColors.White, 0.1f + 0.08f * num).WithAlpha((byte)(242f * P_4));
		P_0.DrawCircle(P_1, num3, ven);
		vez.StrokeWidth = 1f;
		vez.Color = SKColors.White.WithAlpha((byte)((48f + 48f * num) * P_4));
		P_0.DrawCircle(P_1, num3 - 0.5f, vez);
		XM.o__dup101902(P_0, P_2, P_1.X, P_1.Y, 15f, veu.WithAlpha((byte)(255f * P_4)));
		o__dup101440(P_3, sKRect);
	}

	private void v__dup101684(SKCanvas P_0, SKRect P_1, bool P_2, bool P_3)
	{
		if (!P_2 && !P_3)
		{
			return;
		}
		using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(P_1.Left, 0f), new SKPoint(P_1.Right, 0f), new SKColor[4]
		{
			P_2 ? SKColors.Transparent : SKColors.Black,
			SKColors.Black,
			SKColors.Black,
			P_3 ? SKColors.Transparent : SKColors.Black
		}, new float[4]
		{
			0f,
			18f / P_1.Width,
			1f - 18f / P_1.Width,
			1f
		}, SKShaderTileMode.Clamp);
		using SKPaint paint = new SKPaint
		{
			Shader = shader,
			BlendMode = SKBlendMode.DstIn
		};
		P_0.DrawRect(P_1, paint);
	}

	private void o__dup101570(SKCanvas P_0, float P_1, float P_2, string P_3, string P_4, float P_5)
	{
		vem.Color = veu.WithAlpha((byte)(240f * P_5));
		o__dup101595(P_0, P_3, P_1, P_2, SKTextAlign.Left, vAj, vem);
		if (P_4.Length != 0)
		{
			vem.Color = o__dup101429(115, P_5);
			o__dup101595(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nU() + P_4, P_1 + o__dup101596(vAj, P_3) + 6f, P_2, SKTextAlign.Left, vAn, vem);
		}
	}

	private void R__dup101721(SKCanvas P_0, SKRect P_1, float P_2, float P_3, float P_4)
	{
		SKPaint paint = o__dup101431(3f + 3f * P_4, SKColors.Black.WithAlpha((byte)((112f + 48f * P_4) * P_3)));
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(P_1.Left + 2f, P_1.Top + 3f + 2f * P_4, P_1.Width - 4f, P_1.Height), k__dup101774(P_2)), paint);
	}

	private string o__dup101571(string P_0, SKFont P_1, float P_2)
	{
		if (o__dup101596(P_1, P_0) <= P_2)
		{
			return P_0;
		}
		string extension = Path.GetExtension(P_0);
		int length = extension.Length;
		if ((length > 6 || length == 0) ? true : false)
		{
			return v__dup101690(P_0, P_1, P_2);
		}
		length = extension.Length;
		return v__dup101690(P_0.Substring(0, P_0.Length - length), P_1, P_2 - o__dup101596(P_1, extension)) + extension;
	}

	private string[] R__dup101722(string P_0, SKFont P_1, float P_2, int P_3)
	{
		(string, int, int, SKFont) key = ((P_0.Length > 600) ? P_0.Substring(0, 600) : P_0, (int)P_2, P_3, P_1);
		if (vAL.TryGetValue(key, out string[] value))
		{
			return value;
		}
		List<string> list = new List<string>();
		string[] array = key.Item1.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.At(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Replace('\t', ' ').Split('\n');
		foreach (string obj in array)
		{
			string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			string[] array2 = obj.Split(' ');
			foreach (string text2 in array2)
			{
				string text3 = ((text.Length == 0) ? text2 : (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + text2));
				if (o__dup101596(P_1, text3) <= P_2)
				{
					text = text3;
					continue;
				}
				if (text.Length > 0)
				{
					list.Add(text);
				}
				text = text2;
				while (list.Count <= P_3 && text.Length > 1 && o__dup101596(P_1, text) > P_2)
				{
					int num3 = 1;
					int num4 = text.Length;
					while (num4 - num3 > 1)
					{
						int num5 = (num3 + num4) / 2;
						if (o__dup101596(P_1, text.Substring(0, num5)) <= P_2)
						{
							num3 = num5;
						}
						else
						{
							num4 = num5;
						}
					}
					int num6 = num3;
					if (num6 > 1 && char.IsHighSurrogate(text[num6 - 1]))
					{
						num6--;
					}
					int num7 = text.LastIndexOfAny(new char[5] { '/', '\\', '-', '_', '.' }, num6 - 1);
					if (num7 >= num6 / 2)
					{
						num6 = num7 + 1;
					}
					list.Add(text.Substring(0, num6));
					text = text.Substring(num6);
				}
				if (list.Count > P_3)
				{
					break;
				}
			}
			list.Add(text);
			if (list.Count > P_3)
			{
				break;
			}
		}
		while (list.Count > 0)
		{
			if (list[list.Count - 1].Length != 0)
			{
				break;
			}
			list.RemoveAt(list.Count - 1);
		}
		string[] array3;
		if (list.Count > P_3)
		{
			array3 = list.Take(P_3).ToArray();
			array3[^1] = v__dup101690(array3[^1] + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nc(), P_1, P_2);
		}
		else
		{
			array3 = list.ToArray();
		}
		if (vAL.Count > 256)
		{
			vAL.Clear();
		}
		vAL[key] = array3;
		return array3;
	}

	private void D__dup101814(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKPoint? sKPoint = y();
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f - 2f, P_1.Right - 16f, P_1.Bottom - 12f);
		IReadOnlyList<BU> readOnlyList = P_3.o();
		vW vW2 = P_3.QUD ?? global::v.vW.Q();
		float num = sKRect.Top + 11f;
		if (vW2.v())
		{
			o__dup101573(P_0, sKRect, num, readOnlyList, vW2, P_2, sKPoint);
		}
		else
		{
			o__dup101572(P_0, sKRect, num, readOnlyList, P_3, P_2, sKPoint);
		}
		SKRect sKRect2 = new SKRect(sKRect.Left, sKRect.Top + 22f + 8f, sKRect.Right, sKRect.Bottom);
		if (readOnlyList.Count == 0)
		{
			v__dup101685(P_0, sKRect2, P_2, P_3.v());
			return;
		}
		float num2 = 76f;
		X__dup101791(Math.Max(1, (int)((sKRect2.Width + 12f) / num2)));
		float num3 = Math.Clamp(P_3.T(), 0f, Math.Max(0, readOnlyList.Count - vN()));
		float num4 = o__dup101567(ref vAr, num3 * num2);
		bool flag = (float)readOnlyList.Count * num2 - num4 > sKRect2.Width + 1f;
		SKRect sKRect3 = new SKRect(sKRect2.Left - 4f, sKRect2.Top - 8f, sKRect2.Right + 4f, sKRect2.Bottom + 2f);
		P_0.Save();
		P_0.ClipRect(sKRect3);
		P_0.SaveLayer(sKRect3, null);
		vAy.Clear();
		for (int num5 = 0; num5 < readOnlyList.Count; num5++)
		{
			float num6 = sKRect2.Left + 4f + (float)num5 * num2 - num4;
			if (!(num6 > sKRect2.Right) && !(num6 + 64f < sKRect2.Left))
			{
				SKRect sKRect4 = SKRect.Create(num6, sKRect2.Top + 2f, 64f, sKRect2.Height - 2f);
				o__dup101575(P_0, sKRect4, sKRect3, readOnlyList[num5], num5, P_2, sKPoint, P_3.QUN, vW2.v() ? new bool?(vW2.o(readOnlyList[num5].v())) : ((bool?)null));
			}
		}
		foreach (var (sKRect5, num7) in vAy)
		{
			o__dup101440(IslandHit.ShelfRemove, sKRect5, num7);
		}
		if (P_3.v())
		{
			float num8 = sKRect2.Left + 4f + (float)readOnlyList.Count * num2 - num4;
			Q__dup101745(P_0, SKRect.Create(num8, sKRect2.Top + 2f, 64f, 64f), P_2);
		}
		v__dup101684(P_0, sKRect3, num4 > 1f, flag);
		P_0.Restore();
		P_0.Restore();
		o__dup101568(P_0, new SKRect(sKRect2.Left, sKRect2.Top, sKRect2.Right, sKRect2.Top + 64f), num4 > 1f, flag, P_2, sKPoint);
		if (P_3.v())
		{
			float num9 = (N__dup101798() ? 1f : (0.6f + 0.4f * MathF.Sin((float)vtQ * 5.2f)));
			vez.StrokeWidth = 1.5f;
			vez.Color = t().WithAlpha((byte)(224f * num9 * P_2));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(sKRect2, 4f, 2f), k__dup101774(16f)), vez);
			Y();
		}
	}

	private void o__dup101572(SKCanvas P_0, SKRect P_1, float P_2, IReadOnlyList<BU> P_3, XF P_4, float P_5, SKPoint? P_6)
	{
		XE xE = this;
		SKCanvas sKCanvas = P_0;
		float num = P_1.Left + 2f;
		float num2 = P_2 + 5f;
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nh());
		string text2;
		if (P_3.Count != 0)
		{
			text2 = ((P_3.Count == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nI()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iF(), P_3.Count));
		}
		else
		{
			text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		xE.o__dup101570(sKCanvas, num, num2, text, text2, P_5);
		float num3 = P_1.Right;
		if (P_3.Count > 0)
		{
			num3 = o__dup101584(P_0, num3 - 24f, P_2, LucideIcon.Trash, IslandHit.ShelfClear, P_5, P_6) - 2f;
		}
		if (P_3.Count > 0 && o__dup101334())
		{
			num3 = o__dup101584(P_0, num3 - 24f, P_2, LucideIcon.Upload, IslandHit.ShelfShare, P_5, P_6) - 2f;
		}
		if (P_3.Count > 1)
		{
			num3 = o__dup101584(P_0, num3 - 24f, P_2, LucideIcon.ListChecks, IslandHit.ShelfSelect, P_5, P_6) - 2f;
		}
		if (P_4.N())
		{
			bool flag = P_4.O().o() && P_4.O().k();
			num3 = o__dup101584(P_0, num3 - 24f, P_2, LucideIcon.Download, IslandHit.ShelfFromPhone, P_5, P_6, flag) - 6f;
			string text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Br());
			o__dup101583(P_0, num3 - (o__dup101596(vAn, text3) + 38f), P_2, text3, LucideIcon.Smartphone, !flag, IslandHit.ShelfToPhone, P_5, P_6);
		}
	}

	private void o__dup101573(SKCanvas P_0, SKRect P_1, float P_2, IReadOnlyList<BU> P_3, vW P_4, float P_5, SKPoint? P_6)
	{
		int num = Enumerable.Count(P_3, (BU bU) => P_4.o(bU.v()));
		string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA());
		float num2 = P_1.Right - (o__dup101596(vAn, text) + 22f);
		o__dup101583(P_0, num2, P_2, text, null, true, IslandHit.ShelfSelect, P_5, P_6);
		string text2 = ((num == P_3.Count) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nu()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qj()));
		num2 -= o__dup101596(vAn, text2) + 22f + 6f;
		o__dup101583(P_0, num2, P_2, text2, null, false, IslandHit.ShelfSelectAll, P_5, P_6);
		num2 -= 4f;
		if (num > 0)
		{
			num2 = o__dup101584(P_0, num2 - 24f, P_2, LucideIcon.Trash, IslandHit.ShelfClear, P_5, P_6) - 2f;
			if (o__dup101334())
			{
				num2 = o__dup101584(P_0, num2 - 24f, P_2, LucideIcon.Upload, IslandHit.ShelfShare, P_5, P_6) - 2f;
			}
		}
		string text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nh());
		float num3 = P_1.Left + 2f + o__dup101596(vAj, text3) + 6f + o__dup101596(vAn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nU());
		string text4 = ((num == 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nK()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nS(), num));
		o__dup101570(P_0, P_1.Left + 2f, P_2 + 5f, text3, v__dup101690(text4, vAn, MathF.Max(0f, num2 - 8f - num3)), P_5);
	}

	private void v__dup101685(SKCanvas P_0, SKRect P_1, float P_2, bool P_3)
	{
		SKRect rect = SKRect.Inflate(P_1, -2f, -2f);
		SKColor sKColor = (P_3 ? t() : veu);
		using (SKPathEffect pathEffect = SKPathEffect.CreateDash(new float[2] { 6f, 5f }, (P_3 && !N__dup101798()) ? ((float)(vtQ * 14.0 % 11.0)) : 0f))
		{
			vez.StrokeWidth = 1.4f;
			vez.PathEffect = pathEffect;
			vez.Color = sKColor.WithAlpha((byte)((float)(P_3 ? 240 : 64) * P_2));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(16f)), vez);
			vez.PathEffect = null;
		}
		if (P_3)
		{
			ven.Color = t().WithAlpha((byte)(20f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(16f)), ven);
			Y();
		}
		float num = rect.Left + 70f;
		float num2 = rect.MidY + 2f;
		byte b2 = (byte)((float)(P_3 ? 96 : 42) * P_2);
		o__dup101574(P_0, num - 26f, num2, -12f, b2, 0);
		o__dup101574(P_0, num, num2 - 2f, 0f, b2, 1);
		o__dup101574(P_0, num + 26f, num2, 12f, b2, 2);
		float num3 = (N__dup101798() ? 0f : (3f * MathF.Sin((float)vtQ * 3f)));
		if (!N__dup101798())
		{
			Y();
		}
		float num4 = rect.Left + 128f;
		XM.o__dup101902(P_0, LucideIcon.Download, num4 + 10f, rect.MidY - 16f + num3, 18f, sKColor.WithAlpha((byte)((float)(P_3 ? 255 : 160) * P_2)));
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, P_3 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ns()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nV()), num4, rect.MidY + 8f, SKTextAlign.Left, vAj, vem);
		vem.Color = o__dup101429(128, P_2);
		o__dup101595(P_0, v__dup101690(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nY()), vAn, rect.Right - 10f - num4), num4, rect.MidY + 23f, SKTextAlign.Left, vAn, vem);
	}

	private void o__dup101574(SKCanvas P_0, float P_1, float P_2, float P_3, byte P_4, int P_5)
	{
		P_0.Save();
		P_0.RotateDegrees(P_3, P_1, P_2);
		vez.StrokeWidth = 1.2f;
		vez.Color = veu.WithAlpha(P_4);
		switch (P_5)
		{
		case 0:
			P_0.DrawRoundRect(SKRect.Create(P_1 - 16f, P_2 - 20f, 32f, 38f), 3f, 3f, vez);
			P_0.DrawRect(SKRect.Create(P_1 - 12f, P_2 - 16f, 24f, 24f), vez);
			break;
		case 1:
		{
			using (SKPath sKPath2 = new SKPath())
			{
				sKPath2.MoveTo(P_1 - 14f, P_2 - 20f);
				sKPath2.LineTo(P_1 + 6f, P_2 - 20f);
				sKPath2.LineTo(P_1 + 14f, P_2 - 12f);
				sKPath2.LineTo(P_1 + 14f, P_2 + 18f);
				sKPath2.LineTo(P_1 - 14f, P_2 + 18f);
				sKPath2.Close();
				P_0.DrawPath(sKPath2, vez);
			}
			break;
		}
		default:
		{
			using (SKPath sKPath = new SKPath())
			{
				sKPath.MoveTo(P_1 - 17f, P_2 - 12f);
				sKPath.LineTo(P_1 - 5f, P_2 - 12f);
				sKPath.LineTo(P_1 - 1f, P_2 - 8f);
				sKPath.LineTo(P_1 + 17f, P_2 - 8f);
				sKPath.LineTo(P_1 + 17f, P_2 + 14f);
				sKPath.LineTo(P_1 - 17f, P_2 + 14f);
				sKPath.Close();
				P_0.DrawPath(sKPath, vez);
			}
			break;
		}
		}
		P_0.Restore();
	}

	private void Q__dup101745(SKCanvas P_0, SKRect P_1, float P_2)
	{
		using SKPathEffect pathEffect = SKPathEffect.CreateDash(new float[2] { 5f, 4f }, N__dup101798() ? 0f : ((float)(vtQ * 14.0 % 9.0)));
		ven.Color = t().WithAlpha((byte)(26f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(12f)), ven);
		vez.StrokeWidth = 1.4f;
		vez.PathEffect = pathEffect;
		vez.Color = t().WithAlpha((byte)(224f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.7f, -0.7f), k__dup101774(11.3f)), vez);
		vez.PathEffect = null;
		XM.o__dup101902(P_0, LucideIcon.Plus, P_1.MidX, P_1.MidY, 18f, t().WithAlpha((byte)(255f * P_2)));
	}

	private void o__dup101575(SKCanvas P_0, SKRect P_1, SKRect P_2, BU P_3, int P_4, float P_5, SKPoint? P_6, Func<string, SKImage?>? thumbnail, bool? P_8 = null)
	{
		SKRect sKRect = SKRect.Create(P_1.Left, P_1.Top, 64f, 64f);
		bool hasValue = P_8.HasValue;
		SKRect sKRect2 = o__dup101577(vE.o(sKRect.Right, sKRect.Top, new vQ(P_2.Left, P_2.Top, P_2.Right, P_2.Bottom)));
		bool flag = !hasValue && o__dup101484(P_6, sKRect2);
		bool flag2 = flag || o__dup101484(P_6, P_1);
		float num = o__dup101486(IslandHit.ShelfItem, flag2, P_4);
		float num2 = v__dup101660(IslandHit.ShelfItem, o__dup101485(IslandHit.ShelfItem, P_6, P_1, P_4), P_4);
		o__dup101440(IslandHit.ShelfItem, P_1, P_4);
		float degrees = (hasValue ? 0f : (((P_4 % 3 == 0) ? (-3f) : ((P_4 % 3 == 1) ? 2.2f : (-1.4f))) * (1f - num)));
		float num3 = 1f + 0.05f * num - 0.05f * num2;
		if (P_8 == true)
		{
			SKRect rect = SKRect.Inflate(sKRect, 3f, 3f);
			ven.Color = t().WithAlpha((byte)(46f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(rect, k__dup101774(12f)), ven);
			vez.StrokeWidth = 1.5f;
			vez.Color = t().WithAlpha((byte)(208f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(rect, -0.75f, -0.75f), k__dup101774(11.25f)), vez);
		}
		P_0.Save();
		P_0.Translate(0f, -3f * num);
		P_0.RotateDegrees(degrees, sKRect.MidX, sKRect.MidY);
		P_0.Scale(num3, num3, sKRect.MidX, sKRect.MidY);
		SKImage sKImage = (P_3.E() ? null : thumbnail?.Invoke(P_3.v()));
		LucideIcon lucideIcon = o__dup101582(P_3);
		if (P_3.E())
		{
			R__dup101723(P_0, sKRect, P_5, num);
		}
		else if (lucideIcon == LucideIcon.Image && sKImage != null)
		{
			o__dup101578(P_0, sKRect, sKImage, P_5, num);
		}
		else
		{
			switch (lucideIcon)
			{
			case LucideIcon.Video:
				v__dup101686(P_0, sKRect, sKImage, P_5, num);
				break;
			case LucideIcon.Music:
				o__dup101580(P_0, sKRect, P_3, P_5, num);
				break;
			default:
				o__dup101581(P_0, sKRect, P_3, sKImage, P_5, num);
				break;
			}
		}
		P_0.Restore();
		vem.Color = veu.WithAlpha((byte)((200f + 55f * num) * P_5));
		o__dup101595(P_0, o__dup101571(P_3.R(), vAn, P_1.Width + 6f), P_1.MidX, sKRect.Bottom + 15f, SKTextAlign.Center, vAn, vem);
		if (P_8.HasValue)
		{
			bool valueOrDefault = P_8 == true;
			o__dup101576(P_0, new SKPoint(sKRect.Left + 5f, sKRect.Top + 5f), valueOrDefault, num, P_5);
		}
		else if (flag2 || num > 0.02f)
		{
			SKRect rect2 = o__dup101577(vE.o(sKRect.Right, sKRect.Top, num));
			float num4 = o__dup101486(IslandHit.ShelfRemove, flag, P_4);
			float num5 = v__dup101660(IslandHit.ShelfRemove, o__dup101485(IslandHit.ShelfRemove, P_6, sKRect2, P_4), P_4);
			P_0.Save();
			float num6 = 1f - 0.12f * num5;
			P_0.Scale(num6, num6, rect2.MidX, rect2.MidY);
			ven.Color = p__dup101821().R().WithAlpha((byte)(255f * P_5));
			P_0.DrawOval(SKRect.Inflate(rect2, 1.5f, 1.5f), ven);
			ven.Color = SKColors.White.WithAlpha((byte)((51f + 45f * num4) * P_5));
			P_0.DrawOval(rect2, ven);
			Q__dup101744(P_0, rect2.MidX, rect2.MidY, 2.5f, veu.WithAlpha((byte)(240f * MathF.Max(num, 0.5f) * P_5)));
			P_0.Restore();
			vAy.Add((sKRect2, P_4));
		}
	}

	private void o__dup101576(SKCanvas P_0, SKPoint P_1, bool P_2, float P_3, float P_4)
	{
		ven.Color = p__dup101821().R().WithAlpha((byte)(255f * P_4));
		P_0.DrawCircle(P_1, 10f, ven);
		if (P_2)
		{
			ven.Color = t().WithAlpha((byte)(255f * P_4));
			P_0.DrawCircle(P_1, 8.5f, ven);
			XM.o__dup101902(P_0, LucideIcon.Check, P_1.X, P_1.Y, 11f, p__dup101821().B().WithAlpha((byte)(255f * P_4)));
		}
		else
		{
			ven.Color = SKColors.White.WithAlpha((byte)((20f + 28f * P_3) * P_4));
			P_0.DrawCircle(P_1, 8.5f, ven);
			vez.StrokeWidth = 1.4f;
			vez.Color = veu.WithAlpha((byte)((160f + 80f * P_3) * P_4));
			P_0.DrawCircle(P_1, 7.8f, vez);
		}
	}

	private static SKRect o__dup101577(vQ P_0)
	{
		return new SKRect(P_0.o(), P_0.v(), P_0.R(), P_0.Q());
	}

	private void o__dup101578(SKCanvas P_0, SKRect P_1, SKImage P_2, float P_3, float P_4)
	{
		SKRect sKRect = SKRect.Inflate(P_1, -4f, -2f);
		R__dup101721(P_0, sKRect, 3f, P_3, P_4);
		ven.Color = new SKColor(244, 242, 236).WithAlpha((byte)(255f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, 3f), ven);
		SKRect sKRect2 = new SKRect(sKRect.Left + 4f, sKRect.Top + 4f, sKRect.Right - 4f, sKRect.Bottom - 12f);
		using SKPath sKPath = new SKPath();
		sKPath.AddRoundRect(new SKRoundRect(sKRect2, 1f));
		o__dup101579(P_0, sKPath, P_2, sKRect2, P_3);
	}

	private static void o__dup101579(SKCanvas P_0, SKPath P_1, SKImage P_2, SKRect P_3, float P_4)
	{
		SKRect sKRect = o__dup101449(P_2, P_3);
		SKMatrix localMatrix = SKMatrix.CreateScaleTranslation(sKRect.Width / (float)P_2.Width, sKRect.Height / (float)P_2.Height, sKRect.Left, sKRect.Top);
		using SKShader shader = P_2.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, veb, localMatrix);
		using SKPaint paint = new SKPaint
		{
			IsAntialias = true,
			Shader = shader,
			Color = SKColors.White.WithAlpha((byte)(255f * P_4))
		};
		P_0.DrawPath(P_1, paint);
	}

	private void v__dup101686(SKCanvas P_0, SKRect P_1, SKImage? image, float P_3, float P_4)
	{
		SKRect sKRect = SKRect.Inflate(P_1, -1f, -8f);
		R__dup101721(P_0, sKRect, 6f, P_3, P_4);
		ven.Color = new SKColor(21, 21, 24).WithAlpha((byte)(255f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, 6f), ven);
		SKRect sKRect2 = new SKRect(sKRect.Left + 3f, sKRect.Top + 8f, sKRect.Right - 3f, sKRect.Bottom - 8f);
		P_0.Save();
		P_0.ClipRoundRect(new SKRoundRect(sKRect2, 2f), SKClipOperation.Intersect, antialias: true);
		if (image != null)
		{
			using SKPath sKPath = new SKPath();
			sKPath.AddRoundRect(new SKRoundRect(sKRect2, 2f));
			o__dup101579(P_0, sKPath, image, sKRect2, P_3);
		}
		else
		{
			using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(sKRect2.Left, sKRect2.Top), new SKPoint(sKRect2.Right, sKRect2.Bottom), new SKColor[2]
			{
				new SKColor(94, 92, 230).WithAlpha((byte)(255f * P_3)),
				new SKColor(10, 132, byte.MaxValue).WithAlpha((byte)(255f * P_3))
			}, SKShaderTileMode.Clamp);
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawRect(sKRect2, ven);
			ven.Shader = null;
		}
		P_0.Restore();
		ven.Color = veu.WithAlpha((byte)(140f * P_3));
		for (int num = 0; num < 6; num++)
		{
			float num2 = sKRect.Left + 5f + (float)num * (sKRect.Width - 10f) / 5.5f;
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num2, sKRect.Top + 2.5f, 4f, 3f), 0.8f), ven);
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num2, sKRect.Bottom - 5.5f, 4f, 3f), 0.8f), ven);
		}
		ven.Color = SKColors.Black.WithAlpha((byte)(140f * P_3));
		P_0.DrawCircle(sKRect2.MidX, sKRect2.MidY, 10f, ven);
		XM.o__dup101902(P_0, LucideIcon.Play, sKRect2.MidX + 1f, sKRect2.MidY, 10f, SKColors.White.WithAlpha((byte)(255f * P_3)), true);
	}

	private void o__dup101580(SKCanvas P_0, SKRect P_1, BU P_2, float P_3, float P_4)
	{
		float num = P_1.Width / 2f - 4f;
		SKPoint center = new SKPoint(P_1.MidX, P_1.MidY);
		R__dup101721(P_0, SKRect.Create(center.X - num, center.Y - num, num * 2f, num * 2f), num, P_3, P_4);
		ven.Color = new SKColor(16, 16, 18).WithAlpha((byte)(255f * P_3));
		P_0.DrawCircle(center, num, ven);
		vez.StrokeWidth = 0.8f;
		vez.Color = SKColors.White.WithAlpha((byte)(28f * P_3));
		for (int num2 = 1; num2 <= 4; num2++)
		{
			P_0.DrawCircle(center, num - 3f - (float)num2 * 3.2f, vez);
		}
		using (SKShader shader = SKShader.CreateSweepGradient(center, new SKColor[5]
		{
			SKColors.Transparent,
			SKColors.White.WithAlpha((byte)(48f * P_3)),
			SKColors.Transparent,
			SKColors.White.WithAlpha((byte)(32f * P_3)),
			SKColors.Transparent
		}, new float[5] { 0f, 0.15f, 0.3f, 0.65f, 0.8f }))
		{
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawCircle(center, num - 2f, ven);
			ven.Shader = null;
		}
		SKColor item = v__dup101687(P_2).From;
		ven.Color = item.WithAlpha((byte)(255f * P_3));
		P_0.DrawCircle(center, num * 0.36f, ven);
		ven.Color = SKColors.Black.WithAlpha((byte)(255f * P_3));
		P_0.DrawCircle(center, 1.8f, ven);
	}

	private void R__dup101723(SKCanvas P_0, SKRect P_1, float P_2, float P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 2f, P_1.Top + 12f, P_1.Right - 2f, P_1.Bottom - 6f);
		R__dup101721(P_0, sKRect, 7f, P_2, P_3);
		using (SKPath sKPath = new SKPath())
		{
			sKPath.AddRoundRect(new SKRoundRect(new SKRect(sKRect.Left, sKRect.Top - 6f, sKRect.Left + 26f, sKRect.Top + 10f), 4f));
			sKPath.AddRoundRect(new SKRoundRect(new SKRect(sKRect.Left, sKRect.Top - 1f, sKRect.Right, sKRect.Bottom), 7f));
			ven.Color = new SKColor(232, 152, 26).WithAlpha((byte)(255f * P_2));
			P_0.DrawPath(sKPath, ven);
		}
		SKRect rect = new SKRect(sKRect.Left, sKRect.Top + 7f, sKRect.Right, sKRect.Bottom);
		using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, rect.Top), new SKPoint(0f, rect.Bottom), new SKColor[2]
		{
			new SKColor(byte.MaxValue, 208, 92).WithAlpha((byte)(255f * P_2)),
			new SKColor(byte.MaxValue, 176, 46).WithAlpha((byte)(255f * P_2))
		}, SKShaderTileMode.Clamp);
		ven.Color = SKColors.White;
		ven.Shader = shader;
		P_0.DrawRoundRect(new SKRoundRect(rect, 7f), ven);
		ven.Shader = null;
	}

	private void o__dup101581(SKCanvas P_0, SKRect P_1, BU P_2, SKImage? page, float P_4, float P_5)
	{
		SKRect sKRect = new SKRect(P_1.Left + 7f, P_1.Top, P_1.Right - 7f, P_1.Bottom);
		using SKPath sKPath = new SKPath();
		sKPath.MoveTo(sKRect.Left + 4f, sKRect.Top);
		sKPath.LineTo(sKRect.Right - 12f, sKRect.Top);
		sKPath.LineTo(sKRect.Right, sKRect.Top + 12f);
		sKPath.LineTo(sKRect.Right, sKRect.Bottom - 4f);
		sKPath.QuadTo(sKRect.Right, sKRect.Bottom, sKRect.Right - 4f, sKRect.Bottom);
		sKPath.LineTo(sKRect.Left + 4f, sKRect.Bottom);
		sKPath.QuadTo(sKRect.Left, sKRect.Bottom, sKRect.Left, sKRect.Bottom - 4f);
		sKPath.LineTo(sKRect.Left, sKRect.Top + 4f);
		sKPath.QuadTo(sKRect.Left, sKRect.Top, sKRect.Left + 4f, sKRect.Top);
		sKPath.Close();
		R__dup101721(P_0, sKRect, 4f, P_4, P_5);
		SKColor item = v__dup101687(P_2).From;
		if (page == null)
		{
			ven.Color = new SKColor(242, 240, 234).WithAlpha((byte)(255f * P_4));
			P_0.DrawPath(sKPath, ven);
		}
		if (page != null)
		{
			o__dup101579(P_0, sKPath, page, sKRect, P_4);
		}
		else
		{
			ven.Color = item.WithAlpha((byte)(56f * P_4));
			P_0.DrawPath(sKPath, ven);
			ven.Color = SKColors.Black.WithAlpha((byte)(34f * P_4));
			for (int num = 0; num < 3; num++)
			{
				P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(sKRect.Left + 6f, sKRect.Top + 9f + (float)num * 6f, ((num == 2) ? 0.55f : 0.8f) * (sKRect.Width - 12f), 2.5f), 1.2f), ven);
			}
		}
		using (SKPath sKPath2 = new SKPath())
		{
			sKPath2.MoveTo(sKRect.Right - 12f, sKRect.Top);
			sKPath2.LineTo(sKRect.Right - 12f, sKRect.Top + 12f - 2f);
			sKPath2.QuadTo(sKRect.Right - 12f, sKRect.Top + 12f, sKRect.Right - 12f + 2f, sKRect.Top + 12f);
			sKPath2.LineTo(sKRect.Right, sKRect.Top + 12f);
			sKPath2.Close();
			ven.Color = v__dup101679(item, SKColors.White, 0.35f).WithAlpha((byte)(255f * P_4));
			P_0.DrawPath(sKPath2, ven);
		}
		string text = P_2.Q().ToUpperInvariant();
		if (text.Length > 4)
		{
			text = text.Substring(0, 4);
		}
		if (text.Length > 0)
		{
			SKRect rect = SKRect.Create(sKRect.Left + 4f, sKRect.Bottom - 20f, sKRect.Width - 8f, 14f);
			ven.Color = item.WithAlpha((byte)(255f * P_4));
			P_0.DrawRoundRect(new SKRoundRect(rect, 4f), ven);
			vem.Color = SKColors.White.WithAlpha((byte)(255f * P_4));
			o__dup101595(P_0, text, rect.MidX, rect.Bottom - 3.5f, SKTextAlign.Center, vdR, vem);
		}
	}

	private static LucideIcon o__dup101582(BU P_0)
	{
		if (P_0.E())
		{
			return LucideIcon.Folder;
		}
		string text = P_0.Q().ToLowerInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length != 3)
			{
				if (length == 4)
				{
					switch (text[1])
					{
					case 'p':
						break;
					case 'f':
						goto IL_02ed;
					case 'e':
						goto IL_0305;
					case 'i':
						goto IL_0343;
					case 'l':
						goto IL_035b;
					default:
						goto IL_039d;
					}
					if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JE())
					{
						goto IL_0373;
					}
				}
			}
			else
			{
				switch (text[2])
				{
				case 'g':
					break;
				case 'e':
					goto IL_0199;
				case 'f':
					goto IL_01b1;
				case 'p':
					goto IL_01dc;
				case 'd':
					goto IL_01f4;
				case '4':
					goto IL_020c;
				case 'v':
					goto IL_0224;
				case 'i':
					goto IL_0275;
				case '3':
					goto IL_028d;
				case 'a':
					goto IL_02a5;
				case 'c':
					goto IL_02bd;
				default:
					goto IL_039d;
				}
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nL() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ny() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nr())
				{
					goto IL_0373;
				}
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nT())
				{
					goto IL_038f;
				}
			}
		}
		goto IL_039d;
		IL_028d:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jv())
		{
			goto IL_038f;
		}
		goto IL_039d;
		IL_020c:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nJ())
		{
			goto IL_0381;
		}
		goto IL_039d;
		IL_0305:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jk() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JB())
		{
			goto IL_0373;
		}
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JX())
		{
			goto IL_0381;
		}
		goto IL_039d;
		IL_02a5:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JR())
		{
			goto IL_038f;
		}
		goto IL_039d;
		IL_02bd:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JQ())
		{
			goto IL_038f;
		}
		goto IL_039d;
		IL_01f4:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nn())
		{
			goto IL_0373;
		}
		goto IL_039d;
		IL_0199:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nq())
		{
			goto IL_0373;
		}
		goto IL_039d;
		IL_01b1:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ni() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nb())
		{
			goto IL_0373;
		}
		goto IL_039d;
		IL_039d:
		return LucideIcon.File;
		IL_02ed:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JW())
		{
			goto IL_0373;
		}
		goto IL_039d;
		IL_0343:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JZ())
		{
			goto IL_0373;
		}
		goto IL_039d;
		IL_035b:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JN())
		{
			goto IL_038f;
		}
		goto IL_039d;
		IL_038f:
		return LucideIcon.Music;
		IL_0275:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jo())
		{
			goto IL_0381;
		}
		goto IL_039d;
		IL_01dc:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nj())
		{
			goto IL_0373;
		}
		goto IL_039d;
		IL_0224:
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nm() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nz() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nG())
		{
			goto IL_0381;
		}
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nP())
		{
			goto IL_038f;
		}
		goto IL_039d;
		IL_0381:
		return LucideIcon.Video;
		IL_0373:
		return LucideIcon.Image;
	}

	private static (SKColor From, SKColor To) v__dup101687(BU item)
	{
		if (item.E())
		{
			return (From: new SKColor(byte.MaxValue, 196, 61), To: new SKColor(byte.MaxValue, 138, 0));
		}
		string text = item.Q().ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 3:
				switch (text[2])
				{
				case 'g':
					break;
				case 'e':
					goto IL_029b;
				case 'f':
					goto IL_02b3;
				case 'p':
					goto IL_0304;
				case 'd':
					goto IL_032f;
				case '4':
					goto IL_0347;
				case 'v':
					goto IL_035f;
				case 'i':
					goto IL_03c3;
				case '3':
					goto IL_03db;
				case 'a':
					goto IL_03f3;
				case 'c':
					goto IL_040b;
				case 'r':
					goto IL_0436;
				case 't':
					goto IL_0461;
				case 's':
					goto IL_048c;
				case 'y':
					goto IL_04b7;
				case 'l':
					goto IL_04cf;
				case '1':
					goto IL_04e7;
				default:
					goto end_IL_006e;
				}
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nL() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ny() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nr())
				{
					goto IL_06bd;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nT()))
				{
					break;
				}
				goto IL_0729;
			case 4:
				switch (text[2])
				{
				case 'e':
					break;
				case 'i':
					goto IL_0517;
				case 'b':
					goto IL_0542;
				case 'f':
					goto IL_056d;
				case 'a':
					goto IL_0585;
				case 'c':
					goto IL_059d;
				case 's':
					goto IL_05b5;
				case 't':
					goto IL_05cd;
				case 'o':
					goto IL_05e5;
				case 'm':
					goto IL_05fd;
				default:
					goto end_IL_006e;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JE()))
				{
					break;
				}
				goto IL_06bd;
			case 2:
				{
					char c2 = text[0];
					if ((uint)c2 <= 103u)
					{
						if (c2 != '7')
						{
							if (c2 == 'c')
							{
								if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ju()))
								{
									break;
								}
								goto IL_086d;
							}
							if (c2 != 'g' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jh()))
							{
								break;
							}
						}
						else if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jc()))
						{
							break;
						}
						goto IL_0795;
					}
					if ((uint)c2 <= 109u)
					{
						if (c2 != 'j')
						{
							if (c2 != 'm' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JI()))
							{
								break;
							}
							goto IL_07cb;
						}
						if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JS()))
						{
							break;
						}
					}
					else if (c2 != 'p')
					{
						if (c2 != 't' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JK()))
						{
							break;
						}
					}
					else if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JV()))
					{
						break;
					}
					goto IL_086d;
				}
				IL_0461:
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jg())
				{
					goto IL_07cb;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ja()))
				{
					break;
				}
				goto IL_0837;
				IL_0837:
				return (From: new SKColor(240, 106, 42), To: new SKColor(194, 59, 22));
				IL_0795:
				return (From: new SKColor(201, 139, 46), To: new SKColor(141, 90, 30));
				IL_0729:
				return (From: new SKColor(byte.MaxValue, 55, 95), To: new SKColor(191, 90, 242));
				IL_040b:
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JQ())
				{
					goto IL_0729;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JF()))
				{
					break;
				}
				goto IL_07cb;
				IL_0436:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jx()) && !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jp()))
				{
					break;
				}
				goto IL_0795;
				IL_0304:
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nj())
				{
					goto IL_06bd;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JM()))
				{
					break;
				}
				goto IL_0795;
				IL_03f3:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JR()))
				{
					break;
				}
				goto IL_0729;
				IL_03c3:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jo()))
				{
					break;
				}
				goto IL_06f3;
				IL_07cb:
				return (From: new SKColor(43, 124, 233), To: new SKColor(26, 79, 160));
				IL_035f:
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nm() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nz() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nG())
				{
					goto IL_06f3;
				}
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nP())
				{
					goto IL_0729;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JD()))
				{
					break;
				}
				goto IL_0801;
				IL_03db:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jv()))
				{
					break;
				}
				goto IL_0729;
				IL_06bd:
				return (From: new SKColor(byte.MaxValue, 159, 10), To: new SKColor(byte.MaxValue, 45, 85));
				IL_032f:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nn()))
				{
					break;
				}
				goto IL_06bd;
				IL_029b:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nq()))
				{
					break;
				}
				goto IL_06bd;
				IL_05fd:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JU()))
				{
					break;
				}
				goto IL_086d;
				IL_05e5:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IO()))
				{
					break;
				}
				goto IL_086d;
				IL_05cd:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JH()))
				{
					break;
				}
				goto IL_0837;
				IL_05b5:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JO()))
				{
					break;
				}
				goto IL_0801;
				IL_059d:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jd()))
				{
					break;
				}
				goto IL_07cb;
				IL_0585:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JN()))
				{
					break;
				}
				goto IL_0729;
				IL_056d:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JZ()))
				{
					break;
				}
				goto IL_06bd;
				IL_0542:
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jk())
				{
					goto IL_06bd;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JX()))
				{
					break;
				}
				goto IL_06f3;
				IL_0347:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nJ()))
				{
					break;
				}
				goto IL_06f3;
				IL_0517:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JW()) && !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JB()))
				{
					break;
				}
				goto IL_06bd;
				IL_06f3:
				return (From: new SKColor(94, 92, 230), To: new SKColor(10, 132, byte.MaxValue));
				IL_0801:
				return (From: new SKColor(33, 163, 102), To: new SKColor(16, 107, 65));
				IL_04e7:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JA()))
				{
					break;
				}
				goto IL_086d;
				IL_04cf:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jf()))
				{
					break;
				}
				goto IL_086d;
				IL_04b7:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jw()))
				{
					break;
				}
				goto IL_0837;
				IL_048c:
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Je())
				{
					goto IL_0801;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jt()))
				{
					break;
				}
				goto IL_086d;
				IL_02b3:
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ni() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nb())
				{
					goto IL_06bd;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jl()))
				{
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JC()))
					{
						break;
					}
					goto IL_07cb;
				}
				return (From: new SKColor(229, 57, 53), To: new SKColor(194, 24, 91));
				IL_086d:
				return (From: new SKColor(48, 176, 106), To: new SKColor(29, 122, 72));
				end_IL_006e:
				break;
			}
		}
		return (From: new SKColor(122, 130, 146), To: new SKColor(74, 80, 92));
	}

	private float o__dup101583(SKCanvas P_0, float P_1, float P_2, string P_3, LucideIcon? P_4, bool P_5, IslandHit P_6, float P_7, SKPoint? P_8)
	{
		float width = o__dup101596(vAn, P_3) + ((!P_4.HasValue) ? 22f : 38f);
		SKRect sKRect = SKRect.Create(P_1, P_2 - 12f, width, 24f);
		float num = o__dup101486(P_6, o__dup101484(P_8, sKRect));
		float num2 = v__dup101660(P_6, o__dup101485(P_6, P_8, sKRect));
		P_0.Save();
		float num3 = 1f - 0.07f * num2;
		P_0.Scale(num3, num3, sKRect.MidX, sKRect.MidY);
		ven.Color = (P_5 ? ((num > 0.5f) ? SKColors.White : veu).WithAlpha((byte)(255f * P_7)) : SKColors.White.WithAlpha((byte)((23f + 23f * num) * P_7)));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(12f)), ven);
		SKColor sKColor = (P_5 ? veS : veu);
		float num4 = sKRect.Left + 11f;
		if (P_4.HasValue)
		{
			LucideIcon valueOrDefault = P_4.GetValueOrDefault();
			XM.o__dup101902(P_0, valueOrDefault, sKRect.Left + 18f, P_2, 13f, sKColor.WithAlpha((byte)(255f * P_7)));
			num4 = sKRect.Left + 28f;
		}
		vem.Color = sKColor.WithAlpha((byte)(255f * P_7));
		o__dup101595(P_0, P_3, num4, P_2 + 4f, SKTextAlign.Left, vAn, vem);
		P_0.Restore();
		o__dup101440(P_6, sKRect);
		return sKRect.Right;
	}

	private float o__dup101584(SKCanvas P_0, float P_1, float P_2, LucideIcon P_3, IslandHit P_4, float P_5, SKPoint? P_6, bool P_7 = false)
	{
		SKRect sKRect = SKRect.Create(P_1, P_2 - 12f, 24f, 24f);
		float num = o__dup101486(P_4, o__dup101484(P_6, sKRect));
		float num2 = v__dup101660(P_4, o__dup101485(P_4, P_6, sKRect));
		if (P_7)
		{
			ven.Color = veu.WithAlpha((byte)(255f * P_5));
			P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(8f)), ven);
		}
		else
		{
			v__dup101661(P_0, sKRect, 8f, num, P_5);
		}
		P_0.Save();
		float num3 = 1f - 0.15f * num2;
		P_0.Scale(num3, num3, sKRect.MidX, sKRect.MidY);
		XM.o__dup101902(P_0, P_3, sKRect.MidX, sKRect.MidY, 14f, (P_7 ? veS : veu).WithAlpha((byte)((P_7 ? 255f : (176f + 79f * num)) * P_5)));
		P_0.Restore();
		o__dup101440(P_4, sKRect);
		return sKRect.Left;
	}

	private void v__dup101688(SKCanvas P_0, SKRect P_1, XQ P_2, kj P_3, XF P_4, double P_5)
	{
		float num = P_2.b();
		float midX = P_1.MidX;
		float num2 = P_1.Bottom - P_1.Width / 2f - 4f;
		if (P_4.l().k())
		{
			o__dup101586(P_0, P_1, global::o.z.k(P_4.l().Q(P_4.C())), num);
			o__dup101552(P_0, midX, num2, 8f, P_4.l().E(P_4.C()), num, P_4.l().o() == TimerPhase.Break);
			return;
		}
		SKRect rect = new SKRect(midX - 1f, P_1.Top + P_1.Width + 6f, midX + 1f, num2 - 22f);
		if (P_3.k().W() && rect.Height > 8f)
		{
			ven.Color = veq.WithAlpha((byte)(51f * num));
			P_0.DrawRoundRect(new SKRoundRect(rect, 1f), ven);
			float num3 = (float)P_3.k().R(DateTimeOffset.Now);
			ven.Color = veu.WithAlpha((byte)(208f * num));
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height * num3), 1f), ven);
		}
		SKRect sKRect = new SKRect(midX - 21f, num2 - 18f, midX + 21f, num2 + 18f);
		P_0.Save();
		P_0.RotateDegrees((f() == IslandSide.Right) ? (-90f) : 90f, midX, num2);
		if (l__dup101802())
		{
			v__dup101654(P_0, sKRect, sKRect.Right - 10f, num, P_3, P_5);
		}
		else
		{
			o__dup101451(P_0, sKRect, sKRect.Right - 10f, num, P_3, P_5);
		}
		P_0.Restore();
	}

	private void o__dup101585(SKCanvas P_0, SKRect P_1, float P_2, LiveActivity P_3, XF P_4, double P_5)
	{
		float midX = P_1.MidX;
		float num = P_1.Top + P_1.Width / 2f;
		switch (P_3)
		{
		case LiveActivity.Call:
			o__dup101339(P_0, midX, num, 8f, P_4.t().R(), P_2);
			o__dup101440(IslandHit.MicToggle, SKRect.Create(P_1.Left, P_1.Top, P_1.Width, P_1.Width));
			o__dup101586(P_0, P_1, Wv.o(P_4.t().v()), P_2);
			break;
		case LiveActivity.Recording:
		{
			Qj qj = P_4.w();
			float num2 = (N__dup101798() ? 1f : (0.7f + 0.3f * (float)Math.Abs(Math.Sin(P_5 * Math.PI))));
			ven.Color = vaU.WithAlpha((byte)(255f * P_2 * num2));
			P_0.DrawCircle(midX, num, 5f, ven);
			double num3 = (qj.R() ? qj.E() : qj.Q());
			o__dup101586(P_0, P_1, Wv.o(TimeSpan.FromSeconds(Math.Max(0.0, P_5 - num3))), P_2);
			break;
		}
		case LiveActivity.Download:
			o__dup101338(P_0, midX, num, 8f, P_2);
			break;
		case LiveActivity.Export:
			R__dup101702(P_0, midX, num, 8f, P_2);
			break;
		case LiveActivity.Agent:
		{
			Ey ey = P_4.y().QUa;
			if ((object)ey != null)
			{
				o__dup101355(P_0, SKRect.Create(midX - 8f, num - 8f, 16f, 16f), ey, false, P_2, false, P_4.y().v(), true);
			}
			break;
		}
		default:
			if (P_4.l().k())
			{
				z z2 = P_4.l();
				o__dup101552(P_0, midX, num, 8f, z2.E(P_4.C()), P_2, z2.o() == TimerPhase.Break);
				o__dup101586(P_0, P_1, global::o.z.k(z2.Q(P_4.C())), P_2);
			}
			break;
		}
	}

	private void o__dup101586(SKCanvas P_0, SKRect P_1, string P_2, float P_3)
	{
		int num = P_2.LastIndexOf(':');
		string text;
		string text2;
		if (num <= 0)
		{
			text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			text2 = P_2;
		}
		else
		{
			string text3 = P_2.Substring(0, num);
			string text4 = P_2.Substring(num);
			text = text4;
			text2 = text3;
		}
		float num2 = P_1.MidY + 4f;
		vem.Color = veu.WithAlpha((byte)(255f * P_3));
		o__dup101595(P_0, text2, P_1.MidX, num2 - 2f, SKTextAlign.Center, vdR, vem);
		if (text.Length != 0)
		{
			vem.Color = o__dup101429(153, P_3);
			o__dup101595(P_0, text, P_1.MidX, num2 + 13f, SKTextAlign.Center, vdR, vem);
		}
	}

	private void E__dup101759(SKCanvas P_0, SKRect P_1, float P_2)
	{
		SKImage value = vwx.Value;
		if (value != null)
		{
			SKRect dest = SKRect.Create(P_1.MidX - 10f, P_1.Top + P_1.Width / 2f - 10f, 20f, 20f);
			P_0.DrawImage(value, dest, veb, o__dup101430(veu.WithAlpha((byte)(255f * P_2))));
		}
	}

	private void o__dup101587(SKCanvas P_0, SKRect P_1, float P_2, LucideIcon P_3, float P_4)
	{
		byte alpha = (byte)(255f * P_2);
		float midX = P_1.MidX;
		XM.o__dup101902(P_0, P_3, midX, P_1.Top + P_1.Width / 2f, 18f, veu.WithAlpha(alpha));
		SKRect rect = new SKRect(midX - 3f, P_1.Top + P_1.Width, midX + 3f, P_1.Bottom - P_1.Width / 2f + 2f);
		ven.Color = veq.WithAlpha((byte)(51f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(rect, 3f), ven);
		if (!(P_4 <= 0f))
		{
			ven.Color = t().WithAlpha(alpha);
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(rect.Left, rect.Bottom - rect.Height * Math.Clamp(P_4, 0f, 1f), rect.Right, rect.Bottom), 3f), ven);
		}
	}

	public void vl()
	{
		vAm?.Dispose();
		vAm = null;
		vx();
		vC();
		vM();
		M__dup101810(false);
		string text = vF();
		bool flag = vD();
		vAb = (flag ? o__dup101588(SKFontStyleWeight.SemiBold, vej.vM()) : o__dup101589(text, SKFontStyleWeight.SemiBold, vej.vM()));
		vAj = (flag ? o__dup101588(SKFontStyleWeight.Normal, vej.vD()) : o__dup101589(text, SKFontStyleWeight.Normal, vej.vD()));
		vAn = (flag ? o__dup101588(SKFontStyleWeight.Medium, vej.vF()) : o__dup101589(text, SKFontStyleWeight.Medium, vej.vF()));
		vAJ = (flag ? o__dup101588(SKFontStyleWeight.SemiBold, 26f) : o__dup101589(text, SKFontStyleWeight.SemiBold, 26f));
		vAz = Zm.o__dup100563().Q();
		if (vAz)
		{
			vAm = new SKShaper(vAb.Typeface);
		}
		SKFont sKFont;
		if (!vAz)
		{
			SKTypeface sKTypeface = BG.R(SKFontStyleWeight.Medium);
			if (sKTypeface != null)
			{
				sKFont = new SKFont(sKTypeface, vej.vF())
				{
					Subpixel = true,
					Edging = SKFontEdging.SubpixelAntialias
				};
				goto IL_0224;
			}
		}
		sKFont = vAn;
		goto IL_0224;
		IL_028e:
		SKFont sKFont2;
		vdQ = (SKFont)sKFont2;
		SKFont sKFont3;
		if (!vAz)
		{
			SKTypeface sKTypeface2 = BG.R(SKFontStyleWeight.Medium);
			if (sKTypeface2 != null)
			{
				sKFont3 = new SKFont(sKTypeface2, vej.vD())
				{
					Subpixel = true,
					Edging = SKFontEdging.SubpixelAntialias
				};
				goto IL_0301;
			}
		}
		sKFont3 = vAj;
		goto IL_0301;
		IL_0301:
		vdE = sKFont3;
		return;
		IL_0224:
		vdR = sKFont;
		if (!vAz)
		{
			SKTypeface sKTypeface3 = BG.R(SKFontStyleWeight.Medium);
			if (sKTypeface3 != null)
			{
				sKFont2 = new SKFont(sKTypeface3, 26f)
				{
					Subpixel = true,
					Edging = SKFontEdging.SubpixelAntialias
				};
				goto IL_028e;
			}
		}
		sKFont2 = vAJ;
		goto IL_028e;
	}

	private void vC()
	{
		foreach (SKShaper value in vdo.Values)
		{
			value.Dispose();
		}
		vdo.Clear();
		foreach (SKFont value2 in vAP.Values)
		{
			value2.Dispose();
		}
		vAP.Clear();
		vdX.Clear();
		vAL.Clear();
		van.Clear();
	}

	private void vM()
	{
		if (vAb != null)
		{
			if (vdR != vAn)
			{
				vdR.Dispose();
			}
			if (vdQ != vAJ)
			{
				vdQ.Dispose();
			}
			if (vdE != vAj)
			{
				vdE.Dispose();
			}
			vAb.Dispose();
			vAj.Dispose();
			vAn.Dispose();
			vAJ.Dispose();
		}
	}

	private static bool vD()
	{
		return BG.v(SKFontStyleWeight.Normal) != null;
	}

	private static SKFont o__dup101588(SKFontStyleWeight P_0, float P_1)
	{
		return new SKFont(BG.o(P_0) ?? BG.o(SKFontStyleWeight.Normal), P_1)
		{
			Subpixel = true,
			Edging = SKFontEdging.SubpixelAntialias
		};
	}

	private static string vF()
	{
		string text = o__dup101590(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sO(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr());
		int num = Zm.v__dup100568();
		if (num == 65)
		{
			return text;
		}
		using SKFontManager sKFontManager = SKFontManager.Default;
		using SKTypeface sKTypeface = SKTypeface.FromFamilyName(text);
		if (sKTypeface != null && sKTypeface.ContainsGlyph(num))
		{
			return text;
		}
		using SKTypeface sKTypeface2 = sKFontManager.MatchCharacter(text, SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright, null, num);
		return sKTypeface2?.FamilyName ?? text;
	}

	private static SKFont o__dup101589(string P_0, SKFontStyleWeight P_1, float P_2)
	{
		return new SKFont(SKTypeface.FromFamilyName(P_0, P_1, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright), P_2)
		{
			Subpixel = true,
			Edging = SKFontEdging.SubpixelAntialias
		};
	}

	private static string o__dup101590(params string[] candidates)
	{
		using SKFontManager sKFontManager = SKFontManager.Default;
		foreach (string text in candidates)
		{
			using SKTypeface sKTypeface = sKFontManager.MatchFamily(text);
			if (sKTypeface != null && string.Equals(sKTypeface.FamilyName, text, StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
		}
		return candidates[^1];
	}

	private bool o__dup101591(string P_0, SKFont P_1)
	{
		if (vdv.TryGetValue((P_0, P_1.Typeface), out var value))
		{
			return value;
		}
		value = true;
		foreach (Rune item in P_0.EnumerateRunes())
		{
			if (item.Value > 127 && !P_1.Typeface.ContainsGlyph(item.Value) && !XO.o__dup101969(item))
			{
				value = false;
				break;
			}
		}
		if (vdv.Count > 2000)
		{
			vdv.Clear();
		}
		vdv[(P_0, P_1.Typeface)] = value;
		return value;
	}

	private SKFont? o__dup101592(int P_0, SKFont P_1)
	{
		string familyName = P_1.Typeface.FamilyName;
		int fontWeight = P_1.Typeface.FontWeight;
		if (!vAG.TryGetValue((P_0, familyName, fontWeight), out SKTypeface value))
		{
			using SKFontManager sKFontManager = SKFontManager.Default;
			SKTypeface sKTypeface = sKFontManager.MatchCharacter(familyName, (SKFontStyleWeight)fontWeight, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright, null, P_0);
			value = ((sKTypeface != null && sKTypeface.ContainsGlyph(P_0)) ? sKTypeface : null);
			if (vAG.Count > 2000)
			{
				vAG.Clear();
			}
			vAG[(P_0, familyName, fontWeight)] = value;
		}
		if (value == null)
		{
			return null;
		}
		(string, int, float) key = (value.FamilyName, value.FontWeight, P_1.Size);
		if (!vAP.TryGetValue(key, out SKFont value2))
		{
			value2 = new SKFont(value, P_1.Size)
			{
				Subpixel = true,
				Edging = SKFontEdging.Antialias
			};
			vAP[key] = value2;
		}
		return value2;
	}

	private SKShaper o__dup101593(SKTypeface P_0)
	{
		if (!vdo.TryGetValue(P_0, out SKShaper value))
		{
			value = new SKShaper(P_0);
			vdo[P_0] = value;
		}
		return value;
	}

	private static void o__dup101594(SKTextBlobBuilder P_0, SKShaper.Result P_1, SKFont P_2, float P_3)
	{
		if (P_1.Codepoints.Length != 0)
		{
			SKPositionedRunBuffer sKPositionedRunBuffer = P_0.AllocatePositionedRun(P_2, P_1.Codepoints.Length);
			Span<ushort> glyphs = sKPositionedRunBuffer.Glyphs;
			Span<SKPoint> positions = sKPositionedRunBuffer.Positions;
			for (int num = 0; num < P_1.Codepoints.Length; num++)
			{
				glyphs[num] = (ushort)P_1.Codepoints[num];
				positions[num] = new SKPoint(P_3 + P_1.Points[num].X, P_1.Points[num].Y);
			}
		}
	}

	private k v__dup101689(string P_0, SKFont P_1)
	{
		if (vdk.TryGetValue((P_0, P_1), out var value))
		{
			return value;
		}
		k k2 = R__dup101724(P_0, P_1);
		if (vdk.Count >= 768)
		{
			vx();
		}
		vdk[(P_0, P_1)] = k2;
		return k2;
	}

	private k R__dup101724(string P_0, SKFont P_1)
	{
		if (vh.o(P_0) || !o__dup101591(P_0, P_1))
		{
			var (sKTextBlob, num) = XO.o__dup101967(P_0, P_1, o__dup101592, o__dup101593);
			return new k(sKTextBlob, num);
		}
		if (!vAz || vAm == null)
		{
			return new k(SKTextBlob.Create(P_0, P_1), P_1.MeasureText(P_0));
		}
		SKShaper.Result result = vAm.Shape(P_0, P_1);
		using SKTextBlobBuilder sKTextBlobBuilder = new SKTextBlobBuilder();
		o__dup101594(sKTextBlobBuilder, result, P_1, 0f);
		return new k(sKTextBlobBuilder.Build(), result.Width);
	}

	private void vx()
	{
		foreach (k value in vdk.Values)
		{
			value.o()?.Dispose();
		}
		vdk.Clear();
	}

	private void o__dup101595(SKCanvas P_0, string P_1, float P_2, float P_3, SKTextAlign P_4, SKFont P_5, SKPaint P_6)
	{
		if (!string.IsNullOrEmpty(P_1))
		{
			k k2 = v__dup101689(P_1, P_5);
			if (k2.o() != null)
			{
				float num = P_4 switch
				{
					SKTextAlign.Center => P_2 - k2.v() / 2f, 
					SKTextAlign.Right => P_2 - k2.v(), 
					_ => P_2, 
				};
				P_0.DrawText(k2.o(), num, P_3, P_6);
			}
		}
	}

	private float o__dup101596(SKFont P_0, string P_1)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return 0f;
		}
		if (vdk.TryGetValue((P_1, P_0), out var value))
		{
			return value.v();
		}
		if (vh.o(P_1) || !o__dup101591(P_1, P_0))
		{
			return XO.v(P_1, P_0, o__dup101592, o__dup101593);
		}
		if (!vAz || vAm == null)
		{
			return P_0.MeasureText(P_1);
		}
		return vAm.Shape(P_1, P_0).Width;
	}

	private string v__dup101690(string P_0, SKFont P_1, float P_2)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return P_0;
		}
		(string, SKFont, int) key = (P_0, P_1, (int)MathF.Round(P_2 * 4f));
		if (vdX.TryGetValue(key, out string value))
		{
			return value;
		}
		value = R__dup101725(P_0, P_1, P_2);
		if (vdX.Count > 512)
		{
			vdX.Clear();
		}
		vdX[key] = value;
		return value;
	}

	private string R__dup101725(string P_0, SKFont P_1, float P_2)
	{
		if (P_0.Length > 240)
		{
			P_0 = P_0.Substring(0, 240);
		}
		else if (o__dup101596(P_1, P_0) <= P_2)
		{
			return P_0;
		}
		float num = o__dup101596(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E());
		int num2 = 0;
		int num3 = P_0.Length + 1;
		while (num3 - num2 > 1)
		{
			int num4 = (num2 + num3) / 2;
			if (o__dup101596(P_1, P_0.Substring(0, num4)) + num <= P_2)
			{
				num2 = num4;
			}
			else
			{
				num3 = num4;
			}
		}
		int num5 = num2;
		if (num5 > 0 && char.IsHighSurrogate(P_0[num5 - 1]))
		{
			num5--;
		}
		if (num5 > 0)
		{
			return P_0.Substring(0, num5).TrimEnd() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E();
		}
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E();
	}

	private void F__dup101817(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		float num = P_1.Bottom - 12f - vej.vR() / 2f + 4f;
		float num2 = P_1.Left + 16f;
		float num3 = P_1.Right - 16f;
		if (P_3.f().Count == 0)
		{
			vem.Color = o__dup101429(128, P_2);
			o__dup101595(P_0, (P_3.A().Length > 0) ? P_3.A() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qj()), (num2 + num3) / 2f, num, SKTextAlign.Center, vAn, vem);
			return;
		}
		List<(vC, string, string, float)> list = new List<(vC, string, string, float)>();
		float num4 = 0f;
		foreach (vC item in P_3.f())
		{
			string text = global::v.vM.o__dup423(item.R());
			string text2 = ((item.Q() >= 0.0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Js()) + Math.Abs(item.Q()).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX(), CultureInfo.InvariantCulture) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od();
			float num5 = o__dup101596(vAn, item.v()) + 5f + o__dup101596(vdR, text) + 5f + o__dup101596(vdR, text2);
			list.Add((item, text, text2, num5));
			num4 += num5 + 18f;
		}
		num4 -= 18f;
		float num6 = num3 - num2;
		if (num4 <= num6 || N__dup101798())
		{
			float num7 = (num2 + num3) / 2f - MathF.Min(num4, num6) / 2f;
			{
				foreach (var item2 in list)
				{
					if (num7 + item2.Item4 > num3 + 0.5f)
					{
						break;
					}
					num7 = o__dup101597(P_0, item2.Item1, item2.Item2, item2.Item3, num7, num, P_2) + 18f;
				}
				return;
			}
		}
		float num8 = num4 + 36f;
		vdy = (vdy + vwB * 24f) % num8;
		Y();
		SKRect sKRect = new SKRect(num2, num - 14f, num3, num + 6f);
		P_0.Save();
		P_0.ClipRect(sKRect);
		P_0.SaveLayer(sKRect, null);
		for (int num9 = 0; num9 < 2; num9++)
		{
			float num10 = num2 - vdy + (float)num9 * num8;
			foreach (var item3 in list)
			{
				if (num10 > num3)
				{
					break;
				}
				if (num10 + item3.Item4 >= num2)
				{
					o__dup101597(P_0, item3.Item1, item3.Item2, item3.Item3, num10, num, P_2);
				}
				num10 += item3.Item4 + 18f;
			}
		}
		using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(num2, 0f), new SKPoint(num3, 0f), new SKColor[4]
		{
			SKColors.Transparent,
			SKColors.Black,
			SKColors.Black,
			SKColors.Transparent
		}, new float[4] { 0f, 0.08f, 0.92f, 1f }, SKShaderTileMode.Clamp))
		{
			using SKPaint paint = new SKPaint
			{
				Shader = shader,
				BlendMode = SKBlendMode.DstIn
			};
			P_0.DrawRect(sKRect, paint);
		}
		P_0.Restore();
		P_0.Restore();
	}

	private float o__dup101597(SKCanvas P_0, vC P_1, string P_2, string P_3, float P_4, float P_5, float P_6)
	{
		vem.Color = o__dup101429(153, P_6);
		o__dup101595(P_0, P_1.v(), P_4, P_5, SKTextAlign.Left, vAn, vem);
		P_4 += o__dup101596(vAn, P_1.v()) + 5f;
		vem.Color = veu.WithAlpha((byte)(230f * P_6));
		o__dup101595(P_0, P_2, P_4, P_5, SKTextAlign.Left, vdR, vem);
		P_4 += o__dup101596(vdR, P_2) + 5f;
		vem.Color = ((P_1.Q() >= 0.0) ? vdZ : vdN).WithAlpha((byte)(224f * P_6));
		o__dup101595(P_0, P_3, P_4, P_5, SKTextAlign.Left, vdR, vem);
		return P_4 + o__dup101596(vdR, P_3);
	}

	private void x__dup101820(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		IReadOnlyList<QP> readOnlyList = P_3.d();
		if (readOnlyList.Count == 0)
		{
			XM.o__dup101902(P_0, LucideIcon.Gauge, sKRect.MidX, sKRect.MidY - 26f, 22f, veu.WithAlpha((byte)(128f * P_2)));
			vem.Color = veu.WithAlpha((byte)(216f * P_2));
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JL()), sKRect.MidX, sKRect.MidY + 4f, SKTextAlign.Center, vAj, vem);
			vem.Color = o__dup101429(128, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jy()), sKRect.MidX, sKRect.MidY + 20f, SKTextAlign.Center, vAn, vem);
			return;
		}
		int num = Math.Clamp((readOnlyList.Count + 1) / 2, 1, 4);
		float num2 = (sKRect.Width - 8f) / 2f;
		float num3 = (sKRect.Height - 8f * (float)(num - 1)) / (float)num;
		for (int num4 = 0; num4 < readOnlyList.Count && num4 < num * 2; num4++)
		{
			SKRect sKRect2 = SKRect.Create(sKRect.Left + (float)(num4 % 2) * (num2 + 8f), sKRect.Top + (float)(num4 / 2) * (num3 + 8f), num2, num3);
			o__dup101598(P_0, sKRect2, readOnlyList[num4], P_2);
		}
	}

	private void o__dup101598(SKCanvas P_0, SKRect P_1, QP P_2, float P_3)
	{
		byte alpha = (byte)(255f * P_3);
		SKColor sKColor = P_2.k() switch
		{
			TileState.Good => vdl, 
			TileState.Warn => vdC, 
			TileState.Bad => vdM, 
			_ => t(), 
		};
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(16f));
		ven.Color = SKColors.White.WithAlpha((byte)(18f * P_3));
		P_0.DrawRoundRect(rect, ven);
		P_0.Save();
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		using (SKShader shader = SKShader.CreateRadialGradient(new SKPoint(P_1.Right, P_1.Top), P_1.Width * 0.9f, new SKColor[2]
		{
			sKColor.WithAlpha((byte)((float)((P_2.k() == TileState.Neutral) ? 34 : 64) * P_3)),
			sKColor.WithAlpha(0)
		}, SKShaderTileMode.Clamp))
		{
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawRect(P_1, ven);
			ven.Shader = null;
		}
		P_0.Restore();
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		bool flag = P_1.Height >= 52f;
		float num3 = P_1.Top + (flag ? 20f : (P_1.Height / 2f + 4f));
		float num4 = num;
		TileState tileState = P_2.k();
		if ((tileState == TileState.Good || tileState == TileState.Bad) ? true : false)
		{
			using (SKMaskFilter maskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3f))
			{
				using SKPaint paint = new SKPaint
				{
					IsAntialias = true,
					Color = sKColor.WithAlpha((byte)(160f * P_3)),
					MaskFilter = maskFilter
				};
				P_0.DrawCircle(num + 3.5f, num3 - 4f, 4f, paint);
			}
			ven.Color = sKColor.WithAlpha(alpha);
			P_0.DrawCircle(num + 3.5f, num3 - 4f, 3.5f, ven);
			num4 += 12f;
		}
		bool flag2 = P_2.Q().Length > 0;
		if (flag2)
		{
			bool flag3 = char.IsDigit(P_2.Q()[0]);
			if (!flag3)
			{
				bool flag4;
				switch (P_2.Q()[0])
				{
				case '$':
				case '+':
				case '-':
				case '.':
				case '£':
				case '€':
					flag4 = true;
					break;
				default:
					flag4 = false;
					break;
				}
				flag3 = flag4;
			}
			flag2 = flag3;
		}
		bool flag5 = flag2;
		SKFont sKFont;
		if (flag5)
		{
			sKFont = (flag ? vdE : vdR);
		}
		else
		{
			sKFont = (flag ? vAj : vAn);
		}
		SKColor sKColor2;
		if (flag5)
		{
			sKColor2 = veu;
		}
		else
		{
			sKColor2 = ((sKColor == t()) ? veu : sKColor);
		}
		float num5 = o__dup101599(P_0, P_2, num2, num3, sKFont, sKColor2, P_3);
		vem.Color = veu.WithAlpha((byte)(230f * P_3));
		o__dup101595(P_0, v__dup101690(P_2.R(), vAn, num2 - num5 - 8f - num4), num4, num3, SKTextAlign.Left, vAn, vem);
		if (flag && P_2.E().Length > 0)
		{
			vem.Color = o__dup101429(128, P_3);
			o__dup101595(P_0, v__dup101690(P_2.E(), vAn, num2 - num), num, num3 + 17f, SKTextAlign.Left, vAn, vem);
		}
		float? num6 = P_2.W();
		if (!num6.HasValue)
		{
			return;
		}
		float valueOrDefault = num6.GetValueOrDefault();
		SKRect rect2 = SKRect.Create(num, P_1.Bottom - 12f, num2 - num, 5f);
		ven.Color = SKColors.White.WithAlpha((byte)(20f * P_3));
		P_0.DrawRoundRect(new SKRoundRect(rect2, 2.5f), ven);
		SKRect rect3 = SKRect.Create(rect2.Left, rect2.Top, rect2.Width * Math.Clamp(valueOrDefault, 0f, 1f), rect2.Height);
		if (!(rect3.Width > 0.5f))
		{
			return;
		}
		bool flag6 = valueOrDefault < 0.999f && !N__dup101798();
		float num7 = (flag6 ? ((float)(vtQ * 0.6 % 1.0)) : (-1f));
		using SKShader shader2 = SKShader.CreateLinearGradient(new SKPoint(rect3.Left, 0f), new SKPoint(rect3.Right, 0f), (!flag6) ? new SKColor[2] { sKColor, sKColor } : new SKColor[5]
		{
			sKColor,
			sKColor,
			v__dup101679(sKColor, SKColors.White, 0.45f),
			sKColor,
			sKColor
		}, (!flag6) ? null : new float[5]
		{
			0f,
			Math.Max(0f, num7 - 0.15f),
			num7,
			Math.Min(1f, num7 + 0.15f),
			1f
		}, SKShaderTileMode.Clamp);
		ven.Color = SKColors.White.WithAlpha(alpha);
		ven.Shader = shader2;
		P_0.DrawRoundRect(new SKRoundRect(rect3, 2.5f), ven);
		ven.Shader = null;
		if (flag6)
		{
			Y();
		}
	}

	private float o__dup101599(SKCanvas P_0, QP P_1, float P_2, float P_3, SKFont P_4, SKColor P_5, float P_6)
	{
		if (!vdD.TryGetValue(P_1.v(), out (string, string, double) value))
		{
			value = (P_1.Q(), P_1.Q(), double.NegativeInfinity);
		}
		if (value.Item2 != P_1.Q())
		{
			value = (value.Item2, P_1.Q(), N__dup101798() ? double.NegativeInfinity : vtQ);
		}
		vdD[P_1.v()] = value;
		if (vdD.Count > 64)
		{
			vdD.Clear();
		}
		float num = (float)((vtQ - value.Item3) / 0.3499999940395355);
		float result = o__dup101596(P_4, P_1.Q());
		if (num >= 0f && num < 1f)
		{
			F__dup101816(true);
			float num2 = 1f - (1f - num) * (1f - num);
			float num3 = P_4.Size * 1.1f;
			P_0.Save();
			P_0.ClipRect(new SKRect(P_2 - MathF.Max(result, o__dup101596(P_4, value.Item1)) - 2f, P_3 - P_4.Size - 2f, P_2 + 2f, P_3 + 5f));
			vem.Color = P_5.WithAlpha((byte)(255f * (1f - num2) * P_6));
			o__dup101595(P_0, value.Item1, P_2, P_3 - num3 * num2, SKTextAlign.Right, P_4, vem);
			vem.Color = P_5.WithAlpha((byte)(255f * num2 * P_6));
			o__dup101595(P_0, P_1.Q(), P_2, P_3 + num3 * (1f - num2), SKTextAlign.Right, P_4, vem);
			P_0.Restore();
			return result;
		}
		vem.Color = P_5.WithAlpha((byte)(255f * P_6));
		o__dup101595(P_0, P_1.Q(), P_2, P_3, SKTextAlign.Right, P_4, vem);
		return result;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vp()
	{
		return vde;
	}

	[SpecialName]
	[CompilerGenerated]
	public void X__dup101792(string P_0)
	{
		vde = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vg()
	{
		return vdt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void g__dup101825(bool P_0)
	{
		vdt = P_0;
	}

	private void W__dup101769(SKCanvas P_0, SKRect P_1, float P_2)
	{
		byte alpha = (byte)(255f * P_2);
		SKRect dest = SKRect.Create(P_1.Left + 18f, P_1.Top + 18f, 36f, 36f);
		SKImage value = vwx.Value;
		if (value != null)
		{
			P_0.DrawImage(value, dest, veb, o__dup101430(veu.WithAlpha(alpha)));
		}
		float num = dest.Right + 12f;
		float num2 = P_1.Right - 18f;
		vem.Color = veu.WithAlpha(alpha);
		string text = (vg() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JT()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jr()));
		string text2 = (vg() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ji()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jq()));
		o__dup101595(P_0, v__dup101690(text, vAb, num2 - num), num, P_1.Top + 34f, SKTextAlign.Left, vAb, vem);
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, v__dup101690(text2, vAj, num2 - num), num, P_1.Top + 54f, SKTextAlign.Left, vAj, vem);
		string text3;
		if (vg())
		{
			text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jn());
		}
		else
		{
			text3 = ((vp().Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jj(), vp()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jb()));
		}
		string text4 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JJ());
		float num3 = num2 - num - 8f;
		float num4 = o__dup101596(vAj, text3) + 28f;
		float num5 = o__dup101596(vAj, text4) + 28f;
		if (num4 + num5 > num3)
		{
			num4 = (num5 = num3 / 2f);
		}
		float num6 = P_1.Bottom - 18f - 26f;
		SKRect sKRect = SKRect.Create(num, num6, num4, 26f);
		SKRect sKRect2 = SKRect.Create(sKRect.Right + 8f, num6, num5, 26f);
		o__dup101600(P_0, sKRect, text3, IslandHit.TrialBuy, true, P_2);
		o__dup101600(P_0, sKRect2, text4, IslandHit.TrialShelf, false, P_2);
	}

	private void k__dup101778(SKCanvas P_0, SKRect P_1, float P_2)
	{
		SKRect dest = SKRect.Create(P_1.Left + 12f, P_1.MidY - 10f, 20f, 20f);
		SKImage value = vwx.Value;
		if (value != null)
		{
			P_0.DrawImage(value, dest, veb, o__dup101430(veu.WithAlpha((byte)(255f * P_2))));
		}
		float num = dest.Right + 8f;
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		string text = (vg() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jz()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jm()));
		o__dup101595(P_0, v__dup101690(text, vAj, P_1.Right - 14f - num), num, P_1.MidY + 5f, SKTextAlign.Left, vAj, vem);
	}

	private void o__dup101600(SKCanvas P_0, SKRect P_1, string P_2, IslandHit P_3, bool P_4, float P_5)
	{
		ven.Color = (P_4 ? t() : vAM).WithAlpha((byte)((float)(P_4 ? 255 : 46) * P_5));
		P_0.DrawRoundRect(new SKRoundRect(P_1, k__dup101774(P_1.Height / 2f)), ven);
		vem.Color = (P_4 ? p__dup101821().B() : veu).WithAlpha((byte)((float)(P_4 ? 255 : 230) * P_5));
		o__dup101595(P_0, v__dup101690(P_2, vAj, P_1.Width - 14f), P_1.MidX, P_1.MidY + 4.5f, SKTextAlign.Center, vAj, vem);
		o__dup101440(P_3, P_1);
	}

	internal XE va()
	{
		XE xE = new XE(vej);
		xE.o__dup101432(p__dup101821());
		xE.Q__dup101730(Z__dup101793());
		xE.E__dup101749(N__dup101798());
		xE.W__dup101764(l__dup101802());
		xE.k__dup101773(C__dup101806());
		xE.B__dup101782(M__dup101809());
		xE.X__dup101789(D__dup101812());
		xE.o__dup101435(f());
		xE.R__dup101703(w());
		xE.E__dup101754(G());
		xE.p__dup101822(z());
		xE.o__dup101335(o__dup101334());
		return xE;
	}

	private void p__dup101823(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		SKRect sKRect = new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f);
		Xe xe = P_3.X();
		SKPoint? sKPoint = y();
		float num = (sKRect.Width - 12f) / 3f;
		int num2 = Math.Max(1, (int)((sKRect.Height - 28f + 6f) / 52f));
		int num3 = Math.Min(xe.o().Count, num2 * 3);
		for (int num4 = 0; num4 < num3; num4++)
		{
			SKRect sKRect2 = SKRect.Create(sKRect.Left + (float)(num4 % 3) * (num + 6f), sKRect.Top + (float)(num4 / 3) * 52f, num, 46f);
			Bm bm = xe.o()[num4];
			bool flag = xe.Q() && xe.v() == bm.v().v();
			o__dup101602(P_0, sKRect2, bm, num4, flag, flag && xe.Q(), P_2, sKPoint);
		}
		string text;
		if (xe.R())
		{
			text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mo());
		}
		else
		{
			text = (xe.Q() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JP()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JG()));
		}
		float num5 = P_1.Bottom - 20f;
		float num6 = sKRect.Left;
		if (xe.Q())
		{
			num6 = o__dup101583(P_0, num6, num5, xe.R() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mR()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mv()), null, false, IslandHit.WebHide, P_2, sKPoint) + 6f;
			num6 = o__dup101583(P_0, num6, num5, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Th()), null, false, IslandHit.WebStop, P_2, sKPoint) + 10f;
		}
		vem.Color = o__dup101429(128, P_2);
		o__dup101595(P_0, v__dup101690(text, vAn, sKRect.Right - num6), num6, num5 + 4f, SKTextAlign.Left, vAn, vem);
	}

	private SKColor o__dup101601(Bm P_0)
	{
		string text = P_0.v().v();
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lh()) && !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LH()))
		{
			if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lu())
			{
				return vdf;
			}
			return o__dup101509(P_0.QHY, new SKColor(142, 155, 174));
		}
		return vdw;
	}

	private void o__dup101602(SKCanvas P_0, SKRect P_1, Bm P_2, int P_3, bool P_4, bool P_5, float P_6, SKPoint? P_7)
	{
		byte alpha = (byte)(255f * P_6);
		float num = o__dup101486(IslandHit.WebTile, o__dup101484(P_7, P_1), P_3);
		SKRoundRect rect = new SKRoundRect(P_1, k__dup101774(14f));
		if (P_2.v().v() == Bn.vDU.v())
		{
			using (SKPathEffect pathEffect = SKPathEffect.CreateDash(new float[2] { 4f, 4f }, 0f))
			{
				vez.StrokeWidth = 1.2f;
				vez.PathEffect = pathEffect;
				vez.Color = veu.WithAlpha((byte)((51f + 48f * num) * P_6));
				P_0.DrawRoundRect(rect, vez);
				vez.PathEffect = null;
				string text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ls());
				float num2 = o__dup101596(vAn, text) + 20f;
				XM.o__dup101902(P_0, LucideIcon.Plus, P_1.MidX - num2 / 2f + 6f, P_1.MidY, 14f, veu.WithAlpha((byte)((144f + 80f * num) * P_6)));
				vem.Color = veu.WithAlpha((byte)((176f + 64f * num) * P_6));
				o__dup101595(P_0, text, P_1.MidX - num2 / 2f + 20f, P_1.MidY + 4f, SKTextAlign.Left, vAn, vem);
				o__dup101440(IslandHit.WebTile, P_1, P_3);
				return;
			}
		}
		SKColor sKColor = o__dup101601(P_2);
		ven.Color = SKColors.White.WithAlpha((byte)(16f * P_6));
		P_0.DrawRoundRect(rect, ven);
		P_0.Save();
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		using (SKShader shader = SKShader.CreateRadialGradient(new SKPoint(P_1.Left + 20f, P_1.MidY), P_1.Width * 0.8f, new SKColor[2]
		{
			sKColor.WithAlpha((byte)((64f + 48f * num) * P_6)),
			sKColor.WithAlpha(0)
		}, SKShaderTileMode.Clamp))
		{
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawRect(P_1, ven);
			ven.Shader = null;
		}
		P_0.Restore();
		if (P_4)
		{
			vez.StrokeWidth = 1.5f;
			vez.Color = sKColor.WithAlpha((byte)(224f * P_6));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.75f, -0.75f), k__dup101774(13.25f)), vez);
		}
		o__dup101440(IslandHit.WebTile, P_1, P_3);
		SKRect sKRect = SKRect.Create(P_1.Left + 10f, P_1.MidY - 15f, 30f, 30f);
		SKImage sKImage = P_2.QHY;
		if (sKImage != null && Math.Min(sKImage.Width, sKImage.Height) >= 48)
		{
			P_0.Save();
			P_0.ClipRoundRect(new SKRoundRect(sKRect, k__dup101774(9f)), SKClipOperation.Intersect, antialias: true);
			ven.Color = SKColors.White.WithAlpha(alpha);
			P_0.DrawRect(sKRect, ven);
			P_0.DrawImage(sKImage, o__dup101449(sKImage, sKRect), veb, o__dup101430(SKColors.White.WithAlpha(alpha)));
			P_0.Restore();
			vez.StrokeWidth = 1f;
			vez.Color = SKColors.White.WithAlpha((byte)(34f * P_6));
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(sKRect, -0.5f, -0.5f), k__dup101774(8.5f)), vez);
		}
		else
		{
			ven.Color = p__dup101821().R().WithAlpha((byte)(176f * P_6));
			P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(9f)), ven);
			SKRect sKRect2 = SKRect.Inflate(sKRect, -5f, -5f);
			SKImage sKImage2 = P_2.QHY;
			if (sKImage2 != null)
			{
				P_0.Save();
				P_0.ClipRoundRect(new SKRoundRect(sKRect2, 5f), SKClipOperation.Intersect, antialias: true);
				P_0.DrawImage(sKImage2, o__dup101449(sKImage2, sKRect2), veb, o__dup101430(SKColors.White.WithAlpha(alpha)));
				P_0.Restore();
			}
			else
			{
				v__dup101691(P_0, sKRect2, P_2.v().v(), P_6);
			}
		}
		float num3 = sKRect.Right + 8f;
		bool flag = o__dup101484(P_7, P_1);
		float num4 = P_1.Right - ((P_2.Q() && (flag || num > 0.02f)) ? 22f : 8f);
		vem.Color = veu.WithAlpha((byte)(240f * P_6));
		o__dup101595(P_0, v__dup101690(P_2.v().R(), vAn, num4 - num3), num3, P_1.MidY - 1f, SKTextAlign.Left, vAn, vem);
		string text2 = (P_5 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mQ()) : Z__dup101797(P_2.v().Q()));
		float num5 = num3;
		if (P_5)
		{
			for (int num6 = 0; num6 < 3; num6++)
			{
				float num7 = (N__dup101798() ? 5f : (2.5f + 5.5f * (0.5f + 0.5f * MathF.Sin((float)vtQ * 7f + (float)num6 * 1.9f))));
				ven.Color = sKColor.WithAlpha(alpha);
				P_0.DrawRect(SKRect.Create(num5 + (float)num6 * 3.2f, P_1.MidY + 11f - num7, 2f, num7), ven);
			}
			num5 += 13f;
			Y();
		}
		vem.Color = (P_5 ? sKColor : veu).WithAlpha((byte)((float)(P_5 ? 255 : 115) * P_6));
		o__dup101595(P_0, v__dup101690(text2, vAn, num4 - num5), num5, P_1.MidY + 12f, SKTextAlign.Left, vAn, vem);
		if (P_2.Q() && (flag || num > 0.02f))
		{
			SKRect rect2 = SKRect.Create(P_1.Right - 22f, P_1.Top + 4f, 18f, 18f);
			Q__dup101744(P_0, rect2.MidX, rect2.MidY, 2.6f, veu.WithAlpha((byte)(176f * MathF.Max(num, 0.4f) * P_6)));
			if (flag)
			{
				o__dup101440(IslandHit.WebUnpin, SKRect.Inflate(rect2, 2f, 2f), P_3);
			}
		}
	}

	private static string Z__dup101797(string P_0)
	{
		if (!Uri.TryCreate(P_0, UriKind.Absolute, out Uri result))
		{
			return P_0;
		}
		if (!result.Host.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ip(), StringComparison.OrdinalIgnoreCase))
		{
			return result.Host;
		}
		return result.Host.Substring(4);
	}

	private void v__dup101691(SKCanvas P_0, SKRect P_1, string P_2, float P_3)
	{
		byte alpha = (byte)(255f * P_3);
		float num = MathF.Min(P_1.Width, P_1.Height);
		SKRect sKRect = SKRect.Create(P_1.MidX - num / 2f, P_1.MidY - num / 2f, num, num);
		if (!(P_2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lh()))
		{
			if (!(P_2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LH()))
			{
				if (P_2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lu())
				{
					o__dup101604(P_0, vdd.Value, sKRect, vdf.WithAlpha(alpha));
				}
				else
				{
					XM.o__dup101902(P_0, LucideIcon.Globe, P_1.MidX, P_1.MidY, 18f, veu.WithAlpha((byte)(192f * P_3)));
				}
			}
			else
			{
				ven.Color = veu.WithAlpha(alpha);
				P_0.DrawCircle(sKRect.MidX, sKRect.MidY, num * 7.3f / 24f, ven);
				o__dup101604(P_0, vdH.Value, sKRect, vdw.WithAlpha(alpha));
			}
		}
		else
		{
			ven.Color = veu.WithAlpha(alpha);
			P_0.DrawRect(o__dup101603(sKRect, 8.5f, 7.5f, 8f, 9f), ven);
			o__dup101604(P_0, vdO.Value, sKRect, vdw.WithAlpha(alpha));
		}
	}

	private static SKRect o__dup101603(SKRect P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = P_0.Width / 24f;
		return SKRect.Create(P_0.Left + P_1 * num, P_0.Top + P_2 * num, P_3 * num, P_4 * num);
	}

	private void o__dup101604(SKCanvas P_0, SKPath P_1, SKRect P_2, SKColor P_3)
	{
		ven.Color = P_3;
		P_0.Save();
		P_0.Translate(P_2.Left, P_2.Top);
		P_0.Scale(P_2.Width / 24f);
		P_0.DrawPath(P_1, ven);
		P_0.Restore();
	}

	private static SKPath N__dup101801(string P_0)
	{
		SKPath sKPath = SKPath.ParseSvgPathData(P_0) ?? new SKPath();
		sKPath.FillType = SKPathFillType.EvenOdd;
		return sKPath;
	}

	private void Q__dup101746(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, DateTimeOffset P_4)
	{
		if (P_3.x().v())
		{
			o__dup101565(P_0, P_1, new SKRect(P_1.Left + 16f, P_1.Top + 28f, P_1.Right - 16f, P_1.Bottom - 12f), P_2, P_3.x());
			return;
		}
		float num = ((P_3.f().Count > 0 || P_3.A().Length > 0) ? vej.vR() : 0f);
		float num2 = (vej.S() - 12f - 28f - 8f) / 2f;
		vd vd2 = vO.o(P_3.g(), P_1.Left + 16f, P_1.Top + 28f, P_1.Width - 32f, num2, 8f, 42f);
		SKPoint? sKPoint = y();
		if (vtQ - vdT > 0.5)
		{
			vdr = vtQ;
		}
		vdT = vtQ;
		foreach (vA item in vd2.v())
		{
			SKRect sKRect = SKRect.Create(item.v().o(), item.v().v(), item.v().R(), item.v().Q());
			float num3 = o__dup101486(IslandHit.WidgetSettings, o__dup101484(sKPoint, sKRect), (int)item.o());
			ven.Color = vAC.WithAlpha((byte)((20f + 10f * num3) * P_2));
			P_0.DrawRoundRect(new SKRoundRect(sKRect, k__dup101774(16f)), ven);
			o__dup101440(IslandHit.WidgetSettings, sKRect, (int)item.o());
			o__dup101519(P_0, item.o(), sKRect, P_2, P_3, P_4, sKPoint);
		}
		o__dup101564(P_0, vd2.R(), vd2.Q(), P_2, P_3.x());
		if (num > 0f)
		{
			F__dup101817(P_0, P_1, P_2, P_3);
		}
		o__dup101609(P_0, P_2);
	}

	private void E__dup101760(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, DateTimeOffset P_4)
	{
		byte alpha = (byte)(255f * P_2);
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		string text = P_4.Day.ToString();
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, text, num, P_1.Top + 31f, SKTextAlign.Left, vAJ, vem);
		float num3 = num + o__dup101596(vAJ, text) + 6f;
		vem.Color = t().WithAlpha(alpha);
		o__dup101595(P_0, P_4.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jH()).ToUpperInvariant(), num3, P_1.Top + 19f, SKTextAlign.Left, vAn, vem);
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, P_4.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jc()).ToUpperInvariant(), num3, P_1.Top + 31f, SKTextAlign.Left, vAn, vem);
		vem.Color = o__dup101429(115, P_2);
		o__dup101595(P_0, Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mE(), ISOWeek.GetWeekOfYear(P_4.DateTime)), num2, P_1.Top + 19f, SKTextAlign.Right, vAn, vem);
		if (P_3.M().Count == 0)
		{
			o__dup101605(P_0, P_1, num, num2, P_4, P_2);
			return;
		}
		SKRect rect = new SKRect(num, P_1.Bottom - 8f, num2, P_1.Bottom - 5.5f);
		ven.Color = SKColors.White.WithAlpha((byte)(20f * P_2));
		P_0.DrawRoundRect(new SKRoundRect(rect, 1.25f), ven);
		float num4 = (float)Math.Clamp(P_4.TimeOfDay.TotalHours / 24.0, 0.0, 1.0);
		using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, 0f), new SKPoint(rect.Left + rect.Width * num4 + 0.01f, 0f), new SKColor[2]
		{
			veu.WithAlpha((byte)(48f * P_2)),
			veu.WithAlpha((byte)(208f * P_2))
		}, SKShaderTileMode.Clamp))
		{
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawRoundRect(new SKRoundRect(new SKRect(rect.Left, rect.Top, rect.Left + rect.Width * num4, rect.Bottom), 1.25f), ven);
			ven.Shader = null;
		}
		float num5 = P_1.Bottom - 16f;
		y y2 = P_3.M()[0];
		bool flag = !y2.E() && y2.R() <= P_4 && y2.Q() > P_4;
		bool flag2 = !y2.E() && y2.R() > P_4 && y2.R() - P_4 <= TimeSpan.FromMinutes(5L);
		string text2 = o__dup101606(y2, P_4);
		float num6 = o__dup101596(vdR, text2);
		ven.Color = ((flag | flag2) ? t() : vdc).WithAlpha(alpha);
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Create(num, num5 - 10f, 3f, 13f), 1.5f), ven);
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, v__dup101690(y2.v(), vAn, num2 - num - 8f - num6 - 8f), num + 8f, num5, SKTextAlign.Left, vAn, vem);
		if (flag | flag2)
		{
			SKRect rect2 = new SKRect(num2 - num6 - 6f, num5 - 10f, num2 + 3f, num5 + 3.5f);
			ven.Color = t().WithAlpha((byte)(56f * P_2));
			P_0.DrawRoundRect(new SKRoundRect(rect2, k__dup101774(6.5f)), ven);
			vem.Color = t().WithAlpha(alpha);
		}
		else
		{
			vem.Color = o__dup101429(153, P_2);
		}
		o__dup101595(P_0, text2, num2 - 1.5f, num5, SKTextAlign.Right, vdR, vem);
	}

	private void o__dup101605(SKCanvas P_0, SKRect P_1, float P_2, float P_3, DateTimeOffset P_4, float P_5)
	{
		byte alpha = (byte)(255f * P_5);
		DayOfWeek firstDayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
		DateTime dateTime = P_4.Date.AddDays(-((P_4.DayOfWeek - firstDayOfWeek + 7) % 7));
		float num = (P_3 - P_2) / 7f;
		for (int num2 = 0; num2 < 7; num2++)
		{
			DateTime dateTime2 = dateTime.AddDays(num2);
			float num3 = P_2 + num * ((float)num2 + 0.5f);
			bool flag = dateTime2 == P_4.Date;
			DayOfWeek dayOfWeek = dateTime2.DayOfWeek;
			bool flag2 = ((dayOfWeek == DayOfWeek.Sunday || dayOfWeek == DayOfWeek.Saturday) ? true : false);
			bool flag3 = flag2;
			if (flag)
			{
				SKRect rect = SKRect.Create(num3 - 10.5f, P_1.Top + 37f, 21f, 29f);
				SKRoundRect rect2 = new SKRoundRect(rect, k__dup101774(9f));
				ven.Color = t().WithAlpha((byte)(46f * P_5));
				P_0.DrawRoundRect(rect2, ven);
				float num4 = (float)Math.Clamp(P_4.TimeOfDay.TotalHours / 24.0, 0.0, 1.0);
				P_0.Save();
				P_0.ClipRoundRect(rect2, SKClipOperation.Intersect, antialias: true);
				ven.Color = t().WithAlpha((byte)(76f * P_5));
				P_0.DrawRect(new SKRect(rect.Left, rect.Bottom - rect.Height * num4, rect.Right, rect.Bottom), ven);
				P_0.Restore();
			}
			string shortestDayName = CultureInfo.CurrentCulture.DateTimeFormat.GetShortestDayName(dateTime2.DayOfWeek);
			shortestDayName = ((shortestDayName.Length > 2) ? shortestDayName.Substring(0, 2) : shortestDayName);
			vem.Color = (flag ? t().WithAlpha(alpha) : o__dup101429((int)(byte)(flag3 ? 89 : 128), P_5));
			o__dup101595(P_0, shortestDayName, num3, P_1.Top + 48f, SKTextAlign.Center, vAn, vem);
			vem.Color = (flag ? veu.WithAlpha(alpha) : veu.WithAlpha((byte)((float)(flag3 ? 112 : 176) * P_5)));
			o__dup101595(P_0, dateTime2.Day.ToString(), num3, P_1.Top + 62f, SKTextAlign.Center, flag ? vAj : vAn, vem);
		}
	}

	private static string o__dup101606(y P_0, DateTimeOffset P_1)
	{
		if (P_0.E())
		{
			if (!(P_0.R().Date == P_1.Date))
			{
				return P_0.R().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jH());
			}
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mW());
		}
		if (P_0.R() <= P_1)
		{
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jS());
		}
		TimeSpan timeSpan = P_0.R() - P_1;
		if (timeSpan < TimeSpan.FromMinutes(60L))
		{
			return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qD(), Math.Max(1, (int)Math.Ceiling(timeSpan.TotalMinutes)));
		}
		return global::o.K.o__dup111(P_0.R(), P_1);
	}

	private void o__dup101607(SKCanvas P_0, SKRect P_1, float P_2, XF P_3, SKPoint? P_4)
	{
		byte alpha = (byte)(255f * P_2);
		z z2 = P_3.l();
		float num = P_1.Left + 36f;
		float midY = P_1.MidY;
		SKColor sKColor = ((z2.o() == TimerPhase.Break) ? vwC : t());
		vez.StrokeWidth = 4f;
		vez.Color = SKColors.White.WithAlpha((byte)(26f * P_2));
		P_0.DrawCircle(num, midY, 24f, vez);
		float num2 = (z2.k() ? Math.Clamp(z2.E(P_3.C()), 0f, 1f) : 0f);
		SKRect oval = SKRect.Create(num - 24f, midY - 24f, 48f, 48f);
		if (num2 > 0.001f)
		{
			if (z2.W())
			{
				using SKMaskFilter maskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.5f);
				using SKPaint paint = new SKPaint
				{
					IsAntialias = true,
					Style = SKPaintStyle.Stroke,
					StrokeWidth = 5f,
					StrokeCap = SKStrokeCap.Round,
					Color = sKColor.WithAlpha((byte)(153f * P_2)),
					MaskFilter = maskFilter
				};
				P_0.DrawArc(oval, -90f, 360f * num2, useCenter: false, paint);
			}
			vez.Color = sKColor.WithAlpha(alpha);
			vez.StrokeCap = SKStrokeCap.Round;
			P_0.DrawArc(oval, -90f, 360f * num2, useCenter: false, vez);
		}
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, global::o.z.k(z2.Q(P_3.C())), num, midY + 4f, SKTextAlign.Center, vdR, vem);
		float num3 = num + 24f + 12f;
		string text = z2.o() switch
		{
			TimerPhase.Focus => z2.v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mk()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.it()), 
			TimerPhase.Break => z2.v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mX()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mB()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xc()), 
		};
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		o__dup101595(P_0, v__dup101690(text, vAj, P_1.Right - 8f - num3), num3, P_1.Top + 21f, SKTextAlign.Left, vAj, vem);
		vem.Color = o__dup101429(153, P_2);
		string text2;
		if (z2.E() <= 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendFormatted(z2.R() / 60);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mZ());
			defaultInterpolatedStringHandler.AppendFormatted(z2.Q() / 60);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mN());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text2 = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tl(), z2.E());
		}
		o__dup101595(P_0, text2, num3, P_1.Top + 35f, SKTextAlign.Left, vAn, vem);
		float num4 = P_1.Bottom - 18f;
		SKRect rect = SKRect.Create(num3, num4 - 11f, 22f, 22f);
		float num5 = o__dup101486(IslandHit.TimerToggle, o__dup101484(P_4, SKRect.Inflate(rect, 4f, 4f)));
		float num6 = v__dup101660(IslandHit.TimerToggle, o__dup101485(IslandHit.TimerToggle, P_4, SKRect.Inflate(rect, 4f, 4f)));
		P_0.Save();
		float num7 = 1f - 0.12f * num6;
		P_0.Scale(num7, num7, rect.MidX, rect.MidY);
		ven.Color = ((num5 > 0.5f) ? SKColors.White : veu).WithAlpha(alpha);
		P_0.DrawOval(rect, ven);
		XM.o__dup101902(P_0, z2.W() ? LucideIcon.Pause : LucideIcon.Play, rect.MidX + (z2.W() ? 0f : 0.8f), rect.MidY, 11f, veS.WithAlpha(alpha), true);
		P_0.Restore();
		o__dup101440(IslandHit.TimerToggle, SKRect.Inflate(rect, 4f, 4f));
		SKRect sKRect = SKRect.Create(rect.Right + 6f, num4 - 11f, 22f, 22f);
		if (z2.k())
		{
			o__dup101608(P_0, sKRect, LucideIcon.Refresh, IslandHit.TimerReset, P_2, P_4);
		}
		else
		{
			o__dup101608(P_0, sKRect, LucideIcon.Minus, IslandHit.TimerShorter, P_2, P_4);
			o__dup101608(P_0, SKRect.Create(sKRect.Right + 2f, sKRect.Top, 22f, 22f), LucideIcon.Plus, IslandHit.TimerLonger, P_2, P_4);
		}
		if (!vwA)
		{
			if (vdV >= 0 && z2.E() > vdV && !N__dup101798())
			{
				vds = vtQ;
				vdY = P_1;
			}
			vdV = z2.E();
		}
	}

	private void o__dup101608(SKCanvas P_0, SKRect P_1, LucideIcon P_2, IslandHit P_3, float P_4, SKPoint? P_5)
	{
		SKRect sKRect = SKRect.Inflate(P_1, 2f, 4f);
		float num = o__dup101486(P_3, o__dup101484(P_5, sKRect));
		float num2 = v__dup101660(P_3, o__dup101485(P_3, P_5, sKRect));
		v__dup101661(P_0, P_1, 8f, MathF.Max(0.35f, num), P_4);
		P_0.Save();
		float num3 = 1f - 0.15f * num2;
		P_0.Scale(num3, num3, P_1.MidX, P_1.MidY);
		XM.o__dup101902(P_0, P_2, P_1.MidX, P_1.MidY, 13f, veu.WithAlpha((byte)((176f + 79f * num) * P_4)));
		P_0.Restore();
		o__dup101440(P_3, sKRect);
	}

	private void o__dup101609(SKCanvas P_0, float P_1)
	{
		float num = (float)(vtQ - vds);
		if (!(num < 0f) && !(num > 1.3f))
		{
			F__dup101816(true);
			SKColor[] array = new SKColor[6]
			{
				t(),
				vwM,
				vwC,
				vdc,
				vdh,
				veu
			};
			SKPoint sKPoint = new SKPoint(vdY.Left + 36f, vdY.MidY);
			float num2 = 1f - MathF.Pow(num / 1.3f, 2f);
			for (int num3 = 0; num3 < 22; num3++)
			{
				float num4 = -MathF.PI / 2f + ((float)num3 / 21f - 0.5f) * 2.6f + MathF.Sin((float)num3 * 7.3f) * 0.2f;
				float num5 = 70f + 50f * (0.5f + 0.5f * MathF.Sin((float)num3 * 3.1f));
				float num6 = sKPoint.X + MathF.Cos(num4) * num5 * num;
				float num7 = sKPoint.Y + MathF.Sin(num4) * num5 * num + 120f * num * num;
				float num8 = 2.5f + (float)(num3 % 3);
				ven.Color = array[num3 % array.Length].WithAlpha((byte)(255f * num2 * P_1));
				P_0.DrawRect(SKRect.Create(num6 - num8 / 2f, num7 - num8 / 2f, num8, num8), ven);
			}
		}
	}

	private static SKColor o__dup101610(WeatherIcon P_0)
	{
		switch (P_0)
		{
		case WeatherIcon.Sun:
			return new SKColor(byte.MaxValue, 159, 10);
		case WeatherIcon.Moon:
		case WeatherIcon.PartlyCloudyNight:
			return new SKColor(94, 92, 230);
		case WeatherIcon.PartlyCloudy:
			return new SKColor(byte.MaxValue, 179, 64);
		case WeatherIcon.Rain:
			return new SKColor(10, 132, byte.MaxValue);
		case WeatherIcon.Snow:
			return new SKColor(159, 231, byte.MaxValue);
		case WeatherIcon.Storm:
			return new SKColor(191, 90, 242);
		default:
			return new SKColor(142, 155, 174);
		}
	}

	private static string v__dup101692(WeatherIcon P_0)
	{
		switch (P_0)
		{
		case WeatherIcon.Sun:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ml());
		case WeatherIcon.Moon:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TQ());
		case WeatherIcon.PartlyCloudy:
		case WeatherIcon.PartlyCloudyNight:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mC());
		case WeatherIcon.Fog:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mM());
		case WeatherIcon.Rain:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mD());
		case WeatherIcon.Snow:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mF());
		case WeatherIcon.Storm:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mx());
		default:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mp());
		}
	}

	private void v__dup101693(SKCanvas P_0, SKRect P_1, float P_2, Bb P_3)
	{
		WeatherIcon weatherIcon = P_3.v(DateTimeOffset.UtcNow);
		if (ve.o() == WeatherStyle.Minimal)
		{
			o__dup101611(P_0, P_1, P_2, P_3, weatherIcon);
		}
		else
		{
			v__dup101694(P_0, P_1, P_2, P_3, weatherIcon);
		}
	}

	private void o__dup101611(SKCanvas P_0, SKRect P_1, float P_2, Bb P_3, WeatherIcon P_4)
	{
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		if (!P_3.p())
		{
			XM.o__dup101902(P_0, LucideIcon.CloudSun, num + 10f, P_1.MidY, 20f, o__dup101429(153, P_2));
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mg()), num + 28f, P_1.MidY - 2f, SKTextAlign.Left, vAj, vem);
			o__dup101595(P_0, v__dup101690(o__dup101612(P_3), vAn, num2 - (num + 28f)), num + 28f, P_1.MidY + 14f, SKTextAlign.Left, vAn, vem);
			return;
		}
		string value = (P_3.k() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ma() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jh());
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		o__dup101595(P_0, $"{Math.Round(P_3.R())}{value}", num, P_1.Top + 32f, SKTextAlign.Left, vAJ, vem);
		XM.o__dup101902(P_0, R__dup101726(P_4), num2 - 11f, P_1.Top + 22f, 22f, veu.WithAlpha((byte)(230f * P_2)));
		float num3 = P_1.Bottom - 10f;
		ven.Color = veu.WithAlpha((byte)(26f * P_2));
		P_0.DrawRect(SKRect.Create(num, num3 - 19f, num2 - num, 1f), ven);
		string text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.me(), Math.Round(P_3.Q()), Math.Round(P_3.E()));
		float num4 = o__dup101596(vAn, text);
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, text, num2, num3, SKTextAlign.Right, vAn, vem);
		float num5 = num2 - num - num4 - 8f;
		string text2 = (P_3.X() ? (v__dup101692(P_4) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mt(), P_3.v())) : (v__dup101692(P_4) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + P_3.v()));
		o__dup101595(P_0, (o__dup101596(vAn, text2) <= num5) ? text2 : v__dup101690(v__dup101692(P_4), vAn, num5), num, num3, SKTextAlign.Left, vAn, vem);
	}

	private static LucideIcon R__dup101726(WeatherIcon P_0)
	{
		return P_0 switch
		{
			WeatherIcon.Sun => LucideIcon.Sun, 
			WeatherIcon.Moon => LucideIcon.Moon, 
			WeatherIcon.PartlyCloudy => LucideIcon.CloudSun, 
			WeatherIcon.PartlyCloudyNight => LucideIcon.CloudMoon, 
			WeatherIcon.Fog => LucideIcon.CloudFog, 
			WeatherIcon.Rain => LucideIcon.CloudRain, 
			WeatherIcon.Snow => LucideIcon.CloudSnow, 
			WeatherIcon.Storm => LucideIcon.CloudLightning, 
			_ => LucideIcon.Cloud, 
		};
	}

	private static string o__dup101612(Bb P_0)
	{
		string text = P_0.Z();
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KB()))
		{
			if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mw()))
			{
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mf())
				{
					return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.md());
				}
				return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mO());
			}
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mA());
		}
		return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bR());
	}

	private void v__dup101694(SKCanvas P_0, SKRect P_1, float P_2, Bb P_3, WeatherIcon P_4)
	{
		byte alpha = (byte)(255f * P_2);
		if (!P_3.p())
		{
			o__dup101613(P_0, WeatherIcon.PartlyCloudy, P_1.Left + 28f, P_1.MidY, P_2 * 0.5f, true);
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mg()), P_1.Left + 56f, P_1.MidY - 2f, SKTextAlign.Left, vAj, vem);
			string text = o__dup101612(P_3);
			o__dup101595(P_0, v__dup101690(text, vAn, P_1.Right - 8f - (P_1.Left + 56f)), P_1.Left + 56f, P_1.MidY + 14f, SKTextAlign.Left, vAn, vem);
			return;
		}
		SKColor sKColor = o__dup101610(P_4);
		P_0.Save();
		P_0.ClipRoundRect(new SKRoundRect(P_1, k__dup101774(16f)), SKClipOperation.Intersect, antialias: true);
		using (SKShader shader = SKShader.CreateRadialGradient(new SKPoint(P_1.Left + 18f, P_1.Top + 14f), P_1.Width * 0.85f, new SKColor[3]
		{
			sKColor.WithAlpha((byte)(140f * P_2)),
			sKColor.WithAlpha((byte)(38f * P_2)),
			sKColor.WithAlpha(0)
		}, new float[3] { 0f, 0.45f, 1f }, SKShaderTileMode.Clamp))
		{
			using SKShader shader2 = SKShader.CreateRadialGradient(new SKPoint(P_1.Right, P_1.Bottom), P_1.Width * 0.7f, new SKColor[2]
			{
				vdc.WithAlpha((byte)(30f * P_2)),
				vdc.WithAlpha(0)
			}, SKShaderTileMode.Clamp);
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawRect(P_1, ven);
			ven.Color = SKColors.White;
			ven.Shader = shader2;
			P_0.DrawRect(P_1, ven);
			ven.Shader = null;
		}
		P_0.Restore();
		bool flag = !N__dup101798() && vtQ - vdr < 12.0;
		o__dup101613(P_0, P_4, P_1.Left + 26f, P_1.Top + 24f, P_2, !flag);
		if (flag)
		{
			Y();
		}
		string value = (P_3.k() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ma() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jh());
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, $"{Math.Round(P_3.R())}{value}", P_1.Left + 50f, P_1.Top + 32f, SKTextAlign.Left, vAJ, vem);
		string text2 = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.me(), Math.Round(P_3.Q()), Math.Round(P_3.E()));
		float num = o__dup101596(vAn, text2);
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, text2, P_1.Right - 12f, P_1.Bottom - 10f, SKTextAlign.Right, vAn, vem);
		vem.Color = veu.WithAlpha((byte)(208f * P_2));
		string text3 = (P_3.X() ? (v__dup101692(P_4) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mt(), P_3.v())) : (v__dup101692(P_4) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + P_3.v()));
		o__dup101595(P_0, v__dup101690(text3, vAn, P_1.Width - 24f - num - 8f), P_1.Left + 12f, P_1.Bottom - 10f, SKTextAlign.Left, vAn, vem);
	}

	private void o__dup101613(SKCanvas P_0, WeatherIcon P_1, float P_2, float P_3, float P_4, bool P_5)
	{
		float num = (P_5 ? 0f : ((float)vtQ));
		bool flag = ((P_1 == WeatherIcon.Sun || P_1 == WeatherIcon.PartlyCloudy) ? true : false);
		bool flag2 = flag;
		bool flag3 = flag2 || P_1 == WeatherIcon.PartlyCloudyNight;
		if (P_1 == WeatherIcon.PartlyCloudyNight)
		{
			XM.o__dup101902(P_0, LucideIcon.Moon, P_2 + 5f, P_3 - 5f, 14f, veu.WithAlpha((byte)(240f * P_4)), true);
		}
		if (flag2)
		{
			float num5;
			float num6;
			float num7;
			if (P_1 != WeatherIcon.Sun)
			{
				float num2 = P_2 + 5f;
				float num3 = P_3 - 5f;
				float num4 = 5f;
				num5 = num4;
				num6 = num3;
				num7 = num2;
			}
			else
			{
				float num4 = P_3;
				float num3 = 7f;
				num5 = num3;
				num6 = num4;
				num7 = P_2;
			}
			SKColor sKColor = new SKColor(byte.MaxValue, 204, 77);
			using (SKMaskFilter maskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 4f))
			{
				using SKPaint paint = new SKPaint
				{
					IsAntialias = true,
					Color = new SKColor(byte.MaxValue, 159, 10).WithAlpha((byte)(160f * P_4)),
					MaskFilter = maskFilter
				};
				P_0.DrawCircle(num7, num6, num5 + 1f, paint);
			}
			ven.Color = sKColor.WithAlpha((byte)(255f * P_4));
			P_0.DrawCircle(num7, num6, num5, ven);
			vez.StrokeWidth = 2f;
			vez.StrokeCap = SKStrokeCap.Round;
			vez.Color = sKColor.WithAlpha((byte)(255f * P_4));
			for (int num8 = 0; num8 < 8; num8++)
			{
				float num9 = (float)num8 * MathF.PI / 4f + num * 0.35f;
				float num3 = MathF.Cos(num9);
				float num10 = MathF.Sin(num9);
				float num11 = num3;
				P_0.DrawLine(num7 + num11 * (num5 + 3f), num6 + num10 * (num5 + 3f), num7 + num11 * (num5 + 6.5f), num6 + num10 * (num5 + 6.5f), vez);
			}
			if (P_1 == WeatherIcon.Sun)
			{
				return;
			}
		}
		if (P_1 == WeatherIcon.Moon)
		{
			XM.o__dup101902(P_0, LucideIcon.Moon, P_2, P_3, 22f, veu.WithAlpha((byte)(240f * P_4)), true);
			for (int num12 = 0; num12 < 3; num12++)
			{
				float num13 = 0.35f + 0.65f * (0.5f + 0.5f * MathF.Sin(num * 1.7f + (float)num12 * 2.1f));
				ven.Color = veu.WithAlpha((byte)(255f * num13 * P_4));
				P_0.DrawCircle(P_2 + 12f - (float)num12 * 6f, P_3 - 11f + (float)num12 * 4f, 1.1f, ven);
			}
			return;
		}
		float num14 = MathF.Sin(num * 0.6f) * 1.5f;
		LucideIcon lucideIcon = ((P_1 == WeatherIcon.Fog) ? LucideIcon.CloudFog : LucideIcon.Cloud);
		flag = ((P_1 == WeatherIcon.Rain || P_1 == WeatherIcon.Storm) ? true : false);
		byte b2 = (byte)(flag ? 200 : 238);
		XM.o__dup101902(P_0, lucideIcon, P_2 + num14, P_3 + (flag3 ? 2f : 0f), 24f, new SKColor(b2, b2, (byte)Math.Min(255, b2 + 8)).WithAlpha((byte)(255f * P_4)), P_1 != WeatherIcon.Fog);
		switch (P_1)
		{
		case WeatherIcon.Rain:
		{
			vez.StrokeWidth = 1.6f;
			vez.Color = new SKColor(108, 196, byte.MaxValue).WithAlpha((byte)(255f * P_4));
			for (int num17 = 0; num17 < 3; num17++)
			{
				float num18 = (num * 22f + (float)num17 * 5f) % 10f;
				float num19 = P_2 - 5f + (float)num17 * 5f + num14;
				P_0.DrawLine(num19, P_3 + 8f + num18, num19 - 1f, P_3 + 11f + num18, vez);
			}
			break;
		}
		case WeatherIcon.Snow:
		{
			ven.Color = veu.WithAlpha((byte)(255f * P_4));
			for (int num15 = 0; num15 < 4; num15++)
			{
				float num16 = (num * 7f + (float)num15 * 3f) % 10f;
				P_0.DrawCircle(P_2 - 6f + (float)num15 * 4f + MathF.Sin(num * 2f + (float)num15) * 1.2f, P_3 + 9f + num16, 1.2f, ven);
			}
			break;
		}
		case WeatherIcon.Storm:
		{
			bool flag4 = num % 3.2f < 0.18f;
			XM.o__dup101902(P_0, LucideIcon.Zap, P_2 + 1f, P_3 + 12f, 11f, new SKColor(byte.MaxValue, 204, 77).WithAlpha((byte)((float)(flag4 ? 255 : 144) * P_4)), true);
			break;
		}
		}
	}

	private void g__dup101826(SKCanvas P_0, SKRect P_1, float P_2, XF P_3)
	{
		Bs bs = P_3.p();
		float?[] array = new float?[3]
		{
			bs.o(),
			bs.v(),
			bs.R()
		};
		o__dup101614(array);
		SKColor[] array2 = new SKColor[3]
		{
			t(),
			vdh,
			vwM
		};
		string[] array3 = new string[3]
		{
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OH(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.np(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jI()
		};
		float?[] array4 = new float?[3]
		{
			bs.B(),
			bs.X(),
			null
		};
		bool flag = bs.B().HasValue || bs.X().HasValue;
		float num = P_1.Left + 12f;
		float left = num + 30f;
		float right = P_1.Right - (flag ? 74f : 46f);
		float num2 = MathF.Min(15f, (P_1.Height - 12f) / 4f);
		float num3 = P_1.Top + (P_1.Height - num2 * 4f) / 2f + num2 * 0.6f;
		for (int num4 = 0; num4 < 3; num4++)
		{
			float num5 = num3 + (float)num4 * num2;
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, array3[num4], num, num5 + 3.5f, SKTextAlign.Left, vAn, vem);
			float? num6 = array[num4];
			bool flag2 = num6.HasValue && num6.GetValueOrDefault() > 90f;
			SKColor sKColor = (flag2 ? vwD : array2[num4]);
			if (!num6.HasValue)
			{
				ven.Color = SKColors.White.WithAlpha((byte)(20f * P_2));
				P_0.DrawRect(new SKRect(left, num5 - 0.5f, right, num5 + 0.5f), ven);
			}
			else
			{
				o__dup101615(P_0, vdu[num4], new SKRect(left, num5 - 6f, right, num5 + 5f), sKColor, P_2);
			}
			vem.Color = (flag2 ? vwD : veu).WithAlpha((byte)(230f * P_2));
			float num7 = (flag ? (P_1.Right - 40f) : (P_1.Right - 12f));
			string text;
			if (num6.HasValue)
			{
				float valueOrDefault = num6.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ig());
			}
			o__dup101595(P_0, text, num7, num5 + 3.5f, SKTextAlign.Right, (!num6.HasValue) ? vAn : vdR, vem);
			float? num8 = array4[num4];
			if (num8.HasValue)
			{
				float valueOrDefault2 = num8.GetValueOrDefault();
				int num9 = global::v.vl.o(valueOrDefault2);
				vem.Color = (num9 switch
				{
					1 => vwM, 
					2 => vwD, 
					_ => o__dup101429(176, 1f), 
				}).WithAlpha((byte)(230f * P_2));
				o__dup101595(P_0, global::v.vl.o(valueOrDefault2, M__dup101809()), P_1.Right - 12f, num5 + 3.5f, SKTextAlign.Right, vdR, vem);
			}
		}
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mH() + Qs.o(bs.Q(), C__dup101806()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mU() + Qs.o(bs.E(), C__dup101806()), num, num3 + 3f * num2 + 4f, SKTextAlign.Left, vdR, vem);
	}

	private void o__dup101614(float?[] P_0)
	{
		if (vtQ - vdK < 1.0)
		{
			return;
		}
		vdK = vtQ;
		if (vdS == 0)
		{
			for (int num = 0; num < 3; num++)
			{
				Array.Fill(vdu[num], P_0[num].GetValueOrDefault());
			}
			vdS = 40;
			return;
		}
		for (int num2 = 0; num2 < 3; num2++)
		{
			float[] array = vdu[num2];
			Array.Copy(array, 1, array, 0, 39);
			array[39] = P_0[num2].GetValueOrDefault();
		}
		vdS = Math.Min(40, vdS + 1);
	}

	private void o__dup101615(SKCanvas P_0, float[] P_1, SKRect P_2, SKColor P_3, float P_4)
	{
		int num = Math.Max(2, vdS);
		int num2 = 40 - num;
		float num3 = P_2.Width / 39f;
		using SKPath sKPath = new SKPath();
		for (int num4 = num2; num4 < 40; num4++)
		{
			float num5 = P_2.Left + (float)num4 * num3;
			float num6 = P_2.Bottom - Math.Clamp(P_1[num4], 0f, 100f) / 100f * P_2.Height;
			if (num4 == num2)
			{
				sKPath.MoveTo(num5, num6);
			}
			else
			{
				sKPath.LineTo(num5, num6);
			}
		}
		using SKPath sKPath2 = new SKPath(sKPath);
		sKPath2.LineTo(P_2.Right, P_2.Bottom);
		sKPath2.LineTo(P_2.Left + (float)num2 * num3, P_2.Bottom);
		sKPath2.Close();
		using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, P_2.Top), new SKPoint(0f, P_2.Bottom), new SKColor[2]
		{
			P_3.WithAlpha((byte)(96f * P_4)),
			P_3.WithAlpha(0)
		}, SKShaderTileMode.Clamp))
		{
			ven.Color = SKColors.White;
			ven.Shader = shader;
			P_0.DrawPath(sKPath2, ven);
			ven.Shader = null;
		}
		vez.StrokeWidth = 1.4f;
		vez.Color = P_3.WithAlpha((byte)(255f * P_4));
		P_0.DrawPath(sKPath, vez);
		float cy = P_2.Bottom - Math.Clamp(P_1[39], 0f, 100f) / 100f * P_2.Height;
		ven.Color = P_3.WithAlpha((byte)(255f * P_4));
		P_0.DrawCircle(P_2.Right, cy, 1.8f, ven);
	}

	private void o__dup101616(SKCanvas P_0, string P_1, float P_2, SKRect P_3, float P_4)
	{
		vem.Color = t().WithAlpha((byte)(255f * P_4));
		o__dup101595(P_0, P_1.ToUpper(CultureInfo.CurrentCulture), P_2, P_3.Top + 19f, SKTextAlign.Right, vAn, vem);
	}

	private void o__dup101617(SKCanvas P_0, SKRect P_1, LucideIcon P_2, string P_3, float P_4)
	{
		XM.o__dup101902(P_0, P_2, P_1.MidX, P_1.MidY - 8f, 18f, o__dup101429(153, P_4));
		vem.Color = o__dup101429(153, P_4);
		o__dup101595(P_0, v__dup101690(P_3, vAn, P_1.Width - 20f), P_1.MidX, P_1.MidY + 16f, SKTextAlign.Center, vAn, vem);
	}

	private void E__dup101761(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		o__dup101440(IslandHit.NoteOpen, P_1);
		string text = P_3.W().Trim();
		if (text.Length == 0)
		{
			o__dup101617(P_0, P_1, LucideIcon.Pencil, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mc()), P_2);
			return;
		}
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		XM.o__dup101902(P_0, LucideIcon.Pencil, num + 5f, P_1.Top + 15f, 11f, o__dup101429(176, P_2));
		vem.Color = veu.WithAlpha((byte)(230f * P_2));
		List<string> list = o__dup101618(text, num2 - num);
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			o__dup101595(P_0, list[num3], (num3 == 0) ? (num + 16f) : num, P_1.Top + 19f + (float)num3 * 16f, SKTextAlign.Left, vAn, vem);
		}
	}

	private List<string> o__dup101618(string P_0, float P_1)
	{
		List<string> list = new List<string>();
		Queue<string> queue = new Queue<string>(P_0.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.At(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Replace('\n', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries));
		while (queue.Count > 0 && list.Count < 3)
		{
			float num = ((list.Count == 0) ? (P_1 - 16f) : P_1);
			string text = queue.Dequeue();
			while (queue.Count > 0 && o__dup101596(vAn, text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + queue.Peek()) <= num)
			{
				text = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + queue.Dequeue();
			}
			if (list.Count == 2 && queue.Count > 0)
			{
				text = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + string.Join(' ', queue);
			}
			list.Add(v__dup101690(text, vAn, num));
		}
		return list;
	}

	private void v__dup101695(SKCanvas P_0, SKRect P_1, float P_2, XX P_3, DateTimeOffset P_4)
	{
		o__dup101440(IslandHit.WidgetSettings, P_1);
		DateOnly? dateOnly = P_3.B();
		if (dateOnly.HasValue)
		{
			DateOnly valueOrDefault = dateOnly.GetValueOrDefault();
			byte alpha = (byte)(255f * P_2);
			float num = P_1.Left + 12f;
			float num2 = P_1.Right - 12f;
			int num3 = global::v.vZ.o(valueOrDefault, DateOnly.FromDateTime(P_4.DateTime));
			var (text, text2) = ((num3 > 1) ? (num3.ToString(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mS())) : (num3 switch
			{
				0 => (Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mI()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), 
				1 => (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mu())), 
				-1 => (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mK())), 
				_ => ((-num3).ToString(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mV())), 
			}));
			vem.Color = veu.WithAlpha(alpha);
			o__dup101595(P_0, text, num, P_1.Top + 31f, SKTextAlign.Left, vAJ, vem);
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, text2, num + o__dup101596(vAJ, text) + 5f, P_1.Top + 31f, SKTextAlign.Left, vAn, vem);
			string text3 = ((P_3.k().Trim().Length > 0) ? P_3.k().Trim() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ms()));
			vem.Color = t().WithAlpha(alpha);
			o__dup101595(P_0, v__dup101690(text3, vAn, num2 - num - 70f), num2, P_1.Top + 19f, SKTextAlign.Right, vAn, vem);
			vem.Color = o__dup101429(176, P_2);
			o__dup101595(P_0, valueOrDefault.ToDateTime(TimeOnly.MinValue).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mY(), CultureInfo.CurrentCulture), num, P_1.Bottom - 12f, SKTextAlign.Left, vAn, vem);
		}
		else
		{
			o__dup101617(P_0, P_1, LucideIcon.Calendar, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mh()), P_2);
		}
	}

	private void W__dup101770(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		o__dup101440(IslandHit.CalcOpen, P_1);
		if (P_3.Z().Length == 0)
		{
			o__dup101617(P_0, P_1, LucideIcon.Calculator, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mL()), P_2);
			return;
		}
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		vem.Color = o__dup101429(153, P_2);
		o__dup101595(P_0, v__dup101690(P_3.X(), vAn, num2 - num - 16f), num, P_1.Top + 19f, SKTextAlign.Left, vAn, vem);
		vem.Color = veu.WithAlpha((byte)(255f * P_2));
		string text = P_3.Z();
		SKFont sKFont = ((o__dup101596(vdQ, text) <= num2 - num) ? vdQ : vdE);
		o__dup101595(P_0, v__dup101690(text, sKFont, num2 - num), num, P_1.Bottom - 14f, SKTextAlign.Left, sKFont, vem);
	}

	private void k__dup101779(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		Ba ba = P_3.QUo ?? Ba.vXY;
		if (ba.R().Count == 0)
		{
			string text = ba.E();
			string text2;
			if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KB())
			{
				text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.my());
			}
			else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mw())
			{
				text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mA());
			}
			else
			{
				text2 = ((!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dC())) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mT()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mr()));
			}
			string text3 = text2;
			o__dup101617(P_0, P_1, LucideIcon.Banknote, text3, P_2);
			return;
		}
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		int num3 = Math.Min(3, ba.R().Count);
		float num4 = MathF.Min(20f, (P_1.Height - 22f) / (float)Math.Max(1, num3 - 1));
		float num5 = ((num3 == 1) ? P_1.MidY : (P_1.MidY - num4 * (float)(num3 - 1) / 2f));
		float num6 = o__dup101596(vAn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mq());
		string[] array = (from bg2 in ba.R().Take(num3)
			select (!(bg2.R() >= 100.0)) ? bg2.R().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKe(), CultureInfo.CurrentCulture) : bg2.R().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYR(), CultureInfo.CurrentCulture)).ToArray();
		float num7 = num2 - num6 - 8f;
		float num8 = num + o__dup101596(vAn, ba.v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mi()) + 8f;
		float num9 = num7 - array.Max((string text4) => o__dup101596(vdR, text4)) - 8f;
		for (int num10 = 0; num10 < num3; num10++)
		{
			Bg bg = ba.R()[num10];
			float num11 = num5 + (float)num10 * num4;
			float num12 = num11 + 4f;
			vem.Color = o__dup101429(176, P_2);
			o__dup101595(P_0, ba.v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mb() + bg.v(), num, num12, SKTextAlign.Left, vAn, vem);
			double? num13 = bg.Q();
			if (num13.HasValue)
			{
				double valueOrDefault = num13.GetValueOrDefault();
				vem.Color = o__dup101429(153, P_2);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted((valueOrDefault >= 0.0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EX());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				o__dup101595(P_0, defaultInterpolatedStringHandler.ToStringAndClear(), num2, num12, SKTextAlign.Right, vAn, vem);
			}
			vem.Color = veu.WithAlpha((byte)(255f * P_2));
			o__dup101595(P_0, array[num10], num7, num12, SKTextAlign.Right, vdR, vem);
			if (num9 - num8 > 20f)
			{
				o__dup101619(P_0, new SKRect(num8, num11 - 4f, num9, num11 + 4f), bg.E(), P_2);
			}
		}
	}

	private void o__dup101619(SKCanvas P_0, SKRect P_1, IReadOnlyList<double> P_2, float P_3)
	{
		if (P_2.Count < 2)
		{
			return;
		}
		double num = P_2.Min();
		double num2 = P_2.Max() - num;
		using SKPath sKPath = new SKPath();
		for (int num3 = 0; num3 < P_2.Count; num3++)
		{
			float num4 = P_1.Left + P_1.Width * (float)num3 / (float)(P_2.Count - 1);
			float num5 = ((num2 <= 0.0) ? P_1.MidY : (P_1.Bottom - (float)((P_2[num3] - num) / num2) * P_1.Height));
			if (num3 == 0)
			{
				sKPath.MoveTo(num4, num5);
			}
			else
			{
				sKPath.LineTo(num4, num5);
			}
		}
		vez.StrokeWidth = 1.2f;
		vez.Color = o__dup101429(153, P_3);
		P_0.DrawPath(sKPath, vez);
		ven.Color = veu.WithAlpha((byte)(255f * P_3));
		P_0.DrawCircle(sKPath.LastPoint, 1.6f, ven);
	}

	private void B__dup101786(SKCanvas P_0, SKRect P_1, float P_2, XX P_3)
	{
		IReadOnlyList<va> readOnlyList = P_3.QUv ?? Array.Empty<va>();
		if (readOnlyList.Count == 0)
		{
			o__dup101617(P_0, P_1, LucideIcon.Globe, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mj()), P_2);
			return;
		}
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		int num3 = Math.Min(3, readOnlyList.Count);
		float num4 = MathF.Min(20f, (P_1.Height - 22f) / (float)Math.Max(1, num3 - 1));
		float num5 = ((num3 == 1) ? P_1.MidY : (P_1.MidY - num4 * (float)(num3 - 1) / 2f));
		for (int num6 = 0; num6 < num3; num6++)
		{
			va va2 = readOnlyList[num6];
			float num7 = num5 + (float)num6 * num4;
			vg vg2 = va2.QAd;
			ven.Color = (((object)vg2 != null && !vg2.v()) ? vwD.WithAlpha((byte)(255f * P_2)) : o__dup101429(((object)vg2 == null) ? 64 : 176, P_2));
			P_0.DrawCircle(num + 3.5f, num7, 3.5f, ven);
			object obj;
			if ((object)vg2 != null)
			{
				if (!vg2.v())
				{
					int? num8 = vg2.R();
					obj = ((!num8.HasValue) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mn()) : num8.GetValueOrDefault().ToString());
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
					defaultInterpolatedStringHandler.AppendFormatted(vg2.Q(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZB());
					obj = defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			else
			{
				obj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E();
			}
			string text = (string)obj;
			double? num9 = va2.E();
			string text2;
			if (num9.HasValue)
			{
				double valueOrDefault = num9.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
				text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			string text3 = text2;
			float num10 = o__dup101596(vAn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bf());
			vem.Color = o__dup101429(153, P_2);
			o__dup101595(P_0, text3, num2, num7 + 4f, SKTextAlign.Right, vAn, vem);
			vem.Color = (((object)vg2 != null && !vg2.v()) ? vwD : veu).WithAlpha((byte)(255f * P_2));
			float num11 = num2 - num10 - 8f;
			o__dup101595(P_0, text, num11, num7 + 4f, SKTextAlign.Right, vdR, vem);
			vem.Color = veu.WithAlpha((byte)(230f * P_2));
			o__dup101595(P_0, v__dup101690(global::v.vp.o__dup522(va2.v()), vAn, num11 - o__dup101596(vdR, text) - 8f - (num + 12f)), num + 12f, num7 + 4f, SKTextAlign.Left, vAn, vem);
			o__dup101440(IslandHit.SiteOpen, new SKRect(P_1.Left, num7 - num4 / 2f, P_1.Right, num7 + num4 / 2f), num6);
		}
	}

	private void o__dup101620(SKCanvas P_0, SKRect P_1, float P_2, IReadOnlyList<vH> P_3, DateTimeOffset P_4)
	{
		byte alpha = (byte)(255f * P_2);
		float num = P_1.Left + 12f;
		float num2 = P_1.Right - 12f;
		vem.Color = veu.WithAlpha(alpha);
		o__dup101595(P_0, global::o.K.o__dup110(P_4), num, P_1.Top + 20f, SKTextAlign.Left, vAb, vem);
		vem.Color = t().WithAlpha(alpha);
		o__dup101595(P_0, P_4.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jH()).ToUpper(CultureInfo.CurrentCulture), num2, P_1.Top + 20f, SKTextAlign.Right, vAn, vem);
		int num3 = Math.Min(3, P_3.Count);
		for (int num4 = 0; num4 < num3; num4++)
		{
			DateTimeOffset dateTimeOffset = vU.o__dup588(P_3[num4], P_4);
			float num5 = P_1.Top + 38f + (float)num4 * 14.5f;
			string text = global::o.K.o__dup110(dateTimeOffset);
			vem.Color = veu.WithAlpha((byte)(230f * P_2));
			o__dup101595(P_0, text, num2, num5, SKTextAlign.Right, vAn, vem);
			vem.Color = o__dup101429(176, P_2);
			o__dup101595(P_0, v__dup101690(Zm.v__dup100570(P_3[num4].v()), vAn, num2 - o__dup101596(vAn, text) - 8f - num), num, num5, SKTextAlign.Left, vAn, vem);
		}
	}

	[CompilerGenerated]
	private float o__dup101621((LucideIcon Icon, string Label, IslandHit Hit, bool Primary) b)
	{
		return 32f + o__dup101596(vAn, b.Label) + 12f;
	}

	[CompilerGenerated]
	private float v__dup101696(CaptureKind P_0)
	{
		return o__dup101596(vAn, o__dup101378(P_0)) + 20f;
	}

	[CompilerGenerated]
	internal static SKRect o__dup101622(int P_0, ref C P_1)
	{
		return SKRect.Create(P_1.Rnr + (float)(P_0 % 3) * (P_1.RnT + 8f), P_1.Rnq.Top + (float)(P_0 / 3) * (P_1.Rni + 8f), P_1.RnT, P_1.Rni);
	}

	[CompilerGenerated]
	internal static string o__dup101623(bool P_0, bool P_1)
	{
		if (P_1)
		{
			if (!P_0)
			{
				return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GZ());
			}
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iO());
		}
		return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GN());
	}

	[CompilerGenerated]
	private void o__dup101624(SKColor P_0, ref M P_1)
	{
		XM.o__dup101902(P_1.Rnb, P_1.Rnj, P_1.Rnn.MidX, P_1.Rnn.Bottom - 17f, 18f, P_0.WithAlpha((byte)(255f * P_1.RnJ * P_1.Rnm)));
		vem.Color = P_0.WithAlpha((byte)(240f * P_1.RnJ * P_1.Rnm));
		o__dup101595(P_1.Rnb, P_1.RnG, P_1.Rnn.MidX, P_1.Rnn.Top + 19f, SKTextAlign.Center, P_1.RnP ? vdR : vAn, vem);
	}

	[CompilerGenerated]
	private float o__dup101625((string Label, double Share) r)
	{
		return o__dup101596(vAn, r.Label);
	}

	[CompilerGenerated]
	private bool R__dup101727(Bv P_0)
	{
		return P_0.R() > vfP;
	}

	[CompilerGenerated]
	private string o__dup101626(float P_0, float? P_1)
	{
		if (P_1.HasValue)
		{
			float valueOrDefault = P_1.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iP());
			defaultInterpolatedStringHandler.AppendFormatted(global::v.vl.o(valueOrDefault, M__dup101809()));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler2.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	[CompilerGenerated]
	private float l__dup101805(string P_0)
	{
		return o__dup101596(vdR, P_0);
	}
}
public  struct Xe(IReadOnlyList<Bm> P_0, string P_1, bool P_2, bool P_3) : IEquatable<Xe>
{
	[CompilerGenerated]
	private  IReadOnlyList<Bm> vUc = P_0;

	[CompilerGenerated]
	private  string vUh = P_1;

	[CompilerGenerated]
	private  bool vUI = P_2;

	[CompilerGenerated]
	private  bool vUu = P_3;

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Bm> o()
	{
		return vUc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<Bm> P_0)
	{
		vUc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vUh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vUh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vUI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vUI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vUu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vUu = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkl());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkC());
		P_0.Append(o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkM());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWJ());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkD());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xe P_0, Xe P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xe P_0, Xe P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<IReadOnlyList<Bm>>.Default.GetHashCode(vUc) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vUh)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUI)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUu);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xe)
		{
			return Equals((Xe)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xe P_0)
	{
		if (EqualityComparer<IReadOnlyList<Bm>>.Default.Equals(vUc, P_0.vUc) && EqualityComparer<string>.Default.Equals(vUh, P_0.vUh) && EqualityComparer<bool>.Default.Equals(vUI, P_0.vUI))
		{
			return EqualityComparer<bool>.Default.Equals(vUu, P_0.vUu);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<Bm> P_0, out string P_1, out bool P_2, out bool P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
