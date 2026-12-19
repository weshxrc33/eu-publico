// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
[NativeHeader("Modules/Physics/BoxCollider.h")]
public class BoxCollider : Collider // TypeDefIndex: 43967
{

	// Properties
	public Vector3 center { get; set; }
	public Vector3 size { get; set; }
	[Obsolete("Use BoxCollider.size instead. (UnityUpgradable) -> size")]
	public Vector3 extents { get; set; }

	// Methods

	// RVA: 0x8E249E0 Offset: 0x8E249E0 VA: 0x8E249E0
	public Vector3 get_center() { }

	// RVA: 0x8E24AA8 Offset: 0x8E24AA8 VA: 0x8E24AA8
	public void set_center(Vector3 value) { }

	// RVA: 0x8E24B80 Offset: 0x8E24B80 VA: 0x8E24B80
	public Vector3 get_size() { }

	// RVA: 0x8E24C48 Offset: 0x8E24C48 VA: 0x8E24C48
	public void set_size(Vector3 value) { }

	// RVA: 0x8E24D20 Offset: 0x8E24D20 VA: 0x8E24D20
	public Vector3 get_extents() { }

	// RVA: 0x8E24D98 Offset: 0x8E24D98 VA: 0x8E24D98
	public void set_extents(Vector3 value) { }

	// RVA: 0x8E24E18 Offset: 0x8E24E18 VA: 0x8E24E18
	public void .ctor() { }

	// RVA: 0x8E24A44 Offset: 0x8E24A44 VA: 0x8E24A44
	private void get_center_Injected(out Vector3 ret) { }

	// RVA: 0x8E24B1C Offset: 0x8E24B1C VA: 0x8E24B1C
	private void set_center_Injected(ref Vector3 value) { }

	// RVA: 0x8E24BE4 Offset: 0x8E24BE4 VA: 0x8E24BE4
	private void get_size_Injected(out Vector3 ret) { }

	// RVA: 0x8E24CBC Offset: 0x8E24CBC VA: 0x8E24CBC
	private void set_size_Injected(ref Vector3 value) { }
}
