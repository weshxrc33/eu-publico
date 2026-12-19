// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OccupationDetailInfo // TypeDefIndex: 7297
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public List<OccupationInfo> occupations; // 0x18
	[ProtoMember(4)]
	public uint games; // 0x20
	[ProtoMember(5)]
	public uint select_id; // 0x24
	[ProtoMember(6)]
	public uint match_mode; // 0x28
	[ProtoMember(7)]
	public uint extend_val; // 0x2C
	[ProtoMember(11)]
	public List<OccupationDetailInfo.WeaponTotalInfo> weapon_total_infos; // 0x30
	[ProtoMember(12)]
	public ulong cure_amount; // 0x38
	[ProtoMember(13)]
	public uint scan_target_cnt; // 0x40
	[ProtoMember(14)]
	public uint throwing_kills; // 0x44
	[ProtoMember(15)]
	public uint throwing_damage_cnt; // 0x48
	[ProtoMember(16)]
	public uint throwing_multi_kills; // 0x4C
	[ProtoMember(17)]
	public List<OccupationHistorySeason> historys; // 0x50

	// Methods

	// RVA: 0x3A8FF34 Offset: 0x3A8FF34 VA: 0x3A8FF34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class WeaponTotalInfo // TypeDefIndex: 7296
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_type; // 0x10
	[ProtoMember(3)]
	public uint total_kills; // 0x14
	[ProtoMember(4)]
	public uint headshot_kills; // 0x18
	[ProtoMember(5)]
	public uint max_kill_weapon_id; // 0x1C
	[ProtoMember(6)]
	public uint max_kill_num; // 0x20
	[ProtoMember(7)]
	public uint max_damage_weapon_id; // 0x24
	[ProtoMember(8)]
	public uint max_damage_num; // 0x28

	// Methods

	// RVA: 0x3A90068 Offset: 0x3A90068 VA: 0x3A90068
	public void .ctor() { }
}
