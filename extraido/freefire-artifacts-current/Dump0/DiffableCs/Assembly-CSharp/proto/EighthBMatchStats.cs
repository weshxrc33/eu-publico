// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EighthBMatchStats // TypeDefIndex: 9684
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] eighthb_oldff_teammate_ids; // 0x10
	[ProtoMember(2)]
	public uint occupy_oldff_cnt; // 0x18
	[ProtoMember(3)]
	public uint enter_oldff_cnt; // 0x1C
	[ProtoMember(4)]
	public uint battle_zone_kills; // 0x20
	[ProtoMember(5)]
	public uint battle_zone_damage; // 0x24
	[ProtoMember(6)]
	public uint battle_zone_win_cnt; // 0x28
	[ProtoMember(7)]
	public uint pickup_unlimited_weapon_cnt; // 0x2C
	[ProtoMember(8)]
	public uint perform_train_event_type; // 0x30
	[ProtoMember(9)]
	public List<EighthBMatchStats.EighthBInfo> get_unlimited_item; // 0x38
	[ProtoMember(10)]
	public List<EighthBMatchStats.EighthBInfo> use_unlimited_item; // 0x40

	// Methods

	// RVA: 0x3DB0C1C Offset: 0x3DB0C1C VA: 0x3DB0C1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class EighthBInfo // TypeDefIndex: 9683
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint cnt; // 0x14
	[ProtoMember(3)]
	public bool pre_cdt_triggered; // 0x18

	// Methods

	// RVA: 0x3DB0CCC Offset: 0x3DB0CCC VA: 0x3DB0CCC
	public void .ctor() { }
}
