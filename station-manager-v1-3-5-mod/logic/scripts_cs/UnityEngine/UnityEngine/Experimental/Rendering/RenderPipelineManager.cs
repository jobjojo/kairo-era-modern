using System;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering;

internal static class RenderPipelineManager
{
	private static IRenderPipelineAsset s_CurrentPipelineAsset;

	public static IRenderPipeline currentPipeline { get; private set; }

	[RequiredByNativeCode]
	internal static void CleanupRenderPipeline()
	{
	}

	[RequiredByNativeCode]
	private static bool DoRenderLoop_Internal(IRenderPipelineAsset pipe, Camera[] cameras, IntPtr loopPtr)
	{
		return false;
	}

	private static bool PrepareRenderPipeline(IRenderPipelineAsset pipe)
	{
		return false;
	}
}
