using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Experimental.Director;

[StructLayout((LayoutKind)0, Size = 32)]
public struct FrameData
{
	[Flags]
	internal enum Flags
	{
		Evaluate = 1,
		SeekOccured = 2
	}

	internal ulong m_FrameID;

	internal double m_DeltaTime;

	internal float m_Weight;

	internal float m_EffectiveWeight;

	internal float m_EffectiveSpeed;

	internal Flags m_Flags;
}
