// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2VeteranDiscountWeaponItemController : UIMallV2ItemWeaponBaseController, UITable2.IUITable2Item // TypeDefIndex: 17744
{

	// Fields
	private UIMallV2WeaponItemAdaptorView m_View; // 0x260
	private UIStandardItemWeaponController m_ItemController; // 0x268
	private UIStandardItemWeaponPriceController m_PriceController; // 0x270
	private UIStandardItemWeaponTagController m_ItemTagController; // 0x278
	private UIModelVeteran m_ModelVeteran; // 0x280
	private VeteranStoreDesc m_DiscountItem; // 0x288

	// Methods

	// RVA: 0x242BC70 Offset: 0x242BC70 VA: 0x242BC70 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x242BCCC Offset: 0x242BCCC VA: 0x242BCCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x242BD78 Offset: 0x242BD78 VA: 0x242BD78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x242C48C Offset: 0x242C48C VA: 0x242C48C Slot: 69
	protected override void RefreshItemView() { }

	// RVA: 0x242C5E4 Offset: 0x242C5E4 VA: 0x242C5E4
	public void RefreshBoxTag() { }

	// RVA: 0x242C7B4 Offset: 0x242C7B4 VA: 0x242C7B4 Slot: 73
	public override void RefreshItemBGState() { }

	// RVA: 0x242C678 Offset: 0x242C678 VA: 0x242C678
	private void RefreshUnFreeItemView() { }

	// RVA: 0x242C850 Offset: 0x242C850 VA: 0x242C850 Slot: 70
	protected override void ResetState() { }

	// RVA: 0x242C968 Offset: 0x242C968 VA: 0x242C968
	public void HideAllTag() { }

	// RVA: 0x242CC60 Offset: 0x242CC60 VA: 0x242CC60 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x242CE60 Offset: 0x242CE60 VA: 0x242CE60 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x242C3D4 Offset: 0x242C3D4 VA: 0x242C3D4
	private void InitCommonWidget() { }

	// RVA: 0x242CEC4 Offset: 0x242CEC4 VA: 0x242CEC4 Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x242D024 Offset: 0x242D024 VA: 0x242D024 Slot: 65
	protected override void SendClothClickEvent() { }

	// RVA: 0x242D12C Offset: 0x242D12C VA: 0x242D12C Slot: 74
	protected override void OnStartToggleMove() { }

	// RVA: 0x242D1CC Offset: 0x242D1CC VA: 0x242D1CC Slot: 75
	protected override void OnFinishToggleMove() { }

	// RVA: 0x242D244 Offset: 0x242D244 VA: 0x242D244 Slot: 77
	public void SetPosition(Vector2 position) { }

	// RVA: 0x242D2DC Offset: 0x242D2DC VA: 0x242D2DC Slot: 76
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x242D384 Offset: 0x242D384 VA: 0x242D384 Slot: 78
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x242D41C Offset: 0x242D41C VA: 0x242D41C
	public void .ctor() { }

	// RVA: 0x242D424 Offset: 0x242D424 VA: 0x242D424
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x242D4A0 Offset: 0x242D4A0 VA: 0x242D4A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x242D4A8 Offset: 0x242D4A8 VA: 0x242D4A8
	public void <>iFixBaseProxy_RefreshItemView() { }

	// RVA: 0x242D4B0 Offset: 0x242D4B0 VA: 0x242D4B0
	public void <>iFixBaseProxy_RefreshItemBGState() { }

	// RVA: 0x242D4B8 Offset: 0x242D4B8 VA: 0x242D4B8
	public void <>iFixBaseProxy_ResetState() { }

	// RVA: 0x242D4C0 Offset: 0x242D4C0 VA: 0x242D4C0
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x242D4C8 Offset: 0x242D4C8 VA: 0x242D4C8
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x242D4D0 Offset: 0x242D4D0 VA: 0x242D4D0
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x242D4D8 Offset: 0x242D4D8 VA: 0x242D4D8
	public void <>iFixBaseProxy_SendClothClickEvent() { }

	// RVA: 0x242D4E0 Offset: 0x242D4E0 VA: 0x242D4E0
	public void <>iFixBaseProxy_OnStartToggleMove() { }

	// RVA: 0x242D4E8 Offset: 0x242D4E8 VA: 0x242D4E8
	public void <>iFixBaseProxy_OnFinishToggleMove() { }
}
