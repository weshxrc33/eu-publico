// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudNormalMatchResultController : UIHudMatchResultBaseController // TypeDefIndex: 17896
{

	// Fields
	protected UIHudNormalMatchResultView m_View; // 0x498
	protected List<TeammateStats> m_TeammateStats; // 0x4A0
	private bool m_HasUpdateTeammates; // 0x4A8
	protected bool m_AnyPlayerHasBadge; // 0x4A9
	private bool mbShowAchievementPreview; // 0x4AA
	private MacthAchievementItem.ReplayMatchAchievementItemData achievementData; // 0x4B0
	private UIQuickMatchController m_QuickMatchController; // 0x4B8
	private UIHUDAIChatParentController m_UIHUDAIChatParentCtrl; // 0x4C0
	private Color m_ButtonBlackColor; // 0x4C8
	private Color m_ButtonWhiteColor; // 0x4D8
	private UICommonGuideController m_CommonGuideCtrl; // 0x4E8
	private UIHudRankingTipsBubbleController m_RankingTipsCtrl; // 0x4F0
	protected bool m_IsShowItemIndex; // 0x4F8
	protected float[] InfoTitleNormalPosX; // 0x500
	protected float[] InfoTitleHasBadgePosX; // 0x508
	protected float[] BRDataTitlePosX; // 0x510
	private UIHudAvatarAttributeBoxController m_AttributeBox; // 0x518

	// Properties
	protected virtual bool HasMatchResultExtraRightColumn { get; }

	// Methods

	// RVA: 0x24BF768 Offset: 0x24BF768 VA: 0x24BF768 Slot: 136
	protected virtual bool get_HasMatchResultExtraRightColumn() { }

	// RVA: 0x24BF7C8 Offset: 0x24BF7C8 VA: 0x24BF7C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24BBEA8 Offset: 0x24BBEA8 VA: 0x24BBEA8
	public void .ctor() { }

	// RVA: 0x24B99FC Offset: 0x24B99FC VA: 0x24B99FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24BFD4C Offset: 0x24BFD4C VA: 0x24BFD4C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x24BFDB0 Offset: 0x24BFDB0 VA: 0x24BFDB0 Slot: 128
	protected override void OnShowAvatarInfoUI() { }

	// RVA: 0x24BFEE0 Offset: 0x24BFEE0 VA: 0x24BFEE0 Slot: 131
	protected override EMatchResultIsWin CheckIsWin(MatchStats stats) { }

	// RVA: 0x24BFF64 Offset: 0x24BFF64 VA: 0x24BFF64 Slot: 124
	protected override void OnChangePageType() { }

	// RVA: 0x24C0274 Offset: 0x24C0274 VA: 0x24C0274
	private void UpdateFakeLikes(uint rank) { }

	[IteratorStateMachine]
	// RVA: 0x24C02E8 Offset: 0x24C02E8 VA: 0x24C02E8
	private IEnumerator DelayCallUpdateBotGameFakeLike(MatchStats stats, List<TeammateStats> teammateList) { }

	// RVA: 0x24C03D8 Offset: 0x24C03D8 VA: 0x24C03D8
	private void UpdateBotGameFakeLike(MatchStats stats, List<TeammateStats> teammateList) { }

	// RVA: 0x24C04EC Offset: 0x24C04EC VA: 0x24C04EC Slot: 137
	protected virtual void UpdateInfoTitles() { }

	// RVA: 0x24C0B20 Offset: 0x24C0B20 VA: 0x24C0B20
	protected void ChangeTitleInfoTxtPos() { }

	// RVA: 0x24C0E24 Offset: 0x24C0E24 VA: 0x24C0E24 Slot: 138
	protected virtual void UpdateAnyPlayerHasExtraRightColumnFlag() { }

	// RVA: 0x24BB238 Offset: 0x24BB238 VA: 0x24BB238 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24C1484 Offset: 0x24C1484 VA: 0x24C1484 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x24C1D4C Offset: 0x24C1D4C VA: 0x24C1D4C Slot: 105
	protected override void ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24BBFDC Offset: 0x24BBFDC VA: 0x24BBFDC Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24C1EE4 Offset: 0x24C1EE4 VA: 0x24C1EE4
	private float GetPlayerRatingPoint(ulong aid) { }

	// RVA: 0x24C2050 Offset: 0x24C2050 VA: 0x24C2050 Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x24C2318 Offset: 0x24C2318 VA: 0x24C2318 Slot: 120
	protected override int SortTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x24C2398 Offset: 0x24C2398 VA: 0x24C2398
	public static int SortNormalMatchTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x24C2564 Offset: 0x24C2564 VA: 0x24C2564 Slot: 121
	protected override bool NeedReSortByTeamIndex() { }

	// RVA: 0x24C0E80 Offset: 0x24C0E80 VA: 0x24C0E80
	protected TeammateStats ConstructSelfTeammateData(MatchStats stats, MatchIncome income) { }

	// RVA: 0x24C2698 Offset: 0x24C2698 VA: 0x24C2698 Slot: 139
	protected virtual UIHudNormalMatchResultItemController BuildPlayerItem(Transform parent, TeammateStats player, bool single) { }

	// RVA: 0x24C1818 Offset: 0x24C1818 VA: 0x24C1818
	private void UpdatePlayerListInfo(List<TeammateStats> players) { }

	// RVA: 0x24C2760 Offset: 0x24C2760 VA: 0x24C2760
	private Transform GetItemTransform(int index) { }

	// RVA: 0x24C2840 Offset: 0x24C2840 VA: 0x24C2840
	private void ShowAvatarAttributeBox(List<uint> showAttributes) { }

	// RVA: 0x24BF874 Offset: 0x24BF874 VA: 0x24BF874
	private void ResetHQPageSwtichIconState() { }

	// RVA: 0x24C2AA0 Offset: 0x24C2AA0 VA: 0x24C2AA0
	private void OnAchievementPreviewCloseCallback() { }

	// RVA: 0x24C2B00 Offset: 0x24C2B00 VA: 0x24C2B00 Slot: 103
	protected override bool CanUpdateCountDown() { }

	// RVA: 0x24BFBE8 Offset: 0x24BFBE8 VA: 0x24BFBE8
	private void ShowReportAndBlockBtn() { }

	// RVA: 0x24C2B78 Offset: 0x24C2B78 VA: 0x24C2B78
	private void ShowBlockGuideTips(UiReportCheatSentContext ctx) { }

	// RVA: 0x24C2D8C Offset: 0x24C2D8C VA: 0x24C2D8C Slot: 110
	protected override bool SaveReplay() { }

	// RVA: 0x24C2E98 Offset: 0x24C2E98 VA: 0x24C2E98 Slot: 140
	protected virtual bool IsShowReportAndBlockBtn() { }

	// RVA: 0x24C2EF4 Offset: 0x24C2EF4 VA: 0x24C2EF4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x24C2F74 Offset: 0x24C2F74 VA: 0x24C2F74 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x24C2FFC Offset: 0x24C2FFC VA: 0x24C2FFC Slot: 108
	protected override void OnClickNextBtn() { }

	// RVA: 0x24C33E4 Offset: 0x24C33E4 VA: 0x24C33E4
	private void OnPostMatchBtnSmallDropClick() { }

	// RVA: 0x24C3524 Offset: 0x24C3524 VA: 0x24C3524
	private void OnClickReportBtn() { }

	// RVA: 0x24C4200 Offset: 0x24C4200 VA: 0x24C4200
	private bool IsReporteeAlreadyReported(ulong matchId, ulong accountId) { }

	// RVA: 0x24C4344 Offset: 0x24C4344 VA: 0x24C4344
	private bool HasAnyPotentialReportees(MatchStats stats) { }

	// RVA: 0x24C4688 Offset: 0x24C4688 VA: 0x24C4688
	private CandidateReporteeData CreateCandidateReporteeData(MatchStats matchStats, string name, ulong accountId, HMGPJFPFGNN playerID, CandidateReporteeType type) { }

	[IDTag(1)]
	// RVA: 0x24C4848 Offset: 0x24C4848 VA: 0x24C4848
	private TeammateStats FindReporteeStats(MatchStats matchStats, ulong accountId) { }

	[IDTag(0)]
	// RVA: 0x24C48FC Offset: 0x24C48FC VA: 0x24C48FC
	private TeammateStats FindReporteeStats(List<TeammateStats> stats, ulong accountId) { }

	// RVA: 0x24C3584 Offset: 0x24C3584 VA: 0x24C3584
	private void OpenNewReportWnd() { }

	// RVA: 0x24C4AB0 Offset: 0x24C4AB0 VA: 0x24C4AB0
	private void OnClickBlockBtn() { }

	// RVA: 0x24C4D88 Offset: 0x24C4D88 VA: 0x24C4D88
	private void OnClickInviteBtn() { }

	// RVA: 0x24C4F34 Offset: 0x24C4F34 VA: 0x24C4F34
	private void OnGroupJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x24C50EC Offset: 0x24C50EC VA: 0x24C50EC
	private void OnGroupLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x24C4F9C Offset: 0x24C4F9C VA: 0x24C4F9C
	private void RefreshInviteBtnVisibility() { }

	// RVA: 0x24C4CB4 Offset: 0x24C4CB4 VA: 0x24C4CB4
	private void SetInviteBtnActive() { }

	// RVA: 0x24C5154 Offset: 0x24C5154 VA: 0x24C5154
	private void ShowQuickMatchGuide() { }

	// RVA: 0x24C549C Offset: 0x24C549C VA: 0x24C549C
	private void OnMatchMakingHide() { }

	// RVA: 0x24C1260 Offset: 0x24C1260 VA: 0x24C1260
	private void ShowGroupMedals(uint[] groupMedals) { }

	// RVA: 0x24C5574 Offset: 0x24C5574 VA: 0x24C5574
	private UIHUDFeedbackGroupItemController GetFeedBackItem() { }

	// RVA: 0x24C5668 Offset: 0x24C5668 VA: 0x24C5668 Slot: 107
	protected override bool IsTrainingTipEntryAnimationState(AnimatorStateInfo state) { }

	// RVA: 0x24C5794 Offset: 0x24C5794 VA: 0x24C5794
	private void OnAnimEvent(string data) { }

	// RVA: 0x24C5984 Offset: 0x24C5984 VA: 0x24C5984
	private void RefreshBRRankRatingGuide() { }

	// RVA: 0x24C0874 Offset: 0x24C0874 VA: 0x24C0874
	protected float GetAllTeamRatingPoint() { }

	// RVA: 0x24C586C Offset: 0x24C586C VA: 0x24C586C
	private void ShowSelfBadgeVFX() { }

	// RVA: 0x24C5CCC Offset: 0x24C5CCC VA: 0x24C5CCC
	private void OnShowFeedbackEndIcon() { }

	// RVA: 0x24C30E4 Offset: 0x24C30E4 VA: 0x24C30E4
	private void RefreshRankingTipsBubble() { }

	// RVA: 0x24C5E60 Offset: 0x24C5E60 VA: 0x24C5E60
	private void OnHideRankingTipsBubble() { }

	// RVA: 0x24C5F38 Offset: 0x24C5F38 VA: 0x24C5F38
	protected void HidePostMatchPlayAgainGuide() { }

	// RVA: 0x24BF9BC Offset: 0x24BF9BC VA: 0x24BF9BC
	private void UpdateButtonStateByRematchMode() { }

	// RVA: 0x24C6094 Offset: 0x24C6094 VA: 0x24C6094
	private void OnSwitchToPostMatchMode() { }

	// RVA: 0x24C60F4 Offset: 0x24C60F4 VA: 0x24C60F4
	private void OnSwitchToQuickMatchMode() { }

	[CompilerGenerated]
	// RVA: 0x24C6154 Offset: 0x24C6154 VA: 0x24C6154
	private void <OnShowDetailUI>b__32_0() { }

	// RVA: 0x24C62E0 Offset: 0x24C62E0 VA: 0x24C62E0
	public void <>iFixBaseProxy_OnClickNextBtn() { }

	// RVA: 0x24C62E8 Offset: 0x24C62E8 VA: 0x24C62E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24C62F0 Offset: 0x24C62F0 VA: 0x24C62F0
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24C62F8 Offset: 0x24C62F8 VA: 0x24C62F8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x24C6300 Offset: 0x24C6300 VA: 0x24C6300
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x24C6308 Offset: 0x24C6308 VA: 0x24C6308
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x24C6310 Offset: 0x24C6310 VA: 0x24C6310
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x24C6318 Offset: 0x24C6318 VA: 0x24C6318
	public void <>iFixBaseProxy_OnShowAvatarInfoUI() { }

	// RVA: 0x24C6320 Offset: 0x24C6320 VA: 0x24C6320
	public EMatchResultIsWin <>iFixBaseProxy_CheckIsWin(MatchStats P0) { }

	// RVA: 0x24C6328 Offset: 0x24C6328 VA: 0x24C6328
	public void <>iFixBaseProxy_OnChangePageType() { }

	// RVA: 0x24C6330 Offset: 0x24C6330 VA: 0x24C6330
	public void <>iFixBaseProxy_ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24C6338 Offset: 0x24C6338 VA: 0x24C6338
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x24C6340 Offset: 0x24C6340 VA: 0x24C6340
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x24C6348 Offset: 0x24C6348 VA: 0x24C6348
	public int <>iFixBaseProxy_SortTeammateData(TeammateStats P0, TeammateStats P1) { }

	// RVA: 0x24C6350 Offset: 0x24C6350 VA: 0x24C6350
	public bool <>iFixBaseProxy_NeedReSortByTeamIndex() { }

	// RVA: 0x24C6358 Offset: 0x24C6358 VA: 0x24C6358
	public bool <>iFixBaseProxy_CanUpdateCountDown() { }

	// RVA: 0x24C6360 Offset: 0x24C6360 VA: 0x24C6360
	public bool <>iFixBaseProxy_SaveReplay() { }

	// RVA: 0x24C6368 Offset: 0x24C6368 VA: 0x24C6368
	public bool <>iFixBaseProxy_IsTrainingTipEntryAnimationState(AnimatorStateInfo P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17892
{

	// Fields
	public static readonly UIHudNormalMatchResultController.<>c <>9; // 0x0
	public static Predicate<TeammateStats> <>9__77_0; // 0x8

	// Methods

	// RVA: 0x24C639C Offset: 0x24C639C VA: 0x24C639C
	private static void .cctor() { }

	// RVA: 0x24C6400 Offset: 0x24C6400 VA: 0x24C6400
	public void .ctor() { }

	// RVA: 0x24C6408 Offset: 0x24C6408 VA: 0x24C6408
	internal bool <GetAllTeamRatingPoint>b__77_0(TeammateStats x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 17893
{

	// Fields
	public ulong aid; // 0x10

	// Methods

	// RVA: 0x24C647C Offset: 0x24C647C VA: 0x24C647C
	public void .ctor() { }

	// RVA: 0x24C6484 Offset: 0x24C6484 VA: 0x24C6484
	internal bool <GetPlayerRatingPoint>b__0(TeammateStats x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 17894
{

	// Fields
	public PlayerData player1; // 0x10
	public PlayerData player2; // 0x18

	// Methods

	// RVA: 0x24C64A8 Offset: 0x24C64A8 VA: 0x24C64A8
	public void .ctor() { }

	// RVA: 0x24C64B0 Offset: 0x24C64B0 VA: 0x24C64B0
	internal bool <SortPlayerData>b__0(TeammateStats x) { }

	// RVA: 0x24C64E0 Offset: 0x24C64E0 VA: 0x24C64E0
	internal bool <SortPlayerData>b__1(TeammateStats x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCallUpdateBotGameFakeLike>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17895
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudNormalMatchResultController <>4__this; // 0x20
	public MatchStats stats; // 0x28
	public List<TeammateStats> teammateList; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24C6510 Offset: 0x24C6510 VA: 0x24C6510
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24C653C Offset: 0x24C653C VA: 0x24C653C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24C6540 Offset: 0x24C6540 VA: 0x24C6540 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24C6614 Offset: 0x24C6614 VA: 0x24C6614 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24C661C Offset: 0x24C661C VA: 0x24C661C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24C665C Offset: 0x24C665C VA: 0x24C665C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
