// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
public class Collision // TypeDefIndex: 43953
{

	// Fields
	private ContactPairHeader m_Header; // 0x10
	private ContactPair m_Pair; // 0x38
	private bool m_Flipped; // 0x60
	private ContactPoint[] m_LegacyContacts; // 0x68

	// Properties
	public Vector3 relativeVelocity { get; }
	public Component body { get; }
	public Collider collider { get; }
	public GameObject gameObject { get; }
	internal bool Flipped { set; }
	public ContactPoint[] contacts { get; }

	// Methods

	// RVA: 0x8E1115C Offset: 0x8E1115C VA: 0x8E1115C
	public Vector3 get_relativeVelocity() { }

	// RVA: 0x8E11188 Offset: 0x8E11188 VA: 0x8E11188
	public Component get_body() { }

	// RVA: 0x8E113CC Offset: 0x8E113CC VA: 0x8E113CC
	public Collider get_collider() { }

	// RVA: 0x8E11600 Offset: 0x8E11600 VA: 0x8E11600
	public GameObject get_gameObject() { }

	// RVA: 0x8E116C4 Offset: 0x8E116C4 VA: 0x8E116C4
	internal void set_Flipped(bool value) { }

	// RVA: 0x8E116CC Offset: 0x8E116CC VA: 0x8E116CC
	public ContactPoint[] get_contacts() { }

	// RVA: 0x8E11810 Offset: 0x8E11810 VA: 0x8E11810
	public void .ctor() { }

	// RVA: 0x8E1186C Offset: 0x8E1186C VA: 0x8E1186C
	internal void .ctor(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	// RVA: 0x8E11964 Offset: 0x8E11964 VA: 0x8E11964
	internal void Reuse(in ContactPairHeader header, in ContactPair pair) { }

	// RVA: 0x8E119B4 Offset: 0x8E119B4 VA: 0x8E119B4
	public int GetContacts(ContactPoint[] contacts) { }
}
