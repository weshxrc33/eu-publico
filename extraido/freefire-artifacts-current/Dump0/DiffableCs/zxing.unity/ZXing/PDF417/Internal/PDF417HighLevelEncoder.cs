// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
internal static class PDF417HighLevelEncoder // TypeDefIndex: 42953
{

	// Fields
	private static readonly sbyte[] TEXT_MIXED_RAW; // 0x0
	private static readonly sbyte[] TEXT_PUNCTUATION_RAW; // 0x8
	private static readonly sbyte[] MIXED; // 0x10
	private static readonly sbyte[] PUNCTUATION; // 0x18
	internal static string DEFAULT_ENCODING_NAME; // 0x20
	private static Encoding DEFAULT_ENCODING; // 0x28

	// Methods

	// RVA: 0x8E85670 Offset: 0x8E85670 VA: 0x8E85670
	private static void .cctor() { }

	// RVA: 0x8E8318C Offset: 0x8E8318C VA: 0x8E8318C
	internal static string encodeHighLevel(string msg, Compaction compaction, Encoding encoding, bool disableEci, bool autoECI) { }

	// RVA: 0x8E87BD4 Offset: 0x8E87BD4 VA: 0x8E87BD4
	internal static Encoding getEncoder(Encoding encoding) { }

	// RVA: 0x8E86A40 Offset: 0x8E86A40 VA: 0x8E86A40
	private static byte[] toBytes(string msg, Encoding encoding) { }

	// RVA: 0x8E85918 Offset: 0x8E85918 VA: 0x8E85918
	internal static void checkCharset(string input, int max, string errorMessage) { }

	// RVA: 0x8E85CE0 Offset: 0x8E85CE0 VA: 0x8E85CE0
	private static int encodeText(ECIInput input, int startpos, int count, StringBuilder sb, int initialSubmode) { }

	// RVA: 0x8E86694 Offset: 0x8E86694 VA: 0x8E86694
	private static void encodeMultiECIBinary(ECIInput input, int startpos, int count, int startmode, StringBuilder sb) { }

	// RVA: 0x8E87FEC Offset: 0x8E87FEC VA: 0x8E87FEC
	private static byte[] subBytes(ECIInput input, int start, int end) { }

	// RVA: 0x8E86AEC Offset: 0x8E86AEC VA: 0x8E86AEC
	private static void encodeBinary(byte[] bytes, int startpos, int count, int startmode, StringBuilder sb) { }

	// RVA: 0x8E86E4C Offset: 0x8E86E4C VA: 0x8E86E4C
	private static void encodeNumeric(ECIInput input, int startpos, int count, StringBuilder sb) { }

	// RVA: 0x8E881A4 Offset: 0x8E881A4 VA: 0x8E881A4
	private static bool isDigit(char ch) { }

	// RVA: 0x8E87E74 Offset: 0x8E87E74 VA: 0x8E87E74
	private static bool isAlphaUpper(char ch) { }

	// RVA: 0x8E87E88 Offset: 0x8E87E88 VA: 0x8E87E88
	private static bool isAlphaLower(char ch) { }

	// RVA: 0x8E87E9C Offset: 0x8E87E9C VA: 0x8E87E9C
	private static bool isMixed(char ch) { }

	// RVA: 0x8E87F44 Offset: 0x8E87F44 VA: 0x8E87F44
	private static bool isPunctuation(char ch) { }

	// RVA: 0x8E881B4 Offset: 0x8E881B4 VA: 0x8E881B4
	private static bool isText(char ch) { }

	// RVA: 0x8E871A4 Offset: 0x8E871A4 VA: 0x8E871A4
	private static int determineConsecutiveDigitCount(ECIInput input, int startpos) { }

	// RVA: 0x8E873D0 Offset: 0x8E873D0 VA: 0x8E873D0
	private static int determineConsecutiveTextCount(ECIInput input, int startpos) { }

	// RVA: 0x8E8778C Offset: 0x8E8778C VA: 0x8E8778C
	private static int determineConsecutiveBinaryCount(ECIInput input, int startpos, Encoding encoding) { }

	// RVA: 0x8E85B90 Offset: 0x8E85B90 VA: 0x8E85B90
	private static void encodingECI(int eci, StringBuilder sb) { }
}

// Dll : zxing.unity.dll
// Namespace: 
private class NoECIInput : ECIInput // TypeDefIndex: 42952
{

	// Fields
	private string input; // 0x10

	// Properties
	public int Length { get; }

	// Methods

	// RVA: 0x8E85B5C Offset: 0x8E85B5C VA: 0x8E85B5C
	public void .ctor(string input) { }

	// RVA: 0x8E881EC Offset: 0x8E881EC VA: 0x8E881EC Slot: 4
	public int get_Length() { }

	// RVA: 0x8E88208 Offset: 0x8E88208 VA: 0x8E88208 Slot: 5
	public char charAt(int index) { }

	// RVA: 0x8E88224 Offset: 0x8E88224 VA: 0x8E88224 Slot: 7
	public bool isECI(int index) { }

	// RVA: 0x8E8822C Offset: 0x8E8822C VA: 0x8E8822C Slot: 8
	public int getECIValue(int index) { }

	// RVA: 0x8E88234 Offset: 0x8E88234 VA: 0x8E88234 Slot: 6
	public string subSequence(int start, int end) { }
}
