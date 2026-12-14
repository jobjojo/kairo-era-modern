using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Font : Object
{
	public delegate void FontTextureRebuildCallback();

	private static Action<Font> textureRebuilt__BackingField;

	[CompilerGenerated]
	private FontTextureRebuildCallback m_FontTextureRebuildCallback;

	public Material material
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public bool dynamic
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public int fontSize
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public static event Action<Font> textureRebuilt
	{
		add
		{
		}
		remove
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	public bool HasCharacter(char c)
	{
		return false;
	}

	[RequiredByNativeCode]
	private static void InvokeTextureRebuilt_Internal(Font font)
	{
	}
}
