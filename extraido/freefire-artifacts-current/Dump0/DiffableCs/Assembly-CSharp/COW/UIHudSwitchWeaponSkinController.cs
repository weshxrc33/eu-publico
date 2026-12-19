// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSwitchWeaponSkinController : UIHudButtonBaseController // TypeDefIndex: 22108
{

	// Fields
	private UIHudSwitchWeaponSkinView m_View; // 0xB8
	private bool m_PlaySwitchEffect; // 0xC0
	private uint m_SwitchWeaponSkinID; // 0xC4
	private bool m_CanCombine; // 0xC8
	private bool m_IsWeaponSkinSwitch; // 0xC9
	private VisualInstanceHolder instanceHolder; // 0xD0
	private bool m_CanSwitch; // 0xD8

	// Methods

	// RVA: 0x392C934 Offset: 0x392C934 VA: 0x392C934
	public static ResourceID GetResourceID() { }

	// RVA: 0x392C9E8 Offset: 0x392C9E8 VA: 0x392C9E8 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x392CA48 Offset: 0x392CA48 VA: 0x392CA48
	public static bool DontDestroy() { }

	// RVA: 0x392CA94 Offset: 0x392CA94 VA: 0x392CA94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x392CC10 Offset: 0x392CC10 VA: 0x392CC10 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x392CF04 Offset: 0x392CF04 VA: 0x392CF04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x392CFA0 Offset: 0x392CFA0 VA: 0x392CFA0
	protected void OnWeaponSkinSwitched(uint weaponSkinID) { }

	// RVA: 0x392D010 Offset: 0x392D010 VA: 0x392D010
	protected void OnWeaponSkinChanged(UpdataSwitchWeaponSkinForBtnContext ctx) { }

	// RVA: 0x392D2A4 Offset: 0x392D2A4 VA: 0x392D2A4
	private void ClearSwitchEffect() { }

	// RVA: 0x392D328 Offset: 0x392D328 VA: 0x392D328
	private void ClearSwitchIcon() { }

	// RVA: 0x392D444 Offset: 0x392D444 VA: 0x392D444
	private void SetSwitchIcon(ResourceID iconID) { }

	// RVA: 0x392D538 Offset: 0x392D538 VA: 0x392D538
	private void OnBtnSwitchClick() { }

	// RVA: 0x392D594 Offset: 0x392D594 VA: 0x392D594
	private void OnCanSwitchChanged(UpdateCanSwitchContext ctx) { }

	// RVA: 0x392DBA0 Offset: 0x392DBA0 VA: 0x392DBA0
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x392DD2C Offset: 0x392DD2C VA: 0x392DD2C
	private void OnCanCombineChanged(bool flag, bool flag1) { }

	// RVA: 0x392D8B8 Offset: 0x392D8B8 VA: 0x392D8B8
	private bool CheckNeedHideWhenCanCombine() { }

	// RVA: 0x392D998 Offset: 0x392D998 VA: 0x392D998
	private bool CheckNeedHideWhenWeaponSkinNotDownloaded(LLKBKJNHFAO weapon) { }

	// RVA: 0x392DE78 Offset: 0x392DE78 VA: 0x392DE78 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x392DF00 Offset: 0x392DF00 VA: 0x392DF00
	public void .ctor() { }

	// RVA: 0x392DF08 Offset: 0x392DF08 VA: 0x392DF08
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x392DF10 Offset: 0x392DF10 VA: 0x392DF10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x392DF18 Offset: 0x392DF18 VA: 0x392DF18
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x392DF20 Offset: 0x392DF20 VA: 0x392DF20
	public void <>iFixBaseProxy_OnUIDestory() { }
}
