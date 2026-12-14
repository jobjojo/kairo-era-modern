using System.Runtime.InteropServices;

namespace System.Text.RegularExpressions;

[StructLayout((LayoutKind)0, Size = 12)]
internal struct Mark
{
	public int Start;

	public int End;

	public int Previous;

	public bool IsDefined => false;

	public int Index => 0;

	public int Length => 0;
}
