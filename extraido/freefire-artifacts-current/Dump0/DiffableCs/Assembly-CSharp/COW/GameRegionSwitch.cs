// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameRegionSwitch : SingletonModule<GameRegionSwitch> // TypeDefIndex: 12834
{

	// Fields
	private Dictionary<uint, SwitchDesc> m_Switchs; // 0x18
	private Random m_PopupCraftlandSubscribeRandom; // 0x20
	public bool Initalized; // 0x28
	private const int DefaultCDNIconMaxDownloadNum = 5;

	// Properties
	public bool IsHeroicMarkHistoryOpen { get; }

	// Methods

	// RVA: 0x5986000 Offset: 0x5986000 VA: 0x5986000 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x59860C4 Offset: 0x59860C4 VA: 0x59860C4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x5986118 Offset: 0x5986118 VA: 0x5986118
	public void ProcessRegionSwitch(CSGetAllSwitchsRes switchsRes) { }

	// RVA: 0x59866B8 Offset: 0x59866B8 VA: 0x59866B8
	private void ApplyUGCCdnDomainRewriteSwitch() { }

	// RVA: 0x59868B4 Offset: 0x59868B4 VA: 0x59868B4
	private int GetMaxCDNDownloadNumInSwitch() { }

	// RVA: 0x598694C Offset: 0x598694C VA: 0x598694C
	private bool CheckPlayerEnableAutoDownload() { }

	// RVA: 0x5986D8C Offset: 0x5986D8C VA: 0x5986D8C
	public uint GetPlayerAutoDownloadLowMemory() { }

	// RVA: 0x5986E14 Offset: 0x5986E14 VA: 0x5986E14
	public bool IsOptionalRepairOpen() { }

	// RVA: 0x5986E74 Offset: 0x5986E74 VA: 0x5986E74
	public bool IsPlayerNeedDeleteOptionalResOnTime() { }

	// RVA: 0x5986F20 Offset: 0x5986F20 VA: 0x5986F20
	public uint GetAutoClearLowMemory() { }

	// RVA: 0x5986CAC Offset: 0x5986CAC VA: 0x5986CAC
	public SwitchDesc GetSwitchDesc(ESwitch.SwitchFunc func) { }

	// RVA: 0x59870A0 Offset: 0x59870A0 VA: 0x59870A0
	public bool IsGiftStoreShow() { }

	// RVA: 0x5987120 Offset: 0x5987120 VA: 0x5987120
	public bool IsCatapultEnable() { }

	// RVA: 0x59871A0 Offset: 0x59871A0 VA: 0x59871A0
	public bool IsMicPressedVoiceEnable() { }

	// RVA: 0x5987230 Offset: 0x5987230 VA: 0x5987230
	public bool get_IsHeroicMarkHistoryOpen() { }

	// RVA: 0x59867C4 Offset: 0x59867C4 VA: 0x59867C4
	public bool IsOpen(ESwitch.SwitchFunc switchfunc, bool defaultValue = false) { }

	// RVA: 0x5987290 Offset: 0x5987290 VA: 0x5987290
	public bool IsOpenWithoutTimeValidation(ESwitch.SwitchFunc switchfunc, bool defaultValue = false) { }

	// RVA: 0x5987318 Offset: 0x5987318 VA: 0x5987318
	public bool IsPeakTournamentSquadOpen() { }

	// RVA: 0x5987398 Offset: 0x5987398 VA: 0x5987398
	public bool IsGachaEntranceOpen() { }

	// RVA: 0x5987418 Offset: 0x5987418 VA: 0x5987418
	public bool IsDrawshopEntranceOpen() { }

	// RVA: 0x5987498 Offset: 0x5987498 VA: 0x5987498
	public bool IsDrawShopReplaceGacha() { }

	// RVA: 0x5987518 Offset: 0x5987518 VA: 0x5987518
	public bool ShouldShowDrawShopInLobby() { }

	// RVA: 0x5987604 Offset: 0x5987604 VA: 0x5987604
	public bool ShouldShowGachaInLobby() { }

	// RVA: 0x5987724 Offset: 0x5987724 VA: 0x5987724
	public bool IsShowGachaWarning() { }

	// RVA: 0x59877A4 Offset: 0x59877A4 VA: 0x59877A4
	public string GetTreasureBoxWarning() { }

	// RVA: 0x5987858 Offset: 0x5987858 VA: 0x5987858
	public bool IsShowSeasonReplay() { }

	// RVA: 0x59878B8 Offset: 0x59878B8 VA: 0x59878B8
	public bool IsSeasonReplaySocialV2(bool isBR) { }

	// RVA: 0x5987938 Offset: 0x5987938 VA: 0x5987938
	public bool IsCsInGameEnermyRankHide() { }

	// RVA: 0x59879B8 Offset: 0x59879B8 VA: 0x59879B8
	public bool IsNewPlayerEntranceOpen() { }

	// RVA: 0x5987A38 Offset: 0x5987A38 VA: 0x5987A38
	public bool IsShareButtonOpen() { }

	// RVA: 0x5987B18 Offset: 0x5987B18 VA: 0x5987B18
	public bool IsSignATureFuncOpen() { }

	// RVA: 0x5987B98 Offset: 0x5987B98 VA: 0x5987B98
	public bool IsRecentVisitorOpen() { }

	// RVA: 0x5987C18 Offset: 0x5987C18 VA: 0x5987C18
	public bool IsFriendRelationshipFuncOpen() { }

	// RVA: 0x5987C98 Offset: 0x5987C98 VA: 0x5987C98
	public bool IsSmoothHighFrameFuncOpen() { }

	// RVA: 0x5987D18 Offset: 0x5987D18 VA: 0x5987D18
	public bool IsWorkshopRoomRelatedFuncOpen() { }

	// RVA: 0x5987D98 Offset: 0x5987D98 VA: 0x5987D98
	public bool IsFriendSpectateOpen(uint level) { }

	// RVA: 0x5987E5C Offset: 0x5987E5C VA: 0x5987E5C
	public bool IsWorkshopFuncOpen() { }

	// RVA: 0x5987EDC Offset: 0x5987EDC VA: 0x5987EDC
	public bool IsTreasureBoxProbabilityFuncOpen() { }

	// RVA: 0x5987F3C Offset: 0x5987F3C VA: 0x5987F3C
	public bool IsInInGameBonusProbabilityFuncOpen() { }

	// RVA: 0x5987F9C Offset: 0x5987F9C VA: 0x5987F9C
	public bool IsHeroicMarkMasterFuncOpen() { }

	// RVA: 0x598801C Offset: 0x598801C VA: 0x598801C
	public bool IsGameBufCallSignFuncOpen() { }

	// RVA: 0x598809C Offset: 0x598809C VA: 0x598809C
	public bool IsFriendRoomMemberOpen() { }

	// RVA: 0x59880FC Offset: 0x59880FC VA: 0x59880FC
	public bool IsBRMultiKillOpen() { }

	// RVA: 0x598815C Offset: 0x598815C VA: 0x598815C
	public bool IsUGCCommentOpen() { }

	// RVA: 0x59881BC Offset: 0x59881BC VA: 0x59881BC
	public bool IsUGCMapFeedbackOpen() { }

	// RVA: 0x598821C Offset: 0x598821C VA: 0x598821C
	public bool IsJoinHackInfoNewOpen() { }

	// RVA: 0x598827C Offset: 0x598827C VA: 0x598827C
	public bool IsBannedBRTrioRank() { }

	// RVA: 0x59882DC Offset: 0x59882DC VA: 0x59882DC
	public bool IsDisplayBRScoreBoard() { }

	// RVA: 0x598833C Offset: 0x598833C VA: 0x598833C
	public bool IsSettingUploadOpen() { }

	// RVA: 0x598839C Offset: 0x598839C VA: 0x598839C
	public bool IsSettingDownloadOpen() { }

	// RVA: 0x59883FC Offset: 0x59883FC VA: 0x59883FC
	public bool IsBannedCSTrioRank() { }

	// RVA: 0x598845C Offset: 0x598845C VA: 0x598845C
	public bool IsWeaponPermanentOpen() { }

	// RVA: 0x59884BC Offset: 0x59884BC VA: 0x59884BC
	public bool IsSplashBannerDontShowOpen() { }

	// RVA: 0x598851C Offset: 0x598851C VA: 0x598851C
	public bool IsBirthIslandInteractionOpen() { }

	// RVA: 0x598857C Offset: 0x598857C VA: 0x598857C
	public bool IsHideSceneEditItem(uint prefabID) { }

	// RVA: 0x5988698 Offset: 0x5988698 VA: 0x5988698
	public bool IsHideUGCAPI(string apiName) { }

	// RVA: 0x5988788 Offset: 0x5988788 VA: 0x5988788
	public int GetUGCHalfWayJoinTimesSwitch() { }

	// RVA: 0x598882C Offset: 0x598882C VA: 0x598882C
	public bool IsEnableDetailedGroupPresence() { }

	// RVA: 0x59888AC Offset: 0x59888AC VA: 0x59888AC
	public bool IsUGCShowToken() { }

	// RVA: 0x59889D8 Offset: 0x59889D8 VA: 0x59889D8
	public bool IsMobileReplayHighlightMergeOpen() { }

	// RVA: 0x5988A38 Offset: 0x5988A38 VA: 0x5988A38
	public bool IsBuildOpen() { }

	// RVA: 0x5988AB8 Offset: 0x5988AB8 VA: 0x5988AB8
	public bool IsIOSReviewSupportSubscription() { }

	// RVA: 0x5988B38 Offset: 0x5988B38 VA: 0x5988B38
	public bool IsPetRestClosed() { }

	// RVA: 0x5988BB8 Offset: 0x5988BB8 VA: 0x5988BB8
	public bool IsLoadoutAutoSwitchOpen() { }

	// RVA: 0x5988C38 Offset: 0x5988C38 VA: 0x5988C38
	public bool IsForcePreferHotMapSwitchOpen() { }

	// RVA: 0x5988CB8 Offset: 0x5988CB8 VA: 0x5988CB8
	public bool IsNecessaryResPartialDownload() { }

	// RVA: 0x5988D38 Offset: 0x5988D38 VA: 0x5988D38
	public bool IsCSRankLoserMVPAddStarOpen() { }

	// RVA: 0x5988DB8 Offset: 0x5988DB8 VA: 0x5988DB8
	public bool IsResultOptOpenByGameMode(bool isSolo, uint gameMode) { }

	// RVA: 0x5988EE4 Offset: 0x5988EE4 VA: 0x5988EE4
	public bool IsCSRankScoreBoardShowStreakWins(bool isLocalTeam) { }

	// RVA: 0x5988F74 Offset: 0x5988F74 VA: 0x5988F74
	public bool IsOpenWinPassByMatchMode(JAOINJHFCPM matchMode, ref int OpenSeasonID) { }

	// RVA: 0x5989098 Offset: 0x5989098 VA: 0x5989098
	public bool IsOpenQuickNext(uint interfaceType, uint matchMode, uint gameMode, uint groupMode) { }

	// RVA: 0x59895A8 Offset: 0x59895A8 VA: 0x59895A8
	public bool IsCrossModeBounsOpen() { }

	// RVA: 0x5989608 Offset: 0x5989608 VA: 0x5989608
	public bool IsCrossModePresentationOpen() { }

	// RVA: 0x5989718 Offset: 0x5989718 VA: 0x5989718
	public bool IsShowBriefMatchResult() { }

	// RVA: 0x59897C8 Offset: 0x59897C8 VA: 0x59897C8
	public bool NeedShowFrontEndFictionDisclaimer() { }

	// RVA: 0x5989830 Offset: 0x5989830 VA: 0x5989830
	public bool NeedShowIngameFictionDisclaimer(uint gameMode) { }

	// RVA: 0x5989994 Offset: 0x5989994 VA: 0x5989994
	public bool IsUseCraftlandLocalizationLogo() { }

	// RVA: 0x59899F4 Offset: 0x59899F4 VA: 0x59899F4
	public bool IsUGCMatchMakingReturnToLobby() { }

	// RVA: 0x5989A54 Offset: 0x5989A54 VA: 0x5989A54
	public bool IsMediumFrameRateOpen() { }

	// RVA: 0x5986B4C Offset: 0x5986B4C VA: 0x5986B4C
	public void SetTCPBackgroundDetectiveTime() { }

	// RVA: 0x5989AB4 Offset: 0x5989AB4 VA: 0x5989AB4
	public bool GetCSBoardShowRank_PersonRank() { }

	// RVA: 0x5989B78 Offset: 0x5989B78 VA: 0x5989B78
	public void GetCSBoardShowRank_TeamRank(out bool showTeam, out bool byWeights, out int weight1, out int weight2, out int weight3, out int weight4) { }

	// RVA: 0x5989D44 Offset: 0x5989D44 VA: 0x5989D44
	public bool CanPopupCraftlandSubscribe() { }

	// RVA: 0x5989E38 Offset: 0x5989E38 VA: 0x5989E38
	public float GetRefuseSubscribeCraftlandCDTimeM() { }

	// RVA: 0x5989EDC Offset: 0x5989EDC VA: 0x5989EDC
	public bool GetDisplayLobbyCoinsEvoPass() { }

	// RVA: 0x5989FA8 Offset: 0x5989FA8 VA: 0x5989FA8
	public bool GetEvoPassOpen() { }

	// RVA: 0x598A028 Offset: 0x598A028 VA: 0x598A028
	public bool GetUGCBigMapAreaEditOpen() { }

	// RVA: 0x598A0A8 Offset: 0x598A0A8 VA: 0x598A0A8
	public int GetUGCParadiseEditOpenLevel() { }

	// RVA: 0x598A150 Offset: 0x598A150 VA: 0x598A150
	public bool GetWorkshopLobbyEntranceOpen() { }

	// RVA: 0x598A1D0 Offset: 0x598A1D0 VA: 0x598A1D0
	public bool GetSubscribeCraftlandUpdateOpen() { }

	// RVA: 0x598A250 Offset: 0x598A250 VA: 0x598A250
	public bool IsTestUGCTemplate(uint templateID) { }

	// RVA: 0x598A30C Offset: 0x598A30C VA: 0x598A30C
	public uint GetUGCTemplateLevelLimit() { }

	// RVA: 0x598A3BC Offset: 0x598A3BC VA: 0x598A3BC
	public int GetEvoPassDaysAheadForRenewalReminding() { }

	// RVA: 0x598A4C8 Offset: 0x598A4C8 VA: 0x598A4C8
	public bool IsUGCVipOpen() { }

	// RVA: 0x598A528 Offset: 0x598A528 VA: 0x598A528
	public List<uint> GetWorkshopValidTemplate() { }

	// RVA: 0x598A71C Offset: 0x598A71C VA: 0x598A71C
	public bool GetWorkshopCodeVisibleSwitch() { }

	// RVA: 0x598A7BC Offset: 0x598A7BC VA: 0x598A7BC
	public int GetBRLeaderBoardNewSortingRule() { }

	// RVA: 0x598A86C Offset: 0x598A86C VA: 0x598A86C
	public int GetCSLeaderBoardNewSortingRule() { }

	// RVA: 0x598A91C Offset: 0x598A91C VA: 0x598A91C
	public bool IsProfileCraftlandResident() { }

	// RVA: 0x598A99C Offset: 0x598A99C VA: 0x598A99C
	public ulong GetOB47NewbieRegisterTimeLimit() { }

	// RVA: 0x598AA38 Offset: 0x598AA38 VA: 0x598AA38
	public List<uint> GetInGameFullCameraModeGameModes() { }

	// RVA: 0x598AC68 Offset: 0x598AC68 VA: 0x598AC68
	public bool IsNewBeeRecFriendOpen() { }

	// RVA: 0x598ACC8 Offset: 0x598ACC8 VA: 0x598ACC8
	public uint GetRecPresetVersion() { }

	// RVA: 0x598AD70 Offset: 0x598AD70 VA: 0x598AD70
	public string GetUGCActivityEventTabNavigationContent() { }

	// RVA: 0x598AE24 Offset: 0x598AE24 VA: 0x598AE24
	public bool IsSocialHall3DOpen() { }

	// RVA: 0x598AEF8 Offset: 0x598AEF8 VA: 0x598AEF8
	public bool IsGameVoiceBalanceSwitchOpen() { }

	// RVA: 0x598B054 Offset: 0x598B054 VA: 0x598B054
	public void .ctor() { }
}
