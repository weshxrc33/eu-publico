// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class ITFReader : OneDReader // TypeDefIndex: 42975
{

	// Fields
	private static readonly int MAX_AVG_VARIANCE; // 0x0
	private static readonly int MAX_INDIVIDUAL_VARIANCE; // 0x4
	private static readonly int[] DEFAULT_ALLOWED_LENGTHS; // 0x8
	private int narrowLineWidth; // 0x10
	private static readonly int[] START_PATTERN; // 0x10
	private static readonly int[][] END_PATTERN_REVERSED; // 0x18
	internal static int[][] PATTERNS; // 0x20

	// Methods

	// RVA: 0x8E9C1E0 Offset: 0x8E9C1E0 VA: 0x8E9C1E0 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E9CBC4 Offset: 0x8E9CBC4 VA: 0x8E9CBC4
	private static bool decodeMiddle(BitArray row, int payloadStart, int payloadEnd, StringBuilder resultString) { }

	// RVA: 0x8E9C82C Offset: 0x8E9C82C VA: 0x8E9C82C
	private int[] decodeStart(BitArray row) { }

	// RVA: 0x8E9D5E0 Offset: 0x8E9D5E0 VA: 0x8E9D5E0
	private bool validateQuietZone(BitArray row, int startPattern) { }

	// RVA: 0x8E9D308 Offset: 0x8E9D308 VA: 0x8E9D308
	private static int skipWhiteSpace(BitArray row) { }

	// RVA: 0x8E9C9C8 Offset: 0x8E9C9C8 VA: 0x8E9C9C8
	private int[] decodeEnd(BitArray row) { }

	// RVA: 0x8E9D340 Offset: 0x8E9D340 VA: 0x8E9D340
	private static int[] findGuardPattern(BitArray row, int rowOffset, int[] pattern) { }

	// RVA: 0x8E9D148 Offset: 0x8E9D148 VA: 0x8E9D148
	private static bool decodeDigit(int[] counters, out int bestMatch) { }

	// RVA: 0x8E9D8E0 Offset: 0x8E9D8E0 VA: 0x8E9D8E0
	public void .ctor() { }

	// RVA: 0x8E9D980 Offset: 0x8E9D980 VA: 0x8E9D980
	private static void .cctor() { }
}
