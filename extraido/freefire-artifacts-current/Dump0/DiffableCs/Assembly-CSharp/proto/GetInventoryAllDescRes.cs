// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GetInventoryAllDescRes // TypeDefIndex: 7821
{

	// Fields
	[ProtoMember(1)]
	public CSGetBundleRes bundle; // 0x10
	[ProtoMember(2)]
	public GetRankingItemRankConfigRes ranking_item_rank_config; // 0x18
	[ProtoMember(3)]
	public CSGetFullscreenItemRes full_screen_item; // 0x20
	[ProtoMember(4)]
	public CSGetRoleDebrisDescRes role_debris; // 0x28
	[ProtoMember(5)]
	public long weapon_skin_system_time; // 0x30
	[ProtoMember(6)]
	public CSGetOptionalBundleRes optional_bundle; // 0x38
	[ProtoMember(7)]
	public CSSkinTimelineDescRes skin_timeline; // 0x40
	[ProtoMember(8)]
	public CSGetPreviewWebDescRes preview_web; // 0x48
	[ProtoMember(10)]
	public List<BonusCardDesc> bonus_cards; // 0x50
	[ProtoMember(11)]
	public CSGetWeaponPermanentRes weapon_permanent; // 0x58
	[ProtoMember(12)]
	public List<RankingCardDesc> ranking_card_descs; // 0x60
	[ProtoMember(13)]
	public List<CSRankingCardDesc> cs_ranking_card_descs; // 0x68
	[ProtoMember(14)]
	public List<ItemNumLimitDesc> item_num_limit_descs; // 0x70
	[ProtoMember(15)]
	public List<PrivilegeConfigDesc> privilege_config; // 0x78
	[ProtoMember(16)]
	public List<RandomSkinSwitchDesc> random_skin_switches; // 0x80
	[ProtoMember(17)]
	public uint coins_limit_out_game_weekly; // 0x88
	[ProtoMember(18)]
	public List<InGameQuickChatItemDesc> in_game_quick_chat_items; // 0x90
	[ProtoMember(19)]
	public InventorySwitchDesc inventory_switch_desc; // 0x98
	[ProtoMember(20)]
	public WishSettingDesc wish_setting_desc; // 0xA0
	[ProtoMember(21)]
	public List<OgTagConfigDesc> og_tag_config_descs; // 0xA8
	[ProtoMember(22)]
	public List<OgTagItemDesc> og_tag_item_descs; // 0xB0
	[ProtoMember(23)]
	public List<SeasonLimitedItemDesc> season_limited_items; // 0xB8
	[ProtoMember(24)]
	public List<FirstTabDesc> first_tab_desc; // 0xC0
	[ProtoMember(25)]
	public List<SecondTabDesc> second_tab_desc; // 0xC8
	[ProtoMember(26)]
	public List<CollectionCustomDesc> collection_custom_descs; // 0xD0
	[ProtoMember(27)]
	public List<CustomSortIDDesc> custom_sort_id_descs; // 0xD8
	[ProtoMember(28)]
	public List<CollectionInfoBoardDesc> collection_info_board_descs; // 0xE0
	[ProtoMember(29)]
	public List<CollectionHeadSignDesc> collection_head_sign_descs; // 0xE8
	[ProtoMember(30)]
	public List<RankCallsignAwardDesc> rank_callsign_awards; // 0xF0

	// Methods

	// RVA: 0x3B9A69C Offset: 0x3B9A69C VA: 0x3B9A69C
	public void .ctor() { }
}
