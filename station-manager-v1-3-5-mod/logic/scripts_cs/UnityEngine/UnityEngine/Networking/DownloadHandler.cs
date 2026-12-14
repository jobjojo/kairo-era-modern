using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public class DownloadHandler : IDisposable
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	internal DownloadHandler()
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void InternalDestroy()
	{
	}

	~DownloadHandler()
	{
	}

	public void Dispose()
	{
	}
}
