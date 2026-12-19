// Dll : mscorlib.dll
// Namespace: System
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
internal struct __DTString // TypeDefIndex: 39990
{

	// Fields
	internal ReadOnlySpan<char> Value; // 0x0
	internal int Index; // 0x10
	internal char m_current; // 0x14
	private CompareInfo m_info; // 0x18
	private bool m_checkDigitToken; // 0x20
	private static readonly char[] WhiteSpaceChecks; // 0x0

	// Properties
	internal int Length { get; }
	internal CompareInfo CompareInfo { get; }

	// Methods

	// RVA: 0x8B56EF8 Offset: 0x8B56EF8 VA: 0x8B56EF8
	internal int get_Length() { }

	// RVA: 0x8B56F38 Offset: 0x8B56F38 VA: 0x8B56F38
	internal void .ctor(ReadOnlySpan<char> str, DateTimeFormatInfo dtfi, bool checkDigitToken) { }

	// RVA: 0x8B56FCC Offset: 0x8B56FCC VA: 0x8B56FCC
	internal void .ctor(ReadOnlySpan<char> str, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B570C0 Offset: 0x8B570C0 VA: 0x8B570C0
	internal CompareInfo get_CompareInfo() { }

	// RVA: 0x8B570C8 Offset: 0x8B570C8 VA: 0x8B570C8
	internal bool GetNext() { }

	// RVA: 0x8B571C8 Offset: 0x8B571C8 VA: 0x8B571C8
	internal bool AtEnd() { }

	// RVA: 0x8B57274 Offset: 0x8B57274 VA: 0x8B57274
	internal bool Advance(int count) { }

	// RVA: 0x8B57378 Offset: 0x8B57378 VA: 0x8B57378
	internal void GetRegularToken(out TokenType tokenType, out int tokenValue, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B57758 Offset: 0x8B57758 VA: 0x8B57758
	internal TokenType GetSeparatorToken(DateTimeFormatInfo dtfi, out int indexBeforeSeparator, out char charBeforeSeparator) { }

	// RVA: 0x8B57A88 Offset: 0x8B57A88 VA: 0x8B57A88
	internal bool MatchSpecifiedWord(string target) { }

	// RVA: 0x8B57CCC Offset: 0x8B57CCC VA: 0x8B57CCC
	internal bool MatchSpecifiedWords(string target, bool checkWordBoundary, ref int matchLength) { }

	// RVA: 0x8B58254 Offset: 0x8B58254 VA: 0x8B58254
	internal bool Match(string str) { }

	// RVA: 0x8B58434 Offset: 0x8B58434 VA: 0x8B58434
	internal bool Match(char ch) { }

	// RVA: 0x8B58554 Offset: 0x8B58554 VA: 0x8B58554
	internal int MatchLongestWords(string[] words, ref int maxMatchStrLen) { }

	// RVA: 0x8B5866C Offset: 0x8B5866C VA: 0x8B5866C
	internal int GetRepeatCount() { }

	// RVA: 0x8B5876C Offset: 0x8B5876C VA: 0x8B5876C
	internal bool GetNextDigit() { }

	// RVA: 0x8B588A0 Offset: 0x8B588A0 VA: 0x8B588A0
	internal char GetChar() { }

	// RVA: 0x8B588C8 Offset: 0x8B588C8 VA: 0x8B588C8
	internal int GetDigit() { }

	// RVA: 0x8B588F4 Offset: 0x8B588F4 VA: 0x8B588F4
	internal void SkipWhiteSpaces() { }

	// RVA: 0x8B578B0 Offset: 0x8B578B0 VA: 0x8B578B0
	internal bool SkipWhiteSpaceCurrent() { }

	// RVA: 0x8B58A20 Offset: 0x8B58A20 VA: 0x8B58A20
	internal void TrimTail() { }

	// RVA: 0x8B58BD4 Offset: 0x8B58BD4 VA: 0x8B58BD4
	internal void RemoveTrailingInQuoteSpaces() { }

	// RVA: 0x8B58EA4 Offset: 0x8B58EA4 VA: 0x8B58EA4
	internal void RemoveLeadingInQuoteSpaces() { }

	// RVA: 0x8B59288 Offset: 0x8B59288 VA: 0x8B59288
	internal DTSubString GetSubString() { }

	// RVA: 0x8B5975C Offset: 0x8B5975C VA: 0x8B5975C
	internal void ConsumeSubString(DTSubString sub) { }

	// RVA: 0x8B59850 Offset: 0x8B59850 VA: 0x8B59850
	private static void .cctor() { }
}
