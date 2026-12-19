// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public class Detector // TypeDefIndex: 42910
{

	// Fields
	private readonly BitMatrix image; // 0x10
	private ResultPointCallback resultPointCallback; // 0x18

	// Methods

	// RVA: 0x8E65400 Offset: 0x8E65400 VA: 0x8E65400
	public void .ctor(BitMatrix image) { }

	// RVA: 0x8E65434 Offset: 0x8E65434 VA: 0x8E65434 Slot: 4
	public virtual DetectorResult detect(IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E65788 Offset: 0x8E65788 VA: 0x8E65788 Slot: 5
	protected internal virtual DetectorResult processFinderPatternInfo(FinderPatternInfo info) { }

	// RVA: 0x8E65F3C Offset: 0x8E65F3C VA: 0x8E65F3C
	private static PerspectiveTransform createTransform(ResultPoint topLeft, ResultPoint topRight, ResultPoint bottomLeft, ResultPoint alignmentPattern, int dimension) { }

	// RVA: 0x8E6619C Offset: 0x8E6619C VA: 0x8E6619C
	private static BitMatrix sampleGrid(BitMatrix image, PerspectiveTransform transform, int dimension) { }

	// RVA: 0x8E65CF4 Offset: 0x8E65CF4 VA: 0x8E65CF4
	private static bool computeDimension(ResultPoint topLeft, ResultPoint topRight, ResultPoint bottomLeft, float moduleSize, out int dimension) { }

	// RVA: 0x8E662A0 Offset: 0x8E662A0 VA: 0x8E662A0 Slot: 6
	protected internal virtual float calculateModuleSize(ResultPoint topLeft, ResultPoint topRight, ResultPoint bottomLeft) { }

	// RVA: 0x8E662F8 Offset: 0x8E662F8 VA: 0x8E662F8
	private float calculateModuleSizeOneWay(ResultPoint pattern, ResultPoint otherPattern) { }

	// RVA: 0x8E664E8 Offset: 0x8E664E8 VA: 0x8E664E8
	private float sizeOfBlackWhiteBlackRunBothWays(int fromX, int fromY, int toX, int toY) { }

	// RVA: 0x8E66644 Offset: 0x8E66644 VA: 0x8E66644
	private float sizeOfBlackWhiteBlackRun(int fromX, int fromY, int toX, int toY) { }

	// RVA: 0x8E65DA0 Offset: 0x8E65DA0 VA: 0x8E65DA0
	protected AlignmentPattern findAlignmentInRegion(float overallEstModuleSize, int estAlignmentX, int estAlignmentY, float allowanceFactor) { }
}
