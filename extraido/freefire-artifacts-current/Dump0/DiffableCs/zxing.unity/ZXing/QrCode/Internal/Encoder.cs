// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public static class Encoder // TypeDefIndex: 42917
{

	// Fields
	private static readonly int[] ALPHANUMERIC_TABLE; // 0x0
	internal static Encoding DEFAULT_BYTE_MODE_ENCODING; // 0x8

	// Methods

	// RVA: 0x8E697DC Offset: 0x8E697DC VA: 0x8E697DC
	private static int calculateMaskPenalty(ByteMatrix matrix) { }

	// RVA: 0x8E6A370 Offset: 0x8E6A370 VA: 0x8E6A370
	public static QRCode encode(string content, ErrorCorrectionLevel ecLevel, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8E6B82C Offset: 0x8E6B82C VA: 0x8E6B82C
	private static Version recommendVersion(ErrorCorrectionLevel ecLevel, Mode mode, BitArray headerBits, BitArray dataBits) { }

	// RVA: 0x8E6B744 Offset: 0x8E6B744 VA: 0x8E6B744
	private static int calculateBitsNeeded(Mode mode, BitArray headerBits, BitArray dataBits, Version version) { }

	// RVA: 0x8E6C994 Offset: 0x8E6C994 VA: 0x8E6C994
	internal static int getAlphanumericCode(int code) { }

	// RVA: 0x8E6B134 Offset: 0x8E6B134 VA: 0x8E6B134
	private static Mode chooseMode(string content, Encoding encoding) { }

	// RVA: 0x8E6CA74 Offset: 0x8E6CA74 VA: 0x8E6CA74
	internal static bool isOnlyDoubleByteKanji(string content) { }

	// RVA: 0x8E6C564 Offset: 0x8E6C564 VA: 0x8E6C564
	private static int chooseMaskPattern(BitArray bits, ErrorCorrectionLevel ecLevel, Version version, ByteMatrix matrix) { }

	// RVA: 0x8E6C800 Offset: 0x8E6C800 VA: 0x8E6C800
	private static Version chooseVersion(int numInputBits, ErrorCorrectionLevel ecLevel) { }

	// RVA: 0x8E6B78C Offset: 0x8E6B78C VA: 0x8E6B78C
	internal static bool willFit(int numInputBits, Version version, ErrorCorrectionLevel ecLevel) { }

	// RVA: 0x8E6BA18 Offset: 0x8E6BA18 VA: 0x8E6BA18
	internal static void terminateBits(int numDataBytes, BitArray bits) { }

	// RVA: 0x8E6CC40 Offset: 0x8E6CC40 VA: 0x8E6CC40
	internal static void getNumDataBytesAndNumECBytesForBlockID(int numTotalBytes, int numDataBytes, int numRSBlocks, int blockID, int[] numDataBytesInBlock, int[] numECBytesInBlock) { }

	// RVA: 0x8E6BCBC Offset: 0x8E6BCBC VA: 0x8E6BCBC
	internal static BitArray interleaveWithECBytes(BitArray bits, int numTotalBytes, int numDataBytes, int numRSBlocks) { }

	// RVA: 0x8E6CD38 Offset: 0x8E6CD38 VA: 0x8E6CD38
	internal static byte[] generateECBytes(byte[] dataBytes, int numEcBytesInBlock) { }

	// RVA: 0x8E6B46C Offset: 0x8E6B46C VA: 0x8E6B46C
	internal static void appendModeInfo(Mode mode, BitArray bits) { }

	// RVA: 0x8E6B92C Offset: 0x8E6B92C VA: 0x8E6B92C
	internal static void appendLengthInfo(int numLetters, Version version, Mode mode, BitArray bits) { }

	// RVA: 0x8E6B49C Offset: 0x8E6B49C VA: 0x8E6B49C
	internal static void appendBytes(string content, Mode mode, BitArray bits, Encoding encoding) { }

	// RVA: 0x8E6CF40 Offset: 0x8E6CF40 VA: 0x8E6CF40
	internal static void appendNumericBytes(string content, BitArray bits) { }

	// RVA: 0x8E6D0C4 Offset: 0x8E6D0C4 VA: 0x8E6D0C4
	internal static void appendAlphanumericBytes(string content, BitArray bits) { }

	// RVA: 0x8E6D2B0 Offset: 0x8E6D2B0 VA: 0x8E6D2B0
	internal static void append8BitBytes(string content, BitArray bits, Encoding encoding) { }

	// RVA: 0x8E6D354 Offset: 0x8E6D354 VA: 0x8E6D354
	internal static void appendKanjiBytes(string content, BitArray bits) { }

	// RVA: 0x8E6B398 Offset: 0x8E6B398 VA: 0x8E6B398
	private static void appendECI(CharacterSetECI eci, BitArray bits) { }

	// RVA: 0x8E6D5AC Offset: 0x8E6D5AC VA: 0x8E6D5AC
	private static void .cctor() { }
}
