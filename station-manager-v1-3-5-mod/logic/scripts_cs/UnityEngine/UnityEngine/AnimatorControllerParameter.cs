using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public sealed class AnimatorControllerParameter
{
	internal string m_Name;

	internal AnimatorControllerParameterType m_Type;

	internal float m_DefaultFloat;

	internal int m_DefaultInt;

	internal bool m_DefaultBool;

	public string name => null;

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
