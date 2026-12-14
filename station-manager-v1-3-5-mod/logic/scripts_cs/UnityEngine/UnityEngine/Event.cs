using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
public sealed class Event
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	private static Event s_Current;

	private static Event s_MasterEvent;

	public Vector2 mousePosition => default;

	public static Event current => null;

	public bool isKey => false;

	public bool isMouse => false;

	public EventType rawType
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return EventType.MouseDown;
		}
	}

	public EventType type
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return EventType.MouseDown;
		}
	}

	public EventModifiers modifiers
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return EventModifiers.None;
		}
	}

	public char character
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return '\0';
		}
	}

	public string commandName
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public KeyCode keyCode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return KeyCode.None;
		}
	}

	public int displayIndex
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public Event()
	{
	}

	public Event(int displayIndex)
	{
	}

	~Event()
	{
	}

	[RequiredByNativeCode]
	private static void Internal_MakeMasterEventCurrent(int displayIndex)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void Init(int displayIndex)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void Cleanup()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void Internal_GetMousePosition(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_SetNativeEvent(IntPtr ptr)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static bool PopEvent(Event outEvent)
	{
		return false;
	}
}
