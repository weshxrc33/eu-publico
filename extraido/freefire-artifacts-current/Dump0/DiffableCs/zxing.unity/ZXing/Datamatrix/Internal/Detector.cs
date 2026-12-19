// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Internal
public sealed class Detector // TypeDefIndex: 43060
{

	// Fields
	private readonly BitMatrix image; // 0x10
	private readonly WhiteRectangleDetector rectangleDetector; // 0x18

	// Methods

	// RVA: 0x8EDBA00 Offset: 0x8EDBA00 VA: 0x8EDBA00
	public void .ctor(BitMatrix image) { }

	// RVA: 0x8EDBA50 Offset: 0x8EDBA50 VA: 0x8EDBA50
	public DetectorResult detect() { }

	// RVA: 0x8EDD1E8 Offset: 0x8EDD1E8 VA: 0x8EDD1E8
	private static ResultPoint shiftPoint(ResultPoint point, ResultPoint to, int div) { }

	// RVA: 0x8EDD330 Offset: 0x8EDD330 VA: 0x8EDD330
	private static ResultPoint moveAway(ResultPoint point, float fromX, float fromY) { }

	// RVA: 0x8EDBD98 Offset: 0x8EDBD98 VA: 0x8EDBD98
	private ResultPoint[] detectSolid1(ResultPoint[] cornerPoints) { }

	// RVA: 0x8EDC218 Offset: 0x8EDC218 VA: 0x8EDC218
	private ResultPoint[] detectSolid2(ResultPoint[] points) { }

	// RVA: 0x8EDC4B0 Offset: 0x8EDC4B0 VA: 0x8EDC4B0
	private ResultPoint correctTopRight(ResultPoint[] points) { }

	// RVA: 0x8EDC838 Offset: 0x8EDC838 VA: 0x8EDC838
	private ResultPoint[] shiftToModuleCenter(ResultPoint[] points) { }

	// RVA: 0x8EDD408 Offset: 0x8EDD408 VA: 0x8EDD408
	private bool isValid(ResultPoint p) { }

	// RVA: 0x8EDCF14 Offset: 0x8EDCF14 VA: 0x8EDCF14
	private static BitMatrix sampleGrid(BitMatrix image, ResultPoint topLeft, ResultPoint bottomLeft, ResultPoint bottomRight, ResultPoint topRight, int dimensionX, int dimensionY) { }

	// RVA: 0x8EDCC58 Offset: 0x8EDCC58 VA: 0x8EDCC58
	private int transitionsBetween(ResultPoint from, ResultPoint to) { }
}
