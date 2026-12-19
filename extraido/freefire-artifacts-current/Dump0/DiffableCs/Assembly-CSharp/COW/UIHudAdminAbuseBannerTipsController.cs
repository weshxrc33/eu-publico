// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseBannerTipsController : UIBaseController, IScheduledNotification // TypeDefIndex: 15707
{

	// Fields
	public const float PlaybackDuration = 5;
	private const string FadeInAnimationName = "UIFX_UIHudAdminAbuseStateInfoAdminEnterInfoState_In";
	private const string FadeOutAnimationName = "UIFX_UIHudAdminAbuseStateInfoAdminEnterInfoState_Out";
	private UIHudAdminAbuseBannerTipsView m_View; // 0xB0
	private Animation m_Animation; // 0xB8
	private float m_FadeOutLength; // 0xC0
	private bool m_IsPlaying; // 0xC4
	private bool m_HasPlayedOutAnimation; // 0xC5
	private Action<Vector3> m_FinishedWithPositionAction; // 0xC8

	// Methods

	// RVA: 0x1A69060 Offset: 0x1A69060 VA: 0x1A69060
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A6910C Offset: 0x1A6910C VA: 0x1A6910C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A69510 Offset: 0x1A69510 VA: 0x1A69510 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A69590 Offset: 0x1A69590 VA: 0x1A69590 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x1A696D4 Offset: 0x1A696D4 VA: 0x1A696D4
	private void Update() { }

	// RVA: 0x1A697F0 Offset: 0x1A697F0 VA: 0x1A697F0 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x1A693DC Offset: 0x1A693DC VA: 0x1A693DC
	private void SetIcon(string iconName, bool showCustomBg) { }

	// RVA: 0x1A69350 Offset: 0x1A69350 VA: 0x1A69350
	private float GetAnimationClipLength(AnimationClip animationClip) { }

	// RVA: 0x1A698F0 Offset: 0x1A698F0 VA: 0x1A698F0
	private void InvokeFinishedAction() { }

	// RVA: 0x1A69A1C Offset: 0x1A69A1C VA: 0x1A69A1C
	public void .ctor() { }

	// RVA: 0x1A69AA4 Offset: 0x1A69AA4 VA: 0x1A69AA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A69AAC Offset: 0x1A69AAC VA: 0x1A69AAC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
