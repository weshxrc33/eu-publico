// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public sealed class PerspectiveTransform // TypeDefIndex: 43080
{

	// Fields
	private float a11; // 0x10
	private float a12; // 0x14
	private float a13; // 0x18
	private float a21; // 0x1C
	private float a22; // 0x20
	private float a23; // 0x24
	private float a31; // 0x28
	private float a32; // 0x2C
	private float a33; // 0x30

	// Methods

	// RVA: 0x8EE89E8 Offset: 0x8EE89E8 VA: 0x8EE89E8
	private void .ctor(float a11, float a21, float a31, float a12, float a22, float a32, float a13, float a23, float a33) { }

	// RVA: 0x8EE287C Offset: 0x8EE287C VA: 0x8EE287C
	public static PerspectiveTransform quadrilateralToQuadrilateral(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, float x0p, float y0p, float x1p, float y1p, float x2p, float y2p, float x3p, float y3p) { }

	// RVA: 0x8EE2EA4 Offset: 0x8EE2EA4 VA: 0x8EE2EA4
	public void transformPoints(float[] points) { }

	// RVA: 0x8EE8A8C Offset: 0x8EE8A8C VA: 0x8EE8A8C
	public static PerspectiveTransform squareToQuadrilateral(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3) { }

	// RVA: 0x8EE8A70 Offset: 0x8EE8A70 VA: 0x8EE8A70
	public static PerspectiveTransform quadrilateralToSquare(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3) { }

	// RVA: 0x8EE8D9C Offset: 0x8EE8D9C VA: 0x8EE8D9C
	internal PerspectiveTransform buildAdjoint() { }

	// RVA: 0x8EE8C00 Offset: 0x8EE8C00 VA: 0x8EE8C00
	internal PerspectiveTransform times(PerspectiveTransform other) { }
}
