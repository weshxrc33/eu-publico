// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyNotificationGuildRecommendController : UILobbyNotificationPopUpContentBaseController // TypeDefIndex: 22555
{

	// Fields
	private UILobbyNotificationGuildRecommendView m_View; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private UIModelClan m_ModelClan; // 0xC8
	private ClanInfo m_ClanInfo; // 0xD0

	// Properties
	protected override ENotificationPopUpType NotificationType { get; }

	// Methods

	// RVA: 0x3B5F124 Offset: 0x3B5F124 VA: 0x3B5F124 Slot: 56
	protected override ENotificationPopUpType get_NotificationType() { }

	// RVA: 0x3B5F184 Offset: 0x3B5F184 VA: 0x3B5F184
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B5F230 Offset: 0x3B5F230 VA: 0x3B5F230 Slot: 61
	protected override void InitView() { }

	// RVA: 0x3B5F458 Offset: 0x3B5F458 VA: 0x3B5F458 Slot: 62
	protected override UIButton InitInteractionButton() { }

	// RVA: 0x3B5F4C0 Offset: 0x3B5F4C0 VA: 0x3B5F4C0 Slot: 57
	protected override void OnReset() { }

	[IDTag(1)]
	// RVA: 0x3B5F52C Offset: 0x3B5F52C VA: 0x3B5F52C Slot: 58
	protected override void OnSetViewData(object data) { }

	[IDTag(0)]
	// RVA: 0x3B5F604 Offset: 0x3B5F604 VA: 0x3B5F604
	private void OnSetViewData(ClanInfo data) { }

	// RVA: 0x3B5FAA4 Offset: 0x3B5FAA4 VA: 0x3B5FAA4 Slot: 63
	protected override void OnInteractionBtnClick() { }

	// RVA: 0x3B5FCCC Offset: 0x3B5FCCC VA: 0x3B5FCCC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B5FD54 Offset: 0x3B5FD54 VA: 0x3B5FD54
	private void <OnSetViewData>b__11_0() { }

	// RVA: 0x3B5FD60 Offset: 0x3B5FD60 VA: 0x3B5FD60
	public void <>iFixBaseProxy_OnInteractionBtnClick() { }
}
