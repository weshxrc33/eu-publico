// Dll : System.dll
// Namespace: System.Text.RegularExpressions
internal sealed class RegexCharClass // TypeDefIndex: 43209
{

	// Fields
	private static readonly string s_internalRegexIgnoreCase; // 0x0
	private static readonly string s_space; // 0x8
	private static readonly string s_notSpace; // 0x10
	private static readonly string s_word; // 0x18
	private static readonly string s_notWord; // 0x20
	public static readonly string SpaceClass; // 0x28
	public static readonly string NotSpaceClass; // 0x30
	public static readonly string WordClass; // 0x38
	public static readonly string NotWordClass; // 0x40
	public static readonly string DigitClass; // 0x48
	public static readonly string NotDigitClass; // 0x50
	private static readonly Dictionary<string, string> s_definedCategories; // 0x58
	private static readonly string[][] s_propTable; // 0x60
	private static readonly RegexCharClass.LowerCaseMapping[] s_lcTable; // 0x68
	private List<RegexCharClass.SingleRange> _rangelist; // 0x10
	private StringBuilder _categories; // 0x18
	private bool _canonical; // 0x20
	private bool _negate; // 0x21
	private RegexCharClass _subtractor; // 0x28

	// Properties
	public bool CanMerge { get; }
	public bool Negate { set; }

	// Methods

	// RVA: 0x8C96CD4 Offset: 0x8C96CD4 VA: 0x8C96CD4
	public void .ctor() { }

	// RVA: 0x8C96DAC Offset: 0x8C96DAC VA: 0x8C96DAC
	private void .ctor(bool negate, List<RegexCharClass.SingleRange> ranges, StringBuilder categories, RegexCharClass subtraction) { }

	// RVA: 0x8C96E28 Offset: 0x8C96E28 VA: 0x8C96E28
	public bool get_CanMerge() { }

	// RVA: 0x8C96E48 Offset: 0x8C96E48 VA: 0x8C96E48
	public void set_Negate(bool value) { }

	// RVA: 0x8C96E50 Offset: 0x8C96E50 VA: 0x8C96E50
	public void AddChar(char c) { }

	// RVA: 0x8C96FB0 Offset: 0x8C96FB0 VA: 0x8C96FB0
	public void AddCharClass(RegexCharClass cc) { }

	// RVA: 0x8C97318 Offset: 0x8C97318 VA: 0x8C97318
	private void AddSet(string set) { }

	// RVA: 0x8C97604 Offset: 0x8C97604 VA: 0x8C97604
	public void AddSubtraction(RegexCharClass sub) { }

	// RVA: 0x8C96E58 Offset: 0x8C96E58 VA: 0x8C96E58
	public void AddRange(char first, char last) { }

	// RVA: 0x8C9760C Offset: 0x8C9760C VA: 0x8C9760C
	public void AddCategoryFromName(string categoryName, bool invert, bool caseInsensitive, string pattern) { }

	// RVA: 0x8C97B68 Offset: 0x8C97B68 VA: 0x8C97B68
	private void AddCategory(string category) { }

	// RVA: 0x8C97B84 Offset: 0x8C97B84 VA: 0x8C97B84
	public void AddLowercase(CultureInfo culture) { }

	// RVA: 0x8C97D34 Offset: 0x8C97D34 VA: 0x8C97D34
	private void AddLowercaseRange(char chMin, char chMax, CultureInfo culture) { }

	// RVA: 0x8C97FCC Offset: 0x8C97FCC VA: 0x8C97FCC
	public void AddWord(bool ecma, bool negate) { }

	// RVA: 0x8C980F0 Offset: 0x8C980F0 VA: 0x8C980F0
	public void AddSpace(bool ecma, bool negate) { }

	// RVA: 0x8C98214 Offset: 0x8C98214 VA: 0x8C98214
	public void AddDigit(bool ecma, bool negate, string pattern) { }

	// RVA: 0x8C982EC Offset: 0x8C982EC VA: 0x8C982EC
	public static char SingletonChar(string set) { }

	// RVA: 0x8C98308 Offset: 0x8C98308 VA: 0x8C98308
	public static bool IsMergeable(string charClass) { }

	// RVA: 0x8C98474 Offset: 0x8C98474 VA: 0x8C98474
	public static bool IsEmpty(string charClass) { }

	// RVA: 0x8C98588 Offset: 0x8C98588 VA: 0x8C98588
	public static bool IsSingleton(string set) { }

	// RVA: 0x8C986C8 Offset: 0x8C986C8 VA: 0x8C986C8
	public static bool IsSingletonInverse(string set) { }

	// RVA: 0x8C98414 Offset: 0x8C98414 VA: 0x8C98414
	private static bool IsSubtraction(string charClass) { }

	// RVA: 0x8C983EC Offset: 0x8C983EC VA: 0x8C983EC
	private static bool IsNegated(string set) { }

	// RVA: 0x8C9880C Offset: 0x8C9880C VA: 0x8C9880C
	public static bool IsECMAWordChar(char ch) { }

	// RVA: 0x8C9895C Offset: 0x8C9895C VA: 0x8C9895C
	public static bool IsWordChar(char ch) { }

	// RVA: 0x8C988F0 Offset: 0x8C988F0 VA: 0x8C988F0
	public static bool CharInClass(char ch, string set) { }

	// RVA: 0x8C98A38 Offset: 0x8C98A38 VA: 0x8C98A38
	private static bool CharInClassRecursive(char ch, string set, int start) { }

	// RVA: 0x8C98B68 Offset: 0x8C98B68 VA: 0x8C98B68
	private static bool CharInClassInternal(char ch, string set, int start, int mySetLength, int myCategoryLength) { }

	// RVA: 0x8C98C8C Offset: 0x8C98C8C VA: 0x8C98C8C
	private static bool CharInCategory(char ch, string set, int start, int mySetLength, int myCategoryLength) { }

	// RVA: 0x8C98EBC Offset: 0x8C98EBC VA: 0x8C98EBC
	private static bool CharInCategoryGroup(char ch, UnicodeCategory chcategory, string category, ref int i) { }

	// RVA: 0x8C97848 Offset: 0x8C97848 VA: 0x8C97848
	private static string NegateCategory(string category) { }

	// RVA: 0x8C98F88 Offset: 0x8C98F88 VA: 0x8C98F88
	public static RegexCharClass Parse(string charClass) { }

	// RVA: 0x8C99010 Offset: 0x8C99010 VA: 0x8C99010
	private static RegexCharClass ParseRecursive(string charClass, int start) { }

	// RVA: 0x8C97268 Offset: 0x8C97268 VA: 0x8C97268
	private int RangeCount() { }

	// RVA: 0x8C99324 Offset: 0x8C99324 VA: 0x8C99324
	public string ToStringClass() { }

	// RVA: 0x8C972B4 Offset: 0x8C972B4 VA: 0x8C972B4
	private RegexCharClass.SingleRange GetRangeAt(int i) { }

	// RVA: 0x8C994E8 Offset: 0x8C994E8 VA: 0x8C994E8
	private void Canonicalize() { }

	// RVA: 0x8C978F4 Offset: 0x8C978F4 VA: 0x8C978F4
	private static string SetFromProperty(string capname, bool invert, string pattern) { }

	// RVA: 0x8C99754 Offset: 0x8C99754 VA: 0x8C99754
	private static void .cctor() { }
}

// Dll : System.dll
// Namespace: 
[IsReadOnly]
private struct LowerCaseMapping // TypeDefIndex: 43206
{

	// Fields
	public readonly char ChMin; // 0x0
	public readonly char ChMax; // 0x2
	public readonly int LcOp; // 0x4
	public readonly int Data; // 0x8

	// Methods

	// RVA: 0x8C9F9DC Offset: 0x8C9F9DC VA: 0x8C9F9DC
	internal void .ctor(char chMin, char chMax, int lcOp, int data) { }
}

// Dll : System.dll
// Namespace: 
private sealed class SingleRangeComparer : IComparer<RegexCharClass.SingleRange> // TypeDefIndex: 43207
{

	// Fields
	public static readonly RegexCharClass.SingleRangeComparer Instance; // 0x0

	// Methods

	// RVA: 0x8C9F9FC Offset: 0x8C9F9FC VA: 0x8C9F9FC
	private void .ctor() { }

	// RVA: 0x8C9FA04 Offset: 0x8C9FA04 VA: 0x8C9FA04 Slot: 4
	public int Compare(RegexCharClass.SingleRange x, RegexCharClass.SingleRange y) { }

	// RVA: 0x8C9FA7C Offset: 0x8C9FA7C VA: 0x8C9FA7C
	private static void .cctor() { }
}

// Dll : System.dll
// Namespace: 
[IsReadOnly]
private struct SingleRange // TypeDefIndex: 43208
{

	// Fields
	public readonly char First; // 0x0
	public readonly char Last; // 0x2

	// Methods

	// RVA: 0x8C9FB0C Offset: 0x8C9FB0C VA: 0x8C9FB0C
	internal void .ctor(char first, char last) { }
}
