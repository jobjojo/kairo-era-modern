using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 8)]
[UsedByNativeCode]
public struct AnimatorClipInfo
{
	private int m_ClipInstanceID;

	private float m_Weight;
}
