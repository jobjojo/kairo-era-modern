using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 24)]
[RequiredByNativeCode]
public struct AnimatorTransitionInfo
{
	private int m_FullPath;

	private int m_UserName;

	private int m_Name;

	private float m_NormalizedTime;

	private bool m_AnyState;

	private int m_TransitionType;

	public int fullPathHash => 0;

	public int nameHash => 0;

	public int userNameHash => 0;

	public float normalizedTime => 0f;

	public bool anyState => false;

	internal bool entry => false;

	internal bool exit => false;

	public bool IsName(string name)
	{
		return false;
	}

	public bool IsUserName(string name)
	{
		return false;
	}
}
