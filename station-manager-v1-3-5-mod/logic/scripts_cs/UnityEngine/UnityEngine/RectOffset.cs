using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
[UsedByNativeCode]
public sealed class RectOffset
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	private readonly object m_SourceStyle;

	public int left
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

	public int right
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

	public int top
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

	public int bottom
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

	public int horizontal
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public int vertical
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public RectOffset()
	{
	}

	internal RectOffset(object sourceStyle, IntPtr source)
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

	~RectOffset()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
