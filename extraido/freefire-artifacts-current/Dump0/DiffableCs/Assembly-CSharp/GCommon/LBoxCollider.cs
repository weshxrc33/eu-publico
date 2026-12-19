// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LBoxCollider : LCollider // TypeDefIndex: 38603
{

	// Fields
	private BoxCollider mCollider; // 0x20
	public Vector3 m_center; // 0x28
	public Vector3 m_size; // 0x34
	public bool m_enable; // 0x40

	// Properties
	public BoxCollider CachedCollider { get; }
	public Vector3 center { get; set; }
	public Vector3 size { get; set; }
	public bool enable { get; set; }

	// Methods

	// RVA: 0x70E206C Offset: 0x70E206C VA: 0x70E206C
	public BoxCollider get_CachedCollider() { }

	// RVA: 0x70E2074 Offset: 0x70E2074 VA: 0x70E2074
	public Vector3 get_center() { }

	// RVA: 0x70E2080 Offset: 0x70E2080 VA: 0x70E2080
	public void set_center(Vector3 value) { }

	// RVA: 0x70E2174 Offset: 0x70E2174 VA: 0x70E2174
	public Vector3 get_size() { }

	// RVA: 0x70E2180 Offset: 0x70E2180 VA: 0x70E2180
	public void set_size(Vector3 value) { }

	// RVA: 0x70E2274 Offset: 0x70E2274 VA: 0x70E2274
	public bool get_enable() { }

	// RVA: 0x70E227C Offset: 0x70E227C VA: 0x70E227C
	public void set_enable(bool value) { }

	// RVA: 0x70E2344 Offset: 0x70E2344 VA: 0x70E2344 Slot: 6
	public override void OnRelease() { }

	// RVA: 0x70E2384 Offset: 0x70E2384 VA: 0x70E2384
	public void Init(BoxCollider collider) { }

	// RVA: 0x70E23DC Offset: 0x70E23DC VA: 0x70E23DC
	public void InitCollider(BoxCollider collider) { }

	// RVA: 0x70E23E4 Offset: 0x70E23E4 VA: 0x70E23E4
	public bool Contains(Collider collider) { }

	// RVA: 0x70E24B4 Offset: 0x70E24B4 VA: 0x70E24B4
	public void Recyle() { }

	// RVA: 0x70E24C0 Offset: 0x70E24C0 VA: 0x70E24C0
	public void .ctor() { }
}
