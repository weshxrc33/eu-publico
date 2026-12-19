// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviterProgressItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16728
{

	// Fields
	private UIActivityV2FriendReunionInviterProgressItemView m_View; // 0xB0
	private CallbackProcessDesc m_Data; // 0xB8
	private UIStandardItemMiniController m_StandardItemMiniController; // 0xC0
	private UIActivityV2FriendReunionInviterProgressController m_ParentCtrl; // 0xC8
	private UIModelFriendReunion m_ModelFriendReunion; // 0xD0
	private int m_Index; // 0xD8
	private UIActivityV2FriendReunionInviterProgressItemController.InviterAwardType m_InviterAwardType; // 0xDC

	// Properties
	private UIActivityV2FriendReunionInviterProgressController ParentCtrlProgress { get; }
	public bool CheckNeedShowDetailPop { get; }

	// Methods

	// RVA: 0x1F10550 Offset: 0x1F10550 VA: 0x1F10550
	private UIActivityV2FriendReunionInviterProgressController get_ParentCtrlProgress() { }

	// RVA: 0x1F106DC Offset: 0x1F106DC VA: 0x1F106DC
	public bool get_CheckNeedShowDetailPop() { }

	// RVA: 0x1F10784 Offset: 0x1F10784 VA: 0x1F10784
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F10830 Offset: 0x1F10830 VA: 0x1F10830 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F10C4C Offset: 0x1F10C4C VA: 0x1F10C4C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F10CB0 Offset: 0x1F10CB0 VA: 0x1F10CB0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F10D14 Offset: 0x1F10D14 VA: 0x1F10D14 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F10AD8 Offset: 0x1F10AD8 VA: 0x1F10AD8
	private void InitUIView() { }

	// RVA: 0x1F10D78 Offset: 0x1F10D78 VA: 0x1F10D78
	private void InitScoreNum() { }

	// RVA: 0x1F10E04 Offset: 0x1F10E04 VA: 0x1F10E04
	private void RefreshView() { }

	// RVA: 0x1F10E74 Offset: 0x1F10E74 VA: 0x1F10E74
	private void RefreshNormalClaimState() { }

	// RVA: 0x1F113A4 Offset: 0x1F113A4 VA: 0x1F113A4
	private void RefreshRedTip() { }

	// RVA: 0x1F0FD24 Offset: 0x1F0FD24 VA: 0x1F0FD24
	public void SetViewData(CallbackProcessDesc data, int index) { }

	// RVA: 0x1F11528 Offset: 0x1F11528 VA: 0x1F11528
	private void ProcessAwardUI() { }

	// RVA: 0x1F10FD4 Offset: 0x1F10FD4 VA: 0x1F10FD4
	private void RefreshBigRewardClaimState() { }

	// RVA: 0x1F1145C Offset: 0x1F1145C VA: 0x1F1145C
	private void ProcessAwardType() { }

	// RVA: 0x1F119A0 Offset: 0x1F119A0 VA: 0x1F119A0
	private void OnBtnItemClicked() { }

	// RVA: 0x1F11DA8 Offset: 0x1F11DA8 VA: 0x1F11DA8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F11E34 Offset: 0x1F11E34 VA: 0x1F11E34 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F11F30 Offset: 0x1F11F30 VA: 0x1F11F30
	public void .ctor() { }

	// RVA: 0x1F11FB8 Offset: 0x1F11FB8 VA: 0x1F11FB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F11FC0 Offset: 0x1F11FC0 VA: 0x1F11FC0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F11FC8 Offset: 0x1F11FC8 VA: 0x1F11FC8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F11FD0 Offset: 0x1F11FD0 VA: 0x1F11FD0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum InviterAwardType // TypeDefIndex: 16727
{

	// Fields
	public int value__; // 0x0
	public const UIActivityV2FriendReunionInviterProgressItemController.InviterAwardType Normal = 0;
	public const UIActivityV2FriendReunionInviterProgressItemController.InviterAwardType Finished = 1;
	public const UIActivityV2FriendReunionInviterProgressItemController.InviterAwardType Claimed = 2;
}
