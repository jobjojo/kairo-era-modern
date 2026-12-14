using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

[Serializable]
[StructLayout((LayoutKind)0, Size = 4)]
public struct MethodToken
{
	internal int tokValue = 0;

	public static readonly MethodToken Empty;

	public int Token => 0;

	internal MethodToken(int val)
	{
	}

	static MethodToken()
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
