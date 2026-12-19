// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMatchEndShowTimeController : UIHudMatchEndShowTimeControllerBase // TypeDefIndex: 21645
{

	// Fields
	protected UIHudMatchEndShowTimeViewExt m_View; // 0xD8
	private UIQuickMatchController m_QuickMatchController; // 0xE0
	private UIModelMatch m_ModelMatch; // 0xE8
	private UIMatchMakingManager m_MatchMakingManager; // 0xF0
	private UIHudRankingTipsBubbleController m_RankingTipsCtrl; // 0xF8
	private bool m_NeedOpenCSPeakBriefResult; // 0x100
	private ERatingLevel m_CurrentRatingLevel; // 0x104
	private VisualInstanceHolder m_RatingFXHolder; // 0x108
	private UILadderMatchSeasonCertificationPointsController m_RecentPointsCtrl; // 0x110

	// Methods

	// RVA: 0x36DF11C Offset: 0x36DF11C VA: 0x36DF11C
	public static ResourceID GetResourceID() { }

	// RVA: 0x36DF1C8 Offset: 0x36DF1C8 VA: 0x36DF1C8 Slot: 60
	protected virtual void CreateView() { }

	// RVA: 0x36DF324 Offset: 0x36DF324 VA: 0x36DF324 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36E14E4 Offset: 0x36E14E4 VA: 0x36E14E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36E17C4 Offset: 0x36E17C4 VA: 0x36E17C4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x36E1844 Offset: 0x36E1844 VA: 0x36E1844 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x36E18DC Offset: 0x36E18DC VA: 0x36E18DC Slot: 61
	protected virtual void ShowSkinBooyahView(bool win) { }

	// RVA: 0x36E1CC8 Offset: 0x36E1CC8 VA: 0x36E1CC8
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x36E1DD0 Offset: 0x36E1DD0 VA: 0x36E1DD0 Slot: 62
	protected virtual void OnProcessAnimEvt(string animEvt) { }

	// RVA: 0x36E1E34 Offset: 0x36E1E34 VA: 0x36E1E34 Slot: 63
	protected virtual void FillMatchResultInfo(bool win, int rank = 0) { }

	// RVA: 0x36E25DC Offset: 0x36E25DC VA: 0x36E25DC Slot: 64
	protected virtual void PlayAnimation() { }

	// RVA: 0x36E23FC Offset: 0x36E23FC VA: 0x36E23FC
	private bool NeedHideObserverHud() { }

	// RVA: 0x36E2650 Offset: 0x36E2650 VA: 0x36E2650 Slot: 65
	protected virtual void FillTeamScoreInfo(bool isTeamA, int leftScore, int rightScore, int localFactionID) { }

	// RVA: 0x36E2C38 Offset: 0x36E2C38 VA: 0x36E2C38
	private void UpdateClanShowInfo(int leftScore, int rightScore) { }

	// RVA: 0x36E2B38 Offset: 0x36E2B38 VA: 0x36E2B38
	private void ShowTeamIcon(bool isTeamA) { }

	// RVA: 0x36E1A08 Offset: 0x36E1A08 VA: 0x36E1A08
	private bool NeedShowDefeatedGameMode() { }

	// RVA: 0x36E3468 Offset: 0x36E3468 VA: 0x36E3468
	public void ShowShowResultBtn(bool show) { }

	// RVA: 0x36DFF90 Offset: 0x36DFF90 VA: 0x36DFF90
	public void RefreshShowResultBtn() { }

	// RVA: 0x36E350C Offset: 0x36E350C VA: 0x36E350C
	private void LogClickReturnToMatchResult() { }

	// RVA: 0x36E35E4 Offset: 0x36E35E4 VA: 0x36E35E4
	private void OnPostMatchBtnSmallDropClick() { }

	// RVA: 0x36E3644 Offset: 0x36E3644 VA: 0x36E3644 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x36E0444 Offset: 0x36E0444 VA: 0x36E0444
	private void OnBriefMatchResult() { }

	// RVA: 0x36E383C Offset: 0x36E383C VA: 0x36E383C
	private void RefreshRatingUI() { }

	// RVA: 0x36E38FC Offset: 0x36E38FC VA: 0x36E38FC
	private void RefreshRatingUIInternal(ERatingLevel ratingLevel, float ratingPoint) { }

	// RVA: 0x36E3ED0 Offset: 0x36E3ED0 VA: 0x36E3ED0
	private void RefreshRecentRatingRow() { }

	// RVA: 0x36E4250 Offset: 0x36E4250 VA: 0x36E4250
	private void SetLabelActive(UILabel label, bool active) { }

	// RVA: 0x36E434C Offset: 0x36E434C VA: 0x36E434C
	private void SetSpriteActive(UISprite sprite, bool active) { }

	// RVA: 0x36E4448 Offset: 0x36E4448 VA: 0x36E4448
	private void SetRatingNumText(UILabel label, float ratingPoint) { }

	// RVA: 0x36E49A8 Offset: 0x36E49A8 VA: 0x36E49A8
	public void DebugTestRatingLevel(int level, float ratingPoint) { }

	// RVA: 0x36E4584 Offset: 0x36E4584 VA: 0x36E4584
	private void SetRatingUIFX(ERatingLevel ratingLevel) { }

	// RVA: 0x36E1748 Offset: 0x36E1748 VA: 0x36E1748
	private void ReleaseRatingFX() { }

	// RVA: 0x36E4B88 Offset: 0x36E4B88 VA: 0x36E4B88 Slot: 66
	protected virtual void RefreshCSPeakCon() { }

	// RVA: 0x36E0DC8 Offset: 0x36E0DC8 VA: 0x36E0DC8
	private void SetCSPeakBooyahVFX() { }

	// RVA: 0x36E16C4 Offset: 0x36E16C4 VA: 0x36E16C4
	private void TryReleaseCSPeakBooyahVFX() { }

	// RVA: 0x36E0978 Offset: 0x36E0978 VA: 0x36E0978
	private void OnCSPeakMatchResult() { }

	// RVA: 0x36E4E54 Offset: 0x36E4E54 VA: 0x36E4E54
	private void OpenCSPeakMatchResult(StartMatchmakingContext param) { }

	// RVA: 0x36E4ED8 Offset: 0x36E4ED8 VA: 0x36E4ED8 Slot: 59
	public override void OnHandleInvalidTimeMatch() { }

	// RVA: 0x36E4FB0 Offset: 0x36E4FB0 VA: 0x36E4FB0 Slot: 67
	protected virtual void ShowGroupMedals(List<byte> groupMedals) { }

	// RVA: 0x36E5404 Offset: 0x36E5404 VA: 0x36E5404
	protected UIHUDFeedbackGroupItemController GetFeedBackItem() { }

	// RVA: 0x36E1044 Offset: 0x36E1044 VA: 0x36E1044
	private void RefreshRankingTipsBubble() { }

	// RVA: 0x36E54F8 Offset: 0x36E54F8 VA: 0x36E54F8
	private void OnHideRankingTipsBubble() { }

	// RVA: 0x36E0168 Offset: 0x36E0168 VA: 0x36E0168
	private void UpdateButtonStateByRematchMode() { }

	// RVA: 0x36E55D0 Offset: 0x36E55D0 VA: 0x36E55D0
	private void OnSwitchToPostMatchMode() { }

	// RVA: 0x36E5630 Offset: 0x36E5630 VA: 0x36E5630
	private void OnSwitchToQuickMatchMode() { }

	// RVA: 0x36E5690 Offset: 0x36E5690 VA: 0x36E5690
	public void .ctor() { }

	// RVA: 0x36E5728 Offset: 0x36E5728 VA: 0x36E5728
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36E5730 Offset: 0x36E5730 VA: 0x36E5730
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36E5734 Offset: 0x36E5734 VA: 0x36E5734
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x36E573C Offset: 0x36E573C VA: 0x36E573C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x36E5744 Offset: 0x36E5744 VA: 0x36E5744
	public void <>iFixBaseProxy_OnHandleInvalidTimeMatch() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21644
{

	// Fields
	public static readonly UIHudMatchEndShowTimeController.<>c <>9; // 0x0
	public static Action <>9__29_0; // 0x8
	public static Action <>9__29_1; // 0x10

	// Methods

	// RVA: 0x36E5798 Offset: 0x36E5798 VA: 0x36E5798
	private static void .cctor() { }

	// RVA: 0x36E57FC Offset: 0x36E57FC VA: 0x36E57FC
	public void .ctor() { }

	// RVA: 0x36E5804 Offset: 0x36E5804 VA: 0x36E5804
	internal void <SetControllerCursorEvent>b__29_0() { }

	// RVA: 0x36E585C Offset: 0x36E585C VA: 0x36E585C
	internal void <SetControllerCursorEvent>b__29_1() { }
}
