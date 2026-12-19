// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyNotificationGuildInviteController : UILobbyNotificationPopUpContentBaseController // TypeDefIndex: 22553
{

	// Fields
	private UILobbyNotificationGuildInviteView m_View; // 0xB8
	private InviteToClanReq m_InviteToClanReq; // 0xC0
	private UIModelClan m_ModelClan; // 0xC8
	private bool m_NeedAddDataToAssist; // 0xD0

	// Properties
	protected override ENotificationPopUpType NotificationType { get; }

	// Methods

	// RVA: 0x3B5D394 Offset: 0x3B5D394 VA: 0x3B5D394 Slot: 56
	protected override ENotificationPopUpType get_NotificationType() { }

	// RVA: 0x3B5D3F4 Offset: 0x3B5D3F4 VA: 0x3B5D3F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B5D4A0 Offset: 0x3B5D4A0 VA: 0x3B5D4A0 Slot: 61
	protected override void InitView() { }

	// RVA: 0x3B5D68C Offset: 0x3B5D68C VA: 0x3B5D68C Slot: 62
	protected override UIButton InitInteractionButton() { }

	// RVA: 0x3B5D6F4 Offset: 0x3B5D6F4 VA: 0x3B5D6F4 Slot: 63
	protected override void OnInteractionBtnClick() { }

	// RVA: 0x3B5DC18 Offset: 0x3B5DC18 VA: 0x3B5DC18 Slot: 60
	public override void OnOutAnimFinished() { }

	// RVA: 0x3B5DD4C Offset: 0x3B5DD4C VA: 0x3B5DD4C Slot: 57
	protected override void OnReset() { }

	[IDTag(1)]
	// RVA: 0x3B5DDB8 Offset: 0x3B5DDB8 VA: 0x3B5DDB8 Slot: 58
	protected override void OnSetViewData(object data) { }

	[IDTag(0)]
	// RVA: 0x3B5DE90 Offset: 0x3B5DE90 VA: 0x3B5DE90
	private void OnSetViewData(InviteToClanReq data) { }

	// RVA: 0x3B5E2E0 Offset: 0x3B5E2E0 VA: 0x3B5E2E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B5E36C Offset: 0x3B5E36C VA: 0x3B5E36C
	private void <OnSetViewData>b__13_0() { }

	// RVA: 0x3B5E378 Offset: 0x3B5E378 VA: 0x3B5E378
	public void <>iFixBaseProxy_OnInteractionBtnClick() { }

	// RVA: 0x3B5E37C Offset: 0x3B5E37C VA: 0x3B5E37C
	public void <>iFixBaseProxy_OnOutAnimFinished() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 22552
{

	// Fields
	public UISecondConfirmContoller ctrl; // 0x10
	public UILobbyNotificationGuildInviteController <>4__this; // 0x18
	public ulong inviterId; // 0x20
	public ulong clanId; // 0x28

	// Methods

	// RVA: 0x3B5DC10 Offset: 0x3B5DC10 VA: 0x3B5DC10
	public void .ctor() { }

	// RVA: 0x3B5E3D0 Offset: 0x3B5E3D0 VA: 0x3B5E3D0
	internal void <OnInteractionBtnClick>b__0() { }
}
