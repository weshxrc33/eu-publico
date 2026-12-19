// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
public struct Plane : IFormattable // TypeDefIndex: 42248
{

	// Fields
	internal const int size = 16;
	private Vector3 m_Normal; // 0x0
	private float m_Distance; // 0xC

	// Properties
	public Vector3 normal { get; }
	public float distance { get; set; }

	// Methods

	// RVA: 0x8D4C3F8 Offset: 0x8D4C3F8 VA: 0x8D4C3F8
	public Vector3 get_normal() { }

	// RVA: 0x8D4C410 Offset: 0x8D4C410 VA: 0x8D4C410
	public float get_distance() { }

	// RVA: 0x8D4C420 Offset: 0x8D4C420 VA: 0x8D4C420
	public void set_distance(float value) { }

	// RVA: 0x8D4C430 Offset: 0x8D4C430 VA: 0x8D4C430
	public void .ctor(Vector3 inNormal, Vector3 inPoint) { }

	// RVA: 0x8D4C670 Offset: 0x8D4C670 VA: 0x8D4C670
	public void .ctor(Vector3 inNormal, float d) { }

	// RVA: 0x8D4C878 Offset: 0x8D4C878 VA: 0x8D4C878
	public void .ctor(Vector3 a, Vector3 b, Vector3 c) { }

	// RVA: 0x8D4CB50 Offset: 0x8D4CB50 VA: 0x8D4CB50
	public void SetNormalAndPosition(Vector3 inNormal, Vector3 inPoint) { }

	// RVA: 0x8D4CD90 Offset: 0x8D4CD90 VA: 0x8D4CD90
	public float GetDistanceToPoint(Vector3 point) { }

	// RVA: 0x8D4CDD8 Offset: 0x8D4CDD8 VA: 0x8D4CDD8
	public bool GetSide(Vector3 point) { }

	// RVA: 0x8D4CE30 Offset: 0x8D4CE30 VA: 0x8D4CE30
	public bool Raycast(Ray ray, out float enter) { }

	// RVA: 0x8D4D048 Offset: 0x8D4D048 VA: 0x8D4D048 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D4D22C Offset: 0x8D4D22C VA: 0x8D4D22C Slot: 4
	public string ToString(string format, IFormatProvider formatProvider) { }
}
