// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class Circle2D : IShape2D // TypeDefIndex: 38837
{

	// Fields
	private Vector3 m_Position; // 0x10
	private float m_Radius; // 0x1C

	// Methods

	// RVA: 0x716E05C Offset: 0x716E05C VA: 0x716E05C
	public void .ctor(Vector3 pos, float radius) { }

	// RVA: 0x716E0A8 Offset: 0x716E0A8 VA: 0x716E0A8 Slot: 4
	public Vector3 GetPosition() { }

	// RVA: 0x716E0B4 Offset: 0x716E0B4 VA: 0x716E0B4 Slot: 6
	public Vector3 GetSize() { }

	// RVA: 0x716E0C8 Offset: 0x716E0C8 VA: 0x716E0C8 Slot: 5
	public Vector3 GetCenter() { }

	// RVA: 0x716E0D4 Offset: 0x716E0D4 VA: 0x716E0D4
	public void SetPosition(Vector3 pos) { }

	// RVA: 0x716E0E0 Offset: 0x716E0E0 VA: 0x716E0E0
	public float GetRadius() { }

	// RVA: 0x716E0E8 Offset: 0x716E0E8 VA: 0x716E0E8
	public void SetRadius(float radius) { }

	// RVA: 0x716E0F0 Offset: 0x716E0F0 VA: 0x716E0F0 Slot: 7
	public bool IsPointInside(Vector3 v, float margin = 0) { }

	// RVA: 0x716E128 Offset: 0x716E128 VA: 0x716E128 Slot: 8
	public Vector3 GetRandomPoint(float margin = 0) { }

	// RVA: 0x716E220 Offset: 0x716E220 VA: 0x716E220 Slot: 9
	public Vector3 ClampPoint(Vector3 v, float margin = 0) { }
}
