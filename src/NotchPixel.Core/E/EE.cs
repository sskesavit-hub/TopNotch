using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace E;

public static class EE
{
	public static bool o(string P_0, IEnumerable<string> P_1, IEnumerable<string> P_2)
	{
		(string, string, string)? tuple = o(P_0);
		if (tuple.HasValue)
		{
			(string, string, string) valueOrDefault = tuple.GetValueOrDefault();
			foreach (string item in P_2)
			{
				tuple = o(item);
				if (tuple.HasValue && tuple.GetValueOrDefault().Item1 == valueOrDefault.Item1)
				{
					return true;
				}
			}
			foreach (string item2 in P_1)
			{
				tuple = o(item2);
				if (tuple.HasValue)
				{
					(string, string, string) valueOrDefault2 = tuple.GetValueOrDefault();
					(string, string, string) tuple2 = valueOrDefault2;
					(string, string, string) tuple3 = valueOrDefault;
					if (tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2 && tuple2.Item3 == tuple3.Item3)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private static (string Host, string Path, string Query)? o(string P_0)
	{
		bool flag = !Uri.TryCreate(P_0, UriKind.Absolute, out Uri result);
		if (!flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hS() || scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hK()) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return null;
		}
		string text = result.Host.ToLowerInvariant();
		if (text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xr(), StringComparison.Ordinal))
		{
			text = text.Substring(4);
		}
		string item = result.AbsolutePath.TrimEnd('/');
		return (text, item, result.Query);
	}
}
public sealed class Ee
{
	public const int Mm = 3;

	private int Mz;

	private bool MG;

	private bool MP;

	[SpecialName]
	public bool o()
	{
		if (!MG)
		{
			return Mz < 3;
		}
		return true;
	}

	[SpecialName]
	public bool v()
	{
		if (!MP)
		{
			return Mz < 3;
		}
		return true;
	}

	public void o(bool P_0, bool P_1)
	{
		MG |= P_0;
		MP |= P_1;
		if (Mz < 3)
		{
			Mz++;
		}
	}
}
