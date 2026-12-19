// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded
public sealed class RSSExpandedReader : AbstractRSSReader // TypeDefIndex: 43004
{

	// Fields
	private static readonly int[] SYMBOL_WIDEST; // 0x0
	private static readonly int[] EVEN_TOTAL_SUBSET; // 0x8
	private static readonly int[] GSUM; // 0x10
	private static readonly int[][] FINDER_PATTERNS; // 0x18
	private static readonly int[][] WEIGHTS; // 0x20
	private static readonly int[][] FINDER_PATTERN_SEQUENCES; // 0x28
	private readonly List<ExpandedPair> pairs; // 0x40
	private readonly List<ExpandedRow> rows; // 0x48
	private readonly int[] startEnd; // 0x50
	private bool startFromEven; // 0x58

	// Methods

	// RVA: 0x8EB1628 Offset: 0x8EB1628 VA: 0x8EB1628 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EB1BD0 Offset: 0x8EB1BD0 VA: 0x8EB1BD0 Slot: 7
	public override void reset() { }

	// RVA: 0x8EB16F0 Offset: 0x8EB16F0 VA: 0x8EB16F0
	internal bool decodeRow2pairs(int rowNumber, BitArray row) { }

	// RVA: 0x8EB2514 Offset: 0x8EB2514 VA: 0x8EB2514
	private List<ExpandedPair> checkRows(bool reverse) { }

	// RVA: 0x8EB2680 Offset: 0x8EB2680 VA: 0x8EB2680
	private List<ExpandedPair> checkRows(List<ExpandedRow> collectedRows, int currentRow) { }

	// RVA: 0x8EB2048 Offset: 0x8EB2048 VA: 0x8EB2048
	private static bool isValidSequence(List<ExpandedPair> pairs, bool complete) { }

	// RVA: 0x8EB2930 Offset: 0x8EB2930 VA: 0x8EB2930
	private static bool mayFollow(List<ExpandedPair> pairs, int value) { }

	// RVA: 0x8EB22A0 Offset: 0x8EB22A0 VA: 0x8EB22A0
	private void storeRow(int rowNumber) { }

	// RVA: 0x8EB3210 Offset: 0x8EB3210 VA: 0x8EB3210
	private static void removePartialRows(List<ExpandedPair> pairs, List<ExpandedRow> rows) { }

	// RVA: 0x8EB2AF4 Offset: 0x8EB2AF4 VA: 0x8EB2AF4
	private static bool isPartialRow(IEnumerable<ExpandedPair> pairs, IEnumerable<ExpandedRow> rows) { }

	// RVA: 0x8EB1920 Offset: 0x8EB1920 VA: 0x8EB1920
	internal static Result constructResult(List<ExpandedPair> pairs) { }

	// RVA: 0x8EB1EF8 Offset: 0x8EB1EF8 VA: 0x8EB1EF8
	private bool checkChecksum() { }

	// RVA: 0x8EB3494 Offset: 0x8EB3494 VA: 0x8EB3494
	private static int getNextSecondBar(BitArray row, int initialPos) { }

	// RVA: 0x8EB1C7C Offset: 0x8EB1C7C VA: 0x8EB1C7C
	internal ExpandedPair retrieveNextPair(BitArray row, List<ExpandedPair> previousPairs, int rowNumber) { }

	// RVA: 0x8EB350C Offset: 0x8EB350C VA: 0x8EB350C
	private bool findNextPair(BitArray row, List<ExpandedPair> previousPairs, int forcedOffset) { }

	// RVA: 0x8EB43B4 Offset: 0x8EB43B4 VA: 0x8EB43B4
	private static void reverseCounters(int[] counters) { }

	// RVA: 0x8EB38E4 Offset: 0x8EB38E4 VA: 0x8EB38E4
	private FinderPattern parseFoundFinderPattern(BitArray row, int rowNumber, bool oddPattern, List<ExpandedPair> previousPairs) { }

	// RVA: 0x8EB3C50 Offset: 0x8EB3C50 VA: 0x8EB3C50
	internal DataCharacter decodeDataCharacter(BitArray row, FinderPattern pattern, bool isOddPattern, bool leftChar) { }

	// RVA: 0x8EB4800 Offset: 0x8EB4800 VA: 0x8EB4800
	private static bool isNotA1left(FinderPattern pattern, bool isOddPattern, bool leftChar) { }

	// RVA: 0x8EB4424 Offset: 0x8EB4424 VA: 0x8EB4424
	private bool adjustOddEvenCounts(int numModules) { }

	// RVA: 0x8EA3FB8 Offset: 0x8EA3FB8 VA: 0x8EA3FB8
	public void .ctor() { }

	// RVA: 0x8EB4828 Offset: 0x8EB4828 VA: 0x8EB4828
	private static void .cctor() { }
}
