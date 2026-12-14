using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 16)]
[RequiredByNativeCode]
public struct Keyframe
{
	private float m_Time = 0f;

	private float m_Value = 0f;

	private float m_InTangent = 0f;

	private float m_OutTangent = 0f;

	public float time
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float value
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float inTangent
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float outTangent
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int tangentMode
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Keyframe(float time, float value)
	{
	}

	public Keyframe(float time, float value, float inTangent, float outTangent)
	{
	}
}
