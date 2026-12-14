using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class GL
{
	[GeneratedByOldBindingsGenerator]
	public static void Vertex3(float x, float y, float z)
	{
	}

	public static void Vertex(Vector3 v)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Vertex(ref Vector3 v)
	{
	}

	public static void Color(Color c)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Color(ref Color c)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void TexCoord2(float x, float y)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void MultiTexCoord2(int unit, float x, float y)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void BeginInternal(int mode)
	{
	}

	public static void Begin(int mode)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void End()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void PushMatrix()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void PopMatrix()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void LoadIdentity()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void LoadOrtho()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void LoadPixelMatrix()
	{
	}

	public static void Viewport(Rect pixelRect)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Viewport(ref Rect pixelRect)
	{
	}

	public static void LoadProjectionMatrix(Matrix4x4 mat)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_LoadProjectionMatrix(ref Matrix4x4 mat)
	{
	}

	public static Matrix4x4 GetGPUProjectionMatrix(Matrix4x4 proj, bool renderIntoTexture)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetGPUProjectionMatrix(ref Matrix4x4 proj, bool renderIntoTexture, out Matrix4x4 value)
	{
		value = default;
	}

	[ExcludeFromDocs]
	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor)
	{
	}

	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
	{
	}

	private static void Internal_Clear(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_Clear(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void ClearWithSkybox(bool clearDepth, Camera camera)
	{
	}
}
