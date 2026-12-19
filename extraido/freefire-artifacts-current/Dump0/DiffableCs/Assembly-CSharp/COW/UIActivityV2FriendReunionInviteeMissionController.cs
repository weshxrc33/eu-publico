// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviteeMissionController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16720
{

	// Fields
	private UIActivityV2FriendReunionInviteeMissionView m_View; // 0xB0
	private UIModelFriendReunion m_ModelFriendReunion; // 0xB8
	private CallbackTaskDesc m_TaskDesc; // 0xC0
	private CallbackTaskInfo m_TaskInfo; // 0xC8
	private List<UIStandardItemMiniController> m_ListRewardItem; // 0xD0

	// Methods

	// RVA: 0x1F092F8 Offset: 0x1F092F8 VA: 0x1F092F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F093A4 Offset: 0x1F093A4 VA: 0x1F093A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F09644 Offset: 0x1F09644 VA: 0x1F09644 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F096A8 Offset: 0x1F096A8 VA: 0x1F096A8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F0970C Offset: 0x1F0970C VA: 0x1F0970C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F088AC Offset: 0x1F088AC VA: 0x1F088AC
	public void SetViewData(CallbackTaskDesc taskDesc) { }

	// RVA: 0x1F08A18 Offset: 0x1F08A18 VA: 0x1F08A18
	public void SetLineState(bool show) { }

	// RVA: 0x1F0A0B0 Offset: 0x1F0A0B0 VA: 0x1F0A0B0
	private void InitUIState() { }

	// RVA: 0x1F09770 Offset: 0x1F09770 VA: 0x1F09770
	private void SetAwardItemUI() { }

	// RVA: 0x1F09AE0 Offset: 0x1F09AE0 VA: 0x1F09AE0
	private void SetBtnStateUI() { }

	// RVA: 0x1F0A160 Offset: 0x1F0A160 VA: 0x1F0A160
	private void OnBtnOperateClick() { }

	// RVA: 0x1F0A5B4 Offset: 0x1F0A5B4 VA: 0x1F0A5B4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F0A640 Offset: 0x1F0A640 VA: 0x1F0A640 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F0A70C Offset: 0x1F0A70C VA: 0x1F0A70C
	public void .ctor() { }

	// RVA: 0x1F0A7C4 Offset: 0x1F0A7C4 VA: 0x1F0A7C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F0A7CC Offset: 0x1F0A7CC VA: 0x1F0A7CC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F0A7D4 Offset: 0x1F0A7D4 VA: 0x1F0A7D4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F0A7DC Offset: 0x1F0A7DC VA: 0x1F0A7DC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
