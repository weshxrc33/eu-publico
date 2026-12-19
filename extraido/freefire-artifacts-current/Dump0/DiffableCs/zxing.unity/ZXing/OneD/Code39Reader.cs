// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class Code39Reader : OneDReader // TypeDefIndex: 42966
{

	// Fields
	internal static string ALPHABET_STRING; // 0x0
	internal static int[] CHARACTER_ENCODINGS; // 0x8
	internal static readonly int ASTERISK_ENCODING; // 0x10
	private readonly bool usingCheckDigit; // 0x10
	private readonly bool extendedMode; // 0x11
	private readonly StringBuilder decodeRowResult; // 0x18
	private readonly int[] counters; // 0x20

	// Methods

	// RVA: 0x8E92448 Offset: 0x8E92448 VA: 0x8E92448
	public void .ctor(bool usingCheckDigit, bool extendedMode) { }

	// RVA: 0x8E92530 Offset: 0x8E92530 VA: 0x8E92530 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E92F74 Offset: 0x8E92F74 VA: 0x8E92F74
	private static int[] findAsteriskPattern(BitArray row, int[] counters) { }

	// RVA: 0x8E93300 Offset: 0x8E93300 VA: 0x8E93300
	private static int toNarrowWidePattern(int[] counters) { }

	// RVA: 0x8E933F0 Offset: 0x8E933F0 VA: 0x8E933F0
	private static bool patternToChar(int pattern, out char c) { }

	// RVA: 0x8E93528 Offset: 0x8E93528 VA: 0x8E93528
	private static string decodeExtended(string encoded) { }

	// RVA: 0x8E93774 Offset: 0x8E93774 VA: 0x8E93774
	private static void .cctor() { }
}
