// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFlashStorePurchasePopWndController : UIPopupWindowController // TypeDefIndex: 16709
{

	// Fields
	protected UIFlashStorePurchasePopWndView m_View; // 0xF0
	protected FlashStoreGoodsDesc m_SelectItem; // 0xF8
	protected CSSharedItemData m_SelectItemData; // 0x100
	protected uint m_AcitivityID; // 0x108
	protected UIModelFlashStore.EFlashStoreItemPriceState m_GemsPriceState; // 0x10C
	protected UIModelFlashStore.ECurrentSelectItemAvailableState m_GemsAvailableState; // 0x110
	protected bool m_InputExceedNotify; // 0x114
	protected const string FLASH_GEMS_ICON = "FF_UI_FlashStore_PurpleDiamond";
	protected const string GEMS_ICON = "FF_UI_FlashStore_Diamond";
	protected bool m_IsShowCountModifier; // 0x115
	protected int m_MaxCount; // 0x118
	protected int m_Count; // 0x11C

	// Properties
	protected int ItemCount { get; set; }

	// Methods

	// RVA: 0x1EFE5F8 Offset: 0x1EFE5F8 VA: 0x1EFE5F8
	protected int get_ItemCount() { }

	// RVA: 0x1EFE658 Offset: 0x1EFE658 VA: 0x1EFE658
	protected void set_ItemCount(int value) { }

	// RVA: 0x1EFE834 Offset: 0x1EFE834 VA: 0x1EFE834
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EFE8E0 Offset: 0x1EFE8E0 VA: 0x1EFE8E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EFF018 Offset: 0x1EFF018 VA: 0x1EFF018 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1EFF168 Offset: 0x1EFF168 VA: 0x1EFF168
	protected void OnPurchaseBtnClick() { }

	// RVA: 0x1EFF6CC Offset: 0x1EFF6CC VA: 0x1EFF6CC
	protected bool IsShowCountModifier(FlashStoreGoodsDesc exchangeStoreItem, CSSharedItemData m_SelectItemData) { }

	// RVA: 0x1EFF774 Offset: 0x1EFF774 VA: 0x1EFF774
	protected void SetMaxCount(int maxCount) { }

	// RVA: 0x1EFF7DC Offset: 0x1EFF7DC VA: 0x1EFF7DC
	protected void RefreshPurchaseLabel(uint originalFlashGemsPrice, uint originalGemsPrice, uint flashGemsActualCost, uint gemsActualCost, uint gemsReplenishNeedCnt, UIModelFlashStore.EFlashStoreItemPriceState gemsPriceState, UIModelFlashStore.ECurrentSelectItemAvailableState gemsAvailableState) { }

	// RVA: 0x1F00054 Offset: 0x1F00054 VA: 0x1F00054
	protected void InitItemInfo(BaseItemInfo baseItemInfo) { }

	// RVA: 0x1F00248 Offset: 0x1F00248 VA: 0x1F00248
	private void InitCountModifierView(FlashStoreGoodsDesc exchangeStoreItem, UIModelFlashStore model) { }

	// RVA: 0x1EFEA70 Offset: 0x1EFEA70 VA: 0x1EFEA70
	private void InitViewData() { }

	// RVA: 0x1EF9EAC Offset: 0x1EF9EAC VA: 0x1EF9EAC
	public void RefreshViewData(uint acitivityID, FlashStoreGoodsDesc exchangeStoreItem, UIModelFlashStore.EFlashStoreItemPriceState gemsPriceState, UIModelFlashStore.ECurrentSelectItemAvailableState gemsAvailableState) { }

	// RVA: 0x1EFE6CC Offset: 0x1EFE6CC VA: 0x1EFE6CC
	protected void OnSelectCntChanged(uint purchaseCnt) { }

	// RVA: 0x1F0064C Offset: 0x1F0064C VA: 0x1F0064C
	protected void OnPlusBtnClick() { }

	// RVA: 0x1F008B4 Offset: 0x1F008B4 VA: 0x1F008B4
	protected void OnMinsBtnClick() { }

	// RVA: 0x1F00A14 Offset: 0x1F00A14 VA: 0x1F00A14
	protected void OnMaxBtnClick() { }

	// RVA: 0x1F00AC4 Offset: 0x1F00AC4 VA: 0x1F00AC4
	protected void OnAddTenBtnClick() { }

	// RVA: 0x1F00CFC Offset: 0x1F00CFC VA: 0x1F00CFC
	protected void OnCountInputSubmit() { }

	// RVA: 0x1F00578 Offset: 0x1F00578 VA: 0x1F00578
	protected void RefreshCountInput() { }

	// RVA: 0x1F00F5C Offset: 0x1F00F5C VA: 0x1F00F5C
	protected void OnCountInputChanged() { }

	// RVA: 0x1F011E0 Offset: 0x1F011E0 VA: 0x1F011E0
	public void .ctor() { }

	// RVA: 0x1F011F4 Offset: 0x1F011F4 VA: 0x1F011F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F011FC Offset: 0x1F011FC VA: 0x1F011FC
	public void <>iFixBaseProxy_OnUIClose() { }
}
