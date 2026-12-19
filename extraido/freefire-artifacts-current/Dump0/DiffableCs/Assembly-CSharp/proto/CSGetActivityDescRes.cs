// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetActivityDescRes : IMessage // TypeDefIndex: 7912
{

	// Fields
	[ProtoMember(1)]
	public List<ClientActivityDesc> activity_descs; // 0x10
	[ProtoMember(2)]
	public List<ActivityFestivalDesc> activity_festivals; // 0x18
	[ProtoMember(3)]
	public List<ClientActivityEntranceSwitchDesc> entrance_list; // 0x20
	[ProtoMember(4)]
	public List<ClientActivityBingoInfoDesc> bingo_info; // 0x28
	[ProtoMember(5)]
	public List<ActivityBingoRewardsDesc> bingo_rewards_info; // 0x30
	[ProtoMember(6)]
	public List<EventIntegretPageDesc> event_integret_pages; // 0x38
	[ProtoMember(7)]
	public List<LobbyGameEnterStyleDesc> lobby_game_enter_styles; // 0x40
	[ProtoMember(8)]
	public List<ActivityInteractionDesc> activity_interaction_descs; // 0x48
	[ProtoMember(9)]
	public List<ActivityTipsDesc> activity_tips_desc; // 0x50
	[ProtoMember(10)]
	public List<ActivityTemplateDesc> activity_templates; // 0x58
	[ProtoMember(11)]
	public List<ActivityFestivalSortRuleDesc> activity_festival_sort_rules; // 0x60
	[ProtoMember(12)]
	public ActivityESportsDesc activity_esports_desc; // 0x68
	[ProtoMember(13)]
	public List<TenthActivitySysConfigDesc> tenth_activity_sys_configs; // 0x70
	[ProtoMember(14)]
	public List<ActivityTagDesc> activity_tag_desc; // 0x78
	[ProtoMember(15)]
	public List<ActivityRewardLimitDesc> activity_reward_limit_list; // 0x80

	// Methods

	// RVA: 0x3B9E5F0 Offset: 0x3B9E5F0 VA: 0x3B9E5F0
	public void .ctor() { }

	// RVA: 0x3B9EA70 Offset: 0x3B9EA70 VA: 0x3B9EA70 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
