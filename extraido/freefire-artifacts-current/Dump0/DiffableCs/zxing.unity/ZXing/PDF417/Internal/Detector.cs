// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
public sealed class Detector // TypeDefIndex: 42942
{

	// Fields
	private static readonly int[] INDEXES_START_PATTERN; // 0x0
	private static readonly int[] INDEXES_STOP_PATTERN; // 0x8
	private static readonly int[] START_PATTERN; // 0x10
	private static readonly int[] STOP_PATTERN; // 0x18
	private static int[] ROTATIONS; // 0x20

	// Methods

	// RVA: 0x8E8074C Offset: 0x8E8074C VA: 0x8E8074C
	public static PDF417DetectorResult detect(BinaryBitmap image, IDictionary<DecodeHintType, object> hints, bool multiple) { }

	// RVA: 0x8E80AB0 Offset: 0x8E80AB0 VA: 0x8E80AB0
	private static List<ResultPoint[]> detect(bool multiple, BitMatrix bitMatrix) { }

	// RVA: 0x8E80FE8 Offset: 0x8E80FE8 VA: 0x8E80FE8
	private static ResultPoint[] findVertices(BitMatrix matrix, int startRow, int startColumn) { }

	// RVA: 0x8E8186C Offset: 0x8E8186C VA: 0x8E8186C
	private static void copyToResult(ResultPoint[] result, ResultPoint[] tmpResult, int[] destinationIndexes) { }

	// RVA: 0x8E81254 Offset: 0x8E81254 VA: 0x8E81254
	private static ResultPoint[] findRowsWithPattern(BitMatrix matrix, int height, int width, int startRow, int startColumn, int minHeight, int[] pattern) { }

	// RVA: 0x8E81964 Offset: 0x8E81964 VA: 0x8E81964
	private static int[] findGuardPattern(BitMatrix matrix, int column, int row, int width, int[] pattern, int[] counters) { }

	// RVA: 0x8E81D6C Offset: 0x8E81D6C VA: 0x8E81D6C
	private static int patternMatchVariance(int[] counters, int[] pattern) { }

	// RVA: 0x8E81ED8 Offset: 0x8E81ED8 VA: 0x8E81ED8
	private static void .cctor() { }
}
