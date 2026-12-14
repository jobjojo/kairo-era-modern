using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.SceneManagement;

[StructLayout((LayoutKind)0, Size = 4)]
public struct Scene
{
	private int m_Handle;

	internal int handle => 0;

	public string name => null;

	public int buildIndex => 0;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static string GetNameInternal(int sceneHandle)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static int GetBuildIndexInternal(int sceneHandle)
	{
		return 0;
	}
}
