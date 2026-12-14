using System.Runtime.InteropServices;

namespace System.Security;

[StructLayout((LayoutKind)0, Size = 12)]
internal struct RuntimeDeclSecurityEntry
{
	public IntPtr blob;

	public int size;

	public int index;
}
