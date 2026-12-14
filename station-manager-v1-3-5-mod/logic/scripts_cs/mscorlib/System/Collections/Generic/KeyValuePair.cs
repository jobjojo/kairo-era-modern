namespace System.Collections.Generic;

[Serializable]
public struct KeyValuePair<TKey, TValue>(TKey key, TValue value)
{
	private TKey key = default;

	private TValue value = default;

	public TKey Key
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public TValue Value
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public override string ToString()
	{
		return null;
	}
}
