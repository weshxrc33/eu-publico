// Dll : mscorlib.dll
// Namespace: System
[NonVersionable]
[Serializable]
public struct Guid : IFormattable, IComparable, IComparable<Guid>, IEquatable<Guid>, ISpanFormattable // TypeDefIndex: 40004
{

	// Fields
	public static readonly Guid Empty; // 0x0
	private int _a; // 0x0
	private short _b; // 0x4
	private short _c; // 0x6
	private byte _d; // 0x8
	private byte _e; // 0x9
	private byte _f; // 0xA
	private byte _g; // 0xB
	private byte _h; // 0xC
	private byte _i; // 0xD
	private byte _j; // 0xE
	private byte _k; // 0xF

	// Methods

	// RVA: 0x8B59C34 Offset: 0x8B59C34 VA: 0x8B59C34
	public static Guid NewGuid() { }

	// RVA: 0x8B59C84 Offset: 0x8B59C84 VA: 0x8B59C84
	public void .ctor(byte[] b) { }

	// RVA: 0x8B59D28 Offset: 0x8B59D28 VA: 0x8B59D28
	public void .ctor(ReadOnlySpan<byte> b) { }

	// RVA: 0x8B59E60 Offset: 0x8B59E60 VA: 0x8B59E60
	public void .ctor(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k) { }

	// RVA: 0x8B59EE0 Offset: 0x8B59EE0 VA: 0x8B59EE0
	public void .ctor(string g) { }

	// RVA: 0x8B5A3FC Offset: 0x8B5A3FC VA: 0x8B5A3FC
	public static Guid Parse(string input) { }

	// RVA: 0x8B5A4EC Offset: 0x8B5A4EC VA: 0x8B5A4EC
	public static Guid Parse(ReadOnlySpan<char> input) { }

	// RVA: 0x8B59FDC Offset: 0x8B59FDC VA: 0x8B59FDC
	private static bool TryParseGuid(ReadOnlySpan<char> guidString, Guid.GuidStyles flags, ref Guid.GuidResult result) { }

	// RVA: 0x8B5A838 Offset: 0x8B5A838 VA: 0x8B5A838
	private static bool TryParseGuidWithHexPrefix(ReadOnlySpan<char> guidString, ref Guid.GuidResult result) { }

	// RVA: 0x8B5AE60 Offset: 0x8B5AE60 VA: 0x8B5AE60
	private static bool TryParseGuidWithNoStyle(ReadOnlySpan<char> guidString, ref Guid.GuidResult result) { }

	// RVA: 0x8B5A580 Offset: 0x8B5A580 VA: 0x8B5A580
	private static bool TryParseGuidWithDashes(ReadOnlySpan<char> guidString, ref Guid.GuidResult result) { }

	// RVA: 0x8B5B660 Offset: 0x8B5B660 VA: 0x8B5B660
	private static bool StringToShort(ReadOnlySpan<char> str, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x8B5BA30 Offset: 0x8B5BA30 VA: 0x8B5BA30
	private static bool StringToShort(ReadOnlySpan<char> str, ref int parsePos, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x8B5B62C Offset: 0x8B5B62C VA: 0x8B5B62C
	private static bool StringToInt(ReadOnlySpan<char> str, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x8B5B818 Offset: 0x8B5B818 VA: 0x8B5B818
	private static bool StringToInt(ReadOnlySpan<char> str, ref int parsePos, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x8B5B6AC Offset: 0x8B5B6AC VA: 0x8B5B6AC
	private static bool StringToLong(ReadOnlySpan<char> str, ref int parsePos, int flags, out long result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x8B5B22C Offset: 0x8B5B22C VA: 0x8B5B22C
	private static ReadOnlySpan<char> EatAllWhitespace(ReadOnlySpan<char> str) { }

	// RVA: 0x8B5B53C Offset: 0x8B5B53C VA: 0x8B5B53C
	private static bool IsHexPrefix(ReadOnlySpan<char> str, int i) { }

	// RVA: 0x8B5BA7C Offset: 0x8B5BA7C VA: 0x8B5BA7C
	private void WriteByteHelper(Span<byte> destination) { }

	// RVA: 0x8B5BCAC Offset: 0x8B5BCAC VA: 0x8B5BCAC
	public byte[] ToByteArray() { }

	// RVA: 0x8B5BDDC Offset: 0x8B5BDDC VA: 0x8B5BDDC Slot: 3
	public override string ToString() { }

	// RVA: 0x8B5C0A4 Offset: 0x8B5C0A4 VA: 0x8B5C0A4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B5C0DC Offset: 0x8B5C0DC VA: 0x8B5C0DC Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8B5C284 Offset: 0x8B5C284 VA: 0x8B5C284 Slot: 7
	public bool Equals(Guid g) { }

	// RVA: 0x8B5C30C Offset: 0x8B5C30C VA: 0x8B5C30C
	private int GetResult(uint me, uint them) { }

	// RVA: 0x8B5C32C Offset: 0x8B5C32C VA: 0x8B5C32C Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0x8B5C4F4 Offset: 0x8B5C4F4 VA: 0x8B5C4F4 Slot: 6
	public int CompareTo(Guid value) { }

	// RVA: 0x8B5C5CC Offset: 0x8B5C5CC VA: 0x8B5C5CC
	public static bool op_Equality(Guid a, Guid b) { }

	// RVA: 0x8B5C5F0 Offset: 0x8B5C5F0 VA: 0x8B5C5F0
	public static bool op_Inequality(Guid a, Guid b) { }

	// RVA: 0x8B5C618 Offset: 0x8B5C618 VA: 0x8B5C618
	public string ToString(string format) { }

	// RVA: 0x8B5C624 Offset: 0x8B5C624 VA: 0x8B5C624
	private static char HexToChar(int a) { }

	// RVA: 0x8B5C640 Offset: 0x8B5C640 VA: 0x8B5C640
	private static int HexsToChars(char* guidChars, int a, int b) { }

	// RVA: 0x8B5C6B8 Offset: 0x8B5C6B8 VA: 0x8B5C6B8
	private static int HexsToCharsHexOutput(char* guidChars, int a, int b) { }

	// RVA: 0x8B5BE34 Offset: 0x8B5BE34 VA: 0x8B5BE34 Slot: 4
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B5C750 Offset: 0x8B5C750 VA: 0x8B5C750
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format) { }

	// RVA: 0x8B5D210 Offset: 0x8B5D210 VA: 0x8B5D210 Slot: 8
	private bool System.ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Flags]
private enum GuidStyles // TypeDefIndex: 40000
{

	// Fields
	public int value__; // 0x0
	public const Guid.GuidStyles None = 0;
	public const Guid.GuidStyles AllowParenthesis = 1;
	public const Guid.GuidStyles AllowBraces = 2;
	public const Guid.GuidStyles AllowDashes = 4;
	public const Guid.GuidStyles AllowHexPrefix = 8;
	public const Guid.GuidStyles RequireParenthesis = 16;
	public const Guid.GuidStyles RequireBraces = 32;
	public const Guid.GuidStyles RequireDashes = 64;
	public const Guid.GuidStyles RequireHexPrefix = 128;
	public const Guid.GuidStyles HexFormat = 160;
	public const Guid.GuidStyles NumberFormat = 0;
	public const Guid.GuidStyles DigitFormat = 64;
	public const Guid.GuidStyles BraceFormat = 96;
	public const Guid.GuidStyles ParenthesisFormat = 80;
	public const Guid.GuidStyles Any = 15;
}

// Dll : mscorlib.dll
// Namespace: 
private enum GuidParseThrowStyle // TypeDefIndex: 40001
{

	// Fields
	public int value__; // 0x0
	public const Guid.GuidParseThrowStyle None = 0;
	public const Guid.GuidParseThrowStyle All = 1;
	public const Guid.GuidParseThrowStyle AllButOverflow = 2;
}

// Dll : mscorlib.dll
// Namespace: 
private enum ParseFailureKind // TypeDefIndex: 40002
{

	// Fields
	public int value__; // 0x0
	public const Guid.ParseFailureKind None = 0;
	public const Guid.ParseFailureKind ArgumentNull = 1;
	public const Guid.ParseFailureKind Format = 2;
	public const Guid.ParseFailureKind FormatWithParameter = 3;
	public const Guid.ParseFailureKind NativeException = 4;
	public const Guid.ParseFailureKind FormatWithInnerException = 5;
}

// Dll : mscorlib.dll
// Namespace: 
private struct GuidResult // TypeDefIndex: 40003
{

	// Fields
	internal Guid _parsedGuid; // 0x0
	internal Guid.GuidParseThrowStyle _throwStyle; // 0x10
	private Guid.ParseFailureKind _failure; // 0x14
	private string _failureMessageID; // 0x18
	private object _failureMessageFormatArgument; // 0x20
	private string _failureArgumentName; // 0x28
	private Exception _innerException; // 0x30

	// Methods

	// RVA: 0x8B5D258 Offset: 0x8B5D258 VA: 0x8B5D258
	internal void Init(Guid.GuidParseThrowStyle canThrow) { }

	// RVA: 0x8B5BA6C Offset: 0x8B5BA6C VA: 0x8B5BA6C
	internal void SetFailure(Exception nativeException) { }

	// RVA: 0x8B5A570 Offset: 0x8B5A570 VA: 0x8B5A570
	internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID) { }

	// RVA: 0x8B5B620 Offset: 0x8B5B620 VA: 0x8B5B620
	internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	// RVA: 0x8B5B18C Offset: 0x8B5B18C VA: 0x8B5B18C
	internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName, Exception innerException) { }

	// RVA: 0x8B5A240 Offset: 0x8B5A240 VA: 0x8B5A240
	internal Exception GetGuidParseException() { }
}
