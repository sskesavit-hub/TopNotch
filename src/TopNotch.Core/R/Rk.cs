using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NotchPixel.Core.Rules;

namespace R;

public sealed class Rk
{
	public static readonly Rk Wx = new Rk(Array.Empty<(string, RuleBehaviour)>());

	private readonly Dictionary<string, RuleBehaviour> Wp = new Dictionary<string, RuleBehaviour>(StringComparer.Ordinal);

	private string? Wg;

	private RuleBehaviour? Wa;

	public Rk(IEnumerable<(string? Process, RuleBehaviour Behaviour)> rules)
	{
		foreach (var rule in rules)
		{
			string item = rule.Process;
			RuleBehaviour item2 = rule.Behaviour;
			string text = RW.o(item);
			if (text.Length > 0)
			{
				Wp.TryAdd(text, item2);
			}
		}
	}

	[SpecialName]
	public int o()
	{
		return Wp.Count;
	}

	public RuleBehaviour? o(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0) || Wp.Count == 0)
		{
			return null;
		}
		if (string.Equals(P_0, Wg, StringComparison.Ordinal))
		{
			return Wa;
		}
		Wg = P_0;
		Wa = (Wp.TryGetValue(RW.o(P_0), out var value) ? new RuleBehaviour?(value) : ((RuleBehaviour?)null));
		return Wa;
	}
}
public sealed class RK
{
	private const float BF = 0.25f;

	private const float Bx = 0.05f;

	private const float Bp = 1f;

	private const float Bg = 0.001f;

	private float Ba;

	[CompilerGenerated]
	private Rs Be;

	[CompilerGenerated]
	private float Bt;

	[CompilerGenerated]
	private float Bw;

	[CompilerGenerated]
	private bool Bf;

	public RK(Rs P_0, float P_1 = 0f)
	{
		o(P_0);
		o(P_1);
		Ba = P_1;
		o(true);
	}

	[SpecialName]
	[CompilerGenerated]
	public Rs o()
	{
		return Be;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Rs P_0)
	{
		Be = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Bt;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(float P_0)
	{
		Bt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return Bw;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(float P_0)
	{
		Bw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return Bf;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(bool P_0)
	{
		Bf = P_0;
	}

	[SpecialName]
	public float E()
	{
		return Ba;
	}

	[SpecialName]
	public void R(float P_0)
	{
		if (Ba != P_0)
		{
			Ba = P_0;
			o(false);
		}
	}

	public void Q(float P_0)
	{
		o(P_0);
		Ba = P_0;
		v(0f);
		o(true);
	}

	public float E(float P_0)
	{
		if (P_0 <= 0f || Q())
		{
			return v();
		}
		if (P_0 > 0.25f)
		{
			Q(Ba);
			return v();
		}
		float num = MathF.Sqrt(o().o() / o().R());
		float num2 = o().Q();
		float num3 = v() - Ba;
		float num4 = R();
		float num11;
		float num12;
		if (num2 < 0.999f)
		{
			float num5 = num * MathF.Sqrt(1f - num2 * num2);
			float num6 = MathF.Exp((0f - num2) * num * P_0);
			float num7 = MathF.Cos(num5 * P_0);
			float num8 = MathF.Sin(num5 * P_0);
			float num9 = num3;
			float num10 = (num4 + num2 * num * num3) / num5;
			num11 = num6 * (num9 * num7 + num10 * num8);
			num12 = num6 * (((0f - num2) * num * num9 + num5 * num10) * num7 + ((0f - num2) * num * num10 - num5 * num9) * num8);
		}
		else if (num2 <= 1.001f)
		{
			float num13 = MathF.Exp((0f - num) * P_0);
			float num14 = num3;
			float num15 = num4 + num * num3;
			num11 = num13 * (num14 + num15 * P_0);
			num12 = num13 * (num15 - num * (num14 + num15 * P_0));
		}
		else
		{
			float num16 = num * MathF.Sqrt(num2 * num2 - 1f);
			float num17 = (0f - num2) * num + num16;
			float num18 = (0f - num2) * num - num16;
			float num19 = (num4 - num18 * num3) / (num17 - num18);
			float num20 = num3 - num19;
			float num21 = MathF.Exp(num17 * P_0);
			float num22 = MathF.Exp(num18 * P_0);
			num11 = num19 * num21 + num20 * num22;
			num12 = num19 * num17 * num21 + num20 * num18 * num22;
		}
		o(Ba + num11);
		v(num12);
		if (MathF.Abs(num11) < 0.05f && MathF.Abs(num12) < 1f)
		{
			o(Ba);
			v(0f);
			o(true);
		}
		return v();
	}
}
