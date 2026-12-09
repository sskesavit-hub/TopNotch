using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;
using o;

namespace B;

public sealed class Ba : IEquatable<Ba>
{
	[CompilerGenerated]
	private sealed class o
	{
		public string RVI;

		internal bool o__dup100014(Bg P_0)
		{
			return P_0.v() == RVI;
		}
	}

	[CompilerGenerated]
	private  string vXS;

	[CompilerGenerated]
	private  IReadOnlyList<Bg> vXK;

	[CompilerGenerated]
	private  DateOnly? vXV;

	[CompilerGenerated]
	private  string vXs;

	public static readonly Ba vXY = new Ba(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kk(), Array.Empty<Bg>(), null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	[CompilerGenerated]
	private Type QHO
	{
		[CompilerGenerated]
		get
		{
			return typeof(Ba);
		}
	}

	public Ba(string P_0, IReadOnlyList<Bg> P_1, DateOnly? P_2, string P_3 = "")
	{
		vXS = P_0;
		vXK = P_1;
		vXV = P_2;
		vXs = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vXS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100008(string P_0)
	{
		vXS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Bg> R()
	{
		return vXK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100009(IReadOnlyList<Bg> P_0)
	{
		vXK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateOnly? Q()
	{
		return vXV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100010(DateOnly? P_0)
	{
		vXV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return vXs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vXs = P_0;
	}

	public double? o__dup100011(string P_0, string P_1)
	{
		if (P_0 == P_1)
		{
			return 1.0;
		}
		double? num = R(P_0);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			num = R(P_1);
			if (num.HasValue)
			{
				double valueOrDefault2 = num.GetValueOrDefault();
				if (valueOrDefault > 0.0)
				{
					return valueOrDefault2 / valueOrDefault;
				}
			}
		}
		return null;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KR());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
		if (o__dup100012(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup100012(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KQ());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hG());
		P_0.Append(R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KE());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KW());
		P_0.Append((object?)E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ba? P_0, Ba? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ba? P_0, Ba? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QHO) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vXS)) * -1521134295 + EqualityComparer<IReadOnlyList<Bg>>.Default.GetHashCode(vXK)) * -1521134295 + EqualityComparer<DateOnly?>.Default.GetHashCode(vXV)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vXs);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Ba);
	}

	[CompilerGenerated]
	public bool Equals(Ba? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHO == P_0.QHO && EqualityComparer<string>.Default.Equals(vXS, P_0.vXS) && EqualityComparer<IReadOnlyList<Bg>>.Default.Equals(vXK, P_0.vXK) && EqualityComparer<DateOnly?>.Default.Equals(vXV, P_0.vXV))
			{
				return EqualityComparer<string>.Default.Equals(vXs, P_0.vXs);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Ba W()
	{
		return new Ba(this);
	}

	[CompilerGenerated]
	private Ba(Ba P_0)
	{
		vXS = P_0.vXS;
		vXK = P_0.vXK;
		vXV = P_0.vXV;
		vXs = P_0.vXs;
	}

	[CompilerGenerated]
	public void o__dup100013(out string P_0, out IReadOnlyList<Bg> P_1, out DateOnly? P_2, out string P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}

	[CompilerGenerated]
	private double? R(string P_0)
	{
		if (!(P_0 == v()))
		{
			return R().FirstOrDefault((Bg bg) => bg.v() == P_0)?.R();
		}
		return 1.0;
	}
}
internal sealed class BA
{
	private sealed record Saved(string Day, List<SavedEntry> Entries)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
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
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSl());
			builder.Append((object?)Day);
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSC());
			builder.Append(Entries);
			return true;
		}
	}

	private sealed record SavedEntry(string App, double Seconds, bool Game)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSM());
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
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSD());
			builder.Append((object?)App);
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUg());
			builder.Append(Seconds.ToString());
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSF());
			builder.Append(Game.ToString());
			return true;
		}
	}

	private struct R
	{
		public uint Rsg;

		public uint Rsa;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Q
	{
		public static readonly Q Rse = new Q();

		public static Func<c, SavedEntry> Rst;

		public static Func<SavedEntry, c> Rsw;

		internal SavedEntry o(c P_0)
		{
			return new SavedEntry(P_0.v(), P_0.R().TotalSeconds, P_0.Q());
		}

		internal c o(SavedEntry P_0)
		{
			return new c(P_0.App, TimeSpan.FromSeconds(P_0.Seconds), P_0.Game);
		}
	}

	private static readonly TimeSpan vZY = TimeSpan.FromMinutes(5L);

	private static readonly TimeSpan vZL = TimeSpan.FromMinutes(1L);

	private static readonly TimeSpan vZy = TimeSpan.FromSeconds(1L);

	private static readonly TimeSpan vZr = TimeSpan.FromSeconds(30L);

	private readonly string vZT;

	private readonly Dictionary<string, string> vZq = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private h vZi;

	private DateTime? vZb;

	private DateTime vZj = DateTime.MinValue;

	private bool vZn;

	public BA(string P_0)
	{
		vZT = P_0;
		vZi = o(P_0) ?? h.v__dup82(DateOnly.FromDateTime(DateTime.Now));
	}

	[SpecialName]
	public h o()
	{
		return vZi.R(DateOnly.FromDateTime(DateTime.Now));
	}

	public void o(string P_0, int P_1, bool P_2, bool P_3)
	{
		DateTime now = DateTime.Now;
		DateTime? dateTime = vZb;
		if (dateTime.HasValue)
		{
			DateTime valueOrDefault = dateTime.GetValueOrDefault();
			TimeSpan timeSpan = now - valueOrDefault;
			if (timeSpan < vZy)
			{
				return;
			}
			vZb = now;
			if (!(timeSpan > vZr) && P_0.Length != 0 && (P_2 || P_3 || !(Q__dup100169() > vZY)))
			{
				vZi = vZi.o__dup86(DateOnly.FromDateTime(now), o(P_0, P_1), timeSpan, P_2);
				vZn = true;
				if (now - vZj >= vZL)
				{
					R__dup100168();
				}
			}
		}
		else
		{
			vZb = now;
		}
	}

	public void v()
	{
		vZb = null;
	}

	public void R__dup100168()
	{
		vZj = DateTime.Now;
		if (!vZn)
		{
			return;
		}
		try
		{
			File.WriteAllText(vZT, JsonSerializer.Serialize(new Saved(vZi.v__dup81().ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc()), (from P_0 in vZi.R()
				select new SavedEntry(P_0.v(), P_0.R().TotalSeconds, P_0.Q())).ToList())));
			vZn = false;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kh() + ex.Message);
		}
	}

	private static h? o(string P_0)
	{
		try
		{
			if (!File.Exists(P_0))
			{
				return null;
			}
			Saved saved = JsonSerializer.Deserialize<Saved>(File.ReadAllText(P_0));
			if ((object)saved == null || !DateOnly.TryParseExact(saved.Day, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc(), out var result))
			{
				return null;
			}
			DateOnly dateOnly = result;
			List<c> list = new List<c>();
			list.AddRange(saved.Entries.Select((SavedEntry savedEntry) => new c(savedEntry.App, TimeSpan.FromSeconds(savedEntry.Seconds), savedEntry.Game)));
			return new h(dateOnly, new _003C_003Ez__ReadOnlyList<c>(list));
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KI() + ex.Message);
			return null;
		}
	}

	private string o(string P_0, int P_1)
	{
		if (vZq.TryGetValue(P_0, out string value))
		{
			return value;
		}
		string text = P_0;
		try
		{
			using Process process = Process.GetProcessById(P_1);
			string text2 = process.MainModule?.FileVersionInfo.FileDescription?.Trim();
			if (!string.IsNullOrEmpty(text2) && text2.Length <= 40)
			{
				text = text2;
			}
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception || ex is NotSupportedException) ? true : false)
		{
		}
		if (text == P_0 && text.Length > 0)
		{
			text = char.ToUpperInvariant(text[0]) + text.Substring(1);
		}
		vZq[P_0] = text;
		return text;
	}

	private static TimeSpan Q__dup100169()
	{
		R r2 = new R
		{
			Rsg = (uint)Marshal.SizeOf<R>()
		};
		if (!o(ref r2))
		{
			return TimeSpan.Zero;
		}
		return TimeSpan.FromMilliseconds((uint)(Environment.TickCount - (int)r2.Rsa));
	}

	[DllImport("user32.dll", EntryPoint = "GetLastInputInfo")]
	private static extern bool o(ref R P_0);
}
