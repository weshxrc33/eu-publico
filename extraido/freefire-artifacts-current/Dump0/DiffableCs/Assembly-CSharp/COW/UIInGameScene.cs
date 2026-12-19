// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIInGameScene : UICOWBaseScene // TypeDefIndex: 13645
{

	// Fields
	private UIHUDStationBattleTipController m_StationBattleTipController; // 0x120
	private UIHUDEighthOnBoardTipsController m_EighthOnBoardTips; // 0x128
	private UIHUDEighthCabinTopTipController m_EighthOnCabinTopTip; // 0x130
	private UIHUDEighthGeneralTipsController m_EighthGeneralTip; // 0x138
	private HUDTipsParams m_CacheHUDTipsParams; // 0x140
	private UIHUDEighthBottomTipController m_EighthBottomTip; // 0x148
	private uint m_EighthDelayShowEffectID; // 0x150
	private bool m_IsInLandWelcomeState; // 0x154
	private UIHUDEighthGiftTransferController m_EighthGiftTransferUI; // 0x158
	private UIHudEighthLandTopInfoController m_EighthTopHUD; // 0x160
	private UIHudEighthItemRewardController m_EighthItemRewardController; // 0x168
	private bool m_IsEighthLandWin; // 0x170
	private uint m_EighthLandGetinfiniteItemID; // 0x174
	protected UIHudIIVGPCursedEnergyEntranceController m_IIVGPEntranceCtrl; // 0x178
	protected UIHudIIVGPCursedEnergyMainController m_IIVGPMainCtrl; // 0x180
	protected UIHudIIVSkillDescTipController m_IIVGPSkillDescTipsCtrl; // 0x188
	protected UIHudIIVTempleDamageInfoController m_IIVTempleDamageInfoCtrl; // 0x190
	private UIHudIIVTempleDescTipController m_IIVTempleDescTipsCtrl; // 0x198
	private UIHUDIIV1v1TipController m_IIV1v1TipHUD; // 0x1A0
	private UIHudIIVFloatingLandTimerController m_IIVFloatingLandTimerCtrl; // 0x1A8
	private uint m_DelayHideUIHudIIVTempleDamageInfoId; // 0x1B0
	private GameObject m_IIV1v1ResultMask; // 0x1B8
	private UIHudPopupController m_LastPopupController; // 0x1C0
	private UIHudPopupController m_LastLowPopupController; // 0x1C8
	private UIHudCreditBehaviorPopupController m_LastCreditBeahviorPopupController; // 0x1D0
	protected readonly UIHudTweenTipsState m_TweenTipsState; // 0x1D8
	private UIHudReceiveRewardController m_ReceRewardController; // 0x1E0
	protected UIHudHGTweenTipsController m_HGTweenTipsController; // 0x1E8
	protected UIHudSnowSlideGrabRotateResultController m_SnowSlideRotateResultController; // 0x1F0
	protected UIHudMapThrowerTipsWithTeamIndexController m_MapThrowerTipsWithTeamIndexCtrl; // 0x1F8
	private UIHudBannerTweenTipsController m_BannerTweenTipsController; // 0x200
	private UIHudSpecialPopupController m_LastSpecialPopupController; // 0x208
	private UIHudDynamicInfoPopupController m_LastDynamicPopupController; // 0x210
	protected UIHudTeammatesInfoController m_TeamInfoUI; // 0x218
	protected UIHudFollowEmoteController m_FollowEmoteUI; // 0x220
	protected UIHudLoginAge18Controller m_LoginAge18Ctrl; // 0x228
	private UIAdminAbuseChatController m_AdminAbuseChatCtrl; // 0x230
	private bool m_LazyHudEmojiPending; // 0x238
	private UIHudAdminAbuseSkyAdminBarrageController m_AdminAbuseHudBarrageCtrl; // 0x240
	private bool m_AdminAbuseChatCreationPending; // 0x248
	private bool m_AdminAbuseHudBarrageCreationPending; // 0x249
	private int m_AdminAbuseHudBarrageEarliestFrame; // 0x24C
	private bool m_AdminAbuseUICreationInFlight; // 0x250
	private bool m_AdminAbuseUIClosed; // 0x251
	private bool m_AdminAbuseChatCompactSuppressed; // 0x252
	private bool m_AdminAbuseChatExpandPending; // 0x253
	private uint m_AdminAbuseUICreationGeneration; // 0x254
	private UIBaseScene.AsyncUICreationRequest m_AdminAbuseUICreation; // 0x258
	private UIHudSpeedRoyaleTeammatesInfoController m_SpeedRoyalTeamInfoUI; // 0x260
	protected UIHudEmotionController m_EmotionCtrl; // 0x268
	protected UIHudMessageController m_MessageCtrl; // 0x270
	protected UIHudVoiceToTextController m_VoiceToTextCtrl; // 0x278
	private UIHudRouletteChatController m_RouletteChatCtrl; // 0x280
	private UIHudRouletteMedkitController m_RouletteMedkitCtrl; // 0x288
	private UIHudRouletteMapThrowerController m_RouletteMapThrowerCtrl; // 0x290
	private UIHudRouletteGrenadeController m_RouletteGrenadeCtrl; // 0x298
	private UIHUDCenterUpTeammateTipsController m_CenterUpTeammateTipsController; // 0x2A0
	private UINotificationQueueScheduler m_BannerNotificationScheduler; // 0x2A8
	private readonly Dictionary<string, float> m_TipsNextAllowedTime; // 0x2B0
	private readonly HashSet<string> m_DisabledTipsKeys; // 0x2B8
	private List<UIHudActivityTweenTipsEntry> m_ActivityTweenTipsEntries; // 0x2C0
	private List<UIHudActivityTweenTips2Entry> m_ActivityTweenTips2Entries; // 0x2C8
	protected Dictionary<HMGPJFPFGNN, UIBaseController> m_PlayerNames; // 0x2D0
	protected Dictionary<HMGPJFPFGNN, UIBaseController> m_RoomOBFreeNames; // 0x2D8
	private Dictionary<HMGPJFPFGNN, UIBaseController> m_EnemyNames; // 0x2E0
	private EnemyHPHudManager m_EnemyHPHudMgr; // 0x2E8
	private UIHudKillCamSelfController m_KillCamSelfCtrl; // 0x2F0
	private Dictionary<HMGPJFPFGNN, UIHudChatBoxController> m_PlayerChats; // 0x2F8
	private Dictionary<HMGPJFPFGNN, UIHudJSGhostChatBoxController> m_JSGhostChats; // 0x300
	private Dictionary<HMGPJFPFGNN, UIHudJS_GPDeadGhostNameController> m_JSGhostNames; // 0x308
	private HashSet<HMGPJFPFGNN> m_JSGhostNameKeepIDs; // 0x310
	private List<LevelObjectJSGhost> m_JSGhostNameKeepGhosts; // 0x318
	private List<HMGPJFPFGNN> m_JSGhostNameRecycleIDs; // 0x320
	private Dictionary<HMGPJFPFGNN, ChatBox3D> m_PlayerChat3DBoxes; // 0x328
	private Dictionary<uint, UIBaseController> m_ObjectNames; // 0x330
	private Dictionary<HMGPJFPFGNN, UIHudNameRedEnvelopeOwnerController> m_RedEnvelopeOwners; // 0x338
	private Dictionary<HMGPJFPFGNN, UIHudEnermyPointController> m_BanActiveSkillPoints; // 0x340
	private Dictionary<HMGPJFPFGNN, UIHudEnermyPointController> m_SantinoDummyBombMarkbyEnemyPoints; // 0x348
	private Dictionary<HMGPJFPFGNN, UIHudRevengeInfoPointController> m_RevengeInfoPoints; // 0x350
	private Dictionary<HMGPJFPFGNN, UIHudItemMarkShowController> m_AssistantPosItemMarks; // 0x358
	private Dictionary<uint, UIHudRevivePointPosMarkController> m_RevivePointMarks; // 0x360
	private uint m_LandingFightProtectProgressTaskID; // 0x368
	private uint m_LandingFightProtectHintTaskID; // 0x36C
	private UIHudTutorialTaskInfoController m_TutorialTaskInfoCtrl; // 0x370
	private Dictionary<uint, UIHud2NBGPBloodMoonAirdropPosMarkController> m_BloodMoonAirdropMarks; // 0x378
	private Dictionary<uint, UIHudLockAirDropPosMarkController> m_AirDropMulPointMarks; // 0x380
	private Dictionary<HMGPJFPFGNN, UIHudLeaderBoardTitleController> m_OthersLeaderBoardTitleDict; // 0x388
	private DICMNNPIHPD m_ObserverAssistMgr; // 0x390
	protected UIHudHurtHintController m_UIHurtHint; // 0x398
	private Dictionary<HMGPJFPFGNN, UIHudLeaderBoardTitleController> m_LocalPlayerLeaderBoardTitleDict; // 0x3A0
	private Dictionary<HMGPJFPFGNN, UIHudBuffPanelFollowPlayerController> m_HudBuffPanelFollowPlayerCtrls; // 0x3A8
	private UIHudItemSearchMarkController m_HudItemSearchMark; // 0x3B0
	private UIHudItemMarkShowController m_HudEasterEggTelescopeSearchMark; // 0x3B8
	private Dictionary<HMGPJFPFGNN, List<UIHudItemMarkShowController>> m_HudUAVRevealMarks; // 0x3C0
	private Dictionary<HMGPJFPFGNN, uint> m_HudUAVRevealDelayCalls; // 0x3C8
	protected UIHudPVEAutoReviveController m_HudPVEReviveInfoCtrl; // 0x3D0
	protected UIHUDPlayerGodBarController m_HUDPlayerGodInfoCtrl; // 0x3D8
	private UIHudWhiteScreenController m_WhiteScreenCtrl; // 0x3E0
	private UIHudEnemyHypeLevelController m_HudEnemyHypeLevel; // 0x3E8
	protected UIHudMinimapController m_MiniMapCtrl; // 0x3F0
	protected UIHudMatchEndShowTimeControllerBase m_MatchEndShowTimeController; // 0x3F8
	protected UIHudHackerDetectedController m_HackerDetectedController; // 0x400
	protected UIBaseController m_LeaderboardController; // 0x408
	private UIHudGamePauseController m_GamePauseCtrl; // 0x410
	protected GameObject m_UIHudUserIDObject; // 0x418
	protected UIHudCSShopController m_CSShopController; // 0x420
	private UIHudCSShopMysteryBoxOpenController m_MysteryBoxOpenController; // 0x428
	protected UIHudBaseCSRoundResultController m_CSRoundResultController; // 0x430
	protected UIHudRoundTransitionController m_RoundTransitionController; // 0x438
	protected UIHudCSFactionController m_CSFactionController; // 0x440
	protected UIHudCSShopEntryController m_CSShopEntryCtrl; // 0x448
	protected UIHudCupMatchIntroController m_CupMatchEntryCtrl; // 0x450
	protected UIHudFPPCSMatchIntroController m_FPPCSMatchIntroController; // 0x458
	protected UIHudFPPPlayerEffectController m_FPPPlayerEffectController; // 0x460
	protected UIHudPresetPickEntranceController m_PresetPickEntranceCtrl; // 0x468
	protected UIHudPresetPickMainController m_PresetPickMainCtrl; // 0x470
	protected UIBigMapController m_BigMapCtrl; // 0x478
	private UInt128 m_PreSplitBomberMakerJoystickGroup; // 0x480
	private bool m_HasPreSplitBomberMakerJoystickGroup; // 0x490
	private UIHudNBCutSceneTipsController m_SplitBombCutsceneTipsCtrl; // 0x498
	protected UIHudCubicMapController m_CubicMapCtrl; // 0x4A0
	protected UIHudKillNotificationController m_KillNotiCtrl; // 0x4A8
	protected UIHudSafeZoneInfoController m_SafeZoneInfoCtrl; // 0x4B0
	protected UIHudSafeZoneMiniInfoController m_SafeZoneMiniInfoCtrl; // 0x4B8
	private uint m_SafeZoneInfoHiddenStates; // 0x4C0
	[CompilerGenerated]
	private Action<uint, bool> SafeZoneInfoVisibilityChanged; // 0x4C8
	private bool m_IsHEXBRLocalPlayerDead; // 0x4D0
	private bool m_IsHEXBRReviveCountdownVisible; // 0x4D1
	protected UIHudDirectionRulerController m_DirRulerCtrl; // 0x4D8
	private UIHudActionController m_HudActionCtrl; // 0x4E0
	private UIHudAceTeamController m_AceTeamCtrl; // 0x4E8
	private UIHudSwitchStropController m_HudSwitchStropCtrl; // 0x4F0
	private UIHudStropDashController m_HudStropDashCtrl; // 0x4F8
	protected UIHudCrouchController m_CrounchCtrl; // 0x500
	protected UIHudCreepController m_CreepCtrl; // 0x508
	protected UIHudJumpController m_JumpBtnCtrl; // 0x510
	protected UIHudUGCTakePhotoController m_TakePhotoCtrl; // 0x518
	protected UIHudAdminAbuseEntryController m_AdminAbuseEntryCtrl; // 0x520
	private UIHudAdminAbuseNamePlateController m_AdminAbuseAvatarNamePlateCtrl; // 0x528
	private UIHudAdminAbuseNamePlateController m_AdminAbusePlayerNamePlateCtrl; // 0x530
	protected UIHudAdminAbusePanelController m_AdminAbusePanelCtrl; // 0x538
	protected UIHudObEventEntryController m_ObEventEntryCtrl; // 0x540
	protected UIHudObGlobalEventPollEntryController m_ObEventGlobalPollEntryCtrl; // 0x548
	protected UIHudObGlobalEventPanelController m_ObEventGlobalPanelCtrl; // 0x550
	protected UIHudObLocallEventPanelController m_ObEventLocalPanelCtrl; // 0x558
	protected UIHudObGlobalEventPollController m_ObEventGlobalPollCtrl; // 0x560
	protected UIHudObGlobalEventActiveController m_ObEventGlobalActiveCtrl; // 0x568
	private UIHudTriggerDetailPopUpController m_EsportInfoCtrl; // 0x570
	public UIHudQuitController m_TestHudQuitController; // 0x578
	private UIHudEarnTokenPopController m_EarnTokenPopController; // 0x580
	private UIHudNIP26_GP_EarnTokenPopController m_NIPEarnTokenPopController; // 0x588
	private UIHudBeachBallGoalVFXController m_BeachBallGoalVFXController; // 0x590
	private UIHudAffixPopupController m_AffixPopController; // 0x598
	private UIHudAuroraInteractPopupController m_AuroraInteractPopController; // 0x5A0
	private UIHudCSCoinController m_CSCoinController; // 0x5A8
	protected UIHudCDNGuideDetailController m_CDNGuideDetailCtrl; // 0x5B0
	protected UIHudBRTutorialAgentPopWndController m_BRTutorialAgentGuideDetailCtrl; // 0x5B8
	private UIHudGetOffSlideController m_GetOffSlideCtrl; // 0x5C0
	private UIHudSlideSwitchMoveController m_SlideSwitchMoveCtrl; // 0x5C8
	private UIHudGetBuffController m_BossOniGetBuffController; // 0x5D0
	private Dictionary<UIBaseController, string> m_SpecialHudUsingOtherConfigDict; // 0x5D8
	protected UIHudSignalController m_UIHudSignalController; // 0x5E0
	protected UIHudItemRequsetBtnController m_UIHudItemRequsetBtnController; // 0x5E8
	protected UIHudItemMarkPlayerDeadBtnController m_UIHudItemMarkPlayerDeadBtnController; // 0x5F0
	protected UIHudObserverReviveMissionController m_UIHudObserverReviveMissionController; // 0x5F8
	protected UIHudMissionMachineInfoController m_MissionMachineInfoController; // 0x600
	protected UIHudRevivePointActionBtnController m_RevivePointActionBtnController; // 0x608
	protected UIHypercrateDistanceInfoController m_HypercrateDistanceInfoController; // 0x610
	protected UIHudLuckyDrawBoxController m_LuckyDrawBoxController; // 0x618
	protected UIHudSeafoodLittleGirlGameController m_SeafoodLittleGirlController; // 0x620
	protected UIInGameBattleBoardController m_BattleBoardController; // 0x628
	private ResourceID m_BattleBoardResID; // 0x630
	private ResourceID m_PendingBattleBoardResID; // 0x634
	private uint m_BattleBoardLoadTicket; // 0x638
	private uint m_BattleBoardRequestTicket; // 0x63C
	private uint m_HideBattleBoardDelayCallID; // 0x640
	private UIHudTokenController m_TokenCtrl; // 0x648
	protected UIHudCombineWeaponController m_CombineWeaponController; // 0x650
	protected UIHudSwitchWeaponCombineController m_SwitchWeaponCombineController; // 0x658
	protected UIBaseController m_AbandonLifeCDController; // 0x660
	protected UIHudSwimmingSurfController m_SwimmingSurfController; // 0x668
	protected UIHudWLSnowSlidePlayerStatsController m_SnowSlidePlayerStatsController; // 0x670
	protected UIBaseController m_CallForReviveController; // 0x678
	private const int HighFreqPanelSelfIntervalFrame = 1;
	private InGameNotificationManager m_InGameNotificationManager; // 0x680
	protected bool mLoadingMaskClosed; // 0x688
	private Dictionary<string, UIBaseController> m_SpectatorTargetHudList; // 0x690
	[CompilerGenerated]
	private bool <IsPlayingFlightOpeningAnim>k__BackingField; // 0x698
	private bool m_IngameShopVisble; // 0x699
	private bool m_IngameAirDropShopVisble; // 0x69A
	private bool m_IngamePersonalShopVisble; // 0x69B
	private bool m_IngamePersonalShopUpgradeVisble; // 0x69C
	private uint m_SupplementShopStationBeforeRevive; // 0x6A0
	private GameObject m_VFXTeleportDoorBlackMask; // 0x6A8
	private List<GameObject> m_staticTopRightObjList; // 0x6B0
	protected bool m_IsKillCamReCreatedScene; // 0x6B8
	protected UIHudWeaponInfoController m_HudWeaponInfoController; // 0x6C0
	protected UIHudWeaponSwitchController m_HudWeaponSwitchController; // 0x6C8
	protected UIHudWeaponInfoUpgradeController m_HudWeaponInfoUpgradeController; // 0x6D0
	private UIHudAssistantTextController m_HudAssistantTextController; // 0x6D8
	protected UIHudPickupListControllerV2 m_HudPickUpListControllerV2; // 0x6E0
	protected UIEquipSetSelectionController m_UIEquipSetSelectionController; // 0x6E8
	private UIHudItemMarkGridWndController m_HudItemMarkGridWndController; // 0x6F0
	private UIHudRangeShopController m_HudRangeShopController; // 0x6F8
	private UIHudCatagoryRangeShopController m_HudCatagoryRangeShopController; // 0x700
	private UIHudPortalMaskController m_HudPortalMaskController; // 0x708
	private UIHudFriendAddController m_HudFriendAddController; // 0x710
	private HMGPJFPFGNN m_TeamFlightFriendAddHudPlayerId; // 0x718
	private HashSet<HMGPJFPFGNN> m_TeamFlightFriendAddHudShownPlayerIds; // 0x730
	private UIHudHighlightTargetPlayerController m_HighlightTargetPlayerController; // 0x738
	private UIHudCommonChooseBoxController m_HudFriendInviteController; // 0x740
	private UIHudDriftBottleAddFriendController m_HudDriftBottleAddFriend; // 0x748
	private UIHudTrainingConfirmController m_TrainingConfirmCtrl; // 0x750
	private UIHudAuxFireController m_AuxfireCtrl; // 0x758
	private UIHudSwapWeaponQuickController m_SweapWeaponQuickController; // 0x760
	protected UIHudReloadBtnController m_ReloadBtnController; // 0x768
	protected UIHudTriggerGrenadeController m_TriggerGrenadeCtrl; // 0x770
	protected UIHudGrenadeAndCancleParentController m_GrenadeAndCancleParentController; // 0x778
	protected UIHudPreparationTimerController m_PrepareCtrl; // 0x780
	protected UIHudRescureController m_RescureCtrl; // 0x788
	protected UIHudCrosshairsController m_CrossHairCtrl; // 0x790
	protected UIHudCrosshairsOBController m_CrosshairOBCtrl; // 0x798
	protected UIHudExecuteController m_ExecuteCtrl; // 0x7A0
	protected UIHudFireController m_FireController; // 0x7A8
	protected UIHudPlayerRemainingInfoController m_PlayerRemainingInfoCtrl; // 0x7B0
	protected UIHudTrainingScoreEntranceController m_TrainingScoreEntranceCtrl; // 0x7B8
	protected UIHudSettingController m_HudSettingCtrl; // 0x7C0
	protected UIHud2TeamsTimeScoreController m_UIHud2TeamsTimeScoreController; // 0x7C8
	public bool HasOpenMatchResultUI; // 0x7D0
	public InGameMutiTipsManager m_MutiTipsManager; // 0x7D8
	protected UIHudInGameChatController m_UIHudInGameChatController; // 0x7E0
	private UIHudCSMatchInfoController m_CSMatchInfoInfoCtrl; // 0x7E8
	private UIKeyActionSettingController m_KeyActionSettingCtrl; // 0x7F0
	private UIHudHardwareInputGuideController m_HardwareInputGuideController; // 0x7F8
	protected UIBaseController m_InGameShopCtrl; // 0x800
	protected UIBaseController m_InGameAirDropShopCtrl; // 0x808
	protected UIBaseController m_InGamePersonalShopCtrl; // 0x810
	protected UIBaseController m_InGamePersonalShopUpgradeCtrl; // 0x818
	private UIHudSupplementShopController m_SupplementShopCtrl; // 0x820
	private UIHudPickupProbeController m_PickupProbeCtrl; // 0x828
	protected UIBaseController m_CurGameShopCtrl; // 0x830
	protected UIHudReviveSelectController m_ReviveSelectController; // 0x838
	protected UIHUDReviveSelectOnRevivePointController m_ReviveSelectOnRevivePointController; // 0x840
	protected UIHudChatBtnController m_ChatBtnController; // 0x848
	protected UIHudInGameBountyBoxShopController m_InGameBountyBoxShopCtrl; // 0x850
	private UIHudCSRoundBonusInfoController m_CSRoundBonusInfoCtrl; // 0x858
	private bool m_NeedShowCSRoundBonusInfo; // 0x860
	private uint m_HideCSRoundBonusInfoDelayCall; // 0x864
	private bool m_IsMatchEendShow; // 0x868
	private UIHudUseRescureZoneProcessController m_UseRescureZoneProcess; // 0x870
	private UIHudFullScreenEffectController m_FullScreenEffect; // 0x878
	private UIHudBossHalloweenHpController m_HalloweenBossHp; // 0x880
	private UIHudPumpkinBossHPController m_PumpkinBossHp; // 0x888
	private UIHudReconnectTipsController m_ReconnectTipsController; // 0x890
	private UIHudLockAirDropInfoController m_LockAirDropInfo; // 0x898
	private UIHudLvObjInteractAreaInfo m_LeveLobjInteractAreaInfo; // 0x8A0
	private UIHudInfiniteAirDropInfoController m_InfiniteAirDropInfo; // 0x8A8
	private UIHudBotAgentMaskController m_BotAgentMask; // 0x8B0
	private UIHudAirdropWeaponMarkController m_AirdropWeaponMark; // 0x8B8
	private bool m_IsFFWSShowEnvWeather; // 0x8C0
	private int m_WeaponPowerDepth; // 0x8C4
	private UIInGameScene.EMapStateType m_MapState; // 0x8C8
	public readonly Vector3 fixedAuxFireButtonPox; // 0x8CC
	protected Transform m_UiHudPanelDynamic; // 0x8D8
	protected UIPanel m_UIHudPanelDynamicUIPanel; // 0x8E0
	protected Transform m_UiHudPanelStatic; // 0x8E8
	protected UIPanel m_UIHudPanelStaticUIPanel; // 0x8F0
	private UIElitePassTopPlayerLeftWingController m_LeftWingCtrl; // 0x8F8
	private UIElitePassTopPlayerRightWingController m_RightWingCtrl; // 0x900
	private UIElitePassIngameHudRankingController m_EPHudRankingCtrl; // 0x908
	private UIHudWaitingThumbUpController m_HudWaitingThumbUpCtrl; // 0x910
	private UIHudJetFlyController m_JetFlyCtrl; // 0x918
	private UIHudJetFlyUpController m_JetFlyUpCtrl; // 0x920
	private UIHudJetFlyDownController m_JetFlyDownCtrl; // 0x928
	protected UIHudSpeedupAreaController m_SpeedUpCtrl; // 0x930
	protected UIHudSightController m_SightCtrl; // 0x938
	private UIHudWeaponExpansionAbilityController m_WeaponExpansionAbilityCtrl; // 0x940
	protected UIHudActiveSkillController m_ActiveSkillBtn1; // 0x948
	protected UIHudActiveSkillController m_ActiveSkillBtn2; // 0x950
	protected UIHudTechDeviceBtnController m_TechDeviceBtn; // 0x958
	protected UIHudSnowSlideEnergyBarController m_SnowSlideEnergyBarCtrl; // 0x960
	protected UIHudActiveSkillPerksChooseController m_ActiveSkillPerksChooseCtrl; // 0x968
	protected UIHudSkillMightyUpgradeController m_SkillMightyUpgradeCtrl; // 0x970
	private bool m_HasCachedSkillMightyChooseResources; // 0x978
	protected UIHudGameVoiceController m_GameVoiceCtrl; // 0x980
	protected UIHudMicroPhoneMuteController m_micMuteCtrl; // 0x988
	protected UINewGroupMemberVoiceInfoController m_VoiceMicCtrl; // 0x990
	private Coroutine m_OpenMatchResultCor; // 0x998
	protected UIHudMovingJoystickController m_MoveJoyStickCtrl; // 0x9A0
	private UIHudBeHintedController m_HintedCtrl; // 0x9A8
	protected UIHudPlayerStatsController m_PlayerStatsCtrl; // 0x9B0
	private UIHUDHEXBRProgressController m_HEXBRProgressCtrl; // 0x9B8
	private UIHUDHexMainButtonController m_HEXBRMainButtonCtrl; // 0x9C0
	private UIHUDHEXBRBuildPanelController m_HEXBRBuildPanelCtrl; // 0x9C8
	private UIHUDHEXBRBonusPanelController m_HEXBRBonusPanelCtrl; // 0x9D0
	protected UIHudPlayerSkillBuffController m_PlayerSkillBuffCtrl; // 0x9D8
	protected UIHudPlayerArmorStatsController m_PlayerArmorStatsCtrl; // 0x9E0
	protected UIHudPassiveDevieInfoController m_PassiveDeviceInfoCtrl; // 0x9E8
	protected UIHUDPVEGameCountdownController m_TrainingEndCountDownCtrl; // 0x9F0
	protected UIHudCommonPregameTimeTipController m_UIHudCommonPregameTimeTipController; // 0x9F8
	protected UIHudGameMissionEffectController m_GameMissionEffectController; // 0xA00
	protected UIHudGameMissionInfoController m_GameMissionInfoController; // 0xA08
	private UGCInfectionChangePanelController m_UGCInfectionChangePanelController; // 0xA10
	private UIHUDUGC_IdentityGuideController m_UGCInfectionStrongerGuideController; // 0xA18
	private const string InfectionStrongerToturial = "InfectionStronggerToturial_";
	private GameObject m_UGCInfectionZombieShowVFX; // 0xA20
	private uint m_InfectionVFXDelayCall; // 0xA28
	private GameObject m_HudNoobPopup; // 0xA30
	private bool m_HadBasicPopShow; // 0xA38
	private Func<Collider, bool> m_PhysicsCheckIgnoreWeaponShile; // 0xA40
	private bool m_LocalPlayerAdded; // 0xA48
	private bool m_PreloadLoaded; // 0xA49
	private ResourceID m_CurPlayingOpeningSound; // 0xA4C
	private bool m_PauseUIOpened; // 0xA50
	private bool m_DisablePopTip; // 0xA51
	private GCEGLGCHBEG m_BuffHUDDataManager; // 0xA58
	[CompilerGenerated]
	private bool <IsUsingStackKillNotification>k__BackingField; // 0xA60
	private bool m_CanQuitGame; // 0xA61
	private UIHudAvatarAttributeBagController avatarBagCtrl; // 0xA68
	private UIHudInventoryController bagctrl; // 0xA70
	private UIHudHippoCrisisEquipmentContainerController m_HippoCrisisBagctrl; // 0xA78
	private UIHudAvatarAttributeBagTabController bagTab; // 0xA80
	public UIHudInventoryEntryController inventryctrl; // 0xA88
	protected readonly List<UIHudGrenadeBtnController> m_GrenadeBtnControllers; // 0xA90
	private Dictionary<int, uint> m_ItemBuffDict; // 0xA98
	private UIHudToxicBehaviorWarningWndController m_ToxicBehaviorWarningWndController; // 0xAA0
	protected UIHudQuickUseMedkitController m_UIHudQuickUseMedkitController; // 0xAA8
	public UIMatchMakingManager MatchMakingManager; // 0xAB0
	protected UIHudEmotionEntryController m_UIEmotionBtnController; // 0xAB8
	protected UIHudQuickChatContainerController m_UIHudQuickChatContainerController; // 0xAC0
	protected UIHudQuickChatThumbNodeController m_UIHudQuickChatThumbNodeController; // 0xAC8
	private UIHudCancelRemoteRescueController m_UIHudCancelRemoteRescueController; // 0xAD0
	private UIHudCSDualActiveSkillPopWndController m_ChooseSkillCtrl; // 0xAD8
	private UIHudClanWarMiniBoardController m_ClanWarMiniBoardCtrl; // 0xAE0
	private GameGlobalMissionKingVFX m_GameGlobalMissionKingVFX; // 0xAE8
	private uint m_GameGlobalMissionKingVFXHolder; // 0xAF0
	protected UIHudInventoryExchangeController m_UIHudInventoryExchangeController; // 0xAF8
	protected UIHudInventoryExchangeController m_UIHudInventoryExchangeInBagController; // 0xB00
	private UIHudBooyahBountyRankingStatueDeployedNotificationController m_RankingStatueDeployedNotificationCtrl; // 0xB08
	protected UIHudFPPInspectionController m_FPPInspectionController; // 0xB10
	protected UIHudReplayCtrlController m_UIHudReplayCtrlController; // 0xB18
	private List<UIHudCommonChooseBoxController> m_InGameGroupInviteOrJoinRequestBoxes; // 0xB20
	private const int MAX_NUM_INGAME_GROUPINVAITE_OR_GROUPJOINREQUEST = 3;
	private List<MessageInviteChooseBoxData> m_InGameGroupInviteOrJoinRequestDataList; // 0xB28
	private List<uint> m_InGameGroupInviteOrJoinRequestDataDelayCallId; // 0xB30
	private bool m_GroupInviteOrJoinRequestBlock; // 0xB38
	private bool m_IgnoreGroupInviteInGame; // 0xB39
	private bool m_IgnoreGroupJoinRequestInGame; // 0xB3A
	public bool CurNewInviteIsFriendInvite; // 0xB3B
	public bool CurHasNewFriendInvite; // 0xB3C
	public bool ShowChatBtnTips; // 0xB3D
	public bool SocialInviteRedDotShow; // 0xB3E
	private GroupInviteNtf m_InGameGroupInviteNtf; // 0xB40
	private UIRematchInvitePopupController m_CurRematchInvitePopupController; // 0xB48
	private readonly EntityVisualEffectManager m_VisualEffectManager; // 0xB50
	private bool mEnterGameEventLogSent; // 0xB58
	protected Action m_ActionOnLoadingMaskClosed; // 0xB60
	private bool m_IsReconnect; // 0xB68
	private UIHudSFRoleplaySummonerActionController m_SFRoleplaySummonerActionCtrl; // 0xB70
	private UIHudTreasuryUpgradeBtnController m_TreasuryUpgradeBtnCtrl; // 0xB78
	private UIHudLuckyDrawBoxBuyBtnController m_LuckyDrawBoxBuyBtnCtrl; // 0xB80
	private UIHudGB_GPKickBallBtnController m_GB_GPKickBallBtnCtrl; // 0xB88
	private UIHudBlackHoleRequestController m_BlackHoleRequestCtrl; // 0xB90
	private UIHudGetOnVehicleAsDriverController m_VehicleGetOnAsDriverCtrl; // 0xB98
	private UIHudGetOnVehicleAsPassengerController m_VehicleGetOnAsPassengerCtrl; // 0xBA0
	private UIHudVehicleHornController m_VehicleHornCtrl; // 0xBA8
	private UIBaseController m_VehicleTurnLeftCtrl; // 0xBB0
	private UIBaseController m_VehicleTurnRightCtrl; // 0xBB8
	private UIBaseController m_VehicleAcceleratorCtrl; // 0xBC0
	private UIBaseController m_VehicleBrakeCtrl; // 0xBC8
	private UIBaseController m_VehicleStatsCtrl; // 0xBD0
	private UIHudBRVehicleAutoDrive m_VehicleBRAutoDrive; // 0xBD8
	private UIHudGetOffVehicleController m_VehicleGetOffCtrl; // 0xBE0
	private UIHudVehicleBrakeController m_HorseBrakeCtrl; // 0xBE8
	private UIHudVehicleOverdriveController m_VehicleOverdriveCtrl; // 0xBF0
	private UIHudVehicleOverdriveSingleHandController m_VehicleOverdriveSingleHandCtrl; // 0xBF8
	private UIHudJS_GPSwitchInDeadGhostController m_JSGPSwitchInDeadGhostCtrl; // 0xC00
	private UIHudJS_GPSwitchOutDeadGhostController m_JSGPSwitchOutDeadGhostCtrl; // 0xC08
	private UIHudJSGPGhostFollowBtnController m_JSGPGhostFollowBtnCtrl; // 0xC10
	private UIHudJSGhostFireController m_JSGhostFireCtrl; // 0xC18
	private UIHudJSGhostAnimController m_JSGhostAnimCtrl; // 0xC20
	private UIHudJSGPGhostRangeAlertController m_JSGPGhostRangeAlertCtrl; // 0xC28
	protected UIHudObserverProfileController m_ObserverProfileCtrl; // 0xC30
	private UIHUDAIChatParentController m_AIChatParentCtrl; // 0xC38
	public UIHudSwitchObserverController m_ObserverSwitchCtrl; // 0xC40
	private UIHudKillCamEntryController m_KillCamEntryCtrl; // 0xC48
	private UIHudReviveBubbleController m_ReviveCardBubbleCtrl; // 0xC50
	private UIHudItemInfosController m_HudItemInfosCtrl; // 0xC58
	private bool m_OpenObserverHudOnSceneLoaded; // 0xC60
	private IEnumerator m_ForceSkipCoroutine; // 0xC68
	private UIHudPOIMissionInfoController m_POIMissionInfoCtrl; // 0xC70
	private UIHudPOIMissionTips2Controller m_POIMissionTips2Ctrl; // 0xC78
	private UIHudPOIMissionProgressController m_POIMissionProgressCtrl; // 0xC80
	private UIHudLocalPlayerKilledController m_BeKilledCtrl; // 0xC88
	private UIHudDeadDetailController m_DeadDetailCtrl; // 0xC90
	private Vector3 m_OBCountLocalPos; // 0xC98
	private UIHudUGCSocialController m_UGCSocialCtrl; // 0xCA8
	private EventDispatcher m_UGCSocialEventDispatcher; // 0xCB0
	private UIHudUGCLobbyContainerController m_UGCLobbyContainerCtrl; // 0xCB8
	private UIHUDUGC_InGameFeedbackController m_MapInteractionUICtrl; // 0xCC0
	protected UIHudTargetPlayerInfoBtnController m_TargetPlayerInfoBtn; // 0xCC8
	private bool m_FictionDisclaimerPlayed; // 0xCD0
	private UIHudLoadoutSupportController loadoutSupportCtrl; // 0xCD8
	private UIHudReinforcedAnvilForBRController m_ReinforcedanvilCtrl; // 0xCE0
	private bool m_DirverFireHudOpened; // 0xCE8
	private bool m_PassengerSkillHudOpened; // 0xCE9
	public static UIRoot UIRootStatic; // 0x0
	public static UIRoot UIRootDynamic; // 0x8
	private float mLastLagHintPopupTime; // 0xCEC
	private const string AdminAbuseCompactHudConfigName = "HudQuickChatContainer";
	private UIHudMapThrowerUseBtnController m_MapThrowerUseBtnCtrl; // 0xCF0
	private Dictionary<string, JDBIDJCMODP> m_EffectTargets; // 0xCF8
	private UIHudTechBuildOpenController m_TechBuildOpenCtrl; // 0xD00
	private UIHUDEighthCSTrainTipsController m_EighthCSTrainTipsCtrl; // 0xD08
	private UIHudCameraInGameController m_CameraInGameCtrl; // 0xD10
	private UIHudCameraEntryController m_CameraEntryCtrl; // 0xD18
	private UIPanel m_UIHudCameraInGamePanel; // 0xD20
	private float m_CameraModeSettingAlpha; // 0xD28
	[CompilerGenerated]
	private bool <BLastEnteredTriggerWithHud>k__BackingField; // 0xD2C
	private UIHudLoadoutFeedBackTipsController m_HudLoadoutFeedBackTipsCtrl; // 0xD30
	private readonly QuickChatVoicePlayer m_QuickChatVoice; // 0xD38
	private UIHudAdminAbuseGamePlayKillEventBottomtipsController m_HudAdminAbuseKillEventBottomtipsCtrl; // 0xD40
	private Dictionary<Vehicle, UIHudVehiclePosController> m_VehiclePositions; // 0xD48
	private Dictionary<Entity, UIHudVehicleAsMissileTargetControllerBase> m_VehicleTargets; // 0xD50
	private UIHudLockedWarningController m_LockedWarningController; // 0xD58
	private Dictionary<HMGPJFPFGNN, UIBaseController> m_IdentityHud; // 0xD60
	private Dictionary<HMGPJFPFGNN, UIBaseController> m_InfectionHPHud; // 0xD68
	protected bool mJoinMatchFinished; // 0xD70
	private bool m_IsProcessedPreLoad; // 0xD71
	private uint m_ShowCSShopDelay; // 0xD74
	private uint m_HideCSShopDelayCallID; // 0xD78
	private HashSet<float> m_DelayShowCSShopTimes; // 0xD80
	private UIHud_QTE_UnFreezeController m_QTEUnFreezeCtrl; // 0xD88
	private bool IsHideAllUIByQTE; // 0xD90
	private ushort m_HEXCSOpenedShopRound; // 0xD92
	private float m_CSShopCloseTime; // 0xD94
	private CEPHHKLOMAI m_CSMatchPhase; // 0xD98
	private IEnumerator m_ShowCSItemGeneratorCO; // 0xDA0
	private HashSet<long> m_FightingEffectPlayed; // 0xDA8
	private bool m_IsShowLobbyContainer; // 0xDB0
	private int m_CachedOpenBriefBoxTime; // 0xDB4
	private uint delayCallId; // 0xDB8
	private UIBaseController m_GlobalMissionAffixTutorialController; // 0xDC0
	private Dictionary<Type, Queue<UIBaseController>> m_InGameUIPoolDic; // 0xDC8
	private IEnumerator m_PreInstantHudCoroutine; // 0xDD0
	private UIHUDCommonEquipSetSelectionController m_CommonEquipSetSelectionCtrl; // 0xDD8
	private UIHUDEquipUnlockLevelController m_EquipUnlockLevelController; // 0xDE0
	private UIHUDTeamKillController m_TeamKillController; // 0xDE8
	public UIHUDPlayerAttributeUpController m_AttributeUpController; // 0xDF0
	private bool m_HasOpenHudBeginFight; // 0xDF8
	private EnterPhotographModeController m_EnterPhotographModeController; // 0xE00
	private PhotographModeController m_PhotographModeController; // 0xE08
	private UIHUDPhotographEmoteController m_PhotographEmoteController; // 0xE10
	public LevelPhotograph CurrentLevelPhoto; // 0xE18
	private UInt128 preEnterPhotographModeUIGroup; // 0xE20
	public bool m_TeamParachuteShowState; // 0xE30
	private UIHUDTeamParachuteActionController m_TeamParachuteController; // 0xE38
	private UIHudGetOffTeamFlightController m_TeamFlightOffController; // 0xE40
	private UIHUDCenterUpTitleController m_CenterUpTitleController; // 0xE48
	private UIHUDAirTransporterNameController m_TransporterNameController; // 0xE50
	private UIHudCommonBottomTipsController m_CommonBottomTipsCtrl; // 0xE58
	private UIHudSafezonePosMarkController m_SafezonePosMarkCtrl; // 0xE60
	private UIHudPresetController m_PresetCtrl; // 0xE68
	private UIHudPresetEntryController m_PresetEntryCtrl; // 0xE70
	public const string EnvWeatherSA_GP = "SA_GP";
	public bool InBrOpeningCutScene; // 0xE78
	private GameObject m_BRChangePhaseCutSceneShowMaskIn; // 0xE80
	private UIHudSwingActionController swingCtrl; // 0xE88
	private UIHudTowActionController towCtrl; // 0xE90
	private uint m_RestrictedAreaScreenEffectId; // 0xE98
	private UIHudBattleLevelSelectBuildPopupWndController m_BattleLevelSelectBuildPopupCtrl; // 0xEA0
	private UIHudBattleLevelDetailTipsPopupWndController m_BattleLevelDetailTipsAboveTeamScoreBoard; // 0xEA8
	private UIHudDragonEnterController DragonEnterCtrl; // 0xEB0
	private UIHudLoadingDragonController DragonLoadingCtrl; // 0xEB8
	private UIHudTaskTimerController DragonTaskTimer; // 0xEC0
	private UIHudDragonResultController DragonResultCtrl; // 0xEC8
	private Dictionary<HMGPJFPFGNN, UIHUDHGEliteHPController> m_EliteHpMap; // 0xED0
	private Queue<UIHUDHGEliteHPController> m_UnusedEliteHPCtrls; // 0xED8
	private UIHudWL25GPCabinTopTipController m_WinterLand25CabinTopTip; // 0xEE0
	private UIHUDVBadgeBroadcastCabinTopTipController m_VBadgeCabinBroadcast; // 0xEE8
	private uint m_CommonCabinTopTipVisualEffectId; // 0xEF0
	private HashSet<HMGPJFPFGNN> m_ForbidQuickChatMap; // 0xEF8
	private UIHudReviveFlyingPetAimTargetController m_ReviveFlyingPetAimTargetController; // 0xF00
	private UIHudElectricGirlAimTargetController m_ElectricGirlAimTargetController; // 0xF08
	private UIHudTeleportKnockDownResultController m_TeleportKnockDownScanResultUI; // 0xF10
	private UIHudAuroraBoySkillController m_AuroraBoySkillCtrl; // 0xF18
	private IMiniMapInZoneStateUI m_MiniMapInZoneStateUI; // 0xF20
	private uint m_LocalPlayerTeamGoalCurSelectId; // 0xF28
	private float m_TeamGoalClickTime; // 0xF2C
	private const float m_TeamGoalClickCD = 0.7;
	private bool m_IsShowSelectUIFX; // 0xF30
	private MCOMPNIAHBO m_CSRoundResultRes; // 0xF38
	private uint m_SelectId; // 0xF40
	private uint m_LastSelectId; // 0xF44
	private uint m_SelectItemDelayCallID; // 0xF48
	private const float m_SelectItemDelayCallTime = 2;
	private uint m_NBSkyReviveVFXID; // 0xF4C
	private Dictionary<uint, List<Vector3>> m_TeamGoalPathDict; // 0xF50
	private List<uint> m_TrArrowAttachedUniqueIDList; // 0xF58
	private UIHudCSEnemyMarkController m_LocalPlayerEnemyMarkCtrl; // 0xF60
	private readonly Dictionary<HMGPJFPFGNN, UIInGameScene.PendingAdminAbuseHud> m_PendingAdminAbuseHuds; // 0xF68
	private UIHudCSRoundMVPController m_LocalPlayerCSRoundMVPCtrl; // 0xF70
	private uint m_RestoreFirstCSHonorDelayID; // 0xF78
	private HMGPJFPFGNN m_FirstCSHonorPlayerID; // 0xF80
	private UIHudSeafoodGlassBridgeBuffController m_LocalPlayerSeafoodGlassBridgeBuffCtrl; // 0xF98
	public bool ShowNewbieCSShopEntryGuide; // 0xFA0
	public bool ShowNewbieCSShopDragUpGuide; // 0xFA1
	public bool ShowNewbieCSShopPurchaseGuide; // 0xFA2
	public string CS_VEST_GUIDE_SHOP_ENTRY; // 0xFA8
	public string CS_VEST_GUIDE_SHOP_DRAG_UP; // 0xFB0
	public string CS_VEST_GUIDE_SHOP_PURCHASE; // 0xFB8
	private UIHudTechBuildPointSelectionPopupWndController m_TechBuildPointSelectionPopupCtrl; // 0xFC0
	private UIHudSFRoleplaySelectPopupWndController m_SFRoleplaySelectPopupWnd; // 0xFC8
	private UIHudSFRoleplaySelectPopupWndController m_SFRoleCabinRolePopupwnd; // 0xFD0
	private UIHudSFRoleplayRoleEnergyController m_SFRoleplayRoleEnergyCtrl; // 0xFD8
	private UIHudSFRoleplayRoleTitleController m_RoleTitleCtrl; // 0xFE0
	private UIHudSFRoleplayNoRoleTipsController m_NoRoleTipsCtrl; // 0xFE8
	private UIHUDTeamGatherInfoController m_TeamGatherInfoController; // 0xFF0
	private UIHudPocketReviveSelectPopupWndController m_PocketReviveSelectPopupWndCtrl; // 0xFF8
	private UIHudReviveCardBubbleTipsController m_ReviveCardBubbleTipsController; // 0x1000
	private UIHudGB_GPGulagTipsController m_GulagTipsCtrl; // 0x1008
	private UIHudGB_GPGulagTimeController m_GulagTimeCtrl; // 0x1010
	private UIHudGB_GPGulagResultController m_GulagResultCtrl; // 0x1018
	public float GulagCurPhaseEndTime; // 0x1020
	private UIPunishKillNotificationItemController m_PunishKillNotificationCtrl; // 0x1028
	private UIHudSuperEmoteController m_HudSuperEmoteCtrl; // 0x1030
	private UIHudSuperEmoteLikeController m_HudSuperEmoteLikeCtrl; // 0x1038
	private UIHudFollowEmoteCancelBtnController m_HudFollowEmoteCancelCtrl; // 0x1040
	private UIHudCommonTipsInRightPosController m_CommonTipsInRightPosCtrl; // 0x1048
	private readonly Dictionary<uint, UIHudWL26_GPOccupyAirdropPosMarkController> m_WL26_GPOccupyAirdropPosMarks; // 0x1050
	private bool m_WL26_GPOccupyAirdropPosMarksReady; // 0x1058
	private bool m_WL26_GPHudOpenPointReached; // 0x1059
	private bool m_WL26_GPHudOpened; // 0x105A
	private Dictionary<uint, UIHudReviveBoxPosMarkController> m_HudReviveBoxPosMarkCtrls; // 0x1060
	private Dictionary<uint, UIHudDreamlandBoyPetHPController> m_HudDreamlandBoyPetHPCtrls; // 0x1068
	private Dictionary<uint, UIHudScout3PHPController> m_HudScout3PHPCtrls; // 0x1070
	private Dictionary<uint, UIHudFollowSpaceShieldForceDownHPController> m_HudFollowSpaceShieldForceDownHPCtrls; // 0x1078
	private Dictionary<uint, UIHudCommonDistanceController> m_HudFlightBubbleDistanceCtrls; // 0x1080
	private Dictionary<uint, UIBaseController> m_HudUAVHPCtrls; // 0x1088
	private UIHudSFRoleplayCabinRoleNotificationController m_HudSFRoleplayCabinRoleNotificationCtrl; // 0x1090
	private bool m_HasHudSFRoleplayCabinRoleNotificationShow; // 0x1098
	private List<UIHudAutoAbsorbAimTargetController> m_HudAutoAbsorbAimTargetCtrls; // 0x10A0
	private Coroutine m_Play3DBooyahCoroutine; // 0x10A8
	public const int UIGroup_Num = 79;
	protected Dictionary<Type, uint[]> GROUP_SETTING; // 0x10B0
	protected static Dictionary<Type, string> IngameHudConfigMapping; // 0x10
	public static HashSet<string> IngameVehicleHudConfigSet; // 0x18
	private Dictionary<HMGPJFPFGNN, UIHudEnermyPointController> m_CommonMarkEnemyPoints; // 0x10B8
	private UIHudLocalPlayerMarkPointController m_localPlayerBeMarkPoint; // 0x10C0
	private UIHudLocalPlayerMarkPointController m_localPlayerAdminAbuseWantedPoint; // 0x10C8
	public bool IsDragonFight; // 0x10D0
	public uint BossProgress; // 0x10D4
	public byte DragonTaskTeamId; // 0x10D8
	public FIDHDOHBNGM LastDragonDamageType; // 0x10DC
	private List<string> CdnGuideList; // 0x10E0
	private List<string> CdnGuideKeyList; // 0x10E8
	private uint CdnGuideAutoCloseTime; // 0x10F0
	private uint CdnGuideAutoOpenTimes; // 0x10F4
	private uint CdnGuideVersionNumber; // 0x10F8
	private uint CdnGuideLimitLevel; // 0x10FC
	private bool IsCdnGuideWithSkill; // 0x1100
	private bool IsOpenedCdnGuide; // 0x1101
	private UIHudKnockDownQTEController m_KnockDownQTECtrl; // 0x1108
	private const string NewAvatarSkillGuideKey = "InGameNewAvatarCdnGuideKey";
	public List<InGameCDNGuideItem> CdnGuideItemList; // 0x1110
	private readonly List<UIInGameScene.ItemMarkOverlapEntry> m_ItemMarkOverlapEntries; // 0x1118
	private readonly HashSet<UIHudItemMarkShowController> m_ItemMarkOverlapCollected; // 0x1120
	private readonly Dictionary<UIHudItemMarkShowController, float> m_ItemMarkOverlapAlpha; // 0x1128
	private int m_ItemMarkOverlapFrame; // 0x1130
	private readonly Dictionary<HMGPJFPFGNN, UIInGameScene.MergedMarkRecord> m_MergedMarkRecords; // 0x1138
	private readonly List<HMGPJFPFGNN> m_MergedMarkRestoreBuffer; // 0x1140
	private readonly Dictionary<HMGPJFPFGNN, UIHudItemMarkShowController> m_RiftPassagePeerMarks; // 0x1148
	private readonly List<HMGPJFPFGNN> m_RiftPassagePeerSyncIDs; // 0x1150
	private readonly Dictionary<uint, List<UIHudEnermyPointController>> m_SpecifiedTargetWaveMarkers; // 0x1158

	// Properties
	public HUDTipsParams CacheHUDTipsParams { get; }
	private bool IsInLandWelcomeState { get; set; }
	public UIAdminAbuseChatController AdminAbuseChatController { get; }
	public UIHudTeammatesInfoController TeamInfoUI { get; }
	public Dictionary<HMGPJFPFGNN, UIHudLeaderBoardTitleController> OthersLeaderBoardTitleDict { get; }
	public Dictionary<HMGPJFPFGNN, UIHudLeaderBoardTitleController> LocalPlayerLeaderBoardTitleDict { get; }
	public UIHudMinimapController MiniMapCtrl { get; }
	public UIHudKillNotificationController KillNotiCtrl { get; }
	public UIHudActionController HudActionCtrl { get; }
	public UIHudCrouchController CrounchCtrl { get; }
	public UIHudCreepController CreepCtrl { get; }
	public UIHudJumpController JumpBtnCtrl { get; }
	public UIHudUGCTakePhotoController TakePhotoCtrl { get; }
	public UIHudAdminAbuseEntryController AdminAbuseEntryCtrl { get; }
	public UIHudSignalController HudSignalController { get; }
	public UIHudItemRequsetBtnController HudItemRequsetBtnController { get; }
	public UIHudRevivePointActionBtnController RevivePointActionBtnController { get; }
	public UIHudCombineWeaponController CombineWeaponController { get; }
	public UIHudSwitchWeaponCombineController SwitchWeaponCombineController { get; }
	public UIHudSwimmingSurfController SwimmingSurfController { get; }
	public UIBaseController CallForReviveController { get; }
	public InGameNotificationManager InGameNotificationManager { get; }
	public UINotificationQueueScheduler BannerNotificationScheduler { get; }
	public bool LoadingMaskClosed { get; }
	public bool IsPlayingFlightOpeningAnim { get; set; }
	public UIHudWeaponInfoController WeaponInfoController { get; }
	public UIHudWeaponSwitchController HudWeaponSwitchController { get; }
	public UIHudWeaponInfoUpgradeController HudWeaponInfoUpgradeController { get; }
	public UIHudPickupListControllerV2 HudPickUpListControllerV2 { get; }
	public UIHudAuxFireController AuxfireCtrl { get; }
	public UIHudSwapWeaponQuickController SweapWeaponQuickController { get; }
	public UIHudReloadBtnController ReloadBtnController { get; }
	public UIHudGrenadeAndCancleParentController GrenadeAndCancleParentController { get; }
	public UIHudRescureController RescureCtrl { get; }
	public UIHudCrosshairsController CrossHairCtrl { get; }
	public UIHudFireController FireController { get; }
	public UIHudSettingController HudSettingCtrl { get; }
	public UIHudChatBtnController ChatBtnController { get; }
	public bool MatchEndShow { get; set; }
	public UIInGameScene.EMapStateType MapState { get; set; }
	public Transform UiHudPanelDynamic { get; }
	public UIPanel UIHudPanelDynamicUIPanel { get; }
	public Transform UiHudPanelStatic { get; }
	public UIPanel UIHudPanelStaticUIPanel { get; }
	public UIHudSpeedupAreaController SpeedUpCtrl { get; }
	public UIHudActiveSkillController ActiveSkillBtn1 { get; }
	public UIHudActiveSkillController ActiveSkillBtn2 { get; }
	public UIHudGameVoiceController GameVoiceCtrl { get; }
	public UIHudMovingJoystickController MoveJoyStickCtrl { get; }
	public UIHudPlayerStatsController PlayerStatsCtrl { get; }
	public UIHudPlayerSkillBuffController PlayerSkillBuffCtrl { get; }
	public UIHudPlayerArmorStatsController HudPlayerArmorStatsCtrl { get; }
	public UIHudPlayerArmorStatsController PlayerArmorStatsCtrl { get; }
	public GCEGLGCHBEG BuffHUDDataManager { get; }
	public bool IsUsingStackKillNotification { get; set; }
	public bool CanQuitGame { get; }
	public List<UIHudGrenadeBtnController> GrenadeBtnControllers { get; }
	public UIHudQuickUseMedkitController HudQuickUseMedkitController { get; }
	public UIHudEmotionEntryController HudEmotionEntryController { get; }
	public UIHudQuickChatContainerController HudQuickChatContainerController { get; }
	public UIHudQuickChatThumbNodeController HudQuickChatThumbNodeController { get; }
	public UIHudFPPInspectionController FPPInspectionController { get; }
	public List<MessageInviteChooseBoxData> InGameGroupInviteOrJoinRequestDataList { get; }
	public bool GroupInviteOrJoinRequestBlock { get; set; }
	public UIHudUGCSocialController UGCSocialCtrl { get; }
	public UIHudUGCLobbyContainerController UGCLobbyContainerCtrl { get; }
	public UIHudCameraInGameController CameraInGameCtrl { get; }
	public UIPanel UIHudCameraInGamePanel { get; }
	public float CameraModeSettingAlpha { get; set; }
	public bool BLastEnteredTriggerWithHud { get; set; }
	public uint LocalPlayerTeamGoalCurSelectId { get; set; }
	public bool IsShowSelectUIFX { get; set; }
	public MCOMPNIAHBO CSRoundResultRes { get; }

	// Methods

	// RVA: 0x62C6928 Offset: 0x62C6928 VA: 0x62C6928
	private void OnStationTeamStateCome(UiTrainStationTeamStateChangeContext ctx) { }

	// RVA: 0x62C69C4 Offset: 0x62C69C4 VA: 0x62C69C4
	private void ShowOrHideStationBattleTip(bool isShow, LFMIPCHJLPN msg) { }

	// RVA: 0x62C7968 Offset: 0x62C7968 VA: 0x62C7968
	private void OnOpenEighthOnBoardTips() { }

	// RVA: 0x62C7BF0 Offset: 0x62C7BF0 VA: 0x62C7BF0
	private void OnShowEighthCabinTopTip(bool isShow) { }

	// RVA: 0x62C746C Offset: 0x62C746C VA: 0x62C746C
	public HUDTipsParams get_CacheHUDTipsParams() { }

	// RVA: 0x62C7EF4 Offset: 0x62C7EF4 VA: 0x62C7EF4
	public void ShowEighthGeneralTips(HUDTipsParams tipsParams) { }

	// RVA: 0x62C6E84 Offset: 0x62C6E84 VA: 0x62C6E84
	public void CloseCommonTweenTipsVisibelFlag(bool isClose, uint flag) { }

	// RVA: 0x62C7524 Offset: 0x62C7524 VA: 0x62C7524
	public void ShowEighthBottomTips(HUDTipsParams tipsParams) { }

	// RVA: 0x62C81A4 Offset: 0x62C81A4 VA: 0x62C81A4
	private void DelayCloseEighthOnBoardTips() { }

	// RVA: 0x62C8284 Offset: 0x62C8284 VA: 0x62C8284
	private void set_IsInLandWelcomeState(bool value) { }

	// RVA: 0x62C83FC Offset: 0x62C83FC VA: 0x62C83FC
	private bool get_IsInLandWelcomeState() { }

	// RVA: 0x62C8454 Offset: 0x62C8454 VA: 0x62C8454
	private void OnReadyGoEighthLand(UiEighthSubGamePlayerReadyGoContext ctx) { }

	// RVA: 0x62C8B80 Offset: 0x62C8B80 VA: 0x62C8B80
	private void DelayShowEnterEighthLandUI() { }

	// RVA: 0x62C8D8C Offset: 0x62C8D8C VA: 0x62C8D8C
	public void ShowEighthGiftTransfer(EEDPJODKHMG msg) { }

	// RVA: 0x62C9104 Offset: 0x62C9104 VA: 0x62C9104
	public void CloseEighthGiftTransferUI() { }

	// RVA: 0x62C91E4 Offset: 0x62C91E4 VA: 0x62C91E4
	private void OnEnterEighthSubGameState(UiEnterEighthSubGameStateContext ctx) { }

	// RVA: 0x62C82E8 Offset: 0x62C82E8 VA: 0x62C82E8
	private void RefreshTopInfoUIInWelcomeStateShow() { }

	// RVA: 0x62C9328 Offset: 0x62C9328 VA: 0x62C9328
	private void ShowOrHideEighthLandTopHUD(bool isShow, uint effectid = 0, MHDHIJFMCHE groupmode = 0) { }

	// RVA: 0x62C9A7C Offset: 0x62C9A7C VA: 0x62C9A7C
	private void OnReadyLeaveEighthLand(UiEighthSubGamePlayerReadyLeaveContext ctx) { }

	// RVA: 0x62C9B88 Offset: 0x62C9B88 VA: 0x62C9B88
	private void OnLeaveEighthSubGameState(UiLeaveEighthSubGameStateContext ctx) { }

	// RVA: 0x62C9C0C Offset: 0x62C9C0C VA: 0x62C9C0C
	private void OnEighthSubGamePhaseChange(UiEighthSubGamePhaseChangeContext ctx) { }

	// RVA: 0x62C9EAC Offset: 0x62C9EAC VA: 0x62C9EAC
	public void ShowOrHideEighthInfiniteItemReward(bool isShow, bool isWin = false, uint itemID = 0) { }

	// RVA: 0x62C9D04 Offset: 0x62C9D04 VA: 0x62C9D04
	public void ShowEighthLandResult(bool isWin, uint infiniteItemID = 0) { }

	// RVA: 0x62CA17C Offset: 0x62CA17C VA: 0x62CA17C
	private void ShowEighthLandResultInternal() { }

	// RVA: 0x62CA324 Offset: 0x62CA324 VA: 0x62CA324
	private void OnLeaveEighthSubGameReward(UiEighthSubGamePlayerLeaveRewardContext ctx) { }

	// RVA: 0x62CA558 Offset: 0x62CA558 VA: 0x62CA558
	public void EnterOrLeave1v1ProcessTip(bool isEnter) { }

	// RVA: 0x62CB164 Offset: 0x62CB164 VA: 0x62CB164
	public void FirstOpenIIV1v1Tip() { }

	// RVA: 0x62CB448 Offset: 0x62CB448 VA: 0x62CB448
	public void Play1v1EndTip() { }

	// RVA: 0x62CB518 Offset: 0x62CB518 VA: 0x62CB518
	public void FirstOpenIIVTempleDesc() { }

	// RVA: 0x62CB7B0 Offset: 0x62CB7B0 VA: 0x62CB7B0
	public void ShowIIVTempleDesc() { }

	// RVA: 0x62CB89C Offset: 0x62CB89C VA: 0x62CB89C
	public void ShowIIVDamageInfo() { }

	// RVA: 0x62CBB64 Offset: 0x62CBB64 VA: 0x62CBB64
	public void ShowIIVFloatingLandTimer() { }

	// RVA: 0x62CBE00 Offset: 0x62CBE00 VA: 0x62CBE00
	public void HideIIVFloatingLandTimer() { }

	// RVA: 0x62CBED0 Offset: 0x62CBED0 VA: 0x62CBED0
	public void DelayHideIIVDamageInfo() { }

	// RVA: 0x62CBFFC Offset: 0x62CBFFC VA: 0x62CBFFC
	public void DelayHideIIVDamageInfoFinish() { }

	// RVA: 0x62CC0CC Offset: 0x62CC0CC VA: 0x62CC0CC
	public void HideIIVDamageInfo() { }

	// RVA: 0x62CC1DC Offset: 0x62CC1DC VA: 0x62CC1DC
	private void RefreshObserverIIVTempleDamageInfo(Player player) { }

	[IteratorStateMachine]
	// RVA: 0x62CC36C Offset: 0x62CC36C VA: 0x62CC36C
	private IEnumerator OpenIIVHud() { }

	// RVA: 0x62CC418 Offset: 0x62CC418 VA: 0x62CC418
	public void EnterOrLeaveIIVFloatingLand(bool isEnter) { }

	// RVA: 0x62CC830 Offset: 0x62CC830 VA: 0x62CC830
	public void OnIIV1v1ShowResult(CIIOFNBIALD result, bool isObserver) { }

	// RVA: 0x62CCA5C Offset: 0x62CCA5C VA: 0x62CCA5C
	public void OnIIV1v1ReadyLeave(bool isObserver) { }

	// RVA: 0x62CCC88 Offset: 0x62CCC88 VA: 0x62CCC88
	public void ShowIIV1v1ReadyLeaveMask(bool isPlayeSound) { }

	// RVA: 0x62CCB3C Offset: 0x62CCB3C VA: 0x62CCB3C
	public void RecycleIIV1v1ResultMask() { }

	// RVA: 0x62CCEF8 Offset: 0x62CCEF8 VA: 0x62CCEF8
	public UIAdminAbuseChatController get_AdminAbuseChatController() { }

	// RVA: 0x62CCF50 Offset: 0x62CCF50 VA: 0x62CCF50
	public UIHudTeammatesInfoController get_TeamInfoUI() { }

	// RVA: 0x62CCFA8 Offset: 0x62CCFA8 VA: 0x62CCFA8 Slot: 15
	public override bool UseInGamePreInstancePoolReturn() { }

	// RVA: 0x62CD05C Offset: 0x62CD05C VA: 0x62CD05C
	public Dictionary<HMGPJFPFGNN, UIHudLeaderBoardTitleController> get_OthersLeaderBoardTitleDict() { }

	// RVA: 0x62CD0B4 Offset: 0x62CD0B4 VA: 0x62CD0B4
	public Dictionary<HMGPJFPFGNN, UIHudLeaderBoardTitleController> get_LocalPlayerLeaderBoardTitleDict() { }

	// RVA: 0x62CD10C Offset: 0x62CD10C VA: 0x62CD10C
	public UIHudMinimapController get_MiniMapCtrl() { }

	// RVA: 0x62CD164 Offset: 0x62CD164 VA: 0x62CD164
	public UIHudKillNotificationController get_KillNotiCtrl() { }

	[CompilerGenerated]
	// RVA: 0x62CD1BC Offset: 0x62CD1BC VA: 0x62CD1BC
	internal void add_SafeZoneInfoVisibilityChanged(Action<uint, bool> value) { }

	[CompilerGenerated]
	// RVA: 0x62CD270 Offset: 0x62CD270 VA: 0x62CD270
	internal void remove_SafeZoneInfoVisibilityChanged(Action<uint, bool> value) { }

	// RVA: 0x62CD324 Offset: 0x62CD324 VA: 0x62CD324
	internal bool IsSafeZoneInfoStateVisible(uint flag) { }

	// RVA: 0x62CD38C Offset: 0x62CD38C VA: 0x62CD38C
	public UIHudActionController get_HudActionCtrl() { }

	// RVA: 0x62CD3E4 Offset: 0x62CD3E4 VA: 0x62CD3E4
	public UIHudCrouchController get_CrounchCtrl() { }

	// RVA: 0x62CD43C Offset: 0x62CD43C VA: 0x62CD43C
	public UIHudCreepController get_CreepCtrl() { }

	// RVA: 0x62CD494 Offset: 0x62CD494 VA: 0x62CD494
	public UIHudJumpController get_JumpBtnCtrl() { }

	// RVA: 0x62CD4EC Offset: 0x62CD4EC VA: 0x62CD4EC
	public UIHudUGCTakePhotoController get_TakePhotoCtrl() { }

	// RVA: 0x62CD544 Offset: 0x62CD544 VA: 0x62CD544
	public UIHudAdminAbuseEntryController get_AdminAbuseEntryCtrl() { }

	// RVA: 0x62CD59C Offset: 0x62CD59C VA: 0x62CD59C
	private UIHudAdminAbuseNamePlateController CreateAdminAbuseNamePlate() { }

	// RVA: 0x62CD720 Offset: 0x62CD720 VA: 0x62CD720
	public void ShowAdminAbuseAvatarNamePlate(Transform target, string nickName) { }

	// RVA: 0x62CD84C Offset: 0x62CD84C VA: 0x62CD84C
	public void HideAdminAbuseAvatarNamePlate() { }

	// RVA: 0x62CD930 Offset: 0x62CD930 VA: 0x62CD930
	public void ShowAdminAbusePlayerNamePlate(Player player) { }

	// RVA: 0x62CDA68 Offset: 0x62CDA68 VA: 0x62CDA68
	public void HideAdminAbusePlayerNamePlate(HMGPJFPFGNN playerID) { }

	// RVA: 0x62CDBA4 Offset: 0x62CDBA4 VA: 0x62CDBA4
	public void OpenAdminAbusePanel() { }

	// RVA: 0x62CDF2C Offset: 0x62CDF2C VA: 0x62CDF2C
	public void CloseAdminAbusePanel() { }

	// RVA: 0x62CE008 Offset: 0x62CE008 VA: 0x62CE008
	public UIHudSignalController get_HudSignalController() { }

	// RVA: 0x62CE060 Offset: 0x62CE060 VA: 0x62CE060
	public UIHudItemRequsetBtnController get_HudItemRequsetBtnController() { }

	// RVA: 0x62CE0B8 Offset: 0x62CE0B8 VA: 0x62CE0B8
	public UIHudRevivePointActionBtnController get_RevivePointActionBtnController() { }

	// RVA: 0x62CE110 Offset: 0x62CE110 VA: 0x62CE110
	public UIHudCombineWeaponController get_CombineWeaponController() { }

	// RVA: 0x62CE168 Offset: 0x62CE168 VA: 0x62CE168
	public UIHudSwitchWeaponCombineController get_SwitchWeaponCombineController() { }

	// RVA: 0x62CE1C0 Offset: 0x62CE1C0 VA: 0x62CE1C0
	public UIHudSwimmingSurfController get_SwimmingSurfController() { }

	// RVA: 0x62CE218 Offset: 0x62CE218 VA: 0x62CE218
	public UIBaseController get_CallForReviveController() { }

	// RVA: 0x62CE270 Offset: 0x62CE270 VA: 0x62CE270
	public InGameNotificationManager get_InGameNotificationManager() { }

	// RVA: 0x62CE2C8 Offset: 0x62CE2C8 VA: 0x62CE2C8
	public UINotificationQueueScheduler get_BannerNotificationScheduler() { }

	// RVA: 0x62CE320 Offset: 0x62CE320 VA: 0x62CE320
	public bool get_LoadingMaskClosed() { }

	[CompilerGenerated]
	// RVA: 0x62CE378 Offset: 0x62CE378 VA: 0x62CE378
	public bool get_IsPlayingFlightOpeningAnim() { }

	[CompilerGenerated]
	// RVA: 0x62CE380 Offset: 0x62CE380 VA: 0x62CE380
	public void set_IsPlayingFlightOpeningAnim(bool value) { }

	// RVA: 0x62CE388 Offset: 0x62CE388 VA: 0x62CE388
	public UIHudWeaponInfoController get_WeaponInfoController() { }

	// RVA: 0x62CE3E0 Offset: 0x62CE3E0 VA: 0x62CE3E0
	public UIHudWeaponSwitchController get_HudWeaponSwitchController() { }

	// RVA: 0x62CE438 Offset: 0x62CE438 VA: 0x62CE438
	public UIHudWeaponInfoUpgradeController get_HudWeaponInfoUpgradeController() { }

	// RVA: 0x62CE490 Offset: 0x62CE490 VA: 0x62CE490
	public void HideWeaponInfo() { }

	// RVA: 0x62CE664 Offset: 0x62CE664 VA: 0x62CE664
	public void OpenHudWeaponInfo() { }

	// RVA: 0x62CE738 Offset: 0x62CE738 VA: 0x62CE738
	public void CloseHudWeaponInfo() { }

	// RVA: 0x62CE8D0 Offset: 0x62CE8D0 VA: 0x62CE8D0
	public void OpenHudPlayerStats() { }

	// RVA: 0x62CEEB4 Offset: 0x62CEEB4 VA: 0x62CEEB4
	private void OpenHEXBRBuildPanel() { }

	// RVA: 0x62CF2D4 Offset: 0x62CF2D4 VA: 0x62CF2D4
	private void TryOpenHudLoginAge18() { }

	// RVA: 0x62CF4E0 Offset: 0x62CF4E0 VA: 0x62CF4E0
	private bool TryGetHudLoginAge18LogoCDNUrl(out string cdnUrl) { }

	// RVA: 0x62CF65C Offset: 0x62CF65C VA: 0x62CF65C
	public UIHudPickupListControllerV2 get_HudPickUpListControllerV2() { }

	// RVA: 0x62CF6B4 Offset: 0x62CF6B4 VA: 0x62CF6B4
	public UIHudAuxFireController get_AuxfireCtrl() { }

	// RVA: 0x62CB3F0 Offset: 0x62CB3F0 VA: 0x62CB3F0
	public UIHudSwapWeaponQuickController get_SweapWeaponQuickController() { }

	// RVA: 0x62CF70C Offset: 0x62CF70C VA: 0x62CF70C
	public UIHudReloadBtnController get_ReloadBtnController() { }

	// RVA: 0x62CF764 Offset: 0x62CF764 VA: 0x62CF764
	public UIHudGrenadeAndCancleParentController get_GrenadeAndCancleParentController() { }

	// RVA: 0x62CF7BC Offset: 0x62CF7BC VA: 0x62CF7BC
	public UIHudRescureController get_RescureCtrl() { }

	// RVA: 0x62CF814 Offset: 0x62CF814 VA: 0x62CF814
	public UIHudCrosshairsController get_CrossHairCtrl() { }

	// RVA: 0x62CF86C Offset: 0x62CF86C VA: 0x62CF86C
	public UIHudFireController get_FireController() { }

	// RVA: 0x62CF8C4 Offset: 0x62CF8C4 VA: 0x62CF8C4
	public UIHudSettingController get_HudSettingCtrl() { }

	// RVA: 0x62CB398 Offset: 0x62CB398 VA: 0x62CB398
	public UIHudChatBtnController get_ChatBtnController() { }

	// RVA: 0x62CF91C Offset: 0x62CF91C VA: 0x62CF91C
	public bool get_MatchEndShow() { }

	// RVA: 0x62CF974 Offset: 0x62CF974 VA: 0x62CF974
	public void set_MatchEndShow(bool value) { }

	// RVA: 0x62CF9D4 Offset: 0x62CF9D4 VA: 0x62CF9D4
	public UIInGameScene.EMapStateType get_MapState() { }

	// RVA: 0x62CFA2C Offset: 0x62CFA2C VA: 0x62CFA2C
	public void set_MapState(UIInGameScene.EMapStateType value) { }

	// RVA: 0x62CFB1C Offset: 0x62CFB1C VA: 0x62CFB1C
	public bool MiniMapNeedShowOpenTip() { }

	// RVA: 0x62C7E9C Offset: 0x62C7E9C VA: 0x62C7E9C
	public Transform get_UiHudPanelDynamic() { }

	// RVA: 0x62CFC60 Offset: 0x62CFC60 VA: 0x62CFC60
	public UIPanel get_UIHudPanelDynamicUIPanel() { }

	// RVA: 0x62CFD98 Offset: 0x62CFD98 VA: 0x62CFD98
	protected static void AttachHighFreqPanel(UIBaseController ctrl) { }

	// RVA: 0x62CFFC4 Offset: 0x62CFFC4 VA: 0x62CFFC4
	public Transform get_UiHudPanelStatic() { }

	// RVA: 0x62D001C Offset: 0x62D001C VA: 0x62D001C
	public UIPanel get_UIHudPanelStaticUIPanel() { }

	// RVA: 0x62D0154 Offset: 0x62D0154 VA: 0x62D0154
	public UIHudSpeedupAreaController get_SpeedUpCtrl() { }

	// RVA: 0x62D01AC Offset: 0x62D01AC VA: 0x62D01AC
	public UIHudActiveSkillController get_ActiveSkillBtn1() { }

	// RVA: 0x62D0204 Offset: 0x62D0204 VA: 0x62D0204
	public UIHudActiveSkillController get_ActiveSkillBtn2() { }

	// RVA: 0x62D025C Offset: 0x62D025C VA: 0x62D025C
	public UIHudGameVoiceController get_GameVoiceCtrl() { }

	// RVA: 0x62D02B4 Offset: 0x62D02B4 VA: 0x62D02B4
	public UIHudMovingJoystickController get_MoveJoyStickCtrl() { }

	// RVA: 0x62D030C Offset: 0x62D030C VA: 0x62D030C
	public UIHudPlayerStatsController get_PlayerStatsCtrl() { }

	// RVA: 0x62D0364 Offset: 0x62D0364 VA: 0x62D0364
	public UIHudPlayerSkillBuffController get_PlayerSkillBuffCtrl() { }

	// RVA: 0x62D03BC Offset: 0x62D03BC VA: 0x62D03BC
	public UIHudPlayerArmorStatsController get_HudPlayerArmorStatsCtrl() { }

	// RVA: 0x62D0414 Offset: 0x62D0414 VA: 0x62D0414
	public UIHudPlayerArmorStatsController get_PlayerArmorStatsCtrl() { }

	// RVA: 0x62D046C Offset: 0x62D046C VA: 0x62D046C
	public GCEGLGCHBEG get_BuffHUDDataManager() { }

	[CompilerGenerated]
	// RVA: 0x62D04C4 Offset: 0x62D04C4 VA: 0x62D04C4
	public bool get_IsUsingStackKillNotification() { }

	[CompilerGenerated]
	// RVA: 0x62D04CC Offset: 0x62D04CC VA: 0x62D04CC
	public void set_IsUsingStackKillNotification(bool value) { }

	// RVA: 0x62D04D4 Offset: 0x62D04D4 VA: 0x62D04D4
	public bool get_CanQuitGame() { }

	// RVA: 0x62D052C Offset: 0x62D052C VA: 0x62D052C
	public List<UIHudGrenadeBtnController> get_GrenadeBtnControllers() { }

	// RVA: 0x62D0584 Offset: 0x62D0584 VA: 0x62D0584
	public UIHudQuickUseMedkitController get_HudQuickUseMedkitController() { }

	// RVA: 0x62D05DC Offset: 0x62D05DC VA: 0x62D05DC
	public UIHudEmotionEntryController get_HudEmotionEntryController() { }

	// RVA: 0x62D0634 Offset: 0x62D0634 VA: 0x62D0634
	public UIHudQuickChatContainerController get_HudQuickChatContainerController() { }

	// RVA: 0x62D068C Offset: 0x62D068C VA: 0x62D068C
	public UIHudQuickChatThumbNodeController get_HudQuickChatThumbNodeController() { }

	// RVA: 0x62D06E4 Offset: 0x62D06E4 VA: 0x62D06E4
	public UIHudFPPInspectionController get_FPPInspectionController() { }

	// RVA: 0x62D073C Offset: 0x62D073C VA: 0x62D073C
	public List<MessageInviteChooseBoxData> get_InGameGroupInviteOrJoinRequestDataList() { }

	// RVA: 0x62D0794 Offset: 0x62D0794 VA: 0x62D0794
	public bool get_GroupInviteOrJoinRequestBlock() { }

	// RVA: 0x62D07EC Offset: 0x62D07EC VA: 0x62D07EC
	public void set_GroupInviteOrJoinRequestBlock(bool value) { }

	// RVA: 0x62D084C Offset: 0x62D084C VA: 0x62D084C Slot: 23
	public virtual void RegisterGameEventHandler() { }

	// RVA: 0x62DA7D4 Offset: 0x62DA7D4 VA: 0x62DA7D4 Slot: 4
	public override void Destory() { }

	// RVA: 0x62DADFC Offset: 0x62DADFC VA: 0x62DADFC
	public void CloseMask(bool removeFakeLoading) { }

	// RVA: 0x62DB978 Offset: 0x62DB978 VA: 0x62DB978
	private void OnEnterOrLeaveTriggerDetail(ShowTriggerDetailPopupContext ctx) { }

	// RVA: 0x62DB1E0 Offset: 0x62DB1E0 VA: 0x62DB1E0
	private void CloseMaskInternal(bool data) { }

	// RVA: 0x62DBCB8 Offset: 0x62DBCB8 VA: 0x62DBCB8
	public void RegisterCloseLoadingMaskFunc(Action action) { }

	// RVA: 0x62DBD20 Offset: 0x62DBD20 VA: 0x62DBD20 Slot: 24
	protected virtual void OnMaskClosed() { }

	// RVA: 0x62DC1DC Offset: 0x62DC1DC VA: 0x62DC1DC
	public List<Transform> GetSpeicalRightAnchorUIList() { }

	// RVA: 0x62DC890 Offset: 0x62DC890 VA: 0x62DC890
	protected void SetAnchor(EUIAnchor anchor, Transform childTrans, Transform parentTrans) { }

	// RVA: 0x62DCB74 Offset: 0x62DCB74 VA: 0x62DCB74
	public void InitHud() { }

	// RVA: 0x62DD9C8 Offset: 0x62DD9C8 VA: 0x62DD9C8
	private void OverrideStropUIGroupSetting() { }

	// RVA: 0x62DF424 Offset: 0x62DF424 VA: 0x62DF424
	public void ShowOrHidePartyShoot(bool flag) { }

	[IteratorStateMachine]
	// RVA: 0x62DF67C Offset: 0x62DF67C VA: 0x62DF67C Slot: 25
	public virtual IEnumerator OpenHud() { }

	// RVA: 0x62DF728 Offset: 0x62DF728 VA: 0x62DF728
	public void ChangeUIFromWaitingToBattle() { }

	// RVA: 0x62DFDA0 Offset: 0x62DFDA0 VA: 0x62DFDA0 Slot: 26
	protected virtual void ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x62E32F4 Offset: 0x62E32F4 VA: 0x62E32F4
	private void OpenReplayMatchIDUI(bool isMobileReplay) { }

	// RVA: 0x62E362C Offset: 0x62E362C VA: 0x62E362C
	private void InitUIState() { }

	// RVA: 0x62E3770 Offset: 0x62E3770 VA: 0x62E3770
	private void OpenSFRoleplaySummonerAction(int value) { }

	// RVA: 0x62E395C Offset: 0x62E395C VA: 0x62E395C
	public void OnNewLuckyDrawBoxTriggerEnter(uint luckyDrawBoxID) { }

	// RVA: 0x62E3BBC Offset: 0x62E3BBC VA: 0x62E3BBC
	public void OnNewLuckyDrawBoxTriggerExit(uint luckyDrawBoxID) { }

	// RVA: 0x62E3C34 Offset: 0x62E3C34 VA: 0x62E3C34
	public void OnNewLuckyDrawBoxStateChanged(uint luckyDrawBoxID) { }

	// RVA: 0x62E3CAC Offset: 0x62E3CAC VA: 0x62E3CAC
	public void ShowBlackHoleRequest(uint blackHoleObjID) { }

	// RVA: 0x62E3F40 Offset: 0x62E3F40 VA: 0x62E3F40
	public void HideBlackHoleRequest() { }

	// RVA: 0x62E4010 Offset: 0x62E4010 VA: 0x62E4010
	public void OnTreasuryTriggerEnter(uint treasuryID) { }

	// RVA: 0x62E42D0 Offset: 0x62E42D0 VA: 0x62E42D0
	public void OnTreasuryTriggerExit() { }

	// RVA: 0x62E4424 Offset: 0x62E4424 VA: 0x62E4424
	protected void OpenVehicleHudOnSceneLoaded() { }

	[IDTag(1)]
	// RVA: 0x62E4588 Offset: 0x62E4588 VA: 0x62E4588
	protected void OpenVehicleTriggerHud() { }

	[IDTag(0)]
	// RVA: 0x62E46EC Offset: 0x62E46EC VA: 0x62E46EC
	protected void OpenVehicleTriggerHud(VehicleTriggerEnterContext ctx) { }

	// RVA: 0x62E4BAC Offset: 0x62E4BAC VA: 0x62E4BAC
	public bool IsGetOnVehicleVisible() { }

	// RVA: 0x62E4D1C Offset: 0x62E4D1C VA: 0x62E4D1C
	public void CacheVehicleDriverHud() { }

	[IDTag(1)]
	// RVA: 0x62E45E4 Offset: 0x62E45E4 VA: 0x62E45E4
	protected void OpenVehicleDriverHud() { }

	[IDTag(0)]
	// RVA: 0x62E51A8 Offset: 0x62E51A8 VA: 0x62E51A8
	protected void OpenVehicleDriverHud(uint playerId) { }

	// RVA: 0x62E5D98 Offset: 0x62E5D98 VA: 0x62E5D98
	private bool IsHorsePassengerForFireHud(Player player) { }

	// RVA: 0x62E5F18 Offset: 0x62E5F18 VA: 0x62E5F18
	private bool ShouldUseHorsePassengerFireHud() { }

	// RVA: 0x62DF2C8 Offset: 0x62DF2C8 VA: 0x62DF2C8
	private void RefreshHorsePassengerFireHud(GEvent evt) { }

	// RVA: 0x62E5FD8 Offset: 0x62E5FD8 VA: 0x62E5FD8
	private void OnPassengerCombatHudStateChanged() { }

	// RVA: 0x62E6034 Offset: 0x62E6034 VA: 0x62E6034
	private void OnPassengerCombatHudAvailabilityChanged(bool canFire) { }

	[IDTag(2)]
	// RVA: 0x62E4640 Offset: 0x62E4640 VA: 0x62E4640
	protected void OpenVehiclePassengerHud() { }

	[IDTag(0)]
	// RVA: 0x62E6098 Offset: 0x62E6098 VA: 0x62E6098
	protected void OpenVehiclePassengerHud(uint playerId) { }

	[IDTag(1)]
	// RVA: 0x62E6474 Offset: 0x62E6474 VA: 0x62E6474
	protected void OpenVehiclePassengerHud(HelicopterPassengerChangeContext ctx) { }

	// RVA: 0x62E6114 Offset: 0x62E6114 VA: 0x62E6114
	private bool PrepareVehiclePassengerHud() { }

	[IDTag(0)]
	// RVA: 0x62E5BC0 Offset: 0x62E5BC0 VA: 0x62E5BC0
	protected void OpenVehicleCommonHud(uint playerId) { }

	[IDTag(1)]
	// RVA: 0x62E64F0 Offset: 0x62E64F0 VA: 0x62E64F0
	protected void OpenVehicleCommonHud(HelicopterPassengerChangeContext ctx) { }

	// RVA: 0x62E66C8 Offset: 0x62E66C8 VA: 0x62E66C8
	protected void OpenObserverVehicleCommonHud(Player player) { }

	// RVA: 0x62E691C Offset: 0x62E691C VA: 0x62E691C
	public void OpenJSGPSwitchDeadGhostObserverHud() { }

	// RVA: 0x62E2EB4 Offset: 0x62E2EB4 VA: 0x62E2EB4
	private void OpenStruggleBtnHud() { }

	// RVA: 0x62E70C8 Offset: 0x62E70C8 VA: 0x62E70C8
	public void OpenJSGPGhostFollowBtnHud() { }

	// RVA: 0x62E7544 Offset: 0x62E7544 VA: 0x62E7544
	public void OpenJSGPGhostRangeAlertHud() { }

	// RVA: 0x62E7744 Offset: 0x62E7744 VA: 0x62E7744
	public void RefreshJSGPGhostRangeAlert(bool show) { }

	// RVA: 0x62E78B8 Offset: 0x62E78B8 VA: 0x62E78B8
	public void ClearAIChatParent() { }

	// RVA: 0x62E79E0 Offset: 0x62E79E0 VA: 0x62E79E0
	public bool GetOpenObserverHudOnSceneLoaded() { }

	// RVA: 0x62E7A38 Offset: 0x62E7A38 VA: 0x62E7A38
	protected void OpenObserverHudOnSceneLoaded() { }

	// RVA: 0x62E7BA4 Offset: 0x62E7BA4 VA: 0x62E7BA4 Slot: 27
	protected virtual void OnOpenUGCReviveUI(UiPveOpenReviveUiContext ctx) { }

	// RVA: 0x62E7CA8 Offset: 0x62E7CA8 VA: 0x62E7CA8
	private void ForceSkipUIPanel() { }

	[IteratorStateMachine]
	// RVA: 0x62E7E20 Offset: 0x62E7E20 VA: 0x62E7E20
	private IEnumerator ForceSkipFCO() { }

	// RVA: 0x62E7EB8 Offset: 0x62E7EB8 VA: 0x62E7EB8 Slot: 28
	protected virtual void OpenObserverHud(ObserverSwitchContext ctx) { }

	// RVA: 0x62E2C4C Offset: 0x62E2C4C VA: 0x62E2C4C
	private void EnsureHudItemInfosCtrl() { }

	// RVA: 0x62E8914 Offset: 0x62E8914 VA: 0x62E8914
	private void RefreshHudItemInfosVisible() { }

	// RVA: 0x62E8A90 Offset: 0x62E8A90 VA: 0x62E8A90
	private void OpenAIChatHud() { }

	// RVA: 0x62E8E34 Offset: 0x62E8E34 VA: 0x62E8E34 Slot: 29
	protected virtual bool IsObserverEnabled() { }

	// RVA: 0x62E8E8C Offset: 0x62E8E8C VA: 0x62E8E8C
	public void HideHudObserver() { }

	// RVA: 0x62E9060 Offset: 0x62E9060 VA: 0x62E9060
	public void ShowPOIMissionTips2(string content, uint missionType, bool success, NHCFLLHEIDP reason) { }

	// RVA: 0x62E9198 Offset: 0x62E9198 VA: 0x62E9198
	private void FirstOpenPOIMissionTips2() { }

	// RVA: 0x62E9454 Offset: 0x62E9454 VA: 0x62E9454
	public void ShowPOIMissionProgressTip(string iconSpriteName, string desc) { }

	// RVA: 0x62E9564 Offset: 0x62E9564 VA: 0x62E9564
	private void FirstOpenPOIMissionProgress() { }

	// RVA: 0x62E9820 Offset: 0x62E9820 VA: 0x62E9820
	private void OnLocalPlayerKilled(LocalplayerKilledContext data) { }

	// RVA: 0x62E9A7C Offset: 0x62E9A7C VA: 0x62E9A7C
	private void OnLocalPlayerDead() { }

	[IteratorStateMachine]
	// RVA: 0x62EA128 Offset: 0x62EA128 VA: 0x62EA128 Slot: 30
	protected virtual IEnumerator OpenCommonHud() { }

	// RVA: 0x62EA1D4 Offset: 0x62EA1D4 VA: 0x62EA1D4
	private void OpenUIHudGameVoice() { }

	// RVA: 0x62EACF0 Offset: 0x62EACF0 VA: 0x62EACF0
	public UIHudUGCSocialController get_UGCSocialCtrl() { }

	// RVA: 0x62EAD48 Offset: 0x62EAD48 VA: 0x62EAD48
	private void TryOpenDefaultMapInteractionUI() { }

	// RVA: 0x62EAE78 Offset: 0x62EAE78 VA: 0x62EAE78
	public bool OpenMapInteractionUI(UGCFFPlatformModule module, bool showContent) { }

	// RVA: 0x62EB1A4 Offset: 0x62EB1A4 VA: 0x62EB1A4
	public void CloseMapInteractionUI(UGCFFPlatformModule module, bool hideOpenButtonWhenClosed) { }

	// RVA: 0x62EB2C4 Offset: 0x62EB2C4 VA: 0x62EB2C4
	public void RefreshMapInteractionUI() { }

	// RVA: 0x62EB3A0 Offset: 0x62EB3A0 VA: 0x62EB3A0
	public void DetachMapInteractionUI() { }

	// RVA: 0x62EB49C Offset: 0x62EB49C VA: 0x62EB49C
	public UIHudUGCLobbyContainerController get_UGCLobbyContainerCtrl() { }

	// RVA: 0x62EB4F4 Offset: 0x62EB4F4 VA: 0x62EB4F4
	private static void LogUGCSocialError(string message) { }

	// RVA: 0x62EB550 Offset: 0x62EB550 VA: 0x62EB550
	private static void LogUGCSocialErrorFormat(string format, object[] args) { }

	// RVA: 0x62EB5B8 Offset: 0x62EB5B8 VA: 0x62EB5B8
	private void OnUGCSocialRefresh() { }

	// RVA: 0x62EB610 Offset: 0x62EB610 VA: 0x62EB610
	private void OpenUGCSocial() { }

	// RVA: 0x62EC0E4 Offset: 0x62EC0E4 VA: 0x62EC0E4
	private void CleanupFailedUGCSocialController(UIHudUGCSocialController failedController) { }

	// RVA: 0x62EC4D8 Offset: 0x62EC4D8 VA: 0x62EC4D8
	private void OnRecvUGCMessage(HudRecvUgcChatMessageContext ctx) { }

	// RVA: 0x62ECA00 Offset: 0x62ECA00 VA: 0x62ECA00
	private void TryPlayFictionDisclaimerCtrl() { }

	// RVA: 0x62ECBA4 Offset: 0x62ECBA4 VA: 0x62ECBA4
	private void OpenInventory() { }

	// RVA: 0x62ECEDC Offset: 0x62ECEDC VA: 0x62ECEDC
	private void OpenBag() { }

	// RVA: 0x62ED3E4 Offset: 0x62ED3E4 VA: 0x62ED3E4
	private void OpenLoadoutSupport(bool isOpen) { }

	// RVA: 0x62ED664 Offset: 0x62ED664 VA: 0x62ED664
	private void OpenReinforceAnvil(bool isOpen) { }

	// RVA: 0x62ED950 Offset: 0x62ED950 VA: 0x62ED950
	private void OpenAvatarAttribute() { }

	// RVA: 0x62E285C Offset: 0x62E285C VA: 0x62E285C
	public void OpenSafeZoneInfoCtrl() { }

	// RVA: 0x62EDD7C Offset: 0x62EDD7C VA: 0x62EDD7C
	private void OnSafeZoneLittleGirlHudVisibleChange(bool value) { }

	// RVA: 0x62C77C4 Offset: 0x62C77C4 VA: 0x62C77C4
	private void SetSafeZoneInfoActiveState(uint flag, bool visible) { }

	// RVA: 0x62EDDE4 Offset: 0x62EDDE4 VA: 0x62EDDE4
	public void SetSafeZoneInfoVisibleForHEXBRReviveCountdown(bool visible) { }

	// RVA: 0x62EA044 Offset: 0x62EA044 VA: 0x62EA044
	private void RefreshSafeZoneInfoVisibilityForHEXBR() { }

	// RVA: 0x62EDEB8 Offset: 0x62EDEB8 VA: 0x62EDEB8 Slot: 31
	public virtual void OpenGameTokenUI() { }

	// RVA: 0x62EE0A0 Offset: 0x62EE0A0 VA: 0x62EE0A0
	public void OpenDriverFireHudInNeed() { }

	// RVA: 0x62EE200 Offset: 0x62EE200 VA: 0x62EE200
	public void OpenPassengerSkillHudInNeed() { }

	// RVA: 0x62EE43C Offset: 0x62EE43C VA: 0x62EE43C Slot: 32
	public virtual UIBigMapController GetBigMap() { }

	// RVA: 0x62EE494 Offset: 0x62EE494 VA: 0x62EE494 Slot: 33
	public virtual UIHudCubicMapController GetCubicMap() { }

	// RVA: 0x62EE4EC Offset: 0x62EE4EC VA: 0x62EE4EC
	public void OpenCubicMap() { }

	// RVA: 0x62EE6EC Offset: 0x62EE6EC VA: 0x62EE6EC
	public void AddLocalPlayerHud() { }

	// RVA: 0x62EE868 Offset: 0x62EE868 VA: 0x62EE868
	public bool CheckTriggerGrenadeShowed() { }

	// RVA: 0x62EE9A8 Offset: 0x62EE9A8 VA: 0x62EE9A8
	public bool CheckAuxFireShowed() { }

	// RVA: 0x62C6F98 Offset: 0x62C6F98 VA: 0x62C6F98
	private UIBaseController OpenUI(Type uiBaseControllerType, Transform parent) { }

	// RVA: 0x62EEAE8 Offset: 0x62EEAE8 VA: 0x62EEAE8
	public void RefreshJetFlyHudVisibility(bool visible, bool isLocal) { }

	// RVA: 0x62EEC04 Offset: 0x62EEC04 VA: 0x62EEC04
	private void CheckCanQuitGame() { }

	// RVA: 0x62EEDAC Offset: 0x62EEDAC VA: 0x62EEDAC Slot: 12
	protected override void OnInit() { }

	// RVA: 0x62DE46C Offset: 0x62DE46C VA: 0x62DE46C
	public void InitUIHudPanel() { }

	// RVA: 0x62F03C0 Offset: 0x62F03C0 VA: 0x62F03C0
	public void InitAdminAbuseUI() { }

	// RVA: 0x62DA9E0 Offset: 0x62DA9E0 VA: 0x62DA9E0
	internal void ClearPendingAdminAbuseUI() { }

	// RVA: 0x62F0574 Offset: 0x62F0574 VA: 0x62F0574
	internal void TickAdminAbuseUICreation() { }

	// RVA: 0x62F0710 Offset: 0x62F0710 VA: 0x62F0710
	private bool CanCreateAdminAbuseUI(AFDNBPBJHOH manager) { }

	// RVA: 0x62F0824 Offset: 0x62F0824 VA: 0x62F0824
	private void StartAdminAbuseUICreation(AFDNBPBJHOH manager, Transform parent, bool createChat) { }

	// RVA: 0x62F0C00 Offset: 0x62F0C00 VA: 0x62F0C00
	private void FinishAdminAbuseUICreation(UIBaseController controller, Type type, bool createChat, uint generation, bool canMount, bool retry) { }

	// RVA: 0x62F1710 Offset: 0x62F1710 VA: 0x62F1710
	internal void OpenAdminAbuseChatFromGamePlay() { }

	// RVA: 0x62F02B8 Offset: 0x62F02B8 VA: 0x62F02B8
	internal void SetAdminAbuseChatCompactSuppressed(bool suppressed) { }

	// RVA: 0x62EF6B0 Offset: 0x62EF6B0 VA: 0x62EF6B0
	private void TryEnableSmartAdjustRecorder() { }

	// RVA: 0x62DAA7C Offset: 0x62DAA7C VA: 0x62DAA7C
	private void TryDisableSmartAdjustRecorder() { }

	// RVA: 0x62F184C Offset: 0x62F184C VA: 0x62F184C
	public void CancelDelayCalls() { }

	// RVA: 0x62F1984 Offset: 0x62F1984 VA: 0x62F1984 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x62FD0BC Offset: 0x62FD0BC VA: 0x62FD0BC Slot: 10
	protected override Transform FindUIRoot() { }

	// RVA: 0x62EF9D8 Offset: 0x62EF9D8 VA: 0x62EF9D8
	protected Transform FindEPRoot() { }

	// RVA: 0x62EFACC Offset: 0x62EFACC VA: 0x62EFACC
	private void OpenWaitingRoomEPRanking(Transform EPRoot) { }

	// RVA: 0x62EFF10 Offset: 0x62EFF10 VA: 0x62EFF10
	private void OpenMapOpenCountDown(Transform EPRoot) { }

	// RVA: 0x62FD14C Offset: 0x62FD14C VA: 0x62FD14C
	public void ShowDynamicPopupMessage(string message, float duration = 5) { }

	// RVA: 0x62EF0A8 Offset: 0x62EF0A8 VA: 0x62EF0A8
	private void InitTipsControl() { }

	// RVA: 0x62EF3AC Offset: 0x62EF3AC VA: 0x62EF3AC
	private void InitTipsCooldown() { }

	// RVA: 0x62FD2B8 Offset: 0x62FD2B8 VA: 0x62FD2B8 Slot: 19
	public override bool TryAcceptInGameTip(string key) { }

	// RVA: 0x62FD468 Offset: 0x62FD468 VA: 0x62FD468
	public void ShowPopupMessageByKeyAndDepth(string key, int depth, float duration = 2, bool force = false, bool recordBroadcastLog = false) { }

	// RVA: 0x62FD830 Offset: 0x62FD830 VA: 0x62FD830 Slot: 22
	public override void ShowPopupMessage(string message, float duration = 2, bool forceShow = false) { }

	// RVA: 0x62FD8DC Offset: 0x62FD8DC VA: 0x62FD8DC Slot: 20
	protected override void ShowPopupMessageWithBroadcastKey(string message, float duration, bool forceShow, string broadcastKey) { }

	// RVA: 0x62FDA8C Offset: 0x62FDA8C VA: 0x62FDA8C
	public void ShowCenterUpTeammateTips(string message, float duration = 2, string broadcastKey) { }

	// RVA: 0x62FDD08 Offset: 0x62FDD08 VA: 0x62FDD08
	public void ShowLagHintPopupMessage() { }

	// RVA: 0x62FD5A0 Offset: 0x62FD5A0 VA: 0x62FD5A0
	public void ShowPopupMessageByDepth(string message, int depth, float duration = 2, bool force = false, string broadcastKey) { }

	// RVA: 0x62FDE60 Offset: 0x62FDE60 VA: 0x62FDE60
	public void ShowPopupMessageNoAnim(string message, float duration = 2) { }

	// RVA: 0x62FE0C0 Offset: 0x62FE0C0 VA: 0x62FE0C0
	public void ShowSpecialPopupMessage(GameBannerInfo info, BKOAICCOHNF z) { }

	// RVA: 0x62FE22C Offset: 0x62FE22C VA: 0x62FE22C
	public UIHudPopupController ShowPopupMessageWithoutAutoHide(string message) { }

	// RVA: 0x62FE324 Offset: 0x62FE324 VA: 0x62FE324
	public void ShowLowPopupMessage(string message, float duration = 2) { }

	// RVA: 0x62FE490 Offset: 0x62FE490 VA: 0x62FE490
	public void ShowCreditBehaviorPopupMessage(string message) { }

	// RVA: 0x62FE5DC Offset: 0x62FE5DC VA: 0x62FE5DC
	public void ClosePopup() { }

	// RVA: 0x62FE73C Offset: 0x62FE73C VA: 0x62FE73C
	public void ClosePopupOnly() { }

	// RVA: 0x62FE81C Offset: 0x62FE81C VA: 0x62FE81C
	public bool CheckCanShowNoobPopup() { }

	// RVA: 0x62FE9DC Offset: 0x62FE9DC VA: 0x62FE9DC
	public bool IsNoobPopupBlockingPOIDisplay() { }

	// RVA: 0x62FEAAC Offset: 0x62FEAAC VA: 0x62FEAAC
	private bool ShouldUseRoomOBFreeNameHud() { }

	// RVA: 0x62FEBB8 Offset: 0x62FEBB8 VA: 0x62FEBB8
	private void TryAddRoomOBFreeNameHud(HMGPJFPFGNN pID, bool isLocalPlayer) { }

	// RVA: 0x62FEDD4 Offset: 0x62FEDD4 VA: 0x62FEDD4
	private void TryRemoveRoomOBFreeNameHud(HMGPJFPFGNN pID) { }

	[IDTag(1)]
	// RVA: 0x62FEFD4 Offset: 0x62FEFD4 VA: 0x62FEFD4
	private void OnAddPlayer(GEvent data) { }

	// RVA: 0x62FFDF8 Offset: 0x62FFDF8 VA: 0x62FFDF8
	public void ShowNoobPopup() { }

	// RVA: 0x6301380 Offset: 0x6301380 VA: 0x6301380
	private void PreloadBRTutorialCDN() { }

	// RVA: 0x630156C Offset: 0x630156C VA: 0x630156C
	public bool ShowTutorialFightWithTeammate() { }

	// RVA: 0x6301704 Offset: 0x6301704 VA: 0x6301704
	public bool ShowTutorialTeammateScoreBoard() { }

	// RVA: 0x6301920 Offset: 0x6301920 VA: 0x6301920
	public void ShowHackerDetectedUI(Action OnNormalMatchEnd, bool isHackerTeam = false) { }

	// RVA: 0x6301B2C Offset: 0x6301B2C VA: 0x6301B2C
	public void ShowType3VoidDrawUI(Action onConfirm) { }

	// RVA: 0x6301C3C Offset: 0x6301C3C VA: 0x6301C3C
	private void StopPlayerSightingAndResetZoom(Player player) { }

	// RVA: 0x6301E2C Offset: 0x6301E2C VA: 0x6301E2C
	public void ShowChickenShowTimeUI(Action OnNormalMatchEnd, int rank = 0) { }

	// RVA: 0x6302160 Offset: 0x6302160 VA: 0x6302160
	private bool CanShowLoserAudio(int rank) { }

	// RVA: 0x630228C Offset: 0x630228C VA: 0x630228C
	public void CloseChickenShowTimeUI() { }

	// RVA: 0x6302370 Offset: 0x6302370 VA: 0x6302370
	private void ShowFriendObserverQuitWnd() { }

	// RVA: 0x63024BC Offset: 0x63024BC VA: 0x63024BC
	private void ShowSpectateEndQuitWnd(int countDownTime, Action onQuit) { }

	// RVA: 0x6302A5C Offset: 0x6302A5C VA: 0x6302A5C
	private void localObserverRequestToQuit() { }

	// RVA: 0x630339C Offset: 0x630339C VA: 0x630339C
	private void GameAdminQuitToLobby() { }

	// RVA: 0x63034A8 Offset: 0x63034A8 VA: 0x63034A8
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x6305B30 Offset: 0x6305B30 VA: 0x6305B30
	private void CheckStreamReady() { }

	// RVA: 0x6305D60 Offset: 0x6305D60 VA: 0x6305D60 Slot: 34
	protected virtual void CloseHUDMask() { }

	// RVA: 0x62DBF24 Offset: 0x62DBF24 VA: 0x62DBF24
	private void NotifyGsLoadingEnd() { }

	// RVA: 0x63062C0 Offset: 0x63062C0 VA: 0x63062C0
	private void OnAddSpectator() { }

	// RVA: 0x630631C Offset: 0x630631C VA: 0x630631C
	private void OnAddObserver(uint data) { }

	// RVA: 0x63068E4 Offset: 0x63068E4 VA: 0x63068E4
	private void OnLocalPlayerRevive() { }

	// RVA: 0x6306F74 Offset: 0x6306F74 VA: 0x6306F74
	private void OnRemovePlayer(uint data) { }

	// RVA: 0x6307EA4 Offset: 0x6307EA4 VA: 0x6307EA4
	private void OnUGCKickOutPlayer() { }

	// RVA: 0x6308F70 Offset: 0x6308F70 VA: 0x6308F70
	private void OnLocalPlayerDeadShowResult() { }

	// RVA: 0x6309494 Offset: 0x6309494 VA: 0x6309494
	private void OnMatchEnd() { }

	// RVA: 0x6309700 Offset: 0x6309700 VA: 0x6309700
	private bool IsCustomMatchResult() { }

	// RVA: 0x6307FEC Offset: 0x6307FEC VA: 0x6307FEC
	private void OnShowMatchResult(object[] data) { }

	// RVA: 0x63098F8 Offset: 0x63098F8 VA: 0x63098F8
	private bool NeedReleaseMemory(Type type) { }

	// RVA: 0x630A5E4 Offset: 0x630A5E4 VA: 0x630A5E4 Slot: 35
	protected virtual Type GetMatchResultType() { }

	// RVA: 0x6309C90 Offset: 0x6309C90 VA: 0x6309C90
	private void OpenMatchResultUI(bool closeAll, bool releaseMemory, Type type, bool keepScene, bool createAvatar) { }

	// RVA: 0x62DAC64 Offset: 0x62DAC64 VA: 0x62DAC64
	private void StopOpenMatchResultCorInNeed() { }

	[IteratorStateMachine]
	// RVA: 0x630A6FC Offset: 0x630A6FC VA: 0x630A6FC
	private IEnumerator ReleaseMemoryAndOpenMatchResult(Type type, bool keepScene, bool createAvatar) { }

	// RVA: 0x630A7F0 Offset: 0x630A7F0 VA: 0x630A7F0
	private void ReleaseResultPlayerAnim(HGLGCJPLLHH match) { }

	// RVA: 0x630AAB8 Offset: 0x630AAB8 VA: 0x630AAB8 Slot: 36
	protected virtual void CloseAllUIs() { }

	// RVA: 0x630B424 Offset: 0x630B424 VA: 0x630B424 Slot: 37
	protected virtual void OnHudSettingChanged() { }

	// RVA: 0x62F144C Offset: 0x62F144C VA: 0x62F144C
	private void ApplyAdminAbuseCompactHudConfig() { }

	// RVA: 0x62E6CB0 Offset: 0x62E6CB0 VA: 0x62E6CB0
	public void ChangeHudConfig(UIBaseController ctrl, string configName) { }

	// RVA: 0x630C5C0 Offset: 0x630C5C0 VA: 0x630C5C0
	public void ChangeInGamePhotoVerticalHud(UIBaseController ctrl, string configName) { }

	// RVA: 0x630B6D0 Offset: 0x630B6D0 VA: 0x630B6D0
	private void AdjustHudApperance(Type t, Transform parent, bool isDefaultConfig = false) { }

	// RVA: 0x630C86C Offset: 0x630C86C VA: 0x630C86C
	private void AdjustSpectatorTargetHudView(UIBaseController hudCtrl, HudConfigItem refConf, float notchSize = 0) { }

	// RVA: 0x630C8F0 Offset: 0x630C8F0 VA: 0x630C8F0
	public void ShowSpeedCtrl(bool flag) { }

	// RVA: 0x630CA1C Offset: 0x630CA1C VA: 0x630CA1C
	private void OnHudNormalSettingChanged() { }

	// RVA: 0x630CEE0 Offset: 0x630CEE0 VA: 0x630CEE0
	private void OnReportCheatClick(UiReportCheatOpenContext ctx) { }

	// RVA: 0x630D2CC Offset: 0x630D2CC VA: 0x630D2CC
	public UIHudReportNewController ShowHudReport(ulong userId, string name, HMGPJFPFGNN playerID, bool InGame, bool closeOnHit, UIModelReport.EReportMethod reportMethod, Action onReportConfirmed) { }

	// RVA: 0x630D0F4 Offset: 0x630D0F4 VA: 0x630D0F4
	private bool SendQuickReport(ulong userId, HMGPJFPFGNN playerID) { }

	// RVA: 0x630D978 Offset: 0x630D978 VA: 0x630D978
	private void OnReportFeedback(ReportFeedbackData ctx) { }

	// RVA: 0x630DD74 Offset: 0x630DD74 VA: 0x630DD74
	private bool OnEscapeClick() { }

	// RVA: 0x630DE44 Offset: 0x630DE44 VA: 0x630DE44
	private void ShowBackToLobbyDialog() { }

	// RVA: 0x630E01C Offset: 0x630E01C VA: 0x630E01C
	private void OnUIQuitGameRequest(UiQuitGameContext param) { }

	// RVA: 0x6302ABC Offset: 0x6302ABC VA: 0x6302ABC
	public void RequestQuitMatch(bool playerRequestQuit = false, bool skipConfirm = false) { }

	// RVA: 0x630F784 Offset: 0x630F784 VA: 0x630F784
	private void SpectaoQuitMatch(MatchGame game) { }

	// RVA: 0x630F8A0 Offset: 0x630F8A0 VA: 0x630F8A0
	private void FriendObserverQuitMatch(MatchGame game) { }

	// RVA: 0x630E43C Offset: 0x630E43C VA: 0x630E43C
	private void FriendObserverRequestQuitMatch(MatchGame game, bool skipConfirm) { }

	// RVA: 0x630E294 Offset: 0x630E294 VA: 0x630E294
	private void RoomSpectatorRequestQuitMatch(MatchGame game, bool skipConfirm = false) { }

	// RVA: 0x630E0B4 Offset: 0x630E0B4 VA: 0x630E0B4
	private void ReplayQuitMatch(bool skipConfirm = false) { }

	// RVA: 0x630F9BC Offset: 0x630F9BC VA: 0x630F9BC
	private bool IsCurrentGameDelayExitActivated() { }

	// RVA: 0x630E618 Offset: 0x630E618 VA: 0x630E618
	private void NormalPlayerRequestQuitMatch(MatchGame game, bool playerRequestQuit = false, bool skipConfirm = false) { }

	// RVA: 0x630FC8C Offset: 0x630FC8C VA: 0x630FC8C
	private void OnAddDetector(DetectorMapObjectModel ctx) { }

	// RVA: 0x630FD70 Offset: 0x630FD70 VA: 0x630FD70
	protected void OpenHudEmoji() { }

	// RVA: 0x630FEC0 Offset: 0x630FEC0 VA: 0x630FEC0
	internal void EnsureHudEmojiOpened() { }

	// RVA: 0x6310010 Offset: 0x6310010 VA: 0x6310010
	public void OnOpenHGTweenTips(string text, float value1) { }

	// RVA: 0x6310284 Offset: 0x6310284 VA: 0x6310284
	private void OnOpenReceiveRewardCtrl(UiObserverIngameReceiveRewardContext ctx) { }

	// RVA: 0x6310644 Offset: 0x6310644 VA: 0x6310644
	public void OnOpenTweenTips(UiOpentweentipsContext ctx) { }

	// RVA: 0x6310804 Offset: 0x6310804 VA: 0x6310804
	private void PlayTweenTips(UIHudTweenTipsData data, bool forcePlay = false, Action onPlay) { }

	// RVA: 0x6310964 Offset: 0x6310964 VA: 0x6310964
	protected bool TryGetTweenTipsMessagePosition(out Vector3 position) { }

	// RVA: 0x6310A14 Offset: 0x6310A14 VA: 0x6310A14
	public void OnMutiTweenTips(UiOpenmutitipsContext data) { }

	// RVA: 0x6310B84 Offset: 0x6310B84 VA: 0x6310B84
	public void OnOpenBannerTweenTips(UiOpenBannertweentipsContext ctx) { }

	// RVA: 0x6310DF8 Offset: 0x6310DF8 VA: 0x6310DF8
	private void OnOpenTweenTipsWithIcon(UiOpentweentipsWithIconContext ctx) { }

	// RVA: 0x63110D4 Offset: 0x63110D4 VA: 0x63110D4 Slot: 21
	protected override void DispatchTweenTipsWithIcon(UiOpentweentipsWithIconContext context, bool forcePlay) { }

	// RVA: 0x6310E60 Offset: 0x6310E60 VA: 0x6310E60
	private void ShowTweenTipsWithIcon(UiOpentweentipsWithIconContext ctx, bool forcePlay) { }

	// RVA: 0x63112FC Offset: 0x63112FC VA: 0x63112FC
	public void HideTweenTipsWithIcon() { }

	// RVA: 0x6311384 Offset: 0x6311384 VA: 0x6311384
	private void OnOpenTweenTipsWithIconAndBG(UiOpentweentipsWithIconBgContext ctx) { }

	// RVA: 0x6311438 Offset: 0x6311438 VA: 0x6311438
	public void ShowTweenTipsWithIconAndBG(UiOpentweentipsWithIconBgContext ctx, ResourceID backgroundEffect) { }

	// RVA: 0x63116B8 Offset: 0x63116B8 VA: 0x63116B8
	private void OnOpenTweenTipsWithIconUseEvent(GEvent data) { }

	// RVA: 0x6311DB4 Offset: 0x6311DB4 VA: 0x6311DB4
	public uint PlayExcutionEffect(ResourceID inResID, float inAutoDestroyTime, bool onTopper = true) { }

	// RVA: 0x6311ECC Offset: 0x6311ECC VA: 0x6311ECC
	private void OnTechAirdropCreate(uint skinType) { }

	// RVA: 0x63120F4 Offset: 0x63120F4 VA: 0x63120F4
	private void OnTechAirdropUnlock(uint skinType, bool win) { }

	// RVA: 0x6312238 Offset: 0x6312238 VA: 0x6312238
	public void ShowSnowSlideGrabRotateResult(uint level) { }

	// RVA: 0x63124C8 Offset: 0x63124C8 VA: 0x63124C8
	private void ShowMapThrowerTipsWithTeamIndexTips(ResourceID iconResId, int teammateIndex, string str) { }

	// RVA: 0x63127A0 Offset: 0x63127A0 VA: 0x63127A0
	private void ShowMapThrowerSuccessTips(uint itemId) { }

	// RVA: 0x63128BC Offset: 0x63128BC VA: 0x63128BC
	public void OnUseMapThrowerSuccess(HMGPJFPFGNN playerID, uint itemId, ulong uniqueID, Vector3 pos, uint objectId, DJPPHMNBDGN levelObjectType) { }

	// RVA: 0x6312F50 Offset: 0x6312F50 VA: 0x6312F50
	private void TryShowMapThrowerBtn() { }

	// RVA: 0x63135D4 Offset: 0x63135D4 VA: 0x63135D4
	private void OnMapThrowerCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x631379C Offset: 0x631379C VA: 0x631379C
	private bool IsMapThrowerPhaseForEmoteJoinPriority() { }

	// RVA: 0x63138DC Offset: 0x63138DC VA: 0x63138DC
	public bool IsMapThrowerUseBtnVisibleForEmoteYield() { }

	// RVA: 0x63139C0 Offset: 0x63139C0 VA: 0x63139C0
	public void SyncEmoteJoinWithMapThrowerVisibility() { }

	// RVA: 0x6313428 Offset: 0x6313428 VA: 0x6313428
	private void TryRestoreEmoteJoinHudActionAfterMapThrowerGone() { }

	// RVA: 0x63132C8 Offset: 0x63132C8 VA: 0x63132C8
	private void TryHideEmoteJoinHudActionForMapThrower() { }

	// RVA: 0x6313B3C Offset: 0x6313B3C VA: 0x6313B3C
	private void OnShowCrosshairsAndFireBtnEffect(GEvent gEvent) { }

	// RVA: 0x6313ECC Offset: 0x6313ECC VA: 0x6313ECC
	private void AttachCrosshairsAndFireBtnEffectToTarget(string targetName, ResourceID effectResID, float delayTime) { }

	// RVA: 0x62FCEDC Offset: 0x62FCEDC VA: 0x62FCEDC
	private void ClearCrosshairsAndFireBtnEffect(bool needClear) { }

	// RVA: 0x6314214 Offset: 0x6314214 VA: 0x6314214
	private void OnTechBuildOpen() { }

	// RVA: 0x6314454 Offset: 0x6314454 VA: 0x6314454
	public void OpenEightsCSTrainTips(string titleString, string descString, ResourceID iconRes) { }

	// RVA: 0x631474C Offset: 0x631474C VA: 0x631474C
	public UIHudCameraInGameController get_CameraInGameCtrl() { }

	// RVA: 0x63147A4 Offset: 0x63147A4 VA: 0x63147A4
	public UIPanel get_UIHudCameraInGamePanel() { }

	// RVA: 0x63148E4 Offset: 0x63148E4 VA: 0x63148E4
	public float get_CameraModeSettingAlpha() { }

	// RVA: 0x631493C Offset: 0x631493C VA: 0x631493C
	public void set_CameraModeSettingAlpha(float value) { }

	// RVA: 0x6314D68 Offset: 0x6314D68 VA: 0x6314D68
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x63149AC Offset: 0x63149AC VA: 0x63149AC
	private void RefreshHUDAlphaByCameraMode() { }

	// RVA: 0x63151A0 Offset: 0x63151A0 VA: 0x63151A0
	private void OnVedioRecordBeforeStartEnd(bool isSuccess) { }

	// RVA: 0x6315238 Offset: 0x6315238 VA: 0x6315238
	private void OnCameraModeStateChanged(int state) { }

	// RVA: 0x631532C Offset: 0x631532C VA: 0x631532C
	public void SetCameraEntryPos(bool isSkyDiving) { }

	// RVA: 0x631549C Offset: 0x631549C VA: 0x631549C
	public void AdjustCameraEntryByCustomRoomSetting() { }

	// RVA: 0x63155C0 Offset: 0x63155C0 VA: 0x63155C0
	private void OnOpenLuckyDrawBox(LevelLuckyDrawBox ctx) { }

	// RVA: 0x63158D8 Offset: 0x63158D8 VA: 0x63158D8
	public bool CheckLuckyDrawBoxOpen() { }

	// RVA: 0x631598C Offset: 0x631598C VA: 0x631598C
	private void OnSeafoodAddLittleGirl(LevelSeafoodLittleGirl ctx) { }

	// RVA: 0x6315C28 Offset: 0x6315C28 VA: 0x6315C28
	private void OnShowItemMarkPlayerDeadBtn(UiShowPlayerDeadPinEnemyBtnContext ctx) { }

	// RVA: 0x6315D4C Offset: 0x6315D4C VA: 0x6315D4C
	private void OnAIChatInGameChanged(bool isOpen) { }

	[CompilerGenerated]
	// RVA: 0x6315DBC Offset: 0x6315DBC VA: 0x6315DBC
	public bool get_BLastEnteredTriggerWithHud() { }

	[CompilerGenerated]
	// RVA: 0x6315DC4 Offset: 0x6315DC4 VA: 0x6315DC4
	public void set_BLastEnteredTriggerWithHud(bool value) { }

	// RVA: 0x6315DCC Offset: 0x6315DCC VA: 0x6315DCC
	private void OnEnterTriggerWithHud(int param1, int param2) { }

	// RVA: 0x6315E44 Offset: 0x6315E44 VA: 0x6315E44
	private void OnHudLoadoutFeedbackTips(UiHudLoadoutFeedbackTipsContext ctx) { }

	// RVA: 0x6316154 Offset: 0x6316154 VA: 0x6316154
	private void OnRecvQuickChatVoice(HudRecvQuickChatMessageContext context) { }

	// RVA: 0x63161C4 Offset: 0x63161C4 VA: 0x63161C4
	protected bool IsQuickChatHudDisabledByAdmin() { }

	// RVA: 0x631627C Offset: 0x631627C VA: 0x631627C
	private void DisableQuickChatHudForAdminSession() { }

	// RVA: 0x6316358 Offset: 0x6316358 VA: 0x6316358
	private void OnHudAdminAbuseStateInfo(bool isReJoin) { }

	// RVA: 0x63163B8 Offset: 0x63163B8 VA: 0x63163B8
	private void OnHudAdminAbuseBannerTips(UiHudAdminabuseBannerTipsContext data) { }

	// RVA: 0x631651C Offset: 0x631651C VA: 0x631651C
	private void OnHudAdminAbuseKillEventStart(UiHudAdminabuseEventStartContext data) { }

	// RVA: 0x63169A0 Offset: 0x63169A0 VA: 0x63169A0
	private void OnHudAdminAbuseKillEventShowBottomTips(UiHudAdminabuseEventShowBottomtipsContext ctx) { }

	// RVA: 0x6316C04 Offset: 0x6316C04 VA: 0x6316C04
	private void OnHudAdminAbuseKillEventEnd(UiHudAdminabuseEventEndContext data) { }

	[IDTag(1)]
	// RVA: 0x631707C Offset: 0x631707C VA: 0x631707C
	private void ShowMissionEffect(GEvent data) { }

	// RVA: 0x631116C Offset: 0x631116C VA: 0x631116C
	private Action CreateMissionEffectOnPlay(ResourceID effectRes, string texRes, int customID, float duration, bool upShow = false, bool useNewEffect = false, float uvx = 0, float uvy = 0) { }

	[IDTag(0)]
	// RVA: 0x6317460 Offset: 0x6317460 VA: 0x6317460
	private void ShowMissionEffect(ResourceID effectRes, string texRes, int customID, float duration, bool upShow = false, bool useNewEffect = false, float uvx = 0, float uvy = 0) { }

	// RVA: 0x631778C Offset: 0x631778C VA: 0x631778C
	public void OnLocalTeamFinishGame() { }

	// RVA: 0x6317870 Offset: 0x6317870 VA: 0x6317870 Slot: 38
	protected virtual void SetEmotionPanelVisible() { }

	// RVA: 0x6317B30 Offset: 0x6317B30 VA: 0x6317B30
	private void CloseEmotionPanel() { }

	// RVA: 0x6317CD4 Offset: 0x6317CD4 VA: 0x6317CD4
	private void SetMessagePanelVisible() { }

	// RVA: 0x63180C0 Offset: 0x63180C0 VA: 0x63180C0
	private void SetVoiceToTextPanelVisible(bool isShow) { }

	// RVA: 0x6306E90 Offset: 0x6306E90 VA: 0x6306E90
	private void CloseMessagePanel() { }

	// RVA: 0x631847C Offset: 0x631847C VA: 0x631847C
	private void SetRouletteChatPanelVisible(HudRouletteChatCtrlContext ctx) { }

	// RVA: 0x6318834 Offset: 0x6318834 VA: 0x6318834
	private void SetRouletteMedkitPanelVisible(HudRouletteMedkitCtrlContext ctx) { }

	// RVA: 0x6318BEC Offset: 0x6318BEC VA: 0x6318BEC
	private void SetRouletteMapThrowerPanelVisible(GEvent param) { }

	// RVA: 0x6318FB0 Offset: 0x6318FB0 VA: 0x6318FB0
	private void SetRouletteGrenadePanelVisible(GEvent param) { }

	// RVA: 0x631935C Offset: 0x631935C VA: 0x631935C
	private UIHudVehicleAsMissileTargetControllerBase OpenVehicleTargetUIInNeed(Entity e) { }

	// RVA: -1 Offset: -1
	private T OpenVehicleUIInNeed<TKEY, T>(TKEY v, ref Dictionary<TKEY, T> uis) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DB5B0 Offset: 0x79DB5B0 VA: 0x79DB5B0
	|-UIInGameScene.OpenVehicleUIInNeed<object, object>
	*/

	// RVA: -1 Offset: -1
	private TB OpenVehicleUIInNeed<TKEY, T, TB>(TKEY v, ref Dictionary<TKEY, TB> uis) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DB620 Offset: 0x79DB620 VA: 0x79DB620
	|-UIInGameScene.OpenVehicleUIInNeed<object, object, object>
	|
	|-RVA: 0x79DB844 Offset: 0x79DB844 VA: 0x79DB844
	|-UIInGameScene.OpenVehicleUIInNeed<object, __Il2CppFullySharedGenericType, object>
	*/

	// RVA: -1 Offset: -1
	private T GetVehicleUI<TKEY, T>(TKEY v, Dictionary<TKEY, T> uis) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DAEA0 Offset: 0x79DAEA0 VA: 0x79DAEA0
	|-UIInGameScene.GetVehicleUI<object, object>
	*/

	// RVA: -1 Offset: -1
	private void RecycleVehicleUI<TKEY, T>(TKEY v, T ui, Dictionary<TKEY, T> uis) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DC92C Offset: 0x79DC92C VA: 0x79DC92C
	|-UIInGameScene.RecycleVehicleUI<object, object>
	*/

	// RVA: 0x6319450 Offset: 0x6319450 VA: 0x6319450
	private void OnPlayerGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x63195C8 Offset: 0x63195C8 VA: 0x63195C8
	private void CheckAndAddVehiclePosUIForPlayer(Player player) { }

	// RVA: 0x6319888 Offset: 0x6319888 VA: 0x6319888
	public void RecycleVehiclePosUI(Vehicle v, UIHudVehiclePosController ui) { }

	// RVA: 0x6319934 Offset: 0x6319934 VA: 0x6319934
	private void OnMissileTargetChange(UiHudMissileTargetChangeContext ctx) { }

	// RVA: 0x6319EE4 Offset: 0x6319EE4 VA: 0x6319EE4
	private void OnMissileAimingTargetChange(UiDriverAimingTargetChangeContext ctx) { }

	// RVA: 0x631A240 Offset: 0x631A240 VA: 0x631A240
	public void RecycleMissileTargetUI(Entity v, UIHudVehicleAsMissileTargetControllerBase ui) { }

	// RVA: 0x631A2EC Offset: 0x631A2EC VA: 0x631A2EC
	public void ShowInGameMovingStick(bool flag) { }

	// RVA: 0x631A418 Offset: 0x631A418 VA: 0x631A418
	private void ShowReconnectTip(bool show) { }

	// RVA: 0x631A6E0 Offset: 0x631A6E0 VA: 0x631A6E0
	public void OnMatchResultScreenshotRequest(UIMatchResultScreenshotController.MatchResultScreenshotData ctx) { }

	// RVA: 0x631A83C Offset: 0x631A83C VA: 0x631A83C
	private void OnLocalPlayerHitOthers(GEvent data) { }

	// RVA: 0x631B09C Offset: 0x631B09C VA: 0x631B09C Slot: 39
	protected virtual void OnHandleLocalPlayerHitOther(HMGPJFPFGNN damager, HMGPJFPFGNN target) { }

	// RVA: 0x631B128 Offset: 0x631B128 VA: 0x631B128
	private void OnLocalPlayerHitObjects(LocalplayerHitObjectsContext ctx) { }

	// RVA: 0x631B5E4 Offset: 0x631B5E4 VA: 0x631B5E4
	private void OnLocalPlayerHitPosition(LocalplayerHitPositionContext data) { }

	// RVA: 0x631BAA4 Offset: 0x631BAA4 VA: 0x631BAA4
	public void RecycleEnemyHudName(HMGPJFPFGNN id) { }

	// RVA: 0x631BCCC Offset: 0x631BCCC VA: 0x631BCCC Slot: 40
	protected virtual void AddTeammateHud(HMGPJFPFGNN id) { }

	// RVA: 0x631C07C Offset: 0x631C07C VA: 0x631C07C
	public UIHudNameController GetTeamHudByPlayerID(HMGPJFPFGNN id) { }

	// RVA: 0x63041C0 Offset: 0x63041C0 VA: 0x63041C0
	private void RefreshTeammateHud(Dictionary<HMGPJFPFGNN, Player> teammates) { }

	// RVA: 0x631C228 Offset: 0x631C228 VA: 0x631C228
	public void RefreshTeammateHudAfterDeadGhostRevive() { }

	// RVA: 0x631C630 Offset: 0x631C630 VA: 0x631C630
	public void RecycleTeammateHudName(HMGPJFPFGNN id) { }

	// RVA: 0x62FC36C Offset: 0x62FC36C VA: 0x62FC36C
	public void DestroyTeamMateHudNameWeaponPower() { }

	// RVA: 0x631C858 Offset: 0x631C858 VA: 0x631C858 Slot: 41
	protected virtual void OnPlayerFactionChanged(Player ctx) { }

	// RVA: 0x6300A60 Offset: 0x6300A60 VA: 0x6300A60
	private void OnPlayerIdentityChanged(PlayerIdentiyChangedContext ctx) { }

	// RVA: 0x63053CC Offset: 0x63053CC VA: 0x63053CC
	public void RefreshIdentityHud(HMGPJFPFGNN id) { }

	// RVA: 0x631C8B4 Offset: 0x631C8B4 VA: 0x631C8B4
	private void BindIdentityHud(HMGPJFPFGNN id) { }

	// RVA: 0x6307894 Offset: 0x6307894 VA: 0x6307894
	public void RecycleIdentiyHud(HMGPJFPFGNN id) { }

	// RVA: 0x62FFB78 Offset: 0x62FFB78 VA: 0x62FFB78
	public void BindLocalPlayerWeaponPowerIconHud(HMGPJFPFGNN id) { }

	// RVA: 0x6307D34 Offset: 0x6307D34 VA: 0x6307D34
	public void RecycleWeaponPowerIconHud(HMGPJFPFGNN id) { }

	// RVA: 0x63058E8 Offset: 0x63058E8 VA: 0x63058E8
	public void RefreshInfectionHPHud(HMGPJFPFGNN id) { }

	// RVA: 0x62FF990 Offset: 0x62FF990 VA: 0x62FF990
	private void BindInfectionHPHud(HMGPJFPFGNN id) { }

	// RVA: 0x6307AE4 Offset: 0x6307AE4 VA: 0x6307AE4
	public void RecycleInfectionHPHud(HMGPJFPFGNN id) { }

	// RVA: 0x631CD28 Offset: 0x631CD28 VA: 0x631CD28
	private void RefreshEnermyPoint(UiHudShowEnermyPointContext ctx) { }

	// RVA: 0x6305324 Offset: 0x6305324 VA: 0x6305324
	private void ClearSelfBeMarkIceWallPoint() { }

	// RVA: 0x6305378 Offset: 0x6305378 VA: 0x6305378
	private void CancelClearBeMarkIceWallPointDelayCall() { }

	// RVA: 0x631CD84 Offset: 0x631CD84 VA: 0x631CD84
	private void RefreshSantinoDummyBombMarkEnemyPoint(UiRefreshSantinodummyBombMarkInfoPointContext ctx) { }

	// RVA: 0x631D0C4 Offset: 0x631D0C4 VA: 0x631D0C4
	private void RefreshCuringEnemyPoint() { }

	// RVA: 0x631D118 Offset: 0x631D118 VA: 0x631D118
	public void RefreshBanAvtiveSkillPoint(uint playerID, float showTime) { }

	// RVA: 0x631D7A4 Offset: 0x631D7A4 VA: 0x631D7A4
	public void RecycleBanAvtiveSkillPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631D94C Offset: 0x631D94C VA: 0x631D94C
	public void ClearAllMarkIceWallNearbyEnemyPoint() { }

	// RVA: 0x631D9A0 Offset: 0x631D9A0 VA: 0x631D9A0
	public void ShowScannerMarkerEnemyPoint(HMGPJFPFGNN playerID, int endTime) { }

	// RVA: 0x631DA1C Offset: 0x631DA1C VA: 0x631DA1C
	public void RefreshDeliverySkillMarkEnemyPoint(UiHudShowDeliveryskillEnermyPointContext ctx) { }

	// RVA: 0x631DC54 Offset: 0x631DC54 VA: 0x631DC54
	public void ShowDeliveryMarkEnemyPoint(object[] data) { }

	// RVA: 0x631DCB0 Offset: 0x631DCB0 VA: 0x631DCB0
	public void RecycleDeliveryMarkEnemyPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631DD1C Offset: 0x631DD1C VA: 0x631DD1C
	public void RecycleScannerMarkerEnemyPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631DD88 Offset: 0x631DD88 VA: 0x631DD88
	public void RecycleIceWallNearbyEnemyPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631DDF4 Offset: 0x631DDF4 VA: 0x631DDF4
	public void RecycleSantinoDummyBombMarkbyEnemyPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631DF94 Offset: 0x631DF94 VA: 0x631DF94
	public void RecycleEnermyPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631E000 Offset: 0x631E000 VA: 0x631E000
	public void RecycleCuringEnemyPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631E06C Offset: 0x631E06C VA: 0x631E06C
	public void RecycleRevengeInfoPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631E20C Offset: 0x631E20C VA: 0x631E20C
	private void RecycleSlowdownMarkEnemyPoint(HMGPJFPFGNN id) { }

	// RVA: 0x631E278 Offset: 0x631E278 VA: 0x631E278
	private void OnSlowDownMarkShow(UiHudSlowdownMarkContext ctx) { }

	// RVA: 0x631E530 Offset: 0x631E530 VA: 0x631E530
	private void ShowSlowDownMarkEnemyPoint(uint playerId, int endTime) { }

	// RVA: 0x630734C Offset: 0x630734C VA: 0x630734C
	internal void RemoveNameHud(HMGPJFPFGNN id) { }

	// RVA: 0x631E5E0 Offset: 0x631E5E0 VA: 0x631E5E0
	private void ShowAirEPTopPlayer(UiIngameShowElitepassTopPlayerContext ctx) { }

	// RVA: 0x631E7DC Offset: 0x631E7DC VA: 0x631E7DC
	private void HideMiniRank() { }

	// RVA: 0x631EA20 Offset: 0x631EA20 VA: 0x631EA20
	private void ShowHudElitePass(bool flag) { }

	// RVA: 0x631EB0C Offset: 0x631EB0C VA: 0x631EB0C Slot: 42
	protected virtual void OnJoinMatchFinished() { }

	// RVA: 0x631F094 Offset: 0x631F094 VA: 0x631F094
	public void OnRedEnvelopeUsed(Player ctx) { }

	// RVA: 0x631F2B4 Offset: 0x631F2B4 VA: 0x631F2B4
	public bool GetRedEnvelopeOwner(HMGPJFPFGNN pid, out UIHudNameRedEnvelopeOwnerController ctrl) { }

	// RVA: 0x631F394 Offset: 0x631F394 VA: 0x631F394
	public void OnRedEnvelopeReceived(UiRedEnvelopeReceivedContext param) { }

	// RVA: 0x631F614 Offset: 0x631F614 VA: 0x631F614
	public void OnRedEnvelopeReceiveHudDismiss(UIHudNameRedEnvelopeReceiverController ctx) { }

	// RVA: 0x631F70C Offset: 0x631F70C VA: 0x631F70C
	private void OnRedEnvelopeClose() { }

	// RVA: 0x631AD8C Offset: 0x631AD8C VA: 0x631AD8C
	public void OnHypeRelatedPlayerHit(HMGPJFPFGNN pID, int level) { }

	// RVA: 0x631F8FC Offset: 0x631F8FC VA: 0x631F8FC
	private void OnAddPet(UiHudPetAddContext ctx) { }

	// RVA: 0x631FB08 Offset: 0x631FB08 VA: 0x631FB08
	public void OnPreloadLoaded() { }

	// RVA: 0x6300504 Offset: 0x6300504 VA: 0x6300504
	private void CheckToCloseHUDMask() { }

	// RVA: 0x631FC08 Offset: 0x631FC08 VA: 0x631FC08
	private void OnAddLocalTeammateForVoice() { }

	// RVA: 0x631FD88 Offset: 0x631FD88 VA: 0x631FD88
	private void OnJoinedVoiceRoom() { }

	// RVA: 0x631FFBC Offset: 0x631FFBC VA: 0x631FFBC
	private void OnNotifyBeHinted(int value, bool markTimeBeReduced) { }

	// RVA: 0x6320290 Offset: 0x6320290 VA: 0x6320290
	private void OnPVEBuyReviveSuccess(uint revivePID) { }

	// RVA: 0x632046C Offset: 0x632046C VA: 0x632046C
	private void OnPlayerLanding() { }

	// RVA: 0x63204C4 Offset: 0x63204C4 VA: 0x63204C4
	private void HidePVEReviveUI() { }

	// RVA: 0x63205A8 Offset: 0x63205A8 VA: 0x63205A8 Slot: 43
	protected virtual void OnPlayerGodBegin(float godEndTime) { }

	// RVA: 0x63207CC Offset: 0x63207CC VA: 0x63207CC
	public void DisableMask() { }

	// RVA: 0x63208A0 Offset: 0x63208A0 VA: 0x63208A0
	private void ShowBlackMaskAnim(UiShowBlackmaskAnimContext ctx) { }

	// RVA: 0x6320A50 Offset: 0x6320A50 VA: 0x6320A50
	protected void ShowObserverLeaderboard() { }

	// RVA: 0x6320B58 Offset: 0x6320B58 VA: 0x6320B58 Slot: 44
	protected virtual void ReInitAndShowLeaderboard() { }

	// RVA: 0x6320CAC Offset: 0x6320CAC VA: 0x6320CAC
	protected void ShowLeaderboard() { }

	// RVA: 0x6320DBC Offset: 0x6320DBC VA: 0x6320DBC
	public void SetDelayShowCSShopTime(float time) { }

	// RVA: 0x6320EB4 Offset: 0x6320EB4 VA: 0x6320EB4
	public float GetDelayShowCSShopTime() { }

	// RVA: 0x6321088 Offset: 0x6321088 VA: 0x6321088 Slot: 45
	protected virtual void ShowCSShop(UiHudShowCsshopContext data) { }

	// RVA: 0x63216E8 Offset: 0x63216E8 VA: 0x63216E8 Slot: 46
	protected virtual void ShowCSShopProcess() { }

	// RVA: 0x6321F3C Offset: 0x6321F3C VA: 0x6321F3C Slot: 47
	protected virtual void ShowCSShopEntryProgress() { }

	// RVA: 0x6322010 Offset: 0x6322010 VA: 0x6322010
	private void OnMysteryBoxOpen(UiHudOpenMysteryboxContext ctx) { }

	// RVA: 0x6322454 Offset: 0x6322454 VA: 0x6322454
	private void OnQTEUnFreeze(bool flag, bool flag1) { }

	// RVA: 0x63213F0 Offset: 0x63213F0 VA: 0x63213F0
	public void RefreshHEXCSBuildAndShop(bool forceOpen = false) { }

	// RVA: 0x6322990 Offset: 0x6322990 VA: 0x6322990
	private bool IsHEXCSShopRoundActive(Player player) { }

	// RVA: 0x6322B84 Offset: 0x6322B84 VA: 0x6322B84
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x6324CE8 Offset: 0x6324CE8 VA: 0x6324CE8 Slot: 48
	protected virtual void OnInGameShopItemsReady() { }

	// RVA: 0x6325204 Offset: 0x6325204 VA: 0x6325204 Slot: 49
	protected virtual void OnInGameBountyBoxShopItemsReady() { }

	// RVA: 0x632540C Offset: 0x632540C VA: 0x632540C
	private void OnInGameAidDropShopItemsReady() { }

	// RVA: 0x6325928 Offset: 0x6325928 VA: 0x6325928
	public void OpenSupplementShop(uint stationID) { }

	// RVA: 0x6325C24 Offset: 0x6325C24 VA: 0x6325C24
	public void CloseSupplementShop(uint stationID) { }

	// RVA: 0x6325DF4 Offset: 0x6325DF4 VA: 0x6325DF4
	public void OpenPickupProbe(uint probeID) { }

	// RVA: 0x63260DC Offset: 0x63260DC VA: 0x63260DC
	public void ClosePickupProbe(uint probeID) { }

	// RVA: 0x63261E4 Offset: 0x63261E4 VA: 0x63261E4
	public void OnPickupProbeInfo(PickupProbeInfoData data) { }

	// RVA: 0x63262D0 Offset: 0x63262D0 VA: 0x63262D0
	public void OnPickupProbePickupResult(PickupProbePickupResultData data) { }

	// RVA: 0x63263BC Offset: 0x63263BC VA: 0x63263BC
	public void OnPickupProbePickupBroadcast(PickupProbePickupBroadcastData data) { }

	// RVA: 0x6326564 Offset: 0x6326564 VA: 0x6326564
	public void OnSupplementShopInfo(ILABMLKAAII msg) { }

	// RVA: 0x6326650 Offset: 0x6326650 VA: 0x6326650
	private void OnInGamePersonalShopItemsReady() { }

	// RVA: 0x6326E20 Offset: 0x6326E20 VA: 0x6326E20
	private void OnInGameMapThrowerOpen(bool show) { }

	// RVA: 0x6327040 Offset: 0x6327040 VA: 0x6327040
	private void OnInGameBomberMakerOpen(bool show) { }

	// RVA: 0x6327260 Offset: 0x6327260 VA: 0x6327260
	private void OnTechDeviceOpenHudReq(GEvent gEvent) { }

	// RVA: 0x6327344 Offset: 0x6327344 VA: 0x6327344
	private void ShowSplitBombMakerOpen(bool show) { }

	// RVA: 0x63279D4 Offset: 0x63279D4 VA: 0x63279D4
	private void OnRangeShopShowed(UiHudShowInventoryshopContext ctx) { }

	// RVA: 0x6327C94 Offset: 0x6327C94 VA: 0x6327C94
	protected void OnCatagoryRangeShopShowed(UiHudShowInventoryshopContext ctx) { }

	// RVA: 0x632836C Offset: 0x632836C VA: 0x632836C
	private void OnCatagoryRangeShopHided() { }

	// RVA: 0x6328450 Offset: 0x6328450 VA: 0x6328450
	public bool TryOpenCacheShop(uint ShopID) { }

	// RVA: 0x63285D8 Offset: 0x63285D8 VA: 0x63285D8
	protected void OnShowPortalMask(UiHudShowportalmaskContext ctx) { }

	// RVA: 0x6328A98 Offset: 0x6328A98 VA: 0x6328A98
	private void OnShowWarningZone(UiHudShowWarningzoneContext ctx) { }

	// RVA: 0x6328D94 Offset: 0x6328D94 VA: 0x6328D94
	private void OnResetInGameShopUI() { }

	// RVA: 0x6329138 Offset: 0x6329138 VA: 0x6329138
	private void OnShowReviveSelect(UiHudIngameReviveSelectHudContext data) { }

	// RVA: 0x6329C5C Offset: 0x6329C5C VA: 0x6329C5C
	private void OnShowRevivePoint(UiHudShowRevivePointContext ctx) { }

	// RVA: 0x6329F20 Offset: 0x6329F20 VA: 0x6329F20
	private void OnShowCSAirdropGenerator(GEvent param) { }

	// RVA: 0x632A0CC Offset: 0x632A0CC VA: 0x632A0CC
	private void OnHideCSAirdropGenerator(uint id) { }

	// RVA: 0x632A1E4 Offset: 0x632A1E4 VA: 0x632A1E4
	private void OnShowCSItemGenerator(CsitemgeneratorCreateContext param) { }

	[IteratorStateMachine]
	// RVA: 0x632A314 Offset: 0x632A314 VA: 0x632A314
	private IEnumerator ShowCSItemGenerator(List<LevelObjectItemGenerator> data) { }

	// RVA: 0x632A3E4 Offset: 0x632A3E4 VA: 0x632A3E4
	private void OnDestroyCSItemGenerator(CsitemgeneratorDeadContext param) { }

	// RVA: 0x632A680 Offset: 0x632A680 VA: 0x632A680
	private void OnUsedCSItemGenerator(uint uniqueId) { }

	// RVA: 0x632A798 Offset: 0x632A798 VA: 0x632A798
	private void OnShowAffixPop(ShowAffixPopupContext ctx) { }

	// RVA: 0x632AA70 Offset: 0x632AA70 VA: 0x632AA70
	private void OnShowAuroroInteractPop(uint param) { }

	// RVA: 0x632AE24 Offset: 0x632AE24 VA: 0x632AE24
	private void OnShowCSRoundDragon(CsrounddragonCreateContext ctx) { }

	// RVA: 0x632B178 Offset: 0x632B178 VA: 0x632B178
	private void OnDestroyCSRoundDragon(CsrounddragonDeadContext ctx) { }

	// RVA: 0x632B2FC Offset: 0x632B2FC VA: 0x632B2FC
	private void OnShowLevelObjInteractArea(UiHudShowLvobjinteractareaContext ctx) { }

	// RVA: 0x632B690 Offset: 0x632B690 VA: 0x632B690
	public void ShowOrUpdate2NBGPBloodMoonAirdropPosMark(uint airdropObjectID, Vector3 worldPosition, bool lootUnlocked, int deathCount, int deathTarget) { }

	// RVA: 0x632B8A4 Offset: 0x632B8A4 VA: 0x632B8A4
	public void Remove2NBGPBloodMoonAirdropPosMark(uint airdropObjectID) { }

	// RVA: 0x632BA3C Offset: 0x632BA3C VA: 0x632BA3C
	public void RemoveAll2NBGPBloodMoonAirdropPosMarks() { }

	// RVA: 0x632BCF8 Offset: 0x632BCF8 VA: 0x632BCF8
	private void OnShowEnergyDeviceInteract() { }

	// RVA: 0x632BF68 Offset: 0x632BF68 VA: 0x632BF68
	private void OnShowLockAirDropInteract(UiHudShowLockairdropInteractContext ctx) { }

	// RVA: 0x632CAE4 Offset: 0x632CAE4 VA: 0x632CAE4
	public void RemoveAirdropMulPointMark(uint id) { }

	// RVA: 0x632CBFC Offset: 0x632CBFC VA: 0x632CBFC
	public void RemoveRevivePointMark(uint id) { }

	// RVA: 0x632CD14 Offset: 0x632CD14 VA: 0x632CD14
	public bool TryPlayFightingEffect(UIInGameScene.FightingEffectCategory category, uint objectId, Transform attachNode) { }

	// RVA: 0x632CE30 Offset: 0x632CE30 VA: 0x632CE30
	private void PlayFightingStartEffect(Transform attachNode) { }

	// RVA: 0x632D060 Offset: 0x632D060 VA: 0x632D060
	private void OnInteractAreaStateChanged(GEvent param) { }

	// RVA: 0x632D1D4 Offset: 0x632D1D4 VA: 0x632D1D4
	private void OnInteractAreaTimeChanged(GEvent param) { }

	// RVA: 0x632D30C Offset: 0x632D30C VA: 0x632D30C
	private void OnAirDropIntStateChanged(uint id, int stateValue) { }

	// RVA: 0x632D448 Offset: 0x632D448 VA: 0x632D448
	private void OnAirDropIntStepChanged(uint id, int state) { }

	// RVA: 0x632D520 Offset: 0x632D520 VA: 0x632D520
	private void OnAirDropIntTimeChanged(uint id, int time) { }

	// RVA: 0x632D5F8 Offset: 0x632D5F8 VA: 0x632D5F8
	private void OnRevivePointStateChanged(uint id, int stateValue) { }

	// RVA: 0x632D6D0 Offset: 0x632D6D0 VA: 0x632D6D0
	private void OnRevivePointTimeChanged(uint id, int time) { }

	// RVA: 0x632D7A8 Offset: 0x632D7A8 VA: 0x632D7A8
	private void OnRevivePointAdvancedChanged(uint id, bool advanced) { }

	// RVA: 0x632D880 Offset: 0x632D880 VA: 0x632D880
	public bool SendInGameSticker(uint itemID, uint stickerID) { }

	// RVA: 0x632DB48 Offset: 0x632DB48 VA: 0x632DB48
	private void OnShowInGameChat(UiHudShowingamechatContext ctx) { }

	// RVA: 0x632E630 Offset: 0x632E630 VA: 0x632E630
	private bool TryShowJSGhostChatBox(HMGPJFPFGNN playerID, string chatMessage, Player player, bool isSticker, ChatStickerData stickerData) { }

	// RVA: 0x632E8F0 Offset: 0x632E8F0 VA: 0x632E8F0
	public void RemoveJSGhostChat(UIHudJSGhostChatBoxController ctrl) { }

	// RVA: 0x632EC04 Offset: 0x632EC04 VA: 0x632EC04
	public void RefreshJSGhostNameHuds() { }

	// RVA: 0x632F4B4 Offset: 0x632F4B4 VA: 0x632F4B4
	private void RecycleJSGhostNameHud(HMGPJFPFGNN ownerID) { }

	// RVA: 0x632F654 Offset: 0x632F654 VA: 0x632F654
	private void OnRecvGiveMeFiveStickerResult(HudRecvGivemefiveStickerResultContext ctx) { }

	// RVA: 0x632F75C Offset: 0x632F75C VA: 0x632F75C
	private void HandleGiveMeFiveStickerFailed(HMGPJFPFGNN playerID) { }

	// RVA: 0x632F8EC Offset: 0x632F8EC VA: 0x632F8EC
	private void HandleGiveMeFiveStickerSuccess(PMOEADFEIJL msg) { }

	// RVA: 0x632FE30 Offset: 0x632FE30 VA: 0x632FE30
	private bool IsLocalPlayerInGiveMeFiveStickerResult(PMOEADFEIJL msg) { }

	// RVA: 0x63300A4 Offset: 0x63300A4 VA: 0x63300A4
	public bool TryHighlightPlayerReviveBox(HMGPJFPFGNN playerID, bool addBigMapMark) { }

	// RVA: 0x63302B0 Offset: 0x63302B0 VA: 0x63302B0
	private bool TryGetPlayerReviveBox(LPLGGKDIGIF levelObjectMgr, HMGPJFPFGNN playerID, out LevelReviveBox reviveBox) { }

	// RVA: 0x633065C Offset: 0x633065C VA: 0x633065C
	private ResourceID GetReviveBoxIconHighlightResID() { }

	// RVA: 0x63307EC Offset: 0x63307EC VA: 0x63307EC
	private void PlayReviveBoxMapIconHighlight(uint reviveBoxID, ResourceID highlightResID) { }

	// RVA: 0x6330D08 Offset: 0x6330D08 VA: 0x6330D08
	public void PlayPickupProbePlaceMapUIFX(Vector3 worldPos) { }

	// RVA: 0x6330AA8 Offset: 0x6330AA8 VA: 0x6330AA8
	private void AddReviveBoxBigMapMark(LevelReviveBox reviveBox) { }

	// RVA: 0x6330FF4 Offset: 0x6330FF4 VA: 0x6330FF4
	private void OnShowCabinWaitingChat(UiHudShowCabinwaitingChatContext data) { }

	// RVA: 0x6331334 Offset: 0x6331334 VA: 0x6331334
	private bool CanShowCabinWaitingChat(GHCFMAEHCOF quickChatRes, out bool isTeamFlightChat) { }

	// RVA: 0x6331628 Offset: 0x6331628 VA: 0x6331628
	private void SetLobbyContainerState(bool state) { }

	// RVA: 0x6331688 Offset: 0x6331688 VA: 0x6331688
	private void OnShowAddFriendInfo(uint playerId) { }

	// RVA: 0x633229C Offset: 0x633229C VA: 0x633229C
	private void HideHighlightTargetPlayer() { }

	// RVA: 0x6332380 Offset: 0x6332380 VA: 0x6332380
	public void OnHandleFriendAddInGame() { }

	// RVA: 0x633337C Offset: 0x633337C VA: 0x633337C
	public void OpenInGameAddFriendInviteTipsBox(AccountBriefInfo info) { }

	// RVA: 0x63325A8 Offset: 0x63325A8 VA: 0x63325A8
	public void ShowInviteFriendInfo(ulong user_id) { }

	// RVA: 0x6332C84 Offset: 0x6332C84 VA: 0x6332C84
	public void ShowInviteFriendInfoInBattle(ulong user_id) { }

	// RVA: 0x633378C Offset: 0x633378C VA: 0x633378C
	private void OnAddFriendAcceptInvite(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x6333A20 Offset: 0x6333A20 VA: 0x6333A20
	private void OnAddFriendDisAgreeInvite(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x6333C78 Offset: 0x6333C78 VA: 0x6333C78
	private void OnAddFriendToggleChange(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x6333E6C Offset: 0x6333E6C VA: 0x6333E6C
	public void OnShowDriftBottleAddFriend(UiHudShowDriftbottleaddfriendContext ctx) { }

	// RVA: 0x6334170 Offset: 0x6334170 VA: 0x6334170
	private void OnTrainingZoneChanged(int zoneType) { }

	// RVA: 0x6334CA8 Offset: 0x6334CA8 VA: 0x6334CA8
	private void RefreshTeammateNameVisible(Player lp) { }

	// RVA: 0x63347BC Offset: 0x63347BC VA: 0x63347BC
	private void RefreshPlayerRemainingVisble(BKOAICCOHNF z) { }

	// RVA: 0x63344AC Offset: 0x63344AC VA: 0x63344AC
	private void ShowEnterTrainingZoneTip(BKOAICCOHNF z) { }

	// RVA: 0x6335238 Offset: 0x6335238 VA: 0x6335238
	private void OnOniBossComing(float time) { }

	// RVA: 0x63353C4 Offset: 0x63353C4 VA: 0x63353C4
	private void ShowBeachBallGoalVFX() { }

	// RVA: 0x6335644 Offset: 0x6335644 VA: 0x6335644
	private void OnGetOniCoinBuff(float time) { }

	// RVA: 0x633581C Offset: 0x633581C VA: 0x633581C
	private void OnNIPMushroomCoinsGot(int count, int reason) { }

	// RVA: 0x6335A0C Offset: 0x6335A0C VA: 0x6335A0C
	private void OnEarnMoneyOniQuestPop(uint data) { }

	[IDTag(1)]
	// RVA: 0x6335BE4 Offset: 0x6335BE4 VA: 0x6335BE4
	private void OnTrainingShopBuySucess(uint itemId, uint currentTokenCnt) { }

	[IDTag(0)]
	// RVA: 0x6335C5C Offset: 0x6335C5C VA: 0x6335C5C
	private void OnTrainingShopBuySucess(uint itemId) { }

	// RVA: 0x63360CC Offset: 0x63360CC VA: 0x63360CC
	private void OnBountyBoxShopItemGet() { }

	// RVA: 0x63361F4 Offset: 0x63361F4 VA: 0x63361F4
	private void OnGameOpeningStart() { }

	// RVA: 0x6336648 Offset: 0x6336648 VA: 0x6336648
	public void UpdateInteractionCD() { }

	// RVA: 0x6336718 Offset: 0x6336718 VA: 0x6336718
	private void OnShowScenesForCabinePhase() { }

	// RVA: 0x6336774 Offset: 0x6336774 VA: 0x6336774
	private void ShowAssistantPosMarks(bool show) { }

	// RVA: 0x6336EE0 Offset: 0x6336EE0 VA: 0x6336EE0
	public void RefreshTeamParachuteActionBtn() { }

	// RVA: 0x6336FB0 Offset: 0x6336FB0 VA: 0x6336FB0
	private void OnGameOpeningEnd() { }

	// RVA: 0x63380C4 Offset: 0x63380C4 VA: 0x63380C4
	public bool IsGlobalMissionTutorialDataReady(out uint tutorialAffixID, out uint[] pickSourceAffixIDs) { }

	// RVA: 0x63383E4 Offset: 0x63383E4 VA: 0x63383E4
	private void OnGameGlobalMissionTutorialStart(UiGameGlobalMissionTutorialStartContext ctx) { }

	// RVA: 0x6338760 Offset: 0x6338760 VA: 0x6338760
	private void ProcessGlobalMissionTutorial(float scrollTime, float autoCloseDelayTime) { }

	// RVA: 0x6338EA4 Offset: 0x6338EA4 VA: 0x6338EA4
	private void OnGlobalMissionTutorialClose() { }

	// RVA: 0x6338FE0 Offset: 0x6338FE0 VA: 0x6338FE0
	private bool DisableGameOpenSound() { }

	// RVA: 0x63390EC Offset: 0x63390EC VA: 0x63390EC
	private void OnGameOpeningPlaySound() { }

	// RVA: 0x63394AC Offset: 0x63394AC VA: 0x63394AC
	private void OnUnloadUnusedAudios(bool data) { }

	// RVA: 0x633959C Offset: 0x633959C VA: 0x633959C
	public void ShowEventTriggerUIWithPlayer(HMGPJFPFGNN id, InGameTriggerMaskData data) { }

	// RVA: 0x63396D8 Offset: 0x63396D8 VA: 0x63396D8
	public void ClearEventTriggerUIWithPlayer(HMGPJFPFGNN id, InGameTriggerMaskData data) { }

	// RVA: 0x63398E4 Offset: 0x63398E4 VA: 0x63398E4
	public void FlashEventTriggerUIWithPlayer(HMGPJFPFGNN id) { }

	// RVA: 0x6339AE4 Offset: 0x6339AE4 VA: 0x6339AE4
	public bool CheckPrepareIsIng() { }

	// RVA: 0x6339BC0 Offset: 0x6339BC0 VA: 0x6339BC0
	public EPreparationTimerType GetPrepareContextType() { }

	// RVA: 0x6339C90 Offset: 0x6339C90 VA: 0x6339C90
	private Dictionary<HMGPJFPFGNN, UIHudItemMarkShowController> GetMarkDic(IFACBAGHDAE itemMarkType) { }

	// RVA: 0x6339CF0 Offset: 0x6339CF0 VA: 0x6339CF0
	public void ShowMarkItemUIWithWorldPosition(HMGPJFPFGNN id, IFACBAGHDAE itemMarkType, string markName, uint itemMarkId, uint levelObjectId, Vector3 itemPosition, bool playMarkSound = true) { }

	// RVA: 0x633B358 Offset: 0x633B358 VA: 0x633B358
	public void RemoveMarkItemShow(HMGPJFPFGNN id, IFACBAGHDAE itemMarkType, uint itemMarkId, uint levelObjectId) { }

	// RVA: 0x633A9B8 Offset: 0x633A9B8 VA: 0x633A9B8
	private void RecycleAssistantPosItemMark(HMGPJFPFGNN id, UIHudItemMarkShowController control) { }

	// RVA: 0x633B72C Offset: 0x633B72C VA: 0x633B72C
	public void RemoveWL26OccupyAirdropMarks(uint objectID) { }

	// RVA: 0x633BAC0 Offset: 0x633BAC0 VA: 0x633BAC0
	private void RemoveAssistantPosItemMarks(List<HMGPJFPFGNN> playerIDs) { }

	// RVA: 0x633C00C Offset: 0x633C00C VA: 0x633C00C
	public void TryRemoveMarkItemShow(IFACBAGHDAE itemMarkType, uint levelObjectId) { }

	// RVA: 0x633C3A0 Offset: 0x633C3A0 VA: 0x633C3A0
	public void ForceRemoveMarkItemShow(HMGPJFPFGNN id, bool dontHideTeammateMapMark = false) { }

	// RVA: 0x633C6DC Offset: 0x633C6DC VA: 0x633C6DC
	private static bool IsAutoEnemyMarkMergeType(IFACBAGHDAE itemMarkType, uint itemMarkId) { }

	// RVA: 0x633A374 Offset: 0x633A374 VA: 0x633A374
	private bool TryGetAutoEnemyMarkMergeTarget(HMGPJFPFGNN playerID, IFACBAGHDAE itemMarkType, uint itemMarkId, Vector3 itemPosition, out HMGPJFPFGNN targetPlayerID, out UIHudItemMarkShowController targetController) { }

	// RVA: 0x633AAF0 Offset: 0x633AAF0 VA: 0x633AAF0
	private void ResetAssistantPosItemMarkRemoveDelayCall(HMGPJFPFGNN playerID) { }

	[IDTag(0)]
	// RVA: 0x633C754 Offset: 0x633C754 VA: 0x633C754
	public void ShowMarkItemChooseListWindow(LevelContainerBase container) { }

	[IDTag(1)]
	// RVA: 0x633C970 Offset: 0x633C970 VA: 0x633C970
	public void ShowMarkItemChooseListWindow(DOJDPGHIIII lcontainer) { }

	// RVA: 0x633CB8C Offset: 0x633CB8C VA: 0x633CB8C
	public void ShowAssistantText(string playerName, string line) { }

	// RVA: 0x633CDC0 Offset: 0x633CDC0 VA: 0x633CDC0
	public void ShowEventTriggerUIWithWorldPosition(Vector3 followObjectPosition, InGameTriggerMaskData data) { }

	// RVA: 0x633CF24 Offset: 0x633CF24 VA: 0x633CF24
	public GameObject GetSpeedUpCollider() { }

	// RVA: 0x633CFF8 Offset: 0x633CFF8 VA: 0x633CFF8 Slot: 50
	public virtual void HideCSShop() { }

	// RVA: 0x6313A58 Offset: 0x6313A58 VA: 0x6313A58
	public bool IsCSShopEntryVisible() { }

	// RVA: 0x633D1AC Offset: 0x633D1AC VA: 0x633D1AC
	private void HideCSShopAfterPrepare() { }

	// RVA: 0x633D354 Offset: 0x633D354 VA: 0x633D354
	private void HideBattleBoardAfterPrepare() { }

	// RVA: 0x62E30D8 Offset: 0x62E30D8 VA: 0x62E30D8
	private bool NeedUseNewRoundTransition() { }

	// RVA: 0x633D44C Offset: 0x633D44C VA: 0x633D44C
	protected void ShowCSRoundResult(UiHudShowCsroundresultContext ctx) { }

	// RVA: 0x633DEA0 Offset: 0x633DEA0 VA: 0x633DEA0
	private void OnCommonCoinsGotForBonusInfo(int cnt, int reason) { }

	// RVA: 0x633E1DC Offset: 0x633E1DC VA: 0x633E1DC
	public bool NeedShowBattleBoard() { }

	// RVA: 0x633ED98 Offset: 0x633ED98 VA: 0x633ED98
	protected void ShowCSRoundSpectatorResult(UiSpHudShowCsroundSpectatorResultContext ctx) { }

	// RVA: 0x633EDF4 Offset: 0x633EDF4 VA: 0x633EDF4
	private void OnSpectatorPlayerFlashed(uint id_, float sec) { }

	// RVA: 0x633EE64 Offset: 0x633EE64 VA: 0x633EE64
	private void OnRefreshKokPlayer() { }

	// RVA: 0x633EEB8 Offset: 0x633EEB8 VA: 0x633EEB8
	private void OnShowKokPlayer(uint id_) { }

	// RVA: 0x633EF14 Offset: 0x633EF14 VA: 0x633EF14
	private void OnShowHalloweenBossHp(UiHoloweenBossShowContext ctx) { }

	// RVA: 0x633F34C Offset: 0x633F34C VA: 0x633F34C
	private void OnShowWhiteScreen(float secs) { }

	// RVA: -1 Offset: -1
	public T GetUIControllerFromPool<T>(EUIAnchor anchor = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DA458 Offset: 0x79DA458 VA: 0x79DA458
	|-UIInGameScene.GetUIControllerFromPool<object>
	*/

	// RVA: -1 Offset: -1
	public T GetUIControllerFromPoolAsChild<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DA78C Offset: 0x79DA78C VA: 0x79DA78C
	|-UIInGameScene.GetUIControllerFromPoolAsChild<object>
	*/

	// RVA: -1 Offset: -1
	public T GetUIControllerFromPoolNoCreate<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DABDC Offset: 0x79DABDC VA: 0x79DABDC
	|-UIInGameScene.GetUIControllerFromPoolNoCreate<object>
	*/

	// RVA: -1 Offset: -1
	public void RecycleUIController<T>(T uicontroller) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DC764 Offset: 0x79DC764 VA: 0x79DC764
	|-UIInGameScene.RecycleUIController<object>
	*/

	// RVA: -1 Offset: -1
	private void PrePoolUIController<T>(int count = 1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DBEBC Offset: 0x79DBEBC VA: 0x79DBEBC
	|-UIInGameScene.PrePoolUIController<object>
	*/

	// RVA: -1 Offset: -1
	private void PrePoolUIControllerAsChild<T>(Transform parent, int count = 1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DC334 Offset: 0x79DC334 VA: 0x79DC334
	|-UIInGameScene.PrePoolUIControllerAsChild<object>
	*/

	// RVA: 0x633F4F8 Offset: 0x633F4F8 VA: 0x633F4F8 Slot: 51
	public virtual void ClearNoNeedUIInUIPoolWhenCabinWaitingEnd() { }

	// RVA: 0x62FCB08 Offset: 0x62FCB08 VA: 0x62FCB08
	private void CleanupInGameUIPoolOnDestroy() { }

	// RVA: 0x633F608 Offset: 0x633F608 VA: 0x633F608
	protected void ShowEquipSetSelection(UiShowEquipSetSelectionContext ctx) { }

	// RVA: 0x633F8AC Offset: 0x633F8AC VA: 0x633F8AC
	protected void ShowEquipSetSelectionBtn(bool param) { }

	// RVA: 0x633F998 Offset: 0x633F998 VA: 0x633F998
	protected void OnSelectEquipSet(int value) { }

	// RVA: 0x633FA48 Offset: 0x633FA48 VA: 0x633FA48
	private void ShowOrHideAllUI(bool isShow) { }

	// RVA: 0x633FBF4 Offset: 0x633FBF4 VA: 0x633FBF4
	private void OnSecondConfirmShowed(int value) { }

	// RVA: 0x6301078 Offset: 0x6301078 VA: 0x6301078
	public void CheckPreloadRescureZoneSkillHud(HMGPJFPFGNN playerID) { }

	// RVA: 0x633FE0C Offset: 0x633FE0C VA: 0x633FE0C
	private void CreateUseRescureZoneProcess(bool hide) { }

	// RVA: 0x6340078 Offset: 0x6340078 VA: 0x6340078
	private void OnShowUseRescureZoneProcess(ShowRescurezoneprocessContext ctx) { }

	// RVA: 0x63400F8 Offset: 0x63400F8 VA: 0x63400F8
	private void OnShowHealingGunScreenEffect() { }

	// RVA: 0x63402B4 Offset: 0x63402B4 VA: 0x63402B4
	private void OnShowInfectionChangePanel(UiUgcInfectionOpenChangePanelContext ctx) { }

	// RVA: 0x6340404 Offset: 0x6340404 VA: 0x6340404
	private void OnCloseInfectionChangePanel(UiUgcInfectionCloseChangePanelContext ctx) { }

	// RVA: 0x63404EC Offset: 0x63404EC VA: 0x63404EC
	private void OnShowInfectionStrongerToturial(byte value_) { }

	// RVA: 0x634076C Offset: 0x634076C VA: 0x634076C
	private void OnSelfIdentityChanged(uint id) { }

	// RVA: 0x6340ADC Offset: 0x6340ADC VA: 0x6340ADC
	private void OpenLocalEventPanel(bool flag) { }

	// RVA: 0x6340EAC Offset: 0x6340EAC VA: 0x6340EAC
	private void OpenGlobalEventPanel(bool data) { }

	// RVA: 0x6341148 Offset: 0x6341148 VA: 0x6341148
	private void ShowPollEntry() { }

	// RVA: 0x63413D8 Offset: 0x63413D8 VA: 0x63413D8
	private void OpenGlobalEventPoll(bool show) { }

	[IDTag(1)]
	// RVA: 0x63415F0 Offset: 0x63415F0 VA: 0x63415F0
	public ResourceID GetDamageNumResId() { }

	[IDTag(0)]
	// RVA: 0x634168C Offset: 0x634168C VA: 0x634168C
	public ResourceID GetDamageNumResId(int damageType) { }

	// RVA: 0x634177C Offset: 0x634177C VA: 0x634177C
	public GameObject GetDamageNumObject(Transform root) { }

	// RVA: 0x63418C8 Offset: 0x63418C8 VA: 0x63418C8
	public void RecycleDamageNumObject(GameObject numObject, bool useRecycleResID = false, int damageType = 0) { }

	// RVA: 0x62F0158 Offset: 0x62F0158 VA: 0x62F0158
	private void PreLoadDamageNumObject() { }

	// RVA: 0x6341B5C Offset: 0x6341B5C VA: 0x6341B5C
	private void PreInstantHudName() { }

	// RVA: 0x6342068 Offset: 0x6342068 VA: 0x6342068
	private void PreInstantHudNameEnemy() { }

	// RVA: 0x63421F0 Offset: 0x63421F0 VA: 0x63421F0
	private void PreInstantHudEnermyPoint() { }

	// RVA: 0x6342378 Offset: 0x6342378 VA: 0x6342378
	private void PreInstantHudPlayerMark() { }

	[IteratorStateMachine]
	// RVA: 0x62F020C Offset: 0x62F020C VA: 0x62F020C
	private IEnumerator PreInstantHudFCO() { }

	// RVA: 0x6342504 Offset: 0x6342504 VA: 0x6342504
	public bool GetPickUpInScroll() { }

	// RVA: 0x63425D4 Offset: 0x63425D4 VA: 0x63425D4
	public int GetPickUpListGridDepth() { }

	// RVA: 0x6342634 Offset: 0x6342634 VA: 0x6342634 Slot: 52
	protected virtual UIHudWeaponInfoController OpenCommonWeaponPanel() { }

	// RVA: 0x63426C0 Offset: 0x63426C0 VA: 0x63426C0 Slot: 53
	protected virtual UIHudWeaponSwitchController OpenCommonWeaponSwitchPanel() { }

	// RVA: 0x634274C Offset: 0x634274C VA: 0x634274C Slot: 54
	protected virtual UIHudWeaponInfoUpgradeController OpenCommonWeaponUpgradePanel() { }

	// RVA: 0x63427D8 Offset: 0x63427D8 VA: 0x63427D8
	public UIHudHippoCrisisEquipmentContainerController GetHCBagCtrl() { }

	// RVA: 0x6342830 Offset: 0x6342830 VA: 0x6342830 Slot: 55
	protected virtual bool IsNeedDirectionRuler() { }

	// RVA: 0x6342C58 Offset: 0x6342C58 VA: 0x6342C58 Slot: 56
	protected virtual bool IsNeedQuickSwitchHUD() { }

	// RVA: 0x6342CB0 Offset: 0x6342CB0 VA: 0x6342CB0 Slot: 57
	protected virtual bool IsNeedMedkitController() { }

	// RVA: 0x6342D98 Offset: 0x6342D98 VA: 0x6342D98 Slot: 58
	protected virtual bool IsNeedSideWeapon() { }

	// RVA: 0x6342E48 Offset: 0x6342E48 VA: 0x6342E48 Slot: 59
	protected virtual bool IsNeedPlayerStats() { }

	// RVA: 0x6342EF8 Offset: 0x6342EF8 VA: 0x6342EF8 Slot: 60
	protected virtual bool IsNeedSafeZoneInfoController() { }

	// RVA: 0x63432C4 Offset: 0x63432C4 VA: 0x63432C4 Slot: 61
	protected virtual bool IsNeedShowGamePhaseCountdownUI() { }

	// RVA: 0x6343474 Offset: 0x6343474 VA: 0x6343474 Slot: 62
	public virtual void ShowEquipUnlockLevelController(bool show, float showTime) { }

	// RVA: 0x63436CC Offset: 0x63436CC VA: 0x63436CC Slot: 63
	public virtual void ShowTeamKill(float showTime) { }

	// RVA: 0x6343904 Offset: 0x6343904 VA: 0x6343904 Slot: 64
	public virtual float GetMatchEndDelay() { }

	// RVA: 0x634395C Offset: 0x634395C VA: 0x634395C
	public void ShowPlayerAttributeUP(string msg) { }

	// RVA: 0x6343AC8 Offset: 0x6343AC8 VA: 0x6343AC8
	public void GamePhaseChange(uint curPhase, float leftTime, bool isExitPregame) { }

	// RVA: 0x6343E40 Offset: 0x6343E40 VA: 0x6343E40 Slot: 65
	protected virtual void OnGamePhaseChange(uint curPhase, float leftTime) { }

	// RVA: 0x6343BC4 Offset: 0x6343BC4 VA: 0x6343BC4
	private void OpenHudInPregame() { }

	// RVA: 0x6343D5C Offset: 0x6343D5C VA: 0x6343D5C
	private void CloseHudInPregame() { }

	// RVA: 0x6343EB0 Offset: 0x6343EB0 VA: 0x6343EB0 Slot: 66
	protected virtual void OnOpenHudInPregame() { }

	// RVA: 0x6343F04 Offset: 0x6343F04 VA: 0x6343F04 Slot: 67
	protected virtual void OnClosePregameHud() { }

	// RVA: 0x6343F58 Offset: 0x6343F58 VA: 0x6343F58 Slot: 68
	protected virtual void OnOpenHudBeginFight() { }

	// RVA: 0x6343FAC Offset: 0x6343FAC VA: 0x6343FAC Slot: 69
	protected virtual Type GetMatchEndShowHUD() { }

	// RVA: 0x634409C Offset: 0x634409C VA: 0x634409C
	protected bool NeedUseNewVictory() { }

	// RVA: 0x63442F8 Offset: 0x63442F8 VA: 0x63442F8
	public void AdjustChatHudByCustomRoomSetting(bool show) { }

	// RVA: 0x6344400 Offset: 0x6344400 VA: 0x6344400 Slot: 70
	protected virtual bool ShowChatBtn() { }

	// RVA: 0x6344458 Offset: 0x6344458 VA: 0x6344458 Slot: 71
	protected virtual bool ShowItemMarkBtn() { }

	// RVA: 0x63444B0 Offset: 0x63444B0 VA: 0x63444B0
	public void AdjustHudByCustomRoomSetting(bool visibility) { }

	// RVA: 0x630C1A0 Offset: 0x630C1A0 VA: 0x630C1A0
	private void UpdateActionHudPos() { }

	// RVA: 0x630C2A4 Offset: 0x630C2A4 VA: 0x630C2A4
	private void UpdateCSRoundBonusHudPos() { }

	// RVA: 0x63445FC Offset: 0x63445FC VA: 0x63445FC
	public void ShowOrHideEnterPhotographModeController(bool isShow) { }

	// RVA: 0x630C060 Offset: 0x630C060 VA: 0x630C060
	private void UpdateEnterPhotographModeControllerPosition() { }

	// RVA: 0x6344834 Offset: 0x6344834 VA: 0x6344834
	public void ShowOrHidePhotographModeController(bool isShow) { }

	// RVA: 0x63150A8 Offset: 0x63150A8 VA: 0x63150A8
	public void RefreshCurActiveGroup(bool immediate = false) { }

	[IDTag(1)]
	// RVA: 0x62DFD04 Offset: 0x62DFD04 VA: 0x62DFD04
	public void SetActiveGroup(UIInGameScene.EUIGroup groupName, bool immediate = false, bool isForceRefresh = false) { }

	[IDTag(0)]
	// RVA: 0x62DFC68 Offset: 0x62DFC68 VA: 0x62DFC68
	public void SetActiveGroup(UIInGameScene.EUIGroupHigh groupName, bool immediate = false, bool isForceRefresh = false) { }

	[IDTag(2)]
	// RVA: 0x6344CC8 Offset: 0x6344CC8 VA: 0x6344CC8 Slot: 11
	public override void SetActiveGroup(ulong InActiveGroup, bool immediate = false, bool isForceRefresh = false, byte groupSort = 0) { }

	// RVA: 0x6345240 Offset: 0x6345240 VA: 0x6345240
	public void ShowOrHidePhotographEmotePanel(bool isShow) { }

	// RVA: 0x634544C Offset: 0x634544C VA: 0x634544C Slot: 72
	public virtual ResourceID GetIntroInfoUIResID() { }

	// RVA: 0x63454F8 Offset: 0x63454F8 VA: 0x63454F8
	private void OnTeamParachuteStateChange(bool flag) { }

	// RVA: 0x6337AC4 Offset: 0x6337AC4 VA: 0x6337AC4
	public void ShowTeamFlightTip(bool isOwner) { }

	// RVA: 0x6345654 Offset: 0x6345654 VA: 0x6345654
	private void OnTeamParachuteModeChange(UiTeamParachuteModeChangeContext ctx) { }

	// RVA: 0x6345A74 Offset: 0x6345A74 VA: 0x6345A74
	private void OnTutorialCSGamePaused(uint id, byte time) { }

	// RVA: 0x6345C1C Offset: 0x6345C1C VA: 0x6345C1C Slot: 73
	protected virtual void OnGamePaused(int stateValue, byte time) { }

	// RVA: 0x6345E0C Offset: 0x6345E0C VA: 0x6345E0C
	private void AddHudForSpectator() { }

	// RVA: 0x6345E60 Offset: 0x6345E60 VA: 0x6345E60
	private void UpdateSpectatorHudVisible(UIBaseController ctrl) { }

	// RVA: 0x6345FBC Offset: 0x6345FBC VA: 0x6345FBC
	private void OnSpectatorShowTargerPlayerHud(bool flag) { }

	// RVA: 0x6346018 Offset: 0x6346018 VA: 0x6346018
	private void OnSpectatorCameraTypeSwitch() { }

	// RVA: 0x630416C Offset: 0x630416C VA: 0x630416C
	public void UpdateSpectatorTargerHudPos() { }

	// RVA: 0x634606C Offset: 0x634606C VA: 0x634606C
	private void UpdateSpectatorTargerHudFromConfig(Dictionary<string, HudConfigItem> defaultHudDic, Dictionary<string, HudConfigItem> changedHudDic, float notchSize = 0) { }

	// RVA: 0x62E32A0 Offset: 0x62E32A0 VA: 0x62E32A0
	private void ResetSpectatorTargetPosWhenCabinEnd() { }

	// RVA: 0x63464B0 Offset: 0x63464B0 VA: 0x63464B0
	public void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x6346904 Offset: 0x6346904 VA: 0x6346904
	private void OnShowCommonBottomTips(GEvent evt) { }

	// RVA: 0x6346B6C Offset: 0x6346B6C VA: 0x6346B6C
	private void OnRequestGameResumeConfirm() { }

	// RVA: 0x6346F08 Offset: 0x6346F08 VA: 0x6346F08
	private void OnSnowSlideItemPickup(bool isVisible) { }

	// RVA: 0x6347158 Offset: 0x6347158 VA: 0x6347158
	private void OnSafezoneCheckDamageChanged(bool needShowDamage) { }

	// RVA: 0x634736C Offset: 0x634736C VA: 0x634736C
	private void OnShowSafezonePosMark(bool show) { }

	// RVA: 0x6347540 Offset: 0x6347540 VA: 0x6347540
	private void OnShowPreset(bool data) { }

	// RVA: 0x63477B8 Offset: 0x63477B8 VA: 0x63477B8
	private void OnShowPresetMsg(UiShowIngamePresetMsgContext ctx) { }

	// RVA: 0x63479FC Offset: 0x63479FC VA: 0x63479FC
	private void OnShowPresetEntry(bool data) { }

	// RVA: 0x6347B4C Offset: 0x6347B4C VA: 0x6347B4C
	private void ShowKeyActionSetting() { }

	// RVA: 0x6347BA0 Offset: 0x6347BA0 VA: 0x6347BA0
	private void ShowHardwareInputGuide(int value) { }

	// RVA: 0x6347BFC Offset: 0x6347BFC VA: 0x6347BFC Slot: 74
	protected virtual bool ShowTeammateInfo() { }

	// RVA: 0x6347C54 Offset: 0x6347C54 VA: 0x6347C54 Slot: 75
	protected virtual void OnGameVoiceHudCreated() { }

	// RVA: 0x6347CA8 Offset: 0x6347CA8 VA: 0x6347CA8 Slot: 76
	public virtual string GetDefeatEndShowKey() { }

	// RVA: 0x6347D30 Offset: 0x6347D30 VA: 0x6347D30 Slot: 77
	public virtual void TryCloseBigMap() { }

	// RVA: 0x6327574 Offset: 0x6327574 VA: 0x6327574
	private void TryEnterSplitBomberMakerJoystickGroup() { }

	// RVA: 0x63278BC Offset: 0x63278BC VA: 0x63278BC
	private void TryRestoreSplitBomberMakerJoystickGroup() { }

	// RVA: 0x6347E00 Offset: 0x6347E00 VA: 0x6347E00
	public void EnterSplitBombCutsceneTipsGroup() { }

	// RVA: 0x6347EB8 Offset: 0x6347EB8 VA: 0x6347EB8
	public void ExitSplitBombCutsceneTipsGroup() { }

	// RVA: 0x6347F1C Offset: 0x6347F1C VA: 0x6347F1C
	public void ShowSplitBombCutsceneTips() { }

	// RVA: 0x634815C Offset: 0x634815C VA: 0x634815C
	public void HideSplitBombCutsceneTips() { }

	// RVA: 0x6348240 Offset: 0x6348240 VA: 0x6348240 Slot: 78
	public virtual void SetBigMapActive(bool b) { }

	// RVA: 0x6316828 Offset: 0x6316828 VA: 0x6316828
	public void RefreshAdminAbuseKillEventBigMapInfo(bool bigMapActive) { }

	// RVA: 0x6348348 Offset: 0x6348348 VA: 0x6348348 Slot: 79
	public virtual void SetBigMapTips(string key = "") { }

	// RVA: 0x6348450 Offset: 0x6348450 VA: 0x6348450
	public void OnMuteVoiceChange(bool mute) { }

	// RVA: 0x634853C Offset: 0x634853C VA: 0x634853C
	public void OnMuteQuickChatChange(bool mute) { }

	[IDTag(0)]
	// RVA: 0x6348628 Offset: 0x6348628 VA: 0x6348628
	public void OnAddScanEnemyCircle(CMCOLCJFJDM msg) { }

	[IDTag(1)]
	// RVA: 0x63488EC Offset: 0x63488EC VA: 0x63488EC
	public void OnAddScanEnemyCircle(FPGBNFJONKB msg) { }

	// RVA: 0x6349160 Offset: 0x6349160 VA: 0x6349160
	public void OnAttackStatusChange(Player.FDPFGOFGNMI value) { }

	// RVA: 0x62FBFC8 Offset: 0x62FBFC8 VA: 0x62FBFC8
	public void DestroyEnemyAndMyselfLeaderboardTitle() { }

	// RVA: 0x6349634 Offset: 0x6349634 VA: 0x6349634
	public void UnbindEnemyAndMyselfLeaderboardTitle() { }

	// RVA: 0x63499A0 Offset: 0x63499A0 VA: 0x63499A0
	public void DeactiveTeammatesLeaderboardTitle() { }

	// RVA: 0x6349C3C Offset: 0x6349C3C VA: 0x6349C3C
	public void OnJumpStatusChange(Player.FDPFGOFGNMI value) { }

	// RVA: 0x6349D28 Offset: 0x6349D28 VA: 0x6349D28
	public void OnDriveStatusChange(Player.FDPFGOFGNMI value) { }

	// RVA: 0x6349E14 Offset: 0x6349E14 VA: 0x6349E14
	public void OnGetOnDriveStatusChange(Player.FDPFGOFGNMI value) { }

	// RVA: 0x6349F00 Offset: 0x6349F00 VA: 0x6349F00
	public void OnGetOffDriveStatusChange(Player.FDPFGOFGNMI value) { }

	// RVA: 0x634A080 Offset: 0x634A080 VA: 0x634A080
	public void OnOpeDriveStatusChange(Player.FDPFGOFGNMI value) { }

	// RVA: 0x634A2BC Offset: 0x634A2BC VA: 0x634A2BC
	public void OnUGCFactionChanged() { }

	// RVA: 0x634A734 Offset: 0x634A734 VA: 0x634A734
	public void OnUGCTeamChanged() { }

	// RVA: 0x634A9DC Offset: 0x634A9DC VA: 0x634A9DC
	public void OnLocalTeamChanged(Player.PNMKAFJOPBC msg) { }

	// RVA: 0x634ABBC Offset: 0x634ABBC VA: 0x634ABBC
	private void RefreshLobbyGroupTeammate() { }

	// RVA: 0x631BF5C Offset: 0x631BF5C VA: 0x631BF5C
	private void RefreshLocalPlayerTeammateNameVisible() { }

	// RVA: 0x634AD2C Offset: 0x634AD2C VA: 0x634AD2C
	public void SetControlBtnBlock(UiHudBlockControlBtnContext ctx) { }

	// RVA: 0x634B098 Offset: 0x634B098 VA: 0x634B098
	public void OnFFWSSafezoneEffectShow() { }

	// RVA: 0x634B0F0 Offset: 0x634B0F0 VA: 0x634B0F0
	public void ShowFFWSEnvWeather() { }

	// RVA: 0x634B720 Offset: 0x634B720 VA: 0x634B720
	public void ResetFFWSEnvWeather() { }

	// RVA: 0x634BAA0 Offset: 0x634BAA0 VA: 0x634BAA0
	private static void OnScreenShot(string region, bool isCloseScreenShotWnd) { }

	// RVA: 0x634BCDC Offset: 0x634BCDC VA: 0x634BCDC Slot: 80
	public virtual Transform GetDynamicAnchor(EUIAnchor anchor) { }

	// RVA: 0x634BD4C Offset: 0x634BD4C VA: 0x634BD4C Slot: 81
	public virtual bool UsePlayerUpMiniMap() { }

	// RVA: 0x634BDA0 Offset: 0x634BDA0 VA: 0x634BDA0
	public void SyncRoundShopBuff(JHLMGALAGEN msg) { }

	// RVA: 0x634BF60 Offset: 0x634BF60 VA: 0x634BF60
	public Dictionary<int, uint> GetRoundShopBuffMap() { }

	[IDTag(0)]
	// RVA: 0x634BFB8 Offset: 0x634BFB8 VA: 0x634BFB8 Slot: 82
	public virtual void OnAddPlayer(Player playerID) { }

	// RVA: 0x634C014 Offset: 0x634C014 VA: 0x634C014
	private void OnHudSearchMarkShow(GEvent data) { }

	// RVA: 0x634C3F8 Offset: 0x634C3F8 VA: 0x634C3F8
	private void OnHudEasterEggTelescopeShow(GEvent data) { }

	// RVA: 0x634C7C8 Offset: 0x634C7C8 VA: 0x634C7C8
	private void OnHudFloatingLandEnter() { }

	// RVA: 0x634C8E0 Offset: 0x634C8E0 VA: 0x634C8E0
	private void OnHudFloatingLandWait() { }

	// RVA: 0x634C9AC Offset: 0x634C9AC VA: 0x634C9AC
	private void OnHudFloatingLandIcon() { }

	// RVA: 0x634CA7C Offset: 0x634CA7C VA: 0x634CA7C
	private void OnHudCSSpecialRoundShowMask() { }

	// RVA: 0x634CDB4 Offset: 0x634CDB4 VA: 0x634CDB4
	private void OnHudCSTrainRoundShowMask() { }

	// RVA: 0x634D0E4 Offset: 0x634D0E4 VA: 0x634D0E4
	public void PlayBRCutSceneSound() { }

	// RVA: 0x634D260 Offset: 0x634D260 VA: 0x634D260
	public ResourceID GetBRChangePhaseCutSceneShowMaskResourceID() { }

	// RVA: 0x634D314 Offset: 0x634D314 VA: 0x634D314
	public GameObject OpenBRChangePhaseCutSceneShowMask() { }

	// RVA: 0x634D55C Offset: 0x634D55C VA: 0x634D55C
	public void CloseBRChangePhaseCutSceneShowMask(GameObject mask) { }

	// RVA: 0x634D618 Offset: 0x634D618 VA: 0x634D618
	public ResourceID GetBRChangePhaseCutSceneShowMaskResourceIDIn() { }

	// RVA: 0x634D6CC Offset: 0x634D6CC VA: 0x634D6CC
	public void OpenBRChangePhaseCutSceneShowMaskIn() { }

	// RVA: 0x634D9D8 Offset: 0x634D9D8 VA: 0x634D9D8
	public void CloseBRChangePhaseCutSceneShowMaskIn() { }

	// RVA: 0x634DAF0 Offset: 0x634DAF0 VA: 0x634DAF0
	private void OnShowMedkitHighLight() { }

	// RVA: 0x634DD28 Offset: 0x634DD28 VA: 0x634DD28 Slot: 83
	protected virtual Type BRScoreBoardType() { }

	// RVA: 0x634DDE8 Offset: 0x634DDE8 VA: 0x634DDE8
	public static void UpdateScoreBoardInfoTitle(UILabel infoTxt, EMatchResultPlayerInfoType infoType) { }

	// RVA: 0x634E360 Offset: 0x634E360 VA: 0x634E360
	private void ShowAirTransporterNameHud(bool show) { }

	// RVA: 0x634E670 Offset: 0x634E670 VA: 0x634E670
	private void OnStartMatchendShow() { }

	// RVA: 0x634E6DC Offset: 0x634E6DC VA: 0x634E6DC Slot: 84
	protected virtual bool IsGameModeVehicleExist() { }

	// RVA: 0x634E734 Offset: 0x634E734 VA: 0x634E734 Slot: 85
	protected virtual bool IsGameModeNeedSkySurfing() { }

	// RVA: 0x634E78C Offset: 0x634E78C VA: 0x634E78C Slot: 86
	protected virtual bool IsGameModeNeedCannon() { }

	// RVA: 0x634E7E4 Offset: 0x634E7E4 VA: 0x634E7E4 Slot: 87
	protected virtual void OnPreOpenMatchResult() { }

	// RVA: 0x634E838 Offset: 0x634E838 VA: 0x634E838
	public DICMNNPIHPD GetObserverAssistantManager() { }

	// RVA: 0x634E890 Offset: 0x634E890 VA: 0x634E890
	private void ShowMicInfo() { }

	// RVA: 0x634EA78 Offset: 0x634EA78 VA: 0x634EA78
	private void ShowSpeakerInfo() { }

	// RVA: 0x634EEA0 Offset: 0x634EEA0 VA: 0x634EEA0
	private void OnUGCCameraChanged(int ugcType) { }

	// RVA: 0x634EFFC Offset: 0x634EFFC VA: 0x634EFFC
	private void OnHudSwingVisible(bool flag) { }

	// RVA: 0x634F184 Offset: 0x634F184 VA: 0x634F184
	private void OnHudTowVisible(bool flag) { }

	// RVA: 0x634F30C Offset: 0x634F30C VA: 0x634F30C
	public void OpenReviveNotify(int reviveCardID, string useRevivePlayerName, string customKey = "") { }

	// RVA: 0x634F48C Offset: 0x634F48C VA: 0x634F48C
	public void CheckAndOpenReviveNotify(int reviveCardID, string useRevivePlayerName, string customKey = "") { }

	// RVA: 0x631CB5C Offset: 0x631CB5C VA: 0x631CB5C
	public UIHudLeaderBoardTitleController GetUIHudWeaponPowerIconController() { }

	// RVA: 0x63495D8 Offset: 0x63495D8 VA: 0x63495D8
	public void ResetWeaponPowerDepth() { }

	// RVA: 0x634F5A8 Offset: 0x634F5A8 VA: 0x634F5A8
	private void OnRestrictedAreaScreenVFXChanged(bool visible) { }

	// RVA: 0x6303DA4 Offset: 0x6303DA4 VA: 0x6303DA4
	private void RefreshRestrictedAreaScreenEffect(bool playerIsInRestrictedArea) { }

	// RVA: 0x634F6D8 Offset: 0x634F6D8 VA: 0x634F6D8
	private void CleanRestrictedAreaScreenEffect() { }

	// RVA: 0x634F77C Offset: 0x634F77C VA: 0x634F77C
	public void ShowBattleLevelSelectBuildPopup(int selectBuildPhaseEndTime) { }

	// RVA: 0x634FAFC Offset: 0x634FAFC VA: 0x634FAFC
	public void CloseBattleLevelSelectBuildPopup() { }

	// RVA: 0x634FBE0 Offset: 0x634FBE0 VA: 0x634FBE0
	public UIHudBattleLevelDetailTipsPopupWndController ShowBattleLevelDetailTipsTeamScoreBoard() { }

	// RVA: 0x634FDD0 Offset: 0x634FDD0 VA: 0x634FDD0
	public void TryHideBattleLevelDetailTipsTeamScoreBoard() { }

	// RVA: 0x634FEB4 Offset: 0x634FEB4 VA: 0x634FEB4
	private void CleanBattleLevelRelatedUnderScene() { }

	// RVA: 0x63091A8 Offset: 0x63091A8 VA: 0x63091A8
	public void ShowDragonTaskEndResult() { }

	// RVA: 0x635032C Offset: 0x635032C VA: 0x635032C
	private void CloseDragonLoading() { }

	// RVA: 0x63503FC Offset: 0x63503FC VA: 0x63503FC
	private void OnDragonBossSpawn(UiPveBossDragonSpawnContext ctx) { }

	// RVA: 0x6350560 Offset: 0x6350560 VA: 0x6350560
	private void OnDragonTaskStateChanged(DragontaskStatechangedContext ctx) { }

	// RVA: 0x6350DC0 Offset: 0x6350DC0 VA: 0x6350DC0
	private void ClearUIForDragonTask() { }

	// RVA: 0x6350018 Offset: 0x6350018 VA: 0x6350018
	private void OnDragonTaskShowResult() { }

	// RVA: 0x63098A0 Offset: 0x63098A0 VA: 0x63098A0
	private void CloseUIBeforeShowMatchResult() { }

	// RVA: 0x6350F04 Offset: 0x6350F04 VA: 0x6350F04
	public bool IsGameplayModifierVisibleOnMinimap() { }

	// RVA: 0x63510FC Offset: 0x63510FC VA: 0x63510FC
	public UIHudGameplayModifierCarouselItemViewData.Source GetGameplayModifierCarouselStateOnMinimap() { }

	// RVA: 0x635121C Offset: 0x635121C VA: 0x635121C
	public void ShowUIHudKillNotificationByType(EUIHudKillNotification type, HMGPJFPFGNN killerID, HMGPJFPFGNN beKilledID, bool isAceTeam, bool isCounterAttack = false, uint skinID = 0) { }

	// RVA: 0x63516DC Offset: 0x63516DC VA: 0x63516DC
	public EUIHudKillNotification GetUIHudKillNotificationType(HMGPJFPFGNN victimPlayerID) { }

	// RVA: 0x63517F8 Offset: 0x63517F8 VA: 0x63517F8
	private bool IsDefaultKillNotificationNeedByOverride(int killStack, bool isTargetPlayerKill, HMGPJFPFGNN victimPlayerID) { }

	// RVA: 0x635194C Offset: 0x635194C VA: 0x635194C
	public bool IsDefaultKillNotificationTakeCharge(byte killFlags, int killStack, bool isTargetPlayerKill, HMGPJFPFGNN victimPlayerID, uint inWeaponSkinID = 0) { }

	// RVA: 0x630664C Offset: 0x630664C VA: 0x630664C
	public void TryShowToxicBehaviorWarningWnd() { }

	// RVA: 0x6351A78 Offset: 0x6351A78 VA: 0x6351A78
	public void TryShowFriendlyReminderWarningWnd(LEBIDNOKIEC msg) { }

	// RVA: 0x6351CB4 Offset: 0x6351CB4 VA: 0x6351CB4
	public void TryShowVoiceReportWnd(EWarningWndType wndType, string nickname = "") { }

	// RVA: 0x6352254 Offset: 0x6352254 VA: 0x6352254
	public void ForceCloseToxicBehaviorWarningWnd() { }

	// RVA: 0x6352338 Offset: 0x6352338 VA: 0x6352338
	private void OnEliteHpInfoChange(UiEliteCurHPMaxHPContext ctx) { }

	// RVA: 0x6352670 Offset: 0x6352670 VA: 0x6352670
	private void OnEliteDead(uint playerID) { }

	// RVA: 0x635281C Offset: 0x635281C VA: 0x635281C
	private void OnOpenHypercrateDistanceInfo(GEvent data) { }

	// RVA: 0x6352BC0 Offset: 0x6352BC0 VA: 0x6352BC0
	private void OnOpenTreasuryInfo(float distance) { }

	// RVA: 0x6352DB8 Offset: 0x6352DB8 VA: 0x6352DB8
	private void OnShowGameGlobalMissionKingVfx() { }

	// RVA: 0x6352FF8 Offset: 0x6352FF8 VA: 0x6352FF8
	private void OnGameGlobalMissionKingVfxCallBack(uint uniqueid, ResourceID vfxresid, GameObject go) { }

	// RVA: 0x6309580 Offset: 0x6309580 VA: 0x6309580
	private void CloseUIWhenMatchEnd() { }

	// RVA: 0x63531C4 Offset: 0x63531C4 VA: 0x63531C4
	private void ShowCancelRemoteRescueBtn(bool value) { }

	// RVA: 0x6353220 Offset: 0x6353220 VA: 0x6353220
	private void OnOpenRegionRankList() { }

	// RVA: 0x6353368 Offset: 0x6353368 VA: 0x6353368
	public void RegisterShopAndCloseConflicted(UIBaseController currentDisplayedShopCtrl) { }

	// RVA: 0x63534E0 Offset: 0x63534E0 VA: 0x63534E0
	private void OnReviveMissionStart(KIAGACENIBN ctx) { }

	// RVA: 0x63539F0 Offset: 0x63539F0 VA: 0x63539F0
	private void OnReviveMissionEnd(uint id, bool success) { }

	// RVA: 0x6353AF4 Offset: 0x6353AF4 VA: 0x6353AF4
	private void OnShowChooseSkill(UiHudShowChooseSkillContext ctx) { }

	// RVA: 0x6353D7C Offset: 0x6353D7C VA: 0x6353D7C
	public void OpenBotAgentMask() { }

	// RVA: 0x6353FF4 Offset: 0x6353FF4 VA: 0x6353FF4
	public void CloseBotAgentMask() { }

	// RVA: 0x63541C8 Offset: 0x63541C8 VA: 0x63541C8
	private void OnShowWinterLand25CabinTopTip(bool isShow) { }

	// RVA: 0x6354478 Offset: 0x6354478 VA: 0x6354478
	private void OnShowVBadgeCabinBroadcast(bool isShow) { }

	// RVA: 0x6354758 Offset: 0x6354758 VA: 0x6354758
	private void OnShowCommonCabinTopTip(UiCommonShowCabinTopTipContext ctx) { }

	// RVA: 0x635494C Offset: 0x635494C VA: 0x635494C
	private void DetachCommonCabinTopTip() { }

	// RVA: 0x6303E08 Offset: 0x6303E08 VA: 0x6303E08
	private void RefreshReviveMissionWhenObserverChange(Player player) { }

	// RVA: 0x63549C4 Offset: 0x63549C4 VA: 0x63549C4
	public void AddForbidPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x6354AD4 Offset: 0x6354AD4 VA: 0x6354AD4
	public void RemoveForbidPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x6354BE4 Offset: 0x6354BE4 VA: 0x6354BE4
	public bool IsContainsForbidedPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x6354CB8 Offset: 0x6354CB8 VA: 0x6354CB8
	private void OnPlayerKnockdownStateChange(uint param) { }

	// RVA: 0x635507C Offset: 0x635507C VA: 0x635507C
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x6306B48 Offset: 0x6306B48 VA: 0x6306B48
	private void ClearPlayerChatBox(HMGPJFPFGNN playerID) { }

	// RVA: 0x635538C Offset: 0x635538C VA: 0x635538C
	public void RemovePlayerChatBox(HMGPJFPFGNN playerID, UIHudChatBoxController ctrl) { }

	// RVA: 0x6306CF8 Offset: 0x6306CF8 VA: 0x6306CF8
	private void ClearPlayerChatBox3D(HMGPJFPFGNN playerID) { }

	// RVA: 0x63554E8 Offset: 0x63554E8 VA: 0x63554E8
	public void ClearAllPlayerChatBoxes() { }

	// RVA: 0x63556FC Offset: 0x63556FC VA: 0x63556FC
	public void Show3PLeaderboardTitle(HMGPJFPFGNN playerID, bool isLeaderboardTitle) { }

	// RVA: 0x63560A0 Offset: 0x63560A0 VA: 0x63560A0
	private static bool PhysicsCheckIgnoreWeaponShile(Collider col) { }

	// RVA: 0x63561F0 Offset: 0x63561F0 VA: 0x63561F0
	public void ShowLocalPlayerLeaderboardTitle(bool isLeaderBoardTitle) { }

	// RVA: 0x6356634 Offset: 0x6356634 VA: 0x6356634
	public void PrePoolReviveFlyingPetAimTargetUI() { }

	// RVA: 0x6356718 Offset: 0x6356718 VA: 0x6356718
	public UIHudReviveFlyingPetAimTargetController GetReviveFlyingPetAimTargetUI() { }

	// RVA: 0x6356830 Offset: 0x6356830 VA: 0x6356830
	public void RecycleReviveFlyingPetAimTargetUI() { }

	// RVA: 0x6356970 Offset: 0x6356970 VA: 0x6356970
	public void ShowElectricGirlAimTargetUI(BDHMHBIEDIL skill) { }

	// RVA: 0x6356B58 Offset: 0x6356B58 VA: 0x6356B58
	public void HideElectricGirlAimTargetUI() { }

	// RVA: 0x6356C60 Offset: 0x6356C60 VA: 0x6356C60
	public void ShowTeleportKnockDownScanResultUI(OEDHJMDIFBJ skill, List<uint> scanResult) { }

	// RVA: 0x6356E54 Offset: 0x6356E54 VA: 0x6356E54
	public void HideTeleportKnockDownScanResultUI() { }

	// RVA: 0x6356F5C Offset: 0x6356F5C VA: 0x6356F5C
	public void ShowAuroraBoySkillUI(CNPGLICMHCN skill) { }

	// RVA: 0x6357104 Offset: 0x6357104 VA: 0x6357104
	public void HideAuroraBoySkillUI() { }

	// RVA: 0x6357230 Offset: 0x6357230 VA: 0x6357230 Slot: 88
	protected virtual Type GetMiniMapInZoneStateUIType() { }

	// RVA: 0x6357288 Offset: 0x6357288 VA: 0x6357288
	protected void OnInZoneStateCome(uint inZoneType) { }

	// RVA: 0x63575DC Offset: 0x63575DC VA: 0x63575DC Slot: 16
	protected override bool OnCheckGroupNtf() { }

	// RVA: 0x63576E8 Offset: 0x63576E8 VA: 0x63576E8
	private bool TryProcessInGameResultInvite(object[] data) { }

	// RVA: 0x6357B1C Offset: 0x6357B1C VA: 0x6357B1C
	private void OpenInGameResultInviteTipsBox(object ntfData, bool isReceivedInMatchResult) { }

	// RVA: 0x6357EE8 Offset: 0x6357EE8 VA: 0x6357EE8
	public void OpenRematchInvitePopup() { }

	// RVA: 0x62FBED8 Offset: 0x62FBED8 VA: 0x62FBED8
	public void CloseRematchInvitePopup() { }

	// RVA: 0x63580C8 Offset: 0x63580C8 VA: 0x63580C8
	public void SaveRematchInviteIgnoreTodayIfChecked() { }

	// RVA: 0x630A284 Offset: 0x630A284 VA: 0x630A284
	private void ShowPendingMixGroupMessagesAsInvitationTipsBox() { }

	// RVA: 0x63581A4 Offset: 0x63581A4 VA: 0x63581A4
	private bool IsMatchResultOrSpectatorInviteJoinRequest(object[] data) { }

	// RVA: 0x6358294 Offset: 0x6358294 VA: 0x6358294 Slot: 17
	protected override void ProcessInviteTipImmediately(ProcessInviteTipImmediatelyContext ctx) { }

	// RVA: 0x63585D0 Offset: 0x63585D0 VA: 0x63585D0
	public void TryShowInGameGroupInviteOrJoinRequestBox(object[] data) { }

	// RVA: 0x63588E8 Offset: 0x63588E8 VA: 0x63588E8
	private void ShowInGameGroupInviteBox(GroupInviteNtf inviteNtfData) { }

	[IDTag(1)]
	// RVA: 0x6359870 Offset: 0x6359870 VA: 0x6359870
	private void OnInGameAcceptGroupInvite(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x635A110 Offset: 0x635A110 VA: 0x635A110
	private void OnInGameAcceptGroupInviteRequestPresenceNtfCallBack() { }

	[IDTag(0)]
	// RVA: 0x6359F78 Offset: 0x6359F78 VA: 0x6359F78
	public void OnInGameAcceptGroupInvite(GroupInviteNtf groupInviteNtf) { }

	// RVA: 0x635A4D8 Offset: 0x635A4D8 VA: 0x635A4D8
	private void OnInGameRejectGroupInvite(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x635A90C Offset: 0x635A90C VA: 0x635A90C
	private void OnInGameGroupInviteTimeOut(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x635AC04 Offset: 0x635AC04 VA: 0x635AC04
	private void OnInGameGroupInviteToggleChange(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x635916C Offset: 0x635916C VA: 0x635916C
	private void ShowInGameGroupJoinRequestBox(GroupJoinRequestNtf joinRequestNtfData) { }

	// RVA: 0x635ADD4 Offset: 0x635ADD4 VA: 0x635ADD4
	private void OnInGameAcceptGroupRequestJoin(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x635B154 Offset: 0x635B154 VA: 0x635B154
	public void HandleByGroupMemberInviteType(UIModelGroup.GroupMemberInviteType groupInviteType) { }

	// RVA: 0x635B2E8 Offset: 0x635B2E8 VA: 0x635B2E8
	private void OnInGameRejectGroupRequestJoin(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x635B5C8 Offset: 0x635B5C8 VA: 0x635B5C8
	private void OnInGameGroupRequestJoinTimeOut(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x635B744 Offset: 0x635B744 VA: 0x635B744
	private void OnInGameGroupRequestJoinToggleChange(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x6359E2C Offset: 0x6359E2C VA: 0x6359E2C
	private void ExitAndCloseInGameInviteBox(UIHudCommonChooseBoxController ctrl) { }

	// RVA: 0x62FC604 Offset: 0x62FC604 VA: 0x62FC604
	private void CancelInGameGroupInviteOrJoinRequestDataDelayCall() { }

	// RVA: 0x635B90C Offset: 0x635B90C VA: 0x635B90C
	public void ShowFeedback(LCGNBGPGHCG msg) { }

	// RVA: 0x6324C04 Offset: 0x6324C04 VA: 0x6324C04
	public void CloseWaitingThumbUp() { }

	// RVA: 0x635B984 Offset: 0x635B984 VA: 0x635B984
	public void OnCabinWaitingEnd() { }

	// RVA: 0x635BF10 Offset: 0x635BF10 VA: 0x635BF10
	private void UpdateWeatherPresetSetting() { }

	// RVA: 0x635C19C Offset: 0x635C19C VA: 0x635C19C
	private void OnCSShowRound() { }

	// RVA: 0x635C34C Offset: 0x635C34C VA: 0x635C34C
	public void OnOpenPopMenu(UiOpenpopmenuContext ctx) { }

	// RVA: 0x635C64C Offset: 0x635C64C VA: 0x635C64C
	private void ShowBuffECACustomContentLabelOnDamageTarget(GEvent data) { }

	// RVA: 0x635CABC Offset: 0x635CABC VA: 0x635CABC
	public void OpenFPPModeUI() { }

	// RVA: 0x635CCD8 Offset: 0x635CCD8 VA: 0x635CCD8
	public void CloseFPPModeUI() { }

	// RVA: 0x635CDBC Offset: 0x635CDBC VA: 0x635CDBC
	public void CreateCabinMapIcon(DPGEENFOMDH info) { }

	// RVA: 0x635CEE8 Offset: 0x635CEE8 VA: 0x635CEE8
	private void ShowInventoryExchange(GEvent data) { }

	// RVA: 0x635D204 Offset: 0x635D204 VA: 0x635D204
	private void ShowInventoryExchangeInBag(GEvent data) { }

	// RVA: 0x635D50C Offset: 0x635D50C VA: 0x635D50C
	private void OnCraftLandShowDownloadPopup(UiCraftlandShowDownloadPopupwindowContext ctx) { }

	// RVA: 0x635D8C0 Offset: 0x635D8C0 VA: 0x635D8C0
	public UIHudEighthCSLevelPlayerStatsController OpenEighthCSInfiniteLevelUI() { }

	// RVA: 0x635D9FC Offset: 0x635D9FC VA: 0x635D9FC
	private void ShowMissionMachineInfoUI(GEvent data) { }

	// RVA: 0x635DCF4 Offset: 0x635DCF4 VA: 0x635DCF4
	private void EnsureRankingStatueDeployedNotificationCreated() { }

	// RVA: 0x635DF48 Offset: 0x635DF48 VA: 0x635DF48
	public UIHudBigHeadHypeSliderController OpenBigHeadHypeSliderCtrl() { }

	// RVA: 0x635E060 Offset: 0x635E060 VA: 0x635E060
	public void OpenGetOffSlideBtn() { }

	// RVA: 0x635E250 Offset: 0x635E250 VA: 0x635E250
	public void OpenSlideSwitchMoveBtn() { }

	// RVA: 0x635E440 Offset: 0x635E440 VA: 0x635E440
	private void OnBooyahBountyRankingStatueSingleCreated(uint statueID) { }

	// RVA: 0x635EB28 Offset: 0x635EB28 VA: 0x635EB28
	public void TryRefreshTeamGoalTeammatesSelectItemView(OFFDMAOMJCC msg) { }

	// RVA: 0x635EDE0 Offset: 0x635EDE0 VA: 0x635EDE0
	private void TryRefreshTeamGoalSelectItemView(uint id, uint lastId, int teamIndex) { }

	// RVA: 0x635F050 Offset: 0x635F050 VA: 0x635F050
	public uint get_LocalPlayerTeamGoalCurSelectId() { }

	// RVA: 0x635F0A8 Offset: 0x635F0A8 VA: 0x635F0A8
	public void set_LocalPlayerTeamGoalCurSelectId(uint value) { }

	// RVA: 0x635F1E0 Offset: 0x635F1E0 VA: 0x635F1E0
	public bool get_IsShowSelectUIFX() { }

	// RVA: 0x635F238 Offset: 0x635F238 VA: 0x635F238
	public void set_IsShowSelectUIFX(bool value) { }

	// RVA: 0x635F298 Offset: 0x635F298 VA: 0x635F298
	public MCOMPNIAHBO get_CSRoundResultRes() { }

	// RVA: 0x635F2F0 Offset: 0x635F2F0 VA: 0x635F2F0
	public void TryClickTeamGoal(uint id, bool canClickItem) { }

	// RVA: 0x635FF98 Offset: 0x635FF98 VA: 0x635FF98
	private void TrySendQuickChat(uint id) { }

	// RVA: 0x636027C Offset: 0x636027C VA: 0x636027C
	private void TryPinMark(uint id) { }

	// RVA: 0x63248B0 Offset: 0x63248B0 VA: 0x63248B0
	private void TryRecoverPinMark() { }

	// RVA: 0x635F508 Offset: 0x635F508 VA: 0x635F508
	private void TrySelectItem(uint id, uint lastId) { }

	// RVA: 0x635F12C Offset: 0x635F12C VA: 0x635F12C
	private void CancelSelectItemDelayCall() { }

	// RVA: 0x63606FC Offset: 0x63606FC VA: 0x63606FC
	private void OnKillCamEntryShow() { }

	// RVA: 0x6360940 Offset: 0x6360940 VA: 0x6360940
	public bool IsKillCamEntryShowing() { }

	// RVA: 0x6360A28 Offset: 0x6360A28 VA: 0x6360A28
	private void OnNBSkyReviveVFXShow(bool show) { }

	// RVA: 0x635F9F4 Offset: 0x635F9F4 VA: 0x635F9F4
	private void TryShowPath(uint id) { }

	// RVA: 0x635F83C Offset: 0x635F83C VA: 0x635F83C
	public void RecyclePath() { }

	// RVA: 0x6360BC0 Offset: 0x6360BC0 VA: 0x6360BC0
	private void InstantArrow(Vector3 pos, Vector3 lookAt) { }

	// RVA: 0x63605F0 Offset: 0x63605F0 VA: 0x63605F0
	public UIHudLockAirDropPosMarkController GetAirDropPointMarkCtrl(uint id) { }

	// RVA: 0x62FC7DC Offset: 0x62FC7DC VA: 0x62FC7DC
	private void ClearTeamGoal() { }

	// RVA: 0x6323EAC Offset: 0x6323EAC VA: 0x6323EAC
	private void TryShowEnemyMark() { }

	// RVA: 0x6360DF4 Offset: 0x6360DF4 VA: 0x6360DF4
	public UIInGameScene.AdminAbuseUIFXPendingRequest RequestAdminAbuseUIFXFollowPlayerAsync(HMGPJFPFGNN targetPlayerID, ResourceID resourceID, float endTime, ResourceID icon, Action<UIHudBuffPanelFollowPlayerController.AdminAbuseUIFXRequest> completed, string buffValueText = "", float thunderboltEndTime = 0) { }

	// RVA: 0x636186C Offset: 0x636186C VA: 0x636186C
	private UInt128 AdminAbuseHeadHudGroup() { }

	// RVA: 0x63619DC Offset: 0x63619DC VA: 0x63619DC
	internal bool IsAdminAbuseHeadHudGroupVisible() { }

	// RVA: 0x636169C Offset: 0x636169C VA: 0x636169C
	private void RegisterAdminAbuseHeadHud(UIHudBuffPanelFollowPlayerController ctrl) { }

	// RVA: 0x6361AE8 Offset: 0x6361AE8 VA: 0x6361AE8
	private UIHudBuffPanelFollowPlayerController GetHudBuffPanelFollowPlayer(Player player) { }

	// RVA: 0x6361E04 Offset: 0x6361E04 VA: 0x6361E04
	private void RecycleHudBuffPanelFollowPlayer(UIHudBuffPanelFollowPlayerController ctrl) { }

	// RVA: 0x6361EF4 Offset: 0x6361EF4 VA: 0x6361EF4
	public void CloseHudBuffPanelFollowPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x6362140 Offset: 0x6362140 VA: 0x6362140
	private static bool IsDebuffDisplayType(EKCBOCOCOPC displayType) { }

	// RVA: 0x63621A0 Offset: 0x63621A0 VA: 0x63621A0
	private void OnDebuffIconDisplayChanged(bool enabled) { }

	// RVA: 0x6362220 Offset: 0x6362220 VA: 0x6362220
	public void ClearUIFXFollowPlayerByType(EKCBOCOCOPC displayType) { }

	// RVA: 0x636244C Offset: 0x636244C VA: 0x636244C
	public void ShowUIFXFollowPlayer(HMGPJFPFGNN sourcePlayerID, HMGPJFPFGNN targetPlayerID, EKCBOCOCOPC displayType) { }

	[IDTag(1)]
	// RVA: 0x6362774 Offset: 0x6362774 VA: 0x6362774
	public void ShowCustomUIFXFollowPlayer(HMGPJFPFGNN targetPlayerID, ResourceID resourceID, float lifeTime, ResourceID buffIconResID) { }

	[IDTag(0)]
	// RVA: 0x6362870 Offset: 0x6362870 VA: 0x6362870
	public void ShowCustomUIFXFollowPlayer(HMGPJFPFGNN targetPlayerID, ResourceID resourceID, float lifeTime, ResourceID buffIconResID, string buffValueText) { }

	// RVA: 0x6362B18 Offset: 0x6362B18 VA: 0x6362B18
	public UIHudBuffPanelFollowPlayerController.AdminAbuseUIFXRequest RequestAdminAbuseUIFXFollowPlayer(HMGPJFPFGNN targetPlayerID, ResourceID resourceID, float lifeTime, ResourceID buffIconResID, string buffValueText = "") { }

	// RVA: 0x630B0DC Offset: 0x630B0DC VA: 0x630B0DC
	private void CloseAllHudBuffPanelFollowPlayer() { }

	// RVA: 0x6362DEC Offset: 0x6362DEC VA: 0x6362DEC
	public bool IsCSRoundMVP(HMGPJFPFGNN playerID) { }

	// RVA: 0x62FB974 Offset: 0x62FB974 VA: 0x62FB974
	private void CancelRestoreFirstCSHonor() { }

	// RVA: 0x63238F4 Offset: 0x63238F4 VA: 0x63238F4
	private void TryRestoreFirstCSHonor() { }

	// RVA: 0x6323C68 Offset: 0x6323C68 VA: 0x6323C68
	private void TryShowCSRoundMVP() { }

	// RVA: 0x6363164 Offset: 0x6363164 VA: 0x6363164
	private UIHudCSRoundMVPController EnsureLocalPlayerCSRoundMVPCtrl() { }

	// RVA: 0x633E4A0 Offset: 0x633E4A0 VA: 0x633E4A0
	private ResourceID GetBattleBoardResourceID() { }

	// RVA: 0x633DA90 Offset: 0x633DA90 VA: 0x633DA90
	private UIInGameBattleBoardController EnsureBattleBoardController() { }

	// RVA: 0x62FB884 Offset: 0x62FB884 VA: 0x62FB884
	private void CancelBattleBoardLoad() { }

	// RVA: 0x636356C Offset: 0x636356C VA: 0x636356C
	private void OnBattleBoardLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x63637DC Offset: 0x63637DC VA: 0x63637DC
	private void OnBattleBoardInstantiated(uint ticket, ResourceID resID, GameObject go) { }

	// RVA: 0x6363CE8 Offset: 0x6363CE8 VA: 0x6363CE8
	public void TryShowSeafoodGlassBridgeBuff() { }

	// RVA: 0x6363FDC Offset: 0x6363FDC VA: 0x6363FDC
	public void TryHideSeafoodGlassBridgeBuff() { }

	// RVA: 0x63640C0 Offset: 0x63640C0 VA: 0x63640C0
	public bool CheckShowNewbieCSShopGuide() { }

	// RVA: 0x6364490 Offset: 0x6364490 VA: 0x6364490
	public void TryShowNewbieCSShopEntryGuide() { }

	// RVA: 0x636477C Offset: 0x636477C VA: 0x636477C
	public bool CheckShowNewbieCSShopDragUpGuide() { }

	// RVA: 0x6364A5C Offset: 0x6364A5C VA: 0x6364A5C
	public bool CheckShowNewbieCSShopPurchaseGuide() { }

	// RVA: 0x6364CD8 Offset: 0x6364CD8 VA: 0x6364CD8
	public void SetNewbieCSShopPurchaseGuide() { }

	// RVA: 0x6324ECC Offset: 0x6324ECC VA: 0x6324ECC
	private UIBaseController CreateInGameShopController() { }

	// RVA: 0x63255F0 Offset: 0x63255F0 VA: 0x63255F0
	private UIBaseController CreateInGameAirDropShopController() { }

	// RVA: 0x6326AE8 Offset: 0x6326AE8 VA: 0x6326AE8
	private UIBaseController CreateInGamePersonalShopController() { }

	// RVA: 0x6364E5C Offset: 0x6364E5C VA: 0x6364E5C
	private UIHudTechBuildPointSelectionPopupWndController EnsureTechBuildPointSelectionPopupCreated() { }

	// RVA: 0x6365044 Offset: 0x6365044 VA: 0x6365044
	public void ShowTechBuildPointSelectionPopup(uint pointObjectID, UIHudTechBuildPointSelectionItemViewData[] viewDataArr) { }

	// RVA: 0x63650EC Offset: 0x63650EC VA: 0x63650EC
	public void HideTechBuildPointSelectionPopup() { }

	// RVA: 0x63651F4 Offset: 0x63651F4 VA: 0x63651F4
	private void OnTechBuildConstructionAvailableChange(uint changedPointObjectID) { }

	// RVA: 0x6365454 Offset: 0x6365454 VA: 0x6365454
	private void OnOpenSFRoleplaySelectWnd(bool show) { }

	// RVA: 0x63656BC Offset: 0x63656BC VA: 0x63656BC
	public void OpenSFRoleCabinRolePopupWnd() { }

	// RVA: 0x63658C8 Offset: 0x63658C8 VA: 0x63658C8
	private void OnSFRoleplayRefreshRoleEnergy(bool showGuide) { }

	// RVA: 0x6365AF8 Offset: 0x6365AF8 VA: 0x6365AF8
	public void PlayUseGhostUIFX() { }

	// RVA: 0x6365BC8 Offset: 0x6365BC8 VA: 0x6365BC8
	public void ShowSFRoleplayRoleTitle(HMGPJFPFGNN playerID) { }

	// RVA: 0x6365D4C Offset: 0x6365D4C VA: 0x6365D4C
	public void ShowSFRoleplayNoRoleTips(bool needClickMask = false) { }

	// RVA: 0x62DEACC Offset: 0x62DEACC VA: 0x62DEACC
	private void SetupActivityTweenTipsEntries() { }

	[IDTag(0)]
	// RVA: 0x631194C Offset: 0x631194C VA: 0x631194C
	public void ShowActivityPopupMessage(string style, string message, ResourceID iconId, int depth, float duration = 2, int yOffset = 0, bool hideIconIfInvalid = false, bool forcePlay = false, Action onPlay, string broadcastKey) { }

	[IDTag(1)]
	// RVA: 0x6366430 Offset: 0x6366430 VA: 0x6366430
	public void ShowActivityPopupMessage(ResourceID styleRes, string message, ResourceID iconId, int depth, float duration = 2, int yOffset = 0, string broadcastKey) { }

	[IDTag(2)]
	// RVA: 0x6366998 Offset: 0x6366998 VA: 0x6366998
	public void ShowActivityPopupMessage(ResourceID styleRes, string message, string iconResName, int depth, float duration = 2, int yOffset = 0) { }

	// RVA: 0x636615C Offset: 0x636615C VA: 0x636615C
	private void ShowActivityPopupMessageInternal(UIHudActivityTweenTipsEntry matchedEntry, string message, ResourceID iconId, int depth, float duration = 2, int yOffset = 0, bool hideIconIfInvalid = false, bool forcePlay = false, Action onPlay, string broadcastKey) { }

	// RVA: 0x62FBA58 Offset: 0x62FBA58 VA: 0x62FBA58
	private void CleanupActivityTweenTipsEntries() { }

	// RVA: 0x62DEF7C Offset: 0x62DEF7C VA: 0x62DEF7C
	private void SetupActivityTweenTips2Entries() { }

	// RVA: 0x6366B14 Offset: 0x6366B14 VA: 0x6366B14
	public void ShowActivityPopup2Message(string style, ResourceID iconId, int depth, float duration = 2, int yOffset = 0) { }

	// RVA: 0x63673F0 Offset: 0x63673F0 VA: 0x63673F0
	public bool CheckShowActivityPopup2Style(string style) { }

	// RVA: 0x62FBB00 Offset: 0x62FBB00 VA: 0x62FBB00
	private void CleanupActivityTweenTips2Entries() { }

	// RVA: 0x63675A8 Offset: 0x63675A8 VA: 0x63675A8
	public void OnTeamGatherRequestInfoUpdate(NNOGLHJPLBN msg) { }

	// RVA: 0x6367760 Offset: 0x6367760 VA: 0x6367760
	public void OnTeamGatherResponseInfoUpdate(LLOGNEIAJJG msg) { }

	// RVA: 0x6367A04 Offset: 0x6367A04 VA: 0x6367A04
	public void OnLocalTeamGatherPointUsingEnd() { }

	// RVA: 0x6367B94 Offset: 0x6367B94 VA: 0x6367B94
	private UIHudPocketReviveSelectPopupWndController EnsurePocketReviveSelectPopupCreated() { }

	// RVA: 0x6367D84 Offset: 0x6367D84 VA: 0x6367D84
	public void ShowPocketReviveSelectPopup(UIHudPocketReviveSelectPopupWndViewData viewData) { }

	// RVA: 0x6354F74 Offset: 0x6354F74 VA: 0x6354F74
	public void HidePocketReviveSelectPopup() { }

	// RVA: 0x6367E14 Offset: 0x6367E14 VA: 0x6367E14
	public void ShowReviveCardBubbleTips(KKFNJNOKNPO msg) { }

	// RVA: 0x62E8684 Offset: 0x62E8684 VA: 0x62E8684
	private void OpenReviveCardBubbleHud() { }

	// RVA: 0x6367F24 Offset: 0x6367F24 VA: 0x6367F24
	public void OpenJSGhostFireHud() { }

	// RVA: 0x6368184 Offset: 0x6368184 VA: 0x6368184
	public void RefreshJSGhostFireHud() { }

	// RVA: 0x6368254 Offset: 0x6368254 VA: 0x6368254
	public void OpenJSGhostAnimHud() { }

	// RVA: 0x63683C0 Offset: 0x63683C0 VA: 0x63683C0
	public void RefreshJSGhostAnimHud() { }

	// RVA: 0x6368490 Offset: 0x6368490 VA: 0x6368490
	public void EnterOrLeaveGulagProcessTip(bool isEnter) { }

	// RVA: 0x6369114 Offset: 0x6369114 VA: 0x6369114
	public void ShowGB_GPGulagTips(float time) { }

	// RVA: 0x6369370 Offset: 0x6369370 VA: 0x6369370
	public void ReSetGB_GPGulagTips() { }

	// RVA: 0x6369440 Offset: 0x6369440 VA: 0x6369440
	public void ShowGB_GPGulagPhaseTime(float time) { }

	// RVA: 0x63696A4 Offset: 0x63696A4 VA: 0x63696A4
	public void ReSetGB_GPGulagPhaseTime() { }

	// RVA: 0x6369774 Offset: 0x6369774 VA: 0x6369774
	public void OnGB_GPGulagShowResult(LPJMADGINIO result) { }

	// RVA: 0x6369A60 Offset: 0x6369A60 VA: 0x6369A60
	private void OnRefreshPunishKillUI(UiPunishKillRefreshContext ctx) { }

	// RVA: 0x6369FBC Offset: 0x6369FBC VA: 0x6369FBC
	public void OnLeaveGroup() { }

	// RVA: 0x63005D0 Offset: 0x63005D0 VA: 0x63005D0
	private void OpenSuperEmoteHud() { }

	// RVA: 0x636A0B0 Offset: 0x636A0B0 VA: 0x636A0B0
	public void CloseSuperEmoteHud() { }

	// RVA: 0x636A214 Offset: 0x636A214 VA: 0x636A214
	public void OpenFollowEmoteCancelHud() { }

	// RVA: 0x636A444 Offset: 0x636A444 VA: 0x636A444
	public void CloseFollowEmoteCancelHud() { }

	// RVA: 0x636A528 Offset: 0x636A528 VA: 0x636A528
	public void OpenSuperEmoteFriendAddHud(HMGPJFPFGNN playerId) { }

	// RVA: 0x636A9B4 Offset: 0x636A9B4 VA: 0x636A9B4
	public void CloseSuperEmoteFriendAddHud() { }

	// RVA: 0x636AAB4 Offset: 0x636AAB4 VA: 0x636AAB4
	public void OpenSuperEmoteLike() { }

	// RVA: 0x636ACF0 Offset: 0x636ACF0 VA: 0x636ACF0
	public void OpenTeamFlightFriendAddHud(HMGPJFPFGNN playerId) { }

	// RVA: 0x63071FC Offset: 0x63071FC VA: 0x63071FC
	public void CloseTeamFlightFriendAddHud() { }

	// RVA: 0x634592C Offset: 0x634592C VA: 0x634592C
	public void CloseTeamFlightFriendAddHudIfInvalid() { }

	// RVA: 0x636B208 Offset: 0x636B208 VA: 0x636B208
	private bool CanKeepTeamFlightFriendAddHud(HMGPJFPFGNN playerId, Player localPlayer) { }

	// RVA: 0x636B514 Offset: 0x636B514 VA: 0x636B514
	private void OnShowCommonTipsInRightPos(GEvent gEvent) { }

	// RVA: 0x636B7AC Offset: 0x636B7AC VA: 0x636B7AC
	private bool TryOpenWL26_GPHud() { }

	// RVA: 0x636B9D4 Offset: 0x636B9D4 VA: 0x636B9D4
	private void InitWL26_GPOccupyAirdropPosMarks() { }

	// RVA: 0x636BC9C Offset: 0x636BC9C VA: 0x636BC9C
	public void ShowHudWL26_GPOccupyAirdropPosMark(LevelWL26_GPOccupyAirdrop point) { }

	// RVA: 0x636BF14 Offset: 0x636BF14 VA: 0x636BF14
	public void HideHudWL26_GPOccupyAirdropPosMark(uint objectID) { }

	// RVA: 0x636C054 Offset: 0x636C054 VA: 0x636C054
	public void ShowHudReviveBoxPosMark(uint reviveBoxUID) { }

	// RVA: 0x636C1F0 Offset: 0x636C1F0 VA: 0x636C1F0
	public void HideHudReviveBoxPosMark(uint reviveBoxUID) { }

	// RVA: 0x636C344 Offset: 0x636C344 VA: 0x636C344
	public void ShowHudDreamlandBoyPetHP(uint petUID) { }

	// RVA: 0x636C4E0 Offset: 0x636C4E0 VA: 0x636C4E0
	public void HideHudDreamlandBoyPetHP(uint petUID) { }

	// RVA: 0x636C634 Offset: 0x636C634 VA: 0x636C634
	public void ShowHudScout3PHP(uint scoutUID) { }

	// RVA: 0x636C7D0 Offset: 0x636C7D0 VA: 0x636C7D0
	public void HideHudScout3PHP(uint scoutUID) { }

	// RVA: 0x636C924 Offset: 0x636C924 VA: 0x636C924
	public void HideHudFollowSpaceShieldForceDownHP(uint spaceShieldUID) { }

	// RVA: 0x636CA78 Offset: 0x636CA78 VA: 0x636CA78
	public void ShowHudFlightBubbleDistance(uint flightBubbleUID, float scale = 1) { }

	// RVA: 0x636CC40 Offset: 0x636CC40 VA: 0x636CC40
	public void HideHudFlightBubbleDistance(uint flightBubbleUID) { }

	// RVA: 0x636CD94 Offset: 0x636CD94 VA: 0x636CD94
	private void SetHudPresetPickMainVisibile(bool Show) { }

	// RVA: 0x6321C8C Offset: 0x6321C8C VA: 0x6321C8C
	private void SetHudPresetPickMainUIView(bool show) { }

	// RVA: 0x636D0D8 Offset: 0x636D0D8 VA: 0x636D0D8
	public void ShowPresetPickEntrance() { }

	// RVA: 0x636D1BC Offset: 0x636D1BC VA: 0x636D1BC
	public void HidePresetPickUI() { }

	// RVA: 0x63246A8 Offset: 0x63246A8 VA: 0x63246A8
	public void ClosePresetPickUI() { }

	// RVA: 0x636D320 Offset: 0x636D320 VA: 0x636D320
	public void ProcessPresetUIWhenCSShopHide() { }

	// RVA: 0x636CF8C Offset: 0x636CF8C VA: 0x636CF8C
	public bool CheckCanCSPresetPick() { }

	// RVA: 0x636D3F0 Offset: 0x636D3F0 VA: 0x636D3F0
	public void OnGameModeSettingOverwriteFinish() { }

	// RVA: 0x636D4C8 Offset: 0x636D4C8 VA: 0x636D4C8
	public void ShowHudUAVHP(uint id) { }

	// RVA: 0x62FC83C Offset: 0x62FC83C VA: 0x62FC83C
	private void ClearAllHudUAVHP() { }

	[IDTag(0)]
	// RVA: 0x636D714 Offset: 0x636D714 VA: 0x636D714
	public void RecycleHudUAVHP(uint id) { }

	[IDTag(1)]
	// RVA: 0x636D90C Offset: 0x636D90C VA: 0x636D90C
	public void RecycleHudUAVHP(UIHudUAVHPController ctrl) { }

	// RVA: 0x636DAB0 Offset: 0x636DAB0 VA: 0x636DAB0
	public void ShowMicPermissionDenialTip() { }

	// RVA: 0x636DB80 Offset: 0x636DB80 VA: 0x636DB80
	protected void OnHippoCrisisLobbySplitWndShow(UIFrontEndScene.HippoCrisisSplitWndParam ctx) { }

	// RVA: 0x62C86A8 Offset: 0x62C86A8 VA: 0x62C86A8
	public GameObject ShowTeleportFullScreenMask(ResourceID maskUIResID, ResourceID soundResID, float duration = 2.1, bool needHideAll = false) { }

	// RVA: 0x636DCF4 Offset: 0x636DCF4 VA: 0x636DCF4
	public void SetForbidCrouchEndTime(HMBNAECCOPA msg) { }

	// RVA: 0x636DDE4 Offset: 0x636DDE4 VA: 0x636DDE4
	public void OnHudSFRoleplayCabinRoleNotification() { }

	// RVA: 0x62E31BC Offset: 0x62E31BC VA: 0x62E31BC
	public void CloseHudSFRoleplayCabinRoleNotification() { }

	// RVA: 0x62DAD30 Offset: 0x62DAD30 VA: 0x62DAD30
	private void Clear3DBooyahCoroutine() { }

	// RVA: 0x636DFA0 Offset: 0x636DFA0 VA: 0x636DFA0
	public Vector3 GetMiniMapRightBottomWorldPos() { }

	// RVA: 0x636E0A8 Offset: 0x636E0A8 VA: 0x636E0A8
	public void CreateAirdropWeaponMark() { }

	// RVA: 0x636E19C Offset: 0x636E19C VA: 0x636E19C
	public void CreateRevivePointActionBtn() { }

	// RVA: 0x636E51C Offset: 0x636E51C VA: 0x636E51C
	public void ShowSkillPerksController(bool show, uint skillId = 0, uint skillCardDataId = 0) { }

	// RVA: 0x636E818 Offset: 0x636E818 VA: 0x636E818
	public void ShowSkillPowerUpChooseController(bool show, PMKODBIEEFG skillPowerUpItem) { }

	// RVA: 0x636EB0C Offset: 0x636EB0C VA: 0x636EB0C
	private void OnSkillMightyEnergyChangedForCache(uint id, uint id1) { }

	// RVA: 0x62DA6A0 Offset: 0x62DA6A0 VA: 0x62DA6A0
	private void TryCacheSkillMightyChooseResourcesIfActive() { }

	// RVA: 0x636EB80 Offset: 0x636EB80 VA: 0x636EB80
	private void CacheSkillMightyChooseResources() { }

	// RVA: 0x636EE1C Offset: 0x636EE1C VA: 0x636EE1C
	private void DoCacheSkillMightyChooseResource(ResourceID resId, int instCount) { }

	// RVA: 0x636EF60 Offset: 0x636EF60 VA: 0x636EF60
	private void OnLandingFightProtectionInfoChanged(GEvent evt) { }

	// RVA: 0x6305A60 Offset: 0x6305A60 VA: 0x6305A60
	private void CloseLandingFightProtectProgress() { }

	// RVA: 0x636F288 Offset: 0x636F288 VA: 0x636F288
	private void OnLandingFightProtectHintAirTransportCanJump() { }

	// RVA: 0x636F2E0 Offset: 0x636F2E0 VA: 0x636F2E0
	private void OnLandingFightProtectHintMatchEnd() { }

	// RVA: 0x636F400 Offset: 0x636F400 VA: 0x636F400
	public void ShowLandingFightProtectionActiveBanner() { }

	// RVA: 0x636F348 Offset: 0x636F348 VA: 0x636F348
	public void CloseLandingFightProtectionActiveBanner() { }

	// RVA: 0x6337F50 Offset: 0x6337F50 VA: 0x6337F50
	public void RefreshLandingFightProtectHint() { }

	// RVA: 0x62E9F74 Offset: 0x62E9F74 VA: 0x62E9F74
	public void CloseLandingFightProtectHint() { }

	// RVA: 0x636F5D0 Offset: 0x636F5D0 VA: 0x636F5D0
	private bool CanShowLandingFightProtectHint() { }

	// RVA: 0x636F970 Offset: 0x636F970 VA: 0x636F970
	public void OpenInventoryCommon() { }

	// RVA: 0x636FCA8 Offset: 0x636FCA8 VA: 0x636FCA8
	public void OnRemainingInfoRatingShow() { }

	// RVA: 0x636FD70 Offset: 0x636FD70 VA: 0x636FD70
	public bool TryGetLandingFightProtectStateIconWorldPos(out Vector3 worldPos) { }

	// RVA: 0x636FEB0 Offset: 0x636FEB0 VA: 0x636FEB0
	public bool GetIsShowRatingInPlayerRemainInfo() { }

	// RVA: 0x636FF78 Offset: 0x636FF78 VA: 0x636FF78
	protected void OnGroupRemindeeInGameNtf() { }

	// RVA: 0x637011C Offset: 0x637011C VA: 0x637011C
	private void OnGroupJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x62DBE64 Offset: 0x62DBE64 VA: 0x62DBE64
	private void TryShowGroupWaitingViewForFriendObserver() { }

	// RVA: 0x63701F4 Offset: 0x63701F4 VA: 0x63701F4
	private void ShowGroupWaitingViewIfNeeded() { }

	// RVA: 0x63702F4 Offset: 0x63702F4 VA: 0x63702F4
	private void PreCreateInOpenHud() { }

	// RVA: 0x6370430 Offset: 0x6370430 VA: 0x6370430
	private UIHudTutorialTaskInfoController EnsureTutorialTaskInfoHud() { }

	// RVA: 0x6370624 Offset: 0x6370624 VA: 0x6370624
	private void TryStartBRTutorialTaskFeature() { }

	// RVA: 0x6370794 Offset: 0x6370794 VA: 0x6370794
	private void OnPlayerSkillChanged(uint id) { }

	// RVA: 0x63708C8 Offset: 0x63708C8 VA: 0x63708C8
	private void OnUAVRevealMarks(UiHudUavRevealMultiMarksContext ctx) { }

	// RVA: 0x6370AF4 Offset: 0x6370AF4 VA: 0x6370AF4
	private bool TryParseUAVRevealEvent(UiHudUavRevealMultiMarksContext ctx, out HMGPJFPFGNN srcPlayerId, out List<Vector3> positions, out uint endTimeMS) { }

	// RVA: 0x6370F0C Offset: 0x6370F0C VA: 0x6370F0C
	private void RefreshHudUAVRevealMarks(HMGPJFPFGNN srcPlayerId, List<Vector3> positions) { }

	// RVA: 0x6370D24 Offset: 0x6370D24 VA: 0x6370D24
	private void ScheduleHudUAVRevealAutoClear(HMGPJFPFGNN srcPlayerId, float delaySec) { }

	// RVA: 0x63715FC Offset: 0x63715FC VA: 0x63715FC
	private void CancelHudUAVRevealDelayCall(HMGPJFPFGNN srcPlayerId) { }

	// RVA: 0x6370BE4 Offset: 0x6370BE4 VA: 0x6370BE4
	private void ClearHudUAVRevealMarks(HMGPJFPFGNN srcPlayerId) { }

	// RVA: 0x62FBBA8 Offset: 0x62FBBA8 VA: 0x62FBBA8
	private void ClearAllHudUAVRevealMarks() { }

	// RVA: 0x63712E0 Offset: 0x63712E0 VA: 0x63712E0
	private List<UIHudItemMarkShowController> GetOrCreateHudUAVRevealList(HMGPJFPFGNN srcPlayerId) { }

	// RVA: 0x6371754 Offset: 0x6371754 VA: 0x6371754
	private void RecycleHudUAVRevealControllers(List<UIHudItemMarkShowController> controllers) { }

	// RVA: 0x6371450 Offset: 0x6371450 VA: 0x6371450
	private void TrimHudUAVRevealControllers(List<UIHudItemMarkShowController> controllers, int targetCount) { }

	// RVA: 0x62CDE1C Offset: 0x62CDE1C VA: 0x62CDE1C
	public UIBaseController OpenUIInternal(Type type, Transform parent, Vector3 localPosition, EUIAnchor anchor) { }

	// RVA: 0x62F1154 Offset: 0x62F1154 VA: 0x62F1154
	private UInt128 GetUIInternalGroup(Type type) { }

	// RVA: 0x62F1280 Offset: 0x62F1280 VA: 0x62F1280
	private void ApplyUIInternalGroup(UIBaseController controller, UInt128 flag) { }

	[Obsolete("use OpenUIInternal(Type type,Transform parent, Vector3 localPosition, EUIAnchor anchor) instead")]
	// RVA: -1 Offset: -1
	public T OpenUIInternal<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DB28C Offset: 0x79DB28C VA: 0x79DB28C
	|-UIInGameScene.OpenUIInternal<object>
	*/

	// RVA: 0x62CEC60 Offset: 0x62CEC60 VA: 0x62CEC60
	protected UIBaseController OpenUIFromConfig(Type type, Transform parent, bool isUseDefaultConfig = false) { }

	[Obsolete("use OpenUIFromConfig(Type type, Transform parent, bool isUseDefaultConfig = false) instead")]
	// RVA: -1 Offset: -1
	protected T OpenUIFromConfig<T>(Transform parent, bool isUseDefaultConfig = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DAF34 Offset: 0x79DAF34 VA: 0x79DAF34
	|-UIInGameScene.OpenUIFromConfig<object>
	*/

	// RVA: -1 Offset: -1
	protected Vector3 GetPositionFromConfig<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D9CC4 Offset: 0x79D9CC4 VA: 0x79D9CC4
	|-UIInGameScene.GetPositionFromConfig<object>
	*/

	// RVA: -1 Offset: -1
	protected Vector3 GetScaleFromConfig<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DA090 Offset: 0x79DA090 VA: 0x79DA090
	|-UIInGameScene.GetScaleFromConfig<object>
	*/

	// RVA: -1 Offset: -1
	public double GetAlphaFromConfig<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D9A44 Offset: 0x79D9A44 VA: 0x79D9A44
	|-UIInGameScene.GetAlphaFromConfig<object>
	*/

	// RVA: 0x62E743C Offset: 0x62E743C VA: 0x62E743C
	public string GetHudNameByType(Type t) { }

	// RVA: 0x62DD7CC Offset: 0x62DD7CC VA: 0x62DD7CC
	protected void ChangeGroupSettingHigh(Type type, bool isAdd, ulong[] settings) { }

	// RVA: 0x62DE278 Offset: 0x62DE278 VA: 0x62DE278
	protected void ChangeGroupSetting(Type type, bool isAdd, ulong[] settings) { }

	// RVA: 0x6371998 Offset: 0x6371998 VA: 0x6371998
	private bool isPowerOfTwo(ulong x) { }

	// RVA: 0x6371A08 Offset: 0x6371A08 VA: 0x6371A08
	private int GetPowerOfTwo(ulong x) { }

	// RVA: -1 Offset: -1
	protected void OverrideGroupSettings<T>(uint[] bs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DBB34 Offset: 0x79DBB34 VA: 0x79DBB34
	|-UIInGameScene.OverrideGroupSettings<object>
	|
	|-RVA: 0x79DBCF8 Offset: 0x79DBCF8 VA: 0x79DBCF8
	|-UIInGameScene.OverrideGroupSettings<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x6304D1C Offset: 0x6304D1C VA: 0x6304D1C
	public void ClearMark() { }

	// RVA: 0x6371B7C Offset: 0x6371B7C VA: 0x6371B7C
	public void OnSyncCommonBeMarkInfo(MGKHPOPPMGP msg) { }

	[IDTag(1)]
	// RVA: 0x6371FE4 Offset: 0x6371FE4 VA: 0x6371FE4
	public void OnSyncCommonMarkInfo(IAFGMMOKPFN msg) { }

	[IDTag(0)]
	// RVA: 0x637204C Offset: 0x637204C VA: 0x637204C
	private void OnSyncCommonMarkInfo(IAFGMMOKPFN msg, bool isFromObserverSwitch) { }

	// RVA: 0x6371F60 Offset: 0x6371F60 VA: 0x6371F60
	private MarkEnemyType GetMarkType(ECCLLOPMKFF markType) { }

	// RVA: 0x6304F78 Offset: 0x6304F78 VA: 0x6304F78
	public void RefreshLocalPlayerAdminAbuseWantedMark() { }

	// RVA: 0x637296C Offset: 0x637296C VA: 0x637296C
	private static bool ShouldShowLocalPlayerAdminAbuseWantedMark() { }

	// RVA: 0x6372AC0 Offset: 0x6372AC0 VA: 0x6372AC0
	private bool HasHigherPriorityLocalHeadMark(HMGPJFPFGNN targetId) { }

	// RVA: 0x6371A74 Offset: 0x6371A74 VA: 0x6371A74
	private void ClearLocalPlayerAdminAbuseWantedMark() { }

	// RVA: 0x6372C4C Offset: 0x6372C4C VA: 0x6372C4C
	public void SetDragonTaskInfo(uint bossProgress, bool isDragon) { }

	// RVA: 0x6372D50 Offset: 0x6372D50 VA: 0x6372D50
	public void ShowDragonProgressTip() { }

	// RVA: 0x6372E48 Offset: 0x6372E48 VA: 0x6372E48
	public void CacheCdnGuideInfo(KGAOIICDHPE res) { }

	// RVA: 0x63734C4 Offset: 0x63734C4 VA: 0x63734C4
	private bool CheckIsNeedShowNewAvatarSkillGuide(uint skillID) { }

	// RVA: 0x63736A8 Offset: 0x63736A8 VA: 0x63736A8
	public bool ShouldShowHCCdnGuideEntry() { }

	// RVA: 0x6373740 Offset: 0x6373740 VA: 0x6373740
	public void OnEntryShowHippoCrisisCdnGuide() { }

	// RVA: 0x6305FA8 Offset: 0x6305FA8 VA: 0x6305FA8
	public void ShowAllCDNGuide() { }

	// RVA: 0x6374720 Offset: 0x6374720 VA: 0x6374720
	public void ShowTutorialBRAgentGuide() { }

	// RVA: 0x6374AE8 Offset: 0x6374AE8 VA: 0x6374AE8
	public void ShowCDNList(List<string> resUrl, List<string> keys, uint closeTime, bool needAutoClose) { }

	// RVA: 0x637450C Offset: 0x637450C VA: 0x637450C
	public void ShowNewPlayerUnlockFeatureCDN(ref List<string> finalCDNList, ref List<string> finalGuideKeyList, ref uint finalAutoCloseTime) { }

	// RVA: 0x6373AFC Offset: 0x6373AFC VA: 0x6373AFC
	public void ShowCDNGuide(ref List<string> finalCDNList, ref List<string> finalGuideKeyList, ref uint finalAutoCloseTime, ref bool needAutoClose) { }

	// RVA: 0x6374DB8 Offset: 0x6374DB8 VA: 0x6374DB8
	private void OnChangeKnockDownQTE(UiHudKnockdownQteChangeContext ctx) { }

	// RVA: 0x637519C Offset: 0x637519C VA: 0x637519C
	public bool IsTeammateDisconnected(HMGPJFPFGNN pId) { }

	// RVA: 0x635BB94 Offset: 0x635BB94 VA: 0x635BB94
	private void RefreshItemMarksOnCabinWaitingEnd() { }

	// RVA: 0x63752C4 Offset: 0x63752C4 VA: 0x63752C4
	internal float GetItemMarkOverlapAlpha(UIHudItemMarkShowController mark) { }

	// RVA: 0x6375BC4 Offset: 0x6375BC4 VA: 0x6375BC4
	internal void InvalidateItemMarkOverlapAlpha() { }

	// RVA: 0x6375C20 Offset: 0x6375C20 VA: 0x6375C20
	internal bool TryGetLocalOwnMarkForAimCancel(out UIHudItemMarkShowController mark) { }

	// RVA: 0x6375D98 Offset: 0x6375D98 VA: 0x6375D98
	internal void DropDeadAutoItemMarkMergeRecords(List<HMGPJFPFGNN> owners) { }

	// RVA: 0x6375EC0 Offset: 0x6375EC0 VA: 0x6375EC0
	internal void ReapplyMergedMarkMiniMapHide(HMGPJFPFGNN playerID) { }

	// RVA: 0x633AC94 Offset: 0x633AC94 VA: 0x633AC94
	private void OnItemMarkMerged(HMGPJFPFGNN hiddenID, HMGPJFPFGNN representativeID, IFACBAGHDAE itemMarkType, string markName, uint itemMarkId, uint levelObjectId, Vector3 itemPosition) { }

	// RVA: 0x633A274 Offset: 0x633A274 VA: 0x633A274
	private void DropMergedMarkRecord(HMGPJFPFGNN playerID) { }

	// RVA: 0x633C5C0 Offset: 0x633C5C0 VA: 0x633C5C0
	private void RetainMergedMarkRecord(HMGPJFPFGNN playerID) { }

	// RVA: 0x633B68C Offset: 0x633B68C VA: 0x633B68C
	private void RestoreMergedMarksOfRepresentative(HMGPJFPFGNN representativeID) { }

	// RVA: 0x633B2B8 Offset: 0x633B2B8 VA: 0x633B2B8
	private void RefreshMergedMarksOfRepresentative(HMGPJFPFGNN representativeID) { }

	// RVA: 0x6376274 Offset: 0x6376274 VA: 0x6376274
	private void CollectMergedMarks(HMGPJFPFGNN representativeID, bool onlyDetached) { }

	// RVA: 0x6376780 Offset: 0x6376780 VA: 0x6376780
	private void RestoreCollectedMergedMarks() { }

	// RVA: 0x63768E4 Offset: 0x63768E4 VA: 0x63768E4
	private void RestoreMergedMark(HMGPJFPFGNN hiddenID) { }

	// RVA: 0x6375FD8 Offset: 0x6375FD8 VA: 0x6375FD8
	private void HideMergedMarkOnMiniMap(HMGPJFPFGNN playerID) { }

	// RVA: 0x6376CA0 Offset: 0x6376CA0 VA: 0x6376CA0
	private void AddItemMarkOverlapEntry(UIHudItemMarkShowController mark, Vector3 viewPosition) { }

	// RVA: 0x637541C Offset: 0x637541C VA: 0x637541C
	private void UpdateItemMarkOverlapAlpha() { }

	// RVA: 0x6376EF4 Offset: 0x6376EF4 VA: 0x6376EF4
	public void RefreshRiftPassageMarks() { }

	// RVA: 0x637734C Offset: 0x637734C VA: 0x637734C
	public void PlayRiftPassageMarkTransit(uint pairID) { }

	// RVA: 0x6377644 Offset: 0x6377644 VA: 0x6377644
	public bool TryGetRiftPassageMarkOwner(uint pairID, out HMGPJFPFGNN owner, out int teamIndex, out Vector3 markPosition) { }

	// RVA: 0x6336A40 Offset: 0x6336A40 VA: 0x6336A40
	private void SyncRiftPassagePeerMarks() { }

	// RVA: 0x633AE94 Offset: 0x633AE94 VA: 0x633AE94
	private void SyncRiftPassagePeerMark(HMGPJFPFGNN id) { }

	// RVA: 0x633B504 Offset: 0x633B504 VA: 0x633B504
	private void ReleaseRiftPassagePeerMark(HMGPJFPFGNN id) { }

	// RVA: 0x6377968 Offset: 0x6377968 VA: 0x6377968
	public void ShowSpecifiedTargetWaves(uint buffUID, List<Vector3> targetPositions, float normalSizeDistance, float scalePerMeter, bool keepInScreen = false, float minScale = 0.5) { }

	// RVA: 0x6377D74 Offset: 0x6377D74 VA: 0x6377D74
	public void ClearSpecifiedTargetWaves(uint buffUID) { }

	// RVA: 0x6378010 Offset: 0x6378010 VA: 0x6378010
	public void .ctor() { }

	// RVA: 0x6389C50 Offset: 0x6389C50 VA: 0x6389C50
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x638C2B0 Offset: 0x638C2B0 VA: 0x638C2B0
	private void <DelayShowEnterEighthLandUI>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x638C3B4 Offset: 0x638C3B4 VA: 0x638C3B4
	private void <ShowEighthGiftTransfer>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x638C424 Offset: 0x638C424 VA: 0x638C424
	private void <ShowEighthLandResultInternal>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x638C50C Offset: 0x638C50C VA: 0x638C50C
	private void <ShowEighthLandResultInternal>b__38_1() { }

	[CompilerGenerated]
	// RVA: 0x638C51C Offset: 0x638C51C VA: 0x638C51C
	private void <ChangeUIFromWaitingToBattleInternal>b__567_0() { }

	[CompilerGenerated]
	// RVA: 0x638C5B8 Offset: 0x638C5B8 VA: 0x638C5B8
	private void <ChangeUIFromWaitingToBattleInternal>b__567_1() { }

	[CompilerGenerated]
	// RVA: 0x638C654 Offset: 0x638C654 VA: 0x638C654
	private void <OpenCommonHud>b__658_0() { }

	[CompilerGenerated]
	// RVA: 0x638C6F0 Offset: 0x638C6F0 VA: 0x638C6F0
	private void <OpenCommonHud>b__658_1() { }

	[CompilerGenerated]
	// RVA: 0x638C78C Offset: 0x638C78C VA: 0x638C78C
	private void <OpenCommonHud>b__658_2() { }

	[CompilerGenerated]
	// RVA: 0x638CA80 Offset: 0x638CA80 VA: 0x638CA80
	private void <OpenCommonHud>b__658_3() { }

	[CompilerGenerated]
	// RVA: 0x638CB9C Offset: 0x638CB9C VA: 0x638CB9C
	private void <ShowNoobPopup>b__752_0() { }

	[CompilerGenerated]
	// RVA: 0x638CC58 Offset: 0x638CC58 VA: 0x638CC58
	private void <CheckStreamReady>b__767_0() { }

	[CompilerGenerated]
	// RVA: 0x638D024 Offset: 0x638D024 VA: 0x638D024
	private void <IsCustomMatchResult>b__777_0() { }

	[CompilerGenerated]
	// RVA: 0x638D184 Offset: 0x638D184 VA: 0x638D184
	private void <OnGameOpeningEnd>b__1113_0() { }

	[CompilerGenerated]
	// RVA: 0x638D240 Offset: 0x638D240 VA: 0x638D240
	private void <OnGameOpeningEnd>b__1113_3() { }

	[CompilerGenerated]
	// RVA: 0x638D244 Offset: 0x638D244 VA: 0x638D244
	private void <OnCommonCoinsGotForBonusInfo>b__1150_0() { }

	[CompilerGenerated]
	// RVA: 0x638D310 Offset: 0x638D310 VA: 0x638D310
	private void <OnSelfIdentityChanged>b__1179_0() { }

	[CompilerGenerated]
	// RVA: 0x638D3E0 Offset: 0x638D3E0 VA: 0x638D3E0
	private void <OnRequestGameResumeConfirm>b__1266_0() { }

	[CompilerGenerated]
	// RVA: 0x638D4A0 Offset: 0x638D4A0 VA: 0x638D4A0
	private void <OnRequestGameResumeConfirm>b__1266_1() { }

	[CompilerGenerated]
	// RVA: 0x638D550 Offset: 0x638D550 VA: 0x638D550
	private void <OnRequestGameResumeConfirm>b__1266_2() { }

	[CompilerGenerated]
	// RVA: 0x638D600 Offset: 0x638D600 VA: 0x638D600
	private bool <OnInGameAcceptGroupInviteRequestPresenceNtfCallBack>b__1455_0(FriendAccountInfo x) { }

	[CompilerGenerated]
	// RVA: 0x638D638 Offset: 0x638D638 VA: 0x638D638
	private void <OnCSShowRound>b__1472_0() { }

	[CompilerGenerated]
	// RVA: 0x638D704 Offset: 0x638D704 VA: 0x638D704
	private void <OnBooyahBountyRankingStatueSingleCreated>b__1487_0() { }

	[CompilerGenerated]
	// RVA: 0x638D7D0 Offset: 0x638D7D0 VA: 0x638D7D0
	private void <TrySelectItem>b__1511_0() { }

	// RVA: 0x638DA60 Offset: 0x638DA60 VA: 0x638DA60
	public bool <>iFixBaseProxy_UseInGamePreInstancePoolReturn() { }

	// RVA: 0x638DA68 Offset: 0x638DA68 VA: 0x638DA68
	public void <>iFixBaseProxy_Destory() { }

	// RVA: 0x638DA70 Offset: 0x638DA70 VA: 0x638DA70
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x638DA78 Offset: 0x638DA78 VA: 0x638DA78
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x638DA80 Offset: 0x638DA80 VA: 0x638DA80
	public Transform <>iFixBaseProxy_FindUIRoot() { }

	// RVA: 0x638DA88 Offset: 0x638DA88 VA: 0x638DA88
	public bool <>iFixBaseProxy_TryAcceptInGameTip(string P0) { }

	// RVA: 0x638DA90 Offset: 0x638DA90 VA: 0x638DA90
	public void <>iFixBaseProxy_ShowPopupMessage(string P0, float P1, bool P2) { }

	// RVA: 0x638DA98 Offset: 0x638DA98 VA: 0x638DA98
	public void <>iFixBaseProxy_ShowPopupMessageWithBroadcastKey(string P0, float P1, bool P2, string P3) { }

	// RVA: 0x638DAA0 Offset: 0x638DAA0 VA: 0x638DAA0
	public void <>iFixBaseProxy_DispatchTweenTipsWithIcon(UiOpentweentipsWithIconContext P0, bool P1) { }

	// RVA: 0x638DAA8 Offset: 0x638DAA8 VA: 0x638DAA8
	public void <>iFixBaseProxy_SetActiveGroup(ulong P0, bool P1, bool P2, byte P3) { }

	// RVA: 0x638DAB0 Offset: 0x638DAB0 VA: 0x638DAB0
	public bool <>iFixBaseProxy_OnCheckGroupNtf() { }

	// RVA: 0x638DAB8 Offset: 0x638DAB8 VA: 0x638DAB8
	public void <>iFixBaseProxy_ProcessInviteTipImmediately(ProcessInviteTipImmediatelyContext P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMapStateType // TypeDefIndex: 13600
{

	// Fields
	public int value__; // 0x0
	public const UIInGameScene.EMapStateType MiniMap = 0;
	public const UIInGameScene.EMapStateType BigMap = 1;
	public const UIInGameScene.EMapStateType SideMap = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FightingEffectCategory // TypeDefIndex: 13601
{

	// Fields
	public int value__; // 0x0
	public const UIInGameScene.FightingEffectCategory RevivePoint = 0;
	public const UIInGameScene.FightingEffectCategory Treasury = 1;
	public const UIInGameScene.FightingEffectCategory TechAirDrop = 2;
	public const UIInGameScene.FightingEffectCategory LockAirDrop = 3;
	public const UIInGameScene.FightingEffectCategory EnergyDevice = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AdminAbuseUIFXPendingRequest // TypeDefIndex: 13602
{

	// Fields
	internal Player Player; // 0x10
	internal HGLGCJPLLHH Match; // 0x18
	internal ResourceID Resource; // 0x20
	internal ResourceID Icon; // 0x24
	internal float EndTime; // 0x28
	internal float DisplayEndTime; // 0x2C
	internal bool AllowThunderboltAfterDisplay; // 0x30
	internal float ThunderboltEndTime; // 0x34
	internal string Value; // 0x38
	internal Action<UIHudBuffPanelFollowPlayerController.AdminAbuseUIFXRequest> Callback; // 0x40
	internal Action Cancelled; // 0x48
	[CompilerGenerated]
	private bool <IsPending>k__BackingField; // 0x50

	// Properties
	public bool IsPending { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x64C9554 Offset: 0x64C9554 VA: 0x64C9554
	public bool get_IsPending() { }

	[CompilerGenerated]
	// RVA: 0x64C955C Offset: 0x64C955C VA: 0x64C955C
	private void set_IsPending(bool value) { }

	// RVA: 0x64C9564 Offset: 0x64C9564 VA: 0x64C9564
	internal void .ctor() { }

	// RVA: 0x64C9590 Offset: 0x64C9590 VA: 0x64C9590
	internal void Finish(UIHudBuffPanelFollowPlayerController ctrl) { }

	// RVA: 0x64C97E4 Offset: 0x64C97E4 VA: 0x64C97E4
	public void Cancel() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class PendingAdminAbuseHud // TypeDefIndex: 13603
{

	// Fields
	public Player Player; // 0x10
	public readonly List<UIInGameScene.AdminAbuseUIFXPendingRequest> Requests; // 0x18
	public UIBaseScene.AsyncUICreationRequest Creation; // 0x20

	// Methods

	// RVA: 0x64C9870 Offset: 0x64C9870 VA: 0x64C9870
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUIGroup // TypeDefIndex: 13604
{

	// Fields
	public ulong value__; // 0x0
	public const UIInGameScene.EUIGroup UIGroup_InGameNormal = 1;
	public const UIInGameScene.EUIGroup UIGroup_Inventory = 2;
	public const UIInGameScene.EUIGroup UIGroup_Driver = 4;
	public const UIInGameScene.EUIGroup UIGroup_Passenger = 8;
	public const UIInGameScene.EUIGroup UIGroup_Skydiving = 16;
	public const UIInGameScene.EUIGroup UIGroup_Sighting = 32;
	public const UIInGameScene.EUIGroup UIGroup_MatchEnd = 64;
	public const UIInGameScene.EUIGroup UIGroup_HideAll = 128;
	public const UIInGameScene.EUIGroup UIGroup_BIGMAP = 256;
	public const UIInGameScene.EUIGroup UIGroup_Observer = 512;
	public const UIInGameScene.EUIGroup UIGroup_KnockDown = 1024;
	public const UIInGameScene.EUIGroup UIGroup_SpectatorFixed = 2048;
	public const UIInGameScene.EUIGroup UIGroup_SpectatorFree = 4096;
	public const UIInGameScene.EUIGroup UIGroup_OnStrop = 8192;
	public const UIInGameScene.EUIGroup UIGroup_RoomObserver = 16384;
	public const UIInGameScene.EUIGroup UIGroup_InJetFly = 32768;
	public const UIInGameScene.EUIGroup UIGroup_ActiveSkill = 65536;
	public const UIInGameScene.EUIGroup UIGroup_ActiveSkillAllowAction = 131072;
	public const UIInGameScene.EUIGroup UIGroup_PendingRevive = 262144;
	public const UIInGameScene.EUIGroup UIGroup_OnSeat = 524288;
	public const UIInGameScene.EUIGroup UIGroup_OnCatapult = 1048576;
	public const UIInGameScene.EUIGroup UIGroup_CatapultFalling = 2097152;
	public const UIInGameScene.EUIGroup UIGroup_PendingReviveReborn = 4194304;
	public const UIInGameScene.EUIGroup UIGroup_InFoldWing = 8388608;
	public const UIInGameScene.EUIGroup UIGroup_Skateboarding = 16777216;
	public const UIInGameScene.EUIGroup UIGroup_SnowMan = 33554432;
	public const UIInGameScene.EUIGroup UIGroup_Cutscene = 67108864;
	public const UIInGameScene.EUIGroup UIGroup_ReaperMode = 134217728;
	public const UIInGameScene.EUIGroup UIGroup_ObserverMatchEndShow = 268435456;
	public const UIInGameScene.EUIGroup UIGroup_Photograph = 536870912;
	public const UIInGameScene.EUIGroup UIGroup_NewDeath = 1073741824;
	public const UIInGameScene.EUIGroup UIGroup_OnFerrisWheel = 2147483648;
	public const UIInGameScene.EUIGroup UIGroup_WereWolves = 4294967296;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditFree = 8589934592;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditLook = 17179869184;
	public const UIInGameScene.EUIGroup UIGroup_ScoutDriving = 34359738368;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditLock = 68719476736;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditPreviewLock = 137438953472;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditPreviewFree = 274877906944;
	public const UIInGameScene.EUIGroup UIGroup_SnowSlide = 549755813888;
	public const UIInGameScene.EUIGroup UIGroup_ReplayObserver = 1099511627776;
	public const UIInGameScene.EUIGroup UIGroup_FlightRoam = 2199023255552;
	public const UIInGameScene.EUIGroup UIGroup_UGCPhotograph = 4398046511104;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditFreeEntityGetter = 8796093022208;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditLockEntityGetter = 17592186044416;
	public const UIInGameScene.EUIGroup UIGroup_GrapplingHookGunOnStrop = 35184372088832;
	public const UIInGameScene.EUIGroup UIGroup_InGamePlatform = 70368744177664;
	public const UIInGameScene.EUIGroup UIGroup_UGCPhotographFree = 140737488355328;
	public const UIInGameScene.EUIGroup UIGroup_Summoning = 281474976710656;
	public const UIInGameScene.EUIGroup UIGroup_NoOperation = 562949953421312;
	public const UIInGameScene.EUIGroup UIGroup_Helicopter = 1125899906842624;
	public const UIInGameScene.EUIGroup UIGroup_ExecuteSkill = 2251799813685248;
	public const UIInGameScene.EUIGroup UIGroup_OnCannon = 4503599627370496;
	public const UIInGameScene.EUIGroup UIGroup_TrainCharacterDialog = 9007199254740992;
	public const UIInGameScene.EUIGroup UIGroup_KillCamObserver = 18014398509481984;
	public const UIInGameScene.EUIGroup UIGroup_SuperEmote = 36028797018963968;
	public const UIInGameScene.EUIGroup UIGroup_SlideMove = 72057594037927936;
	public const UIInGameScene.EUIGroup UIGroup_SwitchStrop = 144115188075855872;
	public const UIInGameScene.EUIGroup UIGroup_Dead = 288230376151711744;
	public const UIInGameScene.EUIGroup UIGroup_UGCPhotographTemplate = 576460752303423488;
	public const UIInGameScene.EUIGroup UIGroup_Camera = 1152921504606846976;
	public const UIInGameScene.EUIGroup UIGroup_SceneEditFPV = 2305843009213693952;
	public const UIInGameScene.EUIGroup UIGroup_UGCTimeline = 4611686018427387904;
	public const UIInGameScene.EUIGroup UIGroup_UGCCustomMatchResult = 9223372036854775808;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUIGroupHigh // TypeDefIndex: 13605
{

	// Fields
	public ulong value__; // 0x0
	public const UIInGameScene.EUIGroupHigh UIGroup_CarniDance = 1;
	public const UIInGameScene.EUIGroupHigh UIGroup_CUBICMAP = 2;
	public const UIInGameScene.EUIGroupHigh UIGroup_FixedCharacterCameraMode = 4;
	public const UIInGameScene.EUIGroupHigh UIGroup_OnHorse = 8;
	public const UIInGameScene.EUIGroupHigh UIGroup_GBFootBall = 16;
	public const UIInGameScene.EUIGroupHigh UIGroup_GB_GPGulagResult = 32;
	public const UIInGameScene.EUIGroupHigh UIGroup_RoomObserverFree = 64;
	public const UIInGameScene.EUIGroupHigh UIGroup_JSDeadGhost = 128;
	public const UIInGameScene.EUIGroupHigh UIGroup_JSAliveGhost = 256;
	public const UIInGameScene.EUIGroupHigh UIGroup_AdminObserver = 512;
	public const UIInGameScene.EUIGroupHigh UIGroup_InGameWardrobe = 1024;
	public const UIInGameScene.EUIGroupHigh UIGroup_SplitBombCutsceneTips = 2048;
	public const UIInGameScene.EUIGroupHigh UIGroup_Absorb = 4096;
	public const UIInGameScene.EUIGroupHigh UIGroup_HorsePassengerFire = 8192;
	public const UIInGameScene.EUIGroupHigh UIGroup_AdminObserverFree = 16384;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ItemMarkOverlapEntry // TypeDefIndex: 13606
{

	// Fields
	public UIHudItemMarkShowController Controller; // 0x0
	public Vector2 ScreenPosition; // 0x8
	public float SqrDistance; // 0x10
	public int InstanceId; // 0x14
	public float Alpha; // 0x18
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class MergedMarkRecord // TypeDefIndex: 13607
{

	// Fields
	public HMGPJFPFGNN Representative; // 0x10
	public IFACBAGHDAE MarkType; // 0x28
	public uint MarkId; // 0x2C
	public string MarkName; // 0x30
	public uint LevelObjectId; // 0x38
	public Vector3 Position; // 0x3C
	public int Frame; // 0x48
	public bool Retained; // 0x4C

	// Methods

	// RVA: 0x64C9938 Offset: 0x64C9938 VA: 0x64C9938
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13608
{

	// Fields
	public static readonly UIInGameScene.<>c <>9; // 0x0
	public static Action <>9__65_0; // 0x8
	public static Predicate<string> <>9__656_0; // 0x10
	public static Predicate<string> <>9__656_1; // 0x18
	public static Predicate<string> <>9__707_0; // 0x20
	public static Action <>9__752_1; // 0x28
	public static Action <>9__752_2; // 0x30
	public static Action <>9__759_0; // 0x38
	public static Predicate<UIBaseController> <>9__794_0; // 0x40
	public static Action <>9__800_0; // 0x48
	public static Action <>9__807_0; // 0x50
	public static Action <>9__1108_0; // 0x58
	public static Action <>9__1113_1; // 0x60
	public static Action <>9__1113_2; // 0x68
	public static Comparison<InGameCDNGuideItem> <>9__1780_0; // 0x70

	// Methods

	// RVA: 0x64C9940 Offset: 0x64C9940 VA: 0x64C9940
	private static void .cctor() { }

	// RVA: 0x64C99A4 Offset: 0x64C99A4 VA: 0x64C99A4
	public void .ctor() { }

	// RVA: 0x64C99AC Offset: 0x64C99AC VA: 0x64C99AC
	internal void <ShowIIV1v1ReadyLeaveMask>b__65_0() { }

	// RVA: 0x64C9A40 Offset: 0x64C9A40 VA: 0x64C9A40
	internal bool <OnLocalPlayerDead>b__656_0(string x) { }

	// RVA: 0x64C9ABC Offset: 0x64C9ABC VA: 0x64C9ABC
	internal bool <OnLocalPlayerDead>b__656_1(string x) { }

	// RVA: 0x64C9B48 Offset: 0x64C9B48 VA: 0x64C9B48
	internal bool <CheckCanQuitGame>b__707_0(string x) { }

	// RVA: 0x64C9BC4 Offset: 0x64C9BC4 VA: 0x64C9BC4
	internal void <ShowNoobPopup>b__752_1() { }

	// RVA: 0x64C9C5C Offset: 0x64C9C5C VA: 0x64C9C5C
	internal void <ShowNoobPopup>b__752_2() { }

	// RVA: 0x64C9D18 Offset: 0x64C9D18 VA: 0x64C9D18
	internal void <ShowChickenShowTimeUI>b__759_0() { }

	// RVA: 0x64C9DC4 Offset: 0x64C9DC4 VA: 0x64C9DC4
	internal bool <OnHudNormalSettingChanged>b__794_0(UIBaseController c) { }

	// RVA: 0x64C9E68 Offset: 0x64C9E68 VA: 0x64C9E68
	internal void <ShowBackToLobbyDialog>b__800_0() { }

	// RVA: 0x64C9F44 Offset: 0x64C9F44 VA: 0x64C9F44
	internal void <ReplayQuitMatch>b__807_0() { }

	// RVA: 0x64CA050 Offset: 0x64CA050 VA: 0x64CA050
	internal void <OnGameOpeningStart>b__1108_0() { }

	// RVA: 0x64CA0E8 Offset: 0x64CA0E8 VA: 0x64CA0E8
	internal void <OnGameOpeningEnd>b__1113_1() { }

	// RVA: 0x64CA180 Offset: 0x64CA180 VA: 0x64CA180
	internal void <OnGameOpeningEnd>b__1113_2() { }

	// RVA: 0x64CA23C Offset: 0x64CA23C VA: 0x64CA23C
	internal int <CacheCdnGuideInfo>b__1780_0(InGameCDNGuideItem a, InGameCDNGuideItem b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1050_0 // TypeDefIndex: 13609
{

	// Fields
	public uint id; // 0x10
	public JOPHCEFEEIE point; // 0x18

	// Methods

	// RVA: 0x64CA264 Offset: 0x64CA264 VA: 0x64CA264
	public void .ctor() { }

	// RVA: 0x64CA26C Offset: 0x64CA26C VA: 0x64CA26C
	internal void <OnShowLockAirDropInteract>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1117_0 // TypeDefIndex: 13610
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public float scrollTime; // 0x18
	public float autoCloseDelayTime; // 0x1C

	// Methods

	// RVA: 0x64CA3B4 Offset: 0x64CA3B4 VA: 0x64CA3B4
	public void .ctor() { }

	// RVA: 0x64CA3BC Offset: 0x64CA3BC VA: 0x64CA3BC
	internal void <OnGameGlobalMissionTutorialStart>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1325_0 // TypeDefIndex: 13611
{

	// Fields
	public GameObject mask; // 0x10

	// Methods

	// RVA: 0x64CA3E0 Offset: 0x64CA3E0 VA: 0x64CA3E0
	public void .ctor() { }

	// RVA: 0x64CA3E8 Offset: 0x64CA3E8 VA: 0x64CA3E8
	internal void <OnHudCSSpecialRoundShowMask>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1326_0 // TypeDefIndex: 13612
{

	// Fields
	public GameObject mask; // 0x10

	// Methods

	// RVA: 0x64CA4A4 Offset: 0x64CA4A4 VA: 0x64CA4A4
	public void .ctor() { }

	// RVA: 0x64CA4AC Offset: 0x64CA4AC VA: 0x64CA4AC
	internal void <OnHudCSTrainRoundShowMask>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1424_0 // TypeDefIndex: 13613
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public HMGPJFPFGNN playerID; // 0x18
	public UIHudLeaderBoardTitleController leaderboardTitle; // 0x30

	// Methods

	// RVA: 0x64CA568 Offset: 0x64CA568 VA: 0x64CA568
	public void .ctor() { }

	// RVA: 0x64CA570 Offset: 0x64CA570 VA: 0x64CA570
	internal void <Show3PLeaderboardTitle>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1426_0 // TypeDefIndex: 13614
{

	// Fields
	public bool isLeaderBoardTitle; // 0x10
	public BaseProfileInfo showPlayerProfile; // 0x18
	public UIHudLeaderBoardTitleController leaderboardTitle; // 0x20
	public Player localPlayer; // 0x28
	public UIInGameScene <>4__this; // 0x30

	// Methods

	// RVA: 0x64CA5FC Offset: 0x64CA5FC VA: 0x64CA5FC
	public void .ctor() { }

	// RVA: 0x64CA604 Offset: 0x64CA604 VA: 0x64CA604
	internal void <ShowLocalPlayerLeaderboardTitle>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1453_0 // TypeDefIndex: 13615
{

	// Fields
	public GroupInviteNtf inviteNtfData; // 0x10

	// Methods

	// RVA: 0x64CA7E4 Offset: 0x64CA7E4 VA: 0x64CA7E4
	public void .ctor() { }

	// RVA: 0x64CA7EC Offset: 0x64CA7EC VA: 0x64CA7EC
	internal void <ShowInGameGroupInviteBox>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1454_0 // TypeDefIndex: 13616
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public GroupInviteNtf inviteNtfData; // 0x18

	// Methods

	// RVA: 0x64CA9A0 Offset: 0x64CA9A0 VA: 0x64CA9A0
	public void .ctor() { }

	// RVA: 0x64CA9A8 Offset: 0x64CA9A8 VA: 0x64CA9A8
	internal void <OnInGameAcceptGroupInvite>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1480_0 // TypeDefIndex: 13617
{

	// Fields
	public UIUGCDebuggerOpen.DownloadInfoForLocalTest downloadInfoForLocalTest; // 0x10

	// Methods

	// RVA: 0x64CA9CC Offset: 0x64CA9CC VA: 0x64CA9CC
	public void .ctor() { }

	// RVA: 0x64CA9D4 Offset: 0x64CA9D4 VA: 0x64CA9D4
	internal void <OnCraftLandShowDownloadPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1529_0 // TypeDefIndex: 13618
{

	// Fields
	public HGLGCJPLLHH match; // 0x10
	public Player player; // 0x18
	public UIInGameScene.PendingAdminAbuseHud owner; // 0x20
	public UIInGameScene <>4__this; // 0x28
	public HMGPJFPFGNN targetPlayerID; // 0x30
	public Func<bool> valid; // 0x48
	public UIHudBuffPanelFollowPlayerController cached; // 0x50

	// Methods

	// RVA: 0x64CAA04 Offset: 0x64CAA04 VA: 0x64CAA04
	public void .ctor() { }

	// RVA: 0x64CAA0C Offset: 0x64CAA0C VA: 0x64CAA0C
	internal bool <RequestAdminAbuseUIFXFollowPlayerAsync>b__0() { }

	// RVA: 0x64CAC04 Offset: 0x64CAC04 VA: 0x64CAC04
	internal void <RequestAdminAbuseUIFXFollowPlayerAsync>b__1(UIBaseController controller) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1555_0 // TypeDefIndex: 13619
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public uint ticket; // 0x18
	public ResourceID resID; // 0x1C

	// Methods

	// RVA: 0x64CAF74 Offset: 0x64CAF74 VA: 0x64CAF74
	public void .ctor() { }

	// RVA: 0x64CAF7C Offset: 0x64CAF7C VA: 0x64CAF7C
	internal void <OnBattleBoardLoaded>b__0(GameObject go) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1681_0 // TypeDefIndex: 13620
{

	// Fields
	public ResourceID maskUIResID; // 0x10
	public GameObject sapMask; // 0x18
	public bool needHideAll; // 0x20

	// Methods

	// RVA: 0x64CAFA4 Offset: 0x64CAFA4 VA: 0x64CAFA4
	public void .ctor() { }

	// RVA: 0x64CAFAC Offset: 0x64CAFAC VA: 0x64CAFAC
	internal void <ShowTeleportFullScreenMask>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1723_0 // TypeDefIndex: 13621
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public HMGPJFPFGNN srcPlayerId; // 0x18
	public uint expected; // 0x30

	// Methods

	// RVA: 0x64CB074 Offset: 0x64CB074 VA: 0x64CB074
	public void .ctor() { }

	// RVA: 0x64CB07C Offset: 0x64CB07C VA: 0x64CB07C
	internal void <ScheduleHudUAVRevealAutoClear>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass716_0 // TypeDefIndex: 13622
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public uint generation; // 0x18
	public AFDNBPBJHOH manager; // 0x20
	public bool hudUnavailable; // 0x28
	public Transform parent; // 0x30
	public Type type; // 0x38
	public bool createChat; // 0x40

	// Methods

	// RVA: 0x64CB178 Offset: 0x64CB178 VA: 0x64CB178
	public void .ctor() { }

	// RVA: 0x64CB180 Offset: 0x64CB180 VA: 0x64CB180
	internal bool <StartAdminAbuseUICreation>g__IsCurrentSession|0() { }

	// RVA: 0x64CB240 Offset: 0x64CB240 VA: 0x64CB240
	internal bool <StartAdminAbuseUICreation>g__CanMount|1() { }

	// RVA: 0x64CB368 Offset: 0x64CB368 VA: 0x64CB368
	internal void <StartAdminAbuseUICreation>g__Complete|2(UIBaseController controller) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass763_0 // TypeDefIndex: 13623
{

	// Fields
	public UISecondConfirmContoller confirmWnd; // 0x10

	// Methods

	// RVA: 0x64CB3F4 Offset: 0x64CB3F4 VA: 0x64CB3F4
	public void .ctor() { }

	// RVA: 0x64CB3FC Offset: 0x64CB3FC VA: 0x64CB3FC
	internal void <ShowSpectateEndQuitWnd>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass778_0 // TypeDefIndex: 13624
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public bool needRequestMatchResult; // 0x18

	// Methods

	// RVA: 0x64CB418 Offset: 0x64CB418 VA: 0x64CB418
	public void .ctor() { }

	// RVA: 0x64CB420 Offset: 0x64CB420 VA: 0x64CB420
	internal void <OnShowMatchResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass781_0 // TypeDefIndex: 13625
{

	// Fields
	public UIModelCSLadderMatch csModel; // 0x10

	// Methods

	// RVA: 0x64CB4C0 Offset: 0x64CB4C0 VA: 0x64CB4C0
	public void .ctor() { }

	// RVA: 0x64CB4C8 Offset: 0x64CB4C8 VA: 0x64CB4C8
	internal void <OpenMatchResultUI>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass781_1 // TypeDefIndex: 13626
{

	// Fields
	public UIModelLadderMatch brModel; // 0x10

	// Methods

	// RVA: 0x64CB4E4 Offset: 0x64CB4E4 VA: 0x64CB4E4
	public void .ctor() { }

	// RVA: 0x64CB4EC Offset: 0x64CB4EC VA: 0x64CB4EC
	internal void <OpenMatchResultUI>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass781_2 // TypeDefIndex: 13627
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch modelCsPeakTournament; // 0x10

	// Methods

	// RVA: 0x64CB508 Offset: 0x64CB508 VA: 0x64CB508
	public void .ctor() { }

	// RVA: 0x64CB510 Offset: 0x64CB510 VA: 0x64CB510
	internal void <OpenMatchResultUI>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass802_0 // TypeDefIndex: 13628
{

	// Fields
	public MatchGame game; // 0x10

	// Methods

	// RVA: 0x64CB52C Offset: 0x64CB52C VA: 0x64CB52C
	public void .ctor() { }

	// RVA: 0x64CB534 Offset: 0x64CB534 VA: 0x64CB534
	internal void <RequestQuitMatch>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass802_1 // TypeDefIndex: 13629
{

	// Fields
	public EIMAALJNGEE currentGame; // 0x10

	// Methods

	// RVA: 0x64CB554 Offset: 0x64CB554 VA: 0x64CB554
	public void .ctor() { }

	// RVA: 0x64CB55C Offset: 0x64CB55C VA: 0x64CB55C
	internal void <RequestQuitMatch>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass805_0 // TypeDefIndex: 13630
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public MatchGame game; // 0x18

	// Methods

	// RVA: 0x64CB588 Offset: 0x64CB588 VA: 0x64CB588
	public void .ctor() { }

	// RVA: 0x64CB590 Offset: 0x64CB590 VA: 0x64CB590
	internal void <FriendObserverRequestQuitMatch>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass806_0 // TypeDefIndex: 13631
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public MatchGame game; // 0x18

	// Methods

	// RVA: 0x64CB5B4 Offset: 0x64CB5B4 VA: 0x64CB5B4
	public void .ctor() { }

	// RVA: 0x64CB5BC Offset: 0x64CB5BC VA: 0x64CB5BC
	internal void <RoomSpectatorRequestQuitMatch>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass809_0 // TypeDefIndex: 13632
{

	// Fields
	public MatchGame game; // 0x10
	public EQuitGameReason reason; // 0x18
	public bool isCurrentGameDelayExitActivated; // 0x1C

	// Methods

	// RVA: 0x64CB5E0 Offset: 0x64CB5E0 VA: 0x64CB5E0
	public void .ctor() { }

	// RVA: 0x64CB5E8 Offset: 0x64CB5E8 VA: 0x64CB5E8
	internal void <NormalPlayerRequestQuitMatch>b__0() { }

	// RVA: 0x64CB8DC Offset: 0x64CB8DC VA: 0x64CB8DC
	internal void <NormalPlayerRequestQuitMatch>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass844_0 // TypeDefIndex: 13633
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public JDBIDJCMODP target; // 0x18
	public ResourceID effectResID; // 0x20

	// Methods

	// RVA: 0x64CBA04 Offset: 0x64CBA04 VA: 0x64CBA04
	public void .ctor() { }

	// RVA: 0x64CBA0C Offset: 0x64CBA0C VA: 0x64CBA0C
	internal void <AttachCrosshairsAndFireBtnEffectToTarget>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass888_0 // TypeDefIndex: 13634
{

	// Fields
	public UIHudAdminAbuseGamePlayKillEventBottomtipsController bottomTipsCtrl; // 0x10
	public UiHudAdminabuseEventEndContext data; // 0x18
	public Action showEndTips; // 0x20

	// Methods

	// RVA: 0x64CBA78 Offset: 0x64CBA78 VA: 0x64CBA78
	public void .ctor() { }

	// RVA: 0x64CBA80 Offset: 0x64CBA80 VA: 0x64CBA80
	internal void <OnHudAdminAbuseKillEventEnd>b__0() { }

	// RVA: 0x64CBB3C Offset: 0x64CBB3C VA: 0x64CBB3C
	internal void <OnHudAdminAbuseKillEventEnd>b__1(Vector3 startPos) { }

	// RVA: 0x64CBB60 Offset: 0x64CBB60 VA: 0x64CBB60
	internal void <OnHudAdminAbuseKillEventEnd>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass890_0 // TypeDefIndex: 13635
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public ResourceID effectRes; // 0x18
	public string texRes; // 0x20
	public int customID; // 0x28
	public float duration; // 0x2C
	public bool upShow; // 0x30
	public bool useNewEffect; // 0x31
	public float uvx; // 0x34
	public float uvy; // 0x38

	// Methods

	// RVA: 0x64CBC34 Offset: 0x64CBC34 VA: 0x64CBC34
	public void .ctor() { }

	// RVA: 0x64CBC3C Offset: 0x64CBC3C VA: 0x64CBC3C
	internal void <CreateMissionEffectOnPlay>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass963_0 // TypeDefIndex: 13636
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public HMGPJFPFGNN id; // 0x18

	// Methods

	// RVA: 0x64CBC78 Offset: 0x64CBC78 VA: 0x64CBC78
	public void .ctor() { }

	// RVA: 0x64CBC80 Offset: 0x64CBC80 VA: 0x64CBC80
	internal void <RemoveNameHud>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass996_0 // TypeDefIndex: 13637
{

	// Fields
	public UIInGameScene <>4__this; // 0x10
	public UiHudShowCsshopContext data; // 0x18

	// Methods

	// RVA: 0x64CBCC4 Offset: 0x64CBCC4 VA: 0x64CBCC4
	public void .ctor() { }

	// RVA: 0x64CBCCC Offset: 0x64CBCCC VA: 0x64CBCCC
	internal void <ShowCSShop>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ForceSkipFCO>d__639 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13638
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64CBE20 Offset: 0x64CBE20 VA: 0x64CBE20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x64CBE4C Offset: 0x64CBE4C VA: 0x64CBE4C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x64CBE50 Offset: 0x64CBE50 VA: 0x64CBE50 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x64CBF34 Offset: 0x64CBF34 VA: 0x64CBF34 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x64CBF3C Offset: 0x64CBF3C VA: 0x64CBF3C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x64CBF7C Offset: 0x64CBF7C VA: 0x64CBF7C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__658 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13639
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameScene <>4__this; // 0x20
	private bool <isHighlight>5__2; // 0x28
	private UIBaseController <obCountCtrl>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64CBF84 Offset: 0x64CBF84 VA: 0x64CBF84
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x64CBFB0 Offset: 0x64CBFB0 VA: 0x64CBFB0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x64CBFB4 Offset: 0x64CBFB4 VA: 0x64CBFB4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x64D35E0 Offset: 0x64D35E0 VA: 0x64D35E0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x64D35E8 Offset: 0x64D35E8 VA: 0x64D35E8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x64D3628 Offset: 0x64D3628 VA: 0x64D3628 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__565 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13640
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameScene <>4__this; // 0x20
	private bool <openCsShopEntry>5__2; // 0x28
	private UIModelCustomRoom <modelRoom>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64D3630 Offset: 0x64D3630 VA: 0x64D3630
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x64D365C Offset: 0x64D365C VA: 0x64D365C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x64D3660 Offset: 0x64D3660 VA: 0x64D3660 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x64D6BEC Offset: 0x64D6BEC VA: 0x64D6BEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x64D6BF4 Offset: 0x64D6BF4 VA: 0x64D6BF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x64D6C34 Offset: 0x64D6C34 VA: 0x64D6C34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenIIVHud>d__60 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13641
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64D6C3C Offset: 0x64D6C3C VA: 0x64D6C3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x64D6C68 Offset: 0x64D6C68 VA: 0x64D6C68 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x64D6C6C Offset: 0x64D6C6C VA: 0x64D6C6C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x64D7174 Offset: 0x64D7174 VA: 0x64D7174 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x64D717C Offset: 0x64D717C VA: 0x64D717C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x64D71BC Offset: 0x64D71BC VA: 0x64D71BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PreInstantHudFCO>d__1194 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13642
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64D71C4 Offset: 0x64D71C4 VA: 0x64D71C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x64D71F0 Offset: 0x64D71F0 VA: 0x64D71F0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x64D71F4 Offset: 0x64D71F4 VA: 0x64D71F4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x64D74D8 Offset: 0x64D74D8 VA: 0x64D74D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x64D74E0 Offset: 0x64D74E0 VA: 0x64D74E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x64D7520 Offset: 0x64D7520 VA: 0x64D7520 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReleaseMemoryAndOpenMatchResult>d__783 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13643
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool keepScene; // 0x20
	public bool createAvatar; // 0x21
	public UIInGameScene <>4__this; // 0x28
	public Type type; // 0x30
	private HGLGCJPLLHH <match>5__2; // 0x38
	private bool <releaseLocalPlayer>5__3; // 0x40
	private AsyncOperation <cleanupState>5__4; // 0x48
	private float <waitEndTime>5__5; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64D7528 Offset: 0x64D7528 VA: 0x64D7528
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x64D7554 Offset: 0x64D7554 VA: 0x64D7554 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x64D7558 Offset: 0x64D7558 VA: 0x64D7558 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x64D7EFC Offset: 0x64D7EFC VA: 0x64D7EFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x64D7F04 Offset: 0x64D7F04 VA: 0x64D7F04 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x64D7F44 Offset: 0x64D7F44 VA: 0x64D7F44 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowCSItemGenerator>d__1038 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13644
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<LevelObjectItemGenerator> data; // 0x20
	public UIInGameScene <>4__this; // 0x28
	private List.Enumerator<LevelObjectItemGenerator> <>7__wrap1; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64D7F4C Offset: 0x64D7F4C VA: 0x64D7F4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x64D7F78 Offset: 0x64D7F78 VA: 0x64D7F78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x64D7FF0 Offset: 0x64D7FF0 VA: 0x64D7FF0 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x64D8430 Offset: 0x64D8430 VA: 0x64D8430
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x64D84C0 Offset: 0x64D84C0 VA: 0x64D84C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x64D84C8 Offset: 0x64D84C8 VA: 0x64D84C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x64D8508 Offset: 0x64D8508 VA: 0x64D8508 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
