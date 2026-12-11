using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Scene;
using SkiaSharp;
using W;

namespace X;

internal static class XC
{
	private const string vOs = "uniform shader backdrop;\nuniform float4 rect;      // the island's rounded rectangle, device pixels\nuniform float radius;\nuniform float bend;       // how far the rim pulls the image, device pixels\nuniform float4 tint;      // the surface colour, alpha = how thick the tint is\nuniform float scale;      // device pixels per DIP\nuniform float flare;      // a notch: the radius of the curves joining it to the screen's edge, device pixels; 0 otherwise\nuniform float edge;       // a notch: the screen's edge it hangs from, device pixels (a y for the top, an x for a side)\nuniform float side;       // which edge: 0 the top, 1 the left side, 2 the right side, 3 the bottom (the taskbar)\nuniform float2 light;     // where the light comes from: the top-left, turned with the edge the glass hangs from\nuniform float rimk;       // how strongly the rim catches it: less on a thin strip, which is nearly all rim\n\nfloat box(float2 p) {\n    float2 c = (rect.xy + rect.zw) * 0.5;\n    float2 q = abs(p - c) - (rect.zw - rect.xy) * 0.5 + radius;\n    return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;\n}\n\n// The shape the glass is: the rounded rectangle, or for a notch the rectangle joined to the\n// screen's edge by curves of the notch's own radius (a round union with the space beyond\n// the edge), so the glass bends and catches the light along those curves too.\nfloat sdf(float2 p) {\n    float a = box(p);\n    if (flare <= 0.0) return a;\n    float b = side < 0.5 ? p.y - edge : (side < 1.5 ? p.x - edge : (side < 2.5 ? edge - p.x : edge - p.y));   // how far inside the screen\n    float2 u = max(float2(flare - a, flare - b), 0.0);\n    return max(flare, min(a, b)) - length(u);\n}\n\nhalf4 main(float2 p) {\n    float d = sdf(p);                                   // < 0 inside\n    float e = 1.0;\n    float2 g = float2(sdf(p + float2(e, 0)) - sdf(p - float2(e, 0)), sdf(p + float2(0, e)) - sdf(p - float2(0, e)));\n    g = length(g) > 0.0001 ? normalize(g) : float2(0, -1);   // outward normal\n\n    // A thick pane: flat in the middle, curving over the last stretch to the rim.\n    float band = bend * 2.4;\n    float t = clamp(1.0 + d / band, 0.0, 1.0);          // 0 inside the flat part, 1 at the rim\n    float curve = t * t * t;\n    float2 shift = -g * bend * curve;                   // sample toward the centre: the rim magnifies\n\n    half4 col;\n    col.r = backdrop.eval(p + shift * 1.16).r;          // a little colour fringing at the rim\n    col.g = backdrop.eval(p + shift).g;\n    col.b = backdrop.eval(p + shift * 0.84).b;\n    col.a = 1.0;\n\n    // The tint, a shade thicker toward the rim where the glass is deepest.\n    half k = half(clamp(tint.a + 0.12 * curve, 0.0, 0.95));\n    col.rgb = mix(col.rgb, half3(tint.rgb), k);\n\n    // Light catching the rim, brightest where it faces the light.\n    float rim = smoothstep(-2.2 * scale, -0.2 * scale, d) * (1.0 - smoothstep(-0.2 * scale, 0.6 * scale, d));\n    float facing = 0.35 + 0.65 * clamp(dot(g, light), 0.0, 1.0);\n    col.rgb += half3(rim * facing * 0.38 * rimk);\n    // and a soft inner glow along the edge it hangs from\n    float fromEdge = side < 0.5 ? p.y - rect.y : (side < 1.5 ? p.x - rect.x : (side < 2.5 ? rect.z - p.x : rect.w - p.y));\n    float top = clamp(1.0 - fromEdge / (14.0 * scale), 0.0, 1.0);\n    col.rgb += half3(0.05 * top * top * rimk);\n    return col;\n}";

	private const string vOY = "uniform shader backdrop;\nuniform float4 rect;\nuniform float radius;\nuniform float bend;\nuniform float4 tint;\nuniform float scale;\n\nhalf4 main(float2 p) {\n    float2 v = p - (rect.xy + rect.zw) * 0.5;\n    float2 q = abs(v) - (rect.zw - rect.xy) * 0.5 + radius;\n    float2 m = max(q, 0.0);\n    float l = length(m);\n    float d = l + min(max(q.x, q.y), 0.0) - radius;\n    float2 s = float2(v.x < 0.0 ? -1.0 : 1.0, v.y < 0.0 ? -1.0 : 1.0);\n    float2 g = l > 0.0001 ? s * m / l : (q.x > q.y ? float2(s.x, 0.0) : float2(0.0, s.y));\n\n    float t = clamp(1.0 + d / (bend * 2.4), 0.0, 1.0);\n    float curve = t * t * t;\n    float2 shift = -g * bend * curve;\n\n    half4 col;\n    col.r = backdrop.eval(p + shift * 1.16).r;\n    col.g = backdrop.eval(p + shift).g;\n    col.b = backdrop.eval(p + shift * 0.84).b;\n    col.a = 1.0;\n\n    half k = half(clamp(tint.a + 0.12 * curve, 0.0, 0.95));\n    col.rgb = mix(col.rgb, half3(tint.rgb), k);\n\n    float rim = smoothstep(-2.2 * scale, -0.2 * scale, d) * (1.0 - smoothstep(-0.2 * scale, 0.6 * scale, d));\n    float facing = 0.35 + 0.65 * clamp(dot(g, float2(-0.55, -0.85)), 0.0, 1.0);\n    col.rgb += half3(rim * facing * 0.38);\n    float top = clamp(1.0 - (p.y - rect.y) / (14.0 * scale), 0.0, 1.0);\n    col.rgb += half3(0.05 * top * top);\n    return col;\n}";

	private static SKRuntimeEffect? vOL;

	private static bool vOy;

	private static SKRuntimeEffect? vOr;

	private static bool vOT;

	[ThreadStatic]
	private static float[]? vOq;

	[ThreadStatic]
	private static float[]? vOi;

	[ThreadStatic]
	private static float[]? vOb;

	private static readonly object vOj = new object();

	private const float vOn = 13f;

	private const float vOJ = 2.4f;

	private static SKRuntimeEffect? o()
	{
		lock (vOj)
		{
			return o(ref vOL, ref vOy, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gb());
		}
	}

	private static SKRuntimeEffect? v()
	{
		lock (vOj)
		{
			return o(ref vOr, ref vOT, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gj());
		}
	}

	private static SKRuntimeEffect? o(ref SKRuntimeEffect? P_0, ref bool P_1, string source)
	{
		if ((P_0 != null) | P_1)
		{
			return P_0;
		}
		P_0 = SKRuntimeEffect.CreateShader(source, out var errors);
		if (P_0 == null)
		{
			P_1 = true;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gn() + errors);
		}
		return P_0;
	}

	public static SKShader? o(Xc? P_0, SKRect P_1, float P_2, float P_3, SKColor P_4, SKPointI P_5, float P_6 = 0f, float P_7 = 0f, IslandSide P_8 = IslandSide.Top, float P_9 = 1f)
	{
		if ((object)P_0 != null)
		{
			SKRuntimeEffect sKRuntimeEffect = o();
			if (sKRuntimeEffect != null)
			{
				float num = o(P_0);
				using SKShader sKShader = o(P_0, P_5);
				SKRuntimeShaderBuilder sKRuntimeShaderBuilder = new SKRuntimeShaderBuilder(sKRuntimeEffect);
				using (sKRuntimeShaderBuilder.Uniforms)
				{
					sKRuntimeShaderBuilder.Children[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GJ()] = sKShader;
					float[] array = vOq ?? (vOq = new float[4]);
					ref float reference = ref array[0];
					ref float reference2 = ref array[1];
					ref float reference3 = ref array[2];
					ref float reference4 = ref array[3];
					float left = P_1.Left;
					float top = P_1.Top;
					float right = P_1.Right;
					float bottom = P_1.Bottom;
					reference = left;
					reference2 = top;
					reference3 = right;
					reference4 = bottom;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gm()] = array;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gz()] = MathF.Min(P_2, MathF.Min(P_1.Width, P_1.Height) / 2f);
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GG()] = 13f * P_3;
					float[] array2 = vOi ?? (vOi = new float[4]);
					reference3 = ref array2[0];
					reference2 = ref array2[1];
					reference = ref array2[2];
					ref float reference5 = ref array2[3];
					bottom = (float)(int)P_4.Red / 255f;
					right = (float)(int)P_4.Green / 255f;
					top = (float)(int)P_4.Blue / 255f;
					left = num;
					reference3 = bottom;
					reference2 = right;
					reference = top;
					reference5 = left;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GP()] = array2;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Po()] = P_3;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Pv()] = P_6;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.PR()] = P_7;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.PQ()] = (float)P_8;
					float[] array3 = vOb ?? (vOb = new float[2]);
					reference = ref array3[0];
					reference2 = ref array3[1];
					(reference, reference2) = P_8 switch
					{
						IslandSide.Left => (-0.85f, -0.55f), 
						IslandSide.Right => (0.85f, -0.55f), 
						_ => (-0.55f, -0.85f), 
					};
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.PE()] = array3;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.PW()] = Math.Clamp(P_9, 0f, 1f);
					return sKRuntimeShaderBuilder.Build();
				}
			}
		}
		return null;
	}

	private static float o(Xc P_0)
	{
		return (0.22f + 0.36f * Math.Clamp(P_0.Q(), 0f, 1f)) * Xu.o().Q();
	}

	private static SKShader o(Xc P_0, SKPointI P_1)
	{
		SKMatrix localMatrix = SKMatrix.CreateTranslation(P_0.R().X - P_1.X, P_0.R().Y - P_1.Y);
		float num = P_0.E();
		if (num > 0f && num != 1f)
		{
			localMatrix = localMatrix.PreConcat(SKMatrix.CreateScale(1f / P_0.E(), 1f / P_0.E()));
		}
		return P_0.v().ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, new SKSamplingOptions(SKFilterMode.Linear), localMatrix);
	}

	public static bool o(SKCanvas P_0, SKRect P_1, float P_2, float P_3, Xc? backdrop, SKColor P_5, SKPointI P_6)
	{
		if ((object)backdrop != null)
		{
			SKRuntimeEffect sKRuntimeEffect = v();
			if (sKRuntimeEffect != null)
			{
				float num = MathF.Max(31.2f * P_3, P_2);
				SKRect rect = new SKRect(MathF.Ceiling(P_1.Left + num), MathF.Ceiling(P_1.Top + num), MathF.Floor(P_1.Right - num), MathF.Floor(P_1.Bottom - num));
				bool flag = rect.Width >= 1f && rect.Height >= 1f;
				using SKShader sKShader = o(backdrop, P_6);
				SKRuntimeShaderBuilder sKRuntimeShaderBuilder = new SKRuntimeShaderBuilder(sKRuntimeEffect);
				using (sKRuntimeShaderBuilder.Uniforms)
				{
					sKRuntimeShaderBuilder.Children[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GJ()] = sKShader;
					float[] array = vOq ?? (vOq = new float[4]);
					ref float reference = ref array[0];
					ref float reference2 = ref array[1];
					ref float reference3 = ref array[2];
					ref float reference4 = ref array[3];
					float left = P_1.Left;
					float top = P_1.Top;
					float right = P_1.Right;
					float bottom = P_1.Bottom;
					reference = left;
					reference2 = top;
					reference3 = right;
					reference4 = bottom;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gm()] = array;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gz()] = MathF.Min(P_2, MathF.Min(P_1.Width, P_1.Height) / 2f);
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GG()] = 13f * P_3;
					float[] array2 = vOi ?? (vOi = new float[4]);
					reference3 = ref array2[0];
					reference2 = ref array2[1];
					reference = ref array2[2];
					ref float reference5 = ref array2[3];
					bottom = (float)(int)P_5.Red / 255f;
					right = (float)(int)P_5.Green / 255f;
					top = (float)(int)P_5.Blue / 255f;
					left = o(backdrop);
					reference3 = bottom;
					reference2 = right;
					reference = top;
					reference5 = left;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GP()] = array2;
					sKRuntimeShaderBuilder.Uniforms[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Po()] = P_3;
					using SKShader shader = sKRuntimeShaderBuilder.Build();
					P_0.Save();
					if (flag)
					{
						P_0.ClipRect(rect, SKClipOperation.Difference);
					}
					using (SKPaint paint = new SKPaint
					{
						Shader = shader,
						IsAntialias = true
					})
					{
						P_0.DrawRoundRect(new SKRoundRect(P_1, P_2), paint);
					}
					P_0.Restore();
					if (!flag)
					{
						return true;
					}
					using (SKPaint paint2 = new SKPaint
					{
						Shader = sKShader
					})
					{
						P_0.DrawRect(rect, paint2);
					}
					using SKPaint paint3 = new SKPaint
					{
						Color = P_5.WithAlpha((byte)MathF.Round(Math.Clamp(o(backdrop), 0f, 0.95f) * 255f))
					};
					P_0.DrawRect(rect, paint3);
					return true;
				}
			}
		}
		return v(P_0, P_1, P_2, P_3, backdrop, P_5, P_6);
	}

	public static bool v(SKCanvas P_0, SKRect P_1, float P_2, float P_3, Xc? backdrop, SKColor P_5, SKPointI P_6)
	{
		using SKShader sKShader = o(backdrop, P_1, P_2, P_3, P_5, P_6);
		if (sKShader == null)
		{
			return false;
		}
		using SKPaint paint = new SKPaint
		{
			Shader = sKShader,
			IsAntialias = true
		};
		P_0.DrawRoundRect(new SKRoundRect(P_1, P_2), paint);
		return true;
	}
}
public sealed class Xc : IEquatable<Xc>
{
	[CompilerGenerated]
	private  SKImage vcb;

	[CompilerGenerated]
	private  SKPointI vcj;

	[CompilerGenerated]
	private  float vcn;

	[CompilerGenerated]
	private  float vcJ;

	[CompilerGenerated]
	private Type QUA
	{
		[CompilerGenerated]
		get
		{
			return typeof(Xc);
		}
	}

	public Xc(SKImage P_0, SKPointI P_1, float P_2, float P_3 = 1f)
	{
		vcb = P_0;
		vcj = P_1;
		vcn = P_2;
		vcJ = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public SKImage v()
	{
		return vcb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKImage P_0)
	{
		vcb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKPointI R()
	{
		return vcj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKPointI P_0)
	{
		vcj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return vcn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		vcn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float E()
	{
		return vcJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		vcJ = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBi());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBb());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBj());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBn());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBJ());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xc? P_0, Xc? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xc? P_0, Xc? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QUA) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(vcb)) * -1521134295 + EqualityComparer<SKPointI>.Default.GetHashCode(vcj)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vcn)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vcJ);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Xc);
	}

	[CompilerGenerated]
	public bool Equals(Xc? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QUA == P_0.QUA && EqualityComparer<SKImage>.Default.Equals(vcb, P_0.vcb) && EqualityComparer<SKPointI>.Default.Equals(vcj, P_0.vcj) && EqualityComparer<float>.Default.Equals(vcn, P_0.vcn))
			{
				return EqualityComparer<float>.Default.Equals(vcJ, P_0.vcJ);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Xc W()
	{
		return new Xc(this);
	}

	[CompilerGenerated]
	private Xc(Xc P_0)
	{
		vcb = P_0.vcb;
		vcj = P_0.vcj;
		vcn = P_0.vcn;
		vcJ = P_0.vcJ;
	}

	[CompilerGenerated]
	public void o(out SKImage P_0, out SKPointI P_1, out float P_2, out float P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
