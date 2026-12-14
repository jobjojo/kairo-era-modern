using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public class RenderTexture : Texture
{
	public override int width
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override int height
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int depth
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public RenderTextureFormat format
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return RenderTextureFormat.ARGB32;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool enableRandomWrite
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public RenderBuffer colorBuffer => default;

	public RenderBuffer depthBuffer => default;

	public static RenderTexture active
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public RenderTexture(int width, int height, int depth, RenderTextureFormat format)
	{
	}

	public RenderTexture(int width, int height, int depth)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_CreateRenderTexture([Writable] RenderTexture rt)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, VRTextureUsage vrUsage)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static RenderTexture GetTemporary(int width, int height)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public static void ReleaseTemporary(RenderTexture temp)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static int Internal_GetWidth(RenderTexture mono)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_SetWidth(RenderTexture mono, int width)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static int Internal_GetHeight(RenderTexture mono)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_SetHeight(RenderTexture mono, int width)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_SetSRGBReadWrite(RenderTexture mono, bool sRGB)
	{
	}

	public void Release()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Release(RenderTexture self)
	{
	}

	public void DiscardContents()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_DiscardContents(RenderTexture self)
	{
	}

	public void MarkRestoreExpected()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_MarkRestoreExpected(RenderTexture self)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void GetColorBuffer(out RenderBuffer res)
	{
		res = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void GetDepthBuffer(out RenderBuffer res)
	{
		res = default;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool SupportsStencil(RenderTexture rt)
	{
		return false;
	}
}
