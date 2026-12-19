// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2VeteranDiscountItemController : UIMallV2ItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 17738
{

	// Fields
	private UIMallV2ItemAdaptorView m_View; // 0x290
	private UIStandardItemMAXCController m_ItemController; // 0x298
	private UIStandardItemMAXCPriceController m_PriceController; // 0x2A0
	private UIStandardItemMAXCItemTagController m_ItemTagController; // 0x2A8
	private UIModelVeteran m_ModelVeteran; // 0x2B0
	private VeteranStoreDesc m_DiscountItem; // 0x2B8

	// Methods

	// RVA: 0x241523C Offset: 0x241523C VA: 0x241523C Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2415298 Offset: 0x2415298 VA: 0x2415298
	public static ResourceID GetResourceID() { }

	// RVA: 0x2415344 Offset: 0x2415344 VA: 0x2415344 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24159E4 Offset: 0x24159E4 VA: 0x24159E4 Slot: 69
	protected override void RefreshItemView() { }

	// RVA: 0x2415CC4 Offset: 0x2415CC4 VA: 0x2415CC4 Slot: 76
	public override void RefreshItemBGState() { }

	// RVA: 0x2415B50 Offset: 0x2415B50 VA: 0x2415B50
	private void RefreshUnFreeItemView() { }

	// RVA: 0x2415D60 Offset: 0x2415D60 VA: 0x2415D60 Slot: 70
	protected override void ResetState() { }

	// RVA: 0x2415E94 Offset: 0x2415E94 VA: 0x2415E94
	public void HideAllTag() { }

	// RVA: 0x241618C Offset: 0x241618C VA: 0x241618C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x241638C Offset: 0x241638C VA: 0x241638C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x241594C Offset: 0x241594C VA: 0x241594C
	private void InitCommonWidget() { }

	// RVA: 0x24163F0 Offset: 0x24163F0 VA: 0x24163F0 Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x2416550 Offset: 0x2416550 VA: 0x2416550 Slot: 65
	protected override void SendClothClickEvent() { }

	// RVA: 0x2416658 Offset: 0x2416658 VA: 0x2416658 Slot: 77
	protected override void OnStartToggleMove() { }

	// RVA: 0x24166F8 Offset: 0x24166F8 VA: 0x24166F8 Slot: 78
	protected override void OnFinishToggleMove() { }

	// RVA: 0x2416770 Offset: 0x2416770 VA: 0x2416770 Slot: 80
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2416808 Offset: 0x2416808 VA: 0x2416808 Slot: 79
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x24168B0 Offset: 0x24168B0 VA: 0x24168B0 Slot: 81
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2416948 Offset: 0x2416948 VA: 0x2416948
	public void .ctor() { }

	// RVA: 0x2416950 Offset: 0x2416950 VA: 0x2416950
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x24169CC Offset: 0x24169CC VA: 0x24169CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24169D4 Offset: 0x24169D4 VA: 0x24169D4
	public void <>iFixBaseProxy_RefreshItemView() { }

	// RVA: 0x24169DC Offset: 0x24169DC VA: 0x24169DC
	public void <>iFixBaseProxy_RefreshItemBGState() { }

	// RVA: 0x24169E4 Offset: 0x24169E4 VA: 0x24169E4
	public void <>iFixBaseProxy_ResetState() { }

	// RVA: 0x24169EC Offset: 0x24169EC VA: 0x24169EC
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x24169F4 Offset: 0x24169F4 VA: 0x24169F4
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x24169FC Offset: 0x24169FC VA: 0x24169FC
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x2416A04 Offset: 0x2416A04 VA: 0x2416A04
	public void <>iFixBaseProxy_SendClothClickEvent() { }

	// RVA: 0x2416A0C Offset: 0x2416A0C VA: 0x2416A0C
	public void <>iFixBaseProxy_OnStartToggleMove() { }

	// RVA: 0x2416A14 Offset: 0x2416A14 VA: 0x2416A14
	public void <>iFixBaseProxy_OnFinishToggleMove() { }
}
