// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupGetRecruitListReq // TypeDefIndex: 1859
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string language; // 0x10
	[ProtoMember(2)]
	public bool map_pool_bonus; // 0x18
	[ProtoMember(3)]
	public EMatch.GameMode game_mode; // 0x1C
	[ProtoMember(4)]
	public EMatch.MatchMode match_mode; // 0x20
	[ProtoMember(5)]
	public EMatch.GroupMode group_mode; // 0x24
	[ProtoMember(6)]
	public uint br_rank; // 0x28
	[ProtoMember(7)]
	public uint cs_rank; // 0x2C
	[ProtoMember(8, IsPacked = true)]
	public ulong[] group_ids; // 0x30
	[ProtoMember(9)]
	public uint special_mode_event_id; // 0x38
	[ProtoMember(10)]
	public EGroup.RecruitListType list_type; // 0x3C
	[ProtoMember(11)]
	public uint min_rank; // 0x40
	[ProtoMember(12)]
	public bool is_all_mode; // 0x44
	[ProtoMember(13, IsPacked = true)]
	public uint[] limit_occupations_br; // 0x48
	[ProtoMember(14, IsPacked = true)]
	public uint[] limit_occupations_cs; // 0x50
	[ProtoMember(15)]
	public ulong group_id; // 0x58
	[ProtoMember(16)]
	public uint hippo_rank; // 0x60
	[ProtoMember(17)]
	public uint cs_peak_points; // 0x64
	[ProtoMember(18)]
	public RecruitPlayerBasicInfo recruit_player_basic_info; // 0x68

	// Methods

	// RVA: 0x2208EC8 Offset: 0x2208EC8 VA: 0x2208EC8
	public void .ctor() { }
}
