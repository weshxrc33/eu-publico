// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_PrivilegeTimelineController : UIEvoGunPrivilegeTimelineController, IEvoGunPrivilegeInteractionHost // TypeDefIndex: 15267
{

	// Fields
	private UIModelWeaponSkinUpgrader m_WeaponSkinModel; // 0x110
	private Action<uint, int, WeaponSkinFeature> m_LevelClickHandler; // 0x118
	private bool m_ForceUnobtained; // 0x120
	private bool m_UsePreviewClaimState; // 0x121
	private uint m_RelayoutDelayKey; // 0x124

	// Methods

	// RVA: 0x190D698 Offset: 0x190D698 VA: 0x190D698
	public static ResourceID GetResourceID() { }

	// RVA: 0x190D6DC Offset: 0x190D6DC VA: 0x190D6DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x190D798 Offset: 0x190D798 VA: 0x190D798 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x190D864 Offset: 0x190D864 VA: 0x190D864
	public void SetForceUnobtained(bool forceUnobtained) { }

	// RVA: 0x190D8C4 Offset: 0x190D8C4 VA: 0x190D8C4
	public void SetLevelClickHandler(Action<uint, int, WeaponSkinFeature> levelClickHandler) { }

	// RVA: 0x190D92C Offset: 0x190D92C VA: 0x190D92C
	public void Refresh(uint skinId, uint preferredSkinId = 0, WeaponSkinFeature preferredFeature = 0) { }

	// RVA: 0x190DDC8 Offset: 0x190DDC8 VA: 0x190DDC8
	private void ScheduleRelayoutAfterPrivilegesCreated() { }

	// RVA: 0x190DEE4 Offset: 0x190DEE4 VA: 0x190DEE4
	private void RelayoutPrivilegesAfterCreated() { }

	// RVA: 0x190DF6C Offset: 0x190DF6C VA: 0x190DF6C Slot: 56
	public void OnPrivilegeSelected(EvoGunPrivilegeSelection selection) { }

	// RVA: 0x190E024 Offset: 0x190E024 VA: 0x190E024 Slot: 57
	public void OnPrivilegeDetailControlSelected(EVOGunUIPrivilegeType type, int index) { }

	// RVA: 0x190E094 Offset: 0x190E094 VA: 0x190E094 Slot: 58
	public void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x190E10C Offset: 0x190E10C VA: 0x190E10C Slot: 59
	public void SetSightReskinScope(uint scopeId) { }

	// RVA: 0x190E168 Offset: 0x190E168 VA: 0x190E168 Slot: 60
	public void OpenCustomizePrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature) { }

	// RVA: 0x190DC38 Offset: 0x190DC38 VA: 0x190DC38
	private void SetPreviewClaimedState(EvoGunPrivilegeTimelineData data) { }

	// RVA: 0x190DAB0 Offset: 0x190DAB0 VA: 0x190DAB0
	private void ClearOwnedState(EvoGunPrivilegeTimelineData data) { }

	// RVA: 0x190E1D8 Offset: 0x190E1D8 VA: 0x190E1D8
	public void .ctor() { }

	// RVA: 0x190E1E0 Offset: 0x190E1E0 VA: 0x190E1E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x190E1E8 Offset: 0x190E1E8 VA: 0x190E1E8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
