// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCCSaveAsNewSlotController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23683
{

	// Fields
	private UIUGCCSaveAsNewSlotView m_View; // 0xF0
	private List<UIUGCSaveAsNewSlotItemController> m_CachedList; // 0xF8
	private SceneEditSlotInfo m_SelectedSlotInfo; // 0x100
	private bool m_ReopenModeSetting; // 0x108
	private Action<uint> m_CallBack; // 0x110

	// Methods

	// RVA: 0x408C170 Offset: 0x408C170 VA: 0x408C170
	public static ResourceID GetResourceID() { }

	// RVA: 0x408C21C Offset: 0x408C21C VA: 0x408C21C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x408C418 Offset: 0x408C418 VA: 0x408C418
	public void SetCallBack(Action<uint> callback) { }

	// RVA: 0x408C488 Offset: 0x408C488 VA: 0x408C488
	public void SetUIData(SceneEditSlotInfo selected, bool reopenModeSetting = true) { }

	// RVA: 0x408C7C0 Offset: 0x408C7C0 VA: 0x408C7C0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x408CD0C Offset: 0x408CD0C VA: 0x408CD0C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x408CD9C Offset: 0x408CD9C VA: 0x408CD9C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x408CE28 Offset: 0x408CE28 VA: 0x408CE28
	private void <SetUIData>b__8_0(uint slotID) { }

	// RVA: 0x408CE68 Offset: 0x408CE68 VA: 0x408CE68
	public void <>iFixBaseProxy_OnUIInit() { }
}
