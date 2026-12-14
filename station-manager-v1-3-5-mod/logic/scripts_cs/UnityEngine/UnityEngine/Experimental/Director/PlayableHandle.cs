using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Director;

[StructLayout((LayoutKind)0, Size = 8)]
[UsedByNativeCode]
public struct PlayableHandle
{
	internal IntPtr m_Handle;

	internal int m_Version;

	public bool IsValid()
	{
		return false;
	}

	private static bool IsValidInternal(ref PlayableHandle playable)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_IsValidInternal(ref PlayableHandle playable)
	{
		return false;
	}

	public override bool Equals(object p)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs)
	{
		return false;
	}
}
