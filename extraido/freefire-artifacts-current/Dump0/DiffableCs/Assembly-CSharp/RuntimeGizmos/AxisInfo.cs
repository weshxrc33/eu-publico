// Dll : Assembly-CSharp.dll
// Namespace: RuntimeGizmos
public struct AxisInfo // TypeDefIndex: 1255
{

	// Fields
	public Vector3 Pivot; // 0x0
	public Vector3 DirectionX; // 0xC
	public Vector3 DirectionY; // 0x18
	public Vector3 DirectionZ; // 0x24

	// Methods

	// RVA: 0x1DC681C Offset: 0x1DC681C VA: 0x1DC681C
	public void Set(Transform target, Vector3 pivot, TransformSpace space) { }

	// RVA: 0x1DC6964 Offset: 0x1DC6964 VA: 0x1DC6964
	public Vector3 GetXAxisEnd(float size) { }

	// RVA: 0x1DC69B4 Offset: 0x1DC69B4 VA: 0x1DC69B4
	public Vector3 GetYAxisEnd(float size) { }

	// RVA: 0x1DC6A04 Offset: 0x1DC6A04 VA: 0x1DC6A04
	public Vector3 GetZAxisEnd(float size) { }

	// RVA: 0x1DC6A54 Offset: 0x1DC6A54 VA: 0x1DC6A54
	public Vector3 GetAxisEnd(Vector3 direction, float size) { }
}
