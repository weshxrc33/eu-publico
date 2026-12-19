// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudMinimapController : UIMapBaseController // TypeDefIndex: 32206
{

	// Fields
	public const uint VISIBILITY_STATE_IIV1v1 = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	private const string MAX_KILLER_SPRITE_NAME = "Minimap_KillKing";
	private const string GAMEPLAY_MODIFIER_CAROUSEL_PROGRESS_ANIM = "UIFX_UIHudGameplayModifierCarouselItem_Loop";
	private UIHudMinimapView m_View; // 0xC0
	private UIHudMinimapController.PlayerSpriteCtrl m_localPlayerSpriteCtrl; // 0xC8
	private UIHudMinimapController.PlayerSpriteCtrl m_trainingMaxKillPlayerSpriteCtrl; // 0xD0
	private HMGPJFPFGNN m_trainingMaxKiller; // 0xD8
	private Player m_Player; // 0xF0
	private Vector3 m_Center; // 0xF8
	private float OFFSET_SCALE_RATIO_X; // 0x104
	private Dictionary<HMGPJFPFGNN, UIHudMinimapController.GrenadeTriggerEnemyCtrl> m_GrenadeTriggerEnemiesMap; // 0x108
	private Queue<UIHudMinimapController.GrenadeTriggerEnemyCtrl> m_GrenadeTriggerEnemiesCache; // 0x110
	private Dictionary<uint, List<HMGPJFPFGNN>> m_TeammateVehicleDict; // 0x118
	private Dictionary<LevelVehicle, SoundTipsView> m_VehicleSoundTipDict; // 0x120
	private Queue<SoundTipsView> m_SoundTipObjectCache; // 0x128
	private Dictionary<LevelVehicle, GameObject> m_HelicopterViewDict; // 0x130
	private Queue<GameObject> m_HelicopterViewCache; // 0x138
	private SoundTipsData m_VehicleSoundTipsConfig; // 0x140
	private Dictionary<uint, Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl>> m_FiringEnemiesMap; // 0x148
	private Dictionary<uint, Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl>> m_FiringObjectsMap; // 0x150
	private Dictionary<uint, uint> m_TopAutoDestroyFiringEnemyId; // 0x158
	private Dictionary<uint, uint> m_TopAutoDestroyFiringObjectId; // 0x160
	private Queue<UIHudMinimapController.FiringEnemyCtrl> m_FiringEnemiesCache; // 0x168
	private SafeZone m_CurrentSafeZone; // 0x170
	private AudioResource m_LoopSfx; // 0x178
	private BitArrayBoolean m_MapContentVisible; // 0x180
	private const uint VISIBLE_MAPCONTENT_NORMAL = 1;
	private const uint VISIBLE_MAPCONTENT_PARTYMODE = 2;
	private const uint VISIBLE_MAPCONTENT_NOSIGNAL = 4;
	private const uint VISIBLE_MAPCONTENT_KILLCAM = 8;
	private const uint VISIBLE_MAPCONTENT_FakeMiniMap = 16;
	private float m_ScaleDest; // 0x188
	private float m_ScaleDefault; // 0x18C
	private float m_ScaleFixedForExtraMiniMap; // 0x190
	private float m_PanelWidthToWorldDistance; // 0x194
	private float m_FirstScale; // 0x198
	private float m_CurrFirstScaleStableTime; // 0x19C
	private float m_CurrFirstScaleTime; // 0x1A0
	private Vector3 m_FirstScaleStartPos; // 0x1A4
	private UIHudMinimapController.EFirstScalePhase m_FirstScalePhase; // 0x1B0
	private bool m_IsPersonalUAVEquipped; // 0x1B4
	private bool m_CanDynamicScale; // 0x1B5
	private bool m_bIsHideCloseBigMapTips; // 0x1B6
	private uint m_InfoBoxNotifyVFXDelayCall; // 0x1B8
	private UIHudMetropolisGameTimeController metropolis; // 0x1C0
	private VisualInstanceHolder m_GameplayModifierCarouselVfxHolder; // 0x1C8
	private VisualInstanceHolder m_AdminAbuseWantedVfxHolder; // 0x1D0
	private Animation m_GameplayModifierCarouselProgressAnim; // 0x1D8
	private UIHudIIVTempleDamageInfoController m_IIVTempleDamageInfoCtrl; // 0x1E0
	private float m_MiniMapScale; // 0x1E8
	private UiSafezoneChangedContext m_CacheData; // 0x1F0
	private bool m_IsFirstRandomMove; // 0x1F8
	private UIGameMissionMiniInfoController m_MissionInfoController; // 0x200
	private UIHudAdminAbusePersistInfoController m_AdminAbusePersistInfoController; // 0x208
	private Vector3 m_DefaultTopRightTransPosition; // 0x210
	private UIHudSafeZoneMiniInfoController m_SafeZoneMiniInfoController; // 0x220
	private UIHudMiniMapBottomInfoController m_MiniMapBottomInfoController; // 0x228
	private Vector3 m_CachedCatapultOffset; // 0x230
	private bool m_WasInCatapult; // 0x23C
	private float m_TeamScanStartTime; // 0x240
	private float m_TeamScanNextStartTime; // 0x244
	private bool m_MapContentShowChanged; // 0x248
	private UIHudMinimapSafeZoneInfoController m_SafeZoneInfoController; // 0x250
	private bool m_IsMiniMapBottomInfoVisible; // 0x258
	private uint m_SafeZoneInfoTutorialDelayCall; // 0x25C
	[CompilerGenerated]
	private UIHudGameplayModifierCarouselItemViewData.Source <DisplayedGameplayModifierCarouselState>k__BackingField; // 0x260
	public static UIHudMinimapController.EMinimapMode MinimapMode; // 0x0
	private bool m_IsPlayerArrowScoutDriving; // 0x264
	private const string DefaultPlayerArrowName = "UI_minimap_icon_outset";
	private const string JSGhostPlayerArrowName = "FF_ingame_hud_JS_GP_icon_Ghost_MinimapSign";
	private Vector2 DefaultPlayerArrowSize; // 0x268
	private UIHudEighthMiniMapTrainTipController m_EighthTrainTip; // 0x270
	private TweenProperty[] m_TweenProperties; // 0x278
	private FHNNLIEOIIP m_ScanData; // 0x280
	private UIHudHippoCrisisCountDownController m_HCTimer; // 0x288
	private uint m_BeMarkedEffectDelayCall; // 0x290
	private uint m_PainEffectDelayCall; // 0x294
	private VisualInstanceHolder m_BTUnderwaterMapEffectHolder; // 0x298
	private uint m_TeamScanDelayCallID; // 0x2A0
	private uint m_AutoScrollDelayCallID; // 0x2A4
	private List<UISprite> m_TopRightIcons; // 0x2A8
	private int m_TopRightIconsIndex; // 0x2B0
	private float m_MapScale; // 0x2B4
	private Vector3 m_MapIconScale; // 0x2B8
	private ResourceID m_CurFakeMiniMapTextureResID; // 0x2C4
	private GameObject m_IIVTempleScanRangeObject; // 0x2C8
	private GameObject m_IIV1v1RangeObject; // 0x2D0
	private float m_IIV1v1Range; // 0x2D8
	private VisualInstanceHolder m_FullEdgeUIFXHolder; // 0x2E0
	private float m_ScaleDefaultForHomerUAV; // 0x2E8

	// Properties
	public UIHudGameplayModifierCarouselItemViewData.Source DisplayedGameplayModifierCarouselState { get; set; }
	protected override bool DelayRefreshVisibilityOneFrame { get; }

	// Methods

	// RVA: 0x554B514 Offset: 0x554B514 VA: 0x554B514
	private Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl> GetOrCreateFiringEnemiesMap(uint mapType) { }

	// RVA: 0x554B648 Offset: 0x554B648 VA: 0x554B648
	private Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl> GetOrCreateFiringObjectsMap(uint mapType) { }

	[CompilerGenerated]
	// RVA: 0x554B77C Offset: 0x554B77C VA: 0x554B77C
	public UIHudGameplayModifierCarouselItemViewData.Source get_DisplayedGameplayModifierCarouselState() { }

	[CompilerGenerated]
	// RVA: 0x554B784 Offset: 0x554B784 VA: 0x554B784
	private void set_DisplayedGameplayModifierCarouselState(UIHudGameplayModifierCarouselItemViewData.Source value) { }

	// RVA: 0x554B78C Offset: 0x554B78C VA: 0x554B78C
	public static ResourceID GetResourceID() { }

	// RVA: 0x554B838 Offset: 0x554B838 VA: 0x554B838 Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x554B9A0 Offset: 0x554B9A0 VA: 0x554B9A0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x554BA00 Offset: 0x554BA00 VA: 0x554BA00
	public static bool DontDestroy() { }

	// RVA: 0x554BA4C Offset: 0x554BA4C VA: 0x554BA4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x554BBC8 Offset: 0x554BBC8 VA: 0x554BBC8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x554E10C Offset: 0x554E10C VA: 0x554E10C
	private void SetNoSignalState(bool isNoSignal) { }

	// RVA: 0x554E378 Offset: 0x554E378 VA: 0x554E378
	public void SetMapContentVisible(uint flag, bool bVisible) { }

	// RVA: 0x554E430 Offset: 0x554E430 VA: 0x554E430
	private void UIChangeFormWatingToBattle() { }

	// RVA: 0x554EED4 Offset: 0x554EED4 VA: 0x554EED4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x554F13C Offset: 0x554F13C VA: 0x554F13C Slot: 44
	protected override bool get_DelayRefreshVisibilityOneFrame() { }

	// RVA: 0x554E978 Offset: 0x554E978 VA: 0x554E978
	private void ClearHint() { }

	// RVA: 0x554F2F4 Offset: 0x554F2F4 VA: 0x554F2F4
	private void OnMapStateChange(int mapState) { }

	// RVA: 0x554F5E0 Offset: 0x554F5E0 VA: 0x554F5E0
	private void OnSafeZoneChanged() { }

	// RVA: 0x554F6DC Offset: 0x554F6DC VA: 0x554F6DC
	private void OnInfoBoxNotify(bool data) { }

	// RVA: 0x554F754 Offset: 0x554F754 VA: 0x554F754
	private void ShowInfoBoxNotifyVFX() { }

	// RVA: 0x554F8CC Offset: 0x554F8CC VA: 0x554F8CC
	private Vector3 GetTargetPostion() { }

	// RVA: 0x554FAC8 Offset: 0x554FAC8 VA: 0x554FAC8
	private void HideInfoBoxNotifyVFX() { }

	// RVA: 0x554FB78 Offset: 0x554FB78 VA: 0x554FB78
	private void OnShowAirLine(BigMapShowAirLineContext ctx) { }

	// RVA: 0x554FBE8 Offset: 0x554FBE8 VA: 0x554FBE8
	private void OnHideAirLine() { }

	// RVA: 0x554FC50 Offset: 0x554FC50 VA: 0x554FC50
	private void OnShowCSGuideMap(int value) { }

	// RVA: 0x554D198 Offset: 0x554D198 VA: 0x554D198
	private void InitUIParams() { }

	// RVA: 0x5550BD0 Offset: 0x5550BD0 VA: 0x5550BD0
	private void OnMinimapScaleSettingChanged() { }

	// RVA: 0x554D244 Offset: 0x554D244 VA: 0x554D244
	private void InitUIElements() { }

	// RVA: 0x5551B00 Offset: 0x5551B00 VA: 0x5551B00 Slot: 57
	protected override void RegisterEvents() { }

	// RVA: 0x555375C Offset: 0x555375C VA: 0x555375C Slot: 58
	protected override void UnRegisterEvents() { }

	// RVA: 0x5554790 Offset: 0x5554790 VA: 0x5554790
	private void OnMiniMapBottomInfoChanged(GEvent data) { }

	// RVA: 0x554CE1C Offset: 0x554CE1C VA: 0x554CE1C
	private void RefreshSafeZoneInfoV2() { }

	// RVA: 0x5554950 Offset: 0x5554950 VA: 0x5554950
	internal UIHudSafeZoneMiniInfoController OpenSafeZoneMiniInfo() { }

	// RVA: 0x554CB30 Offset: 0x554CB30 VA: 0x554CB30
	private void SetAdminAbusePersistInfoLayout(bool adminCreated) { }

	// RVA: 0x5554B60 Offset: 0x5554B60 VA: 0x5554B60 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x5550E18 Offset: 0x5550E18 VA: 0x5550E18
	private bool CanDynamicScale() { }

	// RVA: 0x554CD24 Offset: 0x554CD24 VA: 0x554CD24
	private bool GetCanDynamicScale() { }

	// RVA: 0x5556934 Offset: 0x5556934 VA: 0x5556934
	private void Update() { }

	// RVA: 0x5557E58 Offset: 0x5557E58 VA: 0x5557E58
	private bool UpdateNeverChangeMiniMapScaling(float angleView) { }

	// RVA: 0x5558724 Offset: 0x5558724 VA: 0x5558724
	private bool UpdateMinimapScaling(float angleView) { }

	// RVA: 0x555C1C4 Offset: 0x555C1C4 VA: 0x555C1C4
	private float GetEnergyDevicePreviewScale(float normalScale) { }

	// RVA: 0x5557D48 Offset: 0x5557D48 VA: 0x5557D48
	private void UpdateMiniMapScaleByTimeSpan() { }

	// RVA: 0x555C530 Offset: 0x555C530 VA: 0x555C530
	private void TryLerpMapContentScale(float prevScale, float targetScale, float lerpProgress) { }

	// RVA: 0x555C044 Offset: 0x555C044 VA: 0x555C044
	private float GetTargetScaleByTimeSpan(float defaultScale) { }

	// RVA: 0x5559FC4 Offset: 0x5559FC4 VA: 0x5559FC4
	private void UpdateMinimapNormally(float angleView) { }

	// RVA: 0x555BB14 Offset: 0x555BB14 VA: 0x555BB14
	private float CalcMinimapScale() { }

	// RVA: 0x555AB2C Offset: 0x555AB2C VA: 0x555AB2C
	private void UpdateHelicopterView() { }

	// RVA: 0x555A514 Offset: 0x555A514 VA: 0x555A514
	private void UpdateVehicleTrackRotation() { }

	// RVA: 0x5557670 Offset: 0x5557670 VA: 0x5557670
	private float GetRotationAngleFromView() { }

	// RVA: 0x555B314 Offset: 0x555B314 VA: 0x555B314
	private float GetRotationAngleFromPlayer(UIHudMinimapController.EMinimapMode minimapMode) { }

	// RVA: 0x555C6C0 Offset: 0x555C6C0 VA: 0x555C6C0
	private void OnAddLocalPlayer() { }

	// RVA: 0x555B1B0 Offset: 0x555B1B0 VA: 0x555B1B0
	private void UpdateLocalScoutDriving() { }

	// RVA: 0x555CC0C Offset: 0x555CC0C VA: 0x555CC0C
	private void SetLocalPlayerArrowScoutDriving() { }

	// RVA: 0x55566F8 Offset: 0x55566F8 VA: 0x55566F8
	private void RevertLocalPlayerArrowScoutDriving() { }

	// RVA: 0x555CDD0 Offset: 0x555CDD0 VA: 0x555CDD0
	private void OnLocalTeamChange(Player.PNMKAFJOPBC evt) { }

	// RVA: 0x555CF4C Offset: 0x555CF4C VA: 0x555CF4C
	private void OnEighthAllWaveTrainInfoCome(UiEighthAllWaveTrainInfoContext ctx) { }

	// RVA: 0x555D08C Offset: 0x555D08C VA: 0x555D08C
	public void TrackMetropolisArea(uint areaID) { }

	// RVA: 0x555C838 Offset: 0x555C838 VA: 0x555C838
	public void RefreshPlayerArrow() { }

	// RVA: 0x555D100 Offset: 0x555D100 VA: 0x555D100
	private void OnLocalPlayerFactionChange(int value) { }

	// RVA: 0x555D168 Offset: 0x555D168 VA: 0x555D168
	private void OnLocalPlayerFinishTeleport() { }

	// RVA: 0x555D1C8 Offset: 0x555D1C8 VA: 0x555D1C8
	private void OnBtnZoomClick() { }

	// RVA: 0x555D6EC Offset: 0x555D6EC VA: 0x555D6EC
	private void OnRegionRankListClick() { }

	// RVA: 0x555D7AC Offset: 0x555D7AC VA: 0x555D7AC
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x555DADC Offset: 0x555DADC VA: 0x555DADC
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x555DC84 Offset: 0x555DC84 VA: 0x555DC84
	private void OnHideMergedMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x555DD20 Offset: 0x555DD20 VA: 0x555DD20
	private void OnRestoreMergedMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x555DDC8 Offset: 0x555DDC8 VA: 0x555DDC8
	private void DestroyGrenadeHint(HMGPJFPFGNN pid) { }

	// RVA: 0x555DF30 Offset: 0x555DF30 VA: 0x555DF30
	private void OnSomeoneTriggerGrenade(SomeoneTriggerGrenadeIndicatorHintContext ctx) { }

	// RVA: 0x555E000 Offset: 0x555E000 VA: 0x555E000
	private void AddGrenadeHint(HMGPJFPFGNN pID, Vector3 pos) { }

	// RVA: 0x55501D4 Offset: 0x55501D4 VA: 0x55501D4
	private void OnSomeoneFiring(GEvent param) { }

	// RVA: 0x555F398 Offset: 0x555F398 VA: 0x555F398
	private void OnSomeoneStopFiring(uint param) { }

	// RVA: 0x555F93C Offset: 0x555F93C VA: 0x555F93C
	private void OnSomeoneVisibleChanged(object[] param) { }

	// RVA: 0x555FC84 Offset: 0x555FC84 VA: 0x555FC84
	public UIButton GetTutorialBtn() { }

	// RVA: 0x555FCE4 Offset: 0x555FCE4 VA: 0x555FCE4
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x555AE20 Offset: 0x555AE20 VA: 0x555AE20
	private void CheckEnemyFiringAutoDestroy(Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl> uiMap, ref uint topId) { }

	// RVA: 0x555EF20 Offset: 0x555EF20 VA: 0x555EF20
	private void CancelAutoDestroyEnemyFiring(Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl> uiMap, ref uint topId, uint id) { }

	// RVA: 0x555F034 Offset: 0x555F034 VA: 0x555F034
	private void WhoIsTopAutoDestroyEnemyFiring(Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl> uiMap, ref uint topId, Nullable<uint> newId) { }

	// RVA: 0x555FF5C Offset: 0x555FF5C VA: 0x555FF5C
	private void OnLocalPlayerJSGhostKindChanged(int kind) { }

	// RVA: 0x55600E0 Offset: 0x55600E0 VA: 0x55600E0 Slot: 59
	internal override void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x555FDAC Offset: 0x555FDAC VA: 0x555FDAC
	private void DestroyFiringEnemyOrObject(Dictionary<uint, UIHudMinimapController.FiringEnemyCtrl> map, uint pID) { }

	// RVA: 0x5560734 Offset: 0x5560734 VA: 0x5560734
	private void ShowSafeZoneInfoTutorial() { }

	// RVA: 0x556081C Offset: 0x556081C VA: 0x556081C
	public void OnTutorialSafeZoneChanged() { }

	// RVA: 0x5560954 Offset: 0x5560954 VA: 0x5560954
	private void ShowTutorialMinimap(int value) { }

	// RVA: 0x5560A54 Offset: 0x5560A54 VA: 0x5560A54
	private void OnPermanentScan(GEvent data) { }

	// RVA: 0x555684C Offset: 0x555684C VA: 0x555684C
	private void HideScanLine() { }

	// RVA: 0x55568C0 Offset: 0x55568C0 VA: 0x55568C0
	private void HideTeamScanLine() { }

	// RVA: 0x5560D2C Offset: 0x5560D2C VA: 0x5560D2C
	private void OnTutorialRunTowardsSafezone() { }

	// RVA: 0x5560E18 Offset: 0x5560E18 VA: 0x5560E18
	public void OnShowJKPTutorial() { }

	// RVA: 0x5560F04 Offset: 0x5560F04 VA: 0x5560F04
	public void OnForecastEffectShow(int factionId) { }

	// RVA: 0x55610F8 Offset: 0x55610F8 VA: 0x55610F8
	public void OnTrainingZoneChange(int zoneType) { }

	// RVA: 0x5561390 Offset: 0x5561390 VA: 0x5561390
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x55613F8 Offset: 0x55613F8 VA: 0x55613F8
	private void OnGameZoneIndexChanged(UiSafezoneChangedContext data) { }

	// RVA: 0x5561A60 Offset: 0x5561A60 VA: 0x5561A60
	private void OnUpdateMapTexture(UiUpdateMapTextureContext ctx) { }

	// RVA: 0x5561AF4 Offset: 0x5561AF4 VA: 0x5561AF4
	public void ChangeToDefaultMapTexture() { }

	// RVA: 0x5561B70 Offset: 0x5561B70 VA: 0x5561B70
	private void OnMinimapModeChange() { }

	// RVA: 0x5561C6C Offset: 0x5561C6C VA: 0x5561C6C Slot: 61
	protected override void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x5562164 Offset: 0x5562164 VA: 0x5562164
	private void OnHelicopterPassengerChange(HelicopterPassengerChangeContext ctx) { }

	// RVA: 0x556237C Offset: 0x556237C VA: 0x556237C
	private void OnPlayerGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x55627E8 Offset: 0x55627E8 VA: 0x55627E8
	private void OnPlayerGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x5562CC8 Offset: 0x5562CC8 VA: 0x5562CC8
	private void RefreshTeammateVehicleState(List<HMGPJFPFGNN> playerlist, Vehicle vehicle, HMGPJFPFGNN driver_id) { }

	// RVA: 0x5563404 Offset: 0x5563404 VA: 0x5563404
	private void OnTeammateKnockDown(uint playerID) { }

	// RVA: 0x5563780 Offset: 0x5563780 VA: 0x5563780
	private void OnTeammateRevive(uint playerID) { }

	// RVA: 0x5563984 Offset: 0x5563984 VA: 0x5563984
	private void OnVehicleVisibilityChange(GEvent data) { }

	// RVA: 0x55644E4 Offset: 0x55644E4 VA: 0x55644E4
	private void OnVehicleDead(Vehicle ctx) { }

	// RVA: 0x556478C Offset: 0x556478C VA: 0x556478C
	private void OnSomeObjectFiring(SomeobjectFireContext param) { }

	// RVA: 0x555E79C Offset: 0x555E79C VA: 0x555E79C
	private UIHudMinimapController.FiringEnemyCtrl CreateEnemyHint(uint id, Vector3 pos, Vector3 forward) { }

	// RVA: 0x555E518 Offset: 0x555E518 VA: 0x555E518
	private UIHudMinimapController.GrenadeTriggerEnemyCtrl CreateEnemyGrenadeHint(uint id, Vector3 pos) { }

	// RVA: 0x555ED04 Offset: 0x555ED04 VA: 0x555ED04
	private void UpdateEnemyHint(UIHudMinimapController.FiringEnemyCtrl cloneEnemy, Vector3 pos, Vector3 forward) { }

	// RVA: 0x5564BE8 Offset: 0x5564BE8 VA: 0x5564BE8
	private void OnItemOnHandChanged(UiNewitemOnHandContext ctx) { }

	// RVA: 0x5560624 Offset: 0x5560624 VA: 0x5560624
	private void RefreshIsPersonalUAVEquipped(LGDPEFPFOBK newItem) { }

	// RVA: 0x5564CD0 Offset: 0x5564CD0 VA: 0x5564CD0
	private void OnLocalPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x5564EEC Offset: 0x5564EEC VA: 0x5564EEC Slot: 65
	protected override void OnMapOffsetUpdateCallBack() { }

	// RVA: 0x5564FDC Offset: 0x5564FDC VA: 0x5564FDC
	private void OnHippoCrisisPhaseChange(UiHudWerunGamephasechangedContext ctx) { }

	// RVA: 0x5565160 Offset: 0x5565160 VA: 0x5565160
	private void OnTrainingMaxKillChange(UiHudTrainingMaxKillPlayerChangeContext ctx) { }

	// RVA: 0x55651D8 Offset: 0x55651D8 VA: 0x55651D8
	public void OnUsingHotPursuit(List<uint> posList, float radius, uint playerId, float endTime) { }

	// RVA: 0x5565284 Offset: 0x5565284 VA: 0x5565284
	public void OnUsingTelescope(Vector3 pos, float radius, uint playerId, float endTime) { }

	// RVA: 0x5565354 Offset: 0x5565354 VA: 0x5565354
	private void OnMatchEnd() { }

	// RVA: 0x5565458 Offset: 0x5565458 VA: 0x5565458
	private void OnShowInfoBoxShowMapTutorial() { }

	// RVA: 0x5565544 Offset: 0x5565544 VA: 0x5565544
	private void OnReceiveQuickChatMsg(HudRecvQuickChatMessageContext ctx) { }

	// RVA: 0x554F4B0 Offset: 0x554F4B0 VA: 0x554F4B0
	private bool NeedShowOpenTip() { }

	// RVA: 0x55655D0 Offset: 0x55655D0 VA: 0x55655D0
	private void OnDetectiveBeMarkedNotify(UiDetectiveBemarkedNotifyContext data) { }

	// RVA: 0x5565820 Offset: 0x5565820 VA: 0x5565820
	private void OnDetectiveMarkEnemyNotify(UiDetectiveMarkenemyContext ctx) { }

	// RVA: 0x55659BC Offset: 0x55659BC VA: 0x55659BC
	private void OnReviveMissionStart(KIAGACENIBN ctx) { }

	// RVA: 0x5565AF0 Offset: 0x5565AF0 VA: 0x5565AF0
	private void OnReviveMissionEnd(uint id, bool success) { }

	// RVA: 0x5565C2C Offset: 0x5565C2C VA: 0x5565C2C
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x5565DA4 Offset: 0x5565DA4 VA: 0x5565DA4
	private void OnHippoCrisisMissionStart(GEvent data) { }

	// RVA: 0x5566010 Offset: 0x5566010 VA: 0x5566010
	public void ShowAdminAbusePersistInfo(bool isReJoin) { }

	// RVA: 0x55661B8 Offset: 0x55661B8 VA: 0x55661B8
	private void OnAdminAbuseKillEventStart(UiHudAdminabuseEventStartContext ctx) { }

	// RVA: 0x5566220 Offset: 0x5566220 VA: 0x5566220
	private void OnAdminAbuseKillEventEnd(UiHudAdminabuseEventEndContext ctx) { }

	// RVA: 0x554DCD4 Offset: 0x554DCD4 VA: 0x554DCD4
	private void RefreshAdminAbuseWantedVFX() { }

	// RVA: 0x554C960 Offset: 0x554C960 VA: 0x554C960
	private void SetAdminAbuseWantedVFXActive(bool active) { }

	// RVA: 0x5566288 Offset: 0x5566288 VA: 0x5566288
	private void OnRefreshBTUnderwaterMap(bool isUnderWater) { }

	// RVA: 0x55664D4 Offset: 0x55664D4 VA: 0x55664D4
	private void OnBeVehicleScan(UiVehicleChipScanByEnemyContext ctx) { }

	// RVA: 0x55666F8 Offset: 0x55666F8 VA: 0x55666F8
	private void OnVehicleDriverScan(UiVehicleChipScanDriverShowRangeInMapContext ctx) { }

	// RVA: 0x55668F8 Offset: 0x55668F8 VA: 0x55668F8
	private void OnHippoCrisisShowMapGuide() { }

	// RVA: 0x5566B14 Offset: 0x5566B14 VA: 0x5566B14
	public Transform GetTopEXUIRoot() { }

	// RVA: 0x5566B7C Offset: 0x5566B7C VA: 0x5566B7C
	public Transform GetBottomEXUIRoot() { }

	// RVA: 0x5566BDC Offset: 0x5566BDC VA: 0x5566BDC
	private static List<object> GetGameplayModifierCarouselViewDataList() { }

	// RVA: 0x5567350 Offset: 0x5567350 VA: 0x5567350
	private void OnFinishFFWSGuide() { }

	// RVA: 0x55673B0 Offset: 0x55673B0 VA: 0x55673B0
	private IFixTimeCarouselItem GameplayModifierCarouselItemGenerator(Transform carouselContainer) { }

	// RVA: 0x5567488 Offset: 0x5567488 VA: 0x5567488
	private void PlayGameplayModifierCarouselProgressAnim() { }

	// RVA: 0x55676DC Offset: 0x55676DC VA: 0x55676DC
	private void AdjustGameplayModifierCarouselProgressAnimDuration() { }

	// RVA: 0x5567968 Offset: 0x5567968 VA: 0x5567968
	private void OnGameplayModifierCarouselItemEntered(int viewDataIndex, object viewData) { }

	// RVA: 0x5567A94 Offset: 0x5567A94 VA: 0x5567A94
	private void OnGameplayModifierCarouselVfxAttached(GameObject vfxInstance) { }

	// RVA: 0x5567C58 Offset: 0x5567C58 VA: 0x5567C58
	private bool TryDisplayGameplayModifierCarousel() { }

	// RVA: 0x554E888 Offset: 0x554E888 VA: 0x554E888
	private void HideGameplayModifierCarousel(bool cleanDisplayedSourceFlag) { }

	// RVA: 0x5568108 Offset: 0x5568108 VA: 0x5568108
	public void ShowIIVTempleDamageInfo() { }

	// RVA: 0x5568374 Offset: 0x5568374 VA: 0x5568374
	public void HideIIVTempleDamageInfo() { }

	// RVA: 0x5551674 Offset: 0x5551674 VA: 0x5551674
	public void RefreshGameplayModifierCarousel() { }

	// RVA: 0x554EFF8 Offset: 0x554EFF8 VA: 0x554EFF8
	private void TryResumeGameplayModifierCarousel() { }

	// RVA: 0x555647C Offset: 0x555647C VA: 0x555647C
	private void ResetGameplayModifierCarouselOnDestroy() { }

	// RVA: 0x556844C Offset: 0x556844C VA: 0x556844C
	private void OnTelescopeCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x5551740 Offset: 0x5551740 VA: 0x5551740
	private void RefreshTelescopeCount() { }

	// RVA: 0x55689A0 Offset: 0x55689A0 VA: 0x55689A0
	private void OnBomberMakerCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x5551920 Offset: 0x5551920 VA: 0x5551920
	private void RefreshBomberMakerCount() { }

	// RVA: 0x5568A8C Offset: 0x5568A8C VA: 0x5568A8C
	private void OnTeamScanChange(int value) { }

	// RVA: 0x5568C70 Offset: 0x5568C70 VA: 0x5568C70
	private void OnTeamScanIconChange(bool isShow) { }

	// RVA: 0x5568DDC Offset: 0x5568DDC VA: 0x5568DDC
	private void OnTeamScanIconCDChange(uint startTime, uint nextStartTime) { }

	// RVA: 0x5568538 Offset: 0x5568538 VA: 0x5568538
	private void RefreshTopRightIcons() { }

	// RVA: 0x5568E74 Offset: 0x5568E74 VA: 0x5568E74
	private void OnAutoScrollTopRightIcons() { }

	// RVA: 0x5550E78 Offset: 0x5550E78 VA: 0x5550E78
	private void NotBestPracticeSetMiniMapIconScaleByMapScale(float mapScale, bool force = false) { }

	// RVA: 0x5568F5C Offset: 0x5568F5C VA: 0x5568F5C
	private void OnEnterEighthSubGameState(UiEnterEighthSubGameStateContext ctx) { }

	// RVA: 0x5569208 Offset: 0x5569208 VA: 0x5569208
	private void OnLeaveEighthSubGameState(UiLeaveEighthSubGameStateContext ctx) { }

	// RVA: 0x55692C4 Offset: 0x55692C4 VA: 0x55692C4
	private void SyncIIVFloatingGameLandState(bool join) { }

	// RVA: 0x5569018 Offset: 0x5569018 VA: 0x5569018
	private void ShowFakeMiniMap(bool isShow, ResourceID resID) { }

	// RVA: 0x55693CC Offset: 0x55693CC VA: 0x55693CC
	private void ShowOrHideIIVTempleScanRange(IivShowTempleScanRangeContext data) { }

	// RVA: 0x5569800 Offset: 0x5569800 VA: 0x5569800
	private void ShowOrHideIIV1v1Range(float range) { }

	// RVA: 0x555AF9C Offset: 0x555AF9C VA: 0x555AF9C
	private void RefreshIIV1v1Range() { }

	// RVA: 0x5564F7C Offset: 0x5564F7C VA: 0x5564F7C
	private void RefreshUIWhenOffsetUpdate() { }

	// RVA: 0x5569B8C Offset: 0x5569B8C VA: 0x5569B8C Slot: 63
	public override float GetMapScale() { }

	// RVA: 0x5569C28 Offset: 0x5569C28 VA: 0x5569C28
	public Vector3 GetMapRightBottomWorldPosition() { }

	// RVA: 0x5569C9C Offset: 0x5569C9C VA: 0x5569C9C
	private void OnShowMinimapFullEdgeUIFX(uint uifxType) { }

	// RVA: 0x554DF3C Offset: 0x554DF3C VA: 0x554DF3C
	private void CheckAndInitExtraMiniMap() { }

	// RVA: 0x55618CC Offset: 0x55618CC VA: 0x55618CC
	private bool EnableHomerUAVScaleInCSMode(out float scale) { }

	// RVA: 0x5559E70 Offset: 0x5559E70 VA: 0x5559E70
	private void UpdateHomerUAVScaleOnlyCSMode() { }

	// RVA: 0x5569EDC Offset: 0x5569EDC VA: 0x5569EDC
	public void .ctor() { }

	// RVA: 0x556A488 Offset: 0x556A488 VA: 0x556A488
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x556A4D8 Offset: 0x556A4D8 VA: 0x556A4D8
	private void <OnDetectiveBeMarkedNotify>b__206_0() { }

	[CompilerGenerated]
	// RVA: 0x556A504 Offset: 0x556A504 VA: 0x556A504
	private void <OnDetectiveBeMarkedNotify>b__206_1() { }

	[CompilerGenerated]
	// RVA: 0x556A530 Offset: 0x556A530 VA: 0x556A530
	private void <OnDetectiveMarkEnemyNotify>b__207_0() { }

	// RVA: 0x556A55C Offset: 0x556A55C VA: 0x556A55C
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x556A564 Offset: 0x556A564 VA: 0x556A564
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x556A56C Offset: 0x556A56C VA: 0x556A56C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x556A574 Offset: 0x556A574 VA: 0x556A574
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x556A57C Offset: 0x556A57C VA: 0x556A57C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x556A584 Offset: 0x556A584 VA: 0x556A584
	public bool <>iFixBaseProxy_get_DelayRefreshVisibilityOneFrame() { }

	// RVA: 0x556A58C Offset: 0x556A58C VA: 0x556A58C
	public void <>iFixBaseProxy_RegisterEvents() { }

	// RVA: 0x556A594 Offset: 0x556A594 VA: 0x556A594
	public void <>iFixBaseProxy_UnRegisterEvents() { }

	// RVA: 0x556A59C Offset: 0x556A59C VA: 0x556A59C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x556A5A4 Offset: 0x556A5A4 VA: 0x556A5A4
	public void <>iFixBaseProxy_OnObservePlayer(StartObserveTargetContext P0) { }

	// RVA: 0x556A5AC Offset: 0x556A5AC VA: 0x556A5AC
	public void <>iFixBaseProxy_OnPlayerHPChanged(GEvent P0) { }

	// RVA: 0x556A5B4 Offset: 0x556A5B4 VA: 0x556A5B4
	public void <>iFixBaseProxy_OnMapOffsetUpdateCallBack() { }

	// RVA: 0x556A5BC Offset: 0x556A5BC VA: 0x556A5BC
	public float <>iFixBaseProxy_GetMapScale() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private interface IPlayerSprite // TypeDefIndex: 32197
{

	// Methods

	//  Slot: 0
	public abstract void SetSpriteName(string spriteName);

	//  Slot: 1
	public abstract void ResetSpriteName();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PlayerSpriteCtrl : UIHudMinimapController.IPlayerSprite // TypeDefIndex: 32198
{

	// Fields
	private UISprite m_sprite; // 0x10
	private string m_defaultSpriteName; // 0x18
	[CompilerGenerated]
	private GameObject <gameObject>k__BackingField; // 0x20

	// Properties
	public GameObject gameObject { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x557B0C0 Offset: 0x557B0C0 VA: 0x557B0C0
	public GameObject get_gameObject() { }

	[CompilerGenerated]
	// RVA: 0x557B0C8 Offset: 0x557B0C8 VA: 0x557B0C8
	private void set_gameObject(GameObject value) { }

	// RVA: 0x557B0D0 Offset: 0x557B0D0 VA: 0x557B0D0
	public void .ctor(GameObject obj) { }

	// RVA: 0x557B18C Offset: 0x557B18C VA: 0x557B18C Slot: 4
	public void SetSpriteName(string spriteName) { }

	// RVA: 0x557B200 Offset: 0x557B200 VA: 0x557B200
	public void SetSpriteNameWithAtlas(string spriteName) { }

	// RVA: 0x557B2C0 Offset: 0x557B2C0 VA: 0x557B2C0 Slot: 5
	public void ResetSpriteName() { }

	// RVA: 0x557B32C Offset: 0x557B32C VA: 0x557B32C
	public void ResetSpriteNameWithAtlas() { }

	// RVA: 0x557B3D8 Offset: 0x557B3D8 VA: 0x557B3D8
	public void SetVisible(bool value) { }

	// RVA: 0x557B44C Offset: 0x557B44C VA: 0x557B44C
	public void SetColor(Color color) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FiringEnemyCtrl : UIHudMinimapController.PlayerSpriteCtrl // TypeDefIndex: 32199
{

	// Fields
	public float AutoDestroyTime; // 0x28
	protected GameObject m_obj; // 0x30

	// Properties
	public GameObject obj { get; }

	// Methods

	// RVA: 0x557B4FC Offset: 0x557B4FC VA: 0x557B4FC
	public GameObject get_obj() { }

	// RVA: 0x557B55C Offset: 0x557B55C VA: 0x557B55C
	public void .ctor(GameObject obj) { }

	// RVA: 0x557B594 Offset: 0x557B594 VA: 0x557B594
	public void SetLocalScale(Vector3 fixedScale) { }

	// RVA: 0x557B66C Offset: 0x557B66C VA: 0x557B66C
	public void Show(string idString, Vector3 localScale) { }

	// RVA: 0x557B74C Offset: 0x557B74C VA: 0x557B74C Slot: 6
	public virtual void Cache() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GrenadeTriggerEnemyCtrl : UIHudMinimapController.FiringEnemyCtrl // TypeDefIndex: 32200
{

	// Methods

	// RVA: 0x557B84C Offset: 0x557B84C VA: 0x557B84C
	public void .ctor(GameObject obj) { }

	// RVA: 0x557B884 Offset: 0x557B884 VA: 0x557B884 Slot: 6
	public override void Cache() { }

	// RVA: 0x557B92C Offset: 0x557B92C VA: 0x557B92C
	public void <>iFixBaseProxy_Cache() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EFirstScalePhase // TypeDefIndex: 32201
{

	// Fields
	public int value__; // 0x0
	public const UIHudMinimapController.EFirstScalePhase Waiting = 0;
	public const UIHudMinimapController.EFirstScalePhase Stable = 1;
	public const UIHudMinimapController.EFirstScalePhase Scaling = 2;
	public const UIHudMinimapController.EFirstScalePhase End = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMinimapMode // TypeDefIndex: 32202
{

	// Fields
	public int value__; // 0x0
	public const UIHudMinimapController.EMinimapMode NorthUp = 0;
	public const UIHudMinimapController.EMinimapMode PlayerUp = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFullEdgeUIFX // TypeDefIndex: 32203
{

	// Fields
	public int value__; // 0x0
	public const UIHudMinimapController.EFullEdgeUIFX EFullEdgeUIFX_None = 0;
	public const UIHudMinimapController.EFullEdgeUIFX EFullEdgeUIFX_TreasureHuntUnderTreasury = 1;
	public const UIHudMinimapController.EFullEdgeUIFX EFullEdgeUIFX_TreasureHuntMap = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32204
{

	// Fields
	public static readonly UIHudMinimapController.<>c <>9; // 0x0
	public static Func<GameplayAffixConfigData, int> <>9__224_0; // 0x8

	// Methods

	// RVA: 0x557B930 Offset: 0x557B930 VA: 0x557B930
	private static void .cctor() { }

	// RVA: 0x557B994 Offset: 0x557B994 VA: 0x557B994
	public void .ctor() { }

	// RVA: 0x557B99C Offset: 0x557B99C VA: 0x557B99C
	internal int <GetGameplayModifierCarouselViewDataList>b__224_0(GameplayAffixConfigData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass98_0 // TypeDefIndex: 32205
{

	// Fields
	public UIHudMinimapController <>4__this; // 0x10
	public Player tar; // 0x18

	// Methods

	// RVA: 0x557B9B4 Offset: 0x557B9B4 VA: 0x557B9B4
	public void .ctor() { }

	// RVA: 0x557B9BC Offset: 0x557B9BC VA: 0x557B9BC
	internal void <OnShowCSGuideMap>b__0() { }
}
