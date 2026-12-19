// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public abstract class GridSampler // TypeDefIndex: 43076
{

	// Fields
	private static GridSampler gridSampler; // 0x0

	// Properties
	public static GridSampler Instance { get; }

	// Methods

	// RVA: 0x8EE6588 Offset: 0x8EE6588 VA: 0x8EE6588
	public static GridSampler get_Instance() { }

	//  Slot: 4
	public abstract BitMatrix sampleGrid(BitMatrix image, int dimensionX, int dimensionY, float p1ToX, float p1ToY, float p2ToX, float p2ToY, float p3ToX, float p3ToY, float p4ToX, float p4ToY, float p1FromX, float p1FromY, float p2FromX, float p2FromY, float p3FromX, float p3FromY, float p4FromX, float p4FromY);

	// RVA: 0x8EE6604 Offset: 0x8EE6604 VA: 0x8EE6604 Slot: 5
	public virtual BitMatrix sampleGrid(BitMatrix image, int dimensionX, int dimensionY, PerspectiveTransform transform) { }

	// RVA: 0x8EE2F48 Offset: 0x8EE2F48 VA: 0x8EE2F48
	protected internal static bool checkAndNudgePoints(BitMatrix image, float[] points) { }

	// RVA: 0x8EE31E0 Offset: 0x8EE31E0 VA: 0x8EE31E0
	protected void .ctor() { }

	// RVA: 0x8EE6644 Offset: 0x8EE6644 VA: 0x8EE6644
	private static void .cctor() { }
}
