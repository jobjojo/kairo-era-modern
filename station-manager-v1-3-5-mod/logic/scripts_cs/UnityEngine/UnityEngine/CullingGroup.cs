using System;
using System.Runtime.InteropServices;
using System.Security;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
public sealed class CullingGroup : IDisposable
{
	public delegate void StateChanged(CullingGroupEvent sphere);

	internal IntPtr m_Ptr;

	private StateChanged m_OnStateChanged;

	~CullingGroup()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void Dispose()
	{
	}

	[SecuritySafeCritical]
	[RequiredByNativeCode]
	private static void SendEvents(CullingGroup cullingGroup, IntPtr eventsPtr, int count)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void FinalizerFailure()
	{
	}
}
