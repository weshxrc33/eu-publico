// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSpeedupAreaController : UIHudButtonBaseController, INotifyHudConfigChanged // TypeDefIndex: 22068
{

	// Fields
	private const string ICON_SPEEDUP = "UI_icon_speedup";
	private string ICON_SPEEUPCHOOSE; // 0xB8
	private const string ICON_SKYDASHING = "UI_icon_AutoSliding";
	private const string ICON_SKYDASHINGCHOOSE = "UI_icon_AutoSliding_choose";
	private const string ICON_Skateboarding = "UI_icon_AutoSliding";
	private const string ICON_FLIGHT_SKYDASHING = "UI_icon_Mounts_Accelerate";
	private const string ICON_FLIGHT_SKYDASHINGCHOOSE = "UI_icon_Mounts_Accelerate_Choose";
	private const string ICON_JSGP_GHOST = "FF_ingame_hud_JS_GP_icon_Run";
	private const string FOLLOW_EMOTE_STAND_TIPS = "TXT_OB11_JRW_EMOTE_WAITINGLAND_TIP01";
	private string m_IconUse; // 0xC0
	private UIHudSpeedupAreaView m_View; // 0xC8
	private bool m_IsHighlight; // 0xD0
	private bool m_bIsPullingBolt; // 0xD1
	private bool m_ShowingInAirBtnSprite; // 0xD2
	private uint m_ClickSkyDashingBtnCount; // 0xD4
	private UIEventTrigger m_Trigger; // 0xD8
	private BoxCollider m_Collider; // 0xE0
	private float m_CdTime; // 0xE8
	private float m_LeftTime; // 0xEC
	private bool m_UseNewRunning; // 0xF0
	private bool m_HideSpeedupByHudConfig; // 0xF1
	private bool m_SpeedupButtonRequestedActive; // 0xF2
	private float m_CurrentAlpha; // 0xF4
	public const uint VISIBILITY_STATE_CARRY = 268435456;
	private const int FOLLOW_EMOTE_PASSENGER_TICK_INTERVAL = 2;
	private HMGPJFPFGNN m_PassengerTargetPlayerID; // 0xF8
	private bool m_IsFollowHide; // 0x110

	// Methods

	// RVA: 0x38FE51C Offset: 0x38FE51C VA: 0x38FE51C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38FE5C8 Offset: 0x38FE5C8 VA: 0x38FE5C8
	public GameObject GetCollider() { }

	// RVA: 0x38FE640 Offset: 0x38FE640 VA: 0x38FE640
	public void SetAlpha(float alpha) { }

	// RVA: 0x38FE6AC Offset: 0x38FE6AC VA: 0x38FE6AC Slot: 60
	public void NotifyHudConfigChanged(HudConfigItem config) { }

	// RVA: 0x38FEE30 Offset: 0x38FEE30 VA: 0x38FEE30
	private void SetSpeedupButtonActive(bool active) { }

	// RVA: 0x38FE76C Offset: 0x38FE76C VA: 0x38FE76C
	private void RefreshSpeedupButtonActive() { }

	// RVA: 0x38FEE9C Offset: 0x38FEE9C VA: 0x38FEE9C
	private bool IsSpeedupHiddenByNewRunning() { }

	// RVA: 0x38FEF84 Offset: 0x38FEF84 VA: 0x38FEF84
	public void UpdateAreaState() { }

	// RVA: 0x38FF0F8 Offset: 0x38FF0F8 VA: 0x38FF0F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39001AC Offset: 0x39001AC VA: 0x39001AC
	private void OpenFollowEmoteCancelHud() { }

	// RVA: 0x3900294 Offset: 0x3900294 VA: 0x3900294
	private void CloseFollowEmoteCancelHud() { }

	// RVA: 0x3900350 Offset: 0x3900350 VA: 0x3900350
	private bool IsFollowEmoteMode() { }

	// RVA: 0x39003F8 Offset: 0x39003F8 VA: 0x39003F8
	private bool CanShowFollowEmoteButtons(Player player) { }

	// RVA: 0x39004E8 Offset: 0x39004E8 VA: 0x39004E8
	private bool CanShowFollowEmoteContainerInCurrentMode() { }

	// RVA: 0x39005C8 Offset: 0x39005C8 VA: 0x39005C8
	private bool CanShowFollowEmoteContainer() { }

	// RVA: 0x39006FC Offset: 0x39006FC VA: 0x39006FC
	private bool IsInFollowEmoteState(Player player) { }

	// RVA: 0x39007E8 Offset: 0x39007E8 VA: 0x39007E8
	private bool IsFollowEmoteButtonBlocked(Player player, bool allowDancePoolCancel = false) { }

	// RVA: 0x38FEB94 Offset: 0x38FEB94 VA: 0x38FEB94
	private bool RefreshFollowEmoteButtonsVisibility(Player localPlayer) { }

	// RVA: 0x38FFE78 Offset: 0x38FFE78 VA: 0x38FFE78
	private void InitFollowEmoteButtons() { }

	// RVA: 0x3900B58 Offset: 0x3900B58 VA: 0x3900B58
	private void OnFollowMessageResponse() { }

	// RVA: 0x3900BC4 Offset: 0x3900BC4 VA: 0x3900BC4
	private void UpdateFollowPassengerHudVisibility() { }

	// RVA: 0x3900D54 Offset: 0x3900D54 VA: 0x3900D54
	private void TickFollowEmotePassengerCandidate() { }

	// RVA: 0x39008E4 Offset: 0x39008E4 VA: 0x39008E4
	private void SetFollowEmotePassengerTarget(HMGPJFPFGNN pid) { }

	// RVA: 0x3901388 Offset: 0x3901388 VA: 0x3901388
	private bool CanFollowEmotePassengerTarget(Player target) { }

	// RVA: 0x3901474 Offset: 0x3901474 VA: 0x3901474
	private bool IsFollowEmotePassengerTargetBlocked(Player target) { }

	// RVA: 0x39015E8 Offset: 0x39015E8 VA: 0x39015E8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38FFD40 Offset: 0x38FFD40 VA: 0x38FFD40
	private void InitIsNewUI() { }

	// RVA: 0x3901C78 Offset: 0x3901C78 VA: 0x3901C78
	private void OnLobbySocialHudStateChanged(bool visible) { }

	// RVA: 0x3901CEC Offset: 0x3901CEC VA: 0x3901CEC
	private void OnUseNewRunningChange() { }

	// RVA: 0x3901D98 Offset: 0x3901D98 VA: 0x3901D98
	private void OnChargeStateChange(bool data) { }

	// RVA: 0x3901F38 Offset: 0x3901F38 VA: 0x3901F38
	private void OnChangeCancelVisible(UiGrenadeCrosshairFireContext ctx) { }

	// RVA: 0x3901FD4 Offset: 0x3901FD4 VA: 0x3901FD4
	private void OnGB_GPKickBallBtnPressed(bool pressed) { }

	// RVA: 0x3902048 Offset: 0x3902048 VA: 0x3902048
	private void OnCarryStateChanged() { }

	// RVA: 0x3902198 Offset: 0x3902198 VA: 0x3902198
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x3902398 Offset: 0x3902398 VA: 0x3902398
	private void OnPullBoldUnderSightingChanged(bool flag) { }

	// RVA: 0x3902474 Offset: 0x3902474 VA: 0x3902474
	private void Update() { }

	// RVA: 0x3902A64 Offset: 0x3902A64 VA: 0x3902A64 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3902724 Offset: 0x3902724 VA: 0x3902724
	private void SetHightlight(bool highlight, Player localPlayer) { }

	// RVA: 0x3902FFC Offset: 0x3902FFC VA: 0x3902FFC
	private void OnTutorialRunFaster(int value) { }

	// RVA: 0x39032D8 Offset: 0x39032D8 VA: 0x39032D8
	private void OnTutorialSliding() { }

	// RVA: 0x39033C4 Offset: 0x39033C4 VA: 0x39033C4
	private void HideSlidingTutorial() { }

	// RVA: 0x3903464 Offset: 0x3903464 VA: 0x3903464
	private void OnLocalPlayerStateChange(GEvent data) { }

	// RVA: 0x39036B8 Offset: 0x39036B8 VA: 0x39036B8
	private void OnLocalPlayerJSGhostChanged(int ghostKind) { }

	// RVA: 0x39039E8 Offset: 0x39039E8 VA: 0x39039E8
	private bool TryApplyDeadJSGhostSpeedupStyle(Player player) { }

	// RVA: 0x3903848 Offset: 0x3903848 VA: 0x3903848
	private void ApplyDeadJSGhostSpeedupStyle() { }

	// RVA: 0x3903AEC Offset: 0x3903AEC VA: 0x3903AEC
	private void OnLocalPlayerAdd() { }

	// RVA: 0x3903B50 Offset: 0x3903B50 VA: 0x3903B50
	private void OnLocalSpectatorAdd() { }

	// RVA: 0x3903648 Offset: 0x3903648 VA: 0x3903648
	private bool IsInAir(Player.FMMPPDGAMIJ state) { }

	// RVA: 0x3903BE0 Offset: 0x3903BE0 VA: 0x3903BE0
	public void UpdateStateByLateCreated() { }

	// RVA: 0x38FE814 Offset: 0x38FE814 VA: 0x38FE814
	private void UpdateState(Player localPlayer) { }

	// RVA: 0x3904130 Offset: 0x3904130 VA: 0x3904130
	private bool UpdateShowing(Player.FMMPPDGAMIJ state) { }

	[IDTag(1)]
	// RVA: 0x3903C44 Offset: 0x3903C44 VA: 0x3903C44
	private void UpdateIconSprite(Player.FMMPPDGAMIJ state, bool inAir, bool haveFlight, Player player) { }

	[IDTag(0)]
	// RVA: 0x3902AEC Offset: 0x3902AEC VA: 0x3902AEC
	private void UpdateIconSprite(string sprite, bool useHighlightColor = false) { }

	// RVA: 0x39042AC Offset: 0x39042AC VA: 0x39042AC
	private void OnLockUpdate(int newValue, int state) { }

	// RVA: 0x3902CCC Offset: 0x3902CCC VA: 0x3902CCC
	private bool UpdateLock(Player.FDPFGOFGNMI newValue, Player.FMMPPDGAMIJ state) { }

	// RVA: 0x3904044 Offset: 0x3904044 VA: 0x3904044
	private void ShowSkateboardDashTutorial() { }

	// RVA: 0x3904330 Offset: 0x3904330 VA: 0x3904330
	private void OnLocalPlayerSkateboardDashCd(float cd) { }

	// RVA: 0x3903EA8 Offset: 0x3903EA8 VA: 0x3903EA8
	private void ShowCdBar(float cd, float remain) { }

	// RVA: 0x39043AC Offset: 0x39043AC VA: 0x39043AC
	private void OnClick() { }

	// RVA: 0x390455C Offset: 0x390455C VA: 0x390455C
	private void OnFollowEmoteDriverBtnClick() { }

	// RVA: 0x390469C Offset: 0x390469C VA: 0x390469C
	private void OnFollowEmotePassengerBtnClick() { }

	// RVA: 0x3904430 Offset: 0x3904430 VA: 0x3904430
	private void UpdateClickSkyDashingBtnCount() { }

	// RVA: 0x3904A08 Offset: 0x3904A08 VA: 0x3904A08
	private void OnLocalPlayerTeamParachuteModeChange(int parachuteMode) { }

	// RVA: 0x3904B5C Offset: 0x3904B5C VA: 0x3904B5C
	private void OnCabinWaitingEnd() { }

	// RVA: 0x3904D14 Offset: 0x3904D14 VA: 0x3904D14 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x3904E0C Offset: 0x3904E0C VA: 0x3904E0C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3904EE8 Offset: 0x3904EE8 VA: 0x3904EE8
	public void .ctor() { }

	// RVA: 0x3904FC8 Offset: 0x3904FC8 VA: 0x3904FC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3904FD0 Offset: 0x3904FD0 VA: 0x3904FD0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3904FD8 Offset: 0x3904FD8 VA: 0x3904FD8
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x3904FE0 Offset: 0x3904FE0 VA: 0x3904FE0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
