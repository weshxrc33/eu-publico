// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventFriendReunionController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 14760
{

	// Fields
	private UIBigEventFriendReunionView m_View; // 0xF0
	private UIModelActivity m_ModelActivity; // 0xF8
	private List<UIBaseController> m_FriendReunionControllers; // 0x100
	private ActivityGroupDesc m_GroupDesc; // 0x108
	private int m_ADWidth; // 0x110

	// Methods

	// RVA: 0x170CF30 Offset: 0x170CF30 VA: 0x170CF30
	public static ResourceID GetResourceID() { }

	// RVA: 0x170CFD4 Offset: 0x170CFD4 VA: 0x170CFD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x170E368 Offset: 0x170E368 VA: 0x170E368 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x170E460 Offset: 0x170E460 VA: 0x170E460 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x170D270 Offset: 0x170D270 VA: 0x170D270
	private void CreateEventDescList() { }

	// RVA: 0x170E510 Offset: 0x170E510 VA: 0x170E510
	private void UpdateIntroData(ActivityGroupDesc data) { }

	// RVA: 0x170EA5C Offset: 0x170EA5C VA: 0x170EA5C
	private void UpdateActivityInfo() { }

	// RVA: 0x170ED24 Offset: 0x170ED24 VA: 0x170ED24
	public void SetAD(string url) { }

	// RVA: 0x170EE64 Offset: 0x170EE64 VA: 0x170EE64
	private void OnDownloadFinish() { }

	// RVA: 0x170EEF0 Offset: 0x170EEF0 VA: 0x170EEF0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x170EFB0 Offset: 0x170EFB0 VA: 0x170EFB0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x170F034 Offset: 0x170F034 VA: 0x170F034
	public void .ctor() { }

	// RVA: 0x170F0C0 Offset: 0x170F0C0 VA: 0x170F0C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x170F0C8 Offset: 0x170F0C8 VA: 0x170F0C8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x170F0D0 Offset: 0x170F0D0 VA: 0x170F0D0
	public void <>iFixBaseProxy_OnUIClose() { }
}
