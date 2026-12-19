// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIProfileHistoryNodeController : UIBaseController, IEasyList // TypeDefIndex: 23119
{

	// Fields
	private MatchRecordPersonal m_MatchRecordData; // 0xB0
	private UIModelHuntingGround m_ModelHuntingGround; // 0xB8
	private UIModelProfile m_Model; // 0xC0
	private UIModelMatch m_ModelMatch; // 0xC8
	private UIModelAdminAbuse m_ModelAdminAbuse; // 0xD0
	private UIProfileHistoryNodeView m_View; // 0xD8
	private MatchRecordPersonal m_MatchData; // 0xE0
	private List<uint> m_GameModeListShowKDRatio; // 0xE8
	private List<UIHistoryTeammateController> m_HistoryTeammate; // 0xF0
	private ulong m_UserAccountId; // 0xF8
	private ulong m_ClickReplayMatchID; // 0x100
	private List<MacthAchievementItem> mlistMacthAchievementItems; // 0x108
	private UIProfileController m_Profile; // 0x110

	// Properties
	private UIProfileController Profile { get; }

	// Methods

	// RVA: 0x3E17E64 Offset: 0x3E17E64 VA: 0x3E17E64
	private UIProfileController get_Profile() { }

	// RVA: 0x3E18004 Offset: 0x3E18004 VA: 0x3E18004
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E180B0 Offset: 0x3E180B0 VA: 0x3E180B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E187BC Offset: 0x3E187BC VA: 0x3E187BC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3E18980 Offset: 0x3E18980 VA: 0x3E18980
	private void OnHistoryDetailClick() { }

	// RVA: 0x3E189EC Offset: 0x3E189EC VA: 0x3E189EC
	private void OnRankRatingTipClick() { }

	// RVA: 0x3E18CB4 Offset: 0x3E18CB4 VA: 0x3E18CB4
	private void OnHighlightBtnClick() { }

	// RVA: 0x3E18DC0 Offset: 0x3E18DC0 VA: 0x3E18DC0 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3E18F1C Offset: 0x3E18F1C VA: 0x3E18F1C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3E190D0 Offset: 0x3E190D0 VA: 0x3E190D0
	public Transform GetLeftNode() { }

	// RVA: 0x3E19138 Offset: 0x3E19138 VA: 0x3E19138
	private void OnProfileNodeHistoryShare() { }

	// RVA: 0x3E191AC Offset: 0x3E191AC VA: 0x3E191AC
	private void SendShareBtnClickLog() { }

	// RVA: 0x3E192F4 Offset: 0x3E192F4 VA: 0x3E192F4
	public void ShowHistoryRecord() { }

	// RVA: 0x3E19A04 Offset: 0x3E19A04 VA: 0x3E19A04
	private void OnReplayRecordClick(ulong matchID) { }

	// RVA: 0x3E19C5C Offset: 0x3E19C5C VA: 0x3E19C5C
	private void OnHistoryRecordClick(MatchRecordPersonal ctx) { }

	// RVA: 0x3E1DF58 Offset: 0x3E1DF58 VA: 0x3E1DF58
	private void SetUGCHistoryData(MatchRecordPersonal record) { }

	// RVA: 0x3E1ED28 Offset: 0x3E1ED28 VA: 0x3E1ED28
	private void SetUGCCustomHistroyDataItem(UGCPlayerStats selfStats, MatchRecordPersonal matchRecordData) { }

	// RVA: 0x3E1E428 Offset: 0x3E1E428 VA: 0x3E1E428
	private void SetUGCHistoryDataItem(int index, UILabel label, UILabel value, int[] scoreType, int[] score, int ugcTemplateId) { }

	// RVA: 0x3E1E614 Offset: 0x3E1E614 VA: 0x3E1E614
	private void SetUGCHistoryTeammatesData(UGCMatchStats stats) { }

	// RVA: 0x3E1D2F8 Offset: 0x3E1D2F8 VA: 0x3E1D2F8
	private void SetMatchAchievement(MatchStats stats) { }

	// RVA: 0x3E1EA34 Offset: 0x3E1EA34 VA: 0x3E1EA34
	private void RefreshHighLightSavedBtnState() { }

	// RVA: 0x3E1F6E8 Offset: 0x3E1F6E8 VA: 0x3E1F6E8
	private void OnHighlightSavedRefresh(ulong matchId) { }

	// RVA: 0x3E1F9DC Offset: 0x3E1F9DC VA: 0x3E1F9DC
	private void OnHighLightSavedBtnClick() { }

	// RVA: 0x3E1D1F0 Offset: 0x3E1D1F0 VA: 0x3E1D1F0
	private bool IsClanWar(uint matchMode, uint gameMode) { }

	// RVA: 0x3E1E380 Offset: 0x3E1E380 VA: 0x3E1E380
	private bool ShowKDRatio(uint gameMode) { }

	// RVA: 0x3E1E16C Offset: 0x3E1E16C VA: 0x3E1E16C
	private void RefreshRatingMedalState(ERanking.RankingMedalType medalType) { }

	// RVA: 0x3E1FB14 Offset: 0x3E1FB14 VA: 0x3E1FB14 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E1FBF4 Offset: 0x3E1FBF4 VA: 0x3E1FBF4 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E1FC64 Offset: 0x3E1FC64 VA: 0x3E1FC64
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E208B0 Offset: 0x3E208B0 VA: 0x3E208B0
	private bool <ShowHistoryRecord>b__26_2(MatchRecordPersonal v) { }

	// RVA: 0x3E208D4 Offset: 0x3E208D4 VA: 0x3E208D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E208DC Offset: 0x3E208DC VA: 0x3E208DC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3E208E4 Offset: 0x3E208E4 VA: 0x3E208E4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3E208EC Offset: 0x3E208EC VA: 0x3E208EC
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23118
{

	// Fields
	public static readonly UIProfileHistoryNodeController.<>c <>9; // 0x0
	public static Predicate<MatchRecordPersonal> <>9__26_0; // 0x8
	public static Predicate<MatchRecordPersonal> <>9__26_1; // 0x10
	public static Predicate<TeammateStats> <>9__28_0; // 0x18
	public static Comparison<MacthAchievementItem.ReplayFeedbackItemData> <>9__33_0; // 0x20

	// Methods

	// RVA: 0x3E208F4 Offset: 0x3E208F4 VA: 0x3E208F4
	private static void .cctor() { }

	// RVA: 0x3E20958 Offset: 0x3E20958 VA: 0x3E20958
	public void .ctor() { }

	// RVA: 0x3E20960 Offset: 0x3E20960 VA: 0x3E20960
	internal bool <ShowHistoryRecord>b__26_0(MatchRecordPersonal item) { }

	// RVA: 0x3E20980 Offset: 0x3E20980 VA: 0x3E20980
	internal bool <ShowHistoryRecord>b__26_1(MatchRecordPersonal item) { }

	// RVA: 0x3E209A0 Offset: 0x3E209A0 VA: 0x3E209A0
	internal bool <OnHistoryRecordClick>b__28_0(TeammateStats x) { }

	// RVA: 0x3E20A14 Offset: 0x3E20A14 VA: 0x3E20A14
	internal int <SetMatchAchievement>b__33_0(MacthAchievementItem.ReplayFeedbackItemData a, MacthAchievementItem.ReplayFeedbackItemData b) { }
}
