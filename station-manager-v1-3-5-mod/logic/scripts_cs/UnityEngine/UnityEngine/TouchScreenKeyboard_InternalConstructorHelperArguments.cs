using System.Runtime.InteropServices;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 20)]
internal struct TouchScreenKeyboard_InternalConstructorHelperArguments
{
	public uint keyboardType;

	public uint autocorrection;

	public uint multiline;

	public uint secure;

	public uint alert;
}
