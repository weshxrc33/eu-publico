// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
public class PCTrail : IDisposable // TypeDefIndex: 39493
{

	// Fields
	public CircularBuffer<PCTrailPoint> Points; // 0x10
	public Mesh Mesh; // 0x18
	public List<Vector3> verticies; // 0x20
	public List<Vector3> normals; // 0x28
	public List<Vector2> uvs; // 0x30
	public List<Color> colors; // 0x38
	public int[] indicies; // 0x40
	public int activePointCount; // 0x48
	public bool IsActiveTrail; // 0x4C

	// Methods

	// RVA: 0x7319F44 Offset: 0x7319F44 VA: 0x7319F44
	public void .ctor(int numPoints) { }

	// RVA: 0x731AED0 Offset: 0x731AED0 VA: 0x731AED0 Slot: 4
	public void Dispose() { }
}
