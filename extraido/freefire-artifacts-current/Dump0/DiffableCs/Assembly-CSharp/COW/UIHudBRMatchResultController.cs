// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBRMatchResultController : UIHudNormalMatchResultController // TypeDefIndex: 17801
{

	// Fields
	private UIMatchResultWinStreakController m_WinStreakCtrl; // 0x520
	private UIMatchResultWinStreakSpecialController m_WinStreakSpecialCtrl; // 0x528
	private UITipsNormalController m_NewDataPageTipsCtrl; // 0x530
	private UICommonGuideController m_MatchReviewGuideCtrl; // 0x538
	private bool m_IsMatchReviewBubbleVisible; // 0x540
	private UIModelBRMatchReview m_ModelBRMatchReview; // 0x548
	private UIHudAdminAbuseGMBannerController m_AdminAbuseGameMasterBanner; // 0x550
	private AdminAbuseMatchResultData m_AdminAbuseResultData; // 0x558
	private bool m_HasAdminAbuseRewards; // 0x560
	private bool m_IsAdminAbuseShareBubbleClosed; // 0x561

	// Properties
	protected override bool HasMatchResultExtraRightColumn { get; }

	// Methods

	// RVA: 0x244C928 Offset: 0x244C928 VA: 0x244C928 Slot: 136
	protected override bool get_HasMatchResultExtraRightColumn() { }

	// RVA: 0x244C9B0 Offset: 0x244C9B0 VA: 0x244C9B0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x244CA18 Offset: 0x244CA18 VA: 0x244CA18 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x244CB10 Offset: 0x244CB10 VA: 0x244CB10
	private void RefreshAdminAbuseResult() { }

	// RVA: 0x244CF68 Offset: 0x244CF68 VA: 0x244CF68
	private void RefreshAdminAbuseShareBubble() { }

	// RVA: 0x244D0FC Offset: 0x244D0FC VA: 0x244D0FC
	private void RefreshAdminAbuseRewardTitle() { }

	// RVA: 0x244D2A8 Offset: 0x244D2A8 VA: 0x244D2A8 Slot: 138
	protected override void UpdateAnyPlayerHasExtraRightColumnFlag() { }

	// RVA: 0x244D3B8 Offset: 0x244D3B8 VA: 0x244D3B8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x244D474 Offset: 0x244D474 VA: 0x244D474 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x244D4E0 Offset: 0x244D4E0 VA: 0x244D4E0 Slot: 127
	protected override bool CanShowHighlightTips() { }

	// RVA: 0x244D558 Offset: 0x244D558 VA: 0x244D558
	public static ResourceID GetResourceID() { }

	// RVA: 0x244D604 Offset: 0x244D604 VA: 0x244D604 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x244D8E0 Offset: 0x244D8E0 VA: 0x244D8E0
	private void OnAIChatTryShow() { }

	// RVA: 0x244D9CC Offset: 0x244D9CC VA: 0x244D9CC
	private bool ShouldShowMatchReviewButton() { }

	// RVA: 0x244DB94 Offset: 0x244DB94 VA: 0x244DB94
	private ulong GetMatchIdForReview() { }

	// RVA: 0x244DA74 Offset: 0x244DA74 VA: 0x244DA74
	private bool IsBRTutorialTaskMatchForReview() { }

	// RVA: 0x244DC68 Offset: 0x244DC68 VA: 0x244DC68
	private void RefreshMatchReviewButton(bool canShowGuide) { }

	// RVA: 0x244DDE0 Offset: 0x244DDE0 VA: 0x244DDE0
	private void RefreshMatchReviewBubble(bool shouldShowButton, bool canShowGuide) { }

	// RVA: 0x244E370 Offset: 0x244E370 VA: 0x244E370
	private bool CanTriggerMatchReviewBubble() { }

	// RVA: 0x244E71C Offset: 0x244E71C VA: 0x244E71C
	private uint GetMatchReviewGuideDuration() { }

	// RVA: 0x244E4F8 Offset: 0x244E4F8 VA: 0x244E4F8
	private bool HasHigherPriorityGuide() { }

	// RVA: 0x244E7B0 Offset: 0x244E7B0 VA: 0x244E7B0
	private bool ShouldShowBRRankRatingGuide() { }

	// RVA: 0x244DFD8 Offset: 0x244DFD8 VA: 0x244DFD8
	private bool ShouldShowMatchReviewGuide() { }

	// RVA: 0x244E608 Offset: 0x244E608 VA: 0x244E608
	private bool HasHigherPriorityHighlightTips() { }

	// RVA: 0x244E090 Offset: 0x244E090 VA: 0x244E090
	private void ShowMatchReviewGuide() { }

	// RVA: 0x244E8CC Offset: 0x244E8CC VA: 0x244E8CC
	private void CloseMatchReviewGuide() { }

	// RVA: 0x244E9B8 Offset: 0x244E9B8 VA: 0x244E9B8
	private void OnClickMatchReview() { }

	// RVA: 0x244ED98 Offset: 0x244ED98 VA: 0x244ED98 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x244CDC8 Offset: 0x244CDC8 VA: 0x244CDC8
	private void RefreshAdminAbuseTipVisibility() { }

	// RVA: 0x244F9BC Offset: 0x244F9BC VA: 0x244F9BC
	private bool IsShowWinStreakUI() { }

	// RVA: 0x244FABC Offset: 0x244FABC VA: 0x244FABC Slot: 83
	protected override void OnShareBtnClick() { }

	// RVA: 0x244FC8C Offset: 0x244FC8C VA: 0x244FC8C Slot: 140
	protected override bool IsShowReportAndBlockBtn() { }

	// RVA: 0x244FD24 Offset: 0x244FD24 VA: 0x244FD24 Slot: 137
	protected override void UpdateInfoTitles() { }

	// RVA: 0x2450064 Offset: 0x2450064 VA: 0x2450064
	private void SetBRDataTitlePos() { }

	// RVA: 0x2450298 Offset: 0x2450298 VA: 0x2450298 Slot: 123
	protected override int[] GetInfoTypesData() { }

	// RVA: 0x2450350 Offset: 0x2450350 VA: 0x2450350
	private void OnClickTitleInfo2Tip() { }

	// RVA: 0x2450488 Offset: 0x2450488 VA: 0x2450488 Slot: 113
	protected override void OnClickDataPageBtn() { }

	// RVA: 0x244F6FC Offset: 0x244F6FC VA: 0x244F6FC
	private void RefreshDataPageRedPoint() { }

	// RVA: 0x24505D0 Offset: 0x24505D0 VA: 0x24505D0 Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x24507CC Offset: 0x24507CC VA: 0x24507CC Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x24508B4 Offset: 0x24508B4 VA: 0x24508B4 Slot: 80
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2450954 Offset: 0x2450954 VA: 0x2450954
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x245095C Offset: 0x245095C VA: 0x245095C
	private void <OnUIInit>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x2450A5C Offset: 0x2450A5C VA: 0x2450A5C
	private void <ShowMatchReviewGuide>b__35_0() { }

	// RVA: 0x2450A6C Offset: 0x2450A6C VA: 0x2450A6C
	public bool <>iFixBaseProxy_get_HasMatchResultExtraRightColumn() { }

	// RVA: 0x2450A74 Offset: 0x2450A74 VA: 0x2450A74
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2450A7C Offset: 0x2450A7C VA: 0x2450A7C
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x2450A84 Offset: 0x2450A84 VA: 0x2450A84
	public void <>iFixBaseProxy_UpdateAnyPlayerHasExtraRightColumnFlag() { }

	// RVA: 0x2450A8C Offset: 0x2450A8C VA: 0x2450A8C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2450A94 Offset: 0x2450A94 VA: 0x2450A94
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x2450A9C Offset: 0x2450A9C VA: 0x2450A9C
	public bool <>iFixBaseProxy_CanShowHighlightTips() { }

	// RVA: 0x2450AA4 Offset: 0x2450AA4 VA: 0x2450AA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2450AAC Offset: 0x2450AAC VA: 0x2450AAC
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x2450AB4 Offset: 0x2450AB4 VA: 0x2450AB4
	public void <>iFixBaseProxy_OnShareBtnClick() { }

	// RVA: 0x2450ABC Offset: 0x2450ABC VA: 0x2450ABC
	public bool <>iFixBaseProxy_IsShowReportAndBlockBtn() { }

	// RVA: 0x2450AC4 Offset: 0x2450AC4 VA: 0x2450AC4
	public void <>iFixBaseProxy_UpdateInfoTitles() { }

	// RVA: 0x2450ACC Offset: 0x2450ACC VA: 0x2450ACC
	public int[] <>iFixBaseProxy_GetInfoTypesData() { }

	// RVA: 0x2450AD4 Offset: 0x2450AD4 VA: 0x2450AD4
	public void <>iFixBaseProxy_OnClickDataPageBtn() { }

	// RVA: 0x2450ADC Offset: 0x2450ADC VA: 0x2450ADC
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x2450AE4 Offset: 0x2450AE4 VA: 0x2450AE4
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x2450AEC Offset: 0x2450AEC VA: 0x2450AEC
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 17800
{

	// Fields
	public PlayerData player1; // 0x10
	public PlayerData player2; // 0x18

	// Methods

	// RVA: 0x24507C4 Offset: 0x24507C4 VA: 0x24507C4
	public void .ctor() { }

	// RVA: 0x2450AF4 Offset: 0x2450AF4 VA: 0x2450AF4
	internal bool <SortPlayerData>b__0(TeammateStats x) { }

	// RVA: 0x2450B3C Offset: 0x2450B3C VA: 0x2450B3C
	internal bool <SortPlayerData>b__1(TeammateStats x) { }
}
