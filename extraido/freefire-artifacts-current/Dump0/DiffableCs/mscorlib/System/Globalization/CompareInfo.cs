// Dll : mscorlib.dll
// Namespace: System.Globalization
[Serializable]
public class CompareInfo : IDeserializationCallback // TypeDefIndex: 41212
{

	// Fields
	private const CompareOptions ValidIndexMaskOffFlags = -32;
	private const CompareOptions ValidCompareMaskOffFlags = 136282112;
	private const CompareOptions ValidHashCodeOfStringMaskOffFlags = -32;
	private const CompareOptions ValidSortkeyCtorMaskOffFlags = 136282112;
	internal static readonly CompareInfo Invariant; // 0x0
	[OptionalField(VersionAdded = 2)]
	private string m_name; // 0x10
	private string _sortName; // 0x18
	[OptionalField(VersionAdded = 3)]
	private SortVersion m_SortVersion; // 0x20
	private int culture; // 0x28
	private ISimpleCollator collator; // 0x30
	private static Dictionary<string, ISimpleCollator> collators; // 0x8
	private static bool managedCollation; // 0x10
	private static bool managedCollationChecked; // 0x11

	// Properties
	public virtual string Name { get; }
	private static bool UseManagedCollation { get; }

	// Methods

	// RVA: 0x8AEA674 Offset: 0x8AEA674 VA: 0x8AEA674
	internal static int InvariantIndexOf(string source, string value, int startIndex, int count, bool ignoreCase) { }

	// RVA: 0x8AEAC94 Offset: 0x8AEAC94 VA: 0x8AEAC94
	internal static int InvariantLastIndexOf(string source, string value, int startIndex, int count, bool ignoreCase) { }

	// RVA: 0x8AEA748 Offset: 0x8AEA748 VA: 0x8AEA748
	private static int InvariantFindString(char* source, int sourceCount, char* value, int valueCount, bool ignoreCase, bool start) { }

	// RVA: 0x8AEAD70 Offset: 0x8AEAD70 VA: 0x8AEAD70
	private static char InvariantToUpper(char c) { }

	// RVA: 0x8AEAD88 Offset: 0x8AEAD88 VA: 0x8AEAD88
	private SortKey InvariantCreateSortKey(string source, CompareOptions options) { }

	// RVA: 0x8AEAFF4 Offset: 0x8AEAFF4 VA: 0x8AEAFF4
	internal void .ctor(CultureInfo culture) { }

	// RVA: 0x8AEB05C Offset: 0x8AEB05C VA: 0x8AEB05C
	public static CompareInfo GetCompareInfo(string name) { }

	[OnDeserializing]
	// RVA: 0x8AEB12C Offset: 0x8AEB12C VA: 0x8AEB12C
	private void OnDeserializing(StreamingContext ctx) { }

	// RVA: 0x8AEB138 Offset: 0x8AEB138 VA: 0x8AEB138 Slot: 4
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[OnDeserialized]
	// RVA: 0x8AEB204 Offset: 0x8AEB204 VA: 0x8AEB204
	private void OnDeserialized(StreamingContext ctx) { }

	// RVA: 0x8AEB13C Offset: 0x8AEB13C VA: 0x8AEB13C
	private void OnDeserialized() { }

	[OnSerializing]
	// RVA: 0x8AEB208 Offset: 0x8AEB208 VA: 0x8AEB208
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x8AEB2BC Offset: 0x8AEB2BC VA: 0x8AEB2BC Slot: 5
	public virtual string get_Name() { }

	// RVA: 0x8AEB380 Offset: 0x8AEB380 VA: 0x8AEB380 Slot: 6
	public virtual int Compare(string string1, string string2) { }

	// RVA: 0x8AEB3CC Offset: 0x8AEB3CC VA: 0x8AEB3CC Slot: 7
	public virtual int Compare(string string1, string string2, CompareOptions options) { }

	// RVA: 0x8AEBA70 Offset: 0x8AEBA70 VA: 0x8AEBA70
	internal int Compare(ReadOnlySpan<char> string1, string string2, CompareOptions options) { }

	// RVA: 0x8AEBF70 Offset: 0x8AEBF70 VA: 0x8AEBF70
	internal int CompareOptionIgnoreCase(ReadOnlySpan<char> string1, ReadOnlySpan<char> string2) { }

	// RVA: 0x8AEC1D8 Offset: 0x8AEC1D8 VA: 0x8AEC1D8 Slot: 8
	public virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x8AEC798 Offset: 0x8AEC798 VA: 0x8AEC798
	internal static int CompareOrdinalIgnoreCase(string strA, int indexA, int lengthA, string strB, int indexB, int lengthB) { }

	// RVA: 0x8AEB6C0 Offset: 0x8AEB6C0 VA: 0x8AEB6C0
	internal static int CompareOrdinalIgnoreCase(ReadOnlySpan<char> strA, ReadOnlySpan<char> strB) { }

	// RVA: 0x8AECB28 Offset: 0x8AECB28 VA: 0x8AECB28 Slot: 9
	public virtual bool IsPrefix(string source, string prefix, CompareOptions options) { }

	// RVA: 0x8AECF6C Offset: 0x8AECF6C VA: 0x8AECF6C Slot: 10
	public virtual bool IsSuffix(string source, string suffix, CompareOptions options) { }

	// RVA: 0x8AED3B0 Offset: 0x8AED3B0 VA: 0x8AED3B0
	internal bool IsSuffix(ReadOnlySpan<char> source, ReadOnlySpan<char> suffix, CompareOptions options) { }

	// RVA: 0x8AED488 Offset: 0x8AED488 VA: 0x8AED488 Slot: 11
	public virtual int IndexOf(string source, string value, CompareOptions options) { }

	// RVA: 0x8AED53C Offset: 0x8AED53C VA: 0x8AED53C Slot: 12
	public virtual int IndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	// RVA: 0x8AED85C Offset: 0x8AED85C VA: 0x8AED85C
	internal int IndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase) { }

	// RVA: 0x8AEDA98 Offset: 0x8AEDA98 VA: 0x8AEDA98 Slot: 13
	public virtual int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	// RVA: 0x8AEDE34 Offset: 0x8AEDE34 VA: 0x8AEDE34
	internal int LastIndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase) { }

	// RVA: 0x8AEE02C Offset: 0x8AEE02C VA: 0x8AEE02C Slot: 14
	public virtual SortKey GetSortKey(string source, CompareOptions options) { }

	// RVA: 0x8AEE1F4 Offset: 0x8AEE1F4 VA: 0x8AEE1F4 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8AEE2C8 Offset: 0x8AEE2C8 VA: 0x8AEE2C8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8AEE320 Offset: 0x8AEE320 VA: 0x8AEE320
	internal static int GetIgnoreCaseHash(string source) { }

	// RVA: 0x8AEE75C Offset: 0x8AEE75C VA: 0x8AEE75C
	internal int GetHashCodeOfString(string source, CompareOptions options) { }

	// RVA: 0x8AEEA00 Offset: 0x8AEEA00 VA: 0x8AEEA00 Slot: 3
	public override string ToString() { }

	// RVA: 0x8AEEA70 Offset: 0x8AEEA70 VA: 0x8AEEA70
	private static bool get_UseManagedCollation() { }

	// RVA: 0x8AEEC38 Offset: 0x8AEEC38 VA: 0x8AEEC38
	private ISimpleCollator GetCollator() { }

	// RVA: 0x8AEEFE0 Offset: 0x8AEEFE0 VA: 0x8AEEFE0
	private SortKey CreateSortKeyCore(string source, CompareOptions options) { }

	// RVA: 0x8AEF148 Offset: 0x8AEF148 VA: 0x8AEF148
	private int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	// RVA: 0x8AEB900 Offset: 0x8AEB900 VA: 0x8AEB900
	private int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x8AEF614 Offset: 0x8AEF614 VA: 0x8AEF614
	private int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x8AEF3F4 Offset: 0x8AEF3F4 VA: 0x8AEF3F4
	private int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	// RVA: 0x8AEF730 Offset: 0x8AEF730 VA: 0x8AEF730
	private static int internal_compare_icall(char* str1, int length1, char* str2, int length2, CompareOptions options) { }

	// RVA: 0x8AEF55C Offset: 0x8AEF55C VA: 0x8AEF55C
	private static int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x8AEF734 Offset: 0x8AEF734 VA: 0x8AEF734
	private static int internal_index_icall(char* source, int sindex, int count, char* value, int value_length, bool first) { }

	// RVA: 0x8AEF328 Offset: 0x8AEF328 VA: 0x8AEF328
	private static int internal_index(string source, int sindex, int count, string value, bool first) { }

	// RVA: 0x8AEB040 Offset: 0x8AEB040 VA: 0x8AEB040
	private void InitSort(CultureInfo culture) { }

	// RVA: 0x8AEC934 Offset: 0x8AEC934 VA: 0x8AEC934
	private static int CompareStringOrdinalIgnoreCase(char* pString1, int length1, char* pString2, int length2) { }

	// RVA: 0x8AEDA68 Offset: 0x8AEDA68 VA: 0x8AEDA68
	internal static int IndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase) { }

	// RVA: 0x8AEDFFC Offset: 0x8AEDFFC VA: 0x8AEDFFC
	internal static int LastIndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase) { }

	// RVA: 0x8AEDFE4 Offset: 0x8AEDFE4 VA: 0x8AEDFE4
	private int LastIndexOfCore(string source, string target, int startIndex, int count, CompareOptions options) { }

	// RVA: 0x8AEDA0C Offset: 0x8AEDA0C VA: 0x8AEDA0C
	private int IndexOfCore(string source, string target, int startIndex, int count, CompareOptions options, int* matchLengthPtr) { }

	// RVA: 0x8AEBF00 Offset: 0x8AEBF00 VA: 0x8AEBF00
	private int CompareString(ReadOnlySpan<char> string1, string string2, CompareOptions options) { }

	// RVA: 0x8AEC0E4 Offset: 0x8AEC0E4 VA: 0x8AEC0E4
	private int CompareString(ReadOnlySpan<char> string1, ReadOnlySpan<char> string2, CompareOptions options) { }

	// RVA: 0x8AEE124 Offset: 0x8AEE124 VA: 0x8AEE124
	private SortKey CreateSortKey(string source, CompareOptions options) { }

	// RVA: 0x8AECDB4 Offset: 0x8AECDB4 VA: 0x8AECDB4
	private bool StartsWith(string source, string prefix, CompareOptions options) { }

	// RVA: 0x8AED1F8 Offset: 0x8AED1F8 VA: 0x8AED1F8
	private bool EndsWith(string source, string suffix, CompareOptions options) { }

	// RVA: 0x8AED41C Offset: 0x8AED41C VA: 0x8AED41C
	private bool EndsWith(ReadOnlySpan<char> source, ReadOnlySpan<char> suffix, CompareOptions options) { }

	// RVA: 0x8AEE98C Offset: 0x8AEE98C VA: 0x8AEE98C
	internal int GetHashCodeOfStringCore(string source, CompareOptions options) { }

	// RVA: 0x8AEF738 Offset: 0x8AEF738 VA: 0x8AEF738
	private static void .cctor() { }

	// RVA: 0x8AEF7F4 Offset: 0x8AEF7F4 VA: 0x8AEF7F4
	internal void .ctor() { }
}
