using System.Runtime.InteropServices;

namespace System.Security.Cryptography;

[Serializable]
[StructLayout((LayoutKind)0, Size = 32)]
public struct RSAParameters
{
	[NonSerialized]
	public byte[] P;

	[NonSerialized]
	public byte[] Q;

	[NonSerialized]
	public byte[] D;

	[NonSerialized]
	public byte[] DP;

	[NonSerialized]
	public byte[] DQ;

	[NonSerialized]
	public byte[] InverseQ;

	public byte[] Modulus;

	public byte[] Exponent;
}
