// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEVOGunPrivilegeToggleController : UIBaseController // TypeDefIndex: 16666
{

	// Fields
	private const int SelectFitBGBaseHeight = 75;
	private const int ScopeSelectItemHeight = 34;
	private const bool EnableSelectFitBG = false;
	private UIEVOGunPrivilegeToggleView m_View; // 0xB0
	private UISprite m_SelectFitBG; // 0xB8
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0xC0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xC8
	private bool m_IsSpecial; // 0xD0
	private bool m_OriginalState; // 0xD1
	private WeaponSkinFeature m_Feature; // 0xD4
	private EVOGunUIPrivilegeType m_PrivilegeType; // 0xD8
	private int m_Index; // 0xDC
	private IEvoGunPrivilegeInteractionHost m_InteractionHost; // 0xE0
	private bool m_IsNavigationCompactMode; // 0xE8
	private GameObject m_SweepVFX; // 0xF0

	// Methods

	// RVA: 0x1EA5484 Offset: 0x1EA5484 VA: 0x1EA5484
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EA5530 Offset: 0x1EA5530 VA: 0x1EA5530 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EA5BC0 Offset: 0x1EA5BC0 VA: 0x1EA5BC0 Slot: 40
	public override void Hide() { }

	// RVA: 0x1EA5D1C Offset: 0x1EA5D1C VA: 0x1EA5D1C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1EA5D90 Offset: 0x1EA5D90 VA: 0x1EA5D90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1EA58F8 Offset: 0x1EA58F8 VA: 0x1EA58F8
	private void SetupDefaultState() { }

	// RVA: 0x1EA5ED0 Offset: 0x1EA5ED0 VA: 0x1EA5ED0
	private void OnSoundConBtnClick() { }

	// RVA: 0x1EA61F4 Offset: 0x1EA61F4 VA: 0x1EA61F4
	private void OnOriginalToggleBtnClick() { }

	// RVA: 0x1EA63B8 Offset: 0x1EA63B8 VA: 0x1EA63B8
	private void OnSpecialToggleBtnClick() { }

	// RVA: 0x1EA574C Offset: 0x1EA574C VA: 0x1EA574C
	private void AddEventDelegate() { }

	// RVA: 0x1EA631C Offset: 0x1EA631C VA: 0x1EA631C
	private void RefreshToggleBtnState(bool isSpecial) { }

	// RVA: 0x1EA603C Offset: 0x1EA603C VA: 0x1EA603C
	private void NotifyInteractionHost() { }

	// RVA: 0x1EA5E28 Offset: 0x1EA5E28 VA: 0x1EA5E28
	private void StopSweepVFX() { }

	// RVA: 0x1EA64E4 Offset: 0x1EA64E4 VA: 0x1EA64E4
	public void SetData(SkinOwnAndOpenInfo skinOwndAndOpenInfo, WeaponSkinFeature feature = 14, EVOGunUIPrivilegeType privilegeType = 3, int index = 0) { }

	// RVA: 0x1EA66DC Offset: 0x1EA66DC VA: 0x1EA66DC
	public void SetInteractionHost(IEvoGunPrivilegeInteractionHost interactionHost) { }

	// RVA: 0x1EA5C30 Offset: 0x1EA5C30 VA: 0x1EA5C30
	public void SetScopeSelectItemCount(int itemCount) { }

	// RVA: 0x1EA6744 Offset: 0x1EA6744 VA: 0x1EA6744
	public void SetNavigationCompactMode(bool compactMode) { }

	// RVA: 0x1EA6A40 Offset: 0x1EA6A40 VA: 0x1EA6A40
	public void OnSelectNotify() { }

	// RVA: 0x1EA6A98 Offset: 0x1EA6A98 VA: 0x1EA6A98
	public WeaponSkinFeature GetCurrentFeature() { }

	// RVA: 0x1EA6AF8 Offset: 0x1EA6AF8 VA: 0x1EA6AF8
	public bool IsSpecialSelected() { }

	// RVA: 0x1EA6B58 Offset: 0x1EA6B58 VA: 0x1EA6B58
	public void OnSelect() { }

	// RVA: 0x1EA6C48 Offset: 0x1EA6C48 VA: 0x1EA6C48
	public void OnCancelSelect() { }

	// RVA: 0x1EA6D2C Offset: 0x1EA6D2C VA: 0x1EA6D2C
	public void PlaySweepVFX() { }

	// RVA: 0x1EA6FDC Offset: 0x1EA6FDC VA: 0x1EA6FDC
	public void RequestChangeSoundStat() { }

	// RVA: 0x1EA7214 Offset: 0x1EA7214 VA: 0x1EA7214
	public void .ctor() { }

	// RVA: 0x1EA72A4 Offset: 0x1EA72A4 VA: 0x1EA72A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EA72AC Offset: 0x1EA72AC VA: 0x1EA72AC
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1EA72B4 Offset: 0x1EA72B4 VA: 0x1EA72B4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1EA72BC Offset: 0x1EA72BC VA: 0x1EA72BC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
