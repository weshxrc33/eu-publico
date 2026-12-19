// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSafeZoneInfoV2Controller : UIBaseController, IScheduledNotification, IScheduledNotificationPrepare // TypeDefIndex: 21969
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_SeafoodLittleGirlGame = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public const uint VISIBILITY_STATE_HEXBRDeathOrReviveCountdown = 67108864;
	private UIInGameScene m_VisibilityScene; // 0xB0
	private UIHudSafeZoneInfoV2View m_View; // 0xB8
	private uint m_IconUIFXHolder; // 0xC0
	private uint m_BgUIFXHolder; // 0xC4
	private Nullable<uint> m_CountDownEndTime; // 0xC8
	private int m_LastCountDownSeconds; // 0xD0
	private string m_BroadcastKey; // 0xD8
	private const float OUT_ANIMATION_LEAD_TIME = 1.2;
	private Animation m_CurrentAnimation; // 0xE0
	private string m_InAnimationName; // 0xE8
	private string m_OutAnimationName; // 0xF0
	private bool m_IsPlaying; // 0xF8
	private bool m_HasPlayedOutAnimation; // 0xF9
	private bool m_HasPlayedSound; // 0xFA

	// Methods

	// RVA: 0x38A2C9C Offset: 0x38A2C9C VA: 0x38A2C9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38A2D50 Offset: 0x38A2D50 VA: 0x38A2D50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38A30F0 Offset: 0x38A30F0 VA: 0x38A30F0
	private void OnSafeZoneInfoVisibilityChanged(uint flag, bool visible) { }

	// RVA: 0x38A2FE8 Offset: 0x38A2FE8 VA: 0x38A2FE8
	private void RefreshSafeZoneInfoVisibility() { }

	// RVA: 0x38A3178 Offset: 0x38A3178 VA: 0x38A3178
	private void RefreshEightInLandState(uint playerID, uint iconType) { }

	// RVA: 0x38A32C4 Offset: 0x38A32C4 VA: 0x38A32C4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38A3724 Offset: 0x38A3724 VA: 0x38A3724 Slot: 58
	public void Prepare(object viewData) { }

	// RVA: 0x38A392C Offset: 0x38A392C VA: 0x38A392C
	public void SetViewData(UIHudSafeZoneInfoV2ViewData viewData) { }

	// RVA: 0x38A4100 Offset: 0x38A4100 VA: 0x38A4100
	private void Update() { }

	// RVA: 0x38A3494 Offset: 0x38A3494 VA: 0x38A3494
	private void UpdateAnimation() { }

	// RVA: 0x38A3374 Offset: 0x38A3374 VA: 0x38A3374
	private bool IsAnimationVisible() { }

	// RVA: 0x38A4168 Offset: 0x38A4168 VA: 0x38A4168
	private void StopAnimations() { }

	// RVA: 0x38A3B7C Offset: 0x38A3B7C VA: 0x38A3B7C
	private void UpdateCountDown() { }

	// RVA: 0x38A3EE8 Offset: 0x38A3EE8 VA: 0x38A3EE8
	private void PlayUIFX() { }

	// RVA: 0x38A3E00 Offset: 0x38A3E00 VA: 0x38A3E00
	private void ReleaseUIFX() { }

	// RVA: 0x38A42DC Offset: 0x38A42DC VA: 0x38A42DC Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x38A3618 Offset: 0x38A3618 VA: 0x38A3618
	private void PlaySoundOnce() { }

	// RVA: 0x38A44D4 Offset: 0x38A44D4 VA: 0x38A44D4 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x38A45FC Offset: 0x38A45FC VA: 0x38A45FC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38A470C Offset: 0x38A470C VA: 0x38A470C
	public void .ctor() { }

	// RVA: 0x38A47A4 Offset: 0x38A47A4 VA: 0x38A47A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38A47AC Offset: 0x38A47AC VA: 0x38A47AC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x38A47B4 Offset: 0x38A47B4 VA: 0x38A47B4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
