// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("PhysicsScriptingClasses.h")]
[NativeHeader("Modules/Physics/RaycastHit.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Interfaces/IRaycast.h")]
public struct RaycastHit // TypeDefIndex: 43961
{

	// Fields
	[NativeName("point")]
	internal Vector3 m_Point; // 0x0
	[NativeName("normal")]
	internal Vector3 m_Normal; // 0xC
	[NativeName("faceID")]
	internal uint m_FaceID; // 0x18
	[NativeName("distance")]
	internal float m_Distance; // 0x1C
	[NativeName("uv")]
	internal Vector2 m_UV; // 0x20
	[NativeName("collider")]
	internal int m_Collider; // 0x28

	// Properties
	public Collider collider { get; }
	public Vector3 point { get; }
	public Vector3 normal { get; }
	public float distance { get; set; }
	public Transform transform { get; }
	public Rigidbody rigidbody { get; }

	// Methods

	// RVA: 0x8E1EEC8 Offset: 0x8E1EEC8 VA: 0x8E1EEC8
	public Collider get_collider() { }

	// RVA: 0x8E1F0B0 Offset: 0x8E1F0B0 VA: 0x8E1F0B0
	public Vector3 get_point() { }

	// RVA: 0x8E1F0C8 Offset: 0x8E1F0C8 VA: 0x8E1F0C8
	public Vector3 get_normal() { }

	// RVA: 0x8E1F0E0 Offset: 0x8E1F0E0 VA: 0x8E1F0E0
	public float get_distance() { }

	// RVA: 0x8E1F0F0 Offset: 0x8E1F0F0 VA: 0x8E1F0F0
	public void set_distance(float value) { }

	// RVA: 0x8E1F100 Offset: 0x8E1F100 VA: 0x8E1F100
	public Transform get_transform() { }

	// RVA: 0x8E1F374 Offset: 0x8E1F374 VA: 0x8E1F374
	public Rigidbody get_rigidbody() { }
}
