// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSFRoleplayRoleEnergyController : UIBaseController // TypeDefIndex: 19147
{

	// Fields
	private UIHudSFRoleplayRoleEnergyView m_View; // 0xB0
	private uint m_BasicMaxEnergy; // 0xB8
	private const string m_DefaultIconName = "SF50_Small_Profession_Icon_Null";
	private bool m_CanClick; // 0xBC
	private uint m_RoleId; // 0xC0
	private UIClickMask m_ClickMask; // 0xC8
	private uint m_EneygyTipsDelayID; // 0xD0
	private ResourceID m_RoleUIFXResId; // 0xD4
	private VisualInstanceHolder m_UIFXHolder; // 0xD8
	private uint m_DelayCallHideBurstId; // 0xE0
	private GameObject m_BurstObj; // 0xE8

	// Methods

	// RVA: 0x2A59498 Offset: 0x2A59498 VA: 0x2A59498
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A5954C Offset: 0x2A5954C VA: 0x2A5954C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A598BC Offset: 0x2A598BC VA: 0x2A598BC Slot: 40
	public override void Hide() { }

	// RVA: 0x2A59D14 Offset: 0x2A59D14 VA: 0x2A59D14 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2A5A01C Offset: 0x2A5A01C VA: 0x2A5A01C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2A5A0BC Offset: 0x2A5A0BC VA: 0x2A5A0BC
	private void OnEnergyBtnClick() { }

	// RVA: 0x2A5A444 Offset: 0x2A5A444 VA: 0x2A5A444
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x2A59DAC Offset: 0x2A59DAC VA: 0x2A59DAC
	public void RefreshEnergy(bool showGuide) { }

	// RVA: 0x2A5A4B8 Offset: 0x2A5A4B8 VA: 0x2A5A4B8
	private void ResetEnergyBars() { }

	// RVA: 0x2A5A574 Offset: 0x2A5A574 VA: 0x2A5A574
	private void HandlePlayerEnergyDisplay(Player player, bool showGuide) { }

	// RVA: 0x2A5ADF4 Offset: 0x2A5ADF4 VA: 0x2A5ADF4
	private void HandleObserverDisplay(GDKBIHNOKBH observer) { }

	// RVA: 0x2A5A320 Offset: 0x2A5A320 VA: 0x2A5A320
	private void UpdateMaskContainer() { }

	// RVA: 0x2A59940 Offset: 0x2A59940 VA: 0x2A59940
	private void OnClickMask() { }

	// RVA: 0x2A5B0A8 Offset: 0x2A5B0A8 VA: 0x2A5B0A8
	private void OnShowEneygyTips(uint type) { }

	// RVA: 0x2A599E0 Offset: 0x2A599E0 VA: 0x2A599E0
	private void CancelEneygyTipsDelay() { }

	// RVA: 0x2A5AFF0 Offset: 0x2A5AFF0 VA: 0x2A5AFF0
	private VisualInstanceHolder EnsureUIFXHolder() { }

	// RVA: 0x2A59AAC Offset: 0x2A59AAC VA: 0x2A59AAC
	private void TryReleaseUIFXHolder() { }

	// RVA: 0x2A5B2DC Offset: 0x2A5B2DC VA: 0x2A5B2DC
	public void PlayUseGhostUIFX() { }

	// RVA: 0x2A5B4BC Offset: 0x2A5B4BC VA: 0x2A5B4BC
	private void OnGhostUIFXEnd() { }

	// RVA: 0x2A59B78 Offset: 0x2A59B78 VA: 0x2A59B78
	private void ClearUseGhostUIFX() { }

	// RVA: 0x2A5B75C Offset: 0x2A5B75C VA: 0x2A5B75C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A5B838 Offset: 0x2A5B838 VA: 0x2A5B838
	private void <UpdateMaskContainer>b__22_0() { }

	// RVA: 0x2A5B83C Offset: 0x2A5B83C VA: 0x2A5B83C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A5B844 Offset: 0x2A5B844 VA: 0x2A5B844
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x2A5B84C Offset: 0x2A5B84C VA: 0x2A5B84C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2A5B854 Offset: 0x2A5B854 VA: 0x2A5B854
	public void <>iFixBaseProxy_OnDestroy() { }
}
