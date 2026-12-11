using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using R;
using W;
using Z;

namespace k;

public sealed class kl : IEquatable<kl>
{
	[CompilerGenerated]
	private  byte[] zq;

	[CompilerGenerated]
	private  int zi;

	[CompilerGenerated]
	private  int zb;

	[CompilerGenerated]
	private  int zj;

	[CompilerGenerated]
	private  long zn;

	[CompilerGenerated]
	private Type QOn
	{
		[CompilerGenerated]
		get
		{
			return typeof(kl);
		}
	}

	public kl(byte[] P_0, int P_1, int P_2, int P_3, long P_4)
	{
		zq = P_0;
		zi = P_1;
		zb = P_2;
		zj = P_3;
		zn = P_4;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public byte[] v()
	{
		return zq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte[] P_0)
	{
		zq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return zi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		zi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return zb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		zb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return zj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(int P_0)
	{
		zj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long W()
	{
		return zn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		zn = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ws());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wY());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wr());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wT());
		P_0.Append(W().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kl? P_0, kl? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kl? P_0, kl? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(QOn) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(zq)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(zi)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(zb)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(zj)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(zn);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as kl);
	}

	[CompilerGenerated]
	public bool Equals(kl? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOn == P_0.QOn && EqualityComparer<byte[]>.Default.Equals(zq, P_0.zq) && EqualityComparer<int>.Default.Equals(zi, P_0.zi) && EqualityComparer<int>.Default.Equals(zb, P_0.zb) && EqualityComparer<int>.Default.Equals(zj, P_0.zj))
			{
				return EqualityComparer<long>.Default.Equals(zn, P_0.zn);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public kl k()
	{
		return new kl(this);
	}

	[CompilerGenerated]
	private kl(kl P_0)
	{
		zq = P_0.zq;
		zi = P_0.zi;
		zb = P_0.zb;
		zj = P_0.zj;
		zn = P_0.zn;
	}

	[CompilerGenerated]
	public void o(out byte[] P_0, out int P_1, out int P_2, out int P_3, out long P_4)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
	}
}
internal sealed class kL : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RHg = new o();

		public static Func<WH, bool> RHa;

		public static Func<WH, (uint Modifiers, uint VirtualKey)> RHe;

		internal bool o__dup101103(WH P_0)
		{
			RC rC;
			return RC.o(P_0.R(), out rC);
		}

		internal (uint Modifiers, uint VirtualKey) v(WH P_0)
		{
			RC.o(P_0.R(), out var rC);
			return (Modifiers: rC.o(), VirtualKey: rC.v());
		}
	}

	private readonly Dictionary<int, string> vRy = new Dictionary<int, string>();

	private nint vRr;

	[CompilerGenerated]
	private Action<string>? vRT;

	public const string vRq = "delete-hovered";

	private const int vRi = 48896;

	private const uint vRb = 46u;

	private bool vRj;

	private readonly Dictionary<string, string> vRn = new Dictionary<string, string>();

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101096(Action<string>? value)
	{
		Action<string> action = vRT;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vRT, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<string>? value)
	{
		Action<string> action = vRT;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vRT, value2, action2);
		}
		while ((object)action != action2);
	}

	public void o__dup101097(ZM P_0)
	{
		vRr = P_0.o();
		P_0.E((int num) =>
		{
			string value;
			if (num == 48896)
			{
				vRT?.Invoke(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Re());
			}
			else if (vRy.TryGetValue(num, out value))
			{
				vRT?.Invoke(value);
			}
		});
	}

	public void o__dup101098(bool P_0)
	{
		if (P_0 != vRj && vRr != 0)
		{
			vRj = P_0;
			if (P_0)
			{
				ZV.o__dup100951(vRr, 48896, 16384u, 46u);
			}
			else
			{
				ZV.Q__dup100985(vRr, 48896);
			}
		}
	}

	[SpecialName]
	public IReadOnlyDictionary<string, string> o__dup101099()
	{
		return vRn;
	}

	public IReadOnlyList<string> o__dup101100(IEnumerable<WH> P_0)
	{
		v();
		vRn.Clear();
		List<string> list = new List<string>();
		int num = 1;
		List<WH> list2 = P_0.Where((WH wH) => RC.o(wH.R(), out var _)).ToList();
		HashSet<(uint, uint)> hashSet = list2.Select((WH wH) =>
		{
			RC.o(wH.R(), out var rC2);
			return (Modifiers: rC2.o(), VirtualKey: rC2.v());
		}).ToHashSet();
		foreach (WH item in list2)
		{
			bool flag = false;
			foreach (string item2 in o__dup101101(item.R()))
			{
				if (RC.o(item2, out var rC) && (!(item2 != item.R()) || !hashSet.Contains((rC.o(), rC.v()))) && ZV.o__dup100951(vRr, num, rC.o() | 0x4000, rC.v()))
				{
					vRy[num++] = item.v();
					flag = true;
					if (item2 != item.R())
					{
						vRn[item.v()] = item2;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 3);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HT());
						defaultInterpolatedStringHandler.AppendFormatted(item.R());
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hq());
						defaultInterpolatedStringHandler.AppendFormatted(item.v());
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hi());
						defaultInterpolatedStringHandler.AppendFormatted(item2);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hb());
						WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					break;
				}
			}
			if (!flag)
			{
				list.Add(item.R());
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(50, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HT());
				defaultInterpolatedStringHandler2.AppendFormatted(item.R());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hq());
				defaultInterpolatedStringHandler2.AppendFormatted(item.v());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hj());
				WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
		return list;
	}

	private static IEnumerable<string> o__dup101101(string P_0)
	{
		yield return P_0;
		string[] array = P_0.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length >= 2)
		{
			string element = array[^1];
			List<string> list = array[..^1].ToList();
			if (!list.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHl(), StringComparer.OrdinalIgnoreCase))
			{
				yield return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR(), list.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHl()).Append(element));
			}
			if (!list.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHC(), StringComparer.OrdinalIgnoreCase))
			{
				yield return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR(), new string[1] { A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHC() }.Concat(list).Append(element));
			}
		}
	}

	private void v()
	{
		foreach (int key in vRy.Keys)
		{
			ZV.Q__dup100985(vRr, key);
		}
		vRy.Clear();
	}

	public void Dispose()
	{
		o__dup101098(false);
		v();
	}

	[CompilerGenerated]
	private void o__dup101102(int P_0)
	{
		string value;
		if (P_0 == 48896)
		{
			vRT?.Invoke(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Re());
		}
		else if (vRy.TryGetValue(P_0, out value))
		{
			vRT?.Invoke(value);
		}
	}
}
