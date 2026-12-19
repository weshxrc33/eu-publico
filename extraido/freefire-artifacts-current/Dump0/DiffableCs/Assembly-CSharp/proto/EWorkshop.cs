// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EWorkshop // TypeDefIndex: 7050
{

	// Methods

	// RVA: 0x3A8AF14 Offset: 0x3A8AF14 VA: 0x3A8AF14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum UnlockSlotCostType // TypeDefIndex: 7010
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.UnlockSlotCostType ConsumeType_NONE = 0;
	public const EWorkshop.UnlockSlotCostType ConsumeType_ITEMS = 1;
	public const EWorkshop.UnlockSlotCostType ConsumeType_COINS = 2;
	public const EWorkshop.UnlockSlotCostType ConsumeType_GEMS = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SlotType // TypeDefIndex: 7011
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.SlotType SlotType_ALL = 0;
	public const EWorkshop.SlotType SlotType_EDIT = 1;
	public const EWorkshop.SlotType SlotType_SHARE = 2;
	public const EWorkshop.SlotType SlotType_SUBSCRIPTION = 3;
	public const EWorkshop.SlotType SlotType_AUTHOR = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SlotState // TypeDefIndex: 7012
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.SlotState SlotState_EMPTY = 0;
	public const EWorkshop.SlotState SlotState_NORMAL = 1;
	public const EWorkshop.SlotState SlotState_LOCK = 2;
	public const EWorkshop.SlotState SlotState_UPDATABLE = 3;
	public const EWorkshop.SlotState SlotState_DELETED = 4;
	public const EWorkshop.SlotState SlotState_EXPIRED = 5;
	public const EWorkshop.SlotState SlotState_BAN = 6;
	public const EWorkshop.SlotState SlotState_PUBLISHED = 7;
	public const EWorkshop.SlotState SlotState_WARNING = 8;
	public const EWorkshop.SlotState SlotState_REVIEWING = 9;
	public const EWorkshop.SlotState SlotState_MAPLOCK = 10;
	public const EWorkshop.SlotState SlotState_SOFT_BAN = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ExpireType // TypeDefIndex: 7013
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ExpireType ExpireType_NONE = 0;
	public const EWorkshop.ExpireType ExpireType_WORKSHOP_CODE = 1;
	public const EWorkshop.ExpireType ExpireType_WORKSHOP_CODE_BANNED = 2;
	public const EWorkshop.ExpireType ExpireType_ACCOUNT_BANNED = 3;
	public const EWorkshop.ExpireType ExpireType_WORKSHOP_CODE_PROTECT = 4;
	public const EWorkshop.ExpireType ExpireType_ACCOUNT_PROTECT = 5;
	public const EWorkshop.ExpireType ExpireType_WARNING_STATE = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TaskType // TypeDefIndex: 7014
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.TaskType TaskType_NONE = 0;
	public const EWorkshop.TaskType TaskType_CREATE_ROOM = 2;
	public const EWorkshop.TaskType TaskType_LIKED = 3;
	public const EWorkshop.TaskType TaskType_WSCODE_CREATE_ROOM_USED = 4;
	public const EWorkshop.TaskType TaskType_GAME_TIME = 5;
	public const EWorkshop.TaskType TaskType_WEEKLY_PLAY = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MatchPoolType // TypeDefIndex: 7015
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.MatchPoolType MatchPoolType_RECOMMEND = 0;
	public const EWorkshop.MatchPoolType MatchPoolType_SENIOR = 1;
	public const EWorkshop.MatchPoolType MatchPoolType_MIDDLE = 2;
	public const EWorkshop.MatchPoolType MatchPoolType_JUNIOR = 3;
	public const EWorkshop.MatchPoolType MatchPoolType_ALL = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DataAPIType // TypeDefIndex: 7016
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.DataAPIType DataAPIType_NONE = 0;
	public const EWorkshop.DataAPIType DataAPIType_RECOMMEND = 1;
	public const EWorkshop.DataAPIType DataAPIType_MATCH_POOL = 2;
	public const EWorkshop.DataAPIType DataAPIType_HOT_MAP = 3;
	public const EWorkshop.DataAPIType DataAPIType_AUTO_REVIEW = 4;
	public const EWorkshop.DataAPIType DataAPIType_KEYWORD_QUERY = 5;
	public const EWorkshop.DataAPIType DataAPIType_AUTO_REVIEW_NEW = 6;
	public const EWorkshop.DataAPIType DataAPIType_KEYWORD_AI_QUERY = 7;
	public const EWorkshop.DataAPIType DataAPIType_MAP_FLOW_RECOMMEND = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SwitchType // TypeDefIndex: 7017
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.SwitchType SwitchType_NONE = 0;
	public const EWorkshop.SwitchType SwitchType_DATA_API_RECOMMEND = 1;
	public const EWorkshop.SwitchType SwitchType_DATA_API_MATCH_POOL = 2;
	public const EWorkshop.SwitchType SwitchType_DATA_API_HOT_MAP = 3;
	public const EWorkshop.SwitchType SwitchType_EDITOR_CHOICE = 4;
	public const EWorkshop.SwitchType SwitchType_MOST_POPULAR = 5;
	public const EWorkshop.SwitchType SwitchType_AllOW_ALL_RECREATION = 6;
	public const EWorkshop.SwitchType SwitchType_TEMPLATE_CONFIG = 7;
	public const EWorkshop.SwitchType SwitchType_DIRTY_WORD_REVIEW = 8;
	public const EWorkshop.SwitchType SwitchType_DIRTY_PICTURE_REVIEW = 9;
	public const EWorkshop.SwitchType SwitchType_EST_PLAY_TIME = 10;
	public const EWorkshop.SwitchType SwitchType_MAP_DETECT_REWARD = 11;
	public const EWorkshop.SwitchType SwitchType_WEB_AUDIT = 12;
	public const EWorkshop.SwitchType SwitchType_BACKEND_DIRTY_WORD_CHECK = 13;
	public const EWorkshop.SwitchType SwitchType_ENABLE_SUB_VIP = 14;
	public const EWorkshop.SwitchType SwitchType_ENABLE_SUB_WEEKLY_VIP = 15;
	public const EWorkshop.SwitchType SwitchType_ENABLE_SUB_MONTHLY_VIP = 16;
	public const EWorkshop.SwitchType Switchtype_MAP_COVER_AUDIT_DISPLAY = 17;
	public const EWorkshop.SwitchType SwitchType_VIP = 18;
	public const EWorkshop.SwitchType SwitchType_CRAFTLAND_RECOMMEND = 19;
	public const EWorkshop.SwitchType SwitchType_MAP_CONTENT_AUTO_TRANSLATE = 20;
	public const EWorkshop.SwitchType SwitchType_RESOURCE_STORE = 21;
	public const EWorkshop.SwitchType SwitchType_PLATFORM_LEADERBOARD = 22;
	public const EWorkshop.SwitchType SwitchType_ENABLE_PUBLISH_MONETIZATION_MAP = 23;
	public const EWorkshop.SwitchType SwitchType_MAP_COVER_AI_REVIEW = 24;
	public const EWorkshop.SwitchType SwitchType_ENABLE_GENERATE_SHORT_CODE = 25;
	public const EWorkshop.SwitchType SwitchType_MAP_COVER_PERMISSION = 26;
	public const EWorkshop.SwitchType SwitchType_VIRTUAL_HOT_VALUE = 27;
	public const EWorkshop.SwitchType SwitchType_NEWPLAYER_RECOMMENDATION_MAP = 29;
	public const EWorkshop.SwitchType SwitchType_CALLSIGN = 30;
	public const EWorkshop.SwitchType SwitchType_CREATOR_AGE_CONFIRM = 31;
	public const EWorkshop.SwitchType SwitchType_TUTORIAL_LEVEL = 32;
	public const EWorkshop.SwitchType SwitchType_MAP_COMMENT = 33;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LikeType // TypeDefIndex: 7018
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.LikeType LikeType_Like = 0;
	public const EWorkshop.LikeType LikeType_Dislike = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WordFilterType // TypeDefIndex: 7019
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.WordFilterType WordFilterType_NONE = 0;
	public const EWorkshop.WordFilterType WordFilterType_HUD = 1;
	public const EWorkshop.WordFilterType WordFilterType_GRAPH = 2;
	public const EWorkshop.WordFilterType WordFilterType_NAME = 3;
	public const EWorkshop.WordFilterType WordFilterType_DESC = 4;
	public const EWorkshop.WordFilterType WordFilterType_GLOBAL_VAR = 5;
	public const EWorkshop.WordFilterType WordFilterType_LOCAL_VAR = 6;
	public const EWorkshop.WordFilterType WordFilterType_FUNC = 7;
	public const EWorkshop.WordFilterType WordFilterType_BLOCK = 8;
	public const EWorkshop.WordFilterType WordFilterType_OBJECT = 9;
	public const EWorkshop.WordFilterType WordFilterType_SHOP = 10;
	public const EWorkshop.WordFilterType WordFilterType_OPEN_ATTRIBUTES = 11;
	public const EWorkshop.WordFilterType WordFilterType_LOCALIZATION = 12;
	public const EWorkshop.WordFilterType WordFilterType_LEADERBOARD_NAME = 13;
	public const EWorkshop.WordFilterType WordFilterType_CODESCRIPT = 14;
	public const EWorkshop.WordFilterType WordFilterType_SCENE_OBJECT = 15;
	public const EWorkshop.WordFilterType WordFilterType_PLATFORM_LEADERBOARD_LOCALIZATION = 16;
	public const EWorkshop.WordFilterType WordFilterType_EMOJI_GROUP_NAME = 17;
	public const EWorkshop.WordFilterType WordFilterType_QUICK_MESSAGE = 18;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BanType // TypeDefIndex: 7020
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.BanType BanType_UNBAN = 0;
	public const EWorkshop.BanType BanType_BAN = 1;
	public const EWorkshop.BanType BanType_WARNING = 2;
	public const EWorkshop.BanType BanType_SOFT_BAN = 3;
	public const EWorkshop.BanType BanType_SOFT_UNBAN = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RecommendMode // TypeDefIndex: 7021
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.RecommendMode RecommendMode_NONE = 0;
	public const EWorkshop.RecommendMode RecommendMode_ALGORITHM = 1;
	public const EWorkshop.RecommendMode RecommendMode_OPERATE = 2;
	public const EWorkshop.RecommendMode RecommendMode_HEAT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RecommendPosition // TypeDefIndex: 7022
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.RecommendPosition RecommendPosition_NONE = 0;
	public const EWorkshop.RecommendPosition RecommendPosition_HOTMAP = 1;
	public const EWorkshop.RecommendPosition RecommendPosition_WEEKLIST = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EditorType // TypeDefIndex: 7023
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.EditorType EditorType_CRAFTLAND = 0;
	public const EWorkshop.EditorType EditorType_FIREDITOR = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EditorChoiceType // TypeDefIndex: 7024
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.EditorChoiceType EditorChoiceType_NONE = 0;
	public const EWorkshop.EditorChoiceType EditorChoiceType_PRIMARY = 1;
	public const EWorkshop.EditorChoiceType EditorChoiceType_SECONDARY = 2;
	public const EWorkshop.EditorChoiceType EditorChoiceType_TERTIARY = 3;
	public const EWorkshop.EditorChoiceType EditorChoiceType_SHOP = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum QuickJoinSwitchType // TypeDefIndex: 7025
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.QuickJoinSwitchType QuickJoinSwitchType_NONE = 0;
	public const EWorkshop.QuickJoinSwitchType QuickJoinSwitchType_HOTMAP = 1;
	public const EWorkshop.QuickJoinSwitchType QuickJoinSwitchType_ALL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ReviewResult // TypeDefIndex: 7026
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ReviewResult ReviewResult_PASS = 0;
	public const EWorkshop.ReviewResult ReviewResult_TIME_OUT = 1;
	public const EWorkshop.ReviewResult ReviewResult_DIRTY_WORD = 2;
	public const EWorkshop.ReviewResult ReviewResult_DIRTY_PICTURE = 3;
	public const EWorkshop.ReviewResult ReviewResult_DIRTY_SCREENSHOT = 4;
	public const EWorkshop.ReviewResult ReviewResult_WEBADUIT_NOT_PASSED = 5;
	public const EWorkshop.ReviewResult ReviewResult_DATA_TOO_LONG = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LeaderboardOrderType // TypeDefIndex: 7027
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.LeaderboardOrderType LeaderboardOrderType_POSITIVE = 0;
	public const EWorkshop.LeaderboardOrderType LeaderboardOrderType_REVERSE = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DataStorageEventLogActionType // TypeDefIndex: 7028
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.DataStorageEventLogActionType DataStorageEventLogActionType_NONE = 0;
	public const EWorkshop.DataStorageEventLogActionType DataStorageEventLogActionType_WRITE = 1;
	public const EWorkshop.DataStorageEventLogActionType DataStorageEventLogActionType_READ = 2;
	public const EWorkshop.DataStorageEventLogActionType DataStorageEventLogActionType_DELETE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AuthorTag // TypeDefIndex: 7029
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.AuthorTag AuthorTag_NONE = 0;
	public const EWorkshop.AuthorTag AuthorTag_AUTHOR_PUBLIC = 1;
	public const EWorkshop.AuthorTag AuthorTag_AUTHOR_PRIVATE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AuditUpdateType // TypeDefIndex: 7030
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.AuditUpdateType AuditUpdateType_NONE = 0;
	public const EWorkshop.AuditUpdateType AuditUpdateType_WEB = 1;
	public const EWorkshop.AuditUpdateType AuditUpdateType_EXIT_MECHANISM = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AuditType // TypeDefIndex: 7031
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.AuditType AuditType_NONE = 0;
	public const EWorkshop.AuditType AuditType_COVER = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VIPType // TypeDefIndex: 7032
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.VIPType VIPType_NONE = 0;
	public const EWorkshop.VIPType VIPType_WEEKLY = 1;
	public const EWorkshop.VIPType VIPType_MONTHLY = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ObtainWorkshopVIPSrc // TypeDefIndex: 7033
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ObtainWorkshopVIPSrc ObtainWorkshopVIPSrc_NONE = 0;
	public const EWorkshop.ObtainWorkshopVIPSrc ObtainWorkshopVIPSrc_GENERAL_PURCHASE = 1;
	public const EWorkshop.ObtainWorkshopVIPSrc ObtainWorkshopVIPSrc_RENEW = 2;
	public const EWorkshop.ObtainWorkshopVIPSrc ObtainWorkshopVIPSrc_GMTOOL = 3;
	public const EWorkshop.ObtainWorkshopVIPSrc ObtainWorkshopVIPSrc_BACKPACK = 4;
	public const EWorkshop.ObtainWorkshopVIPSrc ObtainWorkshopVIPSrc_PURSUB = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WebAuditResult // TypeDefIndex: 7034
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.WebAuditResult WebAuditResult_NONE = 0;
	public const EWorkshop.WebAuditResult WebAuditResult_PASS = 1;
	public const EWorkshop.WebAuditResult WebAuditResult_BAN = 2;
	public const EWorkshop.WebAuditResult WebAuditResult_SOFT_BAN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CraftlandRecommendMode // TypeDefIndex: 7035
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.CraftlandRecommendMode CraftlandRecommendMode_NONE = 0;
	public const EWorkshop.CraftlandRecommendMode CraftlandRecommendMode_FIXED = 1;
	public const EWorkshop.CraftlandRecommendMode CraftlandRecommendMode_RECENT = 2;
	public const EWorkshop.CraftlandRecommendMode CraftlandRecommendMode_OPERATION = 3;
	public const EWorkshop.CraftlandRecommendMode CraftlandRecommendMode_DISCOVER = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ResourceStoreCmd // TypeDefIndex: 7036
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_NONE = 0;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_LIST = 1;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_BUY = 2;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_GET_DOWNLOAD_URL = 3;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_SEARCH = 4;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_UPLOAD_GET_UPLOAD_URL = 5;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_UPLOAD_REPORT_UPLOAD_SUCCESS = 6;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_UPLOAD_LIST = 7;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_UPLOAD_DETAIL = 8;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_UPLOAD_OFFLINE = 9;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_UPLOAD_DELETE = 10;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_HUB_LIST = 11;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_HUB_CANCEL_PURCHASE = 12;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_LIKE = 13;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_CANCEL_LIKE = 14;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_SEARCH_3D = 15;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_LIKE_LIST = 16;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_DETAIL = 17;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_PERSONAL_INFO = 18;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_PERSONAL_LIMIT = 19;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_RECOMMENDED_MENU = 20;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_RECOMMENDED = 21;
	public const EWorkshop.ResourceStoreCmd ResourceStoreCmd_RES_STORE_MANDATORY_UPDATES = 22;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ResourceStoreUserType // TypeDefIndex: 7037
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ResourceStoreUserType ResourceStoreUserType_NONE = 0;
	public const EWorkshop.ResourceStoreUserType ResourceStoreUserType_GENERAL = 1;
	public const EWorkshop.ResourceStoreUserType ResourceStoreUserType_SUPERUSER = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MapManagementPrivilegeType // TypeDefIndex: 7038
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.MapManagementPrivilegeType MapManagementPrivilegeType_None = 0;
	public const EWorkshop.MapManagementPrivilegeType MapManagementPrivilegeType_COVER = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SearchWeightType // TypeDefIndex: 7039
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.SearchWeightType SearchWeightType_None = 0;
	public const EWorkshop.SearchWeightType SearchWeightType_TextMatch = 1;
	public const EWorkshop.SearchWeightType SearchWeightType_Recommendation = 2;
	public const EWorkshop.SearchWeightType SearchWeightType_PotentialConversion = 3;
	public const EWorkshop.SearchWeightType SearchWeightType_SemanticWeight = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DataStorageSheetErrorType // TypeDefIndex: 7040
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.DataStorageSheetErrorType DataStorageSheetErrorType_None = 0;
	public const EWorkshop.DataStorageSheetErrorType DataStorageSheetErrorType_InvalidSheetName = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ProductStatus // TypeDefIndex: 7041
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ProductStatus ProductStatus_None = 0;
	public const EWorkshop.ProductStatus ProductStatus_Offline = 1;
	public const EWorkshop.ProductStatus ProductStatus_PreOnline = 2;
	public const EWorkshop.ProductStatus ProductStatus_Online = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AccountMatchStateUpdateResult // TypeDefIndex: 7042
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.AccountMatchStateUpdateResult AccountMatchStateUpdateResult_NONE = 0;
	public const EWorkshop.AccountMatchStateUpdateResult AccountMatchStateUpdateResult_OK = 1;
	public const EWorkshop.AccountMatchStateUpdateResult AccountMatchStateUpdateResult_REJECT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LimitedPurchaseType // TypeDefIndex: 7043
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.LimitedPurchaseType LimitedPurchaseType_None = 0;
	public const EWorkshop.LimitedPurchaseType LimitedPurchaseType_Account = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemConsumeResult // TypeDefIndex: 7044
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ItemConsumeResult ItemConsumeResult_Success = 0;
	public const EWorkshop.ItemConsumeResult ItemConsumeResult_InvalidCnt = 1;
	public const EWorkshop.ItemConsumeResult ItemConsumeResult_NotEnough = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MapCoverAuditStatus // TypeDefIndex: 7045
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.MapCoverAuditStatus MapCoverAuditStatus_None = 0;
	public const EWorkshop.MapCoverAuditStatus MapCoverAuditStatus_PASS = 1;
	public const EWorkshop.MapCoverAuditStatus MapCoverAuditStatus_FAIL = 2;
	public const EWorkshop.MapCoverAuditStatus MapCoverAuditStatus_AUDITING = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MapReleaseOp // TypeDefIndex: 7046
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.MapReleaseOp MapReleaseOp_UPDATE_LIVE = 0;
	public const EWorkshop.MapReleaseOp MapReleaseOp_UPDATE_PRERELEASE = 1;
	public const EWorkshop.MapReleaseOp MapReleaseOp_PROMOTE_PRERELEASE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GiftCodeType // TypeDefIndex: 7047
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.GiftCodeType GiftCodeType_NONE = 0;
	public const EWorkshop.GiftCodeType GiftCodeType_REDEEM = 1;
	public const EWorkshop.GiftCodeType GiftCodeType_DELIVER = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GiftCodeDeliverResult // TypeDefIndex: 7048
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_NONE = 0;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_SUCCESS = 1;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_SHEET_UNAVAILABLE = 2;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_TOO_FREQUENT = 3;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_TIMEOUT = 4;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_NO_AVAILABLE_CODE = 5;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_NOT_START = 6;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_EXPIRED = 7;
	public const EWorkshop.GiftCodeDeliverResult GiftCodeDeliverResult_UNKNOWN_ERROR = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GiftCodeRedeemResult // TypeDefIndex: 7049
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_NONE = 0;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_SUCCESS = 1;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_CODE_NOT_FOUND = 2;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_USE_LIMIT_REACHED = 3;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_ACCOUNT_ALREADY_USED = 4;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_INVALID_CODE = 5;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_TOO_FREQUENT = 6;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_SHEET_UNAVAILABLE = 7;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_CODE_NOT_ACTIVE = 8;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_EXPIRED = 9;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_TIMEOUT = 10;
	public const EWorkshop.GiftCodeRedeemResult GiftCodeRedeemResult_UNKNOWN_ERROR = 999;
}
