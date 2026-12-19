// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudObserverProfileController : UIBaseController // TypeDefIndex: 21742
{

	// Fields
	private UIHudObserverProfileView m_View; // 0xB0
	private UIBaseProfileInfoController m_Profile; // 0xB8
	private HMGPJFPFGNN m_TargetPlayerID; // 0xC0
	private ulong m_TargetUserID; // 0xD8
	private string m_LockRegion; // 0xE0
	private string m_TargetPlayerName; // 0xE8
	private UITimeLabelHelper m_TimeHelper; // 0xF0
	private bool m_ShowReviveCountDown; // 0xF8
	private bool m_ShowingRevive; // 0xF9
	private bool m_ShowingBackBtn; // 0xFA
	private bool m_ShowingQuickMatch; // 0xFB
	private Vector3 m_oriOBDropButtonPosition; // 0xFC
	private Vector3 m_OBDropButtonPosition; // 0x108
	private TweenAlpha tweenAlpha; // 0x118
	private TweenPosition tweenPosition; // 0x120
	private EventDelegate m_Delegate; // 0x128
	private bool m_HaveSetFateRandomRevive; // 0x130
	private List<uint> m_OpenQuickGameModeList; // 0x138
	private UIQuickMatchController m_QuickMatchController; // 0x140
	private UIQuickMatchController m_QuickMatchBigController; // 0x148
	private bool m_NeedMoveUpSwitch; // 0x150
	private bool m_HasMoveUpSwitch; // 0x151
	private UIModelMatch m_ModelMatch; // 0x158
	private bool m_NeedFirstShowGift; // 0x160
	private UIMatchMakingManager m_MatchMakingManager; // 0x168
	private UIModelFriendObserve m_ModelFriendObserver; // 0x170
	private UIModelRankingTips m_ModelRankingTips; // 0x178
	private bool m_IsFriendObserver; // 0x180
	private bool m_IsTargetFriend; // 0x181
	private bool m_IsTrackTeammateFriend; // 0x182
	private bool m_IsUseCustomReviveRoot; // 0x183
	private UIHudCabinWaitingWishController m_HudCabinWaitingWishController; // 0x188
	private UIHudObserverInteractionController m_ObserverInterCtrl; // 0x190
	private UIHudRankingTipsBubbleController m_RankingTipsCtrl; // 0x198
	private bool m_DelayCreateQuickMatch; // 0x1A0
	private bool m_NeedShowAskRevive; // 0x1A1
	private bool m_ShowingAskRevive; // 0x1A2
	private bool m_IsTargetTeammate; // 0x1A3
	private bool m_TrainingGameEnableAutoRevive; // 0x1A4
	private bool m_AutoReviveHasChangeTopContentHeight; // 0x1A5
	private bool m_AutoReviveHasChangeSwitchObserverHeight; // 0x1A6
	private bool m_IsBooyahPostInit; // 0x1A7
	private VisualInstanceHolder m_RatingFXHolder; // 0x1A8
	private ERatingLevel m_CurrentRatingLevel; // 0x1B0
	private UILadderMatchSeasonCertificationPointsController m_RecentPointsCtrl; // 0x1B8
	private bool m_HasNotiGSAutoRevive; // 0x1C0

	// Properties
	protected override bool DelayRefreshVisibilityOneFrame { get; }

	// Methods

	// RVA: 0x374BE04 Offset: 0x374BE04 VA: 0x374BE04
	private void OnEnable() { }

	// RVA: 0x374BE94 Offset: 0x374BE94 VA: 0x374BE94
	public static ResourceID GetResourceID() { }

	// RVA: 0x374BF40 Offset: 0x374BF40 VA: 0x374BF40 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x374E080 Offset: 0x374E080 VA: 0x374E080 Slot: 44
	protected override bool get_DelayRefreshVisibilityOneFrame() { }

	// RVA: 0x374E13C Offset: 0x374E13C VA: 0x374E13C
	private void ShowReviveSelectUI(int totalPendingTime) { }

	// RVA: 0x374E328 Offset: 0x374E328 VA: 0x374E328 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x375093C Offset: 0x375093C VA: 0x375093C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3750D4C Offset: 0x3750D4C VA: 0x3750D4C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x374C604 Offset: 0x374C604 VA: 0x374C604
	private void RefreshSomeUIVisable() { }

	// RVA: 0x3750DCC Offset: 0x3750DCC VA: 0x3750DCC
	public void UpdateInteractionCD() { }

	// RVA: 0x3750EB0 Offset: 0x3750EB0 VA: 0x3750EB0
	public void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3752708 Offset: 0x3752708 VA: 0x3752708
	private void OnGulagRefreshObserverReviveUI() { }

	// RVA: 0x3751DAC Offset: 0x3751DAC VA: 0x3751DAC
	private void PlayReviveCountDownAnimation() { }

	// RVA: 0x3750378 Offset: 0x3750378 VA: 0x3750378
	private void InitObserverInteraction() { }

	// RVA: 0x37518C4 Offset: 0x37518C4 VA: 0x37518C4
	private void SetFateRandomCanRevive(NPMINAPLOCJ game, int secs) { }

	// RVA: 0x3752B18 Offset: 0x3752B18 VA: 0x3752B18
	private void OnDropClick() { }

	// RVA: 0x3752D44 Offset: 0x3752D44 VA: 0x3752D44
	private void OnPostMatchBtnSmallDropClick() { }

	// RVA: 0x3752DA4 Offset: 0x3752DA4 VA: 0x3752DA4
	private void onReportClick() { }

	// RVA: 0x3752F08 Offset: 0x3752F08 VA: 0x3752F08
	private void OnReviveClick() { }

	// RVA: 0x3753098 Offset: 0x3753098 VA: 0x3753098
	private void BuySoloRevive() { }

	// RVA: 0x37501D8 Offset: 0x37501D8 VA: 0x37501D8
	private bool HasClientAutoSelfReviveChance() { }

	// RVA: 0x3753160 Offset: 0x3753160 VA: 0x3753160
	public void OnOpenReviveUI(UiPveOpenReviveUiContext ctx) { }

	// RVA: 0x3751EE0 Offset: 0x3751EE0 VA: 0x3751EE0
	private void StartReviveCountDown() { }

	// RVA: 0x37534D8 Offset: 0x37534D8 VA: 0x37534D8
	private void OnCountDownFinished() { }

	// RVA: 0x3753684 Offset: 0x3753684 VA: 0x3753684
	private void OnReviveDelayStart() { }

	// RVA: 0x37538A4 Offset: 0x37538A4 VA: 0x37538A4
	private void OnReviveDelayFinished() { }

	// RVA: 0x375394C Offset: 0x375394C VA: 0x375394C
	private void OnObserverInfoListVisibleChanged(bool flag) { }

	// RVA: 0x3753AB4 Offset: 0x3753AB4 VA: 0x3753AB4
	private void OnAdminAbusePanelVisibleChanged(bool visible) { }

	// RVA: 0x3753A1C Offset: 0x3753A1C VA: 0x3753A1C
	private void RefreshObserverProfileVisibility(bool visible) { }

	// RVA: 0x3753B84 Offset: 0x3753B84 VA: 0x3753B84
	private void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x3753C0C Offset: 0x3753C0C VA: 0x3753C0C
	private void OnWishListNodeClick() { }

	// RVA: 0x3749ED0 Offset: 0x3749ED0 VA: 0x3749ED0
	public void WishListHide() { }

	// RVA: 0x3753F90 Offset: 0x3753F90 VA: 0x3753F90
	private void OnMatchEnd() { }

	// RVA: 0x3754018 Offset: 0x3754018 VA: 0x3754018
	private void OnFateRandomRevivePosSync(FaterandomRevivePosSyncLocalplayerContext ctx) { }

	// RVA: 0x3754374 Offset: 0x3754374 VA: 0x3754374
	private void OnQuitRevive(uint playerId) { }

	// RVA: 0x374D284 Offset: 0x374D284 VA: 0x374D284
	private void RefreshQuickNextBtn() { }

	// RVA: 0x37545E0 Offset: 0x37545E0 VA: 0x37545E0
	private void SetRankingTipsBubble() { }

	// RVA: 0x374FCD4 Offset: 0x374FCD4 VA: 0x374FCD4
	private void ParseOpenQuickMatchGameModeList() { }

	// RVA: 0x37548A4 Offset: 0x37548A4 VA: 0x37548A4
	public void SetMoveUpSwitch() { }

	// RVA: 0x37549B4 Offset: 0x37549B4 VA: 0x37549B4
	private void OnBooyahPostInit() { }

	// RVA: 0x37508A0 Offset: 0x37508A0 VA: 0x37508A0
	public void SwitchCustomReviveType(bool isUseCustomRevive) { }

	// RVA: 0x3754BC8 Offset: 0x3754BC8 VA: 0x3754BC8
	public UIBaseController OpenCommonRevivePanle(Type uiType) { }

	// RVA: 0x3754CA0 Offset: 0x3754CA0 VA: 0x3754CA0 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x374D83C Offset: 0x374D83C VA: 0x374D83C
	private void OnBriefMatchResult() { }

	// RVA: 0x3754E98 Offset: 0x3754E98 VA: 0x3754E98
	private void RefreshRatingUI() { }

	// RVA: 0x3755700 Offset: 0x3755700 VA: 0x3755700
	private void RefreshRecentRatingRow() { }

	// RVA: 0x375529C Offset: 0x375529C VA: 0x375529C
	private void SetRatingUIFX(ERatingLevel ratingLevel) { }

	// RVA: 0x3755A24 Offset: 0x3755A24 VA: 0x3755A24
	private void OnRatingFXCreated(GameObject obj) { }

	// RVA: 0x3750CC8 Offset: 0x3750CC8 VA: 0x3750CC8
	private void ReleaseRatingFX() { }

	// RVA: 0x3755C10 Offset: 0x3755C10 VA: 0x3755C10
	private void OnExpandKillDetail(bool state) { }

	// RVA: 0x374C9D8 Offset: 0x374C9D8 VA: 0x374C9D8
	private void SetBottomBtnState() { }

	// RVA: 0x37524FC Offset: 0x37524FC VA: 0x37524FC
	private void RefreshCanAskReviveState() { }

	// RVA: 0x3755F6C Offset: 0x3755F6C VA: 0x3755F6C
	private void OnSafeZoneStageIdChanged() { }

	// RVA: 0x3755CB4 Offset: 0x3755CB4 VA: 0x3755CB4
	private void RefreshAskReviveButtonState() { }

	// RVA: 0x3755FD4 Offset: 0x3755FD4 VA: 0x3755FD4
	private void OnAskReviveCountDownFinished() { }

	// RVA: 0x375602C Offset: 0x375602C VA: 0x375602C
	private void OnClickAskReviveButton() { }

	// RVA: 0x37569A4 Offset: 0x37569A4 VA: 0x37569A4
	private bool TryHandleReviveBoxAskRevive(LPLGGKDIGIF levelObjectMgr, HMGPJFPFGNN askRevivePlayerID) { }

	// RVA: 0x3756B20 Offset: 0x3756B20 VA: 0x3756B20
	private void SendAskReviveQuickChatAndResetCD() { }

	// RVA: 0x374FF14 Offset: 0x374FF14 VA: 0x374FF14
	private void SetDropButtonActive(bool actived) { }

	// RVA: 0x3756CE4 Offset: 0x3756CE4 VA: 0x3756CE4
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x375056C Offset: 0x375056C VA: 0x375056C
	private void UpdateButtonStateByRematchMode(bool forceQuickMatchMode = false) { }

	// RVA: 0x3756DBC Offset: 0x3756DBC VA: 0x3756DBC
	private void OnSwitchToPostMatchMode() { }

	// RVA: 0x3756E20 Offset: 0x3756E20 VA: 0x3756E20
	private void OnSwitchToQuickMatchMode() { }

	// RVA: 0x374DE0C Offset: 0x374DE0C VA: 0x374DE0C
	private void MoveUpTopContentByAutoReviveBtn(bool isReset = false) { }

	// RVA: 0x3756E84 Offset: 0x3756E84 VA: 0x3756E84
	private void OnClickTrainingGameAutoReviveButton() { }

	// RVA: 0x37529BC Offset: 0x37529BC VA: 0x37529BC
	private void CancelAutoReviveCountDown() { }

	// RVA: 0x374DD1C Offset: 0x374DD1C VA: 0x374DD1C
	private bool IsTrainingGameEnableAutoRevive() { }

	// RVA: 0x3756FF8 Offset: 0x3756FF8 VA: 0x3756FF8
	private void OnCancelAutoRevive() { }

	// RVA: 0x3756F0C Offset: 0x3756F0C VA: 0x3756F0C
	private void NotifyGSAutoRevive() { }

	// RVA: 0x3751BE0 Offset: 0x3751BE0 VA: 0x3751BE0
	private bool IsPlayerInGulagRevive() { }

	// RVA: 0x3757078 Offset: 0x3757078 VA: 0x3757078
	public void .ctor() { }

	// RVA: 0x3757140 Offset: 0x3757140 VA: 0x3757140
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3757148 Offset: 0x3757148 VA: 0x3757148
	public bool <>iFixBaseProxy_get_DelayRefreshVisibilityOneFrame() { }

	// RVA: 0x3757150 Offset: 0x3757150 VA: 0x3757150
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3757158 Offset: 0x3757158 VA: 0x3757158
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3757160 Offset: 0x3757160 VA: 0x3757160
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21741
{

	// Fields
	public static readonly UIHudObserverProfileController.<>c <>9; // 0x0
	public static Action <>9__88_0; // 0x8
	public static Action <>9__88_1; // 0x10

	// Methods

	// RVA: 0x37724C8 Offset: 0x37724C8 VA: 0x37724C8
	private static void .cctor() { }

	// RVA: 0x377252C Offset: 0x377252C VA: 0x377252C
	public void .ctor() { }

	// RVA: 0x3772534 Offset: 0x3772534 VA: 0x3772534
	internal void <SetControllerCursorEvent>b__88_0() { }

	// RVA: 0x377258C Offset: 0x377258C VA: 0x377258C
	internal void <SetControllerCursorEvent>b__88_1() { }
}
