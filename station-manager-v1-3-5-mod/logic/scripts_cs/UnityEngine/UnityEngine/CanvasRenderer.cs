using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class CanvasRenderer : Component
{
	public bool hasPopInstruction
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int materialCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int popMaterialCount
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool cull
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int absoluteDepth
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public bool hasMoved
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public void SetColor(Color color)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetColor(CanvasRenderer self, ref Color color)
	{
	}

	public Color GetColor()
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetColor(CanvasRenderer self, out Color value)
	{
		value = default;
	}

	public void EnableRectClipping(Rect rect)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_EnableRectClipping(CanvasRenderer self, ref Rect rect)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void DisableRectClipping()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetMaterial(Material material, int index)
	{
	}

	public void SetMaterial(Material material, Texture texture)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetPopMaterial(Material material, int index)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetTexture(Texture texture)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetAlphaTexture(Texture texture)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetMesh(Mesh mesh)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void Clear()
	{
	}

	public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector3> normals, List<Vector4> tangents, List<int> indicies)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void SplitUIVertexStreamsInternal(object verts, object positions, object colors, object uv0S, object uv1S, object normals, object tangents)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void SplitIndiciesStreamsInternal(object verts, object indicies)
	{
	}

	public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector3> normals, List<Vector4> tangents, List<int> indicies)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void CreateUIVertexStreamInternal(object verts, object positions, object colors, object uv0S, object uv1S, object normals, object tangents, object indicies)
	{
	}

	public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector3> normals, List<Vector4> tangents)
	{
	}
}
