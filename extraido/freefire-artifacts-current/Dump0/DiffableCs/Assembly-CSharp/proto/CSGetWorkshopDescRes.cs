// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopDescRes // TypeDefIndex: 8897
{

	// Fields
	[ProtoMember(1)]
	public List<WorkshopCustomModeTemplateRuleDesc> template_rule_desc; // 0x10
	[ProtoMember(2)]
	public EWorkshop.QuickJoinSwitchType quick_join_switch; // 0x18
	[ProtoMember(3)]
	public List<WorkshopModeSwitchDesc> mode_switch_desc; // 0x20
	[ProtoMember(4)]
	public List<WorkshopTagMatchDesc> tag_match_desc; // 0x28
	[ProtoMember(5)]
	public WorkshopTagMatchDefaultOptionDesc tag_match_default_option_desc; // 0x30
	[ProtoMember(6)]
	public List<WorkshopEditLevelDesc> edit_level_desc; // 0x38
	[ProtoMember(7)]
	public List<WorkshopCategoryPageDesc> category_page_desc; // 0x40
	[ProtoMember(8)]
	public List<WorkshopRecommendSeriesDesc> recommend_series_desc; // 0x48
	[ProtoMember(10)]
	public List<WorkshopEditorChoiceDesc> editor_choice_descs; // 0x50
	[ProtoMember(11)]
	public WorkshopForbiddenResAndAPI forbidden_res_and_api; // 0x58
	[ProtoMember(12)]
	public List<WorkshopMapSurveyUrlDesc> survey_url_desc; // 0x60
	[ProtoMember(13)]
	public List<WorkshopTemplateConfigDesc> template_config_desc; // 0x68
	[ProtoMember(14)]
	public WorkshopServerConfigDesc workshop_server_config; // 0x70
	[ProtoMember(16)]
	public List<ResourceDownloadInfo> resource_download_infos; // 0x78
	[ProtoMember(17)]
	public List<WorkshopTimeLimitedModeRuleTagDesc> time_limited_tag_desc; // 0x80
	[ProtoMember(18)]
	public WorkshopDataStorageAwardDesc data_storage_award_desc; // 0x88
	[ProtoMember(19)]
	public List<WorkshopHotSearchConfigDesc> hot_search_config_desc; // 0x90
	[ProtoMember(20)]
	public WorkshopSearchConfigDesc search_config_desc; // 0x98
	[ProtoMember(21)]
	public List<ContentPublishChecklistDesc> content_publish_checklist_desc; // 0xA0
	[ProtoMember(22)]
	public List<PublishChecklistStatusDesc> publish_checklist_status; // 0xA8
	[ProtoMember(23)]
	public List<WorkshopMapPoolSortOptionDesc> map_pool_sort_option_desc; // 0xB0
	[ProtoMember(24)]
	public List<WorkshopCreatorPrivilegeDesc> workshop_creator_privilege; // 0xB8
	[ProtoMember(25)]
	public List<WorkshopLeaderboardConfigDesc> leaderboard_config_desc; // 0xC0
	[ProtoMember(26)]
	public WorkshopCreatorFeedbackConfig creator_feedback_config; // 0xC8
	[ProtoMember(27)]
	public List<WorkshopCreatorRewardDesc> creator_reward; // 0xD0
	[ProtoMember(28)]
	public List<WorkshopLevelExpDesc> workshop_level_exp_desc; // 0xD8
	[ProtoMember(30)]
	public List<WorkshopPushControlDesc> push_control_desc; // 0xE0
	[ProtoMember(31)]
	public List<WorkshopPushDetailDesc> push_detail_desc; // 0xE8

	// Methods

	// RVA: 0x3CA4148 Offset: 0x3CA4148 VA: 0x3CA4148
	public void .ctor() { }
}
