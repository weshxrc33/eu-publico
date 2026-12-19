// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec.Internal
public sealed class Detector // TypeDefIndex: 43096
{

	// Fields
	private static readonly int[] EXPECTED_CORNER_BITS; // 0x0
	private readonly BitMatrix image; // 0x10
	private bool compact; // 0x18
	private int nbLayers; // 0x1C
	private int nbDataBlocks; // 0x20
	private int nbCenterLayers; // 0x24
	private int shift; // 0x28

	// Methods

	// RVA: 0x8EEDF18 Offset: 0x8EEDF18 VA: 0x8EEDF18
	public void .ctor(BitMatrix image) { }

	// RVA: 0x8EEDF4C Offset: 0x8EEDF4C VA: 0x8EEDF4C
	public AztecDetectorResult detect(bool isMirror) { }

	// RVA: 0x8EF4DB8 Offset: 0x8EF4DB8 VA: 0x8EF4DB8
	private bool extractParameters(ResultPoint[] bullsEyeCorners, out int errorsCorrected) { }

	// RVA: 0x8EF58EC Offset: 0x8EF58EC VA: 0x8EF58EC
	private static int getRotation(int[] sides, int length) { }

	// RVA: 0x8EF5AF8 Offset: 0x8EF5AF8 VA: 0x8EF5AF8
	private static CorrectedParameter getCorrectedParameterData(long parameterData, bool compact) { }

	// RVA: 0x8EF4894 Offset: 0x8EF4894 VA: 0x8EF4894
	private ResultPoint[] getBullsEyeCorners(Detector.Point pCenter) { }

	// RVA: 0x8EF3F98 Offset: 0x8EF3F98 VA: 0x8EF3F98
	private Detector.Point getMatrixCenter() { }

	// RVA: 0x8EF5410 Offset: 0x8EF5410 VA: 0x8EF5410
	private ResultPoint[] getMatrixCornerPoints(ResultPoint[] bullsEyeCorners) { }

	// RVA: 0x8EF5158 Offset: 0x8EF5158 VA: 0x8EF5158
	private BitMatrix sampleGrid(BitMatrix image, ResultPoint topLeft, ResultPoint topRight, ResultPoint bottomRight, ResultPoint bottomLeft) { }

	// RVA: 0x8EF5624 Offset: 0x8EF5624 VA: 0x8EF5624
	private int sampleLine(ResultPoint p1, ResultPoint p2, int size) { }

	// RVA: 0x8EF5F0C Offset: 0x8EF5F0C VA: 0x8EF5F0C
	private bool isWhiteOrBlackRectangle(Detector.Point p1, Detector.Point p2, Detector.Point p3, Detector.Point p4) { }

	// RVA: 0x8EF68D8 Offset: 0x8EF68D8 VA: 0x8EF68D8
	private int getColor(Detector.Point p1, Detector.Point p2) { }

	// RVA: 0x8EF5CF0 Offset: 0x8EF5CF0 VA: 0x8EF5CF0
	private Detector.Point getFirstDifferent(Detector.Point init, bool color, int dx, int dy) { }

	// RVA: 0x8EF6198 Offset: 0x8EF6198 VA: 0x8EF6198
	private static ResultPoint[] expandSquare(ResultPoint[] cornerPoints, int oldSide, int newSide) { }

	// RVA: 0x8EF6BD4 Offset: 0x8EF6BD4 VA: 0x8EF6BD4
	private bool isValid(int x, int y) { }

	// RVA: 0x8EF54C4 Offset: 0x8EF54C4 VA: 0x8EF54C4
	private bool isValid(ResultPoint point) { }

	// RVA: 0x8EF5E84 Offset: 0x8EF5E84 VA: 0x8EF5E84
	private static float distance(Detector.Point a, Detector.Point b) { }

	// RVA: 0x8EF67CC Offset: 0x8EF67CC VA: 0x8EF67CC
	private static float distance(ResultPoint a, ResultPoint b) { }

	// RVA: 0x8EF6784 Offset: 0x8EF6784 VA: 0x8EF6784
	private int getDimension() { }

	// RVA: 0x8EF6C18 Offset: 0x8EF6C18 VA: 0x8EF6C18
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal sealed class Point // TypeDefIndex: 43095
{

	// Fields
	[CompilerGenerated]
	private int <X>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <Y>k__BackingField; // 0x14

	// Properties
	public int X { get; set; }
	public int Y { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8EF6CB4 Offset: 0x8EF6CB4 VA: 0x8EF6CB4
	public int get_X() { }

	[CompilerGenerated]
	// RVA: 0x8EF6CBC Offset: 0x8EF6CBC VA: 0x8EF6CBC
	private void set_X(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EF6CC4 Offset: 0x8EF6CC4 VA: 0x8EF6CC4
	public int get_Y() { }

	[CompilerGenerated]
	// RVA: 0x8EF6CCC Offset: 0x8EF6CCC VA: 0x8EF6CCC
	private void set_Y(int value) { }

	// RVA: 0x8EF670C Offset: 0x8EF670C VA: 0x8EF670C
	public ResultPoint toResultPoint() { }

	// RVA: 0x8EF66D4 Offset: 0x8EF66D4 VA: 0x8EF66D4
	internal void .ctor(int x, int y) { }

	// RVA: 0x8EF6CD4 Offset: 0x8EF6CD4 VA: 0x8EF6CD4 Slot: 3
	public override string ToString() { }
}
