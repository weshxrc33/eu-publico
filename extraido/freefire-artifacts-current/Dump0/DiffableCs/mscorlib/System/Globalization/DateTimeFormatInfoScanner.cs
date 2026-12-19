// Dll : mscorlib.dll
// Namespace: System.Globalization
internal class DateTimeFormatInfoScanner // TypeDefIndex: 41222
{

	// Fields
	internal List<string> m_dateWords; // 0x10
	private static Dictionary<string, string> s_knownWords; // 0x0
	private DateTimeFormatInfoScanner.FoundDatePattern _ymdFlags; // 0x18

	// Properties
	private static Dictionary<string, string> KnownWords { get; }

	// Methods

	// RVA: 0x8AF8524 Offset: 0x8AF8524 VA: 0x8AF8524
	private static Dictionary<string, string> get_KnownWords() { }

	// RVA: 0x8AF8918 Offset: 0x8AF8918 VA: 0x8AF8918
	internal static int SkipWhiteSpacesAndNonLetter(string pattern, int currentIndex) { }

	// RVA: 0x8AF8A0C Offset: 0x8AF8A0C VA: 0x8AF8A0C
	internal void AddDateWordOrPostfix(string formatPostfix, string str) { }

	// RVA: 0x8AF8DFC Offset: 0x8AF8DFC VA: 0x8AF8DFC
	internal int AddDateWords(string pattern, int index, string formatPostfix) { }

	// RVA: 0x8AF9050 Offset: 0x8AF9050 VA: 0x8AF9050
	internal static int ScanRepeatChar(string pattern, char ch, int index, out int count) { }

	// RVA: 0x8AF8C78 Offset: 0x8AF8C78 VA: 0x8AF8C78
	internal void AddIgnorableSymbols(string text) { }

	// RVA: 0x8AF90D4 Offset: 0x8AF90D4 VA: 0x8AF90D4
	internal void ScanDateWord(string pattern) { }

	// RVA: 0x8AF6D48 Offset: 0x8AF6D48 VA: 0x8AF6D48
	internal string[] GetDateWordsOfDTFI(DateTimeFormatInfo dtfi) { }

	// RVA: 0x8AF3F70 Offset: 0x8AF3F70 VA: 0x8AF3F70
	internal static FORMATFLAGS GetFormatFlagGenitiveMonth(string[] monthNames, string[] genitveMonthNames, string[] abbrevMonthNames, string[] genetiveAbbrevMonthNames) { }

	// RVA: 0x8AF40A8 Offset: 0x8AF40A8 VA: 0x8AF40A8
	internal static FORMATFLAGS GetFormatFlagUseSpaceInMonthNames(string[] monthNames, string[] genitveMonthNames, string[] abbrevMonthNames, string[] genetiveAbbrevMonthNames) { }

	// RVA: 0x8AF4174 Offset: 0x8AF4174 VA: 0x8AF4174
	internal static FORMATFLAGS GetFormatFlagUseSpaceInDayNames(string[] dayNames, string[] abbrevDayNames) { }

	// RVA: 0x8AF41A8 Offset: 0x8AF41A8 VA: 0x8AF41A8
	internal static FORMATFLAGS GetFormatFlagUseHebrewCalendar(int calID) { }

	// RVA: 0x8AF9390 Offset: 0x8AF9390 VA: 0x8AF9390
	private static bool EqualStringArrays(string[] array1, string[] array2) { }

	// RVA: 0x8AF96C8 Offset: 0x8AF96C8 VA: 0x8AF96C8
	private static bool ArrayElementsHaveSpace(string[] array) { }

	// RVA: 0x8AF9460 Offset: 0x8AF9460 VA: 0x8AF9460
	private static bool ArrayElementsBeginWithDigit(string[] array) { }

	// RVA: 0x8AF6CBC Offset: 0x8AF6CBC VA: 0x8AF6CBC
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private enum FoundDatePattern // TypeDefIndex: 41221
{

	// Fields
	public int value__; // 0x0
	public const DateTimeFormatInfoScanner.FoundDatePattern None = 0;
	public const DateTimeFormatInfoScanner.FoundDatePattern FoundYearPatternFlag = 1;
	public const DateTimeFormatInfoScanner.FoundDatePattern FoundMonthPatternFlag = 2;
	public const DateTimeFormatInfoScanner.FoundDatePattern FoundDayPatternFlag = 4;
	public const DateTimeFormatInfoScanner.FoundDatePattern FoundYMDPatternFlag = 7;
}
