using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public sealed class AnimationEvent
{
	internal float m_Time;

	internal string m_FunctionName;

	internal string m_StringParameter;

	internal Object m_ObjectReferenceParameter;

	internal float m_FloatParameter;

	internal int m_IntParameter;

	internal int m_MessageOptions;

	internal AnimationEventSource m_Source;

	internal AnimationState m_StateSender;

	internal AnimatorStateInfo m_AnimatorStateInfo;

	internal AnimatorClipInfo m_AnimatorClipInfo;

	[Obsolete]
	public string data
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string stringParameter
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public float floatParameter
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int intParameter
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Object objectReferenceParameter
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string functionName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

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

	public SendMessageOptions messageOptions
	{
		get
		{
			return SendMessageOptions.RequireReceiver;
		}
		set
		{
		}
	}

	public bool isFiredByLegacy => false;

	public bool isFiredByAnimator => false;

	public AnimationState animationState => null;

	public AnimatorStateInfo animatorStateInfo => default;

	public AnimatorClipInfo animatorClipInfo => default;

	internal int GetHash()
	{
		return 0;
	}
}
