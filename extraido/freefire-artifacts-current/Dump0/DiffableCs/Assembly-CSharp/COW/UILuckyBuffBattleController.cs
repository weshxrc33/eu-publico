// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILuckyBuffBattleController : UIPreviewPopUpWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22661
{

	// Fields
	private UILuckyBuffBattleView m_View; // 0x118
	private UIModelPreVeteran m_Model; // 0x120
	private UIModelMall m_ModelMall; // 0x128
	private UIModelAvatar m_ModelAvatar; // 0x130
	private UIModelInventory m_ModelInventory; // 0x138
	private List<ExchangeStoreItemDesc> m_CurrentDataList; // 0x140
	private uint m_TeamUpTokenId; // 0x148
	private uint m_CurrentSelectedItem; // 0x14C
	private readonly string m_AutoAutoRecruitKey; // 0x150
	private bool m_IsExchangePurchaseSuccess; // 0x158
	private uint m_LastItemId; // 0x15C

	// Properties
	public uint CurrentSelectedItem { set; }

	// Methods

	// RVA: 0x3C02D14 Offset: 0x3C02D14 VA: 0x3C02D14
	public void set_CurrentSelectedItem(uint value) { }

	// RVA: 0x3C02D7C Offset: 0x3C02D7C VA: 0x3C02D7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C02E28 Offset: 0x3C02E28 VA: 0x3C02E28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C0364C Offset: 0x3C0364C VA: 0x3C0364C
	public void RequestTeamUpBufDesc() { }

	// RVA: 0x3C037F8 Offset: 0x3C037F8 VA: 0x3C037F8
	private bool IsEnableRegion() { }

	// RVA: 0x3C03518 Offset: 0x3C03518 VA: 0x3C03518
	private void InitToggle() { }

	// RVA: 0x3C03740 Offset: 0x3C03740 VA: 0x3C03740
	private void InitTeamUpTokenId() { }

	// RVA: 0x3C039E8 Offset: 0x3C039E8 VA: 0x3C039E8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3C040F0 Offset: 0x3C040F0 VA: 0x3C040F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C03394 Offset: 0x3C03394 VA: 0x3C03394
	private void SetBG(AdType adType) { }

	// RVA: 0x3C041B4 Offset: 0x3C041B4 VA: 0x3C041B4 Slot: 113
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C04654 Offset: 0x3C04654 VA: 0x3C04654 Slot: 114
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C04740 Offset: 0x3C04740 VA: 0x3C04740
	private void OnCloseBtnClick() { }

	// RVA: 0x3C04810 Offset: 0x3C04810 VA: 0x3C04810
	private void OnRecruitBtnClick() { }

	// RVA: 0x3C03AF4 Offset: 0x3C03AF4 VA: 0x3C03AF4
	private void UpdateFriendlyShopData() { }

	// RVA: 0x3C04D4C Offset: 0x3C04D4C VA: 0x3C04D4C
	private void RefreshViewData(List<ExchangeStoreItemDesc> dataList) { }

	// RVA: 0x3C04DD0 Offset: 0x3C04DD0 VA: 0x3C04DD0 Slot: 115
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3C04EB0 Offset: 0x3C04EB0 VA: 0x3C04EB0 Slot: 116
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3C03E98 Offset: 0x3C03E98 VA: 0x3C03E98
	private void RefreshRecommendViewData() { }

	// RVA: 0x3C04F9C Offset: 0x3C04F9C VA: 0x3C04F9C
	private void OnFriendlyShopGoBtnClick() { }

	// RVA: 0x3C051C0 Offset: 0x3C051C0 VA: 0x3C051C0
	private void OnToggleAutoRecruitClick() { }

	// RVA: 0x3C052AC Offset: 0x3C052AC VA: 0x3C052AC
	private void OnSocialBufRuleBtnClick() { }

	// RVA: 0x3C05490 Offset: 0x3C05490 VA: 0x3C05490 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3C054F0 Offset: 0x3C054F0 VA: 0x3C054F0 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3C05558 Offset: 0x3C05558 VA: 0x3C05558
	public FrontEndPreviewComponent GetFrontEndPreviewComponentInternal() { }

	// RVA: 0x3C0441C Offset: 0x3C0441C VA: 0x3C0441C
	public void RefreshFriendlyShopAndItemCurrency(uint lastItemId) { }

	// RVA: 0x3C03F9C Offset: 0x3C03F9C VA: 0x3C03F9C
	private void HighLightItem(int itemIndex, UIEasyList grid) { }

	// RVA: 0x3C055C0 Offset: 0x3C055C0 VA: 0x3C055C0
	public void .ctor() { }

	// RVA: 0x3C05678 Offset: 0x3C05678 VA: 0x3C05678
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C05680 Offset: 0x3C05680 VA: 0x3C05680
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3C05688 Offset: 0x3C05688 VA: 0x3C05688
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 22660
{

	// Fields
	public uint lastItemId; // 0x10

	// Methods

	// RVA: 0x3C055B8 Offset: 0x3C055B8 VA: 0x3C055B8
	public void .ctor() { }

	// RVA: 0x3C05690 Offset: 0x3C05690 VA: 0x3C05690
	internal bool <RefreshFriendlyShopAndItemCurrency>b__0(ExchangeStoreItemDesc item) { }
}
