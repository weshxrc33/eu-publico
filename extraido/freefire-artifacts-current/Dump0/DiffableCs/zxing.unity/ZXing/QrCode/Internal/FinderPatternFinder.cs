// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public class FinderPatternFinder // TypeDefIndex: 42913
{

	// Fields
	private static readonly FinderPatternFinder.EstimatedModuleComparator moduleComparator; // 0x0
	private readonly BitMatrix image; // 0x10
	private readonly List<FinderPattern> possibleCenters; // 0x18
	private bool hasSkipped; // 0x20
	private readonly int[] crossCheckStateCount; // 0x28
	private readonly int[] stateCount; // 0x30
	private readonly ResultPointCallback resultPointCallback; // 0x38

	// Methods

	// RVA: 0x8E65678 Offset: 0x8E65678 VA: 0x8E65678
	public void .ctor(BitMatrix image, ResultPointCallback resultPointCallback) { }

	// RVA: 0x8E66B80 Offset: 0x8E66B80 VA: 0x8E66B80 Slot: 4
	internal virtual FinderPatternInfo find(IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E68268 Offset: 0x8E68268 VA: 0x8E68268
	private static Nullable<float> centerFromEnd(int[] stateCount, int end) { }

	// RVA: 0x8E670C4 Offset: 0x8E670C4 VA: 0x8E670C4
	protected internal static bool foundPatternCross(int[] stateCount) { }

	// RVA: 0x8E6833C Offset: 0x8E6833C VA: 0x8E6833C
	protected static bool foundPatternDiagonal(int[] stateCount) { }

	// RVA: 0x8E6706C Offset: 0x8E6706C VA: 0x8E6706C
	protected static void doClearCounts(int[] stateCount) { }

	// RVA: 0x8E67BDC Offset: 0x8E67BDC VA: 0x8E67BDC
	protected static void doShiftCounts2(int[] stateCount) { }

	// RVA: 0x8E68524 Offset: 0x8E68524 VA: 0x8E68524
	private bool crossCheckDiagonal(int centerI, int centerJ) { }

	// RVA: 0x8E68930 Offset: 0x8E68930 VA: 0x8E68930
	private Nullable<float> crossCheckVertical(int startI, int centerJ, int maxCount, int originalStateCountTotal) { }

	// RVA: 0x8E68D30 Offset: 0x8E68D30 VA: 0x8E68D30
	private Nullable<float> crossCheckHorizontal(int startJ, int centerI, int maxCount, int originalStateCountTotal) { }

	// RVA: 0x8E672C4 Offset: 0x8E672C4 VA: 0x8E672C4
	protected bool handlePossibleCenter(int[] stateCount, int i, int j) { }

	// RVA: 0x8E6796C Offset: 0x8E6796C VA: 0x8E6796C
	private int findRowSkip() { }

	// RVA: 0x8E6773C Offset: 0x8E6773C VA: 0x8E6773C
	private bool haveMultiplyConfirmedCenters() { }

	// RVA: 0x8E69170 Offset: 0x8E69170 VA: 0x8E69170
	private static double squaredDistance(FinderPattern a, FinderPattern b) { }

	// RVA: 0x8E67C38 Offset: 0x8E67C38 VA: 0x8E67C38
	private FinderPattern[] selectBestPatterns() { }

	// RVA: 0x8E69234 Offset: 0x8E69234 VA: 0x8E69234
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
private sealed class EstimatedModuleComparator : IComparer<FinderPattern> // TypeDefIndex: 42912
{

	// Methods

	// RVA: 0x8E692BC Offset: 0x8E692BC VA: 0x8E692BC Slot: 4
	public int Compare(FinderPattern center1, FinderPattern center2) { }

	// RVA: 0x8E692B4 Offset: 0x8E692B4 VA: 0x8E692B4
	public void .ctor() { }
}
