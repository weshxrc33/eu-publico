// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MailSenderInfo : IMessage // TypeDefIndex: 6634
{

	// Fields
	[ProtoMember(1)]
	public ulong sender_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string sender_nick; // 0x18
	[ProtoMember(3)]
	public ulong clan_id; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string clan_name; // 0x28
	[ProtoMember(5)]
	public ulong clan_captain_id; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string clan_captain_nick; // 0x38
	[ProtoMember(7)]
	public uint season_id; // 0x40
	[ProtoMember(8)]
	public uint season_rank; // 0x44
	[ProtoMember(9)]
	public uint ep_unlock_id; // 0x48
	[ProtoMember(10)]
	public uint ep_challenge_id; // 0x4C
	[DefaultValue("")]
	[ProtoMember(11)]
	public string gift_message; // 0x50
	[ProtoMember(12)]
	public MailGlobalDropInfo global_drop; // 0x58
	[ProtoMember(13)]
	public uint honor_delta; // 0x60
	[ProtoMember(14)]
	public uint subscription_ep_id; // 0x64
	[ProtoMember(15)]
	public ulong championship_team_id; // 0x68
	[ProtoMember(16)]
	[DefaultValue("")]
	public string championship_team_name; // 0x70
	[ProtoMember(17)]
	public uint championship_type; // 0x78
	[ProtoMember(18)]
	public uint championship_id; // 0x7C
	[ProtoMember(19)]
	public uint championship_trial_pos; // 0x80
	[DefaultValue("")]
	[ProtoMember(20)]
	public string region; // 0x88
	[ProtoMember(21)]
	[DefaultValue("")]
	public string championship_name; // 0x90
	[ProtoMember(22)]
	public uint limitedevent_leaderboard_type; // 0x98
	[ProtoMember(23)]
	public uint limitedevent_rank; // 0x9C
	[ProtoMember(24)]
	public uint rank_master_level; // 0xA0
	[ProtoMember(25)]
	public uint recharge_time; // 0xA4
	[ProtoMember(26)]
	public int recharge_points; // 0xA8
	[ProtoMember(27)]
	public uint periodic_ranking_game_mode; // 0xAC
	[ProtoMember(28)]
	public uint match_ban_expire_time; // 0xB0
	[ProtoMember(29)]
	public DeliverRebateCardInfo deliver_info; // 0xB8
	[ProtoMember(30)]
	public PVELeaderboardMailInfo pve_info; // 0xC0
	[ProtoMember(31)]
	public uint creditscore_well_behavior_days; // 0xC8
	[DefaultValue("")]
	[ProtoMember(32)]
	public string workshop_name; // 0xD0
	[DefaultValue("")]
	[ProtoMember(33)]
	public string workshop_leaderboard_name; // 0xD8
	[ProtoMember(34)]
	public uint workshop_leaderboard_rank; // 0xE0
	[ProtoMember(35)]
	public ulong workshop_map_reward_id; // 0xE8
	[ProtoMember(36)]
	public uint friend_intimacy_add; // 0xF0
	[ProtoMember(37)]
	[DefaultValue("")]
	public string workshop_code; // 0xF8
	[ProtoMember(38)]
	public ulong account_id; // 0x100
	[DefaultValue("")]
	[ProtoMember(39)]
	public string nick_name; // 0x108
	[ProtoMember(40)]
	public long credit_punish_duration; // 0x110
	[ProtoMember(41)]
	public uint credit_punish_type; // 0x118
	[ProtoMember(42)]
	public ulong credit_punish_sub_type; // 0x120
	[ProtoMember(43)]
	public long effective_start_time; // 0x128
	[ProtoMember(44)]
	public long effective_end_time; // 0x130
	[ProtoMember(45)]
	public uint summary_lv_before; // 0x138
	[ProtoMember(46)]
	public uint summary_lv_after; // 0x13C
	[ProtoMember(47)]
	public GuildWarHackerPunishmentInfo guild_war_hacker_punishment; // 0x140
	[ProtoMember(48)]
	public EsportsMailInfo esports_mail_info; // 0x148
	[ProtoMember(49)]
	[DefaultValue("")]
	public string workshop_short_code; // 0x150
	[ProtoMember(50)]
	public uint ugc_token_amount; // 0x158
	[ProtoMember(51)]
	public int prime_gems_expired; // 0x15C
	[ProtoMember(52)]
	public long prime_gems_expire_time; // 0x160
	[ProtoMember(53)]
	public AccountRoleInfo role_info; // 0x168
	[ProtoMember(54)]
	public GMSelfReward gm_self_reward; // 0x170
	[ProtoMember(55)]
	public GMTargetReward gm_target_reward; // 0x178

	// Methods

	// RVA: 0x398C168 Offset: 0x398C168 VA: 0x398C168
	public void .ctor() { }

	// RVA: 0x398C27C Offset: 0x398C27C VA: 0x398C27C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
