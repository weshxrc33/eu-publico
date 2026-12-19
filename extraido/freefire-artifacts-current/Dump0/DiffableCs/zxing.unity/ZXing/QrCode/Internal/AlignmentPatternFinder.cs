// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
internal sealed class AlignmentPatternFinder // TypeDefIndex: 42909
{

	// Fields
	private readonly BitMatrix image; // 0x10
	private readonly IList<AlignmentPattern> possibleCenters; // 0x18
	private readonly int startX; // 0x20
	private readonly int startY; // 0x24
	private readonly int width; // 0x28
	private readonly int height; // 0x2C
	private readonly float moduleSize; // 0x30
	private readonly int[] crossCheckStateCount; // 0x38
	private readonly ResultPointCallback resultPointCallback; // 0x40

	// Methods

	// RVA: 0x8E643FC Offset: 0x8E643FC VA: 0x8E643FC
	internal void .ctor(BitMatrix image, int startX, int startY, int width, int height, float moduleSize, ResultPointCallback resultPointCallback) { }

	// RVA: 0x8E64524 Offset: 0x8E64524 VA: 0x8E64524
	internal AlignmentPattern find() { }

	// RVA: 0x8E65090 Offset: 0x8E65090 VA: 0x8E65090
	private static Nullable<float> centerFromEnd(int[] stateCount, int end) { }

	// RVA: 0x8E648D8 Offset: 0x8E648D8 VA: 0x8E648D8
	private bool foundPatternCross(int[] stateCount) { }

	// RVA: 0x8E65160 Offset: 0x8E65160 VA: 0x8E65160
	private Nullable<float> crossCheckVertical(int startI, int centerJ, int maxCount, int originalStateCountTotal) { }

	// RVA: 0x8E64A58 Offset: 0x8E64A58 VA: 0x8E64A58
	private AlignmentPattern handlePossibleCenter(int[] stateCount, int i, int j) { }
}
