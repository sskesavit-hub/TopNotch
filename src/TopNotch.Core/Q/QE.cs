using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;
using o;

namespace Q;

public sealed class QE : IEquatable<QE>
{
	[CompilerGenerated]
	private  string ZZ;

	[CompilerGenerated]
	private  string ZN;

	[CompilerGenerated]
	private  string Zl;

	[CompilerGenerated]
	private  bool ZC;

	[CompilerGenerated]
	private  bool ZM;

	[CompilerGenerated]
	private Type QAq
	{
		[CompilerGenerated]
		get
		{
			return typeof(QE);
		}
	}

	public QE(string P_0, string P_1, string P_2, bool P_3 = true, bool P_4 = false)
	{
		ZZ = P_0;
		ZN = P_1;
		Zl = P_2;
		ZC = P_3;
		ZM = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return ZZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		ZZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return ZN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		ZN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return Zl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		Zl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return ZC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		ZC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return ZM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		ZM = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wY());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BH());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wL());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wy());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wr());
		P_0.Append(W().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QE? P_0, QE? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QE? P_0, QE? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(QAq) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ZZ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ZN)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zl)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ZC)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ZM);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QE);
	}

	[CompilerGenerated]
	public bool Equals(QE? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAq == P_0.QAq && EqualityComparer<string>.Default.Equals(ZZ, P_0.ZZ) && EqualityComparer<string>.Default.Equals(ZN, P_0.ZN) && EqualityComparer<string>.Default.Equals(Zl, P_0.Zl) && EqualityComparer<bool>.Default.Equals(ZC, P_0.ZC))
			{
				return EqualityComparer<bool>.Default.Equals(ZM, P_0.ZM);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QE k()
	{
		return new QE(this);
	}

	[CompilerGenerated]
	private QE(QE P_0)
	{
		ZZ = P_0.ZZ;
		ZN = P_0.ZN;
		Zl = P_0.Zl;
		ZC = P_0.ZC;
		ZM = P_0.ZM;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out bool P_3, out bool P_4)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
	}
}
public static class Qe
{
	public const string NE = "https://www.youtube.com/youtubei/v1/live_chat/get_live_chat?prettyPrint=false";

	public static string o(string P_0)
	{
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ap() + P_0;
	}

	private static Regex o()
	{
		return global::o.R.R__dup143;
	}

	private static Regex v()
	{
		return global::o.Q.Q__dup132;
	}

	private static Regex R()
	{
		return global::o.E.E__dup25;
	}

	private static Regex Q()
	{
		return global::o.W.W__dup193;
	}

	private static Regex E()
	{
		return k.k__dup91;
	}

	private static Regex W()
	{
		return B.B__dup12;
	}

	public static Qp? v(string P_0)
	{
		string text = P_0.Trim();
		if (text.Length == 0 || text.Contains(' '))
		{
			return null;
		}
		if (!text.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ag(), StringComparison.OrdinalIgnoreCase) && !text.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aa(), StringComparison.OrdinalIgnoreCase))
		{
			if (text.Contains('/') || (text.Contains('.') && !text.StartsWith('@')))
			{
				return null;
			}
			string text2 = (text.StartsWith('@') ? text : (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ae() + text));
			if (!v().IsMatch(text2))
			{
				return null;
			}
			return new Qp(null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.At() + text2 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aw());
		}
		int startIndex = text.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Af(), StringComparison.OrdinalIgnoreCase);
		string text3 = text.Substring(startIndex);
		int num = text3.IndexOf('/');
		if (num < 0)
		{
			return null;
		}
		string text4 = text3.Substring(0, num).ToLowerInvariant();
		string text5 = text3.Substring(num + 1);
		string text6 = (text5.Contains('?') ? text5.Substring(text5.IndexOf('?') + 1) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		string[] array = text5.Split('?', '#')[0].Split('/', StringSplitOptions.RemoveEmptyEntries);
		if (text4.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aa(), StringComparison.Ordinal))
		{
			if (array.Length == 0 || !o().IsMatch(array[0]))
			{
				return null;
			}
			return new Qp(array[0], null);
		}
		if (array.Length != 0 && array[0] == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AA())
		{
			string[] array2 = text6.Split('&');
			foreach (string text7 in array2)
			{
				if (text7.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ad(), StringComparison.Ordinal) && o().IsMatch(text7.Substring(2)))
				{
					return new Qp(text7.Substring(2), null);
				}
			}
			return null;
		}
		if (array.Length > 1 && array[0] == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AO() && o().IsMatch(array[1]))
		{
			return new Qp(array[1], null);
		}
		if (array.Length != 0 && array[0].StartsWith('@') && v().IsMatch(array[0]))
		{
			return new Qp(null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.At() + array[0] + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aw());
		}
		bool flag = array.Length > 1;
		if (flag)
		{
			string text8 = array[0];
			bool flag2 = ((text8 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AH() || text8 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vF() || text8 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AU()) ? true : false);
			flag = flag2;
		}
		if (flag && R().IsMatch(array[1]))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.At());
			defaultInterpolatedStringHandler.AppendFormatted(array[0]);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ac());
			defaultInterpolatedStringHandler.AppendFormatted(array[1]);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aw());
			return new Qp(null, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return null;
	}

	public static string? R(string P_0)
	{
		Match match = Q().Match(P_0);
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[1].Value;
	}

	public static Qg? o(string P_0, DateTimeOffset P_1)
	{
		string text = v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ah());
		if (text == null)
		{
			return null;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			if (!jsonDocument.RootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AI(), out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Au(), out var value2) || value2.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			string text2 = v(value2) ?? R(value2).Continuation;
			if (text2 == null)
			{
				return null;
			}
			Match match = E().Match(P_0);
			Match match2 = W().Match(P_0);
			return new Qg(text2, match.Success ? match.Groups[1].Value : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AS(), match2.Success ? match2.Groups[1].Value : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), o(value2, P_1));
		}
		catch (Exception ex) when ((ex is JsonException || ex is InvalidOperationException) ? true : false)
		{
			return null;
		}
	}

	public static string o(string P_0, string P_1)
	{
		return JsonSerializer.Serialize(new Dictionary<string, object>
		{
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AK()] = new Dictionary<string, object> { [AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AV()] = new Dictionary<string, string>
			{
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.As()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AY(),
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AL()] = P_0,
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ay()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kB()
			} },
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ar()] = P_1
		});
	}

	public static Qa v(string P_0, DateTimeOffset P_1)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object || !jsonDocument.RootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AT(), out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aq(), out var value2) || value2.ValueKind != JsonValueKind.Object)
			{
				return Qa.NQ;
			}
			var (continuation, num) = R(value2);
			return new Qa(o(value2, P_1), continuation, num, o(value2));
		}
		catch (Exception ex) when ((ex is JsonException || ex is InvalidOperationException) ? true : false)
		{
			return Qa.NQ;
		}
	}

	private static List<string> o(JsonElement P_0)
	{
		List<string> list = new List<string>();
		if (!P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ai(), out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return list;
		}
		foreach (JsonElement item in value.EnumerateArray())
		{
			if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ab(), out var value2) && value2.ValueKind == JsonValueKind.Object && value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aj(), out var value3) && value3.ValueKind == JsonValueKind.String)
			{
				list.Add(value3.GetString());
			}
		}
		return list;
	}

	private static string? v(JsonElement P_0)
	{
		if (!P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.An(), out var value) || !value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AJ(), out var value2) || !value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Am(), out var value3) || !value3.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Az(), out var value4) || !value4.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AG(), out var value5) || value5.ValueKind != JsonValueKind.Array || value5.GetArrayLength() < 2)
		{
			return null;
		}
		if (!value5[value5.GetArrayLength() - 1].TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ar(), out var value6) || !value6.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AP(), out var value7) || !value7.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ar(), out var value8))
		{
			return null;
		}
		return value8.GetString();
	}

	private static (string? Continuation, int TimeoutMs) R(JsonElement P_0)
	{
		if (!P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.@do(), out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return (Continuation: null, TimeoutMs: 0);
		}
		foreach (JsonElement item2 in value.EnumerateArray())
		{
			string[] array = new string[3]
			{
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dv(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dR(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AP()
			};
			foreach (string propertyName in array)
			{
				if (item2.TryGetProperty(propertyName, out var value2) && value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ar(), out var value3))
				{
					int item = ((value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dQ(), out var value4) && value4.TryGetInt32(out var value5)) ? value5 : 0);
					return (Continuation: value3.GetString(), TimeoutMs: item);
				}
			}
		}
		return (Continuation: null, TimeoutMs: 0);
	}

	private static List<QC> o(JsonElement P_0, DateTimeOffset P_1)
	{
		List<QC> list = new List<QC>();
		if (!P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ai(), out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return list;
		}
		foreach (JsonElement item in value.EnumerateArray())
		{
			try
			{
				if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dE(), out var value2) && value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dW(), out var value3))
				{
					JsonElement value5;
					JsonElement value6;
					if (value3.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dk(), out var value4))
					{
						list.Add(o(value4, P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
					}
					else if (value3.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dB(), out value5))
					{
						list.Add(o(value5, P_1, o(value5, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dX()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
					}
					else if (value3.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dZ(), out value6))
					{
						list.Add(o(value6, P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), v(value6, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dN())));
					}
				}
			}
			catch (InvalidOperationException)
			{
			}
		}
		return list;
	}

	private static QC o(JsonElement P_0, DateTimeOffset P_1, string P_2, string P_3 = "")
	{
		string text = (P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kH(), out var value) ? (value.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		string text2 = v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm());
		DateTimeOffset dateTimeOffset = ((P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dl(), out var value2) && value2.ValueKind == JsonValueKind.String && long.TryParse(value2.GetString(), CultureInfo.InvariantCulture, out var result)) ? Qx.o(result / 1000, P_1) : P_1);
		return new QC(ChatPlatform.YouTube, text, o(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dC()), (text2.Length > 0) ? text2 : P_3, 0u, dateTimeOffset, P_2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
	}

	private static string o(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || !value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dM(), out var value2))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		return value2.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	private static string v(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		if (value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dM(), out var value2))
		{
			return value2.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		if (!value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dD(), out var value3) || value3.ValueKind != JsonValueKind.Array)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (JsonElement item in value3.EnumerateArray())
		{
			if (item.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dF(), out var value4))
			{
				stringBuilder.Append(value4.GetString());
			}
			else
			{
				if (!item.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dx(), out var value5))
				{
					continue;
				}
				string text = ((value5.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dp(), out var value6) && value6.ValueKind == JsonValueKind.Array && value6.GetArrayLength() > 0) ? (value6[0].GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				string text2 = (value5.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dg(), out var value7) ? (value7.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				int length = text2.Length;
				bool flag = length > 0 && length <= 16 && !text2.Contains('/');
				string text3 = (flag ? text2 : text);
				if (text3.Length == 0)
				{
					continue;
				}
				if (!flag && stringBuilder.Length > 0)
				{
					if (stringBuilder[stringBuilder.Length - 1] != ' ')
					{
						stringBuilder.Append(' ');
					}
				}
				stringBuilder.Append(text3);
			}
		}
		return stringBuilder.ToString().Trim();
	}

	private static string? v(string P_0, string P_1)
	{
		int num = P_0.IndexOf(P_1, StringComparison.Ordinal);
		if (num < 0)
		{
			return null;
		}
		int num2 = P_0.IndexOf('{', num);
		if (num2 < 0)
		{
			return null;
		}
		int num3 = 0;
		bool flag = false;
		for (int num4 = num2; num4 < P_0.Length; num4++)
		{
			char c2 = P_0[num4];
			if (flag)
			{
				switch (c2)
				{
				case '\\':
					num4++;
					break;
				case '"':
					flag = false;
					break;
				}
				continue;
			}
			switch (c2)
			{
			case '"':
				flag = true;
				break;
			case '{':
				num3++;
				break;
			case '}':
				if (--num3 == 0)
				{
					int num5 = num2;
					return P_0.Substring(num5, num4 + 1 - num5);
				}
				break;
			}
		}
		return null;
	}
}
