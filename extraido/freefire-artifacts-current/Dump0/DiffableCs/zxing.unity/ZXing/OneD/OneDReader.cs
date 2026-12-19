// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public abstract class OneDReader : Reader // TypeDefIndex: 42982
{

	// Fields
	protected static int INTEGER_MATH_SHIFT; // 0x0
	protected static int PATTERN_MATCH_RESULT_SCALE_FACTOR; // 0x4

	// Methods

	// RVA: 0x8EA58D0 Offset: 0x8EA58D0 VA: 0x8EA58D0 Slot: 6
	public virtual Result decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EA5CF0 Offset: 0x8EA5CF0 VA: 0x8EA5CF0 Slot: 7
	public virtual void reset() { }

	// RVA: 0x8EA5CF4 Offset: 0x8EA5CF4 VA: 0x8EA5CF4 Slot: 8
	protected virtual Result doDecode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E9D0CC Offset: 0x8E9D0CC VA: 0x8E9D0CC
	protected static bool recordPattern(BitArray row, int start, int[] counters) { }

	// RVA: 0x8E9FCCC Offset: 0x8E9FCCC VA: 0x8E9FCCC
	protected static bool recordPattern(BitArray row, int start, int[] counters, int numCounters) { }

	// RVA: 0x8EA65F4 Offset: 0x8EA65F4 VA: 0x8EA65F4
	protected static bool recordPatternInReverse(BitArray row, int start, int[] counters) { }

	// RVA: 0x8E9D688 Offset: 0x8E9D688 VA: 0x8E9D688
	protected static int patternMatchVariance(int[] counters, int[] pattern, int maxIndividualVariance) { }

	//  Slot: 9
	public abstract Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints);

	// RVA: 0x8E9D978 Offset: 0x8E9D978 VA: 0x8E9D978
	protected void .ctor() { }

	// RVA: 0x8EA6738 Offset: 0x8EA6738 VA: 0x8EA6738
	private static void .cctor() { }
}
