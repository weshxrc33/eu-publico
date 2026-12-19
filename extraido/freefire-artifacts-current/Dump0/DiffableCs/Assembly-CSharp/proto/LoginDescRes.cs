// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoginDescRes : IMessage // TypeDefIndex: 8311
{

	// Fields
	[ProtoMember(1)]
	public CSGetAdvertRes advert_res; // 0x10
	[ProtoMember(2)]
	public CSGetAllSwitchsRes switchs_res; // 0x18
	[ProtoMember(3)]
	public CSGetActivityDescRes activity_res; // 0x20
	[ProtoMember(4)]
	public CSGetGachaDescRes gacha_res; // 0x28
	[ProtoMember(5)]
	public CSGetCurrentOrRecentRankingSeasonConfigRes ranking_res; // 0x30
	[ProtoMember(8)]
	public CSGetHideAvatarRes hide_res; // 0x38
	[ProtoMember(9)]
	public CSGetTreasureBoxRes treasure_res; // 0x40
	[ProtoMember(10)]
	public CSGetBundleRes bundle_res; // 0x48
	[ProtoMember(11)]
	public CSGetGiftStoreRes gift_store_res; // 0x50
	[ProtoMember(12)]
	public RankingMatchParam ranking_match_param; // 0x58
	[ProtoMember(13)]
	public GetRankingItemRankConfigRes ranking_item_rank; // 0x60
	[ProtoMember(14)]
	public CSGetDiscountStoreDescRes discount_store_res; // 0x68
	[ProtoMember(15)]
	public CSGetRankingActivityConfigRes ranking_activity_config_res; // 0x70
	[ProtoMember(16)]
	public CSGetGoogleRewardsDescRes google_rewards_desc; // 0x78
	[ProtoMember(17)]
	public CSGetFullscreenCgRes fullscreen_cg_res; // 0x80
	[ProtoMember(18)]
	public CSGetGameBonusEventDescRes game_bonus_event_res; // 0x88
	[ProtoMember(19)]
	public CSChampionshipBasicInfoRes championship_basic_info_res; // 0x90
	[ProtoMember(20)]
	public CSGetStoreTabRes store_tab_res; // 0x98
	[ProtoMember(21)]
	public CSGetFullscreenItemRes fullscreen_item_res; // 0xA0
	[ProtoMember(23)]
	public CSGetAvatarAwakenRes avatar_awaken_res; // 0xA8
	[ProtoMember(25)]
	public DiamondCostRes diamond_cost_res; // 0xB0
	[ProtoMember(26)]
	public CSGetIPTagConfigRes ip_tag_config_res; // 0xB8
	[ProtoMember(27)]
	public CSGetCurrentOrRecentCSRankingSeasonConfigRes cs_ranking_res; // 0xC0
	[ProtoMember(28)]
	public CSGetGoPosRes gopos_res; // 0xC8
	[ProtoMember(29)]
	public CSGetMysteryExpressionRes mystery_expression_res; // 0xD0
	[ProtoMember(30)]
	public CSGetExchangeCurrencyAllDescRes exchange_currency_all_res; // 0xD8
	[ProtoMember(31)]
	public CSGetPayLevelConfigRes pay_level_config_res; // 0xE0
	[ProtoMember(33)]
	public CSGetRoleDebrisDescRes role_debris_desc; // 0xE8
	[ProtoMember(34)]
	public GetOppositeSexModelRes opposite_sex_model_res; // 0xF0
	[ProtoMember(35)]
	public long weapon_skin_system_time; // 0xF8
	[ProtoMember(36)]
	public CSGetRateAppSwitchRes rate_app_switch_res; // 0x100
	[ProtoMember(37)]
	public CSGetLiveDescRes live_desc_res; // 0x108
	[ProtoMember(38)]
	public CSGetAndroidApplicationToDetectRes android_apps_to_detect_res; // 0x110
	[ProtoMember(39)]
	public CSGetOptionalBundleRes optional_bundle_res; // 0x118
	[ProtoMember(40)]
	public CSGetExchangeCurrencyLocalRes exchange_currency_local; // 0x120
	[ProtoMember(42)]
	public CSClanLuckyBagInfoDescRes clan_lucky_bag_info; // 0x128
	[ProtoMember(43)]
	public CSGetUniversalLinkSettingRes universal_link_setting_res; // 0x130
	[ProtoMember(44)]
	public CSShareSettingDescRes share_setting_desc; // 0x138
	[ProtoMember(45)]
	public CSGetAllFriendDescRes friend_desc; // 0x140
	[ProtoMember(46)]
	public CSSkinTimelineDescRes skin_timeline_res; // 0x148
	[ProtoMember(47)]
	public CSQuitControlDescRes quit_control_desc; // 0x150
	[ProtoMember(49)]
	public GetPatchOptionalResManagerUpdateRes patch_optional_res_manager_update_res; // 0x158
	[ProtoMember(50)]
	public CSGetPreviewWebDescRes preview_web_desc; // 0x160
	[ProtoMember(51)]
	public CSGetChatWebWhiteListRes chat_web_white_list_res; // 0x168
	[ProtoMember(52)]
	public CSGetFullscreenABTestRes fullscreen_ab_test_res; // 0x170
	[ProtoMember(54)]
	public CSGetTeamingRankRuleDescRes teaming_rank_rule_desc; // 0x178
	[ProtoMember(55)]
	public List<BonusCardDesc> bonus_cards; // 0x180
	[ProtoMember(56)]
	public CSGetWeaponPermanentRes weapon_permanent_res; // 0x188
	[ProtoMember(57)]
	public List<RankingCardDesc> ranking_card_descs; // 0x190
	[ProtoMember(58)]
	public List<CSRankingCardDesc> cs_ranking_card_descs; // 0x198
	[ProtoMember(59)]
	public CSGetCustomerReportRes customer_report_res; // 0x1A0
	[ProtoMember(60)]
	public CSAntiHackCenterDescRes anti_hack_center_desc; // 0x1A8
	[ProtoMember(61)]
	public List<WeaponExpLevelDesc> weapon_exp_level_desc; // 0x1B0
	[ProtoMember(62)]
	public BuddySkillSettingDesc buddy_skill_setting; // 0x1B8
	[ProtoMember(63)]
	public List<ReleaseVersion> release_version_list; // 0x1C0
	[ProtoMember(64)]
	public CSGameCloseInfoDescRes game_close_info; // 0x1C8
	[ProtoMember(65)]
	public List<ItemNumLimitDesc> item_num_limit_descs; // 0x1D0
	[ProtoMember(66)]
	public CSWebViewSettingDescRes web_view_setting_desc; // 0x1D8
	[ProtoMember(67)]
	public CSNewModeBubbleDescRes new_mode_bubble_descs; // 0x1E0
	[ProtoMember(68)]
	public List<PrivilegeConfigDesc> privilege_config; // 0x1E8
	[ProtoMember(69)]
	public List<AvatarProficiencyRewardDesc> avatar_proficiency_reward_descs; // 0x1F0
	[ProtoMember(70)]
	public List<AvatarProficiencyLevelDesc> avatar_proficiency_level_descs; // 0x1F8
	[ProtoMember(71)]
	public List<RandomSkinSwitchDesc> random_skin_switches; // 0x200
	[ProtoMember(72)]
	public CSGetShoppingMallScreenRes shopping_mall_screen_res; // 0x208
	[ProtoMember(73)]
	public CSGetRevenueEntranceShowDescRes revenue_entrance_show_res; // 0x210
	[ProtoMember(74)]
	public List<VeteranRankBuffTimeDesc> veteran_rank_buff_time_desc; // 0x218
	[ProtoMember(75)]
	public uint coins_limit_out_game_weekly; // 0x220
	[ProtoMember(76)]
	public CSGetIAPStoreDescRes iap_store_desc; // 0x228
	[ProtoMember(77)]
	public List<GameplayFeedbackDesc> gameplay_feedback_descs; // 0x230
	[ProtoMember(78)]
	public List<ClanActivenessAwardDesc> clan_activeness_award; // 0x238
	[ProtoMember(79)]
	public CSGetSeasonYearDescRes season_year_desc; // 0x240
	[ProtoMember(80)]
	public CSGuildWarBasicInfoRes guild_war_basic_info; // 0x248
	[ProtoMember(81)]
	public List<ClanActiveShowDesc> clan_active_show; // 0x250
	[ProtoMember(82)]
	public CSGetNewPlayerSurveyEntranceDescRes new_player_survey_entrance_desc; // 0x258
	[ProtoMember(83)]
	public List<AvatarJumpDesc> avatar_jump_descs; // 0x260
	[ProtoMember(84)]
	public List<InGameQuickChatItemDesc> in_game_quick_chat_items; // 0x268
	[ProtoMember(85)]
	public InventorySwitchDesc inventory_switch_desc; // 0x270
	[ProtoMember(86)]
	public CSGetMatchmakingTipsNewDescRes matchmaking_tips_new_desc; // 0x278
	[ProtoMember(87)]
	public WishSettingDesc wish_setting_desc; // 0x280
	[ProtoMember(88)]
	public CSGetGameplayAffixDescRes gameplay_affix_desc; // 0x288
	[ProtoMember(89)]
	public List<NewTeamLabelDesc> new_team_label_descs; // 0x290
	[ProtoMember(90)]
	public RecruitVarDesc recruit_var_desc; // 0x298
	[ProtoMember(91)]
	public CSAccountCenterDescRes acct_center_desc; // 0x2A0
	[ProtoMember(92)]
	public List<SpectateRankLimitDesc> spectate_rank_limit_descs; // 0x2A8
	[ProtoMember(93)]
	public CSGetOccupationDescRes occupation_desc; // 0x2B0
	[ProtoMember(94)]
	public List<LocalEventEntranceDesc> local_event_entrance_descs; // 0x2B8
	[ProtoMember(95)]
	public uint warn_window_min_ping; // 0x2C0
	[ProtoMember(96)]
	public List<HelperMessageDesc> helper_message_descs; // 0x2C8
	[ProtoMember(97)]
	public List<WorkshopFriendStatesSwitchDesc> friend_states_switch_desc; // 0x2D0
	[ProtoMember(98)]
	public List<profileModuleSwitchDesc> profile_module_switch_res; // 0x2D8
	[ProtoMember(99)]
	public List<GamePatternConfigDesc> game_pattern_configs; // 0x2E0
	[ProtoMember(100)]
	public NewbieBundleDesc newbie_bundle_config; // 0x2E8
	[ProtoMember(102, IsPacked = true)]
	public uint[] wish_hot_items; // 0x2F0
	[ProtoMember(103)]
	public List<OgTagConfigDesc> og_tag_config_descs; // 0x2F8
	[ProtoMember(104)]
	public bool login_desc_get_account_switch; // 0x300
	[ProtoMember(105)]
	public List<OgTagItemDesc> og_tag_item_descs; // 0x308
	[ProtoMember(106)]
	public List<SpectateCurrencyRewardDesc> spectate_currency_rewards; // 0x310
	[ProtoMember(107)]
	public SpectateCurrencySettingDesc spectate_currency_setting; // 0x318
	[ProtoMember(108)]
	public List<NewPlayerUnlockFeatureDesc> new_player_unlock_feature_desc; // 0x320
	[ProtoMember(109)]
	public List<AppIconRegionDesc> app_icon_region_desc; // 0x328
	[ProtoMember(110)]
	public uint winter_land_24b_weather_id; // 0x330
	[ProtoMember(111)]
	public List<RebateCardDesc> rebate_card_descs; // 0x338
	[ProtoMember(112)]
	public ClanDiamondAwardSettingDesc clan_diamond_award_setting; // 0x340
	[ProtoMember(113)]
	public CSGetHippoInventoryBaseDescRes hippo_inventory_desc; // 0x348
	[ProtoMember(114)]
	public CSGetCurrentOrRecentHippoRankingSeasonConfigRes hippo_ranking_desc; // 0x350
	[ProtoMember(115)]
	public RankingTipsABTestDesc ranking_tips_ab_test_desc; // 0x358
	[ProtoMember(116, IsPacked = true)]
	public uint[] create_25b_building_ids; // 0x360
	[ProtoMember(117)]
	public ReturnPlayerConfigDesc return_player_config_desc; // 0x368
	[ProtoMember(118)]
	public List<TeamUpRecommendConfigDesc> team_up_recommend_config_desc; // 0x370
	[ProtoMember(119)]
	public List<AIAssistantSuggestedQuestionsTableDesc> ai_assistant_suggested_questions_desc; // 0x378
	[ProtoMember(120)]
	public List<LoadoutModePresetCorrelationDesc> loadout_mode_preset_correlation_list; // 0x380
	[ProtoMember(121)]
	public List<GroupPhotoTemplateDesc> group_photo_template_desc; // 0x388
	[ProtoMember(122)]
	public List<PhotoFrameConfigDesc> photo_frame_config_desc; // 0x390
	[ProtoMember(123)]
	public List<StickerConfigDesc> sticker_config_desc; // 0x398
	[ProtoMember(124)]
	public List<MapProtectionDesc> map_protection_descs; // 0x3A0
	[ProtoMember(125)]
	public CSGetPrimeDescsRes prime_desc; // 0x3A8
	[ProtoMember(126)]
	public List<TreasureTable> treasure_table_desc; // 0x3B0
	[ProtoMember(127)]
	public List<InGameBonusDesc> in_game_bonus; // 0x3B8
	[ProtoMember(128)]
	public List<WebLimitDesc> web_limit_descs; // 0x3C0
	[ProtoMember(129)]
	public List<SeasonLimitedItemDesc> season_limited_items; // 0x3C8
	[ProtoMember(130)]
	public CSGetCurrentOrRecentCSPeakSeasonConfigRes cs_peak_desc; // 0x3D0
	[ProtoMember(131)]
	public List<LeaderboardRankingCdtDesc> leaderboard_ranking_cdt_desc; // 0x3D8
	[ProtoMember(132)]
	public CSSquadTreasureDescsRes squad_treasure_desc; // 0x3E0
	[ProtoMember(133)]
	public List<WebExternalBrowserLimit> web_external_browser_limit; // 0x3E8
	[ProtoMember(134)]
	public GiftStoreCDNDesc gift_store_cdn_desc; // 0x3F0
	[ProtoMember(135)]
	public List<PhotoDecoretonsConfigDesc> photo_decoretons_config_desc; // 0x3F8
	[ProtoMember(136)]
	public CSGetCDNSourceUpdateRes cdn_source_update_res; // 0x400
	[ProtoMember(137)]
	public List<GroupPhotoModelSettingDesc> group_photo_model_setting_desc; // 0x408
	[ProtoMember(138)]
	public CSGetRelayMartDescRes relay_mart_desc; // 0x410
	[ProtoMember(139)]
	public List<VoicePackageDesc> voice_package_desc; // 0x418
	[ProtoMember(140)]
	public List<AvatarNewDesc> avatar_new_descs; // 0x420
	[ProtoMember(141)]
	public List<PhotoFilterSettingDesc> photo_filter_setting_desc; // 0x428
	[ProtoMember(142)]
	public List<AgePolicyPreCheckDesc> age_policy_pre_checks; // 0x430
	[ProtoMember(143)]
	public List<FirstTabDesc> first_tab_desc; // 0x438
	[ProtoMember(144)]
	public List<SecondTabDesc> second_tab_desc; // 0x440
	[ProtoMember(145)]
	public List<GroupPhotoTemplateConfigDesc> group_photo_template_config_desc; // 0x448
	[ProtoMember(146)]
	public List<CollectionCustomDesc> collection_custom_descs; // 0x450
	[ProtoMember(147)]
	public CSGetDrawShopDescRes draw_shop_desc; // 0x458
	[ProtoMember(148)]
	public WebViewRegionalSettingsDesc web_view_regional_settings_desc; // 0x460
	[ProtoMember(149)]
	public List<CustomSortIDDesc> custom_sort_id_descs; // 0x468
	[ProtoMember(150)]
	public List<RecommendShowDesc> recommend_show_desc; // 0x470
	[ProtoMember(151)]
	public CSGetTeamingScoreRuleDescRes teaming_score_rule_desc; // 0x478
	[ProtoMember(152)]
	public List<NewHelperParamDesc> new_helper_param_desc; // 0x480
	[ProtoMember(153)]
	public List<EsportsWebLinkDesc> esports_web_link_descs; // 0x488
	[ProtoMember(154)]
	public CSGetMysteryExpressionNewRes mystery_expression_new_res; // 0x490
	[ProtoMember(155)]
	public List<string> clan_open_cross_regions; // 0x498
	[ProtoMember(156)]
	public List<CollectionInfoBoardDesc> collection_info_board_descs; // 0x4A0
	[ProtoMember(157)]
	public List<CollectionHeadSignDesc> collection_head_sign_descs; // 0x4A8
	[ProtoMember(158)]
	public List<RankCallsignAwardDesc> rank_callsign_awards; // 0x4B0
	[ProtoMember(159)]
	public EventPushParamDesc event_push_param_desc; // 0x4B8
	[ProtoMember(160)]
	public List<TenthSpecialSysDesc> tenth_special_sys_desc_list; // 0x4C0
	[ProtoMember(161)]
	public List<SpecialMailDesc> special_mail_descs; // 0x4C8

	// Methods

	// RVA: 0x3BB41D8 Offset: 0x3BB41D8 VA: 0x3BB41D8
	public void .ctor() { }

	// RVA: 0x3BB5498 Offset: 0x3BB5498 VA: 0x3BB5498 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
