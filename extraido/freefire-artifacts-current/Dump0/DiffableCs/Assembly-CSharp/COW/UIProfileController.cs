// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 23095
{

	// Fields
	private bool PetIsActiveAfterTakePhoto; // 0x14C
	private AutoPopup m_AutoPopup; // 0x150
	private UIProfileView m_View; // 0x158
	private UIModelProfile m_Model; // 0x160
	private UIModelCSLadderMatch m_CsLaddermodel; // 0x168
	private UIModelLadderMatch m_LadderModel; // 0x170
	private UIModelPeriodicLadderMatch m_PeriodicLaddermodel; // 0x178
	private UIModelCSPeakTournamentLadderMatch m_CSPeakTournamentLaddermodel; // 0x180
	private UIModelWeaponPower m_WeaponPowerModel; // 0x188
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x190
	private UIModelLeaderBoardTitle m_LeaderBoardTitleModel; // 0x198
	private UIModelSparkPet m_ModelSparkPet; // 0x1A0
	private UIModelPreVeteran m_ModelPreVeteran; // 0x1A8
	private UIModelHuntingGround m_ModelHuntingGround; // 0x1B0
	private UIModelEvoPass m_ModelEvoPass; // 0x1B8
	private UIModelProfileCustom m_ModelCustom; // 0x1C0
	private UIModelQRCode m_ModelQRCode; // 0x1C8
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x1D0
	private List<UIHistoryTeammateController> m_HistoryTeammate; // 0x1D8
	private List<uint> m_GameModeListShowKDRatio; // 0x1E0
	private ProfileFullTab m_ChooseTab; // 0x1E8
	private ProfileShowMatchMode m_ChooseShowMatchMode; // 0x1EC
	private const int m_FightTypeAll = 3;
	private const int m_TrendALL = 3;
	public static int SHOW_EP_LIMIT; // 0x0
	public const string LADDER_MATCH = "TXT_OB5_HISTORY_RANK";
	public const string CASUAL_MATCH = "TXT_OB5_HISTORY_CASUAL";
	public const string ROOM_MATCH = "TXT_OB7_ZJS_CUSTOM_TITLE";
	public const string SAVE_REPLAY_KEY = "SAVE_REPLAY_KEY_OB49";
	public const uint POSITIVE_DELTA_COLOR = 283377506;
	public const uint NEGATIVE_DELTA_COLOR = 268446463;
	public const int RankLeadBoardSize = 100;
	private ulong m_AccoutId; // 0x1F0
	private ClanInfo m_ClanInfo; // 0x1F8
	private int[] m_EwardrobeTypeList; // 0x200
	private List<UIProfileFightDataItemController> m_ProfileFightDataListController; // 0x208
	private UIProfileFightDataItemController m_CurrentShowFightDataController; // 0x210
	private UIProfileFightDataItemController m_PeriodicFightDataController; // 0x218
	private uint[] m_DefaultClothes; // 0x220
	private float m_ScreenshotbgoriginWidth; // 0x228
	private float m_ScreenshotlineoriginWidth; // 0x22C
	private UINavigationUtil.UINavagationProfileType m_profileType; // 0x230
	private UIButton m_LastButton; // 0x238
	private ELive.FollowerType m_CurrentType; // 0x240
	private BaseItemInfo m_PinItemInfo; // 0x248
	private UIEmoteShowPanelController m_EmotePanelController; // 0x250
	private UITakePhotoController m_UITakePhotoController; // 0x258
	private UIReplayNodeController m_ReplayController; // 0x260
	private UIProfileCreditController m_CreditController; // 0x268
	private UIProfileReportController m_ReportController; // 0x270
	private UIReplayKitNodeController m_ReplayKitController; // 0x278
	private UIProfileAlbumController m_AlbumController; // 0x280
	private UIProfileWeaponNodeController m_WeaponTitleController; // 0x288
	private UIProfileWishListController m_WishListController; // 0x290
	private UIProfileCraftlandController m_CraftlandController; // 0x298
	private UIUGCCreatorLevelIconController m_CreatorLevelIconCtrl; // 0x2A0
	private UIStandardDrawerTabRemakeController m_TabCtrl; // 0x2A8
	private const float OVERVIEW_CARD_WIDTH = 344;
	private const float OVERVIEW_INFO_WIDTH = 637;
	private const float OVERVIEW_CARD_INFO_GAP = 10;
	private const string LOC_OVERVIEW_BR_SHARE_LABEL = "T_31_A_BR_R";
	private const string LOC_OVERVIEW_CS_SHARE_LABEL = "T_31_A_CS_R";
	private const string LOC_OVERVIEW_SEASON_YEAR_SHARE_LABEL = "T_52_ZZ_TITLE_SEASONYEAR";
	private static readonly Vector3 SHARE_CARD_POS; // 0x4
	private static readonly Vector3 SHARE_INFO_POS; // 0x10
	private static readonly Vector3 SHARE_INFO_CENTER_POS; // 0x1C
	private UIProfileOverviewController m_OverviewCtrl; // 0x2B0
	private UIProfileOverviewCardController m_ShareOverviewCardCtrl; // 0x2B8
	private UIProfileOverviewCardInfoController m_ShareOverviewInfoCtrl; // 0x2C0
	private UIProfileOverviewCardInfoBigController m_ShareOverviewInfoBigCtrl; // 0x2C8
	private uint m_PendingOverviewSeasonYearId; // 0x2D0
	private uint m_PendingOverviewSeasonId; // 0x2D4
	private bool IsShowAlbumGuide; // 0x2D8
	private bool m_BtnMarryState; // 0x2D9
	private bool m_BtnPrimeState; // 0x2DA
	private bool m_BtnStreamingState; // 0x2DB
	private bool m_BtnAddfriendState; // 0x2DC
	private bool m_BtnShareBtnState; // 0x2DD
	private bool m_BtnCreditState; // 0x2DE
	private bool m_BtnCreatorLvState; // 0x2DF
	private bool m_BtnGameBuffState; // 0x2E0
	private bool m_BtnCustomProfileBtnState; // 0x2E1
	private bool m_BtnQRCodeState; // 0x2E2
	private bool m_BtnLimitedTimeRankState; // 0x2E3
	private bool m_FightBrMenuState; // 0x2E4
	private bool m_FightCsMenuState; // 0x2E5
	private bool m_Deslabel1State; // 0x2E6
	private bool m_ProfileNodeALlShareState; // 0x2E7
	private bool m_ProfileNodeRulteState; // 0x2E8
	private bool m_HistoryGotoButton; // 0x2E9
	private bool isShowMarry; // 0x2EA
	private bool isFromBoard; // 0x2EB
	private UIPopMenuSmallControler m_ModeCsMenu; // 0x2F0
	private UIPopMenuSmallControler m_ModeBrMenu; // 0x2F8
	private string m_SelectBr; // 0x300
	private string m_SelectCS; // 0x308
	private List<PopMenuData> m_ModeBRMenuList; // 0x310
	private List<PopMenuData> m_ModeCSMenuList; // 0x318
	private List<string> m_ModeStrBRMenuList; // 0x320
	private List<string> m_ModeStrCSMenuList; // 0x328
	private Dictionary<string, uint> m_ModeStrCSMenuListToSubMode; // 0x330
	private string m_SelectedOnLineTime; // 0x338
	private string m_SelectedActiveTime; // 0x340
	private string m_SelectedModePrefer; // 0x348
	private MatchRecordPersonal m_MatchData; // 0x350
	private string[] HistoryProfileItemAnimationArr; // 0x358
	private List<Transform> HistoryProfileItemTranform; // 0x360
	private Vector3 clonePos; // 0x368
	private bool m_HasPlayedProfileEnterTeamAnimtion; // 0x374
	private bool m_IsOccupationSharing; // 0x375
	private bool m_PlayCommonVfx; // 0x376
	private bool m_PlayCsVfx; // 0x377
	private bool m_IsUserSelf; // 0x378
	private bool m_IsFirstShowLevelUpBubble; // 0x379
	private ulong m_UserAccountId; // 0x380
	private ulong m_ClickReplayMatchID; // 0x388
	private bool m_GoposSet; // 0x390
	private ulong m_GoposSubType; // 0x398
	private bool m_FirstEnter; // 0x3A0
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCommonCtrl; // 0x3A8
	private UIProfilePlayerPreferenceSettingPopWndController m_UIProfilePlayerPreferenceSettingPopWndCtrl; // 0x3B0
	private List<MacthAchievementItem> mlistMacthAchievementItems; // 0x3B8
	private uint replayDelayKey; // 0x3C0
	private UIModelAchievement m_ModelAchievement; // 0x3C8
	private UIModelCollection m_ModelCollection; // 0x3D0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x3D8
	private UIModelClan m_ModelClan; // 0x3E0
	private UIModelPrime m_ModelPrime; // 0x3E8
	private UIModelRole m_ModelRole; // 0x3F0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x3F8
	private bool m_OpenRecentVisitor; // 0x400
	private bool m_OpenQRCodeProfile; // 0x401
	private UIProfileSkinPreviewComponentController m_SkinPreviewComponentCtrl; // 0x408
	private List<uint> m_ClothIDList; // 0x410
	private List<uint> m_ClothIDWithoutSetList; // 0x418
	private uint m_WeaponSkinID; // 0x420
	private uint m_GroupAnimID; // 0x424
	private HashSet<uint> m_EffectUnlockItemList; // 0x428
	private bool m_IsNeedGotoCraftlandTab; // 0x430
	private ProfileTab m_ChoosenMainTab; // 0x434
	private Nullable<int> m_ChoosenSubTab; // 0x438
	private static uint m_RequestShowBoardDataOrder; // 0x28
	private UILaunchTagFrameController m_LaunchTag; // 0x440
	private uint m_ShareDelayCall; // 0x448
	private UILimitedTimeRankIconController m_LimitedTimeRankIcon; // 0x450
	private const string m_CreditLevelChangeTabKey = "CreditLevelChangeTabKey";
	private bool m_GoToSettingFromPrime; // 0x458
	private bool m_HasPlayPrimeIn; // 0x459
	private GameObject m_PrimeInAnimObj; // 0x460
	private Animation m_PrimeInAnim; // 0x468
	private float m_PrimeInAnimShowTime; // 0x470
	private uint m_PrimeInAnimDestroyDelayCall; // 0x474
	public bool InSkinPreview; // 0x478
	private UITipsNormalController m_TipsCtrl; // 0x480
	private UISparkPetAvatarWindowController m_SparkPetAvatarWindowController; // 0x488
	public static List<Type> InterestedModel; // 0x30
	private static List<string> UI3DOBJECT_NAMES; // 0x38
	private UIProfileHistoryNodeController m_HistoryNode; // 0x490
	private UIUtils.ScreenshotType m_CurrentScreenshotType; // 0x498
	private GameObject m_CacheHeroicBREffect; // 0x4A0
	private GameObject m_CacheHeroicCSEffect; // 0x4A8
	private uint m_RecentVisitorNewAddNum; // 0x4B0
	private float AVATAR_PREVIEW_BORDER_ORIGINAL; // 0x4B4
	private float AVATAR_PREVIEW_BORDER_RIGHT; // 0x4B8
	private float AVATAR_PREVIEW_BORDER_MID; // 0x4BC
	private float PET_PREVIEW_BORDER_MID; // 0x4C0
	private float PET_PREVIEW_BORDER_LEFT; // 0x4C4
	private float PERSONAL_SHOW_NODE_ORIGINAL; // 0x4C8
	private float PERSONAL_SHOW_NODE_RIGHT; // 0x4CC
	private float BG_ORIGINAL; // 0x4D0
	private float BG_RIGHT; // 0x4D4
	private float BG_MID; // 0x4D8
	private Coroutine m_MovingBGCoroutine; // 0x4E0
	private Coroutine m_MovingAvatarCoroutine; // 0x4E8
	private Coroutine m_MovingPetCoroutine; // 0x4F0
	private bool m_IsSkinPreviewShow; // 0x4F8
	private uint m_AvatarId; // 0x4FC
	private bool m_NeedSwitchAvatar; // 0x500
	private uint m_CurrentSelectItemId; // 0x504
	private const uint m_Rate = 3;
	private const float m_LeftTabItemLength = 214;
	private bool m_PreviewAvatarGunHidden; // 0x508
	private uint m_ShowAvatarAndPlayAnimDelayCall; // 0x50C
	private uint m_ShowOrHideCreatedAvatarDelayCall; // 0x510
	private uint m_AddEmoteHandlerDelayCall; // 0x514
	private uint m_InitAbReadyStateDelayCall; // 0x518
	private bool m_IsAvatarCreating; // 0x51C
	private float m_PetLobbyScale; // 0x520
	private UIMaleAvatar m_Avatar; // 0x528
	private UIPetAvatar m_PetAvatar; // 0x530
	private uint m_AsyncCreateSelfPetTicket; // 0x538
	private uint m_CreatePetAvatarDelayCall; // 0x53C
	private uint m_CreateSparkPetAvatarDelayCall; // 0x540
	private UIProfileOccupationController m_OccupationCtrl; // 0x548
	private UIProfileCustomCellGridController m_LeftGridCtrl; // 0x550
	private UIProfileCustomCellGridController m_RightGridCtrl; // 0x558
	private UIProfilePersonProfileInfoController m_PersonBoardCtrl; // 0x560
	private bool m_IsCustomProfilePreviewShow; // 0x568
	private bool m_IsCustomProfileLeftInfoReady; // 0x569
	private bool m_IsCustomProfileRightInfoReady; // 0x56A
	private bool m_NeedRefreshCustomProfileRightData; // 0x56B
	private uint m_ShareDelayCallProfileCustomGuide; // 0x56C
	private float AVATAR_PREVIEW_BORDER_LEFT; // 0x570
	private float BG_LEFT; // 0x574
	private const float PERSONAL_SHOW_NODE_LEFT = -466;
	private const float PERSONAL_SHOW_NODE_SIZE = 474;
	private const string CLOSE_BTN_NAME = "UI_Common_Window_Close_Icon";
	private const string RETURN_BTN_NME = "UI_Icon_Return";
	private bool m_IsSharing; // 0x578
	private bool m_IsShareWaitingAvatar; // 0x579
	private bool m_IsShareWaitingPet; // 0x57A
	private bool m_IsSharePetNeedSetup; // 0x57B
	private Vector3 SHARE_AVATAR_POSITION_COMMMON; // 0x57C
	private Vector3 SHARE_PET_POSITION_COMMON; // 0x588
	private Vector3 SHARE_PET_POSITION_HISTORY_OFFSET; // 0x594
	private Vector3 SHARE_AVATAR_POSITION_OVERVIEW; // 0x5A0
	private Vector3 SHARE_PET_POSITION_OVERVIEW; // 0x5AC

	// Properties
	private bool ShouldMaskProfileData { get; }
	public UIProfilePersonProfileInfoController PersonBoardCtrl { get; }

	// Methods

	// RVA: 0x3DC4230 Offset: 0x3DC4230 VA: 0x3DC4230
	private bool get_ShouldMaskProfileData() { }

	// RVA: 0x3DC42B4 Offset: 0x3DC42B4 VA: 0x3DC42B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3DC4360 Offset: 0x3DC4360 VA: 0x3DC4360 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3DC74A0 Offset: 0x3DC74A0 VA: 0x3DC74A0
	public static void BeforeInit(ulong accountID, UINavigationUtil.UINavagationProfileType profileType) { }

	// RVA: 0x3DC7B14 Offset: 0x3DC7B14 VA: 0x3DC7B14
	private void OnHistoryDetailClick() { }

	// RVA: 0x3DC7B80 Offset: 0x3DC7B80 VA: 0x3DC7B80
	private void GenerateModeBrMenu() { }

	// RVA: 0x3DC7F2C Offset: 0x3DC7F2C VA: 0x3DC7F2C
	private void OnModeBrMenuSelect(object obj) { }

	// RVA: 0x3DC8684 Offset: 0x3DC8684 VA: 0x3DC8684
	private void GenerateModeCSMenu() { }

	// RVA: 0x3DC8A94 Offset: 0x3DC8A94 VA: 0x3DC8A94
	private void OnModeCSMenuSelect(object obj) { }

	// RVA: 0x3DC91E0 Offset: 0x3DC91E0 VA: 0x3DC91E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3DC9D28 Offset: 0x3DC9D28 VA: 0x3DC9D28 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3DCB910 Offset: 0x3DCB910 VA: 0x3DCB910
	private void RefreshSparkPetSocialAreaLight() { }

	// RVA: 0x3DCAB08 Offset: 0x3DCAB08 VA: 0x3DCAB08
	private void TakePhotoChangeUI(bool isShow) { }

	// RVA: 0x3DCA2EC Offset: 0x3DCA2EC VA: 0x3DCA2EC
	private void InitTabWithChooseTab(bool chooseMainTab) { }

	// RVA: 0x3DCBD54 Offset: 0x3DCBD54 VA: 0x3DCBD54
	private void SetReplayTabVisible() { }

	// RVA: 0x3DCBED4 Offset: 0x3DCBED4 VA: 0x3DCBED4
	private void SetCraftlandTabVisible(bool visible) { }

	// RVA: 0x3DCC0AC Offset: 0x3DCC0AC VA: 0x3DCC0AC
	private void SetTabVisible(bool visible, ProfileTab profileTab) { }

	// RVA: 0x3DCC284 Offset: 0x3DCC284 VA: 0x3DCC284
	private void TrySendLangr(AccountPersonalShowInfo info) { }

	// RVA: 0x3DCC660 Offset: 0x3DCC660 VA: 0x3DCC660 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3DCCB3C Offset: 0x3DCCB3C VA: 0x3DCCB3C Slot: 66
	protected override void OnSendShowTimeEvent(ref string eventLogKey, ref EventLogger.EventPageDetentionTime eventLog) { }

	// RVA: 0x3DCCCAC Offset: 0x3DCCCAC VA: 0x3DCCCAC
	private void RefreshProfileNodeUI(bool flag) { }

	// RVA: 0x3DCBCF0 Offset: 0x3DCBCF0 VA: 0x3DCBCF0
	private void ChooseFirstTab() { }

	// RVA: 0x3DCCD2C Offset: 0x3DCCD2C VA: 0x3DCCD2C
	public void ChooseMainTab(ProfileTab tabIndex) { }

	// RVA: 0x3DCCEB0 Offset: 0x3DCCEB0 VA: 0x3DCCEB0
	private void ChooseSubTab(ProfileTab tabIndex, int subTabIndex) { }

	// RVA: 0x3DCD088 Offset: 0x3DCD088 VA: 0x3DCD088
	public void ShowPrimeIn() { }

	// RVA: 0x3DCD470 Offset: 0x3DCD470 VA: 0x3DCD470 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x3DCDCEC Offset: 0x3DCDCEC VA: 0x3DCDCEC
	private void OnCloseTakePhoto() { }

	// RVA: 0x3DCDB14 Offset: 0x3DCDB14 VA: 0x3DCDB14
	private void OnShowProfileCreditRules() { }

	// RVA: 0x3DCE2DC Offset: 0x3DCE2DC VA: 0x3DCE2DC
	private void OnProfileNodeAllShare() { }

	// RVA: 0x3DCE3CC Offset: 0x3DCE3CC VA: 0x3DCE3CC
	private void OnTakePhotoBtnClick() { }

	// RVA: 0x3DCEA6C Offset: 0x3DCEA6C VA: 0x3DCEA6C
	public void ShowHidePetInTakePhoto(bool show) { }

	// RVA: 0x3DCEB6C Offset: 0x3DCEB6C VA: 0x3DCEB6C
	private void OnRecentVisitorBtnClick() { }

	// RVA: 0x3DCED10 Offset: 0x3DCED10 VA: 0x3DCED10
	private void OnPersonalQRCodeBtnClick() { }

	// RVA: 0x3DCEF04 Offset: 0x3DCEF04 VA: 0x3DCEF04
	private void OnHistoryGotoBtnClick() { }

	// RVA: 0x3DCF4B0 Offset: 0x3DCF4B0 VA: 0x3DCF4B0
	private void OnPhotoWallBtnClick() { }

	// RVA: 0x3DCF630 Offset: 0x3DCF630 VA: 0x3DCF630
	private void OnAddFriendCountLimitReject(ulong value) { }

	// RVA: 0x3DCF6BC Offset: 0x3DCF6BC VA: 0x3DCF6BC Slot: 73
	public override List<string> GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3DCF770 Offset: 0x3DCF770 VA: 0x3DCF770
	private void CreateTabCtrl() { }

	// RVA: 0x3DCF988 Offset: 0x3DCF988 VA: 0x3DCF988
	private void CreateAllTab() { }

	// RVA: 0x3DD21D8 Offset: 0x3DD21D8 VA: 0x3DD21D8
	private void Update() { }

	// RVA: 0x3DD1900 Offset: 0x3DD1900 VA: 0x3DD1900
	private void SetTabView() { }

	// RVA: 0x3DD2344 Offset: 0x3DD2344 VA: 0x3DD2344
	private void SetBannedStateTabVisible() { }

	// RVA: 0x3DCFB0C Offset: 0x3DCFB0C VA: 0x3DCFB0C
	private void CreateGalleryTab() { }

	// RVA: 0x3DCE9A0 Offset: 0x3DCE9A0 VA: 0x3DCE9A0
	private void ClearAlbumGuide() { }

	// RVA: 0x3DD2514 Offset: 0x3DD2514 VA: 0x3DD2514
	private void CreateOverViewTab() { }

	// RVA: 0x3DCFCBC Offset: 0x3DCFCBC VA: 0x3DCFCBC
	private void CreateOverViewTabV2() { }

	// RVA: 0x3DD29BC Offset: 0x3DD29BC VA: 0x3DD29BC
	private void ShowOverviewNode(ProfileFullTab tab, ProfileOverviewTab mode) { }

	// RVA: 0x3DD2F24 Offset: 0x3DD2F24 VA: 0x3DD2F24
	private static ProfileShowMatchMode GetOverviewShowMatchMode(ProfileOverviewTab mode) { }

	// RVA: 0x3DD2EB0 Offset: 0x3DD2EB0 VA: 0x3DD2EB0
	private static UIUtils.ScreenshotType GetOverviewScreenshotType(ProfileOverviewTab mode) { }

	// RVA: 0x3DD2F94 Offset: 0x3DD2F94 VA: 0x3DD2F94
	private static bool IsOverviewTab(ProfileFullTab tab) { }

	// RVA: 0x3DD2FFC Offset: 0x3DD2FFC VA: 0x3DD2FFC
	public void ShowOverview(ProfileOverviewTab mode, uint seasonYearId = 0, uint seasonId = 0) { }

	// RVA: 0x3DD0798 Offset: 0x3DD0798 VA: 0x3DD0798
	private void CreateHistoryTab() { }

	// RVA: 0x3DD3088 Offset: 0x3DD3088 VA: 0x3DD3088
	private StandardSubTabItemViewData CreateAlbumSubTabData() { }

	// RVA: 0x3DD0B9C Offset: 0x3DD0B9C VA: 0x3DD0B9C
	private void CreateRecordingsTab() { }

	// RVA: 0x3DD1744 Offset: 0x3DD1744 VA: 0x3DD1744
	private void CreateCarftlandTab() { }

	// RVA: 0x3DD1258 Offset: 0x3DD1258 VA: 0x3DD1258
	private void CreateHonorScoreTab() { }

	// RVA: 0x3DD1554 Offset: 0x3DD1554 VA: 0x3DD1554
	private void CreateWishListTab() { }

	// RVA: 0x3DD0A04 Offset: 0x3DD0A04 VA: 0x3DD0A04
	private void CreateWeaponTitleTab() { }

	// RVA: 0x3DC7228 Offset: 0x3DC7228 VA: 0x3DC7228
	private void SetProfileFightDataVisible(ProfileFullTab profileFullTab) { }

	// RVA: 0x3DD31BC Offset: 0x3DD31BC VA: 0x3DD31BC
	private void ShowCsNodeALLbtn() { }

	// RVA: 0x3DD3294 Offset: 0x3DD3294 VA: 0x3DD3294
	private void OnShowAvatarEmotePanel() { }

	// RVA: 0x3DD3778 Offset: 0x3DD3778 VA: 0x3DD3778
	private void OnUpdateLegPos() { }

	// RVA: 0x3DD3864 Offset: 0x3DD3864 VA: 0x3DD3864
	private void OnCloseEmotePanel() { }

	// RVA: 0x3DD393C Offset: 0x3DD393C VA: 0x3DD393C
	private void RefreshProfileFightListVfxState(bool show, int index) { }

	// RVA: 0x3DD3CD4 Offset: 0x3DD3CD4 VA: 0x3DD3CD4
	private void ShowDetailDataPanelAnimation(uint groupMode, bool show) { }

	// RVA: 0x3DD3F60 Offset: 0x3DD3F60 VA: 0x3DD3F60 Slot: 119
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3DD4DA8 Offset: 0x3DD4DA8 VA: 0x3DD4DA8
	private void ShowPersonalProfile(uint type) { }

	// RVA: 0x3DD8250 Offset: 0x3DD8250 VA: 0x3DD8250
	private void OnAddFriend() { }

	// RVA: 0x3DD8580 Offset: 0x3DD8580 VA: 0x3DD8580
	private void SendShareBtnClickLog() { }

	// RVA: 0x3DD86C8 Offset: 0x3DD86C8 VA: 0x3DD86C8
	private void ShowCreditIcon() { }

	// RVA: 0x3DD87B0 Offset: 0x3DD87B0 VA: 0x3DD87B0
	private void ShowCreatorLvIcon() { }

	// RVA: 0x3DD8B18 Offset: 0x3DD8B18 VA: 0x3DD8B18
	private void ShowLimitedTimeRankIcon() { }

	// RVA: 0x3DD8E34 Offset: 0x3DD8E34 VA: 0x3DD8E34
	private void ShowGameBufIcon() { }

	// RVA: 0x3DD72C8 Offset: 0x3DD72C8 VA: 0x3DD72C8
	private void ShowVBadgeIcon() { }

	// RVA: 0x3DCB230 Offset: 0x3DCB230 VA: 0x3DCB230
	public void RefreshPrimeBg(EProfileBgType type) { }

	// RVA: 0x3DD63A8 Offset: 0x3DD63A8 VA: 0x3DD63A8
	private void RefreshPrimeIcon() { }

	// RVA: 0x3DD8FF8 Offset: 0x3DD8FF8 VA: 0x3DD8FF8
	private void RefreshSimulatorIcon() { }

	// RVA: 0x3DD90DC Offset: 0x3DD90DC VA: 0x3DD90DC
	private void OnSimulatorIconClick() { }

	// RVA: 0x3DD690C Offset: 0x3DD690C VA: 0x3DD690C
	private void ShowMarryInfo() { }

	// RVA: 0x3DD9288 Offset: 0x3DD9288 VA: 0x3DD9288
	private void ShowEquippedLaunchTag() { }

	// RVA: 0x3DD9618 Offset: 0x3DD9618 VA: 0x3DD9618
	private void ShowAccountBannedInfo() { }

	// RVA: 0x3DD6FC8 Offset: 0x3DD6FC8 VA: 0x3DD6FC8
	private void UpdateBannedAccountClanInfo(bool request = true) { }

	// RVA: 0x3DD9B10 Offset: 0x3DD9B10 VA: 0x3DD9B10
	private void UpdateBannedAccountClanIconAndName() { }

	// RVA: 0x3DD98B4 Offset: 0x3DD98B4 VA: 0x3DD98B4
	private void UpdateBannedInfo() { }

	// RVA: 0x3DD5C64 Offset: 0x3DD5C64 VA: 0x3DD5C64
	private void ShowPersonalBoard() { }

	// RVA: 0x3DD6DB8 Offset: 0x3DD6DB8 VA: 0x3DD6DB8
	private void ShowPersonalAvatar(bool force = false) { }

	// RVA: 0x3DC7018 Offset: 0x3DC7018 VA: 0x3DC7018
	private void RefreshUserInfo() { }

	// RVA: 0x3DDA38C Offset: 0x3DDA38C VA: 0x3DDA38C
	private void UpdateHeadshot() { }

	// RVA: 0x3DDA50C Offset: 0x3DDA50C VA: 0x3DDA50C Slot: 120
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3DD71E8 Offset: 0x3DD71E8 VA: 0x3DD71E8
	private void RefreshTeammateFriendBtnShow() { }

	// RVA: 0x3DDA86C Offset: 0x3DDA86C VA: 0x3DDA86C
	public UINavigationUtil.UINavagationProfileType GetProfileType() { }

	// RVA: 0x3DD5138 Offset: 0x3DD5138 VA: 0x3DD5138
	private void ShowHistoryRecord() { }

	// RVA: 0x3DDA8CC Offset: 0x3DDA8CC VA: 0x3DDA8CC
	public void ShowRankHistory(UINavigationUtil.UINavagationProfileType _profileType = 0) { }

	// RVA: 0x3DDA934 Offset: 0x3DDA934 VA: 0x3DDA934
	public void ShowCredit(UINavigationUtil.UINavagationProfileType _profileType, ulong iSubTab) { }

	// RVA: 0x3DDA9B4 Offset: 0x3DDA9B4 VA: 0x3DDA9B4
	public void ShowWeaponTitle() { }

	// RVA: 0x3DDAA10 Offset: 0x3DDAA10 VA: 0x3DDAA10
	public void ShowMVPIngameSignProfile() { }

	// RVA: 0x3DDAC94 Offset: 0x3DDAC94 VA: 0x3DDAC94
	public void ShowLeaderBoardTitleProfile() { }

	// RVA: 0x3DDB06C Offset: 0x3DDB06C VA: 0x3DDB06C
	public void ShowCraftland() { }

	// RVA: 0x3DDB1D0 Offset: 0x3DDB1D0 VA: 0x3DDB1D0
	public void ShowWishList() { }

	// RVA: 0x3DDB320 Offset: 0x3DDB320 VA: 0x3DDB320
	public void ShowReplayKit(ulong iSubTab) { }

	// RVA: 0x3DDB540 Offset: 0x3DDB540 VA: 0x3DDB540 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x3DDB67C Offset: 0x3DDB67C VA: 0x3DDB67C
	public void ShowReplay(ulong iSubTab) { }

	// RVA: 0x3DC69E8 Offset: 0x3DC69E8 VA: 0x3DC69E8
	private void CloseAllNode() { }

	// RVA: 0x3DDB89C Offset: 0x3DDB89C VA: 0x3DDB89C
	private void _ShowRankHistory() { }

	// RVA: 0x3DDB934 Offset: 0x3DDB934 VA: 0x3DDB934 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3DDCB10 Offset: 0x3DDCB10 VA: 0x3DDCB10
	private void BuildOverviewShareView() { }

	// RVA: 0x3DDD588 Offset: 0x3DDD588 VA: 0x3DDD588
	private void ClearOverviewShareView() { }

	// RVA: 0x3DDC7CC Offset: 0x3DDC7CC VA: 0x3DDC7CC
	private void RestoreBtnState() { }

	// RVA: 0x3DDC9AC Offset: 0x3DDC9AC VA: 0x3DDC9AC
	private void RestoreBtnState2() { }

	// RVA: 0x3DDD880 Offset: 0x3DDD880 VA: 0x3DDD880
	private void ResetBtnState2() { }

	// RVA: 0x3DDD9A0 Offset: 0x3DDD9A0 VA: 0x3DDD9A0
	private void ResetBtnState() { }

	// RVA: 0x3DCBB1C Offset: 0x3DCBB1C VA: 0x3DCBB1C
	private void ShowOrHidePreview(bool flag) { }

	// RVA: 0x3DDDE84 Offset: 0x3DDDE84 VA: 0x3DDDE84 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3DDE67C Offset: 0x3DDE67C VA: 0x3DDE67C
	private void OnShareBtnClick() { }

	// RVA: 0x3DDE854 Offset: 0x3DDE854 VA: 0x3DDE854
	private void OnTeamModeBtnClick() { }

	// RVA: 0x3DC828C Offset: 0x3DC828C VA: 0x3DC828C
	private void OnTotalBtnClick() { }

	// RVA: 0x3DC83B4 Offset: 0x3DC83B4 VA: 0x3DC83B4
	private void OnCasualBtnClick() { }

	// RVA: 0x3DDEA30 Offset: 0x3DDEA30 VA: 0x3DDEA30
	private void SetDefaultClick() { }

	// RVA: 0x3DC8FA0 Offset: 0x3DC8FA0 VA: 0x3DC8FA0
	private void OnCsLifeClick() { }

	// RVA: 0x3DC90C0 Offset: 0x3DC90C0 VA: 0x3DC90C0
	private void OnCsBtnClick() { }

	// RVA: 0x3DC8CA4 Offset: 0x3DC8CA4 VA: 0x3DC8CA4
	private void OnRankCsBtnClick() { }

	// RVA: 0x3DC8DC8 Offset: 0x3DC8DC8 VA: 0x3DC8DC8
	private void OnCsPeakTournamentClick() { }

	// RVA: 0x3DDEA94 Offset: 0x3DDEA94 VA: 0x3DDEA94
	private void ShowPeriodicRankModeData() { }

	// RVA: 0x3DD6824 Offset: 0x3DD6824 VA: 0x3DD6824
	private void RefreshCurrentVisibleProfileStats() { }

	// RVA: 0x3DDEC10 Offset: 0x3DDEC10 VA: 0x3DDEC10
	private void RefreshCurrentBRProfileStats() { }

	// RVA: 0x3DDED38 Offset: 0x3DDED38 VA: 0x3DDED38
	private void RefreshCurrentCSProfileStats() { }

	// RVA: 0x3DDEE80 Offset: 0x3DDEE80 VA: 0x3DDEE80
	private void RefreshCurrentPeriodicProfileStats() { }

	// RVA: 0x3DD7530 Offset: 0x3DD7530 VA: 0x3DD7530
	private void ShowCSRankModeData(uint matchmode) { }

	// RVA: 0x3DD7B84 Offset: 0x3DD7B84 VA: 0x3DD7B84
	private void ShowCSPeakTournamentModeData() { }

	// RVA: 0x3DC8160 Offset: 0x3DC8160 VA: 0x3DC8160
	private void OnRankBtnClick() { }

	// RVA: 0x3DDE8B0 Offset: 0x3DDE8B0 VA: 0x3DDE8B0
	private void RefreshProfileTeamModestate(int type) { }

	// RVA: 0x3DDEF04 Offset: 0x3DDEF04 VA: 0x3DDEF04
	private void OnCreditIconClick() { }

	// RVA: 0x3DDF130 Offset: 0x3DDF130 VA: 0x3DDF130
	private void OnCreatorLvClick() { }

	// RVA: 0x3DDF3B0 Offset: 0x3DDF3B0 VA: 0x3DDF3B0
	private void OnGotoCreatorLvProfile() { }

	// RVA: 0x3DDF5E4 Offset: 0x3DDF5E4 VA: 0x3DDF5E4
	private void OnVBadgeIconClick() { }

	// RVA: 0x3DDF81C Offset: 0x3DDF81C VA: 0x3DDF81C
	private void OnLimitedTimeRankIconClick() { }

	// RVA: 0x3DDFA1C Offset: 0x3DDFA1C VA: 0x3DDFA1C
	private void OnGameBufIconClick() { }

	// RVA: 0x3DE0098 Offset: 0x3DE0098 VA: 0x3DE0098
	private bool IsClanWar(uint matchMode, uint gameMode) { }

	// RVA: 0x3DD3DE8 Offset: 0x3DD3DE8 VA: 0x3DD3DE8
	private void PlayAnimByAnimClip(int index) { }

	// RVA: 0x3DC63D0 Offset: 0x3DC63D0 VA: 0x3DC63D0
	private void InitAnimState() { }

	// RVA: 0x3DC67D4 Offset: 0x3DC67D4 VA: 0x3DC67D4
	private void InitProfileGridTransform() { }

	// RVA: 0x3DC84DC Offset: 0x3DC84DC VA: 0x3DC84DC
	private void ResetProfileState() { }

	// RVA: 0x3DC730C Offset: 0x3DC730C VA: 0x3DC730C
	private void RefreshRecentVisitorNewAddNum() { }

	// RVA: 0x3DCA4D8 Offset: 0x3DCA4D8 VA: 0x3DCA4D8
	private void ShowSelfLeaderBoardTitle() { }

	// RVA: 0x3DE033C Offset: 0x3DE033C VA: 0x3DE033C
	private bool CheckLeaderboardTitleGuideData() { }

	// RVA: 0x3DE0120 Offset: 0x3DE0120 VA: 0x3DE0120
	private void ShowLeaderboardTitleGuide() { }

	// RVA: 0x3DD52CC Offset: 0x3DD52CC VA: 0x3DD52CC
	private void ShowFriendLeaderBoardTitle() { }

	// RVA: 0x3DD5624 Offset: 0x3DD5624 VA: 0x3DD5624
	private void ShowOtherSparkPet() { }

	// RVA: 0x3DE04B4 Offset: 0x3DE04B4 VA: 0x3DE04B4
	public bool ShouldShowSparkPetInProfile() { }

	// RVA: 0x3DE0748 Offset: 0x3DE0748 VA: 0x3DE0748
	public UISparkPetAvatarWindowController GetSparkPetAvatarWindow() { }

	// RVA: 0x3DCB544 Offset: 0x3DCB544 VA: 0x3DCB544
	private void RefreshProfileSparkPetVisibility() { }

	// RVA: 0x3DC9BDC Offset: 0x3DC9BDC VA: 0x3DC9BDC
	private void HideLobbySparkPet() { }

	// RVA: 0x3DD7FF8 Offset: 0x3DD7FF8 VA: 0x3DD7FF8
	private void ShowLobbySparkPet() { }

	// RVA: 0x3DE0854 Offset: 0x3DE0854 VA: 0x3DE0854 Slot: 56
	public override bool NavigationCanAccess() { }

	// RVA: 0x3DE091C Offset: 0x3DE091C VA: 0x3DE091C
	public bool IsUserSelf() { }

	// RVA: 0x3DDACEC Offset: 0x3DDACEC VA: 0x3DDACEC
	private void OnLeaderBoardTitleClick() { }

	// RVA: 0x3DCA8B0 Offset: 0x3DCA8B0 VA: 0x3DCA8B0
	private void ShowProfilePlayerPreferenceSettingPopWnd() { }

	// RVA: 0x3DCA25C Offset: 0x3DCA25C VA: 0x3DCA25C
	private void RefreshAccountId(ulong accountId) { }

	// RVA: 0x3DE0974 Offset: 0x3DE0974 VA: 0x3DE0974
	private void OnChangeAvatarRefreshProfile() { }

	// RVA: 0x3DE0BD0 Offset: 0x3DE0BD0 VA: 0x3DE0BD0
	private void OnFinishGroupAnim() { }

	// RVA: 0x3DD5FC8 Offset: 0x3DD5FC8 VA: 0x3DD5FC8
	private void OnRefreshCallsign() { }

	// RVA: 0x3DCA9D0 Offset: 0x3DCA9D0 VA: 0x3DCA9D0
	private void RefreshLeftTopBar(ulong account, bool showProfile) { }

	// RVA: 0x3DE0CA0 Offset: 0x3DE0CA0 VA: 0x3DE0CA0
	private void OnPersonSignatureReportBtnClick() { }

	// RVA: 0x3DE1054 Offset: 0x3DE1054 VA: 0x3DE1054
	private void OnSkinPreviewBtnClick() { }

	// RVA: 0x3DE1468 Offset: 0x3DE1468 VA: 0x3DE1468
	private void OnSkinPreviewWithdrawArrowClick() { }

	// RVA: 0x3DE1938 Offset: 0x3DE1938 VA: 0x3DE1938
	private void ShowSkinPreview() { }

	// RVA: 0x3DE1AD8 Offset: 0x3DE1AD8 VA: 0x3DE1AD8
	public void ShowPreviewUI(uint itemID) { }

	// RVA: 0x3DE24A8 Offset: 0x3DE24A8 VA: 0x3DE24A8
	private void SetPreviewAvatarGunPose(bool holding) { }

	// RVA: 0x3DE2390 Offset: 0x3DE2390 VA: 0x3DE2390
	private void ClickDefaultClothStyle(uint itemId) { }

	// RVA: 0x3DCE118 Offset: 0x3DCE118 VA: 0x3DCE118
	private void MovePet(float destPosX, bool instant = false) { }

	// RVA: 0x3DCE048 Offset: 0x3DCE048 VA: 0x3DCE048
	private void MoveAvatar(float destPos, bool instant = false) { }

	// RVA: 0x3DCAF30 Offset: 0x3DCAF30 VA: 0x3DCAF30
	private void MoveUI(float bgPos, float nodePos, bool instant = false, bool onlyMoveBgObj = false) { }

	// RVA: 0x3DE2E30 Offset: 0x3DE2E30 VA: 0x3DE2E30
	private void OnPersonShowNodeTweenPosFinish() { }

	[IteratorStateMachine]
	// RVA: 0x3DE2648 Offset: 0x3DE2648 VA: 0x3DE2648
	private IEnumerator MovePetPerFrame(float destPos) { }

	[IteratorStateMachine]
	// RVA: 0x3DE28BC Offset: 0x3DE28BC VA: 0x3DE28BC
	private IEnumerator MoveAvatarPerFrame(float destPos) { }

	[IteratorStateMachine]
	// RVA: 0x3DE2D40 Offset: 0x3DE2D40 VA: 0x3DE2D40
	private IEnumerator MoveObjectPerFrame(Transform trans, float destPos) { }

	// RVA: 0x3DE2714 Offset: 0x3DE2714 VA: 0x3DE2714
	private void SetAvatarPos(float x) { }

	// RVA: 0x3DE2988 Offset: 0x3DE2988 VA: 0x3DE2988
	private void SetObjectPosX(Transform trans, float x) { }

	// RVA: 0x3DE13BC Offset: 0x3DE13BC VA: 0x3DE13BC
	private bool OutfitHasSet() { }

	// RVA: 0x3DE2F9C Offset: 0x3DE2F9C VA: 0x3DE2F9C
	private void RefreshPreviewAvatarAndHideUI(uint itemID) { }

	// RVA: 0x3DE3260 Offset: 0x3DE3260 VA: 0x3DE3260
	private void OnUpdatePersonInfo() { }

	// RVA: 0x3DE3370 Offset: 0x3DE3370 VA: 0x3DE3370 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3DE33D8 Offset: 0x3DE33D8 VA: 0x3DE33D8 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3DE3438 Offset: 0x3DE3438 VA: 0x3DE3438 Slot: 94
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x3DE22C8 Offset: 0x3DE22C8 VA: 0x3DE22C8
	public FrontEndPreviewComponent_Profile GetFrontEndPreviewComponentInternal() { }

	// RVA: 0x3DE3494 Offset: 0x3DE3494 VA: 0x3DE3494 Slot: 99
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x3DE3530 Offset: 0x3DE3530 VA: 0x3DE3530 Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x3DD9DF4 Offset: 0x3DD9DF4 VA: 0x3DD9DF4
	private void GetAvatarData(AccountPersonalShowInfo info) { }

	// RVA: 0x3DDA24C Offset: 0x3DDA24C VA: 0x3DDA24C
	private void UpdatePreviewBroder() { }

	// RVA: 0x3DDA2FC Offset: 0x3DDA2FC VA: 0x3DDA2FC
	private void UpdateAvatar(AccountPersonalShowInfo info) { }

	[IteratorStateMachine]
	// RVA: 0x3DE3810 Offset: 0x3DE3810 VA: 0x3DE3810
	private IEnumerator ShowAvatarAndPlayAnimDelay() { }

	// RVA: 0x3DE38C4 Offset: 0x3DE38C4 VA: 0x3DE38C4
	private void ShowAvatarAndPlayAnim() { }

	// RVA: 0x3DE3D10 Offset: 0x3DE3D10 VA: 0x3DE3D10
	private void ShowOrHideCreatedAvatar() { }

	// RVA: 0x3DDDBE4 Offset: 0x3DDDBE4 VA: 0x3DDDBE4
	private void AddEmoteHandler() { }

	// RVA: 0x3DE3E0C Offset: 0x3DE3E0C VA: 0x3DE3E0C
	private void InitAbReadyState() { }

	// RVA: 0x3DE3F18 Offset: 0x3DE3F18 VA: 0x3DE3F18
	private void ShowEmotes(GEvent _data) { }

	// RVA: 0x3DE41D0 Offset: 0x3DE41D0 VA: 0x3DE41D0
	private void PlayEmote(UIMaleAvatar avatar, ulong accountId, uint emoteId, List<TeammateEmoteInfo> teammateEmoteInfoList, EDuoEmoteStage eDuoEmoteStage, EmoteExtralInfo extralInfo) { }

	// RVA: 0x3DE4564 Offset: 0x3DE4564 VA: 0x3DE4564
	private void ShowLocalAvatarTransformer(GEvent _data) { }

	// RVA: 0x3DE4700 Offset: 0x3DE4700 VA: 0x3DE4700
	private void StopEmote(ulong accountId) { }

	// RVA: 0x3DE3BF8 Offset: 0x3DE3BF8 VA: 0x3DE3BF8
	private void CreatePetAvatar() { }

	// RVA: 0x3DD7D84 Offset: 0x3DD7D84 VA: 0x3DD7D84
	private void CreatePetAvatarInternal() { }

	// RVA: 0x3DE48F0 Offset: 0x3DE48F0 VA: 0x3DE48F0
	private void OnSelfOwnedPetCreated(uint ticket, UIPetAvatar petAvatar) { }

	// RVA: 0x3DE5010 Offset: 0x3DE5010 VA: 0x3DE5010
	public Camera GetPetCamera() { }

	// RVA: 0x3DE4988 Offset: 0x3DE4988 VA: 0x3DE4988
	private void SetAvatarPet() { }

	// RVA: 0x3DC9B34 Offset: 0x3DC9B34 VA: 0x3DC9B34
	private void CancelAsyncResLoad() { }

	// RVA: 0x3DE0534 Offset: 0x3DE0534 VA: 0x3DE0534
	private void CreateSparkPetAvatar(uint sparkStage, uint collabStage, uint[] appearanceItemIdsSelf, uint[] appearanceItemIdsCollab, EFriend.SparkState stateSelf, EFriend.SparkState stateCollab, uint selfLoginStreakDays = 0, uint collabLoginStreakDays = 0, uint colorIDSelf = 1, uint colorIDCollab = 1) { }

	// RVA: 0x3DE507C Offset: 0x3DE507C VA: 0x3DE507C
	private void CreateSparkPetAvatarInternal(uint sparkStage, uint collabStage, uint[] appearanceItemIdsSelf, uint[] appearanceItemIdsCollab, EFriend.SparkState stateSelf, EFriend.SparkState stateCollab, uint selfLoginStreakDays = 0, uint collabLoginStreakDays = 0, uint colorIDSelf = 1, uint colorIDCollab = 1) { }

	// RVA: 0x3DD59D8 Offset: 0x3DD59D8 VA: 0x3DD59D8
	private void SetOccupationTabVisible() { }

	// RVA: 0x3DD0164 Offset: 0x3DD0164 VA: 0x3DD0164
	private void CreateOccupationTab() { }

	// RVA: 0x3DE5448 Offset: 0x3DE5448 VA: 0x3DE5448
	private bool CanShowCSPeakOccupation() { }

	// RVA: 0x3DE55C4 Offset: 0x3DE55C4 VA: 0x3DE55C4
	public void StartPrepareOccupaitonShare() { }

	// RVA: 0x3DE5844 Offset: 0x3DE5844 VA: 0x3DE5844
	private void OnOccupaitonShareReady(UIStatedAvatar s) { }

	// RVA: 0x3DDE59C Offset: 0x3DDE59C VA: 0x3DDE59C
	public void OccupationShareFinished() { }

	// RVA: 0x3DE5994 Offset: 0x3DE5994 VA: 0x3DE5994
	private void GetOccupationInfo() { }

	// RVA: 0x3DE5DD0 Offset: 0x3DE5DD0 VA: 0x3DE5DD0
	public void ShowOccupation(ulong subType) { }

	// RVA: 0x3DE5F3C Offset: 0x3DE5F3C VA: 0x3DE5F3C
	public void ShowSettingWndFromPrime() { }

	// RVA: 0x3DE5200 Offset: 0x3DE5200 VA: 0x3DE5200
	private void TryGotoOccupationPos() { }

	// RVA: 0x3DE608C Offset: 0x3DE608C VA: 0x3DE608C
	private ProfileDataPunishSwitchConfig GetCustomProfilePunishConfig() { }

	// RVA: 0x3DD6310 Offset: 0x3DD6310 VA: 0x3DD6310
	private void RefreshCustomProfilePunishState() { }

	// RVA: 0x3DE615C Offset: 0x3DE615C VA: 0x3DE615C
	public UIProfilePersonProfileInfoController get_PersonBoardCtrl() { }

	// RVA: 0x3DE6388 Offset: 0x3DE6388 VA: 0x3DE6388
	private void OnPersonBtnCustomProfilePreviewClick() { }

	// RVA: 0x3DE6B44 Offset: 0x3DE6B44 VA: 0x3DE6B44
	private void OnPersonBtnCustomProfilePreviewReturnClick() { }

	// RVA: 0x3DE6DE0 Offset: 0x3DE6DE0 VA: 0x3DE6DE0
	private void OnPersonBtnCustomProfileEditClick() { }

	// RVA: 0x3DE2A1C Offset: 0x3DE2A1C VA: 0x3DE2A1C
	private void SetCustomProfilePreviewUIState(bool isPreview) { }

	// RVA: 0x3DE666C Offset: 0x3DE666C VA: 0x3DE666C
	private void InitCustomProfile(bool isLeft) { }

	// RVA: 0x3DD6048 Offset: 0x3DD6048 VA: 0x3DD6048
	private void RefreshPersonalBoard() { }

	// RVA: 0x3DCC9B8 Offset: 0x3DCC9B8 VA: 0x3DCC9B8
	private void SetCloseButtonSprite(string spriteName) { }

	// RVA: 0x3DE6F74 Offset: 0x3DE6F74 VA: 0x3DE6F74 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x3DE70F4 Offset: 0x3DE70F4 VA: 0x3DE70F4
	private void SyncCustomProfilePreviewState() { }

	// RVA: 0x3DE6A78 Offset: 0x3DE6A78 VA: 0x3DE6A78
	private void RequestProfileCustomData(bool needLeft, bool needRight) { }

	// RVA: 0x3DD786C Offset: 0x3DD786C VA: 0x3DD786C
	private void RefreshCustomProfile(bool isLeft) { }

	// RVA: 0x3DE6C94 Offset: 0x3DE6C94 VA: 0x3DE6C94
	private void HideCustomProfile(bool isLeft) { }

	// RVA: 0x3DE3598 Offset: 0x3DE3598 VA: 0x3DE3598
	private void RefreshAvatarAndUIPosition() { }

	// RVA: 0x3DE73BC Offset: 0x3DE73BC VA: 0x3DE73BC
	private void ShowProfileCustomGuide() { }

	// RVA: 0x3DE7478 Offset: 0x3DE7478 VA: 0x3DE7478
	private bool ProfileCustomExtendBtnGuide() { }

	// RVA: 0x3DE7628 Offset: 0x3DE7628 VA: 0x3DE7628
	private void ProfileCustomEditBtnGuide() { }

	// RVA: 0x3DE782C Offset: 0x3DE782C VA: 0x3DE782C
	private void OnProfileCustomEditBtnGuideClose() { }

	[IDTag(1)]
	// RVA: 0x3DCE368 Offset: 0x3DCE368 VA: 0x3DCE368
	public void StartPrepareShare() { }

	[IDTag(0)]
	// RVA: 0x3DE78A4 Offset: 0x3DE78A4 VA: 0x3DE78A4
	private void StartPrepareShare(bool createAvatarIfMissing) { }

	// RVA: 0x3DE7EDC Offset: 0x3DE7EDC VA: 0x3DE7EDC
	private bool TryCreatePetForShare(AccountPersonalShowInfo info) { }

	// RVA: 0x3DE8040 Offset: 0x3DE8040 VA: 0x3DE8040
	private void OnShareAvatarCreated() { }

	// RVA: 0x3DE4F04 Offset: 0x3DE4F04 VA: 0x3DE4F04
	private void OnSharePetCreated() { }

	// RVA: 0x3DE80FC Offset: 0x3DE80FC VA: 0x3DE80FC
	private void ContinuePendingShare() { }

	// RVA: 0x3DE8180 Offset: 0x3DE8180 VA: 0x3DE8180
	private void OnShareReady(UIStatedAvatar s) { }

	// RVA: 0x3DDE610 Offset: 0x3DDE610 VA: 0x3DDE610
	public void ShareFinished() { }

	// RVA: 0x3DCBC70 Offset: 0x3DCBC70 VA: 0x3DCBC70
	private void SetDragEventListenerEnable(bool enable) { }

	// RVA: 0x3DE8824 Offset: 0x3DE8824 VA: 0x3DE8824
	public Camera GetPreviewCamera() { }

	// RVA: 0x3DE8898 Offset: 0x3DE8898 VA: 0x3DE8898
	public bool GetIfInCustom() { }

	// RVA: 0x3DE07A0 Offset: 0x3DE07A0 VA: 0x3DE07A0
	public bool IsTakePhotoState() { }

	// RVA: 0x3DE88F8 Offset: 0x3DE88F8 VA: 0x3DE88F8
	public UITakePhotoController GetTakePhotoController() { }

	// RVA: 0x3DD1F08 Offset: 0x3DD1F08 VA: 0x3DD1F08
	private void ShowAlbumGuide() { }

	// RVA: 0x3DE8950 Offset: 0x3DE8950 VA: 0x3DE8950
	public UIMaleAvatar GetCreatedAvatar() { }

	// RVA: 0x3DE89B8 Offset: 0x3DE89B8 VA: 0x3DE89B8
	private void ShowPetLobbyAction(PetLobbyActionShowContext ctx) { }

	// RVA: 0x3DCB46C Offset: 0x3DCB46C VA: 0x3DCB46C
	private void ReplayFightDataItemAnimations() { }

	// RVA: 0x3DE8AD8 Offset: 0x3DE8AD8 VA: 0x3DE8AD8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3DD7748 Offset: 0x3DD7748 VA: 0x3DD7748
	private void OnReceiveAuthorInfo(WorkshopAuthorInfo info) { }

	// RVA: 0x3DD2240 Offset: 0x3DD2240 VA: 0x3DD2240
	private void CheckUserSelfCraftlandTabVisibility(WorkshopAuthorInfo info) { }

	// RVA: 0x3DE8C08 Offset: 0x3DE8C08 VA: 0x3DE8C08
	public void SetBGNew(ResourceID bgRes, int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true) { }

	// RVA: 0x3DE8E24 Offset: 0x3DE8E24 VA: 0x3DE8E24
	public void .ctor() { }

	// RVA: 0x3DEA268 Offset: 0x3DEA268 VA: 0x3DEA268
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3DEB030 Offset: 0x3DEB030 VA: 0x3DEB030
	private void <ShowPrimeIn>b__181_0() { }

	[CompilerGenerated]
	// RVA: 0x3DEB0B8 Offset: 0x3DEB0B8 VA: 0x3DEB0B8
	private void <CreateGalleryTab>b__200_0() { }

	[CompilerGenerated]
	// RVA: 0x3DEB670 Offset: 0x3DEB670 VA: 0x3DEB670
	private void <CreateOverViewTab>b__202_0() { }

	[CompilerGenerated]
	// RVA: 0x3DEBFEC Offset: 0x3DEBFEC VA: 0x3DEBFEC
	private void <CreateOverViewTab>b__202_1() { }

	[CompilerGenerated]
	// RVA: 0x3DEC6A4 Offset: 0x3DEC6A4 VA: 0x3DEC6A4
	private void <CreateOverViewTab>b__202_2() { }

	[CompilerGenerated]
	// RVA: 0x3DECB0C Offset: 0x3DECB0C VA: 0x3DECB0C
	private void <CreateOverViewTabV2>b__203_0() { }

	[CompilerGenerated]
	// RVA: 0x3DECC70 Offset: 0x3DECC70 VA: 0x3DECC70
	private void <CreateOverViewTabV2>b__203_1() { }

	[CompilerGenerated]
	// RVA: 0x3DECDD8 Offset: 0x3DECDD8 VA: 0x3DECDD8
	private void <CreateOverViewTabV2>b__203_2() { }

	[CompilerGenerated]
	// RVA: 0x3DECF40 Offset: 0x3DECF40 VA: 0x3DECF40
	private void <CreateHistoryTab>b__209_1() { }

	[CompilerGenerated]
	// RVA: 0x3DED118 Offset: 0x3DED118 VA: 0x3DED118
	private void <CreateAlbumSubTabData>b__210_0() { }

	[CompilerGenerated]
	// RVA: 0x3DED524 Offset: 0x3DED524 VA: 0x3DED524
	private void <CreateCarftlandTab>b__212_0() { }

	[CompilerGenerated]
	// RVA: 0x3DED850 Offset: 0x3DED850 VA: 0x3DED850
	private void <CreateWishListTab>b__214_0() { }

	[CompilerGenerated]
	// RVA: 0x3DEDD10 Offset: 0x3DEDD10 VA: 0x3DEDD10
	private void <CreateWeaponTitleTab>b__215_0() { }

	[CompilerGenerated]
	// RVA: 0x3DEDFD0 Offset: 0x3DEDFD0 VA: 0x3DEDFD0
	private void <CreateOccupationTab>b__403_0() { }

	[CompilerGenerated]
	// RVA: 0x3DEE360 Offset: 0x3DEE360 VA: 0x3DEE360
	private void <CreateOccupationTab>b__403_1() { }

	[CompilerGenerated]
	// RVA: 0x3DEE6F0 Offset: 0x3DEE6F0 VA: 0x3DEE6F0
	private void <CreateOccupationTab>b__403_2() { }

	[CompilerGenerated]
	// RVA: 0x3DEE92C Offset: 0x3DEE92C VA: 0x3DEE92C
	private void <OnShareReady>b__462_0() { }

	[CompilerGenerated]
	// RVA: 0x3DEEA38 Offset: 0x3DEEA38 VA: 0x3DEEA38
	private void <OnShareReady>b__462_1() { }

	// RVA: 0x3DEEB44 Offset: 0x3DEEB44 VA: 0x3DEEB44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3DEEB4C Offset: 0x3DEEB4C VA: 0x3DEEB4C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3DEEB54 Offset: 0x3DEEB54 VA: 0x3DEEB54
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3DEEB5C Offset: 0x3DEEB5C VA: 0x3DEEB5C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3DEEB64 Offset: 0x3DEEB64 VA: 0x3DEEB64
	public void <>iFixBaseProxy_OnSendShowTimeEvent(ref string P0, ref EventLogger.EventPageDetentionTime P1) { }

	// RVA: 0x3DEEB6C Offset: 0x3DEEB6C VA: 0x3DEEB6C
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x3DEEB74 Offset: 0x3DEEB74 VA: 0x3DEEB74
	public List<string> <>iFixBaseProxy_GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3DEEB7C Offset: 0x3DEEB7C VA: 0x3DEEB7C
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x3DEEB84 Offset: 0x3DEEB84 VA: 0x3DEEB84
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3DEEB8C Offset: 0x3DEEB8C VA: 0x3DEEB8C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3DEEB94 Offset: 0x3DEEB94 VA: 0x3DEEB94
	public bool <>iFixBaseProxy_NavigationCanAccess() { }

	// RVA: 0x3DEEB9C Offset: 0x3DEEB9C VA: 0x3DEEB9C
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x3DEEBA4 Offset: 0x3DEEBA4 VA: 0x3DEEBA4
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }

	// RVA: 0x3DEEBAC Offset: 0x3DEEBAC VA: 0x3DEEBAC
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x3DEEBB4 Offset: 0x3DEEBB4 VA: 0x3DEEBB4
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x3DEEBBC Offset: 0x3DEEBBC VA: 0x3DEEBBC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23080
{

	// Fields
	public static readonly UIProfileController.<>c <>9; // 0x0
	public static Action <>9__209_0; // 0x8

	// Methods

	// RVA: 0x3DF83C4 Offset: 0x3DF83C4 VA: 0x3DF83C4
	private static void .cctor() { }

	// RVA: 0x3DF8428 Offset: 0x3DF8428 VA: 0x3DF8428
	public void .ctor() { }

	// RVA: 0x3DF8430 Offset: 0x3DF8430 VA: 0x3DF8430
	internal void <CreateHistoryTab>b__209_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass211_0 // TypeDefIndex: 23081
{

	// Fields
	public UIProfileController <>4__this; // 0x10
	public StandardSubTabItemViewData replaySubTabData1; // 0x18
	public StandardTabItemViewData replayTabData; // 0x20
	public int albumIndex; // 0x28

	// Methods

	// RVA: 0x3DF8500 Offset: 0x3DF8500 VA: 0x3DF8500
	public void .ctor() { }

	// RVA: 0x3DF8508 Offset: 0x3DF8508 VA: 0x3DF8508
	internal void <CreateRecordingsTab>b__0() { }

	// RVA: 0x3DF89D4 Offset: 0x3DF89D4 VA: 0x3DF89D4
	internal void <CreateRecordingsTab>b__2() { }

	// RVA: 0x3DF8DF0 Offset: 0x3DF8DF0 VA: 0x3DF8DF0
	internal void <CreateRecordingsTab>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass213_0 // TypeDefIndex: 23082
{

	// Fields
	public UIProfileController <>4__this; // 0x10
	public StandardTabItemViewData creditTabData; // 0x18

	// Methods

	// RVA: 0x3DF8F14 Offset: 0x3DF8F14 VA: 0x3DF8F14
	public void .ctor() { }

	// RVA: 0x3DF8F1C Offset: 0x3DF8F1C VA: 0x3DF8F1C
	internal void <CreateHonorScoreTab>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass258_0 // TypeDefIndex: 23083
{

	// Fields
	public UIProfileController <>4__this; // 0x10
	public ulong iSubTab; // 0x18

	// Methods

	// RVA: 0x3DF93D4 Offset: 0x3DF93D4 VA: 0x3DF93D4
	public void .ctor() { }

	// RVA: 0x3DF93DC Offset: 0x3DF93DC VA: 0x3DF93DC
	internal void <ShowReplayKit>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass260_0 // TypeDefIndex: 23084
{

	// Fields
	public UIProfileController <>4__this; // 0x10
	public ulong iSubTab; // 0x18

	// Methods

	// RVA: 0x3DF949C Offset: 0x3DF949C VA: 0x3DF949C
	public void .ctor() { }

	// RVA: 0x3DF94A4 Offset: 0x3DF94A4 VA: 0x3DF94A4
	internal void <ShowReplay>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass383_0 // TypeDefIndex: 23085
{

	// Fields
	public ulong currentAccountId; // 0x10

	// Methods

	// RVA: 0x3DF955C Offset: 0x3DF955C VA: 0x3DF955C
	public void .ctor() { }

	// RVA: 0x3DF9564 Offset: 0x3DF9564 VA: 0x3DF9564
	internal bool <ShowEmotes>b__0(TeammateEmoteInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass384_0 // TypeDefIndex: 23086
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x3DF9588 Offset: 0x3DF9588 VA: 0x3DF9588
	public void .ctor() { }

	// RVA: 0x3DF9590 Offset: 0x3DF9590 VA: 0x3DF9590
	internal bool <PlayEmote>b__0(TeammateEmoteInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass399_0 // TypeDefIndex: 23087
{

	// Fields
	public UIProfileController <>4__this; // 0x10
	public uint sparkStage; // 0x18
	public uint collabStage; // 0x1C
	public uint[] appearanceItemIdsSelf; // 0x20
	public uint[] appearanceItemIdsCollab; // 0x28
	public EFriend.SparkState stateSelf; // 0x30
	public EFriend.SparkState stateCollab; // 0x34
	public uint selfLoginStreakDays; // 0x38
	public uint collabLoginStreakDays; // 0x3C
	public uint colorIDSelf; // 0x40
	public uint colorIDCollab; // 0x44

	// Methods

	// RVA: 0x3DF95B4 Offset: 0x3DF95B4 VA: 0x3DF95B4
	public void .ctor() { }

	// RVA: 0x3DF95BC Offset: 0x3DF95BC VA: 0x3DF95BC
	internal void <CreateSparkPetAvatar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass462_0 // TypeDefIndex: 23088
{

	// Fields
	public EShareLadderIconType iconType; // 0x10
	public UIProfileController <>4__this; // 0x18

	// Methods

	// RVA: 0x3DF960C Offset: 0x3DF960C VA: 0x3DF960C
	public void .ctor() { }

	// RVA: 0x3DF9614 Offset: 0x3DF9614 VA: 0x3DF9614
	internal void <OnShareReady>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass462_1 // TypeDefIndex: 23089
{

	// Fields
	public EShareLadderIconType iconType; // 0x10
	public UIProfileController <>4__this; // 0x18

	// Methods

	// RVA: 0x3DF9734 Offset: 0x3DF9734 VA: 0x3DF9734
	public void .ctor() { }

	// RVA: 0x3DF973C Offset: 0x3DF973C VA: 0x3DF973C
	internal void <OnShareReady>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass462_2 // TypeDefIndex: 23090
{

	// Fields
	public EShareLadderIconType iconType; // 0x10
	public UIProfileController <>4__this; // 0x18

	// Methods

	// RVA: 0x3DF985C Offset: 0x3DF985C VA: 0x3DF985C
	public void .ctor() { }

	// RVA: 0x3DF9864 Offset: 0x3DF9864 VA: 0x3DF9864
	internal void <OnShareReady>b__4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MoveAvatarPerFrame>d__357 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23091
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProfileController <>4__this; // 0x20
	public float destPos; // 0x28
	private float <avatarPosX>5__2; // 0x2C
	private float <deltaX>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3DF9984 Offset: 0x3DF9984 VA: 0x3DF9984
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3DF99B0 Offset: 0x3DF99B0 VA: 0x3DF99B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3DF99B4 Offset: 0x3DF99B4 VA: 0x3DF99B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3DF9BC8 Offset: 0x3DF9BC8 VA: 0x3DF9BC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3DF9BD0 Offset: 0x3DF9BD0 VA: 0x3DF9BD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3DF9C10 Offset: 0x3DF9C10 VA: 0x3DF9C10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MoveObjectPerFrame>d__358 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23092
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Transform trans; // 0x20
	public float destPos; // 0x28
	public UIProfileController <>4__this; // 0x30
	private float <posX>5__2; // 0x38
	private float <deltaX>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3DF9C18 Offset: 0x3DF9C18 VA: 0x3DF9C18
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3DF9C44 Offset: 0x3DF9C44 VA: 0x3DF9C44 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3DF9C48 Offset: 0x3DF9C48 VA: 0x3DF9C48 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3DF9FC8 Offset: 0x3DF9FC8 VA: 0x3DF9FC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3DF9FD0 Offset: 0x3DF9FD0 VA: 0x3DF9FD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3DFA010 Offset: 0x3DFA010 VA: 0x3DFA010 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MovePetPerFrame>d__356 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23093
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProfileController <>4__this; // 0x20
	public float destPos; // 0x28
	private float <posX>5__2; // 0x2C
	private float <deltaX>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3DFA018 Offset: 0x3DFA018 VA: 0x3DFA018
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3DFA044 Offset: 0x3DFA044 VA: 0x3DFA044 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3DFA048 Offset: 0x3DFA048 VA: 0x3DFA048 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3DFA260 Offset: 0x3DFA260 VA: 0x3DFA260 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3DFA268 Offset: 0x3DFA268 VA: 0x3DFA268 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3DFA2A8 Offset: 0x3DFA2A8 VA: 0x3DFA2A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowAvatarAndPlayAnimDelay>d__378 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23094
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProfileController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3DFA2B0 Offset: 0x3DFA2B0 VA: 0x3DFA2B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3DFA2DC Offset: 0x3DFA2DC VA: 0x3DFA2DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3DFA2E0 Offset: 0x3DFA2E0 VA: 0x3DFA2E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3DFA37C Offset: 0x3DFA37C VA: 0x3DFA37C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3DFA384 Offset: 0x3DFA384 VA: 0x3DFA384 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3DFA3C4 Offset: 0x3DFA3C4 VA: 0x3DFA3C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
