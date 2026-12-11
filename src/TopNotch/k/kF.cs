using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using N;
using Q;
using SkiaSharp;
using W;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage;
using Windows.Storage.Streams;
using Z;

namespace k;

internal  struct kF(QM P_0, kp P_1, kp P_2) : IEquatable<kF>
{
	[CompilerGenerated]
	private  QM Gh = P_0;

	[CompilerGenerated]
	private  kp GI = P_1;

	[CompilerGenerated]
	private  kp Gu = P_2;

	[SpecialName]
	[CompilerGenerated]
	public QM o()
	{
		return Gh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(QM P_0)
	{
		Gh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kp v()
	{
		return GI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kp P_0)
	{
		GI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kp R()
	{
		return Gu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(kp P_0)
	{
		Gu = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fR());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fQ());
		P_0.Append(o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fE());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fW());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kF P_0, kF P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kF P_0, kF P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<QM>.Default.GetHashCode(Gh) * -1521134295 + EqualityComparer<kp>.Default.GetHashCode(GI)) * -1521134295 + EqualityComparer<kp>.Default.GetHashCode(Gu);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is kF)
		{
			return Equals((kF)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(kF P_0)
	{
		if (EqualityComparer<QM>.Default.Equals(Gh, P_0.Gh) && EqualityComparer<kp>.Default.Equals(GI, P_0.GI))
		{
			return EqualityComparer<kp>.Default.Equals(Gu, P_0.Gu);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out QM P_0, out kp P_1, out kp P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
internal sealed class kf : IDisposable
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string Rdo;

		[CompilerGenerated]
		private  string Rdv;

		[CompilerGenerated]
		private  int RdR;

		[CompilerGenerated]
		private  int RdQ;

		[CompilerGenerated]
		private Type Qck
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(string P_0, string P_1, int P_2, int P_3)
		{
			Rdo = P_0;
			Rdv = P_1;
			RdR = P_2;
			RdQ = P_3;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return Rdo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100654(string P_0)
		{
			Rdo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R()
		{
			return Rdv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(string P_0)
		{
			Rdv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Q()
		{
			return RdR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100655(int P_0)
		{
			RdR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int E()
		{
			return RdQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(int P_0)
		{
			RdQ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhD());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup100656(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup100656(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ly());
			P_0.Append((object?)v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUe());
			P_0.Append((object?)R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
			P_0.Append(E().ToString());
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
			return (((EqualityComparer<Type>.Default.GetHashCode(Qck) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Rdo)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Rdv)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RdR)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RdQ);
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
				if ((object)P_0 != null && Qck == P_0.Qck && EqualityComparer<string>.Default.Equals(Rdo, P_0.Rdo) && EqualityComparer<string>.Default.Equals(Rdv, P_0.Rdv) && EqualityComparer<int>.Default.Equals(RdR, P_0.RdR))
				{
					return EqualityComparer<int>.Default.Equals(RdQ, P_0.RdQ);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o W()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			Rdo = P_0.Rdo;
			Rdv = P_0.Rdv;
			RdR = P_0.RdR;
			RdQ = P_0.RdQ;
		}

		[CompilerGenerated]
		public void o__dup100657(out string P_0, out string P_1, out int P_2, out int P_3)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
		}
	}

	private sealed record Stored(string Text, DateTimeOffset At, bool Pinned, string? ImagePath = null, int Width = 0, int Height = 0, List<string>? Files = null, List<string>? Folders = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhF());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fq());
			builder.Append((object?)Text);
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fb());
			builder.Append(At.ToString());
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fj());
			builder.Append(Pinned.ToString());
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fn());
			builder.Append((object?)ImagePath);
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
			builder.Append(Width.ToString());
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
			builder.Append(Height.ToString());
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fJ());
			builder.Append(Files);
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fm());
			builder.Append(Folders);
			return true;
		}
	}

	[CompilerGenerated]
	private static class R
	{
		public static Func<string, uint> RdE;

		public static Func<string, bool> RdW;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Q
	{
		public static readonly Q Rdk = new Q();

		public static Func<uint, bool> RdB;

		public static Func<uint, bool> RdX;

		public static Func<kw, bool> RdZ;

		public static Func<string, bool> RdN;

		public static Func<string, bool> Rdl;

		public static Func<OcrLine, string> RdC;

		public static Func<kw, bool> RdM;

		public static Predicate<kw> RdD;

		public static Func<Stored, bool> RdF;

		public static Func<kw, bool> Rdx;

		public static Func<kw, Stored> Rdp;

		internal bool o(uint P_0)
		{
			if (P_0 != 0)
			{
				return ZV.v__dup100973(P_0);
			}
			return false;
		}

		internal bool v(uint P_0)
		{
			if (P_0 != 0)
			{
				return ZV.v__dup100973(P_0);
			}
			return false;
		}

		internal bool o(kw P_0)
		{
			return P_0.E();
		}

		internal bool o(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal bool v(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal string o(OcrLine P_0)
		{
			return P_0.Text;
		}

		internal bool v(kw P_0)
		{
			return !P_0.E();
		}

		internal bool R(kw P_0)
		{
			return !P_0.E();
		}

		internal bool o(Stored P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0.Text);
		}

		internal bool Q__dup100731(kw P_0)
		{
			return P_0.E();
		}

		internal Stored E(kw P_0)
		{
			return new Stored(P_0.v(), P_0.Q(), P_0.E(), P_0.QOG, P_0.k(), P_0.B(), P_0.QOP?.ToList(), P_0.QHo?.ToList());
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public List<string> Rdg;

		public o Rda;

		public string Rde;

		public o Rdt;

		public kf Rdw;

		internal void o()
		{
			Rdw.o__dup100631(Rda);
		}

		internal void v()
		{
			Rdw.v(Rde);
		}

		internal void R()
		{
			Rdw.o__dup100631(Rdt);
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public List<string> Rdf;

		public E RdA;

		internal void o()
		{
			RdA.Rdw.o__dup100626(RdA.Rdg, Rdf);
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public string Rdd;

		internal bool o(kw P_0)
		{
			if (P_0.E())
			{
				return P_0.v() == Rdd;
			}
			return false;
		}

		internal bool v(kw P_0)
		{
			return P_0.v() == Rdd;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public o RdO;

		internal bool o(kw P_0)
		{
			if (P_0.E())
			{
				return P_0.v() == RdO.v();
			}
			return false;
		}

		internal bool v(kw P_0)
		{
			return P_0.v() == RdO.v();
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public string RdH;

		internal bool o(kw P_0)
		{
			return P_0.QOG == RdH;
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public string RdU;

		internal bool o(kw P_0)
		{
			if (P_0.E())
			{
				return P_0.v() == RdU;
			}
			return false;
		}

		internal bool v(kw P_0)
		{
			return P_0.v() == RdU;
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public IReadOnlyList<string> Rdc;

		public Action<Action> Rdh;

		public kf RdI;

		public kw Rdu;

		internal void o()
		{
			List<string> RdS = Rdc.Where((string P_0) => File.Exists(P_0) || Directory.Exists(P_0)).ToList();
			Rdh(() =>
			{
				RdI.o__dup100635(Rdu, RdS);
			});
		}
	}

	[CompilerGenerated]
	private sealed class l
	{
		public List<string> RdS;

		public N RdK;

		internal void o()
		{
			RdK.RdI.o__dup100635(RdK.Rdu, RdS);
		}
	}

	private const int Pr = 20000;

	private const int PT = 80;

	private const int Pq = 50;

	private static readonly TimeSpan Pi = TimeSpan.FromSeconds(1L);

	private static readonly string[] Pb = new string[2]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ad()
	};

	private readonly uint Pj = ZV.R__dup100980(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AW());

	private const int Pn = 60000000;

	private const string PJ = "\u0001image:";

	private readonly uint Pm = ZV.R__dup100980(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ak());

	private readonly uint Pz = ZV.R__dup100980(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AB());

	private readonly List<kw> PG = new List<kw>();

	private readonly uint[] PP;

	private readonly Timer voo;

	private readonly object vov = new object();

	private IReadOnlyList<Stored>? voR;

	private nint voQ;

	private bool voE;

	[CompilerGenerated]
	private int voW = 12;

	[CompilerGenerated]
	private TimeSpan vok = TimeSpan.FromHours(10);

	private volatile bool voB = true;

	[CompilerGenerated]
	private Action? voX;

	[CompilerGenerated]
	private Action? voZ;

	[CompilerGenerated]
	private string? voN;

	private Action<Action>? vol;

	private int voC;

	private volatile bool voM;

	private const int voD = 10;

	private const int voF = 15;

	private const string vox = "\u0001files:";

	private const int vop = 14;

	private bool vog;

	public string? QHR
	{
		[CompilerGenerated]
		get
		{
			return voN;
		}
		[CompilerGenerated]
		private set
		{
			voN = value;
		}
	}

	private static ReadOnlySpan<byte> QHQ => new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 };

	private static ReadOnlySpan<byte> QHE => "IEND"u8;

	[SpecialName]
	private static string o__dup100619()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ao());
	}

	[SpecialName]
	private static string v()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Av());
	}

	[SpecialName]
	[CompilerGenerated]
	public int R__dup100637()
	{
		return voW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100620(int P_0)
	{
		voW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan Q__dup100641()
	{
		return vok;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100621(TimeSpan P_0)
	{
		vok = P_0;
	}

	[SpecialName]
	public bool E__dup100645()
	{
		return voB;
	}

	[SpecialName]
	public void o__dup100622(bool P_0)
	{
		if (voB == P_0)
		{
			return;
		}
		voB = P_0;
		if (!P_0)
		{
			PG.Clear();
			voX?.Invoke();
			t();
			if (!vog)
			{
				Task.Run((Action)W__dup100647);
			}
		}
	}

	private void W__dup100647()
	{
		try
		{
			if (!Directory.Exists(v()))
			{
				return;
			}
			foreach (string item in Directory.EnumerateFiles(v(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AR()))
			{
				if (voB)
				{
					break;
				}
				try
				{
					File.Delete(item);
				}
				catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AQ() + ex.Message);
				}
			}
		}
		catch (Exception ex2) when ((ex2 is IOException || ex2 is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AE() + ex2.Message);
		}
	}

	[SpecialName]
	public IReadOnlyList<kw> k__dup100649()
	{
		return PG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100623(Action? P_0)
	{
		Action action = voX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref voX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = voX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref voX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup100638(Action? P_0)
	{
		Action action = voZ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref voZ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q__dup100642(Action? P_0)
	{
		Action action = voZ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref voZ, value, action2);
		}
		while ((object)action != action2);
	}

	public kf()
	{
		PP = Pb.Select(ZV.R__dup100980).ToArray();
		voo = new Timer(delegate
		{
			w();
		}, null, -1, -1);
	}

	public void o__dup100624(ZM P_0, Action<Action> P_1)
	{
		vol = P_1;
		voQ = P_0.o();
		P_0.w(X__dup100650);
		if (!ZV.A(voQ))
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AX());
		}
	}

	private void X__dup100650()
	{
		if (voE)
		{
			voE = false;
			return;
		}
		if (QHR != null)
		{
			QHR = null;
			voX?.Invoke();
		}
		if (voB && (ZV.v__dup100973(13u) || l__dup100653() || ZV.v__dup100973(15u)) && !PP.Any((uint P_0) => P_0 != 0 && ZV.v__dup100973(P_0)))
		{
			voM = true;
			Z__dup100651();
		}
	}

	private void Z__dup100651()
	{
		if (Interlocked.CompareExchange(ref voC, 1, 0) != 0)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				while (voM)
				{
					voM = false;
					List<string> Rdg = N__dup100652();
					if (Rdg != null)
					{
						List<string> Rdf = Rdg.Where(Directory.Exists).ToList();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AO());
						defaultInterpolatedStringHandler.AppendFormatted(Rdg.Count);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AH());
						WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
						vol?.Invoke(() =>
						{
							o__dup100626(Rdg, Rdf);
						});
					}
					else
					{
						string Rde = o__dup100625(PP, Pj);
						if (Rde != null && l__dup100653() && Qw.o__dup528(Rde))
						{
							o Rda = M();
							if ((object)Rda != null)
							{
								Action<Action> action = vol;
								if (action != null)
								{
									WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AU());
									action(() =>
									{
										o__dup100631(Rda);
									});
									continue;
								}
							}
						}
						if (Rde != null)
						{
							vol?.Invoke(() =>
							{
								v(Rde);
							});
						}
						else
						{
							o Rdt = M();
							if ((object)Rdt != null)
							{
								WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ac());
								vol?.Invoke(() =>
								{
									o__dup100631(Rdt);
								});
							}
							else if (l__dup100653())
							{
								WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ah());
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AI() + ex.Message);
			}
			finally
			{
				Interlocked.Exchange(ref voC, 0);
				if (voM)
				{
					Z__dup100651();
				}
			}
		});
	}

	private static string? o__dup100625(uint[] P_0, uint P_1)
	{
		bool flag = false;
		for (int i = 0; i < 10; i++)
		{
			if (flag = ZV.e(0))
			{
				break;
			}
			Thread.Sleep(15);
		}
		if (!flag)
		{
			return null;
		}
		try
		{
			if (v(P_0, P_1))
			{
				return null;
			}
			nint num = ZV.o__dup100950(13u);
			if (num == 0)
			{
				return null;
			}
			nint num2 = ZV.t(num);
			if (num2 == 0)
			{
				return null;
			}
			try
			{
				int len = (int)Math.Min((long)(ZV.f(num) / 2), 20001L);
				string text = Marshal.PtrToStringUni(num2, len);
				int num3 = text.IndexOf('\0');
				return (num3 >= 0) ? text.Substring(0, num3) : text;
			}
			finally
			{
				ZV.w(num);
			}
		}
		finally
		{
			ZV.B__dup100995();
		}
	}

	private static bool v(uint[] P_0, uint P_1)
	{
		if (P_0.Any((uint num3) => num3 != 0 && ZV.v__dup100973(num3)))
		{
			return true;
		}
		if (P_1 == 0 || !ZV.v__dup100973(P_1))
		{
			return false;
		}
		nint num = ZV.o__dup100950(P_1);
		if (num == 0 || (long)ZV.f(num) < 4L)
		{
			return false;
		}
		nint num2 = ZV.t(num);
		if (num2 == 0)
		{
			return false;
		}
		try
		{
			return Marshal.ReadInt32(num2) == 0;
		}
		finally
		{
			ZV.w(num);
		}
	}

	private List<string>? N__dup100652()
	{
		if (!ZV.v__dup100973(15u))
		{
			return null;
		}
		bool flag = false;
		for (int i = 0; i < 10; i++)
		{
			if (flag = ZV.e(0))
			{
				break;
			}
			Thread.Sleep(15);
		}
		if (!flag)
		{
			return null;
		}
		try
		{
			if (v(PP, Pj))
			{
				return null;
			}
			nint num = ZV.o__dup100950(15u);
			if (num == 0)
			{
				return null;
			}
			uint num2 = Math.Min(ZV.o__dup100949(num, uint.MaxValue, null, 0u), 50u);
			List<string> list = new List<string>();
			for (uint num3 = 0u; num3 < num2; num3++)
			{
				uint num4 = ZV.o__dup100949(num, num3, null, 0u);
				if (num4 != 0)
				{
					char[] array = new char[num4 + 1];
					if (ZV.o__dup100949(num, num3, array, num4 + 1) != 0)
					{
						list.Add(new string(array, 0, (int)num4));
					}
				}
			}
			return (list.Count > 0) ? list : null;
		}
		finally
		{
			ZV.B__dup100995();
		}
	}

	private void o__dup100626(List<string> P_0, List<string> P_1)
	{
		string Rdd = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AZ() + string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v(), P_0);
		QHR = Rdd;
		if (PG.Any((kw kw2) => kw2.E() && kw2.v() == Rdd))
		{
			voX?.Invoke();
			return;
		}
		PG.RemoveAll((kw kw2) => kw2.v() == Rdd);
		PG.Insert(x(), new kw(Rdd, o__dup100627(P_0), DateTimeOffset.Now, false, null, 0, 0, P_0, P_1));
		p();
		voX?.Invoke();
		voZ?.Invoke();
		t();
	}

	private static string o__dup100627(IReadOnlyList<string> P_0)
	{
		if (P_0.Count != 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Count);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AN());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return Path.GetFileName(P_0[0].TrimEnd('\\'));
	}

	private static void v(IReadOnlyList<string> P_0)
	{
		StringCollection stringCollection = new StringCollection();
		foreach (string item in P_0)
		{
			stringCollection.Add(item);
		}
		DataObject dataObject = new DataObject();
		dataObject.SetFileDropList(stringCollection);
		dataObject.SetData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Al(), new MemoryStream(BitConverter.GetBytes(1)));
		Clipboard.SetDataObject(dataObject, copy: true);
	}

	private bool l__dup100653()
	{
		if (!ZV.v__dup100973(17u) && !ZV.v__dup100973(8u))
		{
			return C() != 0;
		}
		return true;
	}

	private uint C()
	{
		if (Pm == 0 || !ZV.v__dup100973(Pm))
		{
			if (Pz == 0 || !ZV.v__dup100973(Pz))
			{
				return 0u;
			}
			return Pz;
		}
		return Pm;
	}

	private o? M()
	{
		byte[] array = null;
		byte[] array2 = null;
		bool flag = false;
		for (int i = 0; i < 10; i++)
		{
			if (flag = ZV.e(0))
			{
				break;
			}
			Thread.Sleep(15);
		}
		if (!flag)
		{
			return null;
		}
		try
		{
			if (v(PP, Pj))
			{
				return null;
			}
			uint num = C();
			if (num != 0)
			{
				byte[] array3 = o__dup100628(num);
				if (array3 != null && o__dup100629(array3).HasValue)
				{
					array = array3;
				}
			}
			if (array == null)
			{
				array2 = o__dup100628(ZV.v__dup100973(17u) ? 17u : 8u, 14);
			}
		}
		finally
		{
			ZV.B__dup100995();
		}
		try
		{
			int num2;
			int num3;
			if (array != null)
			{
				(num2, num3) = o__dup100629(array).Value;
			}
			else
			{
				using SKBitmap sKBitmap = ((array2 != null) ? v(array2) : null);
				array2 = null;
				if (sKBitmap == null || sKBitmap.Width <= 0 || sKBitmap.Height <= 0)
				{
					return null;
				}
				int width = sKBitmap.Width;
				num3 = sKBitmap.Height;
				num2 = width;
				array = o__dup100630(sKBitmap);
				if (array == null)
				{
					return null;
				}
			}
			string text = Convert.ToHexString(SHA256.HashData(array)).Substring(0, 20).ToLowerInvariant();
			Directory.CreateDirectory(v());
			string text2 = Path.Combine(v(), text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AC());
			if (!File.Exists(text2))
			{
				File.WriteAllBytes(text2, array);
			}
			return new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AM() + text, text2, num2, num3);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AD() + ex.Message);
			return null;
		}
	}

	private static byte[]? o__dup100628(uint P_0, int P_1 = 0)
	{
		nint num = ZV.o__dup100950(P_0);
		if (num == 0)
		{
			return null;
		}
		long num2 = (long)ZV.f(num);
		if (num2 <= 0 || num2 > 60000000)
		{
			return null;
		}
		nint num3 = ZV.t(num);
		if (num3 == 0)
		{
			return null;
		}
		try
		{
			byte[] array = new byte[P_1 + num2];
			Marshal.Copy(num3, array, P_1, (int)num2);
			return array;
		}
		finally
		{
			ZV.w(num);
		}
	}

	private static (int Width, int Height)? o__dup100629(byte[] png)
	{
		if (png.Length < 45 || !((ReadOnlySpan<byte>)png.AsSpan(0, 8)).SequenceEqual(QHQ) || !((ReadOnlySpan<byte>)png.AsSpan(12, 4)).SequenceEqual("IHDR"u8))
		{
			return null;
		}
		int num = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4));
		int num2 = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4));
		if (num <= 0 || num2 <= 0)
		{
			return null;
		}
		if (((ReadOnlySpan<byte>)png.AsSpan(Math.Max(0, png.Length - 64))).IndexOf(QHE) < 0)
		{
			return null;
		}
		return (num, num2);
	}

	private static SKBitmap? v(byte[] P_0)
	{
		Span<byte> span = P_0.AsSpan(14);
		if (span.Length < 40)
		{
			return null;
		}
		int num = BitConverter.ToInt32(span.Slice(0));
		short num2 = BitConverter.ToInt16(span.Slice(14));
		int num3 = BitConverter.ToInt32(span.Slice(16));
		int num4 = BitConverter.ToInt32(span.Slice(32));
		int num5 = ((num3 == 3 && num == 40) ? 12 : 0);
		int num6 = ((num2 <= 8) ? (((num4 == 0) ? (1 << (int)num2) : num4) * 4) : (num4 * 4));
		int value = 14 + num + num5 + num6;
		P_0[0] = 66;
		P_0[1] = 77;
		BitConverter.TryWriteBytes(P_0.AsSpan(2), P_0.Length);
		BitConverter.TryWriteBytes(P_0.AsSpan(10), value);
		return SKBitmap.Decode(P_0);
	}

	private static byte[]? o__dup100630(SKBitmap P_0)
	{
		using SKData sKData = P_0.Encode(SKEncodedImageFormat.Png, 100);
		return sKData?.ToArray();
	}

	private void o__dup100631(o P_0)
	{
		if (!voB)
		{
			o__dup100632(new kw(P_0.v(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), DateTimeOffset.Now, false, P_0.R()));
			return;
		}
		QHR = P_0.v();
		if (PG.Any((kw kw2) => kw2.E() && kw2.v() == P_0.v()))
		{
			voX?.Invoke();
			return;
		}
		PG.RemoveAll((kw kw2) => kw2.v() == P_0.v());
		List<kw> pG = PG;
		int index = x();
		string text = P_0.v();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AF());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Q());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ax());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.E());
		pG.Insert(index, new kw(text, defaultInterpolatedStringHandler.ToStringAndClear(), DateTimeOffset.Now, false, P_0.R(), P_0.Q(), P_0.E()));
		p();
		voX?.Invoke();
		voZ?.Invoke();
		t();
	}

	private void o__dup100632(kw P_0)
	{
		string RdH = P_0.QOG;
		if (RdH == null || PG.Any((kw kw2) => kw2.QOG == RdH))
		{
			return;
		}
		try
		{
			if (File.Exists(RdH))
			{
				File.Delete(RdH);
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AQ() + ex.Message);
		}
	}

	private bool v(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		if (P_0.Length > 20000)
		{
			P_0 = P_0.Substring(0, 20000);
		}
		QHR = P_0;
		if (PG.Any((kw kw2) => kw2.E() && kw2.v() == P_0))
		{
			voX?.Invoke();
			return true;
		}
		PG.RemoveAll((kw kw2) => kw2.v() == P_0);
		PG.Insert(x(), new kw(P_0, W__dup100648(P_0), DateTimeOffset.Now));
		p();
		voX?.Invoke();
		voZ?.Invoke();
		t();
		return true;
	}

	[SpecialName]
	private int x()
	{
		return Enumerable.Count(PG, (kw P_0) => P_0.E());
	}

	private void p()
	{
		DateTimeOffset dateTimeOffset = DateTimeOffset.Now - Q__dup100641();
		int num = 0;
		for (int i = 0; i < PG.Count; i++)
		{
			if (!PG[i].E() && (PG[i].Q() < dateTimeOffset || ++num > R__dup100637()))
			{
				kw kw2 = PG[i];
				PG.RemoveAt(i);
				i--;
				o__dup100632(kw2);
			}
		}
	}

	public void g()
	{
		int count = PG.Count;
		p();
		if (PG.Count != count)
		{
			voX?.Invoke();
			t();
		}
	}

	public bool R__dup100639(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		if (P_0.Length > 20000)
		{
			P_0 = P_0.Substring(0, 20000);
		}
		try
		{
			voE = true;
			Clipboard.SetText(P_0);
		}
		catch (Exception ex)
		{
			voE = false;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ap() + ex.Message);
			return false;
		}
		return v(P_0);
	}

	public void o__dup100633(params string[] texts)
	{
		vog = true;
		DateTimeOffset dateTimeOffset = DateTimeOffset.Now;
		foreach (string text in texts)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				PG.Insert(0, new kw(text, W__dup100648(text), dateTimeOffset));
				dateTimeOffset = dateTimeOffset.AddSeconds(-40.0);
			}
		}
		while (PG.Count > R__dup100637())
		{
			PG.RemoveAt(PG.Count - 1);
		}
		voX?.Invoke();
	}

	public void o__dup100634(string P_0, int P_1, int P_2)
	{
		vog = true;
		List<kw> pG = PG;
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ag();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AF());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ax());
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		pG.Insert(0, new kw(text, defaultInterpolatedStringHandler.ToStringAndClear(), DateTimeOffset.Now.AddSeconds(-20.0), false, P_0, P_1, P_2));
		voX?.Invoke();
	}

	public void v(params string[] paths)
	{
		vog = true;
		PG.Insert(0, new kw(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AZ() + string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v(), paths), o__dup100627((IReadOnlyList<string>)paths), DateTimeOffset.Now.AddSeconds(-10.0), false, null, 0, 0, paths));
		voX?.Invoke();
	}

	public bool v(int P_0)
	{
		if (P_0 < 0 || P_0 >= PG.Count)
		{
			return false;
		}
		kw Rdu = PG[P_0];
		IReadOnlyList<string> Rdc = Rdu.QOP;
		if (Rdc != null && Rdc.Count > 0)
		{
			Action<Action> Rdh = vol;
			if (Rdh != null)
			{
				Task.Run(() =>
				{
					List<string> RdS = Rdc.Where((string path) => File.Exists(path) || Directory.Exists(path)).ToList();
					Rdh(() =>
					{
						o__dup100635(Rdu, RdS);
					});
				});
				QHR = Rdu.v();
				voX?.Invoke();
				return true;
			}
		}
		try
		{
			voE = true;
			string text = Rdu.QOG;
			if (text != null)
			{
				Q__dup100643(text);
			}
			else
			{
				IReadOnlyList<string> readOnlyList = Rdu.QOP;
				if (readOnlyList != null && readOnlyList.Count > 0)
				{
					List<string> list = new List<string>();
					list.AddRange(readOnlyList.Where((string path) => File.Exists(path) || Directory.Exists(path)));
					v(new _003C_003Ez__ReadOnlyList<string>(list));
				}
				else
				{
					Clipboard.SetText(Rdu.v());
				}
			}
		}
		catch (Exception ex)
		{
			voE = false;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ap() + ex.Message);
			return false;
		}
		QHR = Rdu.v();
		voX?.Invoke();
		return true;
	}

	private void o__dup100635(kw P_0, List<string> P_1)
	{
		int num = PG.IndexOf(P_0);
		if (num < 0)
		{
			return;
		}
		if (P_1.Count == 0)
		{
			Q__dup100644(num);
			if (QHR == P_0.v())
			{
				QHR = null;
				voX?.Invoke();
			}
			return;
		}
		try
		{
			voE = true;
			v(P_1);
		}
		catch (Exception ex)
		{
			voE = false;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ap() + ex.Message);
			if (QHR == P_0.v())
			{
				QHR = null;
				voX?.Invoke();
			}
		}
	}

	private static void Q__dup100643(string P_0)
	{
		byte[] buffer = File.ReadAllBytes(P_0);
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = new MemoryStream(buffer);
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		DataObject dataObject = new DataObject();
		dataObject.SetImage(bitmapImage);
		dataObject.SetData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ak(), new MemoryStream(buffer));
		Clipboard.SetDataObject(dataObject, copy: true);
	}

	public static async Task<string?> E__dup100646(string P_0)
	{
		_ = 4;
		try
		{
			OcrEngine ocrEngine = OcrEngine.TryCreateFromUserProfileLanguages();
			if ((object)ocrEngine == null)
			{
				return null;
			}
			using IRandomAccessStream stream = await (await StorageFile.GetFileFromPathAsync(P_0)).OpenAsync(FileAccessMode.Read);
			using SoftwareBitmap bitmap = await (await Windows.Graphics.Imaging.BitmapDecoder.CreateAsync(stream)).GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
			OcrResult ocrResult = await ocrEngine.RecognizeAsync(bitmap);
			string text = string.Join(Environment.NewLine, ocrResult.Lines.Select((OcrLine ocrLine) => ocrLine.Text)).Trim();
			return (text.Length > 0) ? text : null;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhx() + ex.Message);
			return null;
		}
	}

	public void R__dup100640(int P_0)
	{
		if (P_0 < 0 || P_0 >= PG.Count)
		{
			return;
		}
		kw kw2 = PG[P_0];
		PG.RemoveAt(P_0);
		if (kw2.E())
		{
			List<kw> pG = PG;
			int index = x();
			kw kw3 = kw2.M();
			kw3.o(false);
			kw3.o(DateTimeOffset.Now);
			pG.Insert(index, kw3);
		}
		else
		{
			if (x() >= 50)
			{
				PG.Insert(P_0, kw2);
				return;
			}
			List<kw> pG2 = PG;
			kw kw4 = kw2.M();
			kw4.o(true);
			pG2.Insert(0, kw4);
		}
		p();
		voX?.Invoke();
		t();
	}

	public void Q__dup100644(int P_0)
	{
		if (P_0 >= 0 && P_0 < PG.Count)
		{
			kw kw2 = PG[P_0];
			PG.RemoveAt(P_0);
			o__dup100632(kw2);
			voX?.Invoke();
			t();
		}
	}

	public void a()
	{
		List<kw> list = PG.Where((kw P_0) => !P_0.E()).ToList();
		PG.RemoveAll((kw P_0) => !P_0.E());
		foreach (kw item in list)
		{
			o__dup100632(item);
		}
		voX?.Invoke();
		t();
	}

	public void e()
	{
		try
		{
			if (!File.Exists(o__dup100619()))
			{
				return;
			}
			string text = NW.v(File.ReadAllText(o__dup100619()));
			if (text.Length == 0)
			{
				return;
			}
			List<Stored>? source = JsonSerializer.Deserialize<List<Stored>>(text) ?? new List<Stored>();
			PG.Clear();
			foreach (Stored item in source.Where((Stored P_0) => !string.IsNullOrWhiteSpace(P_0.Text)))
			{
				List<string> files = item.Files;
				if (files != null && files.Count > 0)
				{
					PG.Add(new kw(item.Text, o__dup100627(files), item.At, item.Pinned, null, 0, 0, files, item.Folders));
					continue;
				}
				string imagePath = item.ImagePath;
				if (imagePath != null)
				{
					if (File.Exists(imagePath))
					{
						List<kw> pG = PG;
						string text2 = item.Text;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AF());
						defaultInterpolatedStringHandler.AppendFormatted(item.Width);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ax());
						defaultInterpolatedStringHandler.AppendFormatted(item.Height);
						pG.Add(new kw(text2, defaultInterpolatedStringHandler.ToStringAndClear(), item.At, item.Pinned, imagePath, item.Width, item.Height));
					}
				}
				else
				{
					PG.Add(new kw(item.Text, W__dup100648(item.Text), item.At, item.Pinned));
				}
			}
			List<kw> collection = PG.OrderByDescending((kw P_0) => P_0.E()).ToList();
			PG.Clear();
			PG.AddRange(collection);
			p();
			voX?.Invoke();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aa() + ex.Message);
		}
	}

	private void t()
	{
		if (!vog)
		{
			Interlocked.Exchange(ref voR, PG.Select((kw P_0) => new Stored(P_0.v(), P_0.Q(), P_0.E(), P_0.QOG, P_0.k(), P_0.B(), P_0.QOP?.ToList(), P_0.QHo?.ToList())).ToList());
			voo.Change(Pi, Timeout.InfiniteTimeSpan);
		}
	}

	private void w()
	{
		IReadOnlyList<Stored> readOnlyList = Interlocked.Exchange(ref voR, null);
		if (readOnlyList == null)
		{
			return;
		}
		lock (vov)
		{
			try
			{
				if (readOnlyList.Count == 0)
				{
					if (File.Exists(o__dup100619()))
					{
						File.Delete(o__dup100619());
					}
				}
				else
				{
					string text = o__dup100619() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lB();
					File.WriteAllText(text, NW.o(JsonSerializer.Serialize(readOnlyList)));
					File.Move(text, o__dup100619(), overwrite: true);
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ae() + ex.Message);
			}
		}
	}

	private static string W__dup100648(string P_0)
	{
		string text = P_0.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.At(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N()).Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N()).Replace('\t', ' ')
			.Trim();
		while (text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Af()))
		{
			text = text.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Af(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
		}
		if (text.Length <= 80)
		{
			return text;
		}
		return text.Substring(0, 80);
	}

	public void Dispose()
	{
		if (voQ != 0)
		{
			ZV.d(voQ);
		}
		voo.Dispose();
		w();
	}

	[CompilerGenerated]
	private void o__dup100636(object? P_0)
	{
		w();
	}

	[CompilerGenerated]
	private void f()
	{
		try
		{
			while (voM)
			{
				voM = false;
				List<string> Rdg = N__dup100652();
				if (Rdg != null)
				{
					List<string> Rdf = Rdg.Where(Directory.Exists).ToList();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AO());
					defaultInterpolatedStringHandler.AppendFormatted(Rdg.Count);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AH());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
					vol?.Invoke(() =>
					{
						o__dup100626(Rdg, Rdf);
					});
					continue;
				}
				string Rde = o__dup100625(PP, Pj);
				if (Rde != null && l__dup100653() && Qw.o__dup528(Rde))
				{
					o Rda = M();
					if ((object)Rda != null)
					{
						Action<Action> action = vol;
						if (action != null)
						{
							WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AU());
							action(() =>
							{
								o__dup100631(Rda);
							});
							continue;
						}
					}
				}
				if (Rde != null)
				{
					vol?.Invoke(() =>
					{
						v(Rde);
					});
					continue;
				}
				o Rdt = M();
				if ((object)Rdt != null)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ac());
					vol?.Invoke(() =>
					{
						o__dup100631(Rdt);
					});
				}
				else if (l__dup100653())
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ah());
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AI() + ex.Message);
		}
		finally
		{
			Interlocked.Exchange(ref voC, 0);
			if (voM)
			{
				Z__dup100651();
			}
		}
	}
}
