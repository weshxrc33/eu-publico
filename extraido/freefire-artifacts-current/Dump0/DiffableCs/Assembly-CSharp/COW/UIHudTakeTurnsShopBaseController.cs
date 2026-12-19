// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTakeTurnsShopBaseController : UIHudTakeTurnsShopGrandBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16679
{

	// Fields
	private List<uint> m_ChoosedItemList; // 0xC8
	private Dictionary<uint, UIHudTakeTurnsShopCategoryBaseController> m_CategroyMap; // 0xD0
	private uint MYSTERYBOX_FILTER; // 0xD8
	private uint m_FirstCategoryFilter; // 0xDC
	private UIHudAskPurchaseListController m_AskListCtrl; // 0xE0
	private List<UIPanel> m_Panels; // 0xE8
	[CompilerGenerated]
	private bool <IsInShowPhase>k__BackingField; // 0xF0
	private bool m_MysteryBoxDataDirty; // 0xF1
	private TweenPosition m_ShopTweenPosition; // 0xF8
	private uint m_ItemIndex; // 0x100
	private bool isRequestFilled; // 0x104
	private bool m_IsResetToTop; // 0x105
	private string m_RoundShopBuffKey; // 0x108
	private UIHudTakeTurnsShopItemBaseController m_LongPressedItem; // 0x110
	private bool m_HideByPanel; // 0x118

	// Properties
	public bool IsInShowPhase { get; set; }
	protected bool IsShowHideByPanelEnabled { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1EAF22C Offset: 0x1EAF22C VA: 0x1EAF22C
	public bool get_IsInShowPhase() { }

	[CompilerGenerated]
	// RVA: 0x1EAF234 Offset: 0x1EAF234 VA: 0x1EAF234
	public void set_IsInShowPhase(bool value) { }

	// RVA: 0x1EAF23C Offset: 0x1EAF23C VA: 0x1EAF23C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EAF2E8 Offset: 0x1EAF2E8 VA: 0x1EAF2E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EB0538 Offset: 0x1EB0538 VA: 0x1EB0538
	private void OnShowCSGuideSecondWeaponBuy(int value) { }

	// RVA: 0x1EB0684 Offset: 0x1EB0684 VA: 0x1EB0684
	private void OnShowCSGuideStoreGold(int value) { }

	// RVA: 0x1EB0768 Offset: 0x1EB0768 VA: 0x1EB0768
	private void OnShowCSGuideStoreArmorBuy(int value) { }

	// RVA: 0x1EB08B4 Offset: 0x1EB08B4 VA: 0x1EB08B4
	private void OnAniFinishedShowGoldGuide() { }

	// RVA: 0x1EB09B8 Offset: 0x1EB09B8 VA: 0x1EB09B8
	private void OnShowCSGuideStoreArmorItem(int value) { }

	// RVA: 0x1EB0C40 Offset: 0x1EB0C40 VA: 0x1EB0C40
	private void OnShowCSGuideStoreWeaponClose(int value) { }

	// RVA: 0x1EB0D70 Offset: 0x1EB0D70 VA: 0x1EB0D70
	private void OnShowCSGuideStoreWeaponBuy(int value) { }

	// RVA: 0x1EB0EBC Offset: 0x1EB0EBC VA: 0x1EB0EBC
	private void OnAniFinishedShowWeaponGuide() { }

	// RVA: 0x1EB10C4 Offset: 0x1EB10C4 VA: 0x1EB10C4
	private void OnAniFinishedShowSecondWeaponGuide() { }

	// RVA: 0x1EB12CC Offset: 0x1EB12CC VA: 0x1EB12CC
	private void OnShowCSGuideSecondWeaponItem(int value) { }

	// RVA: 0x1EB13C8 Offset: 0x1EB13C8 VA: 0x1EB13C8
	private void OnShowCSGuideStoreWeaponItem(int value) { }

	// RVA: 0x1EB14C4 Offset: 0x1EB14C4 VA: 0x1EB14C4 Slot: 57
	protected override void OnInitSpecialUIElement() { }

	// RVA: 0x1EB18A4 Offset: 0x1EB18A4 VA: 0x1EB18A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1EB1D70 Offset: 0x1EB1D70 VA: 0x1EB1D70 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1EB2978 Offset: 0x1EB2978 VA: 0x1EB2978 Slot: 66
	protected virtual void SetUIData() { }

	// RVA: 0x1EB3114 Offset: 0x1EB3114 VA: 0x1EB3114 Slot: 67
	protected virtual void RefreshUIData(bool isPurchaseRefresh = false) { }

	// RVA: 0x1EB3488 Offset: 0x1EB3488 VA: 0x1EB3488 Slot: 68
	protected virtual UIHudTakeTurnsShopCategoryBaseController CreateCategory(Transform container) { }

	// RVA: 0x1EB3568 Offset: 0x1EB3568 VA: 0x1EB3568 Slot: 60
	protected override void OnPurchaseBtnClick() { }

	// RVA: 0x1EB3D18 Offset: 0x1EB3D18 VA: 0x1EB3D18 Slot: 62
	protected override void OnCloseBtnClick() { }

	// RVA: 0x1EB2910 Offset: 0x1EB2910 VA: 0x1EB2910
	protected bool get_IsShowHideByPanelEnabled() { }

	// RVA: 0x1EB3D8C Offset: 0x1EB3D8C VA: 0x1EB3D8C Slot: 43
	public override bool IsVisible() { }

	// RVA: 0x1EB3F08 Offset: 0x1EB3F08 VA: 0x1EB3F08 Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x1EB4234 Offset: 0x1EB4234 VA: 0x1EB4234
	private void OnAskPurchaseBtnClick() { }

	// RVA: 0x1EB2094 Offset: 0x1EB2094 VA: 0x1EB2094
	private void ClearUIData() { }

	// RVA: 0x1EB4448 Offset: 0x1EB4448 VA: 0x1EB4448
	private void OnItemSelected(uint selectedItemId, uint selectedPurchaseCnt) { }

	// RVA: 0x1EB2204 Offset: 0x1EB2204 VA: 0x1EB2204
	private void RefreshPrices(uint purchaseCnt = 0) { }

	// RVA: 0x1EB4A64 Offset: 0x1EB4A64 VA: 0x1EB4A64 Slot: 69
	protected virtual bool CheckCanPurchase() { }

	// RVA: 0x1EB4664 Offset: 0x1EB4664 VA: 0x1EB4664
	private void RefreshAskBtn(uint cost, bool isItemValid) { }

	// RVA: 0x1EB4AC4 Offset: 0x1EB4AC4 VA: 0x1EB4AC4
	private void OnMysteryBoxChanged() { }

	// RVA: 0x1EB2824 Offset: 0x1EB2824 VA: 0x1EB2824
	private void UpdateMysteryBoxUI() { }

	// RVA: 0x1EB4B54 Offset: 0x1EB4B54 VA: 0x1EB4B54
	private void OnFreeCardCountChanged() { }

	// RVA: 0x1EB4BB8 Offset: 0x1EB4BB8 VA: 0x1EB4BB8
	private void OnMysteryBoxOpen(UiHudOpenMysteryboxContext ctx) { }

	// RVA: 0x1EB4C5C Offset: 0x1EB4C5C VA: 0x1EB4C5C
	private void OnMysteryBoxClose() { }

	// RVA: 0x1EB27A8 Offset: 0x1EB27A8 VA: 0x1EB27A8
	private void ResetAnim() { }

	// RVA: 0x1EB4D04 Offset: 0x1EB4D04 VA: 0x1EB4D04
	private void OnTeammateCoinChange(int value) { }

	// RVA: 0x1EB4D70 Offset: 0x1EB4D70 VA: 0x1EB4D70
	private void ClearData() { }

	// RVA: 0x1EB4DD4 Offset: 0x1EB4DD4 VA: 0x1EB4DD4 Slot: 64
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1EB5274 Offset: 0x1EB5274 VA: 0x1EB5274 Slot: 65
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1EB5300 Offset: 0x1EB5300 VA: 0x1EB5300
	private void OnItemCountChanged(GEvent data) { }

	// RVA: 0x1EB5444 Offset: 0x1EB5444 VA: 0x1EB5444
	private void OnPurchaseSuccess(UiCspurchaseSuccessContext data) { }

	// RVA: 0x1EB59CC Offset: 0x1EB59CC VA: 0x1EB59CC
	public void SetFreeShowView() { }

	// RVA: 0x1EAFC6C Offset: 0x1EAFC6C VA: 0x1EAFC6C
	private void RefreshCSShopTipsValue() { }

	// RVA: 0x1EB5894 Offset: 0x1EB5894 VA: 0x1EB5894
	private uint GetItemBuffId(int itemId) { }

	// RVA: 0x1EAFFC0 Offset: 0x1EAFFC0 VA: 0x1EAFFC0
	private void OnRoundShopBuffChange() { }

	// RVA: 0x1EB5B78 Offset: 0x1EB5B78 VA: 0x1EB5B78
	private void OnLongPress(UihudCsshopWeaponItemLongPressContext ctx) { }

	// RVA: 0x1EB5C04 Offset: 0x1EB5C04 VA: 0x1EB5C04 Slot: 40
	public override void Hide() { }

	// RVA: 0x1EB5CF8 Offset: 0x1EB5CF8 VA: 0x1EB5CF8
	public void .ctor() { }

	// RVA: 0x1EB5E14 Offset: 0x1EB5E14 VA: 0x1EB5E14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EB5E1C Offset: 0x1EB5E1C VA: 0x1EB5E1C
	public void <>iFixBaseProxy_OnInitSpecialUIElement() { }

	// RVA: 0x1EB5E24 Offset: 0x1EB5E24 VA: 0x1EB5E24
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1EB5E2C Offset: 0x1EB5E2C VA: 0x1EB5E2C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1EB5E34 Offset: 0x1EB5E34 VA: 0x1EB5E34
	public void <>iFixBaseProxy_OnPurchaseBtnClick() { }

	// RVA: 0x1EB5E3C Offset: 0x1EB5E3C VA: 0x1EB5E3C
	public void <>iFixBaseProxy_OnCloseBtnClick() { }

	// RVA: 0x1EB5E44 Offset: 0x1EB5E44 VA: 0x1EB5E44
	public bool <>iFixBaseProxy_IsVisible() { }

	// RVA: 0x1EB5E4C Offset: 0x1EB5E4C VA: 0x1EB5E4C
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }

	// RVA: 0x1EB5E54 Offset: 0x1EB5E54 VA: 0x1EB5E54
	public void <>iFixBaseProxy_Hide() { }
}
