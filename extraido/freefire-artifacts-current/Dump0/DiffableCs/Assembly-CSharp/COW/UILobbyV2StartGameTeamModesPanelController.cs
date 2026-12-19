// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UILobbyV2StartGameTeamModesPanelController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17579
{

	// Fields
	private UILobbyV2StartGameTeamModesPanelView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private UIModelMapOpeningInfo m_ModelMap; // 0xC0
	private UILobbyBaseStartGameController m_ParentController; // 0xC8
	private UIModelUser m_ModelUser; // 0xD0
	private UIModelHuntingGround m_ModelHuntingGround; // 0xD8
	private ulong m_LastChangePublicTime; // 0xE0
	private const int MaxGroupModesCountPerLine = 3;
	private const int GroupModesBgWidth = 352;
	private const int GroupModesPadding = 4;
	private const int GroupModesBgHeight = 76;
	private const float WidgetEnableAlpha = 1;
	private const float WidgetDisableAlpha = 0.3;
	private EventID m_ChangeGroupEventId; // 0xE8

	// Methods

	// RVA: 0x235948C Offset: 0x235948C VA: 0x235948C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2359538 Offset: 0x2359538 VA: 0x2359538 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x235A364 Offset: 0x235A364 VA: 0x235A364 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x235A508 Offset: 0x235A508 VA: 0x235A508 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2359A00 Offset: 0x2359A00 VA: 0x2359A00
	private void AddEventDelegate() { }

	// RVA: 0x235A56C Offset: 0x235A56C VA: 0x235A56C
	private void OnTeamSoloBtnClick() { }

	// RVA: 0x235A6EC Offset: 0x235A6EC VA: 0x235A6EC
	private void OnPentaBtnClick() { }

	// RVA: 0x235A868 Offset: 0x235A868 VA: 0x235A868
	private void OnSquardBtnClick() { }

	// RVA: 0x235A9E4 Offset: 0x235A9E4 VA: 0x235A9E4
	private void OnSoloBtnClick() { }

	// RVA: 0x235AB20 Offset: 0x235AB20 VA: 0x235AB20
	private void OnDuoBtnClick() { }

	// RVA: 0x235AC9C Offset: 0x235AC9C VA: 0x235AC9C
	private void OnClickChangePublic() { }

	// RVA: 0x235AF50 Offset: 0x235AF50 VA: 0x235AF50
	private void onCheckBtnClick() { }

	// RVA: 0x235AFCC Offset: 0x235AFCC VA: 0x235AFCC
	private void OnCodeCopyBtnClick() { }

	// RVA: 0x235B1B4 Offset: 0x235B1B4 VA: 0x235B1B4
	private void OnGroupCodeBtnClick() { }

	// RVA: 0x235B454 Offset: 0x235B454 VA: 0x235B454
	private void OnGroupCodeHelperBtnClick() { }

	// RVA: 0x235B58C Offset: 0x235B58C VA: 0x235B58C
	private void OnQRCodeBtnClick() { }

	// RVA: 0x235B780 Offset: 0x235B780 VA: 0x235B780
	private void RefreshTeamModesPanel() { }

	[IteratorStateMachine]
	// RVA: 0x235C210 Offset: 0x235C210 VA: 0x235C210
	private IEnumerator ReSizeCollider(UIWidget widget) { }

	[IteratorStateMachine]
	// RVA: 0x235C314 Offset: 0x235C314 VA: 0x235C314
	private IEnumerator RestrictWithinBounds(int count) { }

	// RVA: 0x235C3DC Offset: 0x235C3DC VA: 0x235C3DC
	private void UpdateGroupInfo() { }

	// RVA: 0x235D1D8 Offset: 0x235D1D8 VA: 0x235D1D8
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x235D240 Offset: 0x235D240 VA: 0x235D240
	private void OnGroupChangeNtf() { }

	// RVA: 0x235CDD8 Offset: 0x235CDD8 VA: 0x235CDD8
	private void RefreshGroupCode() { }

	[IDTag(1)]
	// RVA: 0x235D47C Offset: 0x235D47C VA: 0x235D47C
	private void SetGroupCodeData(string groupCode) { }

	[IDTag(0)]
	// RVA: 0x235D2A8 Offset: 0x235D2A8 VA: 0x235D2A8
	private void SetGroupCodeData() { }

	[IDTag(1)]
	// RVA: 0x235D4E4 Offset: 0x235D4E4 VA: 0x235D4E4
	private void SetGroupData(bool isPublic) { }

	[IDTag(0)]
	// RVA: 0x235D064 Offset: 0x235D064 VA: 0x235D064
	private void SetGroupData() { }

	// RVA: 0x235A0D0 Offset: 0x235A0D0 VA: 0x235A0D0
	public void UpdateSelectedGroupModeUI() { }

	// RVA: 0x235D54C Offset: 0x235D54C VA: 0x235D54C
	private void SetBtnSelected(MHDHIJFMCHE groupMode, bool m_IntraTeamDuel = false) { }

	// RVA: 0x235D7B8 Offset: 0x235D7B8 VA: 0x235D7B8
	public void SelectModeButton(MHDHIJFMCHE targetMode, bool m_IntraTeamDuel = false) { }

	// RVA: 0x235D8CC Offset: 0x235D8CC VA: 0x235D8CC
	private void RefreshGroupLeaderView() { }

	// RVA: 0x235DB84 Offset: 0x235DB84 VA: 0x235DB84
	public void OnTeamModeBtnClick() { }

	// RVA: 0x235DD58 Offset: 0x235DD58 VA: 0x235DD58
	private void OnGroupCreate() { }

	// RVA: 0x235C520 Offset: 0x235C520 VA: 0x235C520
	public void RefreshAutoMatchUI() { }

	// RVA: 0x235D65C Offset: 0x235D65C VA: 0x235D65C
	private void RefreshCSPeakUI() { }

	// RVA: 0x235DDC0 Offset: 0x235DDC0 VA: 0x235DDC0
	public void RevertGroupMode(MHDHIJFMCHE mode, bool m_IntraTeamDuel = false) { }

	// RVA: 0x235DECC Offset: 0x235DECC VA: 0x235DECC
	public void SetPanelDepth(int depth) { }

	// RVA: 0x235E040 Offset: 0x235E040 VA: 0x235E040 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x235E154 Offset: 0x235E154 VA: 0x235E154 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x235E210 Offset: 0x235E210 VA: 0x235E210
	public void .ctor() { }

	// RVA: 0x235E2A8 Offset: 0x235E2A8 VA: 0x235E2A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x235E2B0 Offset: 0x235E2B0 VA: 0x235E2B0
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x235E2B8 Offset: 0x235E2B8 VA: 0x235E2B8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReSizeCollider>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17577
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWidget widget; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x235D00C Offset: 0x235D00C VA: 0x235D00C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x235E2C0 Offset: 0x235E2C0 VA: 0x235E2C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x235E2C4 Offset: 0x235E2C4 VA: 0x235E2C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x235E390 Offset: 0x235E390 VA: 0x235E390 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x235E398 Offset: 0x235E398 VA: 0x235E398 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x235E3D8 Offset: 0x235E3D8 VA: 0x235E3D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RestrictWithinBounds>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17578
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2StartGameTeamModesPanelController <>4__this; // 0x20
	public int count; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x235D038 Offset: 0x235D038 VA: 0x235D038
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x235E3E0 Offset: 0x235E3E0 VA: 0x235E3E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x235E3E4 Offset: 0x235E3E4 VA: 0x235E3E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x235E500 Offset: 0x235E500 VA: 0x235E500 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x235E508 Offset: 0x235E508 VA: 0x235E508 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x235E548 Offset: 0x235E548 VA: 0x235E548 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
