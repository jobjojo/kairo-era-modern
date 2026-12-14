using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public class Texture : Object
{
	public virtual int width
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual int height
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public FilterMode filterMode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return FilterMode.Point;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int anisoLevel
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public TextureWrapMode wrapMode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return TextureWrapMode.Repeat;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public Vector2 texelSize => default;

	[GeneratedByOldBindingsGenerator]
	private static int Internal_GetWidth(Texture t)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int Internal_GetHeight(Texture t)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_texelSize(out Vector2 value)
	{
		value = default;
	}
}
