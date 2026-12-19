// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudWeaponSwitchController : UIBaseController // TypeDefIndex: 22286
{

	// Fields
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 268435456;
	protected UIHudWeaponSwitchView m_View; // 0xB0
	private UIHudWeaponSwitchInfoController m_Primary1WeaponController; // 0xB8
	private UIHudWeaponSwitchInfoController m_Primary2WeaponController; // 0xC0
	private UIHudWeaponSwitchInfoController m_SecondaryWeaponController; // 0xC8
	private UIHudWeaponSwitchInfoController m_MeleeWeaponController; // 0xD0
	private List<UIHudBuildingSwitchInfoController> m_BuildingSwitchBtns; // 0xD8
	private bool m_IsPlayerEffectForSwithWeaponMode; // 0xE0
	private uint m_DelayCallEffectKord; // 0xE4
	private bool m_NeedReposition; // 0xE8
	private List<LLKBKJNHFAO> m_templist; // 0xF0

	// Methods

	// RVA: 0x3A0CC24 Offset: 0x3A0CC24 VA: 0x3A0CC24
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A0CCD8 Offset: 0x3A0CCD8 VA: 0x3A0CCD8 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x3A0CEB4 Offset: 0x3A0CEB4 VA: 0x3A0CEB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A0D028 Offset: 0x3A0D028 VA: 0x3A0D028 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3A0DDAC Offset: 0x3A0DDAC VA: 0x3A0DDAC Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3A0DE0C Offset: 0x3A0DE0C VA: 0x3A0DE0C
	public static bool DontDestroy() { }

	// RVA: 0x3A0D828 Offset: 0x3A0D828 VA: 0x3A0D828
	private void RegisterEvents() { }

	// RVA: 0x3A0DE58 Offset: 0x3A0DE58 VA: 0x3A0DE58
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x3A0E014 Offset: 0x3A0E014 VA: 0x3A0E014
	private void RefreshBuildingVisibility(bool show) { }

	// RVA: 0x3A0E09C Offset: 0x3A0E09C VA: 0x3A0E09C
	private void RefreshNormalObjVisibility(bool show) { }

	// RVA: 0x3A0E124 Offset: 0x3A0E124 VA: 0x3A0E124
	private void RefreshAlpha(float alpha) { }

	// RVA: 0x3A0E1BC Offset: 0x3A0E1BC VA: 0x3A0E1BC
	private void RefreshCtrlVisibility(bool show) { }

	// RVA: 0x3A0E254 Offset: 0x3A0E254 VA: 0x3A0E254
	private void RefreshGridVisibility(bool show) { }

	// RVA: 0x3A0E2DC Offset: 0x3A0E2DC VA: 0x3A0E2DC
	private void OnEquipAttachment(InventoryAttachmentEquipStateChangedContext data) { }

	// RVA: 0x3A0E700 Offset: 0x3A0E700 VA: 0x3A0E700
	private void OnMoblieHardwareInput() { }

	// RVA: 0x3A0E81C Offset: 0x3A0E81C VA: 0x3A0E81C
	private void RefreshUIByWeaponOnHand(int data) { }

	// RVA: 0x3A0EB4C Offset: 0x3A0EB4C VA: 0x3A0EB4C
	private void CheckWeaponInvaid() { }

	// RVA: 0x3A0EF14 Offset: 0x3A0EF14 VA: 0x3A0EF14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A0F05C Offset: 0x3A0F05C VA: 0x3A0F05C
	private void OnWeaponPinMark(PBJFPNMNEIK equipSlot) { }

	// RVA: 0x3A0F414 Offset: 0x3A0F414 VA: 0x3A0F414
	private void OnWeaponModeSwitched(bool flag) { }

	// RVA: 0x3A0F488 Offset: 0x3A0F488 VA: 0x3A0F488
	private void OnSecondWeaponDataEffectiveChanged(bool effective) { }

	// RVA: 0x3A0F5AC Offset: 0x3A0F5AC VA: 0x3A0F5AC
	private void OnChangeDepth(uint data) { }

	// RVA: 0x3A0DD38 Offset: 0x3A0DD38 VA: 0x3A0DD38
	private void EnableClickMask(bool enable) { }

	// RVA: 0x3A0F638 Offset: 0x3A0F638 VA: 0x3A0F638
	private void Update() { }

	// RVA: 0x3A0FEC8 Offset: 0x3A0FEC8 VA: 0x3A0FEC8
	private void ShowSwitchWeaponTutorial(int data) { }

	// RVA: 0x3A10248 Offset: 0x3A10248 VA: 0x3A10248
	private void ShowSwitchWeaponTutorialInForceTutorial() { }

	// RVA: 0x3A0F908 Offset: 0x3A0F908 VA: 0x3A0F908
	private void RefreshBuildingInfo(LGDPEFPFOBK item) { }

	// RVA: 0x3A103A8 Offset: 0x3A103A8 VA: 0x3A103A8
	private void OnShowWeaponAffixTip(ShowHudOnceEffectContext ctx) { }

	// RVA: 0x3A105CC Offset: 0x3A105CC VA: 0x3A105CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A106D8 Offset: 0x3A106D8 VA: 0x3A106D8
	private void <OnSecondWeaponDataEffectiveChanged>b__30_0() { }

	// RVA: 0x3A106E0 Offset: 0x3A106E0 VA: 0x3A106E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A106E8 Offset: 0x3A106E8 VA: 0x3A106E8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3A106F0 Offset: 0x3A106F0 VA: 0x3A106F0
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x3A106F8 Offset: 0x3A106F8 VA: 0x3A106F8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3A10700 Offset: 0x3A10700 VA: 0x3A10700
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }
}
