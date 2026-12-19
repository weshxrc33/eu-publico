// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISPReplayListController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 18180
{

	// Fields
	private UISPReplayListView m_View; // 0x128
	private UIModelReplay m_Model; // 0x130

	// Methods

	// RVA: 0x2670900 Offset: 0x2670900 VA: 0x2670900
	public static ResourceID GetResourceID() { }

	// RVA: 0x26709AC Offset: 0x26709AC VA: 0x26709AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2670EAC Offset: 0x2670EAC VA: 0x2670EAC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2670F70 Offset: 0x2670F70 VA: 0x2670F70
	private void OnInputChanged() { }

	// RVA: 0x267101C Offset: 0x267101C VA: 0x267101C
	private void OnBtnInputClear() { }

	// RVA: 0x26710B8 Offset: 0x26710B8 VA: 0x26710B8
	private void OnBtnRoomSearch() { }

	// RVA: 0x2670DC0 Offset: 0x2670DC0 VA: 0x2670DC0
	public void RefreshUI() { }

	// RVA: 0x2671114 Offset: 0x2671114 VA: 0x2671114 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x26711F4 Offset: 0x26711F4 VA: 0x26711F4 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2671264 Offset: 0x2671264 VA: 0x2671264 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2671330 Offset: 0x2671330 VA: 0x2671330 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26713BC Offset: 0x26713BC VA: 0x26713BC
	public void .ctor() { }

	// RVA: 0x2671444 Offset: 0x2671444 VA: 0x2671444
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x267144C Offset: 0x267144C VA: 0x267144C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
