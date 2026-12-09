using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using NotchPixel.Scene;
using Q;
using SkiaSharp;

namespace B;

public sealed class BQ : IEquatable<BQ>
{
	[CompilerGenerated]
	private  uint vWU;

	[CompilerGenerated]
	private  string vWc;

	[CompilerGenerated]
	private  string vWh;

	[CompilerGenerated]
	private  string vWI;

	[CompilerGenerated]
	private  string vWu;

	[CompilerGenerated]
	private readonly SKImage? vWS;

	[CompilerGenerated]
	private  NoticeGlyph vWK;

	[CompilerGenerated]
	private readonly IReadOnlyList<string>? vWV;

	[CompilerGenerated]
	private  string vWs;

	[CompilerGenerated]
	private Type QHx
	{
		[CompilerGenerated]
		get
		{
			return typeof(BQ);
		}
	}

	public SKImage? QHp
	{
		[CompilerGenerated]
		get
		{
			return vWS;
		}
		[CompilerGenerated]
		init
		{
			vWS = value;
		}
	}

	public IReadOnlyList<string>? QHg
	{
		[CompilerGenerated]
		get
		{
			return vWV;
		}
		[CompilerGenerated]
		init
		{
			vWV = value;
		}
	}

	public BQ(uint P_0, string P_1, string P_2, string P_3, string P_4, SKImage? Icon, NoticeGlyph P_6 = NoticeGlyph.None, IReadOnlyList<string>? Lines = null, string P_8 = "")
	{
		vWU = P_0;
		vWc = P_1;
		vWh = P_2;
		vWI = P_3;
		vWu = P_4;
		vWS = Icon;
		vWK = P_6;
		vWV = Lines;
		vWs = P_8;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public uint v()
	{
		return vWU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(uint P_0)
	{
		vWU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vWc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vWc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return vWh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vWh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return vWI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		vWI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return vWu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		vWu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public NoticeGlyph B()
	{
		return vWK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(NoticeGlyph P_0)
	{
		vWK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Z()
	{
		return vWs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		vWs = P_0;
	}

	[SpecialName]
	public IReadOnlyList<string> N()
	{
		return QHg ?? Qi.v(W());
	}

	[SpecialName]
	public Qr l()
	{
		return Qr.o(Q(), Z());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hj());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aj());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hn());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hJ());
		P_0.Append((object?)Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.an());
		P_0.Append((object?)E());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hm());
		P_0.Append((object?)W());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
		P_0.Append(QHp);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hz());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hG());
		P_0.Append(QHg);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hP());
		P_0.Append((object?)Z());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Io());
		P_0.Append(N());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iv());
		P_0.Append(l().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BQ? P_0, BQ? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BQ? P_0, BQ? P_1)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(QHx) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(vWU)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vWc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vWh)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vWI)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vWu)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(vWS)) * -1521134295 + EqualityComparer<NoticeGlyph>.Default.GetHashCode(vWK)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(vWV)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vWs);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as BQ);
	}

	[CompilerGenerated]
	public bool Equals(BQ? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHx == P_0.QHx && EqualityComparer<uint>.Default.Equals(vWU, P_0.vWU) && EqualityComparer<string>.Default.Equals(vWc, P_0.vWc) && EqualityComparer<string>.Default.Equals(vWh, P_0.vWh) && EqualityComparer<string>.Default.Equals(vWI, P_0.vWI) && EqualityComparer<string>.Default.Equals(vWu, P_0.vWu) && EqualityComparer<SKImage>.Default.Equals(vWS, P_0.vWS) && EqualityComparer<NoticeGlyph>.Default.Equals(vWK, P_0.vWK) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(vWV, P_0.vWV))
			{
				return EqualityComparer<string>.Default.Equals(vWs, P_0.vWs);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public BQ C()
	{
		return new BQ(this);
	}

	[CompilerGenerated]
	private BQ(BQ P_0)
	{
		vWU = P_0.vWU;
		vWc = P_0.vWc;
		vWh = P_0.vWh;
		vWI = P_0.vWI;
		vWu = P_0.vWu;
		vWS = P_0.vWS;
		vWK = P_0.vWK;
		vWV = P_0.vWV;
		vWs = P_0.vWs;
	}

	[CompilerGenerated]
	public void o(out uint P_0, out string P_1, out string P_2, out string P_3, out string P_4, out SKImage? Icon, out NoticeGlyph P_6, out IReadOnlyList<string>? Lines, out string P_8)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		Icon = QHp;
		P_6 = B();
		Lines = QHg;
		P_8 = Z();
	}
}
internal sealed class Bq(string P_0)
{
	private const int vMQ = 1048576;

	private const long vME = 33554432L;

	private const int vMW = 65536;

	private const int vMk = 262144;

	private const int vMB = 262144;

	private const int vMX = 786432;

	private Ez vMZ = new Ez();

	private long vMN;

	private EJ vMl = EJ.pU;

	[CompilerGenerated]
	private readonly string vMC = P_0;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return vMC;
	}

	public EJ v()
	{
		using FileStream fileStream = new FileStream(o(), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		long length = fileStream.Length;
		if (vMN == 0L || length < vMN || length - vMN > 33554432)
		{
			o(fileStream, length);
		}
		else if (length > vMN)
		{
			v(fileStream, length);
		}
		EJ eJ = vMZ.o();
		EJ eJ2 = eJ.N();
		eJ2.o((eJ.v().Length > 0) ? eJ.v() : vMl.v());
		eJ2.Q(vMl.W());
		return eJ2;
	}

	public static string o(string P_0)
	{
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		long length = fileStream.Length;
		if (length == 0L)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		EJ eJ = EG.o__dup274(o(o(fileStream, 0L, (int)Math.Min(65536L, length)), true));
		if (length <= 65536)
		{
			return eJ.Z();
		}
		long num = Math.Max(65536L, length - 262144);
		EJ eJ2 = EG.o__dup274(o(o(fileStream, num, (int)(length - num)), false));
		return (eJ2.v().Length > 0) ? eJ2.v() : eJ.Z();
	}

	private void o(FileStream P_0, long P_1)
	{
		vMZ = new Ez();
		vMN = 0L;
		if (P_1 != 0L)
		{
			vMl = EG.o__dup274(o(o(P_0, 0L, (int)Math.Min(65536L, P_1)), true));
			long num = R(P_0, P_1, 0L);
			if (num != 0L)
			{
				vMZ.o(v(P_0, R(P_0, num), num));
				vMN = num;
			}
		}
	}

	private void v(FileStream P_0, long P_1)
	{
		long num = R(P_0, P_1, vMN);
		if (num > vMN)
		{
			vMZ.o(v(P_0, vMN, num));
			vMN = num;
		}
	}

	private static long R(FileStream P_0, long P_1)
	{
		byte[] array = new byte[(int)Math.Min(1048576L, P_1)];
		MemoryStream memoryStream = new MemoryStream();
		bool flag = false;
		long num = P_1;
		while (num > 0 && P_1 - num < 33554432)
		{
			long num2 = Math.Max(0L, num - 1048576);
			int num3 = (int)(num - num2);
			o(P_0, num2, array, num3);
			Span<byte> span = array.AsSpan(0, num3);
			int num4 = ((ReadOnlySpan<byte>)span).IndexOf((byte)10);
			bool flag2 = false;
			if (num4 < 0)
			{
				o(memoryStream, span, ref flag);
			}
			else
			{
				int num5 = ((ReadOnlySpan<byte>)span).LastIndexOf((byte)10);
				o(memoryStream, span.Slice(num5 + 1), ref flag);
				flag2 = o(memoryStream, flag);
				int num6 = num4 + 1;
				while (!flag2 && num6 <= num5)
				{
					int num7 = ((ReadOnlySpan<byte>)span.Slice(num6)).IndexOf((byte)10) + num6;
					int num8 = num6;
					flag2 = o(span.Slice(num8, num7 - num8));
					num6 = num7 + 1;
				}
				memoryStream.SetLength(0L);
				flag = false;
				if (num2 > 0)
				{
					o(memoryStream, span.Slice(0, num4), ref flag);
				}
				else
				{
					flag2 |= o(span.Slice(0, num4));
				}
			}
			if (flag2 || num2 == 0L)
			{
				if (num2 != 0L)
				{
					return num2 + num4 + 1;
				}
				return 0L;
			}
			num = num2;
		}
		return o(P_0, num, P_1);
	}

	private static long o(FileStream P_0, long P_1, long P_2)
	{
		if (P_1 == 0L)
		{
			return 0L;
		}
		byte[] array = new byte[(int)Math.Min(1048576L, P_2 - P_1)];
		for (long num = P_1; num < P_2; num += array.Length)
		{
			int num2 = (int)Math.Min(array.Length, P_2 - num);
			o(P_0, num, array, num2);
			int num3 = ((ReadOnlySpan<byte>)array.AsSpan(0, num2)).IndexOf((byte)10);
			if (num3 >= 0)
			{
				return num + num3 + 1;
			}
		}
		return P_2;
	}

	private static void o(MemoryStream line, ReadOnlySpan<byte> P_1, ref bool P_2)
	{
		if (!P_2 && P_1.Length != 0)
		{
			if (line.Length + P_1.Length > 786432)
			{
				P_2 = true;
				line.SetLength(0L);
				return;
			}
			byte[] array = line.ToArray();
			line.SetLength(0L);
			line.Write(P_1);
			line.Write(array);
		}
	}

	private static bool o(MemoryStream P_0, bool P_1)
	{
		if (!P_1 && P_0.Length > 0)
		{
			return o(P_0.GetBuffer().AsSpan(0, (int)P_0.Length));
		}
		return false;
	}

	private static bool o(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length == 0 || P_0.Length > 786432)
		{
			return false;
		}
		string text = Encoding.UTF8.GetString(P_0);
		if (text.Length < 262144)
		{
			return EG.o__dup275(text);
		}
		return false;
	}

	private static IEnumerable<string> v(FileStream P_0, long P_1, long P_2)
	{
		if (P_2 <= P_1)
		{
			yield break;
		}
		byte[] array = new byte[(int)Math.Min(1048576L, P_2 - P_1)];
		MemoryStream memoryStream = new MemoryStream();
		long num = P_1;
		while (num < P_2)
		{
			int num2 = (int)Math.Min(array.Length, P_2 - num);
			o(P_0, num, array, num2);
			num += num2;
			int num3 = 0;
			for (int num4 = Array.IndexOf(array, (byte)10, 0, num2); num4 >= 0; num4 = Array.IndexOf(array, (byte)10, num3, num2 - num3))
			{
				string text;
				if (memoryStream.Length > 0)
				{
					memoryStream.Write(array, num3, num4 - num3);
					text = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
					memoryStream.SetLength(0L);
				}
				else
				{
					text = Encoding.UTF8.GetString(array, num3, num4 - num3);
				}
				num3 = num4 + 1;
				if (text.Length > 0)
				{
					yield return text;
				}
				if (num3 >= num2)
				{
					break;
				}
			}
			if (num3 < num2)
			{
				memoryStream.Write(array, num3, num2 - num3);
			}
		}
		if (memoryStream.Length > 0)
		{
			yield return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
		}
	}

	private static long R(FileStream P_0, long P_1, long P_2)
	{
		byte[] array = new byte[(int)Math.Min(1048576L, Math.Max(1L, P_1 - P_2))];
		long num = P_1;
		while (num > P_2 && P_1 - num < 33554432)
		{
			long num2 = Math.Max(P_2, num - array.Length);
			int num3 = (int)(num - num2);
			o(P_0, num2, array, num3);
			int num4 = ((ReadOnlySpan<byte>)array.AsSpan(0, num3)).LastIndexOf((byte)10);
			if (num4 >= 0)
			{
				return num2 + num4 + 1;
			}
			num -= array.Length;
		}
		return P_2;
	}

	private static string[] o(byte[] P_0, bool P_1)
	{
		string[] array = Encoding.UTF8.GetString(P_0).Split('\n');
		if (!P_1 || array.Length <= 1)
		{
			return array;
		}
		return array[..^1];
	}

	private static byte[] o(FileStream P_0, long P_1, int P_2)
	{
		byte[] array = new byte[P_2];
		int num = o(P_0, P_1, array, P_2);
		if (num != P_2)
		{
			return array[..num];
		}
		return array;
	}

	private static int o(FileStream P_0, long P_1, byte[] P_2, int P_3)
	{
		P_0.Seek(P_1, SeekOrigin.Begin);
		int i;
		int num;
		for (i = 0; i < P_3; i += num)
		{
			num = P_0.Read(P_2, i, P_3 - i);
			if (num <= 0)
			{
				break;
			}
		}
		if (i < P_3)
		{
			Array.Clear(P_2, i, P_3 - i);
		}
		return i;
	}
}
