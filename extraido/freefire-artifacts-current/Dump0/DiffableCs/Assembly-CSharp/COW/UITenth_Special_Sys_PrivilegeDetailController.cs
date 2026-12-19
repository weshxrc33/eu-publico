// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UITenth_Special_Sys_PrivilegeDetailController : IEvoGunPrivilegeInteractionHost // TypeDefIndex: 15266
{

	// Fields
	private Func<Type, Transform, UIBaseController> m_OpenChildController; // 0x10
	private UIModelWeaponSkinUpgrader m_WeaponSkinModel; // 0x18
	private Transform m_UpgradeAttributesRoot; // 0x20
	private Transform m_UnlockAbilityRoot; // 0x28
	private Transform m_PrivilegeToggleRoot; // 0x30
	private Action<SkinOwnAndOpenInfo, WeaponSkinFeature, bool> m_PreviewHandler; // 0x38
	private UIEVOGunPrivilegeUpgradeAttributeController m_AttributeController; // 0x40
	private UIEvoGunPrivilegeUnlockAbilityController m_UnlockAbilityController; // 0x48
	private UIEVOGunPrivilegeToggleController m_ToggleController; // 0x50

	// Methods

	// RVA: 0x190C818 Offset: 0x190C818 VA: 0x190C818
	public void .ctor(Func<Type, Transform, UIBaseController> openChildController, UIModelWeaponSkinUpgrader weaponSkinModel, Transform upgradeAttributesRoot, Transform unlockAbilityRoot, Transform privilegeToggleRoot, Action<SkinOwnAndOpenInfo, WeaponSkinFeature, bool> previewHandler) { }

	// RVA: 0x190C8C8 Offset: 0x190C8C8 VA: 0x190C8C8
	public void Refresh(uint skinId, WeaponSkinFeature feature) { }

	// RVA: 0x190CC54 Offset: 0x190CC54 VA: 0x190CC54
	public void Hide() { }

	// RVA: 0x190CE28 Offset: 0x190CE28 VA: 0x190CE28
	private UIEVOGunPrivilegeUpgradeAttributeController GetOrCreateAttributeController() { }

	// RVA: 0x190D038 Offset: 0x190D038 VA: 0x190D038
	private UIEvoGunPrivilegeUnlockAbilityController GetOrCreateUnlockAbilityController() { }

	// RVA: 0x190D248 Offset: 0x190D248 VA: 0x190D248
	private UIEVOGunPrivilegeToggleController GetOrCreateToggleController() { }

	// RVA: 0x190D458 Offset: 0x190D458 VA: 0x190D458 Slot: 4
	public void OnPrivilegeSelected(EvoGunPrivilegeSelection selection) { }

	// RVA: 0x190D4B4 Offset: 0x190D4B4 VA: 0x190D4B4 Slot: 5
	public void OnPrivilegeDetailControlSelected(EVOGunUIPrivilegeType type, int index) { }

	// RVA: 0x190D524 Offset: 0x190D524 VA: 0x190D524 Slot: 6
	public void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x190D5CC Offset: 0x190D5CC VA: 0x190D5CC Slot: 7
	public void SetSightReskinScope(uint scopeId) { }

	// RVA: 0x190D628 Offset: 0x190D628 VA: 0x190D628 Slot: 8
	public void OpenCustomizePrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature) { }
}
