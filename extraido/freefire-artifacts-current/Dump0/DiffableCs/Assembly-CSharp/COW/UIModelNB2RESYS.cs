// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNB2RESYS : UIBaseModel, IBigEventModel, IUIModelDataChangeObserver // TypeDefIndex: 15037
{

	// Fields
	public const int QUALITY_LOW = 0;
	public const int QUALITY_MIDDLE = 1;
	public const int QUALITY_HIGH = 2;
	private ResourceID m_IntroVideoResID; // 0x1C
	private bool m_IntroVideoAttempted; // 0x20
	private readonly Dictionary<int, ResourceID[]> m_DictPreloadResIDs; // 0x28
	private readonly Dictionary<int, ResourceID> m_DictSpineResID; // 0x30
	private readonly Dictionary<int, string> m_DictSkeletonAnimClips; // 0x38
	private readonly ResourceID[] m_AudioRes_CombatLoseCheer_Lang; // 0x40
	private readonly ResourceID[] m_AudioRes_CombatLoseCheer_Default; // 0x48
	private readonly ResourceID[] m_AudioRes_MainPageShow_Lang; // 0x50
	private readonly ResourceID[] m_AudioRes_MainPageShow_Default; // 0x58
	private readonly ResourceID[] m_AudioRes_CombatWin_Lang; // 0x60
	private readonly ResourceID[] m_AudioRes_CombatWin_Default; // 0x68
	private readonly ResourceID[] m_AudioRes_CombatLose_Lang; // 0x70
	private readonly ResourceID[] m_AudioRes_CombatLose_Default; // 0x78
	public static readonly string LogEventName; // 0x0
	public const string LogWarmUpBundleEntrance = "WarmUpSelectEntrance";
	public const string LogOwnOrochimaru = "OwnOrochimaru";
	public const string LogNotOwnOrochimaru = "NotOwnOrochimaru";
	public const string LogWarmUpBundleSelect = "WarmUpSelect";
	public const string LogOldRewardBundle = "Orochimaru";
	public const string LogNewRewardBundle = "Konan";
	public const string LogOwned = "Owned";
	public const string LogNotOwned = "NotOwned";
	public const string LogFirstJoin = "First";
	public const string LogReturning = "Returning";
	public const string LogGrandPrizeEntrance = "GrandPrizeEntrance";
	public const string LogGrandPrizeConfirm = "GrandPrize/Confirm";
	public const string LogPeakDayAutoPopup = "PeakDayAutoPopup";
	public const string LogEggTrigger = "Egg/Trigger";
	public const string LogEggAccept = "Egg/Accept";
	public const string LogEgg = "Egg";
	public const string LogKeepsakeShare = "Keepsake/Share";
	public const string LogCollectionShare = "Collection/ShareBtnClick";
	public const string LogCollectionGoposFormat = "Collection/GoposBtn/{0}";
	public const string LogCollectionReserveFormat = "Collection/LocalNftBtn/{0}";
	public const string LogCombatReplayFormat = "Combat/Replay/{0}";
	public const string LogCombatShareFormat = "Combat/Share/{0}";
	public const string LogCombatSkipAnimFormat = "Combat/SkipAnim/{0}";
	public const string LogCombatSkipAnimReplayFormat = "Combat/SkipAnim/{0}/Replay";
	public const string LogCombatPageNameFormat = "NB2Combat/{0}";
	public const string LogCombatFirstPageNameFormat = "NB2Combat/{0}/First";
	public const string LogCombatReplayPageNameFormat = "NB2Combat/{0}/Replay";
	public const string LogSharePageMainComplete = "Main/Complete";
	public const string LogSharePageMainInprogress = "Main/Inprogress";
	public const string LogSharePageCombatFormat = "Combat/{0}";
	public const string LogSharePageKeepsake = "Keepsake";
	public const string LogSharePageCollection = "Collection";
	private bool m_HasOldProgressReward; // 0x80
	private bool m_IsBuyAdditional; // 0x81
	private uint m_ServerChooseId; // 0x84
	private bool m_IsFashionUnlockDisplayed; // 0x88
	private const int INFO_FETCH_CD = 180;
	public const uint PropID_GetSetting = 1;
	public const uint PropID_ProgressRewardClaim = 2;
	public const uint PropID_GetInfo = 4;
	public const uint PropID_GetCombatResult = 8;
	public const uint PropID_RefreshRedDot = 16;
	public const uint PropID_RefreshToken = 32;
	public const uint PropID_GetHistory = 64;
	public const uint PropID_WarmUpInfo = 128;
	public const uint PropID_GrandPrizeChoose = 256;
	public const uint PropID_GrandPrizeAdditionalPurchase = 512;
	public const uint PropID_EggChanged = 1024;
	public const uint PropID_WarmUpBundleChoice = 2048;
	private WaitingResponseHandler m_WaitingResponse; // 0x90
	private CSGetNB2ReSysSettingRes m_AllSettings; // 0x98
	private List<uint> m_ListProgressClaimed; // 0xA0
	private bool m_RedDotFetched; // 0xA8
	private bool m_ProgressRedDot; // 0xA9
	private ulong m_LastInfoFetchedTime; // 0xB0
	private bool m_InfoFetched; // 0xB8
	private bool m_HasJoinedPreSeason; // 0xB9
	private UIModelNB2RESYS.CombatResult m_LastCombatResult; // 0xC0
	private List<UIModelNB2RESYS.CombatResult> m_ListCombatHistory; // 0xC8
	private uint m_CurProgress; // 0xD0
	private uint m_NextWinProbability; // 0xD4
	private uint m_TokenId; // 0xD8
	private uint m_FreeCombatAvaliableCnt; // 0xDC
	private uint m_ChallengeTimes; // 0xE0
	private UIModelBigEvent m_ModelBigEvent; // 0xE8
	public const int MAX_KEEPSAKE_CNT = 5;
	private CSGetNB2ReSysWarmUpInfoRes m_WarmUpInfo; // 0xF0
	private readonly List<uint> m_PeakDayAllClaimValues; // 0xF8
	private bool m_EggPerformanceActive; // 0x100
	private UIModelNB2RESYS.EggSetting m_EggSetting; // 0x108
	private UIModelNB2RESYS.CombatResult m_LastEggResult; // 0x110
	private bool m_IsKonanChallengeCompleted; // 0x118

	// Properties
	public ResourceID IntroVideoResID { get; }
	public int CombatLoseCheerCount { get; }
	public uint NewGrandPrizeId { get; }
	public uint OldGrandPrizeId { get; }
	public bool IsHasOldProgressReward { get; }
	public bool IsBuyAdditional { get; }
	public bool IsGrandPrizeClaimed { get; }
	public bool IsFashionUnlockDisplayed { get; }
	public uint AdditionalPrice { get; }
	public uint AdditionalOriginalPrice { get; }
	public bool HasServerChooseId { get; }
	public uint RealChooseId { get; }
	public uint CurrentChooseId { get; }
	public uint AdditionalGrandPrizeId { get; }
	public uint GrandPrizeProgressId { get; }
	public List<uint> ListProgressClaimed { get; }
	public bool InfoFetched { get; }
	public bool HasJoinedPreSeason { get; }
	public UIModelNB2RESYS.CombatResult LastCombatResult { get; }
	public uint CurProgress { get; }
	public uint NextWinProbability { get; }
	public uint TokenId { get; }
	public uint TokenCostPerCombat { get; }
	public uint FreeCombatAvaliableCnt { get; }
	public uint SpecialTokenId { get; }
	public uint ChallengeTimes { get; }
	public UIModelBigEvent ModelBigEvent { get; }
	public bool HasWarmUpInfo { get; }
	public bool HasPreSeasonToken { get; }
	public bool HasPreSeasonGrandPrize { get; }
	public string PreSeasonGrandPrizeClaimedDate { get; }
	public ENB2RESYSBundleChoice WarmUpBundleChoice { get; }
	public bool IsCombatRequesting { get; }
	public bool CanTriggerEgg { get; }
	private uint PaperChallengeId { get; }
	public bool HasEggResult { get; }
	public UIModelNB2RESYS.EggSetting CurrentEggSetting { get; }
	public UIModelNB2RESYS.CombatResult LastEggResult { get; }

	// Methods

	// RVA: 0x1810D3C Offset: 0x1810D3C VA: 0x1810D3C
	public ResourceID get_IntroVideoResID() { }

	[IDTag(0)]
	// RVA: 0x1810EC0 Offset: 0x1810EC0 VA: 0x1810EC0 Slot: 17
	public Type GetLobbyEntranceType() { }

	// RVA: 0x1810F80 Offset: 0x1810F80 VA: 0x1810F80 Slot: 15
	public UIABigEventLobbyEnterWndControler GetBigEventLobbyEnterWnd() { }

	// RVA: 0x1810FD8 Offset: 0x1810FD8 VA: 0x1810FD8 Slot: 16
	public UIBigEventLobbyIconWndController GetBigEventLobbyIconWnd() { }

	// RVA: 0x1811144 Offset: 0x1811144 VA: 0x1811144
	public bool IsLobbyEntranceTipsNeedShow(uint useType) { }

	// RVA: 0x18111A0 Offset: 0x18111A0 VA: 0x18111A0 Slot: 19
	public bool OptionalResNeedDownload() { }

	// RVA: 0x18111F4 Offset: 0x18111F4 VA: 0x18111F4 Slot: 22
	public bool CanGotoWhenBigEventClosed() { }

	// RVA: 0x181124C Offset: 0x181124C VA: 0x181124C Slot: 23
	public bool CanIngoreDownloadRes(UIModelBigEvent.EBigEventEntranceID entranceId) { }

	// RVA: 0x18112A8 Offset: 0x18112A8 VA: 0x18112A8 Slot: 21
	public void GotoBigEvent(string from, UIModelBigEvent.EBigEventEntranceID entranceId, ELimitedEvent.EventState activityState, string param, ulong subType3, object extra) { }

	[IDTag(1)]
	// RVA: 0x1811864 Offset: 0x1811864 VA: 0x1811864
	public bool GetLobbyEntranceType(bool right, out Type type) { }

	// RVA: 0x1811944 Offset: 0x1811944 VA: 0x1811944 Slot: 14
	public void OnProcessEventOpenInfo() { }

	// RVA: 0x1811998 Offset: 0x1811998 VA: 0x1811998 Slot: 18
	public bool IgnoreCheckOptionalDownload() { }

	// RVA: 0x18119F0 Offset: 0x18119F0 VA: 0x18119F0 Slot: 20
	public bool CheckOpenedActivityView() { }

	// RVA: 0x1811A44 Offset: 0x1811A44 VA: 0x1811A44
	public void RegsitNotification(UIModelBigEvent uimodelBigEvent) { }

	// RVA: 0x1811ABC Offset: 0x1811ABC VA: 0x1811ABC
	private void UnregsitNotification() { }

	// RVA: 0x1811B6C Offset: 0x1811B6C VA: 0x1811B6C Slot: 24
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1811DA0 Offset: 0x1811DA0 VA: 0x1811DA0 Slot: 25
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1811E24 Offset: 0x1811E24 VA: 0x1811E24 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x1811E7C Offset: 0x1811E7C VA: 0x1811E7C Slot: 13
	public override void ClearCache() { }

	// RVA: 0x18120A4 Offset: 0x18120A4 VA: 0x18120A4 Slot: 4
	public override void Init() { }

	// RVA: 0x1812100 Offset: 0x1812100 VA: 0x1812100 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x1812194 Offset: 0x1812194 VA: 0x1812194 Slot: 12
	protected override void OnSceneChange(object[] data) { }

	// RVA: 0x18121F0 Offset: 0x18121F0 VA: 0x18121F0
	public int GetQuality() { }

	// RVA: 0x18122A8 Offset: 0x18122A8 VA: 0x18122A8
	public bool IsNeedMainFirstInAnim() { }

	// RVA: 0x1812550 Offset: 0x1812550 VA: 0x1812550
	public void SaveMainFirstInAnim() { }

	// RVA: 0x18127F8 Offset: 0x18127F8 VA: 0x18127F8
	public bool IsNeedMainDailyFirstInAnim() { }

	// RVA: 0x1812A9C Offset: 0x1812A9C VA: 0x1812A9C
	public void SaveMainDailyFirstInAnim() { }

	// RVA: 0x1812D3C Offset: 0x1812D3C VA: 0x1812D3C
	public bool IsPeakDayShowedToday() { }

	// RVA: 0x1812EC0 Offset: 0x1812EC0 VA: 0x1812EC0
	public void SavePeakDayShowedToday() { }

	// RVA: 0x1813044 Offset: 0x1813044 VA: 0x1813044
	public bool CanSkipCombat(int role) { }

	// RVA: 0x18131B8 Offset: 0x18131B8 VA: 0x18131B8
	public void SetSkipCombat(int role) { }

	// RVA: 0x1813330 Offset: 0x1813330 VA: 0x1813330
	public bool IsNeedGuide_Combat() { }

	// RVA: 0x1813468 Offset: 0x1813468 VA: 0x1813468
	public void SaveGuide_Combat() { }

	// RVA: 0x18135A0 Offset: 0x18135A0 VA: 0x18135A0
	public bool IsNeedGuide_Prob() { }

	// RVA: 0x18136D8 Offset: 0x18136D8 VA: 0x18136D8
	public void SaveGuide_Prob() { }

	// RVA: 0x1813810 Offset: 0x1813810 VA: 0x1813810
	public bool IsNeedGuide_Reward() { }

	// RVA: 0x1813948 Offset: 0x1813948 VA: 0x1813948
	public void SaveGuide_Reward() { }

	// RVA: 0x1813A80 Offset: 0x1813A80 VA: 0x1813A80
	public bool IsKeepsakeFirstObtained(uint id) { }

	// RVA: 0x1813BF8 Offset: 0x1813BF8 VA: 0x1813BF8
	public void SaveKeepsakeFirstObtained(uint id) { }

	// RVA: 0x1811790 Offset: 0x1811790 VA: 0x1811790
	public bool NeedPlayIntroVideo() { }

	// RVA: 0x1813D70 Offset: 0x1813D70 VA: 0x1813D70
	public bool HasPlayedIntroVideo() { }

	// RVA: 0x1811808 Offset: 0x1811808 VA: 0x1811808
	public void MarkIntroVideoAttempted() { }

	// RVA: 0x1813EA4 Offset: 0x1813EA4 VA: 0x1813EA4
	public void ClearIntroVideoAttempted() { }

	// RVA: 0x1813EFC Offset: 0x1813EFC VA: 0x1813EFC
	public void SavePlayIntroVideo() { }

	// RVA: 0x1814034 Offset: 0x1814034 VA: 0x1814034
	public bool CheckBigEventInProgress(bool showTips = true) { }

	// RVA: 0x1814224 Offset: 0x1814224 VA: 0x1814224
	public EActivity.State GetActivityState(ClientActivityDesc activityDesc) { }

	// RVA: 0x18142F8 Offset: 0x18142F8 VA: 0x18142F8
	public bool IsBigEventActivityFinished(EEventType activityType, EActivity.SubType subType) { }

	// RVA: 0x1814504 Offset: 0x1814504 VA: 0x1814504
	public int GetRoleStateIntKey(int role, int display, int skeletonState = 0) { }

	// RVA: 0x1814590 Offset: 0x1814590 VA: 0x1814590
	public void AnalyseRoleStateIntKey(int intKey, out int role, out int display, out int skeletonState) { }

	// RVA: 0x1814674 Offset: 0x1814674 VA: 0x1814674
	public ResourceID GetRoleResID(int role, int display) { }

	// RVA: 0x18147CC Offset: 0x18147CC VA: 0x18147CC
	public string GetTeleportAnimClipName() { }

	// RVA: 0x181484C Offset: 0x181484C VA: 0x181484C
	public string GetSkeletonAnimClipName(int role, int display, int skeletonState) { }

	// RVA: 0x1814974 Offset: 0x1814974 VA: 0x1814974
	public ResourceID[] GetPreloadResIDs(int role) { }

	// RVA: 0x1814A30 Offset: 0x1814A30 VA: 0x1814A30
	public int get_CombatLoseCheerCount() { }

	// RVA: 0x1814A90 Offset: 0x1814A90 VA: 0x1814A90
	private ResourceID _GetAudioRes(int idx, ResourceID[] langRes, ResourceID[] defaultRes) { }

	// RVA: 0x1814C18 Offset: 0x1814C18 VA: 0x1814C18
	public ResourceID GetAudioRes_CombatLoseCheer(int idx) { }

	// RVA: 0x1814C90 Offset: 0x1814C90 VA: 0x1814C90
	public ResourceID GetAudioRes_MainPageShow(int role) { }

	// RVA: 0x1814D8C Offset: 0x1814D8C VA: 0x1814D8C
	public ResourceID GetAudioRes_CombatWin(int role) { }

	// RVA: 0x1814E88 Offset: 0x1814E88 VA: 0x1814E88
	public ResourceID GetAudioRes_CombatLose(int role) { }

	// RVA: 0x1814F84 Offset: 0x1814F84 VA: 0x1814F84
	public string GetLocKey_CombatLoseCheer(int idx) { }

	// RVA: 0x18150C4 Offset: 0x18150C4 VA: 0x18150C4
	public string GetLocKey_CombatCounter(int idx) { }

	// RVA: 0x1815288 Offset: 0x1815288 VA: 0x1815288
	private bool CheckMapMode(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x18153F8 Offset: 0x18153F8 VA: 0x18153F8
	public void GotoBR() { }

	// RVA: 0x1815570 Offset: 0x1815570 VA: 0x1815570
	public void GotoCS() { }

	// RVA: 0x18156E8 Offset: 0x18156E8 VA: 0x18156E8
	public static void LogClick(string postfix) { }

	// RVA: 0x181581C Offset: 0x181581C VA: 0x181581C
	public static void LogMainClick(string postfix) { }

	// RVA: 0x18159B0 Offset: 0x18159B0 VA: 0x18159B0
	public static EventLogger.EventShareExtraInfoBase CreateShareExtraInfo(string pageType) { }

	// RVA: 0x1815A58 Offset: 0x1815A58 VA: 0x1815A58
	public string GetGrandPrizeLogName(uint itemId) { }

	// RVA: 0x1815CC8 Offset: 0x1815CC8 VA: 0x1815CC8
	public void SendLimitedEventShareLog(uint platform, uint pageId, uint type, bool success) { }

	// RVA: 0x1815C04 Offset: 0x1815C04 VA: 0x1815C04
	public uint get_NewGrandPrizeId() { }

	// RVA: 0x1815BA0 Offset: 0x1815BA0 VA: 0x1815BA0
	public uint get_OldGrandPrizeId() { }

	// RVA: 0x1815F98 Offset: 0x1815F98 VA: 0x1815F98
	public bool get_IsHasOldProgressReward() { }

	// RVA: 0x1815FF0 Offset: 0x1815FF0 VA: 0x1815FF0
	public bool get_IsBuyAdditional() { }

	// RVA: 0x1816048 Offset: 0x1816048 VA: 0x1816048
	public bool get_IsGrandPrizeClaimed() { }

	// RVA: 0x18161E0 Offset: 0x18161E0 VA: 0x18161E0
	public bool get_IsFashionUnlockDisplayed() { }

	// RVA: 0x1816238 Offset: 0x1816238 VA: 0x1816238
	public void SaveFashionUnlockDisplayed() { }

	// RVA: 0x1816294 Offset: 0x1816294 VA: 0x1816294
	public uint get_AdditionalPrice() { }

	// RVA: 0x1816358 Offset: 0x1816358 VA: 0x1816358
	public uint get_AdditionalOriginalPrice() { }

	// RVA: 0x181641C Offset: 0x181641C VA: 0x181641C
	public bool get_HasServerChooseId() { }

	// RVA: 0x181647C Offset: 0x181647C VA: 0x181647C
	public uint get_RealChooseId() { }

	// RVA: 0x1816534 Offset: 0x1816534 VA: 0x1816534
	public uint get_CurrentChooseId() { }

	// RVA: 0x1816614 Offset: 0x1816614 VA: 0x1816614
	public uint get_AdditionalGrandPrizeId() { }

	// RVA: 0x181617C Offset: 0x181617C VA: 0x181617C
	public uint get_GrandPrizeProgressId() { }

	// RVA: 0x1816854 Offset: 0x1816854 VA: 0x1816854
	public EInventory.AwardType GetGrandPrizeAwardType(uint itemId) { }

	// RVA: 0x1816968 Offset: 0x1816968 VA: 0x1816968
	private void ClearGrandPrizeData() { }

	// RVA: 0x18169C8 Offset: 0x18169C8 VA: 0x18169C8
	private List<BigEventProgressAwardDesc> GetProgressAwardList() { }

	// RVA: 0x1816728 Offset: 0x1816728 VA: 0x1816728
	private BigEventProgressAwardDesc GetLastProgressAwardDesc() { }

	// RVA: 0x1815EDC Offset: 0x1815EDC VA: 0x1815EDC
	private AwardDesc GetOldGrandPrizeAward() { }

	// RVA: 0x1816A80 Offset: 0x1816A80 VA: 0x1816A80
	public bool CanChooseGrandPrize(uint itemId) { }

	// RVA: 0x1816BB4 Offset: 0x1816BB4 VA: 0x1816BB4
	public void TryChooseDefaultGrandPrize() { }

	// RVA: 0x1816FC0 Offset: 0x1816FC0 VA: 0x1816FC0
	public bool RequestChooseProgressReward(uint itemId) { }

	// RVA: 0x1817044 Offset: 0x1817044 VA: 0x1817044
	public bool RequestClaimLastProgressAwards() { }

	// RVA: 0x181763C Offset: 0x181763C VA: 0x181763C
	public bool RequestBuyAdditionalAward(uint itemId) { }

	// RVA: 0x1816D40 Offset: 0x1816D40 VA: 0x1816D40
	private bool SendChooseProgressReward(uint itemId, uint notifyPropID) { }

	// RVA: 0x18178F8 Offset: 0x18178F8 VA: 0x18178F8
	public List<uint> get_ListProgressClaimed() { }

	// RVA: 0x1816CE8 Offset: 0x1816CE8 VA: 0x1816CE8
	public bool get_InfoFetched() { }

	// RVA: 0x1817950 Offset: 0x1817950 VA: 0x1817950
	public bool get_HasJoinedPreSeason() { }

	// RVA: 0x18179A8 Offset: 0x18179A8 VA: 0x18179A8
	public UIModelNB2RESYS.CombatResult get_LastCombatResult() { }

	// RVA: 0x1817A00 Offset: 0x1817A00 VA: 0x1817A00
	public uint get_CurProgress() { }

	// RVA: 0x1817A58 Offset: 0x1817A58 VA: 0x1817A58
	public uint get_NextWinProbability() { }

	// RVA: 0x1817AB0 Offset: 0x1817AB0 VA: 0x1817AB0
	public uint get_TokenId() { }

	// RVA: 0x1817B08 Offset: 0x1817B08 VA: 0x1817B08
	public uint get_TokenCostPerCombat() { }

	// RVA: 0x1817B80 Offset: 0x1817B80 VA: 0x1817B80
	public uint get_FreeCombatAvaliableCnt() { }

	// RVA: 0x1817BD8 Offset: 0x1817BD8 VA: 0x1817BD8
	public uint get_SpecialTokenId() { }

	// RVA: 0x1817C50 Offset: 0x1817C50 VA: 0x1817C50
	public uint get_ChallengeTimes() { }

	// RVA: 0x1817CA8 Offset: 0x1817CA8 VA: 0x1817CA8
	public UIModelBigEvent get_ModelBigEvent() { }

	// RVA: 0x1811EE0 Offset: 0x1811EE0 VA: 0x1811EE0
	private void ClearData() { }

	// RVA: 0x1817DF0 Offset: 0x1817DF0 VA: 0x1817DF0
	public uint GetTokenCnt() { }

	// RVA: 0x1817E94 Offset: 0x1817E94 VA: 0x1817E94
	public uint GetSpecialTokenCnt() { }

	// RVA: 0x1811C30 Offset: 0x1811C30 VA: 0x1811C30
	private void OnBigEventTokenChangedCallback() { }

	// RVA: 0x1818308 Offset: 0x1818308 VA: 0x1818308
	public uint GetCycleTokenPerProgress() { }

	// RVA: 0x1818380 Offset: 0x1818380 VA: 0x1818380
	public uint GetCycleProgressPerAward() { }

	// RVA: 0x18183F8 Offset: 0x18183F8 VA: 0x18183F8
	public uint GetCycleAwardMaxNum() { }

	// RVA: 0x1818470 Offset: 0x1818470 VA: 0x1818470
	public List<NB2ReSysKeepsakeDesc> GetKeepsakeDescList() { }

	// RVA: 0x1815E50 Offset: 0x1815E50 VA: 0x1815E50
	private NB2ReSysSettingDesc GetSettingDesc() { }

	// RVA: 0x18184E0 Offset: 0x18184E0 VA: 0x18184E0
	public uint GetShowLeaderboardPosThreshold() { }

	// RVA: 0x1818558 Offset: 0x1818558 VA: 0x1818558
	public BaseItemInfo GetKeepsakeAwardItem() { }

	// RVA: 0x1817FEC Offset: 0x1817FEC VA: 0x1817FEC
	public bool CheckProcessGiftIcon() { }

	// RVA: 0x1818A78 Offset: 0x1818A78 VA: 0x1818A78
	public bool CheckProcessRedPointTip() { }

	// RVA: 0x1818AD4 Offset: 0x1818AD4 VA: 0x1818AD4
	public bool MissionRedDot(EActivity.SubType subType) { }

	// RVA: 0x1818674 Offset: 0x1818674 VA: 0x1818674
	public int GetCycleBoxClaimableCnt() { }

	// RVA: 0x1818C60 Offset: 0x1818C60 VA: 0x1818C60
	public UIModelNB2RESYS.CombatResult GetCombatHistory(int role) { }

	// RVA: 0x1818D78 Offset: 0x1818D78 VA: 0x1818D78
	public bool IsCurProgressHighRate() { }

	// RVA: 0x1818DCC Offset: 0x1818DCC VA: 0x1818DCC
	public bool IsKeepsakeObtained(NB2ReSysKeepsakeDesc desc) { }

	// RVA: 0x1818F10 Offset: 0x1818F10 VA: 0x1818F10
	public void CalculateKeepsakeTitleProgress() { }

	// RVA: 0x1819168 Offset: 0x1819168 VA: 0x1819168
	public BigEventProgressAwardDesc GetRoleProgressDesc(uint role) { }

	// RVA: 0x181929C Offset: 0x181929C VA: 0x181929C
	public List<AwardDesc> GetCycleAwardDesc() { }

	// RVA: 0x1819314 Offset: 0x1819314 VA: 0x1819314
	public bool get_HasWarmUpInfo() { }

	// RVA: 0x1819374 Offset: 0x1819374 VA: 0x1819374
	public bool get_HasPreSeasonToken() { }

	// RVA: 0x18193D8 Offset: 0x18193D8 VA: 0x18193D8
	public bool get_HasPreSeasonGrandPrize() { }

	// RVA: 0x181943C Offset: 0x181943C VA: 0x181943C
	public string get_PreSeasonGrandPrizeClaimedDate() { }

	// RVA: 0x1819500 Offset: 0x1819500 VA: 0x1819500
	public ENB2RESYSBundleChoice get_WarmUpBundleChoice() { }

	// RVA: 0x181955C Offset: 0x181955C VA: 0x181955C
	private ENB2RESYSBundleChoice GetBundleChoiceByItemId(uint itemId) { }

	// RVA: 0x181974C Offset: 0x181974C VA: 0x181974C
	public void RequestWarmUpInfo() { }

	// RVA: 0x1819A00 Offset: 0x1819A00 VA: 0x1819A00
	public bool RequestSelectWarmUpBundle(ENB2RESYSBundleChoice choice) { }

	// RVA: 0x1819BF0 Offset: 0x1819BF0 VA: 0x1819BF0
	public void RequestSetting() { }

	// RVA: 0x1819EA0 Offset: 0x1819EA0 VA: 0x1819EA0
	public void RequestInfo() { }

	// RVA: 0x181A1A4 Offset: 0x181A1A4 VA: 0x181A1A4
	public CSConsumeNB2ReSysTokenReq CreateConsumeTokenReq() { }

	// RVA: 0x181A460 Offset: 0x181A460 VA: 0x181A460
	public bool get_IsCombatRequesting() { }

	// RVA: 0x181A520 Offset: 0x181A520 VA: 0x181A520
	public void RequestCombat(CSConsumeNB2ReSysTokenReq req, bool showPopUpWnd) { }

	// RVA: 0x1817288 Offset: 0x1817288 VA: 0x1817288
	public bool RequestClaimProgressReward(uint progressID, uint itemId = 0) { }

	// RVA: 0x181A8A0 Offset: 0x181A8A0 VA: 0x181A8A0
	public void RequestRedDotInfo() { }

	// RVA: 0x181AAE0 Offset: 0x181AAE0 VA: 0x181AAE0
	public void RequestCombatHistory() { }

	// RVA: 0x181AD34 Offset: 0x181AD34 VA: 0x181AD34
	public bool RequestPeakDayAllClaim() { }

	// RVA: 0x181B0A8 Offset: 0x181B0A8 VA: 0x181B0A8
	public bool get_CanTriggerEgg() { }

	// RVA: 0x181B170 Offset: 0x181B170 VA: 0x181B170
	private uint get_PaperChallengeId() { }

	// RVA: 0x181B1C8 Offset: 0x181B1C8 VA: 0x181B1C8
	public bool get_HasEggResult() { }

	// RVA: 0x181B228 Offset: 0x181B228 VA: 0x181B228
	public UIModelNB2RESYS.EggSetting get_CurrentEggSetting() { }

	// RVA: 0x181B280 Offset: 0x181B280 VA: 0x181B280
	public UIModelNB2RESYS.CombatResult get_LastEggResult() { }

	// RVA: 0x1817D74 Offset: 0x1817D74 VA: 0x1817D74
	private void ClearEggData() { }

	// RVA: 0x181B2D8 Offset: 0x181B2D8 VA: 0x181B2D8
	public bool TryBeginEggPerformance() { }

	// RVA: 0x181B368 Offset: 0x181B368 VA: 0x181B368
	public void CancelEggPerformance() { }

	// RVA: 0x181B408 Offset: 0x181B408 VA: 0x181B408
	public bool RequestCompleteEggChallenge(uint challengeId) { }

	// RVA: 0x181B8A0 Offset: 0x181B8A0 VA: 0x181B8A0
	public void .ctor() { }

	// RVA: 0x181C800 Offset: 0x181C800 VA: 0x181C800
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x181C898 Offset: 0x181C898 VA: 0x181C898
	private void <RequestRedDotInfo>b__263_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x181CA68 Offset: 0x181CA68 VA: 0x181CA68
	public void <>iFixBaseProxy_ClearCache() { }

	// RVA: 0x181CA70 Offset: 0x181CA70 VA: 0x181CA70
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x181CA78 Offset: 0x181CA78 VA: 0x181CA78
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x181CA80 Offset: 0x181CA80 VA: 0x181CA80
	public void <>iFixBaseProxy_OnSceneChange(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERoleType // TypeDefIndex: 15020
{

	// Fields
	public int value__; // 0x0
	public const UIModelNB2RESYS.ERoleType None = 0;
	public const UIModelNB2RESYS.ERoleType Bro = 1;
	public const UIModelNB2RESYS.ERoleType Snake = 2;
	public const UIModelNB2RESYS.ERoleType PAPER = 3;
	public const UIModelNB2RESYS.ERoleType Hurt = 4;
	public const UIModelNB2RESYS.ERoleType Fan = 5;
	public const UIModelNB2RESYS.ERoleType Six = 6;
	public const UIModelNB2RESYS.ERoleType CAPCITY = 7;
	public const UIModelNB2RESYS.ERoleType Dad = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDisplayType // TypeDefIndex: 15021
{

	// Fields
	public int value__; // 0x0
	public const UIModelNB2RESYS.EDisplayType None = 0;
	public const UIModelNB2RESYS.EDisplayType Back = 1;
	public const UIModelNB2RESYS.EDisplayType Idle = 2;
	public const UIModelNB2RESYS.EDisplayType Prepare = 3;
	public const UIModelNB2RESYS.EDisplayType AttackMain = 4;
	public const UIModelNB2RESYS.EDisplayType CounterWin = 5;
	public const UIModelNB2RESYS.EDisplayType AttackLose = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESkeletonState // TypeDefIndex: 15022
{

	// Fields
	public int value__; // 0x0
	public const UIModelNB2RESYS.ESkeletonState None = 0;
	public const UIModelNB2RESYS.ESkeletonState Idle = 1;
	public const UIModelNB2RESYS.ESkeletonState Prepare = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECombatRating // TypeDefIndex: 15023
{

	// Fields
	public int value__; // 0x0
	public const UIModelNB2RESYS.ECombatRating C = 0;
	public const UIModelNB2RESYS.ECombatRating B = 1;
	public const UIModelNB2RESYS.ECombatRating A = 2;
	public const UIModelNB2RESYS.ECombatRating S = 3;
	public const UIModelNB2RESYS.ECombatRating SS = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CombatResult // TypeDefIndex: 15024
{

	// Fields
	public uint Role; // 0x10
	public bool Win; // 0x14
	public bool IsEgg; // 0x15
	public uint ChallengeTimes; // 0x18
	public uint WinRateBefore; // 0x1C
	public uint WinRateAfter; // 0x20
	public CSGetNB2ReSysCombatResultRes.RatingType Rating; // 0x24
	public ExchangeChangeData Rewards; // 0x28
	public uint LeaderboardPos; // 0x30
	public ulong TimeStamp; // 0x38

	// Methods

	// RVA: 0x181CA88 Offset: 0x181CA88 VA: 0x181CA88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class EggSetting // TypeDefIndex: 15025
{

	// Fields
	private const long FALLBACK_PIECE_COLLECTION_TIMEOUT = 10;
	private const long FALLBACK_SHOULDER_BUTTERFLY_TIMEOUT = 10;
	[CompilerGenerated]
	private float <PieceCollectionTimeout>k__BackingField; // 0x10
	[CompilerGenerated]
	private float <ShoulderButterflyTimeout>k__BackingField; // 0x14

	// Properties
	public float PieceCollectionTimeout { get; set; }
	public float ShoulderButterflyTimeout { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x181CA90 Offset: 0x181CA90 VA: 0x181CA90
	public float get_PieceCollectionTimeout() { }

	[CompilerGenerated]
	// RVA: 0x181CA98 Offset: 0x181CA98 VA: 0x181CA98
	private void set_PieceCollectionTimeout(float value) { }

	[CompilerGenerated]
	// RVA: 0x181CAA0 Offset: 0x181CAA0 VA: 0x181CAA0
	public float get_ShoulderButterflyTimeout() { }

	[CompilerGenerated]
	// RVA: 0x181CAA8 Offset: 0x181CAA8 VA: 0x181CAA8
	private void set_ShoulderButterflyTimeout(float value) { }

	// RVA: 0x181CAB0 Offset: 0x181CAB0 VA: 0x181CAB0
	public void .ctor(long pieceCollectionTimeout, long shoulderButterflyTimeout) { }

	// RVA: 0x181CAF0 Offset: 0x181CAF0 VA: 0x181CAF0
	internal static UIModelNB2RESYS.EggSetting CreateFallback() { }

	// RVA: 0x181CB84 Offset: 0x181CB84 VA: 0x181CB84
	internal static UIModelNB2RESYS.EggSetting Create(NB2ReSysSettingDesc desc) { }

	// RVA: 0x181CCE0 Offset: 0x181CCE0 VA: 0x181CCE0
	private static long GetIntervalOrFallback(long value, long fallback, string fieldName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass163_0 // TypeDefIndex: 15026
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x181CEEC Offset: 0x181CEEC VA: 0x181CEEC
	public void .ctor() { }

	// RVA: 0x181CEF4 Offset: 0x181CEF4 VA: 0x181CEF4
	internal void <RequestBuyAdditionalAward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass164_0 // TypeDefIndex: 15027
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18
	public uint notifyPropID; // 0x20

	// Methods

	// RVA: 0x181D0E0 Offset: 0x181D0E0 VA: 0x181D0E0
	public void .ctor() { }

	// RVA: 0x181D0E8 Offset: 0x181D0E8 VA: 0x181D0E8
	internal void <SendChooseProgressReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_0 // TypeDefIndex: 15028
{

	// Fields
	public int role; // 0x10

	// Methods

	// RVA: 0x181D220 Offset: 0x181D220 VA: 0x181D220
	public void .ctor() { }

	// RVA: 0x181D228 Offset: 0x181D228 VA: 0x181D228
	internal bool <GetCombatHistory>b__0(UIModelNB2RESYS.CombatResult x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass240_0 // TypeDefIndex: 15029
{

	// Fields
	public uint role; // 0x10

	// Methods

	// RVA: 0x181D24C Offset: 0x181D24C VA: 0x181D24C
	public void .ctor() { }

	// RVA: 0x181D254 Offset: 0x181D254 VA: 0x181D254
	internal bool <GetRoleProgressDesc>b__0(BigEventProgressAwardDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass254_0 // TypeDefIndex: 15030
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x181D278 Offset: 0x181D278 VA: 0x181D278
	public void .ctor() { }

	// RVA: 0x181D280 Offset: 0x181D280 VA: 0x181D280
	internal void <RequestWarmUpInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass256_0 // TypeDefIndex: 15031
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x181D398 Offset: 0x181D398 VA: 0x181D398
	public void .ctor() { }

	// RVA: 0x181D3A0 Offset: 0x181D3A0 VA: 0x181D3A0
	internal void <RequestSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass257_0 // TypeDefIndex: 15032
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x181D544 Offset: 0x181D544 VA: 0x181D544
	public void .ctor() { }

	// RVA: 0x181D54C Offset: 0x181D54C VA: 0x181D54C
	internal void <RequestInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_0 // TypeDefIndex: 15033
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18
	public bool showPopUpWnd; // 0x20

	// Methods

	// RVA: 0x181D744 Offset: 0x181D744 VA: 0x181D744
	public void .ctor() { }

	// RVA: 0x181D74C Offset: 0x181D74C VA: 0x181D74C
	internal void <RequestCombat>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass262_0 // TypeDefIndex: 15034
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string pendingCmd; // 0x18
	public uint progressID; // 0x20
	public uint itemId; // 0x24
	public bool isGrandPrize; // 0x28

	// Methods

	// RVA: 0x181DC08 Offset: 0x181DC08 VA: 0x181DC08
	public void .ctor() { }

	// RVA: 0x181DC10 Offset: 0x181DC10 VA: 0x181DC10
	internal void <RequestClaimProgressReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass264_0 // TypeDefIndex: 15035
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x181DF48 Offset: 0x181DF48 VA: 0x181DF48
	public void .ctor() { }

	// RVA: 0x181DF50 Offset: 0x181DF50 VA: 0x181DF50
	internal void <RequestCombatHistory>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass285_0 // TypeDefIndex: 15036
{

	// Fields
	public UIModelNB2RESYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x181E2C0 Offset: 0x181E2C0 VA: 0x181E2C0
	public void .ctor() { }

	// RVA: 0x181E2C8 Offset: 0x181E2C8 VA: 0x181E2C8
	internal void <RequestCompleteEggChallenge>b__0(HttpErrorCode errorCode, object res) { }
}
