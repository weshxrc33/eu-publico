// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2Controller : UINavigationController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 17501
{

	// Fields
	private UITakePhotoController m_UITakePhotoController; // 0x128
	private bool m_TakePhotoChangedTopbar; // 0x130
	private UILobbyV2View m_View; // 0x138
	private UILobbyV2InGameView m_ViewInGame; // 0x140
	private UIGameAssistantLobbyBubbleController m_InGameAssistBubbleCtrl; // 0x148
	private UIGameAssistantLobbyRankingTipsBubbleController m_InGameRankingTipsBubbleCtrl; // 0x150
	private UIModelUser m_ModelUser; // 0x158
	private UIModelActivity m_ModelActivity; // 0x160
	private UIModelAnniversary10Collection m_ModelAnniversary10Collection; // 0x168
	private UIModelChat m_ModelChat; // 0x170
	private UIModelLobbyAds m_ModelLobbyAds; // 0x178
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x180
	private UIModelLadderMatch m_ModelLadderMatch; // 0x188
	private UIModelPeriodicLadderMatch m_ModelPeriodicLadderMatch; // 0x190
	private UIModelHippoCrisisLadderMatch m_ModelHippoCrisisLadderMatch; // 0x198
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x1A0
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0x1A8
	private UIModelMatch m_ModelMatch; // 0x1B0
	private UIModelAnnoucementReward m_ModelAnnoucementReward; // 0x1B8
	private UIModelIAPBundle m_ModelIAPBundle; // 0x1C0
	private UIModelGacha m_ModelGacha; // 0x1C8
	private UIModelIchis m_ModelIchis; // 0x1D0
	private UIModelDrawShop m_ModelDrawShop; // 0x1D8
	private UIModelLocation m_ModelLocalization; // 0x1E0
	private UIModelLuckyWheel m_ModelLuckyWheel; // 0x1E8
	private UIModelRelayMart m_ModelRelayMart; // 0x1F0
	private UIModelMysteryShop m_ModelMysteryShop; // 0x1F8
	private UIModelTenth_Special_Sys m_ModelTenthSpecial; // 0x200
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x208
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x210
	private UIModelFlashStore m_ModelFlashStore; // 0x218
	private UIModelBigEvent m_ModelBigEvent; // 0x220
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0x228
	private UIModelPreVeteran m_ModelPreVeteran; // 0x230
	private UIModelVeteran m_ModelVeteran; // 0x238
	private UIModelGroup m_ModelGroup; // 0x240
	private UIModelRecruit m_ModelRecruit; // 0x248
	private UIModelPayment m_ModelPayment; // 0x250
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0x258
	private UIModelCustomRoom m_ModelCustomRoom; // 0x260
	private UIModelCollection m_ModelCollection; // 0x268
	private UIModelProfile m_ModelProfile; // 0x270
	private UIModelInventory m_ModelInventory; // 0x278
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x280
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x288
	private UIModelAvatar m_ModelAvatar; // 0x290
	private UIModelBooyahPass m_ModelBooyahPass; // 0x298
	private UIModelCredit m_ModelCredit; // 0x2A0
	private UIModelRelationShip m_ModelRelationShip; // 0x2A8
	private UIModelNewVault m_ModelNewVault; // 0x2B0
	private UIModelLobbyEventBubble m_ModelLobbyEventBubble; // 0x2B8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0x2C0
	private UIModelMall m_ModelMall; // 0x2C8
	private UIModelLiveTv m_ModelLiveTv; // 0x2D0
	private UIModelShoppingMall m_ModelShopppingMall; // 0x2D8
	private UIModelLogin m_ModelLogin; // 0x2E0
	private UIModelCDNAd m_ModelCDNAd; // 0x2E8
	private UIModelNewPlayerUnlockFeature m_ModelNewPlayerUnlockFeature; // 0x2F0
	private UIModelSparkPet m_ModelSparkPet; // 0x2F8
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0x300
	private UIModelRankingTips m_ModelRankingTips; // 0x308
	private UIModelKolLiveSetting m_ModelKolLiveSetting; // 0x310
	private UIActivityMasterController.ActivityCategory m_ActivityCategory; // 0x318
	private UIActivityMasterController.ActivityCategory m_DefaultActivityCategory; // 0x31C
	private string m_EventsIconDefaultName; // 0x320
	private GameObject m_EventVFX; // 0x328
	private string m_EventAnim; // 0x330
	public bool NeedShowVeteranIcon; // 0x338
	public string EventsIconName; // 0x340
	private string m_BuildIcon; // 0x348
	private Color32 m_StoreIconDefaultColor; // 0x350
	private Color32 m_GachaIconDefaultColor; // 0x354
	private Color32 m_DrawShopIconDefaultColor; // 0x358
	private Color32 m_EventIconDefaultColor; // 0x35C
	private Color32 m_StoreLabelDefaultColor; // 0x360
	private Color32 m_GachaLabelDefaultColor; // 0x364
	private Color32 m_DrawShopLabelDefaultColor; // 0x368
	private Color32 m_EventLabelDefaultColor; // 0x36C
	private uint m_MessageDispearCallID; // 0x370
	private int m_MessageLabelOrigWidth; // 0x374
	private Dictionary<uint, uint> m_HideoutIAPBundlePriorityDict; // 0x378
	private HashSet<uint> m_IAPBundleSubSet; // 0x380
	private UILobbyV2HideoutController m_HideoutController; // 0x388
	private UILobbyIAPBundleController m_LobbyIAPBundleController; // 0x390
	private UILobbyV2IAPBundleChoose1From3Controller m_IAPBundleChoose1From3Controller; // 0x398
	private UILobbyV2IAPBundleWebController m_IAPBundleWebController; // 0x3A0
	private Dictionary<uint, uint> m_RevenuePriorityDict; // 0x3A8
	private Dictionary<uint, uint> m_LobbyRightRevenuePriorityDict; // 0x3B0
	private UILobbyV2Controller.RevenueEntranceRound m_HideoutIAPBundleRevenueRound; // 0x3B8
	private UILobbyV2Controller.RevenueEntranceRound m_PaymentRevenueRound; // 0x3C0
	private UILobbyV2Controller.RevenueEntranceRound m_LobbyRightRevenueRound; // 0x3C8
	private uint m_RevenueEntranceWaitDelayCallID; // 0x3D0
	private uint m_RevenueEntranceTimedOutProtocols; // 0x3D4
	private UILobbyV2LobbyGachaBtnController m_LobbyGachaBtnController; // 0x3D8
	private UILobbyDrawShopBtnController m_LobbyDrawShopBtnController; // 0x3E0
	private UILobbyV2PurchaseEventBtnController m_PurchaseEventBtnController; // 0x3E8
	private UILobbyV2RelayMartEntranceController m_RelayMartBtnController; // 0x3F0
	private UILobbyV2MysteryMallBtnController m_MysteryMallBtnController; // 0x3F8
	private UILobbyV2BigEventTemplateController m_BigEventTemplateRevenueBtnController; // 0x400
	private UILobbyV2BigEventTemplateController m_BigEventTemplateBigEventeBtnController; // 0x408
	private UILobbyV2FlashStoreBtnController m_FlashStoreRevenueBtnController; // 0x410
	private UILobbyV2FlashStoreBtnController m_FlashStoreBigEventBtnController; // 0x418
	private UILobbyV2PaymentController m_PaymentController; // 0x420
	private UILobbyV2LocalActivityController m_LocalActivityController; // 0x428
	private UITenth_Special_Sys_LobbyEntranceController m_TenthSpecialEntranceController; // 0x430
	private UIStandardAdsController m_AdsController; // 0x438
	private Dictionary<uint, ulong> m_DictRevenueEntranceTypeToPaymentEndTime; // 0x440
	private Dictionary<uint, uint> m_DictRevenueEntranceTypePaymentType; // 0x448
	private bool m_HaveBigEvent; // 0x450
	private bool m_HaveBigEventTemplete; // 0x451
	private Dictionary<int, UIBigEventLobbyEntranceBaseController> m_BigEventEntranceDict; // 0x458
	private Coroutine m_WaitForEntranceOpenCoroutine; // 0x460
	private uint m_TenthSpecialEntranceRefreshHeartbeatKey; // 0x468
	public static int OpenFrameCount; // 0x0
	private bool m_DisableOnPopupWindowListChange; // 0x46C
	private UILobbyV2NewPlayerSigninController m_NewPlayerSigninController; // 0x470
	private UILobbyV2PreVeteranController m_PreVeteranController; // 0x478
	private UILobbyV2VeteranSigninController m_VeteranSigninController; // 0x480
	private UILobbyV2ResidentFriendListController m_ResidentFriendListController; // 0x488
	private UIControllerContext m_StartGameContext; // 0x490
	private UILobbyV2StartGameController m_StartGameController; // 0x498
	private UIAdminAbuseEntryController m_AdminAbuseEntryCtrl; // 0x4A0
	private UILoginAge18Controller m_LobbyAge18LogoCtrl; // 0x4A8
	private UILobbyV2InviteGroupBoxController m_InviteBox; // 0x4B0
	private UILobbyV2SubSystemController m_SubSystemController; // 0x4B8
	private UIHudPetAnimLobbyController m_PetAnimController; // 0x4C0
	private UIEmoteShowPanelController m_EmotePanelController; // 0x4C8
	private UIClanWarV2BarragePanelController m_ClanWarBarragePanel; // 0x4D0
	private UIGroupMemberFastMessageWindowController m_GroupMemberFastMessageWindowCtrl; // 0x4D8
	private UICommonGuideController m_CommonGuideCtrl; // 0x4E0
	public const string RANK_UNLOCK_TIPS = "rank_unlock_tips_lobbyV2";
	private bool m_LateShowAvatarLimitExpireWnd; // 0x4E8
	private bool m_IsStartDownloadEquipedOrOwnedOptionalDownload; // 0x4E9
	private static List<string> UI3DOBJECT_NAMES; // 0x8
	private static List<string> UI3DOBJECT_NAMES_NOSHADOW; // 0x10
	private GameObject m_LobbyVfx; // 0x4F0
	private const string LOBBY_NEW_SCREEN_VFX_NAME = "UIFX_Screen";
	private Transform m_LobbyFaultScreenTrans; // 0x4F8
	private Animation[] m_RecordAnimation; // 0x500
	private string m_LobbyV2AnimationType; // 0x508
	private bool m_LobbyStateChange; // 0x510
	private bool m_HasGrowthFundAutoTask; // 0x511
	private bool m_RequestTopupEvent; // 0x512
	private bool m_HaveRevenueEntrance; // 0x513
	private bool m_HaveLobbyRightRevenueEntrance; // 0x514
	private bool m_HaveHideoutIAPBundle; // 0x515
	private bool m_HideoutIAPBunldeIsHideoutFirst; // 0x516
	private bool m_HaveRefreshShoppingMallEntrance; // 0x517
	private uint m_HideoutIAPBunldeDelayCallID; // 0x518
	private uint m_NoticeRecruitDelayCallID; // 0x51C
	private uint m_NoticeChangeTeamDelayCallID; // 0x520
	private bool m_NeedRefreshLobby; // 0x524
	private bool m_IsSubSystemShow; // 0x525
	private float m_LastLobbyLocationUploadTime; // 0x528
	public const string AVATAR_EMOTESHOW_GUIDE = "AVATAR_EMOTESHOW_GUIDE";
	public const string PET_ACTION_GUIDE = "PET_ACTION_GUIDE";
	public const string VETERAN_ICON = "FF_UI_Veteran_powerIcon01";
	private UILobbyV2SpecialBtnController m_SpecialBtnCtrl; // 0x530
	private UILobbyV2GroupLeftEntranceController m_GroupLeftEntranceCtrl; // 0x538
	private UILobbyV2GroupLeftBottomEntranceController m_GroupLeftBottomEntranceCtrl; // 0x540
	private UILobbyV2SpecialEntranceController m_SpecialEntranceCtrl; // 0x548
	private Coroutine m_DelayCreateStartGame; // 0x550
	private uint m_TeamUpDelayCall; // 0x558
	private UINewbieRecruitPanelController m_NewbieRecruitPanelCtrl; // 0x560
	private uint m_NewbieRecruitTickCall; // 0x568
	private uint m_NewbieRecruitDisappearCall; // 0x56C
	private bool m_HasRequestedNewbieRecommend; // 0x570
	private bool m_IsNewbieRecruitInGroupState; // 0x571
	private bool m_InstantShowGuideFlag; // 0x572
	private const int CDNWIDTH = 256;
	private const int CDNHEIGHT = 107;
	private const int GRIDDOTWIDTH = 37;
	private const int GRIDDOTHEIGHT = 6;
	private const int DOTWIDTH = 34;
	private const int DOTHEIGHT = 6;
	private const string LOBBY_BANNER_DOT_ENABLE_SPRITE_NAME = "FF_UI_Lobby_BannerTab01";
	private const string LOBBY_BANNER_DOT_DISABLE_SPRITE_NAME = "FF_UI_Lobby_BannerTab02";
	private readonly Vector3 LeftBottomGroupPositionWithFFCenterHide; // 0x574
	private readonly Vector3 LeftBottomGroupPositionWithFFCenterShow; // 0x580
	private Transform BigEventContainer; // 0x590
	private Transform BigEventContainerFlashStore; // 0x598
	private Transform BigEventContainerTemplate; // 0x5A0
	private Transform LocalActivity; // 0x5A8
	private Transform NewPlayerSignin; // 0x5B0
	private Transform PreVeteran; // 0x5B8
	private Transform VeteranSignin; // 0x5C0
	private GameObject LeftBottomBtnGroupGO; // 0x5C8
	private Transform LobbyGacha; // 0x5D0
	private Transform LobbyDrawShop; // 0x5D8
	private Transform PurchaseEvent; // 0x5E0
	private Transform RelayMart; // 0x5E8
	private Transform MysteryMall; // 0x5F0
	private Transform FlashStore; // 0x5F8
	private Transform BigEventTemplate; // 0x600
	private ERevenueEntranceType m_RevenueEntranceType; // 0x608
	private ERevenueEntranceType m_RevenueEntranceLobbyRightTypeFirst; // 0x60C
	private ERevenueEntranceType m_RevenueEntranceLobbyRightTypeSecond; // 0x610
	private static bool m_StartToLeave; // 0x18
	private List<uint> m_LobbyV2TipsTypes; // 0x618
	private List<uint> m_LobbyV2LeftGroupTipsTypes; // 0x620
	private List<uint> m_LobbyV2LeftBottomGroupTipsTypes; // 0x628
	private UITipsNormalController m_ChatRedTipsCtrl; // 0x630
	private UITipsNormalController m_NewChatRedTipsCtrl; // 0x638
	private UITipsNormalController m_SubSystemEntranceTipsCtrl; // 0x640
	private UITipsNormalController m_BPTipsCtrl; // 0x648
	private UITipsNormalController m_StoreTipsCtrl; // 0x650
	private UITipsNormalController m_GachaTipsCtrl; // 0x658
	private UITipsNormalController m_DrawShopTipsCtrl; // 0x660
	private UITipsNormalController m_MissionTipsCtrl; // 0x668
	private UITipsNormalController m_EventTipsCtrl; // 0x670
	private UITipsNormalController m_WeaponSkinTipsCtrl; // 0x678
	private UITipsNormalController m_LabEntranceCtrl; // 0x680
	private UITipsNormalController m_BuildSystemTipsCtrl; // 0x688
	private bool m_bIsShowingCSGuide; // 0x690
	private readonly int BEFORE_STARTGAME_GUIDE_TIME; // 0x694
	private uint m_StartGameGuideCall; // 0x698
	private uint m_DelayShowMask; // 0x69C
	private Queue<Action> m_NewbieGuideQueue; // 0x6A0
	private bool m_NewbieGuideTriggered; // 0x6A8

	// Properties
	public static bool IsUILobbyInGame { get; }
	public uint ActivityCategory { get; }
	public UILobbyV2StartGameController StartGameController { get; }
	public UILobbyV2InviteGroupBoxController InviteBox { get; }

	// Methods

	// RVA: 0x228299C Offset: 0x228299C VA: 0x228299C
	public static bool get_IsUILobbyInGame() { }

	// RVA: 0x2282A48 Offset: 0x2282A48 VA: 0x2282A48
	public uint get_ActivityCategory() { }

	// RVA: 0x2282AA8 Offset: 0x2282AA8 VA: 0x2282AA8
	public UILobbyV2StartGameController get_StartGameController() { }

	// RVA: 0x2282CB4 Offset: 0x2282CB4 VA: 0x2282CB4
	public UILobbyV2InviteGroupBoxController get_InviteBox() { }

	// RVA: 0x2282D0C Offset: 0x2282D0C VA: 0x2282D0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2282E1C Offset: 0x2282E1C VA: 0x2282E1C Slot: 26
	protected override void OnUIInit() { }

	[IteratorStateMachine]
	// RVA: 0x22895E0 Offset: 0x22895E0 VA: 0x22895E0
	private IEnumerator DelayCreateStartGame() { }

	// RVA: 0x228653C Offset: 0x228653C VA: 0x228653C
	private void InjectComponentsFromView() { }

	// RVA: 0x2289A28 Offset: 0x2289A28 VA: 0x2289A28
	private void InitInGameAssistBubble() { }

	// RVA: 0x228A0E0 Offset: 0x228A0E0 VA: 0x228A0E0
	private void HideInGameAssistBubble() { }

	// RVA: 0x2289F58 Offset: 0x2289F58 VA: 0x2289F58
	private void RefreshInGameAssistBubble() { }

	// RVA: 0x228A2C4 Offset: 0x228A2C4 VA: 0x228A2C4
	private void RefreshInGameRankingTipsBubble() { }

	// RVA: 0x228A1D8 Offset: 0x228A1D8 VA: 0x228A1D8
	private void HideInGameRankingTipsBubble() { }

	// RVA: 0x2289694 Offset: 0x2289694 VA: 0x2289694
	private void CreateStartGame() { }

	// RVA: 0x228A604 Offset: 0x228A604 VA: 0x228A604
	private void OnDisable() { }

	// RVA: 0x2282BC0 Offset: 0x2282BC0 VA: 0x2282BC0
	private void UrgentCreateStartGame() { }

	// RVA: 0x228A718 Offset: 0x228A718 VA: 0x228A718
	private void NotifyStartGame() { }

	[IteratorStateMachine]
	// RVA: 0x2289860 Offset: 0x2289860 VA: 0x2289860
	private IEnumerator InitDelayNoEnsure(bool requestMapOpeningInfo) { }

	// RVA: 0x228A7B0 Offset: 0x228A7B0 VA: 0x228A7B0
	private void CreateLobbyAge18Logo() { }

	// RVA: 0x228AA78 Offset: 0x228AA78 VA: 0x228AA78
	private void EnsureSparkPetLobbyModelObserved() { }

	// RVA: 0x228ABA4 Offset: 0x228ABA4 VA: 0x228ABA4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x228ACEC Offset: 0x228ACEC VA: 0x228ACEC
	public void RefreshAssistBubble() { }

	// RVA: 0x228ADB0 Offset: 0x228ADB0 VA: 0x228ADB0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x228F608 Offset: 0x228F608 VA: 0x228F608
	private void TakePhotoChangeUI(bool isShow) { }

	// RVA: 0x228FB0C Offset: 0x228FB0C VA: 0x228FB0C
	private void UpdateHyperBookEntranceRedPointByUnlockOrDraw() { }

	[IteratorStateMachine]
	// RVA: 0x228EB5C Offset: 0x228EB5C VA: 0x228EB5C
	private IEnumerator RefreshLobbyTips() { }

	// RVA: 0x228FBC0 Offset: 0x228FBC0 VA: 0x228FBC0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x22905D4 Offset: 0x22905D4 VA: 0x22905D4
	private void ShowFirstGuideMatchGuide() { }

	// RVA: 0x2290A6C Offset: 0x2290A6C VA: 0x2290A6C
	private void OnServerConfirmed(int value, bool flag1) { }

	// RVA: 0x2290B54 Offset: 0x2290B54 VA: 0x2290B54 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2291978 Offset: 0x2291978 VA: 0x2291978 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2291CA8 Offset: 0x2291CA8 VA: 0x2291CA8 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x22923EC Offset: 0x22923EC VA: 0x22923EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x229294C Offset: 0x229294C VA: 0x229294C Slot: 73
	public override List<string> GetNeedShowUI3dObjectNames() { }

	// RVA: 0x2292A68 Offset: 0x2292A68 VA: 0x2292A68 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x229B228 Offset: 0x229B228 VA: 0x229B228 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x229BAF0 Offset: 0x229BAF0 VA: 0x229BAF0
	private void OnVaultBtnClick() { }

	// RVA: 0x229BCD4 Offset: 0x229BCD4 VA: 0x229BCD4
	private void OnWeaponSkinBtnClick() { }

	// RVA: 0x229BE0C Offset: 0x229BE0C VA: 0x229BE0C
	private void OnBuildBtnClick() { }

	// RVA: 0x229BF64 Offset: 0x229BF64 VA: 0x229BF64
	private void OnLabEntranceBtnClick() { }

	// RVA: 0x229C050 Offset: 0x229C050 VA: 0x229C050
	private void OnChatRecruitBtnClick() { }

	// RVA: 0x229C2D8 Offset: 0x229C2D8 VA: 0x229C2D8
	public void OnRecruitTeammateBtnClick() { }

	// RVA: 0x229C38C Offset: 0x229C38C VA: 0x229C38C
	private void OnNoticeChangeTeamBtnClick() { }

	// RVA: 0x229C80C Offset: 0x229C80C VA: 0x229C80C
	private bool GetNoticeChangeTeamOpenMapBonus(uint matchMode) { }

	// RVA: 0x229C8B4 Offset: 0x229C8B4 VA: 0x229C8B4
	private uint GetNoticeChangeTeamSpecialModeEventId(uint gameMode, uint matchMode) { }

	// RVA: 0x229CBA4 Offset: 0x229CBA4 VA: 0x229CBA4
	private void OnChatBtnClick() { }

	// RVA: 0x229CEA0 Offset: 0x229CEA0 VA: 0x229CEA0
	private void OnChatMessageBtnClick() { }

	// RVA: 0x229D0C8 Offset: 0x229D0C8 VA: 0x229D0C8
	private void OnFastSendGiftBtnClick() { }

	// RVA: 0x229D518 Offset: 0x229D518 VA: 0x229D518
	private void OnChatMessageLabelScrollFinish() { }

	// RVA: 0x229D65C Offset: 0x229D65C VA: 0x229D65C
	private void OnBooyahPassBtnClick() { }

	// RVA: 0x229D88C Offset: 0x229D88C VA: 0x229D88C
	private void OnMissionBtnClick() { }

	// RVA: 0x229D9F4 Offset: 0x229D9F4 VA: 0x229D9F4
	private void OnEventsBtnClick() { }

	// RVA: 0x229DD00 Offset: 0x229DD00 VA: 0x229DD00
	public uint GetEventsGotoItemId() { }

	// RVA: 0x229DD90 Offset: 0x229DD90 VA: 0x229DD90
	private void OnStoreBtnClick() { }

	// RVA: 0x229E000 Offset: 0x229E000 VA: 0x229E000
	private void OnGachaBtnClick() { }

	// RVA: 0x229E0C8 Offset: 0x229E0C8 VA: 0x229E0C8
	private void OnDrawShopBtnClick() { }

	// RVA: 0x229E1B4 Offset: 0x229E1B4 VA: 0x229E1B4
	private void OnSubSystemEntranceBtnClick() { }

	// RVA: 0x229BBDC Offset: 0x229BBDC VA: 0x229BBDC
	private void OnBtnClickLog(string log) { }

	// RVA: 0x229E4B8 Offset: 0x229E4B8 VA: 0x229E4B8
	private void OnLadderMatchEnter(UiLadderMatchEnterContext ctx) { }

	// RVA: 0x229E620 Offset: 0x229E620 VA: 0x229E620
	private bool IsLadderMatchLevelSatisfied() { }

	// RVA: 0x229E730 Offset: 0x229E730 VA: 0x229E730
	private void OnLobbyV2RefreshRevenueEntrance(uint entranceType) { }

	// RVA: 0x229F2A8 Offset: 0x229F2A8 VA: 0x229F2A8
	private void OnLobbyV2RefreshLeftEntrance(uint entranceType) { }

	// RVA: 0x229F7C8 Offset: 0x229F7C8 VA: 0x229F7C8
	private void OnLobbyV2RefreshHideoutIAPBundleEntrance(uint entranceType, uint subType) { }

	// RVA: 0x229FC60 Offset: 0x229FC60 VA: 0x229FC60
	private void OnMallQuit() { }

	// RVA: 0x228CCF4 Offset: 0x228CCF4 VA: 0x228CCF4
	private void OnRefreshGroupModeUI() { }

	// RVA: 0x22A044C Offset: 0x22A044C VA: 0x22A044C
	public void OnLeftBtnAndEntranceRepositon() { }

	// RVA: 0x229FCC0 Offset: 0x229FCC0 VA: 0x229FCC0
	private void OnGroupStateChange(bool inTeam) { }

	// RVA: 0x22A0548 Offset: 0x22A0548 VA: 0x22A0548
	private void OnLeftContainerActiveChange(bool active) { }

	// RVA: 0x22A0A6C Offset: 0x22A0A6C VA: 0x22A0A6C
	private void OnLeftBottomContainerActiveChange(bool active) { }

	// RVA: 0x22A0C38 Offset: 0x22A0C38 VA: 0x22A0C38
	private void OnLeftGroupActiveChange(bool active) { }

	// RVA: 0x22A0F54 Offset: 0x22A0F54 VA: 0x22A0F54
	private void OnLeftBottomGroupActiveChange(bool active) { }

	// RVA: 0x228CD78 Offset: 0x228CD78 VA: 0x228CD78
	private void OnChatGroupInfoChange() { }

	// RVA: 0x22A127C Offset: 0x22A127C VA: 0x22A127C
	private void OnGroupStateChangeResetTopRightEntrance(bool inTeam) { }

	// RVA: 0x22A1C84 Offset: 0x22A1C84 VA: 0x22A1C84
	private void OnGroupStateChangeResetWidgetSize(int width, int height) { }

	// RVA: 0x22A1E48 Offset: 0x22A1E48 VA: 0x22A1E48
	private void OnGroupStateChangeResetLeftTopEntrance(bool inTeam) { }

	// RVA: 0x22A04C0 Offset: 0x22A04C0 VA: 0x22A04C0
	private void OnGroupStateChangeResetEntrance(bool inTeam) { }

	// RVA: 0x2292120 Offset: 0x2292120 VA: 0x2292120
	private void OnSetLobbyObjectVisibleState(bool hideLobby) { }

	// RVA: 0x22A2418 Offset: 0x22A2418 VA: 0x22A2418
	private void OnGameModeVisibleChange() { }

	// RVA: 0x22A248C Offset: 0x22A248C VA: 0x22A248C
	private void OnOpenSetting(UiOpensettingContext ctx) { }

	// RVA: 0x22A26A4 Offset: 0x22A26A4 VA: 0x22A26A4
	private void OnPetHideActionPanel() { }

	// RVA: 0x22A2790 Offset: 0x22A2790 VA: 0x22A2790
	private void OnShowAvatarEmotePanel() { }

	// RVA: 0x2288A90 Offset: 0x2288A90 VA: 0x2288A90
	private void InitCenterEmotePanelClickState() { }

	// RVA: 0x22A2A18 Offset: 0x22A2A18 VA: 0x22A2A18
	private void ChangeCenterEmotePanelClickState(bool state) { }

	// RVA: 0x22A2BA4 Offset: 0x22A2BA4 VA: 0x22A2BA4
	private void OnCenterEmoteEmotePanelClick() { }

	// RVA: 0x22A2D84 Offset: 0x22A2D84 VA: 0x22A2D84
	private void OnPetShowActionClick(UiPetAnimationShowContext data) { }

	// RVA: 0x22A3180 Offset: 0x22A3180 VA: 0x22A3180
	private void OnTouchLocalAvatar() { }

	// RVA: 0x22A3398 Offset: 0x22A3398 VA: 0x22A3398
	private void OnCloseEmotePanel() { }

	// RVA: 0x22A3470 Offset: 0x22A3470 VA: 0x22A3470
	private void OnRoomHangup() { }

	// RVA: 0x22A3588 Offset: 0x22A3588 VA: 0x22A3588
	private void OnRoomHangupEnd() { }

	// RVA: 0x228D01C Offset: 0x228D01C VA: 0x228D01C
	private void CheckPetLobbyAction() { }

	// RVA: 0x228D360 Offset: 0x228D360 VA: 0x228D360
	private void OpenAvatarLimitExpireWindow() { }

	// RVA: 0x229A6B0 Offset: 0x229A6B0 VA: 0x229A6B0
	private void CheckAutoDownloadOptionalDownloadOwneOrEquipedClothes() { }

	// RVA: 0x22A3608 Offset: 0x22A3608 VA: 0x22A3608
	private void ShowHideResidentFriendList(bool flag) { }

	// RVA: 0x2288AF4 Offset: 0x2288AF4 VA: 0x2288AF4
	private void RefreshRoomInfo() { }

	// RVA: 0x2288DD4 Offset: 0x2288DD4 VA: 0x2288DD4
	private void RefreshOptionalDownload() { }

	// RVA: 0x2298528 Offset: 0x2298528 VA: 0x2298528
	private void RefreshAvatarCloth() { }

	// RVA: 0x2298318 Offset: 0x2298318 VA: 0x2298318
	private void RefreshAvatarTransformer() { }

	// RVA: 0x228E870 Offset: 0x228E870 VA: 0x228E870
	private void RefreshTailorEffect() { }

	// RVA: 0x228D57C Offset: 0x228D57C VA: 0x228D57C
	private void RefreshBackFromPaymentShowSecondRecharge() { }

	// RVA: 0x228DC14 Offset: 0x228DC14 VA: 0x228DC14
	private void RefreshRelationShareSkillTips() { }

	// RVA: 0x2289304 Offset: 0x2289304 VA: 0x2289304
	public void TrySetCompatibleLoginView() { }

	// RVA: 0x22A38F0 Offset: 0x22A38F0 VA: 0x22A38F0
	private void SetPreCloseView() { }

	// RVA: 0x22A3890 Offset: 0x22A3890 VA: 0x22A3890
	private void SetCompatibleLoginView() { }

	// RVA: 0x228D188 Offset: 0x228D188 VA: 0x228D188
	private void RefreshHDIPMusic() { }

	// RVA: 0x22992B0 Offset: 0x22992B0 VA: 0x22992B0
	private void UpdateLobbyMusic() { }

	// RVA: 0x2287B00 Offset: 0x2287B00 VA: 0x2287B00
	private void InitDefaultParam() { }

	// RVA: 0x2287C7C Offset: 0x2287C7C VA: 0x2287C7C
	private void InitMask() { }

	// RVA: 0x22880E0 Offset: 0x22880E0 VA: 0x22880E0
	private void InitLobbyV2ABTest() { }

	// RVA: 0x2288288 Offset: 0x2288288 VA: 0x2288288
	private void InitLeftEntranceGroup() { }

	// RVA: 0x2299E84 Offset: 0x2299E84 VA: 0x2299E84
	private void RefreshStoreView() { }

	// RVA: 0x229A72C Offset: 0x229A72C VA: 0x229A72C
	private void RefreshGachaView() { }

	// RVA: 0x229AA44 Offset: 0x229AA44 VA: 0x229AA44
	private void RefreshDrawShopView() { }

	// RVA: 0x228C638 Offset: 0x228C638 VA: 0x228C638
	private void RefreshBooyahPassView() { }

	// RVA: 0x22969A8 Offset: 0x22969A8 VA: 0x22969A8
	private void RefreshMissionView() { }

	// RVA: 0x228C7CC Offset: 0x228C7CC VA: 0x228C7CC
	private void RefreshEventsView() { }

	// RVA: 0x22A4BE4 Offset: 0x22A4BE4 VA: 0x22A4BE4
	private void RefreshAnniversary10CollectionEntry() { }

	// RVA: 0x22A4384 Offset: 0x22A4384 VA: 0x22A4384
	private bool RefreshReleastNotesBtn() { }

	// RVA: 0x22A4744 Offset: 0x22A4744 VA: 0x22A4744
	private bool RefreshFestivalBtn(EventTabType festivalIconType) { }

	// RVA: 0x22A5098 Offset: 0x22A5098 VA: 0x22A5098
	private uint GetLeftButtonGroupActiveEntranceNumber() { }

	// RVA: 0x22A3E54 Offset: 0x22A3E54 VA: 0x22A3E54
	private void RefreshLeftBottomBtnGroupSpriteBgScale(bool isGroup) { }

	// RVA: 0x22A52C4 Offset: 0x22A52C4 VA: 0x22A52C4
	private void OnKolLiveBtnClick() { }

	// RVA: 0x228BDD8 Offset: 0x228BDD8 VA: 0x228BDD8
	private void RefreshKolLiveEntrance() { }

	// RVA: 0x228C254 Offset: 0x228C254 VA: 0x228C254
	private void CrossFadeEventAnimator() { }

	// RVA: 0x2291B9C Offset: 0x2291B9C VA: 0x2291B9C
	private void DestoryEventVFXObj() { }

	// RVA: 0x22A3950 Offset: 0x22A3950 VA: 0x22A3950
	private void RefreshVaultView() { }

	// RVA: 0x22A3A44 Offset: 0x22A3A44 VA: 0x22A3A44
	private void RefreshWeaponSkinView() { }

	// RVA: 0x229AD5C Offset: 0x229AD5C VA: 0x229AD5C
	private void RefreshBuildView() { }

	// RVA: 0x228EE08 Offset: 0x228EE08 VA: 0x228EE08
	private void RefreshBuildIcon() { }

	// RVA: 0x22A4C70 Offset: 0x22A4C70 VA: 0x22A4C70
	private void RefreshVeteranEventsIcon(bool isNeedShowEventSkinTimeLine) { }

	// RVA: 0x22A3B38 Offset: 0x22A3B38 VA: 0x22A3B38
	private void RefreshLabEntranceView() { }

	// RVA: 0x22A3CF8 Offset: 0x22A3CF8 VA: 0x22A3CF8
	private void RefreshSubSystemView() { }

	// RVA: 0x228C5B0 Offset: 0x228C5B0 VA: 0x228C5B0
	private void RefreshAllEntranceView() { }

	// RVA: 0x22A53F0 Offset: 0x22A53F0 VA: 0x22A53F0
	private void RefreshUnlockVFXEntrance() { }

	// RVA: 0x22A3FAC Offset: 0x22A3FAC VA: 0x22A3FAC
	private void UpdateLevelEntrance(LevelEntranceDataManager.EntranceIdType entranceType) { }

	// RVA: 0x22A3D5C Offset: 0x22A3D5C VA: 0x22A3D5C
	private void UpdateLeftBottomBtnGroupPosition(bool isShow) { }

	// RVA: 0x2296098 Offset: 0x2296098 VA: 0x2296098
	private void RefreshLatestMessage() { }

	// RVA: 0x22963F4 Offset: 0x22963F4 VA: 0x22963F4
	private void RefreshChatRedTips() { }

	// RVA: 0x228BF1C Offset: 0x228BF1C VA: 0x228BF1C
	private void BeginRevenueEntranceRound() { }

	// RVA: 0x22A6190 Offset: 0x22A6190 VA: 0x22A6190
	private void RestoreCompletedRevenueEntranceProtocols() { }

	// RVA: 0x2299990 Offset: 0x2299990 VA: 0x2299990
	private bool IsFlashStoreEntranceProtocolComplete() { }

	[IDTag(1)]
	// RVA: 0x2295180 Offset: 0x2295180 VA: 0x2295180
	private void CompleteRevenueEntranceProtocol(UILobbyV2Controller.RevenueEntranceProtocol protocol) { }

	[IDTag(0)]
	// RVA: 0x22A63D8 Offset: 0x22A63D8 VA: 0x22A63D8
	private static void CompleteRevenueEntranceProtocol(UILobbyV2Controller.RevenueEntranceRound round, uint protocolMask) { }

	// RVA: 0x22A6458 Offset: 0x22A6458 VA: 0x22A6458
	private bool CanShowRevenueEntrance(UILobbyV2Controller.RevenueEntranceSlot slot) { }

	// RVA: 0x22A6598 Offset: 0x22A6598 VA: 0x22A6598
	private UILobbyV2Controller.RevenueEntranceRound GetRevenueEntranceRound(UILobbyV2Controller.RevenueEntranceSlot slot) { }

	// RVA: 0x22A6644 Offset: 0x22A6644 VA: 0x22A6644
	private void OnRevenueEntranceWaitTimeout() { }

	// RVA: 0x22A68D8 Offset: 0x22A68D8 VA: 0x22A68D8
	private static uint GetIncompleteRevenueEntranceProtocols(UILobbyV2Controller.RevenueEntranceRound round) { }

	// RVA: 0x22A607C Offset: 0x22A607C VA: 0x22A607C
	private void CommitRevenueEntranceRound(UILobbyV2Controller.RevenueEntranceRound round) { }

	// RVA: 0x22A6958 Offset: 0x22A6958 VA: 0x22A6958
	private void TryCancelRevenueEntranceWaitAfterAllCommitted() { }

	// RVA: 0x22A6A00 Offset: 0x22A6A00 VA: 0x22A6A00
	private void CancelRevenueEntranceWaitDelayCall() { }

	// RVA: 0x2290178 Offset: 0x2290178 VA: 0x2290178
	private void StopRevenueEntranceRound() { }

	// RVA: 0x228888C Offset: 0x228888C VA: 0x228888C
	private void InitHideoutIAPBundle() { }

	// RVA: 0x22A6ABC Offset: 0x22A6ABC VA: 0x22A6ABC
	private void AddHideoutIAPBunldeEntrance(uint eRevenueEntranceType, uint IAPBundleSubType = 0) { }

	// RVA: 0x229F854 Offset: 0x229F854 VA: 0x229F854
	private void RemoveHideoutIAPBunldeEntrance(uint eRevenueEntranceType, uint IAPBundleSubType = 0) { }

	// RVA: 0x2294A6C Offset: 0x2294A6C VA: 0x2294A6C
	private void TryShowHideoutIAPBunldeEntrance() { }

	// RVA: 0x22A75A0 Offset: 0x22A75A0 VA: 0x22A75A0
	private void PlayHideoutIAPBunldeTween() { }

	// RVA: 0x22A7638 Offset: 0x22A7638 VA: 0x22A7638
	private void PlayHideoutTween() { }

	// RVA: 0x22A76F8 Offset: 0x22A76F8 VA: 0x22A76F8
	private void PlayIAPTween() { }

	// RVA: 0x22A73C8 Offset: 0x22A73C8 VA: 0x22A73C8
	private void UpdateHideoutAds() { }

	// RVA: 0x22964E0 Offset: 0x22964E0 VA: 0x22964E0
	private void RefreshHideoutAds() { }

	// RVA: 0x22A6C38 Offset: 0x22A6C38 VA: 0x22A6C38
	private void UpdateIAPBundleActivityState() { }

	// RVA: 0x2294778 Offset: 0x2294778 VA: 0x2294778
	private void RefreshIAPBundleActivityState() { }

	// RVA: 0x22A77B8 Offset: 0x22A77B8 VA: 0x22A77B8
	private void OnRefreshIAPBundleActivityState() { }

	// RVA: 0x22886C4 Offset: 0x22886C4 VA: 0x22886C4
	private void InitRevenueContainer() { }

	// RVA: 0x22A5E4C Offset: 0x22A5E4C VA: 0x22A5E4C
	private void InitLobbyRightRevenueContainer() { }

	// RVA: 0x22A7820 Offset: 0x22A7820 VA: 0x22A7820
	private void AddRevenueEntrance(uint eRevenueEntranceType) { }

	// RVA: 0x229E7AC Offset: 0x229E7AC VA: 0x229E7AC
	private void RemoveRevenueEntrance(uint eRevenueEntranceType) { }

	// RVA: 0x22A7CAC Offset: 0x22A7CAC VA: 0x22A7CAC
	private void RefreshRevenueContainer(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x2295358 Offset: 0x2295358 VA: 0x2295358
	private void TryShowRevenueEntrance() { }

	// RVA: 0x2295630 Offset: 0x2295630 VA: 0x2295630
	private void TryShowLobbyRightRevenueEntrance() { }

	// RVA: 0x22A9730 Offset: 0x22A9730 VA: 0x22A9730
	private void ClearLobbyRightRevenueEntrance() { }

	// RVA: 0x22A97A0 Offset: 0x22A97A0 VA: 0x22A97A0
	private void ShowTwoRevenueEntrances() { }

	// RVA: 0x22A7990 Offset: 0x22A7990 VA: 0x22A7990
	private Transform GetEntranceContainerByType(ERevenueEntranceType entranceType) { }

	// RVA: 0x22A9F44 Offset: 0x22A9F44 VA: 0x22A9F44
	private void ShowSingleRevenueEntrance() { }

	// RVA: 0x22A7E7C Offset: 0x22A7E7C VA: 0x22A7E7C
	private void TryShowRevenueEntranceDetail(uint entranceType) { }

	// RVA: 0x2296A9C Offset: 0x2296A9C VA: 0x2296A9C
	private void RefreshLobbyGacha() { }

	// RVA: 0x22A7D6C Offset: 0x22A7D6C VA: 0x22A7D6C
	private void RefreshDrawShop() { }

	// RVA: 0x2297658 Offset: 0x2297658 VA: 0x2297658
	private void RefreshPurchaseEvent() { }

	// RVA: 0x229770C Offset: 0x229770C VA: 0x229770C
	private void RefreshRelayMart() { }

	// RVA: 0x2296D30 Offset: 0x2296D30 VA: 0x2296D30
	private void RefreshNewBieGacha() { }

	// RVA: 0x2297804 Offset: 0x2297804 VA: 0x2297804
	private void RefreshMysteryMall() { }

	// RVA: 0x2294F78 Offset: 0x2294F78 VA: 0x2294F78
	private void RefreshPayment(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x22AA2A8 Offset: 0x22AA2A8 VA: 0x22AA2A8
	private void RefreshFirstTimePayment() { }

	// RVA: 0x22AA384 Offset: 0x22AA384 VA: 0x22AA384
	private void RefreshSecondTimePayment() { }

	// RVA: 0x22AA460 Offset: 0x22AA460 VA: 0x22AA460
	private void RefreshGrowthFundV2Payment() { }

	// RVA: 0x22AA550 Offset: 0x22AA550 VA: 0x22AA550
	private void RefreshOtherTypePayment(uint revenueEntranceType, UIModelPayment.PaymentButtonStyle paymentButtonType, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x22AA66C Offset: 0x22AA66C VA: 0x22AA66C
	private uint GetPaymentData(UIModelPayment.PaymentButtonStyle paymentType, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x22978B8 Offset: 0x22978B8 VA: 0x22978B8
	private void RefreshBigEventTemplateByRevEntrance() { }

	// RVA: 0x22957CC Offset: 0x22957CC VA: 0x22957CC
	private void RefreshBigEventTemplateByBigEventEntrance() { }

	// RVA: 0x229940C Offset: 0x229940C VA: 0x229940C
	private void RefreshFlashStoreByRevEntrance(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x22995CC Offset: 0x22995CC VA: 0x22995CC
	private void RefreshFlashStoreByBigEventEntrance() { }

	// RVA: 0x2298908 Offset: 0x2298908 VA: 0x2298908
	private void RefreshAllBigEventEntrance() { }

	[IteratorStateMachine]
	// RVA: 0x22AADB0 Offset: 0x22AADB0 VA: 0x22AADB0
	private IEnumerator WaitForBigEventEntranceOpen(uint openTime) { }

	// RVA: 0x2295B14 Offset: 0x2295B14 VA: 0x2295B14
	private void RefreshTenthSpecialEntrance() { }

	// RVA: 0x22AAE6C Offset: 0x22AAE6C VA: 0x22AAE6C
	private ulong GetTenthSpecialEntranceRefreshTimestamp() { }

	// RVA: 0x22AAF70 Offset: 0x22AAF70 VA: 0x22AAF70
	private void StartTenthSpecialEntranceRefreshHeartbeat() { }

	// RVA: 0x22AB0A8 Offset: 0x22AB0A8 VA: 0x22AB0A8
	private void OnTenthSpecialEntranceRefreshHeartbeat() { }

	// RVA: 0x2292858 Offset: 0x2292858 VA: 0x2292858
	private void StopTenthSpecialEntranceRefreshHeartbeat() { }

	// RVA: 0x22AB1A4 Offset: 0x22AB1A4 VA: 0x22AB1A4
	private void OnShowTenthSpecialLobbyEntranceBanner() { }

	// RVA: 0x22AB27C Offset: 0x22AB27C VA: 0x22AB27C
	public Transform GetTenthSpecialEntranceTransform() { }

	// RVA: 0x2299A98 Offset: 0x2299A98 VA: 0x2299A98
	private void RefreshNewPlayerSignin() { }

	// RVA: 0x229F3A4 Offset: 0x229F3A4 VA: 0x229F3A4
	private void RefreshPreVeteran() { }

	// RVA: 0x229A294 Offset: 0x229A294 VA: 0x229A294
	private void RefreshVeteran() { }

	// RVA: 0x2295D74 Offset: 0x2295D74 VA: 0x2295D74
	private void RefreshLocalActivityEntranceByTwoTypeBigEventEntrance() { }

	[IteratorStateMachine]
	// RVA: 0x228C4FC Offset: 0x228C4FC VA: 0x228C4FC
	private IEnumerator DelayRefreshActivityEntrance() { }

	// RVA: 0x228C314 Offset: 0x228C314 VA: 0x228C314
	private void RefreshActivityEntrance() { }

	// RVA: 0x228D738 Offset: 0x228D738 VA: 0x228D738
	private void RefreshShoppingMallEntrance(bool force = false) { }

	// RVA: 0x228F350 Offset: 0x228F350 VA: 0x228F350
	private void RefreshShoppingMallAdsBanner() { }

	// RVA: 0x22AB2F4 Offset: 0x22AB2F4 VA: 0x22AB2F4
	private List<UIModelLobbyAds.AdInfo> GetLobbyShoppingMallBannerAdRes() { }

	// RVA: 0x229C200 Offset: 0x229C200 VA: 0x229C200
	public void CloseInviteBoxWithUIEffect() { }

	// RVA: 0x228BCEC Offset: 0x228BCEC VA: 0x228BCEC
	public void CloseInviteBoxWithOutUIEffect() { }

	// RVA: 0x22AB89C Offset: 0x22AB89C VA: 0x22AB89C
	private void ShowInviteGroupBox() { }

	// RVA: 0x22AB990 Offset: 0x22AB990 VA: 0x22AB990
	public void OpenInviteGroupBox(GroupInviteMemberType defaultInviteType = 0) { }

	// RVA: 0x22ABBA0 Offset: 0x22ABBA0 VA: 0x22ABBA0
	private void OnInviteClick() { }

	// RVA: 0x22ABD14 Offset: 0x22ABD14 VA: 0x22ABD14
	private void OpenGameAssistTodayBattleReport() { }

	// RVA: 0x22ABF6C Offset: 0x22ABF6C VA: 0x22ABF6C
	private void OpenBigEventSummary() { }

	// RVA: 0x22AC090 Offset: 0x22AC090 VA: 0x22AC090
	private ELimitedEvent.EventID GetCurrentProcessEventId() { }

	// RVA: 0x22AC258 Offset: 0x22AC258 VA: 0x22AC258
	public void OnInGameReturnToLobby() { }

	// RVA: 0x22AD2C0 Offset: 0x22AD2C0 VA: 0x22AD2C0
	public void StartReturnFromInGameAutoTask() { }

	// RVA: 0x22AE95C Offset: 0x22AE95C VA: 0x22AE95C
	private bool NeedStartReturnFromInGameAutoTask() { }

	// RVA: 0x22AE9E0 Offset: 0x22AE9E0 VA: 0x22AE9E0
	private bool CheckIsWorkShopAndEnterSceneEdit() { }

	// RVA: 0x22AEAD4 Offset: 0x22AEAD4 VA: 0x22AEAD4
	public void StartLoginAutoTask() { }

	// RVA: 0x22AFE14 Offset: 0x22AFE14 VA: 0x22AFE14
	private void BlockTasksForPriorityTask() { }

	// RVA: 0x22AFF44 Offset: 0x22AFF44 VA: 0x22AFF44
	private void OnBeginToGotoYard() { }

	// RVA: 0x22B0134 Offset: 0x22B0134 VA: 0x22B0134
	private void ResetPanels() { }

	// RVA: 0x22B0218 Offset: 0x22B0218 VA: 0x22B0218
	private void Update() { }

	// RVA: 0x2288EF8 Offset: 0x2288EF8 VA: 0x2288EF8
	private void TryInitTips() { }

	// RVA: 0x22B0470 Offset: 0x22B0470 VA: 0x22B0470 Slot: 79
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x22B060C Offset: 0x22B060C VA: 0x22B060C
	private void InitCommonTipsCtrl(ETipsType type, int num) { }

	// RVA: 0x22A071C Offset: 0x22A071C VA: 0x22A071C
	private void InitSoloTipsCtrl(ETipsType type, int num) { }

	// RVA: 0x22B0704 Offset: 0x22B0704 VA: 0x22B0704
	private void InitTipsCtrl(ref UITipsNormalController ctrl, Transform trans, TipsIconType iconType, ETipsType eTipsType = 0) { }

	// RVA: 0x22B0888 Offset: 0x22B0888 VA: 0x22B0888
	private void RefreshWeaponSysNewTip() { }

	// RVA: 0x22965E0 Offset: 0x22965E0 VA: 0x22965E0
	private void RefreshSubSystemLiveTip() { }

	// RVA: 0x22B0A70 Offset: 0x22B0A70 VA: 0x22B0A70
	private bool CanShowSubSystemLiveTip() { }

	// RVA: 0x22967CC Offset: 0x22967CC VA: 0x22967CC
	private void RefreshSubSytemRedPoint() { }

	// RVA: 0x22B0C6C Offset: 0x22B0C6C VA: 0x22B0C6C
	private void RefreshBuildSystemTips() { }

	// RVA: 0x22B0D38 Offset: 0x22B0D38 VA: 0x22B0D38
	private void RefreshNewbiePresetGiftTips() { }

	// RVA: 0x22A4FB8 Offset: 0x22A4FB8 VA: 0x22A4FB8
	private void RefreshAnniversary10CollectionTips() { }

	// RVA: 0x22B0E20 Offset: 0x22B0E20 VA: 0x22B0E20
	private void CheckRankExchangeMallTips() { }

	// RVA: 0x2296F10 Offset: 0x2296F10 VA: 0x2296F10
	private void CheckGachaFreeTips() { }

	// RVA: 0x22B1050 Offset: 0x22B1050 VA: 0x22B1050
	private void CheckDrawShopFreeTips() { }

	// RVA: 0x2297018 Offset: 0x2297018 VA: 0x2297018
	private void RefreshLobbyGachaTips() { }

	// RVA: 0x229742C Offset: 0x229742C VA: 0x229742C
	private void RefreshLobbyDrawShopTips() { }

	// RVA: 0x2290E4C Offset: 0x2290E4C VA: 0x2290E4C
	public void RefreshLobbyBPRedTips() { }

	// RVA: 0x2291108 Offset: 0x2291108 VA: 0x2291108
	private void RefreshLobbyLoadoutBubble() { }

	// RVA: 0x22AD140 Offset: 0x22AD140 VA: 0x22AD140
	public void HandleReturnToLobby() { }

	// RVA: 0x229795C Offset: 0x229795C VA: 0x229795C
	public void OnEventDataReady(LobbyEventType lobbyEventType, bool needRefresh = true) { }

	// RVA: 0x228EC10 Offset: 0x228EC10 VA: 0x228EC10
	public void RefreshBubble() { }

	// RVA: 0x22B10F8 Offset: 0x22B10F8 VA: 0x22B10F8
	private bool IsBigEventTemplateEntranceShowed() { }

	// RVA: 0x22B12B8 Offset: 0x22B12B8 VA: 0x22B12B8
	private void ResetBigEventTemplateEntranceIntro() { }

	// RVA: 0x22B13DC Offset: 0x22B13DC VA: 0x22B13DC
	private bool RefreshBigEventTemplateEntranceIntro() { }

	// RVA: 0x22A1C14 Offset: 0x22A1C14 VA: 0x22A1C14
	private void RefreshTenthSpecialBubble() { }

	// RVA: 0x22B1500 Offset: 0x22B1500 VA: 0x22B1500
	private bool IsTenthSpecialBubbleCanShow() { }

	// RVA: 0x22B15E4 Offset: 0x22B15E4 VA: 0x22B15E4
	private bool ShowTenthSpecialBubble() { }

	// RVA: 0x22B16B4 Offset: 0x22B16B4 VA: 0x22B16B4
	private void ResetTenthSpecialBubble() { }

	// RVA: 0x22B1790 Offset: 0x22B1790 VA: 0x22B1790
	private void ResetBigEventBubble() { }

	// RVA: 0x22B1A90 Offset: 0x22B1A90 VA: 0x22B1A90
	private bool IsBigEventBubbleCanShow() { }

	// RVA: 0x22B1C18 Offset: 0x22B1C18 VA: 0x22B1C18
	private bool NeedShowBigEventIntro() { }

	// RVA: 0x22B1E0C Offset: 0x22B1E0C VA: 0x22B1E0C
	private void SetAnniversary10CollectionBubbleActive(bool active) { }

	// RVA: 0x22B1F7C Offset: 0x22B1F7C VA: 0x22B1F7C
	private bool NeedShowAnniversary10CollectionBubble() { }

	// RVA: 0x22B2010 Offset: 0x22B2010 VA: 0x22B2010
	private bool IsAnniversary10CollectionBubbleCanShow() { }

	// RVA: 0x22B2178 Offset: 0x22B2178 VA: 0x22B2178
	private void ResetAnniversary10CollectionBubble() { }

	// RVA: 0x22B21D4 Offset: 0x22B21D4 VA: 0x22B21D4
	private void ResetLobbyGachaBubble() { }

	// RVA: 0x22B22A4 Offset: 0x22B22A4 VA: 0x22B22A4
	private bool ShowLobbyGachaIntroIfNeed() { }

	// RVA: 0x22B2378 Offset: 0x22B2378 VA: 0x22B2378
	private bool ShowLobbyDrawShopIntroIfNeed() { }

	// RVA: 0x22B244C Offset: 0x22B244C VA: 0x22B244C
	private bool IsLobbyDrawShopBubbleCanShow() { }

	// RVA: 0x22B2520 Offset: 0x22B2520 VA: 0x22B2520
	private void ResetLobbyDrawShopBubble() { }

	// RVA: 0x22B25F0 Offset: 0x22B25F0 VA: 0x22B25F0
	private bool IsLobbyGachaBubbleCanShow() { }

	// RVA: 0x22B2838 Offset: 0x22B2838 VA: 0x22B2838
	private void ResetBooyahPassBubble() { }

	// RVA: 0x22B296C Offset: 0x22B296C VA: 0x22B296C
	private void ResetNewBieOfferBubble() { }

	// RVA: 0x22B2AA0 Offset: 0x22B2AA0 VA: 0x22B2AA0
	private void ResetFlashStoreBubble() { }

	// RVA: 0x22B2D58 Offset: 0x22B2D58 VA: 0x22B2D58
	private bool IsFlashStoreBubbleCanShow() { }

	// RVA: 0x22B3000 Offset: 0x22B3000 VA: 0x22B3000
	private bool NeedShowFlshStoreIntro() { }

	// RVA: 0x22B3124 Offset: 0x22B3124 VA: 0x22B3124
	private bool NeedShowBooyahPassBubble() { }

	// RVA: 0x22B3578 Offset: 0x22B3578 VA: 0x22B3578
	private bool NeedShowNewBieOfferBubble() { }

	// RVA: 0x22B3770 Offset: 0x22B3770 VA: 0x22B3770
	private void ResetPreVeteranBubble() { }

	// RVA: 0x22B3840 Offset: 0x22B3840 VA: 0x22B3840
	private bool IsPreVeteranBubbleCanShow() { }

	// RVA: 0x22B3924 Offset: 0x22B3924 VA: 0x22B3924
	private bool IsBooyahPassBubbleCanShow() { }

	// RVA: 0x22B3A80 Offset: 0x22B3A80 VA: 0x22B3A80
	private bool IsNewBieOfferBubbleCanShow() { }

	// RVA: 0x22B3BE8 Offset: 0x22B3BE8 VA: 0x22B3BE8
	private bool ShowPreVeteranBubble() { }

	// RVA: 0x22B3CB8 Offset: 0x22B3CB8 VA: 0x22B3CB8
	private bool ShowVeteranBubble() { }

	// RVA: 0x22B3D88 Offset: 0x22B3D88 VA: 0x22B3D88
	private bool IsVeteranBubbleCanShow() { }

	// RVA: 0x22B3E6C Offset: 0x22B3E6C VA: 0x22B3E6C
	private void ResetVeteranBubble() { }

	// RVA: 0x22B3F3C Offset: 0x22B3F3C VA: 0x22B3F3C
	private bool ShowNewPlayerSigninIntroIfNeed() { }

	// RVA: 0x22B400C Offset: 0x22B400C VA: 0x22B400C
	private bool IsNewPlayerBubbleCanShow() { }

	// RVA: 0x22B40F0 Offset: 0x22B40F0 VA: 0x22B40F0
	private void ResetNewPlayerBubble() { }

	// RVA: 0x22B41C0 Offset: 0x22B41C0 VA: 0x22B41C0
	private void OnClickStandardAds(UiStandardAdsSecoundTypeClickContext ctx) { }

	// RVA: 0x22B43D4 Offset: 0x22B43D4 VA: 0x22B43D4
	private void OnGetLoginAccountInfo() { }

	// RVA: 0x22B4438 Offset: 0x22B4438 VA: 0x22B4438
	public bool HasGuideInLobby() { }

	// RVA: 0x22B44EC Offset: 0x22B44EC VA: 0x22B44EC
	private void CreateLobbyGuide() { }

	// RVA: 0x22B6038 Offset: 0x22B6038 VA: 0x22B6038
	private void OnCloseCommonGuide() { }

	// RVA: 0x22B612C Offset: 0x22B612C VA: 0x22B612C
	private void OnShowLobbyStartGameGuide(UiShowStartgameGuideContext ctx) { }

	// RVA: 0x22B648C Offset: 0x22B648C VA: 0x22B648C
	private void OnShowPresetV3Guide() { }

	// RVA: 0x22B6800 Offset: 0x22B6800 VA: 0x22B6800
	private void OnShowLobbyModeEntranceGuide(UiShowModeentranceGuideContext ctx) { }

	// RVA: 0x22B6AE4 Offset: 0x22B6AE4 VA: 0x22B6AE4
	private void ShowPresetStartGameGuide() { }

	// RVA: 0x22B6DFC Offset: 0x22B6DFC VA: 0x22B6DFC
	private void OnShowLobbyRankUnlockGuide(int guideIdValue, bool useBackendFlag) { }

	// RVA: 0x22B71B4 Offset: 0x22B71B4 VA: 0x22B71B4
	private void ShowLobbyRankUnlockGuide(NewbieGuideId guideId, bool useBackendFlag) { }

	// RVA: 0x22B7574 Offset: 0x22B7574 VA: 0x22B7574
	public void OnShowCSGameGuide() { }

	// RVA: 0x22B7948 Offset: 0x22B7948 VA: 0x22B7948
	private void OnClickCSGameGuide() { }

	// RVA: 0x22B7A78 Offset: 0x22B7A78 VA: 0x22B7A78
	private void OnGroupEnter(bool flag) { }

	[IDTag(1)]
	// RVA: 0x22B7C48 Offset: 0x22B7C48 VA: 0x22B7C48
	private void OnStartMatchmakingHideNoticeChangeTeam(RestartMatchmakingContext param) { }

	[IDTag(0)]
	// RVA: 0x22B7CB0 Offset: 0x22B7CB0 VA: 0x22B7CB0
	private void OnStartMatchmakingHideNoticeChangeTeam(StartMatchmakingContext param) { }

	// RVA: 0x22B7D18 Offset: 0x22B7D18 VA: 0x22B7D18
	private void OnGroupDismissHideNoticeChangeTeam(GroupDismissNtfContext ctx) { }

	// RVA: 0x22B7D80 Offset: 0x22B7D80 VA: 0x22B7D80
	private void OnGroupLeaveHideNoticeChangeTeam(GroupLeaveNtfContext ctx) { }

	// RVA: 0x22B7E68 Offset: 0x22B7E68 VA: 0x22B7E68
	private void OnEndMatchmakingRefreshNoticeChangeTeam(EndMatchmakingContext ctx) { }

	// RVA: 0x22B7ED0 Offset: 0x22B7ED0 VA: 0x22B7ED0
	private void OnCloseTakePhoto() { }

	// RVA: 0x22B811C Offset: 0x22B811C VA: 0x22B811C
	private void RefreshLobbySparkPetVisibilityAfterTakePhoto() { }

	// RVA: 0x22B8328 Offset: 0x22B8328 VA: 0x22B8328
	private void OnGroupQuit() { }

	// RVA: 0x228992C Offset: 0x228992C VA: 0x228992C
	private void PlayLobbyV2AnimationByType(string type) { }

	// RVA: 0x228ECC4 Offset: 0x228ECC4 VA: 0x228ECC4
	private void RecoverLobbyV2Animation() { }

	// RVA: 0x22B83E8 Offset: 0x22B83E8 VA: 0x22B83E8
	private AnimationState GetAnimStateByType(string type) { }

	// RVA: 0x22B7B90 Offset: 0x22B7B90 VA: 0x22B7B90
	private void PlayGroupTween() { }

	// RVA: 0x2287EB4 Offset: 0x2287EB4 VA: 0x2287EB4
	private void InitTweenMask() { }

	// RVA: 0x228894C Offset: 0x228894C VA: 0x228894C
	private void InitLobbyVFX() { }

	// RVA: 0x22B8838 Offset: 0x22B8838 VA: 0x22B8838
	private void FindLobbyVFXChild() { }

	// RVA: 0x22B872C Offset: 0x22B872C VA: 0x22B872C
	private bool NeedShowLobbyFaultVFX() { }

	// RVA: 0x22B8A18 Offset: 0x22B8A18 VA: 0x22B8A18
	private static bool IsFaultVFXAvailable() { }

	// RVA: 0x22B8AB0 Offset: 0x22B8AB0 VA: 0x22B8AB0
	private static bool IsFaultVFXNeeded(Type preNavigationType) { }

	// RVA: 0x22B8EA4 Offset: 0x22B8EA4 VA: 0x22B8EA4
	private bool RefreshLobbyFaultVFX() { }

	[IteratorStateMachine]
	// RVA: 0x22B90D0 Offset: 0x22B90D0 VA: 0x22B90D0
	private IEnumerator WaitFrameForAnimation() { }

	// RVA: 0x22B9184 Offset: 0x22B9184 VA: 0x22B9184
	private static bool PlayTransferTweenAlphaIfCleanAssets() { }

	// RVA: 0x228E9B4 Offset: 0x228E9B4 VA: 0x228E9B4
	private void RefreshReturnVFX() { }

	// RVA: 0x22B928C Offset: 0x22B928C VA: 0x22B928C
	private void StartNewbieGuide(int guideType) { }

	// RVA: 0x22B9540 Offset: 0x22B9540 VA: 0x22B9540
	private void StopNewbieGuide(int value) { }

	// RVA: 0x22BB870 Offset: 0x22BB870 VA: 0x22BB870
	private void NewbiePathGuideProgressUpdate() { }

	// RVA: 0x22BB654 Offset: 0x22BB654 VA: 0x22BB654
	private void OnStopLobbyGuide() { }

	// RVA: 0x22BB9D0 Offset: 0x22BB9D0 VA: 0x22BB9D0
	public static void PrepareStartGuide() { }

	// RVA: 0x22BBAD4 Offset: 0x22BBAD4 VA: 0x22BBAD4
	public void PrepareStopGuide(object[] data) { }

	// RVA: 0x22B95A8 Offset: 0x22B95A8 VA: 0x22B95A8
	private void NewbieRankGameGuide() { }

	// RVA: 0x22B9D38 Offset: 0x22B9D38 VA: 0x22B9D38
	private void NewbieMiguelGuide(int avatarId) { }

	// RVA: 0x22B9A20 Offset: 0x22B9A20 VA: 0x22B9A20
	private void NewbieNonPVEGuide() { }

	// RVA: 0x22B9F78 Offset: 0x22B9F78 VA: 0x22B9F78
	private void NewbieGachaGuide() { }

	// RVA: 0x22BA370 Offset: 0x22BA370 VA: 0x22BA370
	private void NewbieLoadoutGuide() { }

	// RVA: 0x22BA7E0 Offset: 0x22BA7E0 VA: 0x22BA7E0
	private void NewbieNonMatchAndNonRankGuide() { }

	// RVA: 0x22BAE04 Offset: 0x22BAE04 VA: 0x22BAE04
	private void NewbieSetMapModeGameGuide(ENewbieGuideType guideType) { }

	// RVA: 0x22BAC78 Offset: 0x22BAC78 VA: 0x22BAC78
	private void BindAccountGuide() { }

	// RVA: 0x22BBCE8 Offset: 0x22BBCE8 VA: 0x22BBCE8
	public Vector3 GetLivTvPosForSplash() { }

	// RVA: 0x22BBD64 Offset: 0x22BBD64 VA: 0x22BBD64
	private void OnRefreshShoppingMallEntrance() { }

	// RVA: 0x2291248 Offset: 0x2291248 VA: 0x2291248
	private void RefreshNoticeRecruitState() { }

	// RVA: 0x2291548 Offset: 0x2291548 VA: 0x2291548
	private void RefreshNoticeChangeTeamState() { }

	// RVA: 0x2290208 Offset: 0x2290208 VA: 0x2290208
	private void HideNoticeChangeTeam() { }

	// RVA: 0x229C970 Offset: 0x229C970 VA: 0x229C970
	private void SetNoticeChangeTeamVisible(bool visible, bool showCD = false) { }

	// RVA: 0x22B02B4 Offset: 0x22B02B4 VA: 0x22B02B4
	private void RefreshNoticeChangeTeamCDLabel() { }

	// RVA: 0x22BBDC8 Offset: 0x22BBDC8 VA: 0x22BBDC8
	private void FinishNoticeChangeTeamQuickJoinCD(bool resetQuickJoin, bool showNormalImmediately) { }

	// RVA: 0x229C6BC Offset: 0x229C6BC VA: 0x229C6BC
	private bool CanShowNoticeChangeTeam(bool checkQuickJoinClick = true) { }

	// RVA: 0x229189C Offset: 0x229189C VA: 0x229189C
	private void RefreshRelayMartEntranceAnim() { }

	// RVA: 0x22894F0 Offset: 0x22894F0 VA: 0x22894F0
	private void InitSpecialBtnView() { }

	// RVA: 0x22BBEB8 Offset: 0x22BBEB8 VA: 0x22BBEB8
	private void OpenSpecialBtnCtrl() { }

	// RVA: 0x228F02C Offset: 0x228F02C VA: 0x228F02C
	public void RefreshBarragePanel() { }

	// RVA: 0x22BC038 Offset: 0x22BC038 VA: 0x22BC038
	public void StartBarrage(bool IsClanWarOpen) { }

	// RVA: 0x22902D0 Offset: 0x22902D0 VA: 0x22902D0
	public void CancelBarrage() { }

	// RVA: 0x22BC284 Offset: 0x22BC284 VA: 0x22BC284
	public IBigEventTemplateLobbyIconBanner GetBigEventTemplateLobbyIconBanner() { }

	// RVA: 0x22BC2DC Offset: 0x22BC2DC VA: 0x22BC2DC
	public UIBigEventLobbyEntranceBaseController GetBigEventLobbyIconBanner(int eventId) { }

	// RVA: 0x228DCD4 Offset: 0x228DCD4 VA: 0x228DCD4
	private void AddTaskInLobbyNavigationShowed(UINavigationData navigationData) { }

	// RVA: 0x228F1DC Offset: 0x228F1DC VA: 0x228F1DC
	private void RefreshNewbieRecruitByGroupInfo(bool forceRefreshInGroup = false) { }

	// RVA: 0x22BC404 Offset: 0x22BC404 VA: 0x22BC404
	private void StartNewbieRecruitTick() { }

	// RVA: 0x22903A0 Offset: 0x22903A0 VA: 0x22903A0
	private void StopNewbieRecruitTick() { }

	// RVA: 0x22BC8C8 Offset: 0x22BC8C8 VA: 0x22BC8C8
	private void OnNewbieRecruitTick() { }

	// RVA: 0x22BC590 Offset: 0x22BC590 VA: 0x22BC590
	private bool CanProcessNewbieRecruit() { }

	// RVA: 0x22BC760 Offset: 0x22BC760 VA: 0x22BC760
	private bool HasOnlineFriendsForNewbieRecruit() { }

	// RVA: 0x22BC96C Offset: 0x22BC96C VA: 0x22BC96C
	private void LogNewbieTeamFloatingWindow(GroupNewbieRecruitTeamNtf ntf) { }

	// RVA: 0x229AF24 Offset: 0x229AF24 VA: 0x229AF24
	private void ShowNewbieRecruitPanel(GroupNewbieRecruitTeamNtf ntf) { }

	// RVA: 0x22BCA8C Offset: 0x22BCA8C VA: 0x22BCA8C
	private void StartNewbieRecruitDisappearTimer() { }

	// RVA: 0x229049C Offset: 0x229049C VA: 0x229049C
	private void HideNewbieRecruitPanel() { }

	// RVA: 0x22BC3A0 Offset: 0x22BC3A0 VA: 0x22BC3A0
	private void ResetNewbieRecruitState() { }

	// RVA: 0x22BCC1C Offset: 0x22BCC1C VA: 0x22BCC1C
	private void ShowTeamUpRecommend() { }

	// RVA: 0x22BCEBC Offset: 0x22BCEBC VA: 0x22BCEBC
	public void ShowTakePhoto() { }

	// RVA: 0x22BD3C4 Offset: 0x22BD3C4 VA: 0x22BD3C4
	public void ShowHidePetInTakePhoto(bool show) { }

	// RVA: 0x22BD500 Offset: 0x22BD500 VA: 0x22BD500 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x22A30CC Offset: 0x22A30CC VA: 0x22A30CC
	public bool IsTakePhotoState() { }

	// RVA: 0x22BD5E0 Offset: 0x22BD5E0 VA: 0x22BD5E0
	public UITakePhotoController GetTakePhotoController() { }

	// RVA: 0x22BD638 Offset: 0x22BD638 VA: 0x22BD638
	public Transform GetStartGameMainTransform() { }

	// RVA: 0x228A500 Offset: 0x228A500 VA: 0x228A500
	private void StartRefreshAdminAbuseEntryNextFrame() { }

	[IteratorStateMachine]
	// RVA: 0x22BDAB8 Offset: 0x22BDAB8 VA: 0x22BDAB8
	private IEnumerator RefreshAdminAbuseEntryNextFrame() { }

	// RVA: 0x22BD780 Offset: 0x22BD780 VA: 0x22BD780
	private void TryCreateOrRefreshAdminAbuseEntry() { }

	// RVA: 0x22BD69C Offset: 0x22BD69C VA: 0x22BD69C
	private void CloseAdminAbuseEntry() { }

	// RVA: 0x22BDB64 Offset: 0x22BDB64 VA: 0x22BDB64 Slot: 61
	public override void OnCloseAllPopupWindows() { }

	// RVA: 0x22BDD08 Offset: 0x22BDD08 VA: 0x22BDD08
	public void .ctor() { }

	// RVA: 0x22BE64C Offset: 0x22BE64C VA: 0x22BE64C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x22BEB94 Offset: 0x22BEB94 VA: 0x22BEB94
	private void <OnDataChanged>b__237_0() { }

	[CompilerGenerated]
	// RVA: 0x22BEC38 Offset: 0x22BEC38 VA: 0x22BEC38
	private void <DelayRefreshActivityEntrance>b__409_0() { }

	[CompilerGenerated]
	// RVA: 0x22BEC58 Offset: 0x22BEC58 VA: 0x22BEC58
	private void <OnBeginToGotoYard>b__429_0() { }

	[CompilerGenerated]
	// RVA: 0x22BED48 Offset: 0x22BED48 VA: 0x22BED48
	private void <NewbieRankGameGuide>b__555_0() { }

	[CompilerGenerated]
	// RVA: 0x22BEF18 Offset: 0x22BEF18 VA: 0x22BEF18
	private void <NewbieRankGameGuide>b__555_1() { }

	[CompilerGenerated]
	// RVA: 0x22BF0D0 Offset: 0x22BF0D0 VA: 0x22BF0D0
	private void <NewbieNonMatchAndNonRankGuide>b__560_0() { }

	[CompilerGenerated]
	// RVA: 0x22BF2A0 Offset: 0x22BF2A0 VA: 0x22BF2A0
	private void <NewbieNonMatchAndNonRankGuide>b__560_1() { }

	[CompilerGenerated]
	// RVA: 0x22BF458 Offset: 0x22BF458 VA: 0x22BF458
	private void <RefreshNoticeRecruitState>b__565_0() { }

	[CompilerGenerated]
	// RVA: 0x22BF520 Offset: 0x22BF520 VA: 0x22BF520
	private void <RefreshNoticeChangeTeamState>b__566_0() { }

	[CompilerGenerated]
	// RVA: 0x22BF57C Offset: 0x22BF57C VA: 0x22BF57C
	private void <StartNewbieRecruitDisappearTimer>b__589_0() { }

	[CompilerGenerated]
	// RVA: 0x22BF584 Offset: 0x22BF584 VA: 0x22BF584
	private void <ShowTeamUpRecommend>b__592_0() { }

	// RVA: 0x22BF790 Offset: 0x22BF790 VA: 0x22BF790
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22BF798 Offset: 0x22BF798 VA: 0x22BF798
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x22BF7A0 Offset: 0x22BF7A0 VA: 0x22BF7A0
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x22BF7A8 Offset: 0x22BF7A8 VA: 0x22BF7A8
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x22BF7B0 Offset: 0x22BF7B0 VA: 0x22BF7B0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x22BF7B8 Offset: 0x22BF7B8 VA: 0x22BF7B8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x22BF7C0 Offset: 0x22BF7C0 VA: 0x22BF7C0
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x22BF7C8 Offset: 0x22BF7C8 VA: 0x22BF7C8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x22BF7D0 Offset: 0x22BF7D0 VA: 0x22BF7D0
	public List<string> <>iFixBaseProxy_GetNeedShowUI3dObjectNames() { }

	// RVA: 0x22BF7D8 Offset: 0x22BF7D8 VA: 0x22BF7D8
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x22BF7E0 Offset: 0x22BF7E0 VA: 0x22BF7E0
	public void <>iFixBaseProxy_OnCloseAllPopupWindows() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EIAPBundleSubType // TypeDefIndex: 17487
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2Controller.EIAPBundleSubType None = 0;
	public const UILobbyV2Controller.EIAPBundleSubType NormalIAPBundle = 1;
	public const UILobbyV2Controller.EIAPBundleSubType IAPWeekBundle = 2;
	public const UILobbyV2Controller.EIAPBundleSubType HDIAPBundle = 3;
	public const UILobbyV2Controller.EIAPBundleSubType IAPBundleChoose1From3 = 4;
	public const UILobbyV2Controller.EIAPBundleSubType IAPBundleWeb = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RevenueEntranceSlot // TypeDefIndex: 17488
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2Controller.RevenueEntranceSlot HideoutIAPBundle = 0;
	public const UILobbyV2Controller.RevenueEntranceSlot Payment = 1;
	public const UILobbyV2Controller.RevenueEntranceSlot LobbyRight = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
private enum RevenueEntranceProtocol // TypeDefIndex: 17489
{

	// Fields
	public uint value__; // 0x0
	public const UILobbyV2Controller.RevenueEntranceProtocol HideoutDesc = 1;
	public const UILobbyV2Controller.RevenueEntranceProtocol IAPBundle = 2;
	public const UILobbyV2Controller.RevenueEntranceProtocol ActivityInfo = 4;
	public const UILobbyV2Controller.RevenueEntranceProtocol PaymentBundle = 8;
	public const UILobbyV2Controller.RevenueEntranceProtocol LessIsMore = 16;
	public const UILobbyV2Controller.RevenueEntranceProtocol LuckyWheelDesc = 32;
	public const UILobbyV2Controller.RevenueEntranceProtocol RelayMartInfo = 64;
	public const UILobbyV2Controller.RevenueEntranceProtocol FlashStore = 128;
	public const UILobbyV2Controller.RevenueEntranceProtocol BigEventTemplate = 256;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class RevenueEntranceRound // TypeDefIndex: 17490
{

	// Fields
	public readonly uint RequiredMask; // 0x10
	public uint CompletedMask; // 0x14
	public bool Committed; // 0x18

	// Methods

	// RVA: 0x22D08D4 Offset: 0x22D08D4 VA: 0x22D08D4
	public void .ctor(uint requiredMask) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELeftEntranceType // TypeDefIndex: 17491
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2Controller.ELeftEntranceType None = 0;
	public const UILobbyV2Controller.ELeftEntranceType NewPlayerSignin = 1;
	public const UILobbyV2Controller.ELeftEntranceType PreVeteran = 2;
	public const UILobbyV2Controller.ELeftEntranceType VeteranSignin = 3;
	public const UILobbyV2Controller.ELeftEntranceType BigEventContainerFlashStore = 4;
	public const UILobbyV2Controller.ELeftEntranceType BigEventContainerTemplate = 5;
	public const UILobbyV2Controller.ELeftEntranceType LocalActivity = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17492
{

	// Fields
	public static readonly UILobbyV2Controller.<>c <>9; // 0x0
	public static Converter<GroupMemberInfo, FriendInfo> <>9__250_0; // 0x8
	public static EventDelegate.Callback <>9__511_0; // 0x10
	public static EventDelegate.Callback <>9__511_1; // 0x18
	public static Predicate<MapModeData> <>9__561_0; // 0x20
	public static Predicate<MapModeData> <>9__561_1; // 0x28
	public static Predicate<MapModeData> <>9__561_2; // 0x30
	public static Predicate<MapModeData> <>9__561_3; // 0x38

	// Methods

	// RVA: 0x22D0900 Offset: 0x22D0900 VA: 0x22D0900
	private static void .cctor() { }

	// RVA: 0x22D0964 Offset: 0x22D0964 VA: 0x22D0964
	public void .ctor() { }

	// RVA: 0x22D096C Offset: 0x22D096C VA: 0x22D096C
	internal FriendInfo <OnFastSendGiftBtnClick>b__250_0(GroupMemberInfo teammate) { }

	// RVA: 0x22D0978 Offset: 0x22D0978 VA: 0x22D0978
	internal void <CreateLobbyGuide>b__511_0() { }

	// RVA: 0x22D0A7C Offset: 0x22D0A7C VA: 0x22D0A7C
	internal void <CreateLobbyGuide>b__511_1() { }

	// RVA: 0x22D0B80 Offset: 0x22D0B80 VA: 0x22D0B80
	internal bool <NewbieSetMapModeGameGuide>b__561_0(MapModeData temp) { }

	// RVA: 0x22D0BB4 Offset: 0x22D0BB4 VA: 0x22D0BB4
	internal bool <NewbieSetMapModeGameGuide>b__561_1(MapModeData temp) { }

	// RVA: 0x22D0BE8 Offset: 0x22D0BE8 VA: 0x22D0BE8
	internal bool <NewbieSetMapModeGameGuide>b__561_2(MapModeData temp) { }

	// RVA: 0x22D0C08 Offset: 0x22D0C08 VA: 0x22D0C08
	internal bool <NewbieSetMapModeGameGuide>b__561_3(MapModeData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass225_0 // TypeDefIndex: 17493
{

	// Fields
	public UILobbyV2Controller <>4__this; // 0x10
	public float currentTime; // 0x18

	// Methods

	// RVA: 0x22D0C28 Offset: 0x22D0C28 VA: 0x22D0C28
	public void .ctor() { }

	// RVA: 0x22D0C30 Offset: 0x22D0C30 VA: 0x22D0C30
	internal void <OnNavigationShowed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCreateStartGame>d__209 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17494
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D0CF8 Offset: 0x22D0CF8 VA: 0x22D0CF8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D0D24 Offset: 0x22D0D24 VA: 0x22D0D24 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D0D28 Offset: 0x22D0D28 VA: 0x22D0D28 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D0E78 Offset: 0x22D0E78 VA: 0x22D0E78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D0E80 Offset: 0x22D0E80 VA: 0x22D0E80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D0EC0 Offset: 0x22D0EC0 VA: 0x22D0EC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshActivityEntrance>d__409 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17495
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D0EC8 Offset: 0x22D0EC8 VA: 0x22D0EC8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D0EF4 Offset: 0x22D0EF4 VA: 0x22D0EF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D0EF8 Offset: 0x22D0EF8 VA: 0x22D0EF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D12A8 Offset: 0x22D12A8 VA: 0x22D12A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D12B0 Offset: 0x22D12B0 VA: 0x22D12B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D12F0 Offset: 0x22D12F0 VA: 0x22D12F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDelayNoEnsure>d__220 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17496
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool requestMapOpeningInfo; // 0x20
	public UILobbyV2Controller <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D12F8 Offset: 0x22D12F8 VA: 0x22D12F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D1324 Offset: 0x22D1324 VA: 0x22D1324 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D1328 Offset: 0x22D1328 VA: 0x22D1328 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D18F0 Offset: 0x22D18F0 VA: 0x22D18F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D18F8 Offset: 0x22D18F8 VA: 0x22D18F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D1938 Offset: 0x22D1938 VA: 0x22D1938 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshAdminAbuseEntryNextFrame>d__600 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17497
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D1940 Offset: 0x22D1940 VA: 0x22D1940
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D196C Offset: 0x22D196C VA: 0x22D196C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D1970 Offset: 0x22D1970 VA: 0x22D1970 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D1AA4 Offset: 0x22D1AA4 VA: 0x22D1AA4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D1AAC Offset: 0x22D1AAC VA: 0x22D1AAC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D1AEC Offset: 0x22D1AEC VA: 0x22D1AEC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshLobbyTips>d__228 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17498
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D1AF4 Offset: 0x22D1AF4 VA: 0x22D1AF4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D1B20 Offset: 0x22D1B20 VA: 0x22D1B20 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D1B24 Offset: 0x22D1B24 VA: 0x22D1B24 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D1C2C Offset: 0x22D1C2C VA: 0x22D1C2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D1C34 Offset: 0x22D1C34 VA: 0x22D1C34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D1C74 Offset: 0x22D1C74 VA: 0x22D1C74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForBigEventEntranceOpen>d__397 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17499
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint openTime; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D1C7C Offset: 0x22D1C7C VA: 0x22D1C7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D1CA8 Offset: 0x22D1CA8 VA: 0x22D1CA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D1CAC Offset: 0x22D1CAC VA: 0x22D1CAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D1DFC Offset: 0x22D1DFC VA: 0x22D1DFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D1E04 Offset: 0x22D1E04 VA: 0x22D1E04 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D1E44 Offset: 0x22D1E44 VA: 0x22D1E44 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitFrameForAnimation>d__541 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17500
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2Controller <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D1E4C Offset: 0x22D1E4C VA: 0x22D1E4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D1E78 Offset: 0x22D1E78 VA: 0x22D1E78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D1E7C Offset: 0x22D1E7C VA: 0x22D1E7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D2548 Offset: 0x22D2548 VA: 0x22D2548 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D2550 Offset: 0x22D2550 VA: 0x22D2550 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D2590 Offset: 0x22D2590 VA: 0x22D2590 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
