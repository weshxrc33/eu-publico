// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamInfo // TypeDefIndex: 6851
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string team_name; // 0x18
	[ProtoMember(3)]
	public ulong create_at; // 0x20
	[ProtoMember(4)]
	public ulong captain_id; // 0x28
	[ProtoMember(5)]
	public uint member_num; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string region; // 0x38
	[ProtoMember(7)]
	public uint banner_id; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string contact_info; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string country_or_area; // 0x50
	[ProtoMember(10)]
	public uint head_pic; // 0x58
	[ProtoMember(11, IsPacked = true)]
	public ulong[] member_ids; // 0x60
	[ProtoMember(12)]
	public uint limited_level; // 0x68
	[ProtoMember(13)]
	public uint limited_ranking_point; // 0x6C
	[ProtoMember(14)]
	public bool is_qualified; // 0x70
	[ProtoMember(15)]
	public uint upper_limited_level; // 0x74
	[ProtoMember(16)]
	public uint upper_limited_ranking_point; // 0x78
	[ProtoMember(17)]
	public uint player_num_min; // 0x7C

	// Methods

	// RVA: 0x3A88174 Offset: 0x3A88174 VA: 0x3A88174
	public void .ctor() { }
}
