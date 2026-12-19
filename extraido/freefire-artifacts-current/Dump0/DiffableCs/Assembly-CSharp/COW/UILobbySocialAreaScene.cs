// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UILobbySocialAreaScene : UIFrontEndScene, IUIModelDataChangeObserver // TypeDefIndex: 27707
{

	// Fields
	private const uint VISIBILITY_STATE_IMMERSIVE_HIDE = 268435456;
	private const uint VISIBILITY_STATE_CAMERA_MODE_HIDE = 268435456;
	private const uint VISIBILITY_STATE_ROOM_HANGUP_HIDE = 33554432;
	private Transform m_HudRoot; // 0x310
	private Transform m_HudRootObserve; // 0x318
	private UIRootFrontEndPanelContainerController m_RootFrontEndPanelContainerCtrl; // 0x320
	private UIRootFinderContainerController m_RootFinderContainerCtrl; // 0x328
	private UIHudMovingJoystickController m_MoveJoyStickCtrl; // 0x330
	private UIHudFireController m_FireController; // 0x338
	private UIHudSpeedupAreaController m_RushingSpeedUI; // 0x340
	private UIHudCrouchController m_CrouchUI; // 0x348
	private UIHudJumpController m_JumpUI; // 0x350
	private UIHudLobbySocialAreaTargetPlayerController m_LobbySocialAreaTargetPlayerCtrl; // 0x358
	private UIHudLobbySocialAreaEventActionController m_LobbySocialAreaUseBtnCtrl; // 0x360
	private UIHudLobbySocialAreaEventActionController m_LobbySocialAreaSubUse1BtnCtrl; // 0x368
	private UIHudLobbySocialAreaEventActionController m_LobbySocialAreaSubUse2BtnCtrl; // 0x370
	private UIHudLobbySocialAreaEventActionController m_LobbySocialAreaSEBtnCtrl; // 0x378
	private UIHudPreparationTimerController m_PrepareCtrl; // 0x380
	private UIHudTweenTipsController m_TweenTipsController; // 0x388
	private uint m_TweenTipsHideDelayID; // 0x390
	private InGameMutiTipsManager m_MutiTipsManager; // 0x398
	private UILoginAge18Controller m_LobbyAge18LogoCtrl; // 0x3A0
	private UIHudLobbySocialAreaDancePanelController m_DancePanelCtrl; // 0x3A8
	private UIHudLobbySocialAreaDanceBannerController m_DanceBannerController; // 0x3B0
	private UIHudLobbySocialAreaDanceRewardController m_DanceRewardCtrl; // 0x3B8
	private UIHudLobbySocialAreaLobbyLWRewardController m_LobbyLWRewardCtrl; // 0x3C0
	private bool m_IsInDancePoolArea; // 0x3C8
	private UIHudLobbySocialAreaSoftCloseNoticeController m_SoftCloseNoticeCtrl; // 0x3D0
	private UIHudLobbySocialAreaSoftCloseTipsController m_SoftCloseTipsCtrl; // 0x3D8
	private UIHudLobbySocialAreaSoftCloseTimeController m_SoftCloseTimeCtrl; // 0x3E0
	private UIHudLobbySocialPrivilegeController m_SocialPrivilegeCtrl; // 0x3E8
	private UIHudLobbySocialPrivilegeCloseBtnController m_SocialPrivilegeCloseCtrl; // 0x3F0
	private UIHudLobbySocialPrivilegeRemainTimeController m_SocialPrivilegeRemainTimeCtrl; // 0x3F8
	protected UIHudTriggerGrenadeController m_TriggerGrenadeCtrl; // 0x400
	protected UIHudGrenadeAndCancleParentController m_GrenadeAndCancleParentController; // 0x408
	private UIHudLobbySocialAreaCarryHitController m_CarryHitCtrl; // 0x410
	private UIHudCrosshairsController m_CrossHairCtrl; // 0x418
	private UIHudEmotionEntryController m_EmotionEntryController; // 0x420
	private UIHudEmotionController m_EmotionCtrl; // 0x428
	private UIHudSuperEmoteController m_HudSuperEmoteCtrl; // 0x430
	private UIHudLobbySocialShowHideLobbyUIController m_ShowHideLobbyUICtrl; // 0x438
	private UIHudSpeakerMuteController m_SpeakerMuteCtrl; // 0x440
	private UIHudMicroPhoneMuteController m_MicroPhoneMuteCtrl; // 0x448
	private UILobbySocialVoiceInfoController m_VoiceMicCtrl; // 0x450
	private UILobbySocialVoiceInfoController m_VoiceSpeakerCtrl; // 0x458
	private bool m_ShowHideLobbyUIVisibleForNinth; // 0x460
	private UIHudCameraEntryController m_CameraEntryCtrl; // 0x468
	private UIHudCameraInGameController m_CameraInGameCtrl; // 0x470
	private UIHudLobbyLWScoreboardHudNameController m_ScoreboardCtrl; // 0x478
	private UIHudPickupListControllerV2 m_LobbyPicupListCtrl; // 0x480
	private Vector3 m_SEBtnDefaultPos; // 0x488
	private Vector3 m_SEBtnResetDeformPos; // 0x494
	private bool m_IsPrivilegeDeformResetVisible; // 0x4A0
	private bool m_IsBigHeadResetVisible; // 0x4A1
	private bool m_LocalPlayerAdded; // 0x4A2
	private bool m_PreloadLoaded; // 0x4A3
	private bool m_IsProcessedPreLoad; // 0x4A4
	private bool m_EscapeHandleRegistered; // 0x4A5
	private uint m_StopMoveRestoreDelayCallId; // 0x4A8
	private bool m_StopMoveRestoreActive; // 0x4AC
	private List<TweenAlpha> m_StopMoveRestoreTweenAlphas; // 0x4B0
	private float m_HorizontalMoveStartTime; // 0x4B8
	private bool m_ImmersiveMode; // 0x4BC
	private uint m_EnteringImmersiveModeDelayCallId; // 0x4C0
	private bool m_IsCameraInGameOpen; // 0x4C4
	private float m_CameraModeSettingAlpha; // 0x4C8
	private List<UIBaseController> m_CameraModeHiddenControllers; // 0x4D0
	private Dictionary<HMGPJFPFGNN, UIHudLobbySocialAreaNameController> m_PlayerNameHuds; // 0x4D8
	private Dictionary<Type, Queue<UIBaseController>> m_LobbySocialInGameUIPoolDic; // 0x4E0
	protected BitArrayBoolean m_IsHudVisible; // 0x4E8
	public const uint HUD_FLAG_BACKGROUND = 1;
	public const uint HUD_FLAG_NINTH_STATUE_ANIM = 2;
	public const uint HUD_FLAG_SUBGAME_LW_MATCH_RESULT = 4;
	public const uint HUD_FLAG_SPECTATOR_CAMERA = 8;
	public const uint HUD_FLAG_NINTH_PRIZE_POOL_PREVIEW = 16;
	public const uint HUD_FLAG_CAMERA_VEDIO_REC = 32;
	public const uint CAMERA_CULLING_MASK_BACKGROUND = 1;
	public const uint CAMERA_CULLING_MASK_NINTH_REWARD_POOL = 2;
	public const uint CAMERA_CULLING_MASK_NINTH_GAMEPLAY = 4;
	public const uint CAMERA_CULLING_MASK_NINTH_PEAKDAY = 8;
	public const uint CAMERA_CULLING_MASK_NINTH_MISSION = 16;
	protected BitArrayBoolean m_CameraCullingMask; // 0x4F0
	private LeanTouch m_LeanTouch; // 0x4F8
	private bool m_EnableImmersiveMode; // 0x500
	private static readonly Vector3 MVP_STAGE_POS; // 0x0
	private GameObject m_MVPStageRoot; // 0x508
	private RenderTexture m_MVPRenderTexture; // 0x510
	private UIMaleAvatar m_MVPAvatar; // 0x518
	private bool m_IsMVPPlaying; // 0x520
	private uint m_MVPAnimEndDelayCall; // 0x524
	private float m_MVPAnimClipDuration; // 0x528
	private UILobbySocialBillboardController m_BillboardCtrl; // 0x530
	private uint m_MVPSound; // 0x538
	private ulong m_CurrentPlayingAccountId; // 0x540
	private bool m_IsNinthDelayDestroyTimeApplied; // 0x548
	private UILobbySocialAreaActionArbiter m_Arbiter; // 0x550
	private GameObject m_NipCatapultLaunchLine; // 0x558
	private static readonly UInt128 LOBBY_SOCIAL_HUD_GROUP_EXCEPT_SUPER_EMOTE; // 0x10
	private bool m_InviteGroupShow; // 0x560
	private bool m_BriefBoxShow; // 0x561
	private int m_SavedGameCameraCullingMask; // 0x564
	private bool m_GameCameraCullingMaskSaved; // 0x568
	private GameObject LightingObj; // 0x570
	private const float m_DancePoolMusicFadeTime = 0.3;

	// Properties
	public UIHudLobbyLWScoreboardHudNameController ScoreboardCtrl { get; }
	public bool IsImmersiveMode { get; }
	public float CameraModeSettingAlpha { get; set; }
	public bool EnableImmersiveMode { get; set; }
	public UILobbySocialBillboardController BillboardCtrl { get; }
	public Transform HudRoot { get; }
	public Transform HudRootObserve { get; }
	public bool IsLobbySocialAreaActionVisible { get; }
	public bool IsLobbySocialAreaPendingActionButton { get; }
	public bool IsLobbySocialFollowMoveActionVisible { get; }

	// Methods

	// RVA: 0x4ECD810 Offset: 0x4ECD810 VA: 0x4ECD810
	public UIHudLobbyLWScoreboardHudNameController get_ScoreboardCtrl() { }

	// RVA: 0x4ECD868 Offset: 0x4ECD868 VA: 0x4ECD868
	public bool get_IsImmersiveMode() { }

	// RVA: 0x4ECD8C0 Offset: 0x4ECD8C0 VA: 0x4ECD8C0
	public float get_CameraModeSettingAlpha() { }

	// RVA: 0x4ECD918 Offset: 0x4ECD918 VA: 0x4ECD918
	public void set_CameraModeSettingAlpha(float value) { }

	// RVA: 0x4ECDE08 Offset: 0x4ECDE08 VA: 0x4ECDE08
	public void set_EnableImmersiveMode(bool value) { }

	// RVA: 0x4ECE338 Offset: 0x4ECE338 VA: 0x4ECE338
	public bool get_EnableImmersiveMode() { }

	// RVA: 0x4ECE390 Offset: 0x4ECE390 VA: 0x4ECE390
	public UILobbySocialBillboardController get_BillboardCtrl() { }

	// RVA: 0x4ECE3E8 Offset: 0x4ECE3E8 VA: 0x4ECE3E8
	public Transform get_HudRoot() { }

	// RVA: 0x4ECE4F4 Offset: 0x4ECE4F4 VA: 0x4ECE4F4
	public Transform get_HudRootObserve() { }

	// RVA: 0x4ECE5C0 Offset: 0x4ECE5C0 VA: 0x4ECE5C0
	public void ApplyNinthDelayDestroyTime() { }

	// RVA: 0x4ECE624 Offset: 0x4ECE624 VA: 0x4ECE624
	private static UInt128 BuildLobbySocialHudGroup(UIInGameScene.EUIGroup[] excludedGroups) { }

	// RVA: -1 Offset: -1
	public T GetUIControllerFromPool<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DCDB4 Offset: 0x79DCDB4 VA: 0x79DCDB4
	|-UILobbySocialAreaScene.GetUIControllerFromPool<object>
	*/

	// RVA: 0x4ECE738 Offset: 0x4ECE738 VA: 0x4ECE738
	private void SetLobbySocialHudGroupExceptSuperEmote(UIBaseController controller) { }

	// RVA: 0x4ECE8A4 Offset: 0x4ECE8A4 VA: 0x4ECE8A4
	public void CreateLobbyAge18Logo() { }

	// RVA: -1 Offset: -1
	public void RecycleUIController<T>(T uicontroller) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DD21C Offset: 0x79DD21C VA: 0x79DD21C
	|-UILobbySocialAreaScene.RecycleUIController<object>
	*/

	// RVA: 0x4ECEBE8 Offset: 0x4ECEBE8 VA: 0x4ECEBE8
	private void ClearLobbySocialInGameUIPoolDic() { }

	// RVA: 0x4ECEE98 Offset: 0x4ECEE98 VA: 0x4ECEE98 Slot: 12
	protected override void OnInit() { }

	// RVA: 0x4ED0E58 Offset: 0x4ED0E58 VA: 0x4ED0E58 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4ED31D8 Offset: 0x4ED31D8 VA: 0x4ED31D8 Slot: 23
	public override void Show() { }

	// RVA: 0x4ED3354 Offset: 0x4ED3354 VA: 0x4ED3354
	private bool IsOnlyLobbyV2() { }

	// RVA: 0x4ED059C Offset: 0x4ED059C VA: 0x4ED059C
	private bool IsLobbySocialAreaRoomMode() { }

	// RVA: 0x4ED3498 Offset: 0x4ED3498 VA: 0x4ED3498
	public void OnInviteGroupBoxStateChange(bool show) { }

	// RVA: 0x4ED3504 Offset: 0x4ED3504 VA: 0x4ED3504
	public void OnBriefBoxStateChange(bool show) { }

	// RVA: 0x4ED07C4 Offset: 0x4ED07C4 VA: 0x4ED07C4
	public void TryEnableCheckUpperPanelForRightAxisInput() { }

	// RVA: 0x4ED3570 Offset: 0x4ED3570 VA: 0x4ED3570
	private bool NeedCheckUpperPanelForRightAxisInput(UIPopupWindowController pop) { }

	// RVA: 0x4ED3724 Offset: 0x4ED3724 VA: 0x4ED3724
	public void RefreshShaderLOD() { }

	// RVA: 0x4ED397C Offset: 0x4ED397C VA: 0x4ED397C Slot: 5
	public override UIBaseNavigationController PushNavigation(Type type, UINavigationData navigationData, bool isRoot = false, UIControllerContext context) { }

	// RVA: 0x4ED4240 Offset: 0x4ED4240 VA: 0x4ED4240 Slot: 7
	public override UINavigationData PopNavigation() { }

	// RVA: 0x4ED44D0 Offset: 0x4ED44D0 VA: 0x4ED44D0
	public void CloseLobbyLWObserveNavigation() { }

	// RVA: 0x4ED42D8 Offset: 0x4ED42D8 VA: 0x4ED42D8
	private void TryRequestLocalPlayerDeformHangSetupAfterReturnToSocialLobby() { }

	// RVA: 0x4ED46BC Offset: 0x4ED46BC VA: 0x4ED46BC
	private bool IsInCameraVedioRecording() { }

	// RVA: 0x4ED3A54 Offset: 0x4ED3A54 VA: 0x4ED3A54
	private void RefreshHudStateByNavigation() { }

	// RVA: 0x4ED4AD4 Offset: 0x4ED4AD4 VA: 0x4ED4AD4 Slot: 10
	protected override Transform FindUIRoot() { }

	// RVA: 0x4ED56F8 Offset: 0x4ED56F8 VA: 0x4ED56F8 Slot: 25
	protected override void DoSetBackgroundActive(bool active) { }

	// RVA: 0x4ED582C Offset: 0x4ED582C VA: 0x4ED582C
	private void SetGameCameraCullingMaskForBackground(bool backgroundActive) { }

	// RVA: 0x4ED59F4 Offset: 0x4ED59F4 VA: 0x4ED59F4
	private void ApplyShowHideLobbyUIVisibleForNinth() { }

	// RVA: 0x4ED5B18 Offset: 0x4ED5B18 VA: 0x4ED5B18
	private void CloseMaskInternal(bool data) { }

	// RVA: 0x4ED5D10 Offset: 0x4ED5D10 VA: 0x4ED5D10
	private void OnUIQuitGameRequest(UiQuitGameContext param) { }

	// RVA: 0x4ED6030 Offset: 0x4ED6030 VA: 0x4ED6030
	private bool OnEscapeClick() { }

	// RVA: 0x4ED5F28 Offset: 0x4ED5F28 VA: 0x4ED5F28
	private void RequestQuitLobbySocialAreaGame() { }

	// RVA: 0x4ED6114 Offset: 0x4ED6114 VA: 0x4ED6114 Slot: 24
	public override void SetNavigationTopbarViewData(UINavigationTopbarViewData viewData) { }

	// RVA: 0x4ED6508 Offset: 0x4ED6508 VA: 0x4ED6508
	public void SetTopbarLobbyV2PanelActive(bool active) { }

	// RVA: 0x4ED6D64 Offset: 0x4ED6D64 VA: 0x4ED6D64
	private void SetTopbarLobbyV2PanelAlpha(float alpha) { }

	// RVA: 0x4ED6A44 Offset: 0x4ED6A44 VA: 0x4ED6A44
	private UIBaseNavigationController GetNavigationByType(Type type) { }

	// RVA: 0x4ED6B98 Offset: 0x4ED6B98 VA: 0x4ED6B98
	public UIPresetSideController FindPresetSideController() { }

	// RVA: 0x4ED6780 Offset: 0x4ED6780 VA: 0x4ED6780
	private void SetControllerRootPanelAlpha(Component ctrl, float alpha) { }

	// RVA: 0x4ED6684 Offset: 0x4ED6684 VA: 0x4ED6684
	public void SetControllerImmersiveVisible(UIBaseController ctrl, bool visible) { }

	// RVA: 0x4ECDFCC Offset: 0x4ECDFCC VA: 0x4ECDFCC
	private void OnLocalPlayerHorizontalMovingStateChanged(bool isHorizontalMoving) { }

	// RVA: 0x4ED2794 Offset: 0x4ED2794 VA: 0x4ED2794
	private void CancelStopMoveRestoreDelay() { }

	// RVA: 0x4ED6FBC Offset: 0x4ED6FBC VA: 0x4ED6FBC
	private void EnteringImmersiveMode() { }

	// RVA: 0x4ED288C Offset: 0x4ED288C VA: 0x4ED288C
	public void CancelEnteringImmersiveMode() { }

	// RVA: 0x4ED783C Offset: 0x4ED783C VA: 0x4ED783C
	public void EnterImmersiveMode() { }

	// RVA: 0x4ED7928 Offset: 0x4ED7928 VA: 0x4ED7928
	public void QuitImmersiveMode() { }

	// RVA: 0x4ED714C Offset: 0x4ED714C VA: 0x4ED714C
	public bool ShouldBlockLobbyUIRestoreByCameraMode() { }

	// RVA: 0x4ED639C Offset: 0x4ED639C VA: 0x4ED639C
	private bool ShouldHideLobbyUIByMovementOrImmersive() { }

	// RVA: 0x4ED7A0C Offset: 0x4ED7A0C VA: 0x4ED7A0C
	public void ResetLobbyUIAlpha() { }

	// RVA: 0x4ED71AC Offset: 0x4ED71AC VA: 0x4ED71AC
	private void StartStopMoveRestoreAlphaTweenAlpha(float duration, float startAlpha) { }

	// RVA: 0x4ED68DC Offset: 0x4ED68DC VA: 0x4ED68DC
	private static UIPanel GetPanelFromController(Component ctrl) { }

	// RVA: 0x4ED7BC8 Offset: 0x4ED7BC8 VA: 0x4ED7BC8
	public void PopupWindowSetHud(bool state) { }

	// RVA: 0x4ED47C0 Offset: 0x4ED47C0 VA: 0x4ED47C0
	public void SetHudState(uint flag, bool state) { }

	// RVA: 0x4ED7D0C Offset: 0x4ED7D0C VA: 0x4ED7D0C
	private void OnAddPlayer(GEvent data) { }

	// RVA: 0x4ED7FDC Offset: 0x4ED7FDC VA: 0x4ED7FDC
	private void RefreshMoveJoystickInputForMovingJoystickMode() { }

	// RVA: 0x4ED06CC Offset: 0x4ED06CC VA: 0x4ED06CC
	private void RefreshLeftAxisUpperPanelForMovingJoystickMode() { }

	// RVA: 0x4ED937C Offset: 0x4ED937C VA: 0x4ED937C
	private void OnRemovePlayer(uint data) { }

	// RVA: 0x4ED9508 Offset: 0x4ED9508 VA: 0x4ED9508
	private void SyncLobbySocialAreaTeammateNameHuds() { }

	// RVA: 0x4ED822C Offset: 0x4ED822C VA: 0x4ED822C
	public void RefreshDisplayNameHuds() { }

	// RVA: 0x4ED95A0 Offset: 0x4ED95A0 VA: 0x4ED95A0
	public UIHudLobbySocialAreaNameController GetPlayerNameHud(HMGPJFPFGNN pID) { }

	// RVA: 0x4ED9680 Offset: 0x4ED9680 VA: 0x4ED9680
	public void ShowPlayerCommonTitle(HMGPJFPFGNN playerID, uint titleId = 0) { }

	// RVA: 0x4ED2948 Offset: 0x4ED2948 VA: 0x4ED2948
	private void ClearLobbySocialAreaPlayersNameHuds() { }

	// RVA: 0x4ED98CC Offset: 0x4ED98CC VA: 0x4ED98CC
	private void OnGroupJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x4ED9D38 Offset: 0x4ED9D38 VA: 0x4ED9D38
	private void OnLobbyGroupCreate() { }

	// RVA: 0x4ED7E54 Offset: 0x4ED7E54 VA: 0x4ED7E54
	private void CheckToCloseHUDMask() { }

	// RVA: 0x4ED9EB0 Offset: 0x4ED9EB0 VA: 0x4ED9EB0
	private void OnPreloadLoaded() { }

	// RVA: 0x4ED9F94 Offset: 0x4ED9F94 VA: 0x4ED9F94
	private void OnJoinMatchFinished() { }

	// RVA: 0x4ED0A54 Offset: 0x4ED0A54 VA: 0x4ED0A54
	protected Transform FindInGameRankBiliboardRoot() { }

	// RVA: 0x4ED0B50 Offset: 0x4ED0B50 VA: 0x4ED0B50
	private void OpenInGameRankBiliboard(Transform biliboardRoot) { }

	// RVA: 0x4EDA374 Offset: 0x4EDA374 VA: 0x4EDA374
	private void OnLobbySocialObjectActionEnter(int param, int param2) { }

	// RVA: 0x4EDA79C Offset: 0x4EDA79C VA: 0x4EDA79C
	private void OnLobbySocialObjectActionEnd() { }

	// RVA: 0x4EDA8AC Offset: 0x4EDA8AC VA: 0x4EDA8AC
	public static UIHudLobbySocialAreaEventActionController.EEventActionType HudActionTypeToLobbySocialEventType(EHudActionType t) { }

	// RVA: 0x4EDA3F8 Offset: 0x4EDA3F8 VA: 0x4EDA3F8
	public void ApplyLobbySocialActionFromTrigger(int hudActionParam, int objectParam) { }

	// RVA: 0x4EDAA40 Offset: 0x4EDAA40 VA: 0x4EDAA40
	private static EventLogger.ESocialHubPersonalInfoTriggerSource GetSocialHubActionTriggerSource(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x4EDAAD0 Offset: 0x4EDAAD0 VA: 0x4EDAAD0
	private void TryLogSocialHubActionTrigger(EventLogger.ESocialHubPersonalInfoTriggerSource source, uint targetPlayerId) { }

	// RVA: 0x4EDACCC Offset: 0x4EDACCC VA: 0x4EDACCC
	private bool TryGetSocialHubSeesawSeatPlayerId(out HMGPJFPFGNN seatPlayerId) { }

	// RVA: 0x4EDA9D8 Offset: 0x4EDA9D8 VA: 0x4EDA9D8
	public static bool IsEmoteType(UIHudLobbySocialAreaEventActionController.EEventActionType t) { }

	// RVA: 0x4EDA838 Offset: 0x4EDA838 VA: 0x4EDA838
	public void ClearLobbySocialActionFromTrigger() { }

	// RVA: 0x4EDA0E0 Offset: 0x4EDA0E0 VA: 0x4EDA0E0
	private void TryCreateNipCatapultLaunchLine() { }

	// RVA: 0x4EDB024 Offset: 0x4EDB024 VA: 0x4EDB024
	public void OpenHud() { }

	// RVA: 0x4EDE384 Offset: 0x4EDE384 VA: 0x4EDE384
	public bool CheckTriggerGrenadeShowed() { }

	// RVA: 0x4EDDF24 Offset: 0x4EDDF24 VA: 0x4EDDF24
	private void TryShowSparkPet() { }

	// RVA: 0x4EDE4CC Offset: 0x4EDE4CC VA: 0x4EDE4CC
	private void HideSparkPet() { }

	// RVA: 0x4EDE5B0 Offset: 0x4EDE5B0 VA: 0x4EDE5B0
	private void OnSparkPetDescInfoReady() { }

	// RVA: 0x4EDE610 Offset: 0x4EDE610 VA: 0x4EDE610
	private void OnSparkPetShowInLobbyPreferenceChanged(bool showInLobby) { }

	// RVA: 0x4EDE688 Offset: 0x4EDE688 VA: 0x4EDE688
	private void OnOpenTweenTipsWithIconAndBG(UiOpentweentipsWithIconBgContext ctx) { }

	// RVA: 0x4EDEA94 Offset: 0x4EDEA94 VA: 0x4EDEA94
	private void OnOpenSocialLobbyTweenTips(UiSociallobbyOpentweentipsContext ctx) { }

	// RVA: 0x4EDEBFC Offset: 0x4EDEBFC VA: 0x4EDEBFC
	public void OnMutiTweenTips(UiOpenmutitipsContext data) { }

	// RVA: 0x4EDED74 Offset: 0x4EDED74 VA: 0x4EDED74
	public UIHudTweenTipsController GetTweenTipsController() { }

	// RVA: 0x4EDE8B0 Offset: 0x4EDE8B0 VA: 0x4EDE8B0
	public void ShowTweenTips(UIHudTweenTipsData data) { }

	// RVA: 0x4EDF030 Offset: 0x4EDF030 VA: 0x4EDF030
	private void AutoHideTweenTips() { }

	// RVA: 0x4ED26D8 Offset: 0x4ED26D8 VA: 0x4ED26D8
	private void CancelTweenTipsAutoHide() { }

	// RVA: 0x4EDEDD4 Offset: 0x4EDEDD4 VA: 0x4EDEDD4
	private UIHudTweenTipsController GetOrCreateTweenTipsController() { }

	// RVA: 0x4EDF10C Offset: 0x4EDF10C VA: 0x4EDF10C Slot: 22
	public override void ShowPopupMessage(string message, float duration = 2, bool forceShow = false) { }

	// RVA: 0x4EDF1DC Offset: 0x4EDF1DC VA: 0x4EDF1DC
	public void RefreshLobbyLWObserveScoreboard() { }

	// RVA: 0x4EDF308 Offset: 0x4EDF308 VA: 0x4EDF308
	public bool get_IsLobbySocialAreaActionVisible() { }

	// RVA: 0x4EDF374 Offset: 0x4EDF374 VA: 0x4EDF374
	public bool get_IsLobbySocialAreaPendingActionButton() { }

	// RVA: 0x4EDF3E0 Offset: 0x4EDF3E0 VA: 0x4EDF3E0
	public void BindLobbySocialAreaTargetPlayer(uint playerId, EventLogger.ESocialHubPersonalInfoTriggerSource source) { }

	// RVA: 0x4EDF474 Offset: 0x4EDF474 VA: 0x4EDF474
	public void OnLobbySocialAreaPreSelectedChanged(Player preSelected) { }

	// RVA: 0x4EDF9E4 Offset: 0x4EDF9E4 VA: 0x4EDF9E4
	public void UnbindLobbySocialAreaTargetPlayer() { }

	// RVA: 0x4EDFA50 Offset: 0x4EDFA50 VA: 0x4EDFA50
	private void OnCarryStateChanged() { }

	// RVA: 0x4EE0244 Offset: 0x4EE0244 VA: 0x4EE0244
	private void OnFollowEmoteStateChanged() { }

	// RVA: 0x4EE02B8 Offset: 0x4EE02B8 VA: 0x4EE02B8
	public void ShowCarryBattleHitResult(uint hitCount) { }

	// RVA: 0x4EE0588 Offset: 0x4EE0588 VA: 0x4EE0588
	public void OpenSoftCloseNotice(float remaining) { }

	// RVA: 0x4EE0884 Offset: 0x4EE0884 VA: 0x4EE0884
	public void OpenSoftCloseTips(float remaining) { }

	// RVA: 0x4EE0BD0 Offset: 0x4EE0BD0 VA: 0x4EE0BD0
	public void OpenSoftCloseTime(float remaining) { }

	// RVA: 0x4EE0EE0 Offset: 0x4EE0EE0 VA: 0x4EE0EE0
	public void CloseSoftCloseCtrl(EIMAALJNGEE.MHAGKFOBGLK phase) { }

	// RVA: 0x4EE10A0 Offset: 0x4EE10A0 VA: 0x4EE10A0
	public RenderTexture GetMVPRenderTextureForAvatar(UIMaleAvatar avatar) { }

	[IDTag(1)]
	// RVA: 0x4EE11FC Offset: 0x4EE11FC VA: 0x4EE11FC
	public void RequestPlayGroupAnim(ulong accountId, uint groupAnimId) { }

	[IDTag(0)]
	// RVA: 0x4ED9BBC Offset: 0x4ED9BBC VA: 0x4ED9BBC
	private void RequestPlayGroupAnim(ulong accountId, uint groupAnimId, UILobbySocialAreaScene.EBillboardMVPDataSource dataSource) { }

	// RVA: 0x4EE1284 Offset: 0x4EE1284 VA: 0x4EE1284
	private bool DisableBillboardGroupAnimByRecommendedQuality() { }

	[IDTag(1)]
	// RVA: 0x4EE1970 Offset: 0x4EE1970 VA: 0x4EE1970
	public void PlayMVPAnimOnBillboard(ulong targetAccountId, uint mvpAnimId) { }

	[IDTag(0)]
	// RVA: 0x4EE14C8 Offset: 0x4EE14C8 VA: 0x4EE14C8
	private void PlayMVPAnimOnBillboard(ulong targetAccountId, uint mvpAnimId, UILobbySocialAreaScene.EBillboardMVPDataSource dataSource) { }

	// RVA: 0x4EE19F8 Offset: 0x4EE19F8 VA: 0x4EE19F8
	private Player GetBillboardMVPPlayer(ulong targetAccountId) { }

	// RVA: 0x4EE369C Offset: 0x4EE369C VA: 0x4EE369C
	private void ScheduleStopMVPAnimOnBillboard(float animDuration) { }

	// RVA: 0x4EE1330 Offset: 0x4EE1330 VA: 0x4EE1330
	public void StopMVPAnimOnBillboard() { }

	// RVA: 0x4EE261C Offset: 0x4EE261C VA: 0x4EE261C
	private bool CreateBillboardMVPRoom(uint mvpAnimId, bool isFemale, ref float mvpAnimDuration) { }

	// RVA: 0x4EE3818 Offset: 0x4EE3818 VA: 0x4EE3818
	private void ShowAvatarAndPlayMvpAnim(bool isFemale, uint groupAnimId, GameObject mvpCameraOB, ResourceID playerAnimID, ResourceID soundAnimID, ResourceID freezzIdleAnimId) { }

	[IteratorStateMachine]
	// RVA: 0x4EE39EC Offset: 0x4EE39EC VA: 0x4EE39EC
	private IEnumerator DelayShowAvatarAndPlayMvpAnim(bool isFemale, uint groupAnimId, GameObject mvpCameraOB, ResourceID playerAnimID, ResourceID soundAnimID, ResourceID freezzIdleAnimId) { }

	// RVA: 0x4EE3B0C Offset: 0x4EE3B0C VA: 0x4EE3B0C
	private void PlayMvpAnimInternal(bool isFemale, uint groupAnimId, GameObject mvpCameraOB, ResourceID playerAnimID, ResourceID soundAnimID, ResourceID freezzIdleAnimId) { }

	// RVA: 0x4EE20D4 Offset: 0x4EE20D4 VA: 0x4EE20D4
	private UIMaleAvatar CreateBillboardMVPAvatar(Player player) { }

	// RVA: 0x4EE1C6C Offset: 0x4EE1C6C VA: 0x4EE1C6C
	private UIMaleAvatar CreateBillboardMVPAvatarFromMember(GroupMemberInfo memberInfo) { }

	// RVA: 0x4EE3FD0 Offset: 0x4EE3FD0 VA: 0x4EE3FD0
	private void OnBillboardAvatarAnimatorUpdate(UIStatedAvatar avatar) { }

	// RVA: 0x4ED2F10 Offset: 0x4ED2F10 VA: 0x4ED2F10
	private void CleanupMVPStage() { }

	// RVA: 0x4EE4234 Offset: 0x4EE4234 VA: 0x4EE4234
	private void OnSocialLobbyEmotionOpen() { }

	// RVA: 0x4EE4580 Offset: 0x4EE4580 VA: 0x4EE4580
	private void OnSocialLobbyEmotionClose() { }

	// RVA: 0x4ED2E24 Offset: 0x4ED2E24 VA: 0x4ED2E24
	private void CloseEmotionPanel() { }

	// RVA: 0x4EDDADC Offset: 0x4EDDADC VA: 0x4EDDADC
	private void RefreshVoiceDisconnectStateAndToggleState() { }

	// RVA: 0x4EE4698 Offset: 0x4EE4698 VA: 0x4EE4698
	private void RefreshVoiceDisconnectState() { }

	// RVA: 0x4EE4868 Offset: 0x4EE4868 VA: 0x4EE4868
	private void RefreshVoiceToggleState() { }

	// RVA: 0x4EE49A4 Offset: 0x4EE49A4 VA: 0x4EE49A4
	private void OnVoiceJoinedRoom() { }

	// RVA: 0x4EE4A2C Offset: 0x4EE4A2C VA: 0x4EE4A2C
	private void OnVoiceLeavedRoom() { }

	// RVA: 0x4EE4AB4 Offset: 0x4EE4AB4 VA: 0x4EE4AB4
	private void OnLobbySocialRoomHangup() { }

	[IDTag(1)]
	// RVA: 0x4EE4B18 Offset: 0x4EE4B18 VA: 0x4EE4B18
	private void OnLobbySocialRoomHangupEnd() { }

	[IDTag(0)]
	// RVA: 0x4EE4B7C Offset: 0x4EE4B7C VA: 0x4EE4B7C
	private void OnLobbySocialRoomHangupEnd(RoomHangupendContext data) { }

	// RVA: 0x4EDDB3C Offset: 0x4EDDB3C VA: 0x4EDDB3C
	private void SetLobbySocialVoiceHudVisibleByRoomHangup(bool visible) { }

	// RVA: 0x4EE4BE8 Offset: 0x4EE4BE8 VA: 0x4EE4BE8
	public void LobbyPopupListChange() { }

	// RVA: 0x4ED3F14 Offset: 0x4ED3F14 VA: 0x4ED3F14
	private void RefreshRealTimeLightState() { }

	// RVA: 0x4EE4C48 Offset: 0x4EE4C48 VA: 0x4EE4C48
	private void ShowSpeakerInfo() { }

	// RVA: 0x4EE4DE4 Offset: 0x4EE4DE4 VA: 0x4EE4DE4
	private void ShowMicInfo() { }

	// RVA: 0x4EE4F80 Offset: 0x4EE4F80 VA: 0x4EE4F80 Slot: 27
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4EE503C Offset: 0x4EE503C VA: 0x4EE503C Slot: 26
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4EE560C Offset: 0x4EE560C VA: 0x4EE560C
	private void RefreshLocalBackpackShowAfterLoginBackpackReady() { }

	// RVA: 0x4EE51E4 Offset: 0x4EE51E4 VA: 0x4EE51E4
	private void RefreshAllPlayersClothes() { }

	// RVA: 0x4EE5868 Offset: 0x4EE5868 VA: 0x4EE5868
	private bool IsSelfOrLobbyGroupMemberNameHud(Player p) { }

	// RVA: 0x4EE59C8 Offset: 0x4EE59C8 VA: 0x4EE59C8
	public float GetAllNeedDownloadSize() { }

	// RVA: 0x4EE5D5C Offset: 0x4EE5D5C VA: 0x4EE5D5C
	public void DownLoadAllTeamateEquipment() { }

	// RVA: 0x4ED80C4 Offset: 0x4ED80C4 VA: 0x4ED80C4
	private void RefreshSuperEmoteHud() { }

	// RVA: 0x4EE5FF4 Offset: 0x4EE5FF4 VA: 0x4EE5FF4
	private void SetSuperEmoteHudByEmoteId(uint superEmoteId) { }

	// RVA: 0x4ED2D38 Offset: 0x4ED2D38 VA: 0x4ED2D38
	private void CloseSuperEmoteHud() { }

	// RVA: 0x4EE64CC Offset: 0x4EE64CC VA: 0x4EE64CC
	private void OnSuperEmoteChanged(uint superEmoteId) { }

	// RVA: 0x4EE6538 Offset: 0x4EE6538 VA: 0x4EE6538
	private void OnLocalPlayerNameRefresh(uint id) { }

	// RVA: 0x4EE6650 Offset: 0x4EE6650 VA: 0x4EE6650
	private void OnLocalPlayerBadgeRefresh() { }

	// RVA: 0x4EE67EC Offset: 0x4EE67EC VA: 0x4EE67EC
	private void OnLocalPlayerTitleRefresh(uint id) { }

	// RVA: 0x4EE6904 Offset: 0x4EE6904 VA: 0x4EE6904
	public void SetHudVisible(bool visible) { }

	// RVA: 0x4EE696C Offset: 0x4EE696C VA: 0x4EE696C
	public void SetSpectatorCameraHudVisible(bool visible) { }

	// RVA: 0x4EE69D4 Offset: 0x4EE69D4 VA: 0x4EE69D4
	public void ShowDancePoolAreaAction() { }

	// RVA: 0x4EE6A3C Offset: 0x4EE6A3C VA: 0x4EE6A3C
	public void OnExitDancePoolArea() { }

	// RVA: 0x4EE6B8C Offset: 0x4EE6B8C VA: 0x4EE6B8C
	public void OnLocalPlayerDancePoolStarted() { }

	// RVA: 0x4EE6E14 Offset: 0x4EE6E14 VA: 0x4EE6E14
	public void OnLocalPlayerDancePoolStopped() { }

	// RVA: 0x4EE6E78 Offset: 0x4EE6E78 VA: 0x4EE6E78
	private void OnLobbySocialPrivilegeResetVisible(bool visible) { }

	// RVA: 0x4EE6EE4 Offset: 0x4EE6EE4 VA: 0x4EE6EE4
	private void OnLocalPlayerBigHeadChange(bool isBigHead) { }

	// RVA: 0x4EE6F50 Offset: 0x4EE6F50 VA: 0x4EE6F50
	public void OnLobbySocialResetAllActionClick() { }

	// RVA: 0x4EDE150 Offset: 0x4EDE150 VA: 0x4EDE150
	private void RefreshLobbySocialAreaSEBtnCtrl() { }

	// RVA: 0x4EE708C Offset: 0x4EE708C VA: 0x4EE708C
	private UIHudLobbySocialAreaEventActionController.EEventActionType EvaluateSEBtnActionType() { }

	// RVA: 0x4EE7260 Offset: 0x4EE7260 VA: 0x4EE7260
	public void ShowSpectatorCamAction() { }

	// RVA: 0x4EE72D0 Offset: 0x4EE72D0 VA: 0x4EE72D0
	public void HideSpectatorCamAction() { }

	// RVA: 0x4EE7340 Offset: 0x4EE7340 VA: 0x4EE7340
	public void ShowRewardPoolAction() { }

	// RVA: 0x4EE739C Offset: 0x4EE739C VA: 0x4EE739C
	public void RefreshRewardPoolAction() { }

	// RVA: 0x4EE73F8 Offset: 0x4EE73F8 VA: 0x4EE73F8
	public void HideRewardPoolAction() { }

	// RVA: 0x4EE6BF8 Offset: 0x4EE6BF8 VA: 0x4EE6BF8
	private void SetDancePoolHudState(bool isDancing) { }

	// RVA: 0x4EE7470 Offset: 0x4EE7470 VA: 0x4EE7470
	private void OnDancePoolEnterArea(bool enter) { }

	// RVA: 0x4EE7894 Offset: 0x4EE7894 VA: 0x4EE7894
	private void TryShowDancePoolSoftCloseTips() { }

	// RVA: 0x4EE7A18 Offset: 0x4EE7A18 VA: 0x4EE7A18
	private void OnLobbyOfflineModeChanged(bool offlineState) { }

	// RVA: 0x4EE7AA0 Offset: 0x4EE7AA0 VA: 0x4EE7AA0
	public void ShowDancePanel() { }

	// RVA: 0x4EE6AA8 Offset: 0x4EE6AA8 VA: 0x4EE6AA8
	public void HideDancePanel() { }

	// RVA: 0x4ED2B8C Offset: 0x4ED2B8C VA: 0x4ED2B8C
	private void CloseDancePanel() { }

	// RVA: 0x4EDFF30 Offset: 0x4EDFF30 VA: 0x4EDFF30
	private void ShowSocialAreaBanner(ELobbySocialAreaBannerType type, bool isCarrier = false) { }

	// RVA: 0x4ED3100 Offset: 0x4ED3100 VA: 0x4ED3100
	private void CloseDanceBanner() { }

	// RVA: 0x4EE7E2C Offset: 0x4EE7E2C VA: 0x4EE7E2C
	private void OnCarryAreaEnter(bool enter) { }

	// RVA: 0x4EE7EA4 Offset: 0x4EE7EA4 VA: 0x4EE7EA4
	public void TryShowCarryTriggerCDNGuide() { }

	// RVA: 0x4EE8388 Offset: 0x4EE8388 VA: 0x4EE8388
	private void OnDancePoolDJEnterArea(bool enter) { }

	// RVA: 0x4EE8464 Offset: 0x4EE8464 VA: 0x4EE8464
	private void ShowDancePoolDJInteract() { }

	// RVA: 0x4EE8550 Offset: 0x4EE8550 VA: 0x4EE8550
	private void HideDancePoolDJInteract() { }

	// RVA: 0x4EDDC90 Offset: 0x4EDDC90 VA: 0x4EDDC90
	private void InitScoreboard(Transform root) { }

	// RVA: 0x4EE86AC Offset: 0x4EE86AC VA: 0x4EE86AC
	public void OpenDancePoolDanceReward() { }

	// RVA: 0x4EE85C0 Offset: 0x4EE85C0 VA: 0x4EE85C0
	private void CloseDanceRewardCtrl() { }

	// RVA: 0x4EE89E8 Offset: 0x4EE89E8 VA: 0x4EE89E8
	public void OpenLobbyLWReward() { }

	// RVA: 0x4EE8D24 Offset: 0x4EE8D24 VA: 0x4EE8D24
	private void CloseLobbyLWCtrl() { }

	// RVA: 0x4EE8E10 Offset: 0x4EE8E10 VA: 0x4EE8E10
	private void OnLobbyLWInteractEnterArea(bool enter) { }

	// RVA: 0x4EE8EEC Offset: 0x4EE8EEC VA: 0x4EE8EEC
	private void ShowLobbyLWInteract() { }

	// RVA: 0x4EE8FD8 Offset: 0x4EE8FD8 VA: 0x4EE8FD8
	private void HideLobbyLWInteract() { }

	// RVA: 0x4EE9048 Offset: 0x4EE9048 VA: 0x4EE9048
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x4EE9878 Offset: 0x4EE9878 VA: 0x4EE9878
	private void OnVedioRecordBeforeStartEnd(bool isSuccess) { }

	// RVA: 0x4EE9AFC Offset: 0x4EE9AFC VA: 0x4EE9AFC
	private void OnCameraModeStateChanged(int state) { }

	// RVA: 0x4EE98E8 Offset: 0x4EE98E8 VA: 0x4EE98E8
	private void RefreshHudRootVisibleState(uint flag, bool state) { }

	// RVA: 0x4EE9754 Offset: 0x4EE9754 VA: 0x4EE9754
	private void SyncLobbyUIAfterCameraModeClosed() { }

	// RVA: 0x4ECD988 Offset: 0x4ECD988 VA: 0x4ECD988
	private void RefreshHUDAlphaByCameraMode() { }

	// RVA: 0x4EE9688 Offset: 0x4EE9688 VA: 0x4EE9688
	private void SetLobbyUIVisibleForCameraMode(bool visible) { }

	// RVA: 0x4EE9E08 Offset: 0x4EE9E08 VA: 0x4EE9E08
	private void SetControllerCameraModeVisible(UIBaseController ctrl, bool visible) { }

	// RVA: 0x4EE9BC0 Offset: 0x4EE9BC0 VA: 0x4EE9BC0
	private void RestoreCameraModeHiddenControllers() { }

	// RVA: 0x4EEA064 Offset: 0x4EEA064 VA: 0x4EEA064
	public void ShowDefenderRecruitAction() { }

	// RVA: 0x4EEA0D4 Offset: 0x4EEA0D4 VA: 0x4EEA0D4
	public void HideDefenderRecruitAction() { }

	// RVA: 0x4EEA144 Offset: 0x4EEA144 VA: 0x4EEA144
	public void HideAllEventActionButtons() { }

	// RVA: 0x4EEA298 Offset: 0x4EEA298 VA: 0x4EEA298
	public void SetLobbySocialFollowMove(uint ownerId) { }

	// RVA: 0x4EEA3A8 Offset: 0x4EEA3A8 VA: 0x4EEA3A8
	public void ClearLobbySocialFollowMove(uint ownerId) { }

	// RVA: 0x4EEA420 Offset: 0x4EEA420 VA: 0x4EEA420
	public bool get_IsLobbySocialFollowMoveActionVisible() { }

	// RVA: 0x4EEA484 Offset: 0x4EEA484 VA: 0x4EEA484
	public void .ctor() { }

	// RVA: 0x4EEA6AC Offset: 0x4EEA6AC VA: 0x4EEA6AC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4EEA758 Offset: 0x4EEA758 VA: 0x4EEA758
	private void <EnteringImmersiveMode>b__158_0() { }

	// RVA: 0x4EEA880 Offset: 0x4EEA880 VA: 0x4EEA880
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4EEA888 Offset: 0x4EEA888 VA: 0x4EEA888
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EEA890 Offset: 0x4EEA890 VA: 0x4EEA890
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x4EEA898 Offset: 0x4EEA898 VA: 0x4EEA898
	public UIBaseNavigationController <>iFixBaseProxy_PushNavigation(Type P0, UINavigationData P1, bool P2, UIControllerContext P3) { }

	// RVA: 0x4EEA8A0 Offset: 0x4EEA8A0 VA: 0x4EEA8A0
	public UINavigationData <>iFixBaseProxy_PopNavigation() { }

	// RVA: 0x4EEA8A8 Offset: 0x4EEA8A8 VA: 0x4EEA8A8
	public Transform <>iFixBaseProxy_FindUIRoot() { }

	// RVA: 0x4EEA8B0 Offset: 0x4EEA8B0 VA: 0x4EEA8B0
	public void <>iFixBaseProxy_DoSetBackgroundActive(bool P0) { }

	// RVA: 0x4EEA8B8 Offset: 0x4EEA8B8 VA: 0x4EEA8B8
	public void <>iFixBaseProxy_SetNavigationTopbarViewData(UINavigationTopbarViewData P0) { }

	// RVA: 0x4EEA8C0 Offset: 0x4EEA8C0 VA: 0x4EEA8C0
	public void <>iFixBaseProxy_ShowPopupMessage(string P0, float P1, bool P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EBillboardMVPDataSource // TypeDefIndex: 27703
{

	// Fields
	public int value__; // 0x0
	public const UILobbySocialAreaScene.EBillboardMVPDataSource AddPlayer = 0;
	public const UILobbySocialAreaScene.EBillboardMVPDataSource GroupJoin = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass156_0 // TypeDefIndex: 27704
{

	// Fields
	public UILobbySocialAreaScene <>4__this; // 0x10
	public float duration; // 0x18

	// Methods

	// RVA: 0x4EFC3B0 Offset: 0x4EFC3B0 VA: 0x4EFC3B0
	public void .ctor() { }

	// RVA: 0x4EFC3B8 Offset: 0x4EFC3B8 VA: 0x4EFC3B8
	internal void <OnLocalPlayerHorizontalMovingStateChanged>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass174_0 // TypeDefIndex: 27705
{

	// Fields
	public Vector3 localPos; // 0x10

	// Methods

	// RVA: 0x4EFC52C Offset: 0x4EFC52C VA: 0x4EFC52C
	public void .ctor() { }

	// RVA: 0x4EFC534 Offset: 0x4EFC534 VA: 0x4EFC534
	internal int <RefreshDisplayNameHuds>b__0(Player a, Player b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowAvatarAndPlayMvpAnim>d__237 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27706
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbySocialAreaScene <>4__this; // 0x20
	public bool isFemale; // 0x28
	public uint groupAnimId; // 0x2C
	public GameObject mvpCameraOB; // 0x30
	public ResourceID playerAnimID; // 0x38
	public ResourceID soundAnimID; // 0x3C
	public ResourceID freezzIdleAnimId; // 0x40
	private uint <maxFrameToWait>5__2; // 0x44
	private int <currentFrame>5__3; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EFC684 Offset: 0x4EFC684 VA: 0x4EFC684
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EFC6B0 Offset: 0x4EFC6B0 VA: 0x4EFC6B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EFC6B4 Offset: 0x4EFC6B4 VA: 0x4EFC6B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EFC7F4 Offset: 0x4EFC7F4 VA: 0x4EFC7F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EFC7FC Offset: 0x4EFC7FC VA: 0x4EFC7FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EFC83C Offset: 0x4EFC83C VA: 0x4EFC83C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
