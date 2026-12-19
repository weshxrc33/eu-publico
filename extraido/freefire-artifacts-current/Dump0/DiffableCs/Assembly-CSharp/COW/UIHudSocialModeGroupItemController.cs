// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSocialModeGroupItemController : UIBaseController // TypeDefIndex: 22062
{

	// Fields
	private UIHudSocialModeGroupItemController.SocialModeGroupItemState m_State; // 0xAC
	private UIHudSocialModeGroupItemView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private bool m_IsShowLobbyContainer; // 0xC0
	private UIHudSocialModeGroupController.SocialModeGroupItemData m_data; // 0xC8
	private bool IsLocalPlayer; // 0xD0
	private Color DefaultNickNameColor; // 0xD4
	private Color SelfNickNameColor; // 0xE4

	// Methods

	// RVA: 0x38F70A0 Offset: 0x38F70A0 VA: 0x38F70A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x38F714C Offset: 0x38F714C VA: 0x38F714C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38F5DB4 Offset: 0x38F5DB4 VA: 0x38F5DB4
	public void SetMemberState(UIHudSocialModeGroupController.SocialModeGroupItemData data, int index) { }

	// RVA: 0x38F7630 Offset: 0x38F7630 VA: 0x38F7630
	private void SetLocationState(int index) { }

	// RVA: 0x38F7540 Offset: 0x38F7540 VA: 0x38F7540
	private void SetReadyState(bool ready, bool leader) { }

	// RVA: 0x38F7908 Offset: 0x38F7908 VA: 0x38F7908
	private void OnClickSwitchBtn() { }

	// RVA: 0x38F7A68 Offset: 0x38F7A68 VA: 0x38F7A68
	private void RefreshLobbyShowState(bool state) { }

	// RVA: 0x38F746C Offset: 0x38F746C VA: 0x38F746C
	public void SetPlusState() { }

	// RVA: 0x38F602C Offset: 0x38F602C VA: 0x38F602C
	public void SetOnlySelf() { }

	// RVA: 0x38F7AD0 Offset: 0x38F7AD0 VA: 0x38F7AD0
	public UIWidget GetBG() { }

	// RVA: 0x38F3D84 Offset: 0x38F3D84 VA: 0x38F3D84
	public ulong GetAccountId() { }

	// RVA: 0x38F3E04 Offset: 0x38F3E04 VA: 0x38F3E04
	public void OnSyncOptionalMapResNtf(EGroup.PlayerPatchOptionalResStatus status) { }

	// RVA: 0x38F7B38 Offset: 0x38F7B38 VA: 0x38F7B38
	public void .ctor() { }

	// RVA: 0x38F7BC0 Offset: 0x38F7BC0 VA: 0x38F7BC0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SocialModeGroupItemState // TypeDefIndex: 22061
{

	// Fields
	public int value__; // 0x0
	public const UIHudSocialModeGroupItemController.SocialModeGroupItemState MemberState = 0;
	public const UIHudSocialModeGroupItemController.SocialModeGroupItemState PlusState = 1;
	public const UIHudSocialModeGroupItemController.SocialModeGroupItemState EmptyState = 2;
}
