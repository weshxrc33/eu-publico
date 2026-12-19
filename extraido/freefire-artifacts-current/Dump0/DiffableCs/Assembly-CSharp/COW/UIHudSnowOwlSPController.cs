// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSnowOwlSPController : UIBaseController, INotifyHudConfigChanged // TypeDefIndex: 22051
{

	// Fields
	private UIHudSnowOwlSPView m_View; // 0xB0
	private Player m_Player; // 0xB8
	private float m_DisplayedStamina; // 0xC0
	private float m_StaminaFrom; // 0xC4
	private float m_StaminaTo; // 0xC8
	private float m_StaminaMax; // 0xCC
	private float m_StaminaLerp; // 0xD0
	private bool m_HasDisplayedStamina; // 0xD4
	private bool m_IsStaminaIncreasing; // 0xD5
	private float m_StaminaIncreaseExpireTime; // 0xD8
	private bool m_HasStaminaFullState; // 0xDC
	private bool m_StaminaWasFull; // 0xDD
	private NotificationData m_StaminaFullNotification; // 0xE0
	private EntityVisualEffectManager m_VisualEffectManager; // 0xE8
	private uint m_LowEnergyVfxUniqueID; // 0xF0
	private uint m_FrontRedVfxUniqueID; // 0xF4
	private uint m_FrontBlueVfxUniqueID; // 0xF8
	private uint m_FullVfxUniqueID; // 0xFC

	// Methods

	// RVA: 0x38ECBF8 Offset: 0x38ECBF8 VA: 0x38ECBF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x38ECCAC Offset: 0x38ECCAC VA: 0x38ECCAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38ED1CC Offset: 0x38ED1CC VA: 0x38ED1CC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38ED4D4 Offset: 0x38ED4D4 VA: 0x38ED4D4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38ED908 Offset: 0x38ED908 VA: 0x38ED908 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x38ECE94 Offset: 0x38ECE94 VA: 0x38ECE94
	private void BindLocalPlayer() { }

	// RVA: 0x38EDBDC Offset: 0x38EDBDC VA: 0x38EDBDC
	private void Update() { }

	// RVA: 0x38ED998 Offset: 0x38ED998 VA: 0x38ED998
	private void RefreshState(Player.DPOJFHJMAPD state) { }

	// RVA: 0x38ED61C Offset: 0x38ED61C VA: 0x38ED61C
	private bool RefreshStaminaIncreasingState() { }

	// RVA: 0x38EDFFC Offset: 0x38EDFFC VA: 0x38EDFFC
	private void RefreshStaminaFullNotification(Player.DPOJFHJMAPD state) { }

	// RVA: 0x38ED398 Offset: 0x38ED398 VA: 0x38ED398
	private void CancelStaminaFullNotification() { }

	// RVA: 0x38ED6DC Offset: 0x38ED6DC VA: 0x38ED6DC
	private void ApplyFillAmount() { }

	// RVA: 0x38EE94C Offset: 0x38EE94C VA: 0x38EE94C
	private void RefreshFrontVfxPosition(float progress) { }

	// RVA: 0x38EE654 Offset: 0x38EE654 VA: 0x38EE654
	private void RefreshStaminaVfx(bool showLowEnergy, bool staminaIncreasing) { }

	// RVA: 0x38ED41C Offset: 0x38ED41C VA: 0x38ED41C
	private void ReleaseStaminaVfx() { }

	// RVA: 0x38EEB0C Offset: 0x38EEB0C VA: 0x38EEB0C Slot: 56
	public void NotifyHudConfigChanged(HudConfigItem config) { }

	// RVA: 0x38EEC30 Offset: 0x38EEC30 VA: 0x38EEC30
	public void SetViewData() { }

	// RVA: 0x38EEC90 Offset: 0x38EEC90 VA: 0x38EEC90
	public void .ctor() { }

	// RVA: 0x38EED28 Offset: 0x38EED28 VA: 0x38EED28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38EED30 Offset: 0x38EED30 VA: 0x38EED30
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x38EED38 Offset: 0x38EED38 VA: 0x38EED38
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x38EED40 Offset: 0x38EED40 VA: 0x38EED40
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}
