using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public static class QB
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o wU = new o();

		public static Func<JsonElement, string?> wc;

		public static Func<JsonElement, string?> wh;

		public static Func<(int Size, string File), int> wI;

		public static Func<(int Size, string File), int> wu;

		internal string? o__dup233(JsonElement P_0)
		{
			string[] array = new string[3]
			{
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bI(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bu(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bS()
			};
			foreach (string propertyName in array)
			{
				if (P_0.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.Object && value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bK(), out var value2))
				{
					string text = value2.GetString();
					if (text != null && text.Length > 0)
					{
						return text;
					}
				}
			}
			return null;
		}

		internal string? v(JsonElement P_0)
		{
			if (P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bV(), out var value) && value.ValueKind == JsonValueKind.Object && value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bs(), out var value2))
			{
				string text = value2.GetString();
				if (text != null && text.Length > 0)
				{
					return text;
				}
			}
			if (P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bY(), out var value3))
			{
				string text2 = value3.GetString();
				if (text2 != null && text2.Length > 0)
				{
					return text2;
				}
			}
			return null;
		}

		internal int o__dup234((int Size, string File) s)
		{
			return s.Size;
		}

		internal int v((int Size, string File) s)
		{
			return s.Size;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public int wS;

		public Func<(int Size, string File), bool> wK;

		internal string? o(JsonElement P_0)
		{
			R r = default;
			r.wV = new List<(int, string)>();
			if (P_0.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hL(), out var value))
			{
				o(value, ref r);
			}
			if (r.wV.Count == 0)
			{
				string[] array = new string[3]
				{
					AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bI(),
					AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bu(),
					AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bS()
				};
				foreach (string propertyName in array)
				{
					if (P_0.TryGetProperty(propertyName, out var value2) && value2.ValueKind == JsonValueKind.Object && value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bL(), out var value3))
					{
						o(value3, ref r);
					}
				}
			}
			if (r.wV.Count == 0)
			{
				return null;
			}
			List<(int, string)> list = (from s in r.wV
				where s.Size >= wS
				orderby s.Size
				select s).ToList();
			return ((list.Count > 0) ? list[0] : r.wV.OrderByDescending(((int Size, string File) s) => s.Size).First()).Item2.TrimStart('/');
		}

		internal void o(JsonElement P_0, ref R P_1)
		{
			if (P_0.ValueKind == JsonValueKind.String)
			{
				string text = P_0.GetString();
				if (text != null && text.Length > 0)
				{
					P_1.wV.Add((wS, text));
					return;
				}
			}
			if (P_0.ValueKind != JsonValueKind.Object)
			{
				return;
			}
			foreach (JsonProperty item in P_0.EnumerateObject())
			{
				if (int.TryParse(item.Name, out var result))
				{
					string text2 = item.Value.GetString();
					if (text2 != null && text2.Length > 0)
					{
						P_1.wV.Add((result, text2));
					}
				}
			}
		}

		internal bool o((int Size, string File) s)
		{
			return s.Size >= wS;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct R
	{
		public List<(int Size, string File)> wV;
	}

	public static string? o__dup97(string P_0, Func<string, string?> message)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0, new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			});
			JsonElement value = jsonDocument.RootElement;
			if (value.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			if (!jsonDocument.RootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wb(), out value))
			{
				return null;
			}
			if (jsonDocument.RootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wj(), out var value2))
			{
				string text = value2.GetString();
				if (text != null && text.Length > 0)
				{
					if (text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wn(), StringComparison.Ordinal) && text.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eC(), StringComparison.Ordinal))
					{
						string text2 = text;
						string text3 = message(text2.Substring(6, text2.Length - 2 - 6));
						if (text3 == null)
						{
							text2 = text;
							text3 = text2.Substring(6, text2.Length - 2 - 6);
						}
						return text3;
					}
					return text;
				}
			}
			return null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public static string? o__dup98(string P_0)
	{
		return o__dup100(P_0, (JsonElement jsonElement) =>
		{
			string[] array = new string[3]
			{
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bI(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bu(),
				AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bS()
			};
			foreach (string propertyName in array)
			{
				if (jsonElement.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.Object && value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bK(), out var value2))
				{
					string text = value2.GetString();
					if (text != null && text.Length > 0)
					{
						return text;
					}
				}
			}
			return (string?)null;
		});
	}

	public static string? v__dup102(string P_0)
	{
		return o__dup100(P_0, (JsonElement jsonElement) =>
		{
			if (jsonElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bV(), out var value) && value.ValueKind == JsonValueKind.Object && value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bs(), out var value2))
			{
				string text = value2.GetString();
				if (text != null && text.Length > 0)
				{
					return text;
				}
			}
			if (jsonElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bY(), out var value3))
			{
				string text2 = value3.GetString();
				if (text2 != null && text2.Length > 0)
				{
					return text2;
				}
			}
			return (string?)null;
		});
	}

	public static string? o__dup99(string P_0, int P_1 = 32)
	{
		v CS_0024_003C_003E8__locals4 = new v();
		CS_0024_003C_003E8__locals4.wS = P_1;
		return o__dup100(P_0, (JsonElement jsonElement) =>
		{
			R r = default;
			r.wV = new List<(int, string)>();
			if (jsonElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hL(), out var value))
			{
				CS_0024_003C_003E8__locals4.o(value, ref r);
			}
			if (r.wV.Count == 0)
			{
				string[] array = new string[3]
				{
					AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bI(),
					AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bu(),
					AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bS()
				};
				foreach (string propertyName in array)
				{
					if (jsonElement.TryGetProperty(propertyName, out var value2) && value2.ValueKind == JsonValueKind.Object && value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bL(), out var value3))
					{
						CS_0024_003C_003E8__locals4.o(value3, ref r);
					}
				}
			}
			if (r.wV.Count == 0)
			{
				return (string?)null;
			}
			List<(int, string)> list = (from s in r.wV
				where s.Size >= CS_0024_003C_003E8__locals4.wS
				orderby s.Size
				select s).ToList();
			return ((list.Count > 0) ? list[0] : r.wV.OrderByDescending(((int Size, string File) s) => s.Size).First()).Item2.TrimStart('/');
		});
	}

	private static string? o__dup100(string P_0, Func<JsonElement, string?> pick)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0, new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			});
			return (jsonDocument.RootElement.ValueKind != JsonValueKind.Object) ? null : pick(jsonDocument.RootElement)?.TrimStart('/');
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public static string R__dup103(string P_0)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0, new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			});
			string result;
			if (jsonDocument.RootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wJ(), out var value))
			{
				string text = value.GetString();
				if (text != null && text.Length > 0)
				{
					result = text;
					goto IL_0092;
				}
			}
			result = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kB();
			goto IL_0092;
			IL_0092:
			return result;
		}
		catch (JsonException)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kB();
		}
	}

	public static string? o__dup101(string P_0, string P_1)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0, new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			});
			foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
			{
				if (string.Equals(item.Name, P_1, StringComparison.OrdinalIgnoreCase) && item.Value.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wm(), out var value))
				{
					return value.GetString();
				}
			}
		}
		catch (JsonException)
		{
		}
		return null;
	}
}
public sealed class Qb : IEquatable<Qb>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct o
	{
		public JsonElement fZ;
	}

	[CompilerGenerated]
	private  string lS;

	[CompilerGenerated]
	private  string lK;

	[CompilerGenerated]
	private  int lV;

	public const int ls = 60;

	public const int lY = 160;

	public const int lL = 5;

	public const int ly = 30;

	[CompilerGenerated]
	private Type QdE
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qb);
		}
	}

	public Qb(string P_0, string P_1, int P_2)
	{
		lS = P_0;
		lK = P_1;
		lV = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return lS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup264(string P_0)
	{
		lS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return lK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		lK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return lV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup265(int P_0)
	{
		lV = P_0;
	}

	public static Qb? o__dup266(IReadOnlyDictionary<string, string> P_0)
	{
		P_0.TryGetValue(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uf(), out string value);
		P_0.TryGetValue(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UA(), out string value2);
		P_0.TryGetValue(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ud(), out string value3);
		return o__dup267(value, value2, value3);
	}

	public static Qb? R(string P_0)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			o o2 = default;
			o2.fZ = jsonDocument.RootElement;
			if (o2.fZ.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			return o__dup267(o__dup271(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uf(), ref o2), o__dup271(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UA(), ref o2), o__dup271(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ud(), ref o2));
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static Qb? o__dup267(string? P_0, string? P_1, string? P_2)
	{
		string text = o__dup268(P_0, 60);
		string text2 = o__dup268(P_1, 160);
		if (text.Length == 0 && text2.Length == 0)
		{
			return null;
		}
		if (text.Length == 0)
		{
			text = text2;
			text2 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		int num = (int.TryParse(P_2, out var result) ? Math.Clamp(result, 1, 30) : 5);
		return new Qb(text, text2, num);
	}

	private static string o__dup268(string? text, int P_1)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		string text2 = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (text2.Length > P_1)
		{
			return text2.Substring(0, P_1);
		}
		return text2;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UO());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup269(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup269(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qs());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uw());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UH());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qb? P_0, Qb? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qb? P_0, Qb? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QdE) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(lS)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(lK)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(lV);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qb);
	}

	[CompilerGenerated]
	public bool Equals(Qb? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdE == P_0.QdE && EqualityComparer<string>.Default.Equals(lS, P_0.lS) && EqualityComparer<string>.Default.Equals(lK, P_0.lK))
			{
				return EqualityComparer<int>.Default.Equals(lV, P_0.lV);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qb E()
	{
		return new Qb(this);
	}

	[CompilerGenerated]
	private Qb(Qb P_0)
	{
		lS = P_0.lS;
		lK = P_0.lK;
		lV = P_0.lV;
	}

	[CompilerGenerated]
	public void o__dup270(out string P_0, out string P_1, out int P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}

	[CompilerGenerated]
	internal static string? o__dup271(string P_0, ref o P_1)
	{
		if (!P_1.fZ.TryGetProperty(P_0, out var value))
		{
			return null;
		}
		return value.ToString();
	}
}
