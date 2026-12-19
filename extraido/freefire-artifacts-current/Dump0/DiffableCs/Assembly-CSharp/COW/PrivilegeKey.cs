// Dll : Assembly-CSharp.dll
// Namespace: COW
public struct PrivilegeKey : IEquatable<PrivilegeKey> // TypeDefIndex: 25141
{

	// Fields
	public uint SkinId; // 0x0
	public WeaponSkinFeature Feature; // 0x4

	// Methods

	// RVA: 0x45C2AE4 Offset: 0x45C2AE4 VA: 0x45C2AE4
	public void .ctor(uint skinId, WeaponSkinFeature feature) { }

	[IDTag(0)]
	// RVA: 0x45C2AF4 Offset: 0x45C2AF4 VA: 0x45C2AF4 Slot: 4
	public bool Equals(PrivilegeKey other) { }

	[IDTag(1)]
	// RVA: 0x45C2C04 Offset: 0x45C2C04 VA: 0x45C2C04 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x45C2D44 Offset: 0x45C2D44 VA: 0x45C2D44 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x45C2E1C Offset: 0x45C2E1C VA: 0x45C2E1C
	public static bool op_Equality(PrivilegeKey left, PrivilegeKey right) { }

	// RVA: 0x45C2EE0 Offset: 0x45C2EE0 VA: 0x45C2EE0
	public static bool op_Inequality(PrivilegeKey left, PrivilegeKey right) { }

	// RVA: 0x45C2FAC Offset: 0x45C2FAC VA: 0x45C2FAC
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x45C309C Offset: 0x45C309C VA: 0x45C309C
	public int <>iFixBaseProxy_GetHashCode() { }
}
