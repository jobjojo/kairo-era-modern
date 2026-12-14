namespace System;

[Serializable]
public sealed class Version : IComparable, ICloneable, IComparable<Version>, IEquatable<Version>
{
	private const int UNDEFINED = -1;

	private int _Major;

	private int _Minor;

	private int _Build;

	private int _Revision;

	public int Build => 0;

	public int Major => 0;

	public int Minor => 0;

	public int Revision => 0;

	public Version()
	{
	}

	public Version(string version)
	{
	}

	public Version(int major, int minor)
	{
	}

	public Version(int major, int minor, int build)
	{
	}

	public Version(int major, int minor, int build, int revision)
	{
	}

	private void CheckedSet(int defined, int major, int minor, int build, int revision)
	{
	}

	public object Clone()
	{
		return null;
	}

	public int CompareTo(object version)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public int CompareTo(Version value)
	{
		return 0;
	}

	public bool Equals(Version obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	internal static Version CreateFromString(string info)
	{
		return null;
	}

	public static bool operator ==(Version v1, Version v2)
	{
		return false;
	}

	public static bool operator !=(Version v1, Version v2)
	{
		return false;
	}
}
