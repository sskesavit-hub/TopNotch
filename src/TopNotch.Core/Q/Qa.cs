using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using o;

namespace Q;

public sealed class Qa : IEquatable<Qa>
{
	[CompilerGenerated]
	private  IReadOnlyList<QC> ZP;

	[CompilerGenerated]
	private readonly string? No;

	[CompilerGenerated]
	private  int Nv;

	[CompilerGenerated]
	private  IReadOnlyList<string> NR;

	public static readonly Qa NQ = new Qa(Array.Empty<QC>(), null, 0, Array.Empty<string>());

	[CompilerGenerated]
	private Type QAm
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qa);
		}
	}

	public string? QAz
	{
		[CompilerGenerated]
		get
		{
			return No;
		}
		[CompilerGenerated]
		init
		{
			No = value;
		}
	}

	public Qa(IReadOnlyList<QC> P_0, string? Continuation, int P_2, IReadOnlyList<string> P_3)
	{
		ZP = P_0;
		No = Continuation;
		Nv = P_2;
		NR = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<QC> v()
	{
		return ZP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<QC> P_0)
	{
		ZP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return Nv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		Nv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> E()
	{
		return NR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<string> P_0)
	{
		NR = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AM());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fd());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AD());
		P_0.Append((object?)QAz);
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AF());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ax());
		P_0.Append(E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qa? P_0, Qa? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qa? P_0, Qa? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QAm) * -1521134295 + EqualityComparer<IReadOnlyList<QC>>.Default.GetHashCode(ZP)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(No)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Nv)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(NR);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qa);
	}

	[CompilerGenerated]
	public bool Equals(Qa? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAm == P_0.QAm && EqualityComparer<IReadOnlyList<QC>>.Default.Equals(ZP, P_0.ZP) && EqualityComparer<string>.Default.Equals(No, P_0.No) && EqualityComparer<int>.Default.Equals(Nv, P_0.Nv))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(NR, P_0.NR);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qa W()
	{
		return new Qa(this);
	}

	[CompilerGenerated]
	private Qa(Qa P_0)
	{
		ZP = P_0.ZP;
		No = P_0.No;
		Nv = P_0.Nv;
		NR = P_0.NR;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<QC> P_0, out string? Continuation, out int P_2, out IReadOnlyList<string> P_3)
	{
		P_0 = v();
		Continuation = QAz;
		P_2 = Q();
		P_3 = E();
	}
}
public static class QA
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o wP = new o();

		public static Func<JsonNode, bool> fo;

		internal bool o__dup59(JsonNode P_0)
		{
			if (P_0 is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
			{
				return value.TrimStart('/') == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Of();
			}
			return false;
		}
	}

	public const string Np = "notchpixel-shim.js";

	public const string Ng = "notchpixel-background.js";

	public const string Na = "// NotchPixel: chrome.windows and chrome.tabs as an extension expects them in Chrome.\n(() => {\n  try {\n    const api = globalThis.chrome;\n    if (!api || !api.tabs || (api.tabs.create && api.tabs.create.notchpixel)) return;\n\n    // Called with a callback underneath, which Manifest V2 and V3 both take; the caller\n    // gets a promise or its own callback, as it asked. fix adjusts the arguments, map the answer.\n    const wrap = (target, name, fix, map) => {\n      const original = target && target[name];\n      if (typeof original !== 'function') return;\n      const shim = (...args) => {\n        const callback = typeof args[args.length - 1] === 'function' ? args.pop() : null;\n        const fixed = fix(args);\n        if (callback) { original.apply(target, [...fixed, result => callback(map(result))]); return undefined; }\n        return new Promise((resolve, reject) => original.apply(target, [...fixed, result => {\n          const error = api.runtime && api.runtime.lastError;\n          if (error) reject(new Error(error.message)); else resolve(map(result));\n        }]));\n      };\n      shim.notchpixel = true;\n      target[name] = shim;\n    };\n\n    // WebView2's windows are \"popup\" windows; to an extension they are the browser's normal ones.\n    const normal = w => (w && w.type === 'popup' ? { ...w, type: 'normal' } : w);\n    const widen = f => (f && Array.isArray(f.windowTypes) && f.windowTypes.includes('normal') && !f.windowTypes.includes('popup')\n      ? { ...f, windowTypes: [...f.windowTypes, 'popup'] } : f);\n    const first = args => (args.length ? [widen(args[0]), ...args.slice(1)] : args);\n    wrap(api.windows, 'getAll', first, ws => (Array.isArray(ws) ? ws.map(normal) : ws));\n    wrap(api.windows, 'getCurrent', first, normal);\n    wrap(api.windows, 'getLastFocused', first, normal);\n    wrap(api.windows, 'get', args => (args.length > 1 ? [args[0], widen(args[1]), ...args.slice(2)] : args), normal);\n    wrap(api.tabs, 'query', args => {\n      const q = args[0];\n      if (!q || q.windowType !== 'normal') return args;\n      const { windowType, ...rest } = q;\n      return [rest, ...args.slice(1)];\n    }, tabs => tabs);\n\n    // chrome.tabs.create answers with the tab it opened, which WebView2 leaves out: the\n    // tab WebView2 reports as created next is the one.\n    const tabs = api.tabs;\n    const create = tabs.create;\n    if (typeof create !== 'function' || !tabs.onCreated) return;\n    const waiting = [];\n    const unwait = finish => { const i = waiting.indexOf(finish); if (i >= 0) waiting.splice(i, 1); };\n    tabs.onCreated.addListener(tab => { const next = waiting.shift(); if (next) next(tab); });\n    const opened = (...args) => {\n      const callback = typeof args[args.length - 1] === 'function' ? args.pop() : null;\n      const answer = new Promise((resolve, reject) => {\n        let done = false;\n        const finish = tab => { if (!done) { done = true; unwait(finish); resolve(tab); } };\n        waiting.push(finish);\n        setTimeout(() => finish(undefined), 5000);\n        create.apply(tabs, [...args, tab => {\n          const error = api.runtime && api.runtime.lastError;\n          if (error) { if (!done) { done = true; unwait(finish); reject(new Error(error.message)); } }\n          else if (tab && typeof tab.id === 'number') finish(tab);\n        }]);\n      });\n      if (callback) { answer.then(callback, () => callback()); return undefined; }\n      return answer;\n    };\n    opened.notchpixel = true;\n    tabs.create = opened;\n  } catch (error) {\n    // never in the way of the extension's own code\n  }\n})();\n";

	private static readonly JsonSerializerOptions Ne = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static string? o__dup53(string manifestJson, out string? P_1, out string? P_2, out bool P_3)
	{
		P_1 = null;
		P_2 = null;
		P_3 = false;
		JsonNode jsonNode;
		try
		{
			JsonDocumentOptions documentOptions = new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			};
			jsonNode = JsonNode.Parse(manifestJson, null, documentOptions);
		}
		catch (JsonException)
		{
			return null;
		}
		if (!(jsonNode is JsonObject jsonObject) || !(jsonObject[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ox()] is JsonObject jsonObject2))
		{
			return null;
		}
		if (jsonObject2[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Op()] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value) && value.Length > 0)
		{
			value = value.TrimStart('/');
			if (value == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Og() || value.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oa(), StringComparison.Ordinal))
			{
				return null;
			}
			int num = value.LastIndexOf('/');
			P_1 = value;
			P_2 = ((num < 0) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Og() : (value.Substring(0, num + 1) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Og()));
			P_3 = jsonObject2[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe()] is JsonValue jsonValue2 && jsonValue2.TryGetValue<string>(out string value2) && value2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ot();
			jsonObject2[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Op()] = P_2;
			return jsonObject.ToJsonString(Ne);
		}
		if (jsonObject2[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ow()] is JsonArray jsonArray)
		{
			if (jsonArray.Any((JsonNode jsonNode2) => jsonNode2 is JsonValue jsonValue3 && jsonValue3.TryGetValue<string>(out string value3) && value3.TrimStart('/') == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Of()))
			{
				return null;
			}
			jsonArray.Insert(0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Of());
			return jsonObject.ToJsonString(Ne);
		}
		return null;
	}

	public static string o__dup54(string P_0, bool P_1)
	{
		if (!P_1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 2);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OA());
			defaultInterpolatedStringHandler.AppendFormatted(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Of());
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Od());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OO());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 2);
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OH());
		defaultInterpolatedStringHandler2.AppendFormatted(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Of());
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OU());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0);
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oc());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	public static string? o__dup55(string P_0)
	{
		if (P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Of(), StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oh();
		Regex[] array = new Regex[3]
		{
			o__dup56(),
			v(),
			R()
		};
		for (int num = 0; num < array.Length; num++)
		{
			Match match = array[num].Match(P_0);
			if (match != null && match.Success)
			{
				return P_0.Insert(match.Index + match.Length, text);
			}
		}
		return text + P_0;
	}

	private static Regex o__dup56()
	{
		return X.X__dup227;
	}

	private static Regex v()
	{
		return Z.Z__dup320;
	}

	private static Regex R()
	{
		return N.N__dup160;
	}
}
