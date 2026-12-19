// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
public class PCTrailPoint // TypeDefIndex: 39494
{

	// Fields
	public Vector3 Forward; // 0x10
	public Vector3 Position; // 0x1C
	public int PointNumber; // 0x28
	private float m_TimeActive; // 0x2C
	private float m_Distance; // 0x30

	// Methods

	// RVA: 0x7319C24 Offset: 0x7319C24 VA: 0x7319C24 Slot: 4
	public virtual void Update(float deltaTime) { }

	// RVA: 0x731B220 Offset: 0x731B220 VA: 0x731B220
	public float TimeActive() { }

	// RVA: 0x731B228 Offset: 0x731B228 VA: 0x731B228
	public void SetTimeActive(float time) { }

	// RVA: 0x731B230 Offset: 0x731B230 VA: 0x731B230
	public void SetDistanceFromStart(float distance) { }

	// RVA: 0x731B238 Offset: 0x731B238 VA: 0x731B238
	public float GetDistanceFromStart() { }

	// RVA: 0x7319C3C Offset: 0x7319C3C VA: 0x7319C3C
	public void .ctor() { }
}
