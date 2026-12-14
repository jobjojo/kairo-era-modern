using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public class AsyncOperation : YieldInstruction
{
	internal IntPtr m_Ptr;

	public bool isDone
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public float progress
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
	}

	public int priority
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool allowSceneActivation
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void InternalDestroy()
	{
	}

	~AsyncOperation()
	{
	}
}
