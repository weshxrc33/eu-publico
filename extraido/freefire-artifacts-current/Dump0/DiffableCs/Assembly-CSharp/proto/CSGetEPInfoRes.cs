// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetEPInfoRes : IMessage // TypeDefIndex: 8236
{

	// Fields
	[ProtoMember(1)]
	public bool owned_pass; // 0x10
	[ProtoMember(2)]
	public List<RewardStatus> rewards; // 0x18
	[ProtoMember(3)]
	public List<ChallengeStatus> challenges; // 0x20
	[ProtoMember(4)]
	public uint ep_event_id; // 0x28
	[ProtoMember(5)]
	public long start_time; // 0x30
	[ProtoMember(6)]
	public long end_time; // 0x38
	[ProtoMember(7)]
	public uint ep_badge; // 0x40
	[ProtoMember(8)]
	public uint gold_limit_improved; // 0x44
	[ProtoMember(9)]
	public uint fp_challenge_item; // 0x48
	[ProtoMember(10)]
	public bool owned_fp_challenge; // 0x4C
	[ProtoMember(11)]
	public uint purchase_badge_count_today; // 0x50
	[ProtoMember(12)]
	public uint week; // 0x54
	[ProtoMember(13)]
	public long daily_reset_time; // 0x58
	[ProtoMember(14)]
	public uint epid_preorder; // 0x60
	[ProtoMember(15)]
	public long ep_preorder_start_time; // 0x68
	[ProtoMember(16)]
	public long ep_preorder_end_time; // 0x70
	[ProtoMember(17)]
	public uint daily_challenge_completed_cnt; // 0x78
	[ProtoMember(18)]
	public uint elite_challenge_completed_cnt; // 0x7C
	[ProtoMember(19)]
	public uint veteran_challenge_completed_cnt; // 0x80
	[ProtoMember(20)]
	public long subscription_start_time; // 0x88
	[ProtoMember(21)]
	public long subscription_end_time; // 0x90
	[ProtoMember(22)]
	public uint purchase_ep_count; // 0x98
	[ProtoMember(23)]
	public uint ep_max_reward_claimed_badge; // 0x9C
	[ProtoMember(24)]
	public List<DailyQuestRewardsStatus> daily_rewards_status; // 0xA0
	[ProtoMember(25)]
	public List<WeeklyProcess> weekly_process; // 0xA8
	[ProtoMember(26)]
	public DailyProcess daily_process; // 0xB0
	[ProtoMember(27)]
	public List<EPDailyProcessRewardDesc> daily_process_reward_desc; // 0xB8
	[ProtoMember(28)]
	public uint customized_discount; // 0xC0
	[ProtoMember(29)]
	public BooyahPass.BPUnlockStatus unlock_status; // 0xC4
	[ProtoMember(31)]
	public uint exp; // 0xC8
	[ProtoMember(32)]
	public uint cycle_reward_claimed_times; // 0xCC
	[ProtoMember(33)]
	public uint current_pass_status; // 0xD0
	[ProtoMember(34)]
	public uint refresh_challenge_cnt; // 0xD4
	[ProtoMember(35)]
	public bool is_repurchase_discount; // 0xD8
	[ProtoMember(36)]
	public List<RankingTaskInfo> br_ranking_tasks; // 0xE0
	[ProtoMember(37)]
	public List<CSRankingTaskInfo> cs_ranking_tasks; // 0xE8
	[ProtoMember(38)]
	public uint exp_bundle_purchase_times; // 0xF0
	public uint gainedExpByShare; // 0xF4
	public uint todaySendCnt; // 0xF8
	public uint todayClaimCnt; // 0xFC

	// Methods

	// RVA: 0x3BAD6E4 Offset: 0x3BAD6E4 VA: 0x3BAD6E4
	public void .ctor() { }

	// RVA: 0x3BAD950 Offset: 0x3BAD950 VA: 0x3BAD950 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x3BAE63C Offset: 0x3BAE63C VA: 0x3BAE63C
	public void SetExpShareInfo(uint exp, uint sendCnt, uint claimCnt) { }
}
