using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class H : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup43 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup57(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup57(ReadOnlySpan<char> P_0)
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
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				ReadOnlySpan<char> span = P_0.Slice(num);
				if (num != 0)
				{
					o__dup58(0);
					return false;
				}
				ulong num10;
				if (span.IsEmpty || (long)((ulong)(-17873661023092736L << (int)(num10 = (uint)(span[0] - 48))) & (num10 - 64)) >= 0L)
				{
					o__dup58(0);
					return false;
				}
				num++;
				span = P_0.Slice(num);
				num3 = num;
				int num11;
				for (num11 = 0; num11 < 11 && (uint)num11 < (uint)span.Length; num11++)
				{
					if ((long)((ulong)(-2307936479353225216L << (int)(num10 = (uint)(span[num11] - 45))) & (num10 - 64)) >= 0L)
					{
						break;
					}
				}
				span = span.Slice(num11);
				num += num11;
				num4 = num;
				while (true)
				{
					num2 = Crawlpos();
					num7 = 0;
					while (true)
					{
						U.o(ref runstack, ref num9, Crawlpos(), num);
						num7++;
						int num12 = num;
						if (!span.IsEmpty && (span[0] | 2) == 62)
						{
							num++;
							span = P_0.Slice(num);
							num5 = num;
							int num13 = span.IndexOfAnyExceptInRange('0', '9');
							if (num13 < 0)
							{
								num13 = span.Length;
							}
							if (num13 != 0)
							{
								span = span.Slice(num13);
								num += num13;
								num6 = num;
								num5++;
								goto IL_03b8;
							}
						}
						goto IL_0606;
						IL_0606:
						if (--num7 < 0)
						{
							break;
						}
						num = runstack[--num9];
						o__dup58(runstack[--num9]);
						span = P_0.Slice(num);
						goto IL_0695;
						IL_0555:
						U.o(ref runstack, ref num9, num8);
						Capture(1, num12, num);
						U.o(ref runstack, ref num9, num12);
						if (num7 == 0)
						{
							continue;
						}
						goto IL_0695;
						IL_04ec:
						if (--num8 < 0)
						{
							o__dup58(runstack[--num9]);
							U.o(runstack, ref num9, out num6, out num5);
							if (U.c)
							{
								CheckTimeout();
							}
							if (num5 < num6)
							{
								num = --num6;
								span = P_0.Slice(num);
								goto IL_03b8;
							}
							goto IL_0606;
						}
						num = runstack[--num9];
						o__dup58(runstack[--num9]);
						span = P_0.Slice(num);
						goto IL_0555;
						IL_0695:
						if (num < P_0.Length - 1 || ((uint)num < (uint)P_0.Length && P_0[num] != '\n'))
						{
							if (U.c)
							{
								CheckTimeout();
							}
							if (num7 != 0)
							{
								num12 = runstack[--num9];
								num8 = runstack[--num9];
								if (U.c)
								{
									CheckTimeout();
								}
								goto IL_04ec;
							}
							break;
						}
						runtextpos = num;
						Capture(0, start, num);
						return true;
						IL_03b8:
						U.o(ref runstack, ref num9, num5, num6, Crawlpos());
						num8 = 0;
						while (true)
						{
							U.o(ref runstack, ref num9, Crawlpos(), num);
							num8++;
							int start2 = num;
							if (span.IsEmpty || span[0] != '.')
							{
								break;
							}
							int num14 = span.Slice(1).IndexOfAnyExceptInRange('0', '9');
							if (num14 < 0)
							{
								num14 = span.Length - 1;
							}
							if (num14 == 0)
							{
								break;
							}
							span = span.Slice(num14);
							num += num14;
							num++;
							span = P_0.Slice(num);
							Capture(2, start2, num);
							if (num8 == 0)
							{
								continue;
							}
							goto IL_0555;
						}
						goto IL_04ec;
					}
					o__dup58(num2);
					if (U.c)
					{
						CheckTimeout();
					}
					if (num3 >= num4)
					{
						break;
					}
					num = --num4;
					span = P_0.Slice(num);
				}
				o__dup58(0);
				return false;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup58(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup43();
		}
	}

	internal static readonly H H__dup46 = new H();

	private H()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.I();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 3;
	}
}
public sealed class h : IEquatable<h>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o aA = new o();

		public static Func<TimeSpan, c, TimeSpan> ad;

		public static Func<c, bool> aO;

		public static Func<TimeSpan, c, TimeSpan> aH;

		public static Func<c, TimeSpan> aU;

		public static Func<c, bool> ac;

		public static Func<c, TimeSpan> ah;

		internal TimeSpan o__dup94(TimeSpan P_0, c P_1)
		{
			return P_0 + P_1.R();
		}

		internal bool o__dup95(c P_0)
		{
			return P_0.Q();
		}

		internal TimeSpan v(TimeSpan P_0, c P_1)
		{
			return P_0 + P_1.R();
		}

		internal TimeSpan v(c P_0)
		{
			return P_0.R();
		}

		internal bool R(c P_0)
		{
			return P_0.Q();
		}

		internal TimeSpan Q(c P_0)
		{
			return P_0.R();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string aI;

		public c au;

		public TimeSpan aS;

		public bool aK;

		internal bool o(c P_0)
		{
			return string.Equals(P_0.v(), aI, StringComparison.OrdinalIgnoreCase);
		}

		internal c v__dup96(c P_0)
		{
			if ((object)P_0 != au)
			{
				return P_0;
			}
			c c2 = P_0.E();
			c2.o(P_0.R() + aS);
			c2.o(P_0.Q() | aK);
			return c2;
		}
	}

	[CompilerGenerated]
	private  DateOnly j;

	[CompilerGenerated]
	private  IReadOnlyList<c> n;

	[CompilerGenerated]
	private Type QAD
	{
		[CompilerGenerated]
		get
		{
			return typeof(h);
		}
	}

	public h(DateOnly P_0, IReadOnlyList<c> P_1)
	{
		j = P_0;
		n = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateOnly v__dup81()
	{
		return j;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup84(DateOnly P_0)
	{
		j = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<c> R()
	{
		return n;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup85(IReadOnlyList<c> P_0)
	{
		n = P_0;
	}

	public static h v__dup82(DateOnly P_0)
	{
		return new h(P_0, Array.Empty<c>());
	}

	public h o__dup86(DateOnly P_0, string P_1, TimeSpan P_2, bool P_3)
	{
		if (string.IsNullOrWhiteSpace(P_1) || P_2 <= TimeSpan.Zero)
		{
			if (!(P_0 > v__dup81()))
			{
				return this;
			}
			return v__dup82(P_0);
		}
		if (P_0 < v__dup81())
		{
			return this;
		}
		IReadOnlyList<c> readOnlyList;
		if (!(P_0 > v__dup81()))
		{
			readOnlyList = R();
		}
		else
		{
			IReadOnlyList<c> readOnlyList2 = Array.Empty<c>();
			readOnlyList = readOnlyList2;
		}
		IReadOnlyList<c> readOnlyList3 = readOnlyList;
		c au = readOnlyList3.FirstOrDefault((c c2) => string.Equals(c2.v(), P_1, StringComparison.OrdinalIgnoreCase));
		List<c> list2;
		if ((object)au == null)
		{
			IReadOnlyList<c> readOnlyList2 = readOnlyList3;
			int num = 1 + readOnlyList2.Count;
			List<c> list = new List<c>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<c> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			foreach (c item in readOnlyList2)
			{
				span[num2] = item;
				num2++;
			}
			span[num2] = new c(P_1, P_2, P_3);
			list2 = list;
		}
		else
		{
			list2 = readOnlyList3.Select((c c2) =>
			{
				if ((object)c2 == au)
				{
					c c3 = c2.E();
					c3.o(c2.R() + P_2);
					c3.o(c2.Q() | P_3);
					return c3;
				}
				return c2;
			}).ToList();
		}
		List<c> list3 = list2;
		return new h(P_0, list3);
	}

	public h R(DateOnly P_0)
	{
		if (!(P_0 > v__dup81()))
		{
			return this;
		}
		return v__dup82(P_0);
	}

	[SpecialName]
	public TimeSpan Q()
	{
		return R().Aggregate(TimeSpan.Zero, (TimeSpan P_0, c P_1) => P_0 + P_1.R());
	}

	[SpecialName]
	public TimeSpan E()
	{
		return (from P_0 in R()
			where P_0.Q()
			select P_0).Aggregate(TimeSpan.Zero, (TimeSpan P_0, c P_1) => P_0 + P_1.R());
	}

	public IReadOnlyList<c> o__dup87(int P_0)
	{
		List<c> list = new List<c>();
		list.AddRange((from c2 in R()
			orderby c2.R() descending
			select c2).Take(P_0));
		return new _003C_003Ez__ReadOnlyList<c>(list);
	}

	public IReadOnlyList<c> v__dup83(int P_0)
	{
		List<c> list = new List<c>();
		list.AddRange((from c2 in R()
			where c2.Q()
			orderby c2.R() descending
			select c2).Take(P_0));
		return new _003C_003Ez__ReadOnlyList<c>(list);
	}

	public static string o__dup88(TimeSpan P_0)
	{
		if (!(P_0.TotalHours >= 1.0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)P_0.TotalMinutes);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.z());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler2.AppendFormatted((int)P_0.TotalHours);
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.G());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0.Minutes, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.z());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vo());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup89(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup89(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vv());
		P_0.Append(v__dup81().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vR());
		P_0.Append(R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vQ());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vE());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(h? P_0, h? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(h? P_0, h? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAD) * -1521134295 + EqualityComparer<DateOnly>.Default.GetHashCode(j)) * -1521134295 + EqualityComparer<IReadOnlyList<c>>.Default.GetHashCode(n);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as h);
	}

	[CompilerGenerated]
	public bool Equals(h? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAD == P_0.QAD && EqualityComparer<DateOnly>.Default.Equals(j, P_0.j))
			{
				return EqualityComparer<IReadOnlyList<c>>.Default.Equals(n, P_0.n);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public h W()
	{
		return new h(this);
	}

	[CompilerGenerated]
	private h(h P_0)
	{
		j = P_0.j;
		n = P_0.n;
	}

	[CompilerGenerated]
	public void o__dup90(out DateOnly P_0, out IReadOnlyList<c> P_1)
	{
		P_0 = v__dup81();
		P_1 = R();
	}
}
