using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Sprite : Object
{
	public Rect rect => default;

	public float pixelsPerUnit
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
	}

	public Texture2D texture
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public Texture2D associatedAlphaSplitTexture
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public Rect textureRect => default;

	public bool packed
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public Vector4 border => default;

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_rect(out Rect value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_textureRect(out Rect value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_border(out Vector4 value)
	{
		value = default;
	}
}
