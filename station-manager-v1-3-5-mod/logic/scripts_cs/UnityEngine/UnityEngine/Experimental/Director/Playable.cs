using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Director;

[RequiredByNativeCode]
public class Playable
{
	public PlayableHandle handle;

	public static implicit operator PlayableHandle(Playable b)
	{
		return default;
	}

	public bool IsValid()
	{
		return false;
	}
}
