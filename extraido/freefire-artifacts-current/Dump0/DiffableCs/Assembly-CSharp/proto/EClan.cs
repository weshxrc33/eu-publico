// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EClan // TypeDefIndex: 6711
{

	// Methods

	// RVA: 0x3A85A60 Offset: 0x3A85A60 VA: 0x3A85A60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MemberType // TypeDefIndex: 6676
{

	// Fields
	public int value__; // 0x0
	public const EClan.MemberType MemberType_NONE = 0;
	public const EClan.MemberType MemberType_NORMAL_MEMBER = 1;
	public const EClan.MemberType MemberType_VICE_CAPTAIN = 2;
	public const EClan.MemberType MemberType_CAPTAIN = 3;
	public const EClan.MemberType MemberType_DEPUTY_CAPTAIN = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EntryType // TypeDefIndex: 6677
{

	// Fields
	public int value__; // 0x0
	public const EClan.EntryType EntryType_NONE = 0;
	public const EClan.EntryType EntryType_MANUALLY = 1;
	public const EClan.EntryType EntryType_AUTO = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanUserChangeType // TypeDefIndex: 6678
{

	// Fields
	public int value__; // 0x0
	public const EClan.ClanUserChangeType ClanUserChangeType_NONE = 0;
	public const EClan.ClanUserChangeType ClanUserChangeType_REQUEST = 1;
	public const EClan.ClanUserChangeType ClanUserChangeType_APPROVE_APPLICATION = 2;
	public const EClan.ClanUserChangeType ClanUserChangeType_INVITE = 3;
	public const EClan.ClanUserChangeType ClanUserChangeType_APPROVE_INVITATION = 4;
	public const EClan.ClanUserChangeType ClanUserChangeType_CHANGE_MEMBER_TYPE = 5;
	public const EClan.ClanUserChangeType ClanUserChangeType_REASSIGN_CAPTAIN = 6;
	public const EClan.ClanUserChangeType ClanUserChangeType_REMOVE = 7;
	public const EClan.ClanUserChangeType ClanUserChangeType_QUIT = 8;
	public const EClan.ClanUserChangeType ClanUserChangeType_REQUEST_AUTO = 9;
	public const EClan.ClanUserChangeType ClanUserChangeType_ADMIN_CHANGE_MEMBER_TYPE = 10;
	public const EClan.ClanUserChangeType ClanUserChangeType_ASSIGN_AGENT = 11;
	public const EClan.ClanUserChangeType ClanUserChangeType_DISMISS_AGENT = 12;
	public const EClan.ClanUserChangeType ClanUserChangeType_APPLY_AGENT = 13;
	public const EClan.ClanUserChangeType ClanUserChangeType_APPLY_AGENT_SUCCESS = 14;
	public const EClan.ClanUserChangeType ClanUserChangeType_CANCEL_OVERTIME_AGENT = 15;
	public const EClan.ClanUserChangeType ClanUserChangeType_JOIN_BY_CLAN_WAR_RECRUIT = 16;
	public const EClan.ClanUserChangeType ClanUserChangeType_QUIT_BY_CLAN_WAR_RECRUIT = 17;
	public const EClan.ClanUserChangeType ClanUserChangeType_ADMIN_APPROVE_INVITATION = 18;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanMainType // TypeDefIndex: 6679
{

	// Fields
	public int value__; // 0x0
	public const EClan.ClanMainType ClanMainType_NONE = 0;
	public const EClan.ClanMainType ClanMainType_REGION = 1;
	public const EClan.ClanMainType ClanMainType_AREA = 2;
	public const EClan.ClanMainType ClanMainType_PLAY_STYLE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanSubType // TypeDefIndex: 6680
{

	// Fields
	public int value__; // 0x0
	public const EClan.ClanSubType ClanSubType_NONE = 0;
	public const EClan.ClanSubType ClanSubType_FIRST_CLASS = 1;
	public const EClan.ClanSubType ClanSubType_SECOND_CLASS = 2;
	public const EClan.ClanSubType ClanSubType_THIRD_CLASS = 3;
	public const EClan.ClanSubType ClanSubType_FOURTH_CLASS = 4;
	public const EClan.ClanSubType ClanSubType_UNKNOW = -1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanHonorType // TypeDefIndex: 6681
{

	// Fields
	public int value__; // 0x0
	public const EClan.ClanHonorType ClanHonorType_NONE = 0;
	public const EClan.ClanHonorType ClanHonorType_MATCH = 1;
	public const EClan.ClanHonorType ClanHonorType_SAME_TEAM = 2;
	public const EClan.ClanHonorType ClanHonorType_TOP_UP = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanSignInRewardStatus // TypeDefIndex: 6682
{

	// Fields
	public int value__; // 0x0
	public const EClan.ClanSignInRewardStatus ClanSignInRewardStatus_NOT_SIGNED = 0;
	public const EClan.ClanSignInRewardStatus ClanSignInRewardStatus_SIGNED = 1;
	public const EClan.ClanSignInRewardStatus ClanSignInRewardStatus_CLAIMED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RacePointsGainType // TypeDefIndex: 6683
{

	// Fields
	public int value__; // 0x0
	public const EClan.RacePointsGainType RacePointsGainType_NONE = 0;
	public const EClan.RacePointsGainType RacePointsGainType_MATCH = 1;
	public const EClan.RacePointsGainType RacePointsGainType_SAME_TEAM = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerRacePointChangeType // TypeDefIndex: 6684
{

	// Fields
	public int value__; // 0x0
	public const EClan.PlayerRacePointChangeType PlayerRacePointChangeType_NONE = 0;
	public const EClan.PlayerRacePointChangeType PlayerRacePointChangeType_MATCH = 1;
	public const EClan.PlayerRacePointChangeType PlayerRacePointChangeType_PLAYER_LEAVES = 2;
	public const EClan.PlayerRacePointChangeType PlayerRacePointChangeType_EXCHANGE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NewsType // TypeDefIndex: 6685
{

	// Fields
	public int value__; // 0x0
	public const EClan.NewsType NewsType_NONE = 0;
	public const EClan.NewsType NewsType_JOIN = 1;
	public const EClan.NewsType NewsType_CHANGE_TYPE = 2;
	public const EClan.NewsType NewsType_EP_BUNDLE = 3;
	public const EClan.NewsType NewsType_IAP = 4;
	public const EClan.NewsType NewsType_LEVEL_UP = 5;
	public const EClan.NewsType NewsType_OTHERS = 6;
	public const EClan.NewsType NewsType_BIG_LUCKY_BAG = 7;
	public const EClan.NewsType NewsType_CSRANKING_DIAMOND = 8;
	public const EClan.NewsType NewsType_CSRANKING_GRANDMASTER = 9;
	public const EClan.NewsType NewsType_RANKING_DIAMOND = 10;
	public const EClan.NewsType NewsType_RANKING_GRANDMASTER = 11;
	public const EClan.NewsType NewsType_WEEKLY_MEMBERSHIP = 12;
	public const EClan.NewsType NewsType_MONTHLY_MEMBERSHIP = 13;
	public const EClan.NewsType NewsType_TOPUP = 14;
	public const EClan.NewsType NewsType_SPECIAL_OFFER = 15;
	public const EClan.NewsType NewsType_GROWUP_BUNDLE = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CreateLuckyBagEventType // TypeDefIndex: 6686
{

	// Fields
	public int value__; // 0x0
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_NONE = 0;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_EPBUNDLE = 1;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_IAP = 2;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_CSRANKING_END_MATCH = 3;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_RANKING_END_MATCH = 4;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_SUBSCRIPTE_MEMBERSHIP = 5;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_TOPUP = 6;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_SPECIAL_OFFER = 7;
	public const EClan.CreateLuckyBagEventType CreateLuckyBagEventType_GROWUP_BUNDLE = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CreateLuckyBagCdtType // TypeDefIndex: 6687
{

	// Fields
	public int value__; // 0x0
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_NONE = 0;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_EPBUNDLE = 1;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_IAP = 2;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_CSRANKING_DIAMOND = 3;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_CSRANKING_GRANDMASTER = 4;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_RANKING_DIAMOND = 5;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_RANKING_GRANDMASTER = 6;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_WEEKLY_MEMBERSHIP = 7;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_MONTHLY_MEMBERSHIP = 8;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_CREATE_BIG_LUCKY_BAG = 999;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_TOPUP = 9;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_SPECIAL_OFFER = 10;
	public const EClan.CreateLuckyBagCdtType CreateLuckyBagCdtType_GROWUP_BUNDLE = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanBadgeTriggerType // TypeDefIndex: 6688
{

	// Fields
	public int value__; // 0x0
	public const EClan.ClanBadgeTriggerType ClanBadgeTriggerType_NONE = 0;
	public const EClan.ClanBadgeTriggerType ClanBadgeTriggerType_LEVEL_UP = 1;
	public const EClan.ClanBadgeTriggerType ClanBadgeTriggerType_ITEM_EXCHANGE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ActivenessType // TypeDefIndex: 6689
{

	// Fields
	public int value__; // 0x0
	public const EClan.ActivenessType ActivenessType_NONE = 0;
	public const EClan.ActivenessType ActivenessType_CLAN = 1;
	public const EClan.ActivenessType ActivenessType_PERSONAL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanMsgType // TypeDefIndex: 6690
{

	// Fields
	public int value__; // 0x0
	public const EClan.ClanMsgType ClanMsgType_NONE = 0;
	public const EClan.ClanMsgType ClanMsgType_JOIN_CLAN = 1;
	public const EClan.ClanMsgType ClanMsgType_RANK_HEORIC = 2;
	public const EClan.ClanMsgType ClanMsgType_RANK_MASTER = 3;
	public const EClan.ClanMsgType ClanMsgType_LOTTERY_BIG_REWARD = 4;
	public const EClan.ClanMsgType ClanMsgType_BP = 5;
	public const EClan.ClanMsgType ClanMsgType_PURCHASE_PRIVILEGE = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TagClassType // TypeDefIndex: 6691
{

	// Fields
	public int value__; // 0x0
	public const EClan.TagClassType TagClassType_NONE = 0;
	public const EClan.TagClassType TagClassType_ACTIVENESS = 1;
	public const EClan.TagClassType TagClassType_SKILL = 2;
	public const EClan.TagClassType TagClassType_SOCIAL = 3;
	public const EClan.TagClassType TagClassType_GUILD_TYPE = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InvitationStatus // TypeDefIndex: 6692
{

	// Fields
	public int value__; // 0x0
	public const EClan.InvitationStatus InvitationStatus_NONE = 0;
	public const EClan.InvitationStatus InvitationStatus_NEED_INVITEE_APPROVE = 1;
	public const EClan.InvitationStatus InvitationStatus_NEED_ADMIN_APPROVE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InviteeRecommendReason // TypeDefIndex: 6693
{

	// Fields
	public int value__; // 0x0
	public const EClan.InviteeRecommendReason InviteeRecommendReason_NONE = 0;
	public const EClan.InviteeRecommendReason InviteeRecommendReason_MVP = 1;
	public const EClan.InviteeRecommendReason InviteeRecommendReason_GOLD_MEDAL = 2;
	public const EClan.InviteeRecommendReason InviteeRecommendReason_SILVER_MEDAL = 3;
	public const EClan.InviteeRecommendReason InviteeRecommendReason_KILL_COUNT = 4;
	public const EClan.InviteeRecommendReason InviteeRecommendReason_RESCUE_COUNT = 5;
	public const EClan.InviteeRecommendReason InviteeRecommendReason_REVIVE_COUNT = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ActivenessSourceType // TypeDefIndex: 6694
{

	// Fields
	public int value__; // 0x0
	public const EClan.ActivenessSourceType ActivenessSourceType_NONE = 0;
	public const EClan.ActivenessSourceType ActivenessSourceType_MATCH = 1;
	public const EClan.ActivenessSourceType ActivenessSourceType_MISSION = 2;
	public const EClan.ActivenessSourceType ActivenessSourceType_GUILD_WAR = 3;
	public const EClan.ActivenessSourceType ActivenessSourceType_COST_GEM = 4;
	public const EClan.ActivenessSourceType ActivenessSourceType_QUIT_CLAN = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GuildWarPhaseType // TypeDefIndex: 6695
{

	// Fields
	public int value__; // 0x0
	public const EClan.GuildWarPhaseType GuildWarPhaseType_NONE = 0;
	public const EClan.GuildWarPhaseType GuildWarPhaseType_PREHEAT = 1;
	public const EClan.GuildWarPhaseType GuildWarPhaseType_MATCHMAKING = 2;
	public const EClan.GuildWarPhaseType GuildWarPhaseType_SUBMITTING = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GuildWarSeasonType // TypeDefIndex: 6696
{

	// Fields
	public int value__; // 0x0
	public const EClan.GuildWarSeasonType GuildWarSeasonType_NONE = 0;
	public const EClan.GuildWarSeasonType GuildWarSeasonType_CS = 1;
	public const EClan.GuildWarSeasonType GuildWarSeasonType_BR = 2;
	public const EClan.GuildWarSeasonType GuildWarSeasonType_LW = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TournamentPhaseType // TypeDefIndex: 6697
{

	// Fields
	public int value__; // 0x0
	public const EClan.TournamentPhaseType TournamentPhaseType_NONE = 0;
	public const EClan.TournamentPhaseType TournamentPhaseType_PREHEAT = 1;
	public const EClan.TournamentPhaseType TournamentPhaseType_MATCHMAKING = 2;
	public const EClan.TournamentPhaseType TournamentPhaseType_SUBMITTING = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TournamentRoundType // TypeDefIndex: 6698
{

	// Fields
	public int value__; // 0x0
	public const EClan.TournamentRoundType TournamentRoundType_NONE = 0;
	public const EClan.TournamentRoundType TournamentRoundType_QUALIFICATION = 1;
	public const EClan.TournamentRoundType TournamentRoundType_ELIMINATION = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HighLightType // TypeDefIndex: 6699
{

	// Fields
	public int value__; // 0x0
	public const EClan.HighLightType HighLightType_NONE = 0;
	public const EClan.HighLightType HighLightType_BR_RANK = 1;
	public const EClan.HighLightType HighLightType_CS_RANK = 2;
	public const EClan.HighLightType HighLightType_BR_STREAK_WINS = 3;
	public const EClan.HighLightType HighLightType_CS_STREAK_WINS = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LogoType // TypeDefIndex: 6700
{

	// Fields
	public int value__; // 0x0
	public const EClan.LogoType LogoType_NONE = 0;
	public const EClan.LogoType LogoType_BADGE = 1;
	public const EClan.LogoType LogoType_FRAME = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InvitationType // TypeDefIndex: 6701
{

	// Fields
	public int value__; // 0x0
	public const EClan.InvitationType InvitationType_NONE = 0;
	public const EClan.InvitationType InvitationType_PERSONAL_WINDOW = 1;
	public const EClan.InvitationType InvitationType_MEMBER_RECURITE = 2;
	public const EClan.InvitationType InvitationType_RECOMMEND_RECURITE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ApplicationType // TypeDefIndex: 6702
{

	// Fields
	public int value__; // 0x0
	public const EClan.ApplicationType ApplicationType_NONE = 0;
	public const EClan.ApplicationType ApplicationType_PROMOTION = 1;
	public const EClan.ApplicationType ApplicationType_LEADERBOARD = 2;
	public const EClan.ApplicationType ApplicationType_PERSONAL_MSG = 3;
	public const EClan.ApplicationType ApplicationType_PERSONAL_WINDOW = 4;
	public const EClan.ApplicationType ApplicationType_QRCODE = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AreaLevel // TypeDefIndex: 6703
{

	// Fields
	public int value__; // 0x0
	public const EClan.AreaLevel AreaLevel_NONE = 0;
	public const EClan.AreaLevel AreaLevel_COUNTRY = 1;
	public const EClan.AreaLevel AreaLevel_PROVINCE = 2;
	public const EClan.AreaLevel AreaLevel_CITY = 3;
	public const EClan.AreaLevel AreaLevel_EMPTY = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EventLogActChgReason // TypeDefIndex: 6704
{

	// Fields
	public int value__; // 0x0
	public const EClan.EventLogActChgReason EventLogActChgReason_NONE = 0;
	public const EClan.EventLogActChgReason EventLogActChgReason_INHERITEF = 1;
	public const EClan.EventLogActChgReason EventLogActChgReason_WEEKLY_SETTLE = 2;
	public const EClan.EventLogActChgReason EventLogActChgReason_PLAY_TOGETHER = 3;
	public const EClan.EventLogActChgReason EventLogActChgReason_MISSION = 4;
	public const EClan.EventLogActChgReason EventLogActChgReason_COST_GEM = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EventLogSetClanLocationType // TypeDefIndex: 6705
{

	// Fields
	public int value__; // 0x0
	public const EClan.EventLogSetClanLocationType EventLogSetClanLocationType_NONE = 0;
	public const EClan.EventLogSetClanLocationType EventLogSetClanLocationType_CLANINFO = 1;
	public const EClan.EventLogSetClanLocationType EventLogSetClanLocationType_CLANLEADERBOARD = 2;
	public const EClan.EventLogSetClanLocationType EventLogSetClanLocationType_ADMIN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BanType // TypeDefIndex: 6706
{

	// Fields
	public int value__; // 0x0
	public const EClan.BanType BanType_NONE = 0;
	public const EClan.BanType BanType_MODIFY_CLAN_INFO = 1;
	public const EClan.BanType BanType_Guild_WAR = 2;
	public const EClan.BanType BanType_Tournament = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AccountBanType // TypeDefIndex: 6707
{

	// Fields
	public int value__; // 0x0
	public const EClan.AccountBanType AccountBanType_NONE = 0;
	public const EClan.AccountBanType AccountBanType_JOIN_CLAN = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MemberPrivilegeChangeReason // TypeDefIndex: 6708
{

	// Fields
	public int value__; // 0x0
	public const EClan.MemberPrivilegeChangeReason MemberPrivilegeChangeReason_NONE = 0;
	public const EClan.MemberPrivilegeChangeReason MemberPrivilegeChangeReason_CLAIM = 1;
	public const EClan.MemberPrivilegeChangeReason MemberPrivilegeChangeReason_EXTEND = 2;
	public const EClan.MemberPrivilegeChangeReason MemberPrivilegeChangeReason_QUIT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PunishReason // TypeDefIndex: 6709
{

	// Fields
	public int value__; // 0x0
	public const EClan.PunishReason PunishReason_NONE = 0;
	public const EClan.PunishReason PunishReason_CLAN_NAME_VIOLATED = 1;
	public const EClan.PunishReason PunishReason_CLAN_SLOGAN_VIOLATED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PunishType // TypeDefIndex: 6710
{

	// Fields
	public int value__; // 0x0
	public const EClan.PunishType PunishType_NONE = 0;
	public const EClan.PunishType PunishType_RENAME = 1;
	public const EClan.PunishType PunishType_CLEAR_SLOGAN = 2;
	public const EClan.PunishType PunishType_DISMISS = 3;
}
