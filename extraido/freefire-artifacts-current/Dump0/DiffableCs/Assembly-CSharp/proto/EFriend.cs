// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EFriend // TypeDefIndex: 6752
{

	// Methods

	// RVA: 0x3A8621C Offset: 0x3A8621C VA: 0x3A8621C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FriendMainType // TypeDefIndex: 6726
{

	// Fields
	public int value__; // 0x0
	public const EFriend.FriendMainType FriendMainType_NONE = 0;
	public const EFriend.FriendMainType FriendMainType_REGION = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IntimacyType // TypeDefIndex: 6727
{

	// Fields
	public int value__; // 0x0
	public const EFriend.IntimacyType IntimacyType_NONE = 0;
	public const EFriend.IntimacyType IntimacyType_ENDMATCH = 1;
	public const EFriend.IntimacyType IntimacyType_SENDGIFT = 2;
	public const EFriend.IntimacyType IntimacyType_CHAT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RelationType // TypeDefIndex: 6728
{

	// Fields
	public int value__; // 0x0
	public const EFriend.RelationType RelationType_NONE = 0;
	public const EFriend.RelationType RelationType_CONFIDANT = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IntimacyRankAwardStatus // TypeDefIndex: 6729
{

	// Fields
	public int value__; // 0x0
	public const EFriend.IntimacyRankAwardStatus IntimacyRankAwardStatus_INIT = 0;
	public const EFriend.IntimacyRankAwardStatus IntimacyRankAwardStatus_AWARDED = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SpecialFriendState // TypeDefIndex: 6730
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SpecialFriendState SpecialFriendState_NONE = 0;
	public const EFriend.SpecialFriendState SpecialFriendState_WAIT_CREATE = 1;
	public const EFriend.SpecialFriendState SpecialFriendState_ALREADY_BE = 2;
	public const EFriend.SpecialFriendState SpecialFriendState_WAIT_DISMISS = 3;
	public const EFriend.SpecialFriendState SpecialFriendState_DECLINED = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SpecialFriendSendApplyResult // TypeDefIndex: 6731
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SpecialFriendSendApplyResult SpecialFriendSendApplyResult_NONE = 0;
	public const EFriend.SpecialFriendSendApplyResult SpecialFriendSendApplyResult_SUCCESS = 1;
	public const EFriend.SpecialFriendSendApplyResult SpecialFriendSendApplyResult_TARGET_APPLY_MAX = 2;
	public const EFriend.SpecialFriendSendApplyResult SpecialFriendSendApplyResult_TARGET_SPECIAL_FRIEND_MAX = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SpecialFriendReplyResult // TypeDefIndex: 6732
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SpecialFriendReplyResult SpecialFriendReplyResult_REJECT = 0;
	public const EFriend.SpecialFriendReplyResult SpecialFriendReplyResult_AGREE = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FriendAliasAction // TypeDefIndex: 6733
{

	// Fields
	public int value__; // 0x0
	public const EFriend.FriendAliasAction FriendAliasAction_NONE = 0;
	public const EFriend.FriendAliasAction FriendAliasAction_SET = 1;
	public const EFriend.FriendAliasAction FriendAliasAction_UPDATE = 2;
	public const EFriend.FriendAliasAction FriendAliasAction_REMOVE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum IntimacyAwardType // TypeDefIndex: 6734
{

	// Fields
	public int value__; // 0x0
	public const EFriend.IntimacyAwardType IntimacyAwardType_ITEM = 0;
	public const EFriend.IntimacyAwardType IntimacyAwardType_SHARE_SKILLS = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InteractionType // TypeDefIndex: 6735
{

	// Fields
	public int value__; // 0x0
	public const EFriend.InteractionType InteractionType_NONE = 0;
	public const EFriend.InteractionType InteractionType_ENDMATCH = 1;
	public const EFriend.InteractionType InteractionType_LIKE = 2;
	public const EFriend.InteractionType InteractionType_SENDGIFT = 3;
	public const EFriend.InteractionType InteractionType_SPECTATEGIFT = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SeasonReplayFriendTag // TypeDefIndex: 6736
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_NONE = 0;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_BOOYAH = 1;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_REVIVE = 2;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_SHORT_LIVED = 3;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_CS_MVP = 4;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_CS_LOSE = 5;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_WIN_RATE = 6;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_GAMES_PLAYED = 7;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_MATCH_LIKE = 8;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_HIGHEST_RANK = 9;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_HIGHEST_ONE_GAME_DAMAGE = 10;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_HIGHEST_ONE_GAME_KILLs = 11;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_STREAK_WINS = 12;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_MVP = 13;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_CS_AVERAGE_ROUNDS = 14;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_MVP_RATE = 15;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_MATCH_BE_LIKED = 16;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_AVERAGE_KILLS = 17;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_BE_REVIVED = 18;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_MONEY_SEPND = 19;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_MONEY_BE_SEPNT = 20;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_LEAST_WIN_RATE = 21;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_TOP_10_PERCENT_RATE = 22;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_RESTORE = 23;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_IN_ELECTRIC_ZONE_TOGETHER = 24;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_CARRY_ON_VEHICLE_DISTANCE = 25;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_BUY_HITLIST = 26;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_COLLECT_TOKEN = 27;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_BE_RESTORED = 28;
	public const EFriend.SeasonReplayFriendTag SeasonReplayFriendTag_MOST_GOLD_MEDAL = 29;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CallbackTaskEvent // TypeDefIndex: 6737
{

	// Fields
	public int value__; // 0x0
	public const EFriend.CallbackTaskEvent CallbackTaskEvent_NONE = 0;
	public const EFriend.CallbackTaskEvent CallbackTaskEvent_LEVEL_UP = 1;
	public const EFriend.CallbackTaskEvent CallbackTaskEvent_LOGIN = 2;
	public const EFriend.CallbackTaskEvent CallbackTaskEvent_END_MATCH = 3;
	public const EFriend.CallbackTaskEvent CallbackTaskEvent_BRRANKING = 4;
	public const EFriend.CallbackTaskEvent CallbackTaskEvent_CSRANKING = 5;
	public const EFriend.CallbackTaskEvent CallbackTaskEvent_INVITE_FRIEND_RETURN = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CallbackTaskCdtType // TypeDefIndex: 6738
{

	// Fields
	public int value__; // 0x0
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_NONE = 0;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_LEVEL_UP = 1;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_LOGIN_DAYS = 2;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_CONTINUOUS_LOGIN_DAYS = 3;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_MATCH_PLAYED = 4;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_BRRANKING_RANK_UP = 5;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_CSRANKING_STAR_RANK_UP = 6;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_INVITE_FRIEND_RETURN = 7;
	public const EFriend.CallbackTaskCdtType CallbackTaskCdtType_PLAY_WITH_CALLBACK_INVITER = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CallbackTaskState // TypeDefIndex: 6739
{

	// Fields
	public int value__; // 0x0
	public const EFriend.CallbackTaskState CallbackTaskState_INIT = 0;
	public const EFriend.CallbackTaskState CallbackTaskState_FINISHED = 1;
	public const EFriend.CallbackTaskState CallbackTaskState_CLAIMED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CallbackRelation // TypeDefIndex: 6740
{

	// Fields
	public int value__; // 0x0
	public const EFriend.CallbackRelation CallbackRelation_RETURNER = 0;
	public const EFriend.CallbackRelation CallbackRelation_INVITER = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CallbackRequestRelation // TypeDefIndex: 6741
{

	// Fields
	public int value__; // 0x0
	public const EFriend.CallbackRequestRelation CallbackRequestRelation_SEND = 0;
	public const EFriend.CallbackRequestRelation CallbackRequestRelation_RECEIVE = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SeasonReplayRecommendFriendType // TypeDefIndex: 6742
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SeasonReplayRecommendFriendType SeasonReplayRecommendFriendType_NONE = 0;
	public const EFriend.SeasonReplayRecommendFriendType SeasonReplayRecommendFriendType_COMMON_FIRNED = 1;
	public const EFriend.SeasonReplayRecommendFriendType SeasonReplayRecommendFriendType_CLAN_MEMBER = 2;
	public const EFriend.SeasonReplayRecommendFriendType SeasonReplayRecommendFriendType_RANDOM = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RemoveBlacklistType // TypeDefIndex: 6743
{

	// Fields
	public int value__; // 0x0
	public const EFriend.RemoveBlacklistType RemoveBlacklistType_NONE = 0;
	public const EFriend.RemoveBlacklistType RemoveBlacklistType_MATCHMAKING_BLACKLIST = 1;
	public const EFriend.RemoveBlacklistType RemoveBlacklistType_APPLICATION_BLACKLIST = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SparkState // TypeDefIndex: 6744
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SparkState SparkState_NONE = 0;
	public const EFriend.SparkState SparkState_ACTIVE = 1;
	public const EFriend.SparkState SparkState_DORMANT = 2;
	public const EFriend.SparkState SparkState_EXTINGUISHED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SparkCollabDisplayMode // TypeDefIndex: 6745
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SparkCollabDisplayMode SparkCollabDisplayMode_NONE = 0;
	public const EFriend.SparkCollabDisplayMode SparkCollabDisplayMode_RANDOM = 1;
	public const EFriend.SparkCollabDisplayMode SparkCollabDisplayMode_MANUAL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SparkFeatureUnlockType // TypeDefIndex: 6746
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SparkFeatureUnlockType SparkFeatureUnlockType_NONE = 0;
	public const EFriend.SparkFeatureUnlockType SparkFeatureUnlockType_TEMPER = 1;
	public const EFriend.SparkFeatureUnlockType SparkFeatureUnlockType_PERSONAL_SHOW = 2;
	public const EFriend.SparkFeatureUnlockType SparkFeatureUnlockType_COLLAB = 3;
	public const EFriend.SparkFeatureUnlockType SparkFeatureUnlockType_ACHIEVEMENT = 4;
	public const EFriend.SparkFeatureUnlockType SparkFeatureUnlockType_CHANGE_APPEARANCE = 5;
	public const EFriend.SparkFeatureUnlockType SparkFeatureUnlockType_GACHA_POOL = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SparkCondition // TypeDefIndex: 6747
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SparkCondition SparkCondition_NONE = 0;
	public const EFriend.SparkCondition SparkCondition_ACTIVE_TO_DORMANT = 1;
	public const EFriend.SparkCondition SparkCondition_DORMANT_TO_ACTIVE = 2;
	public const EFriend.SparkCondition SparkCondition_DORMANT_TO_EXTINGUISHED = 3;
	public const EFriend.SparkCondition SparkCondition_EXTINGUISHED_TO_ACTIVE = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SparkStateTransitionType // TypeDefIndex: 6748
{

	// Fields
	public int value__; // 0x0
	public const EFriend.SparkStateTransitionType SparkStateTransitionType_NONE = 0;
	public const EFriend.SparkStateTransitionType SparkStateTransitionType_ACTIVE_TO_DORMANT = 1;
	public const EFriend.SparkStateTransitionType SparkStateTransitionType_ACTIVE_TO_EXTINGUISHED = 2;
	public const EFriend.SparkStateTransitionType SparkStateTransitionType_DORMANT_TO_EXTINGUISHED = 3;
	public const EFriend.SparkStateTransitionType SparkStateTransitionType_DORMANT_TO_ACTIVE = 4;
	public const EFriend.SparkStateTransitionType SparkStateTransitionType_EXTINGUISHED_TO_ACTIVE = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FreshPlayerRecommendSource // TypeDefIndex: 6749
{

	// Fields
	public int value__; // 0x0
	public const EFriend.FreshPlayerRecommendSource FreshPlayerRecommendSource_NONE = 0;
	public const EFriend.FreshPlayerRecommendSource FreshPlayerRecommendSource_PERSONAL_POOL = 1;
	public const EFriend.FreshPlayerRecommendSource FreshPlayerRecommendSource_PUBLIC_POOL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum StreamerBlockedType // TypeDefIndex: 6750
{

	// Fields
	public int value__; // 0x0
	public const EFriend.StreamerBlockedType StreamerBlockedType_NONE = 0;
	public const EFriend.StreamerBlockedType StreamerBlockedType_PRIVATE_CHAT = 1;
	public const EFriend.StreamerBlockedType StreamerBlockedType_GROUP_INVITE = 2;
	public const EFriend.StreamerBlockedType StreamerBlockedType_FRIEND_REQUEST = 3;
	public const EFriend.StreamerBlockedType StreamerBlockedType_ROOM_INVITE = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum StreamerModeLimit // TypeDefIndex: 6751
{

	// Fields
	public int value__; // 0x0
	public const EFriend.StreamerModeLimit StreamerModeLimit_NONE = 0;
	public const EFriend.StreamerModeLimit StreamerModeLimit_MAX_ALLOWED_ACCOUNT_ID_COUNT = 100;
}
