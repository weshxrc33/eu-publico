// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2StartGameController : UILobbyBaseStartGameController, IUIModelDataChangeObserver // TypeDefIndex: 17576
{

	// Fields
	private UILobbyV2StartGameView m_View; // 0xB8
	private const string MAP_MODE_TIPS = "map_mode_tips";
	private const string MAP_MODE_WTA_TIPS = "map_mode_wta_tips";
	private ulong m_LastChangePublicTime; // 0xC0
	private uint m_StartGameCoolDownResumeDelayID; // 0xC8
	private BitArrayBoolean m_GroupModeSelectEnable; // 0xD0
	public bool m_IntraTeamDuel; // 0xD8
	public MHDHIJFMCHE m_GroupMode; // 0xDC
	private MHDHIJFMCHE m_CachedGroupMode; // 0xE0
	private bool m_IsCurrentMapModeIsPeriodicMapMode; // 0xE4
	private bool m_FirstOpenModesPanel; // 0xE5
	private bool m_HasChangeStartIconSkin; // 0xE6
	private bool m_AutoChangeToGroup; // 0xE7
	private bool m_IsNeedSetModeAfterLeaveFromHCLobby; // 0xE8
	private Dictionary<uint, string> m_LabelDescripsDic; // 0xF0
	private Dictionary<uint, List<ResourceID>> m_SpriteResIdsDic; // 0xF8
	private List<ResourceID> m_RankProtectResIDs; // 0x100
	private bool m_OnlyChooseProtectionMap; // 0x108
	private bool m_HasDailyFirstWin; // 0x109
	private bool m_HasRankProtection; // 0x10A
	private bool m_HasBonusEvent; // 0x10B
	private bool m_HasDoubleWinTips; // 0x10C
	private bool m_ShowSeasonYearCloseVFX; // 0x10D
	private const int MapModeViewRightLabelWidth = 200;
	private const int MapModeViewLeftLabelWidth = 276;
	private float m_TimeCloseNewPlayerUnlockFeatureBanner; // 0x110
	private uint m_CloseNewPlayerUnlockFeatureBannerDelayCall; // 0x114
	private const float RankRewardTipsDuration = 60;
	private uint m_CloseRankRewardTipsDelayCall; // 0x118
	private uint m_CloseRankRewardTipsAnimDelayCall; // 0x11C
	private GameObject m_RankRewardUIFX; // 0x120
	private string m_defaultStartIcon; // 0x128
	private string m_LastPlayingAnim; // 0x130
	private UICountDownController m_BanMatchCDCtrl; // 0x138
	private int m_OriginalModesBgHeight; // 0x140
	private uint m_DelayCallForBonusBtn; // 0x144
	private const uint GroupModeSelectNormalLogic = 1;
	private const uint GroupModeSelectUGCLogic = 2;
	private Action m_OnAfterCreateGroupSuccess; // 0x148
	private UIModelUser m_ModelUser; // 0x150
	private UIModelMapOpeningInfo m_ModelMap; // 0x158
	private UIModelPeriodicLadderMatch m_UIModelPeriodicLadderMatch; // 0x160
	private UIModelGroup m_ModelGroup; // 0x168
	private UIModelFriends m_ModelFriends; // 0x170
	private UIModelCustomRoom m_ModelCustomRoom; // 0x178
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x180
	private UIModelLadderMatch m_ModelLadderMatch; // 0x188
	private UIModelSeasonYear m_ModelSeasonYear; // 0x190
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0x198
	private UIModelInventory m_ModelInventory; // 0x1A0
	private UIModelHuntingGround m_ModelHuntingGround; // 0x1A8
	private UIModelOnlineMatch m_ModelOnlineMatch; // 0x1B0
	private UIModelVeteran m_ModelVeteran; // 0x1B8
	private UIModelMatch m_ModelMatch; // 0x1C0
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0x1C8
	private UIModelRankingTips m_ModelRankingTips; // 0x1D0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x1D8
	private UIModelNewPlayerUnlockFeature m_ModelNewPlayerUnlockFeature; // 0x1E0
	private UIModelRankYearReward m_ModelRankYearReward; // 0x1E8
	private UILobbyGroupV2Controller m_GroupCtrl; // 0x1F0
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0x1F8
	private GameObject m_RankProtectSheildVFX; // 0x200
	private UICommonGuideController m_HgSnowGuideCtrl; // 0x208
	private UICommonGuideController m_CraftlandGuideCtrl; // 0x210
	private UILobbyLoadoutController m_LoadoutController; // 0x218
	private UIStandardAdsController m_AdsController; // 0x220
	private UIBRRankIconController m_BRRankIconController; // 0x228
	private UICSRankIconController m_CSRankIconController; // 0x230
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconController; // 0x238
	private bool m_IsSceneEditObserved; // 0x240
	private List<UIModelLobbyAds.AdInfo> m_ListAdInfo; // 0x248
	private const uint TrainingIslandBannerAdId = 79000004;
	private List<AdvertDesc> m_ListAdDesc; // 0x250
	private UITipsNormalController m_SeasonYearTipsCtrl; // 0x258
	private UINewPlayerV3LobbyBannerController m_NewPlayerV3LobbyBannerCtrl; // 0x260
	private UICrossMatchModeBannerController m_CrossMatchModeBannerCtrl; // 0x268
	private UINewPlayerUnlockFeatureBannerController m_NewPlayerUnlockFeatureBannerCtrl; // 0x270
	private UINewbieMissionPromptController m_NewbieMissionPromptCtrl; // 0x278
	private UIVeteranFirstGameMissionPromptController m_VeteranFirstGameMissionPromptCtrl; // 0x280
	private UIGroupRankingTipsBubbleController m_GroupRankingTipsBubbleCtrl; // 0x288
	private const int CDNWIDTH = 280;
	private const int CDNHEIGHT = 58;
	private const int GRIDDOTWIDTH = 26;
	private const int GRIDDOTHEIGHT = 6;
	private const int DOTWIDTH = 22;
	private const int DOTHEIGHT = 6;
	private const int InviteGroupBoxPanelDepth = 30;
	private bool m_HasInitDefaultMode; // 0x290
	private bool m_ShowingNoAvailableMap; // 0x291
	private bool m_StartEnabledBeforeNoAvailableMap; // 0x292
	private MapModeData m_NoAvailableMapPreview; // 0x298
	public bool ShowBigTeamMode; // 0x2A0
	private bool m_MapRPActive; // 0x2A1
	private bool m_BonusRewardActive; // 0x2A2
	private bool m_ChampionshipBonusRewardActive; // 0x2A3
	private bool m_NeedShowFirstGuideMatchGuide; // 0x2A4
	private UILobbyV2StartGameUIFXController m_StartGameUIFXController; // 0x2A8
	private UILobbyV2StartGameTeamModesPanelController m_StartGameTeamModesPanelController; // 0x2B0
	private Func<bool> m_HasGuideInLobby; // 0x2B8
	private bool m_NeedChangePanelDepth; // 0x2C0
	private int CustomPanelDepth; // 0x2C4
	private Vector3 m_DefaultAdsContainerPos; // 0x2C8
	private Vector3 m_DefaultVeteranProtectPos; // 0x2D4
	private Vector3 m_DefaultGroupRankingTipsTransFromPos; // 0x2E0
	private Vector3 m_DefaultNewPlayerConPos; // 0x2EC
	private Vector3 m_DefaultNewbieMissionPromptContainerPos; // 0x2F8
	private bool m_NeedPlayMapModeSelectedUIFX; // 0x304
	private bool m_IsInClanWarTeam; // 0x305
	private static readonly List<Type> s_BaseInterestedModel; // 0x0
	public static List<EventNotify> InterestedEvent; // 0x8

	// Properties
	private MapModeData m_SelectedMapData { get; set; }
	public UIButton LadderBtn { get; }
	public UIWidget LadderBtnGuideWidget { get; }
	public Transform LadderBtnGuideTransform { get; }
	public UIButton EnterGameBtn { get; }
	public UIWidget EnterGameGuideWidget { get; }
	public UIWidget LoadOutGuideWidget { get; }
	public bool IsPlayingInAnim { get; }
	public UIWidget MapModeBtnWidget { get; }
	public UIButton UIButtonmapModeBtn { get; }
	public UISprite UITeamModeBG { get; }
	public UIWidget CsGuideWidget { get; }
	public GameObject MapModeTipsAnim { get; }
	public GameObject LoadOutContainer { get; }
	public UILobbyLoadoutController LoadoutController { get; }
	private UILobbyV2StartGameTeamModesPanelController StartGameTeamModesPanelController { get; }
	private UILobbyV2StartGameController.MapModeViewType CurrentMapModeViewType { get; }
	private bool ShowCraftlandNode { get; }
	public static List<Type> InterestedModel { get; }
	private UILobbyV2StartGameController.TopConSortType CurTopConSortType { get; }

	// Methods

	// RVA: 0x232CFB8 Offset: 0x232CFB8 VA: 0x232CFB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x232D064 Offset: 0x232D064 VA: 0x232D064
	private MapModeData get_m_SelectedMapData() { }

	// RVA: 0x232D0D0 Offset: 0x232D0D0 VA: 0x232D0D0
	private void set_m_SelectedMapData(MapModeData value) { }

	// RVA: 0x232D148 Offset: 0x232D148 VA: 0x232D148
	public UIButton get_LadderBtn() { }

	// RVA: 0x232D1B0 Offset: 0x232D1B0 VA: 0x232D1B0
	public UIWidget get_LadderBtnGuideWidget() { }

	// RVA: 0x232D218 Offset: 0x232D218 VA: 0x232D218
	public Transform get_LadderBtnGuideTransform() { }

	// RVA: 0x232D280 Offset: 0x232D280 VA: 0x232D280
	public UIButton get_EnterGameBtn() { }

	// RVA: 0x232D2E8 Offset: 0x232D2E8 VA: 0x232D2E8
	public UIWidget get_EnterGameGuideWidget() { }

	// RVA: 0x232D350 Offset: 0x232D350 VA: 0x232D350
	public UIWidget get_LoadOutGuideWidget() { }

	// RVA: 0x232D3B0 Offset: 0x232D3B0 VA: 0x232D3B0
	public bool get_IsPlayingInAnim() { }

	// RVA: 0x232D4A8 Offset: 0x232D4A8 VA: 0x232D4A8
	public UIWidget get_MapModeBtnWidget() { }

	// RVA: 0x232D510 Offset: 0x232D510 VA: 0x232D510
	public UIButton get_UIButtonmapModeBtn() { }

	// RVA: 0x232D578 Offset: 0x232D578 VA: 0x232D578
	public UISprite get_UITeamModeBG() { }

	// RVA: 0x232D5E0 Offset: 0x232D5E0 VA: 0x232D5E0
	public UIWidget get_CsGuideWidget() { }

	// RVA: 0x232D648 Offset: 0x232D648 VA: 0x232D648
	public GameObject get_MapModeTipsAnim() { }

	// RVA: 0x232D6B0 Offset: 0x232D6B0 VA: 0x232D6B0
	public GameObject get_LoadOutContainer() { }

	// RVA: 0x232D720 Offset: 0x232D720 VA: 0x232D720
	public UILobbyLoadoutController get_LoadoutController() { }

	// RVA: 0x232D8C4 Offset: 0x232D8C4 VA: 0x232D8C4
	private UILobbyV2StartGameTeamModesPanelController get_StartGameTeamModesPanelController() { }

	// RVA: 0x232DB2C Offset: 0x232DB2C VA: 0x232DB2C
	private UILobbyV2StartGameController.MapModeViewType get_CurrentMapModeViewType() { }

	// RVA: 0x232DBFC Offset: 0x232DBFC VA: 0x232DBFC
	private bool get_ShowCraftlandNode() { }

	// RVA: 0x232DCAC Offset: 0x232DCAC VA: 0x232DCAC
	private static bool ShouldObserveSceneEditForSelectedMap(UIModelMapOpeningInfo modelMap) { }

	// RVA: 0x232DDA4 Offset: 0x232DDA4 VA: 0x232DDA4
	private static bool ShouldPrelistenSceneEdit() { }

	// RVA: 0x232DF90 Offset: 0x232DF90 VA: 0x232DF90
	private static bool ShouldShowUGCUpdateBanner() { }

	// RVA: 0x232E064 Offset: 0x232E064 VA: 0x232E064
	private void EnsureSceneEditObserved() { }

	// RVA: 0x232E130 Offset: 0x232E130 VA: 0x232E130 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x233031C Offset: 0x233031C VA: 0x233031C
	public void AfterInit(bool init = false) { }

	// RVA: 0x23306A4 Offset: 0x23306A4 VA: 0x23306A4
	private void ProcessNewbieProcess() { }

	// RVA: 0x23312CC Offset: 0x23312CC VA: 0x23312CC
	private void OnUGCRecommendMapRegisterClose() { }

	// RVA: 0x2330BAC Offset: 0x2330BAC VA: 0x2330BAC
	private bool ProcessCraftlandPromotionRegisterFlow() { }

	// RVA: 0x23314BC Offset: 0x23314BC VA: 0x23314BC
	private void DelayRefresh() { }

	// RVA: 0x2332780 Offset: 0x2332780 VA: 0x2332780 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x23337F8 Offset: 0x23337F8 VA: 0x23337F8
	private void OnEnterGameBtnClick() { }

	// RVA: 0x2334740 Offset: 0x2334740 VA: 0x2334740
	private void OnTeamModeBtnClick() { }

	// RVA: 0x2334E24 Offset: 0x2334E24 VA: 0x2334E24
	public void OnMapModeBtnClick() { }

	// RVA: 0x2335420 Offset: 0x2335420 VA: 0x2335420
	private void OpenMapMode(MapModeData data) { }

	// RVA: 0x2335AAC Offset: 0x2335AAC VA: 0x2335AAC
	private void OnPentaBtnClick() { }

	// RVA: 0x23365F8 Offset: 0x23365F8 VA: 0x23365F8
	private void OnSquardBtnClick() { }

	// RVA: 0x23366BC Offset: 0x23366BC VA: 0x23366BC
	private void OnDuoBtnClick() { }

	// RVA: 0x2336780 Offset: 0x2336780 VA: 0x2336780
	private void OnSoloBtnClick() { }

	// RVA: 0x23367F0 Offset: 0x23367F0 VA: 0x23367F0
	private void OnResDownloaderClick(uint mapConfigId) { }

	// RVA: 0x23368B8 Offset: 0x23368B8 VA: 0x23368B8
	private void OnTalentBtnClick() { }

	// RVA: 0x2336A18 Offset: 0x2336A18 VA: 0x2336A18
	private void OnInRoomBtnClick() { }

	// RVA: 0x2336B00 Offset: 0x2336B00 VA: 0x2336B00
	private bool IsOpenHippoCrisisLobby() { }

	// RVA: 0x2336BFC Offset: 0x2336BFC VA: 0x2336BFC
	private void OnBanMatchBtnClick() { }

	// RVA: 0x2336CE4 Offset: 0x2336CE4 VA: 0x2336CE4
	private void OnInHippoCrisisBtnClick() { }

	[IDTag(1)]
	[IteratorStateMachine]
	// RVA: 0x2336DA4 Offset: 0x2336DA4 VA: 0x2336DA4
	private IEnumerator CloseGroupModePanel(float seconds) { }

	[IDTag(0)]
	// RVA: 0x2336E68 Offset: 0x2336E68 VA: 0x2336E68
	private void CloseGroupModePanel() { }

	// RVA: 0x2336F2C Offset: 0x2336F2C VA: 0x2336F2C
	private void UpdateSelectedGroupModeUI() { }

	// RVA: 0x2337118 Offset: 0x2337118 VA: 0x2337118
	private void ResetSelectedMapModeView() { }

	// RVA: 0x23376D4 Offset: 0x23376D4 VA: 0x23376D4
	private void UpdateSelectedMapModeUIInternal(bool init = false) { }

	// RVA: 0x233996C Offset: 0x233996C VA: 0x233996C
	private bool IsHonorChallengeSelected() { }

	// RVA: 0x233D15C Offset: 0x233D15C VA: 0x233D15C
	private void UpdateSelectedMapModeUI() { }

	// RVA: 0x233A140 Offset: 0x233A140 VA: 0x233A140
	private void RefreshRankProtectIconInfo(MapModeData selectedMap) { }

	// RVA: 0x2333710 Offset: 0x2333710 VA: 0x2333710
	private void RefreshGroupCtrl() { }

	// RVA: 0x233D258 Offset: 0x233D258 VA: 0x233D258
	private void RefreshNewMapProtection() { }

	// RVA: 0x233DAFC Offset: 0x233DAFC VA: 0x233DAFC
	private void OnIncreaseBtnClick() { }

	// RVA: 0x2333288 Offset: 0x2333288 VA: 0x2333288
	private void RefreshHgSnowGuide() { }

	// RVA: 0x233DE18 Offset: 0x233DE18 VA: 0x233DE18
	private void RefreshLWIntraTeamDuelGuide() { }

	// RVA: 0x2339D74 Offset: 0x2339D74 VA: 0x2339D74
	private void RefreshHuntingGroundUI(bool fromDataChange = false) { }

	[IDTag(0)]
	// RVA: 0x2335B70 Offset: 0x2335B70 VA: 0x2335B70
	private void ChangeGroupMode(MHDHIJFMCHE mode, EGroup.CreateFromType fromType = 1, bool intraTeamDuel = false, bool allowShowPunish = true) { }

	// RVA: 0x233E3FC Offset: 0x233E3FC VA: 0x233E3FC
	private void OnleaveFromHCLobby() { }

	// RVA: 0x233F138 Offset: 0x233F138 VA: 0x233F138
	private void OnDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x233F2BC Offset: 0x233F2BC VA: 0x233F2BC
	private void OnLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x233F3D4 Offset: 0x233F3D4 VA: 0x233F3D4
	private void OnRoomMatchMakingTimeout() { }

	// RVA: 0x23392A4 Offset: 0x23392A4 VA: 0x23392A4
	public void SetDefaultMode() { }

	// RVA: 0x233FE9C Offset: 0x233FE9C VA: 0x233FE9C
	private void SelectDefaultMapMode() { }

	// RVA: 0x2340010 Offset: 0x2340010 VA: 0x2340010
	public void RefreshDefaultUI() { }

	// RVA: 0x23401C8 Offset: 0x23401C8 VA: 0x23401C8
	private void ShowMapModetip(bool ok) { }

	// RVA: 0x2340244 Offset: 0x2340244 VA: 0x2340244
	private void OnCraftlandBtnClick() { }

	// RVA: 0x23404D0 Offset: 0x23404D0 VA: 0x23404D0
	private void OnCraftlandDetailBtnClick() { }

	// RVA: 0x234070C Offset: 0x234070C VA: 0x234070C
	private void OnSlayDragonBuffBtnClick() { }

	[IDTag(1)]
	// RVA: 0x23409D4 Offset: 0x23409D4 VA: 0x23409D4
	private void ChangePublicState(bool isPublic) { }

	[IDTag(0)]
	// RVA: 0x2330460 Offset: 0x2330460 VA: 0x2330460
	private void ChangePublicState(bool isPublic, bool isManual) { }

	[IDTag(1)]
	// RVA: 0x2340A44 Offset: 0x2340A44 VA: 0x2340A44
	private void ChangeGroupMode(ChangeLobbyGroupContext ctx) { }

	// RVA: 0x233E374 Offset: 0x233E374 VA: 0x233E374
	private void RevertGroupMode(MHDHIJFMCHE mode) { }

	// RVA: 0x2340B1C Offset: 0x2340B1C VA: 0x2340B1C
	private bool ChangeMapMode(MapModeData mapData, bool needAutoExpandGroup = false) { }

	// RVA: 0x23427F4 Offset: 0x23427F4 VA: 0x23427F4
	private void AutoSelectGroup() { }

	// RVA: 0x233FD0C Offset: 0x233FD0C VA: 0x233FD0C
	private void RevertMapMode(MapModeData mapData) { }

	[IteratorStateMachine]
	[IDTag(1)]
	// RVA: 0x2342B40 Offset: 0x2342B40 VA: 0x2342B40
	private IEnumerator CloseMapModePanel(float seconds) { }

	[IDTag(0)]
	// RVA: 0x2342C0C Offset: 0x2342C0C VA: 0x2342C0C
	private void CloseMapModePanel(bool init = false) { }

	// RVA: 0x2342D4C Offset: 0x2342D4C VA: 0x2342D4C
	private void CloseModeSelectionPanels(string data) { }

	// RVA: 0x2342F3C Offset: 0x2342F3C VA: 0x2342F3C
	private void OpenGroupUI(bool init = false) { }

	// RVA: 0x2330D5C Offset: 0x2330D5C VA: 0x2330D5C
	private void CheckAndStartFirstGuideMatch() { }

	// RVA: 0x234368C Offset: 0x234368C VA: 0x234368C
	public void CloseGroupV2Ctrl() { }

	// RVA: 0x233A424 Offset: 0x233A424 VA: 0x233A424
	public void RefreshBonusEventInfo(MapModeData mapModeData, MHDHIJFMCHE groupMode) { }

	// RVA: 0x233D1B8 Offset: 0x233D1B8 VA: 0x233D1B8
	private void SetIncreaseBtnView() { }

	// RVA: 0x2331F1C Offset: 0x2331F1C VA: 0x2331F1C
	private void RefreshGameLobbyEnterStyle() { }

	// RVA: 0x2343828 Offset: 0x2343828 VA: 0x2343828
	private void RefreshStartBtnView(string lobbyStartIcon) { }

	// RVA: 0x2343958 Offset: 0x2343958 VA: 0x2343958
	public void RefreshCachedUISelectedData() { }

	// RVA: 0x233E02C Offset: 0x233E02C VA: 0x233E02C
	private bool QuitToSolo() { }

	// RVA: 0x233E140 Offset: 0x233E140 VA: 0x233E140
	private bool CheckGroupMode() { }

	// RVA: 0x2343BD4 Offset: 0x2343BD4 VA: 0x2343BD4 Slot: 57
	public override bool CheckIntraTeamDuel() { }

	// RVA: 0x2343D88 Offset: 0x2343D88 VA: 0x2343D88 Slot: 56
	public override bool CheckPlayerLimits(MHDHIJFMCHE groupMode, bool showTips = true) { }

	// RVA: 0x2341D94 Offset: 0x2341D94 VA: 0x2341D94
	private bool CheckPlayerLimitsAndAutoSelectGroupMode(MHDHIJFMCHE groupMode, bool needAutoExpandGroup = false) { }

	// RVA: 0x233F970 Offset: 0x233F970 VA: 0x233F970
	private bool IsSoloSupported(MapModeData mapData, bool showTips = true) { }

	// RVA: 0x2344300 Offset: 0x2344300 VA: 0x2344300
	private bool HasNoGuideInLobby() { }

	// RVA: 0x2334C88 Offset: 0x2334C88 VA: 0x2334C88
	private bool CheckMapAvailability() { }

	// RVA: 0x233CD58 Offset: 0x233CD58 VA: 0x233CD58
	private void RefreshBanMatchView() { }

	// RVA: 0x2344388 Offset: 0x2344388 VA: 0x2344388
	private void OnEndMatchMaking(EndMatchmakingContext ctx) { }

	// RVA: 0x2331368 Offset: 0x2331368 VA: 0x2331368
	private void SetOverMaskShow(bool show) { }

	// RVA: 0x2331078 Offset: 0x2331078 VA: 0x2331078
	private void CheckAndStartSinglePlayerForceTutorialGame() { }

	// RVA: 0x23443F4 Offset: 0x23443F4 VA: 0x23443F4
	private void LoadSinglePlayerForceTutorialGame() { }

	// RVA: 0x23447D4 Offset: 0x23447D4 VA: 0x23447D4
	public void RefreshGroupLeaderView() { }

	// RVA: 0x23448BC Offset: 0x23448BC VA: 0x23448BC
	private void SetShowSeasonYearReturnVFX() { }

	// RVA: 0x2339048 Offset: 0x2339048 VA: 0x2339048
	private void EnableModeSelectionButtons(bool v) { }

	// RVA: 0x2344920 Offset: 0x2344920 VA: 0x2344920
	private void UpdateUGCMask(bool showModeMask) { }

	// RVA: 0x2344AC0 Offset: 0x2344AC0 VA: 0x2344AC0
	private void OnMatchmakingHide() { }

	// RVA: 0x2344CA0 Offset: 0x2344CA0 VA: 0x2344CA0
	private void OnMatchmakingShow() { }

	// RVA: 0x2344E40 Offset: 0x2344E40 VA: 0x2344E40
	private void OnRoomHangupEndShow() { }

	// RVA: 0x23326EC Offset: 0x23326EC VA: 0x23326EC
	private void OnRoomHangupHide() { }

	// RVA: 0x233A7E8 Offset: 0x233A7E8 VA: 0x233A7E8
	private void RefreshOptionalMapResDownloader() { }

	// RVA: 0x2345A10 Offset: 0x2345A10 VA: 0x2345A10
	private void OnHGDifficultyChoose(uint mapDifficulty, uint gameMode) { }

	// RVA: 0x2345E34 Offset: 0x2345E34 VA: 0x2345E34
	private void ShowHGDifficultyChoose(MapModeData data) { }

	// RVA: 0x2346044 Offset: 0x2346044 VA: 0x2346044
	private void ChangeGroupUIState() { }

	// RVA: 0x2345EB0 Offset: 0x2345EB0 VA: 0x2345EB0
	private void OpenPVEDifficultyChooseUI(uint gameMode) { }

	// RVA: 0x233E524 Offset: 0x233E524 VA: 0x233E524
	private void OnMapModeSelected(UiMapModeSelectedContext param) { }

	// RVA: 0x23460D0 Offset: 0x23460D0 VA: 0x23460D0
	private void OnMapModeSelectedPlayUIFX() { }

	// RVA: 0x23464E4 Offset: 0x23464E4 VA: 0x23464E4
	private void OnGameModeVisibleChange(bool data) { }

	// RVA: 0x2343288 Offset: 0x2343288 VA: 0x2343288
	public void StartFirstGuideMatchmakingSolo(bool isTutorialBr, bool isTutorialCS) { }

	// RVA: 0x2346560 Offset: 0x2346560 VA: 0x2346560
	private void OptionalDownloadStateChange() { }

	// RVA: 0x23315BC Offset: 0x23315BC VA: 0x23315BC
	private void ShowSeasonRedPoint() { }

	// RVA: 0x2346950 Offset: 0x2346950 VA: 0x2346950
	private void RefreshLadderRedPointVisible() { }

	// RVA: 0x2346ACC Offset: 0x2346ACC VA: 0x2346ACC
	private void RefreshRankRewardTips() { }

	// RVA: 0x23323D8 Offset: 0x23323D8 VA: 0x23323D8
	private void TryShowRankRewardTips() { }

	// RVA: 0x2346B58 Offset: 0x2346B58 VA: 0x2346B58
	private void HideRankRewardTips() { }

	// RVA: 0x2347020 Offset: 0x2347020 VA: 0x2347020
	private void DoHideRankRewardTips() { }

	// RVA: 0x2346E98 Offset: 0x2346E98 VA: 0x2346E98
	private void ShowRankRewardUIFX() { }

	// RVA: 0x2346DE4 Offset: 0x2346DE4 VA: 0x2346DE4
	private void CancelCloseRankRewardTipsAnimDelayCall() { }

	// RVA: 0x2333608 Offset: 0x2333608 VA: 0x2333608
	private void ShowSeasonYearReturnVFX() { }

	[IDTag(1)]
	// RVA: 0x234715C Offset: 0x234715C VA: 0x234715C
	private void SetShowSpecialMissionCloseVFX() { }

	[IDTag(0)]
	// RVA: 0x233369C Offset: 0x233369C VA: 0x233369C
	private void SetShowSpecialMissionCloseVFX(bool show) { }

	// RVA: 0x23471EC Offset: 0x23471EC VA: 0x23471EC
	private void OnEnterClanWarTeam() { }

	// RVA: 0x23472D0 Offset: 0x23472D0 VA: 0x23472D0
	private void OnExitClanWarTeam() { }

	// RVA: 0x23473CC Offset: 0x23473CC VA: 0x23473CC
	private void OnGroupQuit() { }

	// RVA: 0x2347500 Offset: 0x2347500 VA: 0x2347500
	private bool CheckIsMapAvailabe() { }

	// RVA: 0x2332FF0 Offset: 0x2332FF0 VA: 0x2332FF0
	private void RefreshInHippoCrisisState() { }

	// RVA: 0x23455D0 Offset: 0x23455D0 VA: 0x23455D0
	private void RefreshStartBtnColor() { }

	// RVA: 0x2344FD0 Offset: 0x2344FD0 VA: 0x2344FD0
	private MapModeData GetAlternativePeriodicMapData() { }

	// RVA: 0x2347C1C Offset: 0x2347C1C VA: 0x2347C1C
	private void OnGroupCreateSuccess() { }

	// RVA: 0x2347D14 Offset: 0x2347D14 VA: 0x2347D14
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x23481E8 Offset: 0x23481E8 VA: 0x23481E8
	private void OnUICloseCreateRoom() { }

	[IDTag(1)]
	// RVA: 0x23482F8 Offset: 0x23482F8 VA: 0x23482F8
	private void OnGroupInfoSync() { }

	[IDTag(0)]
	// RVA: 0x233081C Offset: 0x233081C VA: 0x233081C
	private void OnGroupInfoSync(bool init) { }

	// RVA: 0x234835C Offset: 0x234835C VA: 0x234835C
	private void OnGroupChangeGroupModeNtf(uint groupMode, bool intraTeamDuel) { }

	// RVA: 0x2348504 Offset: 0x2348504 VA: 0x2348504
	private void OnCreateGroupFail() { }

	// RVA: 0x2348580 Offset: 0x2348580 VA: 0x2348580
	private void OnCompatibleLoginStart() { }

	// RVA: 0x233FDA4 Offset: 0x233FDA4 VA: 0x233FDA4
	public void RefreshRightBottomGroupModeUI() { }

	// RVA: 0x23485E0 Offset: 0x23485E0 VA: 0x23485E0
	private void OnRoomOpen() { }

	// RVA: 0x234864C Offset: 0x234864C VA: 0x234864C
	private void OnWorkShopMapSelected() { }

	// RVA: 0x2348978 Offset: 0x2348978 VA: 0x2348978
	private void OnWorkshopRequestInfo(bool isRequesting) { }

	// RVA: 0x2348BB4 Offset: 0x2348BB4 VA: 0x2348BB4
	private void OnFefreshAfterRestartMatchMaking() { }

	// RVA: 0x2348C38 Offset: 0x2348C38 VA: 0x2348C38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2349030 Offset: 0x2349030 VA: 0x2349030 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x23493F4 Offset: 0x23493F4 VA: 0x23493F4 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x234AB18 Offset: 0x234AB18 VA: 0x234AB18
	public static List<Type> get_InterestedModel() { }

	// RVA: 0x2331C70 Offset: 0x2331C70 VA: 0x2331C70
	private void RefreshLoadoutView() { }

	// RVA: 0x2339598 Offset: 0x2339598 VA: 0x2339598
	private void RefreshDailyFirstWin() { }

	// RVA: 0x2339780 Offset: 0x2339780 VA: 0x2339780
	private void RefreshDoubleWinTips() { }

	// RVA: 0x23436F4 Offset: 0x23436F4 VA: 0x23436F4
	private void RefreshBonusIcons() { }

	// RVA: 0x2345708 Offset: 0x2345708 VA: 0x2345708
	private void RefreshNormalViewAndBonusVeiwIconForDownload() { }

	// RVA: 0x233B7B0 Offset: 0x233B7B0 VA: 0x233B7B0
	private void RefreshLadderContainerView() { }

	// RVA: 0x233CA78 Offset: 0x233CA78 VA: 0x233CA78
	private void RefreshCraftLandDetailBtn() { }

	// RVA: 0x233CBC8 Offset: 0x233CBC8 VA: 0x233CBC8
	private void RefreshMapModeView() { }

	// RVA: 0x234A5D0 Offset: 0x234A5D0 VA: 0x234A5D0
	private void TryRefreshCSCrossModeView() { }

	// RVA: 0x234A6FC Offset: 0x234A6FC VA: 0x234A6FC
	private void TryRefreshBRCrossModeView() { }

	// RVA: 0x234B010 Offset: 0x234B010 VA: 0x234B010
	private void OnLadderBtnClick() { }

	// RVA: 0x234B92C Offset: 0x234B92C VA: 0x234B92C
	private void OnRankRewardBtnClick() { }

	// RVA: 0x234BA54 Offset: 0x234BA54 VA: 0x234BA54
	private void RefreshAdsView() { }

	// RVA: 0x234CFE4 Offset: 0x234CFE4 VA: 0x234CFE4
	private bool IsShowAdsContainer() { }

	// RVA: 0x234D064 Offset: 0x234D064 VA: 0x234D064
	private bool IsShowTrainingIslandBanner() { }

	// RVA: 0x234D254 Offset: 0x234D254 VA: 0x234D254
	private void RefreshTrainingIslandBanner() { }

	// RVA: 0x234DA74 Offset: 0x234DA74 VA: 0x234DA74
	private void OnClickStandardAds(UiStandardAdsClickContext ctx) { }

	// RVA: 0x234A1E0 Offset: 0x234A1E0 VA: 0x234A1E0
	private void RefreshGamePattern() { }

	// RVA: 0x23328FC Offset: 0x23328FC VA: 0x23328FC
	private void RefreshGameModeSelectedText() { }

	// RVA: 0x234DE04 Offset: 0x234DE04 VA: 0x234DE04
	private void RefreshVeteranProtectUI() { }

	// RVA: 0x2339AB8 Offset: 0x2339AB8 VA: 0x2339AB8
	private void RefreshCSPeakGameModeLabel() { }

	// RVA: 0x234E32C Offset: 0x234E32C VA: 0x234E32C
	private void Update() { }

	// RVA: 0x234E1A8 Offset: 0x234E1A8 VA: 0x234E1A8
	private bool IsShowVeteranProtect() { }

	// RVA: 0x234ACE8 Offset: 0x234ACE8 VA: 0x234ACE8
	private void RefreshRankProtectShieldVFX(bool isShow) { }

	// RVA: 0x234AF50 Offset: 0x234AF50 VA: 0x234AF50
	private bool IsShowCSRankProtectShieldVFX() { }

	// RVA: 0x234AFB0 Offset: 0x234AFB0 VA: 0x234AFB0
	private bool IsShowBRRankProtectShieldVFX() { }

	// RVA: 0x23452E8 Offset: 0x23452E8 VA: 0x23452E8
	private void ShowCommonMapResDownloader(uint mapConfigID, bool needToDownload) { }

	// RVA: 0x2334198 Offset: 0x2334198 VA: 0x2334198
	private void RefreshNoAvailableMapView() { }

	// RVA: 0x23319E8 Offset: 0x23319E8 VA: 0x23319E8
	private void RefreshDefaultLabelText() { }

	// RVA: 0x234E400 Offset: 0x234E400 VA: 0x234E400
	public void NewbieMatchGameGuide() { }

	// RVA: 0x234E6FC Offset: 0x234E6FC VA: 0x234E6FC
	public void SetGuideInLobbyFunc(Func<bool> hasHasGuideInLobbyFunc) { }

	// RVA: 0x234E764 Offset: 0x234E764 VA: 0x234E764
	private UILobbyV2StartGameController.TopConSortType get_CurTopConSortType() { }

	// RVA: 0x233213C Offset: 0x233213C VA: 0x233213C
	private void RefreshTopContainerView() { }

	// RVA: 0x234ED78 Offset: 0x234ED78 VA: 0x234ED78
	private void ResetTopConUI(UILobbyV2StartGameController.TopConSortType type, bool isRankingTipsCache = false) { }

	// RVA: 0x2350A14 Offset: 0x2350A14 VA: 0x2350A14
	private void ResetDefaultPos() { }

	// RVA: 0x2348F74 Offset: 0x2348F74 VA: 0x2348F74
	private void CancelCloseNewPlayerUnlockFeatureBannerDelayCall() { }

	// RVA: 0x234FE48 Offset: 0x234FE48 VA: 0x234FE48
	private void RefreshNewPlayerUnlockFeatureBanner() { }

	// RVA: 0x2350354 Offset: 0x2350354 VA: 0x2350354
	private void RefreshNewPlayerFeatureTempUnlockView() { }

	// RVA: 0x234EC58 Offset: 0x234EC58 VA: 0x234EC58
	private bool IsShowNewbieMissionPrompt() { }

	// RVA: 0x23503C0 Offset: 0x23503C0 VA: 0x23503C0
	private void RefreshNewbieMissionPromptView() { }

	// RVA: 0x2350B24 Offset: 0x2350B24 VA: 0x2350B24
	private void HideNewbieMissionPromptView() { }

	// RVA: 0x234E248 Offset: 0x234E248 VA: 0x234E248
	private void HideVeteranFirstGameMissionPromptView() { }

	// RVA: 0x2350724 Offset: 0x2350724 VA: 0x2350724
	private bool CheckAndRefreshGroupRankingTips() { }

	// RVA: 0x234A828 Offset: 0x234A828 VA: 0x234A828
	private void ForceCreateAndShowGroupRankingTipsBubbleForDebug() { }

	// RVA: 0x234FB90 Offset: 0x234FB90 VA: 0x234FB90
	private void RefreshCrossModeBanner(JAOINJHFCPM matchMode) { }

	// RVA: 0x234F520 Offset: 0x234F520 VA: 0x234F520
	private void RefreshNewPlayerUI() { }

	// RVA: 0x234F810 Offset: 0x234F810 VA: 0x234F810
	private void RefreshClanWarNode() { }

	// RVA: 0x234F1C8 Offset: 0x234F1C8 VA: 0x234F1C8
	private void RefreshCraftlandNode(UILobbyV2StartGameController.TopConSortType dualType = 99) { }

	[IDTag(1)]
	// RVA: 0x2350C78 Offset: 0x2350C78 VA: 0x2350C78
	private void ShowCraftlandGuide() { }

	[IDTag(0)]
	// RVA: 0x233F59C Offset: 0x233F59C VA: 0x233F59C
	private void ShowCraftlandGuide(bool isNewbieGuide) { }

	// RVA: 0x23301F4 Offset: 0x23301F4 VA: 0x23301F4
	private void InitDefaultPos() { }

	// RVA: 0x2350CDC Offset: 0x2350CDC VA: 0x2350CDC
	public void SetPanelDepth(int depth) { }

	// RVA: 0x2337234 Offset: 0x2337234 VA: 0x2337234
	private void PlayNormalVeiwAnimationByIndex(int index) { }

	// RVA: 0x2350DDC Offset: 0x2350DDC VA: 0x2350DDC
	public void PlayInAnim(bool isSkipLast = false) { }

	// RVA: 0x2350EE0 Offset: 0x2350EE0 VA: 0x2350EE0
	public void PlayOutAnim(bool isSkipLast = false) { }

	// RVA: 0x2350FE4 Offset: 0x2350FE4 VA: 0x2350FE4
	public Transform GetMainTransform() { }

	// RVA: 0x2351044 Offset: 0x2351044 VA: 0x2351044
	public void .ctor() { }

	// RVA: 0x2351244 Offset: 0x2351244 VA: 0x2351244
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x23537FC Offset: 0x23537FC VA: 0x23537FC
	private void <CheckAndStartFirstGuideMatch>b__209_0() { }

	[CompilerGenerated]
	// RVA: 0x2353804 Offset: 0x2353804 VA: 0x2353804
	private void <RefreshBanMatchView>b__224_0() { }

	[CompilerGenerated]
	// RVA: 0x2353808 Offset: 0x2353808 VA: 0x2353808
	private void <LoadSinglePlayerForceTutorialGame>b__228_1() { }

	[CompilerGenerated]
	// RVA: 0x2353810 Offset: 0x2353810 VA: 0x2353810
	private void <RefreshOptionalMapResDownloader>b__237_0() { }

	[CompilerGenerated]
	// RVA: 0x2353830 Offset: 0x2353830 VA: 0x2353830
	private void <RefreshOptionalMapResDownloader>b__237_3() { }

	[CompilerGenerated]
	// RVA: 0x2353850 Offset: 0x2353850 VA: 0x2353850
	private void <TryShowRankRewardTips>b__252_0() { }

	[CompilerGenerated]
	// RVA: 0x2353858 Offset: 0x2353858 VA: 0x2353858
	private void <HideRankRewardTips>b__253_0() { }

	[CompilerGenerated]
	// RVA: 0x2353860 Offset: 0x2353860 VA: 0x2353860
	private bool <OnWorkShopMapSelected>b__277_0(uint a) { }

	[CompilerGenerated]
	// RVA: 0x23538D4 Offset: 0x23538D4 VA: 0x23538D4
	private bool <RefreshNoAvailableMapView>b__314_0(MapOpeningInfo info) { }

	[CompilerGenerated]
	// RVA: 0x235392C Offset: 0x235392C VA: 0x235392C
	private void <NewbieMatchGameGuide>b__316_0() { }

	[CompilerGenerated]
	// RVA: 0x23539E4 Offset: 0x23539E4 VA: 0x23539E4
	private void <RefreshNewPlayerUnlockFeatureBanner>b__324_0() { }

	[CompilerGenerated]
	// RVA: 0x2353AC8 Offset: 0x2353AC8 VA: 0x2353AC8
	private void <ShowCraftlandGuide>b__337_0() { }

	// RVA: 0x2353B0C Offset: 0x2353B0C VA: 0x2353B0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2353B14 Offset: 0x2353B14 VA: 0x2353B14
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2353B1C Offset: 0x2353B1C VA: 0x2353B1C
	public bool <>iFixBaseProxy_CheckIntraTeamDuel() { }

	// RVA: 0x2353B24 Offset: 0x2353B24 VA: 0x2353B24
	public bool <>iFixBaseProxy_CheckPlayerLimits(MHDHIJFMCHE P0, bool P1) { }

	// RVA: 0x2353B2C Offset: 0x2353B2C VA: 0x2353B2C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TopConSortType // TypeDefIndex: 17560
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2StartGameController.TopConSortType TrainingIslandBanner = -1;
	public const UILobbyV2StartGameController.TopConSortType BRCrossMode = 0;
	public const UILobbyV2StartGameController.TopConSortType CSCrossMode = 1;
	public const UILobbyV2StartGameController.TopConSortType NewPlayerFeatureTempUnlock = 2;
	public const UILobbyV2StartGameController.TopConSortType NewPlayerUnlockFeature = 3;
	public const UILobbyV2StartGameController.TopConSortType NewPlayer = 4;
	public const UILobbyV2StartGameController.TopConSortType Veteran = 5;
	public const UILobbyV2StartGameController.TopConSortType AdsCdn = 6;
	public const UILobbyV2StartGameController.TopConSortType ClanWar = 7;
	public const UILobbyV2StartGameController.TopConSortType RankingTipsBubble = 8;
	public const UILobbyV2StartGameController.TopConSortType NewbieMissionPrompt = 9;
	public const UILobbyV2StartGameController.TopConSortType Max = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECombinationTipsType // TypeDefIndex: 17561
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2StartGameController.ECombinationTipsType DailyFirstWin = 0;
	public const UILobbyV2StartGameController.ECombinationTipsType RankProtection = 1;
	public const UILobbyV2StartGameController.ECombinationTipsType IncreaseBtn = 2;
	public const UILobbyV2StartGameController.ECombinationTipsType Max = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MapModeViewType // TypeDefIndex: 17562
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2StartGameController.MapModeViewType LeftPos = 0;
	public const UILobbyV2StartGameController.MapModeViewType RightPos = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17563
{

	// Fields
	public static readonly UILobbyV2StartGameController.<>c <>9; // 0x0
	public static Action <>9__158_2; // 0x8
	public static Converter<MapModeData, uint> <>9__186_0; // 0x10
	public static Converter<MapModeData, uint> <>9__202_0; // 0x18
	public static Action <>9__220_2; // 0x20
	public static Action <>9__228_0; // 0x28
	public static Comparison<AdvertDesc> <>9__299_0; // 0x30
	public static Comparison<AdvertDesc> <>9__302_0; // 0x38

	// Methods

	// RVA: 0x2358278 Offset: 0x2358278 VA: 0x2358278
	private static void .cctor() { }

	// RVA: 0x23582DC Offset: 0x23582DC VA: 0x23582DC
	public void .ctor() { }

	// RVA: 0x23582E4 Offset: 0x23582E4 VA: 0x23582E4
	internal void <OnEnterGameBtnClick>b__158_2() { }

	// RVA: 0x2358408 Offset: 0x2358408 VA: 0x2358408
	internal uint <ChangeGroupMode>b__186_0(MapModeData x) { }

	// RVA: 0x2358420 Offset: 0x2358420 VA: 0x2358420
	internal uint <ChangeMapMode>b__202_0(MapModeData x) { }

	// RVA: 0x2358438 Offset: 0x2358438 VA: 0x2358438
	internal void <CheckPlayerLimitsAndAutoSelectGroupMode>b__220_2() { }

	// RVA: 0x235843C Offset: 0x235843C VA: 0x235843C
	internal void <LoadSinglePlayerForceTutorialGame>b__228_0() { }

	// RVA: 0x23584E0 Offset: 0x23584E0 VA: 0x23584E0
	internal int <RefreshAdsView>b__299_0(AdvertDesc a, AdvertDesc b) { }

	// RVA: 0x235850C Offset: 0x235850C VA: 0x235850C
	internal int <RefreshTrainingIslandBanner>b__302_0(AdvertDesc a, AdvertDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass158_0 // TypeDefIndex: 17564
{

	// Fields
	public UIMatchMakingManager matchMakingManager; // 0x10
	public UILobbyV2StartGameController <>4__this; // 0x18

	// Methods

	// RVA: 0x2358538 Offset: 0x2358538 VA: 0x2358538
	public void .ctor() { }

	// RVA: 0x2358540 Offset: 0x2358540 VA: 0x2358540
	internal void <OnEnterGameBtnClick>b__0() { }

	// RVA: 0x235855C Offset: 0x235855C VA: 0x235855C
	internal void <OnEnterGameBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass211_0 // TypeDefIndex: 17565
{

	// Fields
	public UILobbyV2StartGameController <>4__this; // 0x10
	public MapModeData mapModeData; // 0x18
	public MHDHIJFMCHE groupMode; // 0x20

	// Methods

	// RVA: 0x2358638 Offset: 0x2358638 VA: 0x2358638
	public void .ctor() { }

	// RVA: 0x2358640 Offset: 0x2358640 VA: 0x2358640
	internal void <RefreshBonusEventInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 17566
{

	// Fields
	public UILobbyV2StartGameController <>4__this; // 0x10
	public MapModeData cachedMap; // 0x18

	// Methods

	// RVA: 0x2358668 Offset: 0x2358668 VA: 0x2358668
	public void .ctor() { }

	// RVA: 0x2358670 Offset: 0x2358670 VA: 0x2358670
	internal void <CheckPlayerLimitsAndAutoSelectGroupMode>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_1 // TypeDefIndex: 17567
{

	// Fields
	public List<uint> playerLimitList; // 0x10
	public UILobbyV2StartGameController.<>c__DisplayClass220_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x23586D0 Offset: 0x23586D0 VA: 0x23586D0
	public void .ctor() { }

	// RVA: 0x23586D8 Offset: 0x23586D8 VA: 0x23586D8
	internal void <CheckPlayerLimitsAndAutoSelectGroupMode>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass237_0 // TypeDefIndex: 17568
{

	// Fields
	public UGCSimpleDownloadTask resDownloadTask; // 0x10
	public UILobbyV2StartGameController <>4__this; // 0x18

	// Methods

	// RVA: 0x2358AB0 Offset: 0x2358AB0 VA: 0x2358AB0
	public void .ctor() { }

	// RVA: 0x2358AB8 Offset: 0x2358AB8 VA: 0x2358AB8
	internal void <RefreshOptionalMapResDownloader>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass237_1 // TypeDefIndex: 17569
{

	// Fields
	public UIModelMapOpeningInfo.PGCMapInfo pgcMapInfo; // 0x10
	public UILobbyV2StartGameController <>4__this; // 0x18

	// Methods

	// RVA: 0x2358AEC Offset: 0x2358AEC VA: 0x2358AEC
	public void .ctor() { }

	// RVA: 0x2358AF4 Offset: 0x2358AF4 VA: 0x2358AF4
	internal void <RefreshOptionalMapResDownloader>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass237_2 // TypeDefIndex: 17570
{

	// Fields
	public uint mainTagID; // 0x10
	public UILobbyV2StartGameController <>4__this; // 0x18
	public Action <>9__6; // 0x20

	// Methods

	// RVA: 0x2358B24 Offset: 0x2358B24 VA: 0x2358B24
	public void .ctor() { }

	// RVA: 0x2358B2C Offset: 0x2358B2C VA: 0x2358B2C
	internal void <RefreshOptionalMapResDownloader>b__6() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass237_3 // TypeDefIndex: 17571
{

	// Fields
	public UGCSimpleDownloadTask resDownloadTask; // 0x10
	public UILobbyV2StartGameController.<>c__DisplayClass237_2 CS$<>8__locals1; // 0x18
	public Action <>9__5; // 0x20

	// Methods

	// RVA: 0x2358BBC Offset: 0x2358BBC VA: 0x2358BBC
	public void .ctor() { }

	// RVA: 0x2358BC4 Offset: 0x2358BC4 VA: 0x2358BC4
	internal void <RefreshOptionalMapResDownloader>b__4() { }

	// RVA: 0x2359098 Offset: 0x2359098 VA: 0x2359098
	internal void <RefreshOptionalMapResDownloader>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass266_0 // TypeDefIndex: 17572
{

	// Fields
	public uint mapID; // 0x10

	// Methods

	// RVA: 0x2359188 Offset: 0x2359188 VA: 0x2359188
	public void .ctor() { }

	// RVA: 0x2359190 Offset: 0x2359190 VA: 0x2359190
	internal bool <GetAlternativePeriodicMapData>b__0(uint t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass313_0 // TypeDefIndex: 17573
{

	// Fields
	public UILobbyV2StartGameController <>4__this; // 0x10
	public uint mapConfigID; // 0x18

	// Methods

	// RVA: 0x23591BC Offset: 0x23591BC VA: 0x23591BC
	public void .ctor() { }

	// RVA: 0x23591C4 Offset: 0x23591C4 VA: 0x23591C4
	internal void <ShowCommonMapResDownloader>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseGroupModePanel>d__172 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17574
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public UILobbyV2StartGameController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x23591E8 Offset: 0x23591E8 VA: 0x23591E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2359214 Offset: 0x2359214 VA: 0x2359214 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2359218 Offset: 0x2359218 VA: 0x2359218 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x23592E8 Offset: 0x23592E8 VA: 0x23592E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x23592F0 Offset: 0x23592F0 VA: 0x23592F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2359330 Offset: 0x2359330 VA: 0x2359330 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseMapModePanel>d__205 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17575
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public UILobbyV2StartGameController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2359338 Offset: 0x2359338 VA: 0x2359338
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2359364 Offset: 0x2359364 VA: 0x2359364 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2359368 Offset: 0x2359368 VA: 0x2359368 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x235943C Offset: 0x235943C VA: 0x235943C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2359444 Offset: 0x2359444 VA: 0x2359444 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2359484 Offset: 0x2359484 VA: 0x2359484 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
