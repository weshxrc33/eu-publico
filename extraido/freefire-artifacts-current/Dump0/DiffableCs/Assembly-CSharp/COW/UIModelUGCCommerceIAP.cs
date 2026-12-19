// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCCommerceIAP : UIBaseModel // TypeDefIndex: 25088
{

	// Fields
	public const uint PropID_RefreshStoreData = 2;
	public const uint PropID_RefreshTokenCount = 4;
	private IUGCCommerceIAPService m_ReleaseService; // 0x20
	private IUGCCommerceIAPService m_DebugService; // 0x28
	private IUGCCommerceIAPService m_CurrentService; // 0x30
	private List<UGCTokenData> m_TokenDataList; // 0x38
	private bool m_InGameHudCommerceIAPState; // 0x40
	private bool m_IsRefreshStoreDataRequesting; // 0x41
	private string m_LastPurchasedDiamondProductIdentifier; // 0x48
	private int m_UGCToken; // 0x50
	[CompilerGenerated]
	private bool <IsUGCCommerceIAPModuleActive>k__BackingField; // 0x54
	[CompilerGenerated]
	private UIPaymentController.Tab <PendingUGCPaymentTab>k__BackingField; // 0x58
	[CompilerGenerated]
	private EUGCCommerceIAPLogInfo <PurchaseSourceLogInfo>k__BackingField; // 0x5C
	[CompilerGenerated]
	private UIPaymentController.PaymentGotoParams <PendingUGCPaymentGotoParams>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <EnableCraftlandBlock>k__BackingField; // 0x68

	// Properties
	public int UGCToken { get; set; }
	public bool IsUGCCommerceIAPModuleActive { get; set; }
	public UIPaymentController.Tab PendingUGCPaymentTab { get; set; }
	public EUGCCommerceIAPLogInfo PurchaseSourceLogInfo { get; set; }
	public UIPaymentController.PaymentGotoParams PendingUGCPaymentGotoParams { get; set; }
	public bool IsDebugging { get; }
	public bool EnableCraftlandBlock { get; set; }
	public bool InGameHudCommerceIAPState { get; set; }
	internal IUGCCommerceIAPService CurrentService { get; }

	// Methods

	// RVA: 0x459DBE8 Offset: 0x459DBE8 VA: 0x459DBE8
	public int get_UGCToken() { }

	// RVA: 0x459DD60 Offset: 0x459DD60 VA: 0x459DD60
	public void set_UGCToken(int value) { }

	// RVA: 0x459DF28 Offset: 0x459DF28 VA: 0x459DF28 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x459DF88 Offset: 0x459DF88 VA: 0x459DF88 Slot: 4
	public override void Init() { }

	// RVA: 0x459E08C Offset: 0x459E08C VA: 0x459E08C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x459E104 Offset: 0x459E104 VA: 0x459E104
	public void Clearup() { }

	[CompilerGenerated]
	// RVA: 0x459E310 Offset: 0x459E310 VA: 0x459E310
	public bool get_IsUGCCommerceIAPModuleActive() { }

	[CompilerGenerated]
	// RVA: 0x459E318 Offset: 0x459E318 VA: 0x459E318
	public void set_IsUGCCommerceIAPModuleActive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x459E320 Offset: 0x459E320 VA: 0x459E320
	public UIPaymentController.Tab get_PendingUGCPaymentTab() { }

	[CompilerGenerated]
	// RVA: 0x459E328 Offset: 0x459E328 VA: 0x459E328
	private void set_PendingUGCPaymentTab(UIPaymentController.Tab value) { }

	[CompilerGenerated]
	// RVA: 0x459E330 Offset: 0x459E330 VA: 0x459E330
	public EUGCCommerceIAPLogInfo get_PurchaseSourceLogInfo() { }

	[CompilerGenerated]
	// RVA: 0x459E338 Offset: 0x459E338 VA: 0x459E338
	public void set_PurchaseSourceLogInfo(EUGCCommerceIAPLogInfo value) { }

	[CompilerGenerated]
	// RVA: 0x459E340 Offset: 0x459E340 VA: 0x459E340
	public UIPaymentController.PaymentGotoParams get_PendingUGCPaymentGotoParams() { }

	[CompilerGenerated]
	// RVA: 0x459E348 Offset: 0x459E348 VA: 0x459E348
	private void set_PendingUGCPaymentGotoParams(UIPaymentController.PaymentGotoParams value) { }

	// RVA: 0x459E350 Offset: 0x459E350 VA: 0x459E350
	public bool get_IsDebugging() { }

	[CompilerGenerated]
	// RVA: 0x459E3F0 Offset: 0x459E3F0 VA: 0x459E3F0
	public bool get_EnableCraftlandBlock() { }

	[CompilerGenerated]
	// RVA: 0x459E3F8 Offset: 0x459E3F8 VA: 0x459E3F8
	internal void set_EnableCraftlandBlock(bool value) { }

	// RVA: 0x459E400 Offset: 0x459E400 VA: 0x459E400
	public bool get_InGameHudCommerceIAPState() { }

	// RVA: 0x459E460 Offset: 0x459E460 VA: 0x459E460
	public void set_InGameHudCommerceIAPState(bool value) { }

	// RVA: 0x459E5C0 Offset: 0x459E5C0 VA: 0x459E5C0
	public List<WorkshopProductInfo> GetStoreData(bool needRefresh = false) { }

	// RVA: 0x459E7C0 Offset: 0x459E7C0 VA: 0x459E7C0
	public List<UGCTokenData> GetTokenDataList() { }

	// RVA: 0x459EA98 Offset: 0x459EA98 VA: 0x459EA98
	public void RequestPurchase(WorkshopProductInfo data, uint count, uint price) { }

	// RVA: 0x459ED70 Offset: 0x459ED70 VA: 0x459ED70
	public void RequestExchange(uint gems, uint itemTokens, WorkshopProductInfo data, uint count, uint price) { }

	// RVA: 0x459EEC8 Offset: 0x459EEC8 VA: 0x459EEC8
	public int GetUserGems() { }

	// RVA: 0x459EC60 Offset: 0x459EC60 VA: 0x459EC60
	public int GetUserToken() { }

	// RVA: 0x459EFE0 Offset: 0x459EFE0 VA: 0x459EFE0
	public int GetItemTokenCount() { }

	// RVA: 0x459F0F8 Offset: 0x459F0F8 VA: 0x459F0F8
	public bool IsUGCInGameTopupSwitchOpen() { }

	// RVA: 0x459F194 Offset: 0x459F194 VA: 0x459F194
	public bool HasVisibleUGCPaymentTab() { }

	// RVA: 0x459D368 Offset: 0x459D368 VA: 0x459D368
	public bool IsUGCPaymentAvailable() { }

	// RVA: 0x459D3E0 Offset: 0x459D3E0 VA: 0x459D3E0
	public UIUGCPaymentController OpenUGCPayment(UIPaymentController.Tab tab, UIPaymentController.PaymentGotoParams param) { }

	// RVA: 0x459D738 Offset: 0x459D738 VA: 0x459D738
	public void OpenInsufficientDiamondsFromExchange(UIUGCHudInternalPurchaseExchangeController ctrl, EInsufficientDiamondsGotoType type, int needGems) { }

	// RVA: 0x459F238 Offset: 0x459F238 VA: 0x459F238
	public void RecordLastPurchasedDiamondProduct(string productIdentifier) { }

	// RVA: 0x459F2A8 Offset: 0x459F2A8 VA: 0x459F2A8
	public bool IsRepeatedDiamondProduct(string productIdentifier) { }

	// RVA: 0x459F338 Offset: 0x459F338 VA: 0x459F338
	public void DebugInit(int gemsCount, int ugcCurrencyCount) { }

	// RVA: 0x459E73C Offset: 0x459E73C VA: 0x459E73C
	internal IUGCCommerceIAPService get_CurrentService() { }

	// RVA: 0x459AB3C Offset: 0x459AB3C VA: 0x459AB3C
	public void NotifyStoreDataChanged() { }

	// RVA: 0x459C68C Offset: 0x459C68C VA: 0x459C68C
	public void SendRefreshStoreDataRequest() { }

	// RVA: 0x459C4A0 Offset: 0x459C4A0 VA: 0x459C4A0
	public void SendRefreshTokenCountRequest() { }

	// RVA: 0x459CFFC Offset: 0x459CFFC VA: 0x459CFFC
	public void SendExchangeUGCTokensRequest(uint gems, uint itemTokens, string itemCode, Action successCallback) { }

	// RVA: 0x459CA38 Offset: 0x459CA38 VA: 0x459CA38
	public void SendPurchaseRequest(WorkshopProductInfo info, uint count, uint price) { }

	// RVA: 0x459F43C Offset: 0x459F43C VA: 0x459F43C
	private void RecordPurchaseSuccessLog() { }

	// RVA: 0x459AF34 Offset: 0x459AF34 VA: 0x459AF34
	internal void ShowPurchaseErrorMessage(string errorMessage) { }

	// RVA: 0x459F560 Offset: 0x459F560 VA: 0x459F560
	private void UpdateStoreItemPurchaseTimes(string productId, uint accountPurchaseTimes) { }

	// RVA: 0x459AE00 Offset: 0x459AE00 VA: 0x459AE00
	public void SendPurchaseEventToGS(uint status, ulong transID, string itemCode, uint count = 0) { }

	// RVA: 0x459F740 Offset: 0x459F740 VA: 0x459F740
	public void OpenPremiumStore() { }

	// RVA: 0x459F850 Offset: 0x459F850 VA: 0x459F850
	public void OpenPremiumPurchase(string itemCode, int count) { }

	// RVA: 0x459B0D0 Offset: 0x459B0D0 VA: 0x459B0D0
	public void ShowPurchaseRewardWindow(WorkshopProductInfo data, uint count = 1) { }

	// RVA: 0x459FB80 Offset: 0x459FB80 VA: 0x459FB80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x459FC40 Offset: 0x459FC40 VA: 0x459FC40
	private void <SendRefreshStoreDataRequest>b__61_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x459FF60 Offset: 0x459FF60 VA: 0x459FF60
	private void <SendRefreshTokenCountRequest>b__62_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x45A00D8 Offset: 0x45A00D8 VA: 0x45A00D8
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x45A00E0 Offset: 0x45A00E0 VA: 0x45A00E0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal enum EUGCEnvironment // TypeDefIndex: 25083
{

	// Fields
	public int value__; // 0x0
	public const UIModelUGCCommerceIAP.EUGCEnvironment Release = 0;
	public const UIModelUGCCommerceIAP.EUGCEnvironment Debug = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25084
{

	// Fields
	public static readonly UIModelUGCCommerceIAP.<>c <>9; // 0x0
	public static Comparison<WorkshopProductInfo> <>9__61_1; // 0x8

	// Methods

	// RVA: 0x45A01E0 Offset: 0x45A01E0 VA: 0x45A01E0
	private static void .cctor() { }

	// RVA: 0x45A0244 Offset: 0x45A0244 VA: 0x45A0244
	public void .ctor() { }

	// RVA: 0x45A024C Offset: 0x45A024C VA: 0x45A024C
	internal int <SendRefreshStoreDataRequest>b__61_1(WorkshopProductInfo a, WorkshopProductInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 25085
{

	// Fields
	public UIUGCHudInternalPurchaseExchangeController ctrl; // 0x10

	// Methods

	// RVA: 0x45A0274 Offset: 0x45A0274 VA: 0x45A0274
	public void .ctor() { }

	// RVA: 0x45A027C Offset: 0x45A027C VA: 0x45A027C
	internal void <OpenInsufficientDiamondsFromExchange>b__0(bool fromTopup) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass63_0 // TypeDefIndex: 25086
{

	// Fields
	public UIModelUGCCommerceIAP <>4__this; // 0x10
	public Action successCallback; // 0x18
	public string itemCode; // 0x20

	// Methods

	// RVA: 0x45A0364 Offset: 0x45A0364 VA: 0x45A0364
	public void .ctor() { }

	// RVA: 0x45A036C Offset: 0x45A036C VA: 0x45A036C
	internal void <SendExchangeUGCTokensRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 25087
{

	// Fields
	public WorkshopProductInfo info; // 0x10
	public UIModelUGCCommerceIAP <>4__this; // 0x18
	public uint count; // 0x20

	// Methods

	// RVA: 0x45A0568 Offset: 0x45A0568 VA: 0x45A0568
	public void .ctor() { }

	// RVA: 0x45A0570 Offset: 0x45A0570 VA: 0x45A0570
	internal void <SendPurchaseRequest>b__0(HttpErrorCode errorCode, object res) { }
}
