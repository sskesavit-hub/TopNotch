using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using E;
using Microsoft.Win32;
using N;
using NotchPixel;
using NotchPixel.Core.Agents;
using NotchPixel.Core.Deck;
using NotchPixel.Core.Diagnostics;
using NotchPixel.Core.Integrations;
using NotchPixel.Core.Rules;
using NotchPixel.Core.Store;
using NotchPixel.Core.Taskbar;
using NotchPixel.Core.Widgets;
using NotchPixel.Platform;
using NotchPixel.Scene;
using NotchPixel.Services;
using NotchPixel.Taskbar;
using Q;
using R;
using SkiaSharp;
using Windows.Devices.Radios;
using X;
using Z;
using k;
using o;
using v;

namespace W;

internal sealed class Ww : IDisposable
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  BQ vPx;

		[CompilerGenerated]
		private  Action? vPp;

		[CompilerGenerated]
		private  bool vPg;

		[CompilerGenerated]
		private Type QUz
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public Action? QUG
		{
			[CompilerGenerated]
			get
			{
				return vPp;
			}
			[CompilerGenerated]
			set
			{
				vPp = value;
			}
		}

		public o(BQ P_0, Action? OnClick, bool P_2 = false)
		{
			vPx = P_0;
			vPp = OnClick;
			vPg = P_2;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public BQ v()
		{
			return vPx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102835(BQ P_0)
		{
			vPx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Q()
		{
			return vPg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102836(bool P_0)
		{
			vPg = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUD());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup102837(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup102837(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hi());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUF());
			P_0.Append(QUG);
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUx());
			P_0.Append(Q().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(QUz) * -1521134295 + EqualityComparer<BQ>.Default.GetHashCode(vPx)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(vPp)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vPg);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o);
		}

		[CompilerGenerated]
		public bool Equals(o? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && QUz == P_0.QUz && EqualityComparer<BQ>.Default.Equals(vPx, P_0.vPx) && EqualityComparer<Action>.Default.Equals(vPp, P_0.vPp))
				{
					return EqualityComparer<bool>.Default.Equals(vPg, P_0.vPg);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o E()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			vPx = P_0.vPx;
			vPp = P_0.vPp;
			vPg = P_0.vPg;
		}

		[CompilerGenerated]
		public void o__dup102838(out BQ P_0, out Action? OnClick, out bool P_2)
		{
			P_0 = v();
			OnClick = QUG;
			P_2 = Q();
		}
	}

	private sealed class v : IEquatable<v>
	{
		[CompilerGenerated]
		private  HudKind vPa;

		[CompilerGenerated]
		private  float vPe;

		[CompilerGenerated]
		private  string vPt;

		[CompilerGenerated]
		private Type QUP
		{
			[CompilerGenerated]
			get
			{
				return typeof(v);
			}
		}

		public v(HudKind P_0, float P_1, string P_2)
		{
			vPa = P_0;
			vPe = P_1;
			vPt = P_2;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public HudKind v__dup102839()
		{
			return vPa;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(HudKind P_0)
		{
			vPa = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float R()
		{
			return vPe;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			vPe = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string Q()
		{
			return vPt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(string P_0)
		{
			vPt = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUp());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hK());
			P_0.Append(v__dup102839().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUg());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yB());
			P_0.Append((object?)Q());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v? P_0, v? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v? P_0, v? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(QUP) * -1521134295 + EqualityComparer<HudKind>.Default.GetHashCode(vPa)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vPe)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vPt);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as v);
		}

		[CompilerGenerated]
		public bool Equals(v? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && QUP == P_0.QUP && EqualityComparer<HudKind>.Default.Equals(vPa, P_0.vPa) && EqualityComparer<float>.Default.Equals(vPe, P_0.vPe))
				{
					return EqualityComparer<string>.Default.Equals(vPt, P_0.vPt);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public v E()
		{
			return new v(this);
		}

		[CompilerGenerated]
		private v(v P_0)
		{
			vPa = P_0.vPa;
			vPe = P_0.vPe;
			vPt = P_0.vPt;
		}

		[CompilerGenerated]
		public void o(out HudKind P_0, out float P_1, out string P_2)
		{
			P_0 = v__dup102839();
			P_1 = R();
			P_2 = Q();
		}
	}

	internal sealed class R : IEquatable<R>
	{
		[CompilerGenerated]
		private  DeckAction vPw;

		[CompilerGenerated]
		private  string vPf;

		[CompilerGenerated]
		private readonly byte[]? vPA;

		[CompilerGenerated]
		private Type Qco
		{
			[CompilerGenerated]
			get
			{
				return typeof(R);
			}
		}

		public byte[]? Qcv
		{
			[CompilerGenerated]
			get
			{
				return vPA;
			}
			[CompilerGenerated]
			init
			{
				vPA = value;
			}
		}

		public R(DeckAction P_0, string P_1, byte[]? Icon)
		{
			vPw = P_0;
			vPf = P_1;
			vPA = Icon;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public DeckAction v()
		{
			return vPw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(DeckAction P_0)
		{
			vPw = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R__dup102840()
		{
			return vPf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(string P_0)
		{
			vPf = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUa());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NV());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUe());
			P_0.Append((object?)R__dup102840());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
			P_0.Append(Qcv);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(R? P_0, R? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(R? P_0, R? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(Qco) * -1521134295 + EqualityComparer<DeckAction>.Default.GetHashCode(vPw)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vPf)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(vPA);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as R);
		}

		[CompilerGenerated]
		public bool Equals(R? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qco == P_0.Qco && EqualityComparer<DeckAction>.Default.Equals(vPw, P_0.vPw) && EqualityComparer<string>.Default.Equals(vPf, P_0.vPf))
				{
					return EqualityComparer<byte[]>.Default.Equals(vPA, P_0.vPA);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public R E()
		{
			return new R(this);
		}

		[CompilerGenerated]
		private R(R P_0)
		{
			vPw = P_0.vPw;
			vPf = P_0.vPf;
			vPA = P_0.vPA;
		}

		[CompilerGenerated]
		public void o(out DeckAction P_0, out string P_1, out byte[]? Icon)
		{
			P_0 = v();
			P_1 = R__dup102840();
			Icon = Qcv;
		}
	}

	private sealed class Q(Ww P_0) : ES
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class o
		{
			public static readonly o QeL = new o();

			public static Func<Ww.R, DeckAction> Qey;

			public static Func<(DeckAppChoice Choice, string Path), DeckAppChoice> Qer;

			internal DeckAction o__dup102861(Ww.R P_0)
			{
				return P_0.v();
			}

			internal DeckAppChoice o__dup102862((DeckAppChoice Choice, string Path) c)
			{
				return c.Choice;
			}
		}

		[CompilerGenerated]
		private sealed class v
		{
			public Ww.Q QeT;

			public double Qeq;

			internal void o()
			{
				QeT.vPd.Ui.o((float)Qeq);
			}
		}

		[CompilerGenerated]
		private sealed class R
		{
			public Ww.Q Qei;

			public double Qeb;

			internal void o()
			{
				Qei.vPd.UT.o__dup101864(Qeb);
			}
		}

		[CompilerGenerated]
		private sealed class Q__dup101204
		{
			public string Qej;

			internal bool o(Ww.R P_0)
			{
				return P_0.v().Id == Qej;
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public IReadOnlyList<Ww.R> Qen;

			internal bool o((DeckAppChoice Choice, string Path) c)
			{
				return !Qen.Any((Ww.R P_0) => string.Equals(P_0.R__dup102840(), c.Path, StringComparison.OrdinalIgnoreCase) || string.Equals(P_0.v().Label, c.Choice.Name, StringComparison.OrdinalIgnoreCase));
			}
		}

		[CompilerGenerated]
		private sealed class W
		{
			public (DeckAppChoice Choice, string Path) QeJ;

			internal bool o(Ww.R P_0)
			{
				if (!string.Equals(P_0.R__dup102840(), QeJ.Path, StringComparison.OrdinalIgnoreCase))
				{
					return string.Equals(P_0.v().Label, QeJ.Choice.Name, StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
		}

		[CompilerGenerated]
		private sealed class k
		{
			public string Qem;

			public string Qez;

			internal bool o((DeckAppChoice Choice, string Path) c)
			{
				return c.Choice.Id == Qem;
			}

			internal byte[] o()
			{
				return Ww.k__dup102660(Qez);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string QeG;

			public string QeP;

			internal bool o((DeckAppChoice Choice, string Path) c)
			{
				return c.Choice.Id == QeG;
			}

			internal IReadOnlyList<string> o(IReadOnlyList<string> P_0)
			{
				int num = 0;
				string[] array = new string[1 + P_0.Count];
				foreach (string item in P_0)
				{
					array[num] = item;
					num++;
				}
				array[num] = QeP;
				return new _003C_003Ez__ReadOnlyArray<string>(array);
			}
		}

		[CompilerGenerated]
		private sealed class X
		{
			public string Qto;

			public Ww.R Qtv;

			public Func<string, bool> QtR;

			internal bool o(Ww.R P_0)
			{
				return P_0.v().Id == Qto;
			}

			internal IReadOnlyList<string> o(IReadOnlyList<string> P_0)
			{
				List<string> list = new List<string>();
				list.AddRange(P_0.Where((string text) => !string.Equals(text, Qtv.R__dup102840(), StringComparison.OrdinalIgnoreCase)));
				return new _003C_003Ez__ReadOnlyList<string>(list);
			}

			internal bool o(string P_0)
			{
				return !string.Equals(P_0, Qtv.R__dup102840(), StringComparison.OrdinalIgnoreCase);
			}
		}

		[CompilerGenerated]
		private sealed class Z
		{
			public Ww.Q QtQ;

			public string QtE;

			internal void o()
			{
				QtQ.vPd.cC.Z();
			}

			internal void v()
			{
				QtQ.vPd.o__dup102535(CaptureKind.Snip);
			}

			internal bool o(Ww.R P_0)
			{
				return P_0.v().Id == QtE;
			}
		}

		[CompilerGenerated]
		private Ww vPd = P_0;

		[SpecialName]
		string ES.o()
		{
			return Environment.MachineName;
		}

		[SpecialName]
		string ES.v()
		{
			SKColor sKColor = XH.o(vPd.cA.p(), vPd.cA.g()).E();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BL());
			defaultInterpolatedStringHandler.AppendFormatted(sKColor.Red, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
			defaultInterpolatedStringHandler.AppendFormatted(sKColor.Green, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
			defaultInterpolatedStringHandler.AppendFormatted(sKColor.Blue, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		[SpecialName]
		IReadOnlyList<DeckAction> ES.R()
		{
			Task.WaitAny(new Task[1] { vPd.If }, 1500);
			List<DeckAction> list = new List<DeckAction>();
			list.AddRange(vPd.Iw.Select((Ww.R P_0) => P_0.v()));
			return new _003C_003Ez__ReadOnlyList<DeckAction>(list);
		}

		DeckStatus ES.Q()
		{
			return vPd.IA;
		}

		void ES.o(string P_0)
		{
			if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUt())
			{
				Xz.v__dup102385();
			}
			else
			{
				if (Z__dup102855(P_0))
				{
					return;
				}
				IReadOnlyList<ushort> readOnlyList = Ec.o__dup174(P_0);
				if (readOnlyList != null)
				{
					XG.v__dup100831();
					Zp.o__dup100762(readOnlyList.ToArray());
					return;
				}
				string text = P_0;
				if (text != null)
				{
					switch (text.Length)
					{
					case 9:
						switch (text[0])
						{
						case 'g':
							if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUf()))
							{
								break;
							}
							vPd.o__dup102487(vPd.vI__dup102803);
							return;
						case 'w':
							if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUA()))
							{
								break;
							}
							vPd.o__dup102487(() =>
							{
								vPd.o__dup102535(CaptureKind.Snip);
							});
							return;
						case 's':
							if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUd()))
							{
								break;
							}
							XG.E__dup100840();
							return;
						}
						break;
					case 11:
						switch (text[0])
						{
						case 'g':
							if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUO()))
							{
								break;
							}
							vPd.o__dup102487(vPd.vS__dup102805);
							return;
						case 's':
							if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUH()))
							{
								break;
							}
							XG.W();
							return;
						}
						break;
					case 6:
						if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUw()))
						{
							break;
						}
						vPd.o__dup102487(() =>
						{
							vPd.cC.Z();
						});
						return;
					case 10:
						if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUU()))
						{
							break;
						}
						XG.R__dup100836();
						return;
					case 8:
						if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUc()))
						{
							break;
						}
						XG.Q__dup100838();
						return;
					case 12:
						if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUh()))
						{
							break;
						}
						XG.k();
						return;
					}
				}
				Ww.R r2 = vPd.Iw.FirstOrDefault((Ww.R r3) => r3.v().Id == P_0);
				if ((object)r2 != null)
				{
					kT.o__dup102012(new kr(r2.R__dup102840(), r2.v().Label, null));
				}
			}
		}

		void ES.o(int P_0, int P_1)
		{
			XG.o__dup100819(P_0, P_1);
		}

		void ES.v(string P_0)
		{
			XG.v__dup100832(P_0);
		}

		void ES.R(string P_0)
		{
			XG.R__dup100835(P_0);
		}

		void ES.Q(string P_0)
		{
			XG.Q__dup100837(P_0);
		}

		void ES.o(int P_0)
		{
			XG.v__dup100833(P_0);
		}

		void ES.E(string P_0)
		{
			XG.E__dup100839(P_0);
		}

		void ES.o(double P_0)
		{
			vPd.o__dup102487(() =>
			{
				vPd.Ui.o((float)P_0);
			});
		}

		void ES.v(double P_0)
		{
			vPd.o__dup102487(() =>
			{
				vPd.UT.o__dup101864(P_0);
			});
		}

		byte[]? ES.E()
		{
			return vPd.Id;
		}

		private bool Z__dup102855(string P_0)
		{
			if ((!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUI()) && !(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUu()) && !(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUS()) && !(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUK())) || 1 == 0)
			{
				return false;
			}
			kj kj2 = vPd.UT.o__dup101859();
			string text = Xz.o__dup102372();
			if (!((P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUK()) ? Es.o(text, kj2.v(), kj2.W()) : Es.o(text, kj2.v())))
			{
				return false;
			}
			if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUu()))
			{
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUS())
				{
					vPd.UT.W__dup101887();
				}
				else
				{
					vPd.UT.Q__dup101883();
				}
			}
			else
			{
				vPd.UT.E__dup101885();
			}
			return true;
		}

		byte[]? ES.W(string P_0)
		{
			return vPd.Iw.FirstOrDefault((Ww.R r2) => r2.v().Id == P_0)?.Qcv;
		}

		IReadOnlyList<DeckAppChoice> ES.W()
		{
			IReadOnlyList<Ww.R> Qen = vPd.Iw;
			List<DeckAppChoice> list = new List<DeckAppChoice>();
			list.AddRange(from tuple in vPd.vp__dup102789()
				where !Qen.Any((Ww.R P_0) => string.Equals(P_0.R__dup102840(), tuple.Path, StringComparison.OrdinalIgnoreCase) || string.Equals(P_0.v().Label, tuple.Choice.Name, StringComparison.OrdinalIgnoreCase))
				select tuple.Choice);
			return new _003C_003Ez__ReadOnlyList<DeckAppChoice>(list);
		}

		byte[]? ES.k(string P_0)
		{
			string Qez = vPd.vp__dup102789().FirstOrDefault(((DeckAppChoice Choice, string Path) tuple) => tuple.Choice.Id == P_0).Path;
			if (Qez != null)
			{
				return Ww.o__dup102521((Func<byte[]>)(() => Ww.k__dup102660(Qez))).GetAwaiter().GetResult();
			}
			return null;
		}

		void ES.B(string P_0)
		{
			string QeP = vPd.vp__dup102789().FirstOrDefault(((DeckAppChoice Choice, string Path) tuple) => tuple.Choice.Id == P_0).Path;
			if (QeP == null)
			{
				return;
			}
			vPd.o__dup102522((IReadOnlyList<string> readOnlyList) =>
			{
				int num = 0;
				string[] array = new string[1 + readOnlyList.Count];
				foreach (string readOnly in readOnlyList)
				{
					array[num] = readOnly;
					num++;
				}
				array[num] = QeP;
				return new _003C_003Ez__ReadOnlyArray<string>(array);
			});
		}

		void ES.X(string P_0)
		{
			Ww.R Qtv = vPd.Iw.FirstOrDefault((Ww.R r2) => r2.v().Id == P_0);
			if ((object)Qtv == null)
			{
				return;
			}
			vPd.o__dup102522((IReadOnlyList<string> source) =>
			{
				List<string> list = new List<string>();
				list.AddRange(source.Where((string text) => !string.Equals(text, Qtv.R__dup102840(), StringComparison.OrdinalIgnoreCase)));
				return new _003C_003Ez__ReadOnlyList<string>(list);
			});
		}
	}

	private sealed class E : IEquatable<E>
	{
		[CompilerGenerated]
		private  IReadOnlyList<Wc> vPO;

		[CompilerGenerated]
		private  IReadOnlyList<global::v.vy> vPH;

		[CompilerGenerated]
		private  IReadOnlyDictionary<string, string> vPU;

		[CompilerGenerated]
		private Type QcR
		{
			[CompilerGenerated]
			get
			{
				return typeof(E);
			}
		}

		public E(IReadOnlyList<Wc> P_0, IReadOnlyList<global::v.vy> P_1, IReadOnlyDictionary<string, string> P_2)
		{
			vPO = P_0;
			vPH = P_1;
			vPU = P_2;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<Wc> v()
		{
			return vPO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(IReadOnlyList<Wc> P_0)
		{
			vPO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<global::v.vy> R()
		{
			return vPH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(IReadOnlyList<global::v.vy> P_0)
		{
			vPH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyDictionary<string, string> Q()
		{
			return vPU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(IReadOnlyDictionary<string, string> P_0)
		{
			vPU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUV());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUs());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUY());
			P_0.Append(R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUL());
			P_0.Append(Q());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(E? P_0, E? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(E? P_0, E? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(QcR) * -1521134295 + EqualityComparer<IReadOnlyList<Wc>>.Default.GetHashCode(vPO)) * -1521134295 + EqualityComparer<IReadOnlyList<global::v.vy>>.Default.GetHashCode(vPH)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(vPU);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as E);
		}

		[CompilerGenerated]
		public bool Equals(E? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && QcR == P_0.QcR && EqualityComparer<IReadOnlyList<Wc>>.Default.Equals(vPO, P_0.vPO) && EqualityComparer<IReadOnlyList<global::v.vy>>.Default.Equals(vPH, P_0.vPH))
				{
					return EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(vPU, P_0.vPU);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public E E__dup102863()
		{
			return new E(this);
		}

		[CompilerGenerated]
		private E(E P_0)
		{
			vPO = P_0.vPO;
			vPH = P_0.vPH;
			vPU = P_0.vPU;
		}

		[CompilerGenerated]
		public void o(out IReadOnlyList<Wc> P_0, out IReadOnlyList<global::v.vy> P_1, out IReadOnlyDictionary<string, string> P_2)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
		}
	}

	private sealed class W : IEquatable<W>
	{
		[CompilerGenerated]
		private  Wy vPc;

		[CompilerGenerated]
		private  E vPh;

		[CompilerGenerated]
		private  long vPI;

		[CompilerGenerated]
		private  bool vPu;

		[CompilerGenerated]
		private  bool vPS;

		[CompilerGenerated]
		private  int vPK;

		[CompilerGenerated]
		private readonly string? vPV;

		[CompilerGenerated]
		private  kR vPs;

		[CompilerGenerated]
		private  BD vPY;

		[CompilerGenerated]
		private  kG vPL;

		[CompilerGenerated]
		private  bool vPy;

		[CompilerGenerated]
		private  bool vPr;

		[CompilerGenerated]
		private Type QcQ
		{
			[CompilerGenerated]
			get
			{
				return typeof(W);
			}
		}

		public string? QcE
		{
			[CompilerGenerated]
			get
			{
				return vPV;
			}
			[CompilerGenerated]
			init
			{
				vPV = value;
			}
		}

		public W(Wy P_0, E P_1, long P_2, bool P_3, bool P_4, int P_5, string? Timer, kR P_7, BD P_8, kG P_9, bool P_10, bool P_11)
		{
			vPc = P_0;
			vPh = P_1;
			vPI = P_2;
			vPu = P_3;
			vPS = P_4;
			vPK = P_5;
			vPV = Timer;
			vPs = P_7;
			vPY = P_8;
			vPL = P_9;
			vPy = P_10;
			vPr = P_11;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public Wy v()
		{
			return vPc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(Wy P_0)
		{
			vPc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public E R()
		{
			return vPh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(E P_0)
		{
			vPh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long Q()
		{
			return vPI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(long P_0)
		{
			vPI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool E()
		{
			return vPu;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(bool P_0)
		{
			vPu = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool W__dup102864()
		{
			return vPS;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(bool P_0)
		{
			vPS = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int k()
		{
			return vPK;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(int P_0)
		{
			vPK = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public kR X()
		{
			return vPs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(kR P_0)
		{
			vPs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public BD Z()
		{
			return vPY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(BD P_0)
		{
			vPY = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public kG N()
		{
			return vPL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(kG P_0)
		{
			vPL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool l()
		{
			return vPy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(bool P_0)
		{
			vPy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool C()
		{
			return vPr;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(bool P_0)
		{
			vPr = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUy());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUr());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUY());
			P_0.Append(R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUT());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUq());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ez());
			P_0.Append(W__dup102864().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eG());
			P_0.Append(k().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eP());
			P_0.Append((object?)QcE);
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eq());
			P_0.Append(X().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yQ());
			P_0.Append(Z().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUi());
			P_0.Append(N().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tR());
			P_0.Append(l().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUb());
			P_0.Append(C().ToString());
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
			return (((((((((((EqualityComparer<Type>.Default.GetHashCode(QcQ) * -1521134295 + EqualityComparer<Wy>.Default.GetHashCode(vPc)) * -1521134295 + EqualityComparer<Ww.E>.Default.GetHashCode(vPh)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(vPI)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vPu)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vPS)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vPK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vPV)) * -1521134295 + EqualityComparer<kR>.Default.GetHashCode(vPs)) * -1521134295 + EqualityComparer<BD>.Default.GetHashCode(vPY)) * -1521134295 + EqualityComparer<kG>.Default.GetHashCode(vPL)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vPy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vPr);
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
				if ((object)P_0 != null && QcQ == P_0.QcQ && EqualityComparer<Wy>.Default.Equals(vPc, P_0.vPc) && EqualityComparer<Ww.E>.Default.Equals(vPh, P_0.vPh) && EqualityComparer<long>.Default.Equals(vPI, P_0.vPI) && EqualityComparer<bool>.Default.Equals(vPu, P_0.vPu) && EqualityComparer<bool>.Default.Equals(vPS, P_0.vPS) && EqualityComparer<int>.Default.Equals(vPK, P_0.vPK) && EqualityComparer<string>.Default.Equals(vPV, P_0.vPV) && EqualityComparer<kR>.Default.Equals(vPs, P_0.vPs) && EqualityComparer<BD>.Default.Equals(vPY, P_0.vPY) && EqualityComparer<kG>.Default.Equals(vPL, P_0.vPL) && EqualityComparer<bool>.Default.Equals(vPy, P_0.vPy))
				{
					return EqualityComparer<bool>.Default.Equals(vPr, P_0.vPr);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public W M()
		{
			return new W(this);
		}

		[CompilerGenerated]
		private W(W P_0)
		{
			vPc = P_0.vPc;
			vPh = P_0.vPh;
			vPI = P_0.vPI;
			vPu = P_0.vPu;
			vPS = P_0.vPS;
			vPK = P_0.vPK;
			vPV = P_0.vPV;
			vPs = P_0.vPs;
			vPY = P_0.vPY;
			vPL = P_0.vPL;
			vPy = P_0.vPy;
			vPr = P_0.vPr;
		}

		[CompilerGenerated]
		public void o(out Wy P_0, out E P_1, out long P_2, out bool P_3, out bool P_4, out int P_5, out string? Timer, out kR P_7, out BD P_8, out kG P_9, out bool P_10, out bool P_11)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
			P_4 = W__dup102864();
			P_5 = k();
			Timer = QcE;
			P_7 = X();
			P_8 = Z();
			P_9 = N();
			P_10 = l();
			P_11 = C();
		}
	}

	private sealed class k : IEquatable<k>
	{
		[CompilerGenerated]
		private  CardPanel vPT;

		[CompilerGenerated]
		private  bool vPq;

		[CompilerGenerated]
		private Type QcW
		{
			[CompilerGenerated]
			get
			{
				return typeof(k);
			}
		}

		public k(CardPanel P_0, bool P_1)
		{
			vPT = P_0;
			vPq = P_1;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public CardPanel v()
		{
			return vPT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(CardPanel P_0)
		{
			vPT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool R()
		{
			return vPq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(bool P_0)
		{
			vPq = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUj());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUn());
			P_0.Append(v().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUJ());
			P_0.Append(R().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(k? P_0, k? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(k? P_0, k? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(QcW) * -1521134295 + EqualityComparer<CardPanel>.Default.GetHashCode(vPT)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vPq);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as k);
		}

		[CompilerGenerated]
		public bool Equals(k? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && QcW == P_0.QcW && EqualityComparer<CardPanel>.Default.Equals(vPT, P_0.vPT))
				{
					return EqualityComparer<bool>.Default.Equals(vPq, P_0.vPq);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public k Q()
		{
			return new k(this);
		}

		[CompilerGenerated]
		private k(k P_0)
		{
			vPT = P_0.vPT;
			vPq = P_0.vPq;
		}

		[CompilerGenerated]
		public void o(out CardPanel P_0, out bool P_1)
		{
			P_0 = v();
			P_1 = R();
		}
	}

	private sealed class B(int P_0, XE P_1, Queue<k> P_2) : IDisposable
	{
		private bool vPi;

		[CompilerGenerated]
		private readonly int vPb = P_0;

		[CompilerGenerated]
		private readonly XE vPj = P_1;

		[CompilerGenerated]
		private readonly Queue<k> vPn = P_2;

		[SpecialName]
		[CompilerGenerated]
		public int o()
		{
			return vPb;
		}

		[SpecialName]
		[CompilerGenerated]
		public XE v()
		{
			return vPj;
		}

		[SpecialName]
		[CompilerGenerated]
		public Queue<k> R()
		{
			return vPn;
		}

		public void Dispose()
		{
			if (!vPi)
			{
				vPi = true;
				v().Dispose();
			}
		}
	}

	[CompilerGenerated]
	private static class X
	{
		public static Action vPJ;

		public static Action vPm;

		public static Action vPz;

		public static Func<Wf, bool> vPG;

		public static Func<bool, bool> vPP;

		public static Func<bool> Roo;

		public static Func<bool> Rov;

		public static Func<bool> RoR;

		public static Func<Rect> RoQ;

		public static Func<IReadOnlyList<ZX>> RoE;

		public static Action RoW;

		public static Func<Wc, string> Rok;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Z
	{
		public static readonly Z RoB = new Z();

		public static Func<Ey, string> RoX;

		public static Func<KeyValuePair<string, (string Name, double CheckedAt)>, bool> RoZ;

		public static Func<KeyValuePair<string, (string Name, double CheckedAt)>, string> RoN;

		public static Func<KeyValuePair<string, (string Name, double CheckedAt)>, string> Rol;

		public static Func<Ey, bool> RoC;

		public static Func<string, bool> RoM;

		public static Func<WI, WI> RoD;

		public static Func<string, bool> RoF;

		public static Func<string, int> Rox;

		public static Action<XQ> Rop;

		public static Action<XQ> Rog;

		public static Func<Wf, bool> Roa;

		public static Func<Wf, bool> Roe;

		public static Func<WU, string> Rot;

		public static Func<BJ, string> Row;

		public static Func<kW, bool> Rof;

		public static Func<Wf, bool> RoA;

		public static Action<XQ> Rod;

		public static Func<global::o.P, string> RoO;

		public static Func<WI, WI> RoH;

		public static Action<XQ> RoU;

		public static Func<WO, (string, RuleBehaviour)> Roc;

		public static Func<Wf, bool> Roh;

		public static Func<bool> RoI;

		public static Func<WD, string> Rou;

		public static Func<WI, WI> RoS;

		public static Func<WI, WI> RoK;

		public static Func<BU, string> RoV;

		public static Func<Wf, bool> Ros;

		public static Func<Wf, bool> RoY;

		public static Func<Wf, bool> RoL;

		public static Func<Wf, bool> Roy;

		public static Func<Wf, bool> Ror;

		public static Func<Wf, bool> RoT;

		public static Func<Wf, bool> Roq;

		public static Func<Wf, bool> Roi;

		public static Func<Wf, bool> Rob;

		public static Func<Wf, bool> Roj;

		public static Func<kr, bool> Ron;

		public static Func<kr, (string Path, string Label, byte[] Icon)> RoJ;

		public static Func<string, bool> Rom;

		public static Func<R, string> Roz;

		public static Func<global::o.y, string> RoG;

		public static Func<global::o.P, string> RoP;

		public static Func<global::o.P, string> Rvo;

		public static Func<ko, bool> Rvv;

		public static Func<ko, bool> RvR;

		public static Func<Wf, bool> RvQ;

		public static Func<Wf, bool> RvE;

		public static Predicate<Zd> RvW;

		public static Action<XQ> Rvk;

		public static Action<XQ> RvB;

		public static Action<XQ> RvX;

		public static Func<Wf, bool> RvZ;

		public static Action RvN;

		public static Func<kw, bool> Rvl;

		public static Func<kw, DateTimeOffset> RvC;

		public static Func<kw, string> RvM;

		public static Func<kw, bool> RvD;

		public static Func<Wf, bool> RvF;

		public static Func<Wf, bool> Rvx;

		public static Func<Wf, bool> Rvp;

		public static Func<Wf, bool> Rvg;

		public static Func<Wf, bool> Rva;

		public static Func<global::v.vr, bool> Rve;

		public static Func<global::v.vr, string> Rvt;

		public static Func<global::v.vr, bool> Rvw;

		public static Func<global::v.vL, string> Rvf;

		public static Func<global::v.vL, nint> RvA;

		public static Func<global::v.vy, string> Rvd;

		public static Func<Zu, bool> RvO;

		public static Func<WY, WY> RvH;

		public static Func<Wc, string> RvU;

		public static Func<Wc, string> Rvc;

		public static Func<Wc, string> Rvh;

		public static Func<string, bool> RvI;

		public static Func<Wf, bool> Rvu;

		public static Func<CardPanel, bool> RvS;

		public static Func<CardPanel, CardPanel> RvK;

		public static Func<CardPanel, k> RvV;

		public static Func<Wf, bool> Rvs;

		public static Func<Wf, bool> RvY;

		public static Func<Wf, bool> RvL;

		public static Func<Wf, bool> Rvy;

		public static Func<WidgetTiles, bool> Rvr;

		public static Func<Wf, bool> RvT;

		public static Func<Wf, bool> Rvq;

		public static Func<WS, WidgetTiles> Rvi;

		public static Func<WidgetTiles, bool> Rvb;

		public static Func<WidgetTiles, double> Rvj;

		public static Func<WI, WI> Rvn;

		internal string o(Ey P_0)
		{
			return P_0.Z();
		}

		internal bool o(KeyValuePair<string, (string Name, double CheckedAt)> n)
		{
			return n.Value.Name.Length > 0;
		}

		internal string v(KeyValuePair<string, (string Name, double CheckedAt)> n)
		{
			return n.Key;
		}

		internal string R(KeyValuePair<string, (string Name, double CheckedAt)> n)
		{
			return n.Value.Name;
		}

		internal bool v(Ey P_0)
		{
			return P_0.R() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.K();
		}

		internal bool o(string P_0)
		{
			return P_0.Length > 0;
		}

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.vg(!P_0.QR());
			return wI;
		}

		internal bool v(string P_0)
		{
			int result;
			return int.TryParse(P_0, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
		}

		internal int R(string P_0)
		{
			return int.Parse(P_0, CultureInfo.InvariantCulture);
		}

		internal void o(XQ P_0)
		{
			P_0.g(true);
		}

		internal void v(XQ P_0)
		{
			P_0.g(true);
		}

		internal bool o(Wf P_0)
		{
			if (P_0.R())
			{
				return !P_0.H();
			}
			return false;
		}

		internal bool v(Wf P_0)
		{
			if (P_0.R())
			{
				return P_0.W().B();
			}
			return false;
		}

		internal string o(WU P_0)
		{
			return P_0.R();
		}

		internal string o(BJ P_0)
		{
			return P_0.Q();
		}

		internal bool o(kW P_0)
		{
			if (P_0.Q())
			{
				return P_0.R().HasValue;
			}
			return false;
		}

		internal bool R(Wf P_0)
		{
			return P_0.Q().o() == IslandMode.Expanded;
		}

		internal void R(XQ P_0)
		{
			P_0.u(false);
		}

		internal string o(global::o.P P_0)
		{
			return P_0.R();
		}

		internal WI v(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.h(!P_0.vg());
			return wI;
		}

		internal void Q(XQ P_0)
		{
			P_0.c(false);
		}

		internal (string, RuleBehaviour) o(WO P_0)
		{
			return (P_0.v(), (RuleBehaviour)P_0.R());
		}

		internal bool Q(Wf P_0)
		{
			return P_0.t();
		}

		internal bool o()
		{
			return Zt.Q();
		}

		internal string o(WD P_0)
		{
			return P_0.v();
		}

		internal WI R(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.l(true);
			return wI;
		}

		internal WI Q(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.d(true);
			return wI;
		}

		internal string o(BU P_0)
		{
			return P_0.v();
		}

		internal bool E(Wf P_0)
		{
			return P_0.R();
		}

		internal bool W(Wf P_0)
		{
			if (!P_0.H() && P_0.Q().o() == IslandMode.Expanded)
			{
				return P_0.Q().B() == CardPanel.Call;
			}
			return false;
		}

		internal bool k(Wf P_0)
		{
			if (P_0.Q().B() == CardPanel.Call)
			{
				if (P_0.Q().o() != IslandMode.Expanded)
				{
					return P_0.Q().G();
				}
				return true;
			}
			return false;
		}

		internal bool B(Wf P_0)
		{
			if (P_0.Q().B() == CardPanel.Shelf)
			{
				if (P_0.Q().o() != IslandMode.Expanded)
				{
					return P_0.Q().G();
				}
				return true;
			}
			return false;
		}

		internal bool X(Wf P_0)
		{
			if (!P_0.H())
			{
				return P_0.Q().W();
			}
			return false;
		}

		internal bool Z__dup102865(Wf P_0)
		{
			if (!P_0.H())
			{
				return P_0.Q().W();
			}
			return false;
		}

		internal bool N(Wf P_0)
		{
			return P_0.VU == Occlusion.Fullscreen;
		}

		internal bool l(Wf P_0)
		{
			if (!P_0.H())
			{
				return P_0.E().s();
			}
			return false;
		}

		internal bool C(Wf P_0)
		{
			return P_0.Q().o() == IslandMode.Expanded;
		}

		internal bool M(Wf P_0)
		{
			if (P_0.Q().o() == IslandMode.Expanded)
			{
				return P_0.Q().B() == CardPanel.Chat;
			}
			return false;
		}

		internal bool o(kr P_0)
		{
			return !P_0.E();
		}

		internal (string Path, string Label, byte[] Icon) v(kr P_0)
		{
			using SKData sKData = P_0.QHZ?.Encode(SKEncodedImageFormat.Png, 100);
			return (Path: P_0.v(), Label: P_0.R(), Icon: sKData?.ToArray());
		}

		internal bool Q(string P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0);
		}

		internal string o(R P_0)
		{
			return P_0.R__dup102840();
		}

		internal string o(global::o.y P_0)
		{
			return P_0.v() + P_0.R().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eu());
		}

		internal string v(global::o.P P_0)
		{
			return P_0.v();
		}

		internal string R(global::o.P P_0)
		{
			return P_0.v();
		}

		internal bool o(ko P_0)
		{
			return P_0.Q();
		}

		internal bool v(ko P_0)
		{
			return P_0.Q();
		}

		internal bool D(Wf P_0)
		{
			if (!P_0.H())
			{
				if (P_0.Q().o() != IslandMode.Expanded)
				{
					return P_0.Q().T() > 0.01f;
				}
				return true;
			}
			return false;
		}

		internal bool F(Wf P_0)
		{
			if (!P_0.H())
			{
				if (P_0.Q().o() != IslandMode.Expanded)
				{
					return !P_0.Q().G();
				}
				return false;
			}
			return true;
		}

		internal bool o(Zd P_0)
		{
			return P_0.v() == 16;
		}

		internal void E(XQ P_0)
		{
			P_0.k(CardPanel.Clipboard);
		}

		internal void W(XQ P_0)
		{
			P_0.k(CardPanel.Widgets);
		}

		internal void k(XQ P_0)
		{
			P_0.W(false);
		}

		internal bool x(Wf P_0)
		{
			return P_0.Q().i() < 0.001f;
		}

		internal void v()
		{
			Ww.X__dup102672(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ej());
		}

		internal bool o(kw P_0)
		{
			if (!P_0.N())
			{
				return !P_0.l();
			}
			return false;
		}

		internal DateTimeOffset v(kw P_0)
		{
			return P_0.Q();
		}

		internal string R(kw P_0)
		{
			return P_0.v();
		}

		internal bool Q(kw P_0)
		{
			return P_0.E();
		}

		internal bool p(Wf P_0)
		{
			if (P_0.Q().o() != IslandMode.Expanded)
			{
				return P_0.Q().G();
			}
			return true;
		}

		internal bool g(Wf P_0)
		{
			return P_0.Q().o() == IslandMode.Expanded;
		}

		internal bool a(Wf P_0)
		{
			return P_0.K();
		}

		internal bool e(Wf P_0)
		{
			if (!P_0.H() && P_0.Q().W())
			{
				return !P_0.W().v();
			}
			return false;
		}

		internal bool t(Wf P_0)
		{
			if (P_0.VU != Occlusion.Fullscreen && !P_0.W().v() && !P_0.W().k())
			{
				return P_0.Q().W();
			}
			return true;
		}

		internal bool o(global::v.vr P_0)
		{
			return P_0.W();
		}

		internal string v(global::v.vr P_0)
		{
			return P_0.v();
		}

		internal bool R(global::v.vr P_0)
		{
			return P_0.W();
		}

		internal string o(global::v.vL P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AT());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.v(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUm());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.E());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUz());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.W());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		internal nint v(global::v.vL P_0)
		{
			return P_0.v();
		}

		internal string o(global::v.vy P_0)
		{
			return P_0.R();
		}

		internal bool o(Zu P_0)
		{
			return (P_0.vrG & 1) != 0;
		}

		internal WY o(WY P_0)
		{
			WY wY = P_0.W();
			wY.o(true);
			return wY;
		}

		internal string o(Wc P_0)
		{
			return P_0.v();
		}

		internal string v(Wc P_0)
		{
			return P_0.v();
		}

		internal string R(Wc P_0)
		{
			return P_0.v();
		}

		internal bool E(string P_0)
		{
			return P_0.Length > 0;
		}

		internal bool w(Wf P_0)
		{
			return P_0.VU == Occlusion.Fullscreen;
		}

		internal bool o(CardPanel P_0)
		{
			if (P_0 == CardPanel.Media || P_0 == CardPanel.Widgets)
			{
				return true;
			}
			return false;
		}

		internal CardPanel v(CardPanel P_0)
		{
			return P_0;
		}

		internal k R(CardPanel P_0)
		{
			return new k(P_0, false);
		}

		internal bool f(Wf P_0)
		{
			if (P_0.Q().o() == IslandMode.Expanded)
			{
				return P_0.Q().B() == CardPanel.Widgets;
			}
			return false;
		}

		internal bool A(Wf P_0)
		{
			return P_0.VU == Occlusion.Fullscreen;
		}

		internal bool d(Wf P_0)
		{
			return P_0.W().k();
		}

		internal bool O(Wf P_0)
		{
			if (P_0.Q().o() == IslandMode.Expanded)
			{
				return P_0.Q().B() == CardPanel.Widgets;
			}
			return false;
		}

		internal bool o(WidgetTiles P_0)
		{
			switch (P_0)
			{
			case WidgetTiles.Website:
			case WidgetTiles.Ping:
			case WidgetTiles.PlayTime:
			case WidgetTiles.ScreenTime:
			case WidgetTiles.Progress:
				return true;
			default:
				return false;
			}
		}

		internal bool H(Wf P_0)
		{
			if (P_0.Q().o() == IslandMode.Expanded)
			{
				return P_0.Q().B() == CardPanel.Widgets;
			}
			return false;
		}

		internal bool U(Wf P_0)
		{
			return P_0.VU == Occlusion.Fullscreen;
		}

		internal WidgetTiles o(WS P_0)
		{
			if (!Enum.TryParse<WidgetTiles>(P_0.v(), out var result))
			{
				return WidgetTiles.None;
			}
			return result;
		}

		internal bool v(WidgetTiles P_0)
		{
			return P_0 != WidgetTiles.None;
		}

		internal double R(WidgetTiles P_0)
		{
			return Ww.o__dup102567(P_0, true);
		}

		internal WI E(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.o__dup100315(Array.Empty<WS>());
			return wI;
		}

		internal string? R()
		{
			try
			{
				RegionInfo currentRegion = RegionInfo.CurrentRegion;
				TimeZoneInfo local = TimeZoneInfo.Local;
				if (local.HasIanaId)
				{
					return global::o.S.o__dup136(local.Id, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
				if (!TimeZoneInfo.TryConvertWindowsIdToIanaId(local.Id, out string ianaId))
				{
					return null;
				}
				string text = (TimeZoneInfo.TryConvertWindowsIdToIanaId(local.Id, currentRegion.TwoLetterISORegionName, out string ianaId2) ? ianaId2 : ianaId);
				return global::o.S.o__dup136(text, (text != ianaId) ? currentRegion.EnglishName : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException) ? true : false)
			{
				return null;
			}
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public int RvJ;

		public QC[] Rvm;

		public Timer Rvz;

		public Ww RvG;

		public Action RvP;

		internal void o(object? P_0)
		{
			if (RvJ >= Rvm.Length)
			{
				Rvz?.Dispose();
				return;
			}
			kg ux = RvG.Ux;
			QC qC = Rvm[RvJ++].Z();
			qC.o(DateTimeOffset.Now);
			ux.o__dup100848(qC);
		}

		internal void o()
		{
			RvG.o__dup102487(() =>
			{
				RvG.o__dup102495((XQ P_0) =>
				{
					P_0.g(true);
				});
				RvG.M__dup102695();
			});
		}

		internal void v()
		{
			RvG.o__dup102495((XQ P_0) =>
			{
				P_0.g(true);
			});
			RvG.M__dup102695();
		}

		internal void R()
		{
			RvG.o__dup102495((XQ P_0) =>
			{
				P_0.g(true);
			});
		}
	}

	[CompilerGenerated]
	private sealed class l
	{
		public bool RRo;

		public Ww RRv;

		internal void o()
		{
			if (RRo)
			{
				CultureInfo.CurrentCulture.ClearCachedData();
				foreach (Wf item in RRv.Ur)
				{
					item.Q().Q(Ww.o__dup102489(RRv.cA, item));
				}
			}
			foreach (Wf item2 in RRv.Ur)
			{
				RRv.R__dup102615(item2);
			}
			XL.v();
			RRv.hf = true;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public BluetoothEvent RRR;

		public kW RRQ;

		public Ww RRE;

		internal void o()
		{
			RRE.o__dup102498(RRR, RRQ);
		}
	}

	[CompilerGenerated]
	private sealed class M
	{
		public IReadOnlyList<QE> RRW;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.o__dup100319(RRW);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public string RRk;

		public string RRB;

		public string RRX;

		public Func<WU, bool> RRZ;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			List<WU> list = new List<WU>();
			list.AddRange(from wU in P_0.Rh()
				where wU.R() != RRk
				select wU);
			list.Add(new WU(RRB, RRk, RRX));
			wI.o__dup100318(new _003C_003Ez__ReadOnlyList<WU>(list));
			return wI;
		}

		internal bool o(WU P_0)
		{
			return P_0.R() != RRk;
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public Qo RRN;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.s(RRN.v__dup378());
			wI.E(RRN.R__dup386());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class x
	{
		public (AgentKind Agent, string SessionId) RRl;

		public int RRC;

		internal bool o(Ey P_0)
		{
			if (P_0.v() == RRl.Agent)
			{
				return P_0.R() == RRl.SessionId;
			}
			return false;
		}

		internal bool v(Ey P_0)
		{
			if (P_0.v() == RRl.Agent)
			{
				return P_0.X() == RRC;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public Ww RRM;

		public int RRD;

		internal async Task? o()
		{
			bool flag = RRM.o__dup102461(RRD);
			if (flag)
			{
				flag = await Xm.o__dup101915(RRD).ConfigureAwait(continueOnCapturedContext: false);
			}
			bool RRF = flag;
			string RRx = (RRF ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : ZA.v__dup100074(RRD));
			RRM.o__dup102487(() =>
			{
				if (RRM.HS == RRD)
				{
					RRM.Hs = RRF;
					RRM.HY = RRx;
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public bool RRF;

		public string RRx;

		public p RRp;

		internal void o()
		{
			if (RRp.RRM.HS == RRp.RRD)
			{
				RRp.RRM.Hs = RRF;
				RRp.RRM.HY = RRx;
			}
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public Ww RRg;

		public Timer RRa;

		public Action RRe;

		public Action RRt;

		internal void o(object? P_0)
		{
			try
			{
				RRg.o__dup102487(() =>
				{
					lock (RRg.cY)
					{
						if (RRa != null && RRg.cY.Remove(RRa))
						{
							RRa.Dispose();
						}
					}
					RRe();
				});
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUG() + ex.Message);
			}
		}

		internal void o()
		{
			lock (RRg.cY)
			{
				if (RRa != null && RRg.cY.Remove(RRa))
				{
					RRa.Dispose();
				}
			}
			RRe();
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public Bq RRw;

		public Ww RRf;

		public string RRA;

		public string RRd;

		internal void o()
		{
			try
			{
				EJ RRO = RRw.v();
				RRf.o__dup102487(() =>
				{
					if (!(RRf.HI?.Z() != RRA))
					{
						RRf.Hq = RRw;
						RRf.Hr = RRO;
						RRf.HL = RRd;
					}
				});
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUP() + ex.Message);
			}
			finally
			{
				RRf.HT = false;
				RRf.H__dup102741();
			}
		}
	}

	[CompilerGenerated]
	private sealed class t
	{
		public EJ RRO;

		public e RRH;

		internal void o()
		{
			if (!(RRH.RRf.HI?.Z() != RRH.RRA))
			{
				RRH.RRf.Hq = RRH.RRw;
				RRH.RRf.Hr = RRO;
				RRH.RRf.HL = RRH.RRd;
			}
		}
	}

	[CompilerGenerated]
	private sealed class w
	{
		public int RRU;

		internal void o(XQ P_0)
		{
			P_0.k(RRU);
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public global::o.P RRc;

		public Ww RRh;

		internal WI o(WI P_0)
		{
			RRh.hu.o__dup430(RRc.R(), RRc.Q(), RRc.E());
			RRh.s__dup102756();
			WI wI = P_0.Qa();
			wI.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(RRh.hu.o__dup429().ToArray()));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class A
	{
		public AgentKind RRI;

		public int RRu;

		internal bool o(Ey P_0)
		{
			if (P_0.v() == RRI && P_0.X() == RRu)
			{
				return P_0.E() == AgentState.Waiting;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public string RRS;

		public int RRK;

		public int RRV;

		public Ww RRs;

		public Func<Qt, int, bool> RRY;

		internal async Task? o()
		{
			string RRL = await kf.E__dup100646(RRS);
			RRs.o__dup102487(() =>
			{
				if (RRL == null)
				{
					RRs.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vco()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcv()), null, 0f, NoticeGlyph.None);
				}
				else if (RRs.cv.R__dup100639(RRL))
				{
					RRs.cj = RRL;
					RRs.cn = RRs.cf.Elapsed.TotalSeconds + 2.4;
				}
			});
		}

		internal IReadOnlyList<Qt> o(IReadOnlyList<Qt> P_0)
		{
			return P_0.Where((Qt qt, int num) => num != RRK).ToArray();
		}

		internal bool o(Qt P_0, int P_1)
		{
			return P_1 != RRK;
		}

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.C(RRV);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class O
	{
		public string RRL;

		public d RRy;

		internal void o()
		{
			if (RRL == null)
			{
				RRy.RRs.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vco()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcv()), null, 0f, NoticeGlyph.None);
			}
			else if (RRy.RRs.cv.R__dup100639(RRL))
			{
				RRy.RRs.cj = RRL;
				RRy.RRs.cn = RRy.RRs.cf.Elapsed.TotalSeconds + 2.4;
			}
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public string RRr;

		public Func<WU, bool> RRT;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.o__dup100318((from wU in P_0.Rh()
				where wU.R() != RRr
				select wU).ToArray());
			return wI;
		}

		internal bool o(WU P_0)
		{
			return P_0.R() != RRr;
		}
	}

	[CompilerGenerated]
	private sealed class U
	{
		public string RRq;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.W(RRq);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public Ww RRi;

		public Ey RRb;

		public int RRj;

		internal void o(string P_0)
		{
			RRi.o__dup102487(() =>
			{
				if (!RRi.v__dup102584(RRb.v(), RRj))
				{
					RRi.o__dup102467(RRb.v(), RRj, Eb.o__dup48(P_0));
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public string RRn;

		public c RRJ;

		internal void o()
		{
			if (!RRJ.RRi.v__dup102584(RRJ.RRb.v(), RRJ.RRj))
			{
				RRJ.RRi.o__dup102467(RRJ.RRb.v(), RRJ.RRj, Eb.o__dup48(RRn));
			}
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public Ww RRm;

		public Ey RRz;

		internal void o()
		{
			RRm.UR = RRm.UR.o__dup516(new EL(RRz.v(), RRz.R(), RRz.Q(), AgentSignalKind.Idle, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), DateTimeOffset.Now);
		}
	}

	[CompilerGenerated]
	private sealed class u
	{
		public WI RRG;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.o__dup100314(RRG.vm());
			wI.o__dup100315(RRG.vG());
			wI.o__dup100320(RRG.RS());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class S
	{
		public string RRP;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.o__dup100306(RRP);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class K
	{
		public Ww RQo;

		public Ey RQv;

		internal void o()
		{
			RQo.UR = RQo.UR.o__dup516(new EL(RQv.v(), RQv.R(), RQv.Q(), AgentSignalKind.End, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), DateTimeOffset.Now);
		}
	}

	[CompilerGenerated]
	private sealed class V
	{
		public Wf RQR;

		public XR RQQ;

		public Ww RQE;

		public Action RQW;

		public Action RQk;

		public Action RQB;

		public Action RQX;

		public Action RQZ;

		public Action RQN;

		internal Rect o()
		{
			Zc zc = RQR.d();
			return new Rect(zc.vrd, zc.vrO, zc.vrH - zc.vrd, zc.vrU - zc.vrO);
		}

		internal Rect v()
		{
			Zc zc = RQR.d();
			float num = (float)(zc.vrH - zc.vrd) / Math.Max(1f, RQQ.k());
			float num2 = RQE.cA.V();
			float num3 = RQQ.f() * num * num2;
			float num4 = (RQR.N() + RQQ.i() * num2) * num;
			return new Rect((double)(zc.vrd + zc.vrH) / 2.0 - (double)(num3 / 2f), zc.vrO, num3, num4);
		}

		internal void R()
		{
			RQE.o__dup102487(() =>
			{
				foreach (Wf item in RQE.Ur)
				{
					item.Z(false);
					item.S();
				}
			});
		}

		internal void Q()
		{
			foreach (Wf item in RQE.Ur)
			{
				item.Z(false);
				item.S();
			}
		}

		internal void E()
		{
			RQE.o__dup102487(() =>
			{
				RQR.Q().k(CardPanel.Media);
				RQR.Z(true);
			});
		}

		internal void W()
		{
			RQR.Q().k(CardPanel.Media);
			RQR.Z(true);
		}

		internal void k()
		{
			RQE.o__dup102487(() =>
			{
				RQR.Q().k(CardPanel.Shelf);
				RQR.Z(true);
			});
		}

		internal void B()
		{
			RQR.Q().k(CardPanel.Shelf);
			RQR.Z(true);
		}

		internal void X()
		{
			RQE.o__dup102487(() =>
			{
				RQR.Q().k(CardPanel.Clipboard);
				RQR.Z(true);
			});
		}

		internal void Z()
		{
			RQR.Q().k(CardPanel.Clipboard);
			RQR.Z(true);
		}

		internal void N()
		{
			RQE.o__dup102487(() =>
			{
				foreach (Wf item in RQE.Ur)
				{
					item.Z(false);
					item.S();
				}
			});
		}

		internal void l()
		{
			foreach (Wf item in RQE.Ur)
			{
				item.Z(false);
				item.S();
			}
		}

		internal void C()
		{
			RQE.o__dup102487(() =>
			{
				foreach (Wf item in RQE.Ur)
				{
					item.Z(false);
					item.S();
				}
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcR());
			});
		}

		internal void M()
		{
			foreach (Wf item in RQE.Ur)
			{
				item.Z(false);
				item.S();
			}
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcR());
		}
	}

	[CompilerGenerated]
	private sealed class s
	{
		public Ww RQl;

		public int RQC;

		public bool RQM;

		public AgentKind RQD;

		public IReadOnlyList<Ei> RQF;

		public Action RQx;

		public Action RQp;

		internal async Task? o()
		{
			if (await Xm.o__dup101916(RQC, RQF, () => RQl.o__dup102461(RQC) && (RQM || !RQl.o__dup102466(RQD, RQC))).ConfigureAwait(continueOnCapturedContext: false))
			{
				if (RQx != null)
				{
					RQl.o__dup102487(RQx);
				}
				return;
			}
			RQl.o__dup102487(() =>
			{
				if (RQl.HS == RQC)
				{
					RQl.Hs = (RQl.o__dup102461(RQC) ? RQl.Hs : ((object)false));
				}
				RQl.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcQ()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcE()), null, 0f, NoticeGlyph.Warning);
			});
		}

		internal bool v()
		{
			if (RQl.o__dup102461(RQC))
			{
				if (!RQM)
				{
					return !RQl.o__dup102466(RQD, RQC);
				}
				return true;
			}
			return false;
		}

		internal void R()
		{
			if (RQl.HS == RQC)
			{
				RQl.Hs = (RQl.o__dup102461(RQC) ? RQl.Hs : ((object)false));
			}
			RQl.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcQ()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcE()), null, 0f, NoticeGlyph.Warning);
		}
	}

	[CompilerGenerated]
	private sealed class Y
	{
		public kj RQg;

		public bool RQa;

		internal void o(XQ P_0)
		{
			P_0.H(RQg.v() | RQa);
		}
	}

	[CompilerGenerated]
	private sealed class L
	{
		public IReadOnlyList<string> RQe;

		public Ww RQt;

		internal void o()
		{
			Exception RQA = default;
			try
			{
				StringCollection stringCollection = new StringCollection();
				foreach (string item in RQe)
				{
					stringCollection.Add(item);
				}
				DataObject dataObject = new DataObject();
				dataObject.SetFileDropList(stringCollection);
				Clipboard.SetDataObject(dataObject, copy: true);
				string? text;
				if (RQe.Count != 1)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
					defaultInterpolatedStringHandler.AppendFormatted(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qm()));
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
					defaultInterpolatedStringHandler.AppendFormatted(RQe.Count);
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text = Path.GetFileName(RQe[0]);
				}
				string RQw = text;
				RQt.o__dup102487(() =>
				{
					RQt.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), RQw, null, 0f, NoticeGlyph.Files);
				});
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				RQA = ex;
				return (RQA is ExternalException || RQA is IOException) ? true : false;
			}).Invoke())
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcW() + RQA.Message);
				RQt.o__dup102487(() =>
				{
					RQt.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vck()), RQA.Message, null, 0f, NoticeGlyph.Warning);
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class y
	{
		public string RQw;

		public L RQf;

		internal void o()
		{
			RQf.RQt.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), RQw, null, 0f, NoticeGlyph.Files);
		}
	}

	[CompilerGenerated]
	private sealed class r
	{
		public Exception RQA;

		public L RQd;

		internal void o()
		{
			RQd.RQt.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vck()), RQA.Message, null, 0f, NoticeGlyph.Warning);
		}
	}

	[CompilerGenerated]
	private sealed class T
	{
		public string RQO;

		public Func<Qt, bool> RQH;

		public Func<Qt, bool> RQU;

		internal IReadOnlyList<Qt> o(IReadOnlyList<Qt> P_0)
		{
			if (P_0.Any((Qt qt) => qt.R() == RQO))
			{
				return P_0.Where((Qt qt) => qt.R() != RQO).ToArray();
			}
			int num = 0;
			Qt[] array = new Qt[1 + P_0.Count];
			foreach (Qt item in P_0)
			{
				array[num] = item;
				num++;
			}
			array[num] = new Qt(global::Q.Qw.R__dup530(RQO), RQO);
			return array;
		}

		internal bool o(Qt P_0)
		{
			return P_0.R() == RQO;
		}

		internal bool v(Qt P_0)
		{
			return P_0.R() != RQO;
		}
	}

	[CompilerGenerated]
	private sealed class q
	{
		public Func<IReadOnlyList<Qt>, IReadOnlyList<Qt>> RQc;

		internal WI o(WI P_0)
		{
			IReadOnlyList<Qt> readOnlyList = RQc(P_0.va());
			ZG.o__dup102165(readOnlyList);
			WI wI = P_0.Qa();
			wI.o__dup100312(readOnlyList);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public LiveActivity RQh;

		internal void o(XQ P_0)
		{
			P_0.v(RQh);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public double RQI;

		public double RQu;

		public Ww RQS;

		internal void o(XQ P_0)
		{
			P_0.o(RQI > 0.0, RQS.cS);
		}
	}

	[CompilerGenerated]
	private sealed class j
	{
		public Wf RQK;

		public kj RQV;

		public Xv RQs;

		public XF RQY;

		public DateTimeOffset RQL;

		public b RQy;

		internal void o(SKCanvas P_0)
		{
			RQK.E().o__dup101442(P_0, RQK.X(), RQK.Z(), RQK.Q(), RQV, RQy.RQS.hD, RQs, RQY, RQL, RQy.RQu);
		}
	}

	[CompilerGenerated]
	private sealed class n
	{
		public DateTimeOffset RQr;

		internal Xk o(DeckDevice P_0)
		{
			string id = P_0.Id;
			string name = P_0.Name;
			DateTimeOffset? lastSeen = P_0.LastSeen;
			int num;
			if (lastSeen.HasValue)
			{
				DateTimeOffset valueOrDefault = lastSeen.GetValueOrDefault();
				num = (((RQr - valueOrDefault).TotalSeconds < 6.0) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			return new Xk(id, name, (byte)num != 0);
		}
	}

	[CompilerGenerated]
	private sealed class J
	{
		public Ww RQT;

		public IReadOnlyList<string> RQq;

		public (string Path, string Label, byte[] Icon)[] RQi;

		internal IReadOnlyList<R> o()
		{
			return RQT.Iw = Ww.o__dup102520(RQq, (IReadOnlyList<(string Path, string Label, byte[]? Icon)>)RQi, (IReadOnlyList<R>)Array.Empty<R>());
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct m
	{
		public List<R> RQb;

		public HashSet<string> RQj;
	}

	[CompilerGenerated]
	private sealed class z
	{
		public string RQn;

		internal bool o(R P_0)
		{
			return string.Equals(P_0.R__dup102840(), RQn, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public Wc RQJ;

		internal bool o(R P_0)
		{
			if (!P_0.v().Label.Contains(RQJ.R(), StringComparison.OrdinalIgnoreCase))
			{
				return RQJ.R().Contains(P_0.v().Label, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class P
	{
		public Ww RQm;

		public double RQz;
	}

	[CompilerGenerated]
	private sealed class vo
	{
		public string RQG;

		public P RQP;

		internal void o()
		{
			try
			{
				string REo = Bq.o(RQG);
				RQP.RQm.o__dup102487(() =>
				{
					RQP.RQm.o__dup102469(RQG, REo, RQP.RQz);
				});
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcB() + ex.Message);
			}
			finally
			{
				RQP.RQm.Hz = false;
				RQP.RQm.H__dup102741();
			}
		}
	}

	[CompilerGenerated]
	private sealed class vv
	{
		public string REo;

		public vo REv;

		internal void o()
		{
			REv.RQP.RQm.o__dup102469(REv.RQG, REo, REv.RQP.RQz);
		}
	}

	[CompilerGenerated]
	private sealed class vR<o> where o : notnull
	{
		public TaskCompletionSource<o> RER;

		public Func<o> REQ;

		internal void o__dup102866()
		{
			try
			{
				RER.SetResult(REQ());
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcX() + ex.Message);
				RER.SetException(ex);
			}
		}
	}

	[CompilerGenerated]
	private sealed class vQ
	{
		public int REE;

		internal (DeckAppChoice, string ShellPath) o(ZX P_0)
		{
			return (new DeckAppChoice(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcZ() + REE++, P_0.v()), ShellPath: P_0.R());
		}
	}

	[CompilerGenerated]
	private sealed class vE
	{
		public Func<IReadOnlyList<string>, IReadOnlyList<string>> REW;

		public Ww REk;

		public TaskCompletionSource<IReadOnlyList<string>> REB;

		public IReadOnlyList<R> REX;

		internal void o()
		{
			Func<IReadOnlyList<string>, IReadOnlyList<string>> func = REW;
			object obj = REk.cA.Qdm;
			if (obj == null)
			{
				List<string> list = new List<string>();
				list.AddRange(REk.Iw.Select((R P_0) => P_0.R__dup102840()));
				obj = new _003C_003Ez__ReadOnlyList<string>(list);
			}
			IReadOnlyList<string> readOnlyList = func((IReadOnlyList<string>)obj);
			Ww ww = REk;
			WI wI = REk.cA.Qa();
			wI.Qdm = readOnlyList;
			ww.Q__dup102635(wI);
			REB.SetResult(readOnlyList);
		}

		internal IReadOnlyList<R> v()
		{
			return Ww.o__dup102520(REB.Task.Result, (IReadOnlyList<(string Path, string Label, byte[]? Icon)>)Array.Empty<(string, string, byte[])>(), REX);
		}
	}

	[CompilerGenerated]
	private sealed class vW
	{
		public HashSet<string> REZ;

		public Func<string, bool> REN;

		internal bool o(string P_0)
		{
			return !REZ.Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class vk
	{
		public bool REl;

		internal void o(XQ P_0)
		{
			P_0.U(REl);
		}
	}

	[CompilerGenerated]
	private sealed class vB
	{
		public bool REC;

		internal void o(XQ P_0)
		{
			P_0.A(REC);
		}
	}

	[CompilerGenerated]
	private sealed class vX
	{
		public string REM;

		internal bool o(Bm P_0)
		{
			if (!P_0.v().v().Equals(REM, StringComparison.OrdinalIgnoreCase))
			{
				return P_0.v().Q().Equals(REM, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class vZ
	{
		public string RED;

		public bool REF;

		public string REx;

		public Ww REp;

		public string REg;

		public Action REa;

		internal async Task? o()
		{
			string text = await kb.Q(RED);
			string text2;
			if (REF)
			{
				text2 = vu__dup102804();
			}
			else
			{
				text2 = ((text.Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrs(), text, REx) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrV(), REx));
			}
			REp.o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrY(), Zm.v__dup100570(REg)), text2, () =>
			{
				X__dup102672(RED);
			}, REp.Uy.l() + 4f, NoticeGlyph.Camera);
		}

		internal void v()
		{
			X__dup102672(RED);
		}
	}

	[CompilerGenerated]
	private sealed class vN
	{
		public WI REe;

		internal (int Port, string Password) o()
		{
			BB bB = BB.X();
			if (!bB.v() || !bB.R())
			{
				return (Port: REe.Ra(), Password: REe.QdJ);
			}
			return (Port: bB.Q(), Password: bB.E() ? bB.W() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}

		internal void v()
		{
			WG.o__dup100044(REe.RA());
		}

		internal void R()
		{
			if (REe.u())
			{
				WG.o__dup100044(REe.RA());
			}
			WG.R__dup100049();
		}

		internal void o(XQ P_0)
		{
			P_0.V(global::o.G.v(REe.Rb()).Symbols.Length > 0);
		}
	}

	[CompilerGenerated]
	private sealed class vl
	{
		public string REt;

		public int REw;

		public string REf;

		public Ww REA;

		internal async Task? o()
		{
			string REd = await Bu.o__dup101142(REt, REw);
			if (REd == null)
			{
				return;
			}
			REA.o__dup102487(() =>
			{
				REA.cH.Enqueue((WI P_0) =>
				{
					WI wI = P_0.Qa();
					List<WU> list = new List<WU>();
					list.AddRange(P_0.Rh().Select((WU wU) =>
					{
						if (wU.R() == REt)
						{
							WU wU2 = wU.E();
							wU2.R(REd);
							return wU2;
						}
						return wU;
					}));
					wI.o__dup100318(new _003C_003Ez__ReadOnlyList<WU>(list));
					return wI;
				});
				REA.H__dup102741();
				if (REf.Length > 0 && REf.StartsWith(Bu.o__dup101141(), StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						File.Delete(REf);
					}
					catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcN() + ex.Message);
					}
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class vC
	{
		public string REd;

		public vl REO;

		public Func<WU, WU> REH;

		public Func<WI, WI> REU;

		internal void o()
		{
			REO.REA.cH.Enqueue((WI P_0) =>
			{
				WI wI = P_0.Qa();
				List<WU> list = new List<WU>();
				list.AddRange(P_0.Rh().Select((WU wU) =>
				{
					if (wU.R() == REO.REt)
					{
						WU wU2 = wU.E();
						wU2.R(REd);
						return wU2;
					}
					return wU;
				}));
				wI.o__dup100318(new _003C_003Ez__ReadOnlyList<WU>(list));
				return wI;
			});
			REO.REA.H__dup102741();
			if (REO.REf.Length > 0 && REO.REf.StartsWith(Bu.o__dup101141(), StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					File.Delete(REO.REf);
				}
				catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcN() + ex.Message);
				}
			}
		}

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			List<WU> list = new List<WU>();
			list.AddRange(P_0.Rh().Select((WU wU) =>
			{
				if (wU.R() == REO.REt)
				{
					WU wU2 = wU.E();
					wU2.R(REd);
					return wU2;
				}
				return wU;
			}));
			wI.o__dup100318(new _003C_003Ez__ReadOnlyList<WU>(list));
			return wI;
		}

		internal WU o(WU P_0)
		{
			if (!(P_0.R() == REO.REt))
			{
				return P_0;
			}
			WU wU = P_0.E();
			wU.R(REd);
			return wU;
		}
	}

	[CompilerGenerated]
	private sealed class vM
	{
		public CardPanel REc;

		internal bool o(Wf P_0)
		{
			if (!P_0.H() && P_0.Q().o() == IslandMode.Expanded)
			{
				return P_0.Q().B() == REc;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class vD
	{
		public IReadOnlyList<ko> REh;

		public IReadOnlyList<ko> REI;

		public Ww REu;

		internal void o()
		{
			REu.o__dup102533(REh, REI);
		}
	}

	[CompilerGenerated]
	private sealed class vF
	{
		public ko RES;

		public Ww REK;

		public Xd REV;

		internal void o()
		{
			bool REs = kv.o__dup101909(RES.v());
			REK.o__dup102487(() =>
			{
				if (!REs)
				{
					REK.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WN()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcl(), RES.R()), null, 0f, NoticeGlyph.Warning);
				}
				else if (REV.o() == DevicePickerKind.Input)
				{
					REK.hl = true;
				}
				REK.ut = 0.0;
			});
		}
	}

	[CompilerGenerated]
	private sealed class vx
	{
		public bool REs;

		public vF REY;

		internal void o()
		{
			if (!REs)
			{
				REY.REK.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WN()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcl(), REY.RES.R()), null, 0f, NoticeGlyph.Warning);
			}
			else if (REY.REV.o() == DevicePickerKind.Input)
			{
				REY.REK.hl = true;
			}
			REY.REK.ut = 0.0;
		}
	}

	[CompilerGenerated]
	private sealed class vp
	{
		public Ww REL;

		public BU REy;

		internal bool o(BU P_0)
		{
			if (!P_0.E() && kb.o__dup100037(P_0.v()))
			{
				return !REL.uW.Contains(P_0.v());
			}
			return false;
		}

		internal async Task? o()
		{
			string text = await kb.Q(REy.v());
			if (text.Length > 0)
			{
				REL.o__dup102528(REy.R(), text, null, 0f, NoticeGlyph.Media);
			}
		}
	}

	[CompilerGenerated]
	private sealed class vg
	{
		public CaptureKind REr;

		public Ww RET;

		public Action<string> REq;

		internal async Task? o()
		{
			await Task.Delay(150);
			try
			{
				if (REr == CaptureKind.Snip)
				{
					Bf.o();
					BK.o__dup100597((string P_0) =>
					{
						RET.uE.Enqueue((P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcC()));
						RET.H__dup102741();
					});
				}
				else
				{
					string item = Bf.o(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wJ()));
					RET.uE.Enqueue((item, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.js()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcC()));
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrL() + ex.Message);
				RET.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vry()), ex.Message, null, 0f, NoticeGlyph.Warning);
			}
			finally
			{
				Interlocked.Exchange(ref RET.Iq, 0);
				RET.H__dup102741();
			}
		}

		internal void o(string P_0)
		{
			RET.uE.Enqueue((P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcC()));
			RET.H__dup102741();
		}
	}

	[CompilerGenerated]
	private sealed class va
	{
		public Ww REi;

		public int REb;

		internal void o(string P_0)
		{
			REi.cH.Enqueue((WI wI) =>
			{
				string[] array = new string[6];
				for (int num = 0; num < array.Length; num++)
				{
					array[num] = ((num < wI.Rr().Count) ? wI.Rr()[num] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
				array[REb] = P_0;
				WI wI2 = wI.Qa();
				wI2.k(array);
				return wI2;
			});
			REi.H__dup102741();
		}
	}

	[CompilerGenerated]
	private sealed class ve
	{
		public string REj;

		public va REn;

		internal WI o(WI P_0)
		{
			string[] array = new string[6];
			for (int num = 0; num < array.Length; num++)
			{
				array[num] = ((num < P_0.Rr().Count) ? P_0.Rr()[num] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			array[REn.REb] = REj;
			WI wI = P_0.Qa();
			wI.k(array);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vt
	{
		public Ww REJ;

		public HudKind REm;

		public Action REz;

		public Action REG;

		public Action REP;

		public Action RWo;

		public Action RWv;

		public Action RWR;

		public Action RWQ;

		internal void o()
		{
			REJ.o__dup102487(REJ.P__dup102771);
		}

		internal void v()
		{
			REJ.Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcM());
		}

		internal void R()
		{
			REJ.o__dup102487(() =>
			{
				REJ.o__dup102495((XQ P_0) =>
				{
					P_0.k(CardPanel.Clipboard);
				});
			});
		}

		internal void Q()
		{
			REJ.o__dup102495((XQ P_0) =>
			{
				P_0.k(CardPanel.Clipboard);
			});
		}

		internal void E()
		{
			REJ.o__dup102487(() =>
			{
				REJ.o__dup102495((XQ P_0) =>
				{
					P_0.k(CardPanel.Widgets);
				});
			});
		}

		internal void W()
		{
			REJ.o__dup102495((XQ P_0) =>
			{
				P_0.k(CardPanel.Widgets);
			});
		}

		internal void k()
		{
			REJ.o__dup102487(() =>
			{
				REJ.o__dup102537(REJ.A__dup102735(), false, REJ.cf.Elapsed.TotalSeconds);
			});
		}

		internal void B()
		{
			REJ.o__dup102537(REJ.A__dup102735(), false, REJ.cf.Elapsed.TotalSeconds);
		}

		internal void X()
		{
			REJ.vT__dup102814().N();
		}

		internal void Z()
		{
			REJ.o__dup102487(() =>
			{
				WI cA = REJ.cA;
				Ww ww = REJ;
				WI wI = REJ.cA.Qa();
				wI.D(true);
				wI.o__dup100310(new _003C_003Ez__ReadOnlySingleElementList<string>(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcD()));
				ww.cA = wI;
				REJ.v__dup102595(REJ.cA, cA);
			});
		}

		internal void N()
		{
			WI cA = REJ.cA;
			Ww ww = REJ;
			WI wI = REJ.cA.Qa();
			wI.D(true);
			wI.o__dup100310(new _003C_003Ez__ReadOnlySingleElementList<string>(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcD()));
			ww.cA = wI;
			REJ.v__dup102595(REJ.cA, cA);
		}

		internal void l()
		{
			REJ.o__dup102487(() =>
			{
				ZG.o__dup102108(true);
				Ww ww = REJ;
				WI wI = REJ.cA.Qa();
				wI.o__dup100315(new _003C_003Ez__ReadOnlyArray<WS>(new WS[2]
				{
					new WS(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgH(), 160.0, 330.0),
					new WS(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SH(), 760.0, 330.0)
				}));
				ww.cA = wI;
				REJ.RH();
			});
		}

		internal void C()
		{
			ZG.o__dup102108(true);
			Ww ww = REJ;
			WI wI = REJ.cA.Qa();
			wI.o__dup100315(new _003C_003Ez__ReadOnlyArray<WS>(new WS[2]
			{
				new WS(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgH(), 160.0, 330.0),
				new WS(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SH(), 760.0, 330.0)
			}));
			ww.cA = wI;
			REJ.RH();
		}

		internal void M()
		{
			REJ.o__dup102487(() =>
			{
				REJ.Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcF());
			});
		}

		internal void D()
		{
			REJ.Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcF());
		}

		internal void F()
		{
			REJ.o__dup102487(() =>
			{
				REJ.o__dup102503(new global::o.P(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcx(), DateTimeOffset.Now.AddSeconds(3.0)));
			});
		}

		internal void x()
		{
			REJ.o__dup102503(new global::o.P(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcx(), DateTimeOffset.Now.AddSeconds(3.0)));
		}

		internal void p()
		{
			REJ.o__dup102501(REm, 6f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
	}

	[CompilerGenerated]
	private sealed class vw
	{
		public int RWE;

		public (HudKind Kind, float Seconds)[] RWW;

		public Timer RWk;

		public vt RWB;

		internal void o(object? P_0)
		{
			if (RWE < RWW.Length)
			{
				var (hudKind, num) = RWW[RWE++];
				RWB.REJ.o__dup102501(hudKind, num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				RWk?.Change((int)(num * 1000f) + 900, -1);
			}
		}
	}

	[CompilerGenerated]
	private sealed class vf
	{
		public CardPanel RWX;

		public string[] RWZ;

		public CardPanel RWN;

		public vt RWl;

		public Action<XQ> RWC;

		public Action RWM;

		internal void o()
		{
			RWl.REJ.o__dup102487(() =>
			{
				RWl.REJ.o__dup102495((XQ P_0) =>
				{
					P_0.k(RWX);
				});
			});
		}

		internal void v()
		{
			RWl.REJ.o__dup102495((XQ P_0) =>
			{
				P_0.k(RWX);
			});
		}

		internal void o(XQ P_0)
		{
			P_0.k(RWX);
		}

		internal void R()
		{
			string[] array = RWZ;
			foreach (string item in array)
			{
				RWl.REJ.uW.Remove(item);
			}
		}

		internal void Q()
		{
			RWl.REJ.SC = (int)RWN;
			RWl.REJ.H__dup102741();
		}
	}

	[CompilerGenerated]
	private sealed class vA
	{
		public string RWD;

		public List<string> RWF;

		public vf RWx;

		internal string o(string P_0)
		{
			return Path.Combine(RWD, P_0);
		}

		internal void o()
		{
			foreach (string item in RWF)
			{
				RWx.RWl.REJ.uW.Remove(item);
			}
		}
	}

	[CompilerGenerated]
	private sealed class vd
	{
		public Er RWp;

		internal bool o(string P_0)
		{
			return !RWp.o__dup513().Any((Ey ey) => ey.l() == P_0);
		}
	}

	[CompilerGenerated]
	private sealed class vO
	{
		public string RWg;

		internal bool o(Ey P_0)
		{
			return P_0.l() == RWg;
		}
	}

	[CompilerGenerated]
	private sealed class vH
	{
		public Ey RWa;

		internal bool o(Ey P_0)
		{
			if (P_0.v() == RWa.v())
			{
				return P_0.R() == RWa.R();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class vU
	{
		public int RWe;

		internal void o()
		{
			ZA.o__dup100071(RWe);
		}
	}

	[CompilerGenerated]
	private sealed class vc
	{
		public Ww RWt;

		public NF RWw;

		internal BZ o()
		{
			return RWt.Sd;
		}

		internal void v()
		{
			if (RWw.F())
			{
				return;
			}
			int RWf = Volatile.Read(in RWt.SH);
			RWt.o__dup102487(() =>
			{
				if (RWf == RWt.SH)
				{
					if (RWt.IL.o__dup100668())
					{
						RWt.IL.B();
					}
					RWt.vm__dup102822();
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class vh
	{
		public int RWf;

		public vc RWA;

		internal void o()
		{
			if (RWf == RWA.RWt.SH)
			{
				if (RWA.RWt.IL.o__dup100668())
				{
					RWA.RWt.IL.B();
				}
				RWA.RWt.vm__dup102822();
			}
		}
	}

	[CompilerGenerated]
	private sealed class vI
	{
		public Ww RWd;

		public int RWO;

		public bool RWH;

		public Action RWU;

		internal void o()
		{
			RWd.o__dup102487(() =>
			{
				RWd.M__dup102697(RWO);
			});
		}

		internal void v()
		{
			RWd.M__dup102697(RWO);
		}

		internal void o(XQ P_0)
		{
			P_0.f(RWH);
		}
	}

	[CompilerGenerated]
	private sealed class vu
	{
		public double RWc;

		internal void o(XQ P_0)
		{
			P_0.w(RWc > 0.0);
		}
	}

	[CompilerGenerated]
	private sealed class vS
	{
		public IReadOnlyList<string> RWh;

		internal IReadOnlyList<Wc> o(IReadOnlyList<Wc> P_0)
		{
			return global::v.vK.o__dup454(P_0, Wq.o__dup100251, RWh);
		}
	}

	[CompilerGenerated]
	private sealed class vK
	{
		public nint RWI;

		internal global::v.vL o(global::v.vL P_0)
		{
			global::v.vL vL2 = P_0.X();
			vL2.o(ZJ.o(P_0.v(), RWI));
			vL2.v(ZJ.Q(P_0.v()));
			return vL2;
		}
	}

	[CompilerGenerated]
	private sealed class vV
	{
		public global::v.vr RWu;

		public string RWS;

		internal bool o(global::v.vy P_0)
		{
			return P_0.v() == RWu.v();
		}
	}

	[CompilerGenerated]
	private sealed class vs
	{
		public HashSet<string> RWK;

		public Func<Wc, bool> RWV;

		internal IReadOnlyList<Wc> o(IReadOnlyList<Wc> P_0)
		{
			List<Wc> list = new List<Wc>();
			list.AddRange(P_0.Where((Wc wc) => !RWK.Contains(wc.v())));
			return new _003C_003Ez__ReadOnlyList<Wc>(list);
		}

		internal bool o(Wc P_0)
		{
			return !RWK.Contains(P_0.v());
		}
	}

	[CompilerGenerated]
	private sealed class vY
	{
		public string RWs;

		public string RWY;

		public vV RWL;

		internal IReadOnlyList<Wc> o(IReadOnlyList<Wc> P_0)
		{
			int num = 0;
			Wc[] array = new Wc[1 + P_0.Count];
			foreach (Wc item in P_0)
			{
				array[num] = item;
				num++;
			}
			array[num] = new Wc(RWL.RWS, RWs, RWY);
			return new _003C_003Ez__ReadOnlyArray<Wc>(array);
		}
	}

	[CompilerGenerated]
	private sealed class vL
	{
		public W RWy;

		public Wy RWr;

		internal global::v.vL o(global::v.vL P_0)
		{
			if (!RWy.R().Q().TryGetValue(P_0.R(), out string value))
			{
				return P_0;
			}
			global::v.vL vL2 = P_0.X();
			vL2.o(value);
			return vL2;
		}

		internal global::v.vr o(global::v.vr P_0)
		{
			if (P_0.W() || !RWr.E().TryGetValue(P_0.v(), out WL value))
			{
				return P_0;
			}
			global::v.vr vr2 = P_0.N();
			vr2.v(value.R());
			return vr2;
		}
	}

	[CompilerGenerated]
	private sealed class vy
	{
		public IReadOnlyList<Wc> RWT;

		internal WI o(WI P_0)
		{
			if (P_0.Qdi != null)
			{
				return P_0;
			}
			WI wI = P_0.Qa();
			wI.Qdi = RWT;
			List<string> list = new List<string>();
			list.AddRange(RWT.Select((Wc wc) => wc.v()));
			wI.Qdb = new _003C_003Ez__ReadOnlyList<string>(list);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vr
	{
		public IReadOnlyList<Wc> RWq;

		internal WI o(WI P_0)
		{
			IReadOnlyList<Wc> source = P_0.Qdi ?? RWq;
			IReadOnlyList<string>? seen = P_0.Qdb;
			List<string> list = new List<string>();
			list.AddRange(RWq.Select((Wc wc) => wc.v()));
			_003C_003Ez__ReadOnlyList<string> obj = new _003C_003Ez__ReadOnlyList<string>(list);
			List<string> list2 = new List<string>();
			list2.AddRange(source.Select((Wc wc) => wc.v()));
			global::v.vV RWb = global::v.vs.o__dup532(seen, obj, new _003C_003Ez__ReadOnlyList<string>(list2));
			IReadOnlyList<string> readOnlyList = P_0.Qdb;
			bool flag = readOnlyList != null && readOnlyList.SequenceEqual(RWb.Q(), StringComparer.OrdinalIgnoreCase);
			if (!RWb.E() & flag)
			{
				return P_0;
			}
			HashSet<string> RWi = new HashSet<string>(RWb.R(), StringComparer.OrdinalIgnoreCase);
			List<Wc> list3 = source.Where((Wc wc) => !RWi.Contains(wc.v())).ToList();
			HashSet<string> hashSet = (from text2 in list3.Select(Wq.o__dup100251)
				where text2.Length > 0
				select text2).ToHashSet();
			foreach (Wc item in RWq.Where((Wc wc) => RWb.v().Contains(wc.v(), StringComparer.OrdinalIgnoreCase)))
			{
				string text = Wq.o__dup100251(item);
				if (text.Length > 0 && hashSet.Add(text))
				{
					list3.Add(item);
				}
			}
			if (RWb.E())
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcp());
				defaultInterpolatedStringHandler.AppendFormatted(RWb.v().Count);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcg());
				defaultInterpolatedStringHandler.AppendFormatted(RWb.R().Count);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vca());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			WI wI = P_0.Qa();
			wI.Qdi = list3;
			wI.Qdb = RWb.Q();
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vT
	{
		public HashSet<string> RWi;

		public global::v.vV RWb;

		public Func<Wc, bool> RWj;

		internal bool o(Wc P_0)
		{
			return !RWi.Contains(P_0.v());
		}

		internal bool v(Wc P_0)
		{
			return RWb.v().Contains(P_0.v(), StringComparer.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class vq
	{
		public Func<IReadOnlyList<Wc>, IReadOnlyList<Wc>> RWn;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.Qdi = RWn(P_0.Qdi ?? Wq.v__dup100252());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vi
	{
		public B RWJ;

		public Wf RWm;

		public Ww RWz;

		public double RWG;

		public XQ RWP;

		public kj Rko;

		public Xv Rkv;

		public XF RkR;

		public DateTimeOffset RkQ;

		public XQ RkE;

		internal void o(SKCanvas P_0)
		{
			RWJ.v().o__dup101480((SKPoint?)null);
			RWJ.v().o__dup101442(P_0, RWm.X(), RWm.Z(), RWP, Rko, RWz.hD, Rkv, RkR, RkQ, RWG);
			RWJ.v().o__dup101480(new SKPoint(RWm.Z() / 2f, 70f));
			RWJ.v().o__dup101442(P_0, RWm.X(), RWm.Z(), RkE, Rko, RWz.hD, Rkv, RkR, RkQ, RWG + 0.05);
		}
	}

	[CompilerGenerated]
	private sealed class vb
	{
		public QX RkW;

		public Ww Rkk;

		public Action RkB;

		internal void o()
		{
			Exception RkX = default;
			try
			{
				DataObject dataObject = new DataObject();
				dataObject.SetFileDropList(new StringCollection { RkW.v() });
				if (!RkW.E())
				{
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.UriSource = new Uri(RkW.v());
					bitmapImage.EndInit();
					bitmapImage.Freeze();
					dataObject.SetImage(bitmapImage);
				}
				Clipboard.SetDataObject(dataObject, copy: true);
				Rkk.o__dup102487(() =>
				{
					Rkk.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), Path.GetFileName(RkW.v()), null, 0f, NoticeGlyph.Camera);
				});
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				RkX = ex;
				return (RkX is COMException || RkX is IOException || RkX is NotSupportedException || RkX is UriFormatException) ? true : false;
			}).Invoke())
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vce() + RkX.Message);
				Rkk.o__dup102487(() =>
				{
					Rkk.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vck()), RkX.Message, null, 0f, NoticeGlyph.Warning);
				});
			}
		}

		internal void v()
		{
			Rkk.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), Path.GetFileName(RkW.v()), null, 0f, NoticeGlyph.Camera);
		}
	}

	[CompilerGenerated]
	private sealed class vj
	{
		public Exception RkX;

		public vb RkZ;

		internal void o()
		{
			RkZ.Rkk.o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vck()), RkX.Message, null, 0f, NoticeGlyph.Warning);
		}
	}

	[CompilerGenerated]
	private sealed class vn
	{
		public Action RkN;

		public Ww Rkl;

		internal void o()
		{
			RkN();
			Rkl.hf = true;
			Rkl.Q__dup102636(WidgetTiles.Photos);
		}
	}

	[CompilerGenerated]
	private sealed class vJ
	{
		public string RkC;

		internal IReadOnlyList<global::v.vF> o(IReadOnlyList<global::v.vF> P_0)
		{
			return global::v.vx.v__dup687(P_0, RkC);
		}
	}

	[CompilerGenerated]
	private sealed class vm
	{
		public Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>> RkM;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.o__dup100314(RkM(P_0.vm()));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vz
	{
		public string RkD;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.t(RkD);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vG
	{
		public string RkF;

		public string Rkx;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.A(RkF);
			wI.d(Rkx);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vP
	{
		public Ww Rkp;

		public WidgetTiles Rkg;

		public TaskCompletionSource<XZ?> Rka;

		internal void o()
		{
			try
			{
				Wf wf = Rkp.A__dup102735();
				if (Rkg == WidgetTiles.Photos)
				{
					Rkp.Ra().o__dup100710(true, Rkp.cA.vz());
				}
				Rka.SetResult(wf.E().o__dup101517(Rkg, Rkp.l__dup102686(Rkp.cf.Elapsed.TotalSeconds), DateTimeOffset.Now, Rkp.M__dup102698(wf)));
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vct() + ex.Message);
				Rka.SetResult(null);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Ro
	{
		public string Rke;

		public Ww Rkt;

		public Func<WS, bool> Rkw;

		internal void o(double P_0, double P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nv() + Rke + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcw());
			Rkt.cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				List<WS> list = new List<WS>();
				list.AddRange(from wS in wI2.vG()
					where wS.v() != Rke
					select wS);
				list.Add(new WS(Rke, P_0, P_1));
				wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
				return wI;
			});
			Rkt.H__dup102741();
		}

		internal bool o(WS P_0)
		{
			return P_0.v() != Rke;
		}
	}

	[CompilerGenerated]
	private sealed class Rv
	{
		public double Rkf;

		public double RkA;

		public Ro Rkd;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			List<WS> list = new List<WS>();
			list.AddRange(from wS in P_0.vG()
				where wS.v() != Rkd.Rke
				select wS);
			list.Add(new WS(Rkd.Rke, Rkf, RkA));
			wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RR
	{
		public WS RkO;

		public Func<WS, WS> RkH;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			List<WS> list = new List<WS>();
			list.AddRange(from wS in P_0.vG()
				select (!(wS.v() == RkO.v())) ? wS : RkO);
			wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
			return wI;
		}

		internal WS o(WS P_0)
		{
			if (!(P_0.v() == RkO.v()))
			{
				return P_0;
			}
			return RkO;
		}
	}

	[CompilerGenerated]
	private sealed class RQ
	{
		public string RkU;

		public Func<WS, bool> Rkc;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			List<WS> list = new List<WS>();
			list.AddRange(from wS in P_0.vG()
				where wS.v() != RkU
				select wS);
			wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
			return wI;
		}

		internal bool o(WS P_0)
		{
			return P_0.v() != RkU;
		}
	}

	[CompilerGenerated]
	private sealed class RE
	{
		public string Rkh;

		public XW RkI;

		public Ww Rku;

		internal void o()
		{
			Rku.o__dup102566(Rkh, RkI);
		}
	}

	[CompilerGenerated]
	private sealed class RW
	{
		public string RkS;

		public int RkK;

		public Ww RkV;

		internal void o()
		{
			RkV.v__dup102603(RkS, RkK);
		}
	}

	[CompilerGenerated]
	private sealed class Rk
	{
		public string Rks;

		public Ww RkY;

		public Func<WI, WI> RkL;

		internal void o()
		{
			RkY.cH.Enqueue((WI P_0) =>
			{
				WI wI = P_0.Qa();
				wI.c(global::o.Y.o__dup242(Rks));
				return wI;
			});
			RkY.H__dup102741();
		}

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.c(global::o.Y.o__dup242(Rks));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RB
	{
		public int Rky;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.l(global::o.Y.o__dup241(P_0.vn(), Rky));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RX
	{
		public string Rkr;

		internal WI o(WI P_0)
		{
			WI wI = P_0.Qa();
			wI.q(Rkr);
			return wI;
		}
	}

	private (AgentKind Agent, string SessionId)? Hh;

	private Ey? HI;

	private bool Hu;

	private int? HS;

	private double HK;

	private AgentState HV;

	private volatile object? Hs;

	private string HY = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private string HL = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double Hy;

	private volatile EJ? Hr;

	private volatile bool HT;

	private volatile Bq? Hq;

	private volatile Er Hi = Er.xm;

	private readonly ConcurrentDictionary<int, DateTime> Hb = new ConcurrentDictionary<int, DateTime>();

	private const double Hj = 1.0;

	private const double Hn = 10.0;

	private readonly Dictionary<string, (string Name, double CheckedAt)> HJ = new Dictionary<string, (string, double)>();

	private IReadOnlyDictionary<string, string> Hm = new Dictionary<string, string>();

	private volatile bool Hz;

	private const double HG = 30.0;

	private const double HP = 3.0;

	private const int Uo = 32;

	private readonly ConcurrentQueue<EL> Uv = new ConcurrentQueue<EL>();

	private Er UR = Er.xm;

	private readonly HashSet<string> UQ = new HashSet<string>();

	private Xp UE = Xp.vUw;

	private double UW;

	private static readonly bool Uk = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zp()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private int UB;

	private Er? UX;

	private static readonly bool UZ = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zg()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private static readonly Dictionary<string, string> UN = new Dictionary<string, string>
	{
		[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Y()] = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.y(),
		[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.S()] = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Za(),
		[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.c()] = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ze(),
		[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.O()] = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zt()
	};

	private readonly kD Ul = new kD();

	private int UC;

	private const int UM = 120;

	private const double UD = 4.0;

	private const double UF = 2.5;

	private readonly kg Ux = new kg();

	private NM? Up;

	private QC? Ug;

	private BQ? Ua;

	private double Ue;

	private int Ut;

	private kx Uw = kx.Gy;

	private Zc? Uf;

	private static readonly Dictionary<ChatPlatform, SKImage> UA = new Dictionary<ChatPlatform, SKImage>();

	internal static readonly bool Ud = global::R.RO.o(Environment.ProcessorCount, GC.GetGCMemoryInfo().TotalAvailableMemoryBytes);

	private const int UO = 60000;

	private const double UH = 10.0;

	private const uint UU = 1000u;

	private const uint Uc = 100u;

	private const uint Uh = 4u;

	private const uint UI = 50u;

	private const uint Uu = 100u;

	private const int US = 8000;

	private double UK;

	private const double UV = 600.0;

	private const double Us = 120.0;

	private const double UY = 120.0;

	private volatile bool UL;

	private readonly XR Uy = XR.vxr;

	private readonly List<Wf> Ur = new List<Wf>();

	private readonly kn UT = new kn();

	private readonly ZO Uq = new ZO();

	private readonly kQ Ui = new kQ();

	private readonly ZC Ub = new ZC();

	private readonly Zf Uj = new Zf();

	private readonly BF Un = new BF();

	private readonly kX UJ = new kX();

	private readonly kk Um = new kk();

	private readonly Bp Uz = new Bp(RadioKind.Bluetooth);

	private readonly Bp UG = new Bp(RadioKind.WiFi);

	private readonly BE UP = new BE();

	private readonly Bc co = new Bc();

	private readonly kf cv = new kf();

	private readonly kL cR = new kL();

	private readonly kN cQ = new kN();

	private readonly Bj cE = new Bj();

	private readonly BC cW = new BC();

	private readonly BI ck = new BI();

	private readonly Be cB = new Be();

	private readonly BA cX = new BA(Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rv()));

	private readonly ki cZ = new ki();

	private readonly BY cN = new BY();

	private readonly ks cl = new ks();

	private readonly km cC = new km();

	private readonly BV cM = new BV();

	private double cD;

	private const double cF = 12.0;

	private IReadOnlyList<global::o.y> cx = Array.Empty<global::o.y>();

	private readonly kc cp = new kc();

	private readonly Bx cg = new Bx();

	private readonly kC ca = new kC();

	private readonly BH ce = new BH();

	private readonly Wv ct = new Wv();

	private readonly global::o.z cw = new global::o.z();

	private readonly Stopwatch cf = Stopwatch.StartNew();

	private WI cA = e__dup102730();

	private static readonly bool cd = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zw()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private WI? cO;

	private readonly ConcurrentQueue<Func<WI, WI>> cH = new ConcurrentQueue<Func<WI, WI>>();

	private readonly ConcurrentQueue<Action> cU = new ConcurrentQueue<Action>();

	private bool cc;

	private double ch;

	private const int cI = 50;

	private kW cu;

	private HudKind cS;

	private string cK = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double cV = -1.0;

	private v? cs;

	private readonly List<Timer> cY = new List<Timer>();

	private double cL = 14.0;

	private double cy;

	private double cr;

	private float cT;

	private float cq;

	private volatile global::v.vW ci = global::v.vW.Q();

	private int cb;

	private string? cj;

	private double cn;

	private const double cJ = 1.2;

	private static readonly Lazy<string?> cm = new Lazy<string>(() =>
	{
		try
		{
			RegionInfo currentRegion = RegionInfo.CurrentRegion;
			TimeZoneInfo local = TimeZoneInfo.Local;
			if (local.HasIanaId)
			{
				return global::o.S.o__dup136(local.Id, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			if (!TimeZoneInfo.TryConvertWindowsIdToIanaId(local.Id, out string ianaId))
			{
				return (string?)null;
			}
			string text2 = (TimeZoneInfo.TryConvertWindowsIdToIanaId(local.Id, currentRegion.TwoLetterISORegionName, out string ianaId2) ? ianaId2 : ianaId);
			return global::o.S.o__dup136(text2, (text2 != ianaId) ? currentRegion.EnglishName : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException) ? true : false)
		{
			return (string?)null;
		}
	});

	private ClipFilter cz;

	private static readonly Qt[] cG = new Qt[3]
	{
		new Qt(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZA()),
		new Qt(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zd(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZO()),
		new Qt(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZU())
	};

	private float cP;

	private Bv? ho;

	private (SKPoint Press, float From)? hv;

	private const float hR = 52f;

	private readonly BR hQ = new BR();

	private readonly Bn hE = new Bn();

	private readonly Bz hW = new Bz();

	private IReadOnlyList<Bv> hk = Array.Empty<Bv>();

	private bool hB;

	private bool hX;

	private bool hZ;

	private volatile bool hN;

	private volatile bool hl;

	private volatile bool hC;

	private bool hM;

	private SKImage? hD;

	private int hF;

	private readonly kz hx = new kz();

	private readonly Br hp = new Br();

	private double hg = double.NegativeInfinity;

	private const double ha = 0.9;

	private const float he = 2f;

	private int ht;

	private string hw = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private volatile bool hf = true;

	private volatile bool hA = true;

	[CompilerGenerated]
	private string? hd;

	[CompilerGenerated]
	private bool hO;

	private double hH;

	private double hU;

	private int hc;

	private const double hh = 1.0;

	private const double hI = 30.0;

	private readonly global::v.vo hu = new global::v.vo();

	private bool hS;

	private Timer? hK;

	private const float hV = 120f;

	private const float hs = 12f;

	private static readonly TimeSpan hY = TimeSpan.FromMinutes(10L);

	private double hL = -1.0;

	private double hy = -1.0;

	private IReadOnlyList<global::o.P> hr = Array.Empty<global::o.P>();

	private double hT;

	private const double hq = 0.5;

	private global::R.Rk hi = global::R.Rk.Wx;

	private IReadOnlyList<WO>? hb;

	private CardPanel hj;

	private int hn;

	private volatile bool hJ;

	private const double hm = 3.0;

	private double hz = -1.0;

	private ND? hG;

	private string? hP;

	private string Io = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private string? Iv;

	private volatile bool IR = true;

	private string IQ = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private TimeSpan IE;

	private kj? IW;

	private string Ik = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private string IB = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double IX = double.NegativeInfinity;

	private IReadOnlyList<kw> IZ = Array.Empty<kw>();

	private IReadOnlyList<BU> IN = Array.Empty<BU>();

	private IReadOnlyList<Bm> Il = Array.Empty<Bm>();

	private IReadOnlyList<global::o.P> IC = Array.Empty<global::o.P>();

	private bool IM;

	private const int ID = 1500;

	private const string IF = "https://youtu.be/JUEuqx3lgG4";

	private const int Ix = 1024;

	private const double Ip = 6.0;

	private readonly kU Ig = new kU();

	private Q? Ia;

	private Wf? Ie;

	private XB It;

	private volatile IReadOnlyList<R> Iw = Array.Empty<R>();

	private volatile Task If = Task.CompletedTask;

	private volatile DeckStatus IA = DeckStatus.Empty;

	private volatile byte[]? Id;

	private IReadOnlyList<(DeckAppChoice Choice, string Path)>? IO;

	private readonly object IH = new object();

	private int IU = -1;

	private bool Ic;

	private DeckAppCode Ih;

	private readonly bool[][]?[] II = new bool[3][][];

	private readonly global::o.J Iu = new global::o.J(Environment.TickCount);

	private string? IS;

	private double IK = -1.0;

	private readonly BX IV;

	private readonly Bk Is = new Bk();

	private readonly BT IY = new BT();

	private readonly BN IL = new BN();

	private readonly kh Iy;

	private readonly Bw Ir;

	private readonly kT IT = new kT();

	private int Iq;

	private bool Ii;

	private QI Ib = global::Q.QI.E();

	private Qh Ij;

	private CaptureKind? In;

	private double IJ;

	private volatile bool Im;

	private bool Iz;

	private global::v.vv IG;

	private string IP = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double uo;

	private readonly ConcurrentQueue<string> uv = new ConcurrentQueue<string>();

	private readonly ConcurrentQueue<string> uR = new ConcurrentQueue<string>();

	private readonly ConcurrentQueue<string> uQ = new ConcurrentQueue<string>();

	private readonly ConcurrentQueue<(string Path, string Kind, string Folder)> uE = new ConcurrentQueue<(string, string, string)>();

	private readonly HashSet<string> uW = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentQueue<string> uk = new ConcurrentQueue<string>();

	private readonly object uB = new object();

	private volatile Eo uX = Eo.Ca;

	private volatile BU[] uZ = Array.Empty<BU>();

	private string uN = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double ul;

	private double uC;

	private double uM;

	private bool uD;

	private bool uF;

	private bool ux;

	private bool up;

	private string ug = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private bool ua;

	private string ue = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double ut;

	private double uw;

	private const double uf = 900.0;

	private const string uA = "Videos\\TopNotch";

	private readonly HashSet<string> ud = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private Xd uO = Xd.vcd;

	private CardPanel uH = CardPanel.Call;

	private double uU;

	private Wf? uc;

	private static readonly bool uh = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zc()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private double uI;

	private string uu = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private IReadOnlyList<ko> uS = Array.Empty<ko>();

	private IReadOnlyList<ko> uK = Array.Empty<ko>();

	private int uV;

	private (bool On, double Fps, bool Frozen) us;

	private static readonly bool uY = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zh()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private static readonly string uL;

	private static readonly bool uy;

	private const double ur = 10.0;

	private const float uT = 0.01f;

	private const int uq = 150;

	private const string ui = "Pictures\\Screenshots";

	private const double ub = 0.1;

	private EW? uj;

	private double un;

	private Ek uJ;

	private const int um = 1;

	private const int uz = 2;

	private const int uG = 3;

	private const int uP = 4;

	private const int So = 5;

	private const int Sv = 6;

	private const int SR = 8;

	private const int SQ = 9;

	private const int SE = 10;

	private const int SW = 11;

	private const int Sk = 12;

	private const int SB = 13;

	private const int SX = 14;

	private const int SZ = 15;

	private const int SN = 16;

	private const int Sl = 17;

	private volatile int SC = -1;

	private readonly ConcurrentQueue<o> SM = new ConcurrentQueue<o>();

	private QT<o> SD = QT<Ww.o>.Empty;

	private int SF;

	private double Sx = double.NegativeInfinity;

	private Func<SKImage, bool>? Sp;

	private double Sg = double.NegativeInfinity;

	private const double Sa = 0.22;

	private const double Se = 1.0;

	private const double St = 0.5;

	private double Sw = -1.0;

	private NF? Sf;

	private bool SA;

	private volatile BZ Sd = BZ.vkY;

	private Wf? SO;

	private int SH;

	private static readonly Lazy<Xf> SU;

	private volatile string[] Sc = Array.Empty<string>();

	private const double Sh = 600.0;

	private const double SI = 30.0;

	private const double Su = 60.0;

	private const double SS = 8.0;

	private const int SK = 2;

	private const int SV = 20000;

	private const float Ss = 9f;

	private bool SY;

	private readonly BL SL;

	private global::R.Ro Sy = global::R.Ro.EJ;

	private double Sr = -1.0;

	private RatingWin ST;

	private bool Sq;

	private int Si;

	private double Sb = -1.0;

	private double Sj;

	private double Sn;

	private const int SJ = 1;

	private const int Sm = 2;

	private const int Sz = 3;

	private const int SG = 4;

	private const int SP = 5;

	private const int Ko = 6;

	private const ushort Kv = 88;

	private WT? KR;

	private Ws? KQ;

	private kP? KE;

	private volatile bool KW;

	private bool Kk;

	private E? KB;

	private FileSystemWatcher? KX;

	private volatile bool KZ = true;

	private double KN;

	private const double Kl = 5.0;

	private WJ? KC;

	private W? KM;

	private int KD;

	private int KF;

	private double Kx;

	private const int Kp = 60;

	private const double Kg = 60.0;

	private const uint Ka = 1u;

	private nint Ke;

	private const double Kt = 2.0;

	private Ws? Kw;

	private SKImage? Kf;

	private int KA = -1;

	private const double Kd = 4.0;

	private const double KO = 10.0;

	private const double KH = 180.0;

	private static readonly bool KU;

	private readonly Dictionary<Wf, B> Kc = new Dictionary<Wf, B>();

	private bool Kh;

	private bool KI;

	private bool Ku;

	private static readonly float KS;

	private Bl? KK;

	private Timer? KV;

	private readonly Dictionary<string, double> Ks = new Dictionary<string, double>(StringComparer.Ordinal);

	private Xc? KY;

	private readonly Dictionary<string, Xc> KL = new Dictionary<string, Xc>(StringComparer.Ordinal);

	private readonly HashSet<string> Ky = new HashSet<string>(StringComparer.Ordinal);

	private const float Kr = 16f;

	private const double KT = 0.5;

	private readonly Dictionary<string, (double At, bool Seen)> Kq = new Dictionary<string, (double, bool)>(StringComparer.Ordinal);

	private readonly HashSet<string> Ki = new HashSet<string>(StringComparer.Ordinal);

	private string? Kb;

	private BQ? QdK => Volatile.Read(in SD).QdR?.v();

	public string? QdV
	{
		[CompilerGenerated]
		get
		{
			return hd;
		}
		[CompilerGenerated]
		set
		{
			hd = value;
		}
	}

	private Xp o__dup102459(Xp P_0)
	{
		Hi = P_0.o();
		UE = P_0;
		Ey ey = HI;
		if ((object)ey == null)
		{
			return P_0;
		}
		Xp result = P_0;
		result.QUF = ey;
		result.QUx = Hr;
		result.o(Hs as bool?);
		result.o(HY);
		return result;
	}

	private void o__dup102460(int? P_0)
	{
		if (!P_0.HasValue)
		{
			return;
		}
		int valueOrDefault = P_0.GetValueOrDefault();
		if (!Hb.ContainsKey(valueOrDefault))
		{
			DateTime? dateTime = v__dup102581(valueOrDefault);
			if (dateTime.HasValue)
			{
				DateTime valueOrDefault2 = dateTime.GetValueOrDefault();
				Hb[valueOrDefault] = valueOrDefault2;
			}
		}
	}

	private bool o__dup102461(int P_0)
	{
		if (Hb.TryGetValue(P_0, out var value))
		{
			return v__dup102581(P_0) == value;
		}
		return false;
	}

	private static DateTime? v__dup102581(int P_0)
	{
		try
		{
			using Process process = Process.GetProcessById(P_0);
			return process.StartTime;
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception) ? true : false)
		{
			return null;
		}
	}

	private void o__dup102462(Ey P_0)
	{
		UQ.Remove(P_0.l());
		o__dup102463();
		Hh = (P_0.v(), P_0.R());
		HI = P_0;
		o__dup102464(cf.Elapsed.TotalSeconds);
	}

	private void o__dup102463()
	{
		Hh = null;
		HI = null;
		Hu = false;
		Hr = null;
		HL = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		Hy = 0.0;
		Hq = null;
		HS = null;
		Hs = null;
		HY = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
	}

	private void o__dup102464(double P_0)
	{
		(AgentKind, string)? tuple = Hh;
		if (!tuple.HasValue)
		{
			return;
		}
		(AgentKind Agent, string SessionId) RRl = tuple.GetValueOrDefault();
		Ey ey = UR.o__dup513().FirstOrDefault((Ey ey5) => ey5.v() == RRl.Agent && ey5.R() == RRl.SessionId);
		int? num;
		if ((object)ey == null)
		{
			num = HI?.X();
			if (num.HasValue)
			{
				int RRC = num.GetValueOrDefault();
				ey = UR.o__dup513().FirstOrDefault((Ey ey5) => ey5.v() == RRl.Agent && ey5.X() == RRC);
			}
		}
		if ((object)ey != null)
		{
			if (ey.R() != RRl.SessionId)
			{
				Hh = (ey.v(), ey.R());
				Hr = null;
				HL = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			HI = ey;
			Hu = false;
		}
		else
		{
			Ey ey2 = HI;
			if ((object)ey2 != null && ey2.X().HasValue && !Hu)
			{
				Hu = true;
				Ey ey3 = ey2.D();
				ey3.o(AgentState.Listening);
				ey3.R(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				ey3.Q(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				ey3.o(DateTimeOffset.Now);
				HI = ey3;
				Hr = EJ.pU;
				Hq = null;
				HS = null;
			}
			else
			{
				Ey ey4 = HI;
				if ((object)ey4 == null || !ey4.X().HasValue)
				{
					o__dup102463();
					return;
				}
			}
		}
		num = HI.X();
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (o__dup102465(valueOrDefault, HI.E(), P_0))
			{
				v__dup102582(valueOrDefault, HI.E(), P_0);
			}
		}
		v__dup102583(P_0);
	}

	private bool o__dup102465(int P_0, AgentState P_1, double P_2)
	{
		if (P_0 == HS && (P_1 == HV || !(P_2 - HK > 2.0)))
		{
			object obj = Hs;
			if (obj is bool && !(bool)obj)
			{
				return P_2 - HK > 10.0;
			}
			return false;
		}
		return true;
	}

	private void v__dup102582(int P_0, AgentState P_1, double P_2)
	{
		bool flag = P_0 != HS;
		HS = P_0;
		HK = P_2;
		HV = P_1;
		if (flag)
		{
			Hs = null;
			HY = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		Task.Run(async () =>
		{
			bool flag2 = o__dup102461(P_0);
			if (flag2)
			{
				flag2 = await Xm.o__dup101915(P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			bool RRF = flag2;
			string RRx = (RRF ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : ZA.v__dup100074(P_0));
			o__dup102487(() =>
			{
				if (HS == P_0)
				{
					Hs = RRF;
					HY = RRx;
				}
			});
		});
	}

	private void v__dup102583(double P_0)
	{
		Ey ey = HI;
		if ((object)ey == null)
		{
			return;
		}
		string text = ey.Z();
		if (text == null || text.Length <= 0 || HT || P_0 - Hy < 1.0)
		{
			return;
		}
		Hy = P_0;
		string RRd;
		try
		{
			FileInfo fileInfo = new FileInfo(ey.Z());
			if (!fileInfo.Exists)
			{
				return;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(ey.Z());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Length);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler.AppendFormatted(fileInfo.LastWriteTimeUtc.Ticks);
			RRd = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) ? true : false)
		{
			return;
		}
		if (RRd == HL)
		{
			return;
		}
		HT = true;
		string RRA = ey.Z();
		Bq RRw = ((Hq?.o() == RRA) ? Hq : new Bq(RRA));
		Task.Run(() =>
		{
			try
			{
				EJ RRO = RRw.v();
				o__dup102487(() =>
				{
					if (!(HI?.Z() != RRA))
					{
						Hq = RRw;
						Hr = RRO;
						HL = RRd;
					}
				});
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUP() + ex2.Message);
			}
			finally
			{
				HT = false;
				H__dup102741();
			}
		});
	}

	private bool o__dup102466(AgentKind P_0, int P_1)
	{
		return Volatile.Read(in UR).o__dup513().Any((Ey ey) => ey.v() == P_0 && ey.X() == P_1 && ey.E() == AgentState.Waiting);
	}

	private bool v__dup102584(AgentKind P_0, int P_1)
	{
		if (!o__dup102466(P_0, P_1))
		{
			return false;
		}
		o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.R(), XE.o__dup101345(P_0)), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Q()), null, 0f, NoticeGlyph.Script);
		return true;
	}

	private void v__dup102585()
	{
		Ey RRb = HI;
		if ((object)RRb == null)
		{
			return;
		}
		int? num = RRb.X();
		if (!num.HasValue)
		{
			return;
		}
		int RRj = num.GetValueOrDefault();
		if (v__dup102584(RRb.v(), RRj))
		{
			return;
		}
		string text = Hr?.Q();
		string text2 = ((text != null && text.Length > 0) ? o__dup102468(text, 160) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		ZG.o__dup102091(cA, XE.o__dup101346(RRb), text2, (string P_0) =>
		{
			o__dup102487(() =>
			{
				if (!v__dup102584(RRb.v(), RRj))
				{
					o__dup102467(RRb.v(), RRj, Eb.o__dup48(P_0));
				}
			});
		});
	}

	private void R__dup102613()
	{
		Ey RRz = HI;
		if ((object)RRz == null)
		{
			return;
		}
		int? num = RRz.X();
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			o__dup102467(RRz.v(), valueOrDefault, Eb.R(RRz.v()), true, () =>
			{
				UR = UR.o__dup516(new EL(RRz.v(), RRz.R(), RRz.Q(), AgentSignalKind.Idle, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), DateTimeOffset.Now);
			});
		}
	}

	private void Q__dup102629()
	{
		Ey RQv = HI;
		if ((object)RQv == null)
		{
			return;
		}
		int? num = RQv.X();
		if (!num.HasValue)
		{
			return;
		}
		int valueOrDefault = num.GetValueOrDefault();
		if (!v__dup102584(RQv.v(), valueOrDefault))
		{
			AgentKind agentKind = RQv.v();
			int num2 = valueOrDefault;
			AgentKind agentKind2 = RQv.v();
			AgentState agentState = RQv.E();
			bool flag = ((agentState == AgentState.Working || agentState == AgentState.Unknown) ? true : false);
			o__dup102467(agentKind, num2, Eb.o__dup49(agentKind2, flag), false, () =>
			{
				UR = UR.o__dup516(new EL(RQv.v(), RQv.R(), RQv.Q(), AgentSignalKind.End, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), DateTimeOffset.Now);
			});
		}
	}

	private void o__dup102467(AgentKind P_0, int P_1, IReadOnlyList<Ei> P_2, bool P_3 = false, Action? typed = null)
	{
		if (P_2.Count == 0)
		{
			return;
		}
		Task.Run(async () =>
		{
			if (await Xm.o__dup101916(P_1, P_2, () => o__dup102461(P_1) && (P_3 || !o__dup102466(P_0, P_1))).ConfigureAwait(continueOnCapturedContext: false))
			{
				if (typed != null)
				{
					o__dup102487(typed);
				}
			}
			else
			{
				o__dup102487(() =>
				{
					if (HS == P_1)
					{
						Hs = (o__dup102461(P_1) ? Hs : ((object)false));
					}
					o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcQ()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcE()), null, 0f, NoticeGlyph.Warning);
				});
			}
		});
	}

	private static string o__dup102468(string P_0, int P_1)
	{
		if (P_0.Length <= P_1)
		{
			return P_0;
		}
		int num = P_1 - 1;
		if (char.IsHighSurrogate(P_0[num - 1]))
		{
			num--;
		}
		return P_0.Substring(0, num) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E();
	}

	private void R__dup102614(double P_0)
	{
		if (Hz)
		{
			return;
		}
		foreach (Ey item in UR.o__dup513())
		{
			string RQG = item.Z();
			if (RQG.Length == 0)
			{
				continue;
			}
			(string, double) tuple = (HJ.TryGetValue(RQG, out (string, double) value) ? value : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), double.NegativeInfinity));
			if (P_0 - tuple.Item2 < ((tuple.Item1.Length > 0) ? 30.0 : 3.0))
			{
				continue;
			}
			HJ[RQG] = (tuple.Item1, P_0);
			Hz = true;
			Task.Run(() =>
			{
				try
				{
					string REo = Bq.o(RQG);
					o__dup102487(() =>
					{
						o__dup102469(RQG, REo, P_0);
					});
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcB() + ex.Message);
				}
				finally
				{
					Hz = false;
					H__dup102741();
				}
			});
			break;
		}
	}

	private void o__dup102469(string P_0, string P_1, double P_2)
	{
		HJ[P_0] = (P_1, P_2);
		if (HJ.Count > 32)
		{
			HashSet<string> REZ = (from ey in UR.o__dup513()
				select ey.Z()).ToHashSet();
			foreach (string item in HJ.Keys.Where((string item) => !REZ.Contains(item)).ToList())
			{
				HJ.Remove(item);
			}
		}
		Hm = HJ.Where((KeyValuePair<string, (string Name, double CheckedAt)> keyValuePair) => keyValuePair.Value.Name.Length > 0).ToDictionary((KeyValuePair<string, (string Name, double CheckedAt)> keyValuePair) => keyValuePair.Key, (KeyValuePair<string, (string Name, double CheckedAt)> keyValuePair) => keyValuePair.Value.Name);
	}

	private Xp E__dup102640()
	{
		Xp xp;
		if (!(QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.W()))
		{
			if (!cA.u())
			{
				xp = Xp.vUw;
			}
			else
			{
				Er er = UR;
				DateTimeOffset now = DateTimeOffset.Now;
				bool flag = WG.v__dup100047();
				IReadOnlyDictionary<string, string> names = Hm;
				IReadOnlyCollection<string> unseen = new _003C_003Ez__ReadOnlyArray<string>(UQ.ToArray());
				xp = o__dup102459(new Xp(er, now, flag, null, null, null, names, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), unseen));
			}
		}
		else
		{
			xp = k__dup102655();
		}
		Xp result = xp;
		result.o(UB);
		return result;
	}

	[SpecialName]
	private bool W__dup102648()
	{
		bool flag = cA.u();
		bool flag2;
		if (flag)
		{
			Ey ey = UR.Qda;
			if ((object)ey != null)
			{
				AgentState agentState = ey.E();
				if ((uint)(agentState - 1) <= 1u || (uint)(agentState - 4) <= 1u)
				{
					flag2 = true;
					goto IL_0082;
				}
			}
			flag2 = false;
			goto IL_0082;
		}
		goto IL_008a;
		IL_008a:
		return flag;
		IL_0082:
		flag = flag2;
		goto IL_008a;
	}

	private void o__dup102470(AgentKind P_0, string P_1, int? P_2)
	{
		EL eL = (cA.u() ? ET.o__dup623(P_0, P_1, P_2) : null);
		if ((object)eL != null)
		{
			o__dup102460(eL.k());
		}
		if (Uk)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 6);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.k());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.B());
			defaultInterpolatedStringHandler.AppendFormatted(P_2?.ToString() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.X());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z());
			string value;
			if ((object)eL != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler2.AppendFormatted(eL.E());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
				defaultInterpolatedStringHandler2.AppendFormatted(eL.W());
				value = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				value = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.l();
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.Length);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.M());
			defaultInterpolatedStringHandler.AppendFormatted(cA.u());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.D());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.Substring(0, Math.Min(40, P_1.Length)));
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if ((object)eL != null)
		{
			Uv.Enqueue(eL);
			H__dup102741();
		}
	}

	private void o__dup102471(string P_0, string P_1, IReadOnlyDictionary<string, string> P_2, int? P_3)
	{
		if (cA.u())
		{
			string text = EP.o__dup592(cA.K(), P_0);
			if (text != null)
			{
				EL eL = ET.o__dup628(text, P_1, P_2, P_3);
				if (Uk)
				{
					string text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.p();
					string text3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z();
					string text4;
					if ((object)eL != null)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
						defaultInterpolatedStringHandler.AppendFormatted(eL.E());
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
						defaultInterpolatedStringHandler.AppendFormatted(eL.W());
						text4 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						text4 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.l();
					}
					WA.o__dup100001(text2 + text + text3 + text4);
				}
				if ((object)eL != null)
				{
					o__dup102460(eL.k());
					Uv.Enqueue(eL);
					H__dup102741();
				}
				return;
			}
		}
		if (Uk)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.F() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.x());
		}
	}

	private void Q__dup102630(double P_0)
	{
		if (!cA.u())
		{
			Uv.Clear();
			UQ.Clear();
			if (UR.o__dup513().Count > 0)
			{
				UR = Er.xm;
			}
			o__dup102463();
			return;
		}
		DateTimeOffset now = DateTimeOffset.Now;
		Er er = UR;
		EL result;
		while (Uv.TryDequeue(out result))
		{
			UR = UR.o__dup516(result, now);
		}
		if (P_0 >= UW)
		{
			UW = P_0 + 1.0;
			UR = UR.o__dup517(now);
		}
		if (er != UR)
		{
			o__dup102472(er, UR);
		}
		o__dup102464(P_0);
		R__dup102614(P_0);
	}

	private void o__dup102472(Er P_0, Er P_1)
	{
		UQ.RemoveWhere((string text3) => !P_1.o__dup513().Any((Ey ey2) => ey2.l() == text3));
		foreach (Ey RWa in P_1.o__dup513())
		{
			Ey ey = P_0.o__dup513().FirstOrDefault((Ey ey2) => ey2.v() == RWa.v() && ey2.R() == RWa.R());
			if ((object)ey != null && ey.E() == RWa.E())
			{
				continue;
			}
			(AgentKind, string)? tuple = Hh;
			int num;
			if (tuple.HasValue)
			{
				(AgentKind, string) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item1 == RWa.v())
				{
					num = ((valueOrDefault.Item2 == RWa.R()) ? 1 : 0);
					goto IL_0124;
				}
			}
			num = 0;
			goto IL_0124;
			IL_0124:
			bool flag = (byte)num != 0;
			bool flag2 = RWa.E() == AgentState.Done;
			if (flag2)
			{
				bool flag3;
				switch (ey?.E())
				{
				case AgentState.Listening:
				case AgentState.Done:
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag2 = !flag3;
			}
			if (flag2 && !flag)
			{
				UQ.Add(RWa.l());
			}
			else
			{
				AgentState agentState = RWa.E();
				if (((uint)(agentState - 1) <= 1u || agentState == AgentState.Error) ? true : false)
				{
					UQ.Remove(RWa.l());
				}
			}
			string text = XE.o__dup101346(RWa);
			string text2 = ((RWa.C().Length > 0) ? RWa.C() : text);
			int? num2 = RWa.X();
			object obj;
			if (num2.HasValue)
			{
				int RWe = num2.GetValueOrDefault();
				obj = (Action)(() =>
				{
					ZA.o__dup100071(RWe);
				});
			}
			else
			{
				obj = null;
			}
			Action onClick = (Action)obj;
			switch (RWa.E())
			{
			case AgentState.Waiting:
				o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.g(), text), (RWa.W().Length > 0) ? (text2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + RWa.W()) : text2, onClick, Uy.F() + 3f, NoticeGlyph.Script);
				break;
			case AgentState.Done:
				if (cA.S() && (object)ey != null && ey.E() == AgentState.Working)
				{
					o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.e(), text), text2, onClick, 0f, NoticeGlyph.Script);
				}
				break;
			case AgentState.Error:
				o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.t(), text), (RWa.W().Length > 0) ? (text2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + RWa.W()) : text2, onClick, 0f, NoticeGlyph.Warning);
				break;
			}
		}
	}

	private void o__dup102473(Wf P_0, XW P_1)
	{
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.W())
		{
			return;
		}
		switch (P_1.o())
		{
		case IslandHit.AgentPill:
		{
			Ey ey = UR.Qda;
			if ((object)ey != null)
			{
				o__dup102462(ey);
			}
			P_0.Q().k(CardPanel.Agents);
			P_0.o__dup100135(true, cf.Elapsed.TotalSeconds);
			break;
		}
		case IslandHit.AgentRow:
		{
			IReadOnlyList<Ey> readOnlyList = UE.N();
			if (P_1.v() < readOnlyList.Count)
			{
				o__dup102462(readOnlyList[P_1.v()]);
			}
			break;
		}
		case IslandHit.AgentBack:
			o__dup102463();
			break;
		case IslandHit.AgentReply:
			v__dup102585();
			break;
		case IslandHit.AgentStop:
			R__dup102613();
			break;
		case IslandHit.AgentNew:
			Q__dup102629();
			break;
		case IslandHit.AgentTerminal:
		{
			int? num = HI?.X();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (!ZA.o__dup100071(valueOrDefault))
				{
					o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.w()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.f()), null, 0f, NoticeGlyph.Script);
				}
			}
			break;
		}
		case IslandHit.AgentsClear:
			UR = UR.E();
			UQ.Clear();
			break;
		}
	}

	private Xp k__dup102655()
	{
		DateTimeOffset now = DateTimeOffset.Now;
		if (UX == null)
		{
			UX = Er.xm.o__dup516(new EL(AgentKind.Hermes, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.A(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.d(), AgentSignalKind.Start, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.O(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), now.AddMinutes(-26.0)).o__dup516(new EL(AgentKind.Claude, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.H(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.U(), AgentSignalKind.Done, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.c(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), now.AddSeconds(-3.0)).o__dup516(new EL(AgentKind.Codex, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.h(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.I(), AgentSignalKind.Waiting, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.u(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.S(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), now.AddSeconds(-48.0))
				.o__dup516(new EL(AgentKind.Claude, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.K(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.V(), AgentSignalKind.Tool, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.s(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Y(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), now.AddMinutes(-4.0).AddSeconds(-12.0));
		}
		Er? er = UX;
		DateTimeOffset dateTimeOffset = now;
		IReadOnlyDictionary<string, string> names = UN;
		IReadOnlyCollection<string> unseen = new _003C_003Ez__ReadOnlySingleElementList<string>(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.L());
		Xp xp = new Xp(er, dateTimeOffset, true, null, null, null, names, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), unseen);
		if (!UZ)
		{
			return xp;
		}
		Ey ey = UX.o__dup513().First((Ey P_0) => P_0.R() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.K());
		EJ eJ = new EJ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.y(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.r(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.T(), new En(new _003C_003Ez__ReadOnlyArray<string>(new string[2]
		{
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.q(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.i()
		}), 3, 9, 2, 0, 1), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), new _003C_003Ez__ReadOnlyArray<Em>(new Em[6]
		{
			new Em(AgentToolKind.Reading, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.q()),
			new Em(AgentToolKind.Searching, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.b()),
			new Em(AgentToolKind.Planning, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new Em(AgentToolKind.Command, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.j()),
			new Em(AgentToolKind.Editing, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.i()),
			new Em(AgentToolKind.Editing, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.q())
		}), 3, 5);
		Xp result = xp;
		result.QUF = ey;
		result.QUx = eJ;
		result.o((bool?)true);
		return result;
	}

	private void B__dup102662()
	{
		Ul.o__dup100236(() =>
		{
			hf = true;
			H__dup102741();
		});
		hp.o(() =>
		{
			hf = true;
			H__dup102741();
		});
		Ul.R(() =>
		{
			o__dup102487(() =>
			{
				foreach (Wf item in Ur)
				{
					CaptureKind? captureKind = item.Q().vR();
					if (captureKind.HasValue)
					{
						CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
						item.Q().o(Ul.o__dup100237(valueOrDefault).Count, item.E().E__dup101748());
					}
				}
			});
		});
		Ul.R();
	}

	private bool o__dup102474(Wf P_0)
	{
		CaptureKind? captureKind = P_0.Q().vR();
		if (captureKind.HasValue)
		{
			CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
			XW xW = P_0.c();
			if (xW.o() == IslandHit.CaptureCard)
			{
				int count = Ul.o__dup100237(valueOrDefault).Count;
				if (xW.v() >= count)
				{
					return false;
				}
				P_0.Q().o(xW.v(), count);
				P_0.Q().R(xW.v());
				hf = true;
				H__dup102741();
				return true;
			}
		}
		return false;
	}

	private bool v__dup102586(Wf P_0)
	{
		if (P_0.Q().W() || Sy.k() || !P_0.Q().Q(CardPanel.Launcher))
		{
			return false;
		}
		P_0.Q().k(CardPanel.Launcher);
		P_0.Q().o(CaptureKind.Recording);
		if (!P_0.C())
		{
			P_0.o__dup100135(true, cf.Elapsed.TotalSeconds);
		}
		hf = true;
		H__dup102741();
		return true;
	}

	private void o__dup102475(Wf P_0, CaptureKind P_1)
	{
		if (P_1 == CaptureKind.Recording && Ir.o__dup101829())
		{
			vS__dup102805();
		}
		else
		{
			P_0.Q().o(P_1);
		}
	}

	private void v__dup102587(Wf P_0, XW P_1)
	{
		XQ xQ = P_0.Q();
		CaptureKind? captureKind = xQ.vR();
		if (!captureKind.HasValue)
		{
			return;
		}
		CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
		IReadOnlyList<QX> readOnlyList = Ul.o__dup100237(valueOrDefault);
		switch (P_1.o())
		{
		case IslandHit.CaptureBack:
			xQ.vZ();
			UC = 0;
			break;
		case IslandHit.CaptureTab:
			xQ.o((CaptureKind)P_1.v());
			break;
		case IslandHit.CaptureGridToggle:
			xQ.vN();
			break;
		case IslandHit.CaptureCard:
			if (P_1.v() < readOnlyList.Count)
			{
				bool flag = xQ.vE() == P_1.v();
				xQ.o(P_1.v(), readOnlyList.Count);
				if (flag)
				{
					xQ.v(-1);
				}
				else
				{
					xQ.R(P_1.v());
				}
			}
			break;
		case IslandHit.CapturePrevious:
		case IslandHit.CaptureNext:
		{
			int num = ((P_1.o() == IslandHit.CaptureNext) ? 1 : (-1));
			if (xQ.vQ())
			{
				xQ.o(xQ.vX() + (float)num * P_0.E().W__dup101762(), P_0.E().E__dup101748());
			}
			else
			{
				xQ.o(xQ.vk() + num, readOnlyList.Count);
			}
			break;
		}
		case IslandHit.CaptureFolder:
			if (P_1.v() < 0)
			{
				o__dup102478((readOnlyList.Count > 0) ? readOnlyList[0].v() : null, valueOrDefault);
				break;
			}
			goto case IslandHit.CaptureCopy;
		case IslandHit.CaptureCopy:
		case IslandHit.CaptureOpen:
			if (xQ.vE() >= 0 && xQ.vE() < readOnlyList.Count)
			{
				QX qX = readOnlyList[xQ.vE()];
				xQ.v(-1);
				if (P_1.o() == IslandHit.CaptureCopy)
				{
					o__dup102477(qX);
				}
				else if (P_1.o() == IslandHit.CaptureFolder)
				{
					o__dup102478(qX.v(), valueOrDefault);
				}
				else
				{
					X__dup102672(qX.v());
				}
			}
			break;
		case IslandHit.CaptureTake:
			v__dup102588(P_0, valueOrDefault);
			break;
		}
		hf = true;
	}

	private void v__dup102588(Wf P_0, CaptureKind P_1)
	{
		switch (P_1)
		{
		case CaptureKind.Screenshot:
			vI__dup102803();
			return;
		case CaptureKind.Snip:
			o__dup102535(CaptureKind.Snip);
			return;
		}
		if (!Ir.o__dup101829())
		{
			P_0.S();
		}
		vS__dup102805();
	}

	private void o__dup102476(Wf P_0, CaptureKind P_1, int P_2)
	{
		UC += P_2;
		if (Math.Abs(UC) >= 120)
		{
			int num = UC / 120;
			UC -= num * 120;
			XQ xQ = P_0.Q();
			if (xQ.vQ())
			{
				xQ.o(xQ.vX() - (float)num * P_0.E().W__dup101762(), P_0.E().E__dup101748());
			}
			else
			{
				xQ.o(xQ.vk() - num, Ul.o__dup100237(P_1).Count);
			}
		}
	}

	private void o__dup102477(QX P_0)
	{
		Nl.o__dup100519(() =>
		{
			Exception RkX = default;
			try
			{
				DataObject dataObject = new DataObject();
				dataObject.SetFileDropList(new StringCollection { P_0.v() });
				if (!P_0.E())
				{
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.UriSource = new Uri(P_0.v());
					bitmapImage.EndInit();
					bitmapImage.Freeze();
					dataObject.SetImage(bitmapImage);
				}
				Clipboard.SetDataObject(dataObject, copy: true);
				o__dup102487(() =>
				{
					o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), Path.GetFileName(P_0.v()), null, 0f, NoticeGlyph.Camera);
				});
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				RkX = ex;
				return (RkX is COMException || RkX is IOException || RkX is NotSupportedException || RkX is UriFormatException) ? true : false;
			}).Invoke())
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vce() + RkX.Message);
				o__dup102487(() =>
				{
					o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vck()), RkX.Message, null, 0f, NoticeGlyph.Warning);
				});
			}
		});
	}

	private static void o__dup102478(string? P_0, CaptureKind P_1)
	{
		try
		{
			using ((P_0 != null && File.Exists(P_0)) ? Process.Start(new ProcessStartInfo(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.n(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.J() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m())
			{
				UseShellExecute = true
			}) : Process.Start(new ProcessStartInfo((P_1 == CaptureKind.Recording) ? kD.v() : kD.o__dup100235())
			{
				UseShellExecute = true
			}))
			{
			}
		}
		catch (Exception ex) when ((ex is Win32Exception || ex is InvalidOperationException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.z() + ex.Message);
		}
	}

	[SpecialName]
	private NM X__dup102669()
	{
		return Up ?? (Up = Z__dup102675());
	}

	private NM Z__dup102675()
	{
		NM nM = new NM(() => new kF(Ux.o__dup100841(), Ux.v__dup100861(), Ux.R__dup100866()));
		nM.o(Uw);
		nM.o__dup101029(Uf);
		nM.o__dup101027(H__dup102741);
		nM.o__dup101028((Zc P_0) =>
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.vrd);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.vrO);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.o());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.v());
			string Rkr = defaultInterpolatedStringHandler.ToStringAndClear();
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.q(Rkr);
				return wI;
			});
			H__dup102741();
		});
		return nM;
	}

	private static bool o__dup102479(WI P_0)
	{
		if (P_0.RP().Trim().Length <= 0)
		{
			return P_0.Qo().Trim().Length > 0;
		}
		return true;
	}

	private static bool v__dup102589(WI P_0)
	{
		if (P_0.QR())
		{
			return o__dup102479(P_0);
		}
		return false;
	}

	private static bool o__dup102480(string P_0, string P_1)
	{
		if (P_1.Trim().Length > 0)
		{
			return !string.Equals(P_0.Trim(), P_1.Trim(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private Xg N__dup102680()
	{
		bool flag = v__dup102589(cA);
		string[] array = (flag ? new string[2]
		{
			kg.o__dup100859(Ux.v__dup100861()),
			kg.o__dup100859(Ux.R__dup100866())
		}.Where((string P_0) => P_0.Length > 0).ToArray() : Array.Empty<string>());
		return new Xg(flag, Up?.F() ?? false, array);
	}

	private void l__dup102685()
	{
		cH.Enqueue((WI P_0) =>
		{
			WI wI = P_0.Qa();
			wI.vg(!P_0.QR());
			return wI;
		});
		H__dup102741();
	}

	private void C__dup102690()
	{
		Ux.o__dup100842(() =>
		{
			Up?.p();
		});
		Ux.o__dup100843((Action<QC>?)o__dup102482);
	}

	private void o__dup102481(WI P_0, WI? previous)
	{
		bool flag = v__dup102589(P_0) && !Sy.k();
		Ux.o__dup100844(flag ? P_0.RP() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), flag ? P_0.Qo() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		Uw = new kx(o__dup102484(P_0.QQ(), kx.Gy.v()), (byte)Math.Round((double)Math.Clamp(P_0.QE(), 0, 100) * 2.55), o__dup102484(P_0.QW(), kx.Gy.Q()), Math.Clamp(P_0.Qk(), 10, 28), XH.o(P_0.p(), P_0.g()).E(), o__dup102509(cA, 0.6f));
		Uf = o__dup102485(P_0.QB());
		NM nM = Up;
		if (nM != null)
		{
			nM.o(Uw);
			nM.o__dup101029(Uf);
			if ((object)previous != null && v__dup102589(previous) && !flag && nM.F())
			{
				nM.x();
			}
		}
		if ((((object)previous != null) & flag) && (!v__dup102589(previous) || o__dup102480(previous.RP(), P_0.RP()) || o__dup102480(previous.Qo(), P_0.Qo())))
		{
			NM? nM2 = Up;
			if (nM2 == null || !nM2.F())
			{
				X__dup102669().v__dup101004(A__dup102735().d());
			}
		}
	}

	private void M__dup102695()
	{
		X__dup102669().o__dup101030(A__dup102735().d());
	}

	private void o__dup102482(QC P_0)
	{
		if (cA.Qv())
		{
			NM? nM = Up;
			if (nM == null || !nM.F())
			{
				Interlocked.Exchange(ref Ug, P_0);
				H__dup102741();
			}
		}
	}

	private void E__dup102641(double P_0)
	{
		bool flag = v__dup102589(cA);
		foreach (Wf item in Ur)
		{
			item.E().Z__dup101794(Up?.F() ?? false);
			item.E().v__dup101640(flag);
		}
		if ((object)Volatile.Read(in Ug) == null)
		{
			return;
		}
		bool flag2 = cV > P_0 && (cS != HudKind.Notification || (object)QdK != Ua);
		double num = Math.Max(Ue, flag2 ? cV : 0.0);
		if (P_0 < num)
		{
			if (Interlocked.Exchange(ref Ut, 1) == 0)
			{
				Task.Delay(TimeSpan.FromSeconds(num - P_0 + 0.05)).ContinueWith(delegate
				{
					Volatile.Write(ref Ut, 0);
					H__dup102741();
				});
			}
			return;
		}
		QC qC = Interlocked.Exchange(ref Ug, null);
		if ((object)qC != null)
		{
			NM? nM = Up;
			if (nM == null || !nM.F())
			{
				Ue = P_0 + 2.5;
				string text = ((qC.v() == ChatPlatform.Twitch) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.P() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.G());
				string text2 = ((qC.B().Length > 0) ? (qC.B() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + qC.E()) : qC.E());
				o__dup102490(Ua = new BQ(0u, text, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), qC.Q(), text2, o__dup102483(qC.v()), NoticeGlyph.Message, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), M__dup102695);
				o__dup102501(HudKind.Notification, 4f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}
	}

	private static SKImage o__dup102483(ChatPlatform P_0)
	{
		if (UA.TryGetValue(P_0, out SKImage value))
		{
			return value;
		}
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(64, 64, SKColorType.Rgba8888, SKAlphaType.Premul));
		sKSurface.Canvas.Clear(SKColors.Transparent);
		NM.o(sKSurface.Canvas, P_0, SKRect.Create(4f, 4f, 56f, 56f));
		value = sKSurface.Snapshot();
		UA[P_0] = value;
		return value;
	}

	private static SKColor o__dup102484(string P_0, SKColor P_1)
	{
		if (!SKColor.TryParse(P_0.Trim(), out var color))
		{
			return P_1;
		}
		return color.WithAlpha(byte.MaxValue);
	}

	private static Zc? o__dup102485(string P_0)
	{
		string[] array = P_0.Split(',');
		if (array.Length != 4 || !array.All((string text) => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var _)))
		{
			return null;
		}
		int[] array2 = array.Select((string text) => int.Parse(text, CultureInfo.InvariantCulture)).ToArray();
		int num = array2[2];
		bool flag = ((num < 100 || num > 16000) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			int num2 = array2[3];
			bool flag3 = ((num2 < 80 || num2 > 16000) ? true : false);
			flag2 = flag3;
		}
		if (flag2 || Math.Abs(array2[0]) > 64000 || Math.Abs(array2[1]) > 64000)
		{
			return null;
		}
		return new Zc
		{
			vrd = array2[0],
			vrO = array2[1],
			vrH = array2[0] + array2[2],
			vrU = array2[1] + array2[3]
		};
	}

	private void D__dup102700()
	{
		DateTimeOffset now = DateTimeOffset.Now;
		Ux.o__dup100847(new _003C_003Ez__ReadOnlyArray<QC>(new QC[7]
		{
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vo(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vR(), 2003199u, now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vQ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vW(), 0u, now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vk(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vX(), 16744272u, now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vN(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vl(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vC(), 0u, now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vD(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vF(), 0u, now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vx(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vp(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.va(), 10145074u, now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ve(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vw(), 14315734u, now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())
		}));
	}

	private void o__dup102486(bool P_0)
	{
		Ux.o__dup100847(Array.Empty<QC>());
		QC[] Rvm = new QC[12]
		{
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vR(), 2003199u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vA(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vW(), 0u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vd(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vO(), 16744272u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vD(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vF(), 0u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vx(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vc(), 10145074u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vh(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vl(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vI(), 0u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vu(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vw(), 14315734u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vK(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vV(), 52945u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vs(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vL(), 0u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vy(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vT(), 16766720u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vi(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vb(), 0u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			new QC(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vJ(), 16738740u, default, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())
		};
		int RvJ = 0;
		Timer Rvz = null;
		Rvz = new Timer(delegate
		{
			if (RvJ >= Rvm.Length)
			{
				Rvz?.Dispose();
			}
			else
			{
				kg kg2 = Ux;
				QC qC = Rvm[RvJ++].Z();
				qC.o(DateTimeOffset.Now);
				kg2.o__dup100848(qC);
			}
		}, null, 1800, 1300);
		lock (cY)
		{
			cY.Add(Rvz);
		}
		if (P_0)
		{
			o__dup102502(1500, () =>
			{
				o__dup102487(() =>
				{
					o__dup102495((XQ xQ) =>
					{
						xQ.g(true);
					});
					M__dup102695();
				});
			});
			return;
		}
		o__dup102487(() =>
		{
			o__dup102495((XQ xQ) =>
			{
				xQ.g(true);
			});
		});
	}

	private void F__dup102705()
	{
		Up?.Dispose();
		Ux.Dispose();
	}

	[SpecialName]
	private double x__dup102710()
	{
		if (!A__dup102735().e().v())
		{
			return global::R.Ru.o(cA.d(), p__dup102715());
		}
		return Math.Max(global::R.Ru.o(cA.d(), p__dup102715()), 1.0 / 30.0);
	}

	[SpecialName]
	private bool p__dup102715()
	{
		return Ur.Any((Wf P_0) => P_0.R() && !P_0.H());
	}

	private long Kfq;

	private long Kfn;

	private int Kfk;

	private int Kfd;

	private long Kft;

	private long Kfm;

	private bool Kfmin;

	private static string KfClass(nint P_0)
	{
		if (P_0 == 0)
		{
			return string.Empty;
		}
		char[] array = new char[128];
		int num = ZV.o__dup100943(P_0, array, array.Length);
		return (num > 0) ? new string(array, 0, num) : string.Empty;
	}

	private static int KfKind(nint P_0)
	{
		if (P_0 == 0)
		{
			return 0;
		}
		string text = KfClass(P_0);
		if (text == "ControlCenterWindow")
		{
			return 1;
		}
		if (text == "Windows.UI.Core.CoreWindow")
		{
			ZV.v__dup100970(P_0, out uint num);
			if (num != 0 && string.Equals(Path.GetFileNameWithoutExtension(ZW.v((int)num)), "ShellExperienceHost", StringComparison.OrdinalIgnoreCase))
			{
				return 2;
			}
		}
		return 0;
	}

	private void PollSystemFlyout()
	{
		long now = Environment.TickCount64;
		int num = KfKind(ZV.k__dup100993());
		if (num != 0)
		{
			if (num == 1)
			{
				Kfq = now;
			}
			else
			{
				Kfn = now;
			}
			Kfk = num;
			return;
		}
		if (Kfk != 0)
		{
			Kfd = Kfk;
			Kft = now;
			Kfk = 0;
		}
	}

	private void ToggleSystemFlyout(int P_0, params ushort[] P_1)
	{
		long now = Environment.TickCount64;
		PollSystemFlyout();
		int num = KfKind(ZV.k__dup100993());
		if (num == P_0)
		{
			Zp.o__dup100762(27);
			Kfq = (Kfn = 0L);
			Kfk = 0;
			return;
		}
		long num2 = ((P_0 == 1) ? Kfq : Kfn);
		bool flag = (Kfk == P_0 && now - num2 <= 600) || (Kfd == P_0 && now - Kft <= 600);
		if (P_0 == 1)
		{
			Kfq = 0L;
		}
		else
		{
			Kfn = 0L;
		}
		if (Kfd == P_0)
		{
			Kfd = 0;
		}
		if (!flag)
		{
			Zp.o__dup100762(P_1);
		}
	}

	private bool FullscreenForegroundNow()
	{
		nint num = ZV.k__dup100993();
		if (num == 0 || ZV.x(num) || !ZV.F(num))
		{
			return false;
		}
		ZV.v__dup100970(num, out uint num2);
		if (num2 == (uint)Environment.ProcessId)
		{
			return false;
		}
		string text = KfClass(num);
		if (text == "Progman" || text == "WorkerW" || text == "Shell_TrayWnd" || text == "Shell_SecondaryTrayWnd" || text == "ControlCenterWindow")
		{
			return false;
		}
		if (!ZV.o__dup100941(num, out Zc zc))
		{
			return false;
		}
		nint num3 = ZV.W__dup100991(num, 2u);
		if (num3 == 0)
		{
			return false;
		}
		Zu zu = new Zu
		{
			vrJ = (uint)Marshal.SizeOf<Zu>()
		};
		if (!ZV.o__dup100915(num3, ref zu))
		{
			return false;
		}
		Zc vrm = zu.vrm;
		return zc.vrd <= vrm.vrd + 2 && zc.vrO <= vrm.vrO + 2 && zc.vrH >= vrm.vrH - 2 && zc.vrU >= vrm.vrU - 2;
	}

	private bool AllAppsMinimized()
	{
		long now = Environment.TickCount64;
		if (now - Kfm < 80)
		{
			return Kfmin;
		}
		Kfm = now;
		bool any = false;
		uint myPid = (uint)Environment.ProcessId;
		ZV.o__dup100940(delegate(nint P_0, nint P_1)
		{
			if (P_0 == 0 || !ZV.F(P_0) || ZV.x(P_0))
			{
				return true;
			}
			if (((long)ZV.R__dup100977(P_0, -20) & 0x80L) != 0)
			{
				return true;
			}
			ZV.v__dup100970(P_0, out uint num);
			if (num == myPid)
			{
				return true;
			}
			string text = KfClass(P_0);
			if (text == "Progman" || text == "WorkerW" || text == "Shell_TrayWnd" || text == "Shell_SecondaryTrayWnd" || text == "Button" || text == "ControlCenterWindow" || text == "Windows.UI.Core.CoreWindow" || text == "ApplicationManager_ImmersiveShellWindow" || text == "MultitaskingViewFrame" || text == "ForegroundStaging" || text == "Windows.UI.Composition.DesktopWindowContentBridge")
			{
				return true;
			}
			if (ZV.E__dup100988(P_0, 4u) != 0)
			{
				return true;
			}
			if (ZV.v__dup100972(P_0, 14u, out int num2, 4) == 0 && num2 != 0)
			{
				return true;
			}
			if (!ZV.o__dup100941(P_0, out Zc zc) || zc.o() <= 0 || zc.v() <= 0)
			{
				return true;
			}
			any = true;
			return false;
		}, 0);
		Kfmin = !any;
		return Kfmin;
	}

	[SpecialName]
	private bool g__dup102720()
	{
		return Ur.Any((Wf P_0) => P_0.R() && P_0.W().B()) || FullscreenForegroundNow();
	}

	[SpecialName]
	private bool a__dup102725()
	{
		BD bD = Un.o__dup100335();
		if (bD.o())
		{
			return !bD.R();
		}
		return false;
	}

	private static WI e__dup102730()
	{
		WI wI = NB.o(WI.QN());
		if (Enum.TryParse<IslandPosition>(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vm()), ignoreCase: true, out var result))
		{
			WI wI2 = wI.Qa();
			wI2.o__dup100307(result);
			wI2.W(220);
			wI = wI2;
		}
		string environmentVariable = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vz());
		if (environmentVariable != null && environmentVariable.Length > 0)
		{
			WI wI3 = wI.Qa();
			wI3.v__dup100294(environmentVariable);
			wI3.R__dup100300(XH.v(environmentVariable) ?? wI.g());
			wI = wI3;
		}
		if (Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vG()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP())
		{
			WI wI4 = wI.Qa();
			wI4.Y(true);
			wI4.L(true);
			wI = wI4;
		}
		string environmentVariable2 = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ro());
		if (environmentVariable2 != null && environmentVariable2.Length > 0)
		{
			WI wI5 = wI.Qa();
			wI5.k(environmentVariable2);
			wI = wI5;
		}
		Zm.o__dup100566(wI.RU());
		return wI;
	}

	private void o__dup102487(Action P_0)
	{
		cU.Enqueue(P_0);
		H__dup102741();
	}

	private void R__dup102615(Wf P_0)
	{
		P_0.E().Q__dup101730(We.o(cA.Y(), Zn.v()));
		bool flag = We.o(cA.L(), Zn.R());
		P_0.Q().S(flag);
		P_0.E().E__dup101749(flag);
		XV.vIV = !flag;
		P_0.Vc = true;
	}

	private void o__dup102488(object? sender, UserPreferenceChangedEventArgs P_1)
	{
		UserPreferenceCategory category = P_1.Category;
		bool flag = ((category == UserPreferenceCategory.General || category == UserPreferenceCategory.Locale) ? true : false);
		bool RRo = flag;
		o__dup102487(() =>
		{
			if (RRo)
			{
				CultureInfo.CurrentCulture.ClearCachedData();
				foreach (Wf item in Ur)
				{
					item.Q().Q(o__dup102489(cA, item));
				}
			}
			foreach (Wf item2 in Ur)
			{
				R__dup102615(item2);
			}
			XL.v();
			hf = true;
		});
	}

	private static float o__dup102489(WI P_0, Wf P_1)
	{
		OverlayItem overlayItem = P_0.Qdn;
		bool flag = P_0.RM();
		float num = Eg.o__dup258(overlayItem, false, false, !global::o.K.o__dup107(global::o.K.o__dup104(), CultureInfo.CurrentCulture), flag);
		if (!(P_1.l() > 0f))
		{
			return num;
		}
		return Math.Min(P_1.l(), num);
	}

	private void o__dup102490(BQ P_0, Action? onClick, bool P_2 = false)
	{
		SM.Enqueue(new o(P_0, onClick, P_2));
	}

	[SpecialName]
	[CompilerGenerated]
	public bool f__dup102733()
	{
		return hO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup102590(bool P_0)
	{
		hO = P_0;
	}

	[SpecialName]
	private Wf A__dup102735()
	{
		return Ur[0];
	}

	public Ww()
	{
		IV = new BX(() => cf.Elapsed.TotalSeconds);
		Iy = new kh(cf);
		Ir = new Bw(() => cf.Elapsed.TotalSeconds);
		SL = new BL(o__dup102487);
	}

	public int d__dup102737()
	{
		O__dup102739();
		Wf wf = A__dup102735();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RR());
		defaultInterpolatedStringHandler.AppendFormatted(wf.v().C());
		defaultInterpolatedStringHandler.AppendFormatted(wf.v().M() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RQ() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
		defaultInterpolatedStringHandler.AppendFormatted(Ur.Count);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RE());
		WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		Uq.o(wf.o__dup100114().o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW(), wf.o__dup100114().Q());
		wf.o__dup100114().R((Action<uint>?)o__dup102507);
		wf.o__dup100114().D(Uq.R);
		wf.o__dup100114().o((Action<uint>?)delegate
		{
			cc = true;
			hH = 0.0;
			H__dup102741();
		});
		wf.o__dup100114().N(() =>
		{
			cc = true;
			hH = 0.0;
			H__dup102741();
		});
		wf.o__dup100114().C(Xy.E__dup102333);
		wf.o__dup100114().X(() =>
		{
			hA = false;
		});
		wf.o__dup100114().x(Un.R);
		wf.o__dup100114().g(NB.R);
		wf.o__dup100114().g(kO.R);
		wf.o__dup100114().g(() =>
		{
			Uj.R__dup100430();
		});
		wf.o__dup100114().g(() =>
		{
			KR?.C();
		});
		UT.o__dup101861(H__dup102741);
		UT.v__dup101878();
		if (Ud)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(62, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rk());
			defaultInterpolatedStringHandler2.AppendFormatted(Environment.ProcessorCount);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RB());
			defaultInterpolatedStringHandler2.AppendFormatted((double)GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1073741824.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RZ());
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
			XI.v__dup101116(0.5);
		}
		o__dup102502(Ud ? 60000 : 8000, () =>
		{
			ks.E();
			Zt.E();
			o__dup102487(() =>
			{
				ZG.R__dup102257(cA, i__dup102763(), o__dup102508);
			});
			ZG.o__dup102169(() =>
			{
				UL = true;
				if (KU)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZK());
				}
				H__dup102741();
			});
		});
		Ui.o(() =>
		{
			o__dup102487(c__dup102745);
		});
		Ui.R(() =>
		{
			hN = true;
			ut = 0.0;
			H__dup102741();
		});
		Ui.v();
		Un.o__dup100337(o__dup102497);
		UJ.o__dup101942(() =>
		{
			o__dup102487(() =>
			{
				if (cA.B() && !h__dup102747())
				{
					o__dup102501(HudKind.Brightness, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
			});
		});
		UJ.o__dup101943(ZV.v__dup100971(A__dup102735().k()));
		UJ.R();
		Um.o((BluetoothEvent P_0, kW P_1) =>
		{
			o__dup102487(() =>
			{
				o__dup102498(P_0, P_1);
			});
		});
		Um.v();
		Uz.o(H__dup102741);
		Uz.R();
		UG.o(H__dup102741);
		UG.R();
		S__dup102753();
		UP.o__dup100263(o__dup102499);
		UP.R__dup100274();
		if (cA.W())
		{
			Ub.R();
		}
		wf.o__dup100114().D(() =>
		{
			if (cA.W() && !Sy.k())
			{
				Ub.R();
			}
		});
		Zf.E__dup100434();
		q__dup102762();
		co.o__dup100032(wf.o__dup100114().o());
		co.o__dup100028((Action?)H__dup102741);
		co.o__dup100028(() =>
		{
			ci = ci.v(vW__dup102777());
		});
		co.o__dup100031((Action<bool>?)Q__dup102632);
		co.o__dup100029((Action<IReadOnlyList<BU>>?)o__dup102500);
		cv.o__dup100624(wf.o__dup100114(), o__dup102487);
		cv.o__dup100623(H__dup102741);
		cv.o__dup100623(vj__dup102818);
		cv.R__dup100638(() =>
		{
			cT = 0f;
		});
		cv.o__dup100621(TimeSpan.FromHours(Math.Clamp(cA.vp(), 1, 720)));
		cv.o__dup100620(Math.Clamp(cA.vx(), 3, 50));
		if (cA.vF())
		{
			cv.e();
		}
		hQ.R(() =>
		{
			cP = 0f;
		});
		hQ.o(H__dup102741);
		hE.v__dup101150(H__dup102741);
		hE.o((IReadOnlyList<QE> P_0) =>
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.o__dup100319(P_0);
				return wI;
			});
			H__dup102741();
		});
		hE.Q__dup101177(() =>
		{
			v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zs());
		});
		hE.QHu = (string P_0) => EE.o(P_0, from wU in cA.Rh()
			select wU.R(), Bn.vDH.Select((BJ bJ) => bJ.Q()));
		hE.o((string P_0, string P_1, string P_2) =>
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				List<WU> list = new List<WU>();
				list.AddRange(from wU in wI2.Rh()
					where wU.R() != P_1
					select wU);
				list.Add(new WU(P_0, P_1, P_2));
				wI.o__dup100318(new _003C_003Ez__ReadOnlyList<WU>(list));
				return wI;
			});
			H__dup102741();
		});
		cR.o__dup101097(wf.o__dup100114());
		cR.o__dup101096(R__dup102617);
		cQ.o__dup101227(H__dup102741);
		cE.o__dup100439(H__dup102741);
		cW.o(H__dup102741);
		ck.o__dup100369(() =>
		{
			Q__dup102636(WidgetTiles.Website);
			H__dup102741();
		});
		cB.o__dup100283(() =>
		{
			Q__dup102636(WidgetTiles.Currency);
			H__dup102741();
		});
		cZ.o__dup101061(H__dup102741);
		SystemEvents.UserPreferenceChanged += o__dup102488;
		cC.o__dup101253(vB__dup102779);
		cC.E(() =>
		{
			hl = true;
			H__dup102741();
		});
		cC.R(() =>
		{
			hC = true;
			H__dup102741();
		});
		cC.o__dup101254((Qo P_0) =>
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.s(P_0.v__dup378());
				wI.E(P_0.R__dup386());
				return wI;
			});
			H__dup102741();
		});
		cC.o__dup101255(new Qo(cA.vu(), cA.vS()));
		hM = cC.o__dup101251().v();
		cg.o__dup102020(H__dup102741);
		cg.v__dup102035();
		cg.o__dup102024(cC.o__dup101251().o(), cC.B());
		cp.o__dup100170(H__dup102741);
		cp.o__dup100171((Action<string>?)W__dup102653);
		cp.Q();
		ca.o__dup100077(H__dup102741);
		ce.o__dup100364(wf.o__dup100114().o());
		foreach (Wf item in Ur)
		{
			item.E().o__dup101335(ce.o__dup100362());
		}
		ve__dup102792();
		v__dup102595(cA, null);
		vz__dup102823();
		Zt.R();
		if (f__dup102733())
		{
			b__dup102764();
		}
		z__dup102769();
		m__dup102768();
		vY__dup102810();
		vM__dup102785();
		return 0;
	}

	private void O__dup102739()
	{
		List<Zu> list = ZV.E__dup100987();
		if (list.Count == 0)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RN());
		}
		int num = ZV.o__dup100947(list, cA.vv());
		o__dup102491(list[num], true);
		if (!cA.j())
		{
			return;
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (num2 != num)
			{
				o__dup102491(list[num2], false);
			}
		}
	}

	private void o__dup102491(Zu P_0, bool P_1)
	{
		Wf wf = new Wf(Uy, P_0, P_1);
		try
		{
			Q__dup102631(wf);
		}
		catch
		{
			try
			{
				wf.Dispose();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rl() + ex.Message);
			}
			throw;
		}
		Ur.Add(wf);
	}

	private void Q__dup102631(Wf P_0)
	{
		P_0.o__dup100125(cA);
		P_0.o__dup100118((Action<Wf, XW, float, float>?)v__dup102592);
		P_0.R((Action<Wf, XW, float, float>?)o__dup102496);
		P_0.o__dup100119((Action<Wf, int>?)o__dup102504);
		P_0.E((Wf wf, int num) =>
		{
			C__dup102692(num);
		});
		P_0.Qds = (int num) => SD.v(num);
		P_0.R((Action<Wf, int>?)v__dup102593);
		P_0.k((Wf wf, int num2) =>
		{
			int num = E__dup102644(num2);
			if (num >= 0)
			{
				Bc.v__dup100025(ci.o(vW__dup102777(), co.QHU[num].v()));
			}
		});
		P_0.o__dup100121((Action<Wf, WidgetTiles>?)o__dup102565);
		P_0.o__dup100120((Wf wf) =>
		{
			if (!o__dup102474(wf))
			{
				B__dup102664(wf);
			}
		});
		P_0.E().o__dup101432(XH.o(cA.p(), cA.g()));
		P_0.E().R__dup101703(cA.V());
		P_0.E().W__dup101764(cA.O() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RC());
		P_0.E().k__dup101773(cA.h());
		P_0.E().B__dup101782(cA.I() ?? cA.vA());
		P_0.E().X__dup101789(cA.RM());
		P_0.E().o__dup101441(global::R.Ra.o(cA.RD()));
		P_0.E().p__dup101822(global::Q.Qv.v(cA.H()));
		P_0.E().E__dup101754(global::Q.Qv.o__dup509(cA.U()));
		P_0.E().R__dup101701(cA.vg());
		P_0.E().g__dup101825(Sy.W());
		P_0.Q(P_0.E().p__dup101821().X());
		P_0.E().o__dup101335(ce.o__dup100362());
		P_0.E().X__dup101792(SL.R__dup100775());
		P_0.o__dup100122(global::R.RH.o(cA.vR()));
		R__dup102615(P_0);
		o__dup102492(P_0.Q());
	}

	private void o__dup102492(XQ P_0)
	{
		P_0.W(R__dup102619(cA));
		P_0.k(cA.vQ());
		P_0.B(cA.vk());
		P_0.R(global::R.RA.o(cA.w()));
		P_0.v(cA.q());
		P_0.E(global::R.Rf.o(cA.c()));
		P_0.d(cA.t() == IslandShape.Notch);
		P_0.Z(cA.vM());
		P_0.N(cA.vF());
		P_0.x(cA.RK());
		P_0.p(cA.Rc());
		P_0.l(cA.RG());
		P_0.C(cA.Rd());
		P_0.M(cA.RH());
		P_0.D(cA.RV());
		P_0.F(cA.Rs());
		P_0.g(o__dup102479(cA));
		P_0.a(cA.u() || QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.W());
		P_0.E(cA.vl() != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RM());
		P_0.v(hj = (Enum.TryParse<CardPanel>(cA.vC(), out var result) ? result : CardPanel.Media));
		P_0.H(UT.o__dup101859().v());
		P_0.c(cw.k());
		P_0.k(hS ? 2 : global::v.vO.o(E__dup102646(cA)));
		P_0.V(global::o.G.v(cA.Rb()).Symbols.Length > 0);
		P_0.w(Sr > 0.0);
		P_0.f(Sy.k());
	}

	private void R__dup102616(bool P_0 = true)
	{
		if (P_0)
		{
			KW = true;
		}
		try
		{
			UJ.E();
			List<Zu> list = ZV.E__dup100987();
			if (list.Count == 0)
			{
				return;
			}
			int num = ZV.o__dup100947(list, cA.vv());
			A__dup102735().o__dup100131(list[num], cA);
			UJ.o__dup101943(ZV.v__dup100971(A__dup102735().k()));
			foreach (Wf item in Ur.Skip(1))
			{
				item.Dispose();
			}
			Ur.RemoveRange(1, Ur.Count - 1);
			bool flag = true;
			if (cA.j())
			{
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					if (num2 != num)
					{
						flag &= o__dup102494(list[num2]);
					}
				}
			}
			if (!flag)
			{
				o__dup102493((Exception?)null);
				return;
			}
			hc = 0;
			hU = 0.0;
		}
		catch (Exception ex)
		{
			o__dup102493(ex);
		}
		finally
		{
			hf = true;
		}
	}

	private void o__dup102493(Exception? P_0)
	{
		hc++;
		hU = ((hU <= 0.0) ? 1.0 : Math.Min(30.0, hU * 2.0));
		hH = cf.Elapsed.TotalSeconds + hU;
		cc = true;
		if (hc == 1 || hc % 10 == 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RD());
			defaultInterpolatedStringHandler.AppendFormatted(hc);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RF());
			defaultInterpolatedStringHandler.AppendFormatted(hU, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear() + ((P_0 == null) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + P_0)));
		}
	}

	private bool o__dup102494(Zu P_0)
	{
		try
		{
			o__dup102491(P_0, false);
			return true;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ra() + ex.Message);
			return false;
		}
	}

	private void o__dup102495(Action<XQ> P_0)
	{
		foreach (Wf item in Ur)
		{
			P_0(item.Q());
		}
	}

	private void H__dup102741()
	{
		hf = true;
		U__dup102743();
	}

	private void U__dup102743()
	{
		if (Ur.Count > 0)
		{
			A__dup102735().o__dup100114().M();
		}
	}

	private void c__dup102745()
	{
		if (!Ub.o__dup100051())
		{
			if (cA.W() && !Sy.k())
			{
				Ub.Q();
			}
			if (cA.k() && !h__dup102747())
			{
				o__dup102501(HudKind.Volume, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}
	}

	[SpecialName]
	private bool h__dup102747()
	{
		return Ur.Any(E__dup102642);
	}

	private static bool E__dup102642(Wf P_0)
	{
		if (!P_0.H() && P_0.Q().o() == IslandMode.Expanded)
		{
			return P_0.Q().B() == CardPanel.Controls;
		}
		return false;
	}

	private void o__dup102496(Wf P_0, XW P_1, float P_2, float P_3)
	{
		(SKPoint, float) tuple2;
		if (P_1.o() == IslandHit.NoticeScrollbar)
		{
			(SKPoint, float)? tuple = hv;
			if (tuple.HasValue)
			{
				tuple2 = tuple.GetValueOrDefault();
				if (!(tuple2.Item1 != P_0.D()))
				{
					goto IL_0081;
				}
			}
			hv = (tuple2 = (P_0.D(), cP));
			goto IL_0081;
		}
		float num = P_0.E().o__dup101427(P_1.o(), P_2, P_3);
		if (num < 0f)
		{
			return;
		}
		if (P_1.o() == IslandHit.MusicVolume)
		{
			hx.v__dup102057(num);
			L__dup102758();
			return;
		}
		if (P_1.o() == IslandHit.BrightnessSlider)
		{
			uc = P_0;
			UJ.o__dup101943(ZV.v__dup100971(P_0.k()));
			UJ.o__dup101945((int)MathF.Round(num * 100f));
		}
		else
		{
			Ui.o(num);
		}
		H__dup102741();
		return;
		IL_0081:
		cP = P_0.E().o__dup101551(tuple2.Item1.Y, P_3, tuple2.Item2);
		H__dup102741();
	}

	private void o__dup102497(PowerEvent P_0)
	{
		if (cA.X())
		{
			switch (P_0)
			{
			case PowerEvent.PluggedIn:
				o__dup102501(HudKind.Charging, Uy.C(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				break;
			case PowerEvent.Unplugged:
				o__dup102501(HudKind.Unplugged, Uy.C(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				break;
			case PowerEvent.LowBattery:
			case PowerEvent.CriticalBattery:
				o__dup102501(HudKind.LowBattery, Uy.C() * 2f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				break;
			default:
				H__dup102741();
				break;
			}
		}
	}

	private void o__dup102498(BluetoothEvent P_0, kW P_1)
	{
		S__dup102753();
		if (P_0 != BluetoothEvent.BatteryChanged && cA.Z())
		{
			cu = P_1;
			o__dup102501((P_0 == BluetoothEvent.Connected) ? HudKind.DeviceConnected : HudKind.DeviceDisconnected, Uy.C(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
	}

	private void o__dup102499(BQ P_0)
	{
		if (!cA.l())
		{
			P_0.QHp?.Dispose();
			return;
		}
		hQ.o(P_0);
		o__dup102490(P_0, null, true);
		o__dup102501(HudKind.Notification, I__dup102749(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	[SpecialName]
	private float I__dup102749()
	{
		return Qy.o(cA.C());
	}

	private void o__dup102500(IReadOnlyList<BU> P_0)
	{
		if (P_0.Count != 0 && uW.Count <= 0)
		{
			l__dup102688(A__dup102735());
			H__dup102741();
		}
	}

	private void Q__dup102632(bool P_0)
	{
		if (P_0)
		{
			l__dup102688(A__dup102735());
		}
		H__dup102741();
	}

	private void R__dup102617(string P_0)
	{
		if (Sy.k())
		{
			return;
		}
		if (global::R.Rg.o__dup79(P_0, out var num))
		{
			X__dup102673(num);
			return;
		}
		Wf wf = A__dup102735();
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 11:
				switch (P_0[0])
				{
				case 't':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rt())
					{
						if (hB)
						{
							hB = false;
						}
						else
						{
							wf.o__dup100135(!wf.C(), cf.Elapsed.TotalSeconds);
						}
					}
					break;
				case 'c':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rw() && o__dup102479(cA))
					{
						M__dup102695();
					}
					break;
				}
				break;
			case 10:
				switch (P_0[6])
				{
				case 'a':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rf())
					{
						UT.Q__dup101883();
					}
					break;
				case 'c':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RA())
					{
						IV.R__dup101965();
					}
					break;
				case 'r':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rd())
					{
						IV.Q();
					}
					break;
				case 'm':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RO())
					{
						vd__dup102797();
					}
					break;
				case 'p':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RH())
					{
						vH__dup102799();
					}
					break;
				case 's':
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RU())
					{
						vI__dup102803();
					}
					break;
				}
				break;
			case 14:
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Re())
				{
					Bv bv = vE__dup102776();
					if ((object)bv != null)
					{
						hQ.o(bv);
						H__dup102741();
					}
				}
				break;
			case 5:
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rc())
				{
					Y__dup102757();
				}
				break;
			case 12:
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rh())
				{
					Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
				break;
			case 4:
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RI())
				{
					hB = !hB;
				}
				break;
			case 8:
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ru())
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RV() + (cC.Z() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rs()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RL());
				}
				break;
			case 6:
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RS())
				{
					vA__dup102796();
				}
				break;
			case 13:
				if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RK())
				{
					vS__dup102805();
				}
				break;
			}
		}
		H__dup102741();
	}

	private void o__dup102501(HudKind P_0, float P_1, string P_2 = "")
	{
		if ((uint)P_0 > 1u)
		{
			P_1 = We.o(P_1, cA.y());
		}
		Interlocked.Exchange(ref cs, new v(P_0, P_1, P_2));
		H__dup102741();
	}

	private void u__dup102751()
	{
		vL__dup102811();
		v v2 = Interlocked.Exchange(ref cs, null);
		if ((object)v2 != null)
		{
			cS = v2.v__dup102839();
			cK = v2.Q();
			cV = cf.Elapsed.TotalSeconds + (double)v2.R();
			hf = true;
		}
	}

	private void o__dup102502(int P_0, Action P_1)
	{
		Timer RRa = null;
		RRa = new Timer(delegate
		{
			try
			{
				o__dup102487(() =>
				{
					lock (cY)
					{
						if (RRa != null && cY.Remove(RRa))
						{
							RRa.Dispose();
						}
					}
					P_1();
				});
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUG() + ex.Message);
			}
		}, null, -1, -1);
		lock (cY)
		{
			cY.Add(RRa);
		}
		RRa.Change(P_0, -1);
	}

	private void S__dup102753()
	{
		kW value = Um.o().FirstOrDefault((kW P_0) => P_0.Q() && P_0.R().HasValue);
		kW? kW2 = ((value.o() != null) ? new kW?(value) : ((kW?)null));
		foreach (Wf item in Ur)
		{
			item.E().o__dup101433(kW2);
		}
	}

	private void E__dup102643(bool P_0)
	{
		hS = P_0;
		K__dup102754();
	}

	private void K__dup102754()
	{
		int RRU = (hS ? 2 : global::v.vO.o(E__dup102646(cA)));
		o__dup102495((XQ P_0) =>
		{
			P_0.k(RRU);
		});
	}

	private void o__dup102503(global::o.P P_0)
	{
		hu.o__dup430(P_0.R(), P_0.Q(), P_0.E());
		V__dup102755();
		E__dup102643(true);
		s__dup102756();
		H__dup102741();
	}

	private void Q__dup102633(string P_0 = "")
	{
		ZG.o__dup102124(cA, (global::o.P p2) =>
		{
			cH.Enqueue((WI wI2) =>
			{
				hu.o__dup430(p2.R(), p2.Q(), p2.E());
				s__dup102756();
				WI wI = wI2.Qa();
				wI.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(hu.o__dup429().ToArray()));
				return wI;
			});
		}, P_0, () =>
		{
			o__dup102487(() =>
			{
				E__dup102643(false);
			});
		});
	}

	private void R__dup102618(int P_0)
	{
		DateTimeOffset now = DateTimeOffset.Now;
		DateTimeOffset dateTimeOffset = ((P_0 < 0) ? global::v.vo.o__dup436(now, 9, TimeZoneInfo.Local) : now.AddMinutes(P_0));
		o__dup102503(new global::o.P(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ry()), dateTimeOffset));
	}

	private void V__dup102755()
	{
		cH.Enqueue((WI P_0) =>
		{
			WI wI = P_0.Qa();
			wI.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(hu.o__dup429().ToArray()));
			return wI;
		});
	}

	private void s__dup102756()
	{
		hK?.Dispose();
		hK = null;
		global::o.P p2 = hu.QAa;
		if ((object)p2 != null)
		{
			double totalMilliseconds = (p2.Q() - DateTimeOffset.Now).TotalMilliseconds;
			hK = new Timer(delegate
			{
				H__dup102741();
			}, null, (long)Math.Clamp(totalMilliseconds, 250.0, 900000.0), -1L);
		}
	}

	private void W__dup102649(double P_0)
	{
		B__dup102663(P_0);
		if (hS && !Ur.Any((Wf wf) => wf.Q().o() == IslandMode.Expanded))
		{
			E__dup102643(false);
		}
		IReadOnlyList<global::o.P> readOnlyList = hu.o__dup433(DateTimeOffset.Now);
		if (readOnlyList.Count == 0)
		{
			return;
		}
		V__dup102755();
		s__dup102756();
		foreach (global::o.P item in readOnlyList)
		{
			hQ.o(new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ry()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ry()), item.R(), null, NoticeGlyph.Reminder, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
		}
		IReadOnlyList<global::o.P> readOnlyList2 = hr;
		IReadOnlyList<global::o.P> readOnlyList3 = readOnlyList;
		int num = 0;
		global::o.P[] array = new global::o.P[readOnlyList2.Count + readOnlyList3.Count];
		foreach (global::o.P item2 in readOnlyList2)
		{
			array[num] = item2;
			num++;
		}
		foreach (global::o.P item3 in readOnlyList3)
		{
			array[num] = item3;
			num++;
		}
		hr = new _003C_003Ez__ReadOnlyArray<global::o.P>(array);
		hL = P_0 + 120.0;
		hy = P_0 + (double)We.o(12f, cA.y());
		hB = false;
		o__dup102495((XQ xQ) =>
		{
			xQ.u(false);
		});
		k__dup102656(P_0);
		WP.o__dup100254(cA.Ru());
		hf = true;
	}

	private void k__dup102656(double P_0)
	{
		IReadOnlyList<global::o.P> readOnlyList = hr;
		if (readOnlyList.Count == 0)
		{
			return;
		}
		string text = ((readOnlyList.Count == 1) ? readOnlyList[0].R() : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rr(), readOnlyList.Count));
		string text2 = ((readOnlyList.Count == 1) ? v__dup102591(readOnlyList[0]) : string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a(), readOnlyList.Select((global::o.P p2) => p2.R())));
		foreach (Wf item in Ur)
		{
			item.E().B__dup101784(text2);
		}
		o__dup102501(HudKind.Reminder, (float)Math.Max(1.0, hL - P_0), text);
	}

	private static string v__dup102591(global::o.P P_0)
	{
		string text = global::o.K.o__dup110(P_0.Q().ToLocalTime());
		return P_0.E() switch
		{
			ReminderRepeat.Daily => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RT(), text), 
			ReminderRepeat.Weekdays => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rq(), text), 
			ReminderRepeat.Weekly => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ri(), text), 
			_ => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rb(), text), 
		};
	}

	private void B__dup102663(double P_0)
	{
		if (hr.Count == 0)
		{
			return;
		}
		if (P_0 >= hL)
		{
			hr = Array.Empty<global::o.P>();
			if (cS == HudKind.Reminder)
			{
				cV = -1.0;
			}
			WP.o__dup100255();
			hf = true;
		}
		else if (cS != HudKind.Reminder && cV <= P_0 && (object)Volatile.Read(in cs) == null)
		{
			k__dup102656(P_0);
		}
	}

	private void W__dup102650(bool P_0)
	{
		IReadOnlyList<global::o.P> readOnlyList = hr;
		hr = Array.Empty<global::o.P>();
		WP.o__dup100255();
		if (P_0 && readOnlyList.Count > 0)
		{
			DateTimeOffset now = DateTimeOffset.Now;
			foreach (global::o.P item in readOnlyList)
			{
				hu.o__dup434(item, hY, now);
			}
			V__dup102755();
			s__dup102756();
		}
		hL = -1.0;
		hy = -1.0;
		if (cS == HudKind.Reminder)
		{
			cV = -1.0;
		}
		hf = true;
		H__dup102741();
	}

	private void Y__dup102757()
	{
		cw.R(cf.Elapsed.TotalSeconds);
		o__dup102495((XQ P_0) =>
		{
			P_0.c(cw.k());
		});
		Q__dup102636(WidgetTiles.Timer);
		H__dup102741();
	}

	private void v__dup102592(Wf P_0, XW P_1, float P_2, float P_3)
	{
		if (Sy.k() && !o__dup102539(P_1.o()))
		{
			return;
		}
		switch (P_1.o())
		{
		case IslandHit.TrialBuy:
			Ro__dup102826();
			break;
		case IslandHit.TrialShelf:
			l__dup102688(P_0);
			break;
		case IslandHit.PlayPause:
			P_0.E().o__dup101521(P_1.o());
			UT.Q__dup101883();
			break;
		case IslandHit.Lyrics:
			vR__dup102774();
			break;
		case IslandHit.Next:
			P_0.E().o__dup101521(P_1.o());
			foreach (Wf item2 in Ur)
			{
				item2.E().W__dup101767(1);
			}
			UT.E__dup101885();
			break;
		case IslandHit.Previous:
			P_0.E().o__dup101521(P_1.o());
			foreach (Wf item3 in Ur)
			{
				item3.E().W__dup101767(-1);
			}
			UT.W__dup101887();
			break;
		case IslandHit.AlbumBackground:
			y__dup102759();
			break;
		case IslandHit.StripPrevious:
			o__dup102505(P_0, -2f);
			break;
		case IslandHit.StripNext:
			o__dup102505(P_0, 2f);
			break;
		case IslandHit.MusicMute:
			hx.E();
			L__dup102758();
			break;
		case IslandHit.MusicVolume:
			o__dup102496(P_0, P_1, P_2, P_3);
			break;
		case IslandHit.MusicSource:
			hx.W();
			break;
		case IslandHit.Progress:
		{
			double num4 = P_0.E().W__dup101765(P_2);
			if (num4 >= 0.0)
			{
				UT.o__dup101864(num4);
			}
			break;
		}
		case IslandHit.Notification:
			vr__dup102813();
			break;
		case IslandHit.Tab:
			P_0.Q().k((CardPanel)P_1.v());
			break;
		case IslandHit.WidgetSettings:
			P_0.S();
			v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj());
			break;
		case IslandHit.DeckToggle:
		case IslandHit.DeckAddPhone:
		case IslandHit.DeckCancelCode:
		case IslandHit.DeckAllow:
		case IslandHit.DeckRefuse:
		case IslandHit.DeckRemovePhone:
		case IslandHit.DeckNetwork:
		case IslandHit.DeckTutorial:
		case IslandHit.DeckGetApp:
		case IslandHit.DeckAppBack:
		case IslandHit.DeckAppStore:
		case IslandHit.DeckPlayStore:
			o__dup102517(P_0, P_1.o(), P_1.v());
			break;
		case IslandHit.ChatShow:
			M__dup102695();
			break;
		case IslandHit.ChatStop:
			l__dup102685();
			break;
		case IslandHit.RemindersOpen:
			E__dup102643(true);
			break;
		case IslandHit.RemindersClose:
			E__dup102643(false);
			break;
		case IslandHit.ReminderAdd:
			R__dup102618(XE.vAc[P_1.v()]);
			break;
		case IslandHit.ReminderNew:
			Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			break;
		case IslandHit.ReminderSnooze:
			W__dup102650(true);
			break;
		case IslandHit.TodoToggle:
			x__dup102712(P_1.v());
			break;
		case IslandHit.TodoAdd:
			Rf();
			break;
		case IslandHit.PhotoOpen:
			RO();
			break;
		case IslandHit.NoteOpen:
			RA();
			break;
		case IslandHit.CalcOpen:
			Rd();
			break;
		case IslandHit.SiteOpen:
			p__dup102717(P_1.v());
			break;
		case IslandHit.ReminderDismiss:
			W__dup102650(false);
			break;
		case IslandHit.ReminderDone:
			if (P_1.v() >= 0 && P_1.v() < IC.Count && hu.o__dup432(IC[P_1.v()].v()))
			{
				V__dup102755();
				s__dup102756();
			}
			break;
		case IslandHit.ShelfItem:
		{
			int num6 = E__dup102644(P_1.v());
			if (num6 >= 0)
			{
				W__dup102652(num6);
			}
			break;
		}
		case IslandHit.ShelfRemove:
		{
			int num5 = E__dup102644(P_1.v());
			if (num5 >= 0)
			{
				co.o__dup100034(num5);
			}
			break;
		}
		case IslandHit.ShelfClear:
			if (ci.v())
			{
				co.o__dup100035(ci.R());
			}
			else
			{
				co.Q();
			}
			break;
		case IslandHit.ShelfSelect:
			ci = (ci.v() ? ci.W() : ci.E());
			break;
		case IslandHit.ShelfSelectAll:
		{
			string[] array = vW__dup102777();
			ci = (ci.o(array) ? ci.k() : ci.o((IEnumerable<string>)array));
			break;
		}
		case IslandHit.ClipboardItem:
		{
			int num3 = Q__dup102634(P_1.v());
			string text3 = ((num3 >= 0) ? cv.k__dup100649()[num3].v() : null);
			if (text3 != null && cv.v(num3))
			{
				cj = text3;
				cn = cf.Elapsed.TotalSeconds + 1.2;
			}
			break;
		}
		case IslandHit.ClipboardRemove:
		{
			int num2 = Q__dup102634(P_1.v());
			if (num2 >= 0)
			{
				cv.Q__dup100644(num2);
			}
			break;
		}
		case IslandHit.ClipboardText:
		{
			string RRS = k__dup102659(P_1.v())?.QHv;
			if (RRS == null)
			{
				break;
			}
			Task.Run(async () =>
			{
				string RRL = await kf.E__dup100646(RRS);
				o__dup102487(() =>
				{
					if (RRL == null)
					{
						o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vco()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcv()), null, 0f, NoticeGlyph.None);
					}
					else if (cv.R__dup100639(RRL))
					{
						cj = RRL;
						cn = cf.Elapsed.TotalSeconds + 2.4;
					}
				});
			});
			break;
		}
		case IslandHit.ClipboardPin:
		{
			int num = Q__dup102634(P_1.v());
			if (num >= 0)
			{
				cv.R__dup100640(num);
			}
			break;
		}
		case IslandHit.ClipboardFilter:
			cz = (ClipFilter)P_1.v();
			cT = 0f;
			break;
		case IslandHit.ClipboardLayout:
			cT = 0f;
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.h(!wI2.vg());
				return wI;
			});
			break;
		case IslandHit.ClipboardSnippet:
		{
			kw kw2 = k__dup102659(P_1.v());
			if ((object)kw2 != null)
			{
				E__dup102645(kw2.v());
			}
			break;
		}
		case IslandHit.SnippetItem:
			if (P_1.v() < cA.va().Count)
			{
				string text = cA.va()[P_1.v()].R();
				if (cv.R__dup100639(text))
				{
					cj = text;
					cn = cf.Elapsed.TotalSeconds + 1.2;
				}
			}
			break;
		case IslandHit.SnippetRemove:
		{
			if (P_1.v() >= cA.va().Count)
			{
				break;
			}
			int RRK = P_1.v();
			o__dup102516((IReadOnlyList<Qt> source) => source.Where((Qt qt, int num7) => num7 != RRK).ToArray());
			break;
		}
		case IslandHit.ClipboardClear:
			cv.a();
			break;
		case IslandHit.NoticeItem:
			if (P_1.v() < hk.Count)
			{
				o__dup102514(P_0, hk[P_1.v()]);
			}
			break;
		case IslandHit.NoticeOpen:
		case IslandHit.NoticeIcon:
			if (P_1.v() < hk.Count)
			{
				o__dup102515(hk[P_1.v()]);
			}
			break;
		case IslandHit.NoticeRemove:
			if (P_1.v() < hk.Count)
			{
				Bv bv = hk[P_1.v()];
				if ((object)bv == ho)
				{
					ho = null;
				}
				hQ.o(bv);
			}
			break;
		case IslandHit.NoticeClear:
			ho = null;
			hQ.v();
			break;
		case IslandHit.NoticeScrollbar:
			if (hv?.Press != P_0.D())
			{
				cP = P_0.E().E__dup101758(P_3, cP);
			}
			hv = null;
			break;
		case IslandHit.WebTile:
			if (P_1.v() >= 0 && P_1.v() < Il.Count)
			{
				P_0.S();
				hE.v__dup101153(Il[P_1.v()].v(), P_0.d(), P_0.X());
			}
			break;
		case IslandHit.WebUnpin:
		{
			if (P_1.v() < 0 || P_1.v() >= Il.Count || !Il[P_1.v()].Q())
			{
				break;
			}
			string RRr = Il[P_1.v()].v().Q();
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.o__dup100318((from wU in wI2.Rh()
					where wU.R() != RRr
					select wU).ToArray());
				return wI;
			});
			break;
		}
		case IslandHit.WebHide:
		{
			if (hE.M__dup101190())
			{
				hE.e__dup101196();
				break;
			}
			Bm bm = hW.o__dup101847().FirstOrDefault((Bm bm2) => bm2.v().v() == hE.D__dup101191());
			if ((object)bm != null)
			{
				hE.o(bm.v(), P_0.d(), P_0.X());
			}
			break;
		}
		case IslandHit.WebStop:
			hE.t();
			break;
		case IslandHit.TimerToggle:
			Y__dup102757();
			break;
		case IslandHit.MicToggle:
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RV() + (cC.Z() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rs()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rn());
			break;
		case IslandHit.AgentPill:
		case IslandHit.AgentRow:
		case IslandHit.AgentsClear:
		case IslandHit.AgentBack:
		case IslandHit.AgentReply:
		case IslandHit.AgentStop:
		case IslandHit.AgentNew:
		case IslandHit.AgentTerminal:
			o__dup102473(P_0, P_1);
			break;
		case IslandHit.ShelfShare:
			ce.o__dup100365(ci.v() ? vW__dup102777().Where(ci.o).ToArray() : vW__dup102777());
			break;
		case IslandHit.ShelfToPhone:
			o__dup102537(P_0, false, cf.Elapsed.TotalSeconds);
			break;
		case IslandHit.ShelfFromPhone:
			o__dup102537(P_0, true, cf.Elapsed.TotalSeconds);
			break;
		case IslandHit.Settings:
			b__dup102764();
			break;
		case IslandHit.PrivacyDot:
			P_0.S();
			v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rm());
			break;
		case IslandHit.Screenshot:
			o__dup102475(P_0, CaptureKind.Screenshot);
			break;
		case IslandHit.Snip:
			o__dup102475(P_0, CaptureKind.Snip);
			break;
		case IslandHit.ScreenRecord:
			o__dup102475(P_0, CaptureKind.Recording);
			break;
		case IslandHit.StopRecording:
			if (Ir.o__dup101829())
			{
				vS__dup102805();
				v__dup102586(P_0);
			}
			break;
		case IslandHit.CaptureBack:
		case IslandHit.CaptureTab:
		case IslandHit.CaptureGridToggle:
		case IslandHit.CaptureCard:
		case IslandHit.CaptureCopy:
		case IslandHit.CaptureFolder:
		case IslandHit.CaptureOpen:
		case IslandHit.CaptureTake:
		case IslandHit.CapturePrevious:
		case IslandHit.CaptureNext:
			v__dup102587(P_0, P_1);
			break;
		case IslandHit.LaunchSlot:
			Z__dup102678(P_1.v());
			break;
		case IslandHit.BrightnessSlider:
		case IslandHit.VolumeSlider:
			o__dup102496(P_0, P_1, P_2, P_3);
			break;
		case IslandHit.NightLightToggle:
		{
			bool? flag = Bo.Q();
			if (flag.HasValue)
			{
				bool valueOrDefault2 = flag == true;
				uD = valueOrDefault2;
				H__dup102741();
			}
			break;
		}
		case IslandHit.MuteToggle:
			Ui.W();
			break;
		case IslandHit.BluetoothToggle:
			Uz.Q();
			break;
		case IslandHit.WiFiToggle:
			UG.Q();
			break;
		case IslandHit.FocusToggle:
		{
			bool? flag = ku.Q();
			if (flag.HasValue)
			{
				bool valueOrDefault = flag == true;
				ux = valueOrDefault;
				H__dup102741();
			}
			break;
		}
		case IslandHit.CallOutput:
			uH = P_0.Q().B();
			o__dup102534(DevicePickerKind.Output);
			break;
		case IslandHit.CallInput:
			uH = P_0.Q().B();
			o__dup102534(DevicePickerKind.Input);
			break;
		case IslandHit.DevicePick:
			B__dup102667(P_1.v());
			break;
		case IslandHit.DevicePickerClose:
			uO = Xd.vcd;
			break;
		case IslandHit.CallPreview:
			ua = !ua;
			H__dup102741();
			break;
		case IslandHit.CallTestSound:
			BV.Q();
			break;
		case IslandHit.CallTestMic:
			if (cM.o__dup101269())
			{
				cM.R__dup101271();
			}
			else if (cM.v__dup101270())
			{
				cD = cf.Elapsed.TotalSeconds + 12.0;
			}
			else
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rz()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RG()), null, 0f, NoticeGlyph.Warning);
			}
			break;
		case IslandHit.CallJoin:
			if (P_1.v() < cx.Count)
			{
				string text2 = cx[P_1.v()].W();
				if (text2 != null && text2.Length > 0)
				{
					X__dup102672(text2);
				}
			}
			break;
		case IslandHit.PowerModeChip:
			if (P_1.v() >= 0 && P_1.v() < BM.vBr.Length)
			{
				string item = BM.vBr[P_1.v()].Name;
				if (!BM.o__dup100522(item))
				{
					o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RP()), (item == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qo()) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QR()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qv()), null, 0f, NoticeGlyph.None);
				}
				ug = BM.o__dup100521() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				H__dup102741();
			}
			break;
		case IslandHit.TimerReset:
			cw.X();
			o__dup102495((XQ xQ) =>
			{
				xQ.c(false);
			});
			Q__dup102636(WidgetTiles.Timer);
			break;
		case IslandHit.TimerShorter:
		case IslandHit.TimerLonger:
			if (!cw.k())
			{
				int RRV = global::o.z.o(cw.R() / 60, P_1.o() == IslandHit.TimerLonger);
				cw.o(RRV * 60);
				Q__dup102636(WidgetTiles.Timer);
				cH.Enqueue((WI wI2) =>
				{
					WI wI = wI2.Qa();
					wI.C(RRV);
					return wI;
				});
			}
			break;
		}
		hf = true;
	}

	private void L__dup102758()
	{
		hg = cf.Elapsed.TotalSeconds + 0.9;
		foreach (Wf item in Ur)
		{
			item.Vc = true;
		}
		H__dup102741();
	}

	private void y__dup102759()
	{
		bool flag = global::Q.Qv.v(cA.H());
		string RRq = (flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QE() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QQ());
		cH.Enqueue((WI P_0) =>
		{
			WI wI = P_0.Qa();
			wI.W(RRq);
			return wI;
		});
		ZG.k__dup102276(RRq);
		H__dup102741();
	}

	private void o__dup102504(Wf P_0, int P_1)
	{
		if (cA.vE())
		{
			P_1 = -P_1;
		}
		if (P_0.Q().o() == IslandMode.Hud && cS == HudKind.Notification)
		{
			l__dup102687(P_1);
			return;
		}
		if (P_0.Q().o() != IslandMode.Expanded)
		{
			return;
		}
		if (P_0.Q().B() == CardPanel.Media && hx.o__dup102047())
		{
			ht += P_1;
			while (Math.Abs(ht) >= 120)
			{
				int num = Math.Sign(ht) * 120;
				ht -= num;
				hx.v__dup102057(global::Q.Qv.o__dup511(hx.R__dup102060() ? 0f : hx.v__dup102055(), num));
			}
			L__dup102758();
			return;
		}
		var (num2, num3) = P_0.E().QHb;
		if (P_0.Q().B() == CardPanel.Launcher)
		{
			CaptureKind? captureKind = P_0.Q().vR();
			if (captureKind.HasValue)
			{
				CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
				o__dup102476(P_0, valueOrDefault, P_1);
				goto IL_0338;
			}
		}
		if (!o__dup102505(P_0, (float)(-P_1) / 120f))
		{
			if (P_0.Q().B() == CardPanel.Notifications && global::R.RI.v(num2, num3))
			{
				cb = 0;
				cP = global::R.RI.o(cP, P_1, 52f, num2, num3);
			}
			else
			{
				cb += P_1;
				if (Math.Abs(cb) < 120)
				{
					return;
				}
				int num4 = ((cb <= 0) ? 1 : (-1));
				cb = 0;
				if (P_0.Q().B() == CardPanel.Agents && P_0.E().v__dup101628() > P_0.E().R__dup101698())
				{
					UB = Math.Clamp(UB + num4, 0, P_0.E().v__dup101628() - P_0.E().R__dup101698());
				}
				else
				{
					P_0.Q().B(num4);
				}
			}
		}
		goto IL_0338;
		IL_0338:
		hf = true;
	}

	private void v__dup102593(Wf P_0, int P_1)
	{
		if (P_0.Q().o() == IslandMode.Expanded)
		{
			if (cA.vE())
			{
				P_1 = -P_1;
			}
			if (o__dup102505(P_0, (float)P_1 / 120f))
			{
				hf = true;
			}
		}
	}

	private bool o__dup102505(Wf P_0, float P_1)
	{
		switch (P_0.Q().B())
		{
		case CardPanel.Shelf:
			if (co.QHU.Count > P_0.E().vN())
			{
				cq = Math.Clamp(cq + P_1, 0f, co.QHU.Count - P_0.E().vN());
				return true;
			}
			break;
		case CardPanel.Clipboard:
			if (P_0.E().B__dup101780() > P_0.E().vZ())
			{
				cT = Math.Clamp(cT + P_1, 0f, P_0.E().B__dup101780() - P_0.E().vZ());
				return true;
			}
			break;
		}
		return false;
	}

	private static void W__dup102651(Wf P_0)
	{
		ZE zE = P_0.W();
		int num = global::R.RM.o(zE.o__dup100219() == Occlusion.Fullscreen, zE.v(), zE.C(), zE.Q());
		if (P_0.o__dup100114().R(num))
		{
			P_0.o__dup100114().C();
			P_0.Vc = true;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QW());
		}
	}

	[SpecialName]
	private global::R.Rk r__dup102760()
	{
		IReadOnlyList<WO> readOnlyList = cA.Rv();
		if (readOnlyList == hb)
		{
			return hi;
		}
		hb = readOnlyList;
		return hi = new global::R.Rk(readOnlyList.Select((WO P_0) => (P_0.v(), (RuleBehaviour)P_0.R())));
	}

	private void k__dup102657(Wf P_0)
	{
		Occlusion occlusion = P_0.VU;
		RuleBehaviour? ruleBehaviour = r__dup102760().o(P_0.W().E());
		bool flag = occlusion == Occlusion.Fullscreen;
		bool flag2 = ruleBehaviour == RuleBehaviour.Game || (!ruleBehaviour.HasValue && P_0.W().k());
		P_0.v(flag | flag2);
		bool flag3 = Eg.v(cA.Qdn);
		RF rF = global::R.Rx.o(new RD(occlusion switch
		{
			Occlusion.Fullscreen => Cover.Fullscreen, 
			Occlusion.Covered => Cover.Covered, 
			_ => Cover.None, 
		}, ruleBehaviour, P_0.W().k(), P_0.W().v(), cA.RQ(), flag3, cA.RE(), cA.Q(), cf.Elapsed.TotalSeconds < Math.Min(hL, hy), Sy.k(), hB, cA.RW()));
		bool flag4 = rF.o();
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qk())
		{
			flag4 = flag3;
		}
		P_0.Q().Y(flag4);
		P_0.o__dup100127(flag4, cA, cf.Elapsed.TotalSeconds);
		P_0.o__dup100115(!global::R.Ra.o(global::R.Ra.o(cA.RD()), flag4, P_0.R()));
		if (P_0.E().U() != P_0.R())
		{
			P_0.E().C__dup101807(P_0.R());
			P_0.Vc = true;
		}
		P_0.Q().u(rF.v());
		P_0.Q().I(rF.R());
		P_0.W(rF.Q());
		o__dup102506(P_0, flag);
	}

	private void o__dup102506(Wf P_0, bool P_1)
	{
		if (hZ || cA.x() || !cA.RQ())
		{
			return;
		}
		if (P_1 && P_0.W().v())
		{
			hX = true;
		}
		else if (!P_1 && hX)
		{
			hX = false;
			hZ = true;
			WI wI = cA.Qa();
			wI.C(true);
			cA = wI;
			J__dup102767();
			o__dup102502(800, () =>
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZY()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZL()), null, Uy.l() + 6f, NoticeGlyph.Warning);
			});
		}
	}

	private void o__dup102507(uint P_0)
	{
		bool flag;
		switch (P_0)
		{
		case 514u:
			b__dup102764();
			return;
		case 123u:
		case 517u:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			vs__dup102809();
		}
	}

	public void T__dup102761()
	{
		try
		{
			KR?.C();
			Uj.R__dup100430();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QB() + ex.Message);
		}
		Uq.Dispose();
	}

	private void q__dup102762()
	{
		Uj.o((!Sy.k()) ? ((cA.n() || KR != null) ? Zf.Mode.Hidden : ((cA.J() && Ur.Any((Wf P_0) => P_0.t())) ? Zf.Mode.AutoHide : Zf.Mode.Normal)) : Zf.Mode.Normal, g__dup102720());
	}

	private Nk i__dup102763()
	{
		return new Nk(ZD.E(), UP.v__dup100272() == NotificationAccess.Allowed, () => Zt.Q(), Zt.v, ZV.E__dup100987().Count, ks.R__dup101934, ks.W, ks.X, () => SL.v(), () => SL.R__dup100775(), SL.k, () =>
		{
			o__dup102487(Rk__dup102832);
		}, R__dup102622, () =>
		{
			o__dup102487(RI);
		}, UT.R, () =>
		{
			List<string> list = new List<string>();
			list.AddRange(from P_0 in cg.R__dup102038()
				select P_0.v());
			list.AddRange(Bx.k());
			return WF.o__dup152(new _003C_003Ez__ReadOnlyList<string>(list));
		}, () => Ub.v__dup100060() || Sy.k());
	}

	private void v__dup102594(string P_0, string P_1)
	{
		ZG.QUK = (P_0, P_1);
		b__dup102764();
	}

	private void b__dup102764()
	{
		ZG.o__dup102167(cA, i__dup102763(), o__dup102508);
	}

	private void o__dup102508(Func<WI, WI> P_0)
	{
		cH.Enqueue(P_0);
		H__dup102741();
	}

	private void j__dup102765()
	{
		WI wI = Interlocked.Exchange(ref cO, null);
		bool flag = false;
		if ((object)wI != null)
		{
			wI = o__dup102541(wI, ref flag);
		}
		if ((object)wI != null && wI.vC() != cA.vC())
		{
			WI wI2 = wI.Qa();
			wI2.M(cA.vC());
			wI = wI2;
			flag = true;
		}
		WI wI3 = wI ?? cA;
		Func<WI, WI> result;
		while (cH.TryDequeue(out result))
		{
			try
			{
				wI3 = result(wI3);
				flag = true;
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QX() + ex.Message);
			}
		}
		if ((object)wI != null || flag)
		{
			WI previous = cA;
			cA = wI3;
			if (flag)
			{
				wI3.Qp();
			}
			v__dup102595(wI3, previous);
			ZG.v__dup102236(wI3);
		}
	}

	private static bool R__dup102619(WI P_0)
	{
		return P_0.R__dup100298();
	}

	private float o__dup102509(WI P_0, float P_1)
	{
		return Uy.d() * P_1 * global::R.RA.o(P_0.w());
	}

	private void v__dup102595(WI P_0, WI? previous)
	{
		if ((object)previous != null && P_0.RU() != previous.RU())
		{
			Zm.o__dup100566(P_0.RU());
			foreach (Wf item in Ur)
			{
				item.E().vl();
				item.Vc = true;
			}
		}
		XH xH = XH.o(P_0.p(), P_0.g());
		if (KR != null)
		{
			KR.QOT.o__dup100733(xH);
			if ((object)previous != null && previous.t() != P_0.t())
			{
				KR.o__dup100408(P_0.t());
			}
			KR.o__dup100388(true);
		}
		XV.vIr = xH.R().WithAlpha((byte)(xH.Q() ? 217 : byte.MaxValue));
		Xu.o(P_0.a());
		if ((object)previous != null && P_0.a() != previous.a())
		{
			foreach (Wf item2 in Ur)
			{
				item2.Vc = true;
			}
		}
		Ir.o__dup101835(P_0.RL());
		Ir.v__dup101846(P_0.Ry());
		UT.o__dup101863(P_0.vZ(), P_0.vN());
		cg.o__dup102025(P_0.Rz());
		cC.o__dup101259(P_0.Rz());
		global::o.K.o__dup105(global::o.K.o__dup106(P_0.vO()));
		global::v.ve.o(global::v.ve.o(P_0.vd()));
		hE.o(XH.o(P_0.p(), P_0.g()), o__dup102509(P_0, 1f));
		if ((object)previous == null || P_0.RI() != previous.RI())
		{
			hE.o(P_0.RI());
		}
		if ((object)previous == null || P_0.vG() != previous.vG())
		{
			RH();
		}
		Rh();
		if ((object)previous != null && (P_0.vm() != previous.vm() || P_0.vG() != previous.vG() || P_0.RS() != previous.RS()))
		{
			ZG.o__dup102166((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.o__dup100314(P_0.vm());
				wI.o__dup100315(P_0.vG());
				wI.o__dup100320(P_0.RS());
				return wI;
			});
		}
		Sf?.o(xH, o__dup102509(P_0, 0.6f));
		foreach (Wf item3 in Ur)
		{
			item3.E().o__dup101432(xH);
			item3.E().R__dup101703(P_0.V());
			item3.E().W__dup101764(P_0.O() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RC());
			item3.E().k__dup101773(P_0.h());
			item3.E().B__dup101782(P_0.I() ?? P_0.vA());
			item3.E().p__dup101822(global::Q.Qv.v(P_0.H()));
			item3.E().E__dup101754(global::Q.Qv.o__dup509(P_0.U()));
			item3.Q().E(global::R.Rf.o(P_0.c()));
			item3.Q(xH.X());
			item3.o__dup100122(global::R.RH.o(P_0.vR()));
			R__dup102615(item3);
			item3.Q().W(R__dup102619(P_0));
			item3.Q().k(P_0.vQ());
			item3.Q().B(P_0.vk());
			item3.Q().o(global::o.T.o__dup204(global::o.T.o__dup201(P_0.vB()), XR.vxr.E()));
			item3.Q().R(global::R.RA.o(P_0.w()));
			item3.Q().v(P_0.q());
			item3.Q().d(P_0.t() == IslandShape.Notch);
			item3.E().X__dup101789(P_0.RM());
			item3.E().o__dup101441(global::R.Ra.o(P_0.RD()));
			item3.Q().Q(o__dup102489(P_0, item3));
			item3.Q().Z(P_0.vM());
			item3.Q().N(P_0.vF());
			item3.Q().x(P_0.RK());
			item3.Q().p(P_0.Rc());
			item3.Q().l(P_0.RG());
			item3.Q().C(P_0.Rd());
			item3.Q().M(P_0.RH());
			item3.Q().D(P_0.RV());
			item3.Q().F(P_0.Rs());
			item3.Q().g(o__dup102479(P_0));
			item3.Q().a(P_0.u() || QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.W());
			item3.Q().E(P_0.vl() != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RM());
		}
		if (!P_0.RG())
		{
			ca.Q();
		}
		if ((object)previous != null && P_0.W() != previous.W() && !Sy.k())
		{
			if (P_0.W())
			{
				Ub.R();
			}
			else
			{
				Ub.E();
			}
		}
		if ((object)previous != null && (P_0.e() != previous.e() || P_0.r() != previous.r() || P_0.T() != previous.T() || P_0.j() != previous.j() || P_0.vv() != previous.vv() || P_0.i() != previous.i() || P_0.f() != previous.f() || P_0.A() != previous.A()))
		{
			R__dup102616(false);
		}
		else if ((object)previous != null && Wf.R(P_0) != Wf.R(previous))
		{
			foreach (Wf item4 in Ur)
			{
				item4.o__dup100131(item4.k(), P_0);
				item4.Q().Q(o__dup102489(P_0, item4));
			}
		}
		cw.o(Math.Max(60, P_0.vP() * 60));
		cw.v(Math.Max(60, P_0.Ro() * 60));
		cv.o__dup100620(Math.Clamp(P_0.vx(), 3, 50));
		cv.o__dup100621(TimeSpan.FromHours(Math.Clamp(P_0.vp(), 1, 720)));
		foreach (Wf item5 in Ur)
		{
			item5.E().R__dup101701(P_0.vg());
		}
		cv.o__dup100622(P_0.vF());
		co.v__dup100020(P_0.vM());
		cQ.o__dup101228(P_0.ve());
		bool flag = P_0.vt().Trim().Length == 0 && cm.Value != null;
		ZG.R__dup102255(global::o.Y.o__dup242(P_0.vJ()));
		cE.o__dup100440(o__dup102562(P_0, WidgetTiles.Air));
		cW.o(P_0.vj());
		ck.o__dup100370(global::v.vp.R__dup525(P_0.vb()));
		cB.o__dup100284(P_0.vi());
		Bj bj = cE;
		string text;
		if (W__dup102654(P_0))
		{
			text = (flag ? cm.Value : P_0.vt());
		}
		else
		{
			text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		bj.o__dup100441(text, P_0.vw(), P_0.vf(), P_0.vA(), flag);
		cZ.o__dup101062(P_0.vW() && !Sy.k());
		UP.o__dup100261(P_0.l());
		R__dup102620(P_0, previous);
		K__dup102754();
		if (((object)previous == null || !P_0.RR().SequenceEqual(previous.RR())) && !Sy.k())
		{
			cR.o__dup101100(P_0.RR());
			if (cR.o__dup101099().TryGetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ru(), out string RRP) && RRP != P_0.F())
			{
				o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QZ(), RRP), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QN()), null, 6f);
				cH.Enqueue((WI wI2) =>
				{
					WI wI = wI2.Qa();
					wI.o__dup100306(RRP);
					return wI;
				});
			}
		}
		hf = true;
	}

	private void n__dup102766()
	{
		foreach (Wf item in Ur)
		{
			CardPanel cardPanel = item.Q().Z();
			if (cardPanel == hj)
			{
				continue;
			}
			hj = cardPanel;
			WI wI = cA.Qa();
			wI.M(cardPanel.ToString());
			cA = wI;
			J__dup102767();
			{
				foreach (Wf item2 in Ur)
				{
					item2.Q().v(cardPanel);
				}
				break;
			}
		}
	}

	private void J__dup102767()
	{
		if (Interlocked.Exchange(ref hn, 1) == 1)
		{
			return;
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			Interlocked.Exchange(ref hn, 0);
			try
			{
				WI.o__dup100323(() => Volatile.Read(in cA));
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zy() + ex.Message);
			}
		});
	}

	private void m__dup102768()
	{
		if (NB.Q() != null)
		{
			ZG.o__dup102099(cA, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ql(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QC());
		}
	}

	private void z__dup102769()
	{
		if (!cA.M())
		{
			WI wI = cA.Qa();
			wI.N(true);
			cA = wI;
			J__dup102767();
			o__dup102502(1500, G__dup102770);
		}
	}

	private void G__dup102770()
	{
		hJ = false;
		ZG.o__dup102215(cA, i__dup102763(), (WI P_0) =>
		{
			Interlocked.Exchange(ref cO, P_0);
			H__dup102741();
		}, () => hJ, () =>
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zr());
			if (!cA.D())
			{
				o__dup102487(P__dup102771);
			}
		});
	}

	private void P__dup102771()
	{
		cH.Enqueue((WI P_0) =>
		{
			WI wI = P_0.Qa();
			wI.l(true);
			return wI;
		});
		Wf RQR = A__dup102735();
		XR RQQ = Uy;
		List<NN> list = new List<NN>
		{
			new NN(() =>
			{
				Zc zc = RQR.d();
				return new Rect(zc.vrd, zc.vrO, zc.vrH - zc.vrd, zc.vrU - zc.vrO);
			}, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QM()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QD()), () =>
			{
				o__dup102487(() =>
				{
					foreach (Wf item in Ur)
					{
						item.Z(false);
						item.S();
					}
				});
			}),
			new NN(() =>
			{
				Zc zc = RQR.d();
				float num = (float)(zc.vrH - zc.vrd) / Math.Max(1f, RQQ.k());
				float num2 = cA.V();
				float num3 = RQQ.f() * num * num2;
				float num4 = (RQR.N() + RQQ.i() * num2) * num;
				return new Rect((double)(zc.vrd + zc.vrH) / 2.0 - (double)(num3 / 2f), zc.vrO, num3, num4);
			}, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QF()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qx()), () =>
			{
				o__dup102487(() =>
				{
					RQR.Q().k(CardPanel.Media);
					RQR.Z(true);
				});
			}),
			new NN(() =>
			{
				Zc zc = RQR.d();
				float num = (float)(zc.vrH - zc.vrd) / Math.Max(1f, RQQ.k());
				float num2 = cA.V();
				float num3 = RQQ.f() * num * num2;
				float num4 = (RQR.N() + RQQ.i() * num2) * num;
				return new Rect((double)(zc.vrd + zc.vrH) / 2.0 - (double)(num3 / 2f), zc.vrO, num3, num4);
			}, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qp()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qg()), () =>
			{
				o__dup102487(() =>
				{
					RQR.Q().k(CardPanel.Shelf);
					RQR.Z(true);
				});
			}),
			new NN(() =>
			{
				Zc zc = RQR.d();
				float num = (float)(zc.vrH - zc.vrd) / Math.Max(1f, RQQ.k());
				float num2 = cA.V();
				float num3 = RQQ.f() * num * num2;
				float num4 = (RQR.N() + RQQ.i() * num2) * num;
				return new Rect((double)(zc.vrd + zc.vrH) / 2.0 - (double)(num3 / 2f), zc.vrO, num3, num4);
			}, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qa()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qe()), () =>
			{
				o__dup102487(() =>
				{
					RQR.Q().k(CardPanel.Clipboard);
					RQR.Z(true);
				});
			}),
			new NN(() =>
			{
				Zc zc = RQR.d();
				return new Rect(zc.vrd, zc.vrO, zc.vrH - zc.vrd, zc.vrU - zc.vrO);
			}, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qt()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qw()), () =>
			{
				o__dup102487(() =>
				{
					foreach (Wf item2 in Ur)
					{
						item2.Z(false);
						item2.S();
					}
				});
			}),
			new NN(() =>
			{
				nint num = ZV.o__dup100931(0, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT(), null);
				nint num2 = ((num == 0) ? 0 : ZV.o__dup100931(num, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zq(), null));
				if (num2 != 0 && ZV.o__dup100941(num2, out Zc zc))
				{
					return new Rect(zc.vrd, zc.vrO, zc.vrH - zc.vrd, zc.vrU - zc.vrO);
				}
				int num3 = ZV.Q__dup100984(0);
				int num4 = ZV.Q__dup100984(1);
				return new Rect(num3 - 260, num4 - 48, 250.0, 44.0);
			}, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qf()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QA()))
		};
		cV = 0.0;
		ZG.o__dup102213(cA, list, () =>
		{
			o__dup102487(() =>
			{
				foreach (Wf item3 in Ur)
				{
					item3.Z(false);
					item3.S();
				}
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcR());
			});
		});
	}

	[SpecialName]
	private ND vo__dup102772()
	{
		return hG ?? (hG = vv__dup102773());
	}

	private ND vv__dup102773()
	{
		ND nD = new ND(() => new kq(UT.o__dup101859(), cZ.o__dup101060(), cA.vW() && !Sy.k(), IR), () =>
		{
			cH.Enqueue((WI P_0) =>
			{
				WI wI = P_0.Qa();
				wI.d(true);
				return wI;
			});
			H__dup102741();
		}, (double P_0) =>
		{
			UT.o__dup101864(P_0);
		});
		nD.o__dup100088(o__dup102510(hD));
		nD.o__dup101027(H__dup102741);
		return nD;
	}

	private static SKImage? o__dup102510(SKImage? P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		try
		{
			using SKBitmap sKBitmap = SKBitmap.FromImage(P_0);
			return (sKBitmap == null) ? null : SKImage.FromBitmap(sKBitmap.Copy());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qd() + ex.Message);
			return null;
		}
	}

	private void vR__dup102774()
	{
		foreach (Wf item in Ur)
		{
			item.S();
		}
		vo__dup102772().o__dup101030(A__dup102735().d());
	}

	private bool o__dup102511(kj P_0, string P_1)
	{
		string text = ((P_0.W().Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QO(), StringComparison.OrdinalIgnoreCase) && hE.F__dup101192()) ? hE.x__dup101193() : null);
		if (P_1 == hP && P_0.l() == Io && text == Iv)
		{
			return IR;
		}
		hP = P_1;
		Io = P_0.l();
		Iv = text;
		IReadOnlyList<string> readOnlyList2;
		if (text != null || !global::R.Rn.o__dup223(P_0.W()) || P_0.l().Trim().Length != 0)
		{
			IReadOnlyList<string> readOnlyList = Array.Empty<string>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = Xb.o__dup100185();
		}
		IReadOnlyList<string> readOnlyList3 = readOnlyList2;
		IR = global::R.Rn.o__dup222(P_0.W(), P_0.l(), text, readOnlyList3);
		return IR;
	}

	private void v__dup102596(kj P_0, string P_1)
	{
		bool num = cA.vW() && !Sy.k() && P_0.v() && P_0.k().W() && P_0.Q().Length > 0 && o__dup102511(P_0, P_1);
		TimeSpan timeSpan = P_0.k().v();
		if (P_1 == IQ)
		{
			timeSpan = global::R.Rb.o__dup63(IE, timeSpan);
		}
		IQ = P_1;
		IE = timeSpan;
		string text = P_1 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v() + (int)Math.Round(timeSpan.TotalSeconds);
		if (num)
		{
			cZ.o__dup101063(text, P_0.E(), P_0.Q(), P_0.l(), timeSpan);
		}
		ki.o o2 = cZ.o__dup101060();
		bool flag = num && o2.v() == text && (o2.QcZ?.R() ?? false);
		bool flag2 = hG?.F() ?? false;
		foreach (Wf item in Ur)
		{
			if (item.E().e() != flag || item.E().a__dup101827() != flag2)
			{
				item.Vc = true;
			}
			item.E().l__dup101803(flag);
			item.E().N__dup101799(flag2);
		}
	}

	private void vQ__dup102775()
	{
		kj RQg = UT.o__dup101859();
		double totalSeconds = cf.Elapsed.TotalSeconds;
		if (RQg.v())
		{
			hz = -1.0;
		}
		else if (hz < 0.0)
		{
			hz = totalSeconds;
		}
		bool RQa = !RQg.v() && totalSeconds - hz < 3.0;
		if (RQa)
		{
			hf = true;
		}
		o__dup102495((XQ P_0) =>
		{
			P_0.H(RQg.v() | RQa);
		});
		o__dup102526(RQg, totalSeconds);
		if ((object)RQg != IW)
		{
			IW = RQg;
			Ik = RQg.W() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v() + RQg.Q() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v() + RQg.E();
			IB = Ik + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v() + (int)Math.Round(RQg.k().v().TotalSeconds);
		}
		string ik = Ik;
		if (ik != hw)
		{
			if (hw.Length > 0 && RQg.v())
			{
				foreach (Wf item in Ur)
				{
					if (item.Q().o() == IslandMode.Compact)
					{
						item.Q().vM();
					}
				}
			}
			hw = ik;
			hf = true;
		}
		try
		{
			v__dup102596(RQg, ik);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QH() + ex);
		}
		if (UT.o__dup101862(ref hF, out SKImage sKImage))
		{
			hD?.Dispose();
			hD = sKImage;
			hG?.o__dup100088(o__dup102510(sKImage));
			hf = true;
		}
	}

	private void X__dup102670(double P_0)
	{
		bool flag = false;
		foreach (Wf item in Ur)
		{
			flag |= !item.H() && item.Q().o() == IslandMode.Expanded && item.Q().B() == CardPanel.Media;
		}
		try
		{
			hx.o__dup102050(UT.o__dup101859().v() ? UT.o__dup101859().W() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), flag, P_0);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QU() + ex.Message);
		}
		Xl xl = new Xl(hx.o__dup102047(), hx.v__dup102055(), hx.R__dup102060(), hg);
		foreach (Wf item2 in Ur)
		{
			if (item2.E().vo() != xl)
			{
				item2.E().o__dup101520(xl);
				if (flag)
				{
					item2.Vc = true;
				}
			}
			item2.E().QHi = (cd ? null : hx.QHM);
			SKPoint? sKPoint = item2.U();
			if (sKPoint != item2.E().S())
			{
				item2.E().o__dup101480(sKPoint);
				item2.Vc = true;
			}
		}
		cR.o__dup101098((object)vE__dup102776() != null);
	}

	private Bv? vE__dup102776()
	{
		foreach (Wf item in Ur)
		{
			if (item.Q().B() != CardPanel.Notifications)
			{
				continue;
			}
			SKPoint? sKPoint = item.E().S();
			if (sKPoint.HasValue)
			{
				SKPoint valueOrDefault = sKPoint.GetValueOrDefault();
				XW xW = item.E().R__dup101705(valueOrDefault.X, valueOrDefault.Y);
				IslandHit islandHit = xW.o();
				bool flag = (((uint)(islandHit - 53) <= 1u || islandHit == IslandHit.NoticeOpen || islandHit == IslandHit.NoticeIcon) ? true : false);
				if (flag && xW.v() < hk.Count)
				{
					return hk[xW.v()];
				}
			}
		}
		return null;
	}

	private void Z__dup102676(double P_0)
	{
		TimerPhase? timerPhase = cw.W(P_0);
		if (timerPhase.HasValue)
		{
			TimerPhase valueOrDefault = timerPhase.GetValueOrDefault();
			o__dup102501(HudKind.TimerDone, Uy.C(), (valueOrDefault == TimerPhase.Focus) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qh()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qc()));
			o__dup102495((XQ xQ) =>
			{
				xQ.c(cw.k());
			});
			Q__dup102636(WidgetTiles.Timer);
			try
			{
				SystemSounds.Asterisk.Play();
			}
			catch
			{
			}
		}
	}

	private void k__dup102658(bool P_0)
	{
		double totalSeconds = cf.Elapsed.TotalSeconds;
		if (c__dup102746(totalSeconds))
		{
			return;
		}
		bool flag = cL < 600.0;
		bool flag2 = UL && !P_0 && totalSeconds - cr >= 5.0;
		if (!flag2 && (totalSeconds < cL || (!flag && totalSeconds - cr < 120.0)))
		{
			if (totalSeconds - cr >= 120.0 && totalSeconds >= cy)
			{
				cy = totalSeconds + 120.0;
				ZV.B__dup100994(ZV.Q__dup100982());
				Ku = true;
				if (KU)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QI());
					defaultInterpolatedStringHandler.AppendFormatted(totalSeconds - cr, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			else if (KU && UL && totalSeconds - IX >= 10.0)
			{
				IX = totalSeconds;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(50, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qu());
				defaultInterpolatedStringHandler2.AppendFormatted(P_0);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QS());
				defaultInterpolatedStringHandler2.AppendFormatted(totalSeconds - cr, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QK());
				WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
		else
		{
			if (KU)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(26, 2);
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QV());
				string value;
				if (flag2)
				{
					value = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QL();
				}
				else
				{
					value = (flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qs());
				}
				defaultInterpolatedStringHandler3.AppendFormatted(value);
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qy());
				defaultInterpolatedStringHandler3.AppendFormatted(totalSeconds - cr, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
				WA.o__dup100001(defaultInterpolatedStringHandler3.ToStringAndClear());
			}
			N__dup102681(totalSeconds);
			Ku = true;
		}
	}

	private void N__dup102681(double P_0)
	{
		cy = P_0 + 120.0;
		UL = false;
		cL = P_0 + 600.0;
		GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
		ZV.B__dup100994(ZV.Q__dup100982());
	}

	private static IReadOnlyList<o> o__dup102512<o>(IReadOnlyList<o> P_0, IReadOnlyList<o> P_1) where o : class
	{
		if (P_0.Count == P_1.Count)
		{
			bool flag = true;
			for (int num = 0; (num < P_0.Count) & flag; num++)
			{
				flag = P_0[num] == P_1[num];
			}
			if (flag)
			{
				return P_1;
			}
		}
		return new _003C_003Ez__ReadOnlyArray<o>(P_0.ToArray());
	}

	private static int o__dup102513<o>(IReadOnlyList<o> P_0, int P_1, IReadOnlyList<o> P_2) where o : class
	{
		if (P_1 < 0 || P_1 >= P_0.Count)
		{
			return -1;
		}
		o val = P_0[P_1];
		for (int num = 0; num < P_2.Count; num++)
		{
			if (P_2[num] == val)
			{
				return num;
			}
		}
		return -1;
	}

	private int Q__dup102634(int P_0)
	{
		return o__dup102513(IZ, P_0, cv.k__dup100649());
	}

	private int E__dup102644(int P_0)
	{
		return o__dup102513(IN, P_0, co.QHU);
	}

	private string[] vW__dup102777()
	{
		return co.QHU.Select((BU P_0) => P_0.v()).ToArray();
	}

	private void W__dup102652(int P_0)
	{
		bool flag = (ZV.R__dup100975(17) & 0x8000) != 0;
		if (ci.v() | flag)
		{
			ci = ci.v(co.QHU[P_0].v());
		}
		else
		{
			co.v__dup100026(P_0);
		}
	}

	private bool B__dup102664(Wf P_0)
	{
		if (P_0.Q().o() != IslandMode.Expanded || P_0.Q().B() != CardPanel.Shelf)
		{
			return false;
		}
		XW xW = P_0.c();
		if (xW.o() == IslandHit.ShelfItem)
		{
			int num = E__dup102644(xW.v());
			if (num >= 0)
			{
				IReadOnlyList<string> RQe = ci.o(vW__dup102777(), co.QHU[num].v());
				Nl.o__dup100519(() =>
				{
					Exception RQA = default;
					try
					{
						StringCollection stringCollection = new StringCollection();
						foreach (string item in RQe)
						{
							stringCollection.Add(item);
						}
						DataObject dataObject = new DataObject();
						dataObject.SetFileDropList(stringCollection);
						Clipboard.SetDataObject(dataObject, copy: true);
						string? text;
						if (RQe.Count != 1)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
							defaultInterpolatedStringHandler.AppendFormatted(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qm()));
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
							defaultInterpolatedStringHandler.AppendFormatted(RQe.Count);
							text = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						else
						{
							text = Path.GetFileName(RQe[0]);
						}
						string RQw = text;
						o__dup102487(() =>
						{
							o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il()), RQw, null, 0f, NoticeGlyph.Files);
						});
					}
					catch (Exception ex) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						RQA = ex;
						return (RQA is ExternalException || RQA is IOException) ? true : false;
					}).Invoke())
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcW() + RQA.Message);
						o__dup102487(() =>
						{
							o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vck()), RQA.Message, null, 0f, NoticeGlyph.Warning);
						});
					}
				});
				return true;
			}
		}
		return false;
	}

	private kw? k__dup102659(int P_0)
	{
		if (P_0 < 0 || P_0 >= IZ.Count)
		{
			return null;
		}
		return IZ[P_0];
	}

	private XF l__dup102686(double P_0)
	{
		IReadOnlyList<BU> readOnlyList = (IN = o__dup102512(co.QHU, IN));
		bool flag = co.v__dup100019();
		IReadOnlyList<kw> readOnlyList2 = (IZ = o__dup102512(vP__dup102825(), IZ));
		float num = cT;
		string? clipboardCurrent = cv.QHR;
		string? clipboardCopied = ((P_0 < cn) ? cj : null);
		IReadOnlyList<Bv> readOnlyList3 = (hk = hQ.o());
		float num2 = cP;
		Xe xe = new Xe(Il = hW.o__dup101847(), hE.D__dup101191(), hE.M__dup101190(), hE.F__dup101192());
		bool flag2 = cA.vM();
		bool num3 = cA.Rd() && !Sy.k();
		global::o.z z2 = cw;
		IReadOnlyList<global::o.y> readOnlyList4 = (cx = ((QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qr()) ? vt__dup102793() : cQ.o__dup101229(DateTimeOffset.Now, 2)));
		string text;
		if (cA.ve().Length != 0)
		{
			text = ((cQ.v().Length > 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qq()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QT()));
		}
		else
		{
			text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qi());
		}
		Bb bb = cE.o__dup100438();
		Xa xa = new Xa(IC = o__dup102512(hu.o__dup429(), IC), hS, DateTimeOffset.Now);
		Bs bs = cN.o__dup101274();
		IReadOnlyList<WidgetTiles> readOnlyList5 = E__dup102646(cA);
		float? num4 = (Ur.Any((Wf wf) => wf.R()) ? cl.v__dup101932() : ((float?)null));
		OverlayItem overlayItem = cA.Qdn;
		XA xA = a__dup102726(P_0);
		Qj qj = (((Ir.o__dup101829() || uy) && !IV.o__dup101952().k()) ? new Qj(true, true, false, Ir.o__dup101829() ? Ir.v__dup101842() : 0.0, 0.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qb()) : IV.o__dup101952());
		IReadOnlyList<global::v.vC> readOnlyList6 = IY.o__dup101240();
		object obj;
		if (!IY.R() || IY.o__dup101240().Count != 0)
		{
			obj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		else
		{
			obj = ((IY.v__dup101248().Length > 0) ? IY.v__dup101248() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qj()));
		}
		IReadOnlyList<QP> readOnlyList7 = uX.o__dup402();
		Xf xf;
		if (!(QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn()))
		{
			xf = vi__dup102816();
		}
		else
		{
			Xf value = SU.Value;
			value.v(SA);
			xf = value;
		}
		Xw xw = new Xw(UJ.o__dup101940(), Ui.o(), uD, uF, Uz.v__dup101057(), Uz.o(), UG.v__dup101057(), UG.o(), ux, up, Un.o__dup100335(), ug, vO__dup102798(), vw__dup102794(), ue, uu, cC.o__dup101251());
		Xt xt = new Xt(IT.o__dup102009(), Ir.o__dup101829(), Bw.W(), Ul.o__dup100237, Ul.o__dup100238);
		IReadOnlyList<WW> readOnlyList8 = cp.o__dup100172();
		IReadOnlyList<WX> readOnlyList9 = Iy.o__dup100887();
		WM wM = (cA.Rm() ? cg.o__dup102018() : WM.gK);
		kl? cameraFrame = ca.v__dup100083();
		CameraState cameraState = ca.o__dup100075();
		bool flag3 = ua;
		string text2 = ue;
		string text3 = uu;
		Xd xd = uO;
		Xg xg = N__dup102680();
		Xp xp = E__dup102640();
		Func<string, SKImage> shelfThumbnail = hp.o;
		float num5 = Math.Clamp(cq, 0f, Math.Max(0, co.QHU.Count - 1));
		ClipFilter clipFilter = cz;
		IReadOnlyList<Qt> snippets;
		if (!(QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QJ()) || cA.va().Count != 0)
		{
			snippets = cA.va();
		}
		else
		{
			IReadOnlyList<Qt> readOnlyList10 = cG;
			snippets = readOnlyList10;
		}
		return new XF(readOnlyList, flag, readOnlyList2, num, clipboardCurrent, clipboardCopied, readOnlyList3, num2, xe, flag2, num3, z2, P_0, readOnlyList4, text, bb, xa, bs, readOnlyList5, num4, overlayItem, xA, qj, readOnlyList6, (string)obj, readOnlyList7, xf, xw, xt, readOnlyList8, readOnlyList9, wM, cameraFrame, cameraState, flag3, text2, text3, xd, xg, xp, shelfThumbnail, num5, clipFilter, snippets, Rw(), ho, cA.Rm() ? cg.Q__dup102039() : null, M__dup102696(P_0), It, ci);
	}

	private void o__dup102514(Wf P_0, Bv P_1)
	{
		if ((object)P_1 == ho)
		{
			ho = null;
			return;
		}
		if (!P_0.E().v__dup101678(P_1))
		{
			o__dup102515(P_1);
			return;
		}
		ho = P_1;
		float? num = P_0.E().R__dup101719(P_1, cP);
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			cP = valueOrDefault;
		}
	}

	private static void o__dup102515(Bv P_0)
	{
		Action action = P_0.QHF;
		if (action != null)
		{
			action();
		}
		else
		{
			BE.o__dup100270(P_0.v());
		}
	}

	private void E__dup102645(string P_0)
	{
		o__dup102516((IReadOnlyList<Qt> readOnlyList) =>
		{
			if (readOnlyList.Any((Qt qt) => qt.R() == P_0))
			{
				return readOnlyList.Where((Qt qt) => qt.R() != P_0).ToArray();
			}
			int num = 0;
			Qt[] array = new Qt[1 + readOnlyList.Count];
			foreach (Qt readOnly in readOnlyList)
			{
				array[num] = readOnly;
				num++;
			}
			array[num] = new Qt(global::Q.Qw.R__dup530(P_0), P_0);
			return array;
		});
	}

	private void o__dup102516(Func<IReadOnlyList<Qt>, IReadOnlyList<Qt>> P_0)
	{
		cH.Enqueue((WI wI) =>
		{
			IReadOnlyList<Qt> readOnlyList = P_0(wI.va());
			ZG.o__dup102165(readOnlyList);
			WI wI2 = wI.Qa();
			wI2.o__dup100312(readOnlyList);
			return wI2;
		});
		H__dup102741();
	}

	private void C__dup102691(double P_0)
	{
		cp.E();
		Iy.E();
		ct.o(cC.o__dup101251().o() || uL.Length > 0, P_0);
		vk__dup102778();
		g__dup102721(P_0);
		p__dup102716(P_0);
		Q__dup102630(P_0);
		LiveActivity RQh;
		if (cA.Rx() && ct.o())
		{
			RQh = LiveActivity.Call;
		}
		else if (global::Q.Qu.o(Ir.o__dup101829(), IV.o__dup101952().k() || uy, global::Q.Qu.o(Ij.o(), Ij.v())))
		{
			RQh = LiveActivity.Recording;
		}
		else if (W__dup102648())
		{
			RQh = LiveActivity.Agent;
		}
		else
		{
			RQh = (Iy.v__dup100894() ? LiveActivity.Export : ((cA.RJ() && cp.v__dup100178()) ? LiveActivity.Download : LiveActivity.None));
		}
		o__dup102495((XQ xQ) =>
		{
			xQ.v(RQh);
		});
		bool num = cA.RG() && ua && Ur.Any((Wf wf) => !wf.H() && wf.Q().o() == IslandMode.Expanded && wf.Q().B() == CardPanel.Call);
		if (ua && !Ur.Any((Wf wf) => wf.Q().B() == CardPanel.Call && (wf.Q().o() == IslandMode.Expanded || wf.Q().G())))
		{
			ua = false;
		}
		if (ci.v() && !Ur.Any((Wf wf) => wf.Q().B() == CardPanel.Shelf && (wf.Q().o() == IslandMode.Expanded || wf.Q().G())))
		{
			ci = global::v.vW.Q();
		}
		if (num)
		{
			ca.R();
		}
		else
		{
			ca.Q();
		}
	}

	private void vk__dup102778()
	{
		kJ kJ2 = cC.o__dup101251();
		if (!kJ2.o() || !kJ2.v())
		{
			IM = false;
		}
		else
		{
			if (IM)
			{
				return;
			}
			IM = true;
			string text = ((kJ2.Q().Length > 0) ? kJ2.Q() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qm()));
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qz()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QG(), text), () =>
			{
				o__dup102487(() =>
				{
					if (cC.o__dup101251().v())
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RV() + (cC.Z() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rs()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zi());
					}
				});
			}, Uy.F() + 4f, NoticeGlyph.Warning);
		}
	}

	private void vB__dup102779()
	{
		kJ kJ2 = cC.o__dup101251();
		cg.o__dup102024(kJ2.o(), cC.B());
		if (kJ2.v() != hM)
		{
			hM = kJ2.v();
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QP() + (kJ2.v() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eo()));
			if (cA.Rn())
			{
				o__dup102501(kJ2.v() ? HudKind.MicMuted : HudKind.MicLive, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}
		H__dup102741();
	}

	private void W__dup102653(string P_0)
	{
		if (cA.RJ())
		{
			o__dup102501(HudKind.DownloadDone, Uy.l() + 1f, P_0);
		}
	}

	private void vX__dup102780()
	{
		ZE zE = Ur.FirstOrDefault((Wf P_0) => !P_0.H() && P_0.Q().W())?.W();
		cN.o__dup101276(zE?.Q() ?? 0, zE?.C() ?? 0, (zE != null && zE.k()) ? zE.W() : 0);
		if (zE == null || !cA.Rk())
		{
			cl.l();
			return;
		}
		cl.o__dup101929(zE.Q(), zE.C(), zE.k() ? zE.W() : 0);
		cl.Z();
		cl.N();
	}

	private bool vZ__dup102781()
	{
		return Ur.Any((Wf P_0) => !P_0.H() && P_0.Q().W());
	}

	private bool vN__dup102782()
	{
		if (vZ__dup102781())
		{
			if (!cA.Rk())
			{
				return Eg.R(cA.Qdn);
			}
			return true;
		}
		return false;
	}

	private bool vl__dup102783()
	{
		if (!vC__dup102784() && !v__dup102602(WidgetTiles.Stats))
		{
			return Ig.B();
		}
		return true;
	}

	private bool vC__dup102784()
	{
		if (!global::o.T.R(va__dup102791()) || !Ur.Any(N__dup102682))
		{
			return Ur.Any((Wf P_0) => !P_0.H() && ((P_0.Q().W() && Eg.R(cA.Qdn)) || (P_0.Q().o() == IslandMode.Expanded && P_0.Q().B() == CardPanel.Widgets && E__dup102646(cA).Contains(WidgetTiles.Stats))));
		}
		return true;
	}

	private bool B__dup102665(bool P_0)
	{
		if (!UT.o__dup101859().R())
		{
			return false;
		}
		foreach (Wf item in Ur)
		{
			if (item.Q().vo() == P_0 && (item.Q().o() == IslandMode.Compact || (item.Q().o() == IslandMode.Expanded && item.Q().B() == CardPanel.Media)))
			{
				return true;
			}
		}
		return false;
	}

	private void vM__dup102785()
	{
		nint[] array = Array.Empty<nint>();
		long num = Stopwatch.GetTimestamp();
		bool flag = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ev()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();
		double num2 = ((Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ER()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP()) ? (cf.Elapsed.TotalSeconds + 8.0) : double.MaxValue);
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		double num6 = ((double.TryParse(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EQ()), CultureInfo.InvariantCulture, out var result) && result >= 1.0) ? result : 10.0);
		double num7 = cf.Elapsed.TotalSeconds + num6;
		List<double> list = new List<double>();
		double num8 = 0.0;
		double num9 = 0.0;
		int num10 = 0;
		while (hA)
		{
			try
			{
				long num11 = (flag ? Stopwatch.GetTimestamp() : 0);
				if (!A__dup102735().o__dup100114().g())
				{
					break;
				}
				long num12 = (flag ? Stopwatch.GetTimestamp() : 0);
				if (flag)
				{
					num3++;
					if (cf.Elapsed.TotalSeconds >= num7)
					{
						Wf wf = A__dup102735();
						list.Sort();
						string text;
						if (list.Count != 0)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 4);
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EE());
							defaultInterpolatedStringHandler.AppendFormatted(list[list.Count / 2], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EW());
							defaultInterpolatedStringHandler.AppendFormatted(list[(int)((double)list.Count * 0.95)], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ek());
							defaultInterpolatedStringHandler.AppendFormatted(list[list.Count - 1], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EB());
							defaultInterpolatedStringHandler.AppendFormatted((num4 == 0) ? 0.0 : (num8 / (double)num4), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EX());
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EZ());
							text = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						else
						{
							text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
						}
						string value = text;
						num8 = 0.0;
						list.Clear();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(145, 19);
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EN());
						defaultInterpolatedStringHandler2.AppendFormatted((double)num3 / num6, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.El());
						defaultInterpolatedStringHandler2.AppendFormatted((double)num4 / num6, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EC());
						defaultInterpolatedStringHandler2.AppendFormatted(num5);
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EM());
						defaultInterpolatedStringHandler2.AppendFormatted(value);
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ED());
						defaultInterpolatedStringHandler2.AppendFormatted(wf.Q().o());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EF());
						defaultInterpolatedStringHandler2.AppendFormatted(wf.Q().B());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ex());
						defaultInterpolatedStringHandler2.AppendFormatted(GC.CollectionCount(0));
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ep());
						defaultInterpolatedStringHandler2.AppendFormatted(GC.CollectionCount(2));
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eg());
						defaultInterpolatedStringHandler2.AppendFormatted(GC.GetTotalMemory(forceFullCollection: false) / 1048576);
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ea());
						defaultInterpolatedStringHandler2.AppendFormatted(cf.Elapsed.TotalSeconds - cr, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ee());
						defaultInterpolatedStringHandler2.AppendFormatted(wf.Q().W());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Et());
						defaultInterpolatedStringHandler2.AppendFormatted(wf.Q().G());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew());
						defaultInterpolatedStringHandler2.AppendFormatted(wf.E().V());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ef());
						defaultInterpolatedStringHandler2.AppendFormatted(vl__dup102783());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EA());
						defaultInterpolatedStringHandler2.AppendFormatted(IV.o__dup101952().k());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ed());
						defaultInterpolatedStringHandler2.AppendFormatted(cp.R());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EO());
						defaultInterpolatedStringHandler2.AppendFormatted(ct.o());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EH());
						defaultInterpolatedStringHandler2.AppendFormatted(cw.W());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EU());
						defaultInterpolatedStringHandler2.AppendFormatted(wf.H());
						WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
						num3 = 0;
						num4 = 0;
						num5 = 0;
						num7 += num6;
					}
				}
				if (cf.Elapsed.TotalSeconds > num2)
				{
					num2 = double.MaxValue;
					A__dup102735().v().w();
					KR?.h();
				}
				j__dup102765();
				u__dup102751();
				hQ.o((Func<SKImage, bool>)v__dup102598);
				Ul.X();
				hp.v();
				vV__dup102808();
				Action result2;
				while (cU.TryDequeue(out result2))
				{
					try
					{
						result2();
					}
					catch (Exception ex)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ec() + ex);
					}
				}
				if (cc && cf.Elapsed.TotalSeconds >= hH)
				{
					cc = false;
					R__dup102616(true);
				}
				if (hN)
				{
					hN = false;
					Ui.R();
				}
				if (hl)
				{
					hl = false;
					cC.v__dup101267();
				}
				if (hC)
				{
					hC = false;
					cC.k();
				}
				vQ__dup102775();
				PollSystemFlyout();
				double RQu = cf.Elapsed.TotalSeconds;
				Z__dup102676(RQu);
				t__dup102807(RQu);
				W__dup102649(RQu);
				h__dup102748(RQu);
				if (cj != null)
				{
					if (RQu < cn + 0.05)
					{
						hf = true;
					}
					else
					{
						cj = null;
					}
				}
				int num13 = (co.QHU.Count + 3) / 4;
				bool flag2 = false;
				bool flag3 = false;
				Wf wf2 = null;
				bool flag4 = RQu >= hT;
				if (flag4)
				{
					hT = RQu + 0.5;
					q__dup102762();
				}
				foreach (Wf item in Ur)
				{
					item.W().Z();
					item.Q().E(num13);
					k__dup102657(item);
					if (!item.H())
					{
						if (flag4)
						{
							W__dup102651(item);
						}
						item.o__dup100134(RQu, out var flag5);
						flag2 |= flag5;
						if ((flag5 || item.C()) && wf2 == null)
						{
							wf2 = item;
						}
						flag3 |= item.C();
						if (item.C())
						{
							hJ = true;
						}
					}
				}
				o__dup102557(RQu, flag2, flag3);
				o__dup102558(RQu, wf2);
				bool flag6 = Ur.Any((Wf P_0) => P_0.VU == Occlusion.Fullscreen);
				bool flag7 = flag6 && !ZV.o__dup100910();
				hE.v__dup101152(flag7);
				hE.R__dup101169(flag6);
				XV.vIs = flag6 | flag7;
				Up?.v__dup101005(flag7);
				Sf?.v__dup101005(flag7);
				hG?.v__dup101005(flag7);
				if (flag3 && cS == HudKind.Notification && cV > RQu)
				{
					if (Sw < 0.0)
					{
						Sw = RQu;
					}
					if (RQu - Math.Max(Sw, Sx) >= 0.5)
					{
						vy__dup102812();
					}
					else
					{
						cV = Math.Max(cV, RQu + 1.0);
					}
				}
				else
				{
					Sw = -1.0;
				}
				double RQI = cV - RQu;
				o__dup102495((XQ P_0) =>
				{
					P_0.o(RQI > 0.0, cS);
				});
				A__dup102736(RQu);
				long timestamp = Stopwatch.GetTimestamp();
				float num14 = (float)((double)(timestamp - num) / (double)Stopwatch.Frequency);
				num = timestamp;
				bool flag8 = false;
				bool flag9 = a__dup102725();
				foreach (Wf item2 in Ur)
				{
					item2.v().Q(item2.e().v(global::R.Ru.o(cA.d(), item2.a(), flag9, item2.R())));
					item2.Q().W(num14);
					flag8 |= (item2.Q().G() || item2.E().V()) && !item2.H();
				}
				bool flag10 = flag8;
				bool flagFullscreen = g__dup102720();
				bool flagMinimized = !flagFullscreen && AllAppsMinimized();
				o__dup102553(RQu, num14, flag4, flagFullscreen, flagMinimized, ref flag2);
				flag8 |= RM();
				long num15 = (flag ? Stopwatch.GetTimestamp() : 0);
				X__dup102670(RQu);
				bool flag11 = vl__dup102783();
				bool flag12 = vN__dup102782();
				if (flag11)
				{
					cN.o__dup101278(flag12 ? 0.1 : 0.9);
					foreach (Wf item3 in Ur)
					{
						if (item3.E().vk() > 0f)
						{
							item3.Q().Q(Math.Clamp(item3.E().vk(), 76f, item3.l()));
						}
					}
				}
				vX__dup102780();
				C__dup102691(RQu);
				D__dup102701(RQu);
				d__dup102738(RQu);
				n__dup102766();
				NB.v();
				long num16 = (flag ? Stopwatch.GetTimestamp() : 0);
				bool flag13 = false;
				bool flag14 = false;
				bool flag15 = false;
				foreach (Wf RQK in Ur)
				{
					if (RQK.H())
					{
						RQK.Vc = true;
						continue;
					}
					flag13 = true;
					if (!RQK.Q().G() && !RQK.E().V() && !hf && !RQK.Vc)
					{
						continue;
					}
					kj RQV = UT.o__dup101859();
					DateTimeOffset RQL = DateTimeOffset.Now;
					HudKind hudKind = cS;
					bool flag16 = (uint)(hudKind - 2) <= 2u;
					string text2 = (flag16 ? vO__dup102798() : cK);
					QT<o> sD = SD;
					Xv RQs = new Xv(cS, Ui.o(), Un.o__dup100335(), UJ.o__dup101940(), cu, sD.QdR?.v(), text2, IG, uJ, sD.R(), sD.Q());
					XF RQY = l__dup102686(RQu);
					long timestamp2 = Stopwatch.GetTimestamp();
					bool flag17 = RQK.Q().G() || RQK.E().V();
					RQK.o__dup100136((SKCanvas P_0) =>
					{
						RQK.E().o__dup101442(P_0, RQK.X(), RQK.Z(), RQK.Q(), RQV, hD, RQs, RQY, RQL, RQu);
					});
					if (RQK.v().h())
					{
						flag15 = true;
						num5++;
						continue;
					}
					double num17 = RQK.v().E();
					if (flag)
					{
						num8 += Stopwatch.GetElapsedTime(timestamp2).TotalMilliseconds;
					}
					if ((flag17 || RQK.E().s()) && RQu > 10.0)
					{
						bool flag18 = RQK.e().v();
						RQK.e().o(num17, RQK.a(), global::R.Ru.o(cA.d(), RQK.a(), flag9, RQK.R()));
						if (RQK.e().v() != flag18)
						{
							string text3;
							if (!RQK.e().v())
							{
								text3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eh();
							}
							else
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(56, 1);
								defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EI());
								defaultInterpolatedStringHandler3.AppendFormatted(num17, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
								defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eu());
								text3 = defaultInterpolatedStringHandler3.ToStringAndClear();
							}
							WA.o__dup100001(text3);
						}
					}
					num4++;
					if (RQK == A__dup102735())
					{
						XV.o__dup102405(RQK.O());
						XV.o__dup102406(RQK.o__dup100114().o());
					}
					flag14 = true;
					if (flag)
					{
						double totalMilliseconds = cf.Elapsed.TotalMilliseconds;
						if (num9 > 0.0 && totalMilliseconds - num9 < 500.0)
						{
							list.Add(totalMilliseconds - num9);
						}
						num9 = totalMilliseconds;
					}
				}
				bool flag19 = flag14;
				bool flag20 = RC();
				flag14 |= flag20;
				hf = false;
				if (flag && Stopwatch.GetElapsedTime(num11).TotalMilliseconds > 40.0)
				{
					long timestamp3 = Stopwatch.GetTimestamp();
					XS xS = A__dup102735().v();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(90, 9);
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ES());
					defaultInterpolatedStringHandler4.AppendFormatted(o__dup102575(num11, timestamp3), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EK());
					defaultInterpolatedStringHandler4.AppendFormatted(o__dup102575(num11, num12), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EV());
					defaultInterpolatedStringHandler4.AppendFormatted(o__dup102575(num12, num15), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Es());
					defaultInterpolatedStringHandler4.AppendFormatted(o__dup102575(num15, num16), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EY());
					defaultInterpolatedStringHandler4.AppendFormatted(o__dup102575(num16, timestamp3), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EL());
					defaultInterpolatedStringHandler4.AppendFormatted(flag19 ? xS.X() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ey());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Er());
					defaultInterpolatedStringHandler4.AppendFormatted((!flag20) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ey() : KR?.QOy);
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ET());
					defaultInterpolatedStringHandler4.AppendFormatted(A__dup102735().Q().B());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ED());
					defaultInterpolatedStringHandler4.AppendFormatted(A__dup102735().Q().o());
					defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
					WA.o__dup100001(defaultInterpolatedStringHandler4.ToStringAndClear());
				}
				if (!flag13)
				{
					num10 = 0;
					k__dup102658(false);
					ZM.o(array, 100u);
					num = Stopwatch.GetTimestamp();
					continue;
				}
				if (!(flag10 | flag3))
				{
					WT? wT = KR;
					if (wT == null || !wT.B())
					{
						goto IL_1776;
					}
				}
				cr = RQu;
				goto IL_1776;
				IL_1776:
				if (flag8)
				{
					ZM.o(array, (!flag14) ? (flag15 ? 4u : 2u) : 0u);
				}
				else if (B__dup102665(false) || Ur.Any((Wf P_0) => !P_0.H() && P_0.E().s()))
				{
					double totalSeconds = cf.Elapsed.TotalSeconds;
					if (Ur.Any((Wf P_0) => P_0.Q().o() == IslandMode.Expanded))
					{
						cr = totalSeconds;
					}
					k__dup102658(flag2);
					if (ch < totalSeconds - x__dup102710())
					{
						ch = totalSeconds;
					}
					ZM.o((ch - totalSeconds) * 1000.0);
					double totalSeconds2 = cf.Elapsed.TotalSeconds;
					if (totalSeconds2 >= ch - 0.001)
					{
						hf = true;
						ch = Math.Max(ch + x__dup102710(), totalSeconds2);
					}
					num = Stopwatch.GetTimestamp();
				}
				else
				{
					k__dup102658(flag2);
					uint val = (flag2 ? 50u : 100u);
					if (RQI > 0.0)
					{
						val = Math.Min(val, (uint)Math.Max(1.0, RQI * 1000.0));
					}
					if (Sr > RQu)
					{
						val = Math.Min(val, (uint)Math.Max(1.0, (Sr - RQu) * 1000.0));
					}
					bool flag21 = v__dup102589(cA) && Ur.Any((Wf P_0) => P_0.Q().o() == IslandMode.Expanded && P_0.Q().B() == CardPanel.Chat);
					if (((flag12 || cw.W() || vC__dup102784() || Rt() || W__dup102648() || ct.o() || cp.R() || Iy.R__dup100895() || IV.o__dup101952().k() || Ir.o__dup101829() || uy) | flag21) || B__dup102665(true))
					{
						double num18 = (double)(flag12 ? 100u : 1000u) / 1000.0;
						double num19 = Math.Min(UK - RQu, num18);
						if (num19 <= 0.0)
						{
							hf = true;
							UK = RQu + num18;
							num19 = num18;
						}
						val = Math.Min(val, (uint)Math.Max(1.0, num19 * 1000.0));
					}
					val = Math.Min(val, x__dup102711(RQu));
					val = Math.Min(val, F__dup102706(RQu));
					ZM.o(array, val);
					num = Stopwatch.GetTimestamp();
				}
				num10 = 0;
			}
			catch (Exception value2)
			{
				if (++num10 >= 50)
				{
					throw;
				}
				if (num10 == 1 || num10 % 10 == 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(30, 2);
					defaultInterpolatedStringHandler5.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ei());
					defaultInterpolatedStringHandler5.AppendFormatted(num10);
					defaultInterpolatedStringHandler5.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eb());
					defaultInterpolatedStringHandler5.AppendFormatted(value2);
					WA.o__dup100001(defaultInterpolatedStringHandler5.ToStringAndClear());
				}
				hf = true;
				ZM.o(array, 100u);
				num = Stopwatch.GetTimestamp();
			}
		}
	}

	public void Dispose()
	{
		if (Volatile.Read(in hn) == 1)
		{
			WI.o__dup100323(() => Volatile.Read(in cA));
		}
		SystemEvents.UserPreferenceChanged -= o__dup102488;
		SL.Dispose();
		vK__dup102806();
		Uq.Dispose();
		Ub.Dispose();
		X__dup102674(false);
		RF();
		KE?.Dispose();
		Uj.Dispose();
		hK?.Dispose();
		lock (cY)
		{
			foreach (Timer item in cY)
			{
				item.Dispose();
			}
		}
		ca.Dispose();
		cp.Dispose();
		cg.Dispose();
		cC.Dispose();
		Uz.Dispose();
		UG.Dispose();
		cl.Dispose();
		cR.Dispose();
		cv.Dispose();
		co.Dispose();
		cQ.Dispose();
		cE.Dispose();
		cW.Dispose();
		ck.Dispose();
		cB.Dispose();
		cX.R__dup100168();
		Ru();
		cZ.Dispose();
		hG?.Dispose();
		cN.Dispose();
		Ig.Dispose();
		UP.Dispose();
		QdK?.QHp?.Dispose();
		Um.Dispose();
		UJ.Dispose();
		Un.Dispose();
		Ui.Dispose();
		UT.Dispose();
		hx.Dispose();
		hp.Dispose();
		hD?.Dispose();
		foreach (Wf item2 in Ur)
		{
			item2.Dispose();
		}
		Ur.Clear();
	}

	private void o__dup102517(Wf P_0, IslandHit P_1, int P_2)
	{
		switch (P_1)
		{
		case IslandHit.DeckToggle:
			X__dup102671(P_0);
			break;
		case IslandHit.DeckAddPhone:
			Ig.Z();
			Z__dup102677(P_0);
			break;
		case IslandHit.DeckCancelCode:
			Ig.N();
			vD__dup102786();
			break;
		case IslandHit.DeckAllow:
			Ig.o(true);
			break;
		case IslandHit.DeckRefuse:
			Ig.o(false);
			break;
		case IslandHit.DeckRemovePhone:
			if (P_2 >= 0 && P_2 < It.Q().Count)
			{
				Ig.o(It.Q()[P_2].o());
			}
			break;
		case IslandHit.DeckNetwork:
			X__dup102672(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ej());
			break;
		case IslandHit.DeckTutorial:
			X__dup102672(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.En());
			break;
		case IslandHit.DeckGetApp:
			Ih = DeckAppCode.Either;
			Ic = true;
			Z__dup102677(P_0);
			break;
		case IslandHit.DeckAppStore:
			Ih = ((Ih != DeckAppCode.AppStore) ? DeckAppCode.AppStore : DeckAppCode.Either);
			break;
		case IslandHit.DeckPlayStore:
			Ih = ((Ih != DeckAppCode.GooglePlay) ? DeckAppCode.GooglePlay : DeckAppCode.Either);
			break;
		case IslandHit.DeckAppBack:
			Ic = false;
			if (Ig.Q__dup101857().Length == 0 && (object)Ig.QHB == null)
			{
				vD__dup102786();
			}
			break;
		}
		H__dup102741();
	}

	private void X__dup102671(Wf P_0)
	{
		DeckState deckState = Ig.R__dup101856();
		if ((uint)(deckState - 1) <= 1u)
		{
			Ig.X();
			vD__dup102786();
			Iw = Array.Empty<R>();
			lock (IH)
			{
				IO = null;
				return;
			}
		}
		vx__dup102788();
		vg__dup102790();
		Z__dup102677(P_0);
		Ig.o(Ia ?? (Ia = new Q(this)));
	}

	private void Z__dup102677(Wf P_0)
	{
		if (Ie != P_0)
		{
			vD__dup102786();
		}
		Ie = P_0;
		P_0.Q().k(CardPanel.Deck);
		P_0.Z(true);
	}

	private void vD__dup102786()
	{
		Ie?.V();
		Ie = null;
	}

	private bool[][] o__dup102518(DeckAppCode P_0)
	{
		bool[][][] iI = II;
		bool[][] array = iI[(int)P_0];
		if (array == null)
		{
			bool[][][] array2 = iI;
			int num = (int)P_0;
			array = (array2[num] = BN.E__dup100705(P_0 switch
			{
				DeckAppCode.AppStore => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EJ(), 
				DeckAppCode.GooglePlay => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Em(), 
				_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ez(), 
			}));
		}
		return array;
	}

	private void vF__dup102787()
	{
		DeckState deckState = Ig.R__dup101856();
		if (deckState == DeckState.Off && It.o() == DeckState.Off && Ic == (It.QHJ != null) && (!Ic || It.B() == Ih))
		{
			return;
		}
		Ig.l();
		XB xB = o__dup102519(deckState);
		if (xB != It)
		{
			It = xB;
			hf = true;
			foreach (Wf item in Ur)
			{
				item.E().D__dup101813(deckState == DeckState.On);
			}
		}
		if (Ie != null && deckState == DeckState.On && xB.v().Length == 0 && (object)xB.QHj == null && !Ic)
		{
			vD__dup102786();
		}
		if (Ig.B())
		{
			vg__dup102790();
		}
	}

	private XB o__dup102519(DeckState P_0)
	{
		DateTimeOffset RQr = DateTimeOffset.UtcNow;
		Xk[] array = Ig.k().Select((DeckDevice deckDevice) =>
		{
			string id = deckDevice.Id;
			string name = deckDevice.Name;
			DateTimeOffset? lastSeen = deckDevice.LastSeen;
			int num;
			if (lastSeen.HasValue)
			{
				DateTimeOffset valueOrDefault = lastSeen.GetValueOrDefault();
				num = (((RQr - valueOrDefault).TotalSeconds < 6.0) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			return new Xk(id, name, (byte)num != 0);
		}).ToArray();
		IReadOnlyList<Xk> readOnlyList = It.Q();
		IReadOnlyList<Xk> readOnlyList3;
		if (readOnlyList == null || !readOnlyList.SequenceEqual(array))
		{
			IReadOnlyList<Xk> readOnlyList2 = array;
			readOnlyList3 = readOnlyList2;
		}
		else
		{
			readOnlyList3 = readOnlyList;
		}
		IReadOnlyList<Xk> readOnlyList4 = readOnlyList3;
		return new XB(P_0, Ig.Q__dup101857(), Ig.QHB, readOnlyList4, Ig.QHk, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.En().Length > 0, Ic ? o__dup102518(Ih) : null, Ih);
	}

	private void vx__dup102788()
	{
		IReadOnlyList<string> RQq = cA.Qdm;
		(string Path, string Label, byte[] Icon)[] RQi = ((RQq != null) ? Array.Empty<(string, string, byte[])>() : (from P_0 in IT.o__dup102009()
			where !P_0.E()
			select P_0).Select((kr P_0) =>
		{
			using SKData sKData = P_0.QHZ?.Encode(SKEncodedImageFormat.Png, 100);
			return (Path: P_0.v(), Label: P_0.R(), Icon: sKData?.ToArray());
		}).ToArray());
		If = o__dup102521(() => Iw = o__dup102520(RQq, RQi, Array.Empty<R>()));
	}

	private static IReadOnlyList<R> o__dup102520(IReadOnlyList<string>? chosen, IReadOnlyList<(string Path, string Label, byte[]? Icon)> slots, IReadOnlyList<R> P_2)
	{
		m m2 = default;
		m2.RQb = new List<R>();
		m2.RQj = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (chosen != null)
		{
			foreach (string RQn in chosen.Where((string value) => !string.IsNullOrWhiteSpace(value)))
			{
				R r2 = P_2.FirstOrDefault((R r3) => string.Equals(r3.R__dup102840(), RQn, StringComparison.OrdinalIgnoreCase));
				if ((object)r2 != null)
				{
					o__dup102576(RQn, r2.v().Label, r2.Qcv, ref m2);
				}
				else
				{
					o__dup102576(RQn, kT.v__dup102016(RQn), k__dup102660(RQn), ref m2);
				}
			}
			return m2.RQb;
		}
		foreach (var (text, text2, icon) in slots)
		{
			o__dup102576(text, text2, icon, ref m2);
		}
		foreach (Wc RQJ in Wq.v__dup100252())
		{
			if (!m2.RQb.Exists((R r3) => r3.v().Label.Contains(RQJ.R(), StringComparison.OrdinalIgnoreCase) || RQJ.R().Contains(r3.v().Label, StringComparison.OrdinalIgnoreCase)))
			{
				o__dup102576(RQJ.v(), RQJ.R(), k__dup102660(RQJ.v()), ref m2);
			}
		}
		return m2.RQb;
	}

	private static byte[]? k__dup102660(string P_0)
	{
		using SKImage sKImage = kT.Q(P_0);
		using SKData sKData = sKImage?.Encode(SKEncodedImageFormat.Png, 100);
		return sKData?.ToArray();
	}

	private static Task<T> o__dup102521<T>(Func<T> P_0)
	{
		TaskCompletionSource<T> RER = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread(() =>
		{
			try
			{
				RER.SetResult(P_0());
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcX() + ex.Message);
				RER.SetException(ex);
			}
		});
		thread.IsBackground = true;
		thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EG();
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		return RER.Task;
	}

	private IReadOnlyList<(DeckAppChoice Choice, string Path)> vp__dup102789()
	{
		lock (IH)
		{
			if (IO == null)
			{
				int REE = 0;
				List<(DeckAppChoice, string)> list = new List<(DeckAppChoice, string)>();
				list.AddRange(from P_0 in o__dup102521((Func<IReadOnlyList<ZX>>)ZZ.o__dup101045).GetAwaiter().GetResult()
					select (new DeckAppChoice(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcZ() + REE++, P_0.v()), ShellPath: P_0.R()));
				IO = new _003C_003Ez__ReadOnlyList<(DeckAppChoice, string)>(list);
			}
			return IO;
		}
	}

	private void o__dup102522(Func<IReadOnlyList<string>, IReadOnlyList<string>> P_0)
	{
		TaskCompletionSource<IReadOnlyList<string>> REB = new TaskCompletionSource<IReadOnlyList<string>>(TaskCreationOptions.RunContinuationsAsynchronously);
		o__dup102487(() =>
		{
			Func<IReadOnlyList<string>, IReadOnlyList<string>> func = P_0;
			object obj = cA.Qdm;
			if (obj == null)
			{
				List<string> list = new List<string>();
				list.AddRange(Iw.Select((R r2) => r2.R__dup102840()));
				obj = new _003C_003Ez__ReadOnlyList<string>(list);
			}
			IReadOnlyList<string> readOnlyList = func((IReadOnlyList<string>)obj);
			Ww ww = this;
			WI wI = cA.Qa();
			wI.Qdm = readOnlyList;
			ww.Q__dup102635(wI);
			REB.SetResult(readOnlyList);
		});
		if (REB.Task.Wait(1500))
		{
			IReadOnlyList<R> REX = Iw;
			Iw = o__dup102521(() => o__dup102520(REB.Task.Result, Array.Empty<(string, string, byte[])>(), REX)).GetAwaiter().GetResult();
		}
	}

	private void vg__dup102790()
	{
		Bs bs = cN.o__dup101274();
		kj kj2 = UT.o__dup101859();
		kR kR2 = Ui.o();
		bool flag = kj2.v() && kj2.Q().Length > 0;
		bool flag2 = bs.R() > 0f;
		bool flag3 = Ir.o__dup101829();
		int? cpu = (flag2 ? new int?((int)MathF.Round(bs.o())) : ((int?)null));
		float? num = bs.v();
		int? gpu;
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			gpu = (int)MathF.Round(valueOrDefault);
		}
		else
		{
			gpu = null;
		}
		IA = new DeckStatus(cpu, gpu, flag2 ? new int?((int)MathF.Round(bs.R())) : ((int?)null), o__dup102523(bs.X() ?? bs.B()), kR2.o(), kR2.v(), cC.o__dup101251().v(), XG.o__dup100817(), flag ? new DeckMedia(kj2.Q(), kj2.E(), kj2.R(), kj2.k().R(DateTimeOffset.Now), kj2.k().v().TotalSeconds, kj2.B() && kj2.k().W(), kj2.N()) : null, o__dup102523(bs.B()), o__dup102523(bs.X()), flag3, flag3 ? Math.Max(0.0, cf.Elapsed.TotalSeconds - Ir.v__dup101842()) : 0.0);
		if (kj2.N() != IU)
		{
			IU = kj2.N();
			Id = o__dup102524(UT.QHC);
		}
	}

	private static int? o__dup102523(float? P_0)
	{
		if (P_0.HasValue)
		{
			float valueOrDefault = P_0.GetValueOrDefault();
			return (int)MathF.Round(valueOrDefault);
		}
		return null;
	}

	private static byte[]? o__dup102524(byte[]? P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		try
		{
			using SKData data = SKData.CreateCopy(P_0);
			using SKCodec sKCodec = SKCodec.Create(data);
			if (sKCodec == null)
			{
				return null;
			}
			using SKBitmap sKBitmap = ky.o(sKCodec, 1024);
			if (sKBitmap == null)
			{
				return null;
			}
			using SKImage sKImage = SKImage.FromBitmap(sKBitmap);
			using SKData sKData = sKImage.Encode(SKEncodedImageFormat.Jpeg, 88);
			return sKData?.ToArray();
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException) ? true : false)
		{
			return null;
		}
	}

	private static void B__dup102666(string P_0)
	{
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(240, 240));
		SKCanvas canvas = sKSurface.Canvas;
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true
		};
		using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, 0f), new SKPoint(0f, 160f), new SKColor[3]
		{
			new SKColor(43, 26, 94),
			new SKColor(byte.MaxValue, 94, 98),
			new SKColor(byte.MaxValue, 179, 71)
		}, SKShaderTileMode.Clamp))
		{
			sKPaint.Shader = shader;
			canvas.DrawRect(0f, 0f, 240f, 160f, sKPaint);
		}
		sKPaint.Shader = null;
		sKPaint.Color = new SKColor(byte.MaxValue, 224, 138);
		canvas.DrawCircle(120f, 150f, 34f, sKPaint);
		sKPaint.Color = new SKColor(27, 42, 74);
		canvas.DrawRect(0f, 160f, 240f, 80f, sKPaint);
		sKPaint.Color = new SKColor(byte.MaxValue, 179, 71, 128);
		for (int num = 0; num < 6; num++)
		{
			canvas.DrawRect(90 - num * 6, 168 + num * 11, 60 + num * 12, 3f, sKPaint);
		}
		using SKImage sKImage = sKSurface.Snapshot();
		using SKData sKData = sKImage.Encode(SKEncodedImageFormat.Png, 90);
		File.WriteAllBytes(P_0, sKData.ToArray());
	}

	[SpecialName]
	private IdleFaceKind va__dup102791()
	{
		return global::o.T.o__dup201(cA.vB());
	}

	private Xx M__dup102696(double P_0)
	{
		IdleFaceKind idleFaceKind = va__dup102791();
		return new Xx(idleFaceKind, global::o.T.v__dup206(cA.vX()), (idleFaceKind == IdleFaceKind.Pet) ? Iu.o(P_0) : default(global::o.n));
	}

	private bool N__dup102682(Wf P_0)
	{
		if (!P_0.H() && P_0.Q().o() == IslandMode.Idle && P_0.Q().k() == LiveActivity.None)
		{
			return !cw.k();
		}
		return false;
	}

	private void D__dup102701(double P_0)
	{
		IdleFaceKind idleFaceKind = va__dup102791();
		if (idleFaceKind == IdleFaceKind.Empty || !Ur.Any(N__dup102682))
		{
			IS = null;
			return;
		}
		string text = o__dup102525(idleFaceKind, P_0);
		if (text == IS)
		{
			return;
		}
		IS = text;
		foreach (Wf item in Ur)
		{
			if (N__dup102682(item))
			{
				item.Vc = true;
			}
		}
	}

	private string o__dup102525(IdleFaceKind P_0, double P_1)
	{
		DateTimeOffset now = DateTimeOffset.Now;
		string text = global::o.K.o__dup110(now);
		string text2;
		switch (P_0)
		{
		case IdleFaceKind.Pet:
			text2 = Iu.o(P_1).ToString();
			break;
		case IdleFaceKind.Date:
			text2 = now.Date.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.A());
			break;
		case IdleFaceKind.Weather:
		case IdleFaceKind.TimeWeather:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler3.AppendFormatted(text);
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler3.AppendFormatted(cE.o__dup100438().p());
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler3.AppendFormatted(Math.Round(cE.o__dup100438().R()));
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler3.AppendFormatted(cE.o__dup100438().v(now));
			text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
			break;
		}
		case IdleFaceKind.Battery:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(text);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler2.AppendFormatted(Un.o__dup100335().v());
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler2.AppendFormatted(Un.o__dup100335().Q());
			text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			break;
		}
		case IdleFaceKind.Computer:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(cN.o__dup101274().o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler.AppendFormatted(cN.o__dup101274().B(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
			defaultInterpolatedStringHandler.AppendFormatted(cN.o__dup101274().R(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			break;
		}
		case IdleFaceKind.NextEvent:
			text2 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v() + string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), from y2 in cQ.o__dup101229(now, 2)
				select y2.v() + y2.R().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eu()));
			break;
		default:
			text2 = text;
			break;
		}
		string text3 = text2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
		defaultInterpolatedStringHandler4.AppendFormatted(P_0);
		defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
		defaultInterpolatedStringHandler4.AppendFormatted(cA.vX());
		defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
		defaultInterpolatedStringHandler4.AppendFormatted(cA.Rm() && cg.o__dup102018().Q());
		return text3 + defaultInterpolatedStringHandler4.ToStringAndClear();
	}

	private void o__dup102526(kj P_0, double P_1)
	{
		bool flag = P_0.v() && !P_0.R();
		if (!flag)
		{
			IK = -1.0;
		}
		else if (IK < 0.0)
		{
			IK = P_1;
		}
		bool REl = global::o.T.o__dup205(va__dup102791(), P_0.v(), P_0.R(), flag ? (P_1 - IK) : 0.0);
		o__dup102495((XQ xQ) =>
		{
			xQ.U(REl);
		});
	}

	private uint F__dup102706(double P_0)
	{
		if (IK < 0.0 || va__dup102791() == IdleFaceKind.Empty)
		{
			return uint.MaxValue;
		}
		double num = IK + 2.0 - P_0;
		if (!(num <= 0.0))
		{
			return (uint)Math.Ceiling(num * 1000.0);
		}
		return uint.MaxValue;
	}

	private uint x__dup102711(double P_0)
	{
		if (va__dup102791() == IdleFaceKind.Empty || !Ur.Any(N__dup102682))
		{
			return uint.MaxValue;
		}
		if (va__dup102791() != IdleFaceKind.Pet)
		{
			return 1000u;
		}
		if (Iu.o(P_0).R() != PetAction.Walk)
		{
			return 250u;
		}
		return 125u;
	}

	private void ve__dup102792()
	{
		Iy.o__dup100885(H__dup102741);
		Iy.o__dup100886((WZ P_0) =>
		{
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BR()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zn(), P_0.o(), Wk.o__dup165(P_0.v()), WN.o__dup212(P_0.R())), null, 0f, NoticeGlyph.Media);
		});
		co.o__dup100029((Action<IReadOnlyList<BU>>?)v__dup102597);
		co.o__dup100030((int P_0) =>
		{
			o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZJ(), 12), (P_0 == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zz()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zm(), P_0), null, 0f, NoticeGlyph.Warning);
		});
		Ir.o__dup101833(H__dup102741);
		B__dup102662();
		Ir.o__dup101834((string P_0) =>
		{
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WO()), P_0, null, 0f, NoticeGlyph.Warning);
		});
		Ir.o__dup101832((string P_0, string? error) =>
		{
			if (error != null)
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZG()), error, null, 0f, NoticeGlyph.Warning);
			}
			else
			{
				uE.Enqueue((P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WO()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wk()));
				H__dup102741();
			}
		});
		IV.o__dup101953(H__dup102741);
		Is.o__dup100534((Action<Qb>?)o__dup102530);
		Is.o__dup100537((Action<AgentKind, string, int?>?)o__dup102470);
		Is.o__dup100538((Action<string, string, IReadOnlyDictionary<string, string>, int?>?)o__dup102471);
		Is.QHa = (string P_0) => EP.o__dup592(cA.K(), P_0) != null;
		Is.o__dup100535((Action<Ev>?)o__dup102527);
		Is.o__dup100536((string P_0) =>
		{
			uR.Enqueue(P_0);
			H__dup102741();
		});
		Is.R((string P_0) =>
		{
			uQ.Enqueue(P_0);
			H__dup102741();
		});
		IY.o__dup101241(H__dup102741);
		IY.o__dup101242((string P_0) =>
		{
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BB()), P_0, null, 0f, NoticeGlyph.Chart);
		});
		IL.o__dup100674(H__dup102741);
		IL.o__dup100673((string P_0) =>
		{
			uv.Enqueue(P_0);
			H__dup102741();
		});
		IL.R__dup100697((string P_0) =>
		{
			uk.Enqueue(P_0);
			H__dup102741();
		});
		co.o__dup100028(() =>
		{
			uZ = co.QHU.ToArray();
		});
		C__dup102690();
	}

	private void o__dup102527(Ev P_0)
	{
		lock (uB)
		{
			uX = uX.o__dup403(P_0, DateTimeOffset.Now);
		}
		if (P_0.X() && !P_0.Z())
		{
			BQ bQ = new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wo()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_0.R(), P_0.Q() + ((P_0.E().Length > 0) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C() + P_0.E()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), null, NoticeGlyph.None, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			hQ.o(bQ);
			o__dup102490(bQ, null);
			o__dup102501(HudKind.Notification, 5f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		H__dup102741();
	}

	private void p__dup102716(double P_0)
	{
		vh__dup102802();
		e__dup102731(P_0);
		E__dup102641(P_0);
		bool flag = o__dup102532(CardPanel.Call);
		if (cM.o__dup101269() && (!flag || P_0 >= cD))
		{
			cM.R__dup101271();
		}
		if (flag && (cC.l() > 0.003f || Ui.E() > 0.003f))
		{
			hf = true;
		}
		bool flag2 = h__dup102747();
		if (uO.o() != DevicePickerKind.None && !o__dup102532(uH))
		{
			uO = Xd.vcd;
		}
		if (P_0 >= uI)
		{
			uI = P_0 + 60.0;
			cv.g();
		}
		if ((flag || (flag2 && global::o.s.o(vw__dup102794()))) && P_0 >= ut)
		{
			ut = P_0 + 5.0;
			vf__dup102795();
		}
		if (flag2)
		{
			Wf wf = Ur.FirstOrDefault(E__dup102642);
			if (wf != null && wf != uc)
			{
				uc = wf;
				UJ.o__dup101943(ZV.v__dup100971(wf.k()));
			}
		}
		if (flag2 && P_0 >= uU)
		{
			uU = P_0 + 3.0;
			UJ.W();
		}
		if (P_0 >= uw && (h__dup102747() || uw == 0.0))
		{
			uw = P_0 + 1.0;
			bool flag3 = Bo.v__dup100805();
			bool flag4 = flag3 && Bo.R__dup100807();
			bool flag5 = ku.v();
			bool flag6 = flag5 && ku.R();
			string text = BM.o__dup100521() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			if (text != ug)
			{
				H__dup102741();
			}
			ug = text;
			if (flag3 != uF || flag4 != uD || flag5 != up || flag6 != ux)
			{
				H__dup102741();
			}
			uF = flag3;
			uD = flag4;
			up = flag5;
			ux = flag6;
		}
		if (P_0 >= uC)
		{
			uC = P_0 + 1.0;
			lock (uB)
			{
				uX = uX.o__dup405(DateTimeOffset.Now);
			}
		}
		bool REC = uX.v__dup407() > 0;
		o__dup102495((XQ xQ) =>
		{
			xQ.A(REC);
		});
		string result;
		while (uv.TryDequeue(out result))
		{
			uW.Add(result);
			co.o__dup100033(new _003C_003Ez__ReadOnlySingleElementList<string>(result));
			uW.Remove(result);
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wv()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WR(), Path.GetFileName(result)), null, 0f, NoticeGlyph.Phone);
		}
		(string, string, string) result2;
		while (uE.TryDequeue(out result2))
		{
			o__dup102529(result2.Item1, result2.Item2, result2.Item3);
		}
		while (true)
		{
			if (!uQ.TryDequeue(out string REM))
			{
				break;
			}
			BJ bJ = hW.o__dup101847().FirstOrDefault((Bm bm) => bm.v().v().Equals(REM, StringComparison.OrdinalIgnoreCase) || bm.v().Q().Equals(REM, StringComparison.OrdinalIgnoreCase))?.v() ?? ((Uri.TryCreate(REM, UriKind.Absolute, out Uri result3) && (result3.Scheme == Uri.UriSchemeHttp || result3.Scheme == Uri.UriSchemeHttps)) ? new BJ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WQ() + REM, result3.Host, REM, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) : null);
			if ((object)bJ != null)
			{
				hE.o(bJ, A__dup102735().d(), A__dup102735().X());
			}
		}
		string result4;
		while (uR.TryDequeue(out result4))
		{
			uW.Add(result4);
			co.o__dup100033(new _003C_003Ez__ReadOnlySingleElementList<string>(result4));
			uW.Remove(result4);
			if (!kb.o__dup100037(result4) || !cA.Ri())
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WE()), Path.GetFileName(result4), null, 0f, NoticeGlyph.Files);
			}
		}
		string result5;
		while (uk.TryDequeue(out result5))
		{
			if (cv.R__dup100639(result5))
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wv()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WW(), (result5.Length > 60) ? (result5.Substring(0, 60) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E()) : result5), null, 0f, NoticeGlyph.Phone);
			}
		}
		w__dup102821(P_0);
		vF__dup102787();
	}

	private void o__dup102528(string P_0, string P_1, Action? onClick = null, float P_3 = 0f, NoticeGlyph P_4 = NoticeGlyph.None)
	{
		BQ bQ = new BQ(0u, P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_0, P_1, null, P_4, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		hQ.o(bQ, onClick);
		o__dup102490(bQ, onClick);
		o__dup102501(HudKind.Notification, (P_3 > 0f) ? P_3 : Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	private void o__dup102529(string P_0, string P_1, string P_2)
	{
		if (cA.vD())
		{
			uW.Add(P_0);
			co.o__dup100033(new _003C_003Ez__ReadOnlySingleElementList<string>(P_0));
			uW.Remove(P_0);
		}
		if (P_2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wk() && v__dup102586(A__dup102735()))
		{
			return;
		}
		bool REF = P_2 != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wk() && Im;
		if (REF)
		{
			Im = false;
		}
		Task.Run(async () =>
		{
			string text = await kb.Q(P_0);
			string text2 = (REF ? vu__dup102804() : ((text.Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrs(), text, P_2) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrV(), P_2)));
			o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrY(), Zm.v__dup100570(P_1)), text2, () =>
			{
				X__dup102672(P_0);
			}, Uy.l() + 4f, NoticeGlyph.Camera);
		});
	}

	private static void X__dup102672(string P_0)
	{
		try
		{
			Process.Start(new ProcessStartInfo(P_0)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WB() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
	}

	private void R__dup102620(WI P_0, WI? previous)
	{
		if ((object)previous == null || P_0.Rg() != previous.Rg() || P_0.Re() != previous.Re() || P_0.Ra() != previous.Ra() || P_0.QdJ != previous.QdJ)
		{
			if (P_0.Re())
			{
				IV.o__dup101955(P_0.Rg(), () =>
				{
					BB bB = BB.X();
					return (!bB.v() || !bB.R()) ? (Port: P_0.Ra(), Password: P_0.QdJ) : (Port: bB.Q(), Password: bB.E() ? bB.W() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				});
			}
			else
			{
				IV.o__dup101954(P_0.Rg(), P_0.Ra(), P_0.QdJ);
			}
		}
		if ((object)previous != null && P_0.RA() != previous.RA() && P_0.u())
		{
			Task.Run(() =>
			{
				WG.o__dup100044(P_0.RA());
			});
		}
		if ((object)previous == null)
		{
			Task.Run(() =>
			{
				if (P_0.u())
				{
					WG.o__dup100044(P_0.RA());
				}
				WG.R__dup100049();
			});
		}
		Is.o__dup100539(P_0.Rf());
		Is.v__dup100559(P_0.u());
		if (P_0.Rf() || P_0.u())
		{
			Is.o__dup100540(P_0.RA());
		}
		else
		{
			Is.E();
		}
		IY.o__dup101245(P_0.Rb());
		o__dup102481(P_0, previous);
		if ((object)previous == null || !P_0.Rr().SequenceEqual(previous.Rr()))
		{
			IT.o__dup102011(P_0.Rr());
		}
		if ((object)previous == null || !P_0.Rh().SequenceEqual(previous.Rh()))
		{
			hW.o__dup101849(P_0.Rh());
			o__dup102531(P_0.Rh());
		}
		if (!(from p2 in P_0.RS()
			select p2.v()).SequenceEqual(from p2 in hu.o__dup429()
			select p2.v()))
		{
			hu.o__dup431(P_0.RS());
			s__dup102756();
		}
		if ((object)previous == null || P_0.RT() != previous.RT())
		{
			Iy.o__dup100888(P_0.RT().Split(new char[3] { '\n', '\r', ';' }, StringSplitOptions.RemoveEmptyEntries));
		}
		o__dup102495((XQ xQ) =>
		{
			xQ.V(global::o.G.v(P_0.Rb()).Symbols.Length > 0);
		});
	}

	private void g__dup102721(double P_0)
	{
		if (!ct.o())
		{
			uN = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		else if (cA.Rp() && P_0 >= ul)
		{
			ul = P_0 + 15.0;
			DateTimeOffset now = DateTimeOffset.Now;
			global::o.y y2 = Wl.o(cQ.o__dup101229(now.AddHours(-12.0), 10), now);
			uN = (((object)y2 == null) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : Wl.o(y2.Q() - now));
		}
	}

	private void o__dup102530(Qb P_0)
	{
		BQ bQ = new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wo()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_0.v(), P_0.R(), null, NoticeGlyph.Script, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		hQ.o(bQ);
		o__dup102490(bQ, null);
		o__dup102501(HudKind.Notification, P_0.Q(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	private void o__dup102531(IReadOnlyList<WU> P_0)
	{
		foreach (WU item in P_0)
		{
			int REw = hW.o__dup101850(item);
			if (REw >= 48 || !ud.Add(item.R()))
			{
				continue;
			}
			string REt = item.R();
			string REf = item.Q();
			Task.Run(async () =>
			{
				string REd = await Bu.o__dup101142(REt, REw);
				if (REd != null)
				{
					o__dup102487(() =>
					{
						cH.Enqueue((WI wI2) =>
						{
							WI wI = wI2.Qa();
							List<WU> list = new List<WU>();
							list.AddRange(wI2.Rh().Select((WU wU) =>
							{
								if (wU.R() == REt)
								{
									WU wU2 = wU.E();
									wU2.R(REd);
									return wU2;
								}
								return wU;
							}));
							wI.o__dup100318(new _003C_003Ez__ReadOnlyList<WU>(list));
							return wI;
						});
						H__dup102741();
						if (REf.Length > 0 && REf.StartsWith(Bu.o__dup101141(), StringComparison.OrdinalIgnoreCase))
						{
							try
							{
								File.Delete(REf);
							}
							catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
							{
								WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcN() + ex.Message);
							}
						}
					});
				}
			});
		}
	}

	private XA a__dup102726(double P_0)
	{
		bool flag = ((uL.Length > 0) ? (uL == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY()) : cC.o__dup101251().v());
		XA xA = new XA(ct.o(), ct.o(P_0), flag, uN, (uL.Length > 0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : cC.o__dup101251().Q(), 0f, 0f, cM.o__dup101269(), cg.o__dup102018().v() && !ua, cg.o__dup102018().R());
		XA result;
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qr())
		{
			result = xA;
			result.o(0.18f + 0.16f * MathF.Sin((float)P_0 * 3.1f));
			result.v(0.25f + 0.2f * MathF.Sin((float)P_0 * 2.3f));
			return result;
		}
		if (!o__dup102532(CardPanel.Call))
		{
			return xA;
		}
		result = xA;
		result.o(cC.l());
		result.v(Ui.E());
		return result;
	}

	private static IReadOnlyList<global::o.y> vt__dup102793()
	{
		DateTimeOffset dateTimeOffset = DateTimeOffset.Now.AddMinutes(12.0);
		return new _003C_003Ez__ReadOnlySingleElementList<global::o.y>(new global::o.y(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WX(), dateTimeOffset, dateTimeOffset.AddMinutes(30.0), false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WZ()));
	}

	private bool o__dup102532(CardPanel P_0)
	{
		return Ur.Any((Wf wf) => !wf.H() && wf.Q().o() == IslandMode.Expanded && wf.Q().B() == P_0);
	}

	private IReadOnlyList<ControlTile> vw__dup102794()
	{
		return global::o.s.o(UG.o() && !uh, Uz.o() && !uh, uF, up, Un.o__dup100335().o() && !uh);
	}

	private void vf__dup102795()
	{
		if (Interlocked.CompareExchange(ref uV, 1, 0) != 0)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				IReadOnlyList<ko> REh = kv.o__dup101907();
				IReadOnlyList<ko> REI = kv.v__dup101910();
				o__dup102487(() =>
				{
					o__dup102533(REh, REI);
				});
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZP() + ex.Message);
			}
			finally
			{
				Volatile.Write(ref uV, 0);
			}
		});
	}

	private void o__dup102533(IReadOnlyList<ko> P_0, IReadOnlyList<ko> P_1)
	{
		uS = P_0;
		uK = P_1;
		ue = P_0.FirstOrDefault((ko ko2) => ko2.Q())?.R() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		uu = P_1.FirstOrDefault((ko ko2) => ko2.Q())?.R() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		if (uO.o() != DevicePickerKind.None)
		{
			Xd xd = uO;
			xd.o((uO.o() == DevicePickerKind.Output) ? P_0 : P_1);
			uO = xd;
		}
		hf = true;
	}

	private void o__dup102534(DevicePickerKind P_0)
	{
		if (uO.o() == P_0)
		{
			uO = Xd.vcd;
			H__dup102741();
		}
		else
		{
			uO = new Xd(P_0, (P_0 == DevicePickerKind.Output) ? uS : uK);
			vf__dup102795();
			H__dup102741();
		}
	}

	private void B__dup102667(int P_0)
	{
		Xd REV = uO;
		uO = Xd.vcd;
		if (P_0 < 0 || P_0 >= REV.v().Count)
		{
			H__dup102741();
			return;
		}
		ko RES = REV.v()[P_0];
		if (REV.o() == DevicePickerKind.Output)
		{
			ue = RES.R();
		}
		else
		{
			uu = RES.R();
		}
		H__dup102741();
		Task.Run(() =>
		{
			bool REs = kv.o__dup101909(RES.v());
			o__dup102487(() =>
			{
				if (!REs)
				{
					o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WN()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcl(), RES.R()), null, 0f, NoticeGlyph.Warning);
				}
				else if (REV.o() == DevicePickerKind.Input)
				{
					hl = true;
				}
				ut = 0.0;
			});
		});
	}

	private void vA__dup102796()
	{
		string text = kv.R__dup101912();
		if (text != null)
		{
			ue = text;
			H__dup102741();
			return;
		}
		BQ bQ = new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WN()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wl()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WC()), null, NoticeGlyph.Audio, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		hQ.o(bQ);
		o__dup102490(bQ, null);
		o__dup102501(HudKind.Notification, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	private void vd__dup102797()
	{
		string text = BM.v__dup100524();
		BQ bQ = new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RP()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), text ?? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WM()), (text == null) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WF()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WD()), null, NoticeGlyph.Power, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		hQ.o(bQ);
		o__dup102490(bQ, null);
		o__dup102501(HudKind.Notification, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	private string vO__dup102798()
	{
		if (!cA.Rj())
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		int num = Un.o__dup100335().E();
		if (num < 0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		int num2 = Math.Max(1, (int)Math.Round((double)num / 60.0));
		if (num2 < 60)
		{
			return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wx(), num2);
		}
		int num3 = num2 / 60;
		int num4 = num2 % 60;
		if (num4 != 0)
		{
			return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wp(), num3, num4);
		}
		return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wg(), num3);
	}

	private void e__dup102731(double P_0)
	{
		if (!cA.Rq() || P_0 < uo)
		{
			return;
		}
		uo = P_0 + 2.0;
		string text = A__dup102735().W().E();
		if (!WQ.o(text))
		{
			IP = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		else
		{
			if (text == IP || !Bo.R__dup100807())
			{
				return;
			}
			IP = text;
			string text2 = WQ.v(text);
			BQ bQ = new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wa()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.We()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wt(), text2), null, NoticeGlyph.Colour, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			Action action = () =>
			{
				bool? flag = Bo.Q();
				if (flag.HasValue)
				{
					bool valueOrDefault = flag == true;
					uD = valueOrDefault;
					H__dup102741();
				}
			};
			hQ.o(bQ, action);
			o__dup102490(bQ, action);
			o__dup102501(HudKind.Notification, 10f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
	}

	private void vH__dup102799()
	{
		global::v.vv? vv2 = kA.o();
		if (!vv2.HasValue)
		{
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wa()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ww()), null, 0f, NoticeGlyph.Colour);
			return;
		}
		global::v.vv vv3 = (IG = vv2.GetValueOrDefault());
		cv.R__dup100639(vv3.Q());
		o__dup102501(HudKind.Color, Uy.l() + 1f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	private void v__dup102597(IReadOnlyList<BU> P_0)
	{
		if (!cA.Ri() || P_0.Count > 1)
		{
			return;
		}
		BU REy = P_0.FirstOrDefault((BU bU) => !bU.E() && kb.o__dup100037(bU.v()) && !uW.Contains(bU.v()));
		if ((object)REy == null)
		{
			return;
		}
		Task.Run(async () =>
		{
			string text = await kb.Q(REy.v());
			if (text.Length > 0)
			{
				o__dup102528(REy.R(), text, null, 0f, NoticeGlyph.Media);
			}
		});
	}

	[SpecialName]
	private bool vU__dup102800()
	{
		if (XH.R(cA.p()))
		{
			return !IV.o__dup101952().k();
		}
		return false;
	}

	[SpecialName]
	private double vc__dup102801()
	{
		string text = cA.d();
		int num;
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wf())
		{
			num = 45;
		}
		else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WA())
		{
			num = 12;
		}
		else
		{
			num = (a__dup102725() ? 15 : 30);
		}
		return num;
	}

	private void vh__dup102802()
	{
		bool flag = vU__dup102800();
		bool flag2 = flag && uY && cf.Elapsed.TotalSeconds > 8.0;
		foreach (Wf item in Ur)
		{
			item.o__dup100123(flag, vc__dup102801(), flag2);
		}
		Xr.vun = flag2;
		(bool, double, bool) tuple = (flag, vc__dup102801(), flag2);
		(bool, double, bool) tuple2 = tuple;
		(bool, double, bool) tuple3 = us;
		if (tuple2.Item1 != tuple3.Item1 || tuple2.Item2 != tuple3.Item2 || tuple2.Item3 != tuple3.Item3)
		{
			us = tuple;
			Sf?.o__dup101022(tuple.Item1, tuple.Item2);
			hE.o(tuple.Item1, tuple.Item2);
		}
		bool flag3 = uY && cf.Elapsed.TotalSeconds > 10.0;
		if (Xn.o(cA.E()))
		{
			Nl.o__dup100519(Zo.Z);
			KR?.F();
		}
		Qh input = new Qh(cA.E(), flag && !flag3, Volatile.Read(in Iq) > 0, Ir.o__dup101829(), Ur.Any((Wf P_0) => !P_0.H() && (P_0.Q().o() == IslandMode.Expanded || P_0.Q().T() > 0.01f)), Ur.All((Wf P_0) => P_0.H() || (P_0.Q().o() != IslandMode.Expanded && !P_0.Q().G())), cf.Elapsed.TotalSeconds);
		Ib = global::Q.Qu.o(Ib, in input);
		Ij = input;
		bool flag4 = global::Q.Qu.v(Ib, in input);
		if (flag4 != Ii)
		{
			Ii = flag4;
			foreach (Wf item2 in Ur)
			{
				item2.X(flag4);
			}
		}
		CaptureKind? captureKind = In;
		if (captureKind.HasValue)
		{
			CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
			if (global::Q.Qu.o(Ib, in input, IJ))
			{
				In = null;
				o__dup102536(valueOrDefault, input);
			}
		}
	}

	private void vI__dup102803()
	{
		o__dup102535(CaptureKind.Screenshot);
	}

	private void o__dup102535(CaptureKind P_0)
	{
		if (Interlocked.CompareExchange(ref Iq, 1, 0) != 0)
		{
			return;
		}
		foreach (Wf item in Ur)
		{
			item.S();
		}
		In = P_0;
		IJ = cf.Elapsed.TotalSeconds;
		vh__dup102802();
		H__dup102741();
		Task.Delay(TimeSpan.FromSeconds(1.55)).ContinueWith(delegate
		{
			H__dup102741();
		}, TaskScheduler.Default);
	}

	private void o__dup102536(CaptureKind P_0, Qh P_1)
	{
		bool flag = global::Q.Qu.v(P_1.o(), P_1.v(), Iz);
		Iz |= flag;
		Im = flag;
		Task.Run(async () =>
		{
			await Task.Delay(150);
			try
			{
				if (P_0 == CaptureKind.Snip)
				{
					Bf.o();
					BK.o__dup100597((string item2) =>
					{
						uE.Enqueue((item2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcC()));
						H__dup102741();
					});
				}
				else
				{
					string item = Bf.o(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wJ()));
					uE.Enqueue((item, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.js()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcC()));
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrL() + ex.Message);
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vry()), ex.Message, null, 0f, NoticeGlyph.Warning);
			}
			finally
			{
				Interlocked.Exchange(ref Iq, 0);
				H__dup102741();
			}
		});
	}

	[SpecialName]
	private static string vu__dup102804()
	{
		return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wd());
	}

	private void vS__dup102805()
	{
		if (Ir.o__dup101829())
		{
			Ir.k();
			return;
		}
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW());
		if (!Ir.o__dup101836(text, out string text2))
		{
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WO()), text2, null, 0f, NoticeGlyph.Warning);
		}
		vh__dup102802();
		if (Ir.o__dup101829() && global::Q.Qu.v(Ij.o(), Ij.v(), Iz))
		{
			Iz = true;
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WO()), vu__dup102804(), null, 0f, NoticeGlyph.Warning);
		}
	}

	private void X__dup102673(int P_0)
	{
		kr kr2 = ((P_0 < IT.o__dup102009().Count) ? IT.o__dup102009()[P_0] : kr.vQo);
		if (kr2.E())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WH());
			defaultInterpolatedStringHandler.AppendFormatted(P_0 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WU());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (!kT.o__dup102012(kr2))
		{
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wc()), kr2.R(), null, 0f, NoticeGlyph.Warning);
		}
	}

	private void Z__dup102678(int P_0)
	{
		kr kr2 = ((P_0 < IT.o__dup102009().Count) ? IT.o__dup102009()[P_0] : kr.vQo);
		if (!kr2.E())
		{
			foreach (Wf item in Ur)
			{
				item.S();
			}
			if (!kT.o__dup102012(kr2))
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wc()), kr2.R(), null, 0f, NoticeGlyph.Warning);
			}
			return;
		}
		foreach (Wf item2 in Ur)
		{
			item2.S();
		}
		ZG.o__dup102093(cA, Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wh(), P_0 + 1), (string text) =>
		{
			cH.Enqueue((WI wI) =>
			{
				string[] array = new string[6];
				for (int num = 0; num < array.Length; num++)
				{
					array[num] = ((num < wI.Rr().Count) ? wI.Rr()[num] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
				array[P_0] = text;
				WI wI2 = wI.Qa();
				wI2.k(array);
				return wI2;
			});
			H__dup102741();
		});
	}

	private void vK__dup102806()
	{
		hE.t();
		hW.Dispose();
		cM.Dispose();
		Ir.Dispose();
		IT.Dispose();
		Ul.Dispose();
		Iy.Dispose();
		IV.Dispose();
		Is.Dispose();
		IY.Dispose();
		IL.Dispose();
		F__dup102705();
		Sf?.Dispose();
	}

	private void t__dup102807(double P_0)
	{
		if (P_0 < un)
		{
			return;
		}
		un = P_0 + 0.1;
		EW eW = new EW(N__dup102683(20), N__dup102683(144), N__dup102683(145));
		Ek? ek = EB.o(uj, eW);
		uj = eW;
		if (ek.HasValue)
		{
			Ek valueOrDefault = ek.GetValueOrDefault();
			if (cA.N() && !vZ__dup102781())
			{
				uJ = valueOrDefault;
				o__dup102501(HudKind.LockKey, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}
	}

	private static bool N__dup102683(int P_0)
	{
		return (ZV.R__dup100975(P_0) & 1) != 0;
	}

	private void vV__dup102808()
	{
		int sC = SC;
		if (sC >= 0)
		{
			SC = -1;
			o__dup102495((XQ P_0) =>
			{
				P_0.A(uX.v__dup407() > 0);
			});
			A__dup102735().Q().k((CardPanel)sC);
			string text = QdV;
			if ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WI() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wu()) ? true : false)
			{
				ua = true;
			}
			if (QdV != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rc())
			{
				A__dup102735().o__dup100135(true, cf.Elapsed.TotalSeconds);
			}
			hf = true;
		}
	}

	private void vs__dup102809()
	{
		bool flag = !Sy.k();
		List<Zd> list = new List<Zd>();
		list.Add(new Zd(13, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WS()), false, flag));
		List<Zd> list2 = list;
		string text;
		if (cw.k())
		{
			text = (cw.v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ws()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WV()));
		}
		else
		{
			text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WK());
		}
		list2.Add(new Zd(6, text, false, flag));
		list.Add(new Zd(10, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WY()), false, flag));
		string text2 = BM.o__dup100521();
		list.Add(new Zd(11, (text2 != null) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WL(), Zm.v__dup100570(text2)) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WM()), false, flag));
		List<Zd> list3 = list;
		string text3;
		if (IV.o__dup101952().o())
		{
			text3 = (IV.o__dup101952().v() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wq()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WT()));
		}
		else
		{
			text3 = (cA.Rg() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wr()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wy()));
		}
		list3.Add(new Zd(12, text3, false, flag));
		list.Add(Zd.vrD);
		list.Add(new Zd(1, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wi()), Zt.W()));
		list.Add(new Zd(2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wb()), cA.R__dup100298()));
		list.Add(new Zd(3, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wj()), cA.Q()));
		list.Add(new Zd(5, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wn()), cA.RQ()));
		list.Add(new Zd(4, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WJ()), cA.W()));
		list.Add(Zd.vrD);
		list.Add(new Zd(14, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wm())));
		list.Add(new Zd(15, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wz()), false, flag));
		list.Add(new Zd(16, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WG())));
		list.Add(new Zd(8, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WP())));
		list.Add(new Zd(9, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ko())));
		List<Zd> list4 = list;
		if (!Sy.R())
		{
			list4.Insert(list4.FindIndex((Zd P_0) => P_0.v() == 16), new Zd(17, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kv())));
		}
		switch (ZO.o(A__dup102735().o__dup100114().o(), list4))
		{
		case 17:
			Ro__dup102826();
			break;
		case 16:
			ZG.R__dup102262(cA);
			break;
		case 13:
			Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			break;
		case 6:
			Y__dup102757();
			break;
		case 10:
			vA__dup102796();
			break;
		case 11:
			vd__dup102797();
			break;
		case 12:
			if (IV.o__dup101952().o())
			{
				IV.R__dup101965();
			}
			else
			{
				v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kQ());
			}
			break;
		case 1:
			Zt.v(!Zt.W());
			break;
		case 2:
		{
			WI wI4 = cA.Qa();
			wI4.o__dup100304(!cA.R__dup100298());
			Q__dup102635(wI4);
			break;
		}
		case 3:
		{
			WI wI3 = cA.Qa();
			wI3.v__dup100293(!cA.Q());
			Q__dup102635(wI3);
			break;
		}
		case 5:
		{
			WI wI2 = cA.Qa();
			wI2.Y(!cA.RQ());
			Q__dup102635(wI2);
			break;
		}
		case 4:
		{
			WI wI = cA.Qa();
			wI.Q(!cA.W());
			Q__dup102635(wI);
			break;
		}
		case 14:
			G__dup102770();
			break;
		case 15:
			P__dup102771();
			break;
		case 8:
			b__dup102764();
			break;
		case 9:
			hA = false;
			break;
		}
		hf = true;
	}

	private void Q__dup102635(WI P_0)
	{
		WI previous = cA;
		cA = P_0;
		J__dup102767();
		v__dup102595(P_0, previous);
	}

	private void vY__dup102810()
	{
		if (QdV == null)
		{
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kE())
		{
			cu = new kW(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kk(), 82, true);
			o__dup102490(new BQ(0u, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kX(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kZ(), null, NoticeGlyph.Message, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), null);
			(HudKind Kind, float Seconds)[] RWW = new (HudKind, float)[4]
			{
				(HudKind.Volume, 1.6f),
				(HudKind.Charging, 2.2f),
				(HudKind.DeviceConnected, 2.2f),
				(HudKind.Notification, 3f)
			};
			int RWE = 0;
			Timer RWk = null;
			RWk = new Timer(delegate
			{
				if (RWE < RWW.Length)
				{
					var (hudKind2, num4) = RWW[RWE++];
					o__dup102501(hudKind2, num4, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					RWk?.Change((int)(num4 * 1000f) + 900, -1);
				}
			}, null, 8000, -1);
			lock (cY)
			{
				cY.Add(RWk);
				return;
			}
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kN())
		{
			string environmentVariable = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kl());
			if (environmentVariable != null && environmentVariable.Length > 0)
			{
				ZG.QUK = (environmentVariable, environmentVariable);
			}
			o__dup102502(1500, b__dup102764);
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kC())
		{
			o__dup102502(1500, () =>
			{
				o__dup102487(P__dup102771);
			});
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kM())
		{
			o__dup102502(1500, () =>
			{
				Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcM());
			});
			return;
		}
		string text = QdV;
		if ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kD() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kF()) ? true : false)
		{
			o__dup102486(QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kD());
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kx())
		{
			o__dup102486(true);
			ZG.QUK = (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kp());
			o__dup102502(3000, b__dup102764);
			return;
		}
		if (QdV.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kg(), StringComparison.Ordinal))
		{
			string[] array = QdV.Split('@');
			if (array.Length == 3)
			{
				ZG.QUK = (array[1], array[2].Replace('_', ' '));
			}
			o__dup102502(1500, b__dup102764);
			return;
		}
		text = QdV;
		bool flag;
		char c2;
		if (text != null)
		{
			switch (text.Length)
			{
			case 5:
				switch (text[2])
				{
				case 'e':
					break;
				case 'm':
					goto IL_0562;
				case 'o':
					goto IL_057a;
				case 'l':
					goto IL_0592;
				default:
					goto end_IL_0437;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ka()))
				{
					break;
				}
				goto IL_0695;
			case 7:
				c2 = text[0];
				if (c2 != 'd')
				{
					if (c2 != 'w' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kt()))
					{
						break;
					}
				}
				else if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qr()))
				{
					break;
				}
				goto IL_0695;
			case 6:
				c2 = text[0];
				if (c2 != 'a')
				{
					if (c2 != 'c' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WI()))
					{
						break;
					}
				}
				else if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.W()))
				{
					break;
				}
				goto IL_0695;
			case 8:
				c2 = text[0];
				if (c2 != 'c')
				{
					if (c2 != 'l' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kf()))
					{
						break;
					}
				}
				else if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kw()))
				{
					break;
				}
				goto IL_0695;
			case 9:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QJ()))
				{
					break;
				}
				goto IL_0695;
			case 4:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wu()))
				{
					break;
				}
				goto IL_0695;
			case 13:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kA()))
				{
					break;
				}
				goto IL_0695;
			case 3:
				{
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kd()))
					{
						break;
					}
					goto IL_0695;
				}
				IL_0695:
				flag = true;
				goto IL_06ac;
				IL_057a:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn()))
				{
					break;
				}
				goto IL_0695;
				IL_0562:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rc()))
				{
					break;
				}
				goto IL_0695;
				IL_0592:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ke()))
				{
					break;
				}
				goto IL_0695;
				end_IL_0437:
				break;
			}
		}
		flag = false;
		goto IL_06ac;
		IL_166e:
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BI()))
		{
			goto IL_1748;
		}
		HudKind hudKind = HudKind.Brightness;
		goto IL_1751;
		IL_163e:
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bc()))
		{
			goto IL_1748;
		}
		hudKind = HudKind.Charging;
		goto IL_1751;
		IL_16ce:
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BV()))
		{
			goto IL_1748;
		}
		hudKind = HudKind.Welcome;
		goto IL_1751;
		IL_16b6:
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BK()))
		{
			goto IL_1748;
		}
		hudKind = HudKind.Notification;
		goto IL_1751;
		IL_11f0:
		c2 = text[0];
		CardPanel cardPanel;
		if (c2 != 'c')
		{
			if (c2 != 'l' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kf()))
			{
				goto IL_13cf;
			}
			cardPanel = CardPanel.Launcher;
		}
		else
		{
			if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kw()))
			{
				goto IL_13cf;
			}
			cardPanel = CardPanel.Controls;
		}
		goto IL_13d8;
		IL_123b:
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn()))
		{
			goto IL_13cf;
		}
		cardPanel = CardPanel.Shelf;
		goto IL_13d8;
		IL_1656:
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bh()))
		{
			goto IL_1748;
		}
		hudKind = HudKind.Unplugged;
		goto IL_1751;
		IL_13d8:
		CardPanel RWN = cardPanel;
		int num = ((int.TryParse(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kH()), out var result) && result > 0) ? result : 2000);
		o__dup102502(num, () =>
		{
			SC = (int)RWN;
			H__dup102741();
		});
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn())
		{
			o__dup102502(2800, () =>
			{
				o__dup102487(() =>
				{
					o__dup102537(A__dup102735(), false, cf.Elapsed.TotalSeconds);
				});
			});
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn() && Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BA()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP())
		{
			o__dup102502(4300, () =>
			{
				vT__dup102814().N();
			});
		}
		return;
		IL_06ac:
		if (flag)
		{
			string[] RWZ = new string[2]
			{
				Environment.GetFolderPath(Environment.SpecialFolder.Personal),
				Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
			};
			if (Enum.TryParse<CardPanel>(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kO()), ignoreCase: true, out var RWX))
			{
				int num2 = ((int.TryParse(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kH()), out var result2) && result2 > 0) ? result2 : 2000) + 2500;
				o__dup102502(num2, () =>
				{
					o__dup102487(() =>
					{
						o__dup102495((XQ P_0) =>
						{
							P_0.k(RWX);
						});
					});
				});
			}
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kt() && Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kU()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP())
			{
				o__dup102502(4500, () =>
				{
					o__dup102487(() =>
					{
						o__dup102495((XQ P_0) =>
						{
							P_0.k(CardPanel.Clipboard);
						});
					});
				});
				o__dup102502(6500, () =>
				{
					o__dup102487(() =>
					{
						o__dup102495((XQ P_0) =>
						{
							P_0.k(CardPanel.Widgets);
						});
					});
				});
			}
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kt())
			{
				string environmentVariable2 = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kc());
				if (environmentVariable2 != null && environmentVariable2.Length > 0)
				{
					IReadOnlyList<global::v.vF> readOnlyList = ((cA.vm().Count > 0) ? cA.vm() : global::v.vx.v__dup687(global::v.vx.o__dup683(global::v.vx.o__dup683(global::v.vx.o__dup683(Array.Empty<global::v.vF>(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kh()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kI()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ku()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
					WI wI = cA.Qa();
					wI.Qdj = environmentVariable2.Split(',');
					wI.o__dup100314(readOnlyList);
					cA = wI;
					K__dup102754();
				}
			}
			string[] array2 = RWZ;
			foreach (string item in array2)
			{
				uW.Add(item);
			}
			co.o__dup100033(RWZ);
			o__dup102502(400, () =>
			{
				string[] array4 = RWZ;
				foreach (string item2 in array4)
				{
					uW.Remove(item2);
				}
			});
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ka())
			{
				string RWD = Path.Combine(Path.GetTempPath(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kS());
				Directory.CreateDirectory(RWD);
				string text2 = Path.Combine(RWD, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kK());
				if (!File.Exists(text2))
				{
					B__dup102666(text2);
				}
				string[] source = new string[5]
				{
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kV(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ks(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kY(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kL(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ky()
				};
				List<string> RWF = source.Select((string P_0) => Path.Combine(RWD, P_0)).ToList();
				foreach (string item3 in RWF)
				{
					if (!File.Exists(item3))
					{
						File.WriteAllText(item3, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					}
				}
				RWF.Insert(0, text2);
				foreach (string item4 in RWF)
				{
					uW.Add(item4);
				}
				co.o__dup100033(RWF);
				o__dup102502(400, () =>
				{
					foreach (string item5 in RWF)
					{
						uW.Remove(item5);
					}
				});
			}
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn())
			{
				string text3 = Path.Combine(Path.GetTempPath(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kr());
				File.WriteAllText(text3, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kT());
				co.o__dup100033(new _003C_003Ez__ReadOnlySingleElementList<string>(text3));
			}
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QJ())
			{
				cv.o__dup100633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ki(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kJ());
				string text4 = Path.Combine(Path.GetTempPath(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.km());
				if (!File.Exists(text4))
				{
					B__dup102666(text4);
				}
				cv.o__dup100634(text4, 240, 240);
				string text5 = Path.Combine(Path.GetTempPath(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kz());
				Directory.CreateDirectory(text5);
				string text6 = Path.Combine(text5, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kG());
				string text7 = Path.Combine(text5, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kP());
				array2 = new string[2] { text6, text7 };
				foreach (string path in array2)
				{
					if (!File.Exists(path))
					{
						File.WriteAllText(path, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					}
				}
				cv.v(text6);
				cv.v(text4, text6, text7);
				if (Enum.TryParse<ClipFilter>(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bo()), ignoreCase: true, out var result3))
				{
					cz = result3;
				}
			}
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kA())
			{
				Qi qi = Qi.o(new _003C_003Ez__ReadOnlyArray<string>(new string[3]
				{
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kX(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kZ(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bv()
				}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kB());
				hQ.o(new BQ(0u, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), qi.v(), qi.Q(), null, NoticeGlyph.Message, qi.R(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				hQ.o(new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BR()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BR()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BQ(), null, NoticeGlyph.Media, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				hQ.o(new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wo()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BW(), null, NoticeGlyph.Script, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				hQ.o(new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wv()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wv()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bk(), null, NoticeGlyph.Phone, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				hQ.o(new BQ(0u, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BB()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BB()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BX(), null, NoticeGlyph.Chart, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
			}
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ke())
			{
				DateTimeOffset now = DateTimeOffset.Now;
				Ev[] array3 = new Ev[4]
				{
					new Ev(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BN(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bl(), null, TileState.Good, 600, false, false),
					new Ev(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BC(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BD(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BF(), 0.73f, TileState.Neutral, 600, false, false),
					new Ev(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bx(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bp(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ba(), null, TileState.Warn, 600, false, false),
					new Ev(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Be(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bf(), null, TileState.Bad, 600, false, false)
				};
				foreach (Ev ev in array3)
				{
					uX = uX.o__dup403(ev, now);
				}
			}
			if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rc())
			{
				Y__dup102757();
				o__dup102495((XQ P_0) =>
				{
					P_0.W(false);
				});
			}
			text = QdV;
			if (text != null)
			{
				switch (text.Length)
				{
				case 5:
					break;
				case 6:
					c2 = text[0];
					if (c2 != 'a')
					{
						if (c2 == 'c' && text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WI())
						{
							goto IL_135f;
						}
					}
					else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.W())
					{
						cardPanel = CardPanel.Agents;
						goto IL_13d8;
					}
					goto IL_13cf;
				case 8:
					goto IL_11f0;
				case 9:
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QJ()))
					{
						goto IL_13cf;
					}
					cardPanel = CardPanel.Clipboard;
					goto IL_13d8;
				case 4:
					if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wu())
					{
						goto IL_135f;
					}
					goto IL_13cf;
				case 7:
					if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qr())
					{
						goto IL_135f;
					}
					goto IL_13cf;
				case 13:
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kA()))
					{
						goto IL_13cf;
					}
					cardPanel = CardPanel.Notifications;
					goto IL_13d8;
				case 3:
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kd()))
					{
						goto IL_13cf;
					}
					cardPanel = CardPanel.Web;
					goto IL_13d8;
				default:
					goto IL_13cf;
					IL_135f:
					cardPanel = CardPanel.Call;
					goto IL_13d8;
				}
				switch (text[0])
				{
				case 's':
					break;
				case 'p':
					goto IL_123b;
				case 't':
					goto IL_1253;
				default:
					goto IL_13cf;
				}
				if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ka())
				{
					cardPanel = CardPanel.Shelf;
					goto IL_13d8;
				}
			}
			goto IL_13cf;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qk())
		{
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bd())
		{
			o__dup102502(800, () =>
			{
				o__dup102487(() =>
				{
					WI previous = cA;
					Ww ww = this;
					WI wI2 = cA.Qa();
					wI2.D(true);
					wI2.o__dup100310(new _003C_003Ez__ReadOnlySingleElementList<string>(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcD()));
					ww.cA = wI2;
					v__dup102595(cA, previous);
				});
			});
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BO())
		{
			o__dup102502(1500, () =>
			{
				o__dup102487(() =>
				{
					ZG.o__dup102108(true);
					Ww ww = this;
					WI wI2 = cA.Qa();
					wI2.o__dup100315(new _003C_003Ez__ReadOnlyArray<WS>(new WS[2]
					{
						new WS(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgH(), 160.0, 330.0),
						new WS(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SH(), 760.0, 330.0)
					}));
					ww.cA = wI2;
					RH();
				});
			});
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BH())
		{
			o__dup102502(1500, () =>
			{
				o__dup102487(() =>
				{
					Q__dup102633(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcF());
				});
			});
			return;
		}
		if (QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BU())
		{
			o__dup102502(1500, () =>
			{
				o__dup102487(() =>
				{
					o__dup102503(new global::o.P(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcx(), DateTimeOffset.Now.AddSeconds(3.0)));
				});
			});
			return;
		}
		text = QdV;
		if (text == null)
		{
			goto IL_1748;
		}
		switch (text.Length)
		{
		case 6:
			break;
		case 8:
			goto IL_163e;
		case 9:
			goto IL_1656;
		case 10:
			goto IL_166e;
		case 12:
			goto IL_16b6;
		case 7:
			goto IL_16ce;
		default:
			goto IL_1748;
		}
		c2 = text[0];
		if (c2 != 'd')
		{
			if (c2 != 'v' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bu()))
			{
				goto IL_1748;
			}
			hudKind = HudKind.Volume;
		}
		else
		{
			if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BS()))
			{
				goto IL_1748;
			}
			hudKind = HudKind.DeviceConnected;
		}
		goto IL_1751;
		IL_1751:
		HudKind REm = hudKind;
		if (REm == HudKind.DeviceConnected)
		{
			cu = new kW(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kk(), 82, true);
		}
		if (REm == HudKind.Notification)
		{
			o__dup102490(new BQ(0u, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kX(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kZ(), null, NoticeGlyph.None, null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), null);
		}
		o__dup102502(2000, () =>
		{
			o__dup102501(REm, 6f, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		});
		return;
		IL_1748:
		hudKind = HudKind.LowBattery;
		goto IL_1751;
		IL_1253:
		if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ke()))
		{
			goto IL_13cf;
		}
		cardPanel = CardPanel.Tiles;
		goto IL_13d8;
		IL_13cf:
		cardPanel = CardPanel.Widgets;
		goto IL_13d8;
	}

	private void vL__dup102811()
	{
		double totalSeconds = cf.Elapsed.TotalSeconds;
		if (SM.IsEmpty)
		{
			if (SD.Q() > 0 && cV <= totalSeconds && totalSeconds - Sg > 1.0 && Ur.All((Wf P_0) => P_0.Q().i() < 0.001f))
			{
				Volatile.Write(ref SD, QT<Ww.o>.Empty);
			}
			return;
		}
		bool flag = (cS == HudKind.Notification && cV > totalSeconds) || totalSeconds - Sg < 1.0;
		o result;
		while (SM.TryDequeue(out result))
		{
			QT<o> sD = SD;
			bool flag2 = (result.Q() & flag) && (sD.QdR?.Q() ?? false);
			
			flag = true;
		}
		Sg = totalSeconds;
		SF = 0;
	}

	private void vy__dup102812()
	{
		cV = -1.0;
		Sw = -1.0;
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bs());
		foreach (Wf item in Ur)
		{
			if (item.C())
			{
				item.Q().k(CardPanel.Notifications);
			}
		}
		H__dup102741();
	}

	private void vr__dup102813()
	{
		if (cV <= cf.Elapsed.TotalSeconds)
		{
			return;
		}
		o o2 = SD.QdR;
		if ((object)o2 != null)
		{
			Action action = o2.QUG;
			if (action != null)
			{
				ref QT<o> sD = ref SD;
				QT<o> sD2 = SD;
				o o3 = o2.E();
				o3.QUG = null;
				Volatile.Write(ref sD, sD2.o__dup576(o2, o3));
				action();
			}
			else
			{
				BE.o__dup100270(o2.v());
			}
			cV = -1.0;
		}
	}

	private void l__dup102687(int P_0)
	{
		if (cf.Elapsed.TotalSeconds - Sx < 0.22)
		{
			SF = 0;
			return;
		}
		(int Steps, int Carry) tuple = Qq.o(SF, P_0);
		int item = tuple.Steps;
		int item2 = tuple.Carry;
		SF = item2;
		if (item != 0)
		{
			C__dup102692(Math.Sign(item));
		}
	}

	private void C__dup102692(int P_0)
	{
		double totalSeconds = cf.Elapsed.TotalSeconds;
		if (cS == HudKind.Notification && !(cV <= totalSeconds))
		{
			QT<o> qT = SD.R(P_0);
			if ((object)qT != SD)
			{
				Volatile.Write(ref SD, qT);
				Sx = totalSeconds;
				SF = 0;
				cV = Math.Max(cV, totalSeconds + (double)We.o(I__dup102749(), cA.y()));
				H__dup102741();
			}
		}
	}

	private bool v__dup102598(SKImage P_0)
	{
		foreach (o item in SD.v())
		{
			if (item.v().QHp == P_0)
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	private NF vT__dup102814()
	{
		return Sf ?? (Sf = vq__dup102815());
	}

	private NF vq__dup102815()
	{
		NF RWw = new NF(() => Sd, () =>
		{
			X__dup102672(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ej());
		}, vn__dup102819, Uy.f());
		RWw.o(XH.o(cA.p(), cA.g()), o__dup102509(cA, 0.6f));
		RWw.o__dup101022(us.On, us.Fps);
		RWw.o__dup101027(() =>
		{
			if (!RWw.F())
			{
				int RWf = Volatile.Read(in SH);
				o__dup102487(() =>
				{
					if (RWf == SH)
					{
						if (IL.o__dup100668())
						{
							IL.B();
						}
						vm__dup102822();
					}
				});
			}
		});
		return RWw;
	}

	private Xf vi__dup102816()
	{
		if (!IL.o__dup100668())
		{
			return Xf.vcl;
		}
		return new Xf(true, IL.R__dup100696(), IL.Q__dup100700(), IL.E__dup100704(), IL.W__dup100706(), IL.v__dup100688() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), SA, cA.RO());
	}

	private Qm vb__dup102817()
	{
		WI wI = cA;
		SKColor sKColor = XH.o(wI.p(), wI.g()).E();
		string machineName = Environment.MachineName;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BL());
		defaultInterpolatedStringHandler.AppendFormatted(sKColor.Red, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
		defaultInterpolatedStringHandler.AppendFormatted(sKColor.Green, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
		defaultInterpolatedStringHandler.AppendFormatted(sKColor.Blue, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
		return new Qm(machineName, defaultInterpolatedStringHandler.ToStringAndClear(), wI.RO() ? Sc : null);
	}

	private void vj__dup102818()
	{
		IReadOnlyList<kw> readOnlyList = cv.k__dup100649();
		object obj;
		if (readOnlyList.Count <= 0)
		{
			string text = cv.QHR;
			obj = ((text != null && text.Length > 0) ? new string[1] { text } : Array.Empty<string>());
		}
		else
		{
			obj = (from P_0 in readOnlyList
				where !P_0.N() && !P_0.l()
				orderby P_0.Q() descending
				select P_0.v()).Take(5).ToArray();
		}
		string[] sc = (string[])obj;
		Sc = sc;
	}

	private void vn__dup102819()
	{
		o__dup102487(() =>
		{
			WI wI = cA.Qa();
			wI.vR(!cA.RO());
			Q__dup102635(wI);
			Sd = vJ__dup102820();
			Sf?.p();
		});
	}

	private BZ vJ__dup102820()
	{
		if (!(QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn()))
		{
			return new BZ(vi__dup102816(), uZ);
		}
		Xf value = SU.Value;
		value.v(SA);
		value.R(cA.RO());
		return new BZ(value, uZ);
	}

	private void o__dup102537(Wf P_0, bool P_1, double P_2)
	{
		SA = P_1;
		Interlocked.Increment(ref SH);
		if (!IL.o__dup100668() && QdV != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn())
		{
			if (!IL.o__dup100675(() => uZ, vb__dup102817))
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Br()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BT()), null, 0f, NoticeGlyph.Phone);
				return;
			}
			uM = P_2;
			vj__dup102818();
			Si = 0;
		}
		Sd = vJ__dup102820();
		if (SO != P_0)
		{
			vm__dup102822();
		}
		SO = P_0;
		P_0.Q().k(CardPanel.Shelf);
		P_0.Z(true);
		vT__dup102814().v__dup101004(P_0.d());
		H__dup102741();
	}

	private void w__dup102821(double P_0)
	{
		RE__dup102830();
		if (IL.o__dup100668() && (P_0 - uM > 900.0 || !cA.Rd()))
		{
			bool flag = P_0 - uM > 900.0;
			IL.B();
			if (flag)
			{
				o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Br()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bq()), null, 0f, NoticeGlyph.Phone);
			}
		}
		NF sf = Sf;
		if (sf == null)
		{
			return;
		}
		if (!IL.o__dup100668() && QdV != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn())
		{
			if (sf.F())
			{
				sf.x();
			}
			vm__dup102822();
			return;
		}
		BZ bZ = vJ__dup102820();
		BZ sd = Sd;
		if (!(bZ.v() == sd.v()) || bZ.R() != sd.R())
		{
			Sd = bZ;
			sf.p();
		}
	}

	private void vm__dup102822()
	{
		SO?.V();
		SO = null;
	}

	private void vz__dup102823()
	{
		SL.o__dup100766(vG__dup102824);
		SL.o__dup100767(A__dup102735().o__dup100114().o());
		RR__dup102828();
	}

	private void vG__dup102824()
	{
		foreach (Wf item in Ur)
		{
			item.E().X__dup101792(SL.R__dup100775());
		}
		o__dup102538(SL.v());
		hf = true;
	}

	private void o__dup102538(global::R.Ro P_0)
	{
		bool flag = Sy.k();
		Sy = P_0;
		if (P_0.Q())
		{
			int? num = P_0.v();
			if (num.HasValue)
			{
				int RWO = num.GetValueOrDefault();
				if (RWO <= 2 && !SY)
				{
					SY = true;
					o__dup102502(20000, () =>
					{
						o__dup102487(() =>
						{
							M__dup102697(RWO);
						});
					});
				}
			}
		}
		bool RWH = P_0.k();
		foreach (Wf item in Ur)
		{
			item.E().g__dup101825(P_0.W());
		}
		if (RWH != flag)
		{
			f__dup102734(RWH ? (cf.Elapsed.TotalSeconds + 8.0) : (-1.0));
		}
		o__dup102495((XQ xQ) =>
		{
			xQ.f(RWH);
		});
		if (RWH == flag)
		{
			return;
		}
		if (RWH)
		{
			WA.o__dup100001(P_0.W() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bb() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bi());
			hB = false;
			cR.o__dup101100(Array.Empty<WH>());
			if (cA.W())
			{
				Ub.E();
			}
			hE.t();
			Up?.x();
			o__dup102481(cA, (WI?)null);
			if (IL.o__dup100668())
			{
				IL.B();
			}
			cZ.o__dup101062(false);
			ua = false;
		}
		else
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bj());
			cR.o__dup101100(cA.RR());
			if (cA.W())
			{
				Ub.R();
			}
			o__dup102481(cA, (WI?)null);
			cZ.o__dup101062(cA.vW());
		}
	}

	private void M__dup102697(int P_0)
	{
		if (Sy.Q())
		{
			string text = ((P_0 <= 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BJ()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bn(), P_0));
			string text2 = ((SL.R__dup100775().Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bz(), SL.R__dup100775()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Bm()));
			o__dup102528(text, text2, Ro__dup102826, 9f, NoticeGlyph.Reminder);
		}
	}

	private void f__dup102734(double P_0)
	{
		Sr = P_0;
		o__dup102495((XQ xQ) =>
		{
			xQ.w(P_0 > 0.0);
		});
	}

	private void A__dup102736(double P_0)
	{
		if (Sr > 0.0 && P_0 >= Sr)
		{
			f__dup102734(-1.0);
		}
	}

	private static bool o__dup102539(IslandHit P_0)
	{
		switch (P_0)
		{
		case IslandHit.Tab:
		case IslandHit.ShelfItem:
		case IslandHit.ShelfRemove:
		case IslandHit.ShelfClear:
		case IslandHit.ClipboardItem:
		case IslandHit.ClipboardRemove:
		case IslandHit.ShelfShare:
		case IslandHit.Settings:
		case IslandHit.ClipboardPin:
		case IslandHit.TrialBuy:
		case IslandHit.TrialShelf:
		case IslandHit.ClipboardFilter:
		case IslandHit.ClipboardLayout:
		case IslandHit.ClipboardSnippet:
		case IslandHit.SnippetItem:
		case IslandHit.SnippetRemove:
			return true;
		default:
			return false;
		}
	}

	private IReadOnlyList<kw> vP__dup102825()
	{
		if (!Sy.k())
		{
			return cv.k__dup100649();
		}
		return cv.k__dup100649().TakeWhile((kw P_0) => P_0.E()).ToArray();
	}

	private void l__dup102688(Wf P_0)
	{
		if (Sy.k())
		{
			P_0.Q().R(CardPanel.Shelf);
		}
		else
		{
			P_0.Q().k(CardPanel.Shelf);
		}
		P_0.o__dup100135(true, cf.Elapsed.TotalSeconds);
	}

	private void Ro__dup102826()
	{
		X__dup102672(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BG());
		SL.k();
	}

	[SpecialName]
	private Wh Rv__dup102827()
	{
		return cA.QX() ?? new Wh();
	}

	private void o__dup102540(Wh P_0)
	{
		WI wI = cA.Qa();
		wI.o__dup100321(P_0);
		cA = wI;
		J__dup102767();
	}

	private WI o__dup102541(WI P_0, ref bool P_1)
	{
		if (P_0.QX() == Rv__dup102827())
		{
			return P_0;
		}
		P_1 = true;
		WI wI = P_0.Qa();
		wI.o__dup100321(Rv__dup102827());
		return wI;
	}

	private void RR__dup102828()
	{
		Wh wh = Rv__dup102827();
		global::R.RE rE = new global::R.RE(wh.v(), wh.R());
		global::R.RE rE2 = rE.o(DateTimeOffset.Now);
		if (!(rE2 == rE))
		{
			Wh wh2 = wh.X();
			wh2.o(rE2.o());
			wh2.o(rE2.v());
			o__dup102540(wh2);
		}
	}

	private void d__dup102738(double P_0)
	{
		if (P_0 >= Sn)
		{
			Sn = P_0 + 60.0;
			RR__dup102828();
		}
		RQ__dup102829();
		O__dup102740(P_0);
		if (ST != RatingWin.None && !Ur.Any((Wf wf) => wf.Q().o() == IslandMode.Expanded || wf.Q().G()))
		{
			NF? sf = Sf;
			if (sf == null || !sf.F())
			{
				RatingWin sT = ST;
				ST = RatingWin.None;
				v__dup102599(sT);
			}
		}
	}

	private void RQ__dup102829()
	{
		bool flag = Ur.Any((Wf P_0) => P_0.Q().o() == IslandMode.Expanded);
		bool num = flag && !Sq;
		Sq = flag;
		if (num && QdV == null && !Ur.Any((Wf P_0) => P_0.K()))
		{
			Wh wh = Rv__dup102827();
			if (wh.E() < 20)
			{
				Wh wh2 = wh.X();
				wh2.R(wh.E() + 1);
				wh = wh2;
				o__dup102540(wh);
			}
			o__dup102542(global::R.RQ.v(wh.E()));
		}
	}

	private void RE__dup102830()
	{
		int num = IL.E__dup100704();
		if (num <= Si || QdV == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Qn())
		{
			Si = Math.Min(Si, num);
			return;
		}
		int num2 = num - Si;
		Si = num;
		Wh wh = Rv__dup102827();
		if (wh.Q() < 5)
		{
			Wh wh2 = wh.X();
			wh2.v(Math.Min(5, wh.Q() + num2));
			wh = wh2;
			o__dup102540(wh);
		}
		o__dup102542(global::R.RQ.o(wh.Q()));
	}

	private void O__dup102740(double P_0)
	{
		if (cA.Rk() && Ur.Any((Wf wf) => !wf.H() && wf.Q().W() && !wf.W().v()))
		{
			if (Sb < 0.0)
			{
				Sb = P_0;
			}
			Sj = P_0;
		}
		else if (!(Sb < 0.0) && !(P_0 - Sj < 30.0))
		{
			double num = Sj - Sb;
			Sb = -1.0;
			if (num >= 600.0)
			{
				o__dup102542(RatingWin.GameSessionWithStrip);
			}
		}
	}

	private void o__dup102542(RatingWin P_0)
	{
		if (P_0 != RatingWin.None)
		{
			ST = P_0;
		}
	}

	private void v__dup102599(RatingWin P_0)
	{
		if (!BL.o__dup100765() || Sy.k())
		{
			return;
		}
		Wh wh = Rv__dup102827();
		string text = ZD.v();
		DateTimeOffset now = DateTimeOffset.Now;
		global::R.RR rR = new global::R.RR(wh.v(), P_0, true, text, wh.W(), wh.k(), wh.B());
		if (global::R.RQ.o(rR, now))
		{
			global::R.RR rR2 = rR;
			rR2.o(RB__dup102833());
			if (global::R.RQ.o(rR2, now))
			{
				Wh wh2 = wh.X();
				wh2.o(text);
				wh2.o(now);
				o__dup102540(wh2);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BP());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
				defaultInterpolatedStringHandler.AppendFormatted(wh.v());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xo());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				RW__dup102831();
			}
		}
	}

	private async Task RW__dup102831()
	{
		if (await SL.B())
		{
			o__dup102487(() =>
			{
				Wh wh = Rv__dup102827().X();
				wh.o(true);
				o__dup102540(wh);
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.No());
			});
		}
	}

	private void Rk__dup102832()
	{
		if (!Rv__dup102827().B())
		{
			Wh wh = Rv__dup102827().X();
			wh.o(true);
			o__dup102540(wh);
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xv());
		}
	}

	private bool RB__dup102833()
	{
		if (hB)
		{
			return false;
		}
		if (Ur.Any((Wf P_0) => P_0.VU == Occlusion.Fullscreen || P_0.W().v() || P_0.W().k() || P_0.Q().W()))
		{
			return false;
		}
		if (ct.o() || cC.o__dup101251().o() || cg.o__dup102018().v() || cg.o__dup102018().R() || Ir.o__dup101829() || IV.o__dup101952().k())
		{
			return false;
		}
		if (ZV.o__dup100948(out int num) == 0 && num != 5)
		{
			return false;
		}
		return !ku.R();
	}

	private void o__dup102543(Wr P_0)
	{
		WJ wJ = KC;
		if ((object)wJ == null)
		{
			return;
		}
		global::v.vi vi2 = P_0.o();
		if (vi2.o() == TaskbarSlotKind.Tray)
		{
			o__dup102546(wJ, vi2.R(), P_0);
		}
		else
		{
			if (P_0.R())
			{
				return;
			}
			if (P_0.v() == TaskbarButton.Right)
			{
				o__dup102548(wJ, vi2);
				return;
			}
			switch (vi2.o())
			{
			case TaskbarSlotKind.Start:
				RX__dup102834();
				break;
			case TaskbarSlotKind.App:
				if (vi2.R() < wJ.v().Count)
				{
					o__dup102547(wJ.v()[vi2.R()]);
				}
				break;
			case TaskbarSlotKind.Extra:
				if (vi2.R() == 0)
				{
					UT.Q__dup101883();
					RZ();
				}
				else
				{
					Y__dup102757();
					RZ();
				}
				break;
			case TaskbarSlotKind.TrayMore:
				Kk = !Kk;
				RZ();
				break;
			case TaskbarSlotKind.Quick:
				ToggleSystemFlyout(1, 91, 65);
				break;
			case TaskbarSlotKind.Clock:
			case TaskbarSlotKind.Bell:
				ToggleSystemFlyout(2, 91, 78);
				break;
			case TaskbarSlotKind.Desktop:
				Zp.o__dup100762(91, 68);
				break;
			case TaskbarSlotKind.Divider:
			case TaskbarSlotKind.Tray:
				break;
			}
		}
	}

	private bool o__dup102544(global::v.vi P_0)
	{
		if (P_0.o() == TaskbarSlotKind.App)
		{
			WJ wJ = KC;
			if ((object)wJ != null && P_0.R() >= 0 && P_0.R() < wJ.v().Count)
			{
				return wJ.v()[P_0.R()].W();
			}
		}
		return false;
	}

	private void o__dup102545(int P_0, int P_1)
	{
		WJ wJ = KC;
		if ((object)wJ == null)
		{
			return;
		}
		string[] array = (from vr2 in wJ.v()
			where vr2.W()
			select vr2.v()).ToArray();
		if (P_0 < array.Length && P_1 < array.Length)
		{
			IReadOnlyList<string> RWh = global::v.vK.o__dup453(array, P_0, P_1);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XR());
			defaultInterpolatedStringHandler.AppendFormatted((from vr2 in wJ.v()
				where vr2.W()
				select vr2).ElementAt(P_0).R());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XQ());
			defaultInterpolatedStringHandler.AppendFormatted(P_0 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XE());
			defaultInterpolatedStringHandler.AppendFormatted(P_1 + 1);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			o__dup102556((IReadOnlyList<Wc> readOnlyList) => global::v.vK.o__dup454(readOnlyList, Wq.o__dup100251, RWh));
			RZ();
		}
	}

	private void RX__dup102834()
	{
		nint num = KR?.g() ?? 0;
		bool flag = ZJ.v(num);
		if (ZJ.o())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XW());
			defaultInterpolatedStringHandler.AppendFormatted(ZJ.R(num));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
			defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XX());
			defaultInterpolatedStringHandler.AppendFormatted(flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XN() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XZ());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (!flag)
		{
			Zp.o__dup100762(91);
		}
	}

	private void RZ()
	{
		nint? num = KR?.p();
		if (num.HasValue)
		{
			nint valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault != 0)
			{
				ZJ.o(valueOrDefault);
			}
		}
	}

	private void o__dup102546(WJ P_0, int P_1, Wr P_2)
	{
		if (P_1 >= 0 && P_1 < P_0.Q().Count)
		{
			MouseButton mouseButton = ((P_2.v() != TaskbarButton.Left) ? MouseButton.Right : MouseButton.Left);
			ZJ.R();
			KQ?.o__dup100475(P_0.Q()[P_1].v(), mouseButton, P_2.R(), P_2.Q());
		}
	}

	private void o__dup102547(global::v.vr P_0)
	{
		nint RWI = KR?.g() ?? 0;
		global::v.vr vr2 = P_0.N();
		List<global::v.vL> list = new List<global::v.vL>();
		list.AddRange(P_0.E().Select((global::v.vL vL3) =>
		{
			global::v.vL vL2 = vL3.X();
			vL2.o(ZJ.o(vL3.v(), RWI));
			vL2.v(ZJ.Q(vL3.v()));
			return vL2;
		}));
		vr2.o__dup580(new _003C_003Ez__ReadOnlyList<global::v.vL>(list));
		global::v.vr vr3 = vr2;
		global::v.vT vT2 = global::v.vq.o__dup539(vr3);
		if (ZJ.o())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 6);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xl());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.R());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XC());
			defaultInterpolatedStringHandler.AppendFormatted(ZJ.R(RWI));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
			defaultInterpolatedStringHandler.AppendFormatted(RWI, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XM());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), vr3.E().Select((global::v.vL vL2) =>
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(21, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AT());
				defaultInterpolatedStringHandler2.AppendFormatted(vL2.v(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUm());
				defaultInterpolatedStringHandler2.AppendFormatted(vL2.E());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUz());
				defaultInterpolatedStringHandler2.AppendFormatted(vL2.W());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			})));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XD());
			defaultInterpolatedStringHandler.AppendFormatted(vT2.o());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
			defaultInterpolatedStringHandler.AppendFormatted(vT2.v(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		switch (vT2.o())
		{
		case TaskbarAppActionKind.Launch:
		{
			string text = P_0.QAS;
			if (text != null)
			{
				Ws.v__dup100492(text);
			}
			break;
		}
		case TaskbarAppActionKind.Activate:
			ZJ.o(vT2.v());
			break;
		case TaskbarAppActionKind.Minimize:
			ZJ.W(vT2.v());
			break;
		}
	}

	private void o__dup102548(WJ P_0, global::v.vi P_1)
	{
		if (P_1.o() == TaskbarSlotKind.Start)
		{
			Zp.o__dup100762(91, 88);
			return;
		}
		if (P_1.o() == TaskbarSlotKind.App && P_1.R() < P_0.v().Count)
		{
			v__dup102600(P_0.v()[P_1.R()]);
			return;
		}
		int num = 2;
		List<Zd> list = new List<Zd>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<Zd> span = CollectionsMarshal.AsSpan(list);
		span[0] = new Zd(4, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XF()));
		span[1] = new Zd(5, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xx()));
		switch (o__dup102549(list))
		{
		case 4:
			Ws.v__dup100492(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xp());
			break;
		case 5:
			v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xa());
			break;
		}
	}

	private void v__dup102600(global::v.vr P_0)
	{
		string text = P_0.QAS ?? KQ?.o__dup100469().E().GetValueOrDefault(P_0.v())?.v();
		List<Zd> list = new List<Zd>();
		if (text != null)
		{
			list.Add(new Zd(1, P_0.k() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xt()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xe())));
		}
		list.Add(new Zd(2, P_0.W() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xf()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xw()), false, P_0.W() || text != null));
		if (P_0.k())
		{
			list.Add(Zd.vrD);
			if (Zv.o__dup100794())
			{
				list.Add(new Zd(6, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XA())));
			}
			list.Add(new Zd(3, (P_0.E().Count > 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XO()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xd())));
		}
		switch (o__dup102549(list))
		{
		case 1:
			if (text != null)
			{
				Ws.v__dup100492(text);
			}
			break;
		case 2:
			o__dup102550(P_0, text);
			break;
		case 6:
			Zv.o__dup100795(from vL2 in P_0.E()
				select vL2.v());
			break;
		case 3:
		{
			foreach (global::v.vL item in P_0.E())
			{
				KQ?.o__dup100474(item.v());
			}
			break;
		}
		case 4:
		case 5:
			break;
		}
	}

	private int o__dup102549(List<Zd> P_0)
	{
		nint num = KR?.p() ?? 0;
		int result = ZO.o(A__dup102735().o__dup100114().o(), P_0);
		if (num != 0)
		{
			ZJ.o(num);
		}
		return result;
	}

	private void o__dup102550(global::v.vr P_0, string? launch)
	{
		if (P_0.W())
		{
			HashSet<string> RWK = (from vy2 in KB?.R() ?? Array.Empty<global::v.vy>()
				where vy2.v() == P_0.v()
				select vy2.R()).ToHashSet(StringComparer.OrdinalIgnoreCase);
			o__dup102556((IReadOnlyList<Wc> source) =>
			{
				List<Wc> list = new List<Wc>();
				list.AddRange(source.Where((Wc wc) => !RWK.Contains(wc.v())));
				return new _003C_003Ez__ReadOnlyList<Wc>(list);
			});
		}
		else
		{
			if (launch == null)
			{
				return;
			}
			string text = P_0.R();
			string text2 = P_0.v();
			string RWY = text2;
			string RWs = text;
			o__dup102556((IReadOnlyList<Wc> readOnlyList) =>
			{
				int num = 0;
				Wc[] array = new Wc[1 + readOnlyList.Count];
				foreach (Wc readOnly in readOnlyList)
				{
					array[num] = readOnly;
					num++;
				}
				array[num] = new Wc(launch, RWs, RWY);
				return new _003C_003Ez__ReadOnlyArray<Wc>(array);
			});
		}
	}

	private string? o__dup102551(global::v.vi P_0, WJ P_1)
	{
		object result;
		switch (P_0.o())
		{
		case TaskbarSlotKind.Start:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XH());
		case TaskbarSlotKind.App:
			if (P_0.R() < P_1.v().Count)
			{
				return R__dup102621(P_1.v()[P_0.R()]);
			}
			break;
		case TaskbarSlotKind.Extra:
			if (P_0.R() == 0)
			{
				kj kj2 = UT.o__dup101859();
				if ((object)kj2 != null)
				{
					string text = kj2.Q();
					if (text != null && text.Length > 0)
					{
						result = ((kj2.E().Length > 0) ? (kj2.Q() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XU() + kj2.E()) : kj2.Q());
						goto IL_0131;
					}
				}
				result = null;
				goto IL_0131;
			}
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xc());
		case TaskbarSlotKind.Tray:
			if (P_0.R() < P_1.Q().Count)
			{
				return Z__dup102679(P_1.Q()[P_0.R()].R());
			}
			break;
		case TaskbarSlotKind.TrayMore:
			return P_1.E() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XI()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xh());
		case TaskbarSlotKind.Quick:
			return o__dup102552(P_1.W());
		case TaskbarSlotKind.Clock:
			return P_1.B().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xu(), CultureInfo.CurrentCulture);
		case TaskbarSlotKind.Bell:
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XS());
		case TaskbarSlotKind.Desktop:
			{
				return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XK());
			}
			IL_0131:
			return (string?)result;
		}
		return null;
	}

	private static string o__dup102552(Wj P_0)
	{
		string text = P_0.o().o() switch
		{
			NetworkKind.Ethernet => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XV()), 
			NetworkKind.Wifi => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xs()), 
			NetworkKind.Other => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XY()), 
			_ => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XL()), 
		};
		string text2 = (P_0.R() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xr()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xy(), (int)MathF.Round(P_0.v() * 100f)));
		return text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a() + text2;
	}

	private static string R__dup102621(global::v.vr P_0)
	{
		return P_0.E().Count switch
		{
			0 => P_0.R(), 
			1 => Z__dup102679(P_0.E()[0].Q()), 
			_ => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XT(), P_0.R(), P_0.E().Count), 
		};
	}

	private static string Z__dup102679(string P_0)
	{
		return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a(), P_0.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
	}

	[SpecialName]
	private bool RN()
	{
		if (cA.m())
		{
			return !Sy.k();
		}
		return false;
	}

	[SpecialName]
	private bool Rl()
	{
		if (XH.R(cA.p()) || cA.p() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xq())
		{
			return !IV.o__dup101952().k();
		}
		return false;
	}

	private void o__dup102553(double P_0, float P_1, bool P_2, bool P_3, bool P_5, ref bool P_4)
	{
		try
		{
			if ((KW || RN() != (KR != null)) && P_0 >= Kx)
			{
				H__dup102742(P_0);
			}
			if (KR == null)
			{
				return;
			}
			if (P_0 >= KN)
			{
				KN = P_0 + 5.0;
				if (Wq.Q())
				{
					KZ = true;
				}
			}
			if (KZ)
			{
				Rp();
			}
			if (P_2 && KR.I())
			{
				foreach (Wf item in Ur)
				{
					item.Vc = true;
				}
			}
			P_4 |= KR.o__dup100397(P_0, P_2);
			KR.v__dup100383(P_3);
			KR.R__dup100405(cA.z());
			KR.o__dup100395(Rl(), vc__dup102801());
			W w2 = U__dup102744(P_0);
			if (w2 != KM)
			{
				KM = w2;
				KC = o__dup102555(w2);
				KR.o__dup100396(KR.QOT.o__dup100735(KC));
			}
			KR.v__dup100384(P_1 * global::R.Rf.o(cA.c()));
			KD = 0;
		}
		catch (Exception ex)
		{
			o__dup102554(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xi(), ex, P_0, ref KD);
		}
	}

	private bool RC()
	{
		if (KR == null || (object)KC == null || KR.X() || (!KR.W() && !KR.k()))
		{
			return false;
		}
		try
		{
			WT? wT = KR;
			WJ? wJ = KC;
			global::v.vi? vi2 = KR.H();
			object label;
			if (vi2.HasValue)
			{
				global::v.vi valueOrDefault = vi2.GetValueOrDefault();
				label = o__dup102551(valueOrDefault, KC);
			}
			else
			{
				label = null;
			}
			wT.o__dup100403(wJ, (string?)label);
			KF = 0;
			return !KR.v__dup100379();
		}
		catch (Exception ex)
		{
			o__dup102554(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xb(), ex, cf.Elapsed.TotalSeconds, ref KF);
			return false;
		}
	}

	[SpecialName]
	private bool RM()
	{
		return KR?.k() ?? false;
	}

	private void o__dup102554(string P_0, Exception P_1, double P_2, ref int P_3)
	{
		P_3++;
		if (P_3 == 1 || P_3 % 20 == 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xj());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xn());
			defaultInterpolatedStringHandler.AppendFormatted(P_3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eb());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (P_3 < 60)
		{
			return;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XJ());
		KD = (KF = 0);
		Kx = P_2 + 60.0;
		try
		{
			X__dup102674(false);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xm() + ex.Message);
			KR = null;
			KQ = null;
		}
	}

	private void H__dup102742(double P_0)
	{
		KW = false;
		X__dup102674(true);
		if (!RN())
		{
			return;
		}
		try
		{
			Zu zu = ZV.E__dup100987().FirstOrDefault((Zu zu2) => (zu2.vrG & 1) != 0);
			if (zu.vrJ == 0)
			{
				Kx = P_0 + 60.0;
				return;
			}
			WT wT = new WT();
			wT.o__dup100393(zu, cA.z(), cA.t());
			wT.QOT.o__dup100733(XH.o(cA.p(), cA.g()));
			wT.o__dup100389((Action<Wr>?)o__dup102543);
			wT.o__dup100390((Func<global::v.vi, bool>?)o__dup102544);
			wT.o__dup100391((Action<int, int>?)o__dup102545);
			wT.o__dup100392(() =>
			{
				KW = true;
			});
			wT.QOr.A(() =>
			{
				ZV.v__dup100961(A__dup102735().o__dup100114().o(), 16u, 0, 0);
			});
			wT.QOr.D(RD);
			Ke = Zf.X();
			KR = wT;
			KX = Rg();
			KZ = true;
			q__dup102762();
			wT.M();
			if (KE == null)
			{
				KE = new kP();
				KE.o(H__dup102741);
			}
			(KQ = D__dup102702((int)MathF.Round(24f * wT.E()))).o__dup100476(wT.O());
			KM = null;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xz());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XG() + ex);
			X__dup102674(false);
			Kx = P_0 + 60.0;
		}
	}

	private void RD()
	{
		nint num = Zf.X();
		if (num != Ke)
		{
			Ke = num;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XP());
			KW = true;
			Kx = cf.Elapsed.TotalSeconds + 2.0;
		}
	}

	private Ws D__dup102702(int P_0)
	{
		Ws ws = Kw;
		if (ws != null && ws.E__dup100509() == P_0)
		{
			Kw = null;
			ws.C();
			return ws;
		}
		Ws ws2 = new Ws(P_0);
		ws2.o__dup100470(H__dup102741);
		return ws2;
	}

	private void RF()
	{
		Kw?.Dispose();
		Kw = null;
	}

	private void X__dup102674(bool P_0 = false)
	{
		KX?.Dispose();
		KX = null;
		if (P_0 && KQ != null)
		{
			RF();
			Kw = KQ;
			Kw.l();
		}
		else
		{
			KQ?.Dispose();
		}
		KQ = null;
		KR?.Dispose();
		KR = null;
		KC = null;
		KM = null;
	}

	private W U__dup102744(double P_0)
	{
		kj kj2 = UT.o__dup101859();
		E e2 = Rx();
		KQ?.o__dup100473(e2.R());
		string timer = (cw.k() ? global::o.z.k(cw.Q(P_0)) : null);
		return new W(KQ?.o__dup100469() ?? Wy.ji, e2, DateTime.Now.Ticks / 600000000, kj2.v(), kj2.R(), hF, timer, Ui.o(), Un.o__dup100335(), KE?.o() ?? default(kG), Kk, cA.P());
	}

	private WJ o__dup102555(W P_0)
	{
		Wy RWr = P_0.v();
		List<global::v.vL> list = RWr.v().Select((global::v.vL vL2) =>
		{
			if (P_0.R().Q().TryGetValue(vL2.R(), out string value))
			{
				global::v.vL vL3 = vL2.X();
				vL3.o(value);
				return vL3;
			}
			return vL2;
		}).ToList();
		List<global::v.vr> list2 = global::v.vq.o__dup538(P_0.R().R(), list).Select((global::v.vr vr2) =>
		{
			if (!vr2.W() && RWr.E().TryGetValue(vr2.v(), out WL value))
			{
				global::v.vr vr3 = vr2.N();
				vr3.v(value.R());
				return vr3;
			}
			return vr2;
		}).ToList();
		Wj wj = new Wj(P_0.N(), P_0.X().o(), P_0.X().v(), P_0.Z().o(), P_0.Z().v(), P_0.Z().Q());
		Wn wn = new Wn(P_0.E(), P_0.W__dup102864(), F__dup102707(P_0.k()), P_0.QcE);
		IReadOnlyList<WY> readOnlyList;
		if (!P_0.C())
		{
			readOnlyList = RWr.R();
		}
		else
		{
			List<WY> list3 = new List<WY>();
			list3.AddRange(RWr.R().Select((WY wY2) =>
			{
				WY wY = wY2.W();
				wY.o(true);
				return wY;
			}));
			IReadOnlyList<WY> readOnlyList2 = new _003C_003Ez__ReadOnlyList<WY>(list3);
			readOnlyList = readOnlyList2;
		}
		IReadOnlyList<WY> readOnlyList3 = readOnlyList;
		return new WJ(list2, RWr.Q(), readOnlyList3, P_0.l(), wj, wn, DateTime.Now, RWr.o);
	}

	private SKImage? F__dup102707(int P_0)
	{
		if (P_0 == KA)
		{
			return Kf;
		}
		KA = P_0;
		return Kf = o__dup102510(hD);
	}

	private E Rx()
	{
		IReadOnlyList<Wc> readOnlyList = cA.Qdi;
		if (readOnlyList == null)
		{
			IReadOnlyList<Wc> RWT;
			readOnlyList = (RWT = Wq.v__dup100252());
			cH.Enqueue((WI P_0) =>
			{
				if (P_0.Qdi == null)
				{
					WI wI = P_0.Qa();
					wI.Qdi = RWT;
					List<string> list = new List<string>();
					list.AddRange(RWT.Select((Wc wc) => wc.v()));
					wI.Qdb = new _003C_003Ez__ReadOnlyList<string>(list);
					return wI;
				}
				return P_0;
			});
		}
		E e2 = KB;
		if ((object)e2 != null && e2.v() == readOnlyList)
		{
			return e2;
		}
		var (readOnlyList2, readOnlyDictionary) = Wq.o__dup100250(readOnlyList);
		return KB = new E(readOnlyList, readOnlyList2, readOnlyDictionary);
	}

	private void Rp()
	{
		KZ = false;
		IReadOnlyList<Wc> RWq = Wq.v__dup100252();
		cH.Enqueue((WI P_0) =>
		{
			IReadOnlyList<Wc> source = P_0.Qdi ?? RWq;
			IReadOnlyList<string>? seen = P_0.Qdb;
			List<string> list = new List<string>();
			list.AddRange(RWq.Select((Wc wc) => wc.v()));
			_003C_003Ez__ReadOnlyList<string> obj = new _003C_003Ez__ReadOnlyList<string>(list);
			List<string> list2 = new List<string>();
			list2.AddRange(source.Select((Wc wc) => wc.v()));
			global::v.vV RWb = global::v.vs.o__dup532(seen, obj, new _003C_003Ez__ReadOnlyList<string>(list2));
			IReadOnlyList<string> readOnlyList = P_0.Qdb;
			bool flag = readOnlyList != null && readOnlyList.SequenceEqual(RWb.Q(), StringComparer.OrdinalIgnoreCase);
			if (!(!RWb.E() & flag))
			{
				HashSet<string> RWi = new HashSet<string>(RWb.R(), StringComparer.OrdinalIgnoreCase);
				List<Wc> list3 = source.Where((Wc wc) => !RWi.Contains(wc.v())).ToList();
				HashSet<string> hashSet = (from text2 in list3.Select(Wq.o__dup100251)
					where text2.Length > 0
					select text2).ToHashSet();
				foreach (Wc item in RWq.Where((Wc wc) => RWb.v().Contains(wc.v(), StringComparer.OrdinalIgnoreCase)))
				{
					string text = Wq.o__dup100251(item);
					if (text.Length > 0 && hashSet.Add(text))
					{
						list3.Add(item);
					}
				}
				if (RWb.E())
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 2);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcp());
					defaultInterpolatedStringHandler.AppendFormatted(RWb.v().Count);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcg());
					defaultInterpolatedStringHandler.AppendFormatted(RWb.R().Count);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vca());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				WI wI = P_0.Qa();
				wI.Qdi = list3;
				wI.Qdb = RWb.Q();
				return wI;
			}
			return P_0;
		});
		H__dup102741();
	}

	private FileSystemWatcher? Rg()
	{
		try
		{
			if (!Directory.Exists(Wq.o__dup100248()))
			{
				return null;
			}
			FileSystemWatcher fileSystemWatcher = new FileSystemWatcher(Wq.o__dup100248(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zo());
			fileSystemWatcher.NotifyFilter = NotifyFilters.FileName;
			FileSystemEventHandler value = delegate
			{
				KZ = true;
				H__dup102741();
			};
			fileSystemWatcher.Created += value;
			fileSystemWatcher.Deleted += value;
			fileSystemWatcher.Renamed += delegate
			{
				KZ = true;
				H__dup102741();
			};
			fileSystemWatcher.EnableRaisingEvents = true;
			return fileSystemWatcher;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zv() + ex.Message);
			return null;
		}
	}

	private void o__dup102556(Func<IReadOnlyList<Wc>, IReadOnlyList<Wc>> P_0)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			wI.Qdi = P_0(wI2.Qdi ?? Wq.v__dup100252());
			return wI;
		});
		H__dup102741();
	}

	private bool c__dup102746(double P_0)
	{
		if (!Kh)
		{
			return P_0 < 180.0;
		}
		return false;
	}

	private void o__dup102557(double P_0, bool P_1, bool P_2)
	{
		if (Kh)
		{
			return;
		}
		if (!c__dup102746(P_0))
		{
			foreach (B value3 in Kc.Values)
			{
				value3.Dispose();
			}
			Kc.Clear();
			Kh = true;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZR());
		}
		else
		{
			if (P_0 < (Ud ? 10.0 : 4.0) || (P_1 | P_2) || cV > P_0 || Ur.Any((Wf wf) => wf.VU == Occlusion.Fullscreen))
			{
				return;
			}
			if (!KI)
			{
				KI = true;
				if (KU)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZQ());
				}
				N__dup102681(P_0);
				return;
			}
			foreach (Wf item in Kc.Keys.Where((Wf item) => !Ur.Contains(item)).ToList())
			{
				Kc[item].Dispose();
				Kc.Remove(item);
			}
			foreach (Wf item2 in Ur)
			{
				if (item2.v().t() || item2.H() || item2.R() || item2.Q().G() || item2.Q().o() == IslandMode.Expanded)
				{
					continue;
				}
				if (!Kc.TryGetValue(item2, out B value) || value.o() != item2.v().A())
				{
					value?.Dispose();
					value = C__dup102693(item2);
					Kc[item2] = value;
				}
				if (value.R().Count == 0)
				{
					value.Dispose();
					continue;
				}
				o__dup102559(item2, value, P_0);
				if (value.R().Count == 0)
				{
					value.Dispose();
				}
				return;
			}
			Kh = Ur.Count > 0 && Ur.All((Wf wf) => !wf.v().t() && Kc.TryGetValue(wf, out B value2) && value2.R().Count == 0 && value2.o() == wf.v().A());
			if (!Kh)
			{
				return;
			}
			foreach (B value4 in Kc.Values)
			{
				value4.Dispose();
			}
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZE());
		}
	}

	private void o__dup102558(double P_0, Wf? P_1)
	{
		if (!Ku || !Kh || P_1 == null)
		{
			return;
		}
		Ku = false;
		if (P_1.v().t() || P_1.H() || P_1.R() || P_1.Q().o() == IslandMode.Expanded)
		{
			return;
		}
		CardPanel cardPanel = (P_1.Q().Q(P_1.Q().B()) ? P_1.Q().B() : CardPanel.Media);
		long timestamp = Stopwatch.GetTimestamp();
		using B b2 = new B(P_1.v().A(), P_1.E().va(), new Queue<k>(new _003C_003Ez__ReadOnlySingleElementList<k>(new k(cardPanel, false))));
		o__dup102559(P_1, b2, P_0);
		if (KU)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZW());
			defaultInterpolatedStringHandler.AppendFormatted(cardPanel);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zk());
			defaultInterpolatedStringHandler.AppendFormatted(Stopwatch.GetElapsedTime(timestamp).TotalMilliseconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZB());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private B C__dup102693(Wf P_0)
	{
		XQ xQ = P_0.Q();
		List<CardPanel> list = XQ.vgM.Where(xQ.Q).ToList();
		List<CardPanel> list2 = (from result in list
			where (result == CardPanel.Media || result == CardPanel.Widgets) ? true : false
			orderby result
			select result).ToList();
		Queue<k> queue = new Queue<k>(from cardPanel in list2.Concat(list.Except(list2))
			select new k(cardPanel, false));
		if (list.Contains(CardPanel.Widgets))
		{
			queue.Enqueue(new k(CardPanel.Widgets, true));
		}
		if (E__dup102646(cA).Contains(WidgetTiles.Photos))
		{
			Ra().o__dup100710(true, cA.vz());
		}
		return new B(P_0.v().A(), P_0.E().va(), queue);
	}

	private void o__dup102559(Wf P_0, B P_1, double P_2)
	{
		k k2 = P_1.R().Dequeue();
		long timestamp = Stopwatch.GetTimestamp();
		try
		{
			XQ RWP = o__dup102560(P_0.Q(), k2.v(), false);
			XQ RkE = o__dup102560(P_0.Q(), k2.v(), true);
			DateTimeOffset RkQ = DateTimeOffset.Now;
			XF RkR = l__dup102686(P_2);
			if (k2.R())
			{
				RkR = o__dup102561(RkR, RkQ);
			}
			Xv Rkv = new Xv(cS, Ui.o(), Un.o__dup100335(), UJ.o__dup101940(), cu, QdK, cK, IG);
			kj Rko = UT.o__dup101859();
			using Xh xh = P_0.s();
			P_1.v().QHT = xh.o();
			P_1.v().o__dup101488(P_0.E().q());
			P_0.v().o__dup102363((SKCanvas sKCanvas) =>
			{
				P_1.v().o__dup101480((SKPoint?)null);
				P_1.v().o__dup101442(sKCanvas, P_0.X(), P_0.Z(), RWP, Rko, hD, Rkv, RkR, RkQ, P_2);
				P_1.v().o__dup101480(new SKPoint(P_0.Z() / 2f, 70f));
				P_1.v().o__dup101442(sKCanvas, P_0.X(), P_0.Z(), RkE, Rko, hD, Rkv, RkR, RkQ, P_2 + 0.05);
			});
			P_1.v().QHT = null;
			if (KU)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZX());
				defaultInterpolatedStringHandler.AppendFormatted(k2.v());
				defaultInterpolatedStringHandler.AppendFormatted(k2.R() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZZ() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zk());
				defaultInterpolatedStringHandler.AppendFormatted(Stopwatch.GetElapsedTime(timestamp).TotalMilliseconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZB());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZX() + ex.Message);
			P_1.R().Clear();
			P_1.Dispose();
			if (P_0.v().t())
			{
				Kc.Remove(P_0);
			}
		}
	}

	private XQ o__dup102560(XQ P_0, CardPanel P_1, bool P_2)
	{
		XQ xQ = new XQ(Uy);
		xQ.d(P_0.s());
		xQ.R(P_0.y());
		xQ.v(P_0.Y());
		xQ.S(P_0.vo());
		xQ.g(P_0.O());
		xQ.a(P_0.H());
		xQ.F(P_0.f());
		XQ xQ2 = xQ;
		xQ2.A(P_0.U());
		xQ2.H(P_0.v());
		xQ2.V(P_0.vv());
		xQ2.k(P_0.vC());
		xQ2.E(P_0.vl());
		xQ2.k(P_1);
		xQ2.h(true);
		if (!P_2)
		{
			xQ2.vf();
		}
		else
		{
			for (int num = 0; num < 90; num++)
			{
				if (!(xQ2.T() < 0.55f))
				{
					break;
				}
				xQ2.W(1f / 60f);
			}
		}
		return xQ2;
	}

	private static XF o__dup102561(XF P_0, DateTimeOffset P_1)
	{
		XF result = P_0;
		result.o(new Bb(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZN(), 18.0, 21.0, 12.0, WeatherIcon.PartlyCloudy, false, P_1, false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
		result.o(new Bs(34f, 12f, 56f, 120000.0, 20000.0, 8.9, 16.0, 62f, 54f));
		result.o(new _003C_003Ez__ReadOnlySingleElementList<global::o.y>(new global::o.y(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZN(), P_1.AddMinutes(30.0), P_1.AddMinutes(60.0), false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())));
		return result;
	}

	private float M__dup102698(Wf P_0)
	{
		return P_0.X() * 100f / (float)Math.Clamp(cA.f(), 70, 150);
	}

	[SpecialName]
	private Bl Ra()
	{
		return KK ?? (KK = new Bl((Action P_0) =>
		{
			o__dup102487(() =>
			{
				P_0();
				hf = true;
				Q__dup102636(WidgetTiles.Photos);
			});
		}));
	}

	private static IReadOnlyList<WidgetTiles> E__dup102646(WI P_0)
	{
		return P_0.vK();
	}

	private static bool o__dup102562(WI P_0, WidgetTiles P_1)
	{
		if (!E__dup102646(P_0).Contains(P_1))
		{
			return v__dup102601(P_0, P_1);
		}
		return true;
	}

	private static bool v__dup102601(WI P_0, WidgetTiles P_1)
	{
		string name = Enum.GetName(P_1);
		foreach (WS item in P_0.vG())
		{
			if (item.v() == name)
			{
				return true;
			}
		}
		return false;
	}

	private static bool W__dup102654(WI P_0)
	{
		if (!o__dup102562(P_0, WidgetTiles.Weather) && !o__dup102562(P_0, WidgetTiles.Air) && !o__dup102562(P_0, WidgetTiles.Sun))
		{
			return global::o.T.v__dup207(global::o.T.o__dup201(P_0.vB()));
		}
		return true;
	}

	private bool o__dup102563(WidgetTiles P_0)
	{
		if (!Ur.Any((Wf wf) => wf.Q().o() == IslandMode.Expanded && wf.Q().B() == CardPanel.Widgets) || !E__dup102646(cA).Contains(P_0))
		{
			return v__dup102602(P_0);
		}
		return true;
	}

	private bool v__dup102602(WidgetTiles P_0)
	{
		if (!v__dup102601(cA, P_0) || Ur.Any((Wf wf) => wf.VU == Occlusion.Fullscreen))
		{
			return false;
		}
		double totalSeconds = cf.Elapsed.TotalSeconds;
		string text = P_0.ToString();
		if (!Kq.TryGetValue(text, out (double, bool) value) || totalSeconds - value.Item1 >= 0.5)
		{
			value = (Kq[text] = (totalSeconds, !ZG.v__dup102228(text)));
		}
		return value.Item2;
	}

	private void Re()
	{
		cW.o(o__dup102563(WidgetTiles.Ping));
		ck.o__dup100371(o__dup102562(cA, WidgetTiles.Website));
		cB.o__dup100285(o__dup102562(cA, WidgetTiles.Currency) || ZG.o__dup102100());
		if ((o__dup102562(cA, WidgetTiles.ScreenTime) || o__dup102562(cA, WidgetTiles.PlayTime)) && Ur.Count > 0)
		{
			ZE zE = A__dup102735().W();
			bool flag = zE.k() || A__dup102735().R() || Ur.Any((Wf P_0) => P_0.W().k()) || ZW.o(zE.W(), zE.E());
			cX.o(zE.E(), zE.W(), flag, UT.o__dup101859().R());
		}
		else
		{
			cX.v();
		}
	}

	private bool Rt()
	{
		if (Ur.Any((Wf P_0) => P_0.Q().o() == IslandMode.Expanded && P_0.Q().B() == CardPanel.Widgets))
		{
			return E__dup102646(cA).Any((WidgetTiles P_0) =>
			{
				switch (P_0)
				{
				case WidgetTiles.Website:
				case WidgetTiles.Ping:
				case WidgetTiles.PlayTime:
				case WidgetTiles.ScreenTime:
				case WidgetTiles.Progress:
					return true;
				default:
					return false;
				}
			});
		}
		return false;
	}

	private XX Rw()
	{
		return new XX(cA.vm(), global::v.vU.o__dup587(cA.vV(), DateTimeOffset.Now.Offset), KK?.QHf, KK?.R__dup100707() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Um.o(), cA.vL(), cA.vy(), global::v.vZ.o(cA.vr()), cA.vT(), cA.vq(), cB.o__dup100282(), ck.o__dup100368(), cW.o(), cW.v(), cX.o(), global::v.vp.o__dup523(new _003C_003Ez__ReadOnlyArray<string>(new string[3]
		{
			cA.vV(),
			cA.vs(),
			cA.vY()
		}), DateTimeOffset.Now.Offset));
	}

	private void h__dup102748(double P_0)
	{
		bool flag = Ur.Any((Wf wf) => wf.Q().o() == IslandMode.Expanded && wf.Q().B() == CardPanel.Widgets);
		IY.o__dup101243(flag);
		Re();
		if (Ur.Any((Wf wf) => wf.VU == Occlusion.Fullscreen))
		{
			Xy.W__dup102334();
			return;
		}
		if ((flag && E__dup102646(cA).Contains(WidgetTiles.Photos)) || v__dup102601(cA, WidgetTiles.Photos))
		{
			Ra().o__dup100710(true, cA.vz());
		}
		I__dup102750(P_0);
	}

	private void x__dup102712(int P_0)
	{
		IReadOnlyList<global::v.vF> readOnlyList = global::v.vx.v__dup688(cA.vm());
		if (P_0 >= 0 && P_0 < readOnlyList.Count)
		{
			string RkC = readOnlyList[P_0].v();
			o__dup102564((IReadOnlyList<global::v.vF> readOnlyList2) => global::v.vx.v__dup687(readOnlyList2, RkC));
		}
	}

	private void Rf()
	{
		ZG.o__dup102209(cA, () => cA.vm(), o__dup102564);
	}

	private void o__dup102564(Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>> P_0)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			wI.o__dup100314(P_0(wI2.vm()));
			return wI;
		});
		H__dup102741();
	}

	private void RA()
	{
		ZG.o__dup102121(cA, () => cA.vL(), (string P_0) =>
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.t(P_0);
				return wI;
			});
			Q__dup102636(WidgetTiles.Note);
			H__dup102741();
		});
	}

	private void Rd()
	{
		ZG.o__dup102101(cA, cA.vT(), (string P_0, string P_1) => cB.o__dup100282().o__dup100011(P_0, P_1), (string P_0, string P_1) =>
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.A(P_0);
				wI.d(P_1);
				return wI;
			});
			Q__dup102636(WidgetTiles.Calculator);
			H__dup102741();
		});
	}

	private void p__dup102717(int P_0)
	{
		IReadOnlyList<global::v.va> readOnlyList = ck.o__dup100368();
		if (P_0 < 0 || P_0 >= readOnlyList.Count)
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(readOnlyList[P_0].v().ToString())
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zl() + ex.Message);
		}
	}

	private void RO()
	{
		string text = KK?.QHA;
		if (text == null)
		{
			v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj());
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZC() + ex.Message);
		}
	}

	private Task<XZ?> R__dup102622(WidgetTiles P_0)
	{
		TaskCompletionSource<XZ?> Rka = new TaskCompletionSource<XZ>(TaskCreationOptions.RunContinuationsAsynchronously);
		o__dup102487(() =>
		{
			try
			{
				Wf wf = A__dup102735();
				if (P_0 == WidgetTiles.Photos)
				{
					Ra().o__dup100710(true, cA.vz());
				}
				Rka.SetResult(wf.E().o__dup101517(P_0, l__dup102686(cf.Elapsed.TotalSeconds), DateTimeOffset.Now, M__dup102698(wf)));
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vct() + ex.Message);
				Rka.SetResult(null);
			}
		});
		return Rka.Task;
	}

	private void o__dup102565(Wf P_0, WidgetTiles P_1)
	{
		if (!global::v.vt.Qf.Contains(P_1))
		{
			return;
		}
		XZ xZ = ((P_1 == WidgetTiles.DayClock) ? D__dup102703(P_0) : P_0.E().o__dup101517(P_1, l__dup102686(cf.Elapsed.TotalSeconds), DateTimeOffset.Now, M__dup102698(P_0), KS));
		if ((object)xZ == null)
		{
			return;
		}
		string Rke = P_1.ToString();
		ZG.o__dup102113(Rke, xZ, P_0.O(), (double num, double num2) =>
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nv() + Rke + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcw());
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				List<WS> list = new List<WS>();
				list.AddRange(from wS in wI2.vG()
					where wS.v() != Rke
					select wS);
				list.Add(new WS(Rke, num, num2));
				wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
				return wI;
			});
			H__dup102741();
		});
	}

	private void RH()
	{
		ZG.o__dup102109(cA.vG(), (WS P_0) =>
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				List<WS> list = new List<WS>();
				list.AddRange(from wS in wI2.vG()
					select (!(wS.v() == P_0.v())) ? wS : P_0);
				wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
				return wI;
			});
		}, (string P_0) =>
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nv() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NR());
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				List<WS> list = new List<WS>();
				list.AddRange(from wS in wI2.vG()
					where wS.v() != P_0
					select wS);
				wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
				return wI;
			});
			H__dup102741();
		}, (string P_0, XW P_1) =>
		{
			o__dup102487(() =>
			{
				o__dup102566(P_0, P_1);
			});
		}, (string P_0, int P_1) =>
		{
			o__dup102487(() =>
			{
				v__dup102603(P_0, P_1);
			});
		}, (string P_0) =>
		{
			o__dup102487(() =>
			{
				cH.Enqueue((WI wI2) =>
				{
					WI wI = wI2.Qa();
					wI.c(global::o.Y.o__dup242(P_0));
					return wI;
				});
				H__dup102741();
			});
		});
		Ks.Clear();
		Kb = null;
		KV?.Dispose();
		KV = null;
		WidgetTiles[] array = (from P_0 in cA.vG()
			select Enum.TryParse<WidgetTiles>(P_0.v(), out var result) ? result : WidgetTiles.None into P_0
			where P_0 != WidgetTiles.None
			select P_0).ToArray();
		if (array.Length != 0)
		{
			int num = (int)(array.Min((WidgetTiles P_0) => o__dup102567(P_0, true)) * 1000.0);
			KV = new Timer(delegate
			{
				U__dup102743();
			}, null, num, num);
		}
		Xy.QUH = U__dup102743;
		XY.o__dup102087(U__dup102743);
		H__dup102741();
	}

	private void o__dup102566(string P_0, XW P_1)
	{
		if (Ur.Count != 0)
		{
			switch (P_1.o())
			{
			case IslandHit.WidgetSettings:
				v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj());
				return;
			case IslandHit.TimerToggle:
			case IslandHit.TimerReset:
			case IslandHit.TimerShorter:
			case IslandHit.TimerLonger:
			case IslandHit.TodoToggle:
			case IslandHit.TodoAdd:
			case IslandHit.PhotoOpen:
			case IslandHit.NoteOpen:
			case IslandHit.CalcOpen:
			case IslandHit.SiteOpen:
				v__dup102592(A__dup102735(), P_1, 0f, 0f);
				Ks.Remove(P_0);
				H__dup102741();
				return;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZM());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.o());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZD());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private void v__dup102603(string P_0, int P_1)
	{
		if (!(P_0 != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF()) && P_1 != 0)
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.l(global::o.Y.o__dup241(wI2.vn(), P_1));
				return wI;
			});
			H__dup102741();
		}
	}

	private XZ? D__dup102703(Wf P_0)
	{
		return P_0.E().o__dup101463(DateTimeOffset.Now, M__dup102698(P_0), cA.vn(), cA.vJ());
	}

	private static double o__dup102567(WidgetTiles P_0, bool P_1)
	{
		int num;
		switch (P_0)
		{
		case WidgetTiles.Stats:
			num = 1;
			break;
		case WidgetTiles.Timer:
			num = (P_1 ? 1 : 20);
			break;
		case WidgetTiles.Clock:
			num = 5;
			break;
		case WidgetTiles.DayClock:
			num = 1;
			break;
		case WidgetTiles.Ping:
			num = 2;
			break;
		case WidgetTiles.Website:
		case WidgetTiles.PlayTime:
		case WidgetTiles.ScreenTime:
			num = 30;
			break;
		case WidgetTiles.Countdown:
		case WidgetTiles.Sun:
		case WidgetTiles.Progress:
			num = 60;
			break;
		case WidgetTiles.Currency:
		case WidgetTiles.Air:
			num = 300;
			break;
		default:
			num = 20;
			break;
		}
		return num;
	}

	private void I__dup102750(double P_0)
	{
		if (cA.vG().Count == 0 || Ur.Count == 0)
		{
			return;
		}
		bool flag = !cA.vG().Any((WS wS) => wS.v() != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF() && Enum.TryParse<WidgetTiles>(wS.v(), out var result2) && v__dup102602(result2));
		if (flag)
		{
			Xy.W__dup102334();
		}
		Xc xc;
		if (XH.R(cA.p()))
		{
			xc = ((flag && (object)KY != null) ? KY : Xy.o__dup102323(P_0));
		}
		else
		{
			xc = null;
		}
		if ((object)xc != KY)
		{
			KY = xc;
			Ks.Clear();
		}
		Wf wf = A__dup102735();
		bool flag2 = (object)xc != null && !flag && Xy.o__dup102322();
		if (flag2)
		{
			XY.o__dup102088(F__dup102708(wf));
		}
		else
		{
			Rc();
		}
		RU();
		XF? xF = null;
		foreach (WS item in cA.vG())
		{
			if (!Enum.TryParse<WidgetTiles>(item.v(), out var result))
			{
				continue;
			}
			if (!v__dup102602(result))
			{
				Ki.Add(item.v());
				continue;
			}
			if (Ki.Remove(item.v()))
			{
				Ks.Remove(item.v());
				if (result == WidgetTiles.DayClock)
				{
					Kb = null;
				}
			}
			if (result == WidgetTiles.DayClock)
			{
				o__dup102568(wf, P_0);
				continue;
			}
			Xc xc2 = (flag2 ? KL.GetValueOrDefault(item.v()) : null);
			if (((object)xc2 == null || !Ky.Remove(item.v())) && Ks.TryGetValue(item.v(), out var value) && P_0 - value < o__dup102567(result, cw.W()))
			{
				continue;
			}
			Ks[item.v()] = P_0;
			XF valueOrDefault = xF.GetValueOrDefault();
			if (!xF.HasValue)
			{
				valueOrDefault = l__dup102686(P_0);
				xF = valueOrDefault;
			}
			try
			{
				if ((object)xc != null && ZG.o__dup102105(item.v(), out (int, int) origin))
				{
					SKSize sKSize = wf.E().b();
					float num = M__dup102698(wf) * KS;
					wf.E().v__dup101666(new SKPointI(origin.Item1, origin.Item2));
					wf.E().QHq = xc2 ?? Xy.o__dup102327(xc, SKRectI.Create(origin.Item1, origin.Item2, (int)(sKSize.Width * num), (int)(sKSize.Height * num)));
				}
				XZ xZ = wf.E().o__dup101517(result, xF.Value, DateTimeOffset.Now, M__dup102698(wf), KS);
				if ((object)xZ != null)
				{
					ZG.o__dup102112(item.v(), xZ);
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZM() + item.v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			}
			finally
			{
				wf.E().QHq = null;
			}
		}
	}

	private void o__dup102568(Wf P_0, double P_1)
	{
		if (Ks.TryGetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF(), out var value) && P_1 - value < o__dup102567(WidgetTiles.DayClock, false))
		{
			return;
		}
		Ks[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF()] = P_1;
		global::o.Y.o value2 = global::o.Y.o__dup239(DateTimeOffset.Now, global::o.K.o__dup104(), CultureInfo.CurrentCulture);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
		defaultInterpolatedStringHandler.AppendFormatted(cA.vn());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
		defaultInterpolatedStringHandler.AppendFormatted(cA.vJ());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
		defaultInterpolatedStringHandler.AppendFormatted(M__dup102698(P_0));
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (text == Kb)
		{
			return;
		}
		try
		{
			XZ xZ = D__dup102703(P_0);
			if ((object)xZ != null)
			{
				ZG.o__dup102112(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF(), xZ);
				Kb = text;
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zx() + ex.Message);
		}
	}

	private Dictionary<string, Zc> F__dup102708(Wf P_0)
	{
		SKSize sKSize = P_0.E().b();
		float num = M__dup102698(P_0) * KS;
		int num2 = (int)(16f * num);
		Dictionary<string, Zc> dictionary = new Dictionary<string, Zc>(StringComparer.Ordinal);
		foreach (WS item in cA.vG())
		{
			if (item.v() != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF() && !Ki.Contains(item.v()) && ZG.o__dup102105(item.v(), out (int, int) origin))
			{
				dictionary[item.v()] = new Zc
				{
					vrd = origin.Item1 - num2,
					vrO = origin.Item2 - num2,
					vrH = origin.Item1 + (int)(sKSize.Width * num) + num2,
					vrU = origin.Item2 + (int)(sKSize.Height * num) + num2
				};
			}
		}
		return dictionary;
	}

	private void RU()
	{
		Dictionary<string, Xc> dictionary = XY.v();
		if (dictionary == null)
		{
			return;
		}
		foreach (var (text2, value) in dictionary)
		{
			if (KL.Remove(text2, out Xc value2))
			{
				value2.v().Dispose();
			}
			KL[text2] = value;
			Ky.Add(text2);
		}
	}

	private void Rc()
	{
		Dictionary<string, Xc> dictionary = XY.v();
		if (dictionary != null)
		{
			foreach (Xc value in dictionary.Values)
			{
				value.v().Dispose();
			}
		}
		foreach (Xc value2 in KL.Values)
		{
			value2.v().Dispose();
		}
		KL.Clear();
		Ky.Clear();
	}

	private void Rh()
	{
		Ks.Clear();
		Kb = null;
	}

	private void RI()
	{
		cH.Enqueue((WI P_0) =>
		{
			WI wI = P_0.Qa();
			wI.o__dup100315(Array.Empty<WS>());
			return wI;
		});
		H__dup102741();
	}

	private void Q__dup102636(WidgetTiles P_0)
	{
		Ks.Remove(P_0.ToString());
	}

	private void Ru()
	{
		KV?.Dispose();
		KK?.Dispose();
	}

	static Ww()
	{
		string environmentVariable = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZI());
		string text = ((environmentVariable == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eo()) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eo() : ((!(environmentVariable == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY())) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY()));
		uL = text;
		uy = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zu()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();
		SU = new Lazy<Xf>(BN.N);
		KU = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ev()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();
		KS = ((float.TryParse(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZS()), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 0.5f && result < 4f) ? result : 1.25f);
	}

	[CompilerGenerated]
	private void RS()
	{
		hf = true;
		H__dup102741();
	}

	[CompilerGenerated]
	private void RK()
	{
		hf = true;
		H__dup102741();
	}

	[CompilerGenerated]
	private void RV()
	{
		o__dup102487(() =>
		{
			foreach (Wf item in Ur)
			{
				CaptureKind? captureKind = item.Q().vR();
				if (captureKind.HasValue)
				{
					CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
					item.Q().o(Ul.o__dup100237(valueOrDefault).Count, item.E().E__dup101748());
				}
			}
		});
	}

	[CompilerGenerated]
	private void Rs()
	{
		foreach (Wf item in Ur)
		{
			CaptureKind? captureKind = item.Q().vR();
			if (captureKind.HasValue)
			{
				CaptureKind valueOrDefault = captureKind.GetValueOrDefault();
				item.Q().o(Ul.o__dup100237(valueOrDefault).Count, item.E().E__dup101748());
			}
		}
	}

	[CompilerGenerated]
	private kF RY()
	{
		return new kF(Ux.o__dup100841(), Ux.v__dup100861(), Ux.R__dup100866());
	}

	[CompilerGenerated]
	private void o__dup102569(Zc P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(P_0.vrd);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.vrO);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.o());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.v());
		string Rkr = defaultInterpolatedStringHandler.ToStringAndClear();
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			wI.q(Rkr);
			return wI;
		});
		H__dup102741();
	}

	[CompilerGenerated]
	private void RL()
	{
		Up?.p();
	}

	[CompilerGenerated]
	private void o__dup102570(Task P_0)
	{
		Volatile.Write(ref Ut, 0);
		H__dup102741();
	}

	[CompilerGenerated]
	private double Ry()
	{
		return cf.Elapsed.TotalSeconds;
	}

	[CompilerGenerated]
	private double Rr()
	{
		return cf.Elapsed.TotalSeconds;
	}

	[CompilerGenerated]
	private void v__dup102604(uint P_0)
	{
		cc = true;
		hH = 0.0;
		H__dup102741();
	}

	[CompilerGenerated]
	private void RT()
	{
		cc = true;
		hH = 0.0;
		H__dup102741();
	}

	[CompilerGenerated]
	private void Rq()
	{
		hA = false;
	}

	[CompilerGenerated]
	private void Ri()
	{
		Uj.R__dup100430();
	}

	[CompilerGenerated]
	private void Rb()
	{
		KR?.C();
	}

	[CompilerGenerated]
	private void Rj()
	{
		ks.E();
		Zt.E();
		o__dup102487(() =>
		{
			ZG.R__dup102257(cA, i__dup102763(), o__dup102508);
		});
		ZG.o__dup102169(() =>
		{
			UL = true;
			if (KU)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZK());
			}
			H__dup102741();
		});
	}

	[CompilerGenerated]
	private void Rn()
	{
		ZG.R__dup102257(cA, i__dup102763(), o__dup102508);
	}

	[CompilerGenerated]
	private void RJ()
	{
		UL = true;
		if (KU)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZK());
		}
		H__dup102741();
	}

	[CompilerGenerated]
	private void Rm()
	{
		o__dup102487(c__dup102745);
	}

	[CompilerGenerated]
	private void Rz()
	{
		hN = true;
		ut = 0.0;
		H__dup102741();
	}

	[CompilerGenerated]
	private void RG()
	{
		o__dup102487(() =>
		{
			if (cA.B() && !h__dup102747())
			{
				o__dup102501(HudKind.Brightness, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		});
	}

	[CompilerGenerated]
	private void RP()
	{
		if (cA.B() && !h__dup102747())
		{
			o__dup102501(HudKind.Brightness, Uy.l(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
	}

	[CompilerGenerated]
	private void v__dup102605(BluetoothEvent P_0, kW P_1)
	{
		o__dup102487(() =>
		{
			o__dup102498(P_0, P_1);
		});
	}

	[CompilerGenerated]
	private void Qo()
	{
		if (cA.W() && !Sy.k())
		{
			Ub.R();
		}
	}

	[CompilerGenerated]
	private void Qv()
	{
		ci = ci.v(vW__dup102777());
	}

	[CompilerGenerated]
	private void QR()
	{
		cT = 0f;
	}

	[CompilerGenerated]
	private void QQ()
	{
		cP = 0f;
	}

	[CompilerGenerated]
	private void o__dup102571(IReadOnlyList<QE> P_0)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			wI.o__dup100319(P_0);
			return wI;
		});
		H__dup102741();
	}

	[CompilerGenerated]
	private void QE()
	{
		v__dup102594(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zs());
	}

	[CompilerGenerated]
	private bool N__dup102684(string P_0)
	{
		return EE.o(P_0, from wU in cA.Rh()
			select wU.R(), Bn.vDH.Select((BJ bJ) => bJ.Q()));
	}

	[CompilerGenerated]
	private void v__dup102606(string P_0, string P_1, string P_2)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			List<WU> list = new List<WU>();
			list.AddRange(from wU in wI2.Rh()
				where wU.R() != P_1
				select wU);
			list.Add(new WU(P_0, P_1, P_2));
			wI.o__dup100318(new _003C_003Ez__ReadOnlyList<WU>(list));
			return wI;
		});
		H__dup102741();
	}

	[CompilerGenerated]
	private void QW()
	{
		Q__dup102636(WidgetTiles.Website);
		H__dup102741();
	}

	[CompilerGenerated]
	private void Qk()
	{
		Q__dup102636(WidgetTiles.Currency);
		H__dup102741();
	}

	[CompilerGenerated]
	private void QB()
	{
		hl = true;
		H__dup102741();
	}

	[CompilerGenerated]
	private void QX()
	{
		hC = true;
		H__dup102741();
	}

	[CompilerGenerated]
	private void o__dup102572(Qo P_0)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			wI.s(P_0.v__dup378());
			wI.E(P_0.R__dup386());
			return wI;
		});
		H__dup102741();
	}

	[CompilerGenerated]
	private void R__dup102623(Wf P_0, int P_1)
	{
		C__dup102692(P_1);
	}

	[CompilerGenerated]
	private bool g__dup102722(int P_0)
	{
		return SD.v(P_0);
	}

	[CompilerGenerated]
	private void Q__dup102637(Wf P_0, int P_1)
	{
		int num = E__dup102644(P_1);
		if (num >= 0)
		{
			Bc.v__dup100025(ci.o(vW__dup102777(), co.QHU[num].v()));
		}
	}

	[CompilerGenerated]
	private void x__dup102713(Wf P_0)
	{
		if (!o__dup102474(P_0))
		{
			B__dup102664(P_0);
		}
	}

	[CompilerGenerated]
	private void R__dup102624(global::o.P P_0)
	{
		cH.Enqueue((WI wI2) =>
		{
			hu.o__dup430(P_0.R(), P_0.Q(), P_0.E());
			s__dup102756();
			WI wI = wI2.Qa();
			wI.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(hu.o__dup429().ToArray()));
			return wI;
		});
	}

	[CompilerGenerated]
	private void QZ()
	{
		o__dup102487(() =>
		{
			E__dup102643(false);
		});
	}

	[CompilerGenerated]
	private void QN()
	{
		E__dup102643(false);
	}

	[CompilerGenerated]
	private WI k__dup102661(WI P_0)
	{
		WI wI = P_0.Qa();
		wI.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(hu.o__dup429().ToArray()));
		return wI;
	}

	[CompilerGenerated]
	private void o__dup102573(object? P_0)
	{
		H__dup102741();
	}

	[CompilerGenerated]
	private void v__dup102607(XQ P_0)
	{
		P_0.c(cw.k());
	}

	[CompilerGenerated]
	private bool o__dup102574(Bm P_0)
	{
		return P_0.v().v() == hE.D__dup101191();
	}

	[CompilerGenerated]
	private void Ql()
	{
		o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZY()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZL()), null, Uy.l() + 6f, NoticeGlyph.Warning);
	}

	[CompilerGenerated]
	private global::R.Ro QC()
	{
		return SL.v();
	}

	[CompilerGenerated]
	private string QM()
	{
		return SL.R__dup100775();
	}

	[CompilerGenerated]
	private void QD()
	{
		o__dup102487(Rk__dup102832);
	}

	[CompilerGenerated]
	private void QF()
	{
		o__dup102487(RI);
	}

	[CompilerGenerated]
	private IReadOnlyList<string> Qx()
	{
		List<string> list = new List<string>();
		list.AddRange(from P_0 in cg.R__dup102038()
			select P_0.v());
		list.AddRange(Bx.k());
		return WF.o__dup152(new _003C_003Ez__ReadOnlyList<string>(list));
	}

	[CompilerGenerated]
	private bool Qp()
	{
		if (!Ub.v__dup100060())
		{
			return Sy.k();
		}
		return true;
	}

	[CompilerGenerated]
	private void v__dup102608(object? P_0)
	{
		Interlocked.Exchange(ref hn, 0);
		try
		{
			WI.o__dup100323(() => Volatile.Read(in cA));
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zy() + ex.Message);
		}
	}

	[CompilerGenerated]
	private WI Qg()
	{
		return Volatile.Read(in cA);
	}

	[CompilerGenerated]
	private void B__dup102668(WI P_0)
	{
		Interlocked.Exchange(ref cO, P_0);
		H__dup102741();
	}

	[CompilerGenerated]
	private bool Qa()
	{
		return hJ;
	}

	[CompilerGenerated]
	private void Qe()
	{
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zr());
		if (!cA.D())
		{
			o__dup102487(P__dup102771);
		}
	}

	[CompilerGenerated]
	internal static Rect Qt()
	{
		nint num = ZV.o__dup100931(0, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT(), null);
		nint num2 = ((num == 0) ? 0 : ZV.o__dup100931(num, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zq(), null));
		if (num2 != 0 && ZV.o__dup100941(num2, out Zc zc))
		{
			return new Rect(zc.vrd, zc.vrO, zc.vrH - zc.vrd, zc.vrU - zc.vrO);
		}
		int num3 = ZV.Q__dup100984(0);
		int num4 = ZV.Q__dup100984(1);
		return new Rect(num3 - 260, num4 - 48, 250.0, 44.0);
	}

	[CompilerGenerated]
	private kq Qw()
	{
		return new kq(UT.o__dup101859(), cZ.o__dup101060(), cA.vW() && !Sy.k(), IR);
	}

	[CompilerGenerated]
	private void Qf()
	{
		cH.Enqueue((WI P_0) =>
		{
			WI wI = P_0.Qa();
			wI.d(true);
			return wI;
		});
		H__dup102741();
	}

	[CompilerGenerated]
	private void u__dup102752(double P_0)
	{
		UT.o__dup101864(P_0);
	}

	[CompilerGenerated]
	private void R__dup102625(XQ P_0)
	{
		P_0.c(cw.k());
	}

	[CompilerGenerated]
	private void QA()
	{
		o__dup102487(() =>
		{
			if (cC.o__dup101251().v())
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RV() + (cC.Z() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rs()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zi());
			}
		});
	}

	[CompilerGenerated]
	private void Qd()
	{
		if (cC.o__dup101251().v())
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RV() + (cC.Z() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RY() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rs()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zi());
		}
	}

	[CompilerGenerated]
	private bool p__dup102718(Wf P_0)
	{
		if (!P_0.H())
		{
			if (!P_0.Q().W() || !Eg.R(cA.Qdn))
			{
				if (P_0.Q().o() == IslandMode.Expanded && P_0.Q().B() == CardPanel.Widgets)
				{
					return E__dup102646(cA).Contains(WidgetTiles.Stats);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	internal static double o__dup102575(long P_0, long P_1)
	{
		return (double)(P_1 - P_0) * 1000.0 / (double)Stopwatch.Frequency;
	}

	[CompilerGenerated]
	private WI QO()
	{
		return Volatile.Read(in cA);
	}

	[CompilerGenerated]
	internal static void o__dup102576(string P_0, string P_1, byte[]? icon, ref m P_3)
	{
		if (P_3.RQb.Count < 48 && P_3.RQj.Add(P_0))
		{
			string text = P_3.RQb.Count.ToString(CultureInfo.InvariantCulture);
			P_3.RQb.Add(new R(new DeckAction(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zb() + text, P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zj(), text), P_0, icon));
		}
	}

	[CompilerGenerated]
	private void o__dup102577(WZ P_0)
	{
		o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BR()), Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zn(), P_0.o(), Wk.o__dup165(P_0.v()), WN.o__dup212(P_0.R())), null, 0f, NoticeGlyph.Media);
	}

	[CompilerGenerated]
	private void a__dup102727(int P_0)
	{
		o__dup102528(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZJ(), 12), (P_0 == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zz()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zm(), P_0), null, 0f, NoticeGlyph.Warning);
	}

	[CompilerGenerated]
	private void l__dup102689(string P_0)
	{
		o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WO()), P_0, null, 0f, NoticeGlyph.Warning);
	}

	[CompilerGenerated]
	private void R__dup102626(string P_0, string? error)
	{
		if (error != null)
		{
			o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZG()), error, null, 0f, NoticeGlyph.Warning);
			return;
		}
		uE.Enqueue((P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WO()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wk()));
		H__dup102741();
	}

	[CompilerGenerated]
	private bool C__dup102694(string P_0)
	{
		return EP.o__dup592(cA.K(), P_0) != null;
	}

	[CompilerGenerated]
	private void M__dup102699(string P_0)
	{
		uR.Enqueue(P_0);
		H__dup102741();
	}

	[CompilerGenerated]
	private void D__dup102704(string P_0)
	{
		uQ.Enqueue(P_0);
		H__dup102741();
	}

	[CompilerGenerated]
	private void F__dup102709(string P_0)
	{
		o__dup102528(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BB()), P_0, null, 0f, NoticeGlyph.Chart);
	}

	[CompilerGenerated]
	private void x__dup102714(string P_0)
	{
		uv.Enqueue(P_0);
		H__dup102741();
	}

	[CompilerGenerated]
	private void p__dup102719(string P_0)
	{
		uk.Enqueue(P_0);
		H__dup102741();
	}

	[CompilerGenerated]
	private void QH()
	{
		uZ = co.QHU.ToArray();
	}

	[CompilerGenerated]
	private void QU()
	{
		try
		{
			IReadOnlyList<ko> REh = kv.o__dup101907();
			IReadOnlyList<ko> REI = kv.v__dup101910();
			o__dup102487(() =>
			{
				o__dup102533(REh, REI);
			});
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZP() + ex.Message);
		}
		finally
		{
			Volatile.Write(ref uV, 0);
		}
	}

	[CompilerGenerated]
	private void Qc()
	{
		bool? flag = Bo.Q();
		if (flag.HasValue)
		{
			bool valueOrDefault = flag == true;
			uD = valueOrDefault;
			H__dup102741();
		}
	}

	[CompilerGenerated]
	private void v__dup102609(Task P_0)
	{
		H__dup102741();
	}

	[CompilerGenerated]
	private void Q__dup102638(XQ P_0)
	{
		P_0.A(uX.v__dup407() > 0);
	}

	[CompilerGenerated]
	private void Qh()
	{
		WI wI = cA.Qa();
		wI.vR(!cA.RO());
		Q__dup102635(wI);
		Sd = vJ__dup102820();
		Sf?.p();
	}

	[CompilerGenerated]
	private IReadOnlyList<BU> QI()
	{
		return uZ;
	}

	[CompilerGenerated]
	private void Qu()
	{
		Wh wh = Rv__dup102827().X();
		wh.o(true);
		o__dup102540(wh);
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.No());
	}

	[CompilerGenerated]
	private void QS()
	{
		KW = true;
	}

	[CompilerGenerated]
	private void QK()
	{
		ZV.v__dup100961(A__dup102735().o__dup100114().o(), 16u, 0, 0);
	}

	[CompilerGenerated]
	private void o__dup102578(object P_0, FileSystemEventArgs P_1)
	{
		KZ = true;
		H__dup102741();
	}

	[CompilerGenerated]
	private void o__dup102579(object P_0, RenamedEventArgs P_1)
	{
		KZ = true;
		H__dup102741();
	}

	[CompilerGenerated]
	private bool g__dup102723(Wf P_0)
	{
		return !Ur.Contains(P_0);
	}

	[CompilerGenerated]
	private bool a__dup102728(Wf P_0)
	{
		if (!P_0.v().t() && Kc.TryGetValue(P_0, out B value) && value.R().Count == 0)
		{
			return value.o() == P_0.v().A();
		}
		return false;
	}

	[CompilerGenerated]
	private void v__dup102610(Action P_0)
	{
		o__dup102487(() =>
		{
			P_0();
			hf = true;
			Q__dup102636(WidgetTiles.Photos);
		});
	}

	[CompilerGenerated]
	private IReadOnlyList<global::v.vF> QV()
	{
		return cA.vm();
	}

	[CompilerGenerated]
	private string Qs()
	{
		return cA.vL();
	}

	[CompilerGenerated]
	private void g__dup102724(string P_0)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			wI.t(P_0);
			return wI;
		});
		Q__dup102636(WidgetTiles.Note);
		H__dup102741();
	}

	[CompilerGenerated]
	private double? Q__dup102639(string P_0, string P_1)
	{
		return cB.o__dup100282().o__dup100011(P_0, P_1);
	}

	[CompilerGenerated]
	private void E__dup102647(string P_0, string P_1)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			wI.A(P_0);
			wI.d(P_1);
			return wI;
		});
		Q__dup102636(WidgetTiles.Calculator);
		H__dup102741();
	}

	[CompilerGenerated]
	private void o__dup102580(WS P_0)
	{
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			List<WS> list = new List<WS>();
			list.AddRange(from wS in wI2.vG()
				select (!(wS.v() == P_0.v())) ? wS : P_0);
			wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
			return wI;
		});
	}

	[CompilerGenerated]
	private void a__dup102729(string P_0)
	{
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nv() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NR());
		cH.Enqueue((WI wI2) =>
		{
			WI wI = wI2.Qa();
			List<WS> list = new List<WS>();
			list.AddRange(from wS in wI2.vG()
				where wS.v() != P_0
				select wS);
			wI.o__dup100315(new _003C_003Ez__ReadOnlyList<WS>(list));
			return wI;
		});
		H__dup102741();
	}

	[CompilerGenerated]
	private void v__dup102611(string P_0, XW P_1)
	{
		o__dup102487(() =>
		{
			o__dup102566(P_0, P_1);
		});
	}

	[CompilerGenerated]
	private void R__dup102627(string P_0, int P_1)
	{
		o__dup102487(() =>
		{
			v__dup102603(P_0, P_1);
		});
	}

	[CompilerGenerated]
	private void e__dup102732(string P_0)
	{
		o__dup102487(() =>
		{
			cH.Enqueue((WI wI2) =>
			{
				WI wI = wI2.Qa();
				wI.c(global::o.Y.o__dup242(P_0));
				return wI;
			});
			H__dup102741();
		});
	}

	[CompilerGenerated]
	private void R__dup102628(object? P_0)
	{
		U__dup102743();
	}

	[CompilerGenerated]
	private bool v__dup102612(WS P_0)
	{
		if (P_0.v() != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF() && Enum.TryParse<WidgetTiles>(P_0.v(), out var result))
		{
			return v__dup102602(result);
		}
		return false;
	}
}
