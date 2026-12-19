// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudReportController : UIPopupWindowController // TypeDefIndex: 21903
{

	// Fields
	private UIHudReportView m_View; // 0xF0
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
	private Vector3 m_BeginPosOfScrollView; // 0x168
	private UIPopMenuSmallControler m_PopMenu; // 0x178
	private List<PopMenuData> m_PopMenuList; // 0x180
	private List<UIHudReporteeItemController> m_ReporteeItemControllerList; // 0x188
	private List<CandidateReporteeData> m_ReporteeList; // 0x190
	private ulong m_MatchID; // 0x198
	private bool m_InGame; // 0x1A0
	private Nullable<ulong> m_HistoryMatchId; // 0x1A8
	private bool m_IsInLobby; // 0x1B8
	private UINavigationUtil.UINavigationFrom m_From; // 0x1BC
	private bool m_IsProfileReport; // 0x1C0
	private bool m_HideReporteeInfo; // 0x1C1
	private uint m_GameMode; // 0x1C4
	private ClanInfo m_ClanInfo; // 0x1C8
	private uint m_MatchMode; // 0x1D0
	private uint m_ReportTargetType; // 0x1D4
	private bool m_CloseHit; // 0x1D8
	private UIModelReport.EReportMethod m_ReportMethod; // 0x1DC
	private const string ClanReportedTargetsKey = "ClanReportedTargetsKey";

	// Properties
	public bool CloseOnHit { get; set; }

	// Methods

	// RVA: 0x3844CD4 Offset: 0x3844CD4 VA: 0x3844CD4
	public bool get_CloseOnHit() { }

	// RVA: 0x3844D34 Offset: 0x3844D34 VA: 0x3844D34
	public void set_CloseOnHit(bool value) { }

	// RVA: 0x3844D9C Offset: 0x3844D9C VA: 0x3844D9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3844E48 Offset: 0x3844E48 VA: 0x3844E48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38453D0 Offset: 0x38453D0 VA: 0x38453D0 Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x384544C Offset: 0x384544C VA: 0x384544C
	private IEnumerator InitToggle() { }

	// RVA: 0x3845528 Offset: 0x3845528 VA: 0x3845528
	private void IniteMainToggleGroup() { }

	// RVA: 0x3845C98 Offset: 0x3845C98 VA: 0x3845C98
	private void TryRecoverContent() { }

	// RVA: 0x3845FC8 Offset: 0x3845FC8 VA: 0x3845FC8
	private UIHudReportMainReasonToggleController OpenNewMainReasonController(ReportReason reason, UIHudReportMainReasonLineController lineCtrl) { }

	// RVA: 0x38465C4 Offset: 0x38465C4 VA: 0x38465C4
	public void SetHistoryMatchId(ulong matchId) { }

	// RVA: 0x3846688 Offset: 0x3846688 VA: 0x3846688
	private UIHudReportSubReasonToggleController OpenNewSubReasonController(ReportType subReason, UIHudReportMainReasonToggleController mainCtrl) { }

	// RVA: 0x38467F0 Offset: 0x38467F0 VA: 0x38467F0
	private string GetReasonString(ReportType subReason) { }

	// RVA: 0x3846C18 Offset: 0x3846C18 VA: 0x3846C18
	private void GetSubReason() { }

	// RVA: 0x3847164 Offset: 0x3847164 VA: 0x3847164
	private void MainReasonToggleSelected(uint mainReason) { }

	// RVA: 0x3847574 Offset: 0x3847574 VA: 0x3847574
	private void InitSubReasonCtrl() { }

	// RVA: 0x3847B38 Offset: 0x3847B38 VA: 0x3847B38
	private void InitPos() { }

	// RVA: 0x3847CF0 Offset: 0x3847CF0 VA: 0x3847CF0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38480A4 Offset: 0x38480A4 VA: 0x38480A4
	public void SetLobbyUIData(ulong userId, string name, List<CandidateReporteeData> datas, UINavigationUtil.UINavigationFrom from = 0) { }

	// RVA: 0x3849548 Offset: 0x3849548 VA: 0x3849548
	public void SetLobbyGuildUIData(ClanInfo clanInfo, UINavigationUtil.UINavigationFrom from = 0) { }

	// RVA: 0x38495FC Offset: 0x38495FC VA: 0x38495FC
	private void ReportPlayer() { }

	// RVA: 0x384A70C Offset: 0x384A70C VA: 0x384A70C
	private void ReportClan() { }

	// RVA: 0x384AB50 Offset: 0x384AB50 VA: 0x384AB50
	private void OnBtnConfirmClick() { }

	// RVA: 0x384ABC8 Offset: 0x384ABC8 VA: 0x384ABC8
	private void OnBtnConfrimFeedback() { }

	// RVA: 0x384AC2C Offset: 0x384AC2C VA: 0x384AC2C
	private void OnBtnCancelClick() { }

	// RVA: 0x384835C Offset: 0x384835C VA: 0x384835C
	private void InitReasons(uint gameMode, uint matchMode, uint groupMode) { }

	// RVA: 0x3849178 Offset: 0x3849178 VA: 0x3849178
	private void GenerateReporteeItemList() { }

	// RVA: 0x384B3FC Offset: 0x384B3FC VA: 0x384B3FC
	private void UpdateUIData(object data) { }

	// RVA: 0x384AC90 Offset: 0x384AC90 VA: 0x384AC90
	private uint GetFromType() { }

	// RVA: 0x384B664 Offset: 0x384B664 VA: 0x384B664
	private void OnPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x384B72C Offset: 0x384B72C VA: 0x384B72C
	private void OnReportFeedback(ReportFeedbackData ctx) { }

	// RVA: 0x384B7C8 Offset: 0x384B7C8 VA: 0x384B7C8
	private void ShowSuccessFeedback(ReportFeedbackData data) { }

	// RVA: 0x384C098 Offset: 0x384C098 VA: 0x384C098
	private void SuccessFeedbackShowProtectComponsation() { }

	// RVA: 0x384BEE8 Offset: 0x384BEE8 VA: 0x384BEE8
	private void ShowHead(uint headPic) { }

	// RVA: 0x384A5BC Offset: 0x384A5BC VA: 0x384A5BC
	public void ShowFailedFeedback() { }

	// RVA: 0x384C444 Offset: 0x384C444 VA: 0x384C444
	public void ShowCreditAutoReportFeedback() { }

	// RVA: 0x384A4B4 Offset: 0x384A4B4 VA: 0x384A4B4
	private MatchRecordPersonal GetHistoryRecord() { }

	// RVA: 0x384C594 Offset: 0x384C594 VA: 0x384C594 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x384C65C Offset: 0x384C65C VA: 0x384C65C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x384C91C Offset: 0x384C91C VA: 0x384C91C
	private void <ReportPlayer>b__52_0(HttpErrorCode errCode, object obj) { }

	// RVA: 0x384C920 Offset: 0x384C920 VA: 0x384C920
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x384C928 Offset: 0x384C928 VA: 0x384C928
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x384C930 Offset: 0x384C930 VA: 0x384C930
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x384C938 Offset: 0x384C938 VA: 0x384C938
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21900
{

	// Fields
	public static readonly UIHudReportController.<>c <>9; // 0x0
	public static Converter<uint, ECreditScore.ReportType> <>9__52_1; // 0x8

	// Methods

	// RVA: 0x384C940 Offset: 0x384C940 VA: 0x384C940
	private static void .cctor() { }

	// RVA: 0x384C9A4 Offset: 0x384C9A4 VA: 0x384C9A4
	public void .ctor() { }

	// RVA: 0x384C9AC Offset: 0x384C9AC VA: 0x384C9AC
	internal ECreditScore.ReportType <ReportPlayer>b__52_1(uint item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 21901
{

	// Fields
	public ulong userId; // 0x10

	// Methods

	// RVA: 0x3848354 Offset: 0x3848354 VA: 0x3848354
	public void .ctor() { }

	// RVA: 0x384C9B4 Offset: 0x384C9B4 VA: 0x384C9B4
	internal bool <SetLobbyUIData>b__0(CandidateReporteeData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitToggle>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21902
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReportController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38454FC Offset: 0x38454FC VA: 0x38454FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x384C9D8 Offset: 0x384C9D8 VA: 0x384C9D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x384C9DC Offset: 0x384C9DC VA: 0x384C9DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x384CAB0 Offset: 0x384CAB0 VA: 0x384CAB0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x384CAB8 Offset: 0x384CAB8 VA: 0x384CAB8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x384CAF8 Offset: 0x384CAF8 VA: 0x384CAF8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
