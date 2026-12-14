using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

[Serializable]
[Obsolete]
public sealed class UnmanagedMarshal
{
	private int count;

	private UnmanagedType t;

	private UnmanagedType tbase;

	private string guid;

	private string mcookie;

	private string marshaltype;

	private Type marshaltyperef;

	private int param_num;

	private bool has_size;

	internal MarshalAsAttribute ToMarshalAsAttribute()
	{
		return null;
	}
}
