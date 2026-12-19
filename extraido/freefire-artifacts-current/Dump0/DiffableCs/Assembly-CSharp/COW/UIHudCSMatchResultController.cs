// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudCSMatchResultController : UIHudTeamBattleMatchResultController // TypeDefIndex: 17765
{

	// Fields
	private UIMatchResultWinStreakSpecialController m_UIMatchResultWinStreakSpecialController; // 0x548
	private UIMatchResultWinStreakController m_UIMatchResultWinStreakController; // 0x550
	private bool m_IsCSRankRatingOpen; // 0x558
	private UITipsNormalController m_NewDataPageTipsCtrl; // 0x560
	private bool m_HasClickQuickReport; // 0x568

	// Methods

	// RVA: 0x2434010 Offset: 0x2434010 VA: 0x2434010
	public static ResourceID GetResourceID() { }

	// RVA: 0x24340BC Offset: 0x24340BC VA: 0x24340BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24342FC Offset: 0x24342FC VA: 0x24342FC Slot: 117
	protected override void SetResultDescTextByRank(MatchStats stats) { }

	// RVA: 0x2434468 Offset: 0x2434468 VA: 0x2434468 Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x2434674 Offset: 0x2434674 VA: 0x2434674 Slot: 140
	protected override void UpdateMVPInfo(List<TeammateStats> players, bool win, bool needSetMVPPlayer, bool show = false) { }

	// RVA: 0x2434878 Offset: 0x2434878 VA: 0x2434878 Slot: 120
	protected override int SortTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x24348F8 Offset: 0x24348F8 VA: 0x24348F8
	public static int SortCSTeammateDataV2(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x2434A90 Offset: 0x2434A90 VA: 0x2434A90 Slot: 133
	protected override bool CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN playerID) { }

	// RVA: 0x2434D20 Offset: 0x2434D20 VA: 0x2434D20 Slot: 121
	protected override bool NeedReSortByTeamIndex() { }

	// RVA: 0x2434E14 Offset: 0x2434E14 VA: 0x2434E14 Slot: 148
	protected override bool IsShowBlockBtn() { }

	// RVA: 0x2434EAC Offset: 0x2434EAC VA: 0x2434EAC Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x2435E70 Offset: 0x2435E70 VA: 0x2435E70 Slot: 139
	protected override void SetPageTypeAnim(bool show) { }

	// RVA: 0x243609C Offset: 0x243609C VA: 0x243609C Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x2436188 Offset: 0x2436188 VA: 0x2436188 Slot: 138
	protected override void UpdateInfoTitles() { }

	// RVA: 0x2436724 Offset: 0x2436724 VA: 0x2436724 Slot: 145
	protected override void UpdateTeammateInfo(bool localTeam, List<TeammateStats> players) { }

	// RVA: 0x2435394 Offset: 0x2435394 VA: 0x2435394
	private void UpdateSpecialLabel() { }

	// RVA: 0x2434F9C Offset: 0x2434F9C VA: 0x2434F9C
	private void UpdateWinStreakUI(bool show) { }

	// RVA: 0x2436D80 Offset: 0x2436D80 VA: 0x2436D80 Slot: 146
	protected override bool IsSelfShowSreakWin() { }

	// RVA: 0x2436E3C Offset: 0x2436E3C VA: 0x2436E3C Slot: 147
	protected override bool IsOpponentShowSreakWin() { }

	[IteratorStateMachine]
	// RVA: 0x2436EF8 Offset: 0x2436EF8 VA: 0x2436EF8 Slot: 111
	protected override IEnumerator PlayDataToNormalChangeAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2436FD4 Offset: 0x2436FD4 VA: 0x2436FD4 Slot: 112
	protected override IEnumerator PlayNormalToDataChangeAnim() { }

	// RVA: 0x24370B0 Offset: 0x24370B0 VA: 0x24370B0 Slot: 137
	protected override void SetItemOnChangePageType() { }

	// RVA: 0x2436C70 Offset: 0x2436C70 VA: 0x2436C70
	private bool IsShowWinStreakUI() { }

	// RVA: 0x2437398 Offset: 0x2437398 VA: 0x2437398 Slot: 83
	protected override void OnShareBtnClick() { }

	// RVA: 0x24375A4 Offset: 0x24375A4 VA: 0x24375A4 Slot: 141
	protected override void RefreshDetailDataInfoUIView(List<TeammateStats> players, bool localTeam) { }

	// RVA: 0x2437D4C Offset: 0x2437D4C VA: 0x2437D4C Slot: 113
	protected override void OnClickDataPageBtn() { }

	// RVA: 0x2435BB0 Offset: 0x2435BB0 VA: 0x2435BB0
	private void RefreshDataPageRedPoint() { }

	// RVA: 0x2437E94 Offset: 0x2437E94 VA: 0x2437E94
	private void RefreshCSRankRatingGuide() { }

	// RVA: 0x2438150 Offset: 0x2438150 VA: 0x2438150
	private void OnNormalPageAnimEvent(string data) { }

	// RVA: 0x2438444 Offset: 0x2438444 VA: 0x2438444 Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24384FC Offset: 0x24384FC VA: 0x24384FC Slot: 123
	protected override int[] GetInfoTypesData() { }

	// RVA: 0x24385B4 Offset: 0x24385B4 VA: 0x24385B4
	private void OnClickDataRankRatingTip() { }

	// RVA: 0x2438778 Offset: 0x2438778 VA: 0x2438778
	private void OnClickTitleInfo3Tip() { }

	// RVA: 0x2438228 Offset: 0x2438228 VA: 0x2438228
	private void RefreshQuickReportView() { }

	// RVA: 0x2438DF0 Offset: 0x2438DF0 VA: 0x2438DF0
	private void OnClickQuickReportBtn() { }

	[IteratorStateMachine]
	// RVA: 0x2439AF4 Offset: 0x2439AF4 VA: 0x2439AF4
	private IEnumerator QuickReportAutoOut() { }

	[IteratorStateMachine]
	// RVA: 0x2439A44 Offset: 0x2439A44 VA: 0x2439A44
	private IEnumerator AfterClickQuickReportBtn() { }

	// RVA: 0x243893C Offset: 0x243893C VA: 0x243893C
	private bool CheckNeedShowQuickReportAndGetPunishedPlayName(ref string name) { }

	// RVA: 0x2439330 Offset: 0x2439330 VA: 0x2439330
	private bool IsQuickReportPlayerAlreadyReported(ulong matchID, ulong accountID) { }

	// RVA: 0x24394A0 Offset: 0x24394A0 VA: 0x24394A0
	private bool CheckHasBehaviorID(uint[] behaviors, uint targetBehaviorID) { }

	// RVA: 0x243955C Offset: 0x243955C VA: 0x243955C
	private void QuickReportPlayer(ulong m_ReporteeUserId, string m_NickName, uint m_HeadPic, ulong m_MatchID, uint subReason) { }

	// RVA: 0x2439BFC Offset: 0x2439BFC VA: 0x2439BFC
	public void .ctor() { }

	// RVA: 0x2439C04 Offset: 0x2439C04 VA: 0x2439C04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2439C0C Offset: 0x2439C0C VA: 0x2439C0C
	public void <>iFixBaseProxy_SetResultDescTextByRank(MatchStats P0) { }

	// RVA: 0x2439C14 Offset: 0x2439C14 VA: 0x2439C14
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x2439C1C Offset: 0x2439C1C VA: 0x2439C1C
	public void <>iFixBaseProxy_UpdateMVPInfo(List<TeammateStats> P0, bool P1, bool P2, bool P3) { }

	// RVA: 0x2439C24 Offset: 0x2439C24 VA: 0x2439C24
	public int <>iFixBaseProxy_SortTeammateData(TeammateStats P0, TeammateStats P1) { }

	// RVA: 0x2439C2C Offset: 0x2439C2C VA: 0x2439C2C
	public bool <>iFixBaseProxy_CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN P0) { }

	// RVA: 0x2439C60 Offset: 0x2439C60 VA: 0x2439C60
	public bool <>iFixBaseProxy_NeedReSortByTeamIndex() { }

	// RVA: 0x2439C68 Offset: 0x2439C68 VA: 0x2439C68
	public bool <>iFixBaseProxy_IsShowBlockBtn() { }

	// RVA: 0x2439C70 Offset: 0x2439C70 VA: 0x2439C70
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x2439C78 Offset: 0x2439C78 VA: 0x2439C78
	public void <>iFixBaseProxy_SetPageTypeAnim(bool P0) { }

	// RVA: 0x2439C80 Offset: 0x2439C80 VA: 0x2439C80
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x2439C88 Offset: 0x2439C88 VA: 0x2439C88
	public void <>iFixBaseProxy_UpdateInfoTitles() { }

	// RVA: 0x2439C90 Offset: 0x2439C90 VA: 0x2439C90
	public void <>iFixBaseProxy_UpdateTeammateInfo(bool P0, List<TeammateStats> P1) { }

	// RVA: 0x2439C98 Offset: 0x2439C98 VA: 0x2439C98
	public bool <>iFixBaseProxy_IsSelfShowSreakWin() { }

	// RVA: 0x2439CA0 Offset: 0x2439CA0 VA: 0x2439CA0
	public bool <>iFixBaseProxy_IsOpponentShowSreakWin() { }

	// RVA: 0x2439CA8 Offset: 0x2439CA8 VA: 0x2439CA8
	public IEnumerator <>iFixBaseProxy_PlayDataToNormalChangeAnim() { }

	// RVA: 0x2439CB0 Offset: 0x2439CB0 VA: 0x2439CB0
	public IEnumerator <>iFixBaseProxy_PlayNormalToDataChangeAnim() { }

	// RVA: 0x2439CB8 Offset: 0x2439CB8 VA: 0x2439CB8
	public void <>iFixBaseProxy_SetItemOnChangePageType() { }

	// RVA: 0x2439CC0 Offset: 0x2439CC0 VA: 0x2439CC0
	public void <>iFixBaseProxy_OnShareBtnClick() { }

	// RVA: 0x2439CC8 Offset: 0x2439CC8 VA: 0x2439CC8
	public void <>iFixBaseProxy_RefreshDetailDataInfoUIView(List<TeammateStats> P0, bool P1) { }

	// RVA: 0x2439CD0 Offset: 0x2439CD0 VA: 0x2439CD0
	public void <>iFixBaseProxy_OnClickDataPageBtn() { }

	// RVA: 0x2439CD8 Offset: 0x2439CD8 VA: 0x2439CD8
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x2439CE0 Offset: 0x2439CE0 VA: 0x2439CE0
	public int[] <>iFixBaseProxy_GetInfoTypesData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17758
{

	// Fields
	public static readonly UIHudCSMatchResultController.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__45_0; // 0x8

	// Methods

	// RVA: 0x2439CE8 Offset: 0x2439CE8 VA: 0x2439CE8
	private static void .cctor() { }

	// RVA: 0x2439D4C Offset: 0x2439D4C VA: 0x2439D4C
	public void .ctor() { }

	// RVA: 0x2439D54 Offset: 0x2439D54 VA: 0x2439D54
	internal void <QuickReportPlayer>b__45_0(HttpErrorCode errCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 17759
{

	// Fields
	public HMGPJFPFGNN playerID; // 0x10

	// Methods

	// RVA: 0x2434D18 Offset: 0x2434D18 VA: 0x2434D18
	public void .ctor() { }

	// RVA: 0x2439D58 Offset: 0x2439D58 VA: 0x2439D58
	internal bool <CheckIsWinTeamPlayerForSpectator>b__0(TeamData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 17760
{

	// Fields
	public PlayerData player1; // 0x10
	public PlayerData player2; // 0x18

	// Methods

	// RVA: 0x243466C Offset: 0x243466C VA: 0x243466C
	public void .ctor() { }

	// RVA: 0x2439DD8 Offset: 0x2439DD8 VA: 0x2439DD8
	internal bool <SortPlayerData>b__0(TeammateStats x) { }

	// RVA: 0x2439E20 Offset: 0x2439E20 VA: 0x2439E20
	internal bool <SortPlayerData>b__1(TeammateStats x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AfterClickQuickReportBtn>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17761
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSMatchResultController <>4__this; // 0x20
	private float <aniamtionTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2439BD0 Offset: 0x2439BD0 VA: 0x2439BD0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2439E68 Offset: 0x2439E68 VA: 0x2439E68 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2439E6C Offset: 0x2439E6C VA: 0x2439E6C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x243A0D8 Offset: 0x243A0D8 VA: 0x243A0D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x243A0E0 Offset: 0x243A0E0 VA: 0x243A0E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x243A120 Offset: 0x243A120 VA: 0x243A120 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayDataToNormalChangeAnim>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17762
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2436FA8 Offset: 0x2436FA8 VA: 0x2436FA8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x243A128 Offset: 0x243A128 VA: 0x243A128 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x243A12C Offset: 0x243A12C VA: 0x243A12C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x243A3AC Offset: 0x243A3AC VA: 0x243A3AC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x243A3B4 Offset: 0x243A3B4 VA: 0x243A3B4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x243A3F4 Offset: 0x243A3F4 VA: 0x243A3F4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayNormalToDataChangeAnim>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17763
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2437084 Offset: 0x2437084 VA: 0x2437084
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x243A3FC Offset: 0x243A3FC VA: 0x243A3FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x243A400 Offset: 0x243A400 VA: 0x243A400 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x243A6B8 Offset: 0x243A6B8 VA: 0x243A6B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x243A6C0 Offset: 0x243A6C0 VA: 0x243A6C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x243A700 Offset: 0x243A700 VA: 0x243A700 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <QuickReportAutoOut>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17764
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2439BA4 Offset: 0x2439BA4 VA: 0x2439BA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x243A708 Offset: 0x243A708 VA: 0x243A708 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x243A70C Offset: 0x243A70C VA: 0x243A70C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x243A80C Offset: 0x243A80C VA: 0x243A80C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x243A814 Offset: 0x243A814 VA: 0x243A814 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x243A854 Offset: 0x243A854 VA: 0x243A854 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
