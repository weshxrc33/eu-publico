// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBooyahPass : UIBaseModel // TypeDefIndex: 25453
{

	// Fields
	public const uint PropID_GetShareExpInfo = 1;
	public const uint PropID_GetBpAllDesc = 2;
	public const uint PropID_GetBpMainInfo = 4;
	public const uint PropID_BooyahPassPurchased = 8;
	public const uint PropID_IAP_BooyahPassPurchased = 32;
	public const uint PropID_ClaimChallengeDailyReward = 64;
	public const uint PropID_ClaimReward = 128;
	public const uint PropID_GetBPFriendInfoByAccountIDs = 256;
	public const uint PropID_GetBPExpShareList = 512;
	public const uint PropID_ClaimShareExp = 1024;
	public const uint PropID_SendShareExp = 2048;
	public const uint PropID_ClaimChallengeReward = 4096;
	public const uint PropID_IAP_ProductsUpdated = 8192;
	public const uint PropID_LevelExpPurchased = 8192;
	public const uint PropID_PremiumPassPresentSent = 16384;
	public const uint PropID_PremiumPassPresentReceived = 32768;
	public const uint PropID_MatchResultChallengeRewardClaimed = 65536;
	public const uint PropID_SubscriptionBonusStatusUpdated = 131072;
	public const uint PropID_RefreshTaskContent = 262144;
	public const uint PropID_MatchResultNodeRewardClaimed = 524288;
	private const uint SHOWPRIVILEGEGRADE = 1;
	public const uint BP_EXP_ID = 268473397;
	public const uint BigSizeRewardCount = 2;
	public const uint FIRST_BP_EVENTID = 56;
	public const uint PRIVILEGE_BP_EVENTID = 69;
	public const uint EACH_LEVEL_EXP = 100;
	private const string IAP_PURCHASE_DUO_VERSION_BOOYAH_PASS_REASON = "PurchaseDuoVersionBooyahPass";
	public static string BP_GRADE_KEY; // 0x0
	public static string PP_EXPSHARE_GRADE_KEY; // 0x8
	public static int CurGradeCdnType; // 0x10
	public static int cycleRewardCdnType; // 0x14
	public static ResourceID booyahPassLobbyIconResId; // 0x18
	public static string BooyahPassLobbyIcon; // 0x20
	public static ResourceID booyahPassLobbyVFXResId; // 0x28
	private const string BP_SHOW_REWARD_TIPS_WND = "{0}_ShowBPRewardTipsWnd";
	private const string BP_ROYAL_BUBBLE_UNLCOK_TIPS = "{0}_ShowBpRoyalBubble";
	private const string BP_ROYAL_BUBBLE_EXIPRED_TIPS = "{0}_BpRoyalExipred";
	private const uint BP_CHALLENGE_TYPE = 3;
	private const string BP_ICON_BG_FP = "UI_BooyahPass_BG_01";
	private const string BP_ICON_BG_PP = "UI_BooyahPass_BG_02";
	private const uint BP_PREMIUM_PLUS_CARD = 281993918;
	private const uint BP_PREMIUM_CARD = 281071324;
	private bool m_IsExpUpdateTcpGet; // 0x1C
	private bool m_IsTaskExpUpdateTcpGet; // 0x1D
	private bool m_IsFriendInfoReady; // 0x1E
	private uint m_CurBPEventID; // 0x20
	private uint m_CurCiccleItemGrade; // 0x24
	private int m_LastIndexClicked; // 0x28
	private uint m_CycleBasicNum; // 0x2C
	private bool m_NeedGetBPInfoFromBPChallenge; // 0x30
	private bool m_NeedInitPremiumPlusArray; // 0x31
	private bool m_NeedInitPremiumArray; // 0x32
	private bool m_IsDuoShareNeededInMainNaviShowedProcedure; // 0x33
	private bool m_IsUnlockShareNeededInMainFirstEnterProcedure; // 0x34
	private bool m_ShowBpPrivilegeReward; // 0x35
	private bool m_IsUnlockPremiumPlusInMainFirstEnterProcedure; // 0x36
	private bool m_HasRequestInfo; // 0x37
	private Nullable<bool> m_IsCompatibleCheckFailed; // 0x38
	private CSGetBPAllDescsRes m_BPAllDesc; // 0x40
	private CSGetEPInfoRes m_BPMainInfo; // 0x48
	private CSGetEPSubscriptionBonusStatusRes m_SubscriptionBonusStatusRes; // 0x50
	private BPReceivePremiumPassNtf m_ReceivePremiumPassInfo; // 0x58
	private BooyahPassRewardItemData m_CycleRewardItemData; // 0x60
	private EPProcess_Status m_DailyProcessStatus; // 0x68
	private List<BaseItemInfo> m_SpecifiedPremiumBigRewardList; // 0x70
	private BaseItemInfo[] m_SpecifiedPremiumPlusBigRewardArray; // 0x78
	private List<BooyahPassRewardItemData> m_BooyahPassRewardItemList; // 0x80
	private List<BooyahPassBaseItemData> m_BooyahPassBigRewardPreviewBpItemList; // 0x88
	private List<BooyahPassBaseItemData> m_BooyahPassPurchaseTipsRewardItemList; // 0x90
	private string[] m_FPPopoverLevel; // 0x98
	private string[] m_FPPopoverDay; // 0xA0
	private List<EPWeeklyQuestInfo> m_BPWeeklyPoolList; // 0xA8
	private List<bool> m_BooyahPassMainItemCdnList; // 0xB0
	private readonly string[] m_NetworkTextureUrls; // 0xB8
	private readonly uint[] m_NetworkTextureEndTimes; // 0xC0
	private readonly Dictionary<ulong, BooyahPassShareExpData> m_BooyahPassShareExpDataDic; // 0xC8
	private readonly List<EPDailyProcessRewardDesc> m_BPDailyProcessDescList; // 0xD0
	private readonly Dictionary<uint, uint> m_BPDailyProcessInfoDict; // 0xD8
	private readonly Dictionary<uint, List<EPChallengeInfo>> m_ChallengeInfoDic; // 0xE0
	private List<ulong> m_TodayShareAccountList; // 0xE8
	private Dictionary<uint, ChallengeStatus> m_ChallengeStatus; // 0xF0
	public List<MatchResultTaskInfo> m_CurFinishChallengeInfoList; // 0xF8
	public List<MatchResultTaskInfo> m_CurGoingChallengeInfoList; // 0x100
	private uint m_CachedClanActivenessDelta; // 0x108
	private EPClaimBadgeFrom m_ClaimBPTaskAwardFrom; // 0x10C
	public string BPEmoteUnlockPlayerPrefs; // 0x110
	public uint DailyProcessInvalidStatus; // 0x118
	private bool m_NeedRefreshWeekTaskLock; // 0x11C
	private bool m_CanShowPurchaseTipsWnd; // 0x11D
	private uint m_CurBPEventBadgeItemID; // 0x120
	private string m_LastSeasonBpThemeCdn; // 0x128

	// Properties
	public uint DailyProcessNodeId { get; }
	public bool IsTaskExpUpdateTcpGet { get; set; }
	public bool NeedRefreshWeekTaskLock { get; set; }
	public bool CanShowPurchaseTipsWnd { get; set; }
	public bool ShowBpPrivilegeReward { get; }
	public uint CurBPEventBadgeItemID { get; }
	public bool IsDuoShareNeededInMainNaviShowed { get; }
	public bool IsUnlockShareNeededInMainFirstEnter { get; }
	public bool IsUnlockPremiumPlusInMainFirstEnter { get; }
	public int lastIndexClickedInMain { get; set; }
	private uint playerCurGradeInternal { get; }
	public uint playerCurGrade { get; }
	public uint ExpValue { get; }
	public string GetBpEventName { get; }
	public uint GetPPInterval { get; }
	public uint CurBPEventID { get; }
	public Dictionary<uint, uint> BPDailyProcessInfoDict { get; }
	public List<BooyahPassRewardItemData> MainRewardItemList { get; }
	public List<EPDailyProcessRewardDesc> BPDailyProcessDescList { get; }
	public List<BooyahPassBaseItemData> PreviewRewardItemList { get; }
	public uint BPDailyProcessNumFininshed { get; set; }
	public uint BPGainedShareExp { get; }
	public uint BPExpSendCnt { get; }
	public uint BPExpClaimCnt { get; }
	public long BPStartTime { get; }
	public Dictionary<uint, List<EPChallengeInfo>> ChallengeInfoDic { get; }
	public ulong EndTime { get; }
	public ulong BPDailyResetTime { get; }
	public EPProcess_Status DailyProcessStatus { get; set; }
	public bool NeedGetBpInfoFromBpChallenge { get; set; }
	public List<MatchResultTaskInfo> CurFinishChallengeInfoList { get; set; }
	public List<MatchResultTaskInfo> CurGoingChallengeInfoList { get; set; }
	public Dictionary<uint, ChallengeStatus> ChallengeStatus { get; }
	public string BpIconSpriteName { get; }
	public uint InteractExp { get; }
	public bool IsCompatibleCheckFailed { get; }
	public uint CachedClanActivenessDelta { get; set; }
	public string LastSeasonBpThemeCdn { get; }
	public EPClaimBadgeFrom ClaimBPTaskAwardFrom { get; set; }

	// Methods

	// RVA: 0x46C1154 Offset: 0x46C1154 VA: 0x46C1154
	public uint get_DailyProcessNodeId() { }

	// RVA: 0x46C154C Offset: 0x46C154C VA: 0x46C154C
	public bool get_IsTaskExpUpdateTcpGet() { }

	// RVA: 0x46C15AC Offset: 0x46C15AC VA: 0x46C15AC
	public void set_IsTaskExpUpdateTcpGet(bool value) { }

	// RVA: 0x46C1614 Offset: 0x46C1614 VA: 0x46C1614
	public bool get_NeedRefreshWeekTaskLock() { }

	// RVA: 0x46C1674 Offset: 0x46C1674 VA: 0x46C1674
	public void set_NeedRefreshWeekTaskLock(bool value) { }

	// RVA: 0x46C16D4 Offset: 0x46C16D4 VA: 0x46C16D4
	public bool get_CanShowPurchaseTipsWnd() { }

	// RVA: 0x46C172C Offset: 0x46C172C VA: 0x46C172C
	public void set_CanShowPurchaseTipsWnd(bool value) { }

	// RVA: 0x46C178C Offset: 0x46C178C VA: 0x46C178C
	public bool get_ShowBpPrivilegeReward() { }

	// RVA: 0x46C17E4 Offset: 0x46C17E4 VA: 0x46C17E4
	public uint get_CurBPEventBadgeItemID() { }

	// RVA: 0x46C1844 Offset: 0x46C1844 VA: 0x46C1844
	public bool get_IsDuoShareNeededInMainNaviShowed() { }

	// RVA: 0x46C189C Offset: 0x46C189C VA: 0x46C189C
	public bool get_IsUnlockShareNeededInMainFirstEnter() { }

	// RVA: 0x46C18F4 Offset: 0x46C18F4 VA: 0x46C18F4
	public bool get_IsUnlockPremiumPlusInMainFirstEnter() { }

	// RVA: 0x46C194C Offset: 0x46C194C VA: 0x46C194C
	public int get_lastIndexClickedInMain() { }

	// RVA: 0x46C19AC Offset: 0x46C19AC VA: 0x46C19AC
	public void set_lastIndexClickedInMain(int value) { }

	// RVA: 0x46C1A14 Offset: 0x46C1A14 VA: 0x46C1A14
	private uint get_playerCurGradeInternal() { }

	// RVA: 0x46C1A98 Offset: 0x46C1A98 VA: 0x46C1A98
	public uint get_playerCurGrade() { }

	// RVA: 0x46C1B3C Offset: 0x46C1B3C VA: 0x46C1B3C
	public uint get_ExpValue() { }

	// RVA: 0x46C1BAC Offset: 0x46C1BAC VA: 0x46C1BAC
	public string get_GetBpEventName() { }

	// RVA: 0x46C1C5C Offset: 0x46C1C5C VA: 0x46C1C5C
	public uint get_GetPPInterval() { }

	// RVA: 0x46C1CD4 Offset: 0x46C1CD4 VA: 0x46C1CD4
	public uint get_CurBPEventID() { }

	// RVA: 0x46C1D2C Offset: 0x46C1D2C VA: 0x46C1D2C
	public Dictionary<uint, uint> get_BPDailyProcessInfoDict() { }

	// RVA: 0x46C1D84 Offset: 0x46C1D84 VA: 0x46C1D84
	public List<BooyahPassRewardItemData> get_MainRewardItemList() { }

	// RVA: 0x46C1DDC Offset: 0x46C1DDC VA: 0x46C1DDC
	public List<EPDailyProcessRewardDesc> get_BPDailyProcessDescList() { }

	// RVA: 0x46C1E34 Offset: 0x46C1E34 VA: 0x46C1E34
	public List<BooyahPassBaseItemData> get_PreviewRewardItemList() { }

	// RVA: 0x46C14D4 Offset: 0x46C14D4 VA: 0x46C14D4
	public uint get_BPDailyProcessNumFininshed() { }

	// RVA: 0x46C1E8C Offset: 0x46C1E8C VA: 0x46C1E8C
	public void set_BPDailyProcessNumFininshed(uint value) { }

	// RVA: 0x46C1EFC Offset: 0x46C1EFC VA: 0x46C1EFC
	public uint get_BPGainedShareExp() { }

	// RVA: 0x46C1F74 Offset: 0x46C1F74 VA: 0x46C1F74
	public uint get_BPExpSendCnt() { }

	// RVA: 0x46C1FE4 Offset: 0x46C1FE4 VA: 0x46C1FE4
	public uint get_BPExpClaimCnt() { }

	// RVA: 0x46C2054 Offset: 0x46C2054 VA: 0x46C2054
	public long get_BPStartTime() { }

	// RVA: 0x46C20D4 Offset: 0x46C20D4 VA: 0x46C20D4
	public Dictionary<uint, List<EPChallengeInfo>> get_ChallengeInfoDic() { }

	// RVA: 0x46C212C Offset: 0x46C212C VA: 0x46C212C
	public ulong get_EndTime() { }

	// RVA: 0x46C21AC Offset: 0x46C21AC VA: 0x46C21AC
	public ulong get_BPDailyResetTime() { }

	// RVA: 0x46C2224 Offset: 0x46C2224 VA: 0x46C2224
	public EPProcess_Status get_DailyProcessStatus() { }

	// RVA: 0x46C227C Offset: 0x46C227C VA: 0x46C227C
	public void set_DailyProcessStatus(EPProcess_Status value) { }

	// RVA: 0x46C22E4 Offset: 0x46C22E4 VA: 0x46C22E4
	public bool get_NeedGetBpInfoFromBpChallenge() { }

	// RVA: 0x46C2344 Offset: 0x46C2344 VA: 0x46C2344
	public void set_NeedGetBpInfoFromBpChallenge(bool value) { }

	// RVA: 0x46C23A4 Offset: 0x46C23A4 VA: 0x46C23A4
	public List<MatchResultTaskInfo> get_CurFinishChallengeInfoList() { }

	// RVA: 0x46C23FC Offset: 0x46C23FC VA: 0x46C23FC
	public void set_CurFinishChallengeInfoList(List<MatchResultTaskInfo> value) { }

	// RVA: 0x46C246C Offset: 0x46C246C VA: 0x46C246C
	public List<MatchResultTaskInfo> get_CurGoingChallengeInfoList() { }

	// RVA: 0x46C24C4 Offset: 0x46C24C4 VA: 0x46C24C4
	public void set_CurGoingChallengeInfoList(List<MatchResultTaskInfo> value) { }

	// RVA: 0x46C2534 Offset: 0x46C2534 VA: 0x46C2534
	public Dictionary<uint, ChallengeStatus> get_ChallengeStatus() { }

	// RVA: 0x46C258C Offset: 0x46C258C VA: 0x46C258C
	public string get_BpIconSpriteName() { }

	// RVA: 0x46C2634 Offset: 0x46C2634 VA: 0x46C2634
	public uint get_InteractExp() { }

	// RVA: 0x46C26AC Offset: 0x46C26AC VA: 0x46C26AC
	public bool get_IsCompatibleCheckFailed() { }

	// RVA: 0x46C2900 Offset: 0x46C2900 VA: 0x46C2900
	public uint get_CachedClanActivenessDelta() { }

	// RVA: 0x46C2960 Offset: 0x46C2960 VA: 0x46C2960
	public void set_CachedClanActivenessDelta(uint value) { }

	// RVA: 0x46C29C0 Offset: 0x46C29C0 VA: 0x46C29C0
	public string get_LastSeasonBpThemeCdn() { }

	// RVA: 0x46C2A18 Offset: 0x46C2A18 VA: 0x46C2A18
	public EPClaimBadgeFrom get_ClaimBPTaskAwardFrom() { }

	// RVA: 0x46C2A70 Offset: 0x46C2A70 VA: 0x46C2A70
	public void set_ClaimBPTaskAwardFrom(EPClaimBadgeFrom value) { }

	// RVA: 0x46C2AD0 Offset: 0x46C2AD0 VA: 0x46C2AD0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46C2B30 Offset: 0x46C2B30 VA: 0x46C2B30 Slot: 4
	public override void Init() { }

	// RVA: 0x46C2B94 Offset: 0x46C2B94 VA: 0x46C2B94 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x46C2C04 Offset: 0x46C2C04 VA: 0x46C2C04
	public void InitAfterLogin() { }

	// RVA: 0x46C2CB8 Offset: 0x46C2CB8 VA: 0x46C2CB8 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x46C2D1C Offset: 0x46C2D1C VA: 0x46C2D1C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x46C3360 Offset: 0x46C3360 VA: 0x46C3360
	public void RequestGetBPAllDesc(bool force = false, uint httpOption = 0, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x46C36C0 Offset: 0x46C36C0 VA: 0x46C36C0
	public void RequesetGetBPMainInfo(bool force = false, uint httpOption = 0, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x46C3994 Offset: 0x46C3994 VA: 0x46C3994
	public void RequestSubscriptionBonusStatus(bool sendImmediately = false) { }

	// RVA: 0x46C3B8C Offset: 0x46C3B8C VA: 0x46C3B8C
	public void RequestPurchaseBP(bool isPremiumPlus) { }

	// RVA: 0x46C3F94 Offset: 0x46C3F94 VA: 0x46C3F94
	public uint GetBPUnlockGemPrice(bool isPremiumPlus) { }

	// RVA: 0x46C4660 Offset: 0x46C4660 VA: 0x46C4660
	public uint GetItemListBpExp(List<BaseItemInfo> itemInfoList) { }

	// RVA: 0x46C4BAC Offset: 0x46C4BAC VA: 0x46C4BAC
	public bool CheckIsDoubleExpDay() { }

	// RVA: 0x46C4B40 Offset: 0x46C4B40 VA: 0x46C4B40
	public bool CheckItemIsBpExp(uint itemId) { }

	// RVA: 0x46C4CEC Offset: 0x46C4CEC VA: 0x46C4CEC
	public List<BooyahPassBaseItemData> DeepCopy(List<BooyahPassBaseItemData> itemList) { }

	// RVA: 0x46C4F7C Offset: 0x46C4F7C VA: 0x46C4F7C
	public void OnPaymentDelegateProductPurchased(bool isDuoVersion, bool isSubscription, string productIdentifier, PayUtility.PaymentDelegate.ProductPurchasedResult result) { }

	// RVA: 0x46C5060 Offset: 0x46C5060 VA: 0x46C5060
	public void OnPaymentDelegateProductsUpdated(string reason, bool result, string[] productIdentifiers) { }

	// RVA: 0x46C5250 Offset: 0x46C5250 VA: 0x46C5250
	public void OnSubscriptionConfirmed(string subscriptionProductIdentifier) { }

	// RVA: 0x46C56C0 Offset: 0x46C56C0 VA: 0x46C56C0
	public void RequestGetInfoByAccountIDs() { }

	// RVA: 0x46C5A24 Offset: 0x46C5A24 VA: 0x46C5A24
	public void RequestGetBPExpShareList() { }

	// RVA: 0x46C5C08 Offset: 0x46C5C08 VA: 0x46C5C08
	public void RequestPurchaseLevelExp(uint levelCount) { }

	// RVA: 0x46C5FD0 Offset: 0x46C5FD0 VA: 0x46C5FD0
	public void RequestPurchaseLevelPackage() { }

	// RVA: 0x46C6484 Offset: 0x46C6484 VA: 0x46C6484
	private void OnRequestPurchaseExpFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x46C6668 Offset: 0x46C6668 VA: 0x46C6668
	private void OnRequestPurchaseExpBundleFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x46C5EDC Offset: 0x46C5EDC VA: 0x46C5EDC
	private void SplitGemCost(uint gemCost, out uint primeGems, out uint gems) { }

	// RVA: 0x46C68A4 Offset: 0x46C68A4 VA: 0x46C68A4
	public void RequestClaimDailyProcessRewardByNodeID(uint nodeID, uint http_option, bool claimChallengeReward = false, ChallengeRewardParam challengeRewardParam) { }

	// RVA: 0x46C6AFC Offset: 0x46C6AFC VA: 0x46C6AFC
	public void RequestRefreshWeeklyChallenge(uint week, uint challengeID, int curChallengeIDIndex) { }

	// RVA: 0x46C6D48 Offset: 0x46C6D48 VA: 0x46C6D48
	public void RequestClaimBigRewardInChallenge(uint grade, BooyahPassBaseItemType type, bool isCircleReward) { }

	// RVA: 0x46C6EF0 Offset: 0x46C6EF0 VA: 0x46C6EF0
	public void RequestClaimReward(List<unlock> claimList, bool isCircleReward = false) { }

	// RVA: 0x46C71BC Offset: 0x46C71BC VA: 0x46C71BC
	public void RequestClaimShareExp(ulong[] ids, bool isclaimAll = false) { }

	// RVA: 0x46C7A4C Offset: 0x46C7A4C VA: 0x46C7A4C
	public void RequestClaimChallengeReward(List<uint> challengeIDs, ChallengeType challengeType, uint challengeGroup, AutoOpenIntegrationData nodeIntegrationData) { }

	// RVA: 0x46C7CEC Offset: 0x46C7CEC VA: 0x46C7CEC
	public void RequestSendShareExp(ulong[] idList, out bool sendSuccess, bool isAutoSend = false, bool isAllClaim = false, bool isAllSend = false) { }

	// RVA: 0x46C140C Offset: 0x46C140C VA: 0x46C140C
	public uint GetDailyProcessDescStatusByNodeID(uint nodeID) { }

	// RVA: 0x46C8A20 Offset: 0x46C8A20 VA: 0x46C8A20
	public void RequestClaimChallengeRewardInMatchResult(List<uint> challengeIDs) { }

	// RVA: 0x46C8C90 Offset: 0x46C8C90 VA: 0x46C8C90
	public void GetBpMatchItemByItemList(List<BooyahPassBaseItemData> baseItemList, out BooyahPassBaseItemData fpBaseItem, out BooyahPassBaseItemData PPBaseItem) { }

	// RVA: 0x46C8EEC Offset: 0x46C8EEC VA: 0x46C8EEC
	public void UpdateExpInfo(BPAccountExpChangeNtf info) { }

	// RVA: 0x46C9438 Offset: 0x46C9438 VA: 0x46C9438
	public void OnReceivePremiumPassNtf(BPReceivePremiumPassNtf info) { }

	// RVA: 0x46C98FC Offset: 0x46C98FC VA: 0x46C98FC
	public void OnReceiveUnlockSuccessNtf(BPUnlockSuccessNtf info) { }

	// RVA: 0x46CA1D8 Offset: 0x46CA1D8 VA: 0x46CA1D8
	public void OnReceiveDailyChallengeNtf(EPDailyChallengeNtf infos) { }

	// RVA: 0x46CA4CC Offset: 0x46CA4CC VA: 0x46CA4CC
	private static BooyahPassStatusType ConvertUnlockStatusToCurrentStatus(BooyahPass.BPUnlockStatus unlockStatus) { }

	// RVA: 0x46CA5E8 Offset: 0x46CA5E8 VA: 0x46CA5E8
	private bool IsPriceConfigReady() { }

	// RVA: 0x46CA660 Offset: 0x46CA660 VA: 0x46CA660
	private bool IsSubscribeConfigReady() { }

	// RVA: 0x46CA6D8 Offset: 0x46CA6D8 VA: 0x46CA6D8
	private bool IsSubscribeStatusReady() { }

	// RVA: 0x46CA738 Offset: 0x46CA738 VA: 0x46CA738
	private bool IsFreePassInternal() { }

	// RVA: 0x46CA7F8 Offset: 0x46CA7F8 VA: 0x46CA7F8
	private bool IsSubscriptionAvailableInternal() { }

	// RVA: 0x46CA980 Offset: 0x46CA980 VA: 0x46CA980
	private bool IsFirstSubscribeBonusAvailableInternal() { }

	// RVA: 0x46C3F24 Offset: 0x46C3F24 VA: 0x46C3F24
	private BooyahPassStatusType GetCurrentPassStatusInternal() { }

	// RVA: 0x46CAA54 Offset: 0x46CAA54 VA: 0x46CAA54
	public uint GetCycleRewardStartGrade() { }

	// RVA: 0x46CAADC Offset: 0x46CAADC VA: 0x46CAADC
	private uint GetCycleRewardIntervalGrade() { }

	// RVA: 0x46CAB54 Offset: 0x46CAB54 VA: 0x46CAB54
	private List<BooyahPassRewardItemData> GetRewardItemListWithGradeRangeInternal(uint fromGrade, uint toGrade) { }

	// RVA: 0x46CB018 Offset: 0x46CB018 VA: 0x46CB018
	private List<BooyahPassBaseItemData> GetAllBaseItemListWithGradeRangeInternal(uint fromGrade, uint toGrade, List<BooyahPassBaseItemData> result) { }

	// RVA: 0x46CB44C Offset: 0x46CB44C VA: 0x46CB44C
	private List<BooyahPassBaseItemData> GetBigRewardListSortByStatusGradeInternal(bool isSortByGrade) { }

	// RVA: 0x46CB738 Offset: 0x46CB738 VA: 0x46CB738
	private uint GetSubscribeBonusGemsCountInternal() { }

	// RVA: 0x46CB7F4 Offset: 0x46CB7F4 VA: 0x46CB7F4
	private PayItemData GetPremiumSubscriptionProductFromSDKInternal() { }

	// RVA: 0x46CB904 Offset: 0x46CB904 VA: 0x46CB904
	private PayItemData GetPremiumPlusSubscriptionProductFromSDKInternal() { }

	// RVA: 0x46CBA14 Offset: 0x46CBA14 VA: 0x46CBA14
	private void RefreshRewardItemStatus(List<unlock> unlockDataList, bool hasCyleGood, ExchangeChangeData exchangeChangeData) { }

	// RVA: 0x46CBD5C Offset: 0x46CBD5C VA: 0x46CBD5C
	private void ShowPurchasePPTipsWnd() { }

	// RVA: 0x46CBE14 Offset: 0x46CBE14 VA: 0x46CBE14
	private void ProcessBpDailyProcess() { }

	// RVA: 0x46CC0B0 Offset: 0x46CC0B0 VA: 0x46CC0B0
	private void ProcessBpChallengeStatus() { }

	// RVA: 0x46CC1B4 Offset: 0x46CC1B4 VA: 0x46CC1B4
	private List<EPDailyChallengeData> GetDailyChallengeDataByDateOfWeek(uint date) { }

	// RVA: 0x46CC418 Offset: 0x46CC418 VA: 0x46CC418
	private void ProcessDailyChallengeInfoDic() { }

	// RVA: 0x46CCB14 Offset: 0x46CCB14 VA: 0x46CCB14
	private void ProcessWeeklyChallengeIndoDic() { }

	// RVA: 0x46CCBB4 Offset: 0x46CCBB4 VA: 0x46CCBB4
	private void InitFPLevelAndDay() { }

	// RVA: 0x46CCC84 Offset: 0x46CCC84 VA: 0x46CCC84
	private void InitRewardItemList() { }

	// RVA: 0x46C90B8 Offset: 0x46C90B8 VA: 0x46C90B8
	private void UpdateCycleRewardData() { }

	// RVA: 0x46CE808 Offset: 0x46CE808 VA: 0x46CE808
	private void UpdateDuoVersionSendStatus(bool send) { }

	// RVA: 0x46CE92C Offset: 0x46CE92C VA: 0x46CE92C
	private void UpdatePlayerPurchasedPassCount() { }

	// RVA: 0x46CEA08 Offset: 0x46CEA08 VA: 0x46CEA08
	private void UpdatePlayerUnlockStatus(BooyahPass.BPUnlockStatus unlockStatus) { }

	// RVA: 0x46C96F8 Offset: 0x46C96F8 VA: 0x46C96F8
	private void UpdatePlayerCurrentPassStatus(BooyahPassStatusType currentStatus) { }

	// RVA: 0x46CEC0C Offset: 0x46CEC0C VA: 0x46CEC0C
	public void SetRoyalTipsPrefs(bool isExipred) { }

	// RVA: 0x46CEE40 Offset: 0x46CEE40 VA: 0x46CEE40
	public void SetRewardTipsPlayerPrefsToday() { }

	// RVA: 0x46CEFEC Offset: 0x46CEFEC VA: 0x46CEFEC
	public void SetBpMainGuideAllDone() { }

	// RVA: 0x46CF150 Offset: 0x46CF150 VA: 0x46CF150
	public void SetBpPayGuideAllDone() { }

	// RVA: 0x46CF24C Offset: 0x46CF24C VA: 0x46CF24C
	public bool CheckHasDoneBpMainFirstGuide() { }

	// RVA: 0x46CF300 Offset: 0x46CF300 VA: 0x46CF300
	public bool CheckHasDoneBpPayFirstGuide() { }

	// RVA: 0x46CF398 Offset: 0x46CF398 VA: 0x46CF398
	public bool CheckIsInTaskGuide() { }

	// RVA: 0x46CF454 Offset: 0x46CF454 VA: 0x46CF454
	public bool CheckShowRewardTipsToday() { }

	// RVA: 0x46CF668 Offset: 0x46CF668 VA: 0x46CF668
	public bool CheckShowRoyalUnlockTips() { }

	// RVA: 0x46CF828 Offset: 0x46CF828 VA: 0x46CF828
	public bool CheckShowRoyalExipredTips() { }

	// RVA: 0x46CF9E8 Offset: 0x46CF9E8 VA: 0x46CF9E8
	public bool PrepareBigRewardListForPremium() { }

	// RVA: 0x46CFEC4 Offset: 0x46CFEC4 VA: 0x46CFEC4
	private void PreparePremiumListOldVersion(List<BooyahPassBaseItemData> itemDataList, uint[] levels) { }

	// RVA: 0x46D02F4 Offset: 0x46D02F4 VA: 0x46D02F4
	private void PreparePremiumListNewVersion(List<BooyahPassBaseItemData> itemDataList, uint[] levels) { }

	// RVA: 0x46D0630 Offset: 0x46D0630 VA: 0x46D0630
	private void SetBPDailyProcessDescList() { }

	// RVA: 0x46C31C0 Offset: 0x46C31C0 VA: 0x46C31C0
	private void SetShowDuoShareInProcedureFlag(bool needeuid) { }

	// RVA: 0x46C3220 Offset: 0x46C3220 VA: 0x46C3220
	private void SetShowUnlockPopupInProcedureFlag(bool show, bool isPremiumPlus) { }

	// RVA: 0x46D0A28 Offset: 0x46D0A28 VA: 0x46D0A28
	private void UpdatePaymentDelegateProductsInDemand() { }

	// RVA: 0x46C9BD4 Offset: 0x46C9BD4 VA: 0x46C9BD4
	private void OnBooyahPassUnlockedByDuoVersion(BooyahPass.BPUnlockStatus unlockStatus) { }

	// RVA: 0x46D0D5C Offset: 0x46D0D5C VA: 0x46D0D5C
	private void ShowFirstSubscriptionBonusRewardWnd() { }

	// RVA: 0x46C9E74 Offset: 0x46C9E74 VA: 0x46C9E74
	private void OnBooyahPassSubscriptionTransactionFinished() { }

	// RVA: 0x46CA054 Offset: 0x46CA054 VA: 0x46CA054
	private void OnBooyahPassUnlockedByBpCard(BooyahPass.BPUnlockStatus unlockStatus) { }

	// RVA: 0x46C3298 Offset: 0x46C3298 VA: 0x46C3298
	private void ClearNetworkTextureUrls() { }

	// RVA: 0x46C92F0 Offset: 0x46C92F0 VA: 0x46C92F0
	private bool IsGradeUpdateWithExpBeforeAndAfter(uint expBefore, uint expAfter) { }

	// RVA: 0x46D0F9C Offset: 0x46D0F9C VA: 0x46D0F9C
	private void LogBPMainInfoMessage() { }

	// RVA: 0x46D115C Offset: 0x46D115C VA: 0x46D115C
	public uint GetNextMinDiscount() { }

	// RVA: 0x46D1384 Offset: 0x46D1384 VA: 0x46D1384
	public uint GetMinDiscount() { }

	// RVA: 0x46D122C Offset: 0x46D122C VA: 0x46D122C
	public float GetNextPremiumDiscount() { }

	// RVA: 0x46D12D8 Offset: 0x46D12D8 VA: 0x46D12D8
	public float GetNextPremiumPlusDiscount() { }

	// RVA: 0x46D1454 Offset: 0x46D1454 VA: 0x46D1454
	public float GetPremiumDiscount() { }

	// RVA: 0x46D1500 Offset: 0x46D1500 VA: 0x46D1500
	public float GetPremiumPlusDiscount() { }

	[IDTag(1)]
	// RVA: 0x46D15AC Offset: 0x46D15AC VA: 0x46D15AC
	public bool CheckPrivilegeType(BooyahPassRewardType type) { }

	[IDTag(2)]
	// RVA: 0x46D1614 Offset: 0x46D1614 VA: 0x46D1614
	public bool CheckPrivilegeType(ESpecialItemWithoutDataType type) { }

	[IDTag(0)]
	// RVA: 0x46D168C Offset: 0x46D168C VA: 0x46D168C
	public bool CheckPrivilegeType(BooyahPassBaseItemType type) { }

	// RVA: 0x46CE224 Offset: 0x46CE224 VA: 0x46CE224
	public bool CheckHasRePurchasePrivilege() { }

	// RVA: 0x46CE1AC Offset: 0x46CE1AC VA: 0x46CE1AC
	public uint GetDiscountLevel() { }

	// RVA: 0x46D16F0 Offset: 0x46D16F0 VA: 0x46D16F0
	public bool CheckHasDiscountLevel() { }

	// RVA: 0x46D1870 Offset: 0x46D1870 VA: 0x46D1870
	public bool CheckPrivilegeCanInit(EPrivilegeIndex index) { }

	// RVA: 0x46D1770 Offset: 0x46D1770 VA: 0x46D1770
	public bool CheckHasNextRepuchseValue() { }

	// RVA: 0x46D17F0 Offset: 0x46D17F0 VA: 0x46D17F0
	public bool CheckHasNextBundleRepurchaseValue() { }

	// RVA: 0x46C4250 Offset: 0x46C4250 VA: 0x46C4250
	public bool CheckHasRepuchseValue() { }

	// RVA: 0x46C42D0 Offset: 0x46C42D0 VA: 0x46C42D0
	public bool CheckHasBundleRepurchaseValue() { }

	// RVA: 0x46D18DC Offset: 0x46D18DC VA: 0x46D18DC
	public bool CheckCanRefreshChallenge() { }

	// RVA: 0x46C4AC8 Offset: 0x46C4AC8 VA: 0x46C4AC8
	public uint GetTaskExtraExp() { }

	// RVA: 0x46D1970 Offset: 0x46D1970 VA: 0x46D1970
	public uint GetPurchaseExtraExp() { }

	// RVA: 0x46D19F8 Offset: 0x46D19F8 VA: 0x46D19F8
	public uint GetTotalRefreshChallengeCnt() { }

	// RVA: 0x46D1A78 Offset: 0x46D1A78 VA: 0x46D1A78
	public uint GetOwnRefreshChallengeCnt() { }

	// RVA: 0x46D1AF0 Offset: 0x46D1AF0 VA: 0x46D1AF0
	public EPChallengeInfo GetChallengeInfoByWeekQuest(EPWeeklyQuestInfo weekInfo) { }

	// RVA: 0x46C4958 Offset: 0x46C4958 VA: 0x46C4958
	public bool ShowBpBackFlowPrivilege() { }

	// RVA: 0x46D1BFC Offset: 0x46D1BFC VA: 0x46D1BFC
	public bool CheckPurchaseHasExtraExp() { }

	// RVA: 0x46C4A48 Offset: 0x46C4A48 VA: 0x46C4A48
	public bool CheckTaskHasExtraExp() { }

	// RVA: 0x46D1C7C Offset: 0x46D1C7C VA: 0x46D1C7C
	public bool CheckShowPurchasePPTipsWnd() { }

	// RVA: 0x46D24B8 Offset: 0x46D24B8 VA: 0x46D24B8
	public void GetUnlockPPCanGetItemList(uint unlockGrade, List<BooyahPassBaseItemData> unlcokCanGetItemInfoList) { }

	// RVA: 0x46D273C Offset: 0x46D273C VA: 0x46D273C
	public void GetNowAndFutureRewardList(ref List<BaseItemInfo> imediateBaseItemInfoList, ref List<BaseItemInfo> futureBaseItemInfoList, uint grade) { }

	// RVA: 0x46D2AF4 Offset: 0x46D2AF4 VA: 0x46D2AF4
	private int CompareBaseItemData(BooyahPassBaseItemData x, BooyahPassBaseItemData y) { }

	// RVA: 0x46D2CD8 Offset: 0x46D2CD8 VA: 0x46D2CD8
	public void GetPurchaseTIPSPPRewardList(List<BaseItemInfo> imediateBaseItemInfoList, List<BaseItemInfo> futureBaseItemInfoList, uint itemCount, uint grade) { }

	// RVA: 0x46D32FC Offset: 0x46D32FC VA: 0x46D32FC
	public EEPTaskTab GetEPChallengeDefaultTab(ref bool needShowGuide) { }

	// RVA: 0x46D3574 Offset: 0x46D3574 VA: 0x46D3574
	public void RefreshFriendListInfo() { }

	// RVA: 0x46C35E8 Offset: 0x46C35E8 VA: 0x46C35E8
	private bool NeedGetNewDesc() { }

	// RVA: 0x46D37E0 Offset: 0x46D37E0 VA: 0x46D37E0
	public bool SetBpInfoFromBpChallenge() { }

	// RVA: 0x46D350C Offset: 0x46D350C VA: 0x46D350C
	public bool IsBPInfoReady() { }

	// RVA: 0x46D38E0 Offset: 0x46D38E0 VA: 0x46D38E0
	public BooyahPassRewardItemData GetCycleRewardItemData() { }

	// RVA: 0x46CE7B0 Offset: 0x46CE7B0 VA: 0x46CE7B0
	public bool IsFreePass() { }

	// RVA: 0x46D3938 Offset: 0x46D3938 VA: 0x46D3938
	public bool IsPremiumPassReceived() { }

	// RVA: 0x46D39A0 Offset: 0x46D39A0 VA: 0x46D39A0
	public BPEventExpression GetGoposInfo() { }

	// RVA: 0x46D3A10 Offset: 0x46D3A10 VA: 0x46D3A10
	public string GetArticleExperience() { }

	// RVA: 0x46D3B24 Offset: 0x46D3B24 VA: 0x46D3B24
	public float GetExperiencePercentByValue(uint value) { }

	// RVA: 0x46D3BA8 Offset: 0x46D3BA8 VA: 0x46D3BA8
	public void InitBpLobbyIcon() { }

	// RVA: 0x46D3D20 Offset: 0x46D3D20 VA: 0x46D3D20
	public void SetCdnDownload(int type) { }

	// RVA: 0x46D3E6C Offset: 0x46D3E6C VA: 0x46D3E6C
	public bool GetCdnHasDownloadByType(int type) { }

	// RVA: 0x46D3F38 Offset: 0x46D3F38 VA: 0x46D3F38
	public bool CheckDescIsInit() { }

	// RVA: 0x46D3FA0 Offset: 0x46D3FA0 VA: 0x46D3FA0
	public bool CanRefreshView() { }

	// RVA: 0x46D4018 Offset: 0x46D4018 VA: 0x46D4018
	public bool CanShowLobbyRedPoint() { }

	// RVA: 0x46D4278 Offset: 0x46D4278 VA: 0x46D4278
	public bool CanShowLobbyV2GiftIcon() { }

	// RVA: 0x46D4310 Offset: 0x46D4310 VA: 0x46D4310
	public bool CheckNeedShowV2BooyahPassBubble() { }

	// RVA: 0x46D44D4 Offset: 0x46D44D4 VA: 0x46D44D4
	public bool CanShowLobbyGiftBubble() { }

	// RVA: 0x46D47FC Offset: 0x46D47FC VA: 0x46D47FC
	public void SetLobbyIconState() { }

	// RVA: 0x46D4858 Offset: 0x46D4858 VA: 0x46D4858
	public bool IsBpOpen() { }

	// RVA: 0x46D4900 Offset: 0x46D4900 VA: 0x46D4900
	public bool CanShowSendPPBtn() { }

	// RVA: 0x46D497C Offset: 0x46D497C VA: 0x46D497C
	public uint GetCycleRewardGrade() { }

	// RVA: 0x46D4A14 Offset: 0x46D4A14 VA: 0x46D4A14
	public bool IsSubscriptionEntranceShown() { }

	// RVA: 0x46D4B08 Offset: 0x46D4B08 VA: 0x46D4B08
	public bool IsPremiumSubscribed() { }

	// RVA: 0x46D4C78 Offset: 0x46D4C78 VA: 0x46D4C78
	public bool IsPremiumPlusSubscribed() { }

	// RVA: 0x46D4DE8 Offset: 0x46D4DE8 VA: 0x46D4DE8
	public bool IsNextPassPreorder() { }

	// RVA: 0x46D4A88 Offset: 0x46D4A88 VA: 0x46D4A88
	public bool IsAnyPassSubscribedOrPreorder() { }

	// RVA: 0x46D4F44 Offset: 0x46D4F44 VA: 0x46D4F44
	public void RefreshShareExpDataListAfterClaimExp(ulong accountID) { }

	// RVA: 0x46D504C Offset: 0x46D504C VA: 0x46D504C
	public void RefreshShareExpDataListAfterSendExp(ulong accountID) { }

	// RVA: 0x46D5154 Offset: 0x46D5154 VA: 0x46D5154
	public void RefreshAllShareDataStatus() { }

	// RVA: 0x46D532C Offset: 0x46D532C VA: 0x46D532C
	public BooyahPassStatusType GetCurrentPassStatus() { }

	// RVA: 0x46D0F2C Offset: 0x46D0F2C VA: 0x46D0F2C
	public uint GetBooyahPassGradeByExp(uint exp) { }

	// RVA: 0x46D53BC Offset: 0x46D53BC VA: 0x46D53BC
	public bool IsGradeUpdateWithExpIncre(uint expIncre) { }

	// RVA: 0x46D5580 Offset: 0x46D5580 VA: 0x46D5580
	public void ResetExpTcpFlag() { }

	// RVA: 0x46D55D8 Offset: 0x46D55D8 VA: 0x46D55D8
	public int GetNextBigRewardItemIndexByIndex(int curIndex) { }

	// RVA: 0x46D56E8 Offset: 0x46D56E8 VA: 0x46D56E8
	public int GetScrollToBigReewardIndex() { }

	// RVA: 0x46D591C Offset: 0x46D591C VA: 0x46D591C
	public bool GetScrollToIndexByItemID(uint itemID, out int scrolltoIndex, out uint baseItemIndex, out BooyahPassBaseItemData booyahPassBaseItemData) { }

	// RVA: 0x46D5B18 Offset: 0x46D5B18 VA: 0x46D5B18
	public bool GetScrollToIndexByLevelandID(uint level, uint itemID, out int scrolltoIndex, out uint baseItemIndex) { }

	// RVA: 0x46D5EEC Offset: 0x46D5EEC VA: 0x46D5EEC
	public int GetScrollToItemIndex() { }

	// RVA: 0x46D61F0 Offset: 0x46D61F0 VA: 0x46D61F0
	public uint GetPurchasedPassCount() { }

	// RVA: 0x46C459C Offset: 0x46C459C VA: 0x46C459C
	public uint GetPremiumRepuchasePrice() { }

	// RVA: 0x46D6260 Offset: 0x46D6260 VA: 0x46D6260
	public uint GetPremiumOriginalPrice() { }

	// RVA: 0x46C44D8 Offset: 0x46C44D8 VA: 0x46C44D8
	public uint GetPremiumDiscountPrice() { }

	// RVA: 0x46C4414 Offset: 0x46C4414 VA: 0x46C4414
	public uint GetPremiumPlusRepurchasePrice() { }

	// RVA: 0x46D6324 Offset: 0x46D6324 VA: 0x46D6324
	public uint GetPremiumPlusOriginalPrice() { }

	// RVA: 0x46D63E8 Offset: 0x46D63E8 VA: 0x46D63E8
	public GoPos GetRoyalGoPosData() { }

	// RVA: 0x46D64F0 Offset: 0x46D64F0 VA: 0x46D64F0
	public uint GetMaxDiscountValue() { }

	// RVA: 0x46C4350 Offset: 0x46C4350 VA: 0x46C4350
	public uint GetPremiumPlusDiscountPrice() { }

	// RVA: 0x46D6658 Offset: 0x46D6658 VA: 0x46D6658
	public uint GetPremiumPlusBonusLevel() { }

	// RVA: 0x46D672C Offset: 0x46D672C VA: 0x46D672C
	public uint GetLevelExpOriginalPrice() { }

	// RVA: 0x46C5E20 Offset: 0x46C5E20 VA: 0x46C5E20
	public uint GetLevelExpDiscountPrice() { }

	// RVA: 0x46D67E8 Offset: 0x46D67E8 VA: 0x46D67E8
	public uint GetLevelPackageLevel() { }

	// RVA: 0x46D68A4 Offset: 0x46D68A4 VA: 0x46D68A4
	public uint GetLevelPackageOriginalPrice() { }

	// RVA: 0x46C63C8 Offset: 0x46C63C8 VA: 0x46C63C8
	public uint GetLevelPackageDiscountPrice() { }

	// RVA: 0x46D6960 Offset: 0x46D6960 VA: 0x46D6960
	public uint GetLevelPackageLimit() { }

	// RVA: 0x46D6A1C Offset: 0x46D6A1C VA: 0x46D6A1C
	public uint GetLevelPackagePurchaseTimes() { }

	// RVA: 0x46C624C Offset: 0x46C624C VA: 0x46C624C
	public bool IsLevelPackageAvailable() { }

	// RVA: 0x46C6318 Offset: 0x46C6318 VA: 0x46C6318
	public bool IsLevelPackagePurchaseLimited() { }

	// RVA: 0x46D6A8C Offset: 0x46D6A8C VA: 0x46D6A8C
	public List<ChallengeDesc> GetWeeklyDatas() { }

	// RVA: 0x46D6AFC Offset: 0x46D6AFC VA: 0x46D6AFC
	public List<ChallengeDesc> GetBpWeeklyTaskPool() { }

	// RVA: 0x46D6B6C Offset: 0x46D6B6C VA: 0x46D6B6C
	public bool HasDescReady() { }

	// RVA: 0x46D6BE4 Offset: 0x46D6BE4 VA: 0x46D6BE4
	public BooyahPassRewardItemData GetRewardItemByGrade(uint grade) { }

	// RVA: 0x46D6DD0 Offset: 0x46D6DD0 VA: 0x46D6DD0
	public BooyahPassBaseItemData GetBaseItemByIndex(uint baseItemIndex) { }

	// RVA: 0x46D6F8C Offset: 0x46D6F8C VA: 0x46D6F8C
	public uint GetAllBaseItemCountByCurGrade(uint curGrade) { }

	// RVA: 0x46D72CC Offset: 0x46D72CC VA: 0x46D72CC
	public List<BooyahPassBaseItemData> GetAllBaseItemListWithGradeRangeOpt(uint fromGrade, uint toGrade, List<BooyahPassBaseItemData> result) { }

	// RVA: 0x46D7354 Offset: 0x46D7354 VA: 0x46D7354
	public List<BaseItemInfo> GetBigRewardListForPremium() { }

	// RVA: 0x46D73B4 Offset: 0x46D73B4 VA: 0x46D73B4
	public long GetBooyahPassEndTime() { }

	// RVA: 0x46C86C0 Offset: 0x46C86C0 VA: 0x46C86C0
	public List<BooyahPassShareExpData> GetShareExpOrderedList() { }

	// RVA: 0x46C78D0 Offset: 0x46C78D0 VA: 0x46C78D0
	public uint GetShareExpMaxNumByType(BooyahPassShareExpMaxNumType type) { }

	// RVA: 0x46D41B0 Offset: 0x46D41B0 VA: 0x46D41B0
	public bool CanCliamReward(BooyahPassBaseItemData itemData) { }

	// RVA: 0x46D746C Offset: 0x46D746C VA: 0x46D746C
	public bool CanShowClaimAllBtn() { }

	// RVA: 0x46D75E8 Offset: 0x46D75E8 VA: 0x46D75E8
	public uint GetCycleRewardNum(int grade) { }

	// RVA: 0x46D7690 Offset: 0x46D7690 VA: 0x46D7690
	public void ReadyClaimAllReward() { }

	// RVA: 0x46D79E8 Offset: 0x46D79E8 VA: 0x46D79E8
	public BooyahPassBaseItemData GetBpPreviewBigRewardInfo() { }

	// RVA: 0x46D7E24 Offset: 0x46D7E24 VA: 0x46D7E24
	public string GetBPIconCDNUrlAndEndTime(BooyahPassIconCDNType type, out uint urlEndTime) { }

	// RVA: 0x46D7FCC Offset: 0x46D7FCC VA: 0x46D7FCC
	public string GetNetworkTextureUrlWithSubType(BooyahPassAdSubType adSubType) { }

	// RVA: 0x46D8174 Offset: 0x46D8174 VA: 0x46D8174
	public uint GetNetworkTextureEndTimeWithSubType(BooyahPassAdSubType adSubType) { }

	// RVA: 0x46D82D4 Offset: 0x46D82D4 VA: 0x46D82D4
	public List<ulong> GetCanSendExpFriendList() { }

	// RVA: 0x46D85C4 Offset: 0x46D85C4 VA: 0x46D85C4
	public List<ulong> GetCanClaimFriendsList() { }

	// RVA: 0x46D88B4 Offset: 0x46D88B4 VA: 0x46D88B4
	public bool BaseItemIsCircle(uint grade) { }

	// RVA: 0x46D893C Offset: 0x46D893C VA: 0x46D893C
	public void ClaimReward(List<unlock> unlcokList, bool circle) { }

	// RVA: 0x46D89B8 Offset: 0x46D89B8 VA: 0x46D89B8
	public bool HasExpCanClaimAndSend() { }

	// RVA: 0x46D8BA8 Offset: 0x46D8BA8 VA: 0x46D8BA8
	public bool HasExpCanClaim() { }

	// RVA: 0x46D8D58 Offset: 0x46D8D58 VA: 0x46D8D58
	public bool HasExpCanSend() { }

	// RVA: 0x46D8F08 Offset: 0x46D8F08 VA: 0x46D8F08
	public BooyahPassShareExpData GetExpShareById(ulong id) { }

	// RVA: 0x46D8FC4 Offset: 0x46D8FC4 VA: 0x46D8FC4
	public int GetFirstCanExpGuideIndex(BooyahPassShareExpStatus type, List<BooyahPassShareExpData> sortedPlayerList) { }

	// RVA: 0x46D91C4 Offset: 0x46D91C4 VA: 0x46D91C4
	public string BpIconBGSpriteName(uint BpGrade, bool isFP) { }

	// RVA: 0x46D9290 Offset: 0x46D9290 VA: 0x46D9290
	public bool IsBPIconShowMaxLevelVFX(uint bpGrade, uint maxlevel) { }

	// RVA: 0x46D9310 Offset: 0x46D9310 VA: 0x46D9310
	public void SetDuoShareInMainNaviShowedFinished() { }

	// RVA: 0x46D93A0 Offset: 0x46D93A0 VA: 0x46D93A0
	public void SetUnlockShareInMainFirstEnterFinished() { }

	// RVA: 0x46D9438 Offset: 0x46D9438 VA: 0x46D9438
	public void GetExpChangeProgressValue(uint expIncre, out int levelUpdateNum, out uint newExpValue, out uint oldExpValue) { }

	// RVA: 0x46D95E4 Offset: 0x46D95E4 VA: 0x46D95E4
	public void ProcessNetworkTextureUrls(uint curBpId) { }

	// RVA: 0x46D9A34 Offset: 0x46D9A34 VA: 0x46D9A34
	private bool CdnSortIdInvariant(uint subtype) { }

	// RVA: 0x46C4198 Offset: 0x46C4198 VA: 0x46C4198
	public bool CheckRepurchaseCost() { }

	// RVA: 0x46D9AA0 Offset: 0x46D9AA0 VA: 0x46D9AA0
	public bool NeedShowBPEmoteUnlcokVFX() { }

	// RVA: 0x46D9DA4 Offset: 0x46D9DA4 VA: 0x46D9DA4
	public bool HasRepurchaseDiscount() { }

	// RVA: 0x46D9F24 Offset: 0x46D9F24 VA: 0x46D9F24
	public void CheckAndShowClanActivenessTips() { }

	// RVA: 0x46DA16C Offset: 0x46DA16C VA: 0x46DA16C
	public static int BooyahPassRewardevelAndTypeAscend(BooyahPassRewardItemData itemA, BooyahPassRewardItemData itemB) { }

	// RVA: 0x46DA274 Offset: 0x46DA274 VA: 0x46DA274
	public int BooyahPassItemStatusLevelAscend(BooyahPassBaseItemData itemA, BooyahPassBaseItemData itemB) { }

	// RVA: 0x46DA39C Offset: 0x46DA39C VA: 0x46DA39C
	public static int BooyahPassItemLevelDescend(BooyahPassBaseItemData itemA, BooyahPassBaseItemData itemB) { }

	// RVA: 0x46DA40C Offset: 0x46DA40C VA: 0x46DA40C
	public static int BooyahPassItemSpecialTypeLevelDescend(BooyahPassBaseItemData itemA, BooyahPassBaseItemData itemB) { }

	// RVA: 0x46DA540 Offset: 0x46DA540 VA: 0x46DA540
	public static int BooyahPassItemLevelAndTypeAscend(BooyahPassBaseItemData itemA, BooyahPassBaseItemData itemB) { }

	// RVA: 0x46CE410 Offset: 0x46CE410 VA: 0x46CE410
	public void SortMainRewardItemList() { }

	// RVA: 0x46CE4F0 Offset: 0x46CE4F0 VA: 0x46CE4F0
	public void SortPurchaseTipsRewardItemList() { }

	// RVA: 0x46CE650 Offset: 0x46CE650 VA: 0x46CE650
	public void SortPreviewRewardItemList() { }

	[IDTag(0)]
	// RVA: 0x46C7874 Offset: 0x46C7874 VA: 0x46C7874
	public void DebugLogError(string errorMsg) { }

	// RVA: 0x46DA648 Offset: 0x46DA648 VA: 0x46DA648
	public void ClickLog(EventLogger.ClickType clickType, string logMsg) { }

	// RVA: 0x46C27A4 Offset: 0x46C27A4 VA: 0x46C27A4
	private bool CompatibleCheckBPDesc(CSGetBPAllDescsRes res) { }

	// RVA: 0x46DA7FC Offset: 0x46DA7FC VA: 0x46DA7FC
	private bool CompatibleCheckGoods(BPGoods goods) { }

	// RVA: 0x46DA940 Offset: 0x46DA940 VA: 0x46DA940
	private bool CompatibleCheckCycleGoods(BPCycleGoods cycleGoods) { }

	[IDTag(1)]
	// RVA: 0x46CCA38 Offset: 0x46CCA38 VA: 0x46CCA38
	public void DebugLogError(string errorMsg, bool isShowInFireBase = false) { }

	// RVA: 0x46C79F0 Offset: 0x46C79F0 VA: 0x46C79F0
	public void DebugLog(string msg) { }

	// RVA: 0x46DAA0C Offset: 0x46DAA0C VA: 0x46DAA0C
	public void .ctor() { }

	// RVA: 0x46DAF10 Offset: 0x46DAF10 VA: 0x46DAF10
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x46DB03C Offset: 0x46DB03C VA: 0x46DB03C
	private void <RequestGetBPAllDesc>b__186_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46DB1B0 Offset: 0x46DB1B0 VA: 0x46DB1B0
	private void <RequesetGetBPMainInfo>b__187_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46DB4B8 Offset: 0x46DB4B8 VA: 0x46DB4B8
	private void <RequestSubscriptionBonusStatus>b__188_0(HttpErrorCode errorCode, object result) { }

	[CompilerGenerated]
	// RVA: 0x46DB6E0 Offset: 0x46DB6E0 VA: 0x46DB6E0
	private void <RequestGetInfoByAccountIDs>b__198_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46DBCF8 Offset: 0x46DBCF8 VA: 0x46DBCF8
	private void <RequestGetBPExpShareList>b__199_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x46DC2EC Offset: 0x46DC2EC VA: 0x46DC2EC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x46DC2F4 Offset: 0x46DC2F4 VA: 0x46DC2F4
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x46DC2FC Offset: 0x46DC2FC VA: 0x46DC2FC
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x46DC304 Offset: 0x46DC304 VA: 0x46DC304
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25435
{

	// Fields
	public static readonly UIModelBooyahPass.<>c <>9; // 0x0
	public static Comparison<EPDailyProcessRewardDesc> <>9__262_0; // 0x8
	public static Comparison<BooyahPassBaseItemData> <>9__409_0; // 0x10
	public static Comparison<BooyahPassBaseItemData> <>9__410_0; // 0x18

	// Methods

	// RVA: 0x46DDC30 Offset: 0x46DDC30 VA: 0x46DDC30
	private static void .cctor() { }

	// RVA: 0x46DDC94 Offset: 0x46DDC94 VA: 0x46DDC94
	public void .ctor() { }

	// RVA: 0x46DDC9C Offset: 0x46DDC9C VA: 0x46DDC9C
	internal int <SetBPDailyProcessDescList>b__262_0(EPDailyProcessRewardDesc a, EPDailyProcessRewardDesc b) { }

	// RVA: 0x46DDCC8 Offset: 0x46DDCC8 VA: 0x46DDCC8
	internal int <SortPurchaseTipsRewardItemList>b__409_0(BooyahPassBaseItemData x, BooyahPassBaseItemData y) { }

	// RVA: 0x46DDE10 Offset: 0x46DDE10 VA: 0x46DDE10
	internal int <SortPreviewRewardItemList>b__410_0(BooyahPassBaseItemData x, BooyahPassBaseItemData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass189_0 // TypeDefIndex: 25436
{

	// Fields
	public UIModelBooyahPass <>4__this; // 0x10
	public bool isPremiumPlus; // 0x18

	// Methods

	// RVA: 0x46DDE3C Offset: 0x46DDE3C VA: 0x46DDE3C
	public void .ctor() { }

	// RVA: 0x46DDE44 Offset: 0x46DDE44 VA: 0x46DDE44
	internal void <RequestPurchaseBP>b__0(HttpErrorCode errorCode, object result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass198_0 // TypeDefIndex: 25437
{

	// Fields
	public AccountBPBriefInfo item; // 0x10

	// Methods

	// RVA: 0x46DE090 Offset: 0x46DE090 VA: 0x46DE090
	public void .ctor() { }

	// RVA: 0x46DE098 Offset: 0x46DE098 VA: 0x46DE098
	internal bool <RequestGetInfoByAccountIDs>b__1(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass205_0 // TypeDefIndex: 25438
{

	// Fields
	public UIModelBooyahPass <>4__this; // 0x10
	public uint nodeID; // 0x18
	public bool claimChallengeReward; // 0x1C
	public ChallengeRewardParam challengeRewardParam; // 0x20

	// Methods

	// RVA: 0x46DE0C8 Offset: 0x46DE0C8 VA: 0x46DE0C8
	public void .ctor() { }

	// RVA: 0x46DE0D0 Offset: 0x46DE0D0 VA: 0x46DE0D0
	internal void <RequestClaimDailyProcessRewardByNodeID>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass206_0 // TypeDefIndex: 25439
{

	// Fields
	public UIModelBooyahPass <>4__this; // 0x10
	public uint week; // 0x18
	public uint challengeID; // 0x1C
	public int curChallengeIDIndex; // 0x20

	// Methods

	// RVA: 0x46DE3CC Offset: 0x46DE3CC VA: 0x46DE3CC
	public void .ctor() { }

	// RVA: 0x46DE3D4 Offset: 0x46DE3D4 VA: 0x46DE3D4
	internal void <RequestRefreshWeeklyChallenge>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass208_0 // TypeDefIndex: 25440
{

	// Fields
	public UIModelBooyahPass <>4__this; // 0x10
	public List<unlock> claimList; // 0x18
	public bool isCircleReward; // 0x20

	// Methods

	// RVA: 0x46DE644 Offset: 0x46DE644 VA: 0x46DE644
	public void .ctor() { }

	// RVA: 0x46DE64C Offset: 0x46DE64C VA: 0x46DE64C
	internal void <RequestClaimReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass209_0 // TypeDefIndex: 25441
{

	// Fields
	public UIModelBooyahPass <>4__this; // 0x10
	public uint maxClaimNum; // 0x18
	public int friendCnt; // 0x1C
	public bool isclaimAll; // 0x20

	// Methods

	// RVA: 0x46DE8AC Offset: 0x46DE8AC VA: 0x46DE8AC
	public void .ctor() { }

	// RVA: 0x46DE8B4 Offset: 0x46DE8B4 VA: 0x46DE8B4
	internal void <RequestClaimShareExp>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass210_0 // TypeDefIndex: 25442
{

	// Fields
	public ChallengeType challengeType; // 0x10
	public AutoOpenIntegrationData nodeIntegrationData; // 0x18
	public UIModelBooyahPass <>4__this; // 0x20
	public List<uint> challengeIDs; // 0x28
	public uint challengeGroup; // 0x30

	// Methods

	// RVA: 0x46DF018 Offset: 0x46DF018 VA: 0x46DF018
	public void .ctor() { }

	// RVA: 0x46DF020 Offset: 0x46DF020 VA: 0x46DF020
	internal void <RequestClaimChallengeReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass211_0 // TypeDefIndex: 25443
{

	// Fields
	public bool isAutoSend; // 0x10
	public UIModelBooyahPass <>4__this; // 0x18
	public ulong[] idList; // 0x20
	public uint canSendNum; // 0x28
	public List<ulong> realSendIdList; // 0x30
	public uint needSendNum; // 0x38
	public bool isAllClaim; // 0x3C
	public bool isAllSend; // 0x3D

	// Methods

	// RVA: 0x46DF4F4 Offset: 0x46DF4F4 VA: 0x46DF4F4
	public void .ctor() { }

	// RVA: 0x46DF4FC Offset: 0x46DF4FC VA: 0x46DF4FC
	internal void <RequestSendShareExp>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass211_1 // TypeDefIndex: 25444
{

	// Fields
	public ulong item; // 0x10

	// Methods

	// RVA: 0x46E0324 Offset: 0x46E0324 VA: 0x46E0324
	public void .ctor() { }

	// RVA: 0x46E032C Offset: 0x46E032C VA: 0x46E032C
	internal bool <RequestSendShareExp>b__1(ulong x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass213_0 // TypeDefIndex: 25445
{

	// Fields
	public List<uint> challengeIDs; // 0x10
	public UIModelBooyahPass <>4__this; // 0x18

	// Methods

	// RVA: 0x46E033C Offset: 0x46E033C VA: 0x46E033C
	public void .ctor() { }

	// RVA: 0x46E0344 Offset: 0x46E0344 VA: 0x46E0344
	internal void <RequestClaimChallengeRewardInMatchResult>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_0 // TypeDefIndex: 25446
{

	// Fields
	public BooyahPassBaseItemData baseItem; // 0x10

	// Methods

	// RVA: 0x46E0B9C Offset: 0x46E0B9C VA: 0x46E0B9C
	public void .ctor() { }

	// RVA: 0x46E0BA4 Offset: 0x46E0BA4 VA: 0x46E0BA4
	internal bool <RefreshRewardItemStatus>b__0(unlock x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_0 // TypeDefIndex: 25447
{

	// Fields
	public BooyahPassBaseItemData fpItemData; // 0x10
	public BooyahPassBaseItemData ppItemData1; // 0x18

	// Methods

	// RVA: 0x46E0BF0 Offset: 0x46E0BF0 VA: 0x46E0BF0
	public void .ctor() { }

	// RVA: 0x46E0BF8 Offset: 0x46E0BF8 VA: 0x46E0BF8
	internal bool <InitRewardItemList>b__0(RewardStatus x) { }

	// RVA: 0x46E0C44 Offset: 0x46E0C44 VA: 0x46E0C44
	internal bool <InitRewardItemList>b__1(RewardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_1 // TypeDefIndex: 25448
{

	// Fields
	public BooyahPassBaseItemData ppItemData2; // 0x10

	// Methods

	// RVA: 0x46E0C90 Offset: 0x46E0C90 VA: 0x46E0C90
	public void .ctor() { }

	// RVA: 0x46E0C98 Offset: 0x46E0C98 VA: 0x46E0C98
	internal bool <InitRewardItemList>b__2(RewardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_2 // TypeDefIndex: 25449
{

	// Fields
	public BooyahPassBaseItemData ppItemData1; // 0x10

	// Methods

	// RVA: 0x46E0CE4 Offset: 0x46E0CE4 VA: 0x46E0CE4
	public void .ctor() { }

	// RVA: 0x46E0CEC Offset: 0x46E0CEC VA: 0x46E0CEC
	internal bool <InitRewardItemList>b__3(RewardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_3 // TypeDefIndex: 25450
{

	// Fields
	public BooyahPassBaseItemData ppItemData2; // 0x10

	// Methods

	// RVA: 0x46E0D38 Offset: 0x46E0D38 VA: 0x46E0D38
	public void .ctor() { }

	// RVA: 0x46E0D40 Offset: 0x46E0D40 VA: 0x46E0D40
	internal bool <InitRewardItemList>b__4(RewardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass367_0 // TypeDefIndex: 25451
{

	// Fields
	public uint grade; // 0x10

	// Methods

	// RVA: 0x46E0D8C Offset: 0x46E0D8C VA: 0x46E0D8C
	public void .ctor() { }

	// RVA: 0x46E0D94 Offset: 0x46E0D94 VA: 0x46E0D94
	internal bool <GetRewardItemByGrade>b__0(BooyahPassRewardItemData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass368_0 // TypeDefIndex: 25452
{

	// Fields
	public uint baseItemIndex; // 0x10
	public Predicate<BooyahPassBaseItemData> <>9__0; // 0x18

	// Methods

	// RVA: 0x46E0DB8 Offset: 0x46E0DB8 VA: 0x46E0DB8
	public void .ctor() { }

	// RVA: 0x46E0DC0 Offset: 0x46E0DC0 VA: 0x46E0DC0
	internal bool <GetBaseItemByIndex>b__0(BooyahPassBaseItemData x) { }
}
