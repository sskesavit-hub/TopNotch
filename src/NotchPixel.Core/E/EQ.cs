using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;
using o;

namespace E;

public static class EQ
{
	[CompilerGenerated]
	private sealed class o
	{
		public string fI;

		internal bool o__dup415(string P_0)
		{
			return fI.Contains(P_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	public const int Cs = 400;

	private static readonly string[] CY = new string[5]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ic(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ih(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tJ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.II(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tn()
	};

	private static Regex o__dup411()
	{
		return M.M__dup117;
	}

	public static bool o__dup412(string? P_0)
	{
		if (P_0 != null && P_0.Length > 0)
		{
			return CY.Any((string value) => P_0.Contains(value, StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	public static bool o__dup413(int P_0, int P_1)
	{
		return Math.Max(P_0, P_1) < 400;
	}

	public static bool o__dup414(string? P_0, string? P_1)
	{
		if (P_1 != null && P_1.Length > 2 && P_0 != null && P_0.Length > 0)
		{
			return P_0.Contains(P_1.Trim(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static string? v(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		string text = P_0.Trim();
		if (!text.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xy(), StringComparison.Ordinal))
		{
			text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.i() + text;
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			return null;
		}
		string text2 = result.Host.ToLowerInvariant();
		string text3 = null;
		if (text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Aa())
		{
			text3 = result.AbsolutePath.Trim('/');
		}
		else if (text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ag() || text2.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ie(), StringComparison.Ordinal))
		{
			string absolutePath = result.AbsolutePath;
			if (absolutePath.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.It(), StringComparison.OrdinalIgnoreCase))
			{
				text3 = v(result.Query, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Iw());
			}
			else if (absolutePath.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.If(), StringComparison.OrdinalIgnoreCase) || absolutePath.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IA(), StringComparison.OrdinalIgnoreCase))
			{
				text3 = absolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries).ElementAtOrDefault(1);
			}
		}
		if (text3 == null || !o__dup411().IsMatch(text3))
		{
			return null;
		}
		return text3;
	}

	public static IReadOnlyList<string> R(string P_0)
	{
		return new _003C_003Ez__ReadOnlyArray<string>(new string[3]
		{
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Id() + P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IO(),
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Id() + P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IH(),
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Id() + P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IU()
		});
	}

	private static string? v(string P_0, string P_1)
	{
		string[] array = P_0.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			int num2 = text.IndexOf('=', StringComparison.Ordinal);
			if (num2 > 0 && text.Substring(0, num2) == P_1)
			{
				return Uri.UnescapeDataString(text.Substring(num2 + 1));
			}
		}
		return null;
	}
}
public static class Eq
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<JsonObject, bool> dL;

		public static Func<JsonObject, bool> dy;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v dr = new v();

		public static Func<KeyValuePair<string, JsonNode>, string> dT;

		public static Predicate<string> dq;

		public static Predicate<string> di;

		public static Predicate<string> db;

		public static Predicate<string> dj;

		public static Predicate<string> dn;

		internal string o(KeyValuePair<string, JsonNode> P_0)
		{
			return P_0.Key;
		}

		internal bool o(string P_0)
		{
			return P_0.TrimEnd() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rg();
		}

		internal bool v__dup485(string P_0)
		{
			if (P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rg(), StringComparison.Ordinal))
			{
				return P_0.TrimEnd() != AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rg();
			}
			return false;
		}

		internal bool R(string P_0)
		{
			return P_0.Trim() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rp();
		}

		internal bool Q(string P_0)
		{
			return P_0.Trim() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rt();
		}

		internal bool E(string P_0)
		{
			return P_0.Trim() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rp();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct R
	{
		public int dJ;
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public Func<JsonObject, bool> dm;

		public Func<JsonNode, bool> dz;

		public Func<JsonNode, bool> dG;

		internal bool o(KeyValuePair<string, JsonNode> P_0)
		{
			if (P_0.Value is JsonArray source)
			{
				return source.Any((JsonNode jsonNode) => jsonNode is JsonObject jsonObject && jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] is JsonArray source2 && source2.Any((JsonNode jsonNode2) => jsonNode2 is JsonObject arg && dm(arg)));
			}
			return false;
		}

		internal bool o(JsonNode P_0)
		{
			if (P_0 is JsonObject jsonObject && jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] is JsonArray source)
			{
				return source.Any((JsonNode jsonNode) => jsonNode is JsonObject arg && dm(arg));
			}
			return false;
		}

		internal bool v(JsonNode P_0)
		{
			if (P_0 is JsonObject arg)
			{
				return dm(arg);
			}
			return false;
		}
	}

	public static readonly IReadOnlyList<(string Event, string? Matcher)> po = new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[12]
	{
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yp(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yx(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ya(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YA(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yf(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yg(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YD(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ye(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yw(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yd(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yt(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YF(), null)
	});

	public static readonly IReadOnlyList<(string Event, string? Matcher)> pv = new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[7]
	{
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yp(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yx(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ya(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yf(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yd(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LB(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YF(), null)
	});

	public static readonly IReadOnlyList<string> pR = new _003C_003Ez__ReadOnlyArray<string>(new string[7]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ll(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LC(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LD(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LF(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LM(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lx(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Lp()
	});

	private static readonly JsonDocumentOptions pQ = new JsonDocumentOptions
	{
		CommentHandling = JsonCommentHandling.Skip,
		AllowTrailingCommas = true
	};

	public const string pE = "notchpixel";

	private const string pW = "# NotchPixel: begin (AI agents on the island; Disconnect in NotchPixel removes this)";

	private const string pk = "# NotchPixel: end";

	public static string o__dup463(int P_0, AgentKind P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rQ());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rE());
		defaultInterpolatedStringHandler.AppendFormatted(o__dup464(P_1));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string o__dup464(AgentKind P_0)
	{
		return P_0 switch
		{
			AgentKind.Claude => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ol(), 
			AgentKind.Codex => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OC(), 
			AgentKind.Antigravity => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rW(), 
			AgentKind.Custom => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rk(), 
			_ => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.LN(), 
		};
	}

	private static string o__dup465(JsonObject P_0, string P_1)
	{
		string text = (P_1.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB(), StringComparison.Ordinal) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sP());
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			WriteIndented = true,
			NewLine = text,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text2 = P_0.ToJsonString(options);
		if (P_1.Length != 0 && !P_1.EndsWith('\n'))
		{
			return text2;
		}
		return text2 + text;
	}

	public static bool o__dup466(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		try
		{
			Utf8JsonReader utf8JsonReader = new Utf8JsonReader(Encoding.UTF8.GetBytes(P_0), new JsonReaderOptions
			{
				CommentHandling = JsonCommentHandling.Allow,
				AllowTrailingCommas = true
			});
			while (utf8JsonReader.Read())
			{
				if (utf8JsonReader.TokenType == JsonTokenType.Comment)
				{
					return true;
				}
			}
			return false;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	public static string? o__dup467(string P_0, int P_1)
	{
		if (o__dup466(P_0))
		{
			return null;
		}
		JsonObject jsonObject = B(P_0);
		string text = o__dup463(P_1, AgentKind.Claude);
		o__dup472(jsonObject, o__dup469);
		JsonObject jsonObject2 = (jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] as JsonObject) ?? new JsonObject();
		jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] = jsonObject2;
		foreach (var (propertyName, text2) in po)
		{
			JsonArray jsonArray = (JsonArray)(jsonObject2[propertyName] = (jsonObject2[propertyName] as JsonArray) ?? new JsonArray());
			JsonObject jsonObject3 = new JsonObject();
			if (text2 != null)
			{
				jsonObject3[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rX()] = text2;
			}
			jsonObject3[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] = new JsonArray((JsonNode)new JsonObject
			{
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hS(),
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rZ()] = text,
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rN()] = 3
			});
			jsonArray.Add(jsonObject3);
		}
		return o__dup465(jsonObject, P_0);
	}

	public static string? v__dup476(string P_0, int P_1)
	{
		if (o__dup466(P_0))
		{
			return null;
		}
		JsonObject jsonObject = B(P_0);
		o__dup472(jsonObject, v__dup479);
		JsonObject jsonObject2 = (jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] as JsonObject) ?? new JsonObject();
		jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] = jsonObject2;
		foreach (var (propertyName, text) in pv)
		{
			JsonArray jsonArray = (JsonArray)(jsonObject2[propertyName] = (jsonObject2[propertyName] as JsonArray) ?? new JsonArray());
			JsonObject jsonObject3 = new JsonObject();
			if (text != null)
			{
				jsonObject3[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rX()] = text;
			}
			jsonObject3[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] = new JsonArray((JsonNode)new JsonObject
			{
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dY(),
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dY()] = o__dup468(P_1),
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rN()] = 3
			});
			jsonArray.Add(jsonObject3);
		}
		return o__dup465(jsonObject, P_0);
	}

	public static string o__dup468(int P_0)
	{
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rl() + o__dup463(P_0, AgentKind.Codex) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Us();
	}

	public static string? R__dup481(string P_0, int P_1)
	{
		R r2 = default;
		r2.dJ = P_1;
		if (o__dup466(P_0))
		{
			return null;
		}
		JsonObject jsonObject = B(P_0);
		jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rC()] = new JsonObject
		{
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rM()] = new JsonArray((JsonNode)o__dup475(ref r2)),
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ya()] = new JsonArray((JsonNode)new JsonObject
			{
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rX()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rD(),
				[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] = new JsonArray((JsonNode)o__dup475(ref r2))
			}),
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yd()] = new JsonArray((JsonNode)o__dup475(ref r2))
		};
		return o__dup465(jsonObject, P_0);
	}

	public static string v__dup477(int P_0)
	{
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rl() + o__dup463(P_0, AgentKind.Antigravity) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Us();
	}

	public static string? v__dup478(string P_0)
	{
		if (!R__dup482(P_0))
		{
			return P_0;
		}
		if (o__dup466(P_0))
		{
			return null;
		}
		JsonObject jsonObject = B(P_0);
		jsonObject.Remove(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rC());
		return o__dup465(jsonObject, P_0);
	}

	public static bool R__dup482(string P_0)
	{
		try
		{
			return B(P_0)[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rC()] is JsonObject jsonObject && jsonObject.ToJsonString().Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rF(), StringComparison.Ordinal);
		}
		catch (JsonException)
		{
			return false;
		}
	}

	public static string? Q__dup483(string P_0)
	{
		return o__dup471(P_0, o__dup469);
	}

	public static string? E(string P_0)
	{
		return o__dup471(P_0, v__dup479);
	}

	public static bool W(string P_0)
	{
		return v__dup480(P_0, o__dup469);
	}

	public static bool k(string P_0)
	{
		return v__dup480(P_0, v__dup479);
	}

	private static bool o__dup469(JsonObject P_0)
	{
		if (P_0[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rZ()] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
		{
			return o__dup470(value, AgentKind.Claude);
		}
		return false;
	}

	private static bool v__dup479(JsonObject P_0)
	{
		if (P_0[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dY()] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
		{
			return o__dup470(value, AgentKind.Codex);
		}
		return false;
	}

	private static bool o__dup470(string P_0, AgentKind P_1)
	{
		if (P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rQ(), StringComparison.Ordinal))
		{
			return P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rE() + o__dup464(P_1), StringComparison.Ordinal);
		}
		return false;
	}

	private static string? o__dup471(string P_0, Func<JsonObject, bool> P_1)
	{
		if (!v__dup480(P_0, P_1))
		{
			return P_0;
		}
		if (o__dup466(P_0))
		{
			return null;
		}
		JsonObject jsonObject = B(P_0);
		o__dup472(jsonObject, P_1);
		return o__dup465(jsonObject, P_0);
	}

	private static bool v__dup480(string P_0, Func<JsonObject, bool> P_1)
	{
		try
		{
			return B(P_0)[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] is JsonObject source && source.Any((KeyValuePair<string, JsonNode> keyValuePair) => keyValuePair.Value is JsonArray source2 && source2.Any((JsonNode jsonNode) => jsonNode is JsonObject jsonObject && jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] is JsonArray source3 && source3.Any((JsonNode jsonNode2) => jsonNode2 is JsonObject arg && P_1(arg))));
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static void o__dup472(JsonObject P_0, Func<JsonObject, bool> P_1)
	{
		if (!(P_0[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (string item in jsonObject.Select((KeyValuePair<string, JsonNode> keyValuePair) => keyValuePair.Key).ToList())
		{
			if (!(jsonObject[item] is JsonArray jsonArray))
			{
				continue;
			}
			for (int num = jsonArray.Count - 1; num >= 0; num--)
			{
				if (jsonArray[num] is JsonObject jsonObject2 && jsonObject2[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB()] is JsonArray jsonArray2)
				{
					for (int num2 = jsonArray2.Count - 1; num2 >= 0; num2--)
					{
						if (jsonArray2[num2] is JsonObject arg && P_1(arg))
						{
							jsonArray2.RemoveAt(num2);
						}
					}
					if (jsonArray2.Count == 0)
					{
						jsonArray.RemoveAt(num);
					}
				}
			}
			if (jsonArray.Count == 0)
			{
				jsonObject.Remove(item);
			}
		}
		if (jsonObject.Count == 0)
		{
			P_0.Remove(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rB());
		}
	}

	private static JsonObject B(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return new JsonObject();
		}
		JsonDocumentOptions documentOptions = pQ;
		return (JsonNode.Parse(P_0, null, documentOptions) as JsonObject) ?? throw new JsonException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rx());
	}

	public static string? Q__dup484(string P_0, int P_1)
	{
		List<string> list = N(X(P_0));
		int num = list.FindIndex((string text4) => text4.TrimEnd() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rg());
		if (list.Exists((string text4) => text4.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rg(), StringComparison.Ordinal) && text4.TrimEnd() != AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rg()))
		{
			return null;
		}
		if (num < 0)
		{
			List<string> list2 = new List<string>
			{
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rp(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rg(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ra()
			};
			list2.AddRange(o__dup473(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.re()));
			list2.Add(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rt());
			if (list.Count > 0)
			{
				if (list[list.Count - 1].Length > 0)
				{
					list.Add(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				}
			}
			list.AddRange(list2);
			return o__dup474(list, l(P_0));
		}
		string text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rb();
		for (int num2 = num + 1; num2 < list.Count; num2++)
		{
			if (list[num2].Trim().Length != 0 && !list[num2].TrimStart().StartsWith('#'))
			{
				if (char.IsWhiteSpace(list[num2][0]))
				{
					text = list[num2].Substring(0, list[num2].Length - list[num2].TrimStart().Length);
				}
				break;
			}
		}
		int num3 = -1;
		for (int num4 = num + 1; num4 < list.Count && (list[num4].Length <= 0 || char.IsWhiteSpace(list[num4][0]) || list[num4].StartsWith('#')); num4++)
		{
			if (list[num4] == text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rw())
			{
				num3 = num4;
				break;
			}
			if (list[num4].StartsWith(text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rw(), StringComparison.Ordinal))
			{
				return null;
			}
		}
		string text2 = text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rb();
		if (num3 >= 0)
		{
			for (int num5 = num3 + 1; num5 < list.Count; num5++)
			{
				string text3 = list[num5].TrimStart();
				if (text3.Length != 0 && !text3.StartsWith('#'))
				{
					if (text3.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rz(), StringComparison.Ordinal))
					{
						text2 = list[num5].Substring(0, list[num5].Length - text3.Length);
					}
					break;
				}
			}
		}
		List<string> list3 = new List<string> { text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rp() };
		if (num3 < 0)
		{
			list3.Add(text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rw());
		}
		list3.AddRange(o__dup473(P_1, text2));
		list3.Add(text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rt());
		list.InsertRange(((num3 < 0) ? num : num3) + 1, list3);
		return o__dup474(list, l(P_0));
	}

	public static string X(string P_0)
	{
		List<string> list = N(P_0);
		int num = list.FindIndex((string text) => text.Trim() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rp());
		int num2 = ((num >= 0) ? list.FindIndex(num, (string text) => text.Trim() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rt()) : (-1));
		if (num < 0 || num2 < 0)
		{
			return P_0;
		}
		list.RemoveRange(num, num2 - num + 1);
		if (num > 0 && num - 1 < list.Count && list[num - 1].Length == 0 && (num >= list.Count || list[num].Length == 0))
		{
			list.RemoveAt(num - 1);
		}
		return o__dup474(list, l(P_0));
	}

	public static bool Z(string P_0)
	{
		return N(P_0).Exists((string text) => text.Trim() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rp());
	}

	private static IEnumerable<string> o__dup473(int P_0, string P_1)
	{
		return new _003C_003Ez__ReadOnlyArray<string>(new string[4]
		{
			P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rf(),
			P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rA() + o__dup463(P_0, AgentKind.Hermes),
			P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rd() + string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM(), pR) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rO(),
			P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rH()
		});
	}

	private static List<string> N(string P_0)
	{
		if (P_0.Length != 0)
		{
			return P_0.Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sP()).TrimEnd('\n').Split('\n')
				.ToList();
		}
		return new List<string>();
	}

	private static string o__dup474(List<string> P_0, string P_1)
	{
		if (P_0.Count != 0)
		{
			return string.Join(P_1, P_0) + P_1;
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	private static string l(string P_0)
	{
		if (!P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB(), StringComparison.Ordinal))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sP();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB();
	}

	[CompilerGenerated]
	internal static JsonObject o__dup475(ref R P_0)
	{
		return new JsonObject
		{
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dY(),
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dY()] = v__dup477(P_0.dJ),
			[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rN()] = 3
		};
	}
}
