using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Texture3D : Texture
{
	public Texture3D(int width, int height, int depth, TextureFormat format, bool mipmap)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetPixels(Color[] colors, int miplevel)
	{
	}

	[ExcludeFromDocs]
	public void SetPixels(Color[] colors)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable)
	{
	}

	[ExcludeFromDocs]
	public void Apply()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_Create([Writable] Texture3D mono, int width, int height, int depth, TextureFormat format, bool mipmap)
	{
	}
}
