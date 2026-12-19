// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Internal
internal static class DecodedBitStreamParser // TypeDefIndex: 43055
{

	// Fields
	private static readonly char[] C40_BASIC_SET_CHARS; // 0x0
	private static readonly char[] C40_SHIFT2_SET_CHARS; // 0x8
	private static readonly char[] TEXT_BASIC_SET_CHARS; // 0x10
	private static readonly char[] TEXT_SHIFT2_SET_CHARS; // 0x18
	private static readonly char[] TEXT_SHIFT3_SET_CHARS; // 0x20

	// Methods

	// RVA: 0x8ED5EC0 Offset: 0x8ED5EC0 VA: 0x8ED5EC0
	internal static DecoderResult decode(byte[] bytes) { }

	// RVA: 0x8ED6460 Offset: 0x8ED6460 VA: 0x8ED6460
	private static bool decodeAsciiSegment(BitSource bits, ECIStringBuilder result, StringBuilder resultTrailer, List<int> fnc1positions, out DecodedBitStreamParser.Mode mode) { }

	// RVA: 0x8ED67F8 Offset: 0x8ED67F8 VA: 0x8ED67F8
	private static bool decodeC40Segment(BitSource bits, ECIStringBuilder result, List<int> fnc1positions) { }

	// RVA: 0x8ED6C94 Offset: 0x8ED6C94 VA: 0x8ED6C94
	private static bool decodeTextSegment(BitSource bits, ECIStringBuilder result, List<int> fnc1positions) { }

	// RVA: 0x8ED7164 Offset: 0x8ED7164 VA: 0x8ED7164
	private static bool decodeAnsiX12Segment(BitSource bits, ECIStringBuilder result) { }

	// RVA: 0x8ED8110 Offset: 0x8ED8110 VA: 0x8ED8110
	private static void parseTwoBytes(int firstByte, int secondByte, int[] result) { }

	// RVA: 0x8ED768C Offset: 0x8ED768C VA: 0x8ED768C
	private static bool decodeEdifactSegment(BitSource bits, ECIStringBuilder result) { }

	// RVA: 0x8ED7840 Offset: 0x8ED7840 VA: 0x8ED7840
	private static bool decodeBase256Segment(BitSource bits, ECIStringBuilder result, IList<byte[]> byteSegments) { }

	// RVA: 0x8ED7D10 Offset: 0x8ED7D10 VA: 0x8ED7D10
	private static bool decodeECISegment(BitSource bits, ECIStringBuilder result) { }

	// RVA: 0x8ED8198 Offset: 0x8ED8198 VA: 0x8ED8198
	private static int unrandomize255State(int randomizedBase256Codeword, int base256CodewordPosition) { }

	// RVA: 0x8ED8320 Offset: 0x8ED8320 VA: 0x8ED8320
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
private enum Mode // TypeDefIndex: 43054
{

	// Fields
	public int value__; // 0x0
	public const DecodedBitStreamParser.Mode PAD_ENCODE = 0;
	public const DecodedBitStreamParser.Mode ASCII_ENCODE = 1;
	public const DecodedBitStreamParser.Mode C40_ENCODE = 2;
	public const DecodedBitStreamParser.Mode TEXT_ENCODE = 3;
	public const DecodedBitStreamParser.Mode ANSIX12_ENCODE = 4;
	public const DecodedBitStreamParser.Mode EDIFACT_ENCODE = 5;
	public const DecodedBitStreamParser.Mode BASE256_ENCODE = 6;
	public const DecodedBitStreamParser.Mode ECI_ENCODE = 7;
}
