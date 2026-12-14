using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
public sealed class GUIStyleState
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	private readonly GUIStyle m_SourceStyle;

	[NonSerialized]
	private Texture2D m_Background;

	public Color textColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public GUIStyleState()
	{
	}

	private GUIStyleState(GUIStyle sourceStyle, IntPtr source)
	{
	}

	internal static GUIStyleState ProduceGUIStyleStateFromDeserialization(GUIStyle sourceStyle, IntPtr source)
	{
		return null;
	}

	internal static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, IntPtr source)
	{
		return null;
	}

	~GUIStyleState()
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void Init()
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void Cleanup()
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private Texture2D GetBackgroundInternalFromDeserialization()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private Texture2D GetBackgroundInternal()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_textColor(out Color value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_textColor(ref Color value)
	{
	}
}
