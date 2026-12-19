// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBigMapController : UIMapBaseController // TypeDefIndex: 19858
{

	// Fields
	private UIBigMapViewExt m_View; // 0xC0
	private Player m_Player; // 0xC8
	private AudioResource m_ReviveCountDownAudio; // 0xD0
	public float SIZE_MAPCONTAINER; // 0xD8
	public float SIZE_BIGMAP_X; // 0xDC
	public float SIZE_BIGMAP_Y; // 0xE0
	private float ScreenHeight; // 0xE4
	private float ScreenWidth; // 0xE8
	private Vector2 m_MapCenterScreenPosition; // 0xEC
	public const float MAX_MAP_SCALE = 4;
	private float m_MaxMapScale; // 0xF4
	[Range(-1, 1)]
	public float WheelSensitivity; // 0xF8
	[Tooltip("The camera we will be moving")]
	public Camera Camera; // 0x100
	[Tooltip("The target FOV/Size")]
	public float Target; // 0x108
	[Tooltip("The minimum FOV/Size we want to zoom to")]
	public float Minimum; // 0x10C
	[Tooltip("The maximum FOV/Size we want to zoom to")]
	public float Maximum; // 0x110
	[Tooltip("How quickly the zoom reaches the target value")]
	public float Dampening; // 0x114
	private Dictionary<uint, string> m_itemMarkPointCheckLevelObjectTagDic; // 0x118
	private List<Vector3> m_MapMarkList; // 0x120
	private EBigMapType m_MapType; // 0x128
	private EBigMapInteractionMode m_InteractionMode; // 0x12C
	private bool m_IsCatapultIconInited; // 0x130
	private bool DEBUG_CATAPULT_ON; // 0x131
	private Vector3 m_OrignalRebornMapEffectScale; // 0x134
	private bool mShowIconToggleBtn; // 0x140
	private Color mToggleIconBgColorOn; // 0x144
	private Color mToggleIconBgColorOff; // 0x154
	private float mRevivePointEndTime; // 0x164
	private Dictionary<uint, uint> m_WSMapIconCntMap; // 0x168
	private List<SceneEditMapIconItemDesc> m_WSMapIconItemLst; // 0x170
	private Queue<SceneEditMapIconItemDesc> m_WorskShopItemDescCache; // 0x178
	private bool m_bIsAllowSlider; // 0x180
	private bool m_bIsDisableTap; // 0x181
	private UIPetSkillBigMapBtnController m_PetSkillBtnCtrl; // 0x188
	private UIPetSkillBigMapRangeController m_inputMapRangeCtrl; // 0x190
	private UIGameBigMapSafeZoneChooseBtnController m_SafeZoneChoose; // 0x198
	private UIGameSafeZoneChooseRangeController m_SafeZoneChooseRange; // 0x1A0
	private UIHudMetropolisMapAreaController m_MetropolisArea; // 0x1A8
	private UIGameMissionController m_GameMissionController; // 0x1B0
	private UIHudMapAstrolGateTipsController m_AstrolGateTipsController; // 0x1B8
	private UIHudMapAstrolGateButtonsController m_AstrolGateButtonController; // 0x1C0
	private bool m_IsInRevival; // 0x1C8
	private ulong m_PendingTime; // 0x1D0
	private bool m_ScanPointSelected; // 0x1D8
	private Vector3 m_SelectPoint; // 0x1DC
	private bool m_LackToken; // 0x1E8
	private uint m_RadarID; // 0x1EC
	private int m_ScanSize; // 0x1F0
	private float m_LastClickRadarRefreshTime; // 0x1F4
	private bool m_UseForRadar; // 0x1F8
	private OGILBIOFHHB m_CurState; // 0x1FC
	private bool m_bMapScaleChangeMove; // 0x200
	private float m_lastReviveSelectTime; // 0x204
	private bool m_CanOpen; // 0x208
	private GameObject m_RankingGameTips; // 0x210
	private ResourceID m_RankingGameTipsRes; // 0x218
	private UIHudBigmapEventTimeNodeInfoController m_BigmapEventTimeNodeInfoController; // 0x220
	private bool m_HideEventTimeNodeInfoForGameplayTip; // 0x228
	private string m_ZoneName; // 0x230
	private ResourceID m_ZoneResId; // 0x238
	private ulong m_BigMapOpenTs; // 0x240
	private ulong m_LastGCTime; // 0x248
	private uint m_DelayBigMapGCCallID; // 0x250
	private int m_DelayBigMapGCScheduleFrame; // 0x254
	private UIHudActionController m_JumpController; // 0x258
	private int BigMapGCInterval; // 0x260
	private bool m_HasBomberMakerHintPlayed; // 0x264
	private uint m_uDelayHideAirLine; // 0x268
	private GameObject m_FloatingLandMap; // 0x270
	private Vector3 m_FloatingLandCenter; // 0x278
	private Dictionary<uint, UIHudShibuya_GP_DoorIconController> m_IIVTeleportDoorIcons; // 0x288
	private Dictionary<HMGPJFPFGNN, UIHudPlayerMarkController> m_FloatingLandTeammateMapMarkDict; // 0x290
	private UIHudPlayerMarkController m_FloatingLandLocalMapMarkController; // 0x298
	private const float BIG_MAP_MARK_SCALE = 0.75;
	private const int ZoomStep = 9;
	private float m_fOpenMapTimer; // 0x2A0
	private float m_MapOpenRealTime; // 0x2A4
	private const string mc_strMapCloseTutoKey = "ShowedMapCloseTuto{0}";
	private UIHudMarkDetailPopOverController m_UIHudMarkDetailPopOverController; // 0x2A8
	private const float MapMarkObjectOriginSearchSqrRadius = 64;
	private List<LeanFinger> m_setCache; // 0x2B0
	private Dictionary<int, LeanFinger> m_dicLastFinger; // 0x2B8
	private Dictionary<int, LeanFinger> m_dicCacheFinger; // 0x2C0
	private bool m_bIsFirstFrameSkipGesture; // 0x2C8
	private bool m_bIsOpenMapFingerDownSkip; // 0x2C9
	private int lastReviveTime; // 0x2CC
	private bool m_BigMapChooseGuide; // 0x2D0
	private bool m_HasShowedSFRoleplayTip; // 0x2D1
	private uint m_SFRoleplayTipDelayID; // 0x2D4
	private GameObject m_SFRoleplayTip; // 0x2D8
	private bool m_HasShowedDiwali25GPCabinTip; // 0x2E0
	private bool m_HasShowedDiwali25GPInGameDarkCircleTips; // 0x2E1
	private uint m_Diwali25GPCabinTipsDelayID; // 0x2E4
	private bool m_HasShowedDiwali25GPLotusLampEffect; // 0x2E8
	private bool m_HasShowedDiwali25GPDarkCircleEffect; // 0x2E9
	private GameObject m_DiwaliLotusLampLightUpSound; // 0x2F0
	private uint m_GameplayOpenBit; // 0x2F8
	private uint m_GameplayDelayID; // 0x2FC
	private GameObject m_GameplayShowObject; // 0x300
	private ResourceID m_GamePlayResID; // 0x308
	private uint m_useTeleScopeId; // 0x30C
	private bool m_NeedClearAstrolGateInfo; // 0x310
	private uint m_AstrolGateRangeUIFXHandle; // 0x314
	private uint m_AstrolGateTeleportUIFXHandle; // 0x318
	private float m_StartTipsTime; // 0x31C
	private float m_EndTipsTime; // 0x320
	private UIHudMapThrowerDescWndController m_MapThrowerDescWndCtrl; // 0x328
	private UIHudMapLoadoutTipsController m_MapLoadoutTipsCtrl; // 0x330
	private UIHudFocusMapController m_MapThrowerFocusMapCtrl; // 0x338
	private VisualInstanceHolder m_MapThrowerConfirmBtnUIFX; // 0x340
	private bool m_MapThrowerSelect; // 0x348
	private Vector3 m_MapThrowerPosition; // 0x34C
	private uint m_MapThrowerItemId; // 0x358
	private uint m_BomberMakerItemID; // 0x35C
	private List<uint> m_BomberMakerItemIDs; // 0x360
	private UIHudMapBomberMakerBtnController m_BomberMakerBtnCtrl; // 0x368
	private UIHudMapBomberMakerConfirmBtnController m_BomberMakerConfirmBtnCtrl; // 0x370
	private UIHudMapBomberMakerRangeController m_inputBomberMakerRangeCtrl; // 0x378
	private List<uint> m_SplitBomberMakerItemIDs; // 0x380
	private UIHudMapBomberNBREConfirmBtnController m_SplitBomberMakerConfirmBtnCtrl; // 0x388
	private UIHudMapBomberMakerRange_NBREController m_inputSplitBomberMakerRangeCtrl; // 0x390
	private UIHudActivityReminderTips_NB1REController m_SplitBomberMakerTipsCtrl; // 0x398
	private UIMapOrangeFoxIconController m_SplitBomberMakerOrangeFoxIconCtrl; // 0x3A0
	private UIHudBigMapJoystickController m_SplitBomberMakerJoystickCtrl; // 0x3A8
	private bool m_SplitBomberMakerJoystickEnabled; // 0x3B0
	private bool m_SplitBomberMakerJoystickHasValidTarget; // 0x3B1
	private Vector3 m_SplitBomberMakerJoystickTargetWorldPos; // 0x3B4
	private Vector3 m_SplitBomberMakerJoystickTargetMapLocalPos; // 0x3C0
	private UIBigMapController.ESplitBomberMakerInputSource m_SplitBomberMakerLastInputSource; // 0x3CC
	private bool m_SplitBomberMakerBeHurtRegistered; // 0x3D0
	private bool m_SplitBomberMakerForceCancel; // 0x3D1
	private float m_SplitBomberMakerCachedMapRadius; // 0x3D4
	private bool m_SplitBomberMakerRadiusCached; // 0x3D8
	private string m_SplitBomberMakerTipsLocKey; // 0x3E0
	private Vector2 m_SplitBomberMakerJoystickMapCenter; // 0x3E8
	private bool m_SplitBomberMakerJoystickMapCenterCached; // 0x3F0

	// Methods

	// RVA: 0x2D98030 Offset: 0x2D98030 VA: 0x2D98030
	private void RefreshAllowSliderState() { }

	// RVA: 0x2D98274 Offset: 0x2D98274 VA: 0x2D98274
	private bool IsCloseMissionNode() { }

	// RVA: 0x2D983F4 Offset: 0x2D983F4 VA: 0x2D983F4
	public List<Vector3> getMapMarks() { }

	// RVA: 0x2D98454 Offset: 0x2D98454 VA: 0x2D98454
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D98500 Offset: 0x2D98500 VA: 0x2D98500 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x2D98560 Offset: 0x2D98560 VA: 0x2D98560
	public static bool DontDestroy() { }

	// RVA: 0x2D985AC Offset: 0x2D985AC VA: 0x2D985AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D987D0 Offset: 0x2D987D0 VA: 0x2D987D0 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x2D9B1D4 Offset: 0x2D9B1D4 VA: 0x2D9B1D4 Slot: 65
	protected override void OnMapOffsetUpdateCallBack() { }

	// RVA: 0x2D9A994 Offset: 0x2D9A994 VA: 0x2D9A994
	private void InitAirLine() { }

	// RVA: 0x2D9B2C4 Offset: 0x2D9B2C4 VA: 0x2D9B2C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D99908 Offset: 0x2D99908 VA: 0x2D99908
	private void InitUIParams() { }

	// RVA: 0x2D99984 Offset: 0x2D99984 VA: 0x2D99984
	private void InitUIElements() { }

	// RVA: 0x2D9D284 Offset: 0x2D9D284 VA: 0x2D9D284 Slot: 57
	protected override void RegisterEvents() { }

	// RVA: 0x2D9E8B4 Offset: 0x2D9E8B4 VA: 0x2D9E8B4
	public void UpdateFloatingLandMapCenter(Vector3 pos) { }

	// RVA: 0x2D9E94C Offset: 0x2D9E94C VA: 0x2D9E94C
	public Vector3 GetFloatingLandMapCenter() { }

	// RVA: 0x2D9E9B0 Offset: 0x2D9E9B0 VA: 0x2D9E9B0
	public Vector3 FloatingLandProjectToWorldOffset(Vector2 pos2D) { }

	// RVA: 0x2D9EAC8 Offset: 0x2D9EAC8 VA: 0x2D9EAC8
	public Vector2 ProjectToFloatingLandMapOffsetUnlimited(Vector2 pos2D) { }

	// RVA: 0x2D9EBCC Offset: 0x2D9EBCC VA: 0x2D9EBCC
	private void RefreshFloatingLandMap(RefreshFloatingLandMapContext ctx) { }

	// RVA: 0x2D99770 Offset: 0x2D99770 VA: 0x2D99770
	private void RefreshPlayerArrow() { }

	// RVA: 0x2D9F648 Offset: 0x2D9F648 VA: 0x2D9F648
	private void UpdateFloatingLandArrow() { }

	// RVA: 0x2D9F9A0 Offset: 0x2D9F9A0 VA: 0x2D9F9A0
	public bool TryCheckClickIIVTeleportDoor(Vector3 position, out Vector3 transformPos) { }

	// RVA: 0x2D9FD20 Offset: 0x2D9FD20 VA: 0x2D9FD20
	private void OnIIVTeleportDoorChanged(GEvent data) { }

	// RVA: 0x2D981C0 Offset: 0x2D981C0 VA: 0x2D981C0
	public bool IsFloatingLandMap() { }

	// RVA: 0x2DA0020 Offset: 0x2DA0020 VA: 0x2DA0020
	public void UpdateFloatingLandTeamMapMark(uint playerIDInt, int teamIndex, uint posType, bool hasMark, short posX, short posY, Vector3 realPos) { }

	// RVA: 0x2DA0598 Offset: 0x2DA0598 VA: 0x2DA0598
	private void UpdateFloatingLandLocalMark(uint posType, Vector3 realPos) { }

	// RVA: 0x2DA09A8 Offset: 0x2DA09A8 VA: 0x2DA09A8
	private void UpdateBigMapGuideToMark() { }

	// RVA: 0x2DA0FE0 Offset: 0x2DA0FE0 VA: 0x2DA0FE0
	public void FloatingLandLocalMark() { }

	// RVA: 0x2DA10E4 Offset: 0x2DA10E4 VA: 0x2DA10E4
	private void OnShowAirLine(BigMapShowAirLineContext ctx) { }

	// RVA: 0x2DA1444 Offset: 0x2DA1444 VA: 0x2DA1444
	private void OnUIChangeFromWaitingToBattle() { }

	// RVA: 0x2DA14CC Offset: 0x2DA14CC VA: 0x2DA14CC
	private void OnLocalPlayerRevive() { }

	// RVA: 0x2DA1530 Offset: 0x2DA1530 VA: 0x2DA1530
	private void OnQuitRevive(uint playerId) { }

	// RVA: 0x2DA17D0 Offset: 0x2DA17D0 VA: 0x2DA17D0
	private void OnRevivePosSyncLocalPlayer(FaterandomRevivePosSyncLocalplayerContext ctx) { }

	// RVA: 0x2DA1840 Offset: 0x2DA1840 VA: 0x2DA1840
	private void OnReviveSend() { }

	// RVA: 0x2DA18A0 Offset: 0x2DA18A0 VA: 0x2DA18A0
	private void DisableReviveSend() { }

	// RVA: 0x2DA1668 Offset: 0x2DA1668 VA: 0x2DA1668
	private void FateRandomCloseCountDown() { }

	// RVA: 0x2DA1AE0 Offset: 0x2DA1AE0 VA: 0x2DA1AE0
	private void OnPlayerKnockDown(PlayerKnockdownContext ctx) { }

	// RVA: 0x2DA1C24 Offset: 0x2DA1C24 VA: 0x2DA1C24
	private bool CheckCanEscape() { }

	// RVA: 0x2DA1CA0 Offset: 0x2DA1CA0 VA: 0x2DA1CA0
	private void OnFateRandomStartFight() { }

	// RVA: 0x2DA1D3C Offset: 0x2DA1D3C VA: 0x2DA1D3C
	private void ShowFateRandomTeamZone(UiFaterandomShowTeamBornPointsContext ctx) { }

	// RVA: 0x2DA1DB8 Offset: 0x2DA1DB8 VA: 0x2DA1DB8
	private void ShowCloseBigMapTutorial() { }

	// RVA: 0x2DA1EE0 Offset: 0x2DA1EE0 VA: 0x2DA1EE0
	private void ShowHippoCrisisTutorialBigMapTutorial(bool b) { }

	// RVA: 0x2DA2010 Offset: 0x2DA2010 VA: 0x2DA2010
	private void OnAddDetector(DetectorMapObjectModel ctx) { }

	// RVA: 0x2DA2154 Offset: 0x2DA2154 VA: 0x2DA2154
	public void OnUsingHotPursuit(List<uint> posList, float radius, uint playerId, float endTime, bool needTween = false) { }

	// RVA: 0x2DA2208 Offset: 0x2DA2208 VA: 0x2DA2208
	public void OnUsingTelescope(Vector3 pos, float radius, uint playerId, float endTime) { }

	// RVA: 0x2DA22D8 Offset: 0x2DA22D8 VA: 0x2DA22D8 Slot: 58
	protected override void UnRegisterEvents() { }

	// RVA: 0x2D9CA80 Offset: 0x2D9CA80 VA: 0x2D9CA80
	private void ShowRankingGameTips() { }

	// RVA: 0x2DA2E44 Offset: 0x2DA2E44 VA: 0x2DA2E44
	private bool OnEscapeClick() { }

	// RVA: 0x2DA2EB8 Offset: 0x2DA2EB8 VA: 0x2DA2EB8
	private void OnBtnSwitchToggleClick() { }

	// RVA: 0x2DA2FB0 Offset: 0x2DA2FB0 VA: 0x2DA2FB0
	private void OnBtnMarkSelfClick() { }

	// RVA: 0x2D9F37C Offset: 0x2D9F37C VA: 0x2D9F37C
	private void DeleteMark() { }

	// RVA: 0x2DA5164 Offset: 0x2DA5164 VA: 0x2DA5164
	private void OnBtnDeleteMarkClick() { }

	// RVA: 0x2DA51C4 Offset: 0x2DA51C4 VA: 0x2DA51C4
	private void OnBtnZoomInClick() { }

	// RVA: 0x2DA52A0 Offset: 0x2DA52A0 VA: 0x2DA52A0
	private void OnBtnZoomOutClick() { }

	// RVA: 0x2D9A6F8 Offset: 0x2D9A6F8 VA: 0x2D9A6F8
	private void OnSliderChange() { }

	// RVA: 0x2DA537C Offset: 0x2DA537C VA: 0x2DA537C
	public void RefreshNewTagWhenSliderChange() { }

	// RVA: 0x2D9F2C8 Offset: 0x2D9F2C8 VA: 0x2D9F2C8
	public void SetMapScale(float scale) { }

	// RVA: 0x2DA5444 Offset: 0x2DA5444 VA: 0x2DA5444
	public bool GetBigMapActive() { }

	// RVA: 0x2DA54B8 Offset: 0x2DA54B8 VA: 0x2DA54B8
	public void SetBigMapActive(bool b) { }

	// RVA: 0x2DA60CC Offset: 0x2DA60CC VA: 0x2DA60CC
	public void RefreshAdminAbuseKillEventBigMapInfo(COGOBFBPKKN eventData) { }

	// RVA: 0x2DA61B8 Offset: 0x2DA61B8 VA: 0x2DA61B8
	public void SetBigMapTips(string key = "") { }

	// RVA: 0x2DA629C Offset: 0x2DA629C VA: 0x2DA629C
	private void SetLeftInputCheckDisableInputInfo(int fingIndex, Vector2 rawPosition) { }

	// RVA: 0x2DA641C Offset: 0x2DA641C VA: 0x2DA641C
	private void SetLeftInputCheckDisableInput(bool b) { }

	// RVA: 0x2DA656C Offset: 0x2DA656C VA: 0x2DA656C
	private void SetRightInputCheckUpperPanel(bool b) { }

	// RVA: 0x2DA66FC Offset: 0x2DA66FC VA: 0x2DA66FC
	private bool UseLeftTopMapInfo() { }

	// RVA: 0x2DA2C04 Offset: 0x2DA2C04 VA: 0x2DA2C04
	private GameObject RefreshRankingContainer() { }

	// RVA: 0x2DA67BC Offset: 0x2DA67BC VA: 0x2DA67BC
	private void RefreshLabel() { }

	// RVA: 0x2DA6958 Offset: 0x2DA6958 VA: 0x2DA6958
	private void OnUpdateMapTexture(UiUpdateMapTextureContext ctx) { }

	// RVA: 0x2D9CF58 Offset: 0x2D9CF58 VA: 0x2D9CF58
	public void ChangeToDefaultMapTexture() { }

	[IteratorStateMachine]
	// RVA: 0x2DA69F4 Offset: 0x2DA69F4 VA: 0x2DA69F4
	private IEnumerator ShowSafeZoneTutorialLater() { }

	// RVA: 0x2DA6AA0 Offset: 0x2DA6AA0 VA: 0x2DA6AA0
	private void UpdateSideGameMissionTabsWhenOpenMap() { }

	// RVA: 0x2DA58B0 Offset: 0x2DA58B0 VA: 0x2DA58B0
	private void OnShowMap() { }

	// RVA: 0x2DA5DAC Offset: 0x2DA5DAC VA: 0x2DA5DAC
	private void OnHideMap() { }

	// RVA: 0x2DA199C Offset: 0x2DA199C VA: 0x2DA199C
	private void OnBtnCloseClick() { }

	// RVA: 0x2DA7678 Offset: 0x2DA7678 VA: 0x2DA7678 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2DA6C08 Offset: 0x2DA6C08 VA: 0x2DA6C08
	private void ShowTutorialMapClose() { }

	// RVA: 0x2DA7B00 Offset: 0x2DA7B00 VA: 0x2DA7B00
	private void ShowedMapCloseTuto() { }

	// RVA: 0x2DA79F0 Offset: 0x2DA79F0 VA: 0x2DA79F0
	private bool IsTutorialMapCloseAvailable() { }

	// RVA: 0x2DA7C0C Offset: 0x2DA7C0C VA: 0x2DA7C0C
	private void OnBtnReviveFateRandom() { }

	// RVA: 0x2DA7CF8 Offset: 0x2DA7CF8 VA: 0x2DA7CF8
	private void OnBtnRevive() { }

	// RVA: 0x2DA8210 Offset: 0x2DA8210 VA: 0x2DA8210
	private void OnBtnQuitRevive() { }

	// RVA: 0x2DA7F9C Offset: 0x2DA7F9C VA: 0x2DA7F9C
	private bool IsOutsideSafeZone(Vector3 pos, bool project) { }

	// RVA: 0x2DA8144 Offset: 0x2DA8144 VA: 0x2DA8144
	private void WarnInvalidRevivePos() { }

	// RVA: 0x2DA8368 Offset: 0x2DA8368 VA: 0x2DA8368
	private void OnFateRandomCountDownFinished() { }

	// RVA: 0x2DA83C0 Offset: 0x2DA83C0 VA: 0x2DA83C0
	private void OnCountDownFinished() { }

	// RVA: 0x2D9C5CC Offset: 0x2D9C5CC VA: 0x2D9C5CC
	private void StopReviveCoundDownSound() { }

	// RVA: 0x2DA85EC Offset: 0x2DA85EC VA: 0x2DA85EC Slot: 66
	protected virtual void OnEnable() { }

	// RVA: 0x2DA8990 Offset: 0x2DA8990 VA: 0x2DA8990 Slot: 67
	protected virtual void OnDisable() { }

	// RVA: 0x2DA8D9C Offset: 0x2DA8D9C VA: 0x2DA8D9C
	private void OnAddLocalPlayer() { }

	// RVA: 0x2DA8E98 Offset: 0x2DA8E98 VA: 0x2DA8E98
	public bool AddMarkOnMap(LeanFinger finger, bool checkWithinSafeZone, DJPPHMNBDGN levelObjectType, bool useObjectPos, Vector3 fixedObjectPos, uint levelObjectID, bool clickedBloodmoonCircle = false) { }

	// RVA: 0x2DA9378 Offset: 0x2DA9378 VA: 0x2DA9378
	public bool AddMarkOnMapWithLocalPosition(Vector3 mapLocalPosition, DJPPHMNBDGN levelObjectType, uint levelObjectID, bool ignoreCD = false, bool needSendChat = true, bool completeBRTutorialTask = true, bool clickedBloodmoonCircle = false) { }

	// RVA: 0x2DA3AA8 Offset: 0x2DA3AA8 VA: 0x2DA3AA8
	private void CompleteBRTutorialMapMarkTask(ODCBFLLAEKD markPointType) { }

	// RVA: 0x2DAA2E4 Offset: 0x2DAA2E4 VA: 0x2DAA2E4
	private void ShowMarkDetailPop(ODCBFLLAEKD type, uint levelId) { }

	// RVA: 0x2DAA500 Offset: 0x2DAA500 VA: 0x2DAA500
	private void OnShowScenesForCabinePhase() { }

	// RVA: 0x2DA3640 Offset: 0x2DA3640 VA: 0x2DA3640
	private void UpdateLocalMark(Vector3 p, uint posType, Vector3 realPos, bool isReSetY = true, uint levelObjectID = 0, bool needSendChat = true, bool playMarkSound = true) { }

	// RVA: 0x2DAC258 Offset: 0x2DAC258 VA: 0x2DAC258
	private void ShowCabinWaitingLocalMark(Player player, Vector3 realPos, uint posType, bool playMarkSound) { }

	// RVA: 0x2DAC55C Offset: 0x2DAC55C VA: 0x2DAC55C
	private void UpdateLocalAssistMark(Vector3 realPos, uint posType) { }

	// RVA: 0x2DAC770 Offset: 0x2DAC770 VA: 0x2DAC770
	private void OnAssistantMarkRemoved(uint markPlayerID, int markTeamIndex) { }

	// RVA: 0x2DAC924 Offset: 0x2DAC924 VA: 0x2DAC924
	private void OnAddLocalAssistantMark(UiHudAddLocalAssistantMarkContext ctx) { }

	// RVA: 0x2DAD18C Offset: 0x2DAD18C VA: 0x2DAD18C
	internal void AddLocalAutoEnemyMark(Vector3 position, uint targetID, uint sequence) { }

	// RVA: 0x2DA34A0 Offset: 0x2DA34A0 VA: 0x2DA34A0
	public void RemoveMarkOnMap() { }

	// RVA: 0x2DAD498 Offset: 0x2DAD498 VA: 0x2DAD498 Slot: 61
	protected override void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x2DAD580 Offset: 0x2DAD580 VA: 0x2DAD580
	private bool CanCreatePlayerMeteoriteAirdropMark(Vector3 markerPosition, out uint objectID) { }

	// RVA: 0x2DAD8F4 Offset: 0x2DAD8F4 VA: 0x2DAD8F4
	private uint NormalizePlayerMeteoriteAirdropMark(uint posType, Vector3 position, out uint objectID) { }

	// RVA: 0x2DAD9D4 Offset: 0x2DAD9D4 VA: 0x2DAD9D4
	public void SyncTeammateMapMark(UiSyncteammatemarkContext ctx) { }

	// RVA: 0x2DAE6B4 Offset: 0x2DAE6B4 VA: 0x2DAE6B4
	private bool TryResolveWL26OccupyAirdropMark(Vector3 position, out uint objectID) { }

	// RVA: 0x2DAE920 Offset: 0x2DAE920 VA: 0x2DAE920
	private static bool TryResolveRiftPassageMapMark(Vector3 position, out uint pairID) { }

	// RVA: 0x2DABC70 Offset: 0x2DABC70 VA: 0x2DABC70
	private Vector3 ShowAssistantMarkForMapMarkSelf(Player targetPlayer, Vector3 realPos, uint posType = 0, uint levelObjectID = 0, bool needSendChat = true, bool playMarkSound = true) { }

	// RVA: 0x2DAA678 Offset: 0x2DAA678 VA: 0x2DAA678
	private Vector3 ShowAssistantMarkForMapMark(Player targetPlayer, float posX, float posY, uint posType = 0, uint levelObjectID = 0, bool needSendChat = true, bool playMarkSound = true) { }

	// RVA: 0x2DAF0BC Offset: 0x2DAF0BC VA: 0x2DAF0BC
	private static bool TryGetMapMarkObjectType(uint posType, out DJPPHMNBDGN objectType) { }

	// RVA: 0x2DAEAA8 Offset: 0x2DAEAA8 VA: 0x2DAEAA8
	private bool TryGetMapMarkObjectOriginPos(uint posType, uint levelObjectID, Vector3 clickWorldPos, out Vector3 position) { }

	// RVA: 0x2DAF230 Offset: 0x2DAF230 VA: 0x2DAF230
	private static bool TryGetNearestPositionXZ(List<Vector3> positions, Vector3 clickWorldPos, out Vector3 position) { }

	// RVA: 0x2DAEE60 Offset: 0x2DAEE60 VA: 0x2DAEE60
	private bool TryGetReviveBoxPosition(uint levelObjectID, out Vector3 position) { }

	// RVA: 0x2DAF054 Offset: 0x2DAF054 VA: 0x2DAF054
	private bool IsTechBuildLevelobject(uint type) { }

	// RVA: 0x2DABE4C Offset: 0x2DABE4C VA: 0x2DABE4C
	private Vector3 ShowObserverMarkForMapMark(GDKBIHNOKBH targetObserver, float posX, float posY, uint posType = 0, bool needSendChat = true, bool playMarkSound = true, uint levelObjectID = 0) { }

	// RVA: 0x2DAD27C Offset: 0x2DAD27C VA: 0x2DAD27C
	private void RemoveAssistantMarkForMapMark(Player targetPlayer) { }

	// RVA: 0x2DAD3A4 Offset: 0x2DAD3A4 VA: 0x2DAD3A4
	private void RemoveObserverMarkForMapMark(HMGPJFPFGNN targetObserverID) { }

	// RVA: 0x2DAF3E8 Offset: 0x2DAF3E8 VA: 0x2DAF3E8
	private void OnTeamInfoGet(UiSyncteaminfoContext ctx) { }

	// RVA: 0x2DAFB18 Offset: 0x2DAFB18 VA: 0x2DAFB18
	private void OnLocalTeamChange(Player.PNMKAFJOPBC msg) { }

	// RVA: 0x2DAFCBC Offset: 0x2DAFCBC VA: 0x2DAFCBC
	private void RefreshMarksForLocalTeamChanged(List<FFHIKBLJNPL> teamMateList) { }

	// RVA: 0x2DB03D8 Offset: 0x2DB03D8 VA: 0x2DB03D8
	private void SyncTeamateState(HudMapSyncTeammatestateContext ctx) { }

	// RVA: 0x2DA3BB8 Offset: 0x2DA3BB8 VA: 0x2DA3BB8
	private void SendMapMarkChangedByMarkSelf(bool playMarkSound = true) { }

	[IDTag(0)]
	// RVA: 0x2DA41B4 Offset: 0x2DA41B4 VA: 0x2DA41B4
	private void SendMapMarkChanged(Vector3 realPos, bool isDel, ODCBFLLAEKD pointType = 0, uint levelObjectID = 0, bool playMarkSound = true) { }

	[IDTag(1)]
	// RVA: 0x2DACA24 Offset: 0x2DACA24 VA: 0x2DACA24
	private void SendMapMarkChanged(Vector3 localPos, uint posType, bool playMarkSound = true, uint autoEnemyTargetID = 0, uint markSequence = 0) { }

	// RVA: 0x2DB05B8 Offset: 0x2DB05B8 VA: 0x2DB05B8
	private bool IgnoreEvents(LeanFinger finger) { }

	// RVA: 0x2DB06A4 Offset: 0x2DB06A4 VA: 0x2DB06A4
	private static bool TapDuringLocalPlayerNotFound(out bool localObserverMarkInCD, out float localObserverMarkLastTime) { }

	// RVA: 0x2DB08E4 Offset: 0x2DB08E4 VA: 0x2DB08E4
	private static bool TryFindMarkedObjectWithPoint(UIMapContentController mapContentCtrl, UIBigMapController bigMapCtrl, Vector3 worldPoint, out Vector3 objectPos, out DJPPHMNBDGN clickObjectType, ref uint levelObjectID, out bool isBloodmoonCircle) { }

	// RVA: 0x2DB0FE8 Offset: 0x2DB0FE8 VA: 0x2DB0FE8
	private void TapDuringDefaultMode(LeanFinger finger) { }

	// RVA: 0x2DB1A18 Offset: 0x2DB1A18 VA: 0x2DB1A18
	public void SimulateTapDuringDefaultMode(Vector3 mapPanelLocalPos) { }

	// RVA: 0x2DB1E3C Offset: 0x2DB1E3C VA: 0x2DB1E3C
	public void OnTap(LeanFinger finger) { }

	// RVA: 0x2DB3514 Offset: 0x2DB3514 VA: 0x2DB3514
	private bool CheckSafeZoneChoosePosValid(Vector3 pos) { }

	// RVA: 0x2DB1600 Offset: 0x2DB1600 VA: 0x2DB1600
	private bool AddFateRandomReviveMark(LeanFinger finger) { }

	// RVA: 0x2DB372C Offset: 0x2DB372C VA: 0x2DB372C
	private void SendFateRandomReviveMarkPosToServer(Vector3 pos) { }

	// RVA: 0x2DB3854 Offset: 0x2DB3854 VA: 0x2DB3854
	public void FingerSet(LeanFinger finger) { }

	// RVA: 0x2DB39B4 Offset: 0x2DB39B4 VA: 0x2DB39B4
	public void OnGesture(List<LeanFinger> fingers) { }

	// RVA: 0x2DB42B8 Offset: 0x2DB42B8 VA: 0x2DB42B8
	private void OnFingerDown(LeanFinger finger) { }

	// RVA: 0x2DB41E0 Offset: 0x2DB41E0 VA: 0x2DB41E0
	public void FingerDown(LeanFinger finger) { }

	// RVA: 0x2D99680 Offset: 0x2D99680 VA: 0x2D99680
	private void CancelDelayedBigMapGC() { }

	// RVA: 0x2DB4A60 Offset: 0x2DB4A60 VA: 0x2DB4A60
	private bool TryDelayBigMapGC() { }

	// RVA: 0x2DB4BBC Offset: 0x2DB4BBC VA: 0x2DB4BBC
	private void ScheduleDelayedBigMapGC(ulong currentTime) { }

	// RVA: 0x2DB4DA4 Offset: 0x2DB4DA4 VA: 0x2DB4DA4
	private void OnDelayedBigMapGC() { }

	// RVA: 0x2DB4E8C Offset: 0x2DB4E8C VA: 0x2DB4E8C
	private void OnEnableBigMap(GEvent eventData) { }

	// RVA: 0x2DB5290 Offset: 0x2DB5290 VA: 0x2DB5290
	private void InitCatapultIconForDebugUsageLegacy() { }

	// RVA: 0x2DB55F0 Offset: 0x2DB55F0 VA: 0x2DB55F0
	private List<CHJDJHMPOJG> GetUsingWeaponsList(List<int> unUsedList) { }

	// RVA: 0x2DB5AE8 Offset: 0x2DB5AE8 VA: 0x2DB5AE8
	private void UpdateUIForCurrentAttachments(UiGetUnuseditemInfoContext ctx) { }

	[IDTag(0)]
	// RVA: 0x2DA9008 Offset: 0x2DA9008 VA: 0x2DA9008
	private bool IsMapTouched(LeanFinger fingerInfo) { }

	[IDTag(1)]
	// RVA: 0x2DB5B70 Offset: 0x2DB5B70 VA: 0x2DB5B70
	private bool IsMapTouched(Vector2 pos) { }

	// RVA: 0x2DA9130 Offset: 0x2DA9130 VA: 0x2DA9130
	private Vector3 ScreenToLocalPosition(Vector2 pos) { }

	// RVA: 0x2DB5C30 Offset: 0x2DB5C30 VA: 0x2DB5C30
	private void Update() { }

	// RVA: 0x2DB5EA0 Offset: 0x2DB5EA0 VA: 0x2DB5EA0
	private void UpdateRevivePointLeftTime(int leftTime) { }

	// RVA: 0x2DB605C Offset: 0x2DB605C VA: 0x2DB605C
	private void OnLocalPlayerJSGhostKindChanged(int kind) { }

	// RVA: 0x2DB61E0 Offset: 0x2DB61E0 VA: 0x2DB61E0 Slot: 59
	internal override void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x2DB6444 Offset: 0x2DB6444 VA: 0x2DB6444
	private void OnJumpActionEnter(int data, int data2) { }

	// RVA: 0x2DB6508 Offset: 0x2DB6508 VA: 0x2DB6508
	private void OnJumpActionEnd() { }

	// RVA: 0x2DB657C Offset: 0x2DB657C VA: 0x2DB657C
	private void OnMatchEnd() { }

	// RVA: 0x2DB6654 Offset: 0x2DB6654 VA: 0x2DB6654
	private void OnShowIconToggle(int data0, bool data1) { }

	// RVA: 0x2DB6798 Offset: 0x2DB6798 VA: 0x2DB6798
	private void OnRevivePointEndTimeRefresh(float value) { }

	// RVA: 0x2DB6830 Offset: 0x2DB6830 VA: 0x2DB6830
	private void OnSceneEditUpdateBigMapIconDesc(UiHudSceneeditUpdatebigmapicondescContext ctx) { }

	// RVA: 0x2DB6910 Offset: 0x2DB6910 VA: 0x2DB6910
	private void OnSceneEditAddObj(uint itemID) { }

	// RVA: 0x2DB6974 Offset: 0x2DB6974 VA: 0x2DB6974
	private void OnSceneEditRemoveObj(uint itemID) { }

	// RVA: 0x2DB6C54 Offset: 0x2DB6C54 VA: 0x2DB6C54
	private void SortSceneEditItemIconDesc() { }

	// RVA: 0x2DB6CB0 Offset: 0x2DB6CB0 VA: 0x2DB6CB0
	private void OnWorkShopSceneRefresh(UiHudSceneeditSceneRefreshContext ctx) { }

	// RVA: 0x2DB6F1C Offset: 0x2DB6F1C VA: 0x2DB6F1C
	private void OnBtnToggleShopIcon() { }

	// RVA: 0x2DB70C8 Offset: 0x2DB70C8 VA: 0x2DB70C8
	private void OnBtnToggleAirLine() { }

	// RVA: 0x2DB7420 Offset: 0x2DB7420 VA: 0x2DB7420
	private void OnBtnToggleRevivePointIcon() { }

	// RVA: 0x2DB7518 Offset: 0x2DB7518 VA: 0x2DB7518
	public void ActiveWereWolvesTip(bool isWolf) { }

	// RVA: 0x2DB757C Offset: 0x2DB757C VA: 0x2DB757C
	private void ShowRadarInfo(uint objID) { }

	// RVA: 0x2DB8050 Offset: 0x2DB8050 VA: 0x2DB8050
	private void ShowRadarSelectGuide() { }

	// RVA: 0x2DB77F4 Offset: 0x2DB77F4 VA: 0x2DB77F4
	public void RefreshRadarInfo(uint radarID) { }

	// RVA: 0x2DA74C4 Offset: 0x2DA74C4 VA: 0x2DA74C4
	private void HideHotPursuitTween() { }

	// RVA: 0x2DA735C Offset: 0x2DA735C VA: 0x2DA735C
	private void HideRadarInfo() { }

	// RVA: 0x2DB83C4 Offset: 0x2DB83C4 VA: 0x2DB83C4
	private void OnBtnRadarClick() { }

	// RVA: 0x2DB8758 Offset: 0x2DB8758 VA: 0x2DB8758
	private void OnBtnRadarRefreshClick() { }

	// RVA: 0x2DB89A0 Offset: 0x2DB89A0 VA: 0x2DB89A0
	private void OnRadarRefresh(uint radarID, uint optType) { }

	// RVA: 0x2DB8A20 Offset: 0x2DB8A20 VA: 0x2DB8A20
	public bool NeedShowOpenTip() { }

	// RVA: 0x2DB8B64 Offset: 0x2DB8B64 VA: 0x2DB8B64
	public bool CanOpen() { }

	// RVA: 0x2DB8BC4 Offset: 0x2DB8BC4 VA: 0x2DB8BC4
	private void OnSelectMetropolisAreaOnMap(uint areaid, bool selected) { }

	// RVA: 0x2DB8C50 Offset: 0x2DB8C50 VA: 0x2DB8C50
	public void TrackMetropolisArea(uint areaID) { }

	// RVA: 0x2DB8CC4 Offset: 0x2DB8CC4 VA: 0x2DB8CC4
	public void OnBeVehicleScan(UiVehicleChipScanByEnemyContext ctx) { }

	// RVA: 0x2DB8ED0 Offset: 0x2DB8ED0 VA: 0x2DB8ED0
	private void OnVehicleDriverScan(UiVehicleChipScanDriverShowRangeInMapContext ctx) { }

	// RVA: 0x2DB90D0 Offset: 0x2DB90D0 VA: 0x2DB90D0
	public void InitBigMapByUGCArea(float scale, Vector3 center) { }

	// RVA: 0x2DB9188 Offset: 0x2DB9188 VA: 0x2DB9188
	public void InitHippoCrisisBigMap() { }

	// RVA: 0x2DB939C Offset: 0x2DB939C VA: 0x2DB939C
	private void OnMapLegendChange(string key, bool value) { }

	// RVA: 0x2DB95F8 Offset: 0x2DB95F8 VA: 0x2DB95F8
	public void ShowCabinMapObj(DPGEENFOMDH info) { }

	// RVA: 0x2DB9664 Offset: 0x2DB9664 VA: 0x2DB9664
	public bool IsUsingSafeZoneChoose() { }

	// RVA: 0x2DB9718 Offset: 0x2DB9718 VA: 0x2DB9718 Slot: 63
	public override float GetMapScale() { }

	// RVA: 0x2DB9780 Offset: 0x2DB9780 VA: 0x2DB9780
	public void CloseBigMap() { }

	// RVA: 0x2DB97E0 Offset: 0x2DB97E0 VA: 0x2DB97E0
	private void OnAstrolGatePreparationCancelByMove() { }

	// RVA: 0x2DB985C Offset: 0x2DB985C VA: 0x2DB985C
	private void PlaySharedEnterInteractionModeVfx() { }

	// RVA: 0x2D9ADE0 Offset: 0x2D9ADE0 VA: 0x2D9ADE0
	private void HideSharedEnterInteractionModeVfx() { }

	// RVA: 0x2DB9920 Offset: 0x2DB9920 VA: 0x2DB9920
	private void PlayBomberMakerEnterInteractionModeVfx(bool value) { }

	// RVA: 0x2DB9A14 Offset: 0x2DB9A14 VA: 0x2DB9A14
	private void HideBomberMakerEnterInteractionModeVfx() { }

	// RVA: 0x2DB9ABC Offset: 0x2DB9ABC VA: 0x2DB9ABC
	private void OnTeamScanChange(int value) { }

	// RVA: 0x2DB9BF4 Offset: 0x2DB9BF4 VA: 0x2DB9BF4
	private void ShowAllKindsOfGamePlayTips() { }

	// RVA: 0x2D9C6A0 Offset: 0x2D9C6A0 VA: 0x2D9C6A0
	private void HideAllKindsOfGamePlayTips(bool cleanupOnDestroy) { }

	// RVA: 0x2D9C714 Offset: 0x2D9C714 VA: 0x2D9C714
	private void ResetGamePlayTipsRelatedFields() { }

	// RVA: 0x2DBA374 Offset: 0x2DBA374 VA: 0x2DBA374
	private void ShowSFRoleplayTip() { }

	// RVA: 0x2DBA858 Offset: 0x2DBA858 VA: 0x2DBA858
	private void HideSFRoleplayTip() { }

	// RVA: 0x2DBA0BC Offset: 0x2DBA0BC VA: 0x2DBA0BC
	private void ChangeShowLotusLampOpenEffect(bool state) { }

	// RVA: 0x2DBA6E0 Offset: 0x2DBA6E0 VA: 0x2DBA6E0
	private void HideDiwali25GPCabinTip(bool needHideWeakEffect = false) { }

	// RVA: 0x2DB9CBC Offset: 0x2DB9CBC VA: 0x2DB9CBC
	private void ShowNormalCabinGameplayTip() { }

	// RVA: 0x2DBAB74 Offset: 0x2DBAB74 VA: 0x2DBAB74
	private ResourceID GetCurrentShowGameplayTipRes() { }

	// RVA: 0x2DBA9F8 Offset: 0x2DBA9F8 VA: 0x2DBA9F8
	private void HideNormalGameplayTip() { }

	// RVA: 0x2DBAAB0 Offset: 0x2DBAAB0 VA: 0x2DBAAB0
	private void ResetNormalGameplayTipFields() { }

	// RVA: 0x2DBB1E0 Offset: 0x2DBB1E0 VA: 0x2DBB1E0
	private void RemoveShowObj() { }

	// RVA: 0x2DBB328 Offset: 0x2DBB328 VA: 0x2DBB328
	private void OnMissionVaultStarted(float markRange) { }

	// RVA: 0x2DA6D38 Offset: 0x2DA6D38 VA: 0x2DA6D38
	private void RefreshBigmapEventTimeNodeInfoVisibility() { }

	// RVA: 0x2DBB39C Offset: 0x2DBB39C VA: 0x2DBB39C
	private void ShowBigmapEventTimeNodeInfo() { }

	// RVA: 0x2DBB7F8 Offset: 0x2DBB7F8 VA: 0x2DBB7F8
	private void OnTimelineEventTypeClick(BigmapEventTimeNodeClickContext context) { }

	// RVA: 0x2DA7594 Offset: 0x2DA7594 VA: 0x2DA7594
	private void HideBigmapEventTimeNodeInfo() { }

	// RVA: 0x2D9C788 Offset: 0x2D9C788 VA: 0x2D9C788
	private void CloseBigmapEventTimeNodeInfo() { }

	// RVA: 0x2DBB910 Offset: 0x2DBB910 VA: 0x2DBB910
	private void GotoInteractionMode(EBigMapInteractionMode interactionMode) { }

	// RVA: 0x2DBB998 Offset: 0x2DBB998 VA: 0x2DBB998
	private void IgnoreTapEventsOnInteractionModeEnter(EBigMapInteractionMode interactionMode) { }

	// RVA: 0x2DA6E94 Offset: 0x2DA6E94 VA: 0x2DA6E94
	private void EnterInteractionMode(EBigMapInteractionMode interactionMode) { }

	// RVA: 0x2DA70C8 Offset: 0x2DA70C8 VA: 0x2DA70C8
	private void ExitInteractionMode(EBigMapInteractionMode interactionMode) { }

	// RVA: 0x2DB5FE0 Offset: 0x2DB5FE0 VA: 0x2DB5FE0
	private void UpdateDuringInteractionMode(EBigMapInteractionMode interactionMode) { }

	// RVA: 0x2DBBAD4 Offset: 0x2DBBAD4 VA: 0x2DBBAD4
	private void OnDefaultInteractionModeEnter() { }

	// RVA: 0x2DBDFA8 Offset: 0x2DBDFA8 VA: 0x2DBDFA8
	private void OnDefaultInteractionModeExit() { }

	// RVA: 0x2DB8168 Offset: 0x2DB8168 VA: 0x2DB8168
	private void RefreshMarkBtnByPlayerState() { }

	// RVA: 0x2DBFA74 Offset: 0x2DBFA74 VA: 0x2DBFA74
	private void HideDefaultMarkButtons() { }

	// RVA: 0x2DBFCF8 Offset: 0x2DBFCF8 VA: 0x2DBFCF8
	private void SetupReviveRelatedContentBigHeadMode() { }

	// RVA: 0x2DBFED4 Offset: 0x2DBFED4 VA: 0x2DBFED4
	private void SetupReviveRelatedContentFateRandomMode() { }

	// RVA: 0x2DC0218 Offset: 0x2DC0218 VA: 0x2DC0218
	private void SetupReviveRelatedContentMetropolisMode() { }

	// RVA: 0x2DBF510 Offset: 0x2DBF510 VA: 0x2DBF510
	private void UpdateReviveRelatedBigMapContent() { }

	// RVA: 0x2DBFB58 Offset: 0x2DBFB58 VA: 0x2DBFB58
	private void HideReviveRelatedBigMapContent() { }

	// RVA: 0x2DC0408 Offset: 0x2DC0408 VA: 0x2DC0408
	private void UpdateTelescopeInteractionModeEntrance() { }

	// RVA: 0x2DC0804 Offset: 0x2DC0804 VA: 0x2DC0804
	private void HideTelescopeInteractionModeEntrance() { }

	// RVA: 0x2DC08E0 Offset: 0x2DC08E0 VA: 0x2DC08E0
	private void UpdateRoutePlanningModeEntrance() { }

	// RVA: 0x2DC0B00 Offset: 0x2DC0B00 VA: 0x2DC0B00
	private void HideRoutePlanningModeEntrance() { }

	// RVA: 0x2DBF90C Offset: 0x2DBF90C VA: 0x2DBF90C
	private void UpdateOtherInteractionModesEntrances() { }

	// RVA: 0x2DBFC90 Offset: 0x2DBFC90 VA: 0x2DBFC90
	private void HideOtherInteractionModesEntrances() { }

	// RVA: 0x2DBF9A4 Offset: 0x2DBF9A4 VA: 0x2DBF9A4
	private void OnDefaultInteractionModeEnterShowMapContentView() { }

	// RVA: 0x2DBBC2C Offset: 0x2DBBC2C VA: 0x2DBBC2C
	private void OnTelescopeInteractionModeEnter() { }

	// RVA: 0x2DBE074 Offset: 0x2DBE074 VA: 0x2DBE074
	private void OnTelescopeInteractionModeExit() { }

	// RVA: 0x2DB21A4 Offset: 0x2DB21A4 VA: 0x2DB21A4
	private void TapDuringTelescopeMode(Vector3 pos) { }

	// RVA: 0x2DC1464 Offset: 0x2DC1464 VA: 0x2DC1464
	private void OnPetSkillTeleScopeChoosePosition() { }

	// RVA: 0x2DC1520 Offset: 0x2DC1520 VA: 0x2DC1520
	private void OnPetSkillTeleScopeCancel() { }

	// RVA: 0x2DC15D4 Offset: 0x2DC15D4 VA: 0x2DC15D4
	private void OnPetSkillTeleScopeConfirm() { }

	// RVA: 0x2D9AB90 Offset: 0x2D9AB90 VA: 0x2D9AB90
	private void SetUseTeleScopeTipsEnable(bool b) { }

	// RVA: 0x2DC1688 Offset: 0x2DC1688 VA: 0x2DC1688
	private void OnTelescopeCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x2DC180C Offset: 0x2DC180C VA: 0x2DC180C
	private LevelAstrolGate GetCurrentAstrolGate() { }

	// RVA: 0x2DBD67C Offset: 0x2DBD67C VA: 0x2DBD67C
	private void OnAstrolGateInteractionModeEnter() { }

	// RVA: 0x2DC1C3C Offset: 0x2DC1C3C VA: 0x2DC1C3C
	private void ShowAstrolGateRangeUIFX() { }

	// RVA: 0x2DC1E18 Offset: 0x2DC1E18 VA: 0x2DC1E18
	private void OnAstrolGateRangeUIFXLoaded(uint uniqueID, ResourceID vfxResID, GameObject instance) { }

	// RVA: 0x2D9C9C0 Offset: 0x2D9C9C0 VA: 0x2D9C9C0
	private void ReleaseAstrolGateRangeUIFX() { }

	// RVA: 0x2DBEDD4 Offset: 0x2DBEDD4 VA: 0x2DBEDD4
	private void OnAstrolGateInteractionModeExit() { }

	// RVA: 0x2DB32D8 Offset: 0x2DB32D8 VA: 0x2DB32D8
	private void TapDuringAstrolGateMode(Vector3 pos) { }

	// RVA: 0x2DC2268 Offset: 0x2DC2268 VA: 0x2DC2268
	private Vector3 ClampMapPosToAstrolGateTeleportRadius(Vector3 mapLocalPos) { }

	// RVA: 0x2DC255C Offset: 0x2DC255C VA: 0x2DC255C
	private void UpdateAstrolGateSelectionState(Vector3 mapLocalPos) { }

	// RVA: 0x2DC29B0 Offset: 0x2DC29B0 VA: 0x2DC29B0
	private void OnMapAstrolGateSelectWndDragDrop(uint type) { }

	// RVA: 0x2DC2FBC Offset: 0x2DC2FBC VA: 0x2DC2FBC
	private void AdjustAstrolGateSelectWnd() { }

	// RVA: 0x2DC18C4 Offset: 0x2DC18C4 VA: 0x2DC18C4
	private void ShowAstrolGateUI(bool showButtons, MLCIFNHNMHB state) { }

	// RVA: 0x2DC28BC Offset: 0x2DC28BC VA: 0x2DC28BC
	private void UpdateAstrolGateTips(MLCIFNHNMHB state) { }

	// RVA: 0x2DC31F4 Offset: 0x2DC31F4 VA: 0x2DC31F4
	public bool TryGetAstrolGateSelectionWorldPos(out Vector3 worldPos) { }

	// RVA: 0x2DC26E4 Offset: 0x2DC26E4 VA: 0x2DC26E4
	private void ShowAstrolGateButtons() { }

	// RVA: 0x2DC2094 Offset: 0x2DC2094 VA: 0x2DC2094
	private void HideAstrolGateUI() { }

	// RVA: 0x2DBDC00 Offset: 0x2DBDC00 VA: 0x2DBDC00
	private void OnAstrolGateTeleportInteractionModeEnter() { }

	// RVA: 0x2DBF0DC Offset: 0x2DBF0DC VA: 0x2DBF0DC
	private void OnAstrolGateTeleportInteractionModeExit() { }

	// RVA: 0x2DC3594 Offset: 0x2DC3594 VA: 0x2DC3594
	private void TryLoadAstrolGateTeleportUIFX(LevelAstrolGate astrolGate) { }

	// RVA: 0x2D9C900 Offset: 0x2D9C900 VA: 0x2D9C900
	private void ReleaseAstrolGateTeleportUIFX() { }

	// RVA: 0x2DC37A8 Offset: 0x2DC37A8 VA: 0x2DC37A8
	private void OnAstrolGateNearEnd(int astrolGateID) { }

	// RVA: 0x2DBBD98 Offset: 0x2DBBD98 VA: 0x2DBBD98
	private void OnChooseSafeZoneInteractionModeEnter() { }

	// RVA: 0x2DBE164 Offset: 0x2DBE164 VA: 0x2DBE164
	private void OnChooseSafeZoneInteractionModeExit() { }

	// RVA: 0x2DBF248 Offset: 0x2DBF248 VA: 0x2DBF248
	private void UpdateChooseSafeZoneInteractionMode() { }

	// RVA: 0x2DB2508 Offset: 0x2DB2508 VA: 0x2DB2508
	private void TapDuringChooseSafeZoneMode(Vector3 mapLocalPosition) { }

	// RVA: 0x2DC38CC Offset: 0x2DC38CC VA: 0x2DC38CC
	private void ShowSafeZoneChooseBtns(uint levelObjectID) { }

	// RVA: 0x2DC3AEC Offset: 0x2DC3AEC VA: 0x2DC3AEC
	private void ShowSafeZoneRange(CDAGNBDNOML data) { }

	// RVA: 0x2DC3CF8 Offset: 0x2DC3CF8 VA: 0x2DC3CF8
	private void SetMapPanelToChooseSafeZoneScale(float scalingFactor) { }

	// RVA: 0x2D9AC98 Offset: 0x2D9AC98 VA: 0x2D9AC98
	private void SetChooseSafeZoneTipsEnable(bool enable) { }

	// RVA: 0x2DC3DD0 Offset: 0x2DC3DD0 VA: 0x2DC3DD0
	private void TryShowSafeZoneControllerTutorial(CDAGNBDNOML data) { }

	[IteratorStateMachine]
	// RVA: 0x2DC3FBC Offset: 0x2DC3FBC VA: 0x2DC3FBC
	private IEnumerator ShowSafeZoneChooseTutorialLater(CDAGNBDNOML data) { }

	// RVA: 0x2DC408C Offset: 0x2DC408C VA: 0x2DC408C
	private void OnSafeZoneChooseCancel() { }

	// RVA: 0x2DC40E4 Offset: 0x2DC40E4 VA: 0x2DC40E4
	private void OnSafeZoneChooseConfirmed() { }

	// RVA: 0x2DBC07C Offset: 0x2DBC07C VA: 0x2DBC07C
	private void OnRoutePlanningInteractionModeEnter() { }

	// RVA: 0x2DBE328 Offset: 0x2DBE328 VA: 0x2DBE328
	private void OnRoutePlanningInteractionModeExit() { }

	// RVA: 0x2DC4308 Offset: 0x2DC4308 VA: 0x2DC4308
	private bool RoutePlanningModeCooldownCheck() { }

	// RVA: 0x2DB28B0 Offset: 0x2DB28B0 VA: 0x2DB28B0
	private void TapDuringRoutePlanningMode(Vector3 mapLocalPosition) { }

	// RVA: 0x2DC4198 Offset: 0x2DC4198 VA: 0x2DC4198
	private void TrySimulateTapAndMarkingOnRoutePlanningExit() { }

	// RVA: 0x2DC4534 Offset: 0x2DC4534 VA: 0x2DC4534
	private void OnRoutePlanningInteractionModeEntryBtnClick() { }

	// RVA: 0x2DC45F8 Offset: 0x2DC45F8 VA: 0x2DC45F8
	private void OnRoutePlanningInteractionModeExitBtnClick() { }

	// RVA: 0x2DC46B4 Offset: 0x2DC46B4 VA: 0x2DC46B4
	private void OnRoutePlanningInteractionRemoveLastBtnClick() { }

	// RVA: 0x2DC47B8 Offset: 0x2DC47B8 VA: 0x2DC47B8
	private void OnRoutePlanningInteractionRemoveAllBtnClick() { }

	// RVA: 0x2DBC1C0 Offset: 0x2DBC1C0 VA: 0x2DBC1C0
	private void OnMapThrowerInteractionModeEnter() { }

	// RVA: 0x2DC49AC Offset: 0x2DC49AC VA: 0x2DC49AC
	private void OnMapThrowerDescItemClick(uint itemIndex) { }

	// RVA: 0x2DC4EC4 Offset: 0x2DC4EC4 VA: 0x2DC4EC4
	private void OnMapThrowerSelectItemClick(Vector3 pos, uint itemIndex) { }

	// RVA: 0x2DB43AC Offset: 0x2DB43AC VA: 0x2DB43AC
	private void FingerDownDuringMapThrower(Vector3 pos) { }

	// RVA: 0x2DC5CBC Offset: 0x2DC5CBC VA: 0x2DC5CBC
	private void OnMapThrowerRecommendBtnClick() { }

	// RVA: 0x2DC4FC4 Offset: 0x2DC4FC4 VA: 0x2DC4FC4
	private void OnMapThrowerConfirmBtnClick() { }

	// RVA: 0x2DC5F98 Offset: 0x2DC5F98 VA: 0x2DC5F98
	private void OnMapThrowerSelectWndDragDrop(uint type) { }

	// RVA: 0x2DBE44C Offset: 0x2DBE44C VA: 0x2DBE44C
	private void OnMapThrowerInteractionModeExit() { }

	// RVA: 0x2DC5418 Offset: 0x2DC5418 VA: 0x2DC5418
	private void AdjustMapThrowerSelectWnd() { }

	// RVA: 0x2DC5668 Offset: 0x2DC5668 VA: 0x2DC5668
	private void UpdateMapThrowerPosition(Vector3 localPos) { }

	// RVA: 0x2DC6894 Offset: 0x2DC6894 VA: 0x2DC6894
	public void ShowMapThrowerSuccessTips(uint itemId) { }

	// RVA: 0x2D9AE88 Offset: 0x2D9AE88 VA: 0x2D9AE88
	private void RefreshMapThrowerBtn(bool showMapThrowerBtn, bool showMapThrowerConfirmBtn) { }

	// RVA: 0x2DC6AF0 Offset: 0x2DC6AF0 VA: 0x2DC6AF0
	private void OnBomberMakerCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x2DC6B58 Offset: 0x2DC6B58 VA: 0x2DC6B58
	private void OnAstrolGateStateSelected(int astrolGateID) { }

	// RVA: 0x2DC0BA8 Offset: 0x2DC0BA8 VA: 0x2DC0BA8
	private void UpdateBomberMakerInteractionModeEntrance() { }

	// RVA: 0x2DC1380 Offset: 0x2DC1380 VA: 0x2DC1380
	private void HideBomberMakerInteractionModeEntrance() { }

	// RVA: 0x2DBCB44 Offset: 0x2DBCB44 VA: 0x2DBCB44
	private void OnBomberMakerInteractionModeEnter() { }

	// RVA: 0x2DBE990 Offset: 0x2DBE990 VA: 0x2DBE990
	private void OnBomberMakerInteractionModeExit() { }

	// RVA: 0x2DB2AFC Offset: 0x2DB2AFC VA: 0x2DB2AFC
	private void TapDuringBomberMakerMode(Vector3 pos) { }

	// RVA: 0x2DC6F2C Offset: 0x2DC6F2C VA: 0x2DC6F2C
	private void OnBomberMakerChoosePosition() { }

	// RVA: 0x2DC6FE8 Offset: 0x2DC6FE8 VA: 0x2DC6FE8
	private void OnBomberMakerConfirm(bool isSuccess) { }

	// RVA: 0x2DC73E4 Offset: 0x2DC73E4 VA: 0x2DC73E4
	private void OnBomberMakerCancel() { }

	// RVA: 0x2DC1090 Offset: 0x2DC1090 VA: 0x2DC1090
	private void UpdateSplitBomberMakerInteractionModeEntrance() { }

	// RVA: 0x2DBD1CC Offset: 0x2DBD1CC VA: 0x2DBD1CC
	private void OnSplitBomberMakerInteractionModeEnter() { }

	// RVA: 0x2DBEB00 Offset: 0x2DBEB00 VA: 0x2DBEB00
	private void OnSplitBomberMakerInteractionModeExit() { }

	// RVA: 0x2DC7840 Offset: 0x2DC7840 VA: 0x2DC7840
	private void ShowSplitBomberMakerOrangeFoxIcon() { }

	// RVA: 0x2DB3234 Offset: 0x2DB3234 VA: 0x2DB3234
	private void TapDuringSplitBomberMakerMode(Vector3 pos) { }

	// RVA: 0x2DC7B14 Offset: 0x2DC7B14 VA: 0x2DC7B14
	private void TryStartSplitBomberMakerJoystick() { }

	// RVA: 0x2DC8530 Offset: 0x2DC8530 VA: 0x2DC8530
	private void CacheSplitBomberMakerMapRadius() { }

	// RVA: 0x2DC7F94 Offset: 0x2DC7F94 VA: 0x2DC7F94
	private void StopSplitBomberMakerJoystick() { }

	// RVA: 0x2DC89D0 Offset: 0x2DC89D0 VA: 0x2DC89D0
	private void OnSplitBomberMakerJoystickMove(Vector2 dir, bool valid) { }

	// RVA: 0x2DC8CAC Offset: 0x2DC8CAC VA: 0x2DC8CAC
	private void UpdateSplitBomberMakerJoystickTargetPos(Vector2 dir) { }

	// RVA: 0x2DC8EB8 Offset: 0x2DC8EB8 VA: 0x2DC8EB8
	private void EnsureSplitBomberMakerRangeForJoystick() { }

	// RVA: 0x2DC76D0 Offset: 0x2DC76D0 VA: 0x2DC76D0
	private void RefreshSplitBomberMakerTips(string locKey) { }

	// RVA: 0x2DC889C Offset: 0x2DC889C VA: 0x2DC889C
	private Vector2 GetSplitBomberMakerJoystickMapCenter() { }

	// RVA: 0x2DC9068 Offset: 0x2DC9068 VA: 0x2DC9068
	private void OnSplitBomberMakerJoystickRelease() { }

	// RVA: 0x2DC9228 Offset: 0x2DC9228 VA: 0x2DC9228
	private void OnSplitBomberMakerJoystickCancel() { }

	// RVA: 0x2DC92A0 Offset: 0x2DC92A0 VA: 0x2DC92A0
	private void OnSplitBomberMakerBeHurt(int weaponDataID) { }

	// RVA: 0x2DC93F4 Offset: 0x2DC93F4 VA: 0x2DC93F4
	private void ForceCancelSplitBomberMaker() { }

	// RVA: 0x2DC937C Offset: 0x2DC937C VA: 0x2DC937C
	private bool IsNeutralDamage(int weaponDataID) { }

	// RVA: 0x2DC81E4 Offset: 0x2DC81E4 VA: 0x2DC81E4
	private void RefreshSplitBomberMakerTarget(Vector3 mapLocalPos, UIBigMapController.ESplitBomberMakerInputSource inputSource, bool showConfirmBtn) { }

	// RVA: 0x2DC7498 Offset: 0x2DC7498 VA: 0x2DC7498
	private void EnsureSplitBomberMakerTipsCtrl() { }

	// RVA: 0x2DC9510 Offset: 0x2DC9510 VA: 0x2DC9510
	private Vector3 GetSplitBomberMakerTipsLocalPos() { }

	// RVA: 0x2DC8770 Offset: 0x2DC8770 VA: 0x2DC8770
	private Vector3 GetSplitBomberMakerJoystickLocalPos() { }

	// RVA: 0x2DC9594 Offset: 0x2DC9594 VA: 0x2DC9594
	private Vector3 GetSplitBomberMakerGreenCenterWorldPos() { }

	// RVA: 0x2DC98D4 Offset: 0x2DC98D4 VA: 0x2DC98D4
	private void OnSplitBomberMakerConfirm(bool isSuccess) { }

	// RVA: 0x2DC999C Offset: 0x2DC999C VA: 0x2DC999C
	private void OnSplitBomberMakerCancel() { }

	// RVA: 0x2DC9A50 Offset: 0x2DC9A50 VA: 0x2DC9A50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2DC9F2C Offset: 0x2DC9F2C VA: 0x2DC9F2C
	private void <OnUIReInit>b__74_0(GameObject go) { }

	[CompilerGenerated]
	// RVA: 0x2DC9F64 Offset: 0x2DC9F64 VA: 0x2DC9F64
	private void <OnUIReInit>b__74_1(GameObject go) { }

	[CompilerGenerated]
	// RVA: 0x2DC9F9C Offset: 0x2DC9F9C VA: 0x2DC9F9C
	private void <InitAirLine>b__76_0() { }

	[CompilerGenerated]
	// RVA: 0x2DCA254 Offset: 0x2DCA254 VA: 0x2DCA254
	private void <OnShowAirLine>b__102_0() { }

	[CompilerGenerated]
	// RVA: 0x2DCA50C Offset: 0x2DCA50C VA: 0x2DCA50C
	private void <OnShowMap>b__148_0() { }

	[CompilerGenerated]
	// RVA: 0x2DCA5B8 Offset: 0x2DCA5B8 VA: 0x2DCA5B8
	private void <OnVisibilityChanged>b__151_0() { }

	[CompilerGenerated]
	// RVA: 0x2DCA6D8 Offset: 0x2DCA6D8 VA: 0x2DCA6D8
	private void <IgnoreTapEventsOnInteractionModeEnter>b__312_0() { }

	// RVA: 0x2DCA6E0 Offset: 0x2DCA6E0 VA: 0x2DCA6E0
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x2DCA6E8 Offset: 0x2DCA6E8 VA: 0x2DCA6E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DCA6F0 Offset: 0x2DCA6F0 VA: 0x2DCA6F0
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x2DCA6F8 Offset: 0x2DCA6F8 VA: 0x2DCA6F8
	public void <>iFixBaseProxy_OnMapOffsetUpdateCallBack() { }

	// RVA: 0x2DCA700 Offset: 0x2DCA700 VA: 0x2DCA700
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2DCA708 Offset: 0x2DCA708 VA: 0x2DCA708
	public void <>iFixBaseProxy_RegisterEvents() { }

	// RVA: 0x2DCA710 Offset: 0x2DCA710 VA: 0x2DCA710
	public void <>iFixBaseProxy_UnRegisterEvents() { }

	// RVA: 0x2DCA718 Offset: 0x2DCA718 VA: 0x2DCA718
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2DCA720 Offset: 0x2DCA720 VA: 0x2DCA720
	public void <>iFixBaseProxy_OnPlayerHPChanged(GEvent P0) { }

	// RVA: 0x2DCA728 Offset: 0x2DCA728 VA: 0x2DCA728
	public void <>iFixBaseProxy_OnObservePlayer(StartObserveTargetContext P0) { }

	// RVA: 0x2DCA730 Offset: 0x2DCA730 VA: 0x2DCA730
	public float <>iFixBaseProxy_GetMapScale() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESplitBomberMakerInputSource // TypeDefIndex: 19854
{

	// Fields
	public int value__; // 0x0
	public const UIBigMapController.ESplitBomberMakerInputSource None = 0;
	public const UIBigMapController.ESplitBomberMakerInputSource MapTap = 1;
	public const UIBigMapController.ESplitBomberMakerInputSource Joystick = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass245_0 // TypeDefIndex: 19855
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x2DD8838 Offset: 0x2DD8838 VA: 0x2DD8838
	public void .ctor() { }

	// RVA: 0x2DD8840 Offset: 0x2DD8840 VA: 0x2DD8840
	internal bool <OnSceneEditRemoveObj>b__0(SceneEditMapIconItemDesc i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSafeZoneChooseTutorialLater>d__376 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19856
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigMapController <>4__this; // 0x20
	public CDAGNBDNOML data; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2DD8870 Offset: 0x2DD8870 VA: 0x2DD8870
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2DD889C Offset: 0x2DD889C VA: 0x2DD889C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2DD88A0 Offset: 0x2DD88A0 VA: 0x2DD88A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2DD8BB4 Offset: 0x2DD8BB4 VA: 0x2DD8BB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2DD8BBC Offset: 0x2DD8BBC VA: 0x2DD8BBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2DD8BFC Offset: 0x2DD8BFC VA: 0x2DD8BFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSafeZoneTutorialLater>d__146 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19857
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigMapController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2DD8C04 Offset: 0x2DD8C04 VA: 0x2DD8C04
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2DD8C30 Offset: 0x2DD8C30 VA: 0x2DD8C30 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2DD8C34 Offset: 0x2DD8C34 VA: 0x2DD8C34 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2DD8EA0 Offset: 0x2DD8EA0 VA: 0x2DD8EA0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2DD8EA8 Offset: 0x2DD8EA8 VA: 0x2DD8EA8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2DD8EE8 Offset: 0x2DD8EE8 VA: 0x2DD8EE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
