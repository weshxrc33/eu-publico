// Dll : mscorlib.dll
// Namespace: Mono.Globalization.Unicode
internal class SimpleCollator : ISimpleCollator // TypeDefIndex: 39876
{

	// Fields
	private static SimpleCollator invariant; // 0x0
	private readonly TextInfo textInfo; // 0x10
	private readonly CodePointIndexer cjkIndexer; // 0x18
	private readonly Contraction[] contractions; // 0x20
	private readonly Level2Map[] level2Maps; // 0x28
	private readonly byte[] unsafeFlags; // 0x30
	private readonly byte* cjkCatTable; // 0x38
	private readonly byte* cjkLv1Table; // 0x40
	private readonly byte* cjkLv2Table; // 0x48
	private readonly CodePointIndexer cjkLv2Indexer; // 0x50
	private readonly int lcid; // 0x58
	private readonly bool frenchSort; // 0x5C

	// Methods

	// RVA: 0x89832C0 Offset: 0x89832C0 VA: 0x89832C0
	public void .ctor(CultureInfo culture) { }

	// RVA: 0x8983614 Offset: 0x8983614 VA: 0x8983614
	private void SetCJKTable(CultureInfo culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table) { }

	// RVA: 0x8983720 Offset: 0x8983720 VA: 0x8983720
	private static CultureInfo GetNeutralCulture(CultureInfo info) { }

	// RVA: 0x89837C8 Offset: 0x89837C8 VA: 0x89837C8
	private byte Category(int cp) { }

	// RVA: 0x89838C4 Offset: 0x89838C4 VA: 0x89838C4
	private byte Level1(int cp) { }

	// RVA: 0x89839C0 Offset: 0x89839C0 VA: 0x89839C0
	private byte Level2(int cp, SimpleCollator.ExtenderType ext) { }

	// RVA: 0x8983B78 Offset: 0x8983B78 VA: 0x8983B78
	private static bool IsHalfKana(int cp, CompareOptions opt) { }

	// RVA: 0x8983C00 Offset: 0x8983C00 VA: 0x8983C00
	private Contraction GetContraction(string s, int start, int end) { }

	// RVA: 0x8983CE4 Offset: 0x8983CE4 VA: 0x8983CE4
	private Contraction GetContraction(string s, int start, int end, Contraction[] clist) { }

	// RVA: 0x8983E34 Offset: 0x8983E34 VA: 0x8983E34
	private Contraction GetTailContraction(string s, int start, int end) { }

	// RVA: 0x8983F18 Offset: 0x8983F18 VA: 0x8983F18
	private Contraction GetTailContraction(string s, int start, int end, Contraction[] clist) { }

	// RVA: 0x8984110 Offset: 0x8984110 VA: 0x8984110
	private int FilterOptions(int i, CompareOptions opt) { }

	// RVA: 0x8984260 Offset: 0x8984260 VA: 0x8984260
	private SimpleCollator.ExtenderType GetExtenderType(int i) { }

	// RVA: 0x8984364 Offset: 0x8984364 VA: 0x8984364
	private static byte ToDashTypeValue(SimpleCollator.ExtenderType ext, CompareOptions opt) { }

	// RVA: 0x898438C Offset: 0x898438C VA: 0x898438C
	private int FilterExtender(int i, SimpleCollator.ExtenderType ext, CompareOptions opt) { }

	// RVA: 0x898461C Offset: 0x898461C VA: 0x898461C
	private static bool IsIgnorable(int i, CompareOptions opt) { }

	// RVA: 0x8984698 Offset: 0x8984698 VA: 0x8984698
	private bool IsSafe(int i) { }

	// RVA: 0x89846FC Offset: 0x89846FC VA: 0x89846FC Slot: 4
	public SortKey GetSortKey(string s, CompareOptions options) { }

	// RVA: 0x898471C Offset: 0x898471C VA: 0x898471C
	public SortKey GetSortKey(string s, int start, int length, CompareOptions options) { }

	// RVA: 0x8984A4C Offset: 0x8984A4C VA: 0x8984A4C
	private void GetSortKey(string s, int start, int end, SortKeyBuffer buf, CompareOptions opt) { }

	// RVA: 0x8985058 Offset: 0x8985058 VA: 0x8985058
	private void FillSortKeyRaw(int i, SimpleCollator.ExtenderType ext, SortKeyBuffer buf, CompareOptions opt) { }

	// RVA: 0x89857E4 Offset: 0x89857E4 VA: 0x89857E4
	private void FillSurrogateSortKeyRaw(int i, SortKeyBuffer buf) { }

	// RVA: 0x8985948 Offset: 0x8985948 VA: 0x8985948 Slot: 5
	private int System.Globalization.ISimpleCollator.Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options) { }

	// RVA: 0x89859D4 Offset: 0x89859D4 VA: 0x89859D4
	internal int Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options) { }

	// RVA: 0x8984FE8 Offset: 0x8984FE8 VA: 0x8984FE8
	private void ClearBuffer(byte* buffer, int size) { }

	// RVA: 0x8985A60 Offset: 0x8985A60 VA: 0x8985A60
	private int CompareInternal(string s1, int idx1, int len1, string s2, int idx2, int len2, out bool targetConsumed, out bool sourceConsumed, bool skipHeadingExtenders, bool immediateBreakup, ref SimpleCollator.Context ctx) { }

	// RVA: 0x89878F8 Offset: 0x89878F8 VA: 0x89878F8
	private int CompareFlagPair(bool b1, bool b2) { }

	// RVA: 0x8987914 Offset: 0x8987914 VA: 0x8987914 Slot: 6
	public bool IsPrefix(string src, string target, CompareOptions opt) { }

	// RVA: 0x8987934 Offset: 0x8987934 VA: 0x8987934
	public bool IsPrefix(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x8987A10 Offset: 0x8987A10 VA: 0x8987A10
	private bool IsPrefix(string s, string target, int start, int length, bool skipHeadingExtenders, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8987A74 Offset: 0x8987A74 VA: 0x8987A74 Slot: 7
	public bool IsSuffix(string src, string target, CompareOptions opt) { }

	// RVA: 0x8987A94 Offset: 0x8987A94 VA: 0x8987A94
	public bool IsSuffix(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x8987D0C Offset: 0x8987D0C VA: 0x8987D0C
	private int QuickIndexOf(string s, string target, int start, int length, out bool testWasUnable) { }

	// RVA: 0x8987EA0 Offset: 0x8987EA0 VA: 0x8987EA0 Slot: 8
	public int IndexOf(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x89886E4 Offset: 0x89886E4 VA: 0x89886E4
	private int IndexOfOrdinal(string s, string target, int start, int length) { }

	// RVA: 0x8988810 Offset: 0x8988810 VA: 0x8988810
	private int IndexOfOrdinal(string s, char target, int start, int length) { }

	// RVA: 0x8988880 Offset: 0x8988880 VA: 0x8988880
	private int IndexOfSortKey(string s, int start, int length, byte* sortkey, char target, int ti, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8988078 Offset: 0x8988078 VA: 0x8988078
	private int IndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8987BA8 Offset: 0x8987BA8 VA: 0x8987BA8 Slot: 9
	public int LastIndexOf(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x8989280 Offset: 0x8989280 VA: 0x8989280
	private int LastIndexOfOrdinal(string s, string target, int start, int length) { }

	// RVA: 0x89893B4 Offset: 0x89893B4 VA: 0x89893B4
	private int LastIndexOfSortKey(string s, int start, int orgStart, int length, byte* sortkey, int ti, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8988BC0 Offset: 0x8988BC0 VA: 0x8988BC0
	private int LastIndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8988918 Offset: 0x8988918 VA: 0x8988918
	private bool MatchesForward(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8989720 Offset: 0x8989720 VA: 0x8989720
	private bool MatchesForwardCore(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8989AD4 Offset: 0x8989AD4 VA: 0x8989AD4
	private bool MatchesPrimitive(CompareOptions opt, byte* source, int si, SimpleCollator.ExtenderType ext, byte* target, int ti, bool noLv4) { }

	// RVA: 0x898945C Offset: 0x898945C VA: 0x898945C
	private bool MatchesBackward(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x8989D4C Offset: 0x8989D4C VA: 0x8989D4C
	private bool MatchesBackwardCore(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx) { }

	// RVA: 0x898A304 Offset: 0x898A304 VA: 0x898A304
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal struct Context // TypeDefIndex: 39872
{

	// Fields
	public readonly CompareOptions Option; // 0x0
	public readonly byte* NeverMatchFlags; // 0x8
	public readonly byte* AlwaysMatchFlags; // 0x10
	public byte* Buffer1; // 0x18
	public byte* Buffer2; // 0x20
	public int PrevCode; // 0x28
	public byte* PrevSortKey; // 0x30

	// Methods

	// RVA: 0x898503C Offset: 0x898503C VA: 0x898503C
	public void .ctor(CompareOptions opt, byte* alwaysMatchFlags, byte* neverMatchFlags, byte* buffer1, byte* buffer2, byte* prev1) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct PreviousInfo // TypeDefIndex: 39873
{

	// Fields
	public int Code; // 0x0
	public byte* SortKey; // 0x8

	// Methods

	// RVA: 0x89878E8 Offset: 0x89878E8 VA: 0x89878E8
	public void .ctor(bool dummy) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct Escape // TypeDefIndex: 39874
{

	// Fields
	public string Source; // 0x0
	public int Index; // 0x8
	public int Start; // 0xC
	public int End; // 0x10
	public int Optional; // 0x14
}

// Dll : mscorlib.dll
// Namespace: 
private enum ExtenderType // TypeDefIndex: 39875
{

	// Fields
	public int value__; // 0x0
	public const SimpleCollator.ExtenderType None = 0;
	public const SimpleCollator.ExtenderType Simple = 1;
	public const SimpleCollator.ExtenderType Voiced = 2;
	public const SimpleCollator.ExtenderType Conditional = 3;
	public const SimpleCollator.ExtenderType Buggy = 4;
}
