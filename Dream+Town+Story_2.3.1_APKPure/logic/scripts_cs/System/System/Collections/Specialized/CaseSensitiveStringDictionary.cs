namespace System.Collections.Specialized;

internal class CaseSensitiveStringDictionary : StringDictionary
{
	public override string this[string key] => null;

	public override void Add(string key, string value)
	{
	}
}
