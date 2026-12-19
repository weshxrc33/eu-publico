// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSwitchWeaponController : UIHudButtonBaseController // TypeDefIndex: 22107
{

	// Fields
	private UIHudSwitchWeaponView m_View; // 0xB8
	private bool m_PlayEffect; // 0xC0
	private bool m_PlaySwitchEffect; // 0xC1
	private uint m_SwitchWeaponSkinID; // 0xC4
	private uint m_SpriteSecondTicket; // 0xC8
	private bool m_CanCombine; // 0xCC
	private bool m_IsWeaponSkinSwitch; // 0xCD
	private VisualInstanceHolder instanceHolder; // 0xD0
	private bool m_CanSwitch; // 0xD8

	// Methods

	// RVA: 0x392AC10 Offset: 0x392AC10 VA: 0x392AC10
	public static ResourceID GetResourceID() { }

	// RVA: 0x392ACBC Offset: 0x392ACBC VA: 0x392ACBC Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x392AD1C Offset: 0x392AD1C VA: 0x392AD1C
	public static bool DontDestroy() { }

	// RVA: 0x392AD68 Offset: 0x392AD68 VA: 0x392AD68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x392AEE4 Offset: 0x392AEE4 VA: 0x392AEE4 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x392B2F0 Offset: 0x392B2F0 VA: 0x392B2F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x392B5D4 Offset: 0x392B5D4 VA: 0x392B5D4
	private void OnBtnSwitchClick() { }

	// RVA: 0x392B630 Offset: 0x392B630 VA: 0x392B630
	protected void OnWeaponSkinSwitched(uint weaponSkinID) { }

	// RVA: 0x392B6A0 Offset: 0x392B6A0 VA: 0x392B6A0
	protected void OnWeaponSkinChanged(UpdataSwitchWeaponSkinForBtnContext ctx) { }

	// RVA: 0x392B930 Offset: 0x392B930 VA: 0x392B930
	private void ClearSwitchEffect() { }

	// RVA: 0x392B9B4 Offset: 0x392B9B4 VA: 0x392B9B4
	private void ClearSwitchIcon() { }

	// RVA: 0x392BAE0 Offset: 0x392BAE0 VA: 0x392BAE0
	private void SetSwitchIcon(ResourceID iconID) { }

	// RVA: 0x392BC6C Offset: 0x392BC6C VA: 0x392BC6C
	private void OnCanSwitchChanged(UpdateCanSwitchContext ctx) { }

	// RVA: 0x392C548 Offset: 0x392C548 VA: 0x392C548
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x392C6C0 Offset: 0x392C6C0 VA: 0x392C6C0
	private void OnWeaponSwitched() { }

	// RVA: 0x392C724 Offset: 0x392C724 VA: 0x392C724
	private void OnCanCombineChanged(bool flag, bool flag1) { }

	// RVA: 0x392C260 Offset: 0x392C260 VA: 0x392C260
	private bool CheckNeedHideWhenCanCombine() { }

	// RVA: 0x392C340 Offset: 0x392C340 VA: 0x392C340
	private bool CheckNeedHideWhenWeaponSkinNotDownloaded(LLKBKJNHFAO weapon) { }

	// RVA: 0x392C884 Offset: 0x392C884 VA: 0x392C884 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x392C90C Offset: 0x392C90C VA: 0x392C90C
	public void .ctor() { }

	// RVA: 0x392C914 Offset: 0x392C914 VA: 0x392C914
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x392C91C Offset: 0x392C91C VA: 0x392C91C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x392C924 Offset: 0x392C924 VA: 0x392C924
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x392C92C Offset: 0x392C92C VA: 0x392C92C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESwitchWeaponType // TypeDefIndex: 22106
{

	// Fields
	public int value__; // 0x0
	public const UIHudSwitchWeaponController.ESwitchWeaponType ESwitchWeaponType_Weapon = 0;
	public const UIHudSwitchWeaponController.ESwitchWeaponType ESwitchWeaponType_Skin = 1;
	public const UIHudSwitchWeaponController.ESwitchWeaponType ESwitchWeaponType_WeaponAndSkin = 2;
}
