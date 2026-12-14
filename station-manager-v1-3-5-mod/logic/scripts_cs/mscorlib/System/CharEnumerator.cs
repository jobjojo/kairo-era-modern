using System.Collections;
using System.Collections.Generic;

namespace System;

[Serializable]
public sealed class CharEnumerator : IEnumerator, IDisposable, ICloneable, IEnumerator<char>
{
	private string str;

	private int index;

	private int length;

	object IEnumerator.Current => null;

	public char Current => '\0';

	internal CharEnumerator(string s)
	{
	}

	void IDisposable.Dispose()
	{
	}

	public object Clone()
	{
		return null;
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}
