using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public sealed class AssetBundleRequest : AsyncOperation
{
	public Object asset
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public Object[] allAssets
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}
}
