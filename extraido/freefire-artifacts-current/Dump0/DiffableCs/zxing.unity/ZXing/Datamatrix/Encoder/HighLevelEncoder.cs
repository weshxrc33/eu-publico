// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Encoder
internal static class HighLevelEncoder // TypeDefIndex: 43042
{

	// Methods

	// RVA: 0x8ECCF44 Offset: 0x8ECCF44 VA: 0x8ECCF44
	private static char randomize253State(int codewordPosition) { }

	// RVA: 0x8EC6C08 Offset: 0x8EC6C08 VA: 0x8EC6C08
	public static string encodeHighLevel(string msg, SymbolShapeHint shape, Dimension minSize, Dimension maxSize, int defaultEncodation, bool forceC40, Encoding encoding, bool disableEci) { }

	// RVA: 0x8EC84F4 Offset: 0x8EC84F4 VA: 0x8EC84F4
	internal static int lookAheadTest(string msg, int startpos, int currentMode) { }

	// RVA: 0x8ECCF8C Offset: 0x8ECCF8C VA: 0x8ECCF8C
	internal static int lookAheadTestIntern(string msg, int startpos, int currentMode) { }

	// RVA: 0x8ECDF0C Offset: 0x8ECDF0C VA: 0x8ECDF0C
	private static int min(int f1, int f2, int f3, int f4, int f5) { }

	// RVA: 0x8ECE020 Offset: 0x8ECE020 VA: 0x8ECE020
	private static int min(int f1, int f2, int f3, int f4) { }

	// RVA: 0x8ECD840 Offset: 0x8ECD840 VA: 0x8ECD840
	private static int findMinimums(float[] charCounts, int[] intCharCounts, int min, byte[] mins) { }

	// RVA: 0x8ECDE68 Offset: 0x8ECDE68 VA: 0x8ECDE68
	private static int getMinimumCount(byte[] mins) { }

	// RVA: 0x8EC8710 Offset: 0x8EC8710 VA: 0x8EC8710
	internal static bool isDigit(char ch) { }

	// RVA: 0x8EC8700 Offset: 0x8EC8700 VA: 0x8EC8700
	internal static bool isExtendedASCII(char ch) { }

	// RVA: 0x8ECDEB0 Offset: 0x8ECDEB0 VA: 0x8ECDEB0
	internal static bool isNativeC40(char ch) { }

	// RVA: 0x8ECDED8 Offset: 0x8ECDED8 VA: 0x8ECDED8
	internal static bool isNativeText(char ch) { }

	// RVA: 0x8ECD7D4 Offset: 0x8ECD7D4 VA: 0x8ECD7D4
	internal static bool isNativeX12(char ch) { }

	// RVA: 0x8ECE0BC Offset: 0x8ECE0BC VA: 0x8ECE0BC
	internal static bool isX12TermSep(char ch) { }

	// RVA: 0x8ECD830 Offset: 0x8ECD830 VA: 0x8ECD830
	internal static bool isNativeEDIFACT(char ch) { }

	// RVA: 0x8ECDF04 Offset: 0x8ECDF04 VA: 0x8ECDF04
	internal static bool isSpecialB256(char ch) { }

	// RVA: 0x8EC8364 Offset: 0x8EC8364 VA: 0x8EC8364
	public static int determineConsecutiveDigitCount(string msg, int startpos) { }

	// RVA: 0x8ECBD84 Offset: 0x8ECBD84 VA: 0x8ECBD84
	internal static void illegalCharacter(char c) { }
}
