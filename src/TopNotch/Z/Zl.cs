using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;

namespace Z;

internal static class Zl
{
	private static readonly Guid vYv = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCh());

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	private unsafe static int o(in Guid id, uint P_1, nint P_2, out nint P_3)
	{
		P_3 = 0;
		int result;
		fixed (nint* ptr = &P_3)
		{
			fixed (Guid* ptr2 = &id)
			{
				result = o(ptr2, P_1, P_2, ptr);
			}
		}
		return result;
	}

	public static string? o()
	{
		nint num = 0;
		try
		{
			if (o(in vYv, 0u, 0, out num) != 0)
			{
				return null;
			}
			return Marshal.PtrToStringUni(num);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCc() + ex.Message);
			return null;
		}
		finally
		{
			if (num != 0)
			{
				Marshal.FreeCoTaskMem(num);
			}
		}
	}

	[DllImport("shell32.dll", EntryPoint = "SHGetKnownFolderPath", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int o(Guid* P_0, uint P_1, nint P_2, nint* P_3);
}
internal struct ZL
{
	public uint vbU;

	public uint vbc;

	[SpecialName]
	public readonly ulong o()
	{
		return ((ulong)vbc << 32) | vbU;
	}
}
