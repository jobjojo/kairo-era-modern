using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Screen
{
	public static Resolution currentResolution
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return default;
		}
	}

	[ThreadAndSerializationSafe]
	public static int width
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	[ThreadAndSerializationSafe]
	public static int height
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public static float dpi
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
	}

	public static bool fullScreen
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

	public static bool autorotateToPortrait
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static ScreenOrientation orientation
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return ScreenOrientation.Unknown;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public static int sleepTimeout
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate)
	{
	}

	[ExcludeFromDocs]
	public static void SetResolution(int width, int height, bool fullscreen)
	{
	}
}
