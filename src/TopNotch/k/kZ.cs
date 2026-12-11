using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using NAudio.CoreAudioApi;
using R;
using SkiaSharp;
using W;
using Z;

namespace k;

internal static class kZ
{
	private delegate bool o(nint P_0, nint P_1);

	[CompilerGenerated]
	private sealed class v
	{
		public string ReK;

		public Action ReV;

		internal async Task? o()
		{
			byte[] array = null;
			try
			{
				array = await kZ.o__dup101973(ReK);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrb() + ex.Message);
			}
			lock (za)
			{
				zf = false;
				if (ReK != ze)
				{
					return;
				}
				zt = array;
			}
			if (array != null)
			{
				ReV();
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public List<nint> Res;

		internal bool o(nint P_0, nint P_1)
		{
			if (!kZ.o__dup101978(P_0))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder(64);
			kZ.o__dup101979(P_0, stringBuilder, stringBuilder.Capacity);
			if (stringBuilder.ToString() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcu())
			{
				Res.Add(P_0);
			}
			return true;
		}
	}

	private const string zD = "Chrome_WidgetWin_1";

	private const int zF = 24;

	private const byte zx = 22;

	private static readonly TimeSpan zp = TimeSpan.FromSeconds(10L);

	private static readonly HttpClient zg = o__dup101976();

	private static readonly object za = new object();

	private static string ze = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private static byte[]? zt;

	private static DateTime zw;

	private static bool zf;

	private static (string Id, byte[] Picture)? zA;

	public static byte[]? o__dup101972(string? P_0, string? P_1, byte[]? P_2, Action ready)
	{
		if (!EQ.o__dup412(P_0) || string.IsNullOrWhiteSpace(P_1))
		{
			return null;
		}
		if (P_2 != null && !o__dup101974(P_2))
		{
			return null;
		}
		lock (za)
		{
			if (P_1 == ze)
			{
				if (zt != null)
				{
					return zt;
				}
				if (zf || DateTime.UtcNow - zw < zp)
				{
					return null;
				}
			}
			ze = P_1;
			zt = null;
			zw = DateTime.UtcNow;
			zf = true;
		}
		Task.Run(async () =>
		{
			byte[] array = null;
			try
			{
				array = await o__dup101973(P_1);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrb() + ex.Message);
			}
			lock (za)
			{
				zf = false;
				if (P_1 != ze)
				{
					return;
				}
				zt = array;
			}
			if (array != null)
			{
				ready();
			}
		});
		return null;
	}

	private static async Task<byte[]?> o__dup101973(string P_0)
	{
		string text = EQ.v(v__dup101980(P_0));
		if (text == null)
		{
			return null;
		}
		(string, byte[])? tuple = zA;
		if (tuple.HasValue)
		{
			(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 == text)
			{
				return valueOrDefault.Item2;
			}
		}
		foreach (string item in EQ.R(text))
		{
			using HttpResponseMessage httpResponseMessage = await zg.GetAsync(item).ConfigureAwait(continueOnCapturedContext: false);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				byte[] array = v__dup101981(await httpResponseMessage.Content.ReadAsByteArrayAsync().ConfigureAwait(continueOnCapturedContext: false));
				if (array != null)
				{
					zA = (text, array);
					return array;
				}
			}
		}
		return null;
	}

	private static string? v__dup101980(string P_0)
	{
		foreach (nint item in v__dup101983())
		{
			if (EQ.o__dup414(v__dup101984(item), P_0))
			{
				AutomationElement automationElement = AutomationElement.FromHandle(item).FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit));
				if ((object)automationElement != null && automationElement.TryGetCurrentPattern(ValuePattern.Pattern, out var patternObject))
				{
					return ((ValuePattern)patternObject).Current.Value;
				}
			}
		}
		return null;
	}

	private static bool o__dup101974(byte[] P_0)
	{
		try
		{
			using SKData data = SKData.CreateCopy(P_0);
			using SKCodec sKCodec = SKCodec.Create(data);
			return sKCodec == null || EQ.o__dup413(sKCodec.Info.Width, sKCodec.Info.Height);
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException) ? true : false)
		{
			return true;
		}
	}

	private static byte[]? v__dup101981(byte[] P_0)
	{
		using SKBitmap sKBitmap = SKBitmap.Decode(P_0);
		if (sKBitmap == null)
		{
			return null;
		}
		int num = sKBitmap.Width * 9 / 16;
		int num2 = (sKBitmap.Height - num) / 2;
		if (num2 < 8 || !o__dup101975(sKBitmap, 0, num2) || !o__dup101975(sKBitmap, sKBitmap.Height - num2, sKBitmap.Height))
		{
			return P_0;
		}
		using SKBitmap sKBitmap2 = new SKBitmap(sKBitmap.Width, num);
		if (!sKBitmap.ExtractSubset(sKBitmap2, SKRectI.Create(0, num2, sKBitmap.Width, num)))
		{
			return P_0;
		}
		using SKImage sKImage = SKImage.FromBitmap(sKBitmap2);
		using SKData sKData = sKImage.Encode(SKEncodedImageFormat.Jpeg, 90);
		return sKData?.ToArray() ?? P_0;
	}

	private static bool o__dup101975(SKBitmap P_0, int P_1, int P_2)
	{
		for (int i = 0; i < 24; i++)
		{
			int x = (int)(((double)i + 0.5) * (double)P_0.Width / 24.0);
			int value = P_1 + (P_2 - P_1) * (i % 4 + 1) / 5;
			SKColor pixel = P_0.GetPixel(x, Math.Clamp(value, 0, P_0.Height - 1));
			if (pixel.Red > 22 || pixel.Green > 22 || pixel.Blue > 22)
			{
				return false;
			}
		}
		return true;
	}

	private static HttpClient o__dup101976()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(6L);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW());
		return httpClient;
	}

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	private static extern bool o__dup101977(o P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	private static extern bool o__dup101978(nint P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassNameW")]
	private static extern int o__dup101979(nint P_0, StringBuilder P_1, int P_2);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetWindowTextW")]
	private static extern int v__dup101982(nint P_0, StringBuilder P_1, int P_2);

	private static List<nint> v__dup101983()
	{
		List<nint> Res = new List<nint>();
		o__dup101977((nint P_0, nint P_1) =>
		{
			if (!o__dup101978(P_0))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder(64);
			o__dup101979(P_0, stringBuilder, stringBuilder.Capacity);
			if (stringBuilder.ToString() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcu())
			{
				Res.Add(P_0);
			}
			return true;
		}, 0);
		return Res;
	}

	private static string v__dup101984(nint P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		v__dup101982(P_0, stringBuilder, stringBuilder.Capacity);
		return stringBuilder.ToString();
	}
}
internal sealed class kz : IDisposable
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private readonly List<(AudioSessionControl Session, int Pid)> RIX;

		[CompilerGenerated]
		private  List<MMDevice> RIZ;

		[CompilerGenerated]
		private readonly SKImage? RIN;

		public static readonly o RIl = new o(new List<(AudioSessionControl, int)>(), new List<MMDevice>(), null);

		[CompilerGenerated]
		private Type Qcl
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public List<(AudioSessionControl Session, int Pid)> QcC
		{
			[CompilerGenerated]
			get
			{
				return RIX;
			}
			[CompilerGenerated]
			init
			{
				RIX = value;
			}
		}

		public SKImage? QcM
		{
			[CompilerGenerated]
			get
			{
				return RIN;
			}
			[CompilerGenerated]
			init
			{
				RIN = value;
			}
		}

		public o(List<(AudioSessionControl Session, int Pid)> Sessions, List<MMDevice> P_1, SKImage? Icon)
		{
			RIX = Sessions;
			RIZ = P_1;
			RIN = Icon;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public List<MMDevice> R()
		{
			return RIZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102062(List<MMDevice> P_0)
		{
			RIZ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIq());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup102063(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup102063(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIi());
			P_0.Append(QcC);
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GU());
			P_0.Append(R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
			P_0.Append(QcM);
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
			return ((EqualityComparer<Type>.Default.GetHashCode(Qcl) * -1521134295 + EqualityComparer<List<(AudioSessionControl, int)>>.Default.GetHashCode(RIX)) * -1521134295 + EqualityComparer<List<MMDevice>>.Default.GetHashCode(RIZ)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(RIN);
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
				if ((object)P_0 != null && Qcl == P_0.Qcl && EqualityComparer<List<(AudioSessionControl, int)>>.Default.Equals(RIX, P_0.RIX) && EqualityComparer<List<MMDevice>>.Default.Equals(RIZ, P_0.RIZ))
				{
					return EqualityComparer<SKImage>.Default.Equals(RIN, P_0.RIN);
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
			RIX = P_0.RIX;
			RIZ = P_0.RIZ;
			RIN = P_0.RIN;
		}

		[CompilerGenerated]
		public void o__dup102064(out List<(AudioSessionControl Session, int Pid)> Sessions, out List<MMDevice> P_1, out SKImage? Icon)
		{
			Sessions = QcC;
			P_1 = R();
			Icon = QcM;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RIC = new v();

		public static Func<(AudioSessionControl Session, int Pid), int> RIM;

		internal int o((AudioSessionControl Session, int Pid) s)
		{
			return s.Pid;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public kz RID;

		public string RIF;

		internal void o()
		{
			o o2 = RID.v__dup102058(RIF);
			if (RID.vEz || !string.Equals(RIF, RID.vEG, StringComparison.OrdinalIgnoreCase))
			{
				RID.v__dup102059(o2);
				if (!RID.vEz)
				{
					RID.vEm = true;
				}
			}
			else
			{
				RID.o__dup102052(o2);
			}
		}

		internal void o(Task P_0)
		{
			if (RID.vEm && !RID.vEz)
			{
				RID.vEm = false;
				RID.o__dup102051(RID.vEG);
			}
		}
	}

	private const double vEq = 5.0;

	private const double vEi = 0.1;

	private readonly object vEb = new object();

	private o vEj = kz.o.RIl;

	private readonly Dictionary<string, SKImage?> vEn = new Dictionary<string, SKImage>(StringComparer.OrdinalIgnoreCase);

	private Task? vEJ;

	private volatile bool vEm;

	private volatile bool vEz;

	private volatile string vEG = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double vEP = double.NegativeInfinity;

	private double vWo = double.NegativeInfinity;

	[CompilerGenerated]
	private bool vWv;

	[CompilerGenerated]
	private float vWR;

	[CompilerGenerated]
	private bool vWQ;

	[CompilerGenerated]
	private SKImage? vWE;

	public SKImage? QHM
	{
		[CompilerGenerated]
		get
		{
			return vWE;
		}
		[CompilerGenerated]
		private set
		{
			vWE = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool o__dup102047()
	{
		return vWv;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102048(bool P_0)
	{
		vWv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v__dup102055()
	{
		return vWR;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102049(float P_0)
	{
		vWR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R__dup102060()
	{
		return vWQ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup102056(bool P_0)
	{
		vWQ = P_0;
	}

	public void o__dup102050(string P_0, bool P_1, double P_2)
	{
		bool flag = !string.Equals(P_0, vEG, StringComparison.OrdinalIgnoreCase);
		if (flag || (P_1 && P_2 - vEP >= 5.0))
		{
			vEG = P_0;
			vEP = P_2;
			if (flag)
			{
				o__dup102052(kz.o.RIl);
			}
			o__dup102051(P_0);
		}
		if (P_1 && P_2 - vWo >= 0.1)
		{
			k();
			vWo = P_2;
		}
	}

	public void v__dup102057(float P_0)
	{
		P_0 = Math.Clamp(P_0, 0f, 1f);
		lock (vEb)
		{
			foreach (var item2 in vEj.QcC)
			{
				AudioSessionControl item = item2.Session;
				try
				{
					item.SimpleAudioVolume.Volume = P_0;
					if (P_0 > 0f && item.SimpleAudioVolume.Mute)
					{
						item.SimpleAudioVolume.Mute = false;
					}
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hU() + ex.Message);
				}
			}
		}
		k();
	}

	public void E()
	{
		bool mute = !R__dup102060();
		lock (vEb)
		{
			foreach (var item2 in vEj.QcC)
			{
				AudioSessionControl item = item2.Session;
				try
				{
					item.SimpleAudioVolume.Mute = mute;
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hc() + ex.Message);
				}
			}
		}
		k();
	}

	public void W()
	{
		int[] array;
		lock (vEb)
		{
			array = vEj.QcC.Select(((AudioSessionControl Session, int Pid) s) => s.Pid).ToArray();
		}
		int[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			if (ZA.o__dup100071(array2[num]))
			{
				return;
			}
		}
		if (!vEG.Contains('!'))
		{
			return;
		}
		try
		{
			using (Process.Start(new ProcessStartInfo
			{
				FileName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO() + vEG,
				UseShellExecute = true
			}))
			{
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QU() + ex.Message);
		}
	}

	private void o__dup102051(string P_0)
	{
		if (P_0.Length == 0)
		{
			return;
		}
		Task task = vEJ;
		if (task != null && !task.IsCompleted)
		{
			vEm = true;
			return;
		}
		vEJ = Task.Run(() =>
		{
			o o2 = v__dup102058(P_0);
			if (vEz || !string.Equals(P_0, vEG, StringComparison.OrdinalIgnoreCase))
			{
				v__dup102059(o2);
				if (!vEz)
				{
					vEm = true;
				}
			}
			else
			{
				o__dup102052(o2);
			}
		}).ContinueWith(delegate
		{
			if (vEm && !vEz)
			{
				vEm = false;
				o__dup102051(vEG);
			}
		}, TaskScheduler.Default);
	}

	private void o__dup102052(o P_0)
	{
		o o2;
		lock (vEb)
		{
			o2 = vEj;
			vEj = P_0;
			o__dup102048(P_0.QcC.Count > 0);
			QHM = P_0.QcM;
		}
		if ((object)o2 != P_0)
		{
			v__dup102059(o2);
		}
		k();
	}

	private o v__dup102058(string P_0)
	{
		List<(AudioSessionControl, int)> list = new List<(AudioSessionControl, int)>();
		List<MMDevice> list2 = new List<MMDevice>();
		Dictionary<int, (string, string)> dictionary = new Dictionary<int, (string, string)>();
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			foreach (MMDevice item2 in mMDeviceEnumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
			{
				list2.Add(item2);
				AudioSessionManager audioSessionManager = item2.AudioSessionManager;
				audioSessionManager.RefreshSessions();
				SessionCollection sessions = audioSessionManager.Sessions;
				for (int i = 0; i < sessions.Count; i++)
				{
					AudioSessionControl audioSessionControl = sessions[i];
					if (o__dup102053(P_0, audioSessionControl, dictionary, out var item))
					{
						list.Add((audioSessionControl, item));
					}
					else
					{
						kE.o(audioSessionControl, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hh());
					}
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hI() + ex.Message);
		}
		SKImage icon = ((list.Count > 0 && dictionary.TryGetValue(list[0].Item2, out var value)) ? R__dup102061(value.Item2) : null);
		return new o(list, list2, icon);
	}

	private static bool o__dup102053(string P_0, AudioSessionControl P_1, Dictionary<int, (string Name, string Path)> processes, out int P_3)
	{
		P_3 = 0;
		try
		{
			if (P_1.IsSystemSoundsSession)
			{
				return false;
			}
			P_3 = (int)P_1.GetProcessID;
			if (P_3 <= 0)
			{
				return false;
			}
			if (!processes.TryGetValue(P_3, out (string, string) value))
			{
				string text = ZW.v(P_3);
				value = (Path.GetFileNameWithoutExtension(text), text);
				processes[P_3] = value;
			}
			return Rr.o(P_0, value.Item1, P_1.GetSessionIdentifier ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException || ex is COMException) ? true : false)
		{
			return false;
		}
	}

	private SKImage? R__dup102061(string P_0)
	{
		if (P_0.Length == 0)
		{
			return null;
		}
		lock (vEb)
		{
			if (vEn.TryGetValue(P_0, out SKImage value))
			{
				return value;
			}
		}
		SKImage sKImage = kT.Q(P_0);
		lock (vEb)
		{
			if (vEn.TryGetValue(P_0, out SKImage value2))
			{
				sKImage?.Dispose();
				return value2;
			}
			vEn[P_0] = sKImage;
			return sKImage;
		}
	}

	private void k()
	{
		float num = 0f;
		bool flag;
		lock (vEb)
		{
			flag = vEj.QcC.Count > 0;
			foreach (var item2 in vEj.QcC)
			{
				AudioSessionControl item = item2.Session;
				try
				{
					num = Math.Max(num, item.SimpleAudioVolume.Volume);
					flag &= item.SimpleAudioVolume.Mute;
				}
				catch (Exception ex) when ((ex is COMException || ex is InvalidOperationException) ? true : false)
				{
				}
			}
		}
		o__dup102049(num);
		v__dup102056(flag);
	}

	private void v__dup102059(o P_0)
	{
		lock (vEb)
		{
			foreach (var item in P_0.QcC)
			{
				kE.o(item.Session, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hh());
			}
			foreach (MMDevice item2 in P_0.R())
			{
				o__dup102054(item2);
			}
		}
	}

	private static void o__dup102054(IDisposable P_0)
	{
		try
		{
			P_0.Dispose();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hu() + ex.Message);
		}
	}

	public void Dispose()
	{
		vEz = true;
		try
		{
			vEJ?.Wait(2000);
		}
		catch (AggregateException)
		{
		}
		o__dup102052(kz.o.RIl);
		lock (vEb)
		{
			foreach (SKImage value in vEn.Values)
			{
				value?.Dispose();
			}
			vEn.Clear();
		}
	}
}
