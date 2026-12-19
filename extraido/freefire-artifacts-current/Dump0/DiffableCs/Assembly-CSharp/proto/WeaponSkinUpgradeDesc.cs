// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponSkinUpgradeDesc // TypeDefIndex: 10553
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_skin_id; // 0x10
	[ProtoMember(2)]
	public uint next_id; // 0x14
	[ProtoMember(3)]
	public uint level; // 0x18
	[ProtoMember(4)]
	public List<WeaponSkinUpdateItemDesc> items; // 0x20
	[ProtoMember(5)]
	public uint reward_item; // 0x28
	[ProtoMember(6)]
	public uint weapon_set; // 0x2C
	[ProtoMember(7)]
	public WeaponSkinUpdateItemDesc exchange_item; // 0x30
	[ProtoMember(8)]
	public uint reward_item2; // 0x38

	// Methods

	// RVA: 0x3FB8EFC Offset: 0x3FB8EFC VA: 0x3FB8EFC
	public void .ctor() { }
}
