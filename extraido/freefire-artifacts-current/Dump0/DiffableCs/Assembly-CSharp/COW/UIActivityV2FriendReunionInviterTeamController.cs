// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviterTeamController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16732
{

	// Fields
	private UIActivityV2FriendReunionInviterTeamView m_View; // 0xB0
	private UIModelFriendReunion m_ModelFriendReunion; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private bool m_UseBigType; // 0xC8

	// Methods

	// RVA: 0x1F13F48 Offset: 0x1F13F48 VA: 0x1F13F48
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F13FF4 Offset: 0x1F13FF4 VA: 0x1F13FF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F1431C Offset: 0x1F1431C VA: 0x1F1431C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F14380 Offset: 0x1F14380 VA: 0x1F14380 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F143E4 Offset: 0x1F143E4 VA: 0x1F143E4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F0DA70 Offset: 0x1F0DA70 VA: 0x1F0DA70
	public void RefreshView() { }

	// RVA: 0x1F0D770 Offset: 0x1F0D770 VA: 0x1F0D770
	public void ChangeWidthForOnlyOne(bool flag) { }

	// RVA: 0x1F0DA08 Offset: 0x1F0DA08 VA: 0x1F0DA08
	public void SetBigType(bool flag) { }

	// RVA: 0x1F14448 Offset: 0x1F14448 VA: 0x1F14448 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F144D4 Offset: 0x1F144D4 VA: 0x1F144D4 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F145BC Offset: 0x1F145BC VA: 0x1F145BC Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1F1462C Offset: 0x1F1462C VA: 0x1F1462C Slot: 60
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1F14804 Offset: 0x1F14804 VA: 0x1F14804
	public void .ctor() { }

	// RVA: 0x1F1488C Offset: 0x1F1488C VA: 0x1F1488C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F14894 Offset: 0x1F14894 VA: 0x1F14894
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F1489C Offset: 0x1F1489C VA: 0x1F1489C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F148A4 Offset: 0x1F148A4 VA: 0x1F148A4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
