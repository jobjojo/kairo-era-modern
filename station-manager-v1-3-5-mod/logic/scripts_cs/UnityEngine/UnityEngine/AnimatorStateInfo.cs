using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 36)]
[RequiredByNativeCode]
public struct AnimatorStateInfo
{
	private int m_Name;

	private int m_Path;

	private int m_FullPath;

	private float m_NormalizedTime;

	private float m_Length;

	private float m_Speed;

	private float m_SpeedMultiplier;

	private int m_Tag;

	private int m_Loop;

	public int fullPathHash => 0;

	[Obsolete]
	public int nameHash => 0;

	public int shortNameHash => 0;

	public float normalizedTime => 0f;

	public float length => 0f;

	public float speed => 0f;

	public float speedMultiplier => 0f;

	public int tagHash => 0;

	public bool loop => false;

	public bool IsName(string name)
	{
		return false;
	}

	public bool IsTag(string tag)
	{
		return false;
	}
}
