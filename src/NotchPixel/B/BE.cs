using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Scene;
using NotchPixel.Services;
using Q;
using SkiaSharp;
using W;
using Windows.ApplicationModel;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;
using X;
using Z;
using v;

namespace B;

public sealed class BE : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RIb = new o();

		public static Func<AdaptiveNotificationText, string> RIj;

		internal string o__dup100275(AdaptiveNotificationText P_0)
		{
			return P_0.Text;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public uint RIn;

		internal bool o(UserNotification P_0)
		{
			return P_0.Id == RIn;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Qr RIJ;

		public BQ RIm;

		internal void o()
		{
			XT.o(RIJ, RIm.R());
		}
	}

	private readonly Bd vWY = new Bd();

	private static readonly TimeSpan vWL = TimeSpan.FromSeconds(3L);

	private static readonly TimeSpan vWy = TimeSpan.FromSeconds(12L);

	private const int vWr = 20;

	private readonly HashSet<uint> vWT = new HashSet<uint>();

	private UserNotificationListener? vWq;

	private Timer? vWi;

	private int vWb;

	private int vWj;

	private TimeSpan vWn = vWL;

	[CompilerGenerated]
	private bool vWJ = true;

	private bool vWm;

	[CompilerGenerated]
	private NotificationAccess vWz;

	[CompilerGenerated]
	private Action<BQ>? vWG;

	[SpecialName]
	[CompilerGenerated]
	public bool o__dup100260()
	{
		return vWJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100261(bool P_0)
	{
		vWJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public NotificationAccess v__dup100272()
	{
		return vWz;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100262(NotificationAccess P_0)
	{
		vWz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100263(Action<BQ>? value)
	{
		Action<BQ> action = vWG;
		Action<BQ> action2;
		do
		{
			action2 = action;
			Action<BQ> value2 = (Action<BQ>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vWG, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100273(Action<BQ>? value)
	{
		Action<BQ> action = vWG;
		Action<BQ> action2;
		do
		{
			action2 = action;
			Action<BQ> value2 = (Action<BQ>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vWG, value2, action2);
		}
		while ((object)action != action2);
	}

	public async Task R__dup100274()
	{
		if (!ZD.E())
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuo());
			return;
		}
		try
		{
			vWq = UserNotificationListener.Current;
			UserNotificationListenerAccessStatus userNotificationListenerAccessStatus = await vWq.RequestAccessAsync();
			o__dup100262((userNotificationListenerAccessStatus != UserNotificationListenerAccessStatus.Allowed) ? NotificationAccess.Denied : NotificationAccess.Allowed);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuv());
			defaultInterpolatedStringHandler.AppendFormatted(userNotificationListenerAccessStatus);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			if (v__dup100272() != NotificationAccess.Allowed)
			{
				return;
			}
			foreach (UserNotification item in await vWq.GetNotificationsAsync(NotificationKinds.Toast))
			{
				vWT.Add(item.Id);
			}
			try
			{
				vWq.NotificationChanged += o__dup100264;
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuR() + ex.Message + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuQ());
			}
			vWi = new Timer((object? P_0) =>
			{
				P_0 = E();
			}, null, vWL, vWL);
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuE() + ex2.Message);
			o__dup100262(NotificationAccess.Unavailable);
		}
	}

	private void o__dup100264(UserNotificationListener P_0, UserNotificationChangedEventArgs P_1)
	{
		if (!vWm)
		{
			Q();
			if (P_1.ChangeKind == UserNotificationChangedKind.Added)
			{
				o__dup100267(P_1.UserNotificationId);
			}
		}
	}

	private void Q()
	{
		Interlocked.Exchange(ref vWj, 0);
		o__dup100265(vWL);
	}

	private void o__dup100265(TimeSpan P_0)
	{
		lock (vWT)
		{
			if (vWm || vWi == null || vWn == P_0)
			{
				return;
			}
			vWn = P_0;
			try
			{
				vWi.Change(P_0, P_0);
			}
			catch (ObjectDisposedException)
			{
			}
		}
	}

	private async Task E()
	{
		if (vWm || (object)vWq == null || !o__dup100260() || Interlocked.Exchange(ref vWb, 1) == 1)
		{
			return;
		}
		try
		{
			uint[] array;
			lock (vWT)
			{
				array = vWT.ToArray();
			}
			IReadOnlyList<UserNotification> readOnlyList = await vWq.GetNotificationsAsync(NotificationKinds.Toast);
			bool flag = false;
			foreach (UserNotification item in readOnlyList)
			{
				bool flag2;
				lock (vWT)
				{
					flag2 = !vWT.Contains(item.Id);
				}
				if (flag2)
				{
					flag = true;
					await o__dup100268(item);
				}
			}
			o__dup100266(array, readOnlyList);
			if (flag)
			{
				Q();
			}
			else if (Interlocked.Increment(ref vWj) >= 20)
			{
				o__dup100265(vWy);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuW() + ex.Message);
		}
		finally
		{
			Interlocked.Exchange(ref vWb, 0);
		}
	}

	private void o__dup100266(uint[] P_0, IReadOnlyList<UserNotification> P_1)
	{
		if (P_0.Length == 0)
		{
			return;
		}
		HashSet<uint> hashSet = new HashSet<uint>(P_1.Count);
		foreach (UserNotification item2 in P_1)
		{
			hashSet.Add(item2.Id);
		}
		lock (vWT)
		{
			foreach (uint item in P_0)
			{
				if (!hashSet.Contains(item))
				{
					vWT.Remove(item);
				}
			}
		}
	}

	private async Task o__dup100267(uint P_0)
	{
		if (vWm || (object)vWq == null)
		{
			return;
		}
		try
		{
			lock (vWT)
			{
				if (vWT.Contains(P_0))
				{
					return;
				}
			}
			UserNotification userNotification = (await vWq.GetNotificationsAsync(NotificationKinds.Toast)).FirstOrDefault((UserNotification userNotification2) => userNotification2.Id == P_0);
			if ((object)userNotification != null)
			{
				await o__dup100268(userNotification);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIP() + ex.Message);
		}
	}

	private async Task o__dup100268(UserNotification P_0)
	{
		uint id = P_0.Id;
		lock (vWT)
		{
			if (!vWT.Add(id))
			{
				return;
			}
		}
		if (!o__dup100260())
		{
			return;
		}
		try
		{
			NotificationBinding notificationBinding = P_0.Notification.Visual.GetBinding(KnownNotificationBindings.ToastGeneric) ?? P_0.Notification.Visual.Bindings.FirstOrDefault();
			string text = P_0.AppInfo.DisplayInfo.DisplayName ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			string text2 = P_0.AppInfo.AppUserModelId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			string text3 = o__dup100269(P_0.AppInfo);
			Qi qi = Qi.o(notificationBinding?.GetTextElements().Select((AdaptiveNotificationText adaptiveNotificationText) => adaptiveNotificationText.Text) ?? Array.Empty<string>(), text);
			SKImage icon = await vWY.o__dup100197(P_0, text2, text);
			vWG?.Invoke(new BQ(id, text, text2, qi.v(), qi.Q(), icon, NoticeGlyph.None, qi.R(), text3));
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIP() + ex.Message);
		}
	}

	private static string o__dup100269(AppInfo P_0)
	{
		try
		{
			return P_0.PackageFamilyName ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		catch (Exception)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
	}

	public static void o__dup100270(BQ P_0)
	{
		Qr RIJ = P_0.l();
		if (RIJ.R())
		{
			Task.Run(() =>
			{
				XT.o(RIJ, P_0.R());
			});
		}
	}

	public void Dispose()
	{
		lock (vWT)
		{
			vWm = true;
			vWi?.Dispose();
		}
	}

	[CompilerGenerated]
	private void o__dup100271(object? P_0)
	{
		P_0 = E();
	}
}
internal sealed class Be : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RVu = new o();

		public static Func<JsonProperty, (DateOnly Day, JsonElement Rates)> RVS;

		public static Func<(DateOnly Day, JsonElement Rates), DateOnly> RVK;

		internal (DateOnly Day, JsonElement Rates) o__dup100289(JsonProperty P_0)
		{
			return (Day: DateOnly.ParseExact(P_0.Name, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc(), CultureInfo.InvariantCulture), Rates: P_0.Value);
		}

		internal DateOnly o__dup100290((DateOnly Day, JsonElement Rates) d)
		{
			return d.Day;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string RVV;

		internal bool o((DateOnly Day, JsonElement Rates) d)
		{
			JsonElement value;
			return d.Rates.TryGetProperty(RVV, out value);
		}

		internal double v__dup100291((DateOnly Day, JsonElement Rates) d)
		{
			return d.Rates.GetProperty(RVV).GetDouble();
		}
	}

	private static readonly TimeSpan vXL = TimeSpan.FromHours(1);

	private readonly HttpClient vXy = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(15L)
	};

	private readonly Timer vXr;

	private volatile Ba vXT = Ba.vXY;

	private (string Base, IReadOnlyList<string> Targets) vXq = (Base: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kk(), Targets: Array.Empty<string>());

	private bool vXi;

	[CompilerGenerated]
	private Action? vXb;

	public Be()
	{
		vXr = new Timer((object? P_0) =>
		{
			P_0 = R();
		}, null, -1, -1);
		vXy.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wh());
	}

	[SpecialName]
	public Ba o__dup100282()
	{
		return vXT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100283(Action? P_0)
	{
		Action action = vXb;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vXb, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100287(Action? P_0)
	{
		Action action = vXb;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vXb, value, action2);
		}
		while ((object)action != action2);
	}

	public void o__dup100284(string? P_0)
	{
		(string, IReadOnlyList<string>) tuple = vp.o__dup520(P_0);
		if (!(tuple.Item1 == vXq.Base) || !tuple.Item2.SequenceEqual(vXq.Targets))
		{
			vXq = tuple;
			vXT = new Ba(tuple.Item1, Array.Empty<Bg>(), null, (tuple.Item2.Count == 0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KB());
			if (vXi)
			{
				vXr.Change(TimeSpan.Zero, vXL);
			}
			vXb?.Invoke();
		}
	}

	[SpecialName]
	public bool v__dup100288()
	{
		return vXi;
	}

	[SpecialName]
	public void o__dup100285(bool P_0)
	{
		if (vXi != P_0)
		{
			vXi = P_0;
			vXr.Change(P_0 ? TimeSpan.Zero : Timeout.InfiniteTimeSpan, P_0 ? vXL : Timeout.InfiniteTimeSpan);
		}
	}

	private async Task R()
	{
		string text;
		IReadOnlyList<string> readOnlyList;
		(text, readOnlyList) = vXq;
		if (readOnlyList.Count == 0)
		{
			return;
		}
		try
		{
			string value = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-9.0)).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc(), CultureInfo.InvariantCulture);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vub());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuj());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vun());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), readOnlyList));
			string requestUri = defaultInterpolatedStringHandler.ToStringAndClear();
			using JsonDocument jsonDocument = JsonDocument.Parse(await vXy.GetStringAsync(requestUri));
			List<(DateOnly, JsonElement)> list = (from P_0 in jsonDocument.RootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuJ()).EnumerateObject()
				select (Day: DateOnly.ParseExact(P_0.Name, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc(), CultureInfo.InvariantCulture), Rates: P_0.Value) into d
				orderby d.Day
				select d).ToList();
			if (list.Count == 0)
			{
				throw new InvalidDataException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vum());
			}
			List<Bg> list2 = new List<Bg>();
			foreach (string RVV in readOnlyList)
			{
				List<double> list3 = list.Where(((DateOnly Day, JsonElement Rates) d) => d.Rates.TryGetProperty(RVV, out var _)).Select(((DateOnly Day, JsonElement Rates) d) => d.Rates.GetProperty(RVV).GetDouble()).ToList();
				if (list3.Count == 0)
				{
					continue;
				}
				double? num;
				if (list3.Count > 1)
				{
					if (list3[list3.Count - 2] > 0.0)
					{
						num = (list3[list3.Count - 1] - list3[list3.Count - 2]) / list3[list3.Count - 2] * 100.0;
						goto IL_039d;
					}
				}
				num = null;
				goto IL_039d;
				IL_039d:
				double? num2 = num;
				list2.Add(new Bg(RVV, list3[list3.Count - 1], num2, list3));
			}
			IReadOnlyList<string> readOnlyList2 = readOnlyList;
			var (text2, readOnlyList3) = vXq;
			if (text != text2 || readOnlyList2 != readOnlyList3)
			{
				return;
			}
			vXT = new Ba(text, list2, list[list.Count - 1].Item1, (list2.Count == 0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dC() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuz() + ex.Message);
			if (vXT.R().Count == 0)
			{
				Be be = this;
				Ba ba = vXT.W();
				ba.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mw());
				be.vXT = ba;
			}
		}
		vXb?.Invoke();
	}

	public void Dispose()
	{
		vXr.Dispose();
		vXy.Dispose();
	}

	[CompilerGenerated]
	private void o__dup100286(object? P_0)
	{
		P_0 = R();
	}
}
