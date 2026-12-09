using System;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using R;
using X;

namespace Z;

internal static class ZQ
{
	private const uint vVH = 16u;

	private const uint vVU = 65536u;

	private const uint vVc = 262144u;

	public static void o(Exception P_0)
	{
		Zh zh;
		while (ZV.o__dup100903(out zh, 0, 18u, 18u, 1u))
		{
		}
		(string Title, RZ Words) tuple = o();
		string item = tuple.Title;
		RZ item2 = tuple.Words;
		string text = RN.o(P_0 is XK, P_0.Message, ZP.R(), item2);
		ZV.o__dup100926(0, text, item, 327696u);
	}

	private static (string Title, RZ Words) o()
	{
		try
		{
			return (Title: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNH()), Words: new RZ(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNU()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNc()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNh()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNI()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNu())));
		}
		catch (Exception)
		{
			return (Title: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNH(), Words: new RZ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNh(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNu()));
		}
	}
}
internal struct Zq
{
	public nint vjQ;

	public ZT vjE;
}
