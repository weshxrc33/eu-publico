// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelMemberShip : UIBaseModel // TypeDefIndex: 26644
{

	// Fields
	public const uint MEMBERSHIPREISSUECARDID = 281085003;
	public const uint MEMBERSHIPEPBADGEID = 279513163;
	public const uint REISSUESHOWDAY = 7;
	public const uint WEEKCARDDAY = 7;
	public const uint MONTHCARDDAY = 30;
	public const uint PropID_MemberShipCheckInSuccess = 4;
	public const uint PropID_MemberShipPurchaseSuccess = 8;
	public const uint PropID_MemberShipSubscriptionBonusUpdate = 32;
	public const uint PropID_MemberShipSubscriptionDone = 64;
	public const uint PropID_MemberShipModelStateChange = 128;
	public const uint PropID_MemberShipGetDesc = 256;
	public const uint PropID_MemberShipGetInfo = 512;
	public const uint PropID_MemberShipOnProductUpdate = 2048;
	public const uint PropID_MemberShipReissueGetInfo = 4096;
	private Predicate<AwardDesc> m_PredicateGem; // 0x20
	private bool m_HasRequestReissue; // 0x28
	private bool m_HasRequestLastDayReward; // 0x29
	[CompilerGenerated]
	private ClientMemberShipCardData <MiniWeekCardData>k__BackingField; // 0x30
	[CompilerGenerated]
	private ClientMemberShipCardData <MonthCardData>k__BackingField; // 0x38
	[CompilerGenerated]
	private ClientMemberShipCardData <WeekCardData>k__BackingField; // 0x40
	[CompilerGenerated]
	private ClientReissueData <ClientReissueData>k__BackingField; // 0x48
	private Dictionary<uint, Nullable<bool>> m_SubscriptionBonusAvailable; // 0x50
	private uint m_NextResetTimeStamp; // 0x58
	private bool m_HasMembershipInfoGet; // 0x5C
	private const uint m_FuturePreivewLength = 30;
	private const uint m_GraceTime = 1;
	private long m_TimezoneOffsetSecs; // 0x60
	private const int m_UTC8 = 28800;
	private string ChangeMemberShipVersionNoticeKey; // 0x68
	private string MemberShipPurchaseKey; // 0x70
	private CSGetVipCardDescRes m_MemberShipDescRes; // 0x78
	private CSGetAccountVipCardInfosRes m_MemberShipInfo; // 0x80
	private Dictionary<uint, uint> m_InitAwardDicByVipCardType; // 0x88
	private Dictionary<uint, List<VipCardDailyAwardDesc>> m_DailyAwardListByDayDicByVipCardType; // 0x90
	private Dictionary<uint, VipCardInfo> m_MemberShipInfoDic; // 0x98
	private Dictionary<int, VipCardRebateDesc> m_MeberShipDiscountDescDic; // 0xA0
	private Dictionary<uint, uint> m_MemberShipDiscountInfoDic; // 0xA8
	private Dictionary<uint, uint> m_DictPaidLevelToVipCardType; // 0xB0
	private uint m_ResignCoins; // 0xB8
	[CompilerGenerated]
	private EMemberShipModelState <CurrentModelState>k__BackingField; // 0xBC
	[CompilerGenerated]
	private EMemberShipBackEndNotifyState <CurrentPurchaseState>k__BackingField; // 0xC0
	[CompilerGenerated]
	private EVipCard.VipCardType <PendingNavigationCardType>k__BackingField; // 0xC4
	private bool m_NeedRefreshProductsOnResume; // 0xC8

	// Properties
	public ClientMemberShipCardData MiniWeekCardData { get; set; }
	public ClientMemberShipCardData MonthCardData { get; set; }
	public ClientMemberShipCardData WeekCardData { get; set; }
	public ClientReissueData ClientReissueData { get; set; }
	public bool HasMembershipInfoGet { get; }
	public long TimezoneOffsetSecs { get; }
	private int SubscriptionMembershipSwitch { get; }
	public uint ResignCoins { get; }
	public bool MemberShipCardEnabled { get; }
	public EMemberShipModelState CurrentModelState { get; set; }
	public EMemberShipBackEndNotifyState CurrentPurchaseState { get; set; }
	public EVipCard.VipCardType PendingNavigationCardType { get; set; }

	// Methods

	// RVA: 0x4ADFD1C Offset: 0x4ADFD1C VA: 0x4ADFD1C
	public static EVipCard.VipCardType GetMemberShipType(RebateCardType rebateCardType) { }

	// RVA: 0x4ADFEDC Offset: 0x4ADFEDC VA: 0x4ADFEDC
	public static RebateCardType GetRebateCardType(EVipCard.VipCardType memberShipCardType) { }

	// RVA: 0x4ADFF4C Offset: 0x4ADFF4C VA: 0x4ADFF4C
	public static string GetCardSpriteNameByVipCardType(EVipCard.VipCardType vipCardType, bool isBig = false) { }

	[CompilerGenerated]
	// RVA: 0x4AE0110 Offset: 0x4AE0110 VA: 0x4AE0110
	public ClientMemberShipCardData get_MiniWeekCardData() { }

	[CompilerGenerated]
	// RVA: 0x4AE0118 Offset: 0x4AE0118 VA: 0x4AE0118
	private void set_MiniWeekCardData(ClientMemberShipCardData value) { }

	[CompilerGenerated]
	// RVA: 0x4AE0120 Offset: 0x4AE0120 VA: 0x4AE0120
	public ClientMemberShipCardData get_MonthCardData() { }

	[CompilerGenerated]
	// RVA: 0x4AE0128 Offset: 0x4AE0128 VA: 0x4AE0128
	private void set_MonthCardData(ClientMemberShipCardData value) { }

	[CompilerGenerated]
	// RVA: 0x4AE0130 Offset: 0x4AE0130 VA: 0x4AE0130
	public ClientMemberShipCardData get_WeekCardData() { }

	[CompilerGenerated]
	// RVA: 0x4AE0138 Offset: 0x4AE0138 VA: 0x4AE0138
	private void set_WeekCardData(ClientMemberShipCardData value) { }

	[CompilerGenerated]
	// RVA: 0x4AE0140 Offset: 0x4AE0140 VA: 0x4AE0140
	public ClientReissueData get_ClientReissueData() { }

	[CompilerGenerated]
	// RVA: 0x4AE0148 Offset: 0x4AE0148 VA: 0x4AE0148
	private void set_ClientReissueData(ClientReissueData value) { }

	// RVA: 0x4AE0150 Offset: 0x4AE0150 VA: 0x4AE0150
	public bool get_HasMembershipInfoGet() { }

	// RVA: 0x4AE01B0 Offset: 0x4AE01B0 VA: 0x4AE01B0
	public long get_TimezoneOffsetSecs() { }

	// RVA: 0x4AE0210 Offset: 0x4AE0210 VA: 0x4AE0210
	private int get_SubscriptionMembershipSwitch() { }

	// RVA: 0x4AE0338 Offset: 0x4AE0338 VA: 0x4AE0338
	public uint get_ResignCoins() { }

	// RVA: 0x4AE0398 Offset: 0x4AE0398 VA: 0x4AE0398
	public bool get_MemberShipCardEnabled() { }

	// RVA: 0x4AE04B0 Offset: 0x4AE04B0 VA: 0x4AE04B0
	public bool CanDisplaySubscription(EVipCard.VipCardType membershipType) { }

	// RVA: 0x4AE0888 Offset: 0x4AE0888 VA: 0x4AE0888
	public ClientMemberShipCardData MemberShipCard(EVipCard.VipCardType rebateCardType) { }

	[CompilerGenerated]
	// RVA: 0x4AE0930 Offset: 0x4AE0930 VA: 0x4AE0930
	public EMemberShipModelState get_CurrentModelState() { }

	[CompilerGenerated]
	// RVA: 0x4AE0938 Offset: 0x4AE0938 VA: 0x4AE0938
	private void set_CurrentModelState(EMemberShipModelState value) { }

	[CompilerGenerated]
	// RVA: 0x4AE0940 Offset: 0x4AE0940 VA: 0x4AE0940
	public EMemberShipBackEndNotifyState get_CurrentPurchaseState() { }

	[CompilerGenerated]
	// RVA: 0x4AE0948 Offset: 0x4AE0948 VA: 0x4AE0948
	private void set_CurrentPurchaseState(EMemberShipBackEndNotifyState value) { }

	// RVA: 0x4AE0950 Offset: 0x4AE0950 VA: 0x4AE0950 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4AE09B0 Offset: 0x4AE09B0 VA: 0x4AE09B0
	public EVipCard.VipCardType GetCurrentMemberShipType() { }

	// RVA: 0x4AE0BCC Offset: 0x4AE0BCC VA: 0x4AE0BCC Slot: 4
	public override void Init() { }

	// RVA: 0x4AE0D1C Offset: 0x4AE0D1C VA: 0x4AE0D1C
	public void InitAfterLogin() { }

	// RVA: 0x4AE0DD0 Offset: 0x4AE0DD0 VA: 0x4AE0DD0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4AE0E40 Offset: 0x4AE0E40 VA: 0x4AE0E40
	public void LoadRebateCardData() { }

	// RVA: 0x4AE11D0 Offset: 0x4AE11D0 VA: 0x4AE11D0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4AE1820 Offset: 0x4AE1820 VA: 0x4AE1820
	public bool SubscriptionBonusAvailable(EVipCard.VipCardType memberShipCardType) { }

	// RVA: 0x4AE19C8 Offset: 0x4AE19C8 VA: 0x4AE19C8
	public void RequestSubscriptionBonusAvailable() { }

	// RVA: 0x4AE1D38 Offset: 0x4AE1D38 VA: 0x4AE1D38
	private void OnGetSubscriptionBonusStatus(HttpErrorCode httpErrorCode, object obj) { }

	// RVA: 0x4AE25E4 Offset: 0x4AE25E4 VA: 0x4AE25E4
	private void OnSubscribed(string productIdentifier) { }

	// RVA: 0x4AE2C48 Offset: 0x4AE2C48 VA: 0x4AE2C48
	public void OnProductAndRebateOptionsUpdate() { }

	// RVA: 0x4AE3A48 Offset: 0x4AE3A48 VA: 0x4AE3A48
	public void ShowSubscriptionTips(EVipCard.VipCardType memberShipCardType, Vector3 position, bool isSubscriptionHub = false) { }

	// RVA: 0x4AE1494 Offset: 0x4AE1494 VA: 0x4AE1494
	public void ChangeModelState(EMemberShipModelState nextState, object[] data) { }

	// RVA: 0x4AE168C Offset: 0x4AE168C VA: 0x4AE168C
	public void ChangeBackEndNotifyState(EMemberShipBackEndNotifyState nextState) { }

	// RVA: 0x4AE40D0 Offset: 0x4AE40D0 VA: 0x4AE40D0
	public void RequestMemberShipDesc(LoadingType loadingType = 0, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4AE4364 Offset: 0x4AE4364 VA: 0x4AE4364
	public void TryProcessMemberShipDesc() { }

	// RVA: 0x4AE4464 Offset: 0x4AE4464 VA: 0x4AE4464
	private void ProcessMemberShipDesc(CSGetVipCardDescRes desc) { }

	// RVA: 0x4AE6828 Offset: 0x4AE6828 VA: 0x4AE6828
	public EVipCard.VipCardType GetDefaultVipCardDisplayTypeByPaidLevel(uint paidLevel) { }

	// RVA: 0x4AE68EC Offset: 0x4AE68EC VA: 0x4AE68EC
	public void UpdateMemberShipProducts() { }

	// RVA: 0x4AE5BDC Offset: 0x4AE5BDC VA: 0x4AE5BDC
	private void RegisterProductAndRebateIDs() { }

	// RVA: 0x4AE6B64 Offset: 0x4AE6B64 VA: 0x4AE6B64
	private int SortByDay(VipCardDailyAwardDesc a, VipCardDailyAwardDesc b) { }

	// RVA: 0x4AE6BF0 Offset: 0x4AE6BF0 VA: 0x4AE6BF0
	private void InitFakeMemberShipDataToAssist(bool needRefreshAssistView) { }

	// RVA: 0x4AE74CC Offset: 0x4AE74CC VA: 0x4AE74CC
	private void SetAssistCardRewardDataIsRead(AssistMemberShipCardInfo cardInfo) { }

	// RVA: 0x4AE7814 Offset: 0x4AE7814 VA: 0x4AE7814
	private void InitMemberShipDataToAssist(bool needRefreshAssistView) { }

	// RVA: 0x4AE82F4 Offset: 0x4AE82F4 VA: 0x4AE82F4
	public void RequestMemberShipInfo(uint httpOption = 0, bool isBackEndNotify = false, bool isReissue = false, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4AE8548 Offset: 0x4AE8548 VA: 0x4AE8548
	public uint GetCardRefreshTimeStamp(uint startTime) { }

	// RVA: 0x4AE8714 Offset: 0x4AE8714 VA: 0x4AE8714
	private void ProcessMemberShipInfo(CSGetAccountVipCardInfosRes info) { }

	// RVA: 0x4AEAF1C Offset: 0x4AEAF1C VA: 0x4AEAF1C
	private int SortReissueRewardDataByTime(ClientReissueItemData a, ClientReissueItemData b) { }

	// RVA: 0x4AE9AE0 Offset: 0x4AE9AE0 VA: 0x4AE9AE0
	private void CalculateReissueRewardData() { }

	// RVA: 0x4AEAFA0 Offset: 0x4AEAFA0 VA: 0x4AEAFA0
	private void ProcessLastPeriodReissueData(VipCardInfo cardInfo) { }

	// RVA: 0x4AEB23C Offset: 0x4AEB23C VA: 0x4AEB23C
	private void ProcessCurrentPeriodReissueData(VipCardInfo cardInfo) { }

	// RVA: 0x4AEB4A4 Offset: 0x4AEB4A4 VA: 0x4AEB4A4
	private void ProcessFutureReviewData(VipCardInfo cardInfo) { }

	// RVA: 0x4AEB664 Offset: 0x4AEB664 VA: 0x4AEB664
	private void ProcessReissueData(EClientReissueItemType type, EClientCardTypeReissueAwardStatus status, uint day, VipCardInfo cardInfo, List<ClientReissueItemData> list) { }

	// RVA: 0x4AEBCC0 Offset: 0x4AEBCC0 VA: 0x4AEBCC0
	public void RequestMemberShipCardCheckIn(EVipCard.VipCardType memberShipType, bool claimAll = false, bool needRefreshAssist = false) { }

	// RVA: 0x4AEBF18 Offset: 0x4AEBF18 VA: 0x4AEBF18
	private void UpdateCheckInInfo(EVipCard.VipCardType memberShipType) { }

	// RVA: 0x4AEC11C Offset: 0x4AEC11C VA: 0x4AEC11C
	private void UpdateLastDayCheckInInfo(EVipCard.VipCardType memberShipType, uint claimTime) { }

	// RVA: 0x4AEC380 Offset: 0x4AEC380 VA: 0x4AEC380
	public void RequestMemberShipReissue(ClientReissueItemData data) { }

	// RVA: 0x4AEC588 Offset: 0x4AEC588 VA: 0x4AEC588
	public void RequestClaimLastDayReward(ClientReissueItemData itemData) { }

	[IDTag(0)]
	// RVA: 0x4AEC7CC Offset: 0x4AEC7CC VA: 0x4AEC7CC
	public void PurchaseMemberShipCard(ClientMemberShipCardData memberShipCardData, bool subscribe) { }

	[IDTag(1)]
	// RVA: 0x4AED550 Offset: 0x4AED550 VA: 0x4AED550
	public void PurchaseMemberShipCard(long rebateID, string productIdentifier) { }

	// RVA: 0x4AEDAE0 Offset: 0x4AEDAE0 VA: 0x4AEDAE0
	public void OnGOPNotifyPurchased(string productIdentifier, int rebateId) { }

	// RVA: 0x4AEDC14 Offset: 0x4AEDC14 VA: 0x4AEDC14
	public void OnBackEndNotifyPurchased(bool result, List<EVipCard.VipCardType> vipCardTypes) { }

	// RVA: 0x4AEE32C Offset: 0x4AEE32C VA: 0x4AEE32C
	public void UpdateMemberShipTips() { }

	// RVA: 0x4AE066C Offset: 0x4AE066C VA: 0x4AE066C
	public string SubscriptionProductIdentifier(EVipCard.VipCardType memberShipCardType) { }

	// RVA: 0x4AED364 Offset: 0x4AED364 VA: 0x4AED364
	public bool SupportSubscription(EVipCard.VipCardType memberShipCardType) { }

	// RVA: 0x4AE3FF8 Offset: 0x4AE3FF8 VA: 0x4AE3FF8
	public PayItemData SubscriptionProduct(EVipCard.VipCardType memberShipCardType) { }

	[CompilerGenerated]
	// RVA: 0x4AEE574 Offset: 0x4AEE574 VA: 0x4AEE574
	public EVipCard.VipCardType get_PendingNavigationCardType() { }

	[CompilerGenerated]
	// RVA: 0x4AEE57C Offset: 0x4AEE57C VA: 0x4AEE57C
	public void set_PendingNavigationCardType(EVipCard.VipCardType value) { }

	// RVA: 0x4AE2D4C Offset: 0x4AE2D4C VA: 0x4AE2D4C
	public void CheckAndCreateSubscriptionRenewalMails() { }

	// RVA: 0x4AEE978 Offset: 0x4AEE978 VA: 0x4AEE978
	public static void SaveSubscriptionMailPrefs(string prefsKey, long windowStart, int status) { }

	// RVA: 0x4AEE834 Offset: 0x4AEE834 VA: 0x4AEE834
	public static void ReadSubscriptionMailPrefs(string prefsKey, out int savedStatus, out long savedWindowStart) { }

	// RVA: 0x4AEE648 Offset: 0x4AEE648 VA: 0x4AEE648
	private static void ClearSubscriptionRenewalMailPrefs(string prefsKey) { }

	// RVA: 0x4AEE584 Offset: 0x4AEE584 VA: 0x4AEE584
	public static string MakeSubscriptionLocalMailId(EVipCard.VipCardType cardType) { }

	// RVA: 0x4AEE700 Offset: 0x4AEE700 VA: 0x4AEE700
	private static int GetSubscriptionRenewalMailAdvanceDays(EVipCard.VipCardType cardType) { }

	// RVA: 0x4AEEACC Offset: 0x4AEEACC VA: 0x4AEEACC
	private MailInfo CreateSubscriptionRenewalMailInfo(EVipCard.VipCardType cardType, PayItemData subscriptionProduct, long nextPaymentTime, long windowStart, int savedStatus) { }

	// RVA: 0x4AEF3EC Offset: 0x4AEF3EC VA: 0x4AEF3EC
	public bool HasOwnMemberShipCard(EVipCard.VipCardType card_type) { }

	// RVA: 0x4AEF4E4 Offset: 0x4AEF4E4 VA: 0x4AEF4E4
	public bool IsToday(uint timeStamp) { }

	// RVA: 0x4AEF5AC Offset: 0x4AEF5AC VA: 0x4AEF5AC
	public bool HasLastDayLoggedIn() { }

	// RVA: 0x4AECFBC Offset: 0x4AECFBC VA: 0x4AECFBC
	public bool HasDiscountChance(EVipCard.VipCardType vipCardType) { }

	// RVA: 0x4AEF7EC Offset: 0x4AEF7EC VA: 0x4AEF7EC
	public uint GetPurchaseTime(EVipCard.VipCardType vipCardType) { }

	// RVA: 0x4AEF8BC Offset: 0x4AEF8BC VA: 0x4AEF8BC
	private uint CalculatePurchaseTimeByRebateIDType(MemberShipCardRebateIDType type) { }

	[IDTag(0)]
	// RVA: 0x4AEFC50 Offset: 0x4AEFC50 VA: 0x4AEFC50
	public bool ValidToPurchase(EVipCard.VipCardType vipCardType, bool subscribed) { }

	[IDTag(1)]
	// RVA: 0x4AF0098 Offset: 0x4AF0098 VA: 0x4AF0098
	public bool ValidToPurchase(long rebateID) { }

	// RVA: 0x4AEDE54 Offset: 0x4AEDE54 VA: 0x4AEDE54
	private void ShowInitAward(List<EVipCard.VipCardType> vipCardTypes) { }

	// RVA: 0x4AF0428 Offset: 0x4AF0428 VA: 0x4AF0428
	public DateTime GetRefreshDateTime() { }

	// RVA: 0x4AF062C Offset: 0x4AF062C VA: 0x4AF062C
	public bool IsMemberShipCompliance() { }

	// RVA: 0x4AF06C8 Offset: 0x4AF06C8 VA: 0x4AF06C8
	public void CancelMemberShipSubscription(EVipCard.VipCardType memberShipType) { }

	// RVA: 0x4AF075C Offset: 0x4AF075C VA: 0x4AF075C
	public void OnApplicationResumed() { }

	// RVA: 0x4AF0830 Offset: 0x4AF0830 VA: 0x4AF0830
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4AF0B6C Offset: 0x4AF0B6C VA: 0x4AF0B6C
	private void <OnSubscribed>b__84_0(string product_identifier) { }

	[CompilerGenerated]
	// RVA: 0x4AF0C30 Offset: 0x4AF0C30 VA: 0x4AF0C30
	private void <RequestMemberShipReissue>b__111_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4AF0D70 Offset: 0x4AF0D70 VA: 0x4AF0D70
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4AF0D78 Offset: 0x4AF0D78 VA: 0x4AF0D78
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4AF0D80 Offset: 0x4AF0D80 VA: 0x4AF0D80
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MemberShipDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 26631
{

	// Fields
	private static UIModelMemberShip.MemberShipDelegate _I; // 0x0
	private string LastSubscribedProductIdentifier; // 0x38

	// Properties
	public static UIModelMemberShip.MemberShipDelegate I { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x4AF0D88 Offset: 0x4AF0D88 VA: 0x4AF0D88
	public static UIModelMemberShip.MemberShipDelegate get_I() { }

	// RVA: 0x4AF0E58 Offset: 0x4AF0E58 VA: 0x4AF0E58 Slot: 4
	public override string get_Name() { }

	// RVA: 0x4AF0EE0 Offset: 0x4AF0EE0 VA: 0x4AF0EE0 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x4AF11A0 Offset: 0x4AF11A0 VA: 0x4AF11A0 Slot: 25
	public override void OnPurchasing(string reason, bool willPurchase, string productIdentifier, long rebateId, bool isEvent, long eventId) { }

	// RVA: 0x4AF1320 Offset: 0x4AF1320 VA: 0x4AF1320 Slot: 19
	public override void OnProductsUpdated(string task, bool result, string[] productIdentifiers) { }

	// RVA: 0x4AF1490 Offset: 0x4AF1490 VA: 0x4AF1490 Slot: 21
	public override void OnRebateOptionsUpdated(string reason, bool result, long[] rebateIds) { }

	// RVA: 0x4AF0E50 Offset: 0x4AF0E50 VA: 0x4AF0E50
	public void .ctor() { }

	// RVA: 0x4AF15A4 Offset: 0x4AF15A4 VA: 0x4AF15A4
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x4AF15AC Offset: 0x4AF15AC VA: 0x4AF15AC
	public void <>iFixBaseProxy_OnPurchasing(string P0, bool P1, string P2, long P3, bool P4, long P5) { }

	// RVA: 0x4AF15B4 Offset: 0x4AF15B4 VA: 0x4AF15B4
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x4AF15BC Offset: 0x4AF15BC VA: 0x4AF15BC
	public void <>iFixBaseProxy_OnRebateOptionsUpdated(string P0, bool P1, long[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26632
{

	// Fields
	public static readonly UIModelMemberShip.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__141_0; // 0x8
	public static Predicate<AwardDesc> <>9__147_0; // 0x10

	// Methods

	// RVA: 0x4AF15C4 Offset: 0x4AF15C4 VA: 0x4AF15C4
	private static void .cctor() { }

	// RVA: 0x4AF1628 Offset: 0x4AF1628 VA: 0x4AF1628
	public void .ctor() { }

	// RVA: 0x4AF1630 Offset: 0x4AF1630 VA: 0x4AF1630
	internal CommonRewardItemInfo <ShowInitAward>b__141_0(BaseItemInfo item) { }

	// RVA: 0x4AF163C Offset: 0x4AF163C VA: 0x4AF163C
	internal bool <.ctor>b__147_0(AwardDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass101_0 // TypeDefIndex: 26633
{

	// Fields
	public ClientMemberShipCardData cardData; // 0x10

	// Methods

	// RVA: 0x4AF165C Offset: 0x4AF165C VA: 0x4AF165C
	public void .ctor() { }

	// RVA: 0x4AF1664 Offset: 0x4AF1664 VA: 0x4AF1664
	internal bool <ProcessMemberShipInfo>b__0(VipCardAwardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 26634
{

	// Fields
	public uint i; // 0x10

	// Methods

	// RVA: 0x4AF1694 Offset: 0x4AF1694 VA: 0x4AF1694
	public void .ctor() { }

	// RVA: 0x4AF169C Offset: 0x4AF169C VA: 0x4AF169C
	internal bool <ProcessLastPeriodReissueData>b__0(VipCardAwardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 26635
{

	// Fields
	public uint i; // 0x10

	// Methods

	// RVA: 0x4AF16C0 Offset: 0x4AF16C0 VA: 0x4AF16C0
	public void .ctor() { }

	// RVA: 0x4AF16C8 Offset: 0x4AF16C8 VA: 0x4AF16C8
	internal bool <ProcessCurrentPeriodReissueData>b__0(VipCardAwardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 26636
{

	// Fields
	public uint cliamTime; // 0x10

	// Methods

	// RVA: 0x4AF16EC Offset: 0x4AF16EC VA: 0x4AF16EC
	public void .ctor() { }

	// RVA: 0x4AF16F4 Offset: 0x4AF16F4 VA: 0x4AF16F4
	internal bool <ProcessReissueData>b__0(ClientReissueItemData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 26637
{

	// Fields
	public bool claimAll; // 0x10
	public UIModelMemberShip <>4__this; // 0x18
	public EVipCard.VipCardType memberShipType; // 0x20
	public bool needRefreshAssist; // 0x24

	// Methods

	// RVA: 0x4AF1718 Offset: 0x4AF1718 VA: 0x4AF1718
	public void .ctor() { }

	// RVA: 0x4AF1720 Offset: 0x4AF1720 VA: 0x4AF1720
	internal void <RequestMemberShipCardCheckIn>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 26638
{

	// Fields
	public uint currentDay; // 0x10

	// Methods

	// RVA: 0x4AF1C28 Offset: 0x4AF1C28 VA: 0x4AF1C28
	public void .ctor() { }

	// RVA: 0x4AF1C30 Offset: 0x4AF1C30 VA: 0x4AF1C30
	internal bool <UpdateCheckInInfo>b__0(VipCardAwardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 26639
{

	// Fields
	public uint lastDay; // 0x10

	// Methods

	// RVA: 0x4AF1C54 Offset: 0x4AF1C54 VA: 0x4AF1C54
	public void .ctor() { }

	// RVA: 0x4AF1C5C Offset: 0x4AF1C5C VA: 0x4AF1C5C
	internal bool <UpdateLastDayCheckInInfo>b__0(VipCardAwardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass112_0 // TypeDefIndex: 26640
{

	// Fields
	public UIModelMemberShip <>4__this; // 0x10
	public ClientReissueItemData itemData; // 0x18

	// Methods

	// RVA: 0x4AF1C80 Offset: 0x4AF1C80 VA: 0x4AF1C80
	public void .ctor() { }

	// RVA: 0x4AF1C88 Offset: 0x4AF1C88 VA: 0x4AF1C88
	internal void <RequestClaimLastDayReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 26641
{

	// Fields
	public UIModelMemberShip <>4__this; // 0x10
	public HttpManager.EHttpChannel channel; // 0x18

	// Methods

	// RVA: 0x4AF2098 Offset: 0x4AF2098 VA: 0x4AF2098
	public void .ctor() { }

	// RVA: 0x4AF20A0 Offset: 0x4AF20A0 VA: 0x4AF20A0
	internal void <RequestMemberShipDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass98_0 // TypeDefIndex: 26642
{

	// Fields
	public uint currentDay; // 0x10

	// Methods

	// RVA: 0x4AF2178 Offset: 0x4AF2178 VA: 0x4AF2178
	public void .ctor() { }

	// RVA: 0x4AF2180 Offset: 0x4AF2180 VA: 0x4AF2180
	internal bool <InitMemberShipDataToAssist>b__0(VipCardAwardStatus x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass99_0 // TypeDefIndex: 26643
{

	// Fields
	public UIModelMemberShip <>4__this; // 0x10
	public bool isBackEndNotify; // 0x18
	public bool isReissue; // 0x19

	// Methods

	// RVA: 0x4AF21B8 Offset: 0x4AF21B8 VA: 0x4AF21B8
	public void .ctor() { }

	// RVA: 0x4AF21C0 Offset: 0x4AF21C0 VA: 0x4AF21C0
	internal void <RequestMemberShipInfo>b__0(HttpErrorCode errorCode, object res) { }
}
