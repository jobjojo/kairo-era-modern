using System.Runtime.InteropServices;

namespace System.Collections.Generic;

[StructLayout((LayoutKind)0, Size = 8)]
internal struct Link
{
	public int HashCode;

	public int Next;
}
