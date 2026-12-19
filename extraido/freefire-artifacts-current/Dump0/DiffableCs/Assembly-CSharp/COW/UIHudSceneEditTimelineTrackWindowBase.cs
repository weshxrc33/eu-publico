// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIHudSceneEditTimelineTrackWindowBase : UIPopupWindowController // TypeDefIndex: 18663
{

	// Fields
	protected UIHudSceneEditTimelineSubTrackMgrPanelController m_SubTrackMgr; // 0xF0
	protected UIHudSceneEditTimelineLeftOptionController m_LeftOptionCtrl; // 0xF8
	protected UIHudSceneEditTimelineInspectorController m_InspecotrCtrl; // 0x100
	protected UGCTimelineEditorTrackBaseWarp m_SelectTrack; // 0x108
	protected UIPopMenuSmallControler m_TrackPopMenu; // 0x110
	protected List<PopMenuData> mPopMenuDataList; // 0x118
	protected UIHudSceneEditTimelineResMgrPanelController m_ResMgrPanelController; // 0x120
	protected Coroutine m_ScrollToCoroutine; // 0x128
	[CompilerGenerated]
	private bool <IsClipDragging>k__BackingField; // 0x130
	private ulong m_StartPauseTime; // 0x138
	protected uint m_PauseTime; // 0x140
	protected KAOLGHLDAKI m_LastCameraMode; // 0x144
	protected UIHudSceneEditTimelineTrackController.KeyBase m_selectedKeyClip; // 0x148

	// Properties
	public abstract UIButton Play { get; }
	public abstract UIButton Pause { get; }
	public abstract UILabel Time { get; }
	public abstract GameObject TrackMenu { get; }
	public abstract UIButton PrevFrame { get; }
	public abstract UGCTimelineTickHeader Header { get; }
	public abstract UGCTimelineScrollView TrackScrollView { get; }
	public abstract UIPanel Panel { get; }
	public abstract UILabel LeftPlayheadTime { get; }
	public abstract UILabel RightPlayheadTime { get; }
	public abstract Transform LeftPlayhead { get; }
	public abstract Transform RightPlayhead { get; }
	public abstract UILabel LeftDiffTime { get; }
	public abstract UILabel RightDiffTime { get; }
	public abstract UIWidget LeftAutoMoveArea { get; }
	public abstract UIWidget RightAutoMoveArea { get; }
	protected SceneEditAgent m_Agent { get; }
	protected bool IsObjectEditing { get; }
	protected bool IsClipDragging { get; set; }
	private BNOIPMIBMLF m_SceneEditGame { get; }

	// Methods

	//  Slot: 78
	public abstract UIButton get_Play();

	//  Slot: 79
	public abstract UIButton get_Pause();

	//  Slot: 80
	public abstract UILabel get_Time();

	//  Slot: 81
	public abstract GameObject get_TrackMenu();

	//  Slot: 82
	public abstract UIButton get_PrevFrame();

	//  Slot: 83
	public abstract UGCTimelineTickHeader get_Header();

	//  Slot: 84
	public abstract UGCTimelineScrollView get_TrackScrollView();

	//  Slot: 85
	public abstract UIPanel get_Panel();

	//  Slot: 86
	public abstract UILabel get_LeftPlayheadTime();

	//  Slot: 87
	public abstract UILabel get_RightPlayheadTime();

	//  Slot: 88
	public abstract Transform get_LeftPlayhead();

	//  Slot: 89
	public abstract Transform get_RightPlayhead();

	//  Slot: 90
	public abstract UILabel get_LeftDiffTime();

	//  Slot: 91
	public abstract UILabel get_RightDiffTime();

	//  Slot: 92
	public abstract UIWidget get_LeftAutoMoveArea();

	//  Slot: 93
	public abstract UIWidget get_RightAutoMoveArea();

	// RVA: 0x285FB5C Offset: 0x285FB5C VA: 0x285FB5C
	protected SceneEditAgent get_m_Agent() { }

	// RVA: 0x285FC04 Offset: 0x285FC04 VA: 0x285FC04
	protected bool get_IsObjectEditing() { }

	[CompilerGenerated]
	// RVA: 0x285FD6C Offset: 0x285FD6C VA: 0x285FD6C
	protected bool get_IsClipDragging() { }

	[CompilerGenerated]
	// RVA: 0x285FD74 Offset: 0x285FD74 VA: 0x285FD74
	protected void set_IsClipDragging(bool value) { }

	// RVA: 0x285FD7C Offset: 0x285FD7C VA: 0x285FD7C
	private BNOIPMIBMLF get_m_SceneEditGame() { }

	// RVA: 0x285FE24 Offset: 0x285FE24 VA: 0x285FE24 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x285FE84 Offset: 0x285FE84 VA: 0x285FE84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2860594 Offset: 0x2860594 VA: 0x2860594 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2860DDC Offset: 0x2860DDC VA: 0x2860DDC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2860E40 Offset: 0x2860E40 VA: 0x2860E40
	protected void RefreshLeftFilterPopMenu() { }

	// RVA: 0x2861534 Offset: 0x2861534 VA: 0x2861534 Slot: 94
	protected virtual void OnTrackPopMenuSelected(object value) { }

	// RVA: 0x2861598 Offset: 0x2861598 VA: 0x2861598
	protected void SetSelectedSceneEditObj(UGCTimelineEditorTrackBaseWarp track) { }

	// RVA: 0x2861838 Offset: 0x2861838 VA: 0x2861838
	private void OnExitTimelineModeHandler() { }

	// RVA: 0x286189C Offset: 0x286189C VA: 0x286189C
	private void Update() { }

	// RVA: 0x2861A78 Offset: 0x2861A78 VA: 0x2861A78
	private void LateUpdate() { }

	// RVA: 0x2861B2C Offset: 0x2861B2C VA: 0x2861B2C Slot: 95
	protected virtual void OnLateUpdate() { }

	// RVA: 0x2861B88 Offset: 0x2861B88 VA: 0x2861B88
	protected void OnClickPlayButton() { }

	// RVA: 0x2861C2C Offset: 0x2861C2C VA: 0x2861C2C
	protected void RefreshPlayButton() { }

	// RVA: 0x2861960 Offset: 0x2861960 VA: 0x2861960
	protected void ForceGotoHeaderTime(float time, bool needGoto = true) { }

	// RVA: 0x2861D94 Offset: 0x2861D94 VA: 0x2861D94
	protected void ForceRefreshHeaderTime(bool needGoto = true) { }

	// RVA: 0x2861F88 Offset: 0x2861F88 VA: 0x2861F88 Slot: 96
	public virtual void SetViewData() { }

	// RVA: 0x2862558 Offset: 0x2862558 VA: 0x2862558
	protected void OnTimelineShowItemMgrHandler(UiHudSceneeditTimelineShowItemMgrContext ctx) { }

	// RVA: 0x28627E4 Offset: 0x28627E4 VA: 0x28627E4 Slot: 97
	protected virtual void OnSceneEditSelectedObjectHandler() { }

	// RVA: 0x2862840 Offset: 0x2862840 VA: 0x2862840
	protected void HideInspector() { }

	// RVA: 0x2862958 Offset: 0x2862958 VA: 0x2862958
	protected void ShowInspector() { }

	// RVA: 0x2862078 Offset: 0x2862078 VA: 0x2862078
	protected void RefreshInspectorState() { }

	// RVA: 0x28634DC Offset: 0x28634DC VA: 0x28634DC
	protected void OnShowSubTrackMgrHandler() { }

	// RVA: 0x2863684 Offset: 0x2863684 VA: 0x2863684
	private void OnApplicationPauseEvent(bool pause) { }

	// RVA: 0x28637D4 Offset: 0x28637D4 VA: 0x28637D4 Slot: 98
	protected virtual void OnRefreshSubTrackHandler(UiHudSceneeditTimelineSubTrackContext data) { }

	// RVA: 0x2863838 Offset: 0x2863838 VA: 0x2863838
	private void OnOpenMoreSettingAppear() { }

	// RVA: 0x28638A0 Offset: 0x28638A0 VA: 0x28638A0
	private void OnCloseMoreSettingAppear(bool showToggle) { }

	// RVA: 0x2863910 Offset: 0x2863910 VA: 0x2863910 Slot: 99
	protected virtual void OnClickNextFrameHandler() { }

	// RVA: 0x286396C Offset: 0x286396C VA: 0x286396C Slot: 100
	protected virtual void OnClickPrevFrameHandler() { }

	// RVA: 0x28639C8 Offset: 0x28639C8 VA: 0x28639C8 Slot: 101
	protected virtual void OnClickRecordingHandler() { }

	// RVA: 0x2863A60 Offset: 0x2863A60 VA: 0x2863A60
	protected void OnTimelineShowContentHandler() { }

	// RVA: 0x2863B84 Offset: 0x2863B84 VA: 0x2863B84
	protected void RefreshSceneEditSelected() { }

	// RVA: 0x28632AC Offset: 0x28632AC VA: 0x28632AC
	protected void ShowMutexRightView(UIPopupWindowController controller) { }

	// RVA: 0x2863CF4 Offset: 0x2863CF4 VA: 0x2863CF4 Slot: 102
	protected virtual void UpdateLeftPlayHead(float leftPos, float leftDiff) { }

	// RVA: 0x2864144 Offset: 0x2864144 VA: 0x2864144 Slot: 103
	protected virtual void UpdateRightPlayHead(float rightPos, float rightDiff) { }

	// RVA: 0x2864594 Offset: 0x2864594 VA: 0x2864594 Slot: 104
	protected virtual void OnRefreshOnPressSideBarandler(UiHudSceneeditTimelineOnpressSideBarTrackContext data) { }

	// RVA: 0x2864814 Offset: 0x2864814 VA: 0x2864814 Slot: 105
	protected virtual void OnRefreshOnPressKeyFrameHandler(UiHudSceneeditTimelineOnpressKeyframeTrackContext ctx) { }

	// RVA: 0x2864970 Offset: 0x2864970 VA: 0x2864970 Slot: 106
	protected virtual void OnRefreshOnPressClipHandler(UiHudSceneeditTimelineOnpressClipTrackContext data) { }

	// RVA: 0x2864B50 Offset: 0x2864B50 VA: 0x2864B50 Slot: 107
	protected virtual void OnRefreshDragSideBarHandler(UiHudSceneeditTimelineDragSideBarTrackContext ctx) { }

	// RVA: 0x2864D04 Offset: 0x2864D04 VA: 0x2864D04 Slot: 108
	protected virtual void OnRefreshDragKeyFrameHandler(float keyFramePos, float keyFrameDiff) { }

	// RVA: 0x2864E0C Offset: 0x2864E0C VA: 0x2864E0C Slot: 109
	protected virtual void OnRefreshDragClipHandler(UiHudSceneeditTimelineDragClipTrackContext data) { }

	// RVA: 0x2864EEC Offset: 0x2864EEC VA: 0x2864EEC
	private void OnRefreshKeyFrameValueHandler(UiHudSceneeditTimelineKeyframeValueUpdateContext data) { }

	// RVA: 0x2864F88 Offset: 0x2864F88 VA: 0x2864F88 Slot: 110
	protected virtual void RefreshTimelineFPVMode() { }

	// RVA: 0x2864FE4 Offset: 0x2864FE4 VA: 0x2864FE4
	protected bool IsPointInWidget(Vector2 screenPoint, UIWidget widget) { }

	// RVA: 0x2865180 Offset: 0x2865180 VA: 0x2865180 Slot: 111
	protected virtual void CheckInAutoMoveArea() { }

	// RVA: 0x2865344 Offset: 0x2865344 VA: 0x2865344
	protected void .ctor() { }

	// RVA: 0x28653D0 Offset: 0x28653D0 VA: 0x28653D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28653D8 Offset: 0x28653D8 VA: 0x28653D8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x28653E0 Offset: 0x28653E0 VA: 0x28653E0
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x28653E8 Offset: 0x28653E8 VA: 0x28653E8
	public void <>iFixBaseProxy_OnUIClose() { }
}
