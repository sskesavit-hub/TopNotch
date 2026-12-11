using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class v : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup352 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup354(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup354(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if ((uint)num < (uint)P_0.Length && num == 0)
				{
					return true;
				}
				runtextpos = P_0.Length;
				return false;
			}

			private bool v(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				int start = num;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				if (num != 0)
				{
					return false;
				}
				int num2;
				for (num2 = 0; num2 < 25 && (uint)num2 < (uint)readOnlySpan.Length; num2++)
				{
					char c2;
					if ((c2 = readOnlySpan[num2]) >= '{')
					{
						break;
					}
					if ((AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jL()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0)
					{
						break;
					}
				}
				if (num2 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num2);
				num += num2;
				if ((uint)num < (uint)P_0.Length)
				{
					return false;
				}
				runtextpos = num;
				Capture(0, start, num);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup352();
		}
	}

	internal static readonly v v__dup353 = new v();

	private v()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.W();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
public static class V
{
	public  struct o(double P_0, double P_1, double P_2) : IEquatable<o>
	{
		[CompilerGenerated]
		private  double ab = P_0;

		[CompilerGenerated]
		private  double aj = P_1;

		[CompilerGenerated]
		private  double an = P_2;

		[SpecialName]
		[CompilerGenerated]
		public double o__dup360()
		{
			return ab;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup361(double P_0)
		{
			ab = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double v()
		{
			return aj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(double P_0)
		{
			aj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double R()
		{
			return an;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(double P_0)
		{
			an = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bl());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup362(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup362(StringBuilder P_0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bC());
			P_0.Append(o__dup360().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bM());
			P_0.Append(v().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vB());
			P_0.Append(R().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o P_0, o P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o P_0, o P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<double>.Default.GetHashCode(ab) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(aj)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(an);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is o)
			{
				return Equals((o)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(o P_0)
		{
			if (EqualityComparer<double>.Default.Equals(ab, P_0.ab) && EqualityComparer<double>.Default.Equals(aj, P_0.aj))
			{
				return EqualityComparer<double>.Default.Equals(an, P_0.an);
			}
			return false;
		}

		[CompilerGenerated]
		public void o__dup363(out double P_0, out double P_1, out double P_2)
		{
			P_0 = o__dup360();
			P_1 = v();
			P_2 = R();
		}
	}

	public static string o__dup356(o P_0)
	{
		(byte R, byte G, byte B) tuple = v(P_0);
		byte item = tuple.R;
		byte item2 = tuple.G;
		byte item3 = tuple.B;
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 3, invariantCulture);
		handler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rr());
		handler.AppendFormatted(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		handler.AppendFormatted(item2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		handler.AppendFormatted(item3, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		return string.Create(invariantCulture, ref handler);
	}

	public static (byte R, byte G, byte B) v(o P_0)
	{
		double num = (P_0.o__dup360() % 360.0 + 360.0) % 360.0 / 60.0;
		double num2 = Math.Clamp(P_0.v(), 0.0, 1.0);
		double num3 = Math.Clamp(P_0.R(), 0.0, 1.0);
		double num4 = num3 * num2;
		double num5 = num4 * (1.0 - Math.Abs(num % 2.0 - 1.0));
		(double, double, double) tuple = (int)num switch
		{
			0 => (num4, num5, 0.0), 
			1 => (num5, num4, 0.0), 
			2 => (0.0, num4, num5), 
			3 => (0.0, num5, num4), 
			4 => (num5, 0.0, num4), 
			_ => (num4, 0.0, num5), 
		};
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double item3 = tuple.Item3;
		double num6 = num3 - num4;
		return (R: o__dup359(item + num6), G: o__dup359(item2 + num6), B: o__dup359(item3 + num6));
	}

	public static o o__dup357(string? P_0)
	{
		string text = P_0?.Trim().TrimStart('#') ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		if (text.Length != 6 || !int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return new o(0.0, 0.0, 1.0);
		}
		double num = (double)((result >> 16) & 0xFF) / 255.0;
		double num2 = (double)((result >> 8) & 0xFF) / 255.0;
		double num3 = (double)(result & 0xFF) / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = num4 - Math.Min(num, Math.Min(num2, num3));
		double num6;
		if (num5 == 0.0)
		{
			num6 = 0.0;
		}
		else if (num4 == num)
		{
			num6 = 60.0 * (((num2 - num3) / num5 + 6.0) % 6.0);
		}
		else
		{
			num6 = ((num4 == num2) ? (60.0 * ((num3 - num) / num5 + 2.0)) : (60.0 * ((num - num2) / num5 + 4.0)));
		}
		return new o(num6, (num4 == 0.0) ? 0.0 : (num5 / num4), num4);
	}

	public static (double Hue, double Saturation) o__dup358(double P_0, double P_1, double P_2)
	{
		double num = Math.Atan2(P_1, P_0) * 180.0 / Math.PI;
		return (Hue: (num < 0.0) ? (num + 360.0) : num, Saturation: Math.Min(1.0, Math.Sqrt(P_0 * P_0 + P_1 * P_1) / P_2));
	}

	public static (double X, double Y) v(double P_0, double P_1, double P_2)
	{
		double num = P_0 * Math.PI / 180.0;
		return (X: Math.Cos(num) * P_1 * P_2, Y: Math.Sin(num) * P_1 * P_2);
	}

	private static byte o__dup359(double P_0)
	{
		return (byte)Math.Round(Math.Clamp(P_0, 0.0, 1.0) * 255.0);
	}
}
