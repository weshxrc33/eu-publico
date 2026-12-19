// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Triangulator // TypeDefIndex: 41926
{

	// Fields
	private readonly ExposedList<ExposedList<float>> convexPolygons; // 0x10
	private readonly ExposedList<ExposedList<int>> convexPolygonsIndices; // 0x18
	private readonly ExposedList<int> indicesArray; // 0x20
	private readonly ExposedList<bool> isConcaveArray; // 0x28
	private readonly ExposedList<int> triangles; // 0x30
	private readonly Pool<ExposedList<float>> polygonPool; // 0x38
	private readonly Pool<ExposedList<int>> polygonIndicesPool; // 0x40

	// Methods

	// RVA: 0x1426950 Offset: 0x1426950 VA: 0x1426950
	public ExposedList<int> Triangulate(ExposedList<float> verticesArray) { }

	// RVA: 0x1426FE8 Offset: 0x1426FE8 VA: 0x1426FE8
	public ExposedList<ExposedList<float>> Decompose(ExposedList<float> verticesArray, ExposedList<int> triangles) { }

	// RVA: 0x143A5C0 Offset: 0x143A5C0 VA: 0x143A5C0
	private static bool IsConcave(int index, int vertexCount, float[] vertices, int[] indices) { }

	// RVA: 0x143A6C4 Offset: 0x143A6C4 VA: 0x143A6C4
	private static bool PositiveArea(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y) { }

	// RVA: 0x143A6F0 Offset: 0x143A6F0 VA: 0x143A6F0
	private static int Winding(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y) { }

	// RVA: 0x1428B94 Offset: 0x1428B94 VA: 0x1428B94
	public void .ctor() { }
}
