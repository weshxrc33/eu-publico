// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBMatchStats // TypeDefIndex: 9466
{

	// Fields
	[ProtoMember(1)]
	public uint enter_oldff_cnt; // 0x10
	[ProtoMember(2)]
	public uint interact_hologram_cnt; // 0x14
	[ProtoMember(3)]
	public uint battle_zone_kills; // 0x18
	[ProtoMember(4)]
	public uint battle_zone_damage; // 0x1C
	[ProtoMember(5)]
	public uint enter_winner_palace_cnt; // 0x20
	[ProtoMember(6)]
	public uint glider_use_cnt; // 0x24
	[ProtoMember(7)]
	public List<SeventhBMatchStats.SeventhBWeaponPurchaseInfo> weapon_purchase_infos; // 0x28
	[ProtoMember(8, IsPacked = true)]
	public ulong[] seventhb_oldff_teammate_ids; // 0x30

	// Methods

	// RVA: 0x3DAC6E0 Offset: 0x3DAC6E0 VA: 0x3DAC6E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SeventhBWeaponPurchaseInfo // TypeDefIndex: 9465
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2)]
	public uint purchase_cnt; // 0x14
	[ProtoMember(3)]
	public bool pre_cdt_triggered; // 0x18

	// Methods

	// RVA: 0x3DAC76C Offset: 0x3DAC76C VA: 0x3DAC76C
	public void .ctor() { }
}
