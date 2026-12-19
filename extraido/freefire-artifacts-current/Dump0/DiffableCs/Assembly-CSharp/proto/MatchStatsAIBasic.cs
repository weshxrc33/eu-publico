// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchStatsAIBasic // TypeDefIndex: 7583
{

	// Fields
	[ProtoMember(1)]
	public MatchStatsAIBasic.Summary summary; // 0x10
	[ProtoMember(2)]
	public MatchStatsAIBasic.CsResult cs_result; // 0x18

	// Methods

	// RVA: 0x3A95878 Offset: 0x3A95878 VA: 0x3A95878
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Summary // TypeDefIndex: 7581
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string lock_region; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string noti_region; // 0x18
	[ProtoMember(3)]
	public ulong account_id; // 0x20
	[ProtoMember(4)]
	public ulong last_match_id; // 0x28
	[ProtoMember(5)]
	public bool is_login_first_game; // 0x30
	[ProtoMember(6)]
	public bool is_bot; // 0x31
	[ProtoMember(7)]
	public uint thirty_login_days; // 0x34
	[ProtoMember(8)]
	public uint account_level; // 0x38
	[ProtoMember(9)]
	public uint account_register_days; // 0x3C
	[ProtoMember(10)]
	public int account_is_real_newbie; // 0x40
	[ProtoMember(11)]
	public ulong match_id; // 0x48
	[ProtoMember(12)]
	public uint game_mode; // 0x50
	[ProtoMember(13)]
	public uint match_mode; // 0x54
	[ProtoMember(14)]
	public uint group_mode; // 0x58
	[ProtoMember(15)]
	public uint map_id; // 0x5C
	[ProtoMember(21)]
	public uint create_time; // 0x60
	[ProtoMember(22)]
	public uint game_times; // 0x64
	[ProtoMember(23)]
	public uint end_time; // 0x68
	[ProtoMember(31)]
	public uint offline_cnt; // 0x6C
	[ProtoMember(32)]
	public uint reconnect_cnt; // 0x70
	[ProtoMember(33)]
	public bool cs_is_win; // 0x74
	[ProtoMember(34)]
	public int br_score; // 0x78
	[ProtoMember(35)]
	public uint use_ice_wall; // 0x7C
	[ProtoMember(36)]
	public uint medkit_use; // 0x80
	[ProtoMember(37)]
	public uint grenade_use; // 0x84
	[ProtoMember(38)]
	public uint active_skill_use_count; // 0x88
	[ProtoMember(39)]
	public uint mushroom_use; // 0x8C
	[ProtoMember(40)]
	public uint avatar_id; // 0x90

	// Methods

	// RVA: 0x3A95880 Offset: 0x3A95880 VA: 0x3A95880
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class CsResult // TypeDefIndex: 7582
{

	// Fields
	[ProtoMember(1)]
	public uint pre_star_protect_points; // 0x10
	[ProtoMember(2)]
	public uint cur_star_protect_points; // 0x14
	[ProtoMember(3)]
	public uint star_protect_extra_score; // 0x18
	[ProtoMember(4)]
	public uint pre_rank_group; // 0x1C
	[ProtoMember(5)]
	public uint cur_rank_group; // 0x20
	[ProtoMember(6)]
	public uint pre_rank; // 0x24
	[ProtoMember(7)]
	public uint cur_rank; // 0x28
	[ProtoMember(8)]
	public uint pre_ranking_points; // 0x2C
	[ProtoMember(9)]
	public uint cur_ranking_points; // 0x30
	[ProtoMember(10)]
	public uint battle_protect_points; // 0x34
	[ProtoMember(11)]
	public uint pre_battle_points; // 0x38
	[ProtoMember(21)]
	public uint survival_time; // 0x3C
	[ProtoMember(22)]
	public uint total_rounds; // 0x40
	[ProtoMember(23)]
	public uint kill_cnt; // 0x44
	[ProtoMember(24)]
	public uint double_kills; // 0x48
	[ProtoMember(25)]
	public uint triple_kills; // 0x4C
	[ProtoMember(26)]
	public uint quadra_kills; // 0x50

	// Methods

	// RVA: 0x3A958F4 Offset: 0x3A958F4 VA: 0x3A958F4
	public void .ctor() { }
}
