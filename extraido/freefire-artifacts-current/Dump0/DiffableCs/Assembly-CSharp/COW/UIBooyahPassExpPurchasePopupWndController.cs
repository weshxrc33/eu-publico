// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPassExpPurchasePopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16009
{

	// Fields
	private const string PERCENT_OFF_FORMAT_STRING = "-{0}%";
	private const string POPUP_WND_TITLE = "ExpPurchasePopupWnd";
	private const string LEVEL_PURCHASE_CONFIRM_POPUP_TITLE = "LevelPurchaseConfirmPopupWnd";
	private const string LEVEL_PACKAGE_PURCHASE_CONFIRM_POPUP_TITLE = "LevelPackagePurchaseConfirmPopupWnd";
	private const uint LEVEL_TO_PURCHASE_MIN = 1;
	private const uint LEVEL_TO_PURCHASE_MAX = 299;
	private uint m_LevelToPurchase; // 0xF0
	private uint m_LevelPurchaseFinalPrice; // 0xF4
	private uint m_LevelPackagePurchaseFinalPrice; // 0xF8
	private int m_DefaultRewardEasyListColumn; // 0xFC
	private UIBooyahPassExpPurchasePopupWndView m_View; // 0x100
	private UIModelBooyahPass m_Model; // 0x108
	private readonly List<BaseItemInfo> m_TmpRewardItemInfoList; // 0x110
	private readonly List<BooyahPassBaseItemData> m_TmpBooyahPassBaseItemList; // 0x118

	// Properties
	private bool IsLevelPackageAvailable { get; }
	private bool IsLevelPackagePurchaseLimited { get; }
	private uint LevelToPurchase { get; set; }

	// Methods

	// RVA: 0x1BAAC44 Offset: 0x1BAAC44 VA: 0x1BAAC44
	private bool get_IsLevelPackageAvailable() { }

	// RVA: 0x1BAACA4 Offset: 0x1BAACA4 VA: 0x1BAACA4
	private bool get_IsLevelPackagePurchaseLimited() { }

	// RVA: 0x1BAAD04 Offset: 0x1BAAD04 VA: 0x1BAAD04
	private uint get_LevelToPurchase() { }

	// RVA: 0x1BAAD5C Offset: 0x1BAAD5C VA: 0x1BAAD5C
	private void set_LevelToPurchase(uint value) { }

	// RVA: 0x1BAAE54 Offset: 0x1BAAE54 VA: 0x1BAAE54
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BAAEF8 Offset: 0x1BAAEF8 VA: 0x1BAAEF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BAB13C Offset: 0x1BAB13C VA: 0x1BAB13C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1BABBF8 Offset: 0x1BABBF8 VA: 0x1BABBF8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1BAC14C Offset: 0x1BAC14C VA: 0x1BAC14C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1BAB210 Offset: 0x1BAB210 VA: 0x1BAB210
	private void PrepareLayout() { }

	// RVA: 0x1BAB5CC Offset: 0x1BAB5CC VA: 0x1BAB5CC
	private void PrepareCommonDiamondPurchaseButtons() { }

	// RVA: 0x1BAB4C8 Offset: 0x1BAB4C8 VA: 0x1BAB4C8
	private void PrepareEasyList() { }

	// RVA: 0x1BAB634 Offset: 0x1BAB634 VA: 0x1BAB634
	private void PrepareCDN() { }

	// RVA: 0x1BAC3E4 Offset: 0x1BAC3E4 VA: 0x1BAC3E4
	private void RefreshStepper() { }

	// RVA: 0x1BAC594 Offset: 0x1BAC594 VA: 0x1BAC594
	private void RefreshRewardEasyListAndRewardCount() { }

	// RVA: 0x1BACAA8 Offset: 0x1BACAA8 VA: 0x1BACAA8
	private void RefreshLevelPackageRewardEasyListAndRewardCount() { }

	// RVA: 0x1BABDA0 Offset: 0x1BABDA0 VA: 0x1BABDA0
	private void RefreshLevelPurchaseButton() { }

	// RVA: 0x1BAD248 Offset: 0x1BAD248 VA: 0x1BAD248
	private void RefreshPrimeGemsBtnIcon(UISprite icon, uint gemPrice) { }

	// RVA: 0x1BAD3FC Offset: 0x1BAD3FC VA: 0x1BAD3FC
	private void RefreshLevelPackageTitle() { }

	// RVA: 0x1BAD588 Offset: 0x1BAD588 VA: 0x1BAD588
	private void RefreshLevelPackageLimitLabel() { }

	// RVA: 0x1BABFE0 Offset: 0x1BABFE0 VA: 0x1BABFE0
	private void RefreshLevelPackagePurchaseButton() { }

	// RVA: 0x1BABAD0 Offset: 0x1BABAD0 VA: 0x1BABAD0
	private void RefreshLevelPurchaseContent() { }

	// RVA: 0x1BABB38 Offset: 0x1BABB38 VA: 0x1BABB38
	private void RefreshLevelPackagePurchaseContent() { }

	// RVA: 0x1BADB48 Offset: 0x1BADB48 VA: 0x1BADB48
	private static uint GetDiscountPercentage(uint originalPrice, uint discountPrice) { }

	// RVA: 0x1BAC200 Offset: 0x1BAC200 VA: 0x1BAC200
	private void SetLevelPurchaseBtnEnable(bool enable) { }

	// RVA: 0x1BAC2D8 Offset: 0x1BAC2D8 VA: 0x1BAC2D8
	private void SetLevelPackagePurchaseBtnEnable(bool enable) { }

	// RVA: 0x1BACF94 Offset: 0x1BACF94 VA: 0x1BACF94
	private void SetLevelPurchasePrice(uint originalPrice, uint discountPrice) { }

	// RVA: 0x1BAD894 Offset: 0x1BAD894 VA: 0x1BAD894
	private void SetLevelPackagePurchasePrice(uint originalPrice, uint discountPrice) { }

	// RVA: 0x1BAADEC Offset: 0x1BAADEC VA: 0x1BAADEC
	private void OnLevelToPurchaseChanged() { }

	// RVA: 0x1BADC38 Offset: 0x1BADC38 VA: 0x1BADC38
	private void OnLevelPurchasePopupConfirmBtnClick() { }

	// RVA: 0x1BADEAC Offset: 0x1BADEAC VA: 0x1BADEAC
	private void OnLevelPackagePopupConfirmBtnClick() { }

	// RVA: 0x1BAE180 Offset: 0x1BAE180 VA: 0x1BAE180
	private void OnLevelPurchaseBtnClick() { }

	// RVA: 0x1BAE6A0 Offset: 0x1BAE6A0 VA: 0x1BAE6A0
	private void OnLevelPackagePurchaseBtnClick() { }

	// RVA: 0x1BAEC2C Offset: 0x1BAEC2C VA: 0x1BAEC2C
	private void OnCloseBtnClick() { }

	// RVA: 0x1BAED68 Offset: 0x1BAED68 VA: 0x1BAED68
	private void OnLevelPurchaseConfirmCloseBtnClick() { }

	// RVA: 0x1BAEEA4 Offset: 0x1BAEEA4 VA: 0x1BAEEA4
	private void OnLevelPackagePurchaseConfirmCloseBtnClick() { }

	// RVA: 0x1BAB758 Offset: 0x1BAB758 VA: 0x1BAB758
	private void AddEventDelegate() { }

	// RVA: 0x1BAEFE0 Offset: 0x1BAEFE0 VA: 0x1BAEFE0
	public void SetLevelToPurchase(uint levelToPurchase) { }

	// RVA: 0x1BAF090 Offset: 0x1BAF090 VA: 0x1BAF090
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1BAF178 Offset: 0x1BAF178 VA: 0x1BAF178
	private void <AddEventDelegate>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x1BAF24C Offset: 0x1BAF24C VA: 0x1BAF24C
	private void <AddEventDelegate>b__54_1() { }

	[CompilerGenerated]
	// RVA: 0x1BAF320 Offset: 0x1BAF320 VA: 0x1BAF320
	private void <AddEventDelegate>b__54_2() { }

	// RVA: 0x1BAF3F4 Offset: 0x1BAF3F4 VA: 0x1BAF3F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BAF3FC Offset: 0x1BAF3FC VA: 0x1BAF3FC
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RewardEasyListImpl : IEasyList // TypeDefIndex: 16008
{

	// Fields
	private readonly UIBooyahPassExpPurchasePopupWndController m_ParentCtrl; // 0x10

	// Methods

	// RVA: 0x1BAC3B0 Offset: 0x1BAC3B0 VA: 0x1BAC3B0
	public void .ctor(UIBooyahPassExpPurchasePopupWndController parentCtrl) { }

	// RVA: 0x1BAF404 Offset: 0x1BAF404 VA: 0x1BAF404 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1BAF500 Offset: 0x1BAF500 VA: 0x1BAF500 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}
