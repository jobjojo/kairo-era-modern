using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 4)]
[MonoTODO]
public struct RuntimeTypeHandle : ISerializable
{
	private IntPtr value = (IntPtr)0;

	public IntPtr Value => (IntPtr)0;

	private RuntimeTypeHandle(SerializationInfo info, StreamingContext context)
	{
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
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
