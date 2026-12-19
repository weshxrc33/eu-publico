// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseEnterFullScreenController : UIPopupWindowController // TypeDefIndex: 15708
{

	// Fields
	private const string FullScreenStayTimeKey = "FullScreenStayTime";
	private const string FullScreenCountDownTimeKey = "FullScreenCountDownTime";
	private const string RightIntroBannerDelayTimeKey = "RightIntroBannerDelayTime";
	private const string RightIntroBannerStayTimeKey = "RightIntroBannerStayTime";
	private const string DefaultKOLNameKey = "T_56_D_ADMINABUSE_COMMON_NAME";
	private const string DefaultBannerInfoKey = "T_56_D_ADMINABUSE_ENTRY_TEXT1";
	private const string AdminEnterMiddleKey = "T_56_D_ADMINABUSE_TIP45";
	private const string AdminEnterLowerKey = "T_56_D_ADMINABUSE_BANNER2";
	private const string MidMainInAnimationName = "UIFX_UIHudAdminAbuseStateInfoAdminEnterFullScreenState_In";
	private const string MidMainOutAnimationName = "UIFX_UIHudAdminAbuseStateInfoAdminEnterFullScreenState_Out";
	private const string RightIntroInAnimationName = "UIFX_UIHudAdminAbuseEnterFullScreen_RightIntroBannerNode_In";
	private const string RightIntroOutAnimationName = "UIFX_UIHudAdminAbuseEnterFullScreen_RightIntroBannerNode_out";
	private UIHudAdminAbuseEnterFullScreenView m_View; // 0xF0
	private MEJLPCOJBHA m_PortraitBinding; // 0xF8
	private Animation m_RightIntroAnimation; // 0x100
	private uint m_DelayCallID; // 0x108
	private uint m_MidMainInDelay; // 0x10C
	private uint m_RightIntroShowDelay; // 0x110
	private uint m_RightIntroStayDelay; // 0x114
	private uint m_RightIntroAnimationDelay; // 0x118
	private uint m_CountDownDelay; // 0x11C
	private GameObject[] m_CountDownNodes; // 0x120
	private int m_CountDownSeconds; // 0x128
	private float m_ResumeAtTime; // 0x12C
	private bool m_WaitForResume; // 0x130
	private bool m_MidMainFinished; // 0x131
	private bool m_RightIntroFinished; // 0x132
	private bool m_CountDownFinished; // 0x133
	private bool m_ShowCountDown; // 0x134
	private Action m_FinishedAction; // 0x138
	private bool m_MusicVolumeReduced; // 0x140

	// Methods

	// RVA: 0x1A69AB4 Offset: 0x1A69AB4 VA: 0x1A69AB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A69B60 Offset: 0x1A69B60 VA: 0x1A69B60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A6A280 Offset: 0x1A6A280 VA: 0x1A6A280 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A6A568 Offset: 0x1A6A568 VA: 0x1A6A568 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1A6A5C0 Offset: 0x1A6A5C0 VA: 0x1A6A5C0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x1A6A614 Offset: 0x1A6A614 VA: 0x1A6A614
	public void SetViewData(Action finishedAction, UiHudAdminabuseEnterFullScreenContext data) { }

	// RVA: 0x1A69DE0 Offset: 0x1A69DE0 VA: 0x1A69DE0
	private void InitMidMainNode() { }

	// RVA: 0x1A6AE8C Offset: 0x1A6AE8C VA: 0x1A6AE8C
	private void PlayInAnimation(Action onFinished) { }

	// RVA: 0x1A6B188 Offset: 0x1A6B188 VA: 0x1A6B188
	private void OnInAnimationFinished() { }

	// RVA: 0x1A6B1E0 Offset: 0x1A6B1E0 VA: 0x1A6B1E0
	private void OnStayFinished() { }

	// RVA: 0x1A6B2AC Offset: 0x1A6B2AC VA: 0x1A6B2AC
	private void PlayOutAnimation(Action onFinished) { }

	// RVA: 0x1A6B3AC Offset: 0x1A6B3AC VA: 0x1A6B3AC
	private void OnOutAnimationFinished() { }

	// RVA: 0x1A69E80 Offset: 0x1A69E80 VA: 0x1A69E80
	private void InitRightIntroBannerNode() { }

	// RVA: 0x1A6AC70 Offset: 0x1A6AC70 VA: 0x1A6AC70
	private void RefreshRightIntroBanner(AFDNBPBJHOH manager) { }

	// RVA: 0x1A6B514 Offset: 0x1A6B514 VA: 0x1A6B514
	private void ShowRightIntroBanner() { }

	// RVA: 0x1A6B750 Offset: 0x1A6B750 VA: 0x1A6B750
	private void PlayRightIntroInAnimation(Action onFinished) { }

	// RVA: 0x1A6B848 Offset: 0x1A6B848 VA: 0x1A6B848
	private void OnRightIntroInFinished() { }

	// RVA: 0x1A6B8A0 Offset: 0x1A6B8A0 VA: 0x1A6B8A0
	private void OnRightIntroStayFinished() { }

	// RVA: 0x1A6B96C Offset: 0x1A6B96C VA: 0x1A6B96C
	private void PlayRightIntroOutAnimation(Action onFinished) { }

	// RVA: 0x1A6BA64 Offset: 0x1A6BA64 VA: 0x1A6BA64
	private void OnRightIntroOutFinished() { }

	// RVA: 0x1A6A0E0 Offset: 0x1A6A0E0 VA: 0x1A6A0E0
	private void InitCountDownNode() { }

	// RVA: 0x1A6B4A4 Offset: 0x1A6B4A4 VA: 0x1A6B4A4
	private void StartCountDown() { }

	// RVA: 0x1A6AB6C Offset: 0x1A6AB6C VA: 0x1A6AB6C
	private void SetCountDownNumber(int seconds) { }

	// RVA: 0x1A6BD64 Offset: 0x1A6BD64 VA: 0x1A6BD64
	private void OnCountDownTick() { }

	// RVA: 0x1A6BF70 Offset: 0x1A6BF70 VA: 0x1A6BF70
	private void OnEntryResumed() { }

	// RVA: 0x1A6BC04 Offset: 0x1A6BC04 VA: 0x1A6BC04
	private void OnCountDownFinished() { }

	// RVA: 0x1A69FBC Offset: 0x1A69FBC VA: 0x1A69FBC
	private void InitBlackBG() { }

	// RVA: 0x1A6B0A8 Offset: 0x1A6B0A8 VA: 0x1A6B0A8
	private static float PlayNodeAnimation(Animation animation, string animationName) { }

	// RVA: 0x1A6A3D0 Offset: 0x1A6A3D0 VA: 0x1A6A3D0
	private static void CancelEngineDelayCall(ref uint delayCallID) { }

	// RVA: 0x1A6A47C Offset: 0x1A6A47C VA: 0x1A6A47C
	private void RestoreMusicVolume() { }

	// RVA: 0x1A6BB78 Offset: 0x1A6BB78 VA: 0x1A6BB78
	private void TryFinishEnterFullScreen() { }

	// RVA: 0x1A6BFF8 Offset: 0x1A6BFF8 VA: 0x1A6BFF8
	public void .ctor() { }

	// RVA: 0x1A6C000 Offset: 0x1A6C000 VA: 0x1A6C000
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A6C008 Offset: 0x1A6C008 VA: 0x1A6C008
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1A6C010 Offset: 0x1A6C010 VA: 0x1A6C010
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1A6C018 Offset: 0x1A6C018 VA: 0x1A6C018
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
