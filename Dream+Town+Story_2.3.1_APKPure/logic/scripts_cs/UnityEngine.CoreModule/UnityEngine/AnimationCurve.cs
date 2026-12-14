using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[NativeHeader("Runtime/Math/AnimationCurve.bindings.h")]
[RequiredByNativeCode]
public class AnimationCurve : IEquatable<AnimationCurve>
{
	internal IntPtr m_Ptr;

	public Keyframe[] keys => null;

	public Keyframe this[int index] => default;

	public int length
	{
		[NativeMethod("GetKeyCount", IsThreadSafe = true)]
		get
		{
			return 0;
		}
	}

	[FreeFunction("AnimationCurveBindings::Internal_Destroy", IsThreadSafe = true)]
	private static void Internal_Destroy(IntPtr ptr)
	{
	}

	[FreeFunction("AnimationCurveBindings::Internal_Create", IsThreadSafe = true)]
	private static IntPtr Internal_Create(Keyframe[] keys)
	{
		return (IntPtr)0;
	}

	[FreeFunction("AnimationCurveBindings::Internal_Equals", HasExplicitThis = true, IsThreadSafe = true)]
	private bool Internal_Equals(IntPtr other)
	{
		return false;
	}

	~AnimationCurve()
	{
	}

	[ThreadSafe]
	public float Evaluate(float time)
	{
		return 0f;
	}

	[FreeFunction("AnimationCurveBindings::GetKey", HasExplicitThis = true, IsThreadSafe = true)]
	[NativeThrows]
	private Keyframe GetKey(int index)
	{
		return default;
	}

	[FreeFunction("AnimationCurveBindings::GetKeys", HasExplicitThis = true, IsThreadSafe = true)]
	private Keyframe[] GetKeys()
	{
		return null;
	}

	[FreeFunction("AnimationCurveBindings::GetHashCode", HasExplicitThis = true, IsThreadSafe = true)]
	public override int GetHashCode()
	{
		return 0;
	}

	public AnimationCurve(params Keyframe[] keys)
	{
	}

	[RequiredByNativeCode]
	public AnimationCurve()
	{
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public bool Equals(AnimationCurve other)
	{
		return false;
	}

	private void GetKey_Injected(int index, out Keyframe ret)
	{
		ret = default;
	}
}
