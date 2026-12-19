// Dll : Assembly-CSharp.dll
// Namespace: COW
[ProtoContract]
public class SettingDetail // TypeDefIndex: 24767
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string hud_pos; // 0x10
	[ProtoMember(2)]
	public int quality; // 0x18
	[ProtoMember(3)]
	public int language; // 0x1C
	[ProtoMember(4)]
	public int brightness; // 0x20
	[ProtoMember(5)]
	public int FPSSetting; // 0x24
	[ProtoMember(6)]
	public int shadow; // 0x28
	[ProtoMember(7)]
	public int resolution; // 0x2C
	[ProtoMember(8)]
	public int minimapMode; // 0x30
	[ProtoMember(9)]
	public bool minimapScale; // 0x34
	[ProtoMember(10)]
	public float sensitivity; // 0x38
	[ProtoMember(11)]
	public float aux_aim_sensitivity; // 0x3C
	[ProtoMember(12)]
	public float scope_sensitivity_1x; // 0x40
	[ProtoMember(13)]
	public float scope_sensitivity_2x; // 0x44
	[ProtoMember(14)]
	public float scope_sensitivity_4x; // 0x48
	[ProtoMember(15)]
	public float scope_sensitivity_8x; // 0x4C
	[ProtoMember(16)]
	public int aim_assist; // 0x50
	[ProtoMember(17)]
	public int left_fire; // 0x54
	[ProtoMember(18)]
	public int change_weapon; // 0x58
	[ProtoMember(19)]
	public int reload; // 0x5C
	[ProtoMember(20)]
	public int open_scope_operate; // 0x60
	[ProtoMember(21)]
	public int vehicle_control_mode; // 0x64
	[ProtoMember(22)]
	public int auto_slide; // 0x68
	[ProtoMember(23)]
	public int auto_pickup; // 0x6C
	[ProtoMember(24)]
	public int use_auxaim; // 0x70
	[ProtoMember(25)]
	public int ingame_tips_mode; // 0x74
	[ProtoMember(26)]
	public int damage_setting; // 0x78
	[ProtoMember(27)]
	public bool auto_switch_weapon; // 0x7C
	[ProtoMember(28)]
	public bool hit_hint; // 0x7D
	[ProtoMember(29)]
	public int blood_mode; // 0x80
	[ProtoMember(30)]
	public int auto_pickup_weapon; // 0x84
	[ProtoMember(31)]
	public int auto_pickup_armor; // 0x88
	[ProtoMember(32)]
	public int auto_pickup_medkit; // 0x8C
	[ProtoMember(33)]
	public int auto_pickup_bullet; // 0x90
	[ProtoMember(34)]
	public int auto_pickup_attachment; // 0x94
	[ProtoMember(35)]
	public int auto_pickup_throws; // 0x98
	[ProtoMember(36)]
	public int auto_pickup_special; // 0x9C
	[ProtoMember(37)]
	public int auto_pickup_actitem; // 0xA0
	[ProtoMember(38)]
	public int auto_pickup_speed; // 0xA4
	[ProtoMember(39)]
	public float music_volume; // 0xA8
	[ProtoMember(40)]
	public float sound_effect_volume; // 0xAC
	[ProtoMember(41)]
	public float game_voice_volume; // 0xB0
	[ProtoMember(42)]
	public bool should_notify; // 0xB4
	[ProtoMember(43)]
	public bool should_notify_free_gachas; // 0xB5
	[ProtoMember(44)]
	public bool accept_unknown_player_group_invite; // 0xB6
	[ProtoMember(45)]
	public bool download_centre_need_show; // 0xB7
	[DefaultValue("")]
	[ProtoMember(46)]
	public string hud_new_pos; // 0xB8
	[ProtoMember(47)]
	public int hud_selected; // 0xC0
	[ProtoMember(48)]
	public int grenade_direction; // 0xC4
	[ProtoMember(49)]
	public int grenade_direction_new; // 0xC8
	[ProtoMember(50)]
	public bool accept_group_invite; // 0xCC
	[ProtoMember(51)]
	public bool accept_reservation_invite; // 0xCD
	[ProtoMember(52)]
	public bool name_classic_enable; // 0xCE
	[ProtoMember(53)]
	public int filter_type; // 0xD0
	[ProtoMember(54)]
	public int grenade2_direction; // 0xD4
	[ProtoMember(55)]
	public int grenade2_direction_new; // 0xD8
	[ProtoMember(56)]
	public byte[] hud_1_zip; // 0xE0
	[ProtoMember(57)]
	public byte[] hud_2_zip; // 0xE8
	[ProtoMember(58)]
	public int grenade_slot_count; // 0xF0
	[ProtoMember(59)]
	public int auto_pickup_FFToken; // 0xF4
	[ProtoMember(60)]
	public bool RunningSettingMode; // 0xF8
	[ProtoMember(61)]
	public int stacked_kill_mode; // 0xFC
	[ProtoMember(62)]
	public int RunningNewSettingMode; // 0x100
	[ProtoMember(63)]
	public int use_auxaim_parachute; // 0x104
	[ProtoMember(64)]
	public int use_auxaim_dash; // 0x108
	[ProtoMember(65)]
	public int use_auxaim_drive; // 0x10C
	[ProtoMember(66)]
	public float kill_sound_effect_volume; // 0x110
	[ProtoMember(67)]
	public List<AutoPickupPreferenceInfo> autopick_setting; // 0x118
	[ProtoMember(68)]
	public float ugc_camera_move_speed; // 0x120
	[ProtoMember(69)]
	public bool ugc_accept_friend_group_invite; // 0x124
	[ProtoMember(70)]
	public bool auto_equip_default_music; // 0x125
	[ProtoMember(71)]
	public bool smart_ice_wall; // 0x126
	[ProtoMember(72)]
	public bool special_character_voice; // 0x127
	[ProtoMember(73)]
	public byte[] hud_3_zip; // 0x128
	[DefaultValue("")]
	[ProtoMember(74)]
	public string hud_three_pos; // 0x130
	[ProtoMember(75)]
	public bool auto_download_in_wifi_state; // 0x138
	[ProtoMember(76)]
	public float game_voice_balance; // 0x13C
	[ProtoMember(77)]
	public int grenade_direction_three; // 0x140
	[ProtoMember(78)]
	public int grenade2_direction_three; // 0x144
	[ProtoMember(79)]
	public bool network_optimize_multi_session; // 0x148
	[ProtoMember(80)]
	public int cross_hair_mode; // 0x14C
	[ProtoMember(81)]
	public int cross_hair_reload; // 0x150
	[ProtoMember(82)]
	public bool br_scoreboard; // 0x154
	[ProtoMember(83)]
	public bool br_scoreboard_open_mode; // 0x155
	[ProtoMember(84)]
	public bool auto_hide_pet_on_start; // 0x156
	[ProtoMember(85)]
	public bool hit_armor_hint; // 0x157
	[ProtoMember(86)]
	public bool smart_icewall_show; // 0x158
	[ProtoMember(87)]
	public int item_finder_mode; // 0x15C
	[ProtoMember(88)]
	public bool enable_mobile_replay; // 0x160
	[ProtoMember(89)]
	public bool game_voice_background; // 0x161
	[ProtoMember(90)]
	public bool game_voice_auto_balance; // 0x162
	[ProtoMember(91)]
	public int inventory_combine_state; // 0x164
	[ProtoMember(92)]
	public bool cs_shop_show_teammate_weapon_info; // 0x168
	[ProtoMember(93)]
	public bool invite_notify_state; // 0x169
	[ProtoMember(94)]
	public bool hide_teammate_name; // 0x16A
	[ProtoMember(95)]
	[DefaultValue("")]
	public string hud_vehicle_pos; // 0x170
	[ProtoMember(96)]
	public byte[] hud_vehicle_zip; // 0x178
	[ProtoMember(97)]
	public int CollectionEffect; // 0x180
	[ProtoMember(98)]
	public int ugc_subscribe_recommend; // 0x184
	[ProtoMember(99)]
	public bool player_outline; // 0x188
	[ProtoMember(100)]
	public bool send_remind_notify_state; // 0x189
	[ProtoMember(101)]
	public bool HD_login_video; // 0x18A
	[ProtoMember(102)]
	public int HD_show_max_lobby_state; // 0x18C
	[ProtoMember(103)]
	public int HD_audio_engine; // 0x190
	[ProtoMember(104)]
	public int HD_show_my_lobby_on; // 0x194
	[ProtoMember(105)]
	public int HD_show_captain_lobby_on; // 0x198
	[ProtoMember(106)]
	public bool HD_use_Animation; // 0x19C
	[ProtoMember(107)]
	public int HD_weapon_effect_on; // 0x1A0
	[ProtoMember(108)]
	public int HD_texture_on; // 0x1A4
	[ProtoMember(109)]
	public int HD_vehicle_vfx_on; // 0x1A8
	[ProtoMember(110)]
	public bool HD_max_setting_was_uploaded; // 0x1AC
	[ProtoMember(111)]
	public bool player_stats_show_sp; // 0x1AD
	[ProtoMember(112)]
	public int player_hint_type; // 0x1B0
	[ProtoMember(113)]
	public bool lobby_vibrate; // 0x1B4
	[ProtoMember(114)]
	public bool friend_invitation_push; // 0x1B5
	[ProtoMember(115)]
	public bool friend_recommend; // 0x1B6
	[ProtoMember(116)]
	public bool chat_bubble; // 0x1B7
	[ProtoMember(117)]
	public bool gameresult_friend_recommend; // 0x1B8
	[ProtoMember(118)]
	public bool gameresult_invite_recommend; // 0x1B9
	[ProtoMember(119)]
	public bool cupmatch_accept_invitation; // 0x1BA
	[ProtoMember(120)]
	public bool request_joincupteam_notification; // 0x1BB
	[ProtoMember(121)]
	public bool emoji_recieve; // 0x1BC
	[ProtoMember(122)]
	public bool barrage_friendship; // 0x1BD
	[ProtoMember(123)]
	public bool barrage_guildwar; // 0x1BE
	[ProtoMember(124)]
	public float gamevoice_volume_balance; // 0x1C0
	[ProtoMember(125)]
	public int vibrate_footsteps; // 0x1C4
	[ProtoMember(126)]
	public int vibrate_gunshoots; // 0x1C8
	[ProtoMember(127)]
	public int vibrate_takingdamage; // 0x1CC
	[ProtoMember(128)]
	public int vibrate_weapondamage; // 0x1D0
	[ProtoMember(129)]
	public int vibrate_invehicledamage; // 0x1D4
	[ProtoMember(130)]
	public int vibrate_collision; // 0x1D8
	[ProtoMember(131)]
	public int vibrate_roulette; // 0x1DC
	[ProtoMember(132)]
	public int vibrate_pickupitem; // 0x1E0
	[ProtoMember(133)]
	public float sensitivity_preset; // 0x1E4
	[ProtoMember(134)]
	public float aux_aim_sensitivity_preset; // 0x1E8
	[ProtoMember(135)]
	public float scope_sensitivity_1x_preset; // 0x1EC
	[ProtoMember(136)]
	public float scope_sensitivity_2x_preset; // 0x1F0
	[ProtoMember(137)]
	public float scope_sensitivity_4x_preset; // 0x1F4
	[ProtoMember(138)]
	public float scope_sensitivity_8x_preset; // 0x1F8
	[ProtoMember(139)]
	public int sensitivity_using_preset; // 0x1FC
	[ProtoMember(140)]
	public bool is_OB48_setting_uploaded; // 0x200
	[ProtoMember(141)]
	public bool Receive_TeamUpRecommend; // 0x201
	[ProtoMember(142)]
	public bool team_outline; // 0x202
	[ProtoMember(143)]
	public bool bot_agent_switch; // 0x203
	[ProtoMember(144)]
	public float bot_agent_voice_volume; // 0x204
	[ProtoMember(145)]
	public bool bot_agent_cat_feedback; // 0x208
	[ProtoMember(146)]
	public bool bot_agent_cat_loot; // 0x209
	[ProtoMember(147)]
	public bool bot_agent_cat_operation; // 0x20A
	[ProtoMember(148)]
	public bool bot_agent_cat_gunhelper; // 0x20B
	[ProtoMember(149)]
	public bool bot_agent_cat_survivetip; // 0x20C
	[ProtoMember(150)]
	public bool bot_agent_cat_cooperation; // 0x20D
	[ProtoMember(151)]
	public int auto_upload_switch_open; // 0x210
	[ProtoMember(152)]
	public bool smart_icewall_change_back_weapon; // 0x214
	[ProtoMember(153)]
	public int smooth_high_frame; // 0x218
	[ProtoMember(154)]
	public bool hud_button_hit; // 0x21C
	[ProtoMember(155)]
	public bool damage_label_total; // 0x21D
	[ProtoMember(156)]
	public bool ffo_porting_flag_50; // 0x21E
	[ProtoMember(157)]
	public bool ai_chat_in_game_switch; // 0x21F
	[ProtoMember(158)]
	public bool ai_chat_in_ugc_switch; // 0x220
	[ProtoMember(159)]
	public bool show_cd_time_txt; // 0x221
	[ProtoMember(160)]
	public byte[] hud_4_zip; // 0x228
	[ProtoMember(161)]
	public bool ff_porting_flag_51; // 0x230
	[ProtoMember(162)]
	public bool is_nortch_screen; // 0x231
	[ProtoMember(163)]
	public float screen_width; // 0x234
	[ProtoMember(164)]
	public float screen_height; // 0x238
	[ProtoMember(165)]
	public float NGUI_screen_width; // 0x23C
	[ProtoMember(166)]
	public float NGUI_screen_height; // 0x240
	[ProtoMember(167)]
	public bool bot_agent_cs_switch; // 0x244
	[ProtoMember(168)]
	public float bot_agent_cs_voice_volume; // 0x248
	[ProtoMember(169)]
	public bool bot_agent_cs_rule; // 0x24C
	[ProtoMember(170)]
	public bool bot_agent_cs_shop; // 0x24D
	[ProtoMember(171)]
	public bool bot_agent_cs_battle; // 0x24E
	[ProtoMember(172)]
	public bool bot_agent_cs_map; // 0x24F
	[ProtoMember(173)]
	public bool sound_voice_hold_talk; // 0x250
	[ProtoMember(174)]
	public bool sound_voice_hold_talk_privacy; // 0x251
	[ProtoMember(175)]
	public bool in_game_quick_chat_v2; // 0x252
	[ProtoMember(176)]
	public bool mute_non_pre_match_teammate; // 0x253
	[ProtoMember(177)]
	public bool nearby_people_discoverable; // 0x254
	[ProtoMember(178)]
	public bool nearby_people_location_precision; // 0x255
	[ProtoMember(179)]
	public bool is_OB53_setting_uploaded; // 0x256
	[ProtoMember(180)]
	public int moving_joystick_mode; // 0x258
	[ProtoMember(181)]
	public bool is_OB54_setting_uploaded; // 0x25C
	[ProtoMember(182)]
	public int vibrate_driving; // 0x260
	[ProtoMember(183)]
	public int enemy_fire_hint; // 0x264
	[ProtoMember(184)]
	public int auto_quick_message; // 0x268
	[ProtoMember(185)]
	public bool emote_only_1p_audio; // 0x26C
	[ProtoMember(186)]
	public bool game_voice_balance_is_close; // 0x26D
	[ProtoMember(187)]
	public bool cs_safezone_edge_audio_is_close; // 0x26E
	[ProtoMember(188)]
	public bool is_OB56_setting_uploaded; // 0x26F
	[ProtoMember(189)]
	public int debuff_icon_display; // 0x270

	// Methods

	// RVA: 0x44DE170 Offset: 0x44DE170 VA: 0x44DE170
	public void .ctor() { }

	// RVA: 0x44DE258 Offset: 0x44DE258 VA: 0x44DE258
	public void InitDefaultSetting() { }
}
