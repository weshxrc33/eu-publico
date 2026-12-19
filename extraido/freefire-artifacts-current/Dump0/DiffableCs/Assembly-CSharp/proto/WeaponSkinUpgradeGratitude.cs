// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponSkinUpgradeGratitude // TypeDefIndex: 6772
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_set2_id; // 0x10
	[ProtoMember(2)]
	public uint weapon_set1_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_skin_levels; // 0x18

	// Methods

	// RVA: 0x3A87260 Offset: 0x3A87260 VA: 0x3A87260
	public void .ctor() { }
}
