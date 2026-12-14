using System;
using System.Collections.Generic;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Texture2D : Texture
{
	[Flags]
	public enum EXRFlags
	{
		None = 0,
		OutputAsFloat = 1,
		CompressZIP = 2,
		CompressRLE = 4,
		CompressPIZ = 8
	}

	public int mipmapCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public TextureFormat format
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return (TextureFormat)0;
		}
	}

	public static Texture2D whiteTexture
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static Texture2D blackTexture
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public Texture2D(int width, int height)
	{
	}

	public Texture2D(int width, int height, TextureFormat format, bool mipmap)
	{
	}

	public Texture2D(int width, int height, TextureFormat format, bool mipmap, bool linear)
	{
	}

	internal Texture2D(int width, int height, TextureFormat format, bool mipmap, bool linear, IntPtr nativeTex)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_Create([Writable] Texture2D mono, int width, int height, TextureFormat format, bool mipmap, bool linear, IntPtr nativeTex)
	{
	}

	public static Texture2D CreateExternalTexture(int width, int height, TextureFormat format, bool mipmap, bool linear, IntPtr nativeTex)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public void UpdateExternalTexture(IntPtr nativeTex)
	{
	}

	public void SetPixel(int x, int y, Color color)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetPixel(Texture2D self, int x, int y, ref Color color)
	{
	}

	public Color GetPixel(int x, int y)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetPixel(Texture2D self, int x, int y, out Color value)
	{
		value = default;
	}

	public Color GetPixelBilinear(float u, float v)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetPixelBilinear(Texture2D self, float u, float v, out Color value)
	{
		value = default;
	}

	[ExcludeFromDocs]
	public void SetPixels(Color[] colors)
	{
	}

	public void SetPixels(Color[] colors, int miplevel)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel)
	{
	}

	[ExcludeFromDocs]
	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void SetAllPixels32(Color32[] colors, int miplevel)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void SetBlockOfPixels32(int x, int y, int blockWidth, int blockHeight, Color32[] colors, int miplevel)
	{
	}

	[ExcludeFromDocs]
	public void SetPixels32(Color32[] colors)
	{
	}

	public void SetPixels32(Color32[] colors, int miplevel)
	{
	}

	[ExcludeFromDocs]
	public void SetPixels32(int x, int y, int blockWidth, int blockHeight, Color32[] colors)
	{
	}

	public void SetPixels32(int x, int y, int blockWidth, int blockHeight, Color32[] colors, int miplevel)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public bool LoadImage(byte[] data, bool markNonReadable)
	{
		return false;
	}

	[ExcludeFromDocs]
	public bool LoadImage(byte[] data)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private void LoadRawTextureData_ImplArray(byte[] data)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void LoadRawTextureData_ImplPointer(IntPtr data, int size)
	{
	}

	public void LoadRawTextureData(byte[] data)
	{
	}

	public void LoadRawTextureData(IntPtr data, int size)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public byte[] GetRawTextureData()
	{
		return null;
	}

	[ExcludeFromDocs]
	public Color[] GetPixels()
	{
		return null;
	}

	public Color[] GetPixels(int miplevel)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight, int miplevel)
	{
		return null;
	}

	[ExcludeFromDocs]
	public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public Color32[] GetPixels32(int miplevel)
	{
		return null;
	}

	[ExcludeFromDocs]
	public Color32[] GetPixels32()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable)
	{
	}

	[ExcludeFromDocs]
	public void Apply(bool updateMipmaps)
	{
	}

	[ExcludeFromDocs]
	public void Apply()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public bool Resize(int width, int height, TextureFormat format, bool hasMipMap)
	{
		return false;
	}

	public bool Resize(int width, int height)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool Internal_ResizeWH(int width, int height)
	{
		return false;
	}

	public void Compress(bool highQuality)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Compress(Texture2D self, bool highQuality)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public Rect[] PackTextures(Texture2D[] textures, int padding, int maximumAtlasSize, bool makeNoLongerReadable)
	{
		return null;
	}

	[ExcludeFromDocs]
	public Rect[] PackTextures(Texture2D[] textures, int padding, int maximumAtlasSize)
	{
		return null;
	}

	[ExcludeFromDocs]
	public Rect[] PackTextures(Texture2D[] textures, int padding)
	{
		return null;
	}

	public static bool GenerateAtlas(Vector2[] sizes, int padding, int atlasSize, List<Rect> results)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static void GenerateAtlasInternal(Vector2[] sizes, int padding, int atlasSize, object resultList)
	{
	}

	public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps)
	{
	}

	[ExcludeFromDocs]
	public void ReadPixels(Rect source, int destX, int destY)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ReadPixels(Texture2D self, ref Rect source, int destX, int destY, bool recalculateMipMaps)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public byte[] EncodeToPNG()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public byte[] EncodeToJPG(int quality)
	{
		return null;
	}

	public byte[] EncodeToJPG()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public byte[] EncodeToEXR(EXRFlags flags)
	{
		return null;
	}

	[ExcludeFromDocs]
	public byte[] EncodeToEXR()
	{
		return null;
	}
}
