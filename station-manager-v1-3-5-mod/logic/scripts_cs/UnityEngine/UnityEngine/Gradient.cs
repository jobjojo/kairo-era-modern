using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public sealed class Gradient
{
	internal IntPtr m_Ptr;

	[RequiredByNativeCode]
	public Gradient()
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void Init()
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void Cleanup()
	{
	}

	~Gradient()
	{
	}
}
