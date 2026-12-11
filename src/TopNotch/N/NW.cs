using System;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace N;

internal static class NW
{
	private const string vzL = "dpapi:";

	public static string o(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		byte[] inArray = ProtectedData.Protect(Encoding.UTF8.GetBytes(P_0), null, DataProtectionScope.CurrentUser);
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHI() + Convert.ToBase64String(inArray);
	}

	public static string v(string P_0)
	{
		if (string.IsNullOrEmpty(P_0) || !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHI(), StringComparison.Ordinal))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		try
		{
			byte[] encryptedData = Convert.FromBase64String(P_0.Substring(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHI().Length));
			return Encoding.UTF8.GetString(ProtectedData.Unprotect(encryptedData, null, DataProtectionScope.CurrentUser));
		}
		catch (Exception ex) when ((ex is CryptographicException || ex is FormatException) ? true : false)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
	}
}
