// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIImageShareFrameSelectItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22338
{

	// Fields
	private UIImageShareFrameSelectItemView m_View; // 0xC8
	private FrameSelectItemData m_CurItemData; // 0xD0
	protected UITipsNormalController m_tipsCtrl; // 0xD8
	private UIModelInventory m_ModelInventory; // 0xE0

	// Methods

	// RVA: 0x3A4361C Offset: 0x3A4361C VA: 0x3A4361C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A436C8 Offset: 0x3A436C8 VA: 0x3A436C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A439E8 Offset: 0x3A439E8 VA: 0x3A439E8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A43A4C Offset: 0x3A43A4C VA: 0x3A43A4C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3A43BB8 Offset: 0x3A43BB8 VA: 0x3A43BB8 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3A43C48 Offset: 0x3A43C48 VA: 0x3A43C48 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3A443FC Offset: 0x3A443FC VA: 0x3A443FC
	private void RefreshGotoButtonVisibility() { }

	// RVA: 0x3A445B0 Offset: 0x3A445B0 VA: 0x3A445B0
	private void OnGotoBtnClick() { }

	// RVA: 0x3A44920 Offset: 0x3A44920 VA: 0x3A44920 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3A449EC Offset: 0x3A449EC VA: 0x3A449EC Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3A44A78 Offset: 0x3A44A78 VA: 0x3A44A78
	public void .ctor() { }

	// RVA: 0x3A44A80 Offset: 0x3A44A80 VA: 0x3A44A80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A44A88 Offset: 0x3A44A88 VA: 0x3A44A88
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3A44A90 Offset: 0x3A44A90 VA: 0x3A44A90
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3A44A98 Offset: 0x3A44A98 VA: 0x3A44A98
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
