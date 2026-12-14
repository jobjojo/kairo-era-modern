using System.Collections;
using System.Runtime.Serialization;

namespace System.Text.RegularExpressions;

[Serializable]
public class Regex : ISerializable
{
	private class Adapter
	{
		private MatchEvaluator ev;

		public Adapter(MatchEvaluator ev)
		{
		}

		public void Evaluate(Match m, StringBuilder sb)
		{
		}
	}

	private static FactoryCache cache;

	private IMachineFactory machineFactory;

	private IDictionary mapping;

	private int group_count;

	private int gap;

	private string[] group_names;

	private int[] group_numbers;

	protected internal string pattern;

	protected internal RegexOptions roptions;

	public RegexOptions Options => RegexOptions.None;

	public bool RightToLeft => false;

	internal int GroupCount => 0;

	internal int Gap => 0;

	private int[] GroupNumbers => null;

	protected Regex()
	{
	}

	public Regex(string pattern)
	{
	}

	public Regex(string pattern, RegexOptions options)
	{
	}

	protected Regex(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public static bool IsMatch(string input, string pattern)
	{
		return false;
	}

	public static bool IsMatch(string input, string pattern, RegexOptions options)
	{
		return false;
	}

	public static Match Match(string input, string pattern)
	{
		return null;
	}

	public static Match Match(string input, string pattern, RegexOptions options)
	{
		return null;
	}

	public static MatchCollection Matches(string input, string pattern)
	{
		return null;
	}

	public static MatchCollection Matches(string input, string pattern, RegexOptions options)
	{
		return null;
	}

	public static string Replace(string input, string pattern, MatchEvaluator evaluator)
	{
		return null;
	}

	public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options)
	{
		return null;
	}

	public static string Replace(string input, string pattern, string replacement)
	{
		return null;
	}

	public static string Replace(string input, string pattern, string replacement, RegexOptions options)
	{
		return null;
	}

	private static void validate_options(RegexOptions options)
	{
	}

	private void Init()
	{
	}

	private void InitNewRegex()
	{
	}

	private static IMachineFactory CreateMachineFactory(string pattern, RegexOptions options)
	{
		return null;
	}

	public int GroupNumberFromName(string name)
	{
		return 0;
	}

	internal int GetGroupIndex(int number)
	{
		return 0;
	}

	private int default_startat(string input)
	{
		return 0;
	}

	public bool IsMatch(string input)
	{
		return false;
	}

	public bool IsMatch(string input, int startat)
	{
		return false;
	}

	public Match Match(string input)
	{
		return null;
	}

	public Match Match(string input, int startat)
	{
		return null;
	}

	public MatchCollection Matches(string input)
	{
		return null;
	}

	public MatchCollection Matches(string input, int startat)
	{
		return null;
	}

	public string Replace(string input, MatchEvaluator evaluator)
	{
		return null;
	}

	public string Replace(string input, MatchEvaluator evaluator, int count, int startat)
	{
		return null;
	}

	public string Replace(string input, string replacement)
	{
		return null;
	}

	public string Replace(string input, string replacement, int count, int startat)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	private IMachine CreateMachine()
	{
		return null;
	}

	private static string[] GetGroupNamesArray(int groupCount, IDictionary mapping)
	{
		return null;
	}
}
