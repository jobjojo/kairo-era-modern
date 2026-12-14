using System;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class TouchScreenKeyboard
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	public static bool isSupported => false;

	public string text
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public static bool hideInput
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool active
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

	public bool done
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public bool wasCanceled
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public bool canGetSelection
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public RangeInt selection => default;

	public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void Destroy()
	{
	}

	~TouchScreenKeyboard()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder)
	{
	}

	[ExcludeFromDocs]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline)
	{
		return null;
	}

	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private void GetSelectionInternal(out int start, out int length)
	{
		start = default;
		length = default;
	}
}
