namespace System.Security.Cryptography;

public sealed class KeySizes
{
	private int _maxSize;

	private int _minSize;

	private int _skipSize;

	public int MaxSize => 0;

	public int MinSize => 0;

	public int SkipSize => 0;

	public KeySizes(int minSize, int maxSize, int skipSize)
	{
	}

	internal bool IsLegal(int keySize)
	{
		return false;
	}

	internal static bool IsLegalKeySize(KeySizes[] legalKeys, int size)
	{
		return false;
	}
}
