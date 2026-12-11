using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using R;
using SkiaSharp;
using W;
using WinRT.Interop;
using Windows.Services.Store;
using X;
using Z;
using k;
using v;

namespace B;

internal sealed class Bl : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RKc = new o();

		public static Func<string, bool> RKh;

		internal bool o__dup100714(string P_0)
		{
			return vBl.Contains(Path.GetExtension(P_0));
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public Bl RKI;

		public string RKu;

		public string[] RKS;

		internal void o()
		{
			RKI.o__dup100711(RKu, RKS);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Bl RKK;

		public string RKV;

		public string[] RKs;

		public SKImage RKY;

		public string RKL;

		internal void o()
		{
			if (!RKK.R__dup100708(RKV))
			{
				RKY?.Dispose();
				return;
			}
			RKK.vBx = RKs;
			if (RKY == null)
			{
				if (RKK.QHf == null)
				{
					RKK.v__dup100709(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuq()));
				}
			}
			else
			{
				SKImage? sKImage = RKK.QHf;
				RKK.QHf = RKY;
				RKK.QHA = RKL;
				sKImage?.Dispose();
				RKK.v__dup100709(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string RKy;

		public R RKr;

		internal void o()
		{
			if (RKr.RKK.R__dup100708(RKr.RKV))
			{
				RKr.RKK.vBx = Array.Empty<string>();
				RKr.RKK.v__dup100709(RKy);
			}
		}
	}

	private static readonly TimeSpan vBX = TimeSpan.FromSeconds(30L);

	private const int vBZ = 400;

	private const int vBN = 520;

	private static readonly HashSet<string> vBl = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ud(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UO(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AC(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UK(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.US()
	};

	private readonly Action<Action> vBC;

	private readonly Random vBM = new Random();

	private string? vBD;

	private string vBF = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private string[] vBx = Array.Empty<string>();

	private int vBp;

	private DateTime vBg = DateTime.MinValue;

	private int vBa;

	[CompilerGenerated]
	private SKImage? vBe;

	[CompilerGenerated]
	private string? vBt;

	[CompilerGenerated]
	private string vBw = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private const FileAttributes vBf = (FileAttributes)262144;

	private const FileAttributes vBA = (FileAttributes)4194304;

	public SKImage? QHf
	{
		[CompilerGenerated]
		get
		{
			return vBe;
		}
		[CompilerGenerated]
		private set
		{
			vBe = value;
		}
	}

	public string? QHA
	{
		[CompilerGenerated]
		get
		{
			return vBt;
		}
		[CompilerGenerated]
		private set
		{
			vBt = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string R__dup100707()
	{
		return vBw;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup100709(string P_0)
	{
		vBw = P_0;
	}

	public Bl(Action<Action> P_0)
	{
		vBC = P_0;
	}

	public void o__dup100710(bool P_0, string P_1)
	{
		if (!P_0)
		{
			return;
		}
		if (!string.Equals(P_1, vBD, StringComparison.Ordinal))
		{
			vBD = P_1;
			vBF = ((P_1.Length > 0) ? P_1 : Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
			vBx = Array.Empty<string>();
			vBg = DateTime.MinValue;
		}
		if (!(DateTime.UtcNow - vBg < vBX) && Interlocked.Exchange(ref vBa, 1) != 1)
		{
			vBg = DateTime.UtcNow;
			string[] RKS = vBx;
			string RKu = vBF;
			Task.Run(() =>
			{
				o__dup100711(RKu, RKS);
			});
		}
	}

	private void o__dup100711(string P_0, string[] P_1)
	{
		try
		{
			if (P_1.Length == 0 || vBp >= P_1.Length)
			{
				P_1 = Q__dup100713(P_0);
			}
			if (P_1.Length == 0)
			{
				string RKy = (Directory.Exists(P_0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sg()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sp()));
				vBC(() =>
				{
					if (R__dup100708(P_0))
					{
						vBx = Array.Empty<string>();
						v__dup100709(RKy);
					}
				});
				return;
			}
			SKImage RKY = null;
			string RKL = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			for (int num = 0; num < 3; num++)
			{
				if (RKY != null)
				{
					break;
				}
				if (vBp >= P_1.Length)
				{
					break;
				}
				RKL = P_1[vBp++];
				RKY = E(RKL);
			}
			vBC(() =>
			{
				if (!R__dup100708(P_0))
				{
					RKY?.Dispose();
				}
				else
				{
					vBx = P_1;
					if (RKY == null)
					{
						if (QHf == null)
						{
							v__dup100709(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuq()));
						}
					}
					else
					{
						SKImage? sKImage = QHf;
						QHf = RKY;
						QHA = RKL;
						sKImage?.Dispose();
						v__dup100709(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					}
				}
			});
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sa() + ex.Message);
		}
		finally
		{
			Interlocked.Exchange(ref vBa, 0);
		}
	}

	private bool R__dup100708(string P_0)
	{
		return string.Equals(P_0, vBF, StringComparison.OrdinalIgnoreCase);
	}

	private string[] Q__dup100713(string P_0)
	{
		if (!Directory.Exists(P_0))
		{
			return Array.Empty<string>();
		}
		EnumerationOptions enumerationOptions = new EnumerationOptions
		{
			RecurseSubdirectories = true,
			IgnoreInaccessible = true,
			AttributesToSkip = (FileAttributes)4460550
		};
		string[] array = (from path in Directory.EnumerateFiles(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Se(), enumerationOptions)
			where vBl.Contains(Path.GetExtension(path))
			select path).Take(400).ToArray();
		vBM.Shuffle(array);
		vBp = 0;
		return array;
	}

	private static SKImage? E(string P_0)
	{
		try
		{
			using SKCodec sKCodec = SKCodec.Create(P_0);
			if (sKCodec == null)
			{
				return null;
			}
			using SKBitmap sKBitmap = ky.o(sKCodec, 520);
			return (sKBitmap == null) ? null : o__dup100712(sKBitmap, sKCodec.EncodedOrigin);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sa() + Path.GetFileName(P_0) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			return null;
		}
	}

	private static SKImage o__dup100712(SKBitmap P_0, SKEncodedOrigin P_1)
	{
		int num = P_1 switch
		{
			SKEncodedOrigin.RightTop => 90, 
			SKEncodedOrigin.BottomRight => 180, 
			SKEncodedOrigin.LeftBottom => 270, 
			_ => 0, 
		};
		if (num == 0)
		{
			return SKImage.FromBitmap(P_0);
		}
		bool flag = num != 180;
		SKImageInfo info = new SKImageInfo(flag ? P_0.Height : P_0.Width, flag ? P_0.Width : P_0.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
		using SKBitmap bitmap = new SKBitmap(info);
		using (SKCanvas sKCanvas = new SKCanvas(bitmap))
		{
			sKCanvas.Translate((float)info.Width / 2f, (float)info.Height / 2f);
			sKCanvas.RotateDegrees(num);
			sKCanvas.Translate((float)(-P_0.Width) / 2f, (float)(-P_0.Height) / 2f);
			sKCanvas.DrawBitmap(P_0, 0f, 0f);
		}
		return SKImage.FromBitmap(bitmap);
	}

	public void Dispose()
	{
		QHf?.Dispose();
		QHf = null;
	}
}
internal sealed class BL : IDisposable
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  Ro Ryz;

		[CompilerGenerated]
		private  string RyG;

		[CompilerGenerated]
		private Type QcF
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(Ro P_0, string P_1)
		{
			Ryz = P_0;
			RyG = P_1;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public Ro v()
		{
			return Ryz;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100777(Ro P_0)
		{
			Ryz = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R()
		{
			return RyG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100778(string P_0)
		{
			RyG = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSj());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup100779(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup100779(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.up());
			P_0.Append(v().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSn());
			P_0.Append((object?)R());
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
			return (EqualityComparer<Type>.Default.GetHashCode(QcF) * -1521134295 + EqualityComparer<Ro>.Default.GetHashCode(Ryz)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RyG);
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
				if ((object)P_0 != null && QcF == P_0.QcF && EqualityComparer<Ro>.Default.Equals(Ryz, P_0.Ryz))
				{
					return EqualityComparer<string>.Default.Equals(RyG, P_0.RyG);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o Q()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			Ryz = P_0.Ryz;
			RyG = P_0.RyG;
		}

		[CompilerGenerated]
		public void o__dup100780(out Ro P_0, out string P_1)
		{
			P_0 = v();
			P_1 = R();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R<o> where o : class
	{
		public static readonly R<o> RrB = new R<o>();

		public static Func<Task<o>, AggregateException> RrX;

		internal AggregateException o__dup100789(Task<o> t)
		{
			return t.Exception;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public nint RrZ;

		public BL RrN;

		public TimerCallback Rrl;

		internal async Task? o()
		{
			try
			{
				StoreContext storeContext = StoreContext.GetDefault();
				InitializeWithWindow.Initialize(storeContext, RrZ);
				storeContext.OfflineLicensesChanged += RrN.o__dup100768;
				Volatile.Write(ref RrN.vCk, storeContext);
			}
			catch (Exception ex)
			{
				RrN.o__dup100773(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTa(), ex);
				return;
			}
			if (!RrN.vCp)
			{
				RrN.vCX = new Timer((object? P_0) =>
				{
					P_0 = RrN.Q__dup100776();
				}, null, vCv, vCv);
				await RrN.Q__dup100776();
			}
		}

		internal void o(object? P_0)
		{
			P_0 = RrN.Q__dup100776();
		}
	}

	private static readonly TimeSpan vCo = TimeSpan.FromSeconds(10L);

	private static readonly TimeSpan vCv = TimeSpan.FromHours(1);

	private static readonly TimeSpan[] vCR = new TimeSpan[3]
	{
		TimeSpan.FromMinutes(1L),
		TimeSpan.FromMinutes(3L),
		TimeSpan.FromMinutes(10L)
	};

	private readonly Action<Action> vCQ;

	private readonly object vCE = new object();

	private volatile o vCW = new o(Ro.EJ, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	private StoreContext? vCk;

	private nint vCB;

	private Timer? vCX;

	private int vCZ;

	private int vCN;

	private int vCl;

	private int vCC;

	private int vCM;

	private const int vCD = 2;

	private readonly Dictionary<string, string> vCF = new Dictionary<string, string>();

	private string vCx = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private volatile bool vCp;

	[CompilerGenerated]
	private Action? vCg;

	public BL(Action<Action> P_0)
	{
		vCQ = P_0;
	}

	[SpecialName]
	public static bool o__dup100765()
	{
		if (ZD.E())
		{
			return ZD.R();
		}
		return false;
	}

	[SpecialName]
	public Ro v()
	{
		return vCW.v();
	}

	[SpecialName]
	public string R__dup100775()
	{
		return vCW.R();
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100766(Action? P_0)
	{
		Action action = vCg;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vCg, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vCg;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vCg, value, action2);
		}
		while ((object)action != action2);
	}

	public void o__dup100767(nint P_0)
	{
		vCB = P_0;
		if (!Xj.vSD)
		{
			string environmentVariable = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VU());
			if (environmentVariable != null && environmentVariable.Length > 0)
			{
				Ro ro;
				if (environmentVariable.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vc(), StringComparison.OrdinalIgnoreCase))
				{
					ro = Ro.o(int.TryParse(environmentVariable.Split(':').ElementAtOrDefault(1), out var result) ? new int?(result) : ((int?)null));
				}
				else
				{
					ro = (environmentVariable.Equals(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vh(), StringComparison.OrdinalIgnoreCase) ? Ro.Ez : Ro.Em);
				}
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VI() + environmentVariable + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vu());
				o__dup100771(ro, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VS());
				return;
			}
		}
		if (!o__dup100765())
		{
			Ro ro2 = Rv.o(Xj.vSD, ZD.E(), ZD.Q());
			string text = (ZD.E() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VV() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VK());
			WA.o__dup100001(ro2.W() ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VL() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vy()) : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vs() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VY()));
			if (ro2.W())
			{
				o__dup100771(ro2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			return;
		}
		Task.Run(async () =>
		{
			try
			{
				StoreContext storeContext = StoreContext.GetDefault();
				InitializeWithWindow.Initialize(storeContext, P_0);
				storeContext.OfflineLicensesChanged += o__dup100768;
				Volatile.Write(ref vCk, storeContext);
			}
			catch (Exception ex)
			{
				o__dup100773(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTa(), ex);
				return;
			}
			if (!vCp)
			{
				vCX = new Timer((object? obj) =>
				{
					obj = Q__dup100776();
				}, null, vCv, vCv);
				await Q__dup100776();
			}
		});
	}

	private void o__dup100768(StoreContext P_0, object P_1)
	{
		Q__dup100776();
	}

	private async Task Q__dup100776()
	{
		Interlocked.Exchange(ref vCN, 1);
		while (!vCp && Interlocked.CompareExchange(ref vCZ, 1, 0) == 0)
		{
			try
			{
				while (Interlocked.Exchange(ref vCN, 0) == 1 && !vCp)
				{
					await E();
				}
			}
			finally
			{
				Volatile.Write(ref vCZ, 0);
			}
			if (Volatile.Read(in vCN) == 0)
			{
				break;
			}
		}
	}

	private async Task E()
	{
		StoreContext storeContext = Volatile.Read(in vCk);
		if ((object)storeContext == null)
		{
			return;
		}
		try
		{
			StoreAppLicense storeAppLicense = await o__dup100772(storeContext.GetAppLicenseAsync().AsTask(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSJ());
			if ((object)storeAppLicense == null)
			{
				W();
				return;
			}
			vCM = 0;
			v(storeAppLicense);
			Ro ro = Rv.o(o__dup100769(storeAppLicense), DateTimeOffset.Now);
			o__dup100771(ro, vCW.R());
			if (!ro.R())
			{
				await o__dup100770(storeContext);
			}
		}
		catch (Exception ex)
		{
			o__dup100773(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSm(), ex);
			W();
		}
	}

	private void W()
	{
		if (++vCM >= 2)
		{
			o o2 = vCW;
			Ro ro = Rv.o(o2.v());
			if (!(ro == o2.v()))
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vr());
				o__dup100771(ro, o2.R());
			}
		}
	}

	public void k()
	{
		if (!o__dup100765() || vCp || vCW.v().R() || Interlocked.Exchange(ref vCC, 1) == 1)
		{
			return;
		}
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				TimeSpan timeSpan = TimeSpan.Zero;
				TimeSpan[] array = vCR;
				foreach (TimeSpan timeSpan2 in array)
				{
					await Task.Delay(timeSpan2 - timeSpan);
					timeSpan = timeSpan2;
					if (vCp || vCW.v().R())
					{
						break;
					}
					await Q__dup100776();
				}
			}
			finally
			{
				Volatile.Write(ref vCC, 0);
			}
		});
	}

	private static vP o__dup100769(StoreAppLicense P_0)
	{
		return vP.o(P_0.IsActive, P_0.IsTrial, P_0.ExpirationDate, P_0.SkuStoreId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	private async Task o__dup100770(StoreContext P_0)
	{
		if (vCW.R().Length > 0 || Interlocked.Exchange(ref vCl, 1) == 1)
		{
			return;
		}
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		try
		{
			StoreProductResult storeProductResult = await o__dup100772(P_0.GetStoreProductForCurrentAppAsync().AsTask(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSz());
			text = storeProductResult?.Product?.Price?.FormattedPrice ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			if (text.Length == 0)
			{
				Exception ex = storeProductResult?.ExtendedError;
				if (ex != null)
				{
					o__dup100773(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSG(), ex);
				}
			}
		}
		finally
		{
			if (text.Length == 0)
			{
				Volatile.Write(ref vCl, 0);
			}
		}
		if (text.Length > 0)
		{
			o__dup100771(vCW.v(), text);
		}
	}

	private void o__dup100771(Ro P_0, string P_1)
	{
		o o2 = new o(P_0, P_1);
		o o3;
		lock (vCE)
		{
			o3 = vCW;
			if (o3 == o2)
			{
				return;
			}
			vCW = o2;
		}
		if (o3.v() != P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vs());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.o());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			int? num = P_0.v();
			string text2;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(14, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VT());
				text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			WA.o__dup100001(text + text2);
		}
		vCQ(() =>
		{
			vCg?.Invoke();
		});
	}

	public async Task<bool> B()
	{
		if (!o__dup100765() || vCB == 0)
		{
			return false;
		}
		try
		{
			StoreContext storeContext = StoreContext.GetDefault();
			InitializeWithWindow.Initialize(storeContext, vCB);
			StoreRateAndReviewResult storeRateAndReviewResult = await storeContext.RequestRateAndReviewAppAsync();
			if (storeRateAndReviewResult.Status == StoreRateAndReviewStatus.Succeeded)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSP() + (storeRateAndReviewResult.WasUpdated ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKo() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW()));
				return true;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKv());
			defaultInterpolatedStringHandler.AppendFormatted(storeRateAndReviewResult.Status);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			Exception extendedError = storeRateAndReviewResult.ExtendedError;
			string text2;
			if (extendedError == null)
			{
				text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXW());
				defaultInterpolatedStringHandler2.AppendFormatted(extendedError.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			WA.o__dup100001(text + text2);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKR() + ex.Message);
		}
		return false;
	}

	private async Task<o?> o__dup100772<o>(Task<o> P_0, string P_1) where o : class
	{
		_ = 1;
		try
		{
			if (await Task.WhenAny(P_0, Task.Delay(vCo)) != P_0)
			{
				P_0.ContinueWith((Task<o> t) => t.Exception, TaskContinuationOptions.OnlyOnFaulted);
				BL bL = this;
				string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKQ() + P_1;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKE());
				defaultInterpolatedStringHandler.AppendFormatted(vCo.TotalSeconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
				bL.o__dup100773(text, new TimeoutException(defaultInterpolatedStringHandler.ToStringAndClear()));
				return null;
			}
			o result = await P_0;
			this.o__dup100774(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKQ() + P_1);
			return result;
		}
		catch (Exception ex)
		{
			this.o__dup100773(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKQ() + P_1, ex);
			return null;
		}
	}

	private void o__dup100773(string P_0, Exception P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler.AppendFormatted(P_1.GetType().Name);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		lock (vCE)
		{
			if (vCF.TryGetValue(P_0, out string value) && value == text)
			{
				return;
			}
			vCF[P_0] = text;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(13, 4);
		defaultInterpolatedStringHandler2.AppendFormatted(P_0);
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vq());
		defaultInterpolatedStringHandler2.AppendFormatted(vCW.v().o());
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
		defaultInterpolatedStringHandler2.AppendFormatted(text);
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
		defaultInterpolatedStringHandler2.AppendFormatted(P_1.Message);
		WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
	}

	private void o__dup100774(string P_0)
	{
		lock (vCE)
		{
			vCF.Remove(P_0);
		}
	}

	private void v(StoreAppLicense P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vi());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.IsActive);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vb());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.IsTrial);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vj());
		defaultInterpolatedStringHandler.AppendFormatted(string.IsNullOrEmpty(P_0.SkuStoreId) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vn());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (P_0.ExpirationDate.Year >= 9999)
		{
			text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VJ());
			defaultInterpolatedStringHandler2.AppendFormatted(P_0.ExpirationDate, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc());
			text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		string text3 = text + text2;
		lock (vCE)
		{
			if (text3 == vCx)
			{
				return;
			}
			vCx = text3;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vm() + text3);
	}

	public void Dispose()
	{
		vCp = true;
		vCX?.Dispose();
		StoreContext storeContext = Volatile.Read(in vCk);
		if ((object)storeContext != null)
		{
			try
			{
				storeContext.OfflineLicensesChanged -= o__dup100768;
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vz() + ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private async Task? X()
	{
		_ = 1;
		try
		{
			TimeSpan timeSpan = TimeSpan.Zero;
			TimeSpan[] array = vCR;
			foreach (TimeSpan timeSpan2 in array)
			{
				await Task.Delay(timeSpan2 - timeSpan);
				timeSpan = timeSpan2;
				if (vCp || vCW.v().R())
				{
					break;
				}
				await Q__dup100776();
			}
		}
		finally
		{
			Volatile.Write(ref vCC, 0);
		}
	}

	[CompilerGenerated]
	private void Z()
	{
		vCg?.Invoke();
	}
}
