using System.Runtime.InteropServices;

namespace System;

[StructLayout((LayoutKind)0, Size = 4)]
public struct RuntimeArgumentHandle
{
	internal IntPtr args;
}
