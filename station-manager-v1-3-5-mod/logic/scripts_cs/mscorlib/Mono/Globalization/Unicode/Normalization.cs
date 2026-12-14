using System;
using System.Text;

namespace Mono.Globalization.Unicode;

internal class Normalization
{
	private unsafe static byte* props;

	private unsafe static int* mappedChars;

	private unsafe static short* charMapIndex;

	private unsafe static short* helperIndex;

	private unsafe static ushort* mapIdxToComposite;

	private unsafe static byte* combiningClass;

	private static object forLock;

	public static readonly bool isReady;

	static Normalization()
	{
	}

	private static uint PropValue(int cp)
	{
		return 0u;
	}

	private static int CharMapIdx(int cp)
	{
		return 0;
	}

	private static int GetNormalizedStringLength(int ch)
	{
		return 0;
	}

	private static byte GetCombiningClass(int c)
	{
		return 0;
	}

	private static int GetPrimaryCompositeFromMapIndex(int src)
	{
		return 0;
	}

	private static int GetPrimaryCompositeHelperIndex(int cp)
	{
		return 0;
	}

	private static int GetPrimaryCompositeCharIndex(object chars, int start)
	{
		return 0;
	}

	private static string Compose(string source, int checkType)
	{
		return null;
	}

	private static StringBuilder Combine(string source, int start, int checkType)
	{
		return null;
	}

	private static void Combine(StringBuilder sb, int start, int checkType)
	{
	}

	private static int GetPrimaryCompositeMapIndex(object o, int cur, int bufferPos)
	{
		return 0;
	}

	private static string Decompose(string source, int checkType)
	{
		return null;
	}

	private static void Decompose(string source, ref StringBuilder sb, int checkType)
	{
	}

	private static void ReorderCanonical(string src, ref StringBuilder sb, int start)
	{
	}

	private static void DecomposeChar(ref StringBuilder sb, ref int[] buf, string s, int i, ref int start)
	{
	}

	public static NormalizationCheck QuickCheck(char c, int type)
	{
		return NormalizationCheck.Yes;
	}

	private static bool GetCanonicalHangul(int s, int[] buf, int bufIdx)
	{
		return false;
	}

	public static void GetCanonical(int c, int[] buf, int bufIdx)
	{
	}

	public static bool IsNormalized(string source, int type)
	{
		return false;
	}

	public static string Normalize(string source, int type)
	{
		return null;
	}

	private static void load_normalization_resource(out IntPtr props, out IntPtr mappedChars, out IntPtr charMapIndex, out IntPtr helperIndex, out IntPtr mapIdxToComposite, out IntPtr combiningClass)
	{
		props = default;
		mappedChars = default;
		charMapIndex = default;
		helperIndex = default;
		mapIdxToComposite = default;
		combiningClass = default;
	}
}
