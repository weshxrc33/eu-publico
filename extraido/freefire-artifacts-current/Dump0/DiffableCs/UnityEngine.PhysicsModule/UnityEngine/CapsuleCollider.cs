// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/CapsuleCollider.h")]
[RequiredByNativeCode]
public class CapsuleCollider : Collider // TypeDefIndex: 43966
{

	// Properties
	public Vector3 center { get; set; }
	public float radius { get; set; }
	public float height { get; set; }
	public int direction { get; set; }

	// Methods

	// RVA: 0x8E2447C Offset: 0x8E2447C VA: 0x8E2447C
	public Vector3 get_center() { }

	// RVA: 0x8E24544 Offset: 0x8E24544 VA: 0x8E24544
	public void set_center(Vector3 value) { }

	// RVA: 0x8E2461C Offset: 0x8E2461C VA: 0x8E2461C
	public float get_radius() { }

	// RVA: 0x8E2466C Offset: 0x8E2466C VA: 0x8E2466C
	public void set_radius(float value) { }

	// RVA: 0x8E246D0 Offset: 0x8E246D0 VA: 0x8E246D0
	public float get_height() { }

	// RVA: 0x8E24720 Offset: 0x8E24720 VA: 0x8E24720
	public void set_height(float value) { }

	// RVA: 0x8E24784 Offset: 0x8E24784 VA: 0x8E24784
	public int get_direction() { }

	// RVA: 0x8E247D4 Offset: 0x8E247D4 VA: 0x8E247D4
	public void set_direction(int value) { }

	// RVA: 0x8E24838 Offset: 0x8E24838 VA: 0x8E24838
	internal Vector2 GetGlobalExtents() { }

	// RVA: 0x8E248F8 Offset: 0x8E248F8 VA: 0x8E248F8
	internal Matrix4x4 CalculateTransform() { }

	// RVA: 0x8E249D8 Offset: 0x8E249D8 VA: 0x8E249D8
	public void .ctor() { }

	// RVA: 0x8E244E0 Offset: 0x8E244E0 VA: 0x8E244E0
	private void get_center_Injected(out Vector3 ret) { }

	// RVA: 0x8E245B8 Offset: 0x8E245B8 VA: 0x8E245B8
	private void set_center_Injected(ref Vector3 value) { }

	// RVA: 0x8E24894 Offset: 0x8E24894 VA: 0x8E24894
	private void GetGlobalExtents_Injected(out Vector2 ret) { }

	// RVA: 0x8E24974 Offset: 0x8E24974 VA: 0x8E24974
	private void CalculateTransform_Injected(out Matrix4x4 ret) { }
}
