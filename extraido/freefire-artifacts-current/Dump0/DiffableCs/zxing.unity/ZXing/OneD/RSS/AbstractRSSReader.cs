// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS
public abstract class AbstractRSSReader : OneDReader // TypeDefIndex: 42995
{

	// Fields
	private static readonly int MAX_AVG_VARIANCE; // 0x0
	private static readonly int MAX_INDIVIDUAL_VARIANCE; // 0x4
	private readonly int[] decodeFinderCounters; // 0x10
	private readonly int[] dataCharacterCounters; // 0x18
	private readonly float[] oddRoundingErrors; // 0x20
	private readonly float[] evenRoundingErrors; // 0x28
	private readonly int[] oddCounts; // 0x30
	private readonly int[] evenCounts; // 0x38

	// Methods

	// RVA: 0x8EAD82C Offset: 0x8EAD82C VA: 0x8EAD82C
	protected void .ctor() { }

	// RVA: 0x8EAD98C Offset: 0x8EAD98C VA: 0x8EAD98C
	protected int[] getDecodeFinderCounters() { }

	// RVA: 0x8EAD994 Offset: 0x8EAD994 VA: 0x8EAD994
	protected int[] getDataCharacterCounters() { }

	// RVA: 0x8EAD99C Offset: 0x8EAD99C VA: 0x8EAD99C
	protected float[] getOddRoundingErrors() { }

	// RVA: 0x8EAD9A4 Offset: 0x8EAD9A4 VA: 0x8EAD9A4
	protected float[] getEvenRoundingErrors() { }

	// RVA: 0x8EAD9AC Offset: 0x8EAD9AC VA: 0x8EAD9AC
	protected int[] getOddCounts() { }

	// RVA: 0x8EAD9B4 Offset: 0x8EAD9B4 VA: 0x8EAD9B4
	protected int[] getEvenCounts() { }

	// RVA: 0x8EAD9BC Offset: 0x8EAD9BC VA: 0x8EAD9BC
	protected static bool parseFinderValue(int[] counters, int[][] finderPatterns, out int value) { }

	// RVA: 0x8EADAF0 Offset: 0x8EADAF0 VA: 0x8EADAF0
	protected static void increment(int[] array, float[] errors) { }

	// RVA: 0x8EADB80 Offset: 0x8EADB80 VA: 0x8EADB80
	protected static void decrement(int[] array, float[] errors) { }

	// RVA: 0x8EADC10 Offset: 0x8EADC10 VA: 0x8EADC10
	protected static bool isFinderPattern(int[] counters) { }

	// RVA: 0x8EADD6C Offset: 0x8EADD6C VA: 0x8EADD6C
	private static void .cctor() { }
}
