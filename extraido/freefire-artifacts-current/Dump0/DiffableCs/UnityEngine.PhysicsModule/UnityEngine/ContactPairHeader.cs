// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[IsReadOnly]
public struct ContactPairHeader // TypeDefIndex: 43974
{

	// Fields
	internal readonly int m_BodyID; // 0x0
	internal readonly int m_OtherBodyID; // 0x4
	internal readonly IntPtr m_StartPtr; // 0x8
	internal readonly uint m_NbPairs; // 0x10
	internal readonly CollisionPairHeaderFlags m_Flags; // 0x14
	internal readonly Vector3 m_RelativeVelocity; // 0x18

	// Properties
	public Component Body { get; }
	public Component OtherBody { get; }
	internal bool HasRemovedBody { get; }

	// Methods

	// RVA: 0x8E11318 Offset: 0x8E11318 VA: 0x8E11318
	public Component get_Body() { }

	// RVA: 0x8E11264 Offset: 0x8E11264 VA: 0x8E11264
	public Component get_OtherBody() { }

	// RVA: 0x8E1E420 Offset: 0x8E1E420 VA: 0x8E1E420
	internal bool get_HasRemovedBody() { }

	// RVA: 0x8E1E430 Offset: 0x8E1E430 VA: 0x8E1E430
	public ref ContactPair GetContactPair(int index) { }

	// RVA: 0x8E27388 Offset: 0x8E27388 VA: 0x8E27388
	internal ContactPair* GetContactPair_Internal(int index) { }
}
