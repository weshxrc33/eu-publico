// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponSysEntranceController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23887
{

	// Fields
	private UIWeaponSysEntranceView m_View; // 0xF0
	private UIModelWeaponSkinUpgrader m_ModelWsu; // 0xF8
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0x100
	private UIModelUser m_ModelUser; // 0x108
	private UILockController m_WeaponProficiencyLockCtrl; // 0x110
	private UILockController m_WeaponSkinUpgraderLockCtrl; // 0x118
	private uint m_VfxDelayCallId; // 0x120

	// Methods

	// RVA: 0x4185BE8 Offset: 0x4185BE8 VA: 0x4185BE8 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x4185C44 Offset: 0x4185C44 VA: 0x4185C44
	public static ResourceID GetResourceID() { }

	// RVA: 0x4185CF0 Offset: 0x4185CF0 VA: 0x4185CF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4186B04 Offset: 0x4186B04 VA: 0x4186B04 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4186B68 Offset: 0x4186B68 VA: 0x4186B68 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4186C80 Offset: 0x4186C80 VA: 0x4186C80 Slot: 68
	protected override void OnInitDepth() { }

	// RVA: 0x4186FEC Offset: 0x4186FEC VA: 0x4186FEC Slot: 55
	protected override void OnRecycleUIGameObject() { }

	// RVA: 0x4187244 Offset: 0x4187244 VA: 0x4187244
	private void OnWeaponSkinUpgraderClick() { }

	// RVA: 0x4187530 Offset: 0x4187530 VA: 0x4187530
	private void GotoEvoGun() { }

	// RVA: 0x41876DC Offset: 0x41876DC VA: 0x41876DC
	private void GotoSkinLobby() { }

	// RVA: 0x418781C Offset: 0x418781C VA: 0x418781C
	private void GotoWeaponProficiency() { }

	// RVA: 0x4187484 Offset: 0x4187484 VA: 0x4187484
	private void StopVfx() { }

	// RVA: 0x41879BC Offset: 0x41879BC VA: 0x41879BC
	private void OnWeaponSkiEnternClick() { }

	// RVA: 0x4187B70 Offset: 0x4187B70 VA: 0x4187B70
	private void OnWeaponProficiencyClick() { }

	// RVA: 0x4187E14 Offset: 0x4187E14 VA: 0x4187E14
	private void RefreshEntranceCDNBG() { }

	// RVA: 0x418801C Offset: 0x418801C VA: 0x418801C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x418661C Offset: 0x418661C VA: 0x418661C
	private void RefreshWsuRedPoint() { }

	// RVA: 0x418697C Offset: 0x418697C VA: 0x418697C
	private void RefreshWeaponProficiencyEntrance() { }

	// RVA: 0x418630C Offset: 0x418630C VA: 0x418630C
	private void RefreshLevelEntrance() { }

	// RVA: 0x418814C Offset: 0x418814C VA: 0x418814C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4188208 Offset: 0x4188208 VA: 0x4188208
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4188210 Offset: 0x4188210 VA: 0x4188210
	private void <RefreshEntranceCDNBG>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x41882C0 Offset: 0x41882C0 VA: 0x41882C0
	private void <RefreshEntranceCDNBG>b__21_1() { }

	// RVA: 0x4188370 Offset: 0x4188370 VA: 0x4188370
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x41883EC Offset: 0x41883EC VA: 0x41883EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41883F4 Offset: 0x41883F4 VA: 0x41883F4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x41883FC Offset: 0x41883FC VA: 0x41883FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4188404 Offset: 0x4188404 VA: 0x4188404
	public void <>iFixBaseProxy_OnInitDepth() { }

	// RVA: 0x418840C Offset: 0x418840C VA: 0x418840C
	public void <>iFixBaseProxy_OnRecycleUIGameObject() { }
}
