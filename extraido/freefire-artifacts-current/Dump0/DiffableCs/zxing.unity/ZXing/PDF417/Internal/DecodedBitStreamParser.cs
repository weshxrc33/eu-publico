// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
internal static class DecodedBitStreamParser // TypeDefIndex: 42936
{

	// Fields
	private static readonly char[] PUNCT_CHARS; // 0x0
	private static readonly char[] MIXED_CHARS; // 0x8
	private static readonly BigInteger[] EXP900; // 0x10

	// Methods

	// RVA: 0x8E77A64 Offset: 0x8E77A64 VA: 0x8E77A64
	private static void .cctor() { }

	// RVA: 0x8E77C8C Offset: 0x8E77C8C VA: 0x8E77C8C
	internal static DecoderResult decode(int[] codewords, string ecLevel, Encoding startWithEncoding) { }

	// RVA: 0x8E789FC Offset: 0x8E789FC VA: 0x8E789FC
	internal static int decodeMacroBlock(int[] codewords, int codeIndex, PDF417ResultMetadata resultMetadata) { }

	// RVA: 0x8E7801C Offset: 0x8E7801C VA: 0x8E7801C
	private static int textCompaction(int[] codewords, int codeIndex, ECIStringBuilder result) { }

	// RVA: 0x8E793AC Offset: 0x8E793AC VA: 0x8E793AC
	private static DecodedBitStreamParser.Mode decodeTextCompaction(int[] textCompactionData, int[] byteCompactionData, int length, ECIStringBuilder result, DecodedBitStreamParser.Mode startMode) { }

	// RVA: 0x8E78488 Offset: 0x8E78488 VA: 0x8E78488
	private static int byteCompaction(int mode, int[] codewords, int codeIndex, ECIStringBuilder result) { }

	// RVA: 0x8E7882C Offset: 0x8E7882C VA: 0x8E7882C
	private static int numericCompaction(int[] codewords, int codeIndex, ECIStringBuilder result) { }

	// RVA: 0x8E7918C Offset: 0x8E7918C VA: 0x8E7918C
	private static string decodeBase900toBase10(int[] codewords, int count) { }
}

// Dll : zxing.unity.dll
// Namespace: 
private enum Mode // TypeDefIndex: 42935
{

	// Fields
	public int value__; // 0x0
	public const DecodedBitStreamParser.Mode ALPHA = 0;
	public const DecodedBitStreamParser.Mode LOWER = 1;
	public const DecodedBitStreamParser.Mode MIXED = 2;
	public const DecodedBitStreamParser.Mode PUNCT = 3;
	public const DecodedBitStreamParser.Mode ALPHA_SHIFT = 4;
	public const DecodedBitStreamParser.Mode PUNCT_SHIFT = 5;
}
