using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.CSharp.RuntimeBinder;
using W;

namespace Z;

internal static class ZZ
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct o
	{
		public nint QvS;

		public int QvK;

		public uint QvV;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string Qvs;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string QvY;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v QvL = new v();

		public static Func<ZX, string> Qvy;

		public static Func<IGrouping<string, ZX>, ZX> Qvr;

		public static Func<ZX, string> QvT;

		internal string o(ZX P_0)
		{
			return P_0.v();
		}

		internal ZX o(IGrouping<string, ZX> P_0)
		{
			return P_0.First();
		}

		internal string v__dup101050(ZX P_0)
		{
			return P_0.v();
		}
	}

	[CompilerGenerated]
	private static class R
	{
		public static CallSite<Func<CallSite, object, string, object>> Qvq;

		public static CallSite<Func<CallSite, object, object>> Qvi;

		public static CallSite<Func<CallSite, object, string>> Qvb;

		public static CallSite<Func<CallSite, object, object>> Qvj;

		public static CallSite<Func<CallSite, object, string>> Qvn;

		public static CallSite<Func<CallSite, object, object>> QvJ;

		public static CallSite<Func<CallSite, object, IEnumerable>> Qvm;
	}

	public const string vsr = "shell:AppsFolder\\";

	private const uint vsT = 256u;

	private const uint vsq = 0u;

	private const uint vsi = 512u;

	private const uint vsb = 8u;

	public static bool o__dup101044(string P_0)
	{
		return P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO(), StringComparison.OrdinalIgnoreCase);
	}

	public static IReadOnlyList<ZX> o__dup101045()
	{
		List<ZX> list = new List<ZX>();
		object obj = null;
		object obj2 = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCa());
			if ((object)typeFromProgID == null)
			{
				return list;
			}
			object arg = (obj = Activator.CreateInstance(typeFromProgID));
			if (ZZ.R.Qvq == null)
			{
				ZZ.R.Qvq = CallSite<Func<CallSite, object, string, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCe(), null, typeof(ZZ), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg2 = (obj2 = ZZ.R.Qvq.Target(ZZ.R.Qvq, arg, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCt()));
			if (ZZ.R.QvJ == null)
			{
				ZZ.R.QvJ = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCw(), null, typeof(ZZ), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			foreach (object item in (dynamic)ZZ.R.QvJ.Target(ZZ.R.QvJ, arg2))
			{
				if (ZZ.R.Qvi == null)
				{
					ZZ.R.Qvi = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fp(), typeof(ZZ), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				string text = (dynamic)ZZ.R.Qvi.Target(ZZ.R.Qvi, item);
				if (ZZ.R.Qvj == null)
				{
					ZZ.R.Qvj = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gq(), typeof(ZZ), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				string text2 = (dynamic)ZZ.R.Qvj.Target(ZZ.R.Qvj, item);
				if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
				{
					string text3 = text.ToLowerInvariant();
					if (!text3.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCf()) && !text3.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCA()) && !text3.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCd()) && !text3.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCO()))
					{
						list.Add(new ZX(text, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO() + text2));
					}
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCH() + ex.Message);
		}
		finally
		{
			if (obj2 != null && Marshal.IsComObject(obj2))
			{
				Marshal.FinalReleaseComObject(obj2);
			}
			if (obj != null && Marshal.IsComObject(obj))
			{
				Marshal.FinalReleaseComObject(obj);
			}
		}
		return (from P_0 in list.GroupBy((ZX P_0) => P_0.v(), StringComparer.CurrentCultureIgnoreCase)
			select P_0.First()).OrderBy((ZX P_0) => P_0.v(), StringComparer.CurrentCultureIgnoreCase).ToArray();
	}

	public static string? v__dup101048(string P_0)
	{
		o o2 = default;
		nint num = Q(P_0);
		if (num == 0)
		{
			return null;
		}
		try
		{
			return (o__dup101047(num, 0u, ref o2, (uint)Marshal.SizeOf<o>(), 520u) != 0) ? o2.Qvs : null;
		}
		finally
		{
			Marshal.FreeCoTaskMem(num);
		}
	}

	public static nint R__dup101049(string P_0)
	{
		o o2 = default;
		nint num = Q(P_0);
		if (num == 0)
		{
			return 0;
		}
		try
		{
			return (o__dup101047(num, 0u, ref o2, (uint)Marshal.SizeOf<o>(), 264u) != 0) ? o2.QvS : 0;
		}
		finally
		{
			Marshal.FreeCoTaskMem(num);
		}
	}

	private static nint Q(string P_0)
	{
		try
		{
			nint num;
			uint num2;
			return (o__dup101046(P_0, 0, out num, 0u, out num2) == 0) ? num : 0;
		}
		catch (Exception)
		{
			return 0;
		}
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHParseDisplayName")]
	private static extern int o__dup101046(string P_0, nint P_1, out nint P_2, uint P_3, out uint P_4);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetFileInfo")]
	private static extern nint o__dup101047(nint P_0, uint P_1, ref o P_2, uint P_3, uint P_4);
}
[JsonSourceGenerationOptions(ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true)]
[JsonSerializable(typeof(Dictionary<string, string>))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class Zz : JsonSerializerContext, IJsonTypeInfoResolver
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o QEk = new o();

		public static Func<Dictionary<string, string>> QEB;

		internal Dictionary<string, string> o__dup101079()
		{
			return new Dictionary<string, string>();
		}
	}

	private JsonTypeInfo<Dictionary<string, string>>? vjf;

	private JsonTypeInfo<string>? vjA;

	private static readonly JsonSerializerOptions vjd = new JsonSerializerOptions
	{
		AllowTrailingCommas = true,
		ReadCommentHandling = JsonCommentHandling.Skip
	};

	private const BindingFlags vjO = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	[CompilerGenerated]
	private static readonly Zz vjH = new Zz(new JsonSerializerOptions(vjd));

	[CompilerGenerated]
	private readonly JsonSerializerOptions? vjU = vjd;

	public JsonTypeInfo<Dictionary<string, string>> QUI => vjf ?? (vjf = (JsonTypeInfo<Dictionary<string, string>>)Options.GetTypeInfo(typeof(Dictionary<string, string>)));

	public JsonTypeInfo<string> QUu => vjA ?? (vjA = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	protected override JsonSerializerOptions? GeneratedSerializerOptions
	{
		[CompilerGenerated]
		get
		{
			return vjU;
		}
	}

	private JsonTypeInfo<Dictionary<string, string>> o__dup101074(JsonSerializerOptions P_0)
	{
		if (!o__dup101076(P_0, out JsonTypeInfo<Dictionary<string, string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, string>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, string>>
			{
				ObjectCreator = () => new Dictionary<string, string>(),
				SerializeHandler = o__dup101075
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, string>, string, string>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup101075(Utf8JsonWriter P_0, Dictionary<string, string>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, string> item in value)
		{
			P_0.WriteString(item.Key, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<string> v(JsonSerializerOptions P_0)
	{
		if (!o__dup101076(P_0, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(P_0, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	[SpecialName]
	[CompilerGenerated]
	public static Zz R()
	{
		return vjH;
	}

	public Zz()
		: base(null)
	{
	}

	public Zz(JsonSerializerOptions P_0)
		: base(P_0)
	{
	}

	private static bool o__dup101076<TJsonMetadataType>(JsonSerializerOptions P_0, out JsonTypeInfo<TJsonMetadataType> P_1)
	{
		JsonConverter jsonConverter = o__dup101077(typeof(TJsonMetadataType), P_0);
		if (jsonConverter != null)
		{
			P_1 = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(P_0, jsonConverter);
			return true;
		}
		P_1 = null;
		return false;
	}

	private static JsonConverter? o__dup101077(Type P_0, JsonSerializerOptions P_1)
	{
		for (int i = 0; i < P_1.Converters.Count; i++)
		{
			JsonConverter jsonConverter = P_1.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(P_0))
			{
				return o__dup101078(P_0, jsonConverter, P_1, false);
			}
		}
		return null;
	}

	private static JsonConverter o__dup101078(Type P_0, JsonConverter P_1, JsonSerializerOptions P_2, bool P_3 = true)
	{
		if (P_3 && !P_1.CanConvert(P_0))
		{
			throw new InvalidOperationException(string.Format(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gn(), P_1.GetType(), P_0));
		}
		if (P_1 is JsonConverterFactory jsonConverterFactory)
		{
			P_1 = jsonConverterFactory.CreateConverter(P_0, P_2);
			if (P_1 == null || P_1 is JsonConverterFactory)
			{
				throw new InvalidOperationException(string.Format(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gJ(), jsonConverterFactory.GetType()));
			}
		}
		return P_1;
	}

	public override JsonTypeInfo? GetTypeInfo(Type P_0)
	{
		Options.TryGetTypeInfo(P_0, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	private JsonTypeInfo? v(Type P_0, JsonSerializerOptions P_1)
	{
		if (P_0 == typeof(Dictionary<string, string>))
		{
			return o__dup101074(P_1);
		}
		if (P_0 == typeof(string))
		{
			return v(P_1);
		}
		return null;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type P_0, JsonSerializerOptions P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in v
		return this.v(P_0, P_1);
	}
}
