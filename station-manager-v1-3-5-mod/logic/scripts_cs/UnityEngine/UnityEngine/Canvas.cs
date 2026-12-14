using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Canvas : Behaviour
{
	public delegate void WillRenderCanvases();

	private static WillRenderCanvases willRenderCanvases__BackingField;

	public RenderMode renderMode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return RenderMode.ScreenSpaceOverlay;
		}
	}

	public bool isRootCanvas
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public Camera worldCamera
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public float scaleFactor
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public float referencePixelsPerUnit
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool pixelPerfect
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public int renderOrder
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public bool overrideSorting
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

	public int sortingOrder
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

	public int targetDisplay
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public int sortingLayerID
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

	public Canvas rootCanvas
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static event WillRenderCanvases willRenderCanvases
	{
		add
		{
		}
		remove
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	public static Material GetDefaultCanvasMaterial()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public static Material GetETC1SupportedCanvasMaterial()
	{
		return null;
	}

	[RequiredByNativeCode]
	private static void SendWillRenderCanvases()
	{
	}

	public static void ForceUpdateCanvases()
	{
	}
}
