// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingParamDesc : IMessage // TypeDefIndex: 10499
{

	// Fields
	[ProtoMember(1)]
	public uint games_played; // 0x10
	[ProtoMember(3)]
	public float win_rate; // 0x14
	[ProtoMember(4)]
	public uint min_games; // 0x18
	[ProtoMember(5)]
	public uint mail_warning; // 0x1C
	[ProtoMember(6)]
	public uint ban_cs_ranking; // 0x20
	[ProtoMember(7)]
	public float combine_KD; // 0x24
	[ProtoMember(8)]
	public float combine_Headshot; // 0x28
	[ProtoMember(9)]
	public uint min_rank_show; // 0x2C
	[ProtoMember(10)]
	public uint protect_point_compensation_limit; // 0x30
	[ProtoMember(11)]
	public float cs_multi_map_buff_ratio; // 0x34
	[ProtoMember(12)]
	public float KD; // 0x38
	[ProtoMember(13)]
	public uint min_rank; // 0x3C
	[ProtoMember(14)]
	public uint cs_multi_map_buff_protection_point_max; // 0x40
	[ProtoMember(15)]
	public uint max_protection_point; // 0x44
	[ProtoMember(16)]
	public uint max_quick_upgrade_rank_point; // 0x48
	[ProtoMember(17)]
	public uint min_rank_sort_id_show; // 0x4C
	[ProtoMember(18)]
	public uint min_rank_sort_id; // 0x50
	[ProtoMember(19)]
	public uint grandmaster_show_rank_timeout_limit; // 0x54
	[ProtoMember(20)]
	public uint cs_max_keep_season_count; // 0x58
	[ProtoMember(21)]
	public uint recent_performance_match_count; // 0x5C
	[ProtoMember(22)]
	public uint recent_performance_min_match_count; // 0x60
	[ProtoMember(23)]
	public uint max_bot_point; // 0x64
	[ProtoMember(24)]
	public uint new_sorting_season_id; // 0x68
	[ProtoMember(25)]
	public uint supreme_sword_king_kill_asst_protect_point; // 0x6C
	[ProtoMember(26)]
	public uint supreme_sword_king_kill_asst_protect_point_limit; // 0x70

	// Methods

	// RVA: 0x3FB62BC Offset: 0x3FB62BC VA: 0x3FB62BC
	public void .ctor() { }

	// RVA: 0x3FB62C4 Offset: 0x3FB62C4 VA: 0x3FB62C4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
