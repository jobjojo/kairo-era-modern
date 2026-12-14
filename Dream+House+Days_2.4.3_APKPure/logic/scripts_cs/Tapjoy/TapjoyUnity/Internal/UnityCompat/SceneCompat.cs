namespace TapjoyUnity.Internal.UnityCompat;

public struct SceneCompat(object scene, bool valid, int buildIndex, string name, string path)
{
	internal static readonly SceneCompat NONE;

	private readonly int _hashCode = 0;

	private readonly bool _valid = false;

	private readonly int? _buildIndex = null;

	private readonly string _name = null;

	private readonly string _path = null;

	internal int buildIndex => 0;

	internal string name => null;

	internal string path => null;

	public override int GetHashCode()
	{
		return 0;
	}

	internal bool IsValid()
	{
		return false;
	}
}
