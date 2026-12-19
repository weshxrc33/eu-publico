// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Encoder
public static class ErrorCorrection // TypeDefIndex: 43041
{

	// Fields
	private static readonly int[] FACTOR_SETS; // 0x0
	private static readonly int[][] FACTORS; // 0x8
	private static readonly int[] LOG; // 0x10
	private static readonly int[] ALOG; // 0x18

	// Methods

	// RVA: 0x8ECC308 Offset: 0x8ECC308 VA: 0x8ECC308
	private static void .cctor() { }

	// RVA: 0x8EC7370 Offset: 0x8EC7370 VA: 0x8EC7370
	public static string encodeECC200(string codewords, SymbolInfo symbolInfo) { }

	// RVA: 0x8ECC994 Offset: 0x8ECC994 VA: 0x8ECC994
	private static string createECCBlock(string codewords, int numECWords) { }
}
