using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[NativeHeader("Runtime/Misc/AsyncOperation.h")]
[RequiredByNativeCode]
[NativeHeader("Runtime/Export/Scripting/AsyncOperation.bindings.h")]
public class AsyncOperation : YieldInstruction
{
	internal IntPtr m_Ptr;

	private Action<AsyncOperation> m_completeCallback;

	public bool isDone
	{
		[NativeMethod("IsDone")]
		get
		{
			return false;
		}
	}

	public event Action<AsyncOperation> completed
	{
		add
		{
		}
		remove
		{
		}
	}

	[NativeMethod(IsThreadSafe = true)]
	[StaticAccessor("AsyncOperationBindings", StaticAccessorType.DoubleColon)]
	private static void InternalDestroy(IntPtr ptr)
	{
	}

	~AsyncOperation()
	{
	}

	[RequiredByNativeCode]
	internal void InvokeCompletionEvent()
	{
	}
}
