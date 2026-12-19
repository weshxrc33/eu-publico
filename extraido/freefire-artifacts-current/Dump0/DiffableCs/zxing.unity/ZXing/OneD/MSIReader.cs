// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class MSIReader : OneDReader // TypeDefIndex: 42977
{

	// Fields
	internal static string ALPHABET_STRING; // 0x0
	private static readonly char[] ALPHABET; // 0x8
	internal static int[] CHARACTER_ENCODINGS; // 0x10
	private readonly bool usingCheckDigit; // 0x10
	private readonly StringBuilder decodeRowResult; // 0x18
	private readonly int[] counters; // 0x20
	private int averageCounterWidth; // 0x28
	private static readonly int[] doubleAndCrossSum; // 0x18

	// Methods

	// RVA: 0x8E9F228 Offset: 0x8E9F228 VA: 0x8E9F228
	public void .ctor(bool usingCheckDigit) { }

	// RVA: 0x8E9F308 Offset: 0x8E9F308 VA: 0x8E9F308 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E9FA04 Offset: 0x8E9FA04 VA: 0x8E9FA04
	private int[] findStartPattern(BitArray row, int[] counters) { }

	// RVA: 0x8E9FE94 Offset: 0x8E9FE94 VA: 0x8E9FE94
	private int[] findEndPattern(BitArray row, int rowOffset, int[] counters) { }

	// RVA: 0x8EA0398 Offset: 0x8EA0398 VA: 0x8EA0398
	private void calculateAverageCounterWidth(int[] counters, int patternLength) { }

	// RVA: 0x8EA00C0 Offset: 0x8EA00C0 VA: 0x8EA00C0
	private int toPattern(int[] counters, int patternLength) { }

	// RVA: 0x8EA013C Offset: 0x8EA013C VA: 0x8EA013C
	private static bool patternToChar(int pattern, out char c) { }

	// RVA: 0x8EA025C Offset: 0x8EA025C VA: 0x8EA025C
	private static int CalculateChecksumLuhn(string number) { }

	// RVA: 0x8EA0484 Offset: 0x8EA0484 VA: 0x8EA0484
	private static void .cctor() { }
}
