// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
public class ControllerColliderHit // TypeDefIndex: 43951
{

	// Fields
	internal CharacterController m_Controller; // 0x10
	internal Collider m_Collider; // 0x18
	internal Vector3 m_Point; // 0x20
	internal Vector3 m_Normal; // 0x2C
	internal Vector3 m_MoveDirection; // 0x38
	internal float m_MoveLength; // 0x44
	internal int m_Push; // 0x48

	// Properties
	public Collider collider { get; }
	public GameObject gameObject { get; }
	public Vector3 point { get; }
	public Vector3 normal { get; }

	// Methods

	// RVA: 0x8E11120 Offset: 0x8E11120 VA: 0x8E11120
	public Collider get_collider() { }

	// RVA: 0x8E11128 Offset: 0x8E11128 VA: 0x8E11128
	public GameObject get_gameObject() { }

	// RVA: 0x8E11144 Offset: 0x8E11144 VA: 0x8E11144
	public Vector3 get_point() { }

	// RVA: 0x8E11150 Offset: 0x8E11150 VA: 0x8E11150
	public Vector3 get_normal() { }
}
