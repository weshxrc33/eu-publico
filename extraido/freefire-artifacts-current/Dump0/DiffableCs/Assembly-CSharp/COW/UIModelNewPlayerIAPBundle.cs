// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNewPlayerIAPBundle : UIBaseModel // TypeDefIndex: 24928
{

	// Fields
	public const uint PropID_Available = 2;
	public const uint PropID_Unavailable = 4;
	public const uint PropID_IAPResult = 8;
	public const uint PropID_GotBundle = 16;
	public const uint PropID_Pending = 32;
	public const uint PropID_ProductUpdate = 64;
	public const uint PropID_DiamondExchanging = 128;
	public const uint PropID_DiamondPurchaseFail = 256;
	public const uint PropID_DiamondGotBundle = 512;
	private IAPBundleStoreData _PendingIAPBundle; // 0x20
	private IAPInfoItem m_NewPlayerIAPInfo; // 0x28
	private uint m_NewBieBundleStoreId; // 0x30
	[CompilerGenerated]
	private UIModelNewPlayerIAPBundle.State <CurrentNewPlayerBundlePurchaseState>k__BackingField; // 0x34

	// Properties
	public UIModelNewPlayerIAPBundle.State CurrentNewPlayerBundlePurchaseState { get; set; }
	public uint NewBieBundleStoreId { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4556F68 Offset: 0x4556F68 VA: 0x4556F68
	public UIModelNewPlayerIAPBundle.State get_CurrentNewPlayerBundlePurchaseState() { }

	[CompilerGenerated]
	// RVA: 0x4556F70 Offset: 0x4556F70 VA: 0x4556F70
	private void set_CurrentNewPlayerBundlePurchaseState(UIModelNewPlayerIAPBundle.State value) { }

	// RVA: 0x4556F78 Offset: 0x4556F78 VA: 0x4556F78
	public uint get_NewBieBundleStoreId() { }

	// RVA: 0x4556FD0 Offset: 0x4556FD0 VA: 0x4556FD0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4557030 Offset: 0x4557030 VA: 0x4557030 Slot: 4
	public override void Init() { }

	// RVA: 0x4557094 Offset: 0x4557094 VA: 0x4557094 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x455710C Offset: 0x455710C VA: 0x455710C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4557190 Offset: 0x4557190 VA: 0x4557190
	public void InitAfterLogin() { }

	// RVA: 0x4557308 Offset: 0x4557308 VA: 0x4557308
	public ulong GetEndTime() { }

	// RVA: 0x4557380 Offset: 0x4557380 VA: 0x4557380
	public bool IsNewPlayerBundleVisible() { }

	// RVA: 0x455751C Offset: 0x455751C VA: 0x455751C
	public bool IsNewPlayerBundlePurchasable() { }

	// RVA: 0x45574BC Offset: 0x45574BC VA: 0x45574BC
	public int CurNewPlayerBundleStoreID() { }

	// RVA: 0x4557648 Offset: 0x4557648 VA: 0x4557648
	public bool CanPurchaseNewPlayerBundle() { }

	// RVA: 0x4557714 Offset: 0x4557714 VA: 0x4557714
	public IAPBundleStoreData CurNewPlayerBundleStore() { }

	// RVA: 0x4557808 Offset: 0x4557808 VA: 0x4557808
	public void ChangeNewPlayerBundlePurchaseState(UIModelNewPlayerIAPBundle.State next) { }

	// RVA: 0x4557D2C Offset: 0x4557D2C VA: 0x4557D2C
	public void ProcessNewbieBundleDesc(NewbieBundleDesc desc) { }

	// RVA: 0x4557D94 Offset: 0x4557D94 VA: 0x4557D94
	public void Purchase(IAPBundleStoreData data) { }

	// RVA: 0x455845C Offset: 0x455845C VA: 0x455845C
	public void OnPurchased(bool success, string productIdentifier, int rebateId) { }

	// RVA: 0x45589B4 Offset: 0x45589B4 VA: 0x45589B4
	public void RequestPurchase() { }

	// RVA: 0x4558CEC Offset: 0x4558CEC VA: 0x4558CEC
	public void OnIAPBundleResponse(HttpErrorCode errorCode, CSGetAccountIAPInfoRes response) { }

	// RVA: 0x4559400 Offset: 0x4559400 VA: 0x4559400
	private void OnPurchaseResponse(HttpErrorCode errorCode, object response) { }

	// RVA: 0x45596FC Offset: 0x45596FC VA: 0x45596FC
	public void RequestDiamondPurchase(IAPBundleStoreData data) { }

	// RVA: 0x4559A28 Offset: 0x4559A28 VA: 0x4559A28
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4559AB0 Offset: 0x4559AB0 VA: 0x4559AB0
	private void <RequestDiamondPurchase>b__37_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4559AC4 Offset: 0x4559AC4 VA: 0x4559AC4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4559ACC Offset: 0x4559ACC VA: 0x4559ACC
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4559AD4 Offset: 0x4559AD4 VA: 0x4559AD4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum State // TypeDefIndex: 24923
{

	// Fields
	public int value__; // 0x0
	public const UIModelNewPlayerIAPBundle.State NotLoaded = 0;
	public const UIModelNewPlayerIAPBundle.State Loading = 1;
	public const UIModelNewPlayerIAPBundle.State Purchasable = 2;
	public const UIModelNewPlayerIAPBundle.State NotPurchasable = 3;
	public const UIModelNewPlayerIAPBundle.State Paying = 4;
	public const UIModelNewPlayerIAPBundle.State Exchanging = 5;
	public const UIModelNewPlayerIAPBundle.State Pending = 6;
	public const UIModelNewPlayerIAPBundle.State DiamondExchanging = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class NewPlayerBundlesDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 24925
{

	// Fields
	private static UIModelNewPlayerIAPBundle.NewPlayerBundlesDelegate _I; // 0x0

	// Properties
	public static UIModelNewPlayerIAPBundle.NewPlayerBundlesDelegate I { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x4557240 Offset: 0x4557240 VA: 0x4557240
	public static UIModelNewPlayerIAPBundle.NewPlayerBundlesDelegate get_I() { }

	// RVA: 0x4559AE4 Offset: 0x4559AE4 VA: 0x4559AE4 Slot: 4
	public override string get_Name() { }

	// RVA: 0x4559B6C Offset: 0x4559B6C VA: 0x4559B6C Slot: 13
	public override void OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] results) { }

	// RVA: 0x4559DD0 Offset: 0x4559DD0 VA: 0x4559DD0 Slot: 19
	public override void OnProductsUpdated(string task, bool result, string[] productIdentifiers) { }

	// RVA: 0x4559F20 Offset: 0x4559F20 VA: 0x4559F20 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x4559ADC Offset: 0x4559ADC VA: 0x4559ADC
	public void .ctor() { }

	// RVA: 0x455A034 Offset: 0x455A034 VA: 0x455A034
	public void <>iFixBaseProxy_OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] P0) { }

	// RVA: 0x455A03C Offset: 0x455A03C VA: 0x455A03C
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x455A044 Offset: 0x455A044 VA: 0x455A044
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 24924
{

	// Fields
	public string purchasableProductIdentifier; // 0x10

	// Methods

	// RVA: 0x4559DC8 Offset: 0x4559DC8 VA: 0x4559DC8
	public void .ctor() { }

	// RVA: 0x455A04C Offset: 0x455A04C VA: 0x455A04C
	internal bool <OnScannedAndCleared>b__0(PayUtility.PaymentDelegate.ScanAndClearResult r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24926
{

	// Fields
	public static readonly UIModelNewPlayerIAPBundle.<>c <>9; // 0x0
	public static Predicate<IAPInfoItem> <>9__35_0; // 0x8

	// Methods

	// RVA: 0x455A06C Offset: 0x455A06C VA: 0x455A06C
	private static void .cctor() { }

	// RVA: 0x455A0D0 Offset: 0x455A0D0 VA: 0x455A0D0
	public void .ctor() { }

	// RVA: 0x455A0D8 Offset: 0x455A0D8 VA: 0x455A0D8
	internal bool <OnIAPBundleResponse>b__35_0(IAPInfoItem temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 24927
{

	// Fields
	public UIModelNewPlayerIAPBundle <>4__this; // 0x10
	public string productIdentifier; // 0x18
	public int rebateID; // 0x20

	// Methods

	// RVA: 0x4558454 Offset: 0x4558454 VA: 0x4558454
	public void .ctor() { }

	// RVA: 0x455A0F8 Offset: 0x455A0F8 VA: 0x455A0F8
	internal void <Purchase>b__0(bool purchasing, string product, long rebateId) { }
}
