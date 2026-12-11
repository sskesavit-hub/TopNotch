using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Services;
using W;
using Windows.Devices.Geolocation;
using Z;

namespace B;

internal sealed class Bj : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RTM = new o();

		public static Func<string, bool> RTD;

		internal bool o__dup100456(string P_0)
		{
			return P_0.Length > 0;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string[] RTF;

		internal bool o(Bi P_0)
		{
			return RTF.All((string value) => P_0.R().Contains(value, StringComparison.OrdinalIgnoreCase) || P_0.Q().Contains(value, StringComparison.OrdinalIgnoreCase));
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Bi RTx;

		internal bool o(string P_0)
		{
			if (!RTx.R().Contains(P_0, StringComparison.OrdinalIgnoreCase))
			{
				return RTx.Q().Contains(P_0, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public JsonElement RTp;

		internal string o(string P_0)
		{
			return v__dup100453(RTp, P_0);
		}
	}

	private static readonly TimeSpan vMV = TimeSpan.FromMinutes(20L);

	private readonly HttpClient vMs = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(15L)
	};

	private readonly Timer vMY;

	private string vML = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private double? vMy;

	private double? vMr;

	private bool vMT;

	private static readonly CultureInfo vMq = CultureInfo.InvariantCulture;

	private (double Lat, double Lon, string Name)? vMi;

	private volatile Bb vMb = Bb.vMK;

	private volatile string vMj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private Action? vMn;

	private volatile bool vMJ;

	private volatile bool vMm;

	private static readonly HttpClient vMz = E();

	[SpecialName]
	public Bb o__dup100438()
	{
		return vMb;
	}

	[SpecialName]
	public string v__dup100450()
	{
		return vMj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100439(Action? P_0)
	{
		Action action = vMn;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vMn, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100451(Action? P_0)
	{
		Action action = vMn;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vMn, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public bool R__dup100454()
	{
		return vMJ;
	}

	[SpecialName]
	public void o__dup100440(bool P_0)
	{
		if (vMJ != P_0)
		{
			vMJ = P_0;
			if (P_0 && vML.Length > 0)
			{
				vMY.Change(TimeSpan.Zero, vMV);
			}
		}
	}

	public Bj()
	{
		vMY = new Timer((object? P_0) =>
		{
			P_0 = Q__dup100455();
		}, null, -1, -1);
		vMs.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wh());
	}

	public void o__dup100441(string P_0, double? P_1, double? P_2, bool P_3, bool P_4 = false)
	{
		P_0 = P_0.Trim();
		vMm = P_4;
		if (P_0 == vML && P_1 == vMy && P_2 == vMr && P_3 == vMT)
		{
			return;
		}
		(double, double, string)? tuple;
		if (P_0 != vML || P_1 != vMy || P_2 != vMr)
		{
			if (P_1.HasValue)
			{
				double valueOrDefault = P_1.GetValueOrDefault();
				if (P_2.HasValue)
				{
					double valueOrDefault2 = P_2.GetValueOrDefault();
					tuple = (valueOrDefault, valueOrDefault2, o__dup100444(P_0));
					goto IL_01d6;
				}
			}
			tuple = null;
			goto IL_01d6;
		}
		goto IL_01db;
		IL_01db:
		vML = P_0;
		vMy = P_1;
		vMr = P_2;
		vMT = P_3;
		Bb bb;
		if (P_0.Length <= 0)
		{
			bb = Bb.vMK;
		}
		else
		{
			bb = Bb.vMK.g();
			bb.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KB());
		}
		vMb = bb;
		vMj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		if (P_0.Length == 0)
		{
			vMY.Change(-1, -1);
			vMn?.Invoke();
		}
		else
		{
			vMY.Change(TimeSpan.Zero, vMV);
		}
		return;
		IL_01d6:
		vMi = tuple;
		goto IL_01db;
	}

	private async Task Q__dup100455()
	{
		string text = vML;
		if (text.Length == 0)
		{
			return;
		}
		try
		{
			(double, double, string)? tuple = vMi;
			if (!tuple.HasValue)
			{
				(double, double, string)? tuple2 = await v__dup100452(text);
				if (text != vML)
				{
					return;
				}
				tuple = vMi;
				if (!tuple.HasValue)
				{
					vMi = tuple2;
				}
			}
			tuple = vMi;
			if (!tuple.HasValue)
			{
				vMj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKx();
				if (!vMb.p())
				{
					Bj bj = this;
					Bb bb = Bb.vMK.g();
					bb.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mf());
					bj.vMb = bb;
				}
				vMn?.Invoke();
				return;
			}
			(double Lat, double Lon, string Name) valueOrDefault = tuple.GetValueOrDefault();
			string text2 = (vMT ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKg() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKp());
			IFormatProvider provider = vMq;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(59, 2, provider);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKa());
			handler.AppendFormatted(valueOrDefault.Lat, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKe());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKt());
			handler.AppendFormatted(valueOrDefault.Lon, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKe());
			string requestUri = string.Create(provider, ref handler) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKw() + text2;
			using JsonDocument jsonDocument = JsonDocument.Parse(await vMs.GetStringAsync(requestUri));
			JsonElement property = jsonDocument.RootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMv());
			JsonElement property2 = jsonDocument.RootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKf());
			int @int = property.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKA()).GetInt32();
			bool flag = property.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKd()).GetInt32() == 1;
			(int?, double?) last = (vMb.F(), vMb.x());
			vMb = new Bb(valueOrDefault.Name, property.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKO()).GetDouble(), property2.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKH())[0].GetDouble(), property2.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKU())[0].GetDouble(), o__dup100448(@int, flag), vMT, DateTimeOffset.Now, vMm, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), @int, flag, o__dup100443(property2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKc()), o__dup100443(property2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKh()), (jsonDocument.RootElement.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKI(), out var value) && value.TryGetInt32(out var value2)) ? TimeSpan.FromSeconds(value2) : TimeSpan.Zero);
			if (vMJ)
			{
				vMb = await o__dup100442(vMb, valueOrDefault.Lat, valueOrDefault.Lon, last);
			}
			vMj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		catch (Exception ex)
		{
			vMj = ex.Message;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKu() + ex.Message);
			if (!vMb.p())
			{
				Bj bj2 = this;
				Bb bb2 = Bb.vMK.g();
				bb2.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mw());
				bj2.vMb = bb2;
			}
		}
		vMn?.Invoke();
	}

	private async Task<Bb> o__dup100442(Bb P_0, double P_1, double P_2, (int? UsAqi, double? Pm25) last)
	{
		try
		{
			IFormatProvider provider = vMq;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(109, 2, provider);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVQ());
			handler.AppendFormatted(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKe());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKt());
			handler.AppendFormatted(P_2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKe());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVE());
			string requestUri = string.Create(provider, ref handler);
			using JsonDocument jsonDocument = JsonDocument.Parse(await vMs.GetStringAsync(requestUri));
			JsonElement property = jsonDocument.RootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMv());
			int? num = ((property.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVW(), out var value) && value.ValueKind == JsonValueKind.Number) ? new int?((int)Math.Round(value.GetDouble())) : ((int?)null));
			double? num2 = ((property.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVk(), out var value2) && value2.ValueKind == JsonValueKind.Number) ? new double?(value2.GetDouble()) : ((double?)null));
			Bb bb = P_0.g();
			bb.o(num);
			bb.o(num2);
			return bb;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVB() + ex.Message);
			Bb bb2 = P_0.g();
			bb2.o(last.UsAqi);
			bb2.o(last.Pm25);
			return bb2;
		}
	}

	private static DateTime? o__dup100443(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Array || value.GetArrayLength() <= 0 || value[0].ValueKind != JsonValueKind.String || !DateTime.TryParse(value[0].GetString(), vMq, DateTimeStyles.None, out var result))
		{
			return null;
		}
		return result;
	}

	private static string o__dup100444(string P_0)
	{
		return P_0.Split(',')[0].Trim();
	}

	private async Task<(double, double, string)?> v__dup100452(string P_0)
	{
		string[] array = P_0.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length == 0)
		{
			return null;
		}
		IReadOnlyList<Bi> readOnlyList = await o__dup100446(vMs, array[0], 10);
		if (readOnlyList.Count == 0)
		{
			return null;
		}
		string[] RTF = array.Skip(1).ToArray();
		Bi bi = readOnlyList.FirstOrDefault((Bi bi2) => RTF.All((string value) => bi2.R().Contains(value, StringComparison.OrdinalIgnoreCase) || bi2.Q().Contains(value, StringComparison.OrdinalIgnoreCase))) ?? readOnlyList[0];
		return (bi.E(), bi.W(), bi.v());
	}

	private static HttpClient E()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(10L);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sw());
		return httpClient;
	}

	public static async Task<IReadOnlyList<Bi>> o__dup100445(string P_0, CancellationToken P_1 = default(CancellationToken))
	{
		P_0 = P_0.Split(',')[0].Trim();
		if (P_0.Length < 2)
		{
			return Array.Empty<Bi>();
		}
		try
		{
			return await o__dup100446(vMz, P_0, 8, P_1);
		}
		catch (Exception ex) when (!P_1.IsCancellationRequested)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKn() + ex.Message);
			return Array.Empty<Bi>();
		}
	}

	private static string v__dup100453(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return value.GetString() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
	}

	private static async Task<IReadOnlyList<Bi>> o__dup100446(HttpClient P_0, string P_1, int P_2, CancellationToken P_3 = default(CancellationToken))
	{
		string twoLetterISOLanguageName = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKJ());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_1));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKm());
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKz());
		defaultInterpolatedStringHandler.AppendFormatted(twoLetterISOLanguageName);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKG());
		string requestUri = defaultInterpolatedStringHandler.ToStringAndClear();
		using JsonDocument jsonDocument = JsonDocument.Parse(await P_0.GetStringAsync(requestUri, P_3));
		if (!jsonDocument.RootElement.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKP(), out var value))
		{
			return Array.Empty<Bi>();
		}
		List<Bi> list = new List<Bi>();
		foreach (JsonElement item in value.EnumerateArray())
		{
			list.Add(new Bi(v__dup100453(item, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iq()), v__dup100453(item, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVo()), v__dup100453(item, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKb()), item.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVv()).GetDouble(), item.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVR()).GetDouble()));
		}
		return list;
	}

	public static async Task<(Bi? Place, string Why)> W()
	{
		_ = 2;
		try
		{
			if (await Geolocator.RequestAccessAsync() != GeolocationAccessStatus.Allowed)
			{
				return (Place: null, Why: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKC()));
			}
			Geoposition geoposition = await new Geolocator
			{
				DesiredAccuracy = PositionAccuracy.Default
			}.GetGeopositionAsync(TimeSpan.FromMinutes(30L), TimeSpan.FromSeconds(10L));
			double latitude = geoposition.Coordinate.Point.Position.Latitude;
			double longitude = geoposition.Coordinate.Point.Position.Longitude;
			var (text, text2, text3) = await o__dup100447(latitude, longitude);
			return (Place: new Bi((text.Length > 0) ? text : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKM()), text2, text3, Math.Round(latitude, 3), Math.Round(longitude, 3)), Why: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKD() + ex.Message);
			return (Place: null, Why: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKF()));
		}
	}

	private static async Task<(string Name, string Region, string Country)> o__dup100447(double P_0, double P_1)
	{
		try
		{
			string twoLetterISOLanguageName = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
			IFormatProvider provider = vMq;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(90, 3, provider);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKS());
			handler.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKK());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKV());
			handler.AppendFormatted(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKK());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKs());
			handler.AppendFormatted(twoLetterISOLanguageName);
			string requestUri = string.Create(provider, ref handler);
			using JsonDocument jsonDocument = JsonDocument.Parse(await vMz.GetStringAsync(requestUri));
			if (!jsonDocument.RootElement.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKY(), out var RTp))
			{
				return (Name: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Region: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Country: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			return (Name: new string[5]
			{
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKL(),
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKy(),
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKr(),
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKT(),
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKq()
			}.Select((string text) => v__dup100453(RTp, text)).FirstOrDefault((string text) => text.Length > 0) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Region: v__dup100453(RTp, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKi()), Country: v__dup100453(RTp, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKb()));
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKj() + ex.Message);
			return (Name: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Region: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Country: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
	}

	public static WeatherIcon o__dup100448(int P_0, bool P_1)
	{
		if (P_0 <= 77)
		{
			if (P_0 <= 67)
			{
				if (P_0 >= 51)
				{
					return WeatherIcon.Rain;
				}
				switch (P_0)
				{
				case 0:
					return (!P_1) ? WeatherIcon.Moon : WeatherIcon.Sun;
				case 1:
				case 2:
					return P_1 ? WeatherIcon.PartlyCloudy : WeatherIcon.PartlyCloudyNight;
				case 3:
					return WeatherIcon.Cloud;
				case 45:
				case 48:
					return WeatherIcon.Fog;
				}
			}
			else if (P_0 >= 71)
			{
				return WeatherIcon.Snow;
			}
		}
		else if (P_0 <= 82)
		{
			if (P_0 >= 80)
			{
				return WeatherIcon.Rain;
			}
		}
		else
		{
			if (P_0 >= 95)
			{
				return WeatherIcon.Storm;
			}
			if ((uint)(P_0 - 85) <= 1u)
			{
				return WeatherIcon.Snow;
			}
		}
		return WeatherIcon.Cloud;
	}

	public void Dispose()
	{
		vMY.Dispose();
		vMs.Dispose();
	}

	[CompilerGenerated]
	private void o__dup100449(object? P_0)
	{
		P_0 = Q__dup100455();
	}
}
public sealed class BJ : IEquatable<BJ>
{
	[CompilerGenerated]
	private  string vxE;

	[CompilerGenerated]
	private  string vxW;

	[CompilerGenerated]
	private  string vxk;

	[CompilerGenerated]
	private  string vxB;

	[CompilerGenerated]
	private Type QHV
	{
		[CompilerGenerated]
		get
		{
			return typeof(BJ);
		}
	}

	public BJ(string P_0, string P_1, string P_2, string P_3 = "")
	{
		vxE = P_0;
		vxW = P_1;
		vxk = P_2;
		vxB = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vxE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vxE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vxW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vxW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return vxk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		vxk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return vxB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		vxB = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LL());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ly());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ny());
		P_0.Append((object?)Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lr());
		P_0.Append((object?)E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BJ? P_0, BJ? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BJ? P_0, BJ? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QHV) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vxE)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vxW)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vxk)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vxB);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as BJ);
	}

	[CompilerGenerated]
	public bool Equals(BJ? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHV == P_0.QHV && EqualityComparer<string>.Default.Equals(vxE, P_0.vxE) && EqualityComparer<string>.Default.Equals(vxW, P_0.vxW) && EqualityComparer<string>.Default.Equals(vxk, P_0.vxk))
			{
				return EqualityComparer<string>.Default.Equals(vxB, P_0.vxB);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public BJ W()
	{
		return new BJ(this);
	}

	[CompilerGenerated]
	private BJ(BJ P_0)
	{
		vxE = P_0.vxE;
		vxW = P_0.vxW;
		vxk = P_0.vxk;
		vxB = P_0.vxB;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out string P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
