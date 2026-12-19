// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/Collider.h")]
[RequireComponent]
public class Collider : Component // TypeDefIndex: 43963
{

	// Properties
	public bool enabled { get; set; }
	public Rigidbody attachedRigidbody { get; }
	public bool isTrigger { get; set; }
	public Bounds bounds { get; }
	[NativeMethod("Material")]
	public PhysicMaterial sharedMaterial { get; set; }
	public PhysicMaterial material { get; set; }

	// Methods

	// RVA: 0x8E22FB0 Offset: 0x8E22FB0 VA: 0x8E22FB0
	public bool get_enabled() { }

	// RVA: 0x8E23000 Offset: 0x8E23000 VA: 0x8E23000
	public void set_enabled(bool value) { }

	[NativeMethod("GetRigidbody")]
	// RVA: 0x8E1F5D4 Offset: 0x8E1F5D4 VA: 0x8E1F5D4
	public Rigidbody get_attachedRigidbody() { }

	// RVA: 0x8E23064 Offset: 0x8E23064 VA: 0x8E23064
	public bool get_isTrigger() { }

	// RVA: 0x8E230B4 Offset: 0x8E230B4 VA: 0x8E230B4
	public void set_isTrigger(bool value) { }

	// RVA: 0x8E23118 Offset: 0x8E23118 VA: 0x8E23118
	public Vector3 ClosestPoint(Vector3 position) { }

	// RVA: 0x8E231F4 Offset: 0x8E231F4 VA: 0x8E231F4
	public Bounds get_bounds() { }

	// RVA: 0x8E232D0 Offset: 0x8E232D0 VA: 0x8E232D0
	public PhysicMaterial get_sharedMaterial() { }

	// RVA: 0x8E23320 Offset: 0x8E23320 VA: 0x8E23320
	public void set_sharedMaterial(PhysicMaterial value) { }

	[NativeMethod("GetClonedMaterial")]
	// RVA: 0x8E23384 Offset: 0x8E23384 VA: 0x8E23384
	public PhysicMaterial get_material() { }

	[NativeMethod("SetMaterial")]
	// RVA: 0x8E233D4 Offset: 0x8E233D4 VA: 0x8E233D4
	public void set_material(PhysicMaterial value) { }

	// RVA: 0x8E23438 Offset: 0x8E23438 VA: 0x8E23438
	private RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit) { }

	// RVA: 0x8E23570 Offset: 0x8E23570 VA: 0x8E23570
	public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	// RVA: 0x8E2362C Offset: 0x8E2362C VA: 0x8E2362C
	public void .ctor() { }

	// RVA: 0x8E23188 Offset: 0x8E23188 VA: 0x8E23188
	private void ClosestPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x8E2326C Offset: 0x8E2326C VA: 0x8E2326C
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x8E234DC Offset: 0x8E234DC VA: 0x8E234DC
	private void Raycast_Injected(ref Ray ray, float maxDistance, ref bool hasHit, out RaycastHit ret) { }
}
