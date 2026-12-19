// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineDetailedTrackPanelController : UIHudSceneEditTimelineTrackWindowBase // TypeDefIndex: 18624
{

	// Fields
	protected Dictionary<uint, UIButton> m_ButtonMaps; // 0x150
	protected Dictionary<uint, UISprite> mButtonIconMaps; // 0x158
	private UIHudSceneEditTimelineDetailedTrackPanelView m_View; // 0x160
	private RenderTexture m_renderTexture; // 0x168
	private Camera m_MainCamera; // 0x170
	private KAOLGHLDAKI m_LastCameraMode; // 0x178
	private List<UIHudSceneEditTimelineDetailedTrackPanelController.UITrackHandler> m_UITracks; // 0x180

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

	// RVA: 0x2833648 Offset: 0x2833648 VA: 0x2833648 Slot: 78
	public override UIButton get_Play() { }

	// RVA: 0x28336B0 Offset: 0x28336B0 VA: 0x28336B0 Slot: 79
	public override UIButton get_Pause() { }

	// RVA: 0x2833718 Offset: 0x2833718 VA: 0x2833718 Slot: 80
	public override UILabel get_Time() { }

	// RVA: 0x2833780 Offset: 0x2833780 VA: 0x2833780 Slot: 81
	public override GameObject get_TrackMenu() { }

	// RVA: 0x28337E8 Offset: 0x28337E8 VA: 0x28337E8 Slot: 82
	public override UIButton get_PrevFrame() { }

	// RVA: 0x2833850 Offset: 0x2833850 VA: 0x2833850 Slot: 83
	public override UGCTimelineTickHeader get_Header() { }

	// RVA: 0x28338B8 Offset: 0x28338B8 VA: 0x28338B8 Slot: 84
	public override UGCTimelineScrollView get_TrackScrollView() { }

	// RVA: 0x2833920 Offset: 0x2833920 VA: 0x2833920 Slot: 85
	public override UIPanel get_Panel() { }

	// RVA: 0x2833988 Offset: 0x2833988 VA: 0x2833988 Slot: 86
	public override UILabel get_LeftPlayheadTime() { }

	// RVA: 0x28339F0 Offset: 0x28339F0 VA: 0x28339F0 Slot: 87
	public override UILabel get_RightPlayheadTime() { }

	// RVA: 0x2833A58 Offset: 0x2833A58 VA: 0x2833A58 Slot: 88
	public override Transform get_LeftPlayhead() { }

	// RVA: 0x2833AC0 Offset: 0x2833AC0 VA: 0x2833AC0 Slot: 89
	public override Transform get_RightPlayhead() { }

	// RVA: 0x2833B28 Offset: 0x2833B28 VA: 0x2833B28 Slot: 90
	public override UILabel get_LeftDiffTime() { }

	// RVA: 0x2833B90 Offset: 0x2833B90 VA: 0x2833B90 Slot: 91
	public override UILabel get_RightDiffTime() { }

	// RVA: 0x2833BF8 Offset: 0x2833BF8 VA: 0x2833BF8 Slot: 92
	public override UIWidget get_LeftAutoMoveArea() { }

	// RVA: 0x2833C60 Offset: 0x2833C60 VA: 0x2833C60 Slot: 93
	public override UIWidget get_RightAutoMoveArea() { }

	// RVA: 0x2833CC8 Offset: 0x2833CC8 VA: 0x2833CC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2833D74 Offset: 0x2833D74 VA: 0x2833D74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2834C3C Offset: 0x2834C3C VA: 0x2834C3C Slot: 95
	protected override void OnLateUpdate() { }

	// RVA: 0x2834D30 Offset: 0x2834D30 VA: 0x2834D30 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2834DE4 Offset: 0x2834DE4 VA: 0x2834DE4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2834FC0 Offset: 0x2834FC0 VA: 0x2834FC0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x28352A0 Offset: 0x28352A0 VA: 0x28352A0
	private void OnExitTimelineModeHandler() { }

	// RVA: 0x28350BC Offset: 0x28350BC VA: 0x28350BC
	private void InitCameraRenderToTexture() { }

	// RVA: 0x2835304 Offset: 0x2835304 VA: 0x2835304 Slot: 96
	public override void SetViewData() { }

	// RVA: 0x28353AC Offset: 0x28353AC VA: 0x28353AC
	private void RefreshTrackView() { }

	// RVA: 0x283645C Offset: 0x283645C VA: 0x283645C
	private void OnRefreshTimelineEndTime() { }

	// RVA: 0x283690C Offset: 0x283690C VA: 0x283690C
	private void OnToolbarStateChangedHandler(int buttonIdxValue, int stateValue) { }

	// RVA: 0x2835CB8 Offset: 0x2835CB8 VA: 0x2835CB8
	private void RefreshToolBar() { }

	// RVA: 0x2836990 Offset: 0x2836990 VA: 0x2836990
	private void SetButtonState(SceneEditItemAdjust.ButtonState buttonIdx, SceneEditItemAdjust.State state) { }

	// RVA: 0x2836C74 Offset: 0x2836C74 VA: 0x2836C74
	private void OnReposition() { }

	// RVA: 0x2836854 Offset: 0x2836854 VA: 0x2836854
	private void DisableToolBar() { }

	// RVA: 0x28363A4 Offset: 0x28363A4 VA: 0x28363A4
	private void EnabelToolBar() { }

	// RVA: 0x2836DBC Offset: 0x2836DBC VA: 0x2836DBC
	private void OnSwitchCameraMuteHandler() { }

	// RVA: 0x2836E94 Offset: 0x2836E94 VA: 0x2836E94 Slot: 101
	protected override void OnClickRecordingHandler() { }

	// RVA: 0x28360C8 Offset: 0x28360C8 VA: 0x28360C8
	private void Refresh() { }

	// RVA: 0x2836F00 Offset: 0x2836F00 VA: 0x2836F00
	private void OnClickHintButton() { }

	// RVA: 0x2836F64 Offset: 0x2836F64 VA: 0x2836F64
	private void OnClickBackHandler() { }

	// RVA: 0x2837118 Offset: 0x2837118 VA: 0x2837118
	private void OnClickPerformanceHandler() { }

	// RVA: 0x2837280 Offset: 0x2837280 VA: 0x2837280
	private void OnClickCloseHandler() { }

	// RVA: 0x283741C Offset: 0x283741C VA: 0x283741C
	private void OnClickFPVHandler() { }

	// RVA: 0x2837580 Offset: 0x2837580 VA: 0x2837580
	private void OnClickSettingHandler() { }

	// RVA: 0x2837640 Offset: 0x2837640 VA: 0x2837640
	private void OnClickAddSubTrackHandler() { }

	// RVA: 0x2837700 Offset: 0x2837700 VA: 0x2837700
	private void OnClickDelTrackHandler() { }

	// RVA: 0x283778C Offset: 0x283778C VA: 0x283778C
	public void OnClickKeyFrameHandler(UGCTimelineEditorTrackBaseWarp trackBaseWarp, UGCTimelineEditorKeyBase frameData) { }

	// RVA: 0x2837E6C Offset: 0x2837E6C VA: 0x2837E6C
	private void OnClickAddKeyClipHandler() { }

	// RVA: 0x2837FD4 Offset: 0x2837FD4 VA: 0x2837FD4
	private void OnClickDelKeyClipHandler() { }

	// RVA: 0x2838060 Offset: 0x2838060 VA: 0x2838060
	private void OnClickAddKeyFrameHandler() { }

	// RVA: 0x28380EC Offset: 0x28380EC VA: 0x28380EC
	private void OnClickDelKeyFrameHandler() { }

	// RVA: 0x2838178 Offset: 0x2838178 VA: 0x2838178
	protected void OnTrackContainerDragStarted() { }

	// RVA: 0x28383A8 Offset: 0x28383A8 VA: 0x28383A8
	protected void OnTrackContainerDragMoveing() { }

	// RVA: 0x2836738 Offset: 0x2836738 VA: 0x2836738
	private void RefreshTrackKeyFrame() { }

	// RVA: 0x283843C Offset: 0x283843C VA: 0x283843C
	protected void OnTrackContainerDragFinished() { }

	// RVA: 0x2838668 Offset: 0x2838668 VA: 0x2838668 Slot: 94
	protected override void OnTrackPopMenuSelected(object value) { }

	// RVA: 0x28387C4 Offset: 0x28387C4 VA: 0x28387C4
	protected void OnSelectTrackHandler(UiHudSceneeditTimelineSelectTrackContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x2838A1C Offset: 0x2838A1C VA: 0x2838A1C
	private IEnumerator ScrollViewToTrack(UGCTimelineEditorTrackBaseWarp trackWarp) { }

	// RVA: 0x283795C Offset: 0x283795C VA: 0x283795C
	private void SetSelectedTrack(UGCTimelineEditorTrackBaseWarp track) { }

	// RVA: 0x2838B34 Offset: 0x2838B34 VA: 0x2838B34
	protected void OnTimelineDelTrackHandler(UiHudSceneeditTimelineDelTrackContext ctx) { }

	// RVA: 0x2838CB0 Offset: 0x2838CB0 VA: 0x2838CB0
	private void OnTimelineExpandSubTrackHandler(UiHudSceneeditTimelineShowExpandSubTrackContext ctx) { }

	// RVA: 0x2838E20 Offset: 0x2838E20 VA: 0x2838E20
	protected void OnTimelineAddTrackHandler(UGCTimelineEditorTrackBaseWarp ctx) { }

	// RVA: 0x2839008 Offset: 0x2839008 VA: 0x2839008
	protected void AddKeyFrameHandler(UiHudSceneeditTimelineAddKeyFrameContext data) { }

	// RVA: 0x2839230 Offset: 0x2839230 VA: 0x2839230
	protected void RemoveKeyFrameHandler(UGCTimelineEditorTrackBaseWarp data) { }

	// RVA: 0x283935C Offset: 0x283935C VA: 0x283935C Slot: 99
	protected override void OnClickNextFrameHandler() { }

	// RVA: 0x2839450 Offset: 0x2839450 VA: 0x2839450 Slot: 100
	protected override void OnClickPrevFrameHandler() { }

	// RVA: 0x28394EC Offset: 0x28394EC VA: 0x28394EC Slot: 98
	protected override void OnRefreshSubTrackHandler(UiHudSceneeditTimelineSubTrackContext data) { }

	// RVA: 0x2839610 Offset: 0x2839610 VA: 0x2839610 Slot: 110
	protected override void RefreshTimelineFPVMode() { }

	// RVA: 0x28399A8 Offset: 0x28399A8 VA: 0x28399A8
	public void .ctor() { }

	// RVA: 0x2839A88 Offset: 0x2839A88 VA: 0x2839A88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2839A90 Offset: 0x2839A90 VA: 0x2839A90
	public void <>iFixBaseProxy_OnLateUpdate() { }

	// RVA: 0x2839A98 Offset: 0x2839A98 VA: 0x2839A98
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2839AA0 Offset: 0x2839AA0 VA: 0x2839AA0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2839AA8 Offset: 0x2839AA8 VA: 0x2839AA8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2839AB0 Offset: 0x2839AB0 VA: 0x2839AB0
	public void <>iFixBaseProxy_SetViewData() { }

	// RVA: 0x2839AB8 Offset: 0x2839AB8 VA: 0x2839AB8
	public void <>iFixBaseProxy_OnClickRecordingHandler() { }

	// RVA: 0x2839AC0 Offset: 0x2839AC0 VA: 0x2839AC0
	public void <>iFixBaseProxy_OnTrackPopMenuSelected(object P0) { }

	// RVA: 0x2839AC8 Offset: 0x2839AC8 VA: 0x2839AC8
	public void <>iFixBaseProxy_OnClickNextFrameHandler() { }

	// RVA: 0x2839AD0 Offset: 0x2839AD0 VA: 0x2839AD0
	public void <>iFixBaseProxy_OnClickPrevFrameHandler() { }

	// RVA: 0x2839AD8 Offset: 0x2839AD8 VA: 0x2839AD8
	public void <>iFixBaseProxy_OnRefreshSubTrackHandler(UiHudSceneeditTimelineSubTrackContext P0) { }

	// RVA: 0x2839AE0 Offset: 0x2839AE0 VA: 0x2839AE0
	public void <>iFixBaseProxy_RefreshTimelineFPVMode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UITrackHandler // TypeDefIndex: 18621
{

	// Fields
	private UIHudSceneEditTimelineTrackTitleController trackTitle; // 0x10
	private UIHudSceneEditTimelineTrackController track; // 0x18
	[CompilerGenerated]
	private UGCTimelineEditorTrackBaseWarp <trackBaseWarp>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <IsShow>k__BackingField; // 0x28

	// Properties
	public UGCTimelineEditorTrackBaseWarp trackBaseWarp { get; set; }
	public bool IsShow { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2839AE8 Offset: 0x2839AE8 VA: 0x2839AE8
	public UGCTimelineEditorTrackBaseWarp get_trackBaseWarp() { }

	[CompilerGenerated]
	// RVA: 0x2839AF0 Offset: 0x2839AF0 VA: 0x2839AF0
	private void set_trackBaseWarp(UGCTimelineEditorTrackBaseWarp value) { }

	[CompilerGenerated]
	// RVA: 0x2839AF8 Offset: 0x2839AF8 VA: 0x2839AF8
	public bool get_IsShow() { }

	[CompilerGenerated]
	// RVA: 0x2839B00 Offset: 0x2839B00 VA: 0x2839B00
	private void set_IsShow(bool value) { }

	// RVA: 0x2839B08 Offset: 0x2839B08 VA: 0x2839B08
	public void .ctor(UIHudSceneEditTimelineTrackTitleController title, UIHudSceneEditTimelineTrackController track) { }

	// RVA: 0x2839B58 Offset: 0x2839B58 VA: 0x2839B58
	public void Show() { }

	// RVA: 0x2839D1C Offset: 0x2839D1C VA: 0x2839D1C
	public void Hide() { }

	// RVA: 0x2839ED4 Offset: 0x2839ED4 VA: 0x2839ED4
	public void SetTrackData(UGCTimelineEditorTrackBaseWarp trackBaseWarp, float tickInterval) { }

	// RVA: 0x283A068 Offset: 0x283A068 VA: 0x283A068
	public void RefreshData() { }

	// RVA: 0x283A140 Offset: 0x283A140 VA: 0x283A140
	public void SetSelectTrack(UGCTimelineEditorTrackBaseWarp trackWarp) { }

	// RVA: 0x283A234 Offset: 0x283A234 VA: 0x283A234
	public void SetUICallback(Action<UGCTimelineEditorTrackBaseWarp, UGCTimelineEditorKeyBase> action) { }

	// RVA: 0x283A2A8 Offset: 0x283A2A8 VA: 0x283A2A8
	public void SetExpandSubTrack(bool expand) { }

	// RVA: 0x283A3FC Offset: 0x283A3FC VA: 0x283A3FC
	public void CheckSelectKeyFrame(float time) { }

	// RVA: 0x283A4F0 Offset: 0x283A4F0 VA: 0x283A4F0
	public bool TryGetScopeKeyFrame(float time, float scope, out UGCTimelineEditorKeyBase keyFrameData) { }

	// RVA: 0x283A5C0 Offset: 0x283A5C0 VA: 0x283A5C0
	public UIHudSceneEditTimelineTrackController GetController(UGCTimelineEditorTrackBaseWarp targetWarp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18622
{

	// Fields
	public static readonly UIHudSceneEditTimelineDetailedTrackPanelController.<>c <>9; // 0x0
	public static Action<bool> <>9__69_0; // 0x8

	// Methods

	// RVA: 0x283A634 Offset: 0x283A634 VA: 0x283A634
	private static void .cctor() { }

	// RVA: 0x283A698 Offset: 0x283A698 VA: 0x283A698
	public void .ctor() { }

	// RVA: 0x283A6A0 Offset: 0x283A6A0 VA: 0x283A6A0
	internal void <OnClickAddKeyClipHandler>b__69_0(bool v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollViewToTrack>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18623
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCTimelineEditorTrackBaseWarp trackWarp; // 0x20
	public UIHudSceneEditTimelineDetailedTrackPanelController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x283A6A4 Offset: 0x283A6A4 VA: 0x283A6A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x283A6D0 Offset: 0x283A6D0 VA: 0x283A6D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x283A6D4 Offset: 0x283A6D4 VA: 0x283A6D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x283A9F4 Offset: 0x283A9F4 VA: 0x283A9F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x283A9FC Offset: 0x283A9FC VA: 0x283A9FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x283AA3C Offset: 0x283AA3C VA: 0x283AA3C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
