// Dll : mscorlib.dll
// Namespace: Mono.Globalization.Unicode
internal class MSCompatUnicodeTable // TypeDefIndex: 39869
{

	// Fields
	public static int MaxExpansionLength; // 0x0
	private static readonly byte* ignorableFlags; // 0x8
	private static readonly byte* categories; // 0x10
	private static readonly byte* level1; // 0x18
	private static readonly byte* level2; // 0x20
	private static readonly byte* level3; // 0x28
	private static byte* cjkCHScategory; // 0x30
	private static byte* cjkCHTcategory; // 0x38
	private static byte* cjkJAcategory; // 0x40
	private static byte* cjkKOcategory; // 0x48
	private static byte* cjkCHSlv1; // 0x50
	private static byte* cjkCHTlv1; // 0x58
	private static byte* cjkJAlv1; // 0x60
	private static byte* cjkKOlv1; // 0x68
	private static byte* cjkKOlv2; // 0x70
	private static readonly char[] tailoringArr; // 0x78
	private static readonly TailoringInfo[] tailoringInfos; // 0x80
	private static object forLock; // 0x88
	public static readonly bool isReady; // 0x90

	// Properties
	public static bool IsReady { get; }

	// Methods

	// RVA: 0x89806D4 Offset: 0x89806D4 VA: 0x89806D4
	public static TailoringInfo GetTailoringInfo(int lcid) { }

	// RVA: 0x89807F0 Offset: 0x89807F0 VA: 0x89807F0
	public static void BuildTailoringTables(CultureInfo culture, TailoringInfo t, ref Contraction[] contractions, ref Level2Map[] diacriticals) { }

	// RVA: 0x8981084 Offset: 0x8981084 VA: 0x8981084
	private static void SetCJKReferences(string name, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table) { }

	// RVA: 0x89812FC Offset: 0x89812FC VA: 0x89812FC
	public static byte Category(int cp) { }

	// RVA: 0x8981438 Offset: 0x8981438 VA: 0x8981438
	public static byte Level1(int cp) { }

	// RVA: 0x8981574 Offset: 0x8981574 VA: 0x8981574
	public static byte Level2(int cp) { }

	// RVA: 0x89816B0 Offset: 0x89816B0 VA: 0x89816B0
	public static byte Level3(int cp) { }

	// RVA: 0x89817EC Offset: 0x89817EC VA: 0x89817EC
	public static bool IsIgnorable(int cp, byte flag) { }

	// RVA: 0x8981970 Offset: 0x8981970 VA: 0x8981970
	public static bool IsIgnorableNonSpacing(int cp) { }

	// RVA: 0x89819F8 Offset: 0x89819F8 VA: 0x89819F8
	public static int ToKanaTypeInsensitive(int i) { }

	// RVA: 0x8981A10 Offset: 0x8981A10 VA: 0x8981A10
	public static int ToWidthCompat(int i) { }

	// RVA: 0x8981B98 Offset: 0x8981B98 VA: 0x8981B98
	public static bool HasSpecialWeight(char c) { }

	// RVA: 0x8981C10 Offset: 0x8981C10 VA: 0x8981C10
	public static bool IsHalfWidthKana(char c) { }

	// RVA: 0x8981C24 Offset: 0x8981C24 VA: 0x8981C24
	public static bool IsHiragana(char c) { }

	// RVA: 0x8981C38 Offset: 0x8981C38 VA: 0x8981C38
	public static bool IsJapaneseSmallLetter(char c) { }

	// RVA: 0x8981D0C Offset: 0x8981D0C VA: 0x8981D0C
	public static bool get_IsReady() { }

	// RVA: 0x8981D88 Offset: 0x8981D88 VA: 0x8981D88
	private static IntPtr GetResource(string name) { }

	// RVA: 0x8981E4C Offset: 0x8981E4C VA: 0x8981E4C
	private static uint UInt32FromBytePtr(byte* raw, uint idx) { }

	// RVA: 0x8981E78 Offset: 0x8981E78 VA: 0x8981E78
	private static void .cctor() { }

	// RVA: 0x898227C Offset: 0x898227C VA: 0x898227C
	public static void FillCJK(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table) { }

	// RVA: 0x89823F8 Offset: 0x89823F8 VA: 0x89823F8
	private static void FillCJKCore(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer cjkLv2Indexer, ref byte* lv2Table) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39868
{

	// Fields
	public static readonly MSCompatUnicodeTable.<>c <>9; // 0x0
	public static Comparison<Level2Map> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x8982880 Offset: 0x8982880 VA: 0x8982880
	private static void .cctor() { }

	// RVA: 0x89828E4 Offset: 0x89828E4 VA: 0x89828E4
	public void .ctor() { }

	// RVA: 0x89828EC Offset: 0x89828EC VA: 0x89828EC
	internal int <BuildTailoringTables>b__17_0(Level2Map a, Level2Map b) { }
}
