using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Graphics
{
	internal static readonly int kMaxDrawMeshInstanceCount;

	private static void Internal_DrawMeshNow2(Mesh mesh, int subsetIndex, Matrix4x4 matrix)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_DrawMeshNow2(Mesh mesh, int subsetIndex, ref Matrix4x4 matrix)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static int Internal_GetMaxDrawMeshInstanceCount()
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	internal static void Internal_DrawTexture(ref Internal_DrawTextureArguments args)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void Blit(Texture source, RenderTexture dest)
	{
	}

	[ExcludeFromDocs]
	public static void Blit(Texture source, RenderTexture dest, Material mat)
	{
	}

	public static void Blit(Texture source, RenderTexture dest, Material mat, int pass)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_BlitMaterial(Texture source, RenderTexture dest, Material mat, int pass, bool setRT)
	{
	}

	public static void BlitMultiTap(Texture source, RenderTexture dest, Material mat, params Vector2[] offsets)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_BlitMultiTap(Texture source, RenderTexture dest, Material mat, Vector2[] offsets)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_SetNullRT()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_SetRTSimple(out RenderBuffer color, out RenderBuffer depth, int mip, CubemapFace face, int depthSlice)
	{
		color = default;
		depth = default;
	}

	internal static void SetRenderTargetImpl(RenderBuffer colorBuffer, RenderBuffer depthBuffer, int mipLevel, CubemapFace face, int depthSlice)
	{
	}

	internal static void SetRenderTargetImpl(RenderTexture rt, int mipLevel, CubemapFace face, int depthSlice)
	{
	}

	public static void SetRenderTarget(RenderTexture rt)
	{
	}

	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix)
	{
	}

	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix, int materialIndex)
	{
	}
}
