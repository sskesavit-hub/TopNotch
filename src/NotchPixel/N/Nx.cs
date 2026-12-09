using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using W;
using Z;

namespace N;

internal sealed class Nx : Zb, IDisposable
{
	private sealed class o : Zj
	{
		int Zj.o(bool P_0, uint P_1)
		{
			if (P_0)
			{
				return 262401;
			}
			if ((P_1 & 1) != 0)
			{
				return 0;
			}
			return 262400;
		}

		int Zj.o(uint P_0)
		{
			return 262402;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v Qfy = new v();

		public static Func<string, bool> Qfr;

		internal bool o(string P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0);
		}
	}

	private const uint QRv = 0u;

	private const uint QRR = 1u;

	private const uint QRQ = 4u;

	private const int QRE = 0;

	private const int QRW = 262400;

	private const int QRk = 262401;

	private const int QRB = 262402;

	private const uint QRX = 1u;

	private readonly nint QRZ;

	private bool QRN;

	private bool QRl;

	private bool QRC;

	[CompilerGenerated]
	private Action<bool>? QRM;

	[CompilerGenerated]
	private Action<IReadOnlyList<string>>? QRD;

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100658(Action<bool>? P_0)
	{
		Action<bool> action = QRM;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref QRM, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100665(Action<bool>? P_0)
	{
		Action<bool> action = QRM;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref QRM, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100659(Action<IReadOnlyList<string>>? value)
	{
		Action<IReadOnlyList<string>> action = QRD;
		Action<IReadOnlyList<string>> action2;
		do
		{
			action2 = action;
			Action<IReadOnlyList<string>> value2 = (Action<IReadOnlyList<string>>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref QRD, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100666(Action<IReadOnlyList<string>>? value)
	{
		Action<IReadOnlyList<string>> action = QRD;
		Action<IReadOnlyList<string>> action2;
		do
		{
			action2 = action;
			Action<IReadOnlyList<string>> value2 = (Action<IReadOnlyList<string>>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref QRD, value2, action2);
		}
		while ((object)action != action2);
	}

	public Nx(nint P_0)
	{
		QRZ = P_0;
		int num = ZV.U(0);
		if (num < 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYj());
			defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			return;
		}
		QRl = true;
		num = ZV.o__dup100958(P_0, this);
		QRN = num == 0;
		if (!QRN)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYn());
			defaultInterpolatedStringHandler2.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
	}

	private int o__dup100660(System.Runtime.InteropServices.ComTypes.IDataObject P_0, uint P_1, Zi P_2, ref uint P_3)
	{
		QRC = o__dup100663(P_0).Count > 0;
		P_3 = (QRC ? 1u : 0u);
		if (QRC)
		{
			QRM?.Invoke(obj: true);
		}
		return 0;
	}

	int Zb.o(System.Runtime.InteropServices.ComTypes.IDataObject P_0, uint P_1, Zi P_2, ref uint P_3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in o
		return this.o__dup100660(P_0, P_1, P_2, ref P_3);
	}

	private int o__dup100661(uint P_0, Zi P_1, ref uint P_2)
	{
		P_2 = (QRC ? 1u : 0u);
		return 0;
	}

	int Zb.o(uint P_0, Zi P_1, ref uint P_2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in o
		return this.o__dup100661(P_0, P_1, ref P_2);
	}

	private int o__dup100662()
	{
		if (QRC)
		{
			QRM?.Invoke(obj: false);
		}
		QRC = false;
		return 0;
	}

	int Zb.o()
	{
		//ILSpy generated this explicit interface implementation from .override directive in o
		return this.o__dup100662();
	}

	private int v__dup100667(System.Runtime.InteropServices.ComTypes.IDataObject P_0, uint P_1, Zi P_2, ref uint P_3)
	{
		IReadOnlyList<string> readOnlyList = o__dup100663(P_0);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYJ());
		defaultInterpolatedStringHandler.AppendFormatted(readOnlyList.Count);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYm());
		WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		P_3 = ((readOnlyList.Count > 0) ? 1u : 0u);
		QRC = false;
		QRM?.Invoke(obj: false);
		if (readOnlyList.Count > 0)
		{
			QRD?.Invoke(readOnlyList);
		}
		return 0;
	}

	int Zb.v(System.Runtime.InteropServices.ComTypes.IDataObject P_0, uint P_1, Zi P_2, ref uint P_3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in v
		return this.v__dup100667(P_0, P_1, P_2, ref P_3);
	}

	private static IReadOnlyList<string> o__dup100663(System.Runtime.InteropServices.ComTypes.IDataObject P_0)
	{
		try
		{
			DataObject dataObject = new DataObject(P_0);
			if (dataObject.GetDataPresent(DataFormats.FileDrop) && dataObject.GetData(DataFormats.FileDrop) is string[] source)
			{
				return source.Where((string value) => !string.IsNullOrWhiteSpace(value)).ToArray();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYz() + ex.Message);
		}
		return Array.Empty<string>();
	}

	public static bool o__dup100664(IReadOnlyList<string> P_0)
	{
		if (P_0.Count == 0)
		{
			return false;
		}
		try
		{
			uint num;
			return ZV.o__dup100959(new DataObject(DataFormats.FileDrop, P_0.ToArray()), new o(), 5u, out num) == 262400 && num != 0;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYG() + ex.Message);
			return false;
		}
	}

	public void Dispose()
	{
		if (QRN)
		{
			ZV.c(QRZ);
		}
		QRN = false;
		if (QRl)
		{
			ZV.X__dup100997();
		}
		QRl = false;
	}
}
[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(Et))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class NX : JsonSerializerContext, IJsonTypeInfoResolver
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o QeM = new o();

		public static Func<Et> QeD;

		public static Func<ICustomAttributeProvider> QeF;

		public static Func<object, string?> Qex;

		public static Action<object, string?> Qep;

		public static Func<ICustomAttributeProvider> Qeg;

		public static Func<object, DateTimeOffset?> Qea;

		public static Action<object, DateTimeOffset?> Qee;

		public static Func<ICustomAttributeProvider> Qet;

		public static Func<object, DateTimeOffset?> Qew;

		public static Action<object, DateTimeOffset?> Qef;

		public static Func<ICustomAttributeProvider> QeA;

		public static Func<object, DateTimeOffset?> Qed;

		public static Action<object, DateTimeOffset?> QeO;

		public static Func<ICustomAttributeProvider> QeH;

		public static Func<object, IReadOnlyList<DateTimeOffset>?> QeU;

		public static Action<object, IReadOnlyList<DateTimeOffset>?> Qec;

		public static Func<ICustomAttributeProvider> Qeh;

		public static Func<object, string?> QeI;

		public static Action<object, string?> Qeu;

		public static Func<ICustomAttributeProvider> QeS;

		internal Et o__dup100726()
		{
			return new Et();
		}

		internal ICustomAttributeProvider v()
		{
			return typeof(Et).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null);
		}

		internal string? o__dup100727(object P_0)
		{
			return ((Et)P_0).v();
		}

		internal void o__dup100728(object P_0, string? value)
		{
			((Et)P_0).o(value);
		}

		internal ICustomAttributeProvider R()
		{
			return typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}

		internal DateTimeOffset? v(object P_0)
		{
			return ((Et)P_0).R();
		}

		internal void o__dup100729(object P_0, DateTimeOffset? P_1)
		{
			((Et)P_0).o(P_1);
		}

		internal ICustomAttributeProvider Q()
		{
			return typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null);
		}

		internal DateTimeOffset? R(object P_0)
		{
			return ((Et)P_0).Q();
		}

		internal void v(object P_0, DateTimeOffset? P_1)
		{
			((Et)P_0).v(P_1);
		}

		internal ICustomAttributeProvider E()
		{
			return typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null);
		}

		internal DateTimeOffset? Q(object P_0)
		{
			return ((Et)P_0).E();
		}

		internal void R(object P_0, DateTimeOffset? P_1)
		{
			((Et)P_0).R(P_1);
		}

		internal ICustomAttributeProvider W()
		{
			return typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null);
		}

		internal IReadOnlyList<DateTimeOffset>? E(object P_0)
		{
			return ((Et)P_0).W();
		}

		internal void o__dup100730(object P_0, IReadOnlyList<DateTimeOffset>? value)
		{
			((Et)P_0).o(value);
		}

		internal ICustomAttributeProvider k()
		{
			return typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<DateTimeOffset>), Array.Empty<Type>(), null);
		}

		internal string? W(object P_0)
		{
			return ((Et)P_0).k();
		}

		internal void v(object P_0, string? value)
		{
			((Et)P_0).v(value);
		}

		internal ICustomAttributeProvider B()
		{
			return typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public JsonSerializerOptions QeK;

		internal JsonPropertyInfo[] o(JsonSerializerContext P_0)
		{
			return v__dup100723(QeK);
		}
	}

	private JsonTypeInfo<Et>? vGX;

	private JsonTypeInfo<IReadOnlyList<DateTimeOffset>>? vGZ;

	private JsonTypeInfo<DateTimeOffset>? vGN;

	private JsonTypeInfo<DateTimeOffset?>? vGl;

	private JsonTypeInfo<string>? vGC;

	private static readonly JsonSerializerOptions vGM = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private const BindingFlags vGD = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	[CompilerGenerated]
	private static readonly NX vGF = new NX(new JsonSerializerOptions(vGM));

	[CompilerGenerated]
	private readonly JsonSerializerOptions? vGx = vGM;

	private static readonly JsonEncodedText vGp = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUR());

	private static readonly JsonEncodedText vGg = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUQ());

	private static readonly JsonEncodedText vGa = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUE());

	private static readonly JsonEncodedText vGe = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUW());

	private static readonly JsonEncodedText vGt = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUk());

	private static readonly JsonEncodedText vGw = JsonEncodedText.Encode(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUB());

	public JsonTypeInfo<Et> QUT => vGX ?? (vGX = (JsonTypeInfo<Et>)Options.GetTypeInfo(typeof(Et)));

	public JsonTypeInfo<IReadOnlyList<DateTimeOffset>> QUq => vGZ ?? (vGZ = (JsonTypeInfo<IReadOnlyList<DateTimeOffset>>)Options.GetTypeInfo(typeof(IReadOnlyList<DateTimeOffset>)));

	public JsonTypeInfo<DateTimeOffset> QUi => vGN ?? (vGN = (JsonTypeInfo<DateTimeOffset>)Options.GetTypeInfo(typeof(DateTimeOffset)));

	public JsonTypeInfo<DateTimeOffset?> QUb => vGl ?? (vGl = (JsonTypeInfo<DateTimeOffset?>)Options.GetTypeInfo(typeof(DateTimeOffset?)));

	public JsonTypeInfo<string> QUj => vGC ?? (vGC = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	protected override JsonSerializerOptions? GeneratedSerializerOptions
	{
		[CompilerGenerated]
		get
		{
			return vGx;
		}
	}

	private JsonTypeInfo<Et> o__dup100717(JsonSerializerOptions P_0)
	{
		if (!o__dup100720(P_0, out JsonTypeInfo<Et> jsonTypeInfo))
		{
			JsonObjectInfoValues<Et> objectInfo = new JsonObjectInfoValues<Et>
			{
				ObjectCreator = () => new Et(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = delegate
				{
					return v__dup100723(P_0);
				},
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Et).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = o__dup100718
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] v__dup100723(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Et),
			Converter = null,
			Getter = (object obj) => ((Et)obj).v(),
			Setter = (object obj, string? value) =>
			{
				((Et)obj).o(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUR(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUR(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<DateTimeOffset?> propertyInfo2 = new JsonPropertyInfoValues<DateTimeOffset?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Et),
			Converter = null,
			Getter = (object obj) => ((Et)obj).R(),
			Setter = (object obj, DateTimeOffset? dateTimeOffset) =>
			{
				((Et)obj).o(dateTimeOffset);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUQ(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUQ(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<DateTimeOffset?> propertyInfo3 = new JsonPropertyInfoValues<DateTimeOffset?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Et),
			Converter = null,
			Getter = (object obj) => ((Et)obj).Q(),
			Setter = (object obj, DateTimeOffset? dateTimeOffset) =>
			{
				((Et)obj).v(dateTimeOffset);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUE(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUE(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<DateTimeOffset?> propertyInfo4 = new JsonPropertyInfoValues<DateTimeOffset?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Et),
			Converter = null,
			Getter = (object obj) => ((Et)obj).E(),
			Setter = (object obj, DateTimeOffset? dateTimeOffset) =>
			{
				((Et)obj).R(dateTimeOffset);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUW(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUW(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<IReadOnlyList<DateTimeOffset>> propertyInfo5 = new JsonPropertyInfoValues<IReadOnlyList<DateTimeOffset>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Et),
			Converter = null,
			Getter = (object obj) => ((Et)obj).W(),
			Setter = (object obj, IReadOnlyList<DateTimeOffset>? value) =>
			{
				((Et)obj).o(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUk(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUk(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<DateTimeOffset>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Et),
			Converter = null,
			Getter = (object obj) => ((Et)obj).k(),
			Setter = (object obj, string? value) =>
			{
				((Et)obj).v(value);
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUB(),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Et).GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUB(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		return array;
	}

	private void o__dup100718(Utf8JsonWriter P_0, Et? value)
	{
		if ((object)value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(vGp, value.v());
		P_0.WritePropertyName(vGg);
		JsonSerializer.Serialize(P_0, value.R(), QUb);
		P_0.WritePropertyName(vGa);
		JsonSerializer.Serialize(P_0, value.Q(), QUb);
		P_0.WritePropertyName(vGe);
		JsonSerializer.Serialize(P_0, value.E(), QUb);
		P_0.WritePropertyName(vGt);
		o__dup100719(P_0, value.W());
		P_0.WriteString(vGw, value.k());
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<IReadOnlyList<DateTimeOffset>> R(JsonSerializerOptions P_0)
	{
		if (!o__dup100720(P_0, out JsonTypeInfo<IReadOnlyList<DateTimeOffset>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<DateTimeOffset>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<DateTimeOffset>>
			{
				ObjectCreator = null,
				SerializeHandler = o__dup100719
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<DateTimeOffset>, DateTimeOffset>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void o__dup100719(Utf8JsonWriter P_0, IReadOnlyList<DateTimeOffset>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		foreach (DateTimeOffset item in value)
		{
			P_0.WriteStringValue(item);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<DateTimeOffset> Q(JsonSerializerOptions P_0)
	{
		if (!o__dup100720(P_0, out JsonTypeInfo<DateTimeOffset> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTimeOffset>(P_0, JsonMetadataServices.DateTimeOffsetConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DateTimeOffset?> E(JsonSerializerOptions P_0)
	{
		if (!o__dup100720(P_0, out JsonTypeInfo<DateTimeOffset?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<DateTimeOffset>(P_0);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTimeOffset?>(P_0, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> W(JsonSerializerOptions P_0)
	{
		if (!o__dup100720(P_0, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(P_0, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	[SpecialName]
	[CompilerGenerated]
	public static NX W()
	{
		return vGF;
	}

	public NX()
		: base(null)
	{
	}

	public NX(JsonSerializerOptions P_0)
		: base(P_0)
	{
	}

	private static bool o__dup100720<TJsonMetadataType>(JsonSerializerOptions P_0, out JsonTypeInfo<TJsonMetadataType> P_1)
	{
		JsonConverter jsonConverter = o__dup100721(typeof(TJsonMetadataType), P_0);
		if (jsonConverter != null)
		{
			P_1 = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(P_0, jsonConverter);
			return true;
		}
		P_1 = null;
		return false;
	}

	private static JsonConverter? o__dup100721(Type P_0, JsonSerializerOptions P_1)
	{
		for (int i = 0; i < P_1.Converters.Count; i++)
		{
			JsonConverter jsonConverter = P_1.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(P_0))
			{
				return o__dup100722(P_0, jsonConverter, P_1, false);
			}
		}
		return null;
	}

	private static JsonConverter o__dup100722(Type P_0, JsonConverter P_1, JsonSerializerOptions P_2, bool P_3 = true)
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

	private JsonTypeInfo? v__dup100724(Type P_0, JsonSerializerOptions P_1)
	{
		if (P_0 == typeof(Et))
		{
			return o__dup100717(P_1);
		}
		if (P_0 == typeof(IReadOnlyList<DateTimeOffset>))
		{
			return R(P_1);
		}
		if (P_0 == typeof(DateTimeOffset))
		{
			return Q(P_1);
		}
		if (P_0 == typeof(DateTimeOffset?))
		{
			return E(P_1);
		}
		if (P_0 == typeof(string))
		{
			return W(P_1);
		}
		return null;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type P_0, JsonSerializerOptions P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in v
		return this.v__dup100724(P_0, P_1);
	}
}
