// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCLobbyContainerController : UIBaseController // TypeDefIndex: 19524
{

	// Fields
	private UIHudLobbyContainerView m_View; // 0xB0
	private UILobbyV2InviteGroupBoxController m_InviteGroupBox; // 0xB8
	private UIClickMask m_ClickMask; // 0xC0
	private UIBriefBoxController m_BriefBoxCtrl; // 0xC8

	// Methods

	// RVA: 0x2C10EA4 Offset: 0x2C10EA4 VA: 0x2C10EA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C10F50 Offset: 0x2C10F50 VA: 0x2C10F50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C110EC Offset: 0x2C110EC VA: 0x2C110EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2C11150 Offset: 0x2C11150 VA: 0x2C11150 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2C11664 Offset: 0x2C11664 VA: 0x2C11664 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2C116F4 Offset: 0x2C116F4 VA: 0x2C116F4
	private void OnClickClickMask() { }

	// RVA: 0x2C11794 Offset: 0x2C11794 VA: 0x2C11794
	private void OnOpenBriefBox(UiOpenBriefBoxContext data) { }

	// RVA: 0x2C11468 Offset: 0x2C11468 VA: 0x2C11468
	private void OpenInviteGroupBox(GroupInviteMemberType defaultInviteType = 6) { }

	// RVA: 0x2C11A28 Offset: 0x2C11A28 VA: 0x2C11A28
	private void ShowContainer() { }

	// RVA: 0x2C11CC4 Offset: 0x2C11CC4 VA: 0x2C11CC4
	private void HideContainer() { }

	// RVA: 0x2C11C00 Offset: 0x2C11C00 VA: 0x2C11C00
	private void SetControllerState(UIBaseController ctrl, bool state) { }

	// RVA: 0x2C115EC Offset: 0x2C115EC VA: 0x2C115EC
	public void SetState(bool state) { }

	// RVA: 0x2C11E2C Offset: 0x2C11E2C VA: 0x2C11E2C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2C11EB4 Offset: 0x2C11EB4 VA: 0x2C11EB4
	private void <OnUIOpen>b__7_0() { }

	[CompilerGenerated]
	// RVA: 0x2C11F18 Offset: 0x2C11F18 VA: 0x2C11F18
	private void <ShowContainer>b__12_0() { }

	// RVA: 0x2C11F7C Offset: 0x2C11F7C VA: 0x2C11F7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C11F84 Offset: 0x2C11F84 VA: 0x2C11F84
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2C11F8C Offset: 0x2C11F8C VA: 0x2C11F8C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2C11F94 Offset: 0x2C11F94 VA: 0x2C11F94
	public void <>iFixBaseProxy_OnDestroy() { }
}
