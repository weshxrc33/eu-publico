// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/MeshCollider.h")]
[RequiredByNativeCode]
[NativeHeader("Runtime/Graphics/Mesh/Mesh.h")]
public class MeshCollider : Collider // TypeDefIndex: 43965
{

	// Properties
	public Mesh sharedMesh { get; set; }
	public bool convex { get; set; }
	public MeshColliderCookingOptions cookingOptions { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , CheckHelicopter = , IsArray = , )]
	public bool smoothSphereCollisions { get; set; }
	[Obsolete("MeshCollider.skinWidth is no longer used.")]
	public float skinWidth { get; set; }
	[Obsolete("MeshCollider.inflateMesh is no longer supported. The new cooking algorithm doesn't need inflation to be used.")]
	public bool inflateMesh { get; set; }

	// Methods

	// RVA: 0x8E24234 Offset: 0x8E24234 VA: 0x8E24234
	public Mesh get_sharedMesh() { }

	// RVA: 0x8E24284 Offset: 0x8E24284 VA: 0x8E24284
	public void set_sharedMesh(Mesh value) { }

	// RVA: 0x8E242E8 Offset: 0x8E242E8 VA: 0x8E242E8
	public bool get_convex() { }

	// RVA: 0x8E24338 Offset: 0x8E24338 VA: 0x8E24338
	public void set_convex(bool value) { }

	// RVA: 0x8E2439C Offset: 0x8E2439C VA: 0x8E2439C
	public MeshColliderCookingOptions get_cookingOptions() { }

	// RVA: 0x8E243EC Offset: 0x8E243EC VA: 0x8E243EC
	public void set_cookingOptions(MeshColliderCookingOptions value) { }

	// RVA: 0x8E24450 Offset: 0x8E24450 VA: 0x8E24450
	public bool get_smoothSphereCollisions() { }

	// RVA: 0x8E24458 Offset: 0x8E24458 VA: 0x8E24458
	public void set_smoothSphereCollisions(bool value) { }

	// RVA: 0x8E2445C Offset: 0x8E2445C VA: 0x8E2445C
	public float get_skinWidth() { }

	// RVA: 0x8E24464 Offset: 0x8E24464 VA: 0x8E24464
	public void set_skinWidth(float value) { }

	// RVA: 0x8E24468 Offset: 0x8E24468 VA: 0x8E24468
	public bool get_inflateMesh() { }

	// RVA: 0x8E24470 Offset: 0x8E24470 VA: 0x8E24470
	public void set_inflateMesh(bool value) { }

	// RVA: 0x8E24474 Offset: 0x8E24474 VA: 0x8E24474
	public void .ctor() { }
}
