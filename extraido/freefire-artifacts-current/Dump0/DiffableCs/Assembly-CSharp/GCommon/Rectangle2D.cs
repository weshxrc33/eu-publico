// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class Rectangle2D : IShape2D // TypeDefIndex: 38840
{

	// Fields
	private Vector3 m_Position; // 0x10
	private float m_HalfLength; // 0x1C
	private float m_HalfWidth; // 0x20

	// Methods

	// RVA: 0x7170668 Offset: 0x7170668 VA: 0x7170668
	public void .ctor(Vector3 pos, float length, float width) { }

	// RVA: 0x71706C8 Offset: 0x71706C8 VA: 0x71706C8
	public void .ctor(Vector3 leftBottom, Vector3 rightTop) { }

	// RVA: 0x7170750 Offset: 0x7170750 VA: 0x7170750 Slot: 4
	public Vector3 GetPosition() { }

	// RVA: 0x717075C Offset: 0x717075C VA: 0x717075C
	public void SetPosition(Vector3 v) { }

	// RVA: 0x7170768 Offset: 0x7170768 VA: 0x7170768
	public void UpdateSize(float length, float width) { }

	// RVA: 0x717077C Offset: 0x717077C VA: 0x717077C Slot: 6
	public Vector3 GetSize() { }

	// RVA: 0x7170790 Offset: 0x7170790 VA: 0x7170790 Slot: 5
	public Vector3 GetCenter() { }

	// RVA: 0x717079C Offset: 0x717079C VA: 0x717079C Slot: 7
	public bool IsPointInside(Vector3 v, float margin = 0) { }

	// RVA: 0x7170808 Offset: 0x7170808 VA: 0x7170808 Slot: 8
	public Vector3 GetRandomPoint(float margin = 0) { }

	// RVA: 0x7170880 Offset: 0x7170880 VA: 0x7170880 Slot: 9
	public Vector3 ClampPoint(Vector3 v, float margin = 0) { }
}
