using System.Runtime.InteropServices;

namespace System;

[StructLayout((LayoutKind)0, Size = 12)]
public struct TypedReference
{
	private RuntimeTypeHandle type;

	private IntPtr value;

	private IntPtr klass;

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
