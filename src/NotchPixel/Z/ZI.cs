using System.Runtime.InteropServices;

namespace Z;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct ZI
{
	public uint vrV;

	public uint vrs;

	public nint vrY;

	public int vrL;

	public int vry;

	public nint vrr;

	public nint vrT;

	public nint vrq;

	public nint vri;

	public nint vrb;

	[MarshalAs(UnmanagedType.LPWStr)]
	public string vrj;

	public nint vrn;
}
internal struct Zi
{
	public int vjW;

	public int vjk;
}
