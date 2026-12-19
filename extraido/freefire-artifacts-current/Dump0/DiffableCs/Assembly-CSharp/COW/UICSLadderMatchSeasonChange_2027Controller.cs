// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICSLadderMatchSeasonChange_2027Controller : UIPopupWindowController // TypeDefIndex: 17243
{

	// Fields
	private LadderMatchSeasonChangePopup_2027View m_View; // 0xF0
	private UIModelCSLadderMatch m_LadderModel; // 0xF8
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
	private CSRankingInfo lastSeasonInfo; // 0x118
	private Vector3 m_RankIconOriginScale; // 0x120
	private uint m_DelayCallTid; // 0x12C
	private uint m_PlayRankInDelayTid; // 0x130
	private UIBooyahPassSeasonPopoverController m_BooyahPassCtrl; // 0x138
	private UITwentySevenSeasonYearPopUpController m_SeasonYearPopUpCtrl; // 0x140
	private UIBaseNavigationController m_LadderMatchNavigation; // 0x148

	// Properties
	public bool IsFollowUpDone { get; }

	// Methods

	// RVA: 0x215C324 Offset: 0x215C324 VA: 0x215C324
	public bool get_IsFollowUpDone() { }

	// RVA: 0x215C500 Offset: 0x215C500 VA: 0x215C500
	public static ResourceID GetResourceID() { }

	// RVA: 0x215C5B4 Offset: 0x215C5B4 VA: 0x215C5B4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x215C6DC Offset: 0x215C6DC VA: 0x215C6DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x215CF74 Offset: 0x215CF74 VA: 0x215CF74
	private void Update() { }

	// RVA: 0x215D368 Offset: 0x215D368 VA: 0x215D368 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x215D470 Offset: 0x215D470 VA: 0x215D470 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x215D05C Offset: 0x215D05C VA: 0x215D05C
	private void ShowBooyahPassPopover() { }

	// RVA: 0x215D554 Offset: 0x215D554 VA: 0x215D554
	private void GoToLadderMatch(bool showSeasonYearUpdate) { }

	// RVA: 0x215CD8C Offset: 0x215CD8C VA: 0x215CD8C
	private void ShowNewSeasonInfo() { }

	// RVA: 0x215D8C0 Offset: 0x215D8C0 VA: 0x215D8C0
	private void ShowSeasonRank(uint rank, uint peakRankPos, string label_show, bool currentSeason) { }

	// RVA: 0x215DD44 Offset: 0x215DD44 VA: 0x215DD44
	private void ShowRankSeasonTime(int seasonID) { }

	// RVA: 0x215DEF8 Offset: 0x215DEF8 VA: 0x215DEF8
	private void OnContinueBtnClick() { }

	// RVA: 0x215E1FC Offset: 0x215E1FC VA: 0x215E1FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x215E218 Offset: 0x215E218 VA: 0x215E218
	private void <OnContinueBtnClick>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x215E27C Offset: 0x215E27C VA: 0x215E27C
	private void <OnContinueBtnClick>b__33_1() { }

	// RVA: 0x215E3B4 Offset: 0x215E3B4 VA: 0x215E3B4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x215E3BC Offset: 0x215E3BC VA: 0x215E3BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x215E3C4 Offset: 0x215E3C4 VA: 0x215E3C4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x215E3CC Offset: 0x215E3CC VA: 0x215E3CC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 17242
{

	// Fields
	public UICSLadderMatchSeasonChange_2027Controller <>4__this; // 0x10
	public bool showSeasonYearUpdate; // 0x18

	// Methods

	// RVA: 0x215D54C Offset: 0x215D54C VA: 0x215D54C
	public void .ctor() { }

	// RVA: 0x215E3D4 Offset: 0x215E3D4 VA: 0x215E3D4
	internal void <ShowBooyahPassPopover>b__0() { }
}
