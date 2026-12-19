// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2NewBieOfferItemController : UIMallV2ItemBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 17719
{

	// Fields
	private UIMallV2NewBieOfferItemView m_View; // 0x290
	private StarterStoreItemDesc m_NewBieOfferItem; // 0x298
	private UIStandardItemMAXCController m_ItemController; // 0x2A0
	private bool m_IsItem; // 0x2A8
	private bool m_UseGotoPos; // 0x2A9
	private bool m_UseCDN; // 0x2AA
	private bool m_IsGotoNewBieOffer; // 0x2AB

	// Methods

	// RVA: 0x23FBF50 Offset: 0x23FBF50 VA: 0x23FBF50
	public static ResourceID GetResourceID() { }

	// RVA: 0x23FBFFC Offset: 0x23FBFFC VA: 0x23FBFFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23FC338 Offset: 0x23FC338 VA: 0x23FC338 Slot: 69
	protected override void RefreshItemView() { }

	// RVA: 0x23FCD60 Offset: 0x23FCD60 VA: 0x23FCD60 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x23FCF84 Offset: 0x23FCF84 VA: 0x23FCF84 Slot: 79
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x23FD02C Offset: 0x23FD02C VA: 0x23FD02C Slot: 80
	public void SetPosition(Vector2 position) { }

	// RVA: 0x23FD0C4 Offset: 0x23FD0C4 VA: 0x23FD0C4 Slot: 81
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x23FD15C Offset: 0x23FD15C VA: 0x23FD15C
	private void OnBuyButtonClick() { }

	// RVA: 0x23FD7FC Offset: 0x23FD7FC VA: 0x23FD7FC
	private void OnGotoButtonClick() { }

	// RVA: 0x23FD8DC Offset: 0x23FD8DC VA: 0x23FD8DC
	private void OnPreviewButtonClick() { }

	// RVA: 0x23FC44C Offset: 0x23FC44C VA: 0x23FC44C
	private void RefreshLeftTag() { }

	// RVA: 0x23FC5D4 Offset: 0x23FC5D4 VA: 0x23FC5D4
	private void RefreshPreviewImg() { }

	// RVA: 0x23FDB1C Offset: 0x23FDB1C VA: 0x23FDB1C
	private void RefreshNewBieCDNLabel() { }

	// RVA: 0x23FCA5C Offset: 0x23FCA5C VA: 0x23FCA5C
	private void RefreshLimitLabel() { }

	// RVA: 0x23FCCA0 Offset: 0x23FCCA0 VA: 0x23FCCA0
	private void RefreshButtonView() { }

	// RVA: 0x23FDE84 Offset: 0x23FDE84 VA: 0x23FDE84
	private void RefreshPurchaseNode() { }

	// RVA: 0x23FE0E8 Offset: 0x23FE0E8 VA: 0x23FE0E8 Slot: 83
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x23FE174 Offset: 0x23FE174 VA: 0x23FE174 Slot: 82
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23FE22C Offset: 0x23FE22C VA: 0x23FE22C
	public void .ctor() { }

	// RVA: 0x23FE24C Offset: 0x23FE24C VA: 0x23FE24C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23FE250 Offset: 0x23FE250 VA: 0x23FE250
	public void <>iFixBaseProxy_RefreshItemView() { }

	// RVA: 0x23FE254 Offset: 0x23FE254 VA: 0x23FE254
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
