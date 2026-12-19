// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupTeamInfo // TypeDefIndex: 7742
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint cup_type; // 0x18
	[ProtoMember(3)]
	public uint cup_id; // 0x1C
	[ProtoMember(4)]
	public uint tier; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string team_name; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string country_or_area; // 0x30
	[ProtoMember(7)]
	public uint head_pic; // 0x38
	[ProtoMember(8)]
	public uint banner_id; // 0x3C
	[ProtoMember(9)]
	public List<CupBattleRecord> records; // 0x40
	[ProtoMember(10)]
	public bool is_locked; // 0x48
	[ProtoMember(11)]
	public ulong captain_id; // 0x50
	[ProtoMember(12)]
	public uint member_num; // 0x58
	[ProtoMember(13)]
	public uint win_count; // 0x5C
	[ProtoMember(14, IsPacked = true)]
	public bool[] battle_record; // 0x60

	// Methods

	// RVA: 0x3A9A728 Offset: 0x3A9A728 VA: 0x3A9A728
	public void .ctor() { }
}
