using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 52)]
[RequiredByNativeCode]
public struct HumanBone
{
	private string m_BoneName;

	private string m_HumanName;

	public HumanLimit limit;

	public string boneName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string humanName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
