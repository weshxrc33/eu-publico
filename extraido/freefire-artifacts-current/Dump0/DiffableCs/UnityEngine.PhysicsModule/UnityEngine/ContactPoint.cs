// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Modules/Physics/MessageParameters.h")]
public struct ContactPoint // TypeDefIndex: 43970
{

	// Fields
	internal Vector3 m_Point; // 0x0
	internal Vector3 m_Normal; // 0xC
	internal Vector3 m_Impulse; // 0x18
	internal int m_ThisColliderInstanceID; // 0x24
	internal int m_OtherColliderInstanceID; // 0x28
	internal float m_Separation; // 0x2C

	// Properties
	public Vector3 point { get; }
	public Vector3 normal { get; }

	// Methods

	// RVA: 0x8E251A4 Offset: 0x8E251A4 VA: 0x8E251A4
	public Vector3 get_point() { }

	// RVA: 0x8E251BC Offset: 0x8E251BC VA: 0x8E251BC
	public Vector3 get_normal() { }
}
