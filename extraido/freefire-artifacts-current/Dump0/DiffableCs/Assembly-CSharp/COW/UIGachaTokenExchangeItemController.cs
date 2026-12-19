// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaTokenExchangeItemController : UIEasyListItemController // TypeDefIndex: 20936
{

	// Fields
	protected ChestSpecialExchangeDesc m_ExchangeItem; // 0xC8
	protected UIGachaTokenExchangeController m_GachaTokenExchangeController; // 0xD0
	protected UIStandardItemMAXBPriceController m_ItemPriceController; // 0xD8
	protected UIStandardItemMAXBController m_ItemController; // 0xE0
	protected CSSharedItemData m_ItemData; // 0xE8
	protected UIModelMall m_ModelMall; // 0xF0
	private UIGachaTokenExchangeItemView m_View; // 0xF8
	protected bool m_IsUniqueAndOwned; // 0x100
	protected bool m_HavePurchaseTimes; // 0x101
	protected bool m_IsItemABReady; // 0x102

	// Methods

	// RVA: 0x32F7828 Offset: 0x32F7828 VA: 0x32F7828 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x32F7884 Offset: 0x32F7884 VA: 0x32F7884
	public static ResourceID GetResourceID() { }

	// RVA: 0x32F7930 Offset: 0x32F7930 VA: 0x32F7930 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32F7DB8 Offset: 0x32F7DB8 VA: 0x32F7DB8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x32F805C Offset: 0x32F805C VA: 0x32F805C
	protected void RefreshItemView() { }

	// RVA: 0x32F82A8 Offset: 0x32F82A8 VA: 0x32F82A8
	protected void ResetState() { }

	// RVA: 0x32F8570 Offset: 0x32F8570 VA: 0x32F8570
	private void SetExchangeInfo() { }

	// RVA: 0x32F830C Offset: 0x32F830C VA: 0x32F830C
	protected void SetPreviewTitle() { }

	// RVA: 0x32F8484 Offset: 0x32F8484 VA: 0x32F8484
	protected void SetLimitedTitleState() { }

	// RVA: 0x32F877C Offset: 0x32F877C VA: 0x32F877C Slot: 64
	protected virtual void SetUniquedTitleState() { }

	// RVA: 0x32F8850 Offset: 0x32F8850 VA: 0x32F8850 Slot: 65
	public virtual void RefreshItemBGState() { }

	// RVA: 0x32F6E00 Offset: 0x32F6E00 VA: 0x32F6E00
	public void CheckItemABReady() { }

	// RVA: 0x32F88D0 Offset: 0x32F88D0 VA: 0x32F88D0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x32F8AD0 Offset: 0x32F8AD0 VA: 0x32F8AD0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x32F8B48 Offset: 0x32F8B48 VA: 0x32F8B48
	public void .ctor() { }

	// RVA: 0x32F8B50 Offset: 0x32F8B50 VA: 0x32F8B50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32F8B58 Offset: 0x32F8B58 VA: 0x32F8B58
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x32F8BD4 Offset: 0x32F8BD4 VA: 0x32F8BD4
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x32F8BDC Offset: 0x32F8BDC VA: 0x32F8BDC
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
