using System.Runtime.InteropServices;

namespace Z;

internal struct ZS
{
	public ZU vrP;

	public ZU vTo;

	public ZU vTv;

	public ZU vTR;

	public ZU vTQ;
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct Zs
{
	public uint vij;

	public Zc vin;

	public Zc viJ;

	public uint vim;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string viz;
}
