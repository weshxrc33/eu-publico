// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2DiscountWeaponItemController : UIMallV2ItemWeaponBaseController, UITable2.IUITable2Item // TypeDefIndex: 17694
{

	// Fields
	private UIMallV2WeaponItemAdaptorView m_View; // 0x260
	private UIStandardItemWeaponController m_ItemController; // 0x268
	private UIStandardItemWeaponPriceController m_PriceController; // 0x270
	private UIStandardItemWeaponTagController m_ItemTagController; // 0x278
	private DiscountStoreDesc m_DiscountItem; // 0x280
	private UIMallV2DiscountWeaponItemController.DiscountLevel m_DiscountLevel; // 0x288

	// Methods

	// RVA: 0x23D9CF8 Offset: 0x23D9CF8 VA: 0x23D9CF8 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x23D9D54 Offset: 0x23D9D54 VA: 0x23D9D54
	public static ResourceID GetResourceID() { }

	// RVA: 0x23D9E00 Offset: 0x23D9E00 VA: 0x23D9E00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23DA4C0 Offset: 0x23DA4C0 VA: 0x23DA4C0 Slot: 69
	protected override void RefreshItemView() { }

	// RVA: 0x23DA620 Offset: 0x23DA620 VA: 0x23DA620
	public void RefreshBoxTag() { }

	// RVA: 0x23DA888 Offset: 0x23DA888 VA: 0x23DA888 Slot: 73
	public override void RefreshItemBGState() { }

	// RVA: 0x23DA924 Offset: 0x23DA924 VA: 0x23DA924
	private void RefreshUnFreeItemView() { }

	// RVA: 0x23DAA14 Offset: 0x23DAA14 VA: 0x23DAA14 Slot: 70
	protected override void ResetState() { }

	// RVA: 0x23DAB2C Offset: 0x23DAB2C VA: 0x23DAB2C
	public void HideAllTag() { }

	// RVA: 0x23DAE24 Offset: 0x23DAE24 VA: 0x23DAE24 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x23DB024 Offset: 0x23DB024 VA: 0x23DB024 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x23DA408 Offset: 0x23DA408 VA: 0x23DA408
	private void InitCommonWidget() { }

	// RVA: 0x23DA6B4 Offset: 0x23DA6B4 VA: 0x23DA6B4
	private void SetDiscountLevel() { }

	// RVA: 0x23DA798 Offset: 0x23DA798 VA: 0x23DA798
	private void RefreshItemViewByDiscountLevel() { }

	// RVA: 0x23DB088 Offset: 0x23DB088 VA: 0x23DB088
	private void RefreshFreeItemView() { }

	// RVA: 0x23DB134 Offset: 0x23DB134 VA: 0x23DB134 Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x23DB294 Offset: 0x23DB294 VA: 0x23DB294 Slot: 65
	protected override void SendClothClickEvent() { }

	// RVA: 0x23DB39C Offset: 0x23DB39C VA: 0x23DB39C Slot: 74
	protected override void OnStartToggleMove() { }

	// RVA: 0x23DB43C Offset: 0x23DB43C VA: 0x23DB43C Slot: 75
	protected override void OnFinishToggleMove() { }

	// RVA: 0x23DB4FC Offset: 0x23DB4FC VA: 0x23DB4FC Slot: 77
	public void SetPosition(Vector2 position) { }

	// RVA: 0x23DB594 Offset: 0x23DB594 VA: 0x23DB594 Slot: 76
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x23DB63C Offset: 0x23DB63C VA: 0x23DB63C Slot: 78
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x23DB6D4 Offset: 0x23DB6D4 VA: 0x23DB6D4
	public void .ctor() { }

	// RVA: 0x23DB6DC Offset: 0x23DB6DC VA: 0x23DB6DC
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x23DB758 Offset: 0x23DB758 VA: 0x23DB758
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23DB760 Offset: 0x23DB760 VA: 0x23DB760
	public void <>iFixBaseProxy_RefreshItemView() { }

	// RVA: 0x23DB768 Offset: 0x23DB768 VA: 0x23DB768
	public void <>iFixBaseProxy_RefreshItemBGState() { }

	// RVA: 0x23DB770 Offset: 0x23DB770 VA: 0x23DB770
	public void <>iFixBaseProxy_ResetState() { }

	// RVA: 0x23DB778 Offset: 0x23DB778 VA: 0x23DB778
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x23DB780 Offset: 0x23DB780 VA: 0x23DB780
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x23DB788 Offset: 0x23DB788 VA: 0x23DB788
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x23DB790 Offset: 0x23DB790 VA: 0x23DB790
	public void <>iFixBaseProxy_SendClothClickEvent() { }

	// RVA: 0x23DB798 Offset: 0x23DB798 VA: 0x23DB798
	public void <>iFixBaseProxy_OnStartToggleMove() { }

	// RVA: 0x23DB7A0 Offset: 0x23DB7A0 VA: 0x23DB7A0
	public void <>iFixBaseProxy_OnFinishToggleMove() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum DiscountLevel // TypeDefIndex: 17693
{

	// Fields
	public int value__; // 0x0
	public const UIMallV2DiscountWeaponItemController.DiscountLevel Free = 0;
	public const UIMallV2DiscountWeaponItemController.DiscountLevel NormalDiscount = 1;
	public const UIMallV2DiscountWeaponItemController.DiscountLevel SuperDiscount = 2;
	public const UIMallV2DiscountWeaponItemController.DiscountLevel SuperfineDiscount = 3;
}
