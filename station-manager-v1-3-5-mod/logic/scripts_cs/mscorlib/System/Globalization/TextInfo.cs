using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Globalization;

[Serializable]
[MonoTODO]
public class TextInfo : ICloneable, IDeserializationCallback
{
	[StructLayout((LayoutKind)0, Size = 20)]
	private struct Data
	{
		public int ansi;

		public int ebcdic;

		public int mac;

		public int oem;

		public byte list_sep;
	}

	private string m_listSeparator;

	private bool m_isReadOnly;

	private string customCultureName;

	[NonSerialized]
	private int m_nDataItem;

	private bool m_useUserOverride;

	private int m_win32LangID;

	[NonSerialized]
	private readonly CultureInfo ci;

	[NonSerialized]
	private readonly bool handleDotI;

	[NonSerialized]
	private readonly Data data;

	public virtual string ListSeparator => null;

	public string CultureName => null;

	internal unsafe TextInfo(CultureInfo ci, int lcid, void* data, bool read_only)
	{
	}

	private TextInfo(TextInfo textInfo)
	{
	}

	[MonoTODO]
	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	public override bool Equals(object obj)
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

	public virtual char ToLower(char c)
	{
		return '\0';
	}

	public virtual char ToUpper(char c)
	{
		return '\0';
	}

	public virtual string ToLower(string str)
	{
		return null;
	}

	public virtual string ToUpper(string str)
	{
		return null;
	}

	public virtual object Clone()
	{
		return null;
	}
}
