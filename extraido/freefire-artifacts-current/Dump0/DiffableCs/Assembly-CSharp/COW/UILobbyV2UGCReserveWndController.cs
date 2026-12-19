// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2UGCReserveWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22616
{

	// Fields
	private UILobbyV2UGCReserveWndView m_View; // 0xF0
	private UIModelTeamReserve m_ModelTeamReserve; // 0xF8
	private ulong m_AccountID; // 0x100
	protected UIModelSceneEdit m_ModelSceneEdit; // 0x108
	private SceneEditSlotInfo m_SlotInfo; // 0x110
	private string m_WorkshopCode; // 0x118

	// Methods

	// RVA: 0x3BC75E8 Offset: 0x3BC75E8 VA: 0x3BC75E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BC7694 Offset: 0x3BC7694 VA: 0x3BC7694 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BC7AF0 Offset: 0x3BC7AF0 VA: 0x3BC7AF0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3BC7B54 Offset: 0x3BC7B54 VA: 0x3BC7B54 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3BC7BB4 Offset: 0x3BC7BB4 VA: 0x3BC7BB4
	private void OnReserveBtnClick() { }

	// RVA: 0x3BC7F04 Offset: 0x3BC7F04 VA: 0x3BC7F04
	private void OnWorkshopDetailClick() { }

	// RVA: 0x3BC7A28 Offset: 0x3BC7A28 VA: 0x3BC7A28
	public void SetReserveDefaultBtnState() { }

	// RVA: 0x3BC8100 Offset: 0x3BC8100 VA: 0x3BC8100
	public void SetViewData(ulong accountID, string workshopCode) { }

	// RVA: 0x3BC8190 Offset: 0x3BC8190 VA: 0x3BC8190
	public void SetReserveStatus() { }

	// RVA: 0x3BC82D4 Offset: 0x3BC82D4 VA: 0x3BC82D4
	public void SetPosition(Vector3 itemPos) { }

	// RVA: 0x3BC8380 Offset: 0x3BC8380 VA: 0x3BC8380 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3BC8504 Offset: 0x3BC8504 VA: 0x3BC8504 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3BC8590 Offset: 0x3BC8590 VA: 0x3BC8590
	public void .ctor() { }

	// RVA: 0x3BC8598 Offset: 0x3BC8598 VA: 0x3BC8598
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BC85A0 Offset: 0x3BC85A0 VA: 0x3BC85A0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3BC85A8 Offset: 0x3BC85A8 VA: 0x3BC85A8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
