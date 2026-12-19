// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiAddictionCommonConfigDesc : IMessage // TypeDefIndex: 10485
{

	// Fields
	[ProtoMember(1)]
	public long play_time_min_limit; // 0x10
	[ProtoMember(2)]
	public long play_time_max_limit; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string hint_key; // 0x20
	[ProtoMember(4)]
	public uint hint_key_time; // 0x28
	[ProtoMember(5)]
	public uint parental_control_apply_cold_time; // 0x2C
	[ProtoMember(6)]
	public uint max_child; // 0x30
	[ProtoMember(7)]
	public uint max_apply_limit; // 0x34
	[DefaultValue("")]
	[ProtoMember(8)]
	public string quit_key; // 0x38
	[ProtoMember(9)]
	public uint verifying_age_index; // 0x40
	[ProtoMember(10)]
	public uint skip_age_index; // 0x44
	[ProtoMember(11)]
	public uint refresh_cd; // 0x48
	[ProtoMember(12)]
	public uint active_refresh_cd; // 0x4C
	[ProtoMember(13)]
	public uint cool_down_time; // 0x50
	[ProtoMember(14)]
	public uint twice_cool_down_time; // 0x54
	[ProtoMember(15)]
	[DefaultValue("")]
	public string web_link; // 0x58
	[ProtoMember(16)]
	public uint log_interval_seconds; // 0x60
	[ProtoMember(17)]
	public uint log_max_adults_limit; // 0x64
	[ProtoMember(18)]
	public uint re_auth_cd; // 0x68
	[ProtoMember(19)]
	public bool unverified_comms_switch; // 0x6C
	[ProtoMember(20)]
	public bool enable_new_age_verify_flow; // 0x6D
	[ProtoMember(21)]
	public bool enable_platform_age_verify_api; // 0x6E
	[ProtoMember(22)]
	public bool age_verify_priority; // 0x6F
	[ProtoMember(23)]
	public uint platform_verify_fail_strategy; // 0x70
	[ProtoMember(24)]
	public bool enable_age_verify_retry; // 0x74
	[ProtoMember(25)]
	public uint max_age_verify_retry_count; // 0x78
	[ProtoMember(26)]
	public bool persistent_restriction_after_hit; // 0x7C
	[ProtoMember(27)]
	public bool allow_age_reset; // 0x7D
	[ProtoMember(28)]
	public bool age_reset_switch; // 0x7E
	[ProtoMember(29)]
	[DefaultValue("")]
	public string age_reset_cooldown_error_text; // 0x80
	[ProtoMember(30)]
	public uint is_eu_non_tr_age_index; // 0x88

	// Methods

	// RVA: 0x3FB4E58 Offset: 0x3FB4E58 VA: 0x3FB4E58
	public void .ctor() { }

	// RVA: 0x3FB4EEC Offset: 0x3FB4EEC VA: 0x3FB4EEC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
