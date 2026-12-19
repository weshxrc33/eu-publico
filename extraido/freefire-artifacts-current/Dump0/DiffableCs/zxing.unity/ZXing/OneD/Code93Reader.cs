// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class Code93Reader : OneDReader // TypeDefIndex: 42968
{

	// Fields
	private static readonly char[] ALPHABET; // 0x0
	internal static readonly int[] CHARACTER_ENCODINGS; // 0x8
	internal static readonly int ASTERISK_ENCODING; // 0x10
	private readonly StringBuilder decodeRowResult; // 0x10
	private readonly int[] counters; // 0x18

	// Methods

	// RVA: 0x8E943EC Offset: 0x8E943EC VA: 0x8E943EC
	public void .ctor() { }

	// RVA: 0x8E944BC Offset: 0x8E944BC VA: 0x8E944BC Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E94AA4 Offset: 0x8E94AA4 VA: 0x8E94AA4
	private int[] findAsteriskPattern(BitArray row) { }

	// RVA: 0x8E94D0C Offset: 0x8E94D0C VA: 0x8E94D0C
	private static int toPattern(int[] counters) { }

	// RVA: 0x8E94E98 Offset: 0x8E94E98 VA: 0x8E94E98
	private static bool patternToChar(int pattern, out char c) { }

	// RVA: 0x8E95080 Offset: 0x8E95080 VA: 0x8E95080
	private static string decodeExtended(StringBuilder encoded) { }

	// RVA: 0x8E94FB8 Offset: 0x8E94FB8 VA: 0x8E94FB8
	private static bool checkChecksums(StringBuilder result) { }

	// RVA: 0x8E952D0 Offset: 0x8E952D0 VA: 0x8E952D0
	private static bool checkOneChecksum(StringBuilder result, int checkPosition, int weightMax) { }

	// RVA: 0x8E95430 Offset: 0x8E95430 VA: 0x8E95430
	private static void .cctor() { }
}
