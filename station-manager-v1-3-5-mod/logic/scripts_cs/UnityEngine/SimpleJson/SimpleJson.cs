using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace SimpleJson;

internal static class SimpleJson
{
	private static IJsonSerializerStrategy _currentJsonSerializerStrategy;

	private static PocoJsonSerializerStrategy _pocoJsonSerializerStrategy;

	public static IJsonSerializerStrategy CurrentJsonSerializerStrategy => null;

	public static PocoJsonSerializerStrategy PocoJsonSerializerStrategy => null;

	public static object DeserializeObject(string json)
	{
		return null;
	}

	public static bool TryDeserializeObject(string json, out object obj)
	{
		obj = null;
		return false;
	}

	public static string SerializeObject(object json, IJsonSerializerStrategy jsonSerializerStrategy)
	{
		return null;
	}

	public static string SerializeObject(object json)
	{
		return null;
	}

	private static IDictionary<string, object> ParseObject(char[] json, ref int index, ref bool success)
	{
		return null;
	}

	private static JsonArray ParseArray(char[] json, ref int index, ref bool success)
	{
		return null;
	}

	private static object ParseValue(char[] json, ref int index, ref bool success)
	{
		return null;
	}

	private static string ParseString(char[] json, ref int index, ref bool success)
	{
		return null;
	}

	private static string ConvertFromUtf32(int utf32)
	{
		return null;
	}

	private static object ParseNumber(char[] json, ref int index, ref bool success)
	{
		return null;
	}

	private static int GetLastIndexOfNumber(char[] json, int index)
	{
		return 0;
	}

	private static void EatWhitespace(char[] json, ref int index)
	{
	}

	private static int LookAhead(char[] json, int index)
	{
		return 0;
	}

	private static int NextToken(char[] json, ref int index)
	{
		return 0;
	}

	private static bool SerializeValue(IJsonSerializerStrategy jsonSerializerStrategy, object value, StringBuilder builder)
	{
		return false;
	}

	private static bool SerializeObject(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable keys, IEnumerable values, StringBuilder builder)
	{
		return false;
	}

	private static bool SerializeArray(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable anArray, StringBuilder builder)
	{
		return false;
	}

	private static bool SerializeString(string aString, StringBuilder builder)
	{
		return false;
	}

	private static bool SerializeNumber(object number, StringBuilder builder)
	{
		return false;
	}

	private static bool IsNumeric(object value)
	{
		return false;
	}
}
