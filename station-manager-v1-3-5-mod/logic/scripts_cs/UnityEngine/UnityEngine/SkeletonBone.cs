using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 48)]
[RequiredByNativeCode]
public struct SkeletonBone
{
	public string name;

	internal string parentName;

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 scale;

	[Obsolete]
	public int transformModified
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}
}
