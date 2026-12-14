using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public sealed class DownloadHandlerAudioClip : DownloadHandler
{
	[RequiredByNativeCode]
	public DownloadHandlerAudioClip(string url, AudioType audioType)
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal void InternalCreateAudioClip(string url, AudioType audioType)
	{
	}
}
