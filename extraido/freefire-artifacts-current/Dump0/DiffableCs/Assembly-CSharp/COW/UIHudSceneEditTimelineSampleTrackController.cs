// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineSampleTrackController : UIHudSceneEditTimelineTrackWindowBase // TypeDefIndex: 18651
{

	// Fields
	private UIHudSceneEditTimelineSampleTrackView m_View; // 0x150
	private UIHudSceneEditTimelineTrackTitleController m_TitleController; // 0x158
	private UIHudSceneEditTimelineTrackController m_TrackController; // 0x160
	protected UIHudSceneEditTimelineRecordingController m_RecordCtrl; // 0x168
	private ulong m_offRecordTipTime; // 0x170
	private EAdjustType m_LastItemAdjustType; // 0x178

	// Properties
	public override UIButton Play { get; }
	public override UIButton Pause { get; }
	public override UILabel Time { get; }
	public override GameObject TrackMenu { get; }
	public override UIButton PrevFrame { get; }
	public override UGCTimelineTickHeader Header { get; }
	public override UGCTimelineScrollView TrackScrollView { get; }
	public override UIPanel Panel { get; }
	public override UILabel LeftPlayheadTime { get; }
	public override UILabel RightPlayheadTime { get; }
	public override Transform LeftPlayhead { get; }
	public override Transform RightPlayhead { get; }
	public override UILabel LeftDiffTime { get; }
	public override UILabel RightDiffTime { get; }
	public override UIWidget LeftAutoMoveArea { get; }
	public override UIWidget RightAutoMoveArea { get; }

	// Methods

	// RVA: 0x284D770 Offset: 0x284D770 VA: 0x284D770 Slot: 78
	public override UIButton get_Play() { }

	// RVA: 0x284D7D8 Offset: 0x284D7D8 VA: 0x284D7D8 Slot: 79
	public override UIButton get_Pause() { }

	// RVA: 0x284D840 Offset: 0x284D840 VA: 0x284D840 Slot: 80
	public override UILabel get_Time() { }

	// RVA: 0x284D8A8 Offset: 0x284D8A8 VA: 0x284D8A8 Slot: 81
	public override GameObject get_TrackMenu() { }

	// RVA: 0x284D910 Offset: 0x284D910 VA: 0x284D910 Slot: 82
	public override UIButton get_PrevFrame() { }

	// RVA: 0x284D978 Offset: 0x284D978 VA: 0x284D978 Slot: 83
	public override UGCTimelineTickHeader get_Header() { }

	// RVA: 0x284D9E0 Offset: 0x284D9E0 VA: 0x284D9E0 Slot: 84
	public override UGCTimelineScrollView get_TrackScrollView() { }

	// RVA: 0x284DA48 Offset: 0x284DA48 VA: 0x284DA48 Slot: 85
	public override UIPanel get_Panel() { }

	// RVA: 0x284DAB0 Offset: 0x284DAB0 VA: 0x284DAB0 Slot: 86
	public override UILabel get_LeftPlayheadTime() { }

	// RVA: 0x284DB18 Offset: 0x284DB18 VA: 0x284DB18 Slot: 87
	public override UILabel get_RightPlayheadTime() { }

	// RVA: 0x284DB80 Offset: 0x284DB80 VA: 0x284DB80 Slot: 88
	public override Transform get_LeftPlayhead() { }

	// RVA: 0x284DBE8 Offset: 0x284DBE8 VA: 0x284DBE8 Slot: 89
	public override Transform get_RightPlayhead() { }

	// RVA: 0x284DC50 Offset: 0x284DC50 VA: 0x284DC50 Slot: 90
	public override UILabel get_LeftDiffTime() { }

	// RVA: 0x284DCB8 Offset: 0x284DCB8 VA: 0x284DCB8 Slot: 91
	public override UILabel get_RightDiffTime() { }

	// RVA: 0x284DD20 Offset: 0x284DD20 VA: 0x284DD20 Slot: 92
	public override UIWidget get_LeftAutoMoveArea() { }

	// RVA: 0x284DD88 Offset: 0x284DD88 VA: 0x284DD88 Slot: 93
	public override UIWidget get_RightAutoMoveArea() { }

	// RVA: 0x284DDF0 Offset: 0x284DDF0 VA: 0x284DDF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x284DE9C Offset: 0x284DE9C VA: 0x284DE9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x284E740 Offset: 0x284E740 VA: 0x284E740 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x284E824 Offset: 0x284E824 VA: 0x284E824 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x284EA70 Offset: 0x284EA70 VA: 0x284EA70 Slot: 96
	public override void SetViewData() { }

	// RVA: 0x284F6A8 Offset: 0x284F6A8 VA: 0x284F6A8
	protected void OnTrackContainerDragStarted() { }

	// RVA: 0x284F948 Offset: 0x284F948 VA: 0x284F948
	protected void OnTrackContainerDragMoveing() { }

	// RVA: 0x284FA6C Offset: 0x284FA6C VA: 0x284FA6C
	protected void OnTrackContainerDragFinished() { }

	// RVA: 0x284FD90 Offset: 0x284FD90 VA: 0x284FD90
	private void OnClickDetialEditHandler() { }

	// RVA: 0x284FF6C Offset: 0x284FF6C VA: 0x284FF6C Slot: 104
	protected override void OnRefreshOnPressSideBarandler(UiHudSceneeditTimelineOnpressSideBarTrackContext data) { }

	// RVA: 0x2850058 Offset: 0x2850058 VA: 0x2850058 Slot: 94
	protected override void OnTrackPopMenuSelected(object value) { }

	// RVA: 0x28502C8 Offset: 0x28502C8 VA: 0x28502C8
	protected void SetSelectedTrack(IUGCTimelineEditorTrackBaseWarp trackWarp) { }

	// RVA: 0x285045C Offset: 0x285045C VA: 0x285045C
	private void OnTimelineOffRecordTipHandler() { }

	// RVA: 0x28505E0 Offset: 0x28505E0 VA: 0x28505E0 Slot: 97
	protected override void OnSceneEditSelectedObjectHandler() { }

	// RVA: 0x284EBFC Offset: 0x284EBFC VA: 0x284EBFC
	private void RefreshTrackData(IUGCTimelineEditorTrackBaseWarp currTrack) { }

	// RVA: 0x284FBA4 Offset: 0x284FBA4 VA: 0x284FBA4
	private void FixHeaderTime() { }

	// RVA: 0x2850B2C Offset: 0x2850B2C VA: 0x2850B2C
	private void DisableToolBar() { }

	// RVA: 0x2850BE4 Offset: 0x2850BE4 VA: 0x2850BE4
	private void EnabelToolBar() { }

	// RVA: 0x2850C9C Offset: 0x2850C9C VA: 0x2850C9C
	public void OnClickKeyFrameHandler(UGCTimelineEditorTrackBaseWarp trackBaseWarp, UGCTimelineEditorKeyBase frameData) { }

	// RVA: 0x2850F14 Offset: 0x2850F14 VA: 0x2850F14
	protected void OnSelectTrackHandler(UiHudSceneeditTimelineSelectTrackContext ctx) { }

	// RVA: 0x2851244 Offset: 0x2851244 VA: 0x2851244
	protected void OnTimelineDelTrackHandler(UiHudSceneeditTimelineDelTrackContext ctx) { }

	// RVA: 0x28513D0 Offset: 0x28513D0 VA: 0x28513D0 Slot: 110
	protected override void RefreshTimelineFPVMode() { }

	// RVA: 0x28516E8 Offset: 0x28516E8 VA: 0x28516E8
	protected void OnTimelineAddTrackHandler(UGCTimelineEditorTrackBaseWarp ctx) { }

	// RVA: 0x2851904 Offset: 0x2851904 VA: 0x2851904
	protected void AddKeyFrameHandler(UiHudSceneeditTimelineAddKeyFrameContext data) { }

	// RVA: 0x2851AC8 Offset: 0x2851AC8 VA: 0x2851AC8
	protected void RemoveKeyFrameHandler(UGCTimelineEditorTrackBaseWarp data) { }

	// RVA: 0x2851B88 Offset: 0x2851B88 VA: 0x2851B88
	private void OnTimelineExpandSubTrackHandler(UiHudSceneeditTimelineShowExpandSubTrackContext ctx) { }

	// RVA: 0x2851CBC Offset: 0x2851CBC VA: 0x2851CBC Slot: 98
	protected override void OnRefreshSubTrackHandler(UiHudSceneeditTimelineSubTrackContext data) { }

	[IteratorStateMachine]
	// RVA: 0x2851F1C Offset: 0x2851F1C VA: 0x2851F1C
	private IEnumerator RepositionTrackTableNextFrame() { }

	// RVA: 0x2851FD0 Offset: 0x2851FD0 VA: 0x2851FD0 Slot: 101
	protected override void OnClickRecordingHandler() { }

	// RVA: 0x285203C Offset: 0x285203C VA: 0x285203C Slot: 99
	protected override void OnClickNextFrameHandler() { }

	// RVA: 0x2852168 Offset: 0x2852168 VA: 0x2852168 Slot: 100
	protected override void OnClickPrevFrameHandler() { }

	// RVA: 0x2852230 Offset: 0x2852230 VA: 0x2852230
	private void OnClickTutorialHandler() { }

	// RVA: 0x2852294 Offset: 0x2852294 VA: 0x2852294
	private void OnSwitchCameraMuteHandler() { }

	// RVA: 0x28501E0 Offset: 0x28501E0 VA: 0x28501E0
	private void RefreshRecordButtonState() { }

	[IteratorStateMachine]
	// RVA: 0x285116C Offset: 0x285116C VA: 0x285116C
	private IEnumerator ScrollViewToTrack(UGCTimelineEditorTrackBaseWarp trackWarp) { }

	// RVA: 0x285236C Offset: 0x285236C VA: 0x285236C
	public void .ctor() { }

	// RVA: 0x2852374 Offset: 0x2852374 VA: 0x2852374
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x285237C Offset: 0x285237C VA: 0x285237C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2852384 Offset: 0x2852384 VA: 0x2852384
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x285238C Offset: 0x285238C VA: 0x285238C
	public void <>iFixBaseProxy_SetViewData() { }

	// RVA: 0x2852394 Offset: 0x2852394 VA: 0x2852394
	public void <>iFixBaseProxy_OnRefreshOnPressSideBarandler(UiHudSceneeditTimelineOnpressSideBarTrackContext P0) { }

	// RVA: 0x285239C Offset: 0x285239C VA: 0x285239C
	public void <>iFixBaseProxy_OnTrackPopMenuSelected(object P0) { }

	// RVA: 0x28523A4 Offset: 0x28523A4 VA: 0x28523A4
	public void <>iFixBaseProxy_OnSceneEditSelectedObjectHandler() { }

	// RVA: 0x28523AC Offset: 0x28523AC VA: 0x28523AC
	public void <>iFixBaseProxy_RefreshTimelineFPVMode() { }

	// RVA: 0x28523B4 Offset: 0x28523B4 VA: 0x28523B4
	public void <>iFixBaseProxy_OnRefreshSubTrackHandler(UiHudSceneeditTimelineSubTrackContext P0) { }

	// RVA: 0x28523BC Offset: 0x28523BC VA: 0x28523BC
	public void <>iFixBaseProxy_OnClickRecordingHandler() { }

	// RVA: 0x28523C4 Offset: 0x28523C4 VA: 0x28523C4
	public void <>iFixBaseProxy_OnClickNextFrameHandler() { }

	// RVA: 0x28523CC Offset: 0x28523CC VA: 0x28523CC
	public void <>iFixBaseProxy_OnClickPrevFrameHandler() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepositionTrackTableNextFrame>d__65 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18649
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSceneEditTimelineSampleTrackController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x28523D4 Offset: 0x28523D4 VA: 0x28523D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2852400 Offset: 0x2852400 VA: 0x2852400 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2852404 Offset: 0x2852404 VA: 0x2852404 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x28524F0 Offset: 0x28524F0 VA: 0x28524F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x28524F8 Offset: 0x28524F8 VA: 0x28524F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2852538 Offset: 0x2852538 VA: 0x2852538 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollViewToTrack>d__72 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18650
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCTimelineEditorTrackBaseWarp trackWarp; // 0x20
	public UIHudSceneEditTimelineSampleTrackController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2852540 Offset: 0x2852540 VA: 0x2852540
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x285256C Offset: 0x285256C VA: 0x285256C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2852570 Offset: 0x2852570 VA: 0x2852570 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2852914 Offset: 0x2852914 VA: 0x2852914 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x285291C Offset: 0x285291C VA: 0x285291C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x285295C Offset: 0x285295C VA: 0x285295C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
