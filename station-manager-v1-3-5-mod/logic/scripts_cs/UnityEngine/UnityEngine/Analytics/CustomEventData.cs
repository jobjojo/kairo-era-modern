using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Analytics;

[StructLayout((LayoutKind)0)]
internal class CustomEventData : IDisposable
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	public CustomEventData(string name)
	{
	}

	~CustomEventData()
	{
	}

	public void Dispose()
	{
	}

	public bool Add(string key, string value)
	{
		return false;
	}

	public bool Add(string key, bool value)
	{
		return false;
	}

	public bool Add(string key, char value)
	{
		return false;
	}

	public bool Add(string key, byte value)
	{
		return false;
	}

	public bool Add(string key, sbyte value)
	{
		return false;
	}

	public bool Add(string key, short value)
	{
		return false;
	}

	public bool Add(string key, ushort value)
	{
		return false;
	}

	public bool Add(string key, int value)
	{
		return false;
	}

	public bool Add(string key, uint value)
	{
		return false;
	}

	public bool Add(string key, long value)
	{
		return false;
	}

	public bool Add(string key, ulong value)
	{
		return false;
	}

	public bool Add(string key, float value)
	{
		return false;
	}

	public bool Add(string key, double value)
	{
		return false;
	}

	public bool Add(string key, decimal value)
	{
		return false;
	}

	public bool Add(IDictionary<string, object> eventData)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public void InternalCreate(string name)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	internal void InternalDestroy()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddString(string key, string value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddBool(string key, bool value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddChar(string key, char value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddByte(string key, byte value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddSByte(string key, sbyte value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddInt16(string key, short value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddUInt16(string key, ushort value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddInt32(string key, int value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddUInt32(string key, uint value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddInt64(string key, long value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddUInt64(string key, ulong value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private bool AddDouble(string key, double value)
	{
		return false;
	}
}
