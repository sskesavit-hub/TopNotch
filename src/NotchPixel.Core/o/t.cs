using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;
internal sealed class t : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup190 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup192(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup192(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 4 && num == 0)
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
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != '(')
				{
					return false;
				}
				num++;
				readOnlySpan = P_0.Slice(num);
				int num2;
				for (num2 = 0; num2 < 4 && (uint)num2 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num2]); num2++)
				{
				}
				if (num2 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num2);
				num += num2;
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != ')')
				{
					return false;
				}
				num++;
				readOnlySpan = P_0.Slice(num);
				int num3;
				for (num3 = 0; (uint)num3 < (uint)readOnlySpan.Length && char.IsWhiteSpace(readOnlySpan[num3]); num3++)
				{
				}
				if (num3 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num3);
				Capture(0, start, runtextpos = num + num3);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup190();
		}
	}

	internal static readonly t t__dup191 = new t();

	private t()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.d();
		roptions = RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
public static class T
{
	[CompilerGenerated]
	private sealed class o
	{
		public IdleFaceKind eU;

		internal bool o__dup208((IdleFaceKind Kind, string Key) f)
		{
			return f.Kind == eU;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public PetKind ec;

		internal bool o((PetKind Kind, string Key) p)
		{
			return p.Kind == ec;
		}
	}

	public const double vA = 2.0;

	public static readonly IReadOnlyList<(IdleFaceKind Kind, string Key)> vd = new _003C_003Ez__ReadOnlyArray<(IdleFaceKind, string)>(new (IdleFaceKind, string)[9]
	{
		(IdleFaceKind.Empty, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EK()),
		(IdleFaceKind.Time, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vn()),
		(IdleFaceKind.Date, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EV()),
		(IdleFaceKind.Weather, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Es()),
		(IdleFaceKind.TimeWeather, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EY()),
		(IdleFaceKind.Battery, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EL()),
		(IdleFaceKind.Computer, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ey()),
		(IdleFaceKind.NextEvent, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Er()),
		(IdleFaceKind.Pet, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ET())
	});

	public static readonly IReadOnlyList<(PetKind Kind, string Key)> vO = new _003C_003Ez__ReadOnlyArray<(PetKind, string)>(new (PetKind, string)[3]
	{
		(PetKind.Cat, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Eq()),
		(PetKind.Dog, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ei()),
		(PetKind.Bunny, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Eb())
	});

	public const string vH = "empty";

	public const string vU = "cat";

	public static IdleFaceKind o__dup201(string? P_0)
	{
		string text = P_0?.Trim().ToLowerInvariant();
		foreach (var item in vd)
		{
			var (result, _) = item;
			if (item.Key == text)
			{
				return result;
			}
		}
		return IdleFaceKind.Empty;
	}

	public static string o__dup202(IdleFaceKind P_0)
	{
		return vd.First(((IdleFaceKind Kind, string Key) tuple) => tuple.Kind == P_0).Key;
	}

	public static PetKind v__dup206(string? P_0)
	{
		string text = P_0?.Trim().ToLowerInvariant();
		foreach (var item in vO)
		{
			var (result, _) = item;
			if (item.Key == text)
			{
				return result;
			}
		}
		return PetKind.Cat;
	}

	public static string o__dup203(PetKind P_0)
	{
		return vO.First(((PetKind Kind, string Key) tuple) => tuple.Kind == P_0).Key;
	}

	public static float o__dup204(IdleFaceKind P_0, float P_1)
	{
		return Math.Max(P_1, P_0 switch
		{
			IdleFaceKind.TimeWeather => 176f, 
			IdleFaceKind.Computer => 172f, 
			IdleFaceKind.NextEvent => 236f, 
			IdleFaceKind.Pet => 172f, 
			_ => P_1, 
		});
	}

	public static bool o__dup205(IdleFaceKind P_0, bool P_1, bool P_2, double P_3)
	{
		if (((P_0 != IdleFaceKind.Empty) & P_1) && !P_2)
		{
			return P_3 >= 2.0;
		}
		return false;
	}

	public static bool v__dup207(IdleFaceKind P_0)
	{
		if ((uint)(P_0 - 3) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool R(IdleFaceKind P_0)
	{
		return P_0 == IdleFaceKind.Computer;
	}
}
