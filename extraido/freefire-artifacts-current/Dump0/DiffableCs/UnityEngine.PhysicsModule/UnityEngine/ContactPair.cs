// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[IsReadOnly]
public struct ContactPair // TypeDefIndex: 43975
{

	// Fields
	internal readonly int m_ColliderID; // 0x0
	internal readonly int m_OtherColliderID; // 0x4
	internal readonly IntPtr m_StartPtr; // 0x8
	internal readonly uint m_NbPoints; // 0x10
	internal readonly CollisionPairFlags m_Flags; // 0x14
	internal readonly CollisionPairEventFlags m_Events; // 0x16
	internal readonly Vector3 m_ImpulseSum; // 0x18

	// Properties
	public Collider Collider { get; }
	public Collider OtherCollider { get; }
	public bool IsCollisionEnter { get; }
	public bool IsCollisionExit { get; }
	public bool IsCollisionStay { get; }
	internal bool HasRemovedCollider { get; }

	// Methods

	// RVA: 0x8E11554 Offset: 0x8E11554 VA: 0x8E11554
	public Collider get_Collider() { }

	// RVA: 0x8E114A8 Offset: 0x8E114A8 VA: 0x8E114A8
	public Collider get_OtherCollider() { }

	// RVA: 0x8E1E444 Offset: 0x8E1E444 VA: 0x8E1E444
	public bool get_IsCollisionEnter() { }

	// RVA: 0x8E1E5C0 Offset: 0x8E1E5C0 VA: 0x8E1E5C0
	public bool get_IsCollisionExit() { }

	// RVA: 0x8E1E5B4 Offset: 0x8E1E5B4 VA: 0x8E1E5B4
	public bool get_IsCollisionStay() { }

	// RVA: 0x8E1E434 Offset: 0x8E1E434 VA: 0x8E1E434
	internal bool get_HasRemovedCollider() { }

	// RVA: 0x8E117A4 Offset: 0x8E117A4 VA: 0x8E117A4
	internal int ExtractContactsArray(ContactPoint[] managedContainer, bool flipped) { }

	// RVA: 0x8E275B0 Offset: 0x8E275B0 VA: 0x8E275B0
	private static int ExtractContactsArray_Injected(ref ContactPair _unity_self, ContactPoint[] managedContainer, bool flipped) { }
}
