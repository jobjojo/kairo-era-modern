using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Experimental.Rendering;

[StructLayout((LayoutKind)0, Size = 4)]
public struct ScriptableRenderContext
{
	private IntPtr m_Ptr;

	internal void Initialize(IntPtr ptr)
	{
	}
}
