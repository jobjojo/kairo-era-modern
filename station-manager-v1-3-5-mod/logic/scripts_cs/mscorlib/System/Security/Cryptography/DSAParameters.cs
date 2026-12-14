using System.Runtime.InteropServices;

namespace System.Security.Cryptography;

[Serializable]
[StructLayout((LayoutKind)0, Size = 32)]
public struct DSAParameters
{
	public int Counter;

	public byte[] G;

	public byte[] J;

	public byte[] P;

	public byte[] Q;

	public byte[] Seed;

	[NonSerialized]
	public byte[] X;

	public byte[] Y;
}
