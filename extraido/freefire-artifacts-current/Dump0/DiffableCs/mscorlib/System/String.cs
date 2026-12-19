// Dll : mscorlib.dll
// Namespace: System
[DefaultMember("Chars")]
[Serializable]
public sealed class String : IComparable, IEnumerable, IEnumerable<char>, IComparable<string>, IEquatable<string>, IConvertible, ICloneable // TypeDefIndex: 39916
{

	// Fields
	private const int StackallocIntBufferSizeLimit = 128;
	private const int PROBABILISTICMAP_BLOCK_INDEX_MASK = 7;
	private const int PROBABILISTICMAP_BLOCK_INDEX_SHIFT = 3;
	private const int PROBABILISTICMAP_SIZE = 8;
	private int _stringLength; // 0x10
	private char _firstChar; // 0x14
	public static readonly string Empty; // 0x0

	// Properties
	public int Length { get; }
	public char Chars { get; }

	// Methods

	// RVA: 0x89A303C Offset: 0x89A303C VA: 0x89A303C
	private static bool EqualsHelper(string strA, string strB) { }

	// RVA: 0x89A3074 Offset: 0x89A3074 VA: 0x89A3074
	private static int CompareOrdinalHelper(string strA, int indexA, int countA, string strB, int indexB, int countB) { }

	// RVA: 0x89A30B0 Offset: 0x89A30B0 VA: 0x89A30B0
	private static int CompareOrdinalHelper(string strA, string strB) { }

	// RVA: 0x89A3288 Offset: 0x89A3288 VA: 0x89A3288
	public static int Compare(string strA, string strB) { }

	// RVA: 0x89A35F0 Offset: 0x89A35F0 VA: 0x89A35F0
	public static int Compare(string strA, string strB, bool ignoreCase) { }

	// RVA: 0x89A3290 Offset: 0x89A3290 VA: 0x89A3290
	public static int Compare(string strA, string strB, StringComparison comparisonType) { }

	// RVA: 0x89A3610 Offset: 0x89A3610 VA: 0x89A3610
	public static int Compare(string strA, int indexA, string strB, int indexB, int length, bool ignoreCase) { }

	// RVA: 0x89A3784 Offset: 0x89A3784 VA: 0x89A3784
	public static int Compare(string strA, int indexA, string strB, int indexB, int length, StringComparison comparisonType) { }

	// RVA: 0x89A3C48 Offset: 0x89A3C48 VA: 0x89A3C48
	public static int CompareOrdinal(string strA, string strB) { }

	// RVA: 0x89A3C8C Offset: 0x89A3C8C VA: 0x89A3C8C
	internal static int CompareOrdinal(ReadOnlySpan<char> strA, ReadOnlySpan<char> strB) { }

	// RVA: 0x89A3D34 Offset: 0x89A3D34 VA: 0x89A3D34
	public static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length) { }

	// RVA: 0x89A3F40 Offset: 0x89A3F40 VA: 0x89A3F40 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x89A4010 Offset: 0x89A4010 VA: 0x89A4010 Slot: 7
	public int CompareTo(string strB) { }

	// RVA: 0x89A4018 Offset: 0x89A4018 VA: 0x89A4018
	public bool EndsWith(string value) { }

	// RVA: 0x89A4020 Offset: 0x89A4020 VA: 0x89A4020
	public bool EndsWith(string value, StringComparison comparisonType) { }

	// RVA: 0x89A4394 Offset: 0x89A4394 VA: 0x89A4394
	public bool EndsWith(char value) { }

	// RVA: 0x89A43F8 Offset: 0x89A43F8 VA: 0x89A43F8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x89A44AC Offset: 0x89A44AC VA: 0x89A44AC Slot: 8
	public bool Equals(string value) { }

	// RVA: 0x89A44EC Offset: 0x89A44EC VA: 0x89A44EC
	public bool Equals(string value, StringComparison comparisonType) { }

	// RVA: 0x89A4820 Offset: 0x89A4820 VA: 0x89A4820
	public static bool Equals(string a, string b) { }

	// RVA: 0x89A486C Offset: 0x89A486C VA: 0x89A486C
	public static bool Equals(string a, string b, StringComparison comparisonType) { }

	// RVA: 0x89A4BA0 Offset: 0x89A4BA0 VA: 0x89A4BA0
	public static bool op_Equality(string a, string b) { }

	// RVA: 0x89A4BEC Offset: 0x89A4BEC VA: 0x89A4BEC
	public static bool op_Inequality(string a, string b) { }

	// RVA: 0x89A4C4C Offset: 0x89A4C4C VA: 0x89A4C4C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89A4C9C Offset: 0x89A4C9C VA: 0x89A4C9C
	internal int GetLegacyNonRandomizedHashCode() { }

	// RVA: 0x89A4CEC Offset: 0x89A4CEC VA: 0x89A4CEC
	public bool StartsWith(string value) { }

	// RVA: 0x89A4D4C Offset: 0x89A4D4C VA: 0x89A4D4C
	public bool StartsWith(string value, StringComparison comparisonType) { }

	// RVA: 0x89A50C4 Offset: 0x89A50C4 VA: 0x89A50C4
	public bool StartsWith(string value, bool ignoreCase, CultureInfo culture) { }

	// RVA: 0x89A35F4 Offset: 0x89A35F4 VA: 0x89A35F4
	internal static void CheckStringComparison(StringComparison comparisonType) { }

	// RVA: 0x89A51FC Offset: 0x89A51FC VA: 0x89A51FC
	private static void FillStringChecked(string dest, int destPos, string src) { }

	// RVA: 0x89A528C Offset: 0x89A528C VA: 0x89A528C
	public static string Concat(object arg0, object arg1) { }

	// RVA: 0x89A541C Offset: 0x89A541C VA: 0x89A541C
	public static string Concat(object arg0, object arg1, object arg2) { }

	// RVA: 0x89A5798 Offset: 0x89A5798 VA: 0x89A5798
	public static string Concat(object[] args) { }

	// RVA: 0x899503C Offset: 0x899503C VA: 0x899503C
	public static string Concat(string str0, string str1) { }

	// RVA: 0x89A5530 Offset: 0x89A5530 VA: 0x89A5530
	public static string Concat(string str0, string str1, string str2) { }

	// RVA: 0x89A5A20 Offset: 0x89A5A20 VA: 0x89A5A20
	public static string Concat(string str0, string str1, string str2, string str3) { }

	// RVA: 0x89A5B0C Offset: 0x89A5B0C VA: 0x89A5B0C
	public static string Concat(string[] values) { }

	// RVA: 0x89939FC Offset: 0x89939FC VA: 0x89939FC
	public static string Format(string format, object arg0) { }

	// RVA: 0x89A5E20 Offset: 0x89A5E20 VA: 0x89A5E20
	public static string Format(string format, object arg0, object arg1) { }

	// RVA: 0x89A5E70 Offset: 0x89A5E70 VA: 0x89A5E70
	public static string Format(string format, object arg0, object arg1, object arg2) { }

	// RVA: 0x89A5EC0 Offset: 0x89A5EC0 VA: 0x89A5EC0
	public static string Format(string format, object[] args) { }

	// RVA: 0x89A5F6C Offset: 0x89A5F6C VA: 0x89A5F6C
	public static string Format(IFormatProvider provider, string format, object arg0) { }

	// RVA: 0x89A5FC4 Offset: 0x89A5FC4 VA: 0x89A5FC4
	public static string Format(IFormatProvider provider, string format, object arg0, object arg1) { }

	// RVA: 0x89927E4 Offset: 0x89927E4 VA: 0x89927E4
	public static string Format(IFormatProvider provider, string format, object arg0, object arg1, object arg2) { }

	// RVA: 0x89A6020 Offset: 0x89A6020 VA: 0x89A6020
	public static string Format(IFormatProvider provider, string format, object[] args) { }

	// RVA: 0x89A5D20 Offset: 0x89A5D20 VA: 0x89A5D20
	private static string FormatHelper(IFormatProvider provider, string format, ParamsArray args) { }

	// RVA: 0x89A60D4 Offset: 0x89A60D4 VA: 0x89A60D4
	public string Insert(int startIndex, string value) { }

	// RVA: 0x89A6230 Offset: 0x89A6230 VA: 0x89A6230
	public static string Join(string separator, string[] value) { }

	// RVA: -1 Offset: -1
	public static string Join<T>(string separator, IEnumerable<T> values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B2334 Offset: 0x79B2334 VA: 0x79B2334
	|-String.Join<object>
	|
	|-RVA: 0x79B23D4 Offset: 0x79B23D4 VA: 0x79B23D4
	|-String.Join<uint>
	|
	|-RVA: 0x79B2474 Offset: 0x79B2474 VA: 0x79B2474
	|-String.Join<ulong>
	|
	|-RVA: 0x79B2514 Offset: 0x79B2514 VA: 0x79B2514
	|-String.Join<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x89A6388 Offset: 0x89A6388 VA: 0x89A6388
	public static string Join(string separator, IEnumerable<string> values) { }

	// RVA: 0x89A62FC Offset: 0x89A62FC VA: 0x89A62FC
	public static string Join(string separator, string[] value, int startIndex, int count) { }

	// RVA: -1 Offset: -1
	private static string JoinCore<T>(char* separator, int separatorLength, IEnumerable<T> values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B25EC Offset: 0x79B25EC VA: 0x79B25EC
	|-String.JoinCore<object>
	|
	|-RVA: 0x79B2C20 Offset: 0x79B2C20 VA: 0x79B2C20
	|-String.JoinCore<uint>
	|
	|-RVA: 0x79B3254 Offset: 0x79B3254 VA: 0x79B3254
	|-String.JoinCore<ulong>
	|
	|-RVA: 0x79B3884 Offset: 0x79B3884 VA: 0x79B3884
	|-String.JoinCore<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x89A68E0 Offset: 0x89A68E0 VA: 0x89A68E0
	private static string JoinCore(char* separator, int separatorLength, string[] value, int startIndex, int count) { }

	// RVA: 0x89A6EA8 Offset: 0x89A6EA8 VA: 0x89A6EA8
	public string PadLeft(int totalWidth, char paddingChar) { }

	// RVA: 0x89A6FCC Offset: 0x89A6FCC VA: 0x89A6FCC
	public string PadRight(int totalWidth, char paddingChar) { }

	// RVA: 0x89A70EC Offset: 0x89A70EC VA: 0x89A70EC
	public string Remove(int startIndex, int count) { }

	// RVA: 0x89A729C Offset: 0x89A729C VA: 0x89A729C
	public string Remove(int startIndex) { }

	// RVA: 0x89A7534 Offset: 0x89A7534 VA: 0x89A7534
	public string Replace(char oldChar, char newChar) { }

	// RVA: 0x89A762C Offset: 0x89A762C VA: 0x89A762C
	public string Replace(string oldValue, string newValue) { }

	// RVA: 0x89A791C Offset: 0x89A791C VA: 0x89A791C
	private string ReplaceHelper(int oldValueLength, string newValue, ReadOnlySpan<int> indices) { }

	// RVA: 0x89A7D14 Offset: 0x89A7D14 VA: 0x89A7D14
	public string[] Split(char separator, StringSplitOptions options = 0) { }

	// RVA: 0x89A80D8 Offset: 0x89A80D8 VA: 0x89A80D8
	public string[] Split(char[] separator) { }

	// RVA: 0x89A8150 Offset: 0x89A8150 VA: 0x89A8150
	public string[] Split(char[] separator, int count) { }

	// RVA: 0x89A81D4 Offset: 0x89A81D4 VA: 0x89A81D4
	public string[] Split(char[] separator, StringSplitOptions options) { }

	// RVA: 0x89A8258 Offset: 0x89A8258 VA: 0x89A8258
	public string[] Split(char[] separator, int count, StringSplitOptions options) { }

	// RVA: 0x89A7D84 Offset: 0x89A7D84 VA: 0x89A7D84
	private string[] SplitInternal(ReadOnlySpan<char> separators, int count, StringSplitOptions options) { }

	// RVA: 0x89A8CB4 Offset: 0x89A8CB4 VA: 0x89A8CB4
	public string[] Split(string[] separator, StringSplitOptions options) { }

	// RVA: 0x89A8CC8 Offset: 0x89A8CC8 VA: 0x89A8CC8
	private string[] SplitInternal(string separator, string[] separators, int count, StringSplitOptions options) { }

	// RVA: 0x89A915C Offset: 0x89A915C VA: 0x89A915C
	private string[] SplitInternal(string separator, int count, StringSplitOptions options) { }

	// RVA: 0x89A8694 Offset: 0x89A8694 VA: 0x89A8694
	private string[] SplitKeepEmptyEntries(ReadOnlySpan<int> sepList, ReadOnlySpan<int> lengthList, int defaultLength, int count) { }

	// RVA: 0x89A8898 Offset: 0x89A8898 VA: 0x89A8898
	private string[] SplitOmitEmptyEntries(ReadOnlySpan<int> sepList, ReadOnlySpan<int> lengthList, int defaultLength, int count) { }

	// RVA: 0x89A82E0 Offset: 0x89A82E0 VA: 0x89A82E0
	private void MakeSeparatorList(ReadOnlySpan<char> separators, ref ValueListBuilder<int> sepListBuilder) { }

	// RVA: 0x89A95A0 Offset: 0x89A95A0 VA: 0x89A95A0
	private void MakeSeparatorList(string separator, ref ValueListBuilder<int> sepListBuilder) { }

	// RVA: 0x89A9370 Offset: 0x89A9370 VA: 0x89A9370
	private void MakeSeparatorList(string[] separators, ref ValueListBuilder<int> sepListBuilder, ref ValueListBuilder<int> lengthListBuilder) { }

	// RVA: 0x89A9818 Offset: 0x89A9818 VA: 0x89A9818
	public string Substring(int startIndex) { }

	// RVA: 0x89A7358 Offset: 0x89A7358 VA: 0x89A7358
	public string Substring(int startIndex, int length) { }

	// RVA: 0x89A991C Offset: 0x89A991C VA: 0x89A991C
	private string InternalSubString(int startIndex, int length) { }

	// RVA: 0x89A9978 Offset: 0x89A9978 VA: 0x89A9978
	public string ToLower() { }

	// RVA: 0x89A9A44 Offset: 0x89A9A44 VA: 0x89A9A44
	public string ToLower(CultureInfo culture) { }

	// RVA: 0x89A9AF0 Offset: 0x89A9AF0 VA: 0x89A9AF0
	public string ToLowerInvariant() { }

	// RVA: 0x89A9BBC Offset: 0x89A9BBC VA: 0x89A9BBC
	public string ToUpper() { }

	// RVA: 0x89A9C88 Offset: 0x89A9C88 VA: 0x89A9C88
	public string ToUpper(CultureInfo culture) { }

	// RVA: 0x89A9D34 Offset: 0x89A9D34 VA: 0x89A9D34
	public string ToUpperInvariant() { }

	// RVA: 0x89A9E00 Offset: 0x89A9E00 VA: 0x89A9E00
	public string Trim() { }

	// RVA: 0x89AA010 Offset: 0x89AA010 VA: 0x89AA010
	public string Trim(char trimChar) { }

	// RVA: 0x89AA29C Offset: 0x89AA29C VA: 0x89AA29C
	public string Trim(char[] trimChars) { }

	// RVA: 0x89AA2CC Offset: 0x89AA2CC VA: 0x89AA2CC
	public string TrimStart() { }

	// RVA: 0x89AA2D4 Offset: 0x89AA2D4 VA: 0x89AA2D4
	public string TrimStart(char trimChar) { }

	// RVA: 0x89AA300 Offset: 0x89AA300 VA: 0x89AA300
	public string TrimStart(char[] trimChars) { }

	// RVA: 0x89AA330 Offset: 0x89AA330 VA: 0x89AA330
	public string TrimEnd() { }

	// RVA: 0x89AA338 Offset: 0x89AA338 VA: 0x89AA338
	public string TrimEnd(char trimChar) { }

	// RVA: 0x89AA364 Offset: 0x89AA364 VA: 0x89AA364
	public string TrimEnd(char[] trimChars) { }

	// RVA: 0x89A9E08 Offset: 0x89A9E08 VA: 0x89A9E08
	private string TrimWhiteSpaceHelper(string.TrimType trimType) { }

	// RVA: 0x89AA03C Offset: 0x89AA03C VA: 0x89AA03C
	private string TrimHelper(char* trimChars, int trimCharsLength, string.TrimType trimType) { }

	// RVA: 0x89AA394 Offset: 0x89AA394 VA: 0x89AA394
	private string CreateTrimmedString(int start, int end) { }

	// RVA: 0x89AA454 Offset: 0x89AA454 VA: 0x89AA454
	public bool Contains(string value) { }

	// RVA: 0x89AA48C Offset: 0x89AA48C VA: 0x89AA48C
	public bool Contains(char value) { }

	// RVA: 0x89AA4B4 Offset: 0x89AA4B4 VA: 0x89AA4B4
	public int IndexOf(char value) { }

	// RVA: 0x89AA4C4 Offset: 0x89AA4C4 VA: 0x89AA4C4
	public int IndexOf(char value, int startIndex) { }

	// RVA: 0x89AA4D0 Offset: 0x89AA4D0 VA: 0x89AA4D0
	public int IndexOf(char value, int startIndex, int count) { }

	// RVA: 0x89AA5AC Offset: 0x89AA5AC VA: 0x89AA5AC
	public int IndexOfAny(char[] anyOf) { }

	// RVA: 0x89AA800 Offset: 0x89AA800 VA: 0x89AA800
	public int IndexOfAny(char[] anyOf, int startIndex) { }

	// RVA: 0x89AA5B8 Offset: 0x89AA5B8 VA: 0x89AA5B8
	public int IndexOfAny(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x89AA80C Offset: 0x89AA80C VA: 0x89AA80C
	private int IndexOfAny(char value1, char value2, int startIndex, int count) { }

	// RVA: 0x89AA898 Offset: 0x89AA898 VA: 0x89AA898
	private int IndexOfAny(char value1, char value2, char value3, int startIndex, int count) { }

	// RVA: 0x89AA8E4 Offset: 0x89AA8E4 VA: 0x89AA8E4
	private int IndexOfCharArray(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x89A9824 Offset: 0x89A9824 VA: 0x89A9824
	private static void InitializeProbabilisticMap(uint* charMap, ReadOnlySpan<char> anyOf) { }

	// RVA: 0x89AAB74 Offset: 0x89AAB74 VA: 0x89AAB74
	private static bool ArrayContains(char searchChar, char[] anyOf) { }

	// RVA: 0x89A9904 Offset: 0x89A9904 VA: 0x89A9904
	private static bool IsCharBitSet(uint* charMap, byte value) { }

	// RVA: 0x89AABE8 Offset: 0x89AABE8 VA: 0x89AABE8
	private static void SetCharBit(uint* charMap, byte value) { }

	// RVA: 0x89AAC08 Offset: 0x89AAC08 VA: 0x89AAC08
	public int IndexOf(string value) { }

	// RVA: 0x89AAC18 Offset: 0x89AAC18 VA: 0x89AAC18
	public int IndexOf(string value, int startIndex) { }

	// RVA: 0x89AAC38 Offset: 0x89AAC38 VA: 0x89AAC38
	public int IndexOf(string value, int startIndex, int count) { }

	// RVA: 0x89AA47C Offset: 0x89AA47C VA: 0x89AA47C
	public int IndexOf(string value, StringComparison comparisonType) { }

	// RVA: 0x89AAC28 Offset: 0x89AAC28 VA: 0x89AAC28
	public int IndexOf(string value, int startIndex, StringComparison comparisonType) { }

	// RVA: 0x89AACFC Offset: 0x89AACFC VA: 0x89AACFC
	public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	// RVA: 0x89AB0FC Offset: 0x89AB0FC VA: 0x89AB0FC
	public int LastIndexOf(char value) { }

	// RVA: 0x89AB10C Offset: 0x89AB10C VA: 0x89AB10C
	public int LastIndexOf(char value, int startIndex) { }

	// RVA: 0x89AB114 Offset: 0x89AB114 VA: 0x89AB114
	public int LastIndexOf(char value, int startIndex, int count) { }

	// RVA: 0x89AB204 Offset: 0x89AB204 VA: 0x89AB204
	public int LastIndexOfAny(char[] anyOf) { }

	// RVA: 0x89AB358 Offset: 0x89AB358 VA: 0x89AB358
	public int LastIndexOfAny(char[] anyOf, int startIndex) { }

	// RVA: 0x89AB210 Offset: 0x89AB210 VA: 0x89AB210
	public int LastIndexOfAny(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x89AB360 Offset: 0x89AB360 VA: 0x89AB360
	private int LastIndexOfCharArray(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x89AB5F0 Offset: 0x89AB5F0 VA: 0x89AB5F0
	public int LastIndexOf(string value) { }

	// RVA: 0x89ABA5C Offset: 0x89ABA5C VA: 0x89ABA5C
	public int LastIndexOf(string value, int startIndex) { }

	// RVA: 0x89ABA68 Offset: 0x89ABA68 VA: 0x89ABA68
	public int LastIndexOf(string value, int startIndex, int count) { }

	// RVA: 0x89ABADC Offset: 0x89ABADC VA: 0x89ABADC
	public int LastIndexOf(string value, StringComparison comparisonType) { }

	// RVA: 0x89AB600 Offset: 0x89AB600 VA: 0x89AB600
	public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	// RVA: 0x89ABAEC Offset: 0x89ABAEC VA: 0x89ABAEC
	public void .ctor(char[] value) { }

	// RVA: 0x89ABAF0 Offset: 0x89ABAF0 VA: 0x89ABAF0
	private static string Ctor(char[] value) { }

	// RVA: 0x89ABB8C Offset: 0x89ABB8C VA: 0x89ABB8C
	public void .ctor(char[] value, int startIndex, int length) { }

	// RVA: 0x89ABB90 Offset: 0x89ABB90 VA: 0x89ABB90
	private static string Ctor(char[] value, int startIndex, int length) { }

	[CLSCompliant(false)]
	// RVA: 0x89ABD68 Offset: 0x89ABD68 VA: 0x89ABD68
	public void .ctor(char* value, int startIndex, int length) { }

	// RVA: 0x89ABD6C Offset: 0x89ABD6C VA: 0x89ABD6C
	private static string Ctor(char* ptr, int startIndex, int length) { }

	[CLSCompliant(false)]
	// RVA: 0x89ABF04 Offset: 0x89ABF04 VA: 0x89ABF04
	public void .ctor(sbyte* value, int startIndex, int length) { }

	// RVA: 0x89ABF08 Offset: 0x89ABF08 VA: 0x89ABF08
	private static string Ctor(sbyte* value, int startIndex, int length) { }

	// RVA: 0x89AC0D4 Offset: 0x89AC0D4 VA: 0x89AC0D4
	private static string CreateStringForSByteConstructor(byte* pb, int numBytes) { }

	[CLSCompliant(false)]
	// RVA: 0x89AC160 Offset: 0x89AC160 VA: 0x89AC160
	public void .ctor(sbyte* value, int startIndex, int length, Encoding enc) { }

	// RVA: 0x89AC164 Offset: 0x89AC164 VA: 0x89AC164
	private static string Ctor(sbyte* value, int startIndex, int length, Encoding enc) { }

	// RVA: 0x89AC350 Offset: 0x89AC350 VA: 0x89AC350
	public void .ctor(char c, int count) { }

	// RVA: 0x89AC354 Offset: 0x89AC354 VA: 0x89AC354
	private static string Ctor(char c, int count) { }

	// RVA: 0x89AC488 Offset: 0x89AC488 VA: 0x89AC488
	public void .ctor(ReadOnlySpan<char> value) { }

	// RVA: 0x89AC48C Offset: 0x89AC48C VA: 0x89AC48C
	private static string Ctor(ReadOnlySpan<char> value) { }

	// RVA: -1 Offset: -1
	public static string Create<TState>(int length, TState state, SpanAction<char, TState> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B1C24 Offset: 0x79B1C24 VA: 0x79B1C24
	|-String.Create<ValueTuple<object, int, int>>
	|
	|-RVA: 0x79B1D98 Offset: 0x79B1D98 VA: 0x79B1D98
	|-String.Create<ValueTuple<IntPtr, int, IntPtr, int, bool>>
	|
	|-RVA: 0x79B1F14 Offset: 0x79B1F14 VA: 0x79B1F14
	|-String.Create<ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>>>
	|
	|-RVA: 0x79B20A0 Offset: 0x79B20A0 VA: 0x79B20A0
	|-String.Create<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x89AC55C Offset: 0x89AC55C VA: 0x89AC55C
	public static ReadOnlySpan<char> op_Implicit(string value) { }

	// RVA: 0x89AC5B8 Offset: 0x89AC5B8 VA: 0x89AC5B8 Slot: 26
	public object Clone() { }

	// RVA: 0x89AC5BC Offset: 0x89AC5BC VA: 0x89AC5BC
	public static string Copy(string str) { }

	// RVA: 0x89AC654 Offset: 0x89AC654 VA: 0x89AC654
	public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count) { }

	// RVA: 0x89AC7F8 Offset: 0x89AC7F8 VA: 0x89AC7F8
	public char[] ToCharArray() { }

	[NonVersionable]
	// RVA: 0x89A5A04 Offset: 0x89A5A04 VA: 0x89A5A04
	public static bool IsNullOrEmpty(string value) { }

	// RVA: 0x89AC8A4 Offset: 0x89AC8A4 VA: 0x89AC8A4
	public static bool IsNullOrWhiteSpace(string value) { }

	// RVA: 0x89A306C Offset: 0x89A306C VA: 0x89A306C
	internal ref char GetRawStringData() { }

	// RVA: 0x89AC964 Offset: 0x89AC964 VA: 0x89AC964
	internal static string CreateStringFromEncoding(byte* bytes, int byteLength, Encoding encoding) { }

	// RVA: 0x89ACA5C Offset: 0x89ACA5C VA: 0x89ACA5C
	internal static string CreateFromChar(char c) { }

	// RVA: 0x89A5280 Offset: 0x89A5280 VA: 0x89A5280
	internal static void wstrcpy(char* dmem, char* smem, int charCount) { }

	// RVA: 0x89ACA8C Offset: 0x89ACA8C VA: 0x89ACA8C Slot: 3
	public override string ToString() { }

	// RVA: 0x89ACA90 Offset: 0x89ACA90 VA: 0x89ACA90 Slot: 24
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x89ACA94 Offset: 0x89ACA94 VA: 0x89ACA94
	public CharEnumerator GetEnumerator() { }

	// RVA: 0x89ACAFC Offset: 0x89ACAFC VA: 0x89ACAFC Slot: 6
	private IEnumerator<char> System.Collections.Generic.IEnumerable<System.Char>.GetEnumerator() { }

	// RVA: 0x89ACB64 Offset: 0x89ACB64 VA: 0x89ACB64 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x89ACBCC Offset: 0x89ACBCC VA: 0x89ACBCC
	internal static int wcslen(char* ptr) { }

	// RVA: 0x89ACCD8 Offset: 0x89ACCD8 VA: 0x89ACCD8 Slot: 9
	public TypeCode GetTypeCode() { }

	// RVA: 0x89ACCE0 Offset: 0x89ACCE0 VA: 0x89ACCE0 Slot: 10
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x89ACD4C Offset: 0x89ACD4C VA: 0x89ACD4C Slot: 11
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x89ACDB8 Offset: 0x89ACDB8 VA: 0x89ACDB8 Slot: 12
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x89ACE24 Offset: 0x89ACE24 VA: 0x89ACE24 Slot: 13
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x89ACE90 Offset: 0x89ACE90 VA: 0x89ACE90 Slot: 14
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x89ACEFC Offset: 0x89ACEFC VA: 0x89ACEFC Slot: 15
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x89ACF68 Offset: 0x89ACF68 VA: 0x89ACF68 Slot: 16
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x89ACFD4 Offset: 0x89ACFD4 VA: 0x89ACFD4 Slot: 17
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x89AD040 Offset: 0x89AD040 VA: 0x89AD040 Slot: 18
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x89AD0AC Offset: 0x89AD0AC VA: 0x89AD0AC Slot: 19
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x89AD118 Offset: 0x89AD118 VA: 0x89AD118 Slot: 20
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x89AD184 Offset: 0x89AD184 VA: 0x89AD184 Slot: 21
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x89AD1F0 Offset: 0x89AD1F0 VA: 0x89AD1F0 Slot: 22
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x89AD25C Offset: 0x89AD25C VA: 0x89AD25C Slot: 23
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x89AD2C8 Offset: 0x89AD2C8 VA: 0x89AD2C8 Slot: 25
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x89AD344 Offset: 0x89AD344 VA: 0x89AD344
	public string Normalize() { }

	// RVA: 0x89AD3AC Offset: 0x89AD3AC VA: 0x89AD3AC
	public string Normalize(NormalizationForm normalizationForm) { }

	// RVA: 0x89AD418 Offset: 0x89AD418 VA: 0x89AD418
	public int get_Length() { }

	// RVA: 0x89AD420 Offset: 0x89AD420 VA: 0x89AD420
	internal int IndexOfUnchecked(string value, int startIndex, int count) { }

	// RVA: 0x89AD570 Offset: 0x89AD570 VA: 0x89AD570
	internal int IndexOfUncheckedIgnoreCase(string value, int startIndex, int count) { }

	// RVA: 0x89AD7D8 Offset: 0x89AD7D8 VA: 0x89AD7D8
	internal int LastIndexOfUnchecked(string value, int startIndex, int count) { }

	// RVA: 0x89AD924 Offset: 0x89AD924 VA: 0x89AD924
	internal int LastIndexOfUncheckedIgnoreCase(string value, int startIndex, int count) { }

	// RVA: 0x89ADB54 Offset: 0x89ADB54 VA: 0x89ADB54
	internal bool StartsWithOrdinalUnchecked(string value) { }

	// RVA: 0x89A5A00 Offset: 0x89A5A00 VA: 0x89A5A00
	internal static string FastAllocateString(int length) { }

	// RVA: 0x89ADBA8 Offset: 0x89ADBA8 VA: 0x89ADBA8
	private static string InternalIntern(string str) { }

	// RVA: 0x89ADBAC Offset: 0x89ADBAC VA: 0x89ADBAC
	private static void memset(byte* dest, int val, int len) { }

	// RVA: 0x89ADC9C Offset: 0x89ADC9C VA: 0x89ADC9C
	private static void memcpy(byte* dest, byte* src, int size) { }

	// RVA: 0x89ADCA4 Offset: 0x89ADCA4 VA: 0x89ADCA4
	internal static void bzero(byte* dest, int len) { }

	// RVA: 0x89ADD7C Offset: 0x89ADD7C VA: 0x89ADD7C
	internal static void bzero_aligned_1(byte* dest, int len) { }

	// RVA: 0x89ADD84 Offset: 0x89ADD84 VA: 0x89ADD84
	internal static void bzero_aligned_2(byte* dest, int len) { }

	// RVA: 0x89ADD8C Offset: 0x89ADD8C VA: 0x89ADD8C
	internal static void bzero_aligned_4(byte* dest, int len) { }

	// RVA: 0x89ADD94 Offset: 0x89ADD94 VA: 0x89ADD94
	internal static void bzero_aligned_8(byte* dest, int len) { }

	// RVA: 0x89ADD9C Offset: 0x89ADD9C VA: 0x89ADD9C
	internal static void memcpy_aligned_1(byte* dest, byte* src, int size) { }

	// RVA: 0x89ADDA8 Offset: 0x89ADDA8 VA: 0x89ADDA8
	internal static void memcpy_aligned_2(byte* dest, byte* src, int size) { }

	// RVA: 0x89ADDB4 Offset: 0x89ADDB4 VA: 0x89ADDB4
	internal static void memcpy_aligned_4(byte* dest, byte* src, int size) { }

	// RVA: 0x89ADDC0 Offset: 0x89ADDC0 VA: 0x89ADDC0
	internal static void memcpy_aligned_8(byte* dest, byte* src, int size) { }

	// RVA: 0x89AC340 Offset: 0x89AC340 VA: 0x89AC340
	private string CreateString(sbyte* value, int startIndex, int length) { }

	// RVA: 0x89ADDCC Offset: 0x89ADDCC VA: 0x89ADDCC
	private string CreateString(char* value, int startIndex, int length) { }

	// RVA: 0x89ADDDC Offset: 0x89ADDDC VA: 0x89ADDDC
	private string CreateString(char[] val, int startIndex, int length) { }

	// RVA: 0x89ADDEC Offset: 0x89ADDEC VA: 0x89ADDEC
	private string CreateString(char[] val) { }

	// RVA: 0x89ADE88 Offset: 0x89ADE88 VA: 0x89ADE88
	private string CreateString(char c, int count) { }

	// RVA: 0x89ADE94 Offset: 0x89ADE94 VA: 0x89ADE94
	private string CreateString(sbyte* value, int startIndex, int length, Encoding enc) { }

	// RVA: 0x89ADEA8 Offset: 0x89ADEA8 VA: 0x89ADEA8
	private string CreateString(ReadOnlySpan<char> value) { }

	[Intrinsic]
	// RVA: 0x899EFC8 Offset: 0x899EFC8 VA: 0x899EFC8
	public char get_Chars(int index) { }

	// RVA: 0x89ADEB4 Offset: 0x89ADEB4 VA: 0x89ADEB4
	public static string Intern(string str) { }
}

// Dll : mscorlib.dll
// Namespace: 
private enum TrimType // TypeDefIndex: 39914
{

	// Fields
	public int value__; // 0x0
	public const string.TrimType Head = 0;
	public const string.TrimType Tail = 1;
	public const string.TrimType Both = 2;
}

// Dll : mscorlib.dll
// Namespace: 
private struct ProbabilisticMap // TypeDefIndex: 39915
{
}
