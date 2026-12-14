using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public sealed class AnimationCurve
{
	internal IntPtr m_Ptr;

	public Keyframe[] keys => null;

	// C# has no syntax for parameterized property 'Item'.
	public Keyframe get_Item(int index)
	{
		return default;
	}

	public int length
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public AnimationCurve(params Keyframe[] keys)
	{
	}

	[RequiredByNativeCode]
	public AnimationCurve()
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void Cleanup()
	{
	}

	~AnimationCurve()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public float Evaluate(float time)
	{
		return 0f;
	}

	private Keyframe GetKey_Internal(int index)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetKey_Internal(AnimationCurve self, int index, out Keyframe value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private Keyframe[] GetKeys()
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void Init(Keyframe[] keys)
	{
	}
}
