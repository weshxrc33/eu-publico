// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviterRecallController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16729
{

	// Fields
	private UIActivityV2FriendReunionInviterRecallView m_View; // 0xB0
	private UIModelFriendReunion m_ModelFriendReunion; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private bool m_UseBigType; // 0xC8

	// Methods

	// RVA: 0x1F11FD8 Offset: 0x1F11FD8 VA: 0x1F11FD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F12084 Offset: 0x1F12084 VA: 0x1F12084 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F123D4 Offset: 0x1F123D4 VA: 0x1F123D4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F12438 Offset: 0x1F12438 VA: 0x1F12438 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F1249C Offset: 0x1F1249C VA: 0x1F1249C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F0D3D0 Offset: 0x1F0D3D0 VA: 0x1F0D3D0
	public void RefreshView() { }

	// RVA: 0x1F0D118 Offset: 0x1F0D118 VA: 0x1F0D118
	public void ChangeWidthForOnlyOne(bool flag) { }

	// RVA: 0x1F0D368 Offset: 0x1F0D368 VA: 0x1F0D368
	public void SetBigType(bool flag) { }

	// RVA: 0x1F125A0 Offset: 0x1F125A0 VA: 0x1F125A0
	private void OnBtnQuickRecallClick() { }

	// RVA: 0x1F12A0C Offset: 0x1F12A0C VA: 0x1F12A0C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1F12A7C Offset: 0x1F12A7C VA: 0x1F12A7C Slot: 60
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1F12C54 Offset: 0x1F12C54 VA: 0x1F12C54 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F12CE0 Offset: 0x1F12CE0 VA: 0x1F12CE0 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F12DC8 Offset: 0x1F12DC8 VA: 0x1F12DC8
	public void .ctor() { }

	// RVA: 0x1F12E50 Offset: 0x1F12E50 VA: 0x1F12E50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F12E58 Offset: 0x1F12E58 VA: 0x1F12E58
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F12E60 Offset: 0x1F12E60 VA: 0x1F12E60
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F12E68 Offset: 0x1F12E68 VA: 0x1F12E68
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
