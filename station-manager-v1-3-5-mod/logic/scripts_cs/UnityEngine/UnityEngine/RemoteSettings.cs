using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine;

public static class RemoteSettings
{
	public delegate void UpdatedEventHandler();

	[CompilerGenerated]
	private static UpdatedEventHandler Updated;

	[RequiredByNativeCode]
	public static void CallOnUpdate()
	{
	}
}
