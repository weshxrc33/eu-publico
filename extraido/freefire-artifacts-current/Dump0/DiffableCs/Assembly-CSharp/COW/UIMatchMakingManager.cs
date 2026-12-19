// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchMakingManager // TypeDefIndex: 22716
{

	// Fields
	public uint m_AutoMatchGroupingTime; // 0x10
	public uint m_AutoMatchMakingTime; // 0x14
	public uint m_GameModeMatching; // 0x18
	public uint m_MatchModeMatching; // 0x1C
	public bool DisableQuickMatch; // 0x20
	public bool IsObserving; // 0x21
	public UIMatchMakingManager.MentionType QuickNextMentionType; // 0x24
	public UIMatchMakingManager.EDuelState DuelState; // 0x28
	public bool IsGroupChange; // 0x2C
	public UIMatchMakingWaitingOptimizedController m_MatchmakingWaitingOptimized; // 0x30
	public UIPostMatchTeamUpCountDownController m_PostMatchTeamUpCountDownController; // 0x38
	public UIGroupWaitingController m_GroupWaitingCtrl; // 0x40
	public bool IsReconnect; // 0x48
	public bool HasBooyah; // 0x49
	public bool HasInitBriefMatchResult; // 0x4A
	public bool HasInitCSPeakBriefMatchResult; // 0x4B
	public uint LWOutOfTimeDelayCall; // 0x4C
	public bool HasClearDuelState; // 0x50
	public GroupInviteNtf LatestInviteNtf; // 0x58
	private uint m_PlayDelayCall; // 0x60
	private int PanelDepth; // 0x64
	private int MoveUpObserverSwitchHeight; // 0x68
	private bool m_IsHidingGroupWaitingForBRReviewRecord; // 0x6C
	private bool m_BRReviewRecordGroupWaitingNeedRestore; // 0x6D
	private UIModelMapOpeningInfo m_ModelMap; // 0x70
	private UIModelUser m_ModelUser; // 0x78
	private UIModelMatch m_ModelMatch; // 0x80
	private UIModelGroup m_ModelGroup; // 0x88
	private UIModelHuntingGround m_ModelHuntingGround; // 0x90
	private UIModelChampionship m_ModelChampionship; // 0x98
	private UIModelCupMatch m_ModelCupMatch; // 0xA0
	private UICOWBaseScene m_Scene; // 0xA8
	private UIFrontEndScene m_FrontEndScene; // 0xB0
	private UIInGameScene m_InGameScene; // 0xB8
	public static bool IsOriginalReconnect; // 0x0

	// Methods

	// RVA: 0x3C2162C Offset: 0x3C2162C VA: 0x3C2162C
	public void OnStartMatchMaking(StartMatchmakingContext data) { }

	// RVA: 0x3C21F24 Offset: 0x3C21F24 VA: 0x3C21F24
	public void OnRestartMatchMaking(RestartMatchmakingContext data) { }

	// RVA: 0x3C2257C Offset: 0x3C2257C VA: 0x3C2257C
	private void RequestCancelCurrentMatchMaking() { }

	// RVA: 0x3C21B30 Offset: 0x3C21B30 VA: 0x3C21B30
	private bool ShouldBanCancelBtnForAdminAbuse() { }

	// RVA: 0x3C22654 Offset: 0x3C22654 VA: 0x3C22654
	public void CheckPlayerCanNeedCancelMatchMaking() { }

	// RVA: 0x3C22744 Offset: 0x3C22744 VA: 0x3C22744
	private void RefreshMatchMakingStateForGroup() { }

	// RVA: 0x3C22930 Offset: 0x3C22930 VA: 0x3C22930
	private void RefreshMatchMakingStateForSolo() { }

	// RVA: 0x3C22BD0 Offset: 0x3C22BD0 VA: 0x3C22BD0
	public void OnEndMatchMaking(EndMatchmakingContext ctx) { }

	// RVA: 0x3C23064 Offset: 0x3C23064 VA: 0x3C23064
	public bool IsFriendSpectateErrorCode(uint errorCode) { }

	// RVA: 0x3C230D4 Offset: 0x3C230D4 VA: 0x3C230D4
	public bool IsErrorCodeNeedPopWnd(uint errorCode) { }

	// RVA: 0x3C231E4 Offset: 0x3C231E4 VA: 0x3C231E4
	public void OnFromMatchmakingToAutoGroupNtf() { }

	// RVA: 0x3C232B4 Offset: 0x3C232B4 VA: 0x3C232B4
	public void SetGroupWaitingView(bool duelMode = false) { }

	// RVA: 0x3C23834 Offset: 0x3C23834 VA: 0x3C23834
	public void UpdateGroupWaitingByAllReadyState() { }

	// RVA: 0x3C23908 Offset: 0x3C23908 VA: 0x3C23908
	public void CloseGroupWaitingView() { }

	// RVA: 0x3C239D8 Offset: 0x3C239D8 VA: 0x3C239D8
	public void ShowGroupWaitingView(bool needResetPos, bool byTcpEvent = false, bool isOBserver = false) { }

	// RVA: 0x3C23568 Offset: 0x3C23568 VA: 0x3C23568
	private bool HideGroupWaitingForRoomMatchMakingViewIfNeeded() { }

	// RVA: 0x3C2433C Offset: 0x3C2433C VA: 0x3C2433C
	public void HideGroupWaitingView() { }

	// RVA: 0x3C24420 Offset: 0x3C24420 VA: 0x3C24420
	public void HideGroupWaitingForBRReviewRecord() { }

	// RVA: 0x3C24480 Offset: 0x3C24480 VA: 0x3C24480
	public void RestoreGroupWaitingAfterBRReviewRecord() { }

	// RVA: 0x3C2372C Offset: 0x3C2372C VA: 0x3C2372C
	private void HideGroupWaitingIfNeededForBRReviewRecord() { }

	// RVA: 0x3C245E0 Offset: 0x3C245E0 VA: 0x3C245E0
	public void ShowMatchMakingView() { }

	// RVA: 0x3C246CC Offset: 0x3C246CC VA: 0x3C246CC
	public void HideMatchMakingView() { }

	// RVA: 0x3C247B8 Offset: 0x3C247B8 VA: 0x3C247B8
	public bool CanShowMatchMakingViewNow() { }

	// RVA: 0x3C248BC Offset: 0x3C248BC VA: 0x3C248BC
	public void ShowPostMatchTeamUpCountDownView() { }

	// RVA: 0x3C249B4 Offset: 0x3C249B4 VA: 0x3C249B4
	public void HidePostMatchTeamUpCountDownView() { }

	// RVA: 0x3C24A98 Offset: 0x3C24A98 VA: 0x3C24A98
	public bool RequestReady(bool byClickBtn = false) { }

	// RVA: 0x3C253E0 Offset: 0x3C253E0 VA: 0x3C253E0
	public bool CheckCanSoloMatchMaking() { }

	// RVA: 0x3C25DAC Offset: 0x3C25DAC VA: 0x3C25DAC
	public void StartSoloMatchMaking() { }

	// RVA: 0x3C26528 Offset: 0x3C26528 VA: 0x3C26528
	public bool RequestPlay() { }

	// RVA: 0x3C27700 Offset: 0x3C27700 VA: 0x3C27700
	public void OnGroupStartNtf(GroupStartNtfContext data) { }

	// RVA: 0x3C279DC Offset: 0x3C279DC VA: 0x3C279DC
	public void OnStopGroupMatchMaking(GroupStopNtfContext ctx) { }

	// RVA: 0x3C27A3C Offset: 0x3C27A3C VA: 0x3C27A3C
	public void .ctor() { }

	// RVA: 0x3C27DA4 Offset: 0x3C27DA4 VA: 0x3C27DA4
	public void MoveUpSwitchObserver() { }

	// RVA: 0x3C27EE0 Offset: 0x3C27EE0 VA: 0x3C27EE0
	public void ReShowMatchMaking() { }

	// RVA: 0x3C2819C Offset: 0x3C2819C VA: 0x3C2819C
	public void ReShowPostMatchTeamUpCountDown() { }

	// RVA: 0x3C286AC Offset: 0x3C286AC VA: 0x3C286AC
	public void ClearEstimateTime() { }

	// RVA: 0x3C28704 Offset: 0x3C28704 VA: 0x3C28704
	public void ClearModeData() { }

	// RVA: 0x3C2875C Offset: 0x3C2875C VA: 0x3C2875C
	public void StopMatchMaking() { }

	// RVA: 0x3C22EDC Offset: 0x3C22EDC VA: 0x3C22EDC
	public void CloseMatchMaking() { }

	// RVA: 0x3C28908 Offset: 0x3C28908 VA: 0x3C28908
	public void CancelMatchMaking() { }

	// RVA: 0x3C289D8 Offset: 0x3C289D8 VA: 0x3C289D8
	public void ClosePostMatchTeamUpCountDown() { }

	// RVA: 0x3C28AB8 Offset: 0x3C28AB8 VA: 0x3C28AB8
	private void GroupCupAction() { }

	// RVA: 0x3C21BF8 Offset: 0x3C21BF8 VA: 0x3C21BF8
	private void CreatMatchMaking(uint gameMode = 0, uint matchMode = 0) { }

	// RVA: 0x3C235DC Offset: 0x3C235DC VA: 0x3C235DC
	private bool CreatGroupWaitingInFrontEndScene() { }

	// RVA: 0x3C23CF4 Offset: 0x3C23CF4 VA: 0x3C23CF4
	private bool CreatGroupWaitingInGameScene() { }

	// RVA: 0x3C28334 Offset: 0x3C28334 VA: 0x3C28334
	public void CreatPostMatchTeamUpCountDown() { }

	// RVA: 0x3C23EC8 Offset: 0x3C23EC8 VA: 0x3C23EC8
	public bool CanShowGroupWaitingViewInFrontEndScene() { }

	// RVA: 0x3C28B70 Offset: 0x3C28B70 VA: 0x3C28B70
	public bool CanShowPostMatchTeamUpInFrontEndScene() { }

	// RVA: 0x3C28F50 Offset: 0x3C28F50 VA: 0x3C28F50
	public bool IsGroupWaitingDragging() { }

	// RVA: 0x3C29064 Offset: 0x3C29064 VA: 0x3C29064
	public bool IsMatchMakingDragging() { }

	// RVA: 0x3C251F8 Offset: 0x3C251F8 VA: 0x3C251F8
	private UILobbyLoadoutController GetLoadoutController() { }

	[CompilerGenerated]
	// RVA: 0x3C29150 Offset: 0x3C29150 VA: 0x3C29150
	private void <OnRestartMatchMaking>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x3C29204 Offset: 0x3C29204 VA: 0x3C29204
	private void <RequestPlay>b__64_0() { }

	[CompilerGenerated]
	// RVA: 0x3C2939C Offset: 0x3C2939C VA: 0x3C2939C
	private void <OnGroupStartNtf>b__65_0() { }

	[CompilerGenerated]
	// RVA: 0x3C29490 Offset: 0x3C29490 VA: 0x3C29490
	private void <ReShowMatchMaking>b__70_0() { }

	[CompilerGenerated]
	// RVA: 0x3C29538 Offset: 0x3C29538 VA: 0x3C29538
	private void <ReShowMatchMaking>b__70_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MentionType // TypeDefIndex: 22711
{

	// Fields
	public int value__; // 0x0
	public const UIMatchMakingManager.MentionType None = 0;
	public const UIMatchMakingManager.MentionType ReachHeroicOrMaster = 1;
	public const UIMatchMakingManager.MentionType ChangeMapMode = 2;
	public const UIMatchMakingManager.MentionType ChangeGameMode = 3;
	public const UIMatchMakingManager.MentionType AddMember = 4;
	public const UIMatchMakingManager.MentionType CreditLow = 5;
	public const UIMatchMakingManager.MentionType RankNotMatch = 6;
	public const UIMatchMakingManager.MentionType AutoGroupTimeOut = 7;
	public const UIMatchMakingManager.MentionType TeammateAlive = 8;
	public const UIMatchMakingManager.MentionType IsReconnect = 9;
	public const UIMatchMakingManager.MentionType BeKicked = 10;
	public const UIMatchMakingManager.MentionType TeammateBeBanMatch = 11;
	public const UIMatchMakingManager.MentionType SelfBeBanMatch = 12;
	public const UIMatchMakingManager.MentionType CSPeakOpenTimeEnd = 13;
	public const UIMatchMakingManager.MentionType JoinedNewGroupInGame = 14;
	public const UIMatchMakingManager.MentionType SeasonCertification = 15;
	public const UIMatchMakingManager.MentionType GameMaster = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDuelState // TypeDefIndex: 22712
{

	// Fields
	public int value__; // 0x0
	public const UIMatchMakingManager.EDuelState CanInvite = 0;
	public const UIMatchMakingManager.EDuelState WaitingResponse = 1;
	public const UIMatchMakingManager.EDuelState TargetRefuse = 2;
	public const UIMatchMakingManager.EDuelState RecieveInvite = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22713
{

	// Fields
	public static readonly UIMatchMakingManager.<>c <>9; // 0x0
	public static Converter<MapModeData, uint> <>9__63_0; // 0x8

	// Methods

	// RVA: 0x3C295EC Offset: 0x3C295EC VA: 0x3C295EC
	private static void .cctor() { }

	// RVA: 0x3C29650 Offset: 0x3C29650 VA: 0x3C29650
	public void .ctor() { }

	// RVA: 0x3C29658 Offset: 0x3C29658 VA: 0x3C29658
	internal uint <StartSoloMatchMaking>b__63_0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 22714
{

	// Fields
	public UIMatchMakingManager <>4__this; // 0x10
	public bool isFriendSpectate; // 0x18
	public bool isFirstGuideMatch; // 0x19

	// Methods

	// RVA: 0x3C29670 Offset: 0x3C29670 VA: 0x3C29670
	public void .ctor() { }

	// RVA: 0x3C29678 Offset: 0x3C29678 VA: 0x3C29678
	internal void <OnStartMatchMaking>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 22715
{

	// Fields
	public UIMatchMakingManager <>4__this; // 0x10
	public bool byClickBtn; // 0x18

	// Methods

	// RVA: 0x3C29770 Offset: 0x3C29770 VA: 0x3C29770
	public void .ctor() { }

	// RVA: 0x3C29778 Offset: 0x3C29778 VA: 0x3C29778
	internal void <RequestReady>b__0() { }
}
