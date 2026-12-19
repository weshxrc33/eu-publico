// Dll : mscorlib.dll
// Namespace: System.Globalization
internal static class TimeSpanParse // TypeDefIndex: 41245
{

	// Methods

	// RVA: 0x8AFB85C Offset: 0x8AFB85C VA: 0x8AFB85C
	internal static long Pow10(int pow) { }

	// RVA: 0x8AFBE18 Offset: 0x8AFBE18 VA: 0x8AFBE18
	private static bool TryTimeToTicks(bool positive, TimeSpanParse.TimeSpanToken days, TimeSpanParse.TimeSpanToken hours, TimeSpanParse.TimeSpanToken minutes, TimeSpanParse.TimeSpanToken seconds, TimeSpanParse.TimeSpanToken fraction, out long result) { }

	// RVA: 0x8AFC08C Offset: 0x8AFC08C VA: 0x8AFC08C
	internal static TimeSpan Parse(ReadOnlySpan<char> input, IFormatProvider formatProvider) { }

	// RVA: 0x8AFC304 Offset: 0x8AFC304 VA: 0x8AFC304
	internal static bool TryParseExact(ReadOnlySpan<char> input, ReadOnlySpan<char> format, IFormatProvider formatProvider, TimeSpanStyles styles, out TimeSpan result) { }

	// RVA: 0x8AFC0F0 Offset: 0x8AFC0F0 VA: 0x8AFC0F0
	private static bool TryParseTimeSpan(ReadOnlySpan<char> input, TimeSpanParse.TimeSpanStandardStyles style, IFormatProvider formatProvider, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8AFCBC8 Offset: 0x8AFCBC8 VA: 0x8AFCBC8
	private static bool ProcessTerminalState(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8AFF5D0 Offset: 0x8AFF5D0 VA: 0x8AFF5D0
	private static bool ProcessTerminal_DHMSF(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8AFE4A0 Offset: 0x8AFE4A0 VA: 0x8AFE4A0
	private static bool ProcessTerminal_HMS_F_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8AFD548 Offset: 0x8AFD548 VA: 0x8AFD548
	private static bool ProcessTerminal_HM_S_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8AFD140 Offset: 0x8AFD140 VA: 0x8AFD140
	private static bool ProcessTerminal_HM(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8AFCD40 Offset: 0x8AFCD40 VA: 0x8AFCD40
	private static bool ProcessTerminal_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8AFC3A0 Offset: 0x8AFC3A0 VA: 0x8AFC3A0
	private static bool TryParseExactTimeSpan(ReadOnlySpan<char> input, ReadOnlySpan<char> format, IFormatProvider formatProvider, TimeSpanStyles styles, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8B018C8 Offset: 0x8B018C8 VA: 0x8B018C8
	private static bool TryParseByFormat(ReadOnlySpan<char> input, ReadOnlySpan<char> format, TimeSpanStyles styles, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8B0260C Offset: 0x8B0260C VA: 0x8B0260C
	private static bool ParseExactDigits(ref TimeSpanParse.TimeSpanTokenizer tokenizer, int minDigitLength, out int result) { }

	// RVA: 0x8B02748 Offset: 0x8B02748 VA: 0x8B02748
	private static bool ParseExactDigits(ref TimeSpanParse.TimeSpanTokenizer tokenizer, int minDigitLength, int maxDigitLength, out int zeroes, out int result) { }

	// RVA: 0x8B028C0 Offset: 0x8B028C0 VA: 0x8B028C0
	private static bool ParseExactLiteral(ref TimeSpanParse.TimeSpanTokenizer tokenizer, StringBuilder enquotedString) { }

	// RVA: 0x8B01890 Offset: 0x8B01890 VA: 0x8B01890
	private static bool TryParseTimeSpanConstant(ReadOnlySpan<char> input, ref TimeSpanParse.TimeSpanResult result) { }
}

// Dll : mscorlib.dll
// Namespace: 
private enum ParseFailureKind // TypeDefIndex: 41237
{

	// Fields
	public byte value__; // 0x0
	public const TimeSpanParse.ParseFailureKind None = 0;
	public const TimeSpanParse.ParseFailureKind ArgumentNull = 1;
	public const TimeSpanParse.ParseFailureKind Format = 2;
	public const TimeSpanParse.ParseFailureKind FormatWithParameter = 3;
	public const TimeSpanParse.ParseFailureKind Overflow = 4;
}

// Dll : mscorlib.dll
// Namespace: 
[Flags]
private enum TimeSpanStandardStyles // TypeDefIndex: 41238
{

	// Fields
	public byte value__; // 0x0
	public const TimeSpanParse.TimeSpanStandardStyles None = 0;
	public const TimeSpanParse.TimeSpanStandardStyles Invariant = 1;
	public const TimeSpanParse.TimeSpanStandardStyles Localized = 2;
	public const TimeSpanParse.TimeSpanStandardStyles RequireFull = 4;
	public const TimeSpanParse.TimeSpanStandardStyles Any = 3;
}

// Dll : mscorlib.dll
// Namespace: 
private enum TTT // TypeDefIndex: 41239
{

	// Fields
	public byte value__; // 0x0
	public const TimeSpanParse.TTT None = 0;
	public const TimeSpanParse.TTT End = 1;
	public const TimeSpanParse.TTT Num = 2;
	public const TimeSpanParse.TTT Sep = 3;
	public const TimeSpanParse.TTT NumOverflow = 4;
}

// Dll : mscorlib.dll
// Namespace: 
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
private struct TimeSpanToken // TypeDefIndex: 41240
{

	// Fields
	internal TimeSpanParse.TTT _ttt; // 0x0
	internal int _num; // 0x4
	internal int _zeroes; // 0x8
	internal ReadOnlySpan<char> _sep; // 0x10

	// Methods

	// RVA: 0x8B02A9C Offset: 0x8B02A9C VA: 0x8B02A9C
	public void .ctor(TimeSpanParse.TTT type) { }

	// RVA: 0x8AFFEEC Offset: 0x8AFFEEC VA: 0x8AFFEEC
	public void .ctor(int number) { }

	// RVA: 0x8B02A74 Offset: 0x8B02A74 VA: 0x8B02A74
	public void .ctor(int number, int leadingZeroes) { }

	// RVA: 0x8B02AAC Offset: 0x8B02AAC VA: 0x8B02AAC
	public void .ctor(TimeSpanParse.TTT type, int number, int leadingZeroes, ReadOnlySpan<char> separator) { }

	// RVA: 0x8AFBF88 Offset: 0x8AFBF88 VA: 0x8AFBF88
	public bool IsInvalidFraction() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
private struct TimeSpanTokenizer // TypeDefIndex: 41241
{

	// Fields
	private ReadOnlySpan<char> _value; // 0x0
	private int _pos; // 0x10

	// Properties
	internal bool EOL { get; }
	internal char NextChar { get; }

	// Methods

	// RVA: 0x8AFC534 Offset: 0x8AFC534 VA: 0x8AFC534
	internal void .ctor(ReadOnlySpan<char> input) { }

	// RVA: 0x8B02600 Offset: 0x8B02600 VA: 0x8B02600
	internal void .ctor(ReadOnlySpan<char> input, int startPosition) { }

	// RVA: 0x8AFC60C Offset: 0x8AFC60C VA: 0x8AFC60C
	internal TimeSpanParse.TimeSpanToken GetNextToken() { }

	// RVA: 0x8B02A24 Offset: 0x8B02A24 VA: 0x8B02A24
	internal bool get_EOL() { }

	// RVA: 0x8B02A88 Offset: 0x8B02A88 VA: 0x8B02A88
	internal void BackOne() { }

	// RVA: 0x8B029B8 Offset: 0x8B029B8 VA: 0x8B029B8
	internal char get_NextChar() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
private struct TimeSpanRawInfo // TypeDefIndex: 41242
{

	// Fields
	internal TimeSpanParse.TTT _lastSeenTTT; // 0x0
	internal int _tokenCount; // 0x4
	internal int _sepCount; // 0x8
	internal int _numCount; // 0xC
	private TimeSpanFormat.FormatLiterals _posLoc; // 0x10
	private TimeSpanFormat.FormatLiterals _negLoc; // 0x38
	private bool _posLocInit; // 0x60
	private bool _negLocInit; // 0x61
	private string _fullPosPattern; // 0x68
	private string _fullNegPattern; // 0x70
	internal TimeSpanParse.TimeSpanToken _numbers0; // 0x78
	internal TimeSpanParse.TimeSpanToken _numbers1; // 0x98
	internal TimeSpanParse.TimeSpanToken _numbers2; // 0xB8
	internal TimeSpanParse.TimeSpanToken _numbers3; // 0xD8
	internal TimeSpanParse.TimeSpanToken _numbers4; // 0xF8
	internal ReadOnlySpan<char> _literals0; // 0x118
	internal ReadOnlySpan<char> _literals1; // 0x128
	internal ReadOnlySpan<char> _literals2; // 0x138
	internal ReadOnlySpan<char> _literals3; // 0x148
	internal ReadOnlySpan<char> _literals4; // 0x158
	internal ReadOnlySpan<char> _literals5; // 0x168

	// Properties
	internal TimeSpanFormat.FormatLiterals PositiveInvariant { get; }
	internal TimeSpanFormat.FormatLiterals NegativeInvariant { get; }
	internal TimeSpanFormat.FormatLiterals PositiveLocalized { get; }
	internal TimeSpanFormat.FormatLiterals NegativeLocalized { get; }

	// Methods

	// RVA: 0x8B02AF8 Offset: 0x8B02AF8 VA: 0x8B02AF8
	internal TimeSpanFormat.FormatLiterals get_PositiveInvariant() { }

	// RVA: 0x8B02B6C Offset: 0x8B02B6C VA: 0x8B02B6C
	internal TimeSpanFormat.FormatLiterals get_NegativeInvariant() { }

	// RVA: 0x8AFFD78 Offset: 0x8AFFD78 VA: 0x8AFFD78
	internal TimeSpanFormat.FormatLiterals get_PositiveLocalized() { }

	// RVA: 0x8AFFE30 Offset: 0x8AFFE30 VA: 0x8AFFE30
	internal TimeSpanFormat.FormatLiterals get_NegativeLocalized() { }

	// RVA: 0x8B005E8 Offset: 0x8B005E8 VA: 0x8B005E8
	internal bool FullAppCompatMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8B01040 Offset: 0x8B01040 VA: 0x8B01040
	internal bool PartialAppCompatMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8AFF9D4 Offset: 0x8AFF9D4 VA: 0x8AFF9D4
	internal bool FullMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8B01674 Offset: 0x8B01674 VA: 0x8B01674
	internal bool FullDMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8B013A8 Offset: 0x8B013A8 VA: 0x8B013A8
	internal bool FullHMMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8B00CC4 Offset: 0x8B00CC4 VA: 0x8B00CC4
	internal bool FullDHMMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8B00948 Offset: 0x8B00948 VA: 0x8B00948
	internal bool FullHMSMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8B00274 Offset: 0x8B00274 VA: 0x8B00274
	internal bool FullDHMSMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8AFFF00 Offset: 0x8AFFF00 VA: 0x8AFFF00
	internal bool FullHMSFMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0x8AFC540 Offset: 0x8AFC540 VA: 0x8AFC540
	internal void Init(DateTimeFormatInfo dtfi) { }

	// RVA: 0x8AFC8D4 Offset: 0x8AFC8D4 VA: 0x8AFC8D4
	internal bool ProcessToken(ref TimeSpanParse.TimeSpanToken tok, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8B02CA0 Offset: 0x8B02CA0 VA: 0x8B02CA0
	private bool AddSep(ReadOnlySpan<char> sep, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8B02D7C Offset: 0x8B02D7C VA: 0x8B02D7C
	private bool AddNum(TimeSpanParse.TimeSpanToken num, ref TimeSpanParse.TimeSpanResult result) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct TimeSpanResult // TypeDefIndex: 41243
{

	// Fields
	internal TimeSpan parsedTimeSpan; // 0x0
	private readonly bool _throwOnFailure; // 0x8

	// Methods

	// RVA: 0x8B03178 Offset: 0x8B03178 VA: 0x8B03178
	internal void .ctor(bool throwOnFailure) { }

	// RVA: 0x8B03190 Offset: 0x8B03190 VA: 0x8B03190
	internal bool SetFailure(TimeSpanParse.ParseFailureKind kind, string resourceKey, object messageArgument, string argumentName) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
private struct StringParser // TypeDefIndex: 41244
{

	// Fields
	private ReadOnlySpan<char> _str; // 0x0
	private char _ch; // 0x10
	private int _pos; // 0x14
	private int _len; // 0x18

	// Methods

	// RVA: 0x8B03350 Offset: 0x8B03350 VA: 0x8B03350
	internal void NextChar() { }

	// RVA: 0x8B0339C Offset: 0x8B0339C VA: 0x8B0339C
	internal char NextNonDigit() { }

	// RVA: 0x8B03404 Offset: 0x8B03404 VA: 0x8B03404
	internal bool TryParse(ReadOnlySpan<char> input, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8B03C7C Offset: 0x8B03C7C VA: 0x8B03C7C
	internal bool ParseInt(int max, out int i, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8B03840 Offset: 0x8B03840 VA: 0x8B03840
	internal bool ParseTime(out long time, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x8B037D4 Offset: 0x8B037D4 VA: 0x8B037D4
	internal void SkipBlanks() { }
}
