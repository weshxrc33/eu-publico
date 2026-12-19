// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EMail // TypeDefIndex: 6599
{

	// Methods

	// RVA: 0x3985B58 Offset: 0x3985B58 VA: 0x3985B58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Source // TypeDefIndex: 6591
{

	// Fields
	public int value__; // 0x0
	public const EMail.Source Source_GAME = 0;
	public const EMail.Source Source_ADMIN = 1;
	public const EMail.Source Source_EVENT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ActionType // TypeDefIndex: 6592
{

	// Fields
	public int value__; // 0x0
	public const EMail.ActionType ActionType_ATTACHMENT = 0;
	public const EMail.ActionType ActionType_NOTICE = 1;
	public const EMail.ActionType ActionType_CLAN_INVITE = 2;
	public const EMail.ActionType ActionType_TRANSLATE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 6593
{

	// Fields
	public int value__; // 0x0
	public const EMail.Type Type_NONE = 0;
	public const EMail.Type Type_CLAN_INVITE = 1;
	public const EMail.Type Type_CLAN_DISMISS = 2;
	public const EMail.Type Type_CLAN_KICKOUT = 3;
	public const EMail.Type Type_CLAN_REASSIGN_CAPTAIN = 4;
	public const EMail.Type Type_RANKING_SEASON_REWARDS = 5;
	public const EMail.Type Type_RANKING_RANK_LEVEL_REWARDS = 6;
	public const EMail.Type Type_EP_UNLOCK_REWARD = 7;
	public const EMail.Type Type_EP_CHALLENGE_REWARD = 8;
	public const EMail.Type Type_STORE_SEND_GIFT = 9;
	public const EMail.Type Type_GLOBAL_DROPS = 10;
	public const EMail.Type Type_CLAN_RACE_AWARD = 11;
	public const EMail.Type Type_SET_STREAMER = 14;
	public const EMail.Type Type_DEL_STREAMER = 15;
	public const EMail.Type Type_INSTANT_GAME_REWARD = 16;
	public const EMail.Type Type_SUBSCRIPTION_EP = 17;
	public const EMail.Type Type_CHAMPIONSHIP_TEAM_DISMISS = 18;
	public const EMail.Type Type_CHAMPIONSHIP_TEAM_KICKOUT = 19;
	public const EMail.Type Type_CHAMPIONSHIP_TRIAL_REWARDS = 20;
	public const EMail.Type Type_GOP_PURCHASE = 21;
	public const EMail.Type Type_NEWBIE_RETURN = 22;
	public const EMail.Type Type_CLAN_REGION_CHANGE = 23;
	public const EMail.Type Type_VETERAN_RETURN = 24;
	public const EMail.Type Type_RANKING_SEASON_TOP_REWARDS = 25;
	public const EMail.Type Type_NEW_PALYER_UNCLAIM_REWARDS = 26;
	public const EMail.Type Type_FRESH_UNCLAIM_REWARDS = 27;
	public const EMail.Type Type_EP_DAILY_QUEST_UNCLAIM_REWARDS = 28;
	public const EMail.Type Type_CS_RANKING_RANK_LEVEL_REWARDS = 29;
	public const EMail.Type Type_CS_RANKING_SEASON_REWARDS = 30;
	public const EMail.Type Type_CS_RANKING_HANGUP_WARN = 31;
	public const EMail.Type Type_CS_RANKING_HANGUP_BAN = 32;
	public const EMail.Type Type_CLAN_DEPUTY_CAPTAIN_NOTIFY = 33;
	public const EMail.Type Type_LIMITEDEVENT_LEADERBOARD_REWARDS = 34;
	public const EMail.Type Type_INTIMACY_AWARDS = 35;
	public const EMail.Type Type_SKINHACK = 36;
	public const EMail.Type Type_CS_RANKING_SEASON_TOP_REWARDS = 37;
	public const EMail.Type Type_CLAN_WAR_ACCOUNT_REWARDS = 38;
	public const EMail.Type Type_VIPCARD_WEEKLY_REWARD = 39;
	public const EMail.Type Type_VIPCARD_MONTHLY_REWARD = 40;
	public const EMail.Type Type_VIPCARD_MONTHLY_WEEKLY_REWARD = 41;
	public const EMail.Type Type_VIPCARD_SVIP_REWARD = 42;
	public const EMail.Type Type_VIPCARD_SVIP_WEEKLY_REWARD = 43;
	public const EMail.Type Type_VIPCARD_SVIP_MONTHLY_REWARD = 44;
	public const EMail.Type Type_VIPCARD_SVIP_MONTHLY_WEEKLY_REWARD = 45;
	public const EMail.Type Type_MSHOP_RECHARGE_NOTIFY = 46;
	public const EMail.Type Type_PERIODIC_RANKING_RANK_LEVEL_REWARDS = 47;
	public const EMail.Type Type_PERIODIC_RANKING_SEASON_REWARDS = 48;
	public const EMail.Type Type_CHUMMY_INTIMACY_REWARDS = 49;
	public const EMail.Type Type_LIMITED_EVENT_SETTLE_REWARDS = 50;
	public const EMail.Type Type_GOOGLE_PLAY_POINT = 51;
	public const EMail.Type Type_VETERAN_REWARDS = 52;
	public const EMail.Type Type_ANTIHACK_MATCH_BANNED1 = 53;
	public const EMail.Type Type_ANTIHACK_MATCH_BANNED2 = 54;
	public const EMail.Type Type_ANTIHACK_MATCH_BANNED3 = 55;
	public const EMail.Type Type_WORKSHOP_CODE_BANNED = 57;
	public const EMail.Type Type_EP_DAILY_PROCESS_UNCLAIM_REWARDS = 58;
	public const EMail.Type Type_BP_SEND_PREMUIM_PASS = 59;
	public const EMail.Type Type_DELIVER_REBATE_CARD_INSTANT = 60;
	public const EMail.Type Type_DELIVER_REBATE_CARD_DELAY = 61;
	public const EMail.Type Type_PREVETERAN_REWARDS = 62;
	public const EMail.Type Type_EQUIP_SPECIAL_FRIEND_SKILL_AWARD = 63;
	public const EMail.Type Type_PVE_LEADERBOARD_AWARD = 64;
	public const EMail.Type Type_CREDITSCORE_WELL_BEHAVIOR_AWARD = 65;
	public const EMail.Type Type_DATASTORAGE_LEADERBOARD_AWARD = 66;
	public const EMail.Type Type_CLAN_CLAN_ACTIVENESS = 67;
	public const EMail.Type Type_BR_FIRST_RANK_REWARD = 68;
	public const EMail.Type Type_CS_FIRST_RANK_REWARD = 69;
	public const EMail.Type Type_CLAN_PERSONAL_ACTIVENESS = 70;
	public const EMail.Type Type_CLAN_REMIND_LOW_ACTIVENESS = 71;
	public const EMail.Type Type_BIGEVENT_LOCAL_MAIL = 73;
	public const EMail.Type Type_UGC_AUTHOR_REWARD = 74;
	public const EMail.Type Type_UPLOAD_DEBUGGERLOG_STEPS = 75;
	public const EMail.Type Type_CLAN_REMIND_LOW_ACTIVENESS_MEMBER = 76;
	public const EMail.Type Type_BR_WIN_PASS_RWARD_TYPE_0 = 77;
	public const EMail.Type Type_CS_WIN_PASS_RWARD_TYPE_0 = 78;
	public const EMail.Type Type_BR_WIN_PASS_RWARD_TYPE_1 = 79;
	public const EMail.Type Type_CS_WIN_PASS_RWARD_TYPE_1 = 80;
	public const EMail.Type Type_STORE_SEND_GIFT_NO_INTIMACY = 81;
	public const EMail.Type Type_WORKSHOP_CODE_SOFT_BANNED = 82;
	public const EMail.Type Type_WORKSHOP_RENEW_VIP_FAILED = 83;
	public const EMail.Type Type_WORKSHOP_RENEW_VIP_SUCCESS = 84;
	public const EMail.Type Type_RECEIVE_OUTDATE_REWARDS = 85;
	public const EMail.Type Type_HIPPO_WAREHOUSE_FULL = 86;
	public const EMail.Type Type_CLAN_PRIVILEGE = 87;
	public const EMail.Type Type_CLAN_PRIVILEGE_EXTEND = 88;
	public const EMail.Type Type_CLAN_APPOINT_CAPTAIN = 89;
	public const EMail.Type Type_ACCOUNT_NEW_ROLE = 90;
	public const EMail.Type Type_PRIME_STORE_SEND_GIFT = 91;
	public const EMail.Type Type_CREATE_PUNISH_MATCH_BEHAVIOR = 92;
	public const EMail.Type Type_CREATE_PUNISH_CHAT_REPORT = 93;
	public const EMail.Type Type_WORKSHOP_COVER_PERMISSION_LIMITED_TIME = 94;
	public const EMail.Type Type_WORKSHOP_COVER_PERMISSION_PERMANT = 95;
	public const EMail.Type Type_WORKSHOP_COVER_PERMISSION_REVOKE = 96;
	public const EMail.Type Type_BIGEVENT_RESEND_REWARDS = 97;
	public const EMail.Type Type_CREDITSCORE_SUMMARY_LV_CHANGE = 98;
	public const EMail.Type Type_GUILD_WAR_HACKER_PUNISHMENT = 99;
	public const EMail.Type Type_CS_DDOS_COMPENSATION = 100;
	public const EMail.Type Type_BR_DDOS_COMPENSATION = 101;
	public const EMail.Type Type_DELETE_CS_PEAK_AWARD = 102;
	public const EMail.Type Type_DELETE_CS_PEAK_TITLE = 103;
	public const EMail.Type Type_NCOLOR25B_RECEIVE_OUTDATE_COLLECTION_REWARDS = 104;
	public const EMail.Type Type_ESPORTS_APPROVED = 105;
	public const EMail.Type Type_ESPORTS_REJECTED = 106;
	public const EMail.Type Type_ESPORTS_INVITE = 107;
	public const EMail.Type Type_ESPORTS_LEADERBOARD_IN_GAME_AWARD = 108;
	public const EMail.Type Type_ESPORTS_LEADERBOARD_EXTERNAL_AWARD = 109;
	public const EMail.Type Type_ESPORTS_ABORT = 110;
	public const EMail.Type Type_ESPORTS_SPONSOR_AWARD_REFUND = 111;
	public const EMail.Type Type_TEAM_TOP_UP_UNCLAIMED_AWARDS = 112;
	public const EMail.Type Type_ESPORTS_ANTIHACK = 113;
	public const EMail.Type Type_CLAN_PUNISH_RENAME = 114;
	public const EMail.Type Type_CLAN_PUNISH_CLEAR_SLOGAN = 115;
	public const EMail.Type Type_CLAN_PUNISH_DISMISS = 116;
	public const EMail.Type Type_RELAY_MART_UNCLAIMED_REBATE = 117;
	public const EMail.Type Type_NEWBIE_PRESET_MAKE_UP = 118;
	public const EMail.Type Type_ANTIADDICTION_APPLY_BIND = 119;
	public const EMail.Type Type_ANTIADDICTION_GUARDIAN_UNBIND = 120;
	public const EMail.Type Type_ANTIADDICTION_CHILDREN_UNBIND = 121;
	public const EMail.Type Type_ANTIADDICTION_ACCEPT_BIND = 122;
	public const EMail.Type Type_ANTIADDICTION_CHILDREN_APPLY_UNBIND = 123;
	public const EMail.Type Type_WORKSHOP_SHORT_CODE_GENERATE = 124;
	public const EMail.Type Type_RESOURCE_STORE_EXPANSION = 125;
	public const EMail.Type Type_VIPCARD_RENEWAL_LOCAL_MAIL = 126;
	public const EMail.Type Type_TOPUP_EVENT_UNCLAIMED_REWARDS = 127;
	public const EMail.Type Type_SHARED_GACHA_UNCLAIM_COLLECT_REWARDS = 128;
	public const EMail.Type Type_UGC_MONETIZE_REFUND = 129;
	public const EMail.Type Type_UGC_MONETIZE_CLAWBACK = 130;
	public const EMail.Type Type_NB1RESYS_RECEIVE_OUTDATE_COLLECTION_REWARDS = 131;
	public const EMail.Type Type_PRIME_DIAMOND_EXPIRE = 132;
	public const EMail.Type Type_ESPORTS_PRE_SIGNUP = 133;
	public const EMail.Type Type_ESPORTS_PARTICIPANT_MANUALLY_ADDED = 134;
	public const EMail.Type Type_ESPORTS_PARTICIPANT_REMOVED = 135;
	public const EMail.Type Type_ESPORTS_JOIN_FAILED_DEPOSIT_NOT_ENOUGH_APPLICANT = 136;
	public const EMail.Type Type_ESPORTS_JOIN_FAILED_DEPOSIT_NOT_ENOUGH_LEADER = 137;
	public const EMail.Type Type_ESPORTS_JOIN_TEAM_DEPOSIT_DEDUCTED = 138;
	public const EMail.Type Type_ESPORTS_LEAVE_TEAM_DEPOSIT_REFUND = 139;
	public const EMail.Type Type_ESPORTS_CHECKIN_DEPOSIT_REFUND = 140;
	public const EMail.Type Type_ESPORTS_CANCEL_DEPOSIT_REFUND = 141;
	public const EMail.Type Type_ESPORTS_DEPOSIT_REFUND = 142;
	public const EMail.Type Type_ESPORTS_PRIVATE_CREATE_COST_REFUND = 143;
	public const EMail.Type Type_ESPORTS_MANUAL_AWARD_REMINDER = 144;
	public const EMail.Type Type_ESPORTS_MANUAL_AWARD_TIMEOUT_AUTO_DISTRIBUTED = 145;
	public const EMail.Type Type_ESPORTS_MANUAL_START_REMINDER = 146;
	public const EMail.Type Type_ESPORTS_MANUAL_REMOVE_REFUND_DELAYED = 147;
	public const EMail.Type Type_ESPORTS_MANUAL_REMOVE_DEPOSIT_FORFEITED = 148;
	public const EMail.Type Type_NEWBIE_TOPUP_FALLBACK_REGION = 149;
	public const EMail.Type Type_NEWBIE_TOPUP_FALLBACK_EXPIRED = 150;
	public const EMail.Type Type_NEWBIE_TOPUP_FALLBACK_REGION_EXPIRED = 151;
	public const EMail.Type Type_NEWBIE_TOPUP_FALLBACK_PURCHASED = 152;
	public const EMail.Type Type_NEWBIE_TOPUP_FALLBACK_REGION_PURCHASED = 153;
	public const EMail.Type Type_NEWBIE_TOPUP_FALLBACK_EXPIRED_PURCHASED = 154;
	public const EMail.Type Type_NEWBIE_TOPUP_FALLBACK_ALL = 155;
	public const EMail.Type Type_NB2RESYS_RECEIVE_OUTDATE_COLLECTION_REWARDS = 156;
	public const EMail.Type Type_LOTTERY_FINISHED_EXTRA_REWARD = 157;
	public const EMail.Type Type_ACCOUNT_NEW_KOL_ANNUAL_ROLE = 158;
	public const EMail.Type Type_ACCOUNT_NEW_KOL_ANNUAL_TIER_3_ROLE = 159;
	public const EMail.Type Type_GAMEMASTER_SELF_RETURN = 160;
	public const EMail.Type Type_GAMEMASTER_TARGET_REPEATE_ITEM = 161;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Status // TypeDefIndex: 6594
{

	// Fields
	public int value__; // 0x0
	public const EMail.Status Status_INIT = 0;
	public const EMail.Status Status_PROCESSED = 1;
	public const EMail.Status Status_DELETED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ReportMailType // TypeDefIndex: 6595
{

	// Fields
	public int value__; // 0x0
	public const EMail.ReportMailType ReportMailType_NONE = 0;
	public const EMail.ReportMailType ReportMailType_REPORTER_FEEDBACK = 1;
	public const EMail.ReportMailType ReportMailType_OFFENDER_PUNISH = 2;
	public const EMail.ReportMailType ReportMailType_BAN_GROUP_MATCH_FEEDBACK = 3;
	public const EMail.ReportMailType ReportMailType_BAN_RANKING_MATCH_FEEDBACK = 4;
	public const EMail.ReportMailType ReportMailType_BAN_LEADERBOARD_RANKING_FEEDBACK = 5;
	public const EMail.ReportMailType ReportMailType_RESET_CSRANK_FEEDBACK = 6;
	public const EMail.ReportMailType ReportMailType_RESET_BRRANK_FEEDBACK = 7;
	public const EMail.ReportMailType ReportMailType_PERMANENT_BAN_ACCOUNT_FEEDBACK = 8;
	public const EMail.ReportMailType ReportMailType_TIMELIMITED_BAN_ACCOUNT_FEEDBACK = 9;
	public const EMail.ReportMailType ReportMailType_BAN_LEADERBOARD_SWIPING_SCORE_PUNISH = 10;
	public const EMail.ReportMailType ReportMailType_BAN_GROUP_MATCH_SWIPING_SCORE_PUNISH = 11;
	public const EMail.ReportMailType ReportMailType_TEAMMATE_PUNISHMENT_FEEDBACK = 12;
	public const EMail.ReportMailType ReportMailType_VOICE_PUNISH = 13;
	public const EMail.ReportMailType ReportMailType_VOICE_WARN = 14;
	public const EMail.ReportMailType ReportMailType_VOICE_PUNISH_SECOND = 15;
	public const EMail.ReportMailType ReportMailType_VOICE_FEEDBACK_UNIVERSAL_TEMPLATE = 16;
	public const EMail.ReportMailType ReportMailType_REPORTER_FEEDBACK_PENDING = 17;
	public const EMail.ReportMailType ReportMailType_CUSTOM_18 = 18;
	public const EMail.ReportMailType ReportMailType_CUSTOM_19 = 19;
	public const EMail.ReportMailType ReportMailType_CUSTOM_20 = 20;
	public const EMail.ReportMailType ReportMailType_CUSTOM_21 = 21;
	public const EMail.ReportMailType ReportMailType_CUSTOM_22 = 22;
	public const EMail.ReportMailType ReportMailType_CUSTOM_23 = 23;
	public const EMail.ReportMailType ReportMailType_CUSTOM_24 = 24;
	public const EMail.ReportMailType ReportMailType_CUSTOM_25 = 25;
	public const EMail.ReportMailType ReportMailType_CUSTOM_26 = 26;
	public const EMail.ReportMailType ReportMailType_CUSTOM_27 = 27;
	public const EMail.ReportMailType ReportMailType_CUSTOM_28 = 28;
	public const EMail.ReportMailType ReportMailType_CUSTOM_29 = 29;
	public const EMail.ReportMailType ReportMailType_CUSTOM_30 = 30;
	public const EMail.ReportMailType ReportMailType_REDUCE_EXEMPTION_NTF = 31;
	public const EMail.ReportMailType ReportMailType_DETECTED_BEHAVIORS_FEEDBACK = 32;
	public const EMail.ReportMailType ReportMailType_GUILDWAR_PUNISH = 33;
	public const EMail.ReportMailType ReportMailType_VOICE_FEEDBACK = 34;
	public const EMail.ReportMailType ReportMailType_REPORTER_COMPENSATED_FEEDBACK = 35;
	public const EMail.ReportMailType ReportMailType_PHOTOWALL_PUNISH = 36;
	public const EMail.ReportMailType ReportMailType_API_REPORTER_FEEDBACK = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Platform // TypeDefIndex: 6596
{

	// Fields
	public int value__; // 0x0
	public const EMail.Platform Platform_GENERAL = 0;
	public const EMail.Platform Platform_IOS = 1;
	public const EMail.Platform Platform_GOOGLEPLAY = 2;
	public const EMail.Platform Platform_HUAWEI = 3;
	public const EMail.Platform Platform_XIAOMI = 4;
	public const EMail.Platform Platform_TRIAL = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VisitorFilter // TypeDefIndex: 6597
{

	// Fields
	public int value__; // 0x0
	public const EMail.VisitorFilter VisitorFilter_ALL = 0;
	public const EMail.VisitorFilter VisitorFilter_NOT_VISITOR = 1;
	public const EMail.VisitorFilter VisitorFilter_VISITOR = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MailMainType // TypeDefIndex: 6598
{

	// Fields
	public int value__; // 0x0
	public const EMail.MailMainType MailMainType_COMMON = 0;
	public const EMail.MailMainType MailMainType_REPORT = 1;
}
