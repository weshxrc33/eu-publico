// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMovingJoystickController : UIBaseController // TypeDefIndex: 21700
{

	// Fields
	private UIHudMovingJoystickView m_View; // 0xB0
	private Vector3 m_DefaultPos; // 0xB8
	private float m_BGRangeRadius; // 0xC4
	private UICamera m_UICamera; // 0xC8
	private Camera m_Camera; // 0xD0
	private float dist; // 0xD8
	private bool m_NeedFastRun; // 0xDC
	private bool m_IsTouchUp; // 0xDD
	private Vector3 m_Position; // 0xE0
	private Vector3 m_Rotation; // 0xEC
	private float m_MaxJoyLength; // 0xF8
	private float multiscale; // 0xFC
	private bool m_IsInSpeedUp; // 0x100
	private bool m_HasTriggeredJoystickTouchEvent; // 0x101
	private bool m_IsFixedMode; // 0x102
	private Vector3 m_FixedJoystickCenterScreenPos; // 0x104
	private bool m_FixedJoystickCenterInitialized; // 0x110
	private UIWidget m_JoystickBGWidget; // 0x118
	private const string SocialLobbyGuideGlowPrefsKey = "UIHudMovingJoystick_SocialLobbyGuideGlow_";
	private ulong m_SocialLobbyGuideGlowPrefsUserID; // 0x120
	private string m_SocialLobbyGuideGlowPrefsCachedKey; // 0x128
	private VisualInstanceHolder m_SocialLobbyGuideGlowHolder; // 0x130
	private VisualInstanceHolder m_NipCatapultFlyingGlowHolder; // 0x138
	private bool m_HasNinthTokenVFXFlyFinished; // 0x140
	private string commonstr; // 0x148
	private string upstr; // 0x150
	private string skyDashCommonStr; // 0x158
	private string skyDashStr; // 0x160
	private string horseDashStr; // 0x168
	private string jsGhostDashStr; // 0x170
	private bool m_UseNewRunning; // 0x178
	public const float SCREEN_2TO1_OR_4TO3_RADIO = 1.4;
	private bool m_IsFollowHide; // 0x179
	private UIHudSlideMoveTutorialController m_SlideMoveTutCtrl; // 0x180
	private uint m_DelayHideSlideMoveTicket; // 0x188

	// Methods

	// RVA: 0x371ACC0 Offset: 0x371ACC0 VA: 0x371ACC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x371AD6C Offset: 0x371AD6C VA: 0x371AD6C Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x371ADCC Offset: 0x371ADCC VA: 0x371ADCC
	public static bool DontDestroy() { }

	// RVA: 0x371AE18 Offset: 0x371AE18 VA: 0x371AE18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x371B054 Offset: 0x371B054 VA: 0x371B054 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x371BB24 Offset: 0x371BB24 VA: 0x371BB24 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x371C540 Offset: 0x371C540 VA: 0x371C540 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x371C690 Offset: 0x371C690 VA: 0x371C690 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x371D12C Offset: 0x371D12C VA: 0x371D12C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x371CD84 Offset: 0x371CD84 VA: 0x371CD84
	private void SetLobbyMovingJoystickInputEnable(bool enable) { }

	// RVA: 0x371D3D0 Offset: 0x371D3D0 VA: 0x371D3D0
	private string GetSocialLobbyGuideGlowPrefsKey() { }

	// RVA: 0x371C2C8 Offset: 0x371C2C8 VA: 0x371C2C8
	private void TryShowSocialLobbyGuideGlow() { }

	// RVA: 0x371D4E4 Offset: 0x371D4E4 VA: 0x371D4E4
	private void OnNinthTokenVFXFlyFinished() { }

	// RVA: 0x371D5B0 Offset: 0x371D5B0 VA: 0x371D5B0
	private void OnSocialLobbyJoystickTouched() { }

	// RVA: 0x371C244 Offset: 0x371C244 VA: 0x371C244
	private void ReleaseSocialLobbyGuideGlow() { }

	// RVA: 0x371D73C Offset: 0x371D73C VA: 0x371D73C
	private void OnNipCatapultFlyingStateChanged(bool flying) { }

	// RVA: 0x371BFCC Offset: 0x371BFCC VA: 0x371BFCC
	private void RefreshNipCatapultFlyingGlow() { }

	// RVA: 0x371C60C Offset: 0x371C60C VA: 0x371C60C
	private void ReleaseNipCatapultFlyingGlow() { }

	// RVA: 0x371B898 Offset: 0x371B898 VA: 0x371B898
	private void OnFollowEmoteStateChanged() { }

	// RVA: 0x371D830 Offset: 0x371D830 VA: 0x371D830
	private void OnAddPlayer(GEvent data) { }

	// RVA: 0x371D938 Offset: 0x371D938 VA: 0x371D938
	private void OnUseNewRunningChange() { }

	// RVA: 0x371DBCC Offset: 0x371DBCC VA: 0x371DBCC
	private void OnTutorialGuideShow(int value) { }

	// RVA: 0x371DDB4 Offset: 0x371DDB4 VA: 0x371DDB4
	private void OnShowGetOffSlideGuide() { }

	// RVA: 0x371DEA0 Offset: 0x371DEA0 VA: 0x371DEA0
	private void OnCloseGetOffSlideGuide() { }

	// RVA: 0x371DF40 Offset: 0x371DF40 VA: 0x371DF40
	public void ResetDefaultPos(Vector3 v) { }

	// RVA: 0x371DFD8 Offset: 0x371DFD8 VA: 0x371DFD8
	public void RefreshMovingJoystickModeForLobbySocialArea() { }

	// RVA: 0x371BA28 Offset: 0x371BA28 VA: 0x371BA28
	private void RefreshMovingJoystickMode(bool forceRefresh = false, bool useCurrentHudPos = false) { }

	// RVA: 0x371CEFC Offset: 0x371CEFC VA: 0x371CEFC
	private void ClearFixedJoystickInputData() { }

	// RVA: 0x371E038 Offset: 0x371E038 VA: 0x371E038
	private void RefreshFixedJoystickInputData(bool useCurrentHudPos = false) { }

	// RVA: 0x371E640 Offset: 0x371E640 VA: 0x371E640
	private void SyncFixedJoystickDirection(UserControlAxisData axisData) { }

	// RVA: 0x371E77C Offset: 0x371E77C VA: 0x371E77C
	private Vector3 GetJoystickOriginScreenPos(UserControlAxisData axisData) { }

	// RVA: 0x371E820 Offset: 0x371E820 VA: 0x371E820 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x371EBC0 Offset: 0x371EBC0 VA: 0x371EBC0
	private void SetCurControlModeHudConfig(bool isVehicle) { }

	[IDTag(1)]
	// RVA: 0x371ED3C Offset: 0x371ED3C VA: 0x371ED3C
	private void RefreshVisibleWithControlMode() { }

	[IDTag(0)]
	// RVA: 0x371E8B8 Offset: 0x371E8B8 VA: 0x371E8B8
	private void RefreshVisibleWithControlMode(UInt128 active_group) { }

	// RVA: 0x371EE2C Offset: 0x371EE2C VA: 0x371EE2C
	private bool CheckInSpeedUpCoillder(UserControlAxisData axisData) { }

	// RVA: 0x371F1B0 Offset: 0x371F1B0 VA: 0x371F1B0
	private float GetCanEnterSpeedUpScreenLength() { }

	// RVA: 0x371F4A8 Offset: 0x371F4A8 VA: 0x371F4A8
	private float GetCanShowSpeedUpScreenLength() { }

	// RVA: 0x371F6B8 Offset: 0x371F6B8 VA: 0x371F6B8
	private bool CheckPosCanEnterSpeedUp(Vector3 delta) { }

	// RVA: 0x371F95C Offset: 0x371F95C VA: 0x371F95C
	private bool CheckPosCanShowSpeedUp(Vector3 delta) { }

	// RVA: 0x371FA28 Offset: 0x371FA28 VA: 0x371FA28
	private bool CheckPosCanShowSpeedUpCenter(Vector3 delta) { }

	// RVA: 0x371FCBC Offset: 0x371FCBC VA: 0x371FCBC
	private bool CheckPosCanShowSpeedUpSide(Vector3 delta) { }

	// RVA: 0x371FF8C Offset: 0x371FF8C VA: 0x371FF8C
	private Vector3 CalLastPos() { }

	// RVA: 0x3720058 Offset: 0x3720058 VA: 0x3720058
	private bool CheckState() { }

	// RVA: 0x372041C Offset: 0x372041C VA: 0x372041C
	private void Update() { }

	// RVA: 0x3721D78 Offset: 0x3721D78 VA: 0x3721D78
	private void UpdateForRommSpectator(GDKBIHNOKBH ob) { }

	// RVA: 0x372250C Offset: 0x372250C VA: 0x372250C
	private void SetRunningTagView(string spriteName, bool useHighlightColor = false) { }

	// RVA: 0x371CC2C Offset: 0x371CC2C VA: 0x371CC2C
	private void StopLocalPlayerFastRunOnDestroyForSocialLobby() { }

	// RVA: 0x371D2C0 Offset: 0x371D2C0 VA: 0x371D2C0
	private void ClearDashByMovingJoyStickState(Player localPlayer) { }

	// RVA: 0x37226E4 Offset: 0x37226E4 VA: 0x37226E4
	private void RequestJoyFastRun(bool flag) { }

	// RVA: 0x3722444 Offset: 0x3722444 VA: 0x3722444
	private void ActiveJoyStick(bool v) { }

	// RVA: 0x3722AF4 Offset: 0x3722AF4 VA: 0x3722AF4
	private void OnLocalPlayerTeamParachuteModeChange(int parachuteMode) { }

	// RVA: 0x3722C48 Offset: 0x3722C48 VA: 0x3722C48
	private void OnShowSlideMoveTut(bool isShow) { }

	// RVA: 0x3722F38 Offset: 0x3722F38 VA: 0x3722F38
	private void OnCabinWaitingEnd() { }

	// RVA: 0x37230F0 Offset: 0x37230F0 VA: 0x37230F0
	private void OnVerticalCameraModeChanged(bool isVertical) { }

	// RVA: 0x3723244 Offset: 0x3723244 VA: 0x3723244
	public void SetMainPhotoSpriteVisible(bool isVisible) { }

	// RVA: 0x372333C Offset: 0x372333C VA: 0x372333C
	public UIWidget GetJoystickGuideWidget() { }

	// RVA: 0x3723418 Offset: 0x3723418 VA: 0x3723418
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3723604 Offset: 0x3723604 VA: 0x3723604
	private void <OnShowSlideMoveTut>b__87_0() { }

	// RVA: 0x372364C Offset: 0x372364C VA: 0x372364C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3723654 Offset: 0x3723654 VA: 0x3723654
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x372365C Offset: 0x372365C VA: 0x372365C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3723664 Offset: 0x3723664 VA: 0x3723664
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x372366C Offset: 0x372366C VA: 0x372366C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3723674 Offset: 0x3723674 VA: 0x3723674
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x372367C Offset: 0x372367C VA: 0x372367C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3723684 Offset: 0x3723684 VA: 0x3723684
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}
