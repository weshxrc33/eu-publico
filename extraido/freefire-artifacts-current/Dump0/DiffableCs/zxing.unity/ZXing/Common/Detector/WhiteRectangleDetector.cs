// Dll : zxing.unity.dll
// Namespace: ZXing.Common.Detector
public sealed class WhiteRectangleDetector // TypeDefIndex: 43087
{

	// Fields
	private readonly BitMatrix image; // 0x10
	private readonly int height; // 0x18
	private readonly int width; // 0x1C
	private readonly int leftInit; // 0x20
	private readonly int rightInit; // 0x24
	private readonly int downInit; // 0x28
	private readonly int upInit; // 0x2C

	// Methods

	// RVA: 0x8EECAB0 Offset: 0x8EECAB0 VA: 0x8EECAB0
	public static WhiteRectangleDetector Create(BitMatrix image) { }

	// RVA: 0x8EECC34 Offset: 0x8EECC34 VA: 0x8EECC34
	public static WhiteRectangleDetector Create(BitMatrix image, int initSize, int x, int y) { }

	// RVA: 0x8EECBA8 Offset: 0x8EECBA8 VA: 0x8EECBA8
	internal void .ctor(BitMatrix image) { }

	// RVA: 0x8EECCFC Offset: 0x8EECCFC VA: 0x8EECCFC
	internal void .ctor(BitMatrix image, int initSize, int x, int y) { }

	// RVA: 0x8EECD84 Offset: 0x8EECD84 VA: 0x8EECD84
	public ResultPoint[] detect() { }

	// RVA: 0x8EED3A0 Offset: 0x8EED3A0 VA: 0x8EED3A0
	private ResultPoint getBlackPointOnSegment(float aX, float aY, float bX, float bY) { }

	// RVA: 0x8EED664 Offset: 0x8EED664 VA: 0x8EED664
	private ResultPoint[] centerEdges(ResultPoint y, ResultPoint z, ResultPoint x, ResultPoint t) { }

	// RVA: 0x8EED2EC Offset: 0x8EED2EC VA: 0x8EED2EC
	private bool containsBlackPoint(int a, int b, int fixed, bool horizontal) { }
}
