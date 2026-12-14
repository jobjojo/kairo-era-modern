using System;
using System.Collections.Generic;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Mesh : Object
{
	internal enum InternalShaderChannel
	{
		Vertex = 0,
		Normal = 1,
		Color = 2,
		TexCoord0 = 3,
		TexCoord1 = 4,
		TexCoord2 = 5,
		TexCoord3 = 6,
		Tangent = 7
	}

	internal enum InternalVertexChannelType
	{
		Float = 0,
		Color = 2
	}

	internal bool canAccess
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public int vertexCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public int subMeshCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public Vector3[] vertices
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector3[] normals => null;

	public Vector4[] tangents => null;

	public Vector2[] uv
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv2
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv3 => null;

	public Vector2[] uv4 => null;

	public Color[] colors
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color32[] colors32 => null;

	public int[] triangles
	{
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_Create([Writable] Mesh mono)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void Clear(bool keepVertexLayout)
	{
	}

	[ExcludeFromDocs]
	public void Clear()
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal void PrintErrorCantAccessMesh(InternalShaderChannel channel)
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal void PrintErrorCantAccessMeshForIndices()
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal void PrintErrorBadSubmeshIndexTriangles()
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal void PrintErrorBadSubmeshIndexIndices()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void SetArrayForChannelImpl(InternalShaderChannel channel, InternalVertexChannelType format, int dim, Array values, int arraySize)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private Array GetAllocArrayFromChannelImpl(InternalShaderChannel channel, InternalVertexChannelType format, int dim)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	internal bool HasChannel(InternalShaderChannel channel)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static Array ExtractArrayFromList(object list)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private int[] GetIndicesImpl(int submesh)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private void SetTrianglesImpl(int submesh, Array triangles, int arraySize, bool calculateBounds)
	{
	}

	[ExcludeFromDocs]
	private void SetTrianglesImpl(int submesh, Array triangles, int arraySize)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(List<int> triangles, int submesh)
	{
	}

	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void RecalculateBounds()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void MarkDynamic()
	{
	}

	internal InternalShaderChannel GetUVChannel(int uvIndex)
	{
		return InternalShaderChannel.Vertex;
	}

	internal static int DefaultDimensionForChannel(InternalShaderChannel channel)
	{
		return 0;
	}

	private T[] GetAllocArrayFromChannel<T>(InternalShaderChannel channel, InternalVertexChannelType format, int dim)
	{
		return null;
	}

	private T[] GetAllocArrayFromChannel<T>(InternalShaderChannel channel)
	{
		return null;
	}

	private int SafeLength(Array values)
	{
		return 0;
	}

	private int SafeLength<T>(List<T> values)
	{
		return 0;
	}

	private void SetSizedArrayForChannel(InternalShaderChannel channel, InternalVertexChannelType format, int dim, Array values, int valuesCount)
	{
	}

	private void SetArrayForChannel<T>(InternalShaderChannel channel, T[] values)
	{
	}

	private void SetListForChannel<T>(InternalShaderChannel channel, InternalVertexChannelType format, int dim, List<T> values)
	{
	}

	private void SetListForChannel<T>(InternalShaderChannel channel, List<T> values)
	{
	}

	public void SetVertices(List<Vector3> inVertices)
	{
	}

	public void SetNormals(List<Vector3> inNormals)
	{
	}

	public void SetTangents(List<Vector4> inTangents)
	{
	}

	public void SetColors(List<Color32> inColors)
	{
	}

	private void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs)
	{
	}

	public void SetUVs(int channel, List<Vector2> uvs)
	{
	}

	private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles)
	{
		return false;
	}

	private bool CheckCanAccessSubmeshTriangles(int submesh)
	{
		return false;
	}

	private bool CheckCanAccessSubmeshIndices(int submesh)
	{
		return false;
	}

	public int[] GetIndices(int submesh)
	{
		return null;
	}
}
