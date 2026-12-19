// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec.Internal
public static class Encoder // TypeDefIndex: 43100
{

	// Fields
	private static readonly int[] WORD_SIZE; // 0x0

	// Methods

	// RVA: 0x8EEEFF4 Offset: 0x8EEEFF4 VA: 0x8EEEFF4
	public static AztecCode encode(byte[] data, int minECCPercent, int userSpecifiedLayers, Encoding encoding, bool disableEci) { }

	// RVA: 0x8EF81B0 Offset: 0x8EF81B0 VA: 0x8EF81B0
	private static void drawBullsEye(BitMatrix matrix, int center, int size) { }

	// RVA: 0x8EF7DF8 Offset: 0x8EF7DF8 VA: 0x8EF7DF8
	internal static BitArray generateModeMessage(bool compact, int layers, int messageSizeInWords) { }

	// RVA: 0x8EF7F18 Offset: 0x8EF7F18 VA: 0x8EF7F18
	private static void drawModeMessage(BitMatrix matrix, bool compact, int matrixSize, BitArray modeMessage) { }

	// RVA: 0x8EF7C44 Offset: 0x8EF7C44 VA: 0x8EF7C44
	private static BitArray generateCheckWords(BitArray bitArray, int totalBits, int wordSize) { }

	// RVA: 0x8EF84FC Offset: 0x8EF84FC VA: 0x8EF84FC
	private static int[] bitsToWords(BitArray stuffedBits, int wordSize, int totalWords) { }

	// RVA: 0x8EF832C Offset: 0x8EF832C VA: 0x8EF832C
	private static GenericGF getGF(int wordSize) { }

	// RVA: 0x8EF7A10 Offset: 0x8EF7A10 VA: 0x8EF7A10
	internal static BitArray stuffBits(BitArray bits, int wordSize) { }

	// RVA: 0x8EF79F4 Offset: 0x8EF79F4 VA: 0x8EF79F4
	private static int TotalBitsInLayer(int layers, bool compact) { }

	// RVA: 0x8EF86D0 Offset: 0x8EF86D0 VA: 0x8EF86D0
	private static void .cctor() { }
}
