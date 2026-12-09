using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace E;

public static class EZ
{
	private const uint Cn = 6u;

	private const uint CJ = 11u;

	private const uint Cm = 13u;

	private const uint Cz = 2147483648u;

	public static bool o(uint P_0)
	{
		switch (P_0)
		{
		case 2147483648u:
		case 6u:
		case 11u:
		case 13u:
			return true;
		default:
			return false;
		}
	}
}
public sealed class Ez
{
	private readonly EG.o pI = new EG.o();

	public void o(IEnumerable<string> P_0)
	{
		foreach (string item in P_0)
		{
			EG.o__dup276(item, pI);
		}
	}

	[SpecialName]
	public EJ o()
	{
		return pI.o__dup296();
	}
}
