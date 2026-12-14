using System;
using System.Runtime.InteropServices;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 8)]
public struct RenderBuffer
{
	internal int m_RenderTextureInstanceID;

	internal IntPtr m_BufferPtr;
}
