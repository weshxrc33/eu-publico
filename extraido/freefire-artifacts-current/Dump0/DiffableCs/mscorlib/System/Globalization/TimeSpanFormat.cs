// Dll : mscorlib.dll
// Namespace: System.Globalization
internal static class TimeSpanFormat // TypeDefIndex: 41236
{

	// Fields
	internal static readonly TimeSpanFormat.FormatLiterals PositiveInvariantFormatLiterals; // 0x0
	internal static readonly TimeSpanFormat.FormatLiterals NegativeInvariantFormatLiterals; // 0x28

	// Methods

	// RVA: 0x8AF9E50 Offset: 0x8AF9E50 VA: 0x8AF9E50
	private static void AppendNonNegativeInt32(StringBuilder sb, int n, int digits) { }

	// RVA: 0x8AF9F4C Offset: 0x8AF9F4C VA: 0x8AF9F4C
	internal static string Format(TimeSpan value, string format, IFormatProvider formatProvider) { }

	// RVA: 0x8AFA3F0 Offset: 0x8AFA3F0 VA: 0x8AFA3F0
	internal static bool TryFormat(TimeSpan value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider formatProvider) { }

	// RVA: 0x8AFA034 Offset: 0x8AFA034 VA: 0x8AFA034
	private static StringBuilder FormatToBuilder(TimeSpan value, ReadOnlySpan<char> format, IFormatProvider formatProvider) { }

	// RVA: 0x8AFA540 Offset: 0x8AFA540 VA: 0x8AFA540
	private static StringBuilder FormatStandard(TimeSpan value, bool isInvariant, ReadOnlySpan<char> format, TimeSpanFormat.Pattern pattern) { }

	// RVA: 0x8AFAB08 Offset: 0x8AFAB08 VA: 0x8AFAB08
	private static StringBuilder FormatCustomized(TimeSpan value, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, StringBuilder result) { }

	// RVA: 0x8AFBA14 Offset: 0x8AFBA14 VA: 0x8AFBA14
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum Pattern // TypeDefIndex: 41234
{

	// Fields
	public int value__; // 0x0
	public const TimeSpanFormat.Pattern None = 0;
	public const TimeSpanFormat.Pattern Minimum = 1;
	public const TimeSpanFormat.Pattern Full = 2;
}

// Dll : mscorlib.dll
// Namespace: 
internal struct FormatLiterals // TypeDefIndex: 41235
{

	// Fields
	internal string AppCompatLiteral; // 0x0
	internal int dd; // 0x8
	internal int hh; // 0xC
	internal int mm; // 0x10
	internal int ss; // 0x14
	internal int ff; // 0x18
	private string[] _literals; // 0x20

	// Properties
	internal string Start { get; }
	internal string DayHourSep { get; }
	internal string HourMinuteSep { get; }
	internal string MinuteSecondSep { get; }
	internal string SecondFractionSep { get; }
	internal string End { get; }

	// Methods

	// RVA: 0x8AFB8F8 Offset: 0x8AFB8F8 VA: 0x8AFB8F8
	internal string get_Start() { }

	// RVA: 0x8AFB924 Offset: 0x8AFB924 VA: 0x8AFB924
	internal string get_DayHourSep() { }

	// RVA: 0x8AFB954 Offset: 0x8AFB954 VA: 0x8AFB954
	internal string get_HourMinuteSep() { }

	// RVA: 0x8AFB984 Offset: 0x8AFB984 VA: 0x8AFB984
	internal string get_MinuteSecondSep() { }

	// RVA: 0x8AFB9B4 Offset: 0x8AFB9B4 VA: 0x8AFB9B4
	internal string get_SecondFractionSep() { }

	// RVA: 0x8AFB9E4 Offset: 0x8AFB9E4 VA: 0x8AFB9E4
	internal string get_End() { }

	// RVA: 0x8AFBAC8 Offset: 0x8AFBAC8 VA: 0x8AFBAC8
	internal static TimeSpanFormat.FormatLiterals InitInvariant(bool isNegative) { }

	// RVA: 0x8AFB3E8 Offset: 0x8AFB3E8 VA: 0x8AFB3E8
	internal void Init(ReadOnlySpan<char> format, bool useInvariantFieldLengths) { }
}
