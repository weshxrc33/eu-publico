// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public static class MatrixUtil // TypeDefIndex: 42919
{

	// Fields
	private static readonly int[][] POSITION_DETECTION_PATTERN; // 0x0
	private static readonly int[][] POSITION_ADJUSTMENT_PATTERN; // 0x8
	private static readonly int[][] POSITION_ADJUSTMENT_PATTERN_COORDINATE_TABLE; // 0x10
	private static readonly int[][] TYPE_INFO_COORDINATES; // 0x18

	// Methods

	// RVA: 0x8E6DCDC Offset: 0x8E6DCDC VA: 0x8E6DCDC
	public static void clearMatrix(ByteMatrix matrix) { }

	// RVA: 0x8E6C6D0 Offset: 0x8E6C6D0 VA: 0x8E6C6D0
	public static void buildMatrix(BitArray dataBits, ErrorCorrectionLevel ecLevel, Version version, int maskPattern, ByteMatrix matrix) { }

	// RVA: 0x8E6DD78 Offset: 0x8E6DD78 VA: 0x8E6DD78
	public static void embedBasicPatterns(Version version, ByteMatrix matrix) { }

	// RVA: 0x8E6DDF8 Offset: 0x8E6DDF8 VA: 0x8E6DDF8
	public static void embedTypeInfo(ErrorCorrectionLevel ecLevel, int maskPattern, ByteMatrix matrix) { }

	// RVA: 0x8E6E020 Offset: 0x8E6E020 VA: 0x8E6E020
	public static void maybeEmbedVersionInfo(Version version, ByteMatrix matrix) { }

	// RVA: 0x8E6E2AC Offset: 0x8E6E2AC VA: 0x8E6E2AC
	public static void embedDataBits(BitArray dataBits, int maskPattern, ByteMatrix matrix) { }

	// RVA: 0x8E6F508 Offset: 0x8E6F508 VA: 0x8E6F508
	public static int findMSBSet(int value_Renamed) { }

	// RVA: 0x8E6F520 Offset: 0x8E6F520 VA: 0x8E6F520
	public static int calculateBCHCode(int value, int poly) { }

	// RVA: 0x8E6F020 Offset: 0x8E6F020 VA: 0x8E6F020
	public static void makeTypeInfoBits(ErrorCorrectionLevel ecLevel, int maskPattern, BitArray bits) { }

	// RVA: 0x8E6F32C Offset: 0x8E6F32C VA: 0x8E6F32C
	public static void makeVersionInfoBits(Version version, BitArray bits) { }

	// RVA: 0x8E6F4FC Offset: 0x8E6F4FC VA: 0x8E6F4FC
	private static bool isEmpty(int value) { }

	// RVA: 0x8E6EE70 Offset: 0x8E6EE70 VA: 0x8E6EE70
	private static void embedTimingPatterns(ByteMatrix matrix) { }

	// RVA: 0x8E6EC00 Offset: 0x8E6EC00 VA: 0x8E6EC00
	private static void embedDarkDotAtLeftBottomCorner(ByteMatrix matrix) { }

	// RVA: 0x8E6F64C Offset: 0x8E6F64C VA: 0x8E6F64C
	private static void embedHorizontalSeparationPattern(int xStart, int yStart, ByteMatrix matrix) { }

	// RVA: 0x8E6F7A0 Offset: 0x8E6F7A0 VA: 0x8E6F7A0
	private static void embedVerticalSeparationPattern(int xStart, int yStart, ByteMatrix matrix) { }

	// RVA: 0x8E6FC00 Offset: 0x8E6FC00 VA: 0x8E6FC00
	private static void embedPositionAdjustmentPattern(int xStart, int yStart, ByteMatrix matrix) { }

	// RVA: 0x8E6FEB8 Offset: 0x8E6FEB8 VA: 0x8E6FEB8
	private static void embedPositionDetectionPattern(int xStart, int yStart, ByteMatrix matrix) { }

	// RVA: 0x8E6EAB4 Offset: 0x8E6EAB4 VA: 0x8E6EAB4
	private static void embedPositionDetectionPatternsAndSeparators(ByteMatrix matrix) { }

	// RVA: 0x8E6EC9C Offset: 0x8E6EC9C VA: 0x8E6EC9C
	private static void maybeEmbedPositionAdjustmentPatterns(Version version, ByteMatrix matrix) { }

	// RVA: 0x8E70234 Offset: 0x8E70234 VA: 0x8E70234
	private static void .cctor() { }
}
