using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;

namespace System;

[Serializable]
[TypeConverter]
public class Uri : ISerializable
{
	[StructLayout((LayoutKind)0, Size = 12)]
	private struct UriScheme(string s, string d, int p)
	{
		public string scheme = null;

		public string delimiter = null;

		public int defaultPort = 0;
	}

	private bool isUnixFilePath;

	private string source;

	private string scheme;

	private string host;

	private int port;

	private string path;

	private string query;

	private string fragment;

	private string userinfo;

	private bool isUnc;

	private bool isOpaquePart;

	private bool isAbsoluteUri;

	private bool userEscaped;

	private string cachedAbsoluteUri;

	private string cachedToString;

	private int cachedHashCode;

	private static readonly string hexUpperChars;

	public static readonly string SchemeDelimiter;

	public static readonly string UriSchemeFile;

	public static readonly string UriSchemeFtp;

	public static readonly string UriSchemeGopher;

	public static readonly string UriSchemeHttp;

	public static readonly string UriSchemeHttps;

	public static readonly string UriSchemeMailto;

	public static readonly string UriSchemeNews;

	public static readonly string UriSchemeNntp;

	public static readonly string UriSchemeNetPipe;

	public static readonly string UriSchemeNetTcp;

	private static UriScheme[] schemes;

	[NonSerialized]
	private UriParser parser;

	public string AbsoluteUri => null;

	public string Authority => null;

	public string Host => null;

	public bool IsFile => false;

	public bool IsLoopback => false;

	public bool IsUnc => false;

	public string Scheme => null;

	public bool IsAbsoluteUri => false;

	public string OriginalString => null;

	private UriParser Parser => null;

	public Uri(string uriString)
	{
	}

	protected Uri(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public Uri(string uriString, UriKind uriKind)
	{
	}

	public Uri(Uri baseUri, Uri relativeUri)
	{
	}

	[Obsolete]
	public Uri(string uriString, bool dontEscape)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	private void Merge(Uri baseUri, string relativeUri)
	{
	}

	public static UriHostNameType CheckHostName(string name)
	{
		return UriHostNameType.Unknown;
	}

	internal static bool IsIPv4Address(string name)
	{
		return false;
	}

	internal static bool IsDomainAddress(string name)
	{
		return false;
	}

	public static bool CheckSchemeName(string schemeName)
	{
		return false;
	}

	private static bool IsAlpha(char c)
	{
		return false;
	}

	public override bool Equals(object comparant)
	{
		return false;
	}

	private bool InternalEquals(Uri uri)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public string GetLeftPart(UriPartial part)
	{
		return null;
	}

	public static int FromHex(char digit)
	{
		return 0;
	}

	public static string HexEscape(char character)
	{
		return null;
	}

	public static bool IsHexDigit(char digit)
	{
		return false;
	}

	public static bool IsHexEncoding(string pattern, int index)
	{
		return false;
	}

	private void AppendQueryAndFragment(ref string result)
	{
	}

	public override string ToString()
	{
		return null;
	}

	[Obsolete]
	protected static string EscapeString(string str)
	{
		return null;
	}

	internal static string EscapeString(string str, bool escapeReserved, bool escapeHex, bool escapeBrackets)
	{
		return null;
	}

	private void ParseUri(UriKind kind)
	{
	}

	[Obsolete]
	protected virtual string Unescape(string str)
	{
		return null;
	}

	internal static string Unescape(string str, bool excludeSpecial)
	{
		return null;
	}

	private void ParseAsWindowsUNC(string uriString)
	{
	}

	private string ParseAsWindowsAbsoluteFilePath(string uriString)
	{
		return null;
	}

	private void ParseAsUnixAbsoluteFilePath(string uriString)
	{
	}

	private void Parse(UriKind kind, string uriString)
	{
	}

	private string ParseNoExceptions(UriKind kind, string uriString)
	{
		return null;
	}

	private static bool CompactEscaped(string scheme)
	{
		return false;
	}

	private static string Reduce(string path, bool compact_escaped)
	{
		return null;
	}

	private static char HexUnescapeMultiByte(string pattern, ref int index, out char surrogate)
	{
		surrogate = default;
		return '\0';
	}

	internal static string GetSchemeDelimiter(string scheme)
	{
		return null;
	}

	internal static int GetDefaultPort(string scheme)
	{
		return 0;
	}

	private string GetOpaqueWiseSchemeDelimiter()
	{
		return null;
	}

	private static bool IsPredefinedScheme(string scheme)
	{
		return false;
	}

	private static bool NeedToEscapeDataChar(char b)
	{
		return false;
	}

	public static string EscapeDataString(string stringToEscape)
	{
		return null;
	}

	public static string UnescapeDataString(string stringToUnescape)
	{
		return null;
	}

	private static int GetInt(byte b)
	{
		return 0;
	}

	private static int GetChar(string str, int offset, int length)
	{
		return 0;
	}

	private static char[] GetChars(MemoryStream b, Encoding e)
	{
		return null;
	}

	private void EnsureAbsoluteUri()
	{
	}

	public static bool operator ==(Uri u1, Uri u2)
	{
		return false;
	}
}
