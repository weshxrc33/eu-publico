// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIFrontEndScene : UICOWBaseScene // TypeDefIndex: 27683
{

	// Fields
	public Transform OverMaskPanel; // 0x120
	public Transform UIBGRoot; // 0x128
	public UITexture BgTexture; // 0x130
	public GameObject BgEffect; // 0x138
	public ResourceID BgEffectResId; // 0x140
	public Animator SpecialBgAni; // 0x148
	public bool LastPreviewItemUseSpecialRound; // 0x150
	public UISprite BgDarkMask; // 0x158
	public Transform Bg2DObjects; // 0x160
	public UI3DObjectHelper UI3DRootHelper; // 0x168
	public Camera UI3DCamera; // 0x170
	public Camera BgCamera; // 0x178
	public UIPopupMessageBoxController m_MessageBox; // 0x180
	public UIMatchMakingManager MatchMakingManager; // 0x188
	private GyroCameraController m_LobbyCamGyro; // 0x190
	private List<GyroVFXController> m_LobbyVFXGyroList; // 0x198
	private UICommonPopMenuController m_PopMenuController; // 0x1A0
	private UICommonTipsController m_TipsController; // 0x1A8
	private UIAvatarWindowController m_AvatarWindowController; // 0x1B0
	private UISparkPetAvatarWindowController m_SparkPetAvatarWindowController; // 0x1B8
	private UIGameModeMainController m_GameModeMainController; // 0x1C0
	public bool OpenedGameModeMainFromNav; // 0x1C8
	private UIHighPingTipsBoxController m_HighPingTipsBoxController; // 0x1D0
	private UIMicPermissionDenialTipsBoxController m_MicPermissionTipsBoxController; // 0x1D8
	private UIAchievementTipsBoxController m_AchievementTipsBoxController; // 0x1E0
	private UICommonCountDownBoxController m_CommonCountDownBoxController; // 0x1E8
	private UIGachaUnlimitedChestInfoCDNController m_GachaUnlimitedChestInfoCDNController; // 0x1F0
	private bool m_IsAutoTaskAchievementDone; // 0x1F8
	private bool m_IsOpenHippoCrisisLobby; // 0x1F9
	private bool m_IsInTakePhotoMode; // 0x1FA
	private uint mDelayShowReconnect; // 0x1FC
	private GameObject m_SpecificOverMask; // 0x200
	private ResourceID m_bgUsedResID; // 0x208
	private ResourceID m_LobbyBGSpine1; // 0x20C
	private ResourceID m_LobbyBGSpine2; // 0x210
	private GameObject m_LobbyBG; // 0x218
	private ResourceID m_CurrentSpineBGResID; // 0x220
	private PlayableDirector m_LobbyBGPlayableDirector; // 0x228
	private UIModelInventory m_UIModelInventory; // 0x230
	private EFrontendBGMType m_CurrentBGMType; // 0x238
	private EFrontendBGMType m_LastBGMType; // 0x23C
	private const float CHANGE_NAVIGATION_TIME_WINDOW = 15;
	private List<int> m_HurricaneContinuousPlayBGMLst; // 0x240
	private UIDebugConsoleCommandItem DebugBtnCtrl; // 0x248
	private UINavigationTopbarController m_NavigationTopbarController; // 0x250
	private UIDebugConsoleCommandItem2Popup m_DebugLoadPrefabCtrl; // 0x258
	private uint m_BGAsyncLoadTicket; // 0x260
	private uint m_LoginBackgroundTicket; // 0x264
	private ResourceID m_LoginBackgroundResource; // 0x268
	private GameObject m_LoginBackgroundPrefab; // 0x270
	private UIHudReconnectTipsController m_ReconnectTipsController; // 0x278
	private UILoginController m_LoginController; // 0x280
	private UILobbyV2Controller m_LobbyV2Controller; // 0x288
	private UIPopupWindowController m_OTPWindowCtrl; // 0x290
	private bool m_HasPausedApplication; // 0x298
	private ulong m_startLobbyTime; // 0x2A0
	private GameObject HCItemLight; // 0x2A8
	private GameObject TakePhotoItemLight; // 0x2B0
	private UIHudSceneEditOfflineModeMainController m_HudSceneEditOfflineModeMainController; // 0x2B8
	private static uint _DelayCallId_ProcessOpenedByUrl; // 0x0
	private const float _Delay_ProcessOpenedByUrl = 0.5;
	private const string NAVIGATION_FROM_INFO_APP_LINK = "AppLink";
	private const string GO_TO_CLANWAR_MODE_PARAMS = "V2_Team_4_Match_13_Map_99_Game_1";
	private const string GO_TO_CLANWAR_CSMODE_PARAMS = "V2_Team_4_Match_13_Map_99_Game_15";
	private const uint SparkPetTag = 603;
	private UICSBanPickWindowController m_BanPickWindow; // 0x2C0
	private UIMatchMakingWatingController m_MatchmakingWaiting; // 0x2C8
	private UIMatchMakingWaitingOptimizedController m_MatchmakingWaitingOptimized; // 0x2D0
	private UIRoomMatchMakingWaitingController m_RoomMatchMaking; // 0x2D8
	private UIRoomHangupWaitingController m_RoomHangup; // 0x2E0
	private GameObject m_RoomHangupContainer; // 0x2E8
	private bool m_BRReviewRecordMatchmakingWaitingWasVisible; // 0x2F0
	private bool m_BRReviewRecordRoomMatchMakingWasVisible; // 0x2F1
	private bool m_BRReviewRecordRoomHangupWasVisible; // 0x2F2
	private uint m_AutoMatchGroupingTime; // 0x2F4
	private uint m_AutoMatchMakingTime; // 0x2F8
	public bool m_IsCancelMatchMakingBanned; // 0x2FC
	public bool m_IsClanWarMatchMaking; // 0x2FD
	private UINetworkTexture m_BgNetworkTexture; // 0x300
	private UINewCollectionTypeTipsBoxManager m_NewCollectionTypeTipsBoxManager; // 0x308

	// Properties
	public bool IsAutoTaskAchievementDone { get; set; }
	public bool IsOpenHippoCrisisLobby { get; set; }
	private UINetworkTexture BgNetworkTexture { get; }

	// Methods

	// RVA: 0x4E83EB4 Offset: 0x4E83EB4 VA: 0x4E83EB4
	public bool get_IsAutoTaskAchievementDone() { }

	// RVA: 0x4E83F14 Offset: 0x4E83F14 VA: 0x4E83F14
	public void set_IsAutoTaskAchievementDone(bool value) { }

	// RVA: 0x4E83F74 Offset: 0x4E83F74 VA: 0x4E83F74
	public bool get_IsOpenHippoCrisisLobby() { }

	// RVA: 0x4E83FCC Offset: 0x4E83FCC VA: 0x4E83FCC
	public void set_IsOpenHippoCrisisLobby(bool value) { }

	// RVA: 0x4E84034 Offset: 0x4E84034 VA: 0x4E84034
	public bool Is3DCameraFocusBehindScreen() { }

	// RVA: 0x4E8416C Offset: 0x4E8416C VA: 0x4E8416C
	private static void SetSwapLandscapeOrientationsWhenAutoRotate() { }

	// RVA: 0x4E843B4 Offset: 0x4E843B4 VA: 0x4E843B4
	private static void SetDynamicFontFallbackToNotdefGlyph() { }

	// RVA: 0x4E8451C Offset: 0x4E8451C VA: 0x4E8451C Slot: 23
	public virtual void Show() { }

	// RVA: 0x4E8AE3C Offset: 0x4E8AE3C VA: 0x4E8AE3C
	private void OnOpenLobby() { }

	// RVA: 0x4E8AB48 Offset: 0x4E8AB48 VA: 0x4E8AB48
	private void TriggerLobbyAutoTaskAfterPush() { }

	// RVA: 0x4E8B1D8 Offset: 0x4E8B1D8 VA: 0x4E8B1D8 Slot: 24
	public virtual void SetNavigationTopbarViewData(UINavigationTopbarViewData viewData) { }

	// RVA: 0x4E8B424 Offset: 0x4E8B424 VA: 0x4E8B424
	public UINavigationTopbarController GetNavigationTopbar() { }

	// RVA: 0x4E8B47C Offset: 0x4E8B47C VA: 0x4E8B47C
	public Vector3 GetNavigationTopbarHelpPos() { }

	// RVA: 0x4E8B604 Offset: 0x4E8B604 VA: 0x4E8B604
	private void OpenNewVault() { }

	// RVA: 0x4E8B7A0 Offset: 0x4E8B7A0 VA: 0x4E8B7A0
	public void UpdateLobbyBGMByNewVault(ResourceID res) { }

	// RVA: 0x4E8B860 Offset: 0x4E8B860 VA: 0x4E8B860
	public EFrontendBGMType GetCurrentBGMType() { }

	// RVA: 0x4E8B8B8 Offset: 0x4E8B8B8 VA: 0x4E8B8B8
	public void RefeshTopBtnOwnerInfo() { }

	// RVA: 0x4E89EF8 Offset: 0x4E89EF8 VA: 0x4E89EF8
	public void UpdateLobbyBGMResource(string region) { }

	// RVA: 0x4E8A7BC Offset: 0x4E8A7BC VA: 0x4E8A7BC
	private void RequestEmote() { }

	// RVA: 0x4E8B990 Offset: 0x4E8B990 VA: 0x4E8B990
	private void OnApplicationPauseEvent(bool flag) { }

	// RVA: 0x4E8BC34 Offset: 0x4E8BC34 VA: 0x4E8BC34
	public static void ProcessOpenedByUrl() { }

	// RVA: 0x4E8C014 Offset: 0x4E8C014 VA: 0x4E8C014
	private void CheckRoomID() { }

	// RVA: 0x4E8C498 Offset: 0x4E8C498 VA: 0x4E8C498
	private void OnDeepLink(DeepLinkContext ctx) { }

	// RVA: 0x4E8D8BC Offset: 0x4E8D8BC VA: 0x4E8D8BC
	private void OnDeepLink_GroupInvite(string group_id, string region, string secret_code) { }

	// RVA: 0x4E8DD40 Offset: 0x4E8DD40 VA: 0x4E8DD40
	private void OnDeepLink_Lobby() { }

	// RVA: 0x4E8DFFC Offset: 0x4E8DFFC VA: 0x4E8DFFC
	private void OnDeepLink_Reunion(string uid) { }

	// RVA: 0x4E8E3A4 Offset: 0x4E8E3A4 VA: 0x4E8E3A4
	private void OnDeepLink_LocateClan(string clanId) { }

	// RVA: 0x4E90050 Offset: 0x4E90050 VA: 0x4E90050
	private void OnDeepLink_QRCodeAddFriend(string id) { }

	// RVA: 0x4E90304 Offset: 0x4E90304 VA: 0x4E90304
	private void OnDeepLink_QRCodeAddClan(string id) { }

	// RVA: 0x4E90570 Offset: 0x4E90570 VA: 0x4E90570
	private void OnDeepLink_QRCodeGroupInvite(string group_id, string region, string qr_secret_code) { }

	// RVA: 0x4E90DA0 Offset: 0x4E90DA0 VA: 0x4E90DA0
	private void OnDeepLink_QRCodeRoomPreset(string shareCode) { }

	// RVA: 0x4E90898 Offset: 0x4E90898 VA: 0x4E90898
	private void OnDeepLink_QRCodeRoomInvite(string room_id, string qr_secret_code) { }

	// RVA: 0x4E8FD78 Offset: 0x4E8FD78 VA: 0x4E8FD78
	private void OnDeepLink_ClanMainPage() { }

	// RVA: 0x4E8FEA4 Offset: 0x4E8FEA4 VA: 0x4E8FEA4
	private void OnDeepLink_SquadTreasureMainPage() { }

	// RVA: 0x4E9195C Offset: 0x4E9195C VA: 0x4E9195C
	private void OnDeepLink_RelayMart(string discountCode) { }

	// RVA: 0x4E8FFEC Offset: 0x4E8FFEC VA: 0x4E8FFEC
	private void OnDeepLink_SquadTreasureTeamInfo(string groupId) { }

	// RVA: 0x4E90FB0 Offset: 0x4E90FB0 VA: 0x4E90FB0
	private void OnDeepLink_QRCodeSquadTreasureTeamInfo(string groupId) { }

	// RVA: 0x4E91C38 Offset: 0x4E91C38 VA: 0x4E91C38
	private void HandleSquadTreasureTeamInfoDeepLink(string groupId) { }

	// RVA: 0x4E91014 Offset: 0x4E91014 VA: 0x4E91014
	private void OnDeepLink_FriendInvite(string inviterUid) { }

	// RVA: 0x4E91270 Offset: 0x4E91270 VA: 0x4E91270
	private void OnDeepLink_BigEvent() { }

	// RVA: 0x4E9136C Offset: 0x4E9136C VA: 0x4E9136C
	private void OnDeepLink_SystemCalendar(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4E91AB8 Offset: 0x4E91AB8 VA: 0x4E91AB8
	private bool CanGotoClanByDeepLink(string key) { }

	// RVA: 0x4E8E538 Offset: 0x4E8E538 VA: 0x4E8E538
	private void OnDeepLink_LocateRoom(uint roomType, string roomId) { }

	// RVA: 0x4E8EF70 Offset: 0x4E8EF70 VA: 0x4E8EF70
	private void OnDeepLink_UGCMapDetail(string map_code, string region, string lang, string deferredDeepLink, string accountAttribution, string sourceType, string sourceChannel, string shareType, bool isDeepLink) { }

	// RVA: 0x4E9143C Offset: 0x4E9143C VA: 0x4E9143C
	private void OnDeepLink_HudShare(string share_code, string generation_channel = "") { }

	// RVA: 0x4E8E7B0 Offset: 0x4E8E7B0 VA: 0x4E8E7B0
	public void OnDeepLink_UGCMyWorks() { }

	// RVA: 0x4E8F664 Offset: 0x4E8F664 VA: 0x4E8F664
	private void OnDeepLink_WebView(string url, string style) { }

	// RVA: 0x4E8D430 Offset: 0x4E8D430 VA: 0x4E8D430
	private void OnDeepLink_Gacha() { }

	// RVA: 0x4E8F7C0 Offset: 0x4E8F7C0 VA: 0x4E8F7C0
	private void OnDeeplink_ViewTournamentPage(string url) { }

	// RVA: 0x4E8F8B8 Offset: 0x4E8F8B8 VA: 0x4E8F8B8
	private void OnDeepLink_TournamentSpectate(ulong esportsId) { }

	// RVA: 0x4E8F9F0 Offset: 0x4E8F9F0 VA: 0x4E8F9F0
	private void OnDeepLink_TournamentOfflinePush(ulong esportsId) { }

	// RVA: 0x4E8FBB4 Offset: 0x4E8FBB4 VA: 0x4E8FBB4
	private void OnDeepLink_TournamentOfflineCheckIn(ulong esportsId) { }

	// RVA: 0x4E8D508 Offset: 0x4E8D508 VA: 0x4E8D508
	private void OnDeepLink_ClanWarRecruit() { }

	// RVA: 0x4E8D5E0 Offset: 0x4E8D5E0 VA: 0x4E8D5E0
	private void OnDeepLink_ClanWarNotify() { }

	// RVA: 0x4E8D358 Offset: 0x4E8D358 VA: 0x4E8D358
	private void OnDeepLink_ElitePass() { }

	// RVA: 0x4E8D280 Offset: 0x4E8D280 VA: 0x4E8D280
	private void OnDeepLink_CharactersNew() { }

	// RVA: 0x4E8DF24 Offset: 0x4E8DF24 VA: 0x4E8DF24
	private void OnDeepLink_RebateCard() { }

	// RVA: 0x4E8DBF4 Offset: 0x4E8DBF4 VA: 0x4E8DBF4
	private void OnDeepLink_IAPBundle() { }

	// RVA: 0x4E8DCA0 Offset: 0x4E8DCA0 VA: 0x4E8DCA0
	private void OnDeepLink_Mail() { }

	// RVA: 0x4E8DE18 Offset: 0x4E8DE18 VA: 0x4E8DE18
	private void OnDeeplink_Navigate(uint pos, string param) { }

	// RVA: 0x4E91F3C Offset: 0x4E91F3C VA: 0x4E91F3C
	private void ShowMessageBox(UiFrontendsceneMessageBoxContext ctx) { }

	// RVA: 0x4E92088 Offset: 0x4E92088 VA: 0x4E92088
	private void ShowIAPMessageBox(UiIapMessageBoxContext ctx) { }

	// RVA: 0x4E92298 Offset: 0x4E92298 VA: 0x4E92298
	private void OnShowSpeDownloadPopup(UiShowSpedownloadPopupwindowContext ctx) { }

	// RVA: 0x4E928CC Offset: 0x4E928CC VA: 0x4E928CC
	private void OnShowFriendObservationPopup(UiFriendObservationComfirmContext ctx) { }

	// RVA: 0x4E92C70 Offset: 0x4E92C70 VA: 0x4E92C70
	private void LogOptionalDownloadSizeDebug(string stage, uint tag, TagDownloadInfo info, float size, ResDownloadType resType) { }

	// RVA: 0x4E94064 Offset: 0x4E94064 VA: 0x4E94064
	private void OnShowTagDownloadPopup(UiShowTagDownloadPopupwindowContext ctx) { }

	// RVA: 0x4E94750 Offset: 0x4E94750 VA: 0x4E94750
	private void OnCancelDownload() { }

	// RVA: 0x4E94804 Offset: 0x4E94804 VA: 0x4E94804
	private void OnShowNewDownloadPopup(UiShowNewdownloadPopupwindowContext ctx) { }

	// RVA: 0x4E94DD8 Offset: 0x4E94DD8 VA: 0x4E94DD8
	private void OnShowDownloadNavigation(uint id) { }

	// RVA: 0x4E94F2C Offset: 0x4E94F2C VA: 0x4E94F2C
	private void OnShowDownloadPopup(UiShowDownloadPopupwindowContext ctx) { }

	// RVA: 0x4E958EC Offset: 0x4E958EC VA: 0x4E958EC
	private void OnShowDownloadPopupWithLog(UiShowDownloadPopupwindowWithlogContext ctx) { }

	// RVA: 0x4E95A88 Offset: 0x4E95A88 VA: 0x4E95A88
	private void LogDownloadPopupClick(UIFrontEndScene.DownloadPopupLogContext logContext, string clickString) { }

	// RVA: 0x4E95044 Offset: 0x4E95044 VA: 0x4E95044
	private void OnShowDownloadPopupInternal(UiShowDownloadPopupwindowContext ctx, UGCSimpleDownloadTask ugcDownloadTask, bool auto, UIFrontEndScene.DownloadPopupLogContext logContext) { }

	// RVA: 0x4E95C5C Offset: 0x4E95C5C VA: 0x4E95C5C
	private void SocialAreaDownloadAction(UiShowDownloadPopupwindowContext ctx, ResDownloadType resType, List<ResourceID> target_id, UGCSimpleDownloadTask ugcDownloadTask, bool downloadAllResOfGameMode, UIFrontEndScene.DownloadPopupLogContext logContext) { }

	// RVA: 0x4E9654C Offset: 0x4E9654C VA: 0x4E9654C
	private void OnShowDownloadPopupOnLogin() { }

	// RVA: 0x4E8A2F8 Offset: 0x4E8A2F8 VA: 0x4E8A2F8
	private UITexture FindBGTexture() { }

	// RVA: 0x4E8A3BC Offset: 0x4E8A3BC VA: 0x4E8A3BC
	private UISprite FindBGDarkMask() { }

	// RVA: 0x4E8A480 Offset: 0x4E8A480 VA: 0x4E8A480
	private Transform FindBG2DObjects() { }

	// RVA: 0x4E8A544 Offset: 0x4E8A544 VA: 0x4E8A544
	private Camera FindBGCamera() { }

	// RVA: 0x4E8A234 Offset: 0x4E8A234 VA: 0x4E8A234
	private Transform FindBGUIRoot() { }

	// RVA: 0x4E9667C Offset: 0x4E9667C VA: 0x4E9667C
	public GameObject FindUI3DRoot() { }

	// RVA: 0x4E96748 Offset: 0x4E96748 VA: 0x4E96748 Slot: 10
	protected override Transform FindUIRoot() { }

	// RVA: 0x4E96808 Offset: 0x4E96808 VA: 0x4E96808
	public UIRoot FindUIRootV2() { }

	// RVA: 0x4E8A608 Offset: 0x4E8A608 VA: 0x4E8A608
	private UI3DObjectHelper FindUI3DRootHelper() { }

	// RVA: 0x4E8A6F8 Offset: 0x4E8A6F8 VA: 0x4E8A6F8
	public Camera FindUI3DCamera() { }

	// RVA: 0x4E96904 Offset: 0x4E96904 VA: 0x4E96904
	public Camera FindUICamera() { }

	// RVA: 0x4E969C8 Offset: 0x4E969C8 VA: 0x4E969C8 Slot: 4
	public override void Destory() { }

	// RVA: 0x4E96AC4 Offset: 0x4E96AC4 VA: 0x4E96AC4 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4E9C09C Offset: 0x4E9C09C VA: 0x4E9C09C
	private void OnDestroy_MSDK() { }

	// RVA: 0x4E9BE78 Offset: 0x4E9BE78 VA: 0x4E9BE78
	private void CancelAllUIPetAvatarAsyncLoad() { }

	// RVA: 0x4E9C1C0 Offset: 0x4E9C1C0 VA: 0x4E9C1C0
	private void OnCloseLogin() { }

	// RVA: 0x4E8ACF4 Offset: 0x4E8ACF4 VA: 0x4E8ACF4
	private void CheckReconnectInfo() { }

	// RVA: 0x4E9C2A4 Offset: 0x4E9C2A4 VA: 0x4E9C2A4
	private void ClearReconnectInfo() { }

	// RVA: 0x4E9C398 Offset: 0x4E9C398 VA: 0x4E9C398
	private void OnLastBattleTimeOut() { }

	// RVA: 0x4E9C5AC Offset: 0x4E9C5AC VA: 0x4E9C5AC
	private void OnLastBattleNotify() { }

	// RVA: 0x4E9C748 Offset: 0x4E9C748 VA: 0x4E9C748
	private void ReconnectToMatchAfterLogin() { }

	// RVA: 0x4E9CA60 Offset: 0x4E9CA60 VA: 0x4E9CA60
	private void StartReconnectToGame() { }

	// RVA: 0x4E9CB0C Offset: 0x4E9CB0C VA: 0x4E9CB0C
	private void OnOpenCustomRoom(UiOpencustomroomContext ctx) { }

	// RVA: 0x4E9CD70 Offset: 0x4E9CD70 VA: 0x4E9CD70
	private void OnCloseCustomRoom(UiClosecustomroomContext ctx) { }

	// RVA: 0x4E9D310 Offset: 0x4E9D310 VA: 0x4E9D310
	private void OnOpenBanPick() { }

	// RVA: 0x4E9D3C8 Offset: 0x4E9D3C8 VA: 0x4E9D3C8
	private void OnCloseBanPick() { }

	// RVA: 0x4E9D540 Offset: 0x4E9D540 VA: 0x4E9D540
	private void OnReconnectBanPick(UiReconnectBanpickContext ctx) { }

	// RVA: 0x4E9D628 Offset: 0x4E9D628 VA: 0x4E9D628
	public bool HasRoomMatchMakingWaitingView() { }

	// RVA: 0x4E9D6DC Offset: 0x4E9D6DC VA: 0x4E9D6DC
	private void StopMatchMaking() { }

	// RVA: 0x4E9D7AC Offset: 0x4E9D7AC VA: 0x4E9D7AC
	private void ClearEstimateTime() { }

	// RVA: 0x4E9D810 Offset: 0x4E9D810 VA: 0x4E9D810
	public void HideWaitingControllersForBRReviewRecord() { }

	// RVA: 0x4E9DC5C Offset: 0x4E9DC5C VA: 0x4E9DC5C
	public void RestoreWaitingControllersAfterBRReviewRecord() { }

	// RVA: 0x4E9DA3C Offset: 0x4E9DA3C VA: 0x4E9DA3C
	private bool IsRoomHangUpVisible() { }

	// RVA: 0x4E9DF20 Offset: 0x4E9DF20 VA: 0x4E9DF20
	private void ClearBRReviewRecordWaitingControllerVisibleState() { }

	// RVA: 0x4E9DF7C Offset: 0x4E9DF7C VA: 0x4E9DF7C
	public void OnOpenPopMenu(UiOpenpopmenuContext ctx) { }

	// RVA: 0x4E9E27C Offset: 0x4E9E27C VA: 0x4E9E27C
	public void OnOpenClanWarPopMenu(UiOpenclanwarpopmenuContext ctx) { }

	// RVA: 0x4E9E44C Offset: 0x4E9E44C VA: 0x4E9E44C
	public void OnOpenBriefBox(UiOpenBriefBoxContext data) { }

	// RVA: 0x4E9E5D4 Offset: 0x4E9E5D4 VA: 0x4E9E5D4
	public void OnOpenTips(UiOpentipsContext ctx) { }

	// RVA: 0x4E9E830 Offset: 0x4E9E830 VA: 0x4E9E830
	public void OnOpenTweenTips(UiOpentweentipsContext ctx) { }

	// RVA: 0x4E9E910 Offset: 0x4E9E910 VA: 0x4E9E910
	private void OnStopGroupMatchMaking(GroupStopNtfContext ctx) { }

	// RVA: 0x4E9F100 Offset: 0x4E9F100 VA: 0x4E9F100
	private void OnLobbyTCPDisconnected() { }

	[IDTag(0)]
	// RVA: 0x4E9FA80 Offset: 0x4E9FA80 VA: 0x4E9FA80
	private void OpenFriendWindow() { }

	[IDTag(2)]
	// RVA: 0x4E9FE38 Offset: 0x4E9FE38 VA: 0x4E9FE38
	private void OpenFriendWindow(EFriendTabType tab) { }

	[IDTag(1)]
	// RVA: 0x4E9FEA8 Offset: 0x4E9FEA8 VA: 0x4E9FEA8
	private void OpenFriendWindow(EFriendTabType tab, uint friendWnd) { }

	// RVA: 0x4E9FAE8 Offset: 0x4E9FAE8 VA: 0x4E9FAE8
	private void PushFriendNavigation(bool hasTab, EFriendTabType tab, bool hasFriendWnd, uint friendWnd) { }

	// RVA: 0x4E9FF2C Offset: 0x4E9FF2C VA: 0x4E9FF2C
	private void OpenBigEventFriendCallbackWindow() { }

	// RVA: 0x4E9FFFC Offset: 0x4E9FFFC VA: 0x4E9FFFC
	private void OpenBigEventFriendCallbackAddFriendWindow(UiBigeventFriendCallbackAddfriendShowContext data) { }

	// RVA: 0x4EA0160 Offset: 0x4EA0160 VA: 0x4EA0160
	private void OpenFriendWindow_Relationship() { }

	// RVA: 0x4EA034C Offset: 0x4EA034C VA: 0x4EA034C
	private void OpenFriendWindow_Search() { }

	// RVA: 0x4EA03EC Offset: 0x4EA03EC VA: 0x4EA03EC
	private void OpenFriendWindow_Request(uint id) { }

	// RVA: 0x4EA0498 Offset: 0x4EA0498 VA: 0x4EA0498
	private void OpenFriendWindow_BlackList(uint id) { }

	// RVA: 0x4EA0544 Offset: 0x4EA0544 VA: 0x4EA0544
	private void OnServiceOff(int value) { }

	// RVA: 0x4EA05D0 Offset: 0x4EA05D0 VA: 0x4EA05D0
	private void OpenMallV2Window(UiOpenmallv2Context data) { }

	// RVA: 0x4EA0F0C Offset: 0x4EA0F0C VA: 0x4EA0F0C
	private void OpenGift(UiOpenGiftContext ctx) { }

	// RVA: 0x4EA135C Offset: 0x4EA135C VA: 0x4EA135C
	public UILobbyNotificationPopUpController OpenNotificationPopUp() { }

	// RVA: 0x4EA1500 Offset: 0x4EA1500 VA: 0x4EA1500
	protected void OpenNotificationTipsBox(UiOpennotificationtipsboxContext ctx) { }

	// RVA: 0x4EA1808 Offset: 0x4EA1808 VA: 0x4EA1808
	private void OnTakePhotoModeEnter() { }

	// RVA: 0x4EA1918 Offset: 0x4EA1918 VA: 0x4EA1918
	private void OnTakePhotoModeExit() { }

	// RVA: 0x4EA1970 Offset: 0x4EA1970 VA: 0x4EA1970
	private void OpenPetWindow(uint id) { }

	// RVA: 0x4EA1BF0 Offset: 0x4EA1BF0 VA: 0x4EA1BF0
	private void OpenLiveTvWindow(string text) { }

	// RVA: 0x4EA1EC4 Offset: 0x4EA1EC4 VA: 0x4EA1EC4
	private void OpenLeaderBoard(string text) { }

	// RVA: 0x4EA210C Offset: 0x4EA210C VA: 0x4EA210C
	private void OpenAvatarProfile(uint id) { }

	// RVA: 0x4EA2390 Offset: 0x4EA2390 VA: 0x4EA2390
	private void OpenGacha(int chestId, int itemId) { }

	// RVA: 0x4EA27D0 Offset: 0x4EA27D0 VA: 0x4EA27D0
	private void OpenForge(UiOpenforgeContext ctx) { }

	// RVA: 0x4EA2AC0 Offset: 0x4EA2AC0 VA: 0x4EA2AC0
	private void OpenGachaExchange(uint id, uint id1) { }

	// RVA: 0x4EA2D94 Offset: 0x4EA2D94 VA: 0x4EA2D94
	private void OpenDrawShopExchange(uint id, uint id1) { }

	// RVA: 0x4EA3074 Offset: 0x4EA3074 VA: 0x4EA3074
	private void PopupNextGiftRewards() { }

	// RVA: 0x4EA3104 Offset: 0x4EA3104 VA: 0x4EA3104
	private void OnUILobbyBGSwitch() { }

	// RVA: 0x4EA38EC Offset: 0x4EA38EC VA: 0x4EA38EC
	public bool IsReconnecting() { }

	// RVA: 0x4E91E48 Offset: 0x4E91E48 VA: 0x4E91E48
	public bool IsMatchMakingLoading() { }

	// RVA: 0x4EA3954 Offset: 0x4EA3954 VA: 0x4EA3954
	private void OnGroupErr() { }

	// RVA: 0x4E9BA9C Offset: 0x4E9BA9C VA: 0x4E9BA9C
	private UINetworkTexture get_BgNetworkTexture() { }

	[IDTag(1)]
	// RVA: 0x4EA39C4 Offset: 0x4EA39C4 VA: 0x4EA39C4
	public void SetBackground(ResourceID bg, int width, int height, bool isFliphHorizontally, bool needResetLocalScale) { }

	[IDTag(0)]
	// RVA: 0x4EA3E00 Offset: 0x4EA3E00 VA: 0x4EA3E00
	public void SetBackground(string url, int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true, uint endTime = 520093696) { }

	// RVA: 0x4EA409C Offset: 0x4EA409C VA: 0x4EA409C
	public void SetBackgroundActive(bool active) { }

	// RVA: 0x4EA41AC Offset: 0x4EA41AC VA: 0x4EA41AC Slot: 25
	protected virtual void DoSetBackgroundActive(bool active) { }

	// RVA: 0x4EA42A4 Offset: 0x4EA42A4 VA: 0x4EA42A4
	public void ResetBackgroundScale() { }

	// RVA: 0x4EA3C70 Offset: 0x4EA3C70 VA: 0x4EA3C70
	private void SetBackgroundSize(int width, int height, bool needResetLocalScale) { }

	// RVA: 0x4EA435C Offset: 0x4EA435C VA: 0x4EA435C
	public void SetBackGroundMask(bool is_show) { }

	// RVA: 0x4EA43DC Offset: 0x4EA43DC VA: 0x4EA43DC
	public void ShowBgEffect(ResourceID resID, Vector3 offset, Vector3 scale, string targetLayer) { }

	// RVA: 0x4EA4820 Offset: 0x4EA4820 VA: 0x4EA4820
	public void ShowMallSpecialBgEffect(bool show) { }

	// RVA: 0x4EA4B4C Offset: 0x4EA4B4C VA: 0x4EA4B4C
	public void InitGachaUnlimitedChestInfoCDN(Vector3 position) { }

	// RVA: 0x4EA4D7C Offset: 0x4EA4D7C VA: 0x4EA4D7C
	public bool RefreshGachaUnlimitedChestInfoCDN(List<AdvertDesc> adList) { }

	// RVA: 0x4EA4F8C Offset: 0x4EA4F8C VA: 0x4EA4F8C
	public void SetGachaUnlimitedChestInfoCDNVisible(bool visible) { }

	// RVA: 0x4E9BBDC Offset: 0x4E9BBDC VA: 0x4E9BBDC
	public void DestroyBgEffect() { }

	// RVA: 0x4E9BD28 Offset: 0x4E9BD28 VA: 0x4E9BD28
	public void DestroyGachaUnlimitedChestInfoCDN() { }

	// RVA: 0x4EA508C Offset: 0x4EA508C VA: 0x4EA508C
	private void OnOpenProfile(UiOpenprofileContext ctx) { }

	// RVA: 0x4EA5624 Offset: 0x4EA5624 VA: 0x4EA5624
	private void OnOpenAvatarWindow() { }

	// RVA: 0x4EA587C Offset: 0x4EA587C VA: 0x4EA587C
	public UIAvatarWindowController AvatarWindow() { }

	// RVA: 0x4EA58D4 Offset: 0x4EA58D4 VA: 0x4EA58D4
	private void OnOpenSparkPetAvatarWindow(UiOpensparkpetavatarwindowContext ctx) { }

	// RVA: 0x4EA5B88 Offset: 0x4EA5B88 VA: 0x4EA5B88
	private void OnPlaySparkPetAnim(string animName) { }

	// RVA: 0x4EA5C74 Offset: 0x4EA5C74 VA: 0x4EA5C74
	public UISparkPetAvatarWindowController SparkPetAvatarWindow() { }

	// RVA: 0x4EA5CCC Offset: 0x4EA5CCC VA: 0x4EA5CCC
	public bool IsSparkPetAvatarWindowCreated() { }

	// RVA: 0x4EA5D88 Offset: 0x4EA5D88 VA: 0x4EA5D88
	private void OnOpenMapPanel(UiOpenmappanelContext ctx) { }

	// RVA: 0x4EA6454 Offset: 0x4EA6454 VA: 0x4EA6454
	private void OnNeedRefreshMapPanel() { }

	// RVA: 0x4EA659C Offset: 0x4EA659C VA: 0x4EA659C
	private void OnOpenUGCMapPanel(UiUgcOpenmappanelContext ctx) { }

	// RVA: 0x4EA6BA8 Offset: 0x4EA6BA8 VA: 0x4EA6BA8
	private void OnOpenGroup(UiOpengroupContext ctx) { }

	// RVA: 0x4EA7380 Offset: 0x4EA7380 VA: 0x4EA7380
	private void OnGroupCreateSuccess() { }

	[IDTag(1)]
	// RVA: 0x4EA7460 Offset: 0x4EA7460 VA: 0x4EA7460
	private void OnGroupStateChanged(bool allReady) { }

	[IDTag(0)]
	// RVA: 0x4EA74C0 Offset: 0x4EA74C0 VA: 0x4EA74C0
	private void OnGroupStateChanged() { }

	// RVA: 0x4EA7558 Offset: 0x4EA7558 VA: 0x4EA7558
	private void ControlGroupWait() { }

	// RVA: 0x4EA740C Offset: 0x4EA740C VA: 0x4EA740C
	private void OpenGroupUI() { }

	// RVA: 0x4EA75B8 Offset: 0x4EA75B8 VA: 0x4EA75B8
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x4EA7614 Offset: 0x4EA7614 VA: 0x4EA7614
	private void OnLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x4EA7B38 Offset: 0x4EA7B38 VA: 0x4EA7B38
	private void OnRefuseNtf(GroupRefuseNtfContext ctx) { }

	// RVA: 0x4EA7A44 Offset: 0x4EA7A44 VA: 0x4EA7A44
	public void OnLeaveGroup() { }

	// RVA: 0x4EA8018 Offset: 0x4EA8018 VA: 0x4EA8018
	private void OnDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x4EA8724 Offset: 0x4EA8724 VA: 0x4EA8724
	private bool IsMatchRecommend(GroupInviteNtfContext ctx) { }

	// RVA: 0x4EA87A8 Offset: 0x4EA87A8 VA: 0x4EA87A8
	private void OnRecommendGroupInviteNtf(GroupInviteNtfContext ctx) { }

	// RVA: 0x4EA8390 Offset: 0x4EA8390 VA: 0x4EA8390
	private void ShowGroupMessageBox(string details = "", string title = "", Action cb) { }

	// RVA: 0x4EA8B18 Offset: 0x4EA8B18 VA: 0x4EA8B18
	private void OpenClanSearchAssistClan() { }

	// RVA: 0x4EA8DE4 Offset: 0x4EA8DE4 VA: 0x4EA8DE4
	private void OnOpenClanSearchById(UiOpenclanSearchbyidContext ctx) { }

	// RVA: 0x4EA912C Offset: 0x4EA912C VA: 0x4EA912C
	private void OnOpenClan(UiOpenclanContext ctx) { }

	// RVA: 0x4EA96A0 Offset: 0x4EA96A0 VA: 0x4EA96A0
	private void OnOpenDebtWindow(int value) { }

	// RVA: 0x4EA980C Offset: 0x4EA980C VA: 0x4EA980C
	private void OnOpenConnectionReport() { }

	// RVA: 0x4EA99BC Offset: 0x4EA99BC VA: 0x4EA99BC
	private void OnClanCreated() { }

	// RVA: 0x4EA9B14 Offset: 0x4EA9B14 VA: 0x4EA9B14
	private void ShowHttpRequestErrorMessage(string errorMessage) { }

	// RVA: 0x4EA9C6C Offset: 0x4EA9C6C VA: 0x4EA9C6C
	private void OnLobby3DObjectVisibleChange(UiLobby3dobjectVisiblechangeContext ctx) { }

	// RVA: 0x4EA9F6C Offset: 0x4EA9F6C VA: 0x4EA9F6C
	private void PlayBGM(UiPlayFrontendBgmContext ctx) { }

	// RVA: 0x4EAA730 Offset: 0x4EAA730 VA: 0x4EAA730
	private bool MusiceResourceNeedInOptional(EFrontendBGMType bgmType) { }

	// RVA: 0x4EAA798 Offset: 0x4EAA798 VA: 0x4EAA798
	private void EnterCustomRoom() { }

	// RVA: 0x4EAA868 Offset: 0x4EAA868 VA: 0x4EAA868
	public bool IsAvatarWindowCreated() { }

	// RVA: 0x4EAA924 Offset: 0x4EAA924 VA: 0x4EAA924
	private void OnAvatarInitReady(bool isLocalAvatar) { }

	// RVA: 0x4EAA980 Offset: 0x4EAA980 VA: 0x4EAA980
	private void OnEpCardActive() { }

	// RVA: 0x4EAA9D4 Offset: 0x4EAA9D4 VA: 0x4EAA9D4
	private void OnLobby2DObjectVisibleChange(bool visible) { }

	// RVA: 0x4EAB610 Offset: 0x4EAB610 VA: 0x4EAB610
	private ResourceID ResolveLobbyBackground2D() { }

	// RVA: 0x4EAB8F8 Offset: 0x4EAB8F8 VA: 0x4EAB8F8
	public void PrefetchLobbyBackground2D() { }

	// RVA: 0x4EABAE8 Offset: 0x4EABAE8 VA: 0x4EABAE8
	private void OnLoginBackgroundPrefetched(uint ticket, bool success, Object obj) { }

	// RVA: 0x4E9B990 Offset: 0x4E9B990 VA: 0x4E9B990
	private void CancelLoginBackgroundPrefetch() { }

	// RVA: 0x4EABBE0 Offset: 0x4EABBE0 VA: 0x4EABBE0
	private GameObject GetLobbyBackgroundPrefab(ResourceID id) { }

	// RVA: 0x4E8AAE0 Offset: 0x4E8AAE0 VA: 0x4E8AAE0
	public void InitBackground2D() { }

	// RVA: 0x4EAB4F0 Offset: 0x4EAB4F0 VA: 0x4EAB4F0
	public void PlayLobbyBGStartAnim(double time) { }

	// RVA: 0x4EAB408 Offset: 0x4EAB408 VA: 0x4EAB408
	private void StopLobbyBGStartAnim() { }

	// RVA: 0x4EABE38 Offset: 0x4EABE38 VA: 0x4EABE38
	public void InitAchievementTipsBox(bool isAutoTask) { }

	// RVA: 0x4EAC314 Offset: 0x4EAC314 VA: 0x4EAC314
	private void ReloadCur2DBG() { }

	// RVA: 0x4EA344C Offset: 0x4EA344C VA: 0x4EA344C
	private void LoadBackground2DObjects(ResourceID spineBGResID, bool reload = false) { }

	// RVA: 0x4EAC4B8 Offset: 0x4EAC4B8 VA: 0x4EAC4B8
	private void InitLobbyGyroCam() { }

	// RVA: 0x4EA3300 Offset: 0x4EA3300 VA: 0x4EA3300
	public void ResetLobbyGyroCam() { }

	// RVA: 0x4EAAE8C Offset: 0x4EAAE8C VA: 0x4EAAE8C
	public void PauseLobbyGyroCam() { }

	// RVA: 0x4EAB110 Offset: 0x4EAB110 VA: 0x4EAB110
	private void ResumeLobbyGyroCam() { }

	// RVA: 0x4EAC9A8 Offset: 0x4EAC9A8 VA: 0x4EAC9A8
	public bool IsLobbySupportGyro() { }

	// RVA: 0x4EACAA8 Offset: 0x4EACAA8 VA: 0x4EACAA8
	public Vector3 TryGetAvatarPosByMappingGyroOffset(Vector3 originPos) { }

	// RVA: 0x4EACD1C Offset: 0x4EACD1C VA: 0x4EACD1C
	private void ShowPrimeSetShareReleaseLock(int source) { }

	// RVA: 0x4EACF00 Offset: 0x4EACF00 VA: 0x4EACF00
	private void OnHudNormalSettingChanged() { }

	// RVA: 0x4EACF9C Offset: 0x4EACF9C VA: 0x4EACF9C
	private void OnOpenReplay() { }

	// RVA: 0x4EAD054 Offset: 0x4EAD054 VA: 0x4EAD054
	private void OnOpenReportReplay() { }

	// RVA: 0x4EAD0A8 Offset: 0x4EAD0A8 VA: 0x4EAD0A8
	private void OnChampionshipMatchEnd() { }

	// RVA: 0x4EAD194 Offset: 0x4EAD194 VA: 0x4EAD194
	private void OnShowLevelUpWindow(UiShowLevelupWindowContext ctx) { }

	// RVA: 0x4EAD4A8 Offset: 0x4EAD4A8 VA: 0x4EAD4A8
	public UICommonCountDownBoxController OpenCommonCountDownBox() { }

	// RVA: 0x4EAD70C Offset: 0x4EAD70C VA: 0x4EAD70C
	public void CloseCommonCountDownBox() { }

	// RVA: 0x4EADA6C Offset: 0x4EADA6C VA: 0x4EADA6C
	public UIHighPingTipsBoxController OpenHighPingTipsBox() { }

	// RVA: 0x4EAD8CC Offset: 0x4EAD8CC VA: 0x4EAD8CC
	public void CloseHighPingTipsBox(bool needPopupAgain = false, UIHighPingPopUpUserChoice choice = 0) { }

	// RVA: 0x4EADCB8 Offset: 0x4EADCB8 VA: 0x4EADCB8
	public void ShowMicPermissionTipsBox() { }

	// RVA: 0x4EAD7EC Offset: 0x4EAD7EC VA: 0x4EAD7EC
	public void CloseMicPermissionTipsBox() { }

	// RVA: 0x4E9F7C8 Offset: 0x4E9F7C8 VA: 0x4E9F7C8
	public void SetOverMaskShow(bool isShow) { }

	// RVA: 0x4EADF58 Offset: 0x4EADF58 VA: 0x4EADF58
	public void OnBPUnlock() { }

	// RVA: 0x4EADFAC Offset: 0x4EADFAC VA: 0x4EADFAC
	private void ShowEmulatorErrorWnd(UiEmulatorErrorContext ctx) { }

	// RVA: 0x4EAE444 Offset: 0x4EAE444 VA: 0x4EAE444
	private void ShowCommonErrorPopupWnd(string message, string title) { }

	// RVA: 0x4EAE170 Offset: 0x4EAE170 VA: 0x4EAE170
	private void ShowAutoTaskCommonError(string message, string title, Action callback) { }

	// RVA: 0x4EAE4C4 Offset: 0x4EAE4C4 VA: 0x4EAE4C4
	public void OnUseSpecialCameraRenderHangOutUI(bool flag) { }

	// RVA: 0x4EAE520 Offset: 0x4EAE520 VA: 0x4EAE520
	private void ShowFullScreenPreview(UiShowFullScreenPreviewContext ctx) { }

	// RVA: 0x4EAF028 Offset: 0x4EAF028 VA: 0x4EAF028
	private void ShowFullScreenBundlePreview(UiShowFullScreenBundlePreviewContext ctx) { }

	// RVA: 0x4EAF228 Offset: 0x4EAF228 VA: 0x4EAF228
	private void ShowFullScreenVideoPreview(uint id) { }

	// RVA: 0x4EAF404 Offset: 0x4EAF404 VA: 0x4EAF404
	private void ShowWeaponPokedexPreview(UiShowWeaponpokedexFullScreenPreviewContext ctx) { }

	// RVA: 0x4EAF5DC Offset: 0x4EAF5DC VA: 0x4EAF5DC
	public bool IsAvatarVertical() { }

	// RVA: 0x4EAF780 Offset: 0x4EAF780 VA: 0x4EAF780
	public bool IsPortraitShow() { }

	// RVA: 0x4EAF880 Offset: 0x4EAF880 VA: 0x4EAF880
	private void OnLobbyWeaponRackOpen() { }

	// RVA: 0x4EAFCC4 Offset: 0x4EAFCC4 VA: 0x4EAFCC4
	private void OnHDLobbyYardOpen() { }

	// RVA: 0x4EB0070 Offset: 0x4EB0070 VA: 0x4EB0070
	private void OnLobbyIceDisplayOpen() { }

	// RVA: 0x4EB0540 Offset: 0x4EB0540 VA: 0x4EB0540
	private void OnLobbyVehicleDisplayOpen() { }

	// RVA: 0x4EB0984 Offset: 0x4EB0984 VA: 0x4EB0984
	private void OnLobbySkyboardDisplayOpen() { }

	// RVA: 0x4EB0DC4 Offset: 0x4EB0DC4 VA: 0x4EB0DC4
	private void ShowDebugBtn(bool show) { }

	// RVA: 0x4EB0E20 Offset: 0x4EB0E20 VA: 0x4EB0E20
	public bool DebugBtnState() { }

	// RVA: 0x4EB0F08 Offset: 0x4EB0F08 VA: 0x4EB0F08
	public bool DebugLoadPrefabState() { }

	// RVA: 0x4EAAD60 Offset: 0x4EAAD60 VA: 0x4EAAD60
	private bool NeedHide2DObjectNavigation() { }

	// RVA: 0x4EAAC34 Offset: 0x4EAAC34 VA: 0x4EAAC34
	private bool NeedShow2DObjectNavigation_HD() { }

	// RVA: 0x4EB0FF8 Offset: 0x4EB0FF8 VA: 0x4EB0FF8 Slot: 16
	protected override bool OnCheckGroupNtf() { }

	// RVA: 0x4EB1184 Offset: 0x4EB1184 VA: 0x4EB1184
	private void OnShowBigEventFriendReunionDialog() { }

	// RVA: 0x4EB12FC Offset: 0x4EB12FC VA: 0x4EB12FC
	private void OnQRScanWindowOpen(QrcodeScanWindowOpenContext ctx) { }

	// RVA: 0x4EB1528 Offset: 0x4EB1528 VA: 0x4EB1528
	private void OnQRSacnSecondConfirmWindowOpen(string text, string url) { }

	// RVA: 0x4EB17C8 Offset: 0x4EB17C8 VA: 0x4EB17C8
	private void OnOpenLadderMatchMasterRankUpPopup(UiLadderMatchMasterRankUpShowContext ctx) { }

	// RVA: 0x4EB19D0 Offset: 0x4EB19D0 VA: 0x4EB19D0
	private void OnDisconnectByServer(int data) { }

	// RVA: 0x4EB1AA0 Offset: 0x4EB1AA0 VA: 0x4EB1AA0 Slot: 14
	public override bool UseUIPreInstancePool() { }

	// RVA: 0x4EB1B5C Offset: 0x4EB1B5C VA: 0x4EB1B5C
	private void OnStartRoomMatchMaking() { }

	// RVA: 0x4EB2060 Offset: 0x4EB2060 VA: 0x4EB2060
	private void OnEndRoomMatchMaking() { }

	// RVA: 0x4E9E98C Offset: 0x4E9E98C VA: 0x4E9E98C
	public void StopRoomMatchMaking(bool shouldRequestStop = false, Action onConfirm) { }

	// RVA: 0x4EB1FF4 Offset: 0x4EB1FF4 VA: 0x4EB1FF4
	private void HideGroupWaitingForRoomMatchMaking() { }

	// RVA: 0x4EB20C0 Offset: 0x4EB20C0 VA: 0x4EB20C0
	private void RestoreGroupWaitingAfterRoomMatchMaking() { }

	// RVA: 0x4EB21D4 Offset: 0x4EB21D4 VA: 0x4EB21D4
	private static void OnScreenShot(string region, bool isCloseScreenShotWnd) { }

	// RVA: 0x4EB2454 Offset: 0x4EB2454 VA: 0x4EB2454
	private void OnGroupInviteNtf(GroupInviteNtfContext ctx) { }

	// RVA: 0x4EB2520 Offset: 0x4EB2520 VA: 0x4EB2520
	private void OnHalfwayInviteNtf(UgcHalfwayInviteNtfContext ctx) { }

	// RVA: 0x4EB26A4 Offset: 0x4EB26A4 VA: 0x4EB26A4
	private void OnRoomHangup() { }

	// RVA: 0x4E9DB88 Offset: 0x4E9DB88 VA: 0x4E9DB88
	public void HideRoomHangUp() { }

	// RVA: 0x4E9DE4C Offset: 0x4E9DE4C VA: 0x4E9DE4C
	public void ShowRoomHangUp() { }

	// RVA: 0x4EB2AE8 Offset: 0x4EB2AE8 VA: 0x4EB2AE8
	public bool IsRoomHangUpDragging() { }

	// RVA: 0x4EB2BB8 Offset: 0x4EB2BB8 VA: 0x4EB2BB8
	public bool IsAdminAbuseEntryDragging() { }

	// RVA: 0x4EB2C10 Offset: 0x4EB2C10 VA: 0x4EB2C10
	private void OnEndRoomHangup(RoomHangupendContext data) { }

	// RVA: 0x4EB2EF4 Offset: 0x4EB2EF4 VA: 0x4EB2EF4
	private void ShowReconnectTip(bool show) { }

	// RVA: 0x4EB3104 Offset: 0x4EB3104 VA: 0x4EB3104
	public UINewCollectionTypeTipsBoxManager GetNewCollectionTypeTipsBoxManager() { }

	// RVA: 0x4E9BE10 Offset: 0x4E9BE10 VA: 0x4E9BE10
	public void ClearNewCollectionTypeTipsBoxManagerRef() { }

	// RVA: 0x4EB31C0 Offset: 0x4EB31C0 VA: 0x4EB31C0
	protected void OnStartOTPProcess(UiOtpStartProcessContext data) { }

	// RVA: 0x4EB32CC Offset: 0x4EB32CC VA: 0x4EB32CC
	protected void OnFinishOTPProcess() { }

	// RVA: 0x4EB339C Offset: 0x4EB339C VA: 0x4EB339C
	public bool IsGameModeMainOpened() { }

	// RVA: 0x4EB3458 Offset: 0x4EB3458 VA: 0x4EB3458
	protected void OnOpenMembershipPurchasedWindow(UiOpenMembershipPurchasedWindowContext data) { }

	// RVA: 0x4EB370C Offset: 0x4EB370C VA: 0x4EB370C
	protected void OnOpenHippoCrisisLobby(bool openHCLobby) { }

	// RVA: 0x4EB37FC Offset: 0x4EB37FC VA: 0x4EB37FC
	protected void OnHippoCrisisLobbyVisiableChange(bool show) { }

	// RVA: 0x4EB3AF8 Offset: 0x4EB3AF8 VA: 0x4EB3AF8
	protected void OnTakePhotoVisibleChange(bool show) { }

	// RVA: 0x4EB3E40 Offset: 0x4EB3E40 VA: 0x4EB3E40
	protected void OnMapModeChanged() { }

	// RVA: 0x4EB404C Offset: 0x4EB404C VA: 0x4EB404C
	protected void OnHippoCrisisLobbySplitWndShow(UIFrontEndScene.HippoCrisisSplitWndParam ctx) { }

	// RVA: 0x4EB42B0 Offset: 0x4EB42B0 VA: 0x4EB42B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4EB4600 Offset: 0x4EB4600 VA: 0x4EB4600
	private void <OnLastBattleTimeOut>b__163_0() { }

	[CompilerGenerated]
	// RVA: 0x4EB4604 Offset: 0x4EB4604 VA: 0x4EB4604
	private void <OnLastBattleTimeOut>b__163_1() { }

	[CompilerGenerated]
	// RVA: 0x4EB4608 Offset: 0x4EB4608 VA: 0x4EB4608
	private void <PlayBGM>b__279_0(uint playingID, bool endByCancle, ResourceID resourceID) { }

	[CompilerGenerated]
	// RVA: 0x4EB4698 Offset: 0x4EB4698 VA: 0x4EB4698
	private void <OnStartRoomMatchMaking>b__344_0() { }

	[CompilerGenerated]
	// RVA: 0x4EB47B8 Offset: 0x4EB47B8 VA: 0x4EB47B8
	private void <OnStartRoomMatchMaking>b__344_1() { }

	[CompilerGenerated]
	// RVA: 0x4EB48E0 Offset: 0x4EB48E0 VA: 0x4EB48E0
	private void <OnRoomHangup>b__352_0() { }

	[CompilerGenerated]
	// RVA: 0x4EB49E8 Offset: 0x4EB49E8 VA: 0x4EB49E8
	private void <OnRoomHangup>b__352_1() { }

	// RVA: 0x4EB4AF0 Offset: 0x4EB4AF0 VA: 0x4EB4AF0
	public Transform <>iFixBaseProxy_FindUIRoot() { }

	// RVA: 0x4EB4AF8 Offset: 0x4EB4AF8 VA: 0x4EB4AF8
	public void <>iFixBaseProxy_Destory() { }

	// RVA: 0x4EB4B00 Offset: 0x4EB4B00 VA: 0x4EB4B00
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EB4B08 Offset: 0x4EB4B08 VA: 0x4EB4B08
	public bool <>iFixBaseProxy_OnCheckGroupNtf() { }

	// RVA: 0x4EB4B10 Offset: 0x4EB4B10 VA: 0x4EB4B10
	public bool <>iFixBaseProxy_UseUIPreInstancePool() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class BatteryWatcher // TypeDefIndex: 27662
{

	// Fields
	private static Nullable<bool> _IsBatteryCharging; // 0x0
	private static bool _IsBatteryHasCharged; // 0x2
	private static float _BatteryLevel; // 0x4
	private static float _BeginBatteryLevel; // 0x8
	private static float _EndBatteryLevel; // 0xC
	private static int _LobbyBatteryConsumption; // 0x10
	private const float BATTERY_LEVEL_UPDATE_THRESHOLD = 0.05;

	// Properties
	public static bool IsBatteryCharging { get; }
	public static float BatteryLevel { get; }
	public static int LobbyBatteryConsumption { get; }

	// Methods

	// RVA: 0x4ECB648 Offset: 0x4ECB648 VA: 0x4ECB648
	public static bool get_IsBatteryCharging() { }

	// RVA: 0x4ECB73C Offset: 0x4ECB73C VA: 0x4ECB73C
	public static float get_BatteryLevel() { }

	// RVA: 0x4ECB7EC Offset: 0x4ECB7EC VA: 0x4ECB7EC
	public static int get_LobbyBatteryConsumption() { }

	// RVA: 0x4ECB898 Offset: 0x4ECB898 VA: 0x4ECB898
	internal static void Begin() { }

	// RVA: 0x4ECBB0C Offset: 0x4ECBB0C VA: 0x4ECBB0C
	internal static void End() { }

	// RVA: 0x4ECBCA8 Offset: 0x4ECBCA8 VA: 0x4ECBCA8
	public static void OnBatteryChanged(bool charging, float batteryLevel) { }

	// RVA: 0x4ECBF40 Offset: 0x4ECBF40 VA: 0x4ECBF40
	private static void OnBatteryChargingChanged(bool charging) { }

	// RVA: 0x4ECC138 Offset: 0x4ECC138 VA: 0x4ECC138
	private static void OnBatteryLevelChanged(float batteryLevel) { }

	// RVA: 0x4ECC2FC Offset: 0x4ECC2FC VA: 0x4ECC2FC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FrontEndSpontaneousMessageHandler : OpenedWithParamsProcessor.ISpontaneousMessageHandler // TypeDefIndex: 27663
{

	// Fields
	private static UIFrontEndScene.FrontEndSpontaneousMessageHandler _I; // 0x0

	// Properties
	public static UIFrontEndScene.FrontEndSpontaneousMessageHandler I { get; }

	// Methods

	// RVA: 0x4ECC368 Offset: 0x4ECC368 VA: 0x4ECC368
	public static UIFrontEndScene.FrontEndSpontaneousMessageHandler get_I() { }

	// RVA: 0x4ECC430 Offset: 0x4ECC430 VA: 0x4ECC430
	private void .ctor() { }

	// RVA: 0x4ECC438 Offset: 0x4ECC438 VA: 0x4ECC438 Slot: 4
	public void OnSpontaneousMessage(Dictionary<string, string> msg, bool isSilent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DownloadPopupLogContext // TypeDefIndex: 27664
{

	// Fields
	public static readonly UIFrontEndScene.DownloadPopupLogContext Empty; // 0x0
	public EventLogger.ClickType ClickType; // 0x10
	public string ConfirmClickString; // 0x18
	public string CancelClickString; // 0x20
	public string CloseClickString; // 0x28

	// Methods

	// RVA: 0x4ECC72C Offset: 0x4ECC72C VA: 0x4ECC72C
	public void .ctor() { }

	// RVA: 0x4ECC734 Offset: 0x4ECC734 VA: 0x4ECC734
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EInviteTipsType // TypeDefIndex: 27665
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndScene.EInviteTipsType None = 0;
	public const UIFrontEndScene.EInviteTipsType GroupInvite = 1;
	public const UIFrontEndScene.EInviteTipsType Friend = 2;
	public const UIFrontEndScene.EInviteTipsType JoinGroupRequest = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HippoCrisisSplitWndParam : IEventContext // TypeDefIndex: 27666
{

	// Fields
	public IHippoCrisisBackPackItemUIData ItemUIData; // 0x10
	public EHippoInventory.EquipType SourceEquipType; // 0x18
	public EHippoInventory.EquipType DstEquipType; // 0x1C
	public EDragReleaseResponseAreaType DstAreaType; // 0x20
	public EHippoCrisisEquipmentSlot SourceEquipmentSlot; // 0x24

	// Methods

	// RVA: 0x4ECC798 Offset: 0x4ECC798 VA: 0x4ECC798
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27667
{

	// Fields
	public static readonly UIFrontEndScene.<>c <>9; // 0x0
	public static Action <>9__84_0; // 0x8
	public static Action<List<AccountInfoBasic>> <>9__103_0; // 0x10
	public static Action <>9__142_0; // 0x18
	public static Action <>9__165_0; // 0x20
	public static Action <>9__165_1; // 0x28
	public static Converter<MapModeData, uint> <>9__256_0; // 0x30
	public static Action <>9__317_0; // 0x38

	// Methods

	// RVA: 0x4ECC7A8 Offset: 0x4ECC7A8 VA: 0x4ECC7A8
	private static void .cctor() { }

	// RVA: 0x4ECC80C Offset: 0x4ECC80C VA: 0x4ECC80C
	public void .ctor() { }

	// RVA: 0x4ECC814 Offset: 0x4ECC814 VA: 0x4ECC814
	internal void <ProcessOpenedByUrl>b__84_0() { }

	// RVA: 0x4ECC908 Offset: 0x4ECC908 VA: 0x4ECC908
	internal void <OnDeepLink_FriendInvite>b__103_0(List<AccountInfoBasic> accountInfos) { }

	// RVA: 0x4ECCBE0 Offset: 0x4ECCBE0 VA: 0x4ECCBE0
	internal void <OnShowDownloadPopupInternal>b__142_0() { }

	// RVA: 0x4ECCC78 Offset: 0x4ECCC78 VA: 0x4ECCC78
	internal void <ReconnectToMatchAfterLogin>b__165_0() { }

	// RVA: 0x4ECCCF0 Offset: 0x4ECCCF0 VA: 0x4ECCCF0
	internal void <ReconnectToMatchAfterLogin>b__165_1() { }

	// RVA: 0x4ECCD54 Offset: 0x4ECCD54 VA: 0x4ECCD54
	internal uint <OnOpenGroup>b__256_0(MapModeData x) { }

	// RVA: 0x4ECCD6C Offset: 0x4ECCD6C VA: 0x4ECCD6C
	internal void <ShowEmulatorErrorWnd>b__317_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 27668
{

	// Fields
	public string share_code; // 0x10
	public string generation_channel; // 0x18

	// Methods

	// RVA: 0x4ECCDF0 Offset: 0x4ECCDF0 VA: 0x4ECCDF0
	public void .ctor() { }

	// RVA: 0x4ECCDF8 Offset: 0x4ECCDF8 VA: 0x4ECCDF8
	internal void <OnDeepLink_HudShare>b__0(CSUseHudSettingsShareCodeRes resData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 27669
{

	// Fields
	public UiShowSpedownloadPopupwindowContext ctx; // 0x10
	public ResDownloadType type; // 0x18
	public UIModelOptionalDownload modelOptionalDownload; // 0x20
	public List<ResourceID> target_id; // 0x28

	// Methods

	// RVA: 0x4EEA8C8 Offset: 0x4EEA8C8 VA: 0x4EEA8C8
	public void .ctor() { }

	// RVA: 0x4EEA8D0 Offset: 0x4EEA8D0 VA: 0x4EEA8D0
	internal void <OnShowSpeDownloadPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass131_0 // TypeDefIndex: 27670
{

	// Fields
	public UIModelFriendObserve modelFriendObserve; // 0x10
	public UISecondConfirmSmallContoller confirmWnd; // 0x18
	public uint gameMode; // 0x20
	public uint matchMode; // 0x24
	public ulong friendAccountID; // 0x28
	public ulong roomId; // 0x30

	// Methods

	// RVA: 0x4EEAB20 Offset: 0x4EEAB20 VA: 0x4EEAB20
	public void .ctor() { }

	// RVA: 0x4EEAB28 Offset: 0x4EEAB28 VA: 0x4EEAB28
	internal void <OnShowFriendObservationPopup>b__0() { }

	// RVA: 0x4EEAB44 Offset: 0x4EEAB44 VA: 0x4EEAB44
	internal void <OnShowFriendObservationPopup>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 27671
{

	// Fields
	public UIModelOptionalDownload model; // 0x10
	public List<uint> tagList; // 0x18
	public UiShowTagDownloadPopupwindowContext ctx; // 0x20
	public ResDownloadType resType; // 0x28
	public EventLogger.ClickType clickType; // 0x2C
	public string clickString; // 0x30

	// Methods

	// RVA: 0x4EEAD1C Offset: 0x4EEAD1C VA: 0x4EEAD1C
	public void .ctor() { }

	// RVA: 0x4EEAD24 Offset: 0x4EEAD24 VA: 0x4EEAD24
	internal void <OnShowTagDownloadPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 27672
{

	// Fields
	public UiShowNewdownloadPopupwindowContext ctx; // 0x10
	public ResDownloadType type; // 0x18

	// Methods

	// RVA: 0x4EEB2D0 Offset: 0x4EEB2D0 VA: 0x4EEB2D0
	public void .ctor() { }

	// RVA: 0x4EEB2D8 Offset: 0x4EEB2D8 VA: 0x4EEB2D8
	internal void <OnShowNewDownloadPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_0 // TypeDefIndex: 27673
{

	// Fields
	public UIFrontEndScene <>4__this; // 0x10
	public UIFrontEndScene.DownloadPopupLogContext logContext; // 0x18
	public UiShowDownloadPopupwindowContext ctx; // 0x20
	public List<ResourceID> target_id; // 0x28
	public UGCSimpleDownloadTask ugcDownloadTask; // 0x30
	public bool downloadAllResOfGameMode; // 0x38

	// Methods

	// RVA: 0x4EEB55C Offset: 0x4EEB55C VA: 0x4EEB55C
	public void .ctor() { }

	// RVA: 0x4EEB564 Offset: 0x4EEB564 VA: 0x4EEB564
	internal void <OnShowDownloadPopupInternal>b__1() { }

	// RVA: 0x4EEB688 Offset: 0x4EEB688 VA: 0x4EEB688
	internal void <OnShowDownloadPopupInternal>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_1 // TypeDefIndex: 27674
{

	// Fields
	public ResDownloadType resType; // 0x10
	public UIFrontEndScene.<>c__DisplayClass142_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4EEB7AC Offset: 0x4EEB7AC VA: 0x4EEB7AC
	public void .ctor() { }

	// RVA: 0x4EEB7B4 Offset: 0x4EEB7B4 VA: 0x4EEB7B4
	internal void <OnShowDownloadPopupInternal>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass143_0 // TypeDefIndex: 27675
{

	// Fields
	public UIModelOptionalDownload modelOptionalDwonload; // 0x10
	public UIFrontEndScene <>4__this; // 0x18
	public UIFrontEndScene.DownloadPopupLogContext logContext; // 0x20
	public UGCSimpleDownloadTask ugcDownloadTask; // 0x28
	public List<ResourceID> target_id; // 0x30
	public bool downloadAllResOfGameMode; // 0x38
	public UiShowDownloadPopupwindowContext ctx; // 0x40
	public ResDownloadType resType; // 0x48
	public UIModelMapOpeningInfo modelMap; // 0x50

	// Methods

	// RVA: 0x4EEB7F0 Offset: 0x4EEB7F0 VA: 0x4EEB7F0
	public void .ctor() { }

	// RVA: 0x4EEB7F8 Offset: 0x4EEB7F8 VA: 0x4EEB7F8
	internal void <SocialAreaDownloadAction>b__0() { }

	// RVA: 0x4EEBCBC Offset: 0x4EEBCBC VA: 0x4EEBCBC
	internal void <SocialAreaDownloadAction>b__1() { }

	// RVA: 0x4EEBDE0 Offset: 0x4EEBDE0 VA: 0x4EEBDE0
	internal void <SocialAreaDownloadAction>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass233_0 // TypeDefIndex: 27676
{

	// Fields
	public UIFrontEndScene <>4__this; // 0x10
	public int width; // 0x18
	public int height; // 0x1C
	public UINetworkTexture networkTexture; // 0x20
	public bool isFliphHorizontally; // 0x28
	public bool needResetLocalScale; // 0x29

	// Methods

	// RVA: 0x4EEBF04 Offset: 0x4EEBF04 VA: 0x4EEBF04
	public void .ctor() { }

	// RVA: 0x4EEBF0C Offset: 0x4EEBF0C VA: 0x4EEBF0C
	internal void <SetBackground>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass270_0 // TypeDefIndex: 27677
{

	// Fields
	public Action cb; // 0x10

	// Methods

	// RVA: 0x4EEC21C Offset: 0x4EEC21C VA: 0x4EEC21C
	public void .ctor() { }

	// RVA: 0x4EEC224 Offset: 0x4EEC224 VA: 0x4EEC224
	internal void <ShowGroupMessageBox>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass340_0 // TypeDefIndex: 27678
{

	// Fields
	public string url; // 0x10

	// Methods

	// RVA: 0x4EEC240 Offset: 0x4EEC240 VA: 0x4EEC240
	public void .ctor() { }

	// RVA: 0x4EEC248 Offset: 0x4EEC248 VA: 0x4EEC248
	internal void <OnQRSacnSecondConfirmWindowOpen>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass346_0 // TypeDefIndex: 27679
{

	// Fields
	public UIModelCustomRoom modelCustomRoom; // 0x10
	public UIFrontEndScene <>4__this; // 0x18
	public Action onConfirm; // 0x20

	// Methods

	// RVA: 0x4EEC2D8 Offset: 0x4EEC2D8 VA: 0x4EEC2D8
	public void .ctor() { }

	// RVA: 0x4EEC2E0 Offset: 0x4EEC2E0 VA: 0x4EEC2E0
	internal void <StopRoomMatchMaking>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass346_1 // TypeDefIndex: 27680
{

	// Fields
	public UIPopupMessageBoxController quitDialog; // 0x10
	public UIFrontEndScene.<>c__DisplayClass346_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4EEC440 Offset: 0x4EEC440 VA: 0x4EEC440
	public void .ctor() { }

	// RVA: 0x4EEC448 Offset: 0x4EEC448 VA: 0x4EEC448
	internal void <StopRoomMatchMaking>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 27681
{

	// Fields
	public UIBaseNavigationController sourcePage; // 0x10
	public UIModelCustomRoom roomModel; // 0x18

	// Methods

	// RVA: 0x4EEC51C Offset: 0x4EEC51C VA: 0x4EEC51C
	public void .ctor() { }

	// RVA: 0x4EEC524 Offset: 0x4EEC524 VA: 0x4EEC524
	internal void <OnDeepLink_QRCodeRoomPreset>b__0(bool valid) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass96_0 // TypeDefIndex: 27682
{

	// Fields
	public UIModelCustomRoom roomModel; // 0x10
	public ulong roomID; // 0x18
	public string qr_secret_code; // 0x20

	// Methods

	// RVA: 0x4EEC91C Offset: 0x4EEC91C VA: 0x4EEC91C
	public void .ctor() { }

	// RVA: 0x4EEC924 Offset: 0x4EEC924 VA: 0x4EEC924
	internal void <OnDeepLink_QRCodeRoomInvite>b__0() { }

	// RVA: 0x4EEC94C Offset: 0x4EEC94C VA: 0x4EEC94C
	internal void <OnDeepLink_QRCodeRoomInvite>b__1() { }
}
