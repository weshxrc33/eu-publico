// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyNotificationGuildJoinController : UILobbyNotificationPopUpContentBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22554
{

	// Fields
	private UILobbyNotificationGuildJoinView m_View; // 0xB8
	private RequestJoinClanNtf m_RequestJoinClanNtf; // 0xC0
	private UIModelFriends m_ModelFriends; // 0xC8
	private bool m_NeedAddDataToAssist; // 0xD0
	private UIBaseProfileInfoController m_ProfileCtrl; // 0xD8

	// Properties
	protected override ENotificationPopUpType NotificationType { get; }
	private UIBaseProfileInfoController ProfileCtrl { get; }

	// Methods

	// RVA: 0x3B5E420 Offset: 0x3B5E420 VA: 0x3B5E420 Slot: 56
	protected override ENotificationPopUpType get_NotificationType() { }

	// RVA: 0x3B5E480 Offset: 0x3B5E480 VA: 0x3B5E480
	private UIBaseProfileInfoController get_ProfileCtrl() { }

	// RVA: 0x3B5E698 Offset: 0x3B5E698 VA: 0x3B5E698
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B5E744 Offset: 0x3B5E744 VA: 0x3B5E744 Slot: 61
	protected override void InitView() { }

	// RVA: 0x3B5E948 Offset: 0x3B5E948 VA: 0x3B5E948 Slot: 62
	protected override UIButton InitInteractionButton() { }

	// RVA: 0x3B5E9B0 Offset: 0x3B5E9B0 VA: 0x3B5E9B0 Slot: 57
	protected override void OnReset() { }

	[IDTag(1)]
	// RVA: 0x3B5EA1C Offset: 0x3B5EA1C VA: 0x3B5EA1C Slot: 58
	protected override void OnSetViewData(object data) { }

	[IDTag(0)]
	// RVA: 0x3B5EAF4 Offset: 0x3B5EAF4 VA: 0x3B5EAF4
	private void OnSetViewData(RequestJoinClanNtf data) { }

	// RVA: 0x3B5EC10 Offset: 0x3B5EC10 VA: 0x3B5EC10 Slot: 63
	protected override void OnInteractionBtnClick() { }

	// RVA: 0x3B5ED5C Offset: 0x3B5ED5C VA: 0x3B5ED5C Slot: 60
	public override void OnOutAnimFinished() { }

	// RVA: 0x3B5EE90 Offset: 0x3B5EE90 VA: 0x3B5EE90 Slot: 67
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B5EF1C Offset: 0x3B5EF1C VA: 0x3B5EF1C Slot: 66
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B5F040 Offset: 0x3B5F040 VA: 0x3B5F040
	public void .ctor() { }

	// RVA: 0x3B5F0CC Offset: 0x3B5F0CC VA: 0x3B5F0CC
	public void <>iFixBaseProxy_OnInteractionBtnClick() { }

	// RVA: 0x3B5F0D0 Offset: 0x3B5F0D0 VA: 0x3B5F0D0
	public void <>iFixBaseProxy_OnOutAnimFinished() { }
}
