// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHGSnowTalentDetailController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17059
{

	// Fields
	private UIHGSnowTalentDetailView m_View; // 0xB0
	private UIModelHuntingGround m_Model; // 0xB8
	private bool m_IsTalentUpdate; // 0xC0

	// Methods

	// RVA: 0x2071AD0 Offset: 0x2071AD0 VA: 0x2071AD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2071B7C Offset: 0x2071B7C VA: 0x2071B7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2071E48 Offset: 0x2071E48 VA: 0x2071E48 Slot: 39
	public override void Show() { }

	// RVA: 0x2071F88 Offset: 0x2071F88 VA: 0x2071F88
	private void OnBtnCloseClick() { }

	// RVA: 0x20720C8 Offset: 0x20720C8 VA: 0x20720C8 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x20721A8 Offset: 0x20721A8 VA: 0x20721A8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2072218 Offset: 0x2072218 VA: 0x2072218 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x20722CC Offset: 0x20722CC VA: 0x20722CC Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2072358 Offset: 0x2072358 VA: 0x2072358
	public void .ctor() { }

	// RVA: 0x20723E0 Offset: 0x20723E0 VA: 0x20723E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20723E8 Offset: 0x20723E8 VA: 0x20723E8
	public void <>iFixBaseProxy_Show() { }
}
