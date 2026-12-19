// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS
public sealed class RSS14Reader : AbstractRSSReader // TypeDefIndex: 42999
{

	// Fields
	private static readonly int[] OUTSIDE_EVEN_TOTAL_SUBSET; // 0x0
	private static readonly int[] INSIDE_ODD_TOTAL_SUBSET; // 0x8
	private static readonly int[] OUTSIDE_GSUM; // 0x10
	private static readonly int[] INSIDE_GSUM; // 0x18
	private static readonly int[] OUTSIDE_ODD_WIDEST; // 0x20
	private static readonly int[] INSIDE_ODD_WIDEST; // 0x28
	private static readonly int[][] FINDER_PATTERNS; // 0x30
	private readonly List<Pair> possibleLeftPairs; // 0x40
	private readonly List<Pair> possibleRightPairs; // 0x48

	// Methods

	// RVA: 0x8EA3EE8 Offset: 0x8EA3EE8 VA: 0x8EA3EE8
	public void .ctor() { }

	// RVA: 0x8EAE294 Offset: 0x8EAE294 VA: 0x8EAE294 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EAE81C Offset: 0x8EAE81C VA: 0x8EAE81C
	private static void addOrTally(IList<Pair> possiblePairs, Pair pair) { }

	// RVA: 0x8EAF0B0 Offset: 0x8EAF0B0 VA: 0x8EAF0B0 Slot: 7
	public override void reset() { }

	// RVA: 0x8EAEC70 Offset: 0x8EAEC70 VA: 0x8EAEC70
	private static Result constructResult(Pair leftPair, Pair rightPair) { }

	// RVA: 0x8EAEBE4 Offset: 0x8EAEBE4 VA: 0x8EAEBE4
	private static bool checkChecksum(Pair leftPair, Pair rightPair) { }

	// RVA: 0x8EAE520 Offset: 0x8EAE520 VA: 0x8EAE520
	private Pair decodePair(BitArray row, bool right, int rowNumber, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EAF5E8 Offset: 0x8EAF5E8 VA: 0x8EAF5E8
	private DataCharacter decodeDataCharacter(BitArray row, FinderPattern pattern, bool outsideChar) { }

	// RVA: 0x8EAF150 Offset: 0x8EAF150 VA: 0x8EAF150
	private int[] findFinderPattern(BitArray row, bool rightFinderPattern) { }

	// RVA: 0x8EAF38C Offset: 0x8EAF38C VA: 0x8EAF38C
	private FinderPattern parseFoundFinderPattern(BitArray row, int rowNumber, bool right, int[] startEnd) { }

	// RVA: 0x8EAFBE0 Offset: 0x8EAFBE0 VA: 0x8EAFBE0
	private bool adjustOddEvenCounts(bool outsideChar, int numModules) { }

	// RVA: 0x8EB034C Offset: 0x8EB034C VA: 0x8EB034C
	private static void .cctor() { }
}
