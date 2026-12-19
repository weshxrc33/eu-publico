// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
internal static class PDF417ErrorCorrection // TypeDefIndex: 42950
{

	// Fields
	private static readonly int[][] EC_COEFFICIENTS; // 0x0

	// Methods

	// RVA: 0x8E84498 Offset: 0x8E84498 VA: 0x8E84498
	internal static int getErrorCorrectionCodewordCount(int errorCorrectionLevel) { }

	// RVA: 0x8E84378 Offset: 0x8E84378 VA: 0x8E84378
	internal static int getErrorCorrectionLevel(int errorCorrectionLevel, int sourceCodeWords) { }

	// RVA: 0x8E85270 Offset: 0x8E85270 VA: 0x8E85270
	internal static int getRecommendedMinimumErrorCorrectionLevel(int n) { }

	// RVA: 0x8E849B4 Offset: 0x8E849B4 VA: 0x8E849B4
	internal static string generateErrorCorrection(string dataCodewords, int errorCorrectionLevel) { }

	// RVA: 0x8E85304 Offset: 0x8E85304 VA: 0x8E85304
	private static void .cctor() { }
}
