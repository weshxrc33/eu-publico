// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CommonRegionSwitchDesc // TypeDefIndex: 10864
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool enable_preset_real_group; // 0x18
	[ProtoMember(3)]
	public uint chat_for_dirty_word_len; // 0x1C
	[ProtoMember(4)]
	public bool tag_match; // 0x20
	[ProtoMember(5)]
	public bool br_rank_mm_v2; // 0x21
	[ProtoMember(6)]
	public uint ai_stats_record_amount; // 0x24
	[ProtoMember(7)]
	public uint ai_stats_history_save_time; // 0x28
	[ProtoMember(8)]
	public uint ai_stats_br_ranking_points; // 0x2C
	[ProtoMember(9)]
	public bool tcp_record_enable; // 0x30
	[ProtoMember(10)]
	public uint tcp_record_max_length; // 0x34
	[ProtoMember(11)]
	public bool enable_preset_real_room; // 0x38
	[ProtoMember(12)]
	public bool dynamic_aes_key_enable; // 0x39
	[ProtoMember(13)]
	public uint ai_warm_game_api_timeout_ms; // 0x3C
	[ProtoMember(14)]
	public bool cs_rank_mm_v2; // 0x40
	[ProtoMember(15)]
	public bool social_friend_matchmaking; // 0x41
	[ProtoMember(16)]
	public bool social_tag_matchmaking; // 0x42
	[ProtoMember(17)]
	public uint match_wait_submit_status_time; // 0x44
	[ProtoMember(18)]
	public bool enable_login_desc_cache; // 0x48
	[ProtoMember(19)]
	public bool enable_login_desc_get_account; // 0x49
	[ProtoMember(21)]
	public bool enable_login_type_validation; // 0x4A
	[ProtoMember(22)]
	public bool br_casual_mm_v2; // 0x4B
	[ProtoMember(23)]
	public bool drop_repeat_match; // 0x4C
	[ProtoMember(24)]
	public bool veteran_teaming_exempt; // 0x4D
	[ProtoMember(25)]
	public uint veteran_teaming_exempt_min_level; // 0x50
	[ProtoMember(26)]
	public float offseason_settlement_ratio; // 0x54
	[ProtoMember(27)]
	public bool tcp_watermark_enable; // 0x58
	[ProtoMember(28)]
	public bool tcp_response_signature_enable; // 0x59
	[ProtoMember(29)]
	public bool gin_report_login_switch; // 0x5A
	[ProtoMember(30)]
	public bool gin_report_login_block_switch; // 0x5B
	[ProtoMember(31)]
	public uint gin_report_login_timeout_ms; // 0x5C

	// Methods

	// RVA: 0x40A88F8 Offset: 0x40A88F8 VA: 0x40A88F8
	public void .ctor() { }
}
