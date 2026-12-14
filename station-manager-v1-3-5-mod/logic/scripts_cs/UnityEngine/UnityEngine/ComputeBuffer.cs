using System;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class ComputeBuffer : IDisposable
{
	internal IntPtr m_Ptr;

	~ComputeBuffer()
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void DestroyBuffer(ComputeBuffer buf)
	{
	}
}
