// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelTenth_Special_Sys : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 15246
{

	// Fields
	public const uint PropID_GetSysDesc = 1;
	public const uint PropID_PregrantRewardFinished = 2;
	public const uint PropID_GetActivityRewardLimitInfo = 4;
	public const uint PropID_TenthSpecialSysInfo = 8;
	public const float LobbyBubbleDuration = 3;
	public const float LobbyIconFlyTime = 0.35;
	public const float MissionProgressFlyTime = 0.5;
	public const float MissionProgressFlashDuration = 1.5;
	public const int LobbyIconIntroBubbleStateIconShown = 1;
	public const int LobbyIconIntroBubbleStateBubbleShown = 2;
	public const uint LobbyIconTitleAdSubType = 1;
	public const uint MainWndTitleAdSubType = 2;
	public const string LobbyEntranceBannerShownPrefKey = "TenthSpecialSysLobbyEntranceBannerShown";
	public const string LobbyEntranceWarmUpRedPointReadPrefKey = "TenthSpecialSysLobbyEntranceWarmUpRedPointRead";
	public const string LobbyIconIntroBubbleStatePrefKey = "TenthSpecialSysLobbyIconIntroBubbleState";
	public const string WarmUpTitleVfxDailyPrefKey = "TenthSpecialSysWarmUpTitleVfxDaily";
	public const string CdnDefaultLanguage = "default";
	public const string LobbyIconInAnimationName = "UITenth_Special_Sys_LobbyIconWnd_In";
	public const string LobbyIconOutAnimationName = "UITenth_Special_Sys_LobbyIconWnd_Out";
	public const string UpgradeFragmentNeedLocKey = "T_56_ZY_Tenth_Special_Sys_TOKEN_PROGRESS";
	public const string UpgradeFragmentEnoughLocKey = "T_56_ZY_TENTH_SPECIAL_SYS_TOKEN_ENOUGH";
	public const string UpgradeFragmentMaxLocKey = "T_56_ZT_EVO_ITEM_MAX";
	public const string ShowModelPreviewLevelLocKey = "T_56_ZT_EVO_TAB_LV";
	public const string ShowModelPreviewLevelSuffixLocKey = "T_56_ZT_EVO_TAB_LV2";
	public const string ShowModelPreviewNextLevelLocKey = "T_56_ZY_Tenth_Special_Sys_NEXT_PRIVILEGE";
	public static readonly string[] ShowModelLevelPrivilegeLocKeys; // 0x0
	public const string UnclaimRuleTipsLocKey = "T_56_ZY_Tenth_Special_Sys_GUN_STATES";
	public const string TokensRuleTipsLocKey = "T_56_ZY_Tenth_Special_Sys_TOKEN_STATES";
	public const string MissionHelpTipsLocKey = "T_56_ZY_Tenth_Special_Sys_PERSISTENT_MISSION_HINT";
	public const string ActivityPhaseUnavailableTipsLocKey = "BR_FFWS_ACTIVITY_ALREADY_RECEIVED";
	public const string ClaimInProgressTipsLocKey = "T_23_Q_EVENTBANNER_WAITING_TIPS";
	public const string ClaimFailedTipsLocKey = "T_56_ZY_Tenth_Special_Sys_CLAIM_FAILED";
	public const string MissionTaskNotYetTipsLocKey = "T_23_HYL_LCDP_TASKNOTYET";
	public const string ShowModelCannotClickTipsLocKey = "T_31_M_WS_CANNOTCLICK";
	public const string ShowModelCollectionTrialHintLocKey = "T_48_HQ_COLLECTIONTRIAL_HINT";
	public const string ShowModelNoticeTitleLocKey = "T_48_HQ_NOTICE";
	public const string ConfirmButtonLocKey = "TXT_MESSAGEBOX_CONFIRM";
	public const string WarmUpAvailableDateLocKey = "T_56_ZY_Tenth_Special_Sys_PREHEAT_AVAILABLE_DATE";
	public const string WarmUpDatePrefixLocKey = "T_56_ZY_Tenth_Special_Sys_PREHEAT_AVAILABLE_DATE2";
	public const string MissionCompletedTimesLocKey = "T_52_TSY_MEDAL_STREAK_COUNT";
	public const string MissionTitleLocKey = "T_56_ZY_Tenth_Special_Sys_MISSION_TITLE";
	public const string MissionTokenCapLocKey = "T_56_ZY_Tenth_Special_Sys_TOKEN_CAP";
	public const string MissionProgressValueLocKey = "T_55_ZP_JS_SYS_MAIN_TOKEN_NUM";
	public const string PrivilegePreviewSoundEquipLocKey = "T_39_HQ_EVOGUN2_SOUNDEQUIP";
	public const string PrivilegePreviewSoundEquip2LocKey = "T_39_HQ_EVOGUN2_SOUNDEQUIP2";
	public const string MissionDescLocKey = "T_56_ZY_TENTH_SPECIAL_SYS_EVOGUN_TASK_STATES";
	private TenthSpecialSysDesc m_TenthSpecialSysDesc; // 0x20
	private bool m_CanShowEntrance; // 0x28
	private UIModelTenth_Special_Sys.ETenthSpecialSysInfoState m_TenthSpecialSysInfoState; // 0x2C
	private bool m_HasClaimedTenthSpecialSysEvoGun; // 0x30
	private bool m_HasSyncedDailyTaskInfo; // 0x31
	private Dictionary<uint, AccountActivityRewardLimitInfo> m_ActivityRewardLimitInfoDict; // 0x38
	private bool m_ActivityRewardLimitInfoRequestInFlight; // 0x40
	private bool m_ActivityRewardLimitInfoRequested; // 0x41
	private bool m_PregrantClaimRequestInFlight; // 0x42
	private bool m_TenthSpecialSysInfoRequestInFlight; // 0x43
	private bool m_TenthSpecialSysInfoRequested; // 0x44
	private ulong m_ActivityRewardLimitInfoRequestVersion; // 0x48
	private ulong m_PregrantClaimRequestVersion; // 0x50
	private ulong m_TenthSpecialSysInfoRequestVersion; // 0x58

	// Properties
	public bool CanShowEntrance { get; set; }
	public bool HasClaimedTenthSpecialSysEvoGun { get; }
	public bool HasReceivedTenthSpecialSysInfo { get; }

	// Methods

	// RVA: 0x18EB360 Offset: 0x18EB360 VA: 0x18EB360 Slot: 4
	public override void Init() { }

	// RVA: 0x18EB464 Offset: 0x18EB464 VA: 0x18EB464 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x18EB630 Offset: 0x18EB630 VA: 0x18EB630 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x18EB6E8 Offset: 0x18EB6E8 VA: 0x18EB6E8
	public static string GetStringByLevelIndex(int levelIndex) { }

	// RVA: 0x18EB840 Offset: 0x18EB840 VA: 0x18EB840 Slot: 13
	public override void ClearCache() { }

	// RVA: 0x18EB964 Offset: 0x18EB964 VA: 0x18EB964 Slot: 10
	public override void SceneChange(object[] data) { }

	// RVA: 0x18EB9CC Offset: 0x18EB9CC VA: 0x18EB9CC Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x18EBA34 Offset: 0x18EBA34 VA: 0x18EBA34 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x18EBAB8 Offset: 0x18EBAB8 VA: 0x18EBAB8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x18EBB10 Offset: 0x18EBB10 VA: 0x18EBB10
	public string GetWeaponDisplayName(uint skinId) { }

	// RVA: 0x18EBD74 Offset: 0x18EBD74 VA: 0x18EBD74
	private UIModelActivity GetFetchedActivityModel() { }

	// RVA: 0x18EBE60 Offset: 0x18EBE60 VA: 0x18EBE60
	private uint GetAwardItemCount(List<AwardDesc> awards, uint itemId) { }

	// RVA: 0x18EBF94 Offset: 0x18EBF94 VA: 0x18EBF94
	public string GetAdUrlByTypeAndSubType(AdType type, uint subType) { }

	// RVA: 0x18EC294 Offset: 0x18EC294 VA: 0x18EC294
	public void LogClick(string clickName) { }

	// RVA: 0x18EC3FC Offset: 0x18EC3FC VA: 0x18EC3FC
	public float PlayAnimation(Animation animation, string clipName) { }

	// RVA: 0x18EC5C4 Offset: 0x18EC5C4 VA: 0x18EC5C4
	public void StartEvoGunCollectionTrial(uint itemId, uint gopos, string subgopos) { }

	// RVA: 0x18EC8CC Offset: 0x18EC8CC VA: 0x18EC8CC
	public int GetCurrentDisplayWeaponSkinLevel(uint skinId) { }

	// RVA: 0x18EC9B4 Offset: 0x18EC9B4 VA: 0x18EC9B4
	public List<ClientActivityDesc> GetMissionWndActivityDescs() { }

	// RVA: 0x18ECE68 Offset: 0x18ECE68 VA: 0x18ECE68
	public ClientActivityDesc GetDailyTaskActivityDesc() { }

	// RVA: 0x18ED248 Offset: 0x18ED248 VA: 0x18ED248
	public bool HasClaimedDailyTaskReward() { }

	// RVA: 0x18ED36C Offset: 0x18ED36C VA: 0x18ED36C
	public bool HasClaimedEvoGun(uint eventId, List<TenthSpecialSysInfo> infoList) { }

	// RVA: 0x18ED4AC Offset: 0x18ED4AC VA: 0x18ED4AC
	public ETenthSpecialSysPhase GetCurrentActivityPhase() { }

	// RVA: 0x18ED6CC Offset: 0x18ED6CC VA: 0x18ED6CC
	public bool IsTenthSpecialEventsActivity(ClientActivityDesc desc) { }

	// RVA: 0x18ED74C Offset: 0x18ED74C VA: 0x18ED74C
	public bool IsTenthSpecialRepeatTaskClaimable(ClientActivityDesc desc) { }

	// RVA: 0x18EDB78 Offset: 0x18EDB78 VA: 0x18EDB78
	public bool CanShowActivityDescInEvents(ClientActivityDesc desc) { }

	// RVA: 0x18EDD08 Offset: 0x18EDD08 VA: 0x18EDD08
	private bool CanShowTenthSpecialActivityDescInEvents(ClientActivityDesc desc, ETenthSpecialSysPhase phase, UIModelActivity modelActivity) { }

	// RVA: 0x18EDDB0 Offset: 0x18EDDB0 VA: 0x18EDDB0
	public List<ActivityGroupDesc> FilterShowableActivityGroupsForEvents(List<ActivityGroupDesc> groups) { }

	// RVA: 0x18EE0EC Offset: 0x18EE0EC VA: 0x18EE0EC
	public WeaponSkinUpdateItemDesc GetWeaponSkinUpgradeItemByType(uint skinId, EInventory.MaterialItemType itemType) { }

	// RVA: 0x18EE254 Offset: 0x18EE254 VA: 0x18EE254
	public uint GetActivityTaskLimitedFragmentCount(uint fragmentItemId) { }

	// RVA: 0x18EE348 Offset: 0x18EE348 VA: 0x18EE348
	private uint GetActivityTaskLimitedFragmentCountInActivePhase(uint fragmentItemId, UIModelActivity modelActivity) { }

	// RVA: 0x18EE6C4 Offset: 0x18EE6C4 VA: 0x18EE6C4
	public ulong GetActivityClaimedTaskFragmentCount(ClientActivityDesc desc, uint fragmentItemId) { }

	// RVA: 0x18EEA9C Offset: 0x18EEA9C VA: 0x18EEA9C
	public bool IsWaitingActivityRewardLimitInfo(ClientActivityDesc desc) { }

	// RVA: 0x18EEB20 Offset: 0x18EEB20 VA: 0x18EEB20
	public ActivityMultiCdtValueInfo GetFinishedMultiCdtValueInfo(ClientActivityDesc desc, ActivityClientInfo info) { }

	// RVA: 0x18ED960 Offset: 0x18ED960 VA: 0x18ED960
	public bool CanClaimActivityReward(ClientActivityDesc desc) { }

	// RVA: 0x18EF174 Offset: 0x18EF174 VA: 0x18EF174
	public bool IsActivityRewardLimitExceeded(ClientActivityDesc desc) { }

	// RVA: 0x18EEEB8 Offset: 0x18EEEB8 VA: 0x18EEEB8
	private uint GetEvoGunFragmentItemId() { }

	// RVA: 0x18EF040 Offset: 0x18EF040 VA: 0x18EF040
	private uint GetActivityTaskFragmentAwardAmount(ClientActivityDesc desc, int stageIndex, uint fragmentItemId) { }

	// RVA: 0x18EE7C8 Offset: 0x18EE7C8 VA: 0x18EE7C8
	private ulong GetActivityTaskFragmentAwardCount(ClientActivityDesc desc, uint fragmentItemId, ActivityClientInfo info) { }

	// RVA: 0x18EF468 Offset: 0x18EF468 VA: 0x18EF468
	public bool CheckActivityActive() { }

	// RVA: 0x18EF570 Offset: 0x18EF570 VA: 0x18EF570
	public bool CanOpenActivity() { }

	// RVA: 0x18EF6B4 Offset: 0x18EF6B4 VA: 0x18EF6B4
	public bool HasTenthSpecialEntrance() { }

	// RVA: 0x18EF7F8 Offset: 0x18EF7F8 VA: 0x18EF7F8
	public bool ShouldShowLobbyEntranceRedPoint() { }

	// RVA: 0x18EF930 Offset: 0x18EF930 VA: 0x18EF930
	public bool ShouldShowLobbyEntranceGiftIcon() { }

	// RVA: 0x18EFD44 Offset: 0x18EFD44 VA: 0x18EFD44
	public void MarkWarmUpLobbyEntranceRedPointRead() { }

	// RVA: 0x18EF878 Offset: 0x18EF878 VA: 0x18EF878
	private bool HasReadWarmUpLobbyEntranceRedPoint() { }

	// RVA: 0x18EFE24 Offset: 0x18EFE24 VA: 0x18EFE24
	private string GetWarmUpLobbyEntranceRedPointReadPrefKey() { }

	// RVA: 0x18EB568 Offset: 0x18EB568 VA: 0x18EB568
	private void RefreshCleanUpTaskTips() { }

	// RVA: 0x18F00DC Offset: 0x18F00DC VA: 0x18F00DC
	private bool HasClaimableCleanUpTaskReward(UIModelActivity modelActivity) { }

	// RVA: 0x18F098C Offset: 0x18F098C VA: 0x18F098C
	public void RefreshDailyTaskRedPointState() { }

	// RVA: 0x18F0A08 Offset: 0x18F0A08 VA: 0x18F0A08
	private void RefreshDailyTaskRedPointStateInCleanUp() { }

	// RVA: 0x18EFB0C Offset: 0x18EFB0C VA: 0x18EFB0C
	private bool HasClaimableTaskReward() { }

	// RVA: 0x18F08D0 Offset: 0x18F08D0 VA: 0x18F08D0
	private bool HasFinishedTaskState(ActivityClientInfo info) { }

	// RVA: 0x18F0FE4 Offset: 0x18F0FE4 VA: 0x18F0FE4
	public ulong GetCurrentActivityPhaseEndTimestamp() { }

	// RVA: 0x18EEF7C Offset: 0x18EEF7C VA: 0x18EEF7C
	public AccountActivityRewardLimitInfo GetActivityRewardLimitInfo(uint limitId) { }

	// RVA: 0x18ED674 Offset: 0x18ED674 VA: 0x18ED674
	public TenthSpecialSysDesc GetTenthSpecialSysDesc() { }

	// RVA: 0x18F10D8 Offset: 0x18F10D8 VA: 0x18F10D8
	public bool get_CanShowEntrance() { }

	// RVA: 0x18F1130 Offset: 0x18F1130 VA: 0x18F1130
	public void set_CanShowEntrance(bool value) { }

	// RVA: 0x18EFA54 Offset: 0x18EFA54 VA: 0x18EFA54
	public bool get_HasClaimedTenthSpecialSysEvoGun() { }

	// RVA: 0x18F1190 Offset: 0x18F1190 VA: 0x18F1190
	private bool IsDailyTaskCompleted() { }

	// RVA: 0x18EF9F4 Offset: 0x18EF9F4 VA: 0x18EF9F4
	public bool get_HasReceivedTenthSpecialSysInfo() { }

	// RVA: 0x18F12BC Offset: 0x18F12BC VA: 0x18F12BC
	private void SetTenthSpecialSysClaimStatus(UIModelTenth_Special_Sys.ETenthSpecialSysInfoState infoState, bool hasClaimedEvoGun) { }

	// RVA: 0x18F1384 Offset: 0x18F1384 VA: 0x18F1384
	private void OnSetTenthSpecialSysDesc(TenthSpecialSysDesc tenth_special_sys_desc) { }

	// RVA: 0x18F1884 Offset: 0x18F1884 VA: 0x18F1884
	public void OnSetTenthSpecialSysDescList(List<TenthSpecialSysDesc> descList) { }

	// RVA: 0x18F19CC Offset: 0x18F19CC VA: 0x18F19CC
	private bool IsActiveInCurrentWindow(TenthSpecialSysDesc desc) { }

	// RVA: 0x18EB8A4 Offset: 0x18EB8A4 VA: 0x18EB8A4
	private void ClearDataCache() { }

	// RVA: 0x18F14EC Offset: 0x18F14EC VA: 0x18F14EC
	private void InvalidateActivityRequestState() { }

	// RVA: 0x18F1594 Offset: 0x18F1594 VA: 0x18F1594
	public void RequestTenthSpecialSysInfo() { }

	// RVA: 0x18F0638 Offset: 0x18F0638 VA: 0x18F0638
	public void RequestActivityRewardLimitInfo() { }

	// RVA: 0x18F1B78 Offset: 0x18F1B78 VA: 0x18F1B78
	private bool IsActivityRequestPhase() { }

	// RVA: 0x18F1BE0 Offset: 0x18F1BE0 VA: 0x18F1BE0
	public void NotifyActivityRewardLimitUpdate(ActivityRewardLimitNtf ntf) { }

	// RVA: 0x18F1E44 Offset: 0x18F1E44 VA: 0x18F1E44
	public void RequestClaimPregrantRewards(Action onComplete, Action onClose, Action onBeforeFeatureDisplay) { }

	// RVA: 0x18F237C Offset: 0x18F237C VA: 0x18F237C
	private void HandlePregrantClaimResponse(Action onComplete, Action onBeforeFeatureDisplay) { }

	// RVA: 0x18F2A48 Offset: 0x18F2A48 VA: 0x18F2A48
	private void CompletePregrantClaimRequest(Action onComplete) { }

	// RVA: 0x18F2240 Offset: 0x18F2240 VA: 0x18F2240
	private void FailPregrantClaimRequest(Action onClose) { }

	// RVA: 0x18F2AC0 Offset: 0x18F2AC0 VA: 0x18F2AC0
	public List<TenthSpecialSysDesc.ItemInfo> GetPregrantItemList() { }

	// RVA: 0x18EF404 Offset: 0x18EF404 VA: 0x18EF404
	public uint GetCurrentDisplayWeaponSkinId() { }

	// RVA: 0x18F2C5C Offset: 0x18F2C5C VA: 0x18F2C5C
	public bool IsNeedWarmUpTitleVfxToday() { }

	// RVA: 0x18F2E50 Offset: 0x18F2E50 VA: 0x18F2E50
	public void SaveWarmUpTitleVfxToday() { }

	// RVA: 0x18F2D20 Offset: 0x18F2D20 VA: 0x18F2D20
	private string GetWarmUpTitleVfxDailyPrefKey() { }

	// RVA: 0x18F2F04 Offset: 0x18F2F04 VA: 0x18F2F04
	public uint GetShowModelWeaponSkinId(ETenthSpecialShowModelMode mode) { }

	// RVA: 0x18F30D8 Offset: 0x18F30D8 VA: 0x18F30D8
	public void TryStartPriorityDownloadCurrentEvoGunResources() { }

	// RVA: 0x18F32C0 Offset: 0x18F32C0 VA: 0x18F32C0
	public bool HasPregrantRewards() { }

	// RVA: 0x18F22B8 Offset: 0x18F22B8 VA: 0x18F22B8
	public bool CanClaimPregrant() { }

	// RVA: 0x18F353C Offset: 0x18F353C VA: 0x18F353C
	public bool CanShowPregrantLobbyIcon() { }

	// RVA: 0x18F33B0 Offset: 0x18F33B0 VA: 0x18F33B0
	private bool CanReceivePregrant() { }

	// RVA: 0x18F3600 Offset: 0x18F3600 VA: 0x18F3600
	public UITenth_Special_Sys_LobbyIconWndController ShowLobbyIconWnd() { }

	// RVA: 0x18F3868 Offset: 0x18F3868 VA: 0x18F3868
	public void RecordLobbyIconShownWaitingEntranceIntro() { }

	// RVA: 0x18F3C00 Offset: 0x18F3C00 VA: 0x18F3C00
	public bool HasPendingLobbyIconEntranceIntro() { }

	// RVA: 0x18F3CB8 Offset: 0x18F3CB8 VA: 0x18F3CB8
	public void MarkLobbyIconEntranceIntroShown() { }

	// RVA: 0x18F3948 Offset: 0x18F3948 VA: 0x18F3948
	private string GetLobbyIconIntroBubbleStatePrefKey() { }

	// RVA: 0x18F25B4 Offset: 0x18F25B4 VA: 0x18F25B4
	private void ShowEvoGunAwardWnd(UIModelTenth_Special_Sys.PendingRewardWndData rewardWndData) { }

	// RVA: 0x18F3D94 Offset: 0x18F3D94 VA: 0x18F3D94
	public void ShowDailyTaskEvoGunRewardFlow(uint evoGunId) { }

	// RVA: 0x18F4004 Offset: 0x18F4004 VA: 0x18F4004
	private void ShowBizonEvolutionPopup(BaseItemInfo itemInfo, UIModelTenth_Special_Sys.PendingRewardWndData rewardWndData) { }

	// RVA: 0x18F2924 Offset: 0x18F2924 VA: 0x18F2924
	private void FinishPendingRewardFlow(Action pendingRewardCloseAction) { }

	// RVA: 0x18F2B54 Offset: 0x18F2B54 VA: 0x18F2B54
	public uint ParseWeaponSkinIdFromItemList(List<TenthSpecialSysDesc.ItemInfo> itemList) { }

	// RVA: 0x18F4330 Offset: 0x18F4330 VA: 0x18F4330
	private uint ParseWeaponSkinItemId(uint itemId) { }

	// RVA: 0x18F43F8 Offset: 0x18F43F8 VA: 0x18F43F8
	public void .ctor() { }

	// RVA: 0x18F4484 Offset: 0x18F4484 VA: 0x18F4484
	private static void .cctor() { }

	// RVA: 0x18F465C Offset: 0x18F465C VA: 0x18F465C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x18F4664 Offset: 0x18F4664 VA: 0x18F4664
	public void <>iFixBaseProxy_ClearCache() { }

	// RVA: 0x18F466C Offset: 0x18F466C VA: 0x18F466C
	public void <>iFixBaseProxy_SceneChange(object[] P0) { }

	// RVA: 0x18F4674 Offset: 0x18F4674 VA: 0x18F4674
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x18F467C Offset: 0x18F467C VA: 0x18F467C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ETenthSpecialSysInfoState // TypeDefIndex: 15236
{

	// Fields
	public int value__; // 0x0
	public const UIModelTenth_Special_Sys.ETenthSpecialSysInfoState Pending = 0;
	public const UIModelTenth_Special_Sys.ETenthSpecialSysInfoState Failed = 1;
	public const UIModelTenth_Special_Sys.ETenthSpecialSysInfoState Ready = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct PendingRewardWndData // TypeDefIndex: 15237
{

	// Fields
	public BaseItemInfo ItemInfo; // 0x0
	public Action m_PendingRewardCloseAction; // 0x8
	public Action m_BeforeFeatureDisplayAction; // 0x10
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15238
{

	// Fields
	public static readonly UIModelTenth_Special_Sys.<>c <>9; // 0x0
	public static Predicate<AdvertDesc> <>9__12_1; // 0x8
	public static Action <>9__154_0; // 0x10
	public static Action <>9__154_1; // 0x18

	// Methods

	// RVA: 0x18F46C0 Offset: 0x18F46C0 VA: 0x18F46C0
	private static void .cctor() { }

	// RVA: 0x18F4724 Offset: 0x18F4724 VA: 0x18F4724
	public void .ctor() { }

	// RVA: 0x18F472C Offset: 0x18F472C VA: 0x18F472C
	internal bool <GetAdUrlByTypeAndSubType>b__12_1(AdvertDesc item) { }

	// RVA: 0x18F47AC Offset: 0x18F47AC VA: 0x18F47AC
	internal void <ShowDailyTaskEvoGunRewardFlow>b__154_0() { }

	// RVA: 0x18F4844 Offset: 0x18F4844 VA: 0x18F4844
	internal void <ShowDailyTaskEvoGunRewardFlow>b__154_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 15239
{

	// Fields
	public ulong requestVersion; // 0x10
	public UIModelTenth_Special_Sys <>4__this; // 0x18
	public ulong requestUserId; // 0x20
	public uint eventId; // 0x28

	// Methods

	// RVA: 0x18F48DC Offset: 0x18F48DC VA: 0x18F48DC
	public void .ctor() { }

	// RVA: 0x18F48E4 Offset: 0x18F48E4 VA: 0x18F48E4
	internal void <RequestTenthSpecialSysInfo>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 15240
{

	// Fields
	public string currentLanguage; // 0x10

	// Methods

	// RVA: 0x18F4A9C Offset: 0x18F4A9C VA: 0x18F4A9C
	public void .ctor() { }

	// RVA: 0x18F4AA4 Offset: 0x18F4AA4 VA: 0x18F4AA4
	internal bool <GetAdUrlByTypeAndSubType>b__0(AdvertDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 15241
{

	// Fields
	public ulong requestVersion; // 0x10
	public UIModelTenth_Special_Sys <>4__this; // 0x18

	// Methods

	// RVA: 0x18F4AF4 Offset: 0x18F4AF4 VA: 0x18F4AF4
	public void .ctor() { }

	// RVA: 0x18F4AFC Offset: 0x18F4AFC VA: 0x18F4AFC
	internal void <RequestActivityRewardLimitInfo>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 15242
{

	// Fields
	public ulong requestVersion; // 0x10
	public UIModelTenth_Special_Sys <>4__this; // 0x18
	public ulong requestUserId; // 0x20
	public uint eventId; // 0x28
	public Action onClose; // 0x30
	public Action onComplete; // 0x38
	public Action onBeforeFeatureDisplay; // 0x40

	// Methods

	// RVA: 0x18F4D28 Offset: 0x18F4D28 VA: 0x18F4D28
	public void .ctor() { }

	// RVA: 0x18F4D30 Offset: 0x18F4D30 VA: 0x18F4D30
	internal void <RequestClaimPregrantRewards>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 15243
{

	// Fields
	public UIModelTenth_Special_Sys <>4__this; // 0x10
	public Action onComplete; // 0x18

	// Methods

	// RVA: 0x18F4F70 Offset: 0x18F4F70 VA: 0x18F4F70
	public void .ctor() { }

	// RVA: 0x18F4F78 Offset: 0x18F4F78 VA: 0x18F4F78
	internal void <HandlePregrantClaimResponse>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass153_0 // TypeDefIndex: 15244
{

	// Fields
	public UIModelTenth_Special_Sys <>4__this; // 0x10
	public BaseItemInfo itemInfo; // 0x18
	public UIModelTenth_Special_Sys.PendingRewardWndData rewardWndData; // 0x20

	// Methods

	// RVA: 0x18F4F9C Offset: 0x18F4F9C VA: 0x18F4F9C
	public void .ctor() { }

	// RVA: 0x18F4FA4 Offset: 0x18F4FA4 VA: 0x18F4FA4
	internal void <ShowEvoGunAwardWnd>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass155_0 // TypeDefIndex: 15245
{

	// Fields
	public UIModelTenth_Special_Sys <>4__this; // 0x10
	public UIModelTenth_Special_Sys.PendingRewardWndData rewardWndData; // 0x18

	// Methods

	// RVA: 0x18F4FEC Offset: 0x18F4FEC VA: 0x18F4FEC
	public void .ctor() { }

	// RVA: 0x18F4FF4 Offset: 0x18F4FF4 VA: 0x18F4FF4
	internal void <ShowBizonEvolutionPopup>b__0() { }
}
