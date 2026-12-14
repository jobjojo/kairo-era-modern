using System;
using System.Runtime.InteropServices;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 36)]
internal struct Internal_DrawArguments
{
	public IntPtr target;

	public Rect position;

	public int isHover;

	public int isActive;

	public int on;

	public int hasKeyboardFocus;
}
