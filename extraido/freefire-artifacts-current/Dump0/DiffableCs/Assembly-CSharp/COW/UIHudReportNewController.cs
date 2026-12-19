// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudReportNewController : UIPopupWindowController, IEasyList // TypeDefIndex: 21912
{

	// Fields
	private UIHudReportNewView m_View; // 0xF0
	private ulong m_ReporteeUserId; // 0xF8
	private string m_ReporteeClientVersion; // 0x100
	private uint m_ReporteeClientType; // 0x108
	private HMGPJFPFGNN m_ReporteePlayerId; // 0x110
	private string m_NickName; // 0x128
	private uint m_HeadPic; // 0x130
	private CandidateReporteeType m_ReporteeType; // 0x134
	private uint m_ReportReason; // 0x138
	private List<UIHudReportMainReasonToggleController> m_MainReasonCtrlList; // 0x140
	private Dictionary<uint, List<UIHudReportSubReasonToggleController>> m_SubReasonCtrlDic; // 0x148
	private Dictionary<uint, List<uint>> m_ReasonDic; // 0x150
	private List<uint> m_SubReason; // 0x158
	private UIToggleButtonGroup m_MainReasonToggleGroup; // 0x160
	private List<CandidateReporteeData> m_ReporteeList; // 0x168
	private ulong m_MatchID; // 0x170
	private bool m_InGame; // 0x178
	private Nullable<ulong> m_HistoryMatchId; // 0x180
	private bool m_IsInLobby; // 0x190
	private UINavigationUtil.UINavigationFrom m_From; // 0x194
	private bool m_IsProfileReport; // 0x198
	private bool m_HideReporteeInfo; // 0x199
	private uint m_GameMode; // 0x19C
	private uint m_MatchMode; // 0x1A0
	private const string PhotoWallDailyReportKeyPrefix = "PhotoWallDailyReport";
	private const string PhotoWallDailyReportCountDayKeyPrefix = "PhotoWallDailyReportCountDay";
	private bool m_CloseHit; // 0x1A4
	private UIModelReport.EReportMethod m_ReportMethod; // 0x1A8
	[CompilerGenerated]
	private Action <OnReportConfirmed>k__BackingField; // 0x1B0

	// Properties
	public bool CloseOnHit { get; set; }
	public Action OnReportConfirmed { get; set; }

	// Methods

	// RVA: 0x384D734 Offset: 0x384D734 VA: 0x384D734
	public bool get_CloseOnHit() { }

	// RVA: 0x384D794 Offset: 0x384D794 VA: 0x384D794
	public void set_CloseOnHit(bool value) { }

	[CompilerGenerated]
	// RVA: 0x384D7F4 Offset: 0x384D7F4 VA: 0x384D7F4
	public Action get_OnReportConfirmed() { }

	[CompilerGenerated]
	// RVA: 0x384D7FC Offset: 0x384D7FC VA: 0x384D7FC
	public void set_OnReportConfirmed(Action value) { }

	// RVA: 0x384D808 Offset: 0x384D808 VA: 0x384D808
	public static ResourceID GetResourceID() { }

	// RVA: 0x384D8BC Offset: 0x384D8BC VA: 0x384D8BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x384DDFC Offset: 0x384DDFC VA: 0x384DDFC Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x384DE78 Offset: 0x384DE78 VA: 0x384DE78
	private IEnumerator InitToggle() { }

	// RVA: 0x384DF54 Offset: 0x384DF54 VA: 0x384DF54
	private void IniteMainToggleGroup() { }

	// RVA: 0x384E3F0 Offset: 0x384E3F0 VA: 0x384E3F0
	private void TryRecoverContent() { }

	// RVA: 0x384E6AC Offset: 0x384E6AC VA: 0x384E6AC
	private UIHudReportMainReasonToggleController OpenNewMainReasonController(ReportReason reason, UIHudReportMainReasonLineController lineCtrl) { }

	// RVA: 0x384EB00 Offset: 0x384EB00 VA: 0x384EB00
	public void SetHistoryMatchId(ulong matchId) { }

	// RVA: 0x384EBC0 Offset: 0x384EBC0 VA: 0x384EBC0
	private UIHudReportSubReasonToggleController OpenNewSubReasonController(ReportType subReason, UIHudReportMainReasonToggleController mainCtrl) { }

	// RVA: 0x384ED28 Offset: 0x384ED28 VA: 0x384ED28
	private string GetReasonString(ReportType subReason) { }

	// RVA: 0x384EFE4 Offset: 0x384EFE4 VA: 0x384EFE4
	private void GetSubReason() { }

	// RVA: 0x384F474 Offset: 0x384F474 VA: 0x384F474
	private void MainReasonToggleSelected(uint mainReason) { }

	// RVA: 0x384F7E0 Offset: 0x384F7E0 VA: 0x384F7E0
	private void InitSubReasonCtrl() { }

	// RVA: 0x384FC10 Offset: 0x384FC10 VA: 0x384FC10
	private void InitPos() { }

	// RVA: 0x384FCA8 Offset: 0x384FCA8 VA: 0x384FCA8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x384FFEC Offset: 0x384FFEC VA: 0x384FFEC
	public void SetEmpty(bool finishedReport = false) { }

	// RVA: 0x38501F4 Offset: 0x38501F4 VA: 0x38501F4
	public void SetUIData(ulong userId, string name, HMGPJFPFGNN playerID, List<CandidateReporteeData> datas, uint gameMode, uint matchMode, uint groupMode, ulong matchID, bool InGame, bool needDeepCloneReporteeData = true, bool hideReporteeInfo = false, UIModelReport.EReportMethod method = 0, bool finishedReportWhenEmpty = false) { }

	// RVA: 0x3851388 Offset: 0x3851388 VA: 0x3851388
	public void SetLobbyUIData(ulong userId, string name, List<CandidateReporteeData> datas, UINavigationUtil.UINavigationFrom from = 0) { }

	// RVA: 0x38516CC Offset: 0x38516CC VA: 0x38516CC
	private void ReportPlayer() { }

	// RVA: 0x3852A98 Offset: 0x3852A98 VA: 0x3852A98
	private bool ShouldBlockPhotoWallDailyReport() { }

	// RVA: 0x3852E8C Offset: 0x3852E8C VA: 0x3852E8C
	private bool IsPhotoWallReportRecordedToday(ulong reporteeUserId) { }

	// RVA: 0x3852DA0 Offset: 0x3852DA0 VA: 0x3852DA0
	private void RecordPhotoWallDailyReport() { }

	// RVA: 0x3852F7C Offset: 0x3852F7C VA: 0x3852F7C
	private string GetPhotoWallDailyReportKey(ulong reporteeUserId) { }

	// RVA: 0x3852B1C Offset: 0x3852B1C VA: 0x3852B1C
	private bool HasReachedPhotoWallDailyReportLimit(PhotoWallReportDesc photoWallDesc) { }

	// RVA: 0x3852C1C Offset: 0x3852C1C VA: 0x3852C1C
	private uint GetPhotoWallDailyReportCountToday() { }

	// RVA: 0x38531E8 Offset: 0x38531E8 VA: 0x38531E8
	private PhotoWallReportInfo GetOrCreateLocalPlayerPhotoWallReportInfo() { }

	// RVA: 0x3853388 Offset: 0x3853388 VA: 0x3853388
	private void SyncPhotoWallDailyReportCountDay(PhotoWallReportInfo reportInfo) { }

	// RVA: 0x38530C0 Offset: 0x38530C0 VA: 0x38530C0
	private void IncrementPhotoWallDailyReportCount() { }

	// RVA: 0x3853518 Offset: 0x3853518 VA: 0x3853518
	private string GetPhotoWallDailyReportCountDayKey() { }

	// RVA: 0x3853630 Offset: 0x3853630 VA: 0x3853630
	private void OnBtnConfirmClick() { }

	// RVA: 0x3853690 Offset: 0x3853690 VA: 0x3853690
	private void OnBtnConfrimFeedback() { }

	// RVA: 0x38536F0 Offset: 0x38536F0 VA: 0x38536F0
	private void HideFeedbackAndShowReport() { }

	// RVA: 0x3853CD4 Offset: 0x3853CD4 VA: 0x3853CD4
	public ulong GetCurrentSelectedReporteeUserId() { }

	// RVA: 0x3853D34 Offset: 0x3853D34 VA: 0x3853D34
	public void OnReporteeItemSelected(UIHudReportNewPlayerItemController selectedItem, CandidateReporteeData data) { }

	// RVA: 0x3851200 Offset: 0x3851200 VA: 0x3851200
	private void SelectReporteeItemByIndex(int index) { }

	// RVA: 0x38506E8 Offset: 0x38506E8 VA: 0x38506E8
	private void InitReasons(uint gameMode, uint matchMode, uint groupMode) { }

	// RVA: 0x3854108 Offset: 0x3854108 VA: 0x3854108
	private uint GetFromType() { }

	// RVA: 0x38541D8 Offset: 0x38541D8 VA: 0x38541D8
	private void OnPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x38542A0 Offset: 0x38542A0 VA: 0x38542A0
	private void OnReportFeedback(ReportFeedbackData ctx) { }

	// RVA: 0x385433C Offset: 0x385433C VA: 0x385433C
	private void ShowSuccessFeedback(ReportFeedbackData data) { }

	// RVA: 0x3854C0C Offset: 0x3854C0C VA: 0x3854C0C
	private void SuccessFeedbackShowProtectComponsation() { }

	// RVA: 0x3854A5C Offset: 0x3854A5C VA: 0x3854A5C
	private void ShowHead(uint headPic) { }

	// RVA: 0x38500AC Offset: 0x38500AC VA: 0x38500AC
	public void ShowFailedFeedback() { }

	// RVA: 0x3854FB8 Offset: 0x3854FB8 VA: 0x3854FB8
	public void ShowCreditAutoReportFeedback() { }

	// RVA: 0x3852C98 Offset: 0x3852C98 VA: 0x3852C98
	private MatchRecordPersonal GetHistoryRecord() { }

	// RVA: 0x3855018 Offset: 0x3855018 VA: 0x3855018 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x38550E0 Offset: 0x38550E0 VA: 0x38550E0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3855240 Offset: 0x3855240 VA: 0x3855240 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x38552B0 Offset: 0x38552B0 VA: 0x38552B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x38554D8 Offset: 0x38554D8 VA: 0x38554D8
	private void <ReportPlayer>b__53_0(HttpErrorCode errCode, object obj) { }

	// RVA: 0x38554DC Offset: 0x38554DC VA: 0x38554DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38554E4 Offset: 0x38554E4 VA: 0x38554E4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38554EC Offset: 0x38554EC VA: 0x38554EC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x38554F4 Offset: 0x38554F4 VA: 0x38554F4
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21908
{

	// Fields
	public static readonly UIHudReportNewController.<>c <>9; // 0x0
	public static Converter<uint, ECreditScore.ReportType> <>9__53_1; // 0x8

	// Methods

	// RVA: 0x38554FC Offset: 0x38554FC VA: 0x38554FC
	private static void .cctor() { }

	// RVA: 0x3855560 Offset: 0x3855560 VA: 0x3855560
	public void .ctor() { }

	// RVA: 0x3855568 Offset: 0x3855568 VA: 0x3855568
	internal ECreditScore.ReportType <ReportPlayer>b__53_1(uint item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 21909
{

	// Fields
	public ulong userId; // 0x10

	// Methods

	// RVA: 0x38506E0 Offset: 0x38506E0 VA: 0x38506E0
	public void .ctor() { }

	// RVA: 0x3855570 Offset: 0x3855570 VA: 0x3855570
	internal bool <SetUIData>b__0(CandidateReporteeData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 21910
{

	// Fields
	public ulong userId; // 0x10

	// Methods

	// RVA: 0x38516C4 Offset: 0x38516C4 VA: 0x38516C4
	public void .ctor() { }

	// RVA: 0x3855594 Offset: 0x3855594 VA: 0x3855594
	internal bool <SetLobbyUIData>b__0(CandidateReporteeData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitToggle>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21911
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReportNewController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x384DF28 Offset: 0x384DF28 VA: 0x384DF28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38555B8 Offset: 0x38555B8 VA: 0x38555B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38555BC Offset: 0x38555BC VA: 0x38555BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3855690 Offset: 0x3855690 VA: 0x3855690 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3855698 Offset: 0x3855698 VA: 0x3855698 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38556D8 Offset: 0x38556D8 VA: 0x38556D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
