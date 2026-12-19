// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
public static class PDF417ScanningDecoder // TypeDefIndex: 42941
{

	// Fields
	private static readonly ErrorCorrection errorCorrection; // 0x0

	// Methods

	// RVA: 0x8E7D404 Offset: 0x8E7D404 VA: 0x8E7D404
	public static DecoderResult decode(BitMatrix image, ResultPoint imageTopLeft, ResultPoint imageBottomLeft, ResultPoint imageTopRight, ResultPoint imageBottomRight, int minCodewordWidth, int maxCodewordWidth, Encoding startWithEncoding) { }

	// RVA: 0x8E7E114 Offset: 0x8E7E114 VA: 0x8E7E114
	private static DetectionResult merge(DetectionResultRowIndicatorColumn leftRowIndicatorColumn, DetectionResultRowIndicatorColumn rightRowIndicatorColumn) { }

	// RVA: 0x8E7EE00 Offset: 0x8E7EE00 VA: 0x8E7EE00
	private static BoundingBox adjustBoundingBox(DetectionResultRowIndicatorColumn rowIndicatorColumn) { }

	// RVA: 0x8E7F044 Offset: 0x8E7F044 VA: 0x8E7F044
	private static int getMax(int[] values) { }

	// RVA: 0x8E7ED54 Offset: 0x8E7ED54 VA: 0x8E7ED54
	private static BarcodeMetadata getBarcodeMetadata(DetectionResultRowIndicatorColumn leftRowIndicatorColumn, DetectionResultRowIndicatorColumn rightRowIndicatorColumn) { }

	// RVA: 0x8E7DC18 Offset: 0x8E7DC18 VA: 0x8E7DC18
	private static DetectionResultRowIndicatorColumn getRowIndicatorColumn(BitMatrix image, BoundingBox boundingBox, ResultPoint startPoint, bool leftToRight, int minCodewordWidth, int maxCodewordWidth) { }

	// RVA: 0x8E7F10C Offset: 0x8E7F10C VA: 0x8E7F10C
	private static bool adjustCodewordCount(DetectionResult detectionResult, BarcodeValue[][] barcodeMatrix) { }

	// RVA: 0x8E7E804 Offset: 0x8E7E804 VA: 0x8E7E804
	private static DecoderResult createDecoderResult(DetectionResult detectionResult, Encoding startWithEncoding) { }

	// RVA: 0x8E7F520 Offset: 0x8E7F520 VA: 0x8E7F520
	private static DecoderResult createDecoderResultFromAmbiguousValues(int ecLevel, int[] codewords, int[] erasureArray, int[] ambiguousIndexes, int[][] ambiguousIndexValues, Encoding startWithEncoding) { }

	// RVA: 0x8E7F2E8 Offset: 0x8E7F2E8 VA: 0x8E7F2E8
	private static BarcodeValue[][] createBarcodeMatrix(DetectionResult detectionResult) { }

	// RVA: 0x8E7F9D0 Offset: 0x8E7F9D0 VA: 0x8E7F9D0
	private static bool isValidBarcodeColumn(DetectionResult detectionResult, int barcodeColumn) { }

	// RVA: 0x8E7E290 Offset: 0x8E7E290 VA: 0x8E7E290
	private static int getStartColumn(DetectionResult detectionResult, int barcodeColumn, int imageRow, bool leftToRight) { }

	// RVA: 0x8E7E59C Offset: 0x8E7E59C VA: 0x8E7E59C
	private static Codeword detectCodeword(BitMatrix image, int minColumn, int maxColumn, bool leftToRight, int startColumn, int imageRow, int minCodewordWidth, int maxCodewordWidth) { }

	// RVA: 0x8E7FBDC Offset: 0x8E7FBDC VA: 0x8E7FBDC
	private static int[] getModuleBitCount(BitMatrix image, int minColumn, int maxColumn, bool leftToRight, int startColumn, int imageRow) { }

	// RVA: 0x8E7F2DC Offset: 0x8E7F2DC VA: 0x8E7F2DC
	private static int getNumberOfECCodeWords(int barcodeECLevel) { }

	// RVA: 0x8E7FA0C Offset: 0x8E7FA0C VA: 0x8E7FA0C
	private static int adjustCodewordStartColumn(BitMatrix image, int minColumn, int maxColumn, bool leftToRight, int codewordStartColumn, int imageRow) { }

	// RVA: 0x8E7FD80 Offset: 0x8E7FD80 VA: 0x8E7FD80
	private static bool checkCodewordSkew(int codewordSize, int minCodewordWidth, int maxCodewordWidth) { }

	// RVA: 0x8E7F7C8 Offset: 0x8E7F7C8 VA: 0x8E7F7C8
	private static DecoderResult decodeCodewords(int[] codewords, int ecLevel, int[] erasures, Encoding startWithEncoding) { }

	// RVA: 0x8E7FF10 Offset: 0x8E7FF10 VA: 0x8E7FF10
	private static int correctErrors(int[] codewords, int[] erasures, int numECCodewords) { }

	// RVA: 0x8E80010 Offset: 0x8E80010 VA: 0x8E80010
	private static bool verifyCodewordCount(int[] codewords, int numECCodewords) { }

	// RVA: 0x8E804CC Offset: 0x8E804CC VA: 0x8E804CC
	private static int[] getBitCountForCodeword(int codeword) { }

	// RVA: 0x8E7FD98 Offset: 0x8E7FD98 VA: 0x8E7FD98
	private static int getCodewordBucketNumber(int codeword) { }

	// RVA: 0x8E80580 Offset: 0x8E80580 VA: 0x8E80580
	private static int getCodewordBucketNumber(int[] moduleBitCount) { }

	// RVA: 0x8E805FC Offset: 0x8E805FC VA: 0x8E805FC
	private static void .cctor() { }
}
