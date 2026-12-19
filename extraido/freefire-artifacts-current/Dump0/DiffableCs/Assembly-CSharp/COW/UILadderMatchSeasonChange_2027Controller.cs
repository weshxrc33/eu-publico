// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILadderMatchSeasonChange_2027Controller : UIPopupWindowController // TypeDefIndex: 17324
{

	// Fields
	private LadderMatchSeasonChangePopup_2027View m_View; // 0xF0
	private UIModelLadderMatch m_LadderModel; // 0xF8
	private const string NewSeasonInAnim = "UIFX_NewSeasonInfoContainer_In";
	private const string NewSeasonOutAnim = "UIFX_NewSeasonInfoContainer_Out";
	private const string SeasonRankInAnim = "UIFX_SeasonRankContainer_In";
	private const string SeasonRankOutAnim = "UIFX_SeasonRankContainer_Out";
	private const float PeakRankIconScale = 1.4;
	private int btn_click_count; // 0x100
	private bool m_WaitForEnd; // 0x104
	private const float NEEDWAITTIME = 0.5;
	private float m_WaitForEndTime; // 0x108
	private float m_ClickWaitTime; // 0x10C
	private bool m_CanClick; // 0x110
	private RankingInfo lastSeasonInfo; // 0x118
	private Vector3 m_RankIconOriginScale; // 0x120
	private uint m_DelayCallTid; // 0x12C
	private uint m_PlayRankInDelayTid; // 0x130
	private UIBooyahPassSeasonPopoverController m_BooyahPassCtrl; // 0x138
	private UITwentySevenSeasonYearPopUpController m_SeasonYearPopUpCtrl; // 0x140
	private UIBaseNavigationController m_LadderMatchNavigation; // 0x148

	// Properties
	public bool IsFollowUpDone { get; }

	// Methods

	// RVA: 0x21D4534 Offset: 0x21D4534 VA: 0x21D4534
	public bool get_IsFollowUpDone() { }

	// RVA: 0x21D4710 Offset: 0x21D4710 VA: 0x21D4710
	public static ResourceID GetResourceID() { }

	// RVA: 0x21D47C4 Offset: 0x21D47C4 VA: 0x21D47C4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x21D48EC Offset: 0x21D48EC VA: 0x21D48EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21D5178 Offset: 0x21D5178 VA: 0x21D5178
	private void Update() { }

	// RVA: 0x21D556C Offset: 0x21D556C VA: 0x21D556C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x21D5660 Offset: 0x21D5660 VA: 0x21D5660 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x21D5260 Offset: 0x21D5260 VA: 0x21D5260
	private void ShowBooyahPassPopover() { }

	// RVA: 0x21D5770 Offset: 0x21D5770 VA: 0x21D5770
	private void GoToLadderMatch(bool showSeasonYearUpdate) { }

	// RVA: 0x21D4FA4 Offset: 0x21D4FA4 VA: 0x21D4FA4
	private void ShowNewSeasonInfo() { }

	// RVA: 0x21D5AD8 Offset: 0x21D5AD8 VA: 0x21D5AD8
	private void ShowRankSeasonTime(RankingSeasonInfo info) { }

	// RVA: 0x21D5C0C Offset: 0x21D5C0C VA: 0x21D5C0C
	private void ShowSeasonRank(uint rank, uint peakRankPos, string label_show, bool currentSeason) { }

	// RVA: 0x21D612C Offset: 0x21D612C VA: 0x21D612C
	private void OnContinueBtnClick() { }

	// RVA: 0x21D6408 Offset: 0x21D6408 VA: 0x21D6408
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21D6424 Offset: 0x21D6424 VA: 0x21D6424
	private void <OnContinueBtnClick>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x21D6488 Offset: 0x21D6488 VA: 0x21D6488
	private void <OnContinueBtnClick>b__33_1() { }

	// RVA: 0x21D6580 Offset: 0x21D6580 VA: 0x21D6580
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x21D6588 Offset: 0x21D6588 VA: 0x21D6588
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21D6590 Offset: 0x21D6590 VA: 0x21D6590
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x21D6598 Offset: 0x21D6598 VA: 0x21D6598
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 17323
{

	// Fields
	public UILadderMatchSeasonChange_2027Controller <>4__this; // 0x10
	public bool showSeasonYearUpdate; // 0x18

	// Methods

	// RVA: 0x21D5768 Offset: 0x21D5768 VA: 0x21D5768
	public void .ctor() { }

	// RVA: 0x21D65A0 Offset: 0x21D65A0 VA: 0x21D65A0
	internal void <ShowBooyahPassPopover>b__0() { }
}
