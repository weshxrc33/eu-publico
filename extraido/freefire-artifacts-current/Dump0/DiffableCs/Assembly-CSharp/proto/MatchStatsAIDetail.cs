// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchStatsAIDetail // TypeDefIndex: 7589
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	public ulong match_id; // 0x20
	[ProtoMember(4)]
	public uint ai_screen_play; // 0x28
	[ProtoMember(5)]
	public uint warm_match_type; // 0x2C
	[ProtoMember(6)]
	public bool warm_match_is_ai; // 0x30
	[ProtoMember(7)]
	public bool have_protect_card; // 0x31
	[ProtoMember(8)]
	public bool quit_match; // 0x32
	[ProtoMember(11)]
	public MatchStatsAIDetail.CSBattleInfo cs_battle_info; // 0x38
	[ProtoMember(12)]
	public List<MatchStatsAIDetail.CSRoundInfo> cs_rounds; // 0x40
	[ProtoMember(13)]
	public MatchStatsAIDetail.BRBattleInfo br_battle_info; // 0x48

	// Methods

	// RVA: 0x3A958FC Offset: 0x3A958FC VA: 0x3A958FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SkillInfo // TypeDefIndex: 7584
{

	// Fields
	[ProtoMember(1)]
	public uint skill_id; // 0x10
	[ProtoMember(2)]
	public uint active_count; // 0x14

	// Methods

	// RVA: 0x3A959B4 Offset: 0x3A959B4 VA: 0x3A959B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class CSBattleInfo // TypeDefIndex: 7585
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] account_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] account_faction_ids; // 0x18
	[ProtoMember(3)]
	public bool is_match_win; // 0x20
	[ProtoMember(11, IsPacked = true)]
	public uint[] skill_ids; // 0x28
	[ProtoMember(12)]
	public List<MatchStatsAIDetail.SkillInfo> skill_infos; // 0x30
	[ProtoMember(13)]
	public uint kill_bot; // 0x38
	[ProtoMember(14)]
	public uint kill_ai; // 0x3C
	[ProtoMember(15)]
	public uint kill_player; // 0x40
	[ProtoMember(16)]
	public uint down_count; // 0x44
	[ProtoMember(17)]
	public uint dying2dead_count; // 0x48
	[ProtoMember(18)]
	public uint damages; // 0x4C
	[ProtoMember(19)]
	public uint dying2dead_damages; // 0x50
	[ProtoMember(20)]
	public uint to_player_damages; // 0x54
	[ProtoMember(21)]
	public uint to_bot_damages; // 0x58
	[ProtoMember(22)]
	public uint to_ai_damages; // 0x5C
	[ProtoMember(23)]
	public uint rescue_count; // 0x60
	[ProtoMember(24)]
	public uint berescue_count; // 0x64
	[ProtoMember(25)]
	public bool is_mvp; // 0x68
	[ProtoMember(26)]
	public uint assist_count; // 0x6C
	[ProtoMember(27)]
	public uint weapon_fire_count; // 0x70
	[ProtoMember(28)]
	public uint hit_count; // 0x74
	[ProtoMember(29)]
	public uint headshot_kills; // 0x78
	[ProtoMember(30)]
	public float headshot_rate; // 0x7C
	[ProtoMember(31)]
	public uint medkit_use_count; // 0x80
	[ProtoMember(32)]
	public uint ice_wall_count; // 0x84
	[ProtoMember(33)]
	public uint grenade_count; // 0x88
	[ProtoMember(34)]
	public uint ice_grenade_count; // 0x8C
	[ProtoMember(35)]
	public uint corrosion_grenade_count; // 0x90
	[ProtoMember(36)]
	public uint box_pickup_count; // 0x94

	// Methods

	// RVA: 0x3A959BC Offset: 0x3A959BC VA: 0x3A959BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class CSRoundInfo // TypeDefIndex: 7587
{

	// Fields
	[ProtoMember(1)]
	public uint round_index; // 0x10
	[ProtoMember(2)]
	public bool is_round_win; // 0x14
	[ProtoMember(3)]
	public uint round_score; // 0x18
	[ProtoMember(4)]
	public MatchStatsAIDetail.CSRoundInfo.PlayerStatus player_status; // 0x1C
	[ProtoMember(5)]
	public uint round_duration; // 0x20
	[ProtoMember(6)]
	public uint survival_time; // 0x24
	[ProtoMember(7)]
	public uint first_fire_time; // 0x28
	[ProtoMember(8)]
	public uint skill_cnt; // 0x2C
	[ProtoMember(9)]
	public uint kill_cnt; // 0x30
	[ProtoMember(10)]
	public uint kill_bot; // 0x34
	[ProtoMember(11)]
	public uint kill_ai; // 0x38
	[ProtoMember(12)]
	public uint kill_player; // 0x3C
	[ProtoMember(13)]
	public uint down_count; // 0x40
	[ProtoMember(14)]
	public uint dying2dead_count; // 0x44
	[ProtoMember(15)]
	public uint damages; // 0x48
	[ProtoMember(16)]
	public uint dying2dead_damages; // 0x4C
	[ProtoMember(17)]
	public uint to_player_damages; // 0x50
	[ProtoMember(18)]
	public uint to_bot_damages; // 0x54
	[ProtoMember(19)]
	public uint to_ai_damages; // 0x58
	[ProtoMember(20)]
	public uint rescue_count; // 0x5C
	[ProtoMember(21)]
	public uint berescue_count; // 0x60
	[ProtoMember(22)]
	public bool is_mvp; // 0x64
	[ProtoMember(23)]
	public uint assist_count; // 0x68
	[ProtoMember(24)]
	public uint weapon_fire_count; // 0x6C
	[ProtoMember(25)]
	public uint hit_count; // 0x70
	[ProtoMember(26)]
	public uint headshot_kills; // 0x74
	[ProtoMember(27)]
	public float headshot_rate; // 0x78
	[ProtoMember(28)]
	public uint double_kills; // 0x7C
	[ProtoMember(29)]
	public uint triple_kills; // 0x80
	[ProtoMember(30)]
	public uint quadra_kills; // 0x84
	[ProtoMember(31)]
	public uint medkit_use_count; // 0x88
	[ProtoMember(32)]
	public uint ice_wall_count; // 0x8C
	[ProtoMember(33)]
	public uint grenade_count; // 0x90
	[ProtoMember(34)]
	public uint ice_grenade_count; // 0x94
	[ProtoMember(35)]
	public uint corrosion_grenade_count; // 0x98
	[ProtoMember(36)]
	public uint box_pickup_count; // 0x9C

	// Methods

	// RVA: 0x3A95A48 Offset: 0x3A95A48 VA: 0x3A95A48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerStatus // TypeDefIndex: 7586
{

	// Fields
	public int value__; // 0x0
	public const MatchStatsAIDetail.CSRoundInfo.PlayerStatus None = 0;
	public const MatchStatsAIDetail.CSRoundInfo.PlayerStatus Alive = 1;
	public const MatchStatsAIDetail.CSRoundInfo.PlayerStatus Dying = 2;
	public const MatchStatsAIDetail.CSRoundInfo.PlayerStatus Dead = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class BRBattleInfo // TypeDefIndex: 7588
{

	// Fields
	[ProtoMember(1)]
	public uint dying2dead_count; // 0x10
	[ProtoMember(2)]
	public uint kill_cnt; // 0x14
	[ProtoMember(3)]
	public uint kill_bot; // 0x18
	[ProtoMember(4)]
	public uint kill_ai; // 0x1C
	[ProtoMember(5)]
	public uint kill_player; // 0x20
	[ProtoMember(6)]
	public uint damages; // 0x24
	[ProtoMember(7)]
	public uint dying2dead_damages; // 0x28
	[ProtoMember(8)]
	public uint to_player_damages; // 0x2C
	[ProtoMember(9)]
	public uint to_bot_damages; // 0x30
	[ProtoMember(10)]
	public uint to_ai_damages; // 0x34
	[ProtoMember(11)]
	public uint cure_count; // 0x38
	[ProtoMember(12)]
	public uint medkit_use_count; // 0x3C
	[ProtoMember(13)]
	public uint respirator_use_count; // 0x40

	// Methods

	// RVA: 0x3A95A50 Offset: 0x3A95A50 VA: 0x3A95A50
	public void .ctor() { }
}
