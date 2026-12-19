// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class SkeletonClipping // TypeDefIndex: 41915
{

	// Fields
	internal readonly Triangulator triangulator; // 0x10
	internal readonly ExposedList<float> clippingPolygon; // 0x18
	internal readonly ExposedList<float> clipOutput; // 0x20
	internal readonly ExposedList<float> clippedVertices; // 0x28
	internal readonly ExposedList<int> clippedTriangles; // 0x30
	internal readonly ExposedList<float> clippedUVs; // 0x38
	internal readonly ExposedList<float> scratch; // 0x40
	internal ClippingAttachment clipAttachment; // 0x48
	internal ExposedList<ExposedList<float>> clippingPolygons; // 0x50

	// Properties
	public ExposedList<float> ClippedVertices { get; }
	public ExposedList<int> ClippedTriangles { get; }
	public ExposedList<float> ClippedUVs { get; }
	public bool IsClipping { get; }

	// Methods

	// RVA: 0x1426534 Offset: 0x1426534 VA: 0x1426534
	public ExposedList<float> get_ClippedVertices() { }

	// RVA: 0x142653C Offset: 0x142653C VA: 0x142653C
	public ExposedList<int> get_ClippedTriangles() { }

	// RVA: 0x1426544 Offset: 0x1426544 VA: 0x1426544
	public ExposedList<float> get_ClippedUVs() { }

	// RVA: 0x142654C Offset: 0x142654C VA: 0x142654C
	public bool get_IsClipping() { }

	// RVA: 0x142655C Offset: 0x142655C VA: 0x142655C
	public int ClipStart(Slot slot, ClippingAttachment clip) { }

	// RVA: 0x1427AD4 Offset: 0x1427AD4 VA: 0x1427AD4
	public void ClipEnd(Slot slot) { }

	// RVA: 0x1427B04 Offset: 0x1427B04 VA: 0x1427B04
	public void ClipEnd() { }

	// RVA: 0x1427BD0 Offset: 0x1427BD0 VA: 0x1427BD0
	public void ClipTriangles(float[] vertices, int verticesLength, int[] triangles, int trianglesLength, float[] uvs) { }

	// RVA: 0x14283D0 Offset: 0x14283D0 VA: 0x14283D0
	internal bool Clip(float x1, float y1, float x2, float y2, float x3, float y3, ExposedList<float> clippingArea, ExposedList<float> output) { }

	// RVA: 0x1426820 Offset: 0x1426820 VA: 0x1426820
	public static void MakeClockwise(ExposedList<float> polygon) { }

	// RVA: 0x14289C4 Offset: 0x14289C4 VA: 0x14289C4
	public void .ctor() { }
}
