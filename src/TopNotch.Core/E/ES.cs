using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Deck;

namespace E;

public interface ES
{
	[SpecialName]
	string o();

	[SpecialName]
	string v();

	[SpecialName]
	IReadOnlyList<DeckAction> R();

	DeckStatus Q();

	void o(string P_0);

	void o(int P_0, int P_1);

	void v(string P_0);

	void R(string P_0);

	void Q(string P_0);

	void o(int P_0);

	void E(string P_0);

	void o(double P_0);

	void v(double P_0);

	byte[]? E();

	byte[]? W(string P_0);

	IReadOnlyList<DeckAppChoice> W();

	byte[]? k(string P_0);

	void B(string P_0);

	void X(string P_0);
}
public static class Es
{
	private const ushort xQ = 18;

	private const ushort xE = 13;

	private const ushort xW = 16;

	private const ushort xk = 91;

	private const ushort xB = 70;

	private const ushort xX = 122;

	private static readonly HashSet<string> xZ = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tD(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ep(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eF(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tx(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tp(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tg(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ea(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sq()
	};

	private static readonly HashSet<string> xN = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tm(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.si(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sb(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sj(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sn(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sJ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sm()
	};

	private static readonly HashSet<string> xl = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sz() };

	private const string xC = "ApplicationFrameHost";

	public static bool o(string P_0, string P_1)
	{
		if (P_0.Length > 0)
		{
			return P_1.Contains(P_0, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool o(string P_0, bool P_1)
	{
		if (P_1)
		{
			return !xl.Contains(P_0);
		}
		return false;
	}

	public static bool o(string P_0, bool P_1, string P_2)
	{
		if (P_1)
		{
			if (!o(P_0, P_2))
			{
				return !o(P_0);
			}
			return true;
		}
		return false;
	}

	private static bool o(string P_0)
	{
		if (!xZ.Contains(P_0) && !xN.Contains(P_0) && !xl.Contains(P_0))
		{
			return P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sT();
		}
		return true;
	}

	public static IReadOnlyList<ushort[]> v(string P_0)
	{
		if (xl.Contains(P_0))
		{
			return Array.Empty<ushort[]>();
		}
		if (xZ.Contains(P_0))
		{
			return new _003C_003Ez__ReadOnlyArray<ushort[]>(new ushort[2][]
			{
				new ushort[1] { 70 },
				new ushort[1] { 122 }
			});
		}
		if (xN.Contains(P_0))
		{
			return new _003C_003Ez__ReadOnlyArray<ushort[]>(new ushort[2][]
			{
				new ushort[1] { 70 },
				new ushort[1] { 122 }
			});
		}
		if (P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sT())
		{
			return new _003C_003Ez__ReadOnlyArray<ushort[]>(new ushort[2][]
			{
				new ushort[3] { 91, 16, 13 },
				new ushort[1] { 122 }
			});
		}
		return new _003C_003Ez__ReadOnlyArray<ushort[]>(new ushort[2][]
		{
			new ushort[1] { 122 },
			new ushort[2] { 18, 13 }
		});
	}
}
