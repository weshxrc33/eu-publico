// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingSussNtf // TypeDefIndex: 1979
{

	// Fields
	[ProtoMember(1)]
	public ulong match_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string server_addr; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string secret; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string prepare_token; // 0x28
	[ProtoMember(5)]
	public uint sleep_ms; // 0x30
	[ProtoMember(6)]
	public uint map_id; // 0x34
	[ProtoMember(7)]
	public uint game_mode; // 0x38
	[ProtoMember(8)]
	public uint match_mode; // 0x3C
	[ProtoMember(9)]
	public bool use_cache; // 0x40
	[ProtoMember(11)]
	public uint level_visual_style; // 0x44
	[ProtoMember(12)]
	public uint difficulty; // 0x48
	[ProtoMember(13)]
	public bool first_login; // 0x4C
	[ProtoMember(14)]
	public bool is_in_special_pool; // 0x4D
	[ProtoMember(15)]
	public byte[] workshop_settings; // 0x50
	[ProtoMember(16)]
	public byte[] mode_settings; // 0x58
	[ProtoMember(17)]
	public byte[] object_attribute_settings; // 0x60
	[ProtoMember(18)]
	public List<MatchPregameInfo> pregame_infos; // 0x68
	[ProtoMember(19)]
	[DefaultValue("")]
	public string workshop_code; // 0x70
	[ProtoMember(20)]
	[DefaultValue("")]
	public string workshop_name; // 0x78
	[ProtoMember(21)]
	public EMatch.GroupMode group_mode; // 0x80
	[ProtoMember(22)]
	public bool is_in_emulator_pool; // 0x84
	[ProtoMember(23)]
	public uint mode_template_id; // 0x88
	[ProtoMember(24)]
	public byte[] mini_map_settings; // 0x90
	[ProtoMember(25)]
	public byte[] mini_map_object_settings; // 0x98
	[ProtoMember(26)]
	[DefaultValue("")]
	public string workshop_desc; // 0xA0
	[DefaultValue("")]
	[ProtoMember(27)]
	public string map_cover_url; // 0xA8
	[ProtoMember(28)]
	public bool is_reconnection; // 0xB0
	[ProtoMember(29)]
	public bool is_halfway_join; // 0xB1
	[ProtoMember(30, IsPacked = true)]
	public uint[] tags; // 0xB8
	[ProtoMember(31)]
	public uint min_est_play_time; // 0xC0
	[ProtoMember(32)]
	public uint max_est_play_time; // 0xC4
	[ProtoMember(33)]
	public float like_rate; // 0xC8
	[DefaultValue("")]
	[ProtoMember(34)]
	public string sub_desc; // 0xD0
	[ProtoMember(35, IsPacked = true)]
	public uint[] time_limited_tags; // 0xD8
	[ProtoMember(36)]
	public ulong voice_id; // 0xE0
	[ProtoMember(37)]
	public long notify_subscriber_time; // 0xE8
	[ProtoMember(38)]
	public List<ClanInfo> clan_infos; // 0xF0
	[DefaultValue("")]
	[ProtoMember(39)]
	public string export_settings_url; // 0xF8
	[ProtoMember(40)]
	public uint special_mode_event_id; // 0x100
	[ProtoMember(41)]
	public bool is_spectator; // 0x104
	[DefaultValue("")]
	[ProtoMember(42)]
	public string udp_mask; // 0x108
	[ProtoMember(43)]
	public uint workshop_resource_perm_mark; // 0x110
	[ProtoMember(44)]
	public uint layer_id; // 0x114
	[ProtoMember(45)]
	public ulong shard_key; // 0x118
	[ProtoMember(46)]
	public uint game_pattern_id; // 0x120
	[ProtoMember(47)]
	[DefaultValue("")]
	public string gs_proxy_addr; // 0x128
	[ProtoMember(48)]
	[DefaultValue("")]
	public string gs_proxy_secret; // 0x130
	[ProtoMember(49)]
	[DefaultValue("")]
	public string server_proxy_addr; // 0x138
	[ProtoMember(50)]
	[DefaultValue("")]
	public string gs_proxy_udp_mask; // 0x140
	[ProtoMember(51)]
	public AccountIDCPingInfo voice_ping_info; // 0x148
	[ProtoMember(52)]
	[DefaultValue("")]
	public string original_workshop_code; // 0x150
	[ProtoMember(53)]
	public bool is_friend_half_join; // 0x158
	[ProtoMember(54)]
	public bool enable_honor_challenge; // 0x159
	[ProtoMember(55)]
	public List<string> loading_image_urls; // 0x160
	[ProtoMember(56)]
	public List<string> loading_tips; // 0x168

	// Methods

	// RVA: 0x220A99C Offset: 0x220A99C VA: 0x220A99C
	public void .ctor() { }
}
