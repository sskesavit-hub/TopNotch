using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;

namespace Z;

public sealed class ZX : IEquatable<ZX>
{
	[CompilerGenerated]
	private  string vsL;

	[CompilerGenerated]
	private  string vsy;

	[CompilerGenerated]
	private Type QUc
	{
		[CompilerGenerated]
		get
		{
			return typeof(ZX);
		}
	}

	public ZX(string P_0, string P_1)
	{
		vsL = P_0;
		vsy = P_1;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vsL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vsL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vsy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vsy = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCp());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NL());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCg());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ZX? P_0, ZX? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ZX? P_0, ZX? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QUc) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vsL)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vsy);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as ZX);
	}

	[CompilerGenerated]
	public bool Equals(ZX? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QUc == P_0.QUc && EqualityComparer<string>.Default.Equals(vsL, P_0.vsL))
			{
				return EqualityComparer<string>.Default.Equals(vsy, P_0.vsy);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public ZX Q()
	{
		return new ZX(this);
	}

	[CompilerGenerated]
	private ZX(ZX P_0)
	{
		vsL = P_0.vsL;
		vsy = P_0.vsy;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
internal sealed class Zx : IDisposable
{
	private const uint vLS = 2147483649u;

	private const uint vLK = 16u;

	private const uint vLV = 131097u;

	private const uint vLs = 1u;

	private const uint vLY = 4u;

	private const uint vLL = 268435456u;

	private const uint vLy = uint.MaxValue;

	private readonly nint vLr;

	private readonly nint vLT;

	private readonly nint vLq;

	private readonly Thread? vLi;

	private volatile bool vLb;

	[CompilerGenerated]
	private Action? vLj;

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	private unsafe static int o(uint P_0, string P_1, uint P_2, uint P_3, out nint P_4)
	{
		P_4 = 0;
		int result;
		fixed (nint* ptr = &P_4)
		{
			fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(P_1))
			{
				void* ptr3 = ptr2;
				result = o(P_0, (ushort*)ptr3, P_2, P_3, ptr);
			}
		}
		return result;
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	private static int o(nint P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1, uint P_2, nint P_3, [MarshalAs(UnmanagedType.Bool)] bool P_4)
	{
		int num = (P_4 ? 1 : 0);
		int num2 = (P_1 ? 1 : 0);
		return o(P_0, num2, P_2, P_3, num);
	}

	[DllImport("advapi32.dll", EntryPoint = "RegCloseKey", ExactSpelling = true)]
	private static extern int o(nint P_0);

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	private unsafe static nint o(nint P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1, [MarshalAs(UnmanagedType.Bool)] bool P_2, string? P_3)
	{
		int num = (P_2 ? 1 : 0);
		int num2 = (P_1 ? 1 : 0);
		nint result;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_3))
		{
			void* ptr2 = ptr;
			result = o(P_0, num2, num, (ushort*)ptr2);
		}
		return result;
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static bool v(nint P_0)
	{
		return Q(P_0) != 0;
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static bool R(nint P_0)
	{
		return E(P_0) != 0;
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	private unsafe static uint o(uint P_0, nint[] P_1, [MarshalAs(UnmanagedType.Bool)] bool P_2, uint P_3)
	{
		int num = (P_2 ? 1 : 0);
		uint result;
		fixed (nint* ptr = &ArrayMarshaller<nint, nint>.ManagedToUnmanagedIn.GetPinnableReference(P_1))
		{
			void* ptr2 = ptr;
			result = o(P_0, (nint*)ptr2, num, P_3);
		}
		return result;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vLj;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLj, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vLj;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLj, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public bool o()
	{
		return vLr != 0;
	}

	public Zx(string P_0)
	{
		if (o(2147483649u, P_0, 0u, 131097u, out vLr) != 0)
		{
			vLr = 0;
			return;
		}
		vLT = o(0, false, false, null);
		vLq = o(0, true, false, null);
		vLi = new Thread(v)
		{
			IsBackground = true,
			Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCJ()
		};
		vLi.Start();
	}

	private void v()
	{
		nint[] array = new nint[2] { vLT, vLq };
		while (!vLb && o(vLr, true, 268435461u, vLT, true) == 0)
		{
			uint num = o(2u, array, false, uint.MaxValue);
			if (vLb || num != 0)
			{
				break;
			}
			try
			{
				vLj?.Invoke();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCm() + ex);
			}
		}
	}

	public void Dispose()
	{
		if (!vLb)
		{
			vLb = true;
			if (vLq != 0)
			{
				v(vLq);
			}
			vLi?.Join(1000);
			if (vLr != 0)
			{
				o(vLr);
			}
			if (vLT != 0)
			{
				R(vLT);
			}
			if (vLq != 0)
			{
				R(vLq);
			}
		}
	}

	[DllImport("advapi32.dll", EntryPoint = "RegOpenKeyExW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int o(uint P_0, ushort* P_1, uint P_2, uint P_3, nint* P_4);

	[DllImport("advapi32.dll", EntryPoint = "RegNotifyChangeKeyValue", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int o(nint P_0, int P_1, uint P_2, nint P_3, int P_4);

	[DllImport("kernel32.dll", EntryPoint = "CreateEventW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint o(nint P_0, int P_1, int P_2, ushort* P_3);

	[DllImport("kernel32.dll", EntryPoint = "SetEvent", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int Q(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int E(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "WaitForMultipleObjects", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern uint o(uint P_0, nint* P_1, int P_2, uint P_3);
}
