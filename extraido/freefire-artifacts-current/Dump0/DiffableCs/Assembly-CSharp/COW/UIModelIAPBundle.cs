// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelIAPBundle : UIBaseModel // TypeDefIndex: 26182
{

	// Fields
	public const uint PropID_Available = 2;
	public const uint PropID_Unavailable = 4;
	public const uint PropID_IAPResult = 8;
	public const uint PropID_GotBundle = 16;
	public const uint PropID_Pending = 32;
	public const uint PropID_DiamondExchanging = 64;
	public const uint PropID_DiamondPurchaseFail = 128;
	public const uint PropID_ProductUpdate = 256;
	public const uint PropID_DiamondGotBundle = 512;
	private int m_CurrentStoreID; // 0x1C
	private ulong m_EndTime_S; // 0x20
	private string m_Slogan; // 0x28
	private Dictionary<int, IAPInfoItem> m_DictStoreIdToIAPInfoItem; // 0x30
	private List<int> m_CurrentStoreIDList; // 0x38
	private bool m_NeedRequestIAPBundleInGame; // 0x40
	[CompilerGenerated]
	private UIModelIAPBundle.State <CurrentState>k__BackingField; // 0x44
	private string m_PendingRevokeProductId; // 0x48
	private List<IAPBundleStoreData> m_IAPBundleStoreDatas; // 0x50
	private ClientStoreDesc m_IAPBundleClientStoreDesc; // 0x58
	private bool m_DeepLink; // 0x60
	private IAPBundleStoreData _PendingIAPBundle; // 0x68
	private const string PLAYER_PREFS_KEY_IAP_BUNDLE = "IAPBundleEndTime";
	private const string HAS_AUTODOWNLOAD_ITEM = "HAS_AUTODOWNLOAD_ITEM";

	// Properties
	public UIModelIAPBundle.State CurrentState { get; set; }
	public string PendingRevokeProductId { get; }
	public bool NeedRequestIAPBundleInGame { get; set; }
	public ClientStoreDesc IAPBundleClientStoreDesc { get; }
	public string Slogan { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x494F7F4 Offset: 0x494F7F4 VA: 0x494F7F4
	public UIModelIAPBundle.State get_CurrentState() { }

	[CompilerGenerated]
	// RVA: 0x494F7FC Offset: 0x494F7FC VA: 0x494F7FC
	private void set_CurrentState(UIModelIAPBundle.State value) { }

	// RVA: 0x494F804 Offset: 0x494F804 VA: 0x494F804
	public string get_PendingRevokeProductId() { }

	// RVA: 0x494F864 Offset: 0x494F864 VA: 0x494F864
	public bool get_NeedRequestIAPBundleInGame() { }

	// RVA: 0x494F8C4 Offset: 0x494F8C4 VA: 0x494F8C4
	public void set_NeedRequestIAPBundleInGame(bool value) { }

	// RVA: 0x494F924 Offset: 0x494F924 VA: 0x494F924
	public ClientStoreDesc get_IAPBundleClientStoreDesc() { }

	// RVA: 0x494F97C Offset: 0x494F97C VA: 0x494F97C
	public void InitAfterLogin() { }

	// RVA: 0x495045C Offset: 0x495045C VA: 0x495045C
	public List<IAPBundleStoreData> GetIAPBundleStoreDataLists() { }

	// RVA: 0x49504BC Offset: 0x49504BC VA: 0x49504BC
	public IAPBundleStoreData GetIAPBundleStoreData(uint bundelStoreId) { }

	// RVA: 0x49505DC Offset: 0x49505DC VA: 0x49505DC Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x495064C Offset: 0x495064C VA: 0x495064C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x49507B0 Offset: 0x49507B0 VA: 0x49507B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x495039C Offset: 0x495039C VA: 0x495039C
	public bool ReviewMode() { }

	// RVA: 0x4950240 Offset: 0x4950240 VA: 0x4950240
	public bool AllPurchasable() { }

	// RVA: 0x4950810 Offset: 0x4950810 VA: 0x4950810
	public EStoreType GetCurBundleStoreType() { }

	// RVA: 0x4950910 Offset: 0x4950910 VA: 0x4950910
	public bool ExistStoreType(EStoreType storeType) { }

	// RVA: 0x4950F20 Offset: 0x4950F20 VA: 0x4950F20
	public EStoreType GetStoreTypeByStoreId(uint storeId) { }

	[IDTag(1)]
	// RVA: 0x4950F90 Offset: 0x4950F90 VA: 0x4950F90
	public bool IsVisible() { }

	// RVA: 0x4951248 Offset: 0x4951248 VA: 0x4951248
	public bool IsExistVisible() { }

	[IDTag(0)]
	// RVA: 0x49513E4 Offset: 0x49513E4 VA: 0x49513E4
	public bool IsVisible(uint storeId) { }

	[IDTag(1)]
	// RVA: 0x4951834 Offset: 0x4951834 VA: 0x4951834
	public bool IsPurchasable() { }

	// RVA: 0x49519B0 Offset: 0x49519B0 VA: 0x49519B0
	public bool IsExistPurchasable() { }

	// RVA: 0x4951D08 Offset: 0x4951D08 VA: 0x4951D08
	public bool IsExistVisibleWithRevokeSwitch() { }

	// RVA: 0x4951E50 Offset: 0x4951E50 VA: 0x4951E50
	public bool IsAllNotPurchasable() { }

	[IDTag(0)]
	// RVA: 0x4951B4C Offset: 0x4951B4C VA: 0x4951B4C
	public bool IsPurchasable(uint storeId) { }

	// RVA: 0x49511F0 Offset: 0x49511F0 VA: 0x49511F0
	public int CurrentIAPBundleStoreID() { }

	// RVA: 0x4950874 Offset: 0x4950874 VA: 0x4950874
	public IAPBundleStoreData CurrentIAPBundleStore() { }

	// RVA: 0x4951FF0 Offset: 0x4951FF0 VA: 0x4951FF0
	public ulong PurchaseEnd_S() { }

	// RVA: 0x4952064 Offset: 0x4952064 VA: 0x4952064
	public ulong EndTime_S() { }

	// RVA: 0x49520BC Offset: 0x49520BC VA: 0x49520BC
	public string get_Slogan() { }

	// RVA: 0x495211C Offset: 0x495211C VA: 0x495211C
	public int PurchaseCountdown_S() { }

	// RVA: 0x49521C4 Offset: 0x49521C4 VA: 0x49521C4
	public void OnDeepLinked() { }

	// RVA: 0x495229C Offset: 0x495229C VA: 0x495229C
	public void GotoState(UIModelIAPBundle.State next) { }

	// RVA: 0x49529F0 Offset: 0x49529F0 VA: 0x49529F0
	private bool CheckPurchaseValid(uint storeId) { }

	// RVA: 0x4952E0C Offset: 0x4952E0C VA: 0x4952E0C
	public void Purchase(IAPBundleStoreData data) { }

	// RVA: 0x4953228 Offset: 0x4953228 VA: 0x4953228
	private void OnPurchased(bool success, string productIdentifier, int rebateId) { }

	// RVA: 0x4953F34 Offset: 0x4953F34 VA: 0x4953F34
	public void RequestIAPBundle(LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4954208 Offset: 0x4954208 VA: 0x4954208
	public void RequestRevokeIAPStatus(uint storeId) { }

	// RVA: 0x49545A0 Offset: 0x49545A0 VA: 0x49545A0
	private void OnRevokeIAPStatusResponse(HttpErrorCode errorCode, object response) { }

	// RVA: 0x4954D3C Offset: 0x4954D3C VA: 0x4954D3C
	private void OnIAPBundleResponse(HttpErrorCode errorCode, object response) { }

	// RVA: 0x49548B4 Offset: 0x49548B4 VA: 0x49548B4
	private void ProcessIAPInfoList(List<IAPInfoItem> iapInfoList) { }

	// RVA: 0x4954C70 Offset: 0x4954C70 VA: 0x4954C70
	private void RefreshIAPBundleStateProductState(out bool shouldNotify) { }

	// RVA: 0x495603C Offset: 0x495603C VA: 0x495603C
	private void UpdateProductsInDemand() { }

	// RVA: 0x4953AD0 Offset: 0x4953AD0 VA: 0x4953AD0
	private void RequestPurchase() { }

	// RVA: 0x49564CC Offset: 0x49564CC VA: 0x49564CC
	private bool RequestPurchaseForRecommitted(int[] recommittedProductIDs, int pendingProductID) { }

	// RVA: 0x4956A98 Offset: 0x4956A98 VA: 0x4956A98
	public void RequestDiamondPurchase(IAPBundleStoreData data) { }

	// RVA: 0x4956DC4 Offset: 0x4956DC4 VA: 0x4956DC4
	public void OnReceivedPurchasedBundle(CSIAPPurchaseRes response) { }

	// RVA: 0x4957090 Offset: 0x4957090 VA: 0x4957090
	public string GetNotifyText() { }

	// RVA: 0x4952868 Offset: 0x4952868 VA: 0x4952868
	public bool GetIsFirstTime() { }

	// RVA: 0x495763C Offset: 0x495763C VA: 0x495763C
	public void SetIsFirstTime(bool isFirstTime) { }

	// RVA: 0x4957770 Offset: 0x4957770 VA: 0x4957770
	public void ProcessIAPBundleStoreDesc(CSGetIAPStoreDescRes res) { }

	// RVA: 0x4950B04 Offset: 0x4950B04 VA: 0x4950B04
	public List<int> GetCurrentIAPBundleStoreIDList() { }

	// RVA: 0x4955860 Offset: 0x4955860 VA: 0x4955860
	private bool CheckHasStoreData(uint storeID) { }

	// RVA: 0x49574A0 Offset: 0x49574A0 VA: 0x49574A0
	public bool IsExistValidStoreData() { }

	// RVA: 0x4955D88 Offset: 0x4955D88 VA: 0x4955D88
	private bool CheckAndCachePendingIAPBundle() { }

	// RVA: 0x4957B6C Offset: 0x4957B6C VA: 0x4957B6C
	public bool ProcessCachedPendingPurchaseResults() { }

	// RVA: 0x49587E4 Offset: 0x49587E4 VA: 0x49587E4
	public void ExecutePendingPurchaseClearAndRevoke(string pendingProductId) { }

	// RVA: 0x4955A30 Offset: 0x4955A30 VA: 0x4955A30
	private bool CheckHasNotPurchasableIAPBundle() { }

	// RVA: 0x4957A3C Offset: 0x4957A3C VA: 0x4957A3C
	private bool CheckStoreIdValid(uint storeID) { }

	// RVA: 0x4955BD0 Offset: 0x4955BD0 VA: 0x4955BD0
	private bool CheckNoValidStoreId() { }

	// RVA: 0x4953E78 Offset: 0x4953E78 VA: 0x4953E78
	public IAPInfoItem GetIAPInfoItemByStoreId(uint storeId) { }

	// RVA: 0x4958DF8 Offset: 0x4958DF8 VA: 0x4958DF8
	public BaseItemInfo GetPriorityItemInfoInBundle(List<BundleShowData> bundleShowDataList) { }

	// RVA: 0x4958ED8 Offset: 0x4958ED8 VA: 0x4958ED8
	private BaseItemInfo GetPreviewItemPriority(List<BundleShowData> bundleShowDataList) { }

	// RVA: 0x495918C Offset: 0x495918C VA: 0x495918C
	private BaseItemInfo GetGemsPriority(List<BundleShowData> bundleShowDataList) { }

	// RVA: 0x495937C Offset: 0x495937C VA: 0x495937C
	private BaseItemInfo GetNormalItemPriority(List<BundleShowData> bundleShowDataList) { }

	// RVA: 0x4959A38 Offset: 0x4959A38 VA: 0x4959A38
	public bool CanAutoDownload() { }

	// RVA: 0x4959BCC Offset: 0x4959BCC VA: 0x4959BCC
	public void GetItemNeedDownLoad(List<uint> itemIds, uint storeId) { }

	// RVA: 0x495A158 Offset: 0x495A158 VA: 0x495A158
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x495A2B8 Offset: 0x495A2B8 VA: 0x495A2B8
	private void <RequestPurchase>b__70_0(HttpErrorCode errorCode, object response) { }

	[CompilerGenerated]
	// RVA: 0x495A58C Offset: 0x495A58C VA: 0x495A58C
	private void <RequestDiamondPurchase>b__72_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x495A5B0 Offset: 0x495A5B0 VA: 0x495A5B0
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x495A5B8 Offset: 0x495A5B8 VA: 0x495A5B8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum State // TypeDefIndex: 26174
{

	// Fields
	public int value__; // 0x0
	public const UIModelIAPBundle.State NotLoaded = 0;
	public const UIModelIAPBundle.State Loading = 1;
	public const UIModelIAPBundle.State Purchasable = 2;
	public const UIModelIAPBundle.State NotPurchasable = 3;
	public const UIModelIAPBundle.State Paying = 4;
	public const UIModelIAPBundle.State Exchanging = 5;
	public const UIModelIAPBundle.State Pending = 6;
	public const UIModelIAPBundle.State DiamondExchanging = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class NormalItemInfo // TypeDefIndex: 26175
{

	// Fields
	public BundleShowData Item; // 0x10
	public int Index; // 0x18
	public int Rare; // 0x1C

	// Methods

	// RVA: 0x4959B84 Offset: 0x4959B84 VA: 0x4959B84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IAPBundlesDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 26177
{

	// Fields
	private static UIModelIAPBundle.IAPBundlesDelegate _I; // 0x0

	// Properties
	public static UIModelIAPBundle.IAPBundlesDelegate I { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x4950178 Offset: 0x4950178 VA: 0x4950178
	public static UIModelIAPBundle.IAPBundlesDelegate get_I() { }

	// RVA: 0x495A5C8 Offset: 0x495A5C8 VA: 0x495A5C8 Slot: 4
	public override string get_Name() { }

	// RVA: 0x495A650 Offset: 0x495A650 VA: 0x495A650 Slot: 13
	public override void OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] results) { }

	// RVA: 0x495AA1C Offset: 0x495AA1C VA: 0x495AA1C Slot: 15
	public override bool OnPendingPurchasesScanned(PayUtility.PaymentDelegate.PendingPurchaseResult[] results) { }

	// RVA: 0x495AAF0 Offset: 0x495AAF0 VA: 0x495AAF0 Slot: 19
	public override void OnProductsUpdated(string task, bool result, string[] productIdentifiers) { }

	// RVA: 0x495AC40 Offset: 0x495AC40 VA: 0x495AC40 Slot: 26
	public override bool PaymentAfterRecommitted(int pendingProduct, int[] recommittedProducts) { }

	// RVA: 0x495AD14 Offset: 0x495AD14 VA: 0x495AD14 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x495AE28 Offset: 0x495AE28 VA: 0x495AE28 Slot: 27
	public override bool CheckContinuePaymentAfterPendingPurchase(int pendingProduct) { }

	// RVA: 0x495AE8C Offset: 0x495AE8C VA: 0x495AE8C Slot: 29
	public override bool CanContinuePaymentWhenPending(int productId) { }

	// RVA: 0x495B1AC Offset: 0x495B1AC VA: 0x495B1AC Slot: 28
	public override bool ShowCustomPaymentFailure(int pendingProductId, bool needRevokePendingPurchase, Action CancelPaymentAction) { }

	// RVA: 0x495A5C0 Offset: 0x495A5C0 VA: 0x495A5C0
	public void .ctor() { }

	// RVA: 0x495B5F0 Offset: 0x495B5F0 VA: 0x495B5F0
	public void <>iFixBaseProxy_OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] P0) { }

	// RVA: 0x495B5F8 Offset: 0x495B5F8 VA: 0x495B5F8
	public bool <>iFixBaseProxy_OnPendingPurchasesScanned(PayUtility.PaymentDelegate.PendingPurchaseResult[] P0) { }

	// RVA: 0x495B600 Offset: 0x495B600 VA: 0x495B600
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x495B608 Offset: 0x495B608 VA: 0x495B608
	public bool <>iFixBaseProxy_PaymentAfterRecommitted(int P0, int[] P1) { }

	// RVA: 0x495B610 Offset: 0x495B610 VA: 0x495B610
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x495B618 Offset: 0x495B618 VA: 0x495B618
	public bool <>iFixBaseProxy_CheckContinuePaymentAfterPendingPurchase(int P0) { }

	// RVA: 0x495B620 Offset: 0x495B620 VA: 0x495B620
	public bool <>iFixBaseProxy_CanContinuePaymentWhenPending(int P0) { }

	// RVA: 0x495B628 Offset: 0x495B628 VA: 0x495B628
	public bool <>iFixBaseProxy_ShowCustomPaymentFailure(int P0, bool P1, Action P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 26176
{

	// Fields
	public string purchasableProductIdentifier; // 0x10

	// Methods

	// RVA: 0x495AA14 Offset: 0x495AA14 VA: 0x495AA14
	public void .ctor() { }

	// RVA: 0x495B630 Offset: 0x495B630 VA: 0x495B630
	internal bool <OnScannedAndCleared>b__0(PayUtility.PaymentDelegate.ScanAndClearResult r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26178
{

	// Fields
	public static readonly UIModelIAPBundle.<>c <>9; // 0x0
	public static Predicate<IAPInfoItem> <>9__67_0; // 0x8
	public static Action<HttpErrorCode, object> <>9__71_1; // 0x10
	public static Comparison<IAPInfoItem> <>9__79_0; // 0x18
	public static Comparison<UIModelIAPBundle.NormalItemInfo> <>9__93_0; // 0x20

	// Methods

	// RVA: 0x495B650 Offset: 0x495B650 VA: 0x495B650
	private static void .cctor() { }

	// RVA: 0x495B6B4 Offset: 0x495B6B4 VA: 0x495B6B4
	public void .ctor() { }

	// RVA: 0x495B6BC Offset: 0x495B6BC VA: 0x495B6BC
	internal bool <ProcessIAPInfoList>b__67_0(IAPInfoItem temp) { }

	// RVA: 0x495B6DC Offset: 0x495B6DC VA: 0x495B6DC
	internal void <RequestPurchaseForRecommitted>b__71_1(HttpErrorCode errorCode, object response) { }

	// RVA: 0x495B988 Offset: 0x495B988 VA: 0x495B988
	internal int <GetCurrentIAPBundleStoreIDList>b__79_0(IAPInfoItem a, IAPInfoItem b) { }

	// RVA: 0x495B9B4 Offset: 0x495B9B4 VA: 0x495B9B4
	internal int <GetNormalItemPriority>b__93_0(UIModelIAPBundle.NormalItemInfo a, UIModelIAPBundle.NormalItemInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 26179
{

	// Fields
	public uint bundelStoreId; // 0x10

	// Methods

	// RVA: 0x49505D4 Offset: 0x49505D4 VA: 0x49505D4
	public void .ctor() { }

	// RVA: 0x495BA0C Offset: 0x495BA0C VA: 0x495BA0C
	internal bool <GetIAPBundleStoreData>b__0(IAPBundleStoreData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 26180
{

	// Fields
	public UIModelIAPBundle <>4__this; // 0x10
	public string productIdentifier; // 0x18
	public int rebateID; // 0x20

	// Methods

	// RVA: 0x4953220 Offset: 0x4953220 VA: 0x4953220
	public void .ctor() { }

	// RVA: 0x495BA30 Offset: 0x495BA30 VA: 0x495BA30
	internal void <Purchase>b__0(bool purchasing, string product, long rebateId) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 26181
{

	// Fields
	public int[] recommittedProductIDs; // 0x10

	// Methods

	// RVA: 0x4956A90 Offset: 0x4956A90 VA: 0x4956A90
	public void .ctor() { }

	// RVA: 0x495BA70 Offset: 0x495BA70 VA: 0x495BA70
	internal bool <RequestPurchaseForRecommitted>b__0(IAPBundleStoreData datum) { }
}
