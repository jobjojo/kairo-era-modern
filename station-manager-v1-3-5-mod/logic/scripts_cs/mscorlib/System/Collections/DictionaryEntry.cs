using System.Runtime.InteropServices;

namespace System.Collections;

[Serializable]
[StructLayout((LayoutKind)0, Size = 8)]
public struct DictionaryEntry(object key, object value)
{
	private object _key = null;

	private object _value = null;

	public object Key => null;

	public object Value => null;
}
