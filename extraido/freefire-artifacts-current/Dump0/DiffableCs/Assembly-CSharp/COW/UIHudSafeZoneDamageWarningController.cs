// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSafeZoneDamageWarningController : UIBaseController, IScheduledNotification // TypeDefIndex: 21966
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_SeafoodLittleGirlGame = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public const uint VISIBILITY_STATE_HEXBRDeathOrReviveCountdown = 67108864;
	private UIInGameScene m_VisibilityScene; // 0xB0
	private UIHudSafeZoneDamageWarningView m_View; // 0xB8
	private const string IN_ANIMATION = "UIFX_UIHudSafeZoneDamageWarning_In";
	private const string OUT_ANIMATION = "UIFX_UIHudSafeZoneDamageWarning_Out";
	private const float OUT_ANIMATION_LEAD_TIME = 1.2;
	private bool m_IsPlaying; // 0xC0
	private bool m_HasPlayedOutAnimation; // 0xC1

	// Methods

	// RVA: 0x38A1C7C Offset: 0x38A1C7C VA: 0x38A1C7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38A1D30 Offset: 0x38A1D30 VA: 0x38A1D30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38A20F0 Offset: 0x38A20F0 VA: 0x38A20F0
	private void OnSafeZoneInfoVisibilityChanged(uint flag, bool visible) { }

	// RVA: 0x38A1FE8 Offset: 0x38A1FE8 VA: 0x38A1FE8
	private void RefreshSafeZoneInfoVisibility() { }

	// RVA: 0x38A2178 Offset: 0x38A2178 VA: 0x38A2178
	private void RefreshEightInLandState(uint playerID, uint iconType) { }

	// RVA: 0x38A22C4 Offset: 0x38A22C4 VA: 0x38A22C4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38A2698 Offset: 0x38A2698 VA: 0x38A2698 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x38A26FC Offset: 0x38A26FC VA: 0x38A26FC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38A2854 Offset: 0x38A2854 VA: 0x38A2854 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38A2950 Offset: 0x38A2950 VA: 0x38A2950
	public void SetViewData() { }

	// RVA: 0x38A2A1C Offset: 0x38A2A1C VA: 0x38A2A1C Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x38A2B08 Offset: 0x38A2B08 VA: 0x38A2B08 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x38A2B84 Offset: 0x38A2B84 VA: 0x38A2B84
	private void Update() { }

	// RVA: 0x38A24D4 Offset: 0x38A24D4 VA: 0x38A24D4
	private void UpdateAnimation() { }

	// RVA: 0x38A239C Offset: 0x38A239C VA: 0x38A239C
	private bool IsAnimationVisible() { }

	// RVA: 0x38A2768 Offset: 0x38A2768 VA: 0x38A2768
	private void StopAnimations() { }

	// RVA: 0x38A2BE4 Offset: 0x38A2BE4 VA: 0x38A2BE4
	public void .ctor() { }

	// RVA: 0x38A2C6C Offset: 0x38A2C6C VA: 0x38A2C6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38A2C74 Offset: 0x38A2C74 VA: 0x38A2C74
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x38A2C7C Offset: 0x38A2C7C VA: 0x38A2C7C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38A2C84 Offset: 0x38A2C84 VA: 0x38A2C84
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x38A2C8C Offset: 0x38A2C8C VA: 0x38A2C8C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
