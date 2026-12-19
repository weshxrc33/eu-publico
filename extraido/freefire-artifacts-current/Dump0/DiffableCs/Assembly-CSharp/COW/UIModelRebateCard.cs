// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRebateCard : UIBaseModel // TypeDefIndex: 26897
{

	// Fields
	private readonly List<RebateCardData> m_RebateCardDatas; // 0x20
	private Dictionary<int, Nullable<bool>> m_SubscriptionBonusAvailable; // 0x28
	private ERebateModelState m_CurrentModelState; // 0x30
	private RebateCardInfo m_MonthCardData; // 0x38
	private RebateCardInfo m_WeekCardData; // 0x40
	public const uint PropID_RebateCardDataUpdate = 2;
	public const uint PropID_PurchaseSuccess = 4;
	public const uint PropID_RedeemSuccess = 8;
	public const uint PropID_RebateCardPriceUpdate = 16;
	public const uint PropID_ShouldNotifyChange = 32;
	public const uint PropID_RebateCardSubscriptionUpdate = 128;
	public const uint PropID_RebateCardSubscriptionBonusUpdate = 256;
	public const uint PropID_RebateCardSubscriptionDone = 512;
	private const long REDEEM_RESET_TIME_OF_DAY_UTC_MS = 68400000;

	// Properties
	public bool RebateCardEnabled { get; }
	public bool RebateCardSubscriptionEnabled { get; }
	public ERebateModelState CurrentModelState { get; }
	public RebateCardInfo MonthCardData { get; }
	public RebateCardInfo WeekCardData { get; }
	public bool ShouldNotify { get; set; }

	// Methods

	// RVA: 0x4C2CBEC Offset: 0x4C2CBEC VA: 0x4C2CBEC
	public bool get_RebateCardEnabled() { }

	// RVA: 0x4C2C7D4 Offset: 0x4C2C7D4 VA: 0x4C2C7D4
	public static SubscriptionPeriod Convert(RebateCardType rct) { }

	// RVA: 0x4C2CD0C Offset: 0x4C2CD0C VA: 0x4C2CD0C
	public bool get_RebateCardSubscriptionEnabled() { }

	// RVA: 0x4C2CF58 Offset: 0x4C2CF58 VA: 0x4C2CF58
	public RebateCardInfo RebateCard(RebateCardType rebateCardType) { }

	// RVA: 0x4C2CFE4 Offset: 0x4C2CFE4 VA: 0x4C2CFE4
	public bool SupportSubscription(RebateCardType rebateCardType) { }

	// RVA: 0x4C2D188 Offset: 0x4C2D188 VA: 0x4C2D188
	public bool SubscriptionBonusAvailable(RebateCardType rebateCardType) { }

	// RVA: 0x4C2D318 Offset: 0x4C2D318 VA: 0x4C2D318
	public void RequestSubscriptionBonusAvailable() { }

	// RVA: 0x4C2D5E0 Offset: 0x4C2D5E0 VA: 0x4C2D5E0
	private void OnGetSubscriptionBonusStatus(HttpErrorCode httpErrorCode, object obj) { }

	// RVA: 0x4C2DB34 Offset: 0x4C2DB34 VA: 0x4C2DB34
	public string SubscriptionProductIdentifier(RebateCardType rebateCardType) { }

	// RVA: 0x4C2DDC0 Offset: 0x4C2DDC0 VA: 0x4C2DDC0
	public PayItemData SubscriptionProduct(RebateCardType rebateCardType) { }

	// RVA: 0x4C2DE98 Offset: 0x4C2DE98 VA: 0x4C2DE98
	public ERebateModelState get_CurrentModelState() { }

	// RVA: 0x4C2DEF8 Offset: 0x4C2DEF8 VA: 0x4C2DEF8
	public RebateCardInfo get_MonthCardData() { }

	// RVA: 0x4C2DF50 Offset: 0x4C2DF50 VA: 0x4C2DF50
	public RebateCardInfo get_WeekCardData() { }

	// RVA: 0x4C2DFA8 Offset: 0x4C2DFA8 VA: 0x4C2DFA8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C2E008 Offset: 0x4C2E008 VA: 0x4C2E008 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C2E568 Offset: 0x4C2E568 VA: 0x4C2E568 Slot: 4
	public override void Init() { }

	// RVA: 0x4C2E5CC Offset: 0x4C2E5CC VA: 0x4C2E5CC
	public void InitAfterLogin() { }

	// RVA: 0x4C2F380 Offset: 0x4C2F380 VA: 0x4C2F380 Slot: 7
	public override void LoginOffline() { }

	// RVA: 0x4C2E4A4 Offset: 0x4C2E4A4 VA: 0x4C2E4A4
	private void CleanupRebateCardData() { }

	// RVA: 0x4C2E810 Offset: 0x4C2E810 VA: 0x4C2E810
	private void LoadRebateCardDataWithRegion() { }

	// RVA: 0x4C2F65C Offset: 0x4C2F65C VA: 0x4C2F65C
	public void ProcessRebateCardDesc(List<RebateCardDesc> descList) { }

	// RVA: 0x4C2C73C Offset: 0x4C2C73C VA: 0x4C2C73C
	public List<RebateCardData> GetRebateCardDataList() { }

	// RVA: 0x4C2F9C4 Offset: 0x4C2F9C4 VA: 0x4C2F9C4
	private void UpdateRebateCardPriceStatus() { }

	// RVA: 0x4C2FB20 Offset: 0x4C2FB20 VA: 0x4C2FB20
	private void _UpdateRebateCardLocalizedPriceStatus(RebateCardInfo rebateCardInfo) { }

	// RVA: 0x4C2FD28 Offset: 0x4C2FD28 VA: 0x4C2FD28
	private void UpdateRebateCardSubscriptionStatus() { }

	// RVA: 0x4C2FD98 Offset: 0x4C2FD98 VA: 0x4C2FD98
	private void _UpdateRebateCardSubscriptionPriceStatus(RebateCardType rebateCardType) { }

	// RVA: 0x4C2FBB0 Offset: 0x4C2FBB0 VA: 0x4C2FBB0
	private RebateCardInfo.ELocalizedPriceStatus GetLocalizedPriceStatus(string productIdentifier) { }

	// RVA: 0x4C2F3EC Offset: 0x4C2F3EC VA: 0x4C2F3EC
	public void UpdateRebateCardTips() { }

	// RVA: 0x4C2E0F0 Offset: 0x4C2E0F0 VA: 0x4C2E0F0
	public void ChangeModelState(ERebateModelState nextState, object[] data) { }

	// RVA: 0x4C3088C Offset: 0x4C3088C VA: 0x4C3088C
	public bool get_ShouldNotify() { }

	// RVA: 0x4C30934 Offset: 0x4C30934 VA: 0x4C30934
	public void set_ShouldNotify(bool value) { }

	// RVA: 0x4C2FEA8 Offset: 0x4C2FEA8 VA: 0x4C2FEA8
	private void UpdateRebateCardLocalNotification() { }

	// RVA: 0x4C30A28 Offset: 0x4C30A28 VA: 0x4C30A28
	private void OnRebateCardProductsUpdated() { }

	// RVA: 0x4C30ADC Offset: 0x4C30ADC VA: 0x4C30ADC
	private void OnRebateCardSubscriptionProductsUpdated() { }

	// RVA: 0x4C30BD8 Offset: 0x4C30BD8 VA: 0x4C30BD8
	public void PurchaseRebateCard(RebateCardData rebateCardData, bool subscribe) { }

	// RVA: 0x4C31118 Offset: 0x4C31118 VA: 0x4C31118
	private void OnPurchased(string productIdentifier, int rebateId) { }

	// RVA: 0x4C31614 Offset: 0x4C31614 VA: 0x4C31614
	public void ShowSubscriptionTips(RebateCardType rebateCardType, Vector3 position) { }

	// RVA: 0x4C318D4 Offset: 0x4C318D4 VA: 0x4C318D4
	private void OnSubscribed(string productIdentifier) { }

	// RVA: 0x4C31EA0 Offset: 0x4C31EA0 VA: 0x4C31EA0
	public void OnRebateOptionRedeemed(PayUtility.RebateOptionRedeemResult result) { }

	// RVA: 0x4C31FEC Offset: 0x4C31FEC VA: 0x4C31FEC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4C320CC Offset: 0x4C320CC VA: 0x4C320CC
	private void <OnSubscribed>b__57_0(string product_identifier) { }

	// RVA: 0x4C32190 Offset: 0x4C32190 VA: 0x4C32190
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4C32198 Offset: 0x4C32198 VA: 0x4C32198
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4C321A0 Offset: 0x4C321A0 VA: 0x4C321A0
	public void <>iFixBaseProxy_LoginOffline() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RebateCardsDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 26896
{

	// Fields
	private static UIModelRebateCard.RebateCardsDelegate _I; // 0x0
	private string LastSubscribedProductIdentifier; // 0x38

	// Properties
	public static UIModelRebateCard.RebateCardsDelegate I { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x4C321A8 Offset: 0x4C321A8 VA: 0x4C321A8
	public static UIModelRebateCard.RebateCardsDelegate get_I() { }

	// RVA: 0x4C32278 Offset: 0x4C32278 VA: 0x4C32278 Slot: 4
	public override string get_Name() { }

	// RVA: 0x4C32300 Offset: 0x4C32300 VA: 0x4C32300 Slot: 19
	public override void OnProductsUpdated(string task, bool result, string[] productIdentifiers) { }

	// RVA: 0x4C32470 Offset: 0x4C32470 VA: 0x4C32470 Slot: 21
	public override void OnRebateOptionsUpdated(string task, bool result, long[] rebateIds) { }

	// RVA: 0x4C32588 Offset: 0x4C32588 VA: 0x4C32588 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x4C327B4 Offset: 0x4C327B4 VA: 0x4C327B4 Slot: 30
	public override bool OnRebateOptionRedeemed(string reason, bool result, PayUtility.RebateOptionRedeemResult update) { }

	// RVA: 0x4C32270 Offset: 0x4C32270 VA: 0x4C32270
	public void .ctor() { }

	// RVA: 0x4C32B84 Offset: 0x4C32B84 VA: 0x4C32B84
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x4C32B8C Offset: 0x4C32B8C VA: 0x4C32B8C
	public void <>iFixBaseProxy_OnRebateOptionsUpdated(string P0, bool P1, long[] P2) { }

	// RVA: 0x4C32B94 Offset: 0x4C32B94 VA: 0x4C32B94
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x4C32B9C Offset: 0x4C32B9C VA: 0x4C32B9C
	public bool <>iFixBaseProxy_OnRebateOptionRedeemed(string P0, bool P1, PayUtility.RebateOptionRedeemResult P2) { }
}
