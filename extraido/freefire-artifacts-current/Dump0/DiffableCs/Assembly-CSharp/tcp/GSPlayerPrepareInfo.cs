// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GSPlayerPrepareInfo // TypeDefIndex: 2321
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint level; // 0x20
	[ProtoMember(4)]
	public uint avatar_id; // 0x24
	[ProtoMember(5)]
	public uint skin_color; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] clothes; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] slots; // 0x38
	[ProtoMember(8)]
	public ulong group_id; // 0x40
	[ProtoMember(9)]
	public EMatch.GroupMode group_mode; // 0x48
	[ProtoMember(10)]
	public uint room_role; // 0x4C
	[ProtoMember(11)]
	public int ranking_points; // 0x50
	[ProtoMember(12, IsPacked = true)]
	public uint[] skills; // 0x58
	[ProtoMember(13)]
	[DefaultValue("")]
	public string lock_region; // 0x60
	[ProtoMember(14)]
	[DefaultValue("")]
	public string noti_region; // 0x68
	[ProtoMember(15)]
	public uint banner_id; // 0x70
	[ProtoMember(16)]
	public uint head_pic; // 0x74
	[DefaultValue("")]
	[ProtoMember(17)]
	public string clan_name; // 0x78
	[ProtoMember(18)]
	public uint season_rank; // 0x80
	[ProtoMember(19)]
	public List<LoadoutInfo> loadouts; // 0x88
	[ProtoMember(20)]
	public bool has_elite_pass; // 0x90
	[ProtoMember(21)]
	public uint badge_cnt; // 0x94
	[ProtoMember(22)]
	public uint badge_id; // 0x98
	[ProtoMember(23)]
	public bool use_cache; // 0x9C
	[ProtoMember(24)]
	public uint ep_goldlimit_bonus; // 0xA0
	[ProtoMember(25)]
	public bool show_rank; // 0xA4
	[ProtoMember(26)]
	public List<EmoteInfo> emotes; // 0xA8
	[ProtoMember(27)]
	[DefaultValue("")]
	public string group_name; // 0xB0
	[ProtoMember(28)]
	public List<RedEnvelopeInfo> red_envelopes; // 0xB8
	[ProtoMember(29, IsPacked = true)]
	public uint[] shows; // 0xC0
	[ProtoMember(30)]
	public PetInfo pet_info; // 0xC8
	[ProtoMember(31)]
	public uint pve_primary_weapon_skin; // 0xD0
	[ProtoMember(32)]
	public WalletInfo wallet; // 0xD8
	[ProtoMember(33)]
	public uint pin_id; // 0xE0
	[ProtoMember(34)]
	[DefaultValue("")]
	public string group_abbr_name; // 0xE8
	[ProtoMember(35)]
	public uint game_bag_show; // 0xF0
	[ProtoMember(36)]
	public ulong voice_id; // 0xF8
	[ProtoMember(37)]
	public ulong pre_group_id; // 0x100
	[ProtoMember(38)]
	public uint clan_badge; // 0x108
	[ProtoMember(39)]
	public ulong clan_id; // 0x110
	[ProtoMember(40)]
	public uint workshop_team_index; // 0x118
	[ProtoMember(41)]
	public uint peak_rank_pos; // 0x11C
	[ProtoMember(42)]
	public TrainingTokenInfo training_token_info; // 0x120
	[ProtoMember(43)]
	public List<IngameItem> ingame_items; // 0x128
	[ProtoMember(44)]
	public List<ReviveTokenInfo> revive_tokens; // 0x130
	[ProtoMember(45)]
	public uint wta_currency_type; // 0x138
	[ProtoMember(46)]
	public WarmGameInfo warmGame; // 0x140
	[ProtoMember(47)]
	public ChampionshipInfo championship_info; // 0x148
	[ProtoMember(48)]
	public TokenCupMatchInfo cup_info; // 0x150
	[ProtoMember(49)]
	public LinkageInfo linkage_activity_info; // 0x158
	[ProtoMember(50, IsPacked = true)]
	public uint[] clothes_tailor_effects; // 0x160
	[ProtoMember(53)]
	public uint season_rank_sort; // 0x168
	[ProtoMember(54)]
	public uint cs_rank; // 0x16C
	[ProtoMember(55)]
	public uint cs_peak_rank_pos; // 0x170
	[ProtoMember(56, IsPacked = true)]
	public uint[] collection_actions; // 0x178
	[ProtoMember(57)]
	public QuickMsgSettings quick_msg_settings; // 0x180
	[ProtoMember(58, IsPacked = true)]
	public uint[] collection_skill_skins; // 0x188
	[ProtoMember(59)]
	public uint load_out_v2; // 0x190
	[ProtoMember(60)]
	public PVETalentInfo pve_talent; // 0x198
	[ProtoMember(61)]
	public PVEReviveTokenInfo pve_revive_token_info; // 0x1A0
	[ProtoMember(62)]
	public List<PVEBuffTokenInfo> pve_buff_token_info; // 0x1A8
	[ProtoMember(63, IsPacked = true)]
	public uint[] selected_final_shots; // 0x1B0
	[ProtoMember(64)]
	public List<WeaponSkinCustom> weapon_skin_customs; // 0x1B8
	[ProtoMember(65)]
	public WorkshopVipInfo workshop_vip_info; // 0x1C0
	[ProtoMember(66)]
	public uint selected_super_emote; // 0x1C8
	[ProtoMember(67)]
	public bool disable_friend_spectate; // 0x1CC
	[ProtoMember(68)]
	public ulong spectate_account_id; // 0x1D0
	[ProtoMember(69, IsPacked = true)]
	public ulong[] friends_in_game; // 0x1D8
	[ProtoMember(70)]
	public uint cur_day_spec_reward_cnt; // 0x1E0
	[ProtoMember(71)]
	public long cur_day_spec_reward_cnt_time; // 0x1E8
	[ProtoMember(72)]
	public bool workshop_vip_switch; // 0x1F0
	[ProtoMember(73)]
	public BadgeInfo badge_info; // 0x1F8
	[ProtoMember(75)]
	public uint role; // 0x200
	[ProtoMember(76)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x208
	[ProtoMember(77)]
	public uint title_id; // 0x210
	[ProtoMember(78)]
	public uint cs_peak_points; // 0x214
	[ProtoMember(79)]
	public uint avatar_frame; // 0x218
	[DefaultValue("")]
	[ProtoMember(80)]
	public string gp_player_id; // 0x220
	[ProtoMember(81)]
	public List<WorkshopTokenInfo> workshop_token_infos; // 0x228
	[ProtoMember(82)]
	public uint selected_finish_move; // 0x230
	[ProtoMember(83)]
	public AntiAddictionAgeAuthInfo br_auth_info; // 0x238
	[ProtoMember(84)]
	public GuardianTextChatSetting text_chat_setting; // 0x240
	[ProtoMember(85)]
	public GuardianVoiceChatSetting voice_chat_setting; // 0x248
	[ProtoMember(86)]
	public bool is_friend_half_join; // 0x250
	[ProtoMember(87)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x258
	[DefaultValue("")]
	[ProtoMember(88)]
	public string shared_nick_name; // 0x260
	[ProtoMember(89)]
	public AntiAddictionAgeAuthInfo tr_auth_info; // 0x268
	[DefaultValue("")]
	[ProtoMember(90)]
	public string client_version_code; // 0x270
	[ProtoMember(91)]
	public uint selected_mvp_info_board; // 0x278
	[ProtoMember(92)]
	public uint selected_mvp_head_sign; // 0x27C

	// Methods

	// RVA: 0x2210224 Offset: 0x2210224 VA: 0x2210224
	public void .ctor() { }
}
