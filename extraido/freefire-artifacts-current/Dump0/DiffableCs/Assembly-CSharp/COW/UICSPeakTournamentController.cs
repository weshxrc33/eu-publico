// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakTournamentController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17244
{

	// Fields
	private UICSPeakTournamentView m_View; // 0xB0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xB8
	private List<UICSPeakTournamentLevelRewardItemController> m_RewardItemCtrlList; // 0xC0
	private uint m_Level; // 0xC8
	private UICSRankStarIconController m_CSRankStarIconCtrl; // 0xD0
	private UICSRankStarIconController m_BeforeFirstSeasonCSRankStarIconCtrl; // 0xD8
	private GameObject m_SquadRecruitAvailableGO; // 0xE0
	private GameObject m_SquadRecruitCannotGoMatch; // 0xE8
	private bool m_CanShowWeaponGloryBuff; // 0xF0
	private GameObject m_CenterBgVfx; // 0xF8
	private GameObject m_CenterRankVfx; // 0x100
	private GameObject m_CenterRank01Vfx; // 0x108
	private GameObject m_CenterRank02Vfx; // 0x110
	private GameObject m_CenterRank03Vfx; // 0x118
	private uint m_CenterBgTicket; // 0x120
	private uint m_CenterrankTicket; // 0x124
	private uint m_CenterRank01Ticket; // 0x128
	private uint m_CenterRank02Ticket; // 0x12C
	private uint m_CenterRank03Ticket; // 0x130

	// Methods

	// RVA: 0x215E3F4 Offset: 0x215E3F4 VA: 0x215E3F4
	private UIBaseController GetCurParent() { }

	// RVA: 0x215E4E8 Offset: 0x215E4E8 VA: 0x215E4E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x215E59C Offset: 0x215E59C VA: 0x215E59C
	private bool IsShortSeason() { }

	// RVA: 0x215E610 Offset: 0x215E610 VA: 0x215E610
	private bool IsNotShortSeason() { }

	// RVA: 0x215E684 Offset: 0x215E684 VA: 0x215E684
	private bool IsShortSeasonAndNotOpen() { }

	// RVA: 0x215E760 Offset: 0x215E760 VA: 0x215E760 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x215EE30 Offset: 0x215EE30 VA: 0x215EE30 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x215F030 Offset: 0x215F030 VA: 0x215F030 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x215F0E8 Offset: 0x215F0E8 VA: 0x215F0E8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x215F3F0 Offset: 0x215F3F0 VA: 0x215F3F0 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x215F5D8 Offset: 0x215F5D8 VA: 0x215F5D8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x215FA98 Offset: 0x215FA98 VA: 0x215FA98
	private void InitUIData() { }

	// RVA: 0x2162B88 Offset: 0x2162B88 VA: 0x2162B88
	private void InitSquadRecruitAvailable() { }

	// RVA: 0x2162E50 Offset: 0x2162E50 VA: 0x2162E50
	private void InitSeasonLabel(string seasonName, bool squadAvailable = false) { }

	// RVA: 0x215FB90 Offset: 0x215FB90 VA: 0x215FB90
	private void InitTopLeftTitleData() { }

	// RVA: 0x216343C Offset: 0x216343C VA: 0x216343C
	private string GetSeasonOpenTimeLabelText(CSPeakTournamentSeasonInfoDesc seasonInfo) { }

	// RVA: 0x2163048 Offset: 0x2163048 VA: 0x2163048
	private void RefreshSeasonTitleClosedView() { }

	// RVA: 0x21632CC Offset: 0x21632CC VA: 0x21632CC
	private void RefreshSeasonEndCountDownView(ulong endTime) { }

	// RVA: 0x2160188 Offset: 0x2160188 VA: 0x2160188
	private void InitRewardUIData() { }

	// RVA: 0x216067C Offset: 0x216067C VA: 0x216067C
	private void InitCenterCSPeakPointsData() { }

	// RVA: 0x2160BB4 Offset: 0x2160BB4 VA: 0x2160BB4
	private void InitCenterCDN() { }

	// RVA: 0x215F1A8 Offset: 0x215F1A8 VA: 0x215F1A8
	private void InitBGCDN() { }

	// RVA: 0x21635BC Offset: 0x21635BC VA: 0x21635BC
	private void OnRankVfxLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x215EED8 Offset: 0x215EED8 VA: 0x215EED8
	private void CancelAsyncResLoad() { }

	// RVA: 0x21627F8 Offset: 0x21627F8 VA: 0x21627F8
	private void InitCSPeakDisplayCheckBox() { }

	// RVA: 0x2163990 Offset: 0x2163990 VA: 0x2163990
	private void OnSelectBtnChanged() { }

	// RVA: 0x2161C9C Offset: 0x2161C9C VA: 0x2161C9C
	private void InitBottomGoMatchBtn() { }

	// RVA: 0x2163B94 Offset: 0x2163B94 VA: 0x2163B94
	private void RefreshSeasonClosedBottomGoMatchBtn() { }

	// RVA: 0x2163EA0 Offset: 0x2163EA0 VA: 0x2163EA0
	private void RefreshCannotGoMatchCountDownLabel() { }

	// RVA: 0x215F8C8 Offset: 0x215F8C8 VA: 0x215F8C8
	private void InitBottomPeakEnergy() { }

	// RVA: 0x2162874 Offset: 0x2162874 VA: 0x2162874
	private void InitTopRightButtons() { }

	// RVA: 0x21642F8 Offset: 0x21642F8 VA: 0x21642F8
	private void RefreshCommonSeasonTopRightButtons() { }

	// RVA: 0x21640D4 Offset: 0x21640D4 VA: 0x21640D4
	private void RefreshSeasonClosedTopRightButtons() { }

	// RVA: 0x21646B4 Offset: 0x21646B4 VA: 0x21646B4
	private void RefreshWeekLeaderBoardTip() { }

	// RVA: 0x2162A48 Offset: 0x2162A48 VA: 0x2162A48
	private void CheckAndShowShowWebviewToturialBeforeFirstSeason() { }

	// RVA: 0x2164A90 Offset: 0x2164A90 VA: 0x2164A90
	private void OnGoMatchBtnClick() { }

	// RVA: 0x2164F40 Offset: 0x2164F40 VA: 0x2164F40
	private void OnHistoryBtnClick() { }

	// RVA: 0x21650AC Offset: 0x21650AC VA: 0x21650AC
	private void OnTop10LeaderBoardBtnClick() { }

	// RVA: 0x2165254 Offset: 0x2165254 VA: 0x2165254
	private void OnHallOfFameBtnClick() { }

	// RVA: 0x21653A0 Offset: 0x21653A0 VA: 0x21653A0
	private void OnLeaderBoardBtnClick() { }

	// RVA: 0x21657BC Offset: 0x21657BC VA: 0x21657BC
	private void OnHelpBtnClick() { }

	// RVA: 0x21659B0 Offset: 0x21659B0 VA: 0x21659B0
	private void OnShareBtnClick() { }

	// RVA: 0x2165A70 Offset: 0x2165A70 VA: 0x2165A70
	private void OnPeakEnergyHelpBtnClick() { }

	// RVA: 0x2165CC4 Offset: 0x2165CC4 VA: 0x2165CC4
	private void OnViewAllBtnClick() { }

	// RVA: 0x2165E98 Offset: 0x2165E98 VA: 0x2165E98
	private void OnRuleBtnClick() { }

	// RVA: 0x2165FA0 Offset: 0x2165FA0 VA: 0x2165FA0
	private void OnWeaponGloryBtnClick() { }

	// RVA: 0x21660D8 Offset: 0x21660D8 VA: 0x21660D8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21663E4 Offset: 0x21663E4 VA: 0x21663E4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2164514 Offset: 0x2164514 VA: 0x2164514
	public void CheckAndRequestHistoryBtnVisible() { }

	// RVA: 0x2166470 Offset: 0x2166470 VA: 0x2166470
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2166528 Offset: 0x2166528 VA: 0x2166528
	private void <RefreshSeasonEndCountDownView>b__26_0() { }

	[CompilerGenerated]
	// RVA: 0x216652C Offset: 0x216652C VA: 0x216652C
	private void <InitBottomGoMatchBtn>b__45_2() { }

	[CompilerGenerated]
	// RVA: 0x2166574 Offset: 0x2166574 VA: 0x2166574
	private void <InitBottomGoMatchBtn>b__45_0() { }

	[CompilerGenerated]
	// RVA: 0x2166578 Offset: 0x2166578 VA: 0x2166578
	private void <InitBottomGoMatchBtn>b__45_1() { }

	[CompilerGenerated]
	// RVA: 0x216657C Offset: 0x216657C VA: 0x216657C
	private void <RefreshCannotGoMatchCountDownLabel>b__47_0() { }

	// RVA: 0x21665C4 Offset: 0x21665C4 VA: 0x21665C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21665CC Offset: 0x21665CC VA: 0x21665CC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x21665D4 Offset: 0x21665D4 VA: 0x21665D4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x21665DC Offset: 0x21665DC VA: 0x21665DC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x21665E4 Offset: 0x21665E4 VA: 0x21665E4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21665EC Offset: 0x21665EC VA: 0x21665EC
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
