using System;
using System.Buffers;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal static class U
{
	internal static readonly TimeSpan U__dup226 = ((AppContext.GetData(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.u()) is TimeSpan timeSpan) ? timeSpan : Regex.InfiniteMatchTimeout);

	internal static readonly bool c = U__dup226 != Regex.InfiniteMatchTimeout;

	private const int h = 262463;

	internal static readonly SearchValues<char> I = SearchValues.Create(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.S());

	internal static readonly SearchValues<char> u = SearchValues.Create(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.K());

	internal static readonly SearchValues<char> S = SearchValues.Create(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.V());

	internal static readonly SearchValues<char> K = SearchValues.Create(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.s());

	internal static readonly SearchValues<char> V = SearchValues.Create(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Y());

	internal static readonly SearchValues<char> s = SearchValues.Create(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.L());

	internal static readonly SearchValues<string> Y = SearchValues.Create(new ReadOnlySpan<string>(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.y()), StringComparison.Ordinal);

	internal static readonly SearchValues<string> L = SearchValues.Create(new ReadOnlySpan<string>(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.r()), StringComparison.Ordinal);

	internal static readonly SearchValues<string> y = SearchValues.Create(new ReadOnlySpan<string>(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.T()), StringComparison.Ordinal);

	internal static readonly SearchValues<string> r = SearchValues.Create(new ReadOnlySpan<string>(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.q()), StringComparison.Ordinal);

	internal static readonly SearchValues<string> T = SearchValues.Create(new ReadOnlySpan<string>(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.i()), StringComparison.OrdinalIgnoreCase);

	private static ReadOnlySpan<byte> QAC => new byte[16]
	{
		0, 0, 0, 0, 0, 0, 255, 3, 254, 255,
		255, 135, 254, 255, 255, 7
	};

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool o(ReadOnlySpan<char> P_0, int P_1)
	{
		int num = P_1 - 1;
		return ((uint)num < (uint)P_0.Length && o(P_0[num])) != ((uint)P_1 < (uint)P_0.Length && o(P_0[P_1]));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool o(char P_0)
	{
		ReadOnlySpan<byte> readOnlySpan = QAC;
		int num = (int)P_0 >> 3;
		if ((uint)num < (uint)readOnlySpan.Length)
		{
			return (readOnlySpan[num] & (1 << (P_0 & 7))) != 0;
		}
		bool flag = (0x4013F & (1 << (int)CharUnicodeInfo.GetUnicodeCategory(P_0))) != 0;
		if (!flag)
		{
			bool flag2 = ((P_0 == '\u200c' || P_0 == '\u200d') ? true : false);
			flag = flag2;
		}
		return flag;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool v(ReadOnlySpan<char> P_0, int P_1)
	{
		if ((uint)P_1 < (uint)P_0.Length)
		{
			return !o(P_0[P_1]);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool R(ReadOnlySpan<char> P_0, int P_1)
	{
		int num = P_1 - 1;
		if ((uint)num < (uint)P_0.Length)
		{
			return !o(P_0[num]);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void o(int[] P_0, ref int P_1, out int P_2, out int P_3)
	{
		P_2 = P_0[--P_1];
		P_3 = P_0[--P_1];
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void o(ref int[] P_0, ref int P_1, int P_2)
	{
		int[] array = P_0;
		int num = P_1;
		if ((uint)num < (uint)array.Length)
		{
			array[num] = P_2;
			P_1++;
		}
		else
		{
			v(ref P_0, ref P_1, P_2);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void o(ref int[] P_0, ref int P_1, int P_2, int P_3)
	{
		int[] array = P_0;
		int num = P_1;
		if ((uint)(num + 1) < (uint)array.Length)
		{
			array[num] = P_2;
			array[num + 1] = P_3;
			P_1 += 2;
		}
		else
		{
			v(ref P_0, ref P_1, P_2, P_3);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void o(ref int[] P_0, ref int P_1, int P_2, int P_3, int P_4)
	{
		int[] array = P_0;
		int num = P_1;
		if ((uint)(num + 2) < (uint)array.Length)
		{
			array[num] = P_2;
			array[num + 1] = P_3;
			array[num + 2] = P_4;
			P_1 += 3;
		}
		else
		{
			v(ref P_0, ref P_1, P_2, P_3, P_4);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	internal static void v(ref int[] P_0, ref int P_1, int P_2)
	{
		Array.Resize(ref P_0, P_1 * 2);
		o(ref P_0, ref P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	internal static void v(ref int[] P_0, ref int P_1, int P_2, int P_3)
	{
		Array.Resize(ref P_0, (P_1 + 1) * 2);
		o(ref P_0, ref P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	internal static void v(ref int[] P_0, ref int P_1, int P_2, int P_3, int P_4)
	{
		Array.Resize(ref P_0, (P_1 + 2) * 2);
		o(ref P_0, ref P_1, P_2, P_3, P_4);
	}
}
public static class u
{
	private sealed class o(string P_0)
	{
		[CompilerGenerated]
		private string aV = P_0;

		private int @as;

		public double o__dup345()
		{
			double num = v();
			while (true)
			{
				if (o__dup347('+'))
				{
					num += v();
					continue;
				}
				if (!o__dup347('-') && !o__dup347('−'))
				{
					break;
				}
				num -= v();
			}
			return num;
		}

		private double v()
		{
			double num = R();
			while (true)
			{
				if (o__dup347('*') || o__dup347('×') || o__dup347('x'))
				{
					num *= R();
					continue;
				}
				if (!o__dup347('/') && !o__dup347('÷'))
				{
					break;
				}
				double num2 = R();
				if (num2 == 0.0)
				{
					throw new FormatException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bo());
				}
				num /= num2;
			}
			return num;
		}

		private double R()
		{
			double result = Q();
			if (!o__dup347('^'))
			{
				return result;
			}
			return Math.Pow(result, R());
		}

		private double Q()
		{
			if (o__dup347('-') || o__dup347('−'))
			{
				return 0.0 - Q();
			}
			if (o__dup347('+'))
			{
				return Q();
			}
			double num = E();
			if (!o__dup347('%'))
			{
				return num;
			}
			return num / 100.0;
		}

		private double E()
		{
			if (o__dup347('('))
			{
				double result = o__dup345();
				if (!o__dup347(')'))
				{
					throw new FormatException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bv());
				}
				return result;
			}
			W();
			int num = @as;
			if (o__dup346(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bR()))
			{
				return Math.PI;
			}
			if (o__dup346(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bQ()))
			{
				double num2 = E();
				if (!(num2 >= 0.0))
				{
					throw new FormatException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bE());
				}
				return Math.Sqrt(num2);
			}
			while (@as < aV.Length && (char.IsDigit(aV[@as]) || aV[@as] == '.' || (aV[@as] == ',' && @as + 1 < aV.Length && char.IsDigit(aV[@as + 1]))))
			{
				@as++;
			}
			if (@as == num)
			{
				string message;
				if (@as >= aV.Length)
				{
					message = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bW();
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
					defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bk());
					defaultInterpolatedStringHandler.AppendFormatted(aV[@as]);
					defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Us());
					message = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				throw new FormatException(message);
			}
			string text = aV;
			int num3 = num;
			string text2 = text.Substring(num3, @as - num3).Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ec(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
			{
				throw new FormatException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Us() + text2 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bB());
			}
			return result2;
		}

		private bool o__dup346(string P_0)
		{
			if (string.Compare(aV, @as, P_0, 0, P_0.Length, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			@as += P_0.Length;
			return true;
		}

		private bool o__dup347(char P_0)
		{
			W();
			if (@as >= aV.Length || aV[@as] != P_0)
			{
				return false;
			}
			@as++;
			return true;
		}

		private void W()
		{
			while (@as < aV.Length && char.IsWhiteSpace(aV[@as]))
			{
				@as++;
			}
		}

		public void k()
		{
			W();
			if (@as < aV.Length)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
				defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bk());
				defaultInterpolatedStringHandler.AppendFormatted(aV[@as]);
				defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Us());
				throw new FormatException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	[CompilerGenerated]
	private static class v
	{
		public static Func<char, bool> aY;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R aL = new R();

		public static Predicate<string> ay;

		internal bool o(string P_0)
		{
			if (!P_0.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vc(), StringComparison.OrdinalIgnoreCase))
			{
				return P_0.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bX(), StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	private static readonly Dictionary<string, (string Kind, double Factor)> G = new Dictionary<string, (string, double)>(StringComparer.OrdinalIgnoreCase)
	{
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vd()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 0.001),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vH()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 0.01),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.z()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 1.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vU()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 1000.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vc()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 0.0254),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vh()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 0.0254),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vI()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 0.3048),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vu()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 0.9144),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vS()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vO(), 1609.344),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vK()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vV(), 1.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vs()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vV(), 1000.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vY()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vV(), 0.001),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vL()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vV(), 453.59237),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vy()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vV(), 28.349523125),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vr()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vT(), 0.001),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vq()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vT(), 1.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vi()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vT(), 3.785411784),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vb()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vT(), 0.2365882365),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vj()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn(), 1.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vJ()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn(), 1.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vm()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn(), 60.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vz()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn(), 3600.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vG()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn(), 3600.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vP()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn(), 86400.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ro()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn(), 86400.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rv()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RR(), 1000.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RQ()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RR(), 1000000.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RE()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RR(), 1000000000.0),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RW()] = (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RR(), 1000000000000.0)
	};

	public static I o__dup330(string? P_0, Func<string, string, double?>? rate = null)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return I.v(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
		string text = P_0.Trim();
		if (o__dup332(text, out string text2, out string text3, out string text4))
		{
			return o__dup334(text2, text3, text4, rate);
		}
		try
		{
			o o2 = new o(text);
			double num = o2.o__dup345();
			o2.k();
			return double.IsFinite(num) ? new I(true, num, o__dup331(num)) : I.v(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vN());
		}
		catch (FormatException ex)
		{
			return I.v(ex.Message);
		}
	}

	public static string o__dup331(double P_0)
	{
		if (P_0 == Math.Floor(P_0) && Math.Abs(P_0) < 1000000000000000.0)
		{
			return P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vl(), CultureInfo.InvariantCulture);
		}
		double num = double.Parse(P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vC(), CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
		if (!(Math.Abs(num) >= 1000000000000000.0) && (!(Math.Abs(num) < 1E-06) || num == 0.0))
		{
			return num.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vM(), CultureInfo.InvariantCulture);
		}
		return num.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vD(), CultureInfo.InvariantCulture);
	}

	private static bool o__dup332(string P_0, out string P_1, out string P_2, out string P_3)
	{
		P_1 = (P_2 = (P_3 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		string[] array = P_0.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		int num = Array.FindLastIndex(array, (string text2) => text2.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vc(), StringComparison.OrdinalIgnoreCase) || text2.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bX(), StringComparison.OrdinalIgnoreCase));
		if (num < 1 || num != array.Length - 2)
		{
			return false;
		}
		P_3 = array[^1];
		string text = string.Join(' ', array[..num]);
		int num2 = text.Length;
		while (num2 > 0 && char.IsLetter(text[num2 - 1]))
		{
			num2--;
		}
		P_2 = text.Substring(num2);
		P_1 = text.Substring(0, num2).Trim();
		if (P_2.Length > 0 && P_1.Length > 0 && o__dup333(P_2))
		{
			return o__dup333(P_3);
		}
		return false;
	}

	private static bool o__dup333(string P_0)
	{
		bool flag = G.ContainsKey(P_0);
		if (!flag)
		{
			bool flag2 = ((P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vF() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vx() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vp() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vg()) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			if (P_0.Length == 3)
			{
				return P_0.All(char.IsLetter);
			}
			return false;
		}
		return true;
	}

	private static I o__dup334(string P_0, string P_1, string P_2, Func<string, string, double?>? rate)
	{
		I result = o__dup330(P_0, rate);
		if (!result.o())
		{
			return result;
		}
		double num = result.v();
		if (v__dup335(P_1) && v__dup335(P_2))
		{
			double num2 = ((char.ToLowerInvariant(P_1[0]) == 'f') ? ((num - 32.0) * 5.0 / 9.0) : num);
			double num3 = ((char.ToLowerInvariant(P_2[0]) == 'f') ? (num2 * 9.0 / 5.0 + 32.0) : num2);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(o__dup331(num3));
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.va());
			defaultInterpolatedStringHandler.AppendFormatted(char.ToUpperInvariant(P_2[0]));
			return new I(true, num3, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (G.TryGetValue(P_1, out (string, double) value) && G.TryGetValue(P_2, out (string, double) value2))
		{
			if (value.Item1 != value2.Item1)
			{
				return I.v(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ve() + P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vt() + P_2);
			}
			double num4 = num * value.Item2 / value2.Item2;
			return new I(true, num4, o__dup331(num4) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw() + P_2);
		}
		if (P_1.Length == 3 && P_2.Length == 3)
		{
			double? num5 = rate?.Invoke(P_1.ToUpperInvariant(), P_2.ToUpperInvariant());
			if (num5.HasValue)
			{
				double valueOrDefault = num5.GetValueOrDefault();
				double num6 = num * valueOrDefault;
				return new I(true, num6, num6.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vA(), CultureInfo.InvariantCulture) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw() + P_2.ToUpperInvariant());
			}
			return I.v(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vf());
		}
		return I.v(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ve() + P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vt() + P_2);
	}

	private static bool v__dup335(string P_0)
	{
		if (P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vF() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vx() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vp() || P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vg())
		{
			return true;
		}
		return false;
	}
}
