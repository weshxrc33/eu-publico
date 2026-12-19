// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelineEditorContext : IUGCTimelineEditorManager // TypeDefIndex: 33138
{

	// Fields
	private AEDLBHLOOGD m_TimelineEditorAsset; // 0x10
	private CGIAJEFBIAM m_TimelineRuntimeAsset; // 0x18
	private UGCTimelinePreviewMgr m_PreviewManager; // 0x20
	private List<IUGCTimelineEditorTrackBaseWarp> m_TrackWarps; // 0x28
	[CompilerGenerated]
	private bool <IsInSceneEditView>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <IsInspectorShowing>k__BackingField; // 0x31
	[CompilerGenerated]
	private bool <IsDragging>k__BackingField; // 0x32
	[CompilerGenerated]
	private bool <IsRecording>k__BackingField; // 0x33
	private bool m_IsSwitchCameraMute; // 0x34
	private IUGCTimelineEditorTrackBaseWarp m_CurrentTrackWarp; // 0x38
	private IUGCTimelineEditorTrackBaseWarp m_CurrentRealTrackWarp; // 0x40
	private UGCTimelineEditorKeyClip m_CurrentManuallySelectedKeyClip; // 0x48
	private TimelineModeButtonHandler m_handler; // 0x50

	// Properties
	public bool IsPlaying { get; }
	public UGCTimelinePreviewMgr Preview { get; }
	public List<IUGCTimelineEditorTrackBaseWarp> Tracks { get; }
	public string Name { get; }
	public List<BBJHNANHKOG> EntitySlots { get; }
	public string AssetID { get; }
	public float Duration { get; }
	public int FrameRate { get; }
	public int Mode { get; }
	public float Zoom { get; }
	public int Unit { get; }
	public float CurrentTime { get; }
	public bool IsInSceneEditView { get; set; }
	public bool IsInspectorShowing { get; set; }
	public bool IsDragging { get; set; }
	public bool IsRecording { get; set; }
	public bool IsSwitchCameraMute { get; set; }
	public bool IsCanEdit { get; }
	public IUGCTimelineEditorTrackBaseWarp CurrentTrackWarp { get; }
	public IUGCTimelineEditorTrackBaseWarp CurrentRealTrackWarp { get; }
	public UGCTimelineEditorKeyClip CurrentManuallySelectedKeyClip { get; }

	// Methods

	// RVA: 0x5892DE8 Offset: 0x5892DE8 VA: 0x5892DE8
	public bool get_IsPlaying() { }

	// RVA: 0x588ECFC Offset: 0x588ECFC VA: 0x588ECFC
	public UGCTimelinePreviewMgr get_Preview() { }

	// RVA: 0x5892E50 Offset: 0x5892E50 VA: 0x5892E50 Slot: 4
	public List<IUGCTimelineEditorTrackBaseWarp> get_Tracks() { }

	// RVA: 0x5892EB0 Offset: 0x5892EB0 VA: 0x5892EB0 Slot: 5
	public string get_Name() { }

	// RVA: 0x5892F60 Offset: 0x5892F60 VA: 0x5892F60
	public List<BBJHNANHKOG> get_EntitySlots() { }

	// RVA: 0x5893028 Offset: 0x5893028 VA: 0x5893028 Slot: 6
	public string get_AssetID() { }

	// RVA: 0x58930D0 Offset: 0x58930D0 VA: 0x58930D0 Slot: 7
	public float get_Duration() { }

	// RVA: 0x5893148 Offset: 0x5893148 VA: 0x5893148 Slot: 8
	public int get_FrameRate() { }

	// RVA: 0x58931C0 Offset: 0x58931C0 VA: 0x58931C0 Slot: 9
	public int get_Mode() { }

	// RVA: 0x5893238 Offset: 0x5893238 VA: 0x5893238 Slot: 10
	public float get_Zoom() { }

	// RVA: 0x58932B0 Offset: 0x58932B0 VA: 0x58932B0 Slot: 11
	public int get_Unit() { }

	// RVA: 0x5892D64 Offset: 0x5892D64 VA: 0x5892D64
	public float get_CurrentTime() { }

	[CompilerGenerated]
	// RVA: 0x5893328 Offset: 0x5893328 VA: 0x5893328
	public bool get_IsInSceneEditView() { }

	[CompilerGenerated]
	// RVA: 0x5893330 Offset: 0x5893330 VA: 0x5893330
	public void set_IsInSceneEditView(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5893338 Offset: 0x5893338 VA: 0x5893338
	public bool get_IsInspectorShowing() { }

	[CompilerGenerated]
	// RVA: 0x5893340 Offset: 0x5893340 VA: 0x5893340
	public void set_IsInspectorShowing(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5893348 Offset: 0x5893348 VA: 0x5893348
	public bool get_IsDragging() { }

	[CompilerGenerated]
	// RVA: 0x5893350 Offset: 0x5893350 VA: 0x5893350
	public void set_IsDragging(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5893358 Offset: 0x5893358 VA: 0x5893358
	public bool get_IsRecording() { }

	[CompilerGenerated]
	// RVA: 0x5893360 Offset: 0x5893360 VA: 0x5893360
	private void set_IsRecording(bool value) { }

	// RVA: 0x5893368 Offset: 0x5893368 VA: 0x5893368
	public bool get_IsSwitchCameraMute() { }

	// RVA: 0x58933C8 Offset: 0x58933C8 VA: 0x58933C8
	public void set_IsSwitchCameraMute(bool value) { }

	// RVA: 0x5893C1C Offset: 0x5893C1C VA: 0x5893C1C
	public bool get_IsCanEdit() { }

	// RVA: 0x5893E18 Offset: 0x5893E18 VA: 0x5893E18
	public bool CheckTrackMaxLimit() { }

	// RVA: 0x5894028 Offset: 0x5894028 VA: 0x5894028
	public IUGCTimelineEditorTrackBaseWarp get_CurrentTrackWarp() { }

	// RVA: 0x588F2CC Offset: 0x588F2CC VA: 0x588F2CC
	public IUGCTimelineEditorTrackBaseWarp get_CurrentRealTrackWarp() { }

	// RVA: 0x58916E0 Offset: 0x58916E0 VA: 0x58916E0
	public void SetCurrentTrackWarp(IUGCTimelineEditorTrackBaseWarp value) { }

	// RVA: 0x5894088 Offset: 0x5894088 VA: 0x5894088
	public void SetManuallySelectedKeyClip(UGCTimelineEditorKeyClip keyClip) { }

	// RVA: 0x58940F8 Offset: 0x58940F8 VA: 0x58940F8
	public UGCTimelineEditorKeyClip get_CurrentManuallySelectedKeyClip() { }

	// RVA: 0x5894158 Offset: 0x5894158 VA: 0x5894158
	public bool TryGetScopeKeyFrame(float time, float scope, out UGCTimelineEditorKeyBase keyFrameData) { }

	// RVA: 0x5893CF4 Offset: 0x5893CF4 VA: 0x5893CF4
	public bool HasKeyFrame(float time) { }

	// RVA: 0x58942AC Offset: 0x58942AC VA: 0x58942AC
	public bool TryGetKeyFrame(float time, out UGCTimelineEditorKeyBase keyFrameData) { }

	// RVA: 0x58943F4 Offset: 0x58943F4 VA: 0x58943F4
	public bool TryGetPropTrack(long PropID, out IUGCTimelineEditorTrackBaseWarp trackBaseWarp) { }

	// RVA: 0x5894660 Offset: 0x5894660 VA: 0x5894660
	public UGCTimelineEditorKeyBase AddEditKeyFrameAtCurrentTime() { }

	// RVA: 0x58950B0 Offset: 0x58950B0 VA: 0x58950B0
	public void AddEditKeyClipAtCurrentTime(Action<bool> callback) { }

	// RVA: 0x5895248 Offset: 0x5895248 VA: 0x5895248
	public void AddOrUpdatePropertyKeyFrame(UGCTimelineEditorKeyFrame editKeyFrame, int propID, string propertyName, DCJIINBALOC type, MutableValue value, bool dispatchEvent = true) { }

	// RVA: 0x5895440 Offset: 0x5895440 VA: 0x5895440
	public void AddOrUpdateArgumentKeyClip(UGCTimelineEditorKeyClip keyClip, string argumentName, string type, MutableValue value, bool dispatchEvent = true) { }

	// RVA: 0x5895600 Offset: 0x5895600 VA: 0x5895600
	public void RemoveCurrentTrack() { }

	// RVA: 0x5896024 Offset: 0x5896024 VA: 0x5896024
	public void RemoveCurrentKeyframe() { }

	// RVA: 0x5896274 Offset: 0x5896274 VA: 0x5896274
	public void RemoveCurrentKeyClip() { }

	// RVA: 0x58965E4 Offset: 0x58965E4 VA: 0x58965E4
	public void StopRecording() { }

	// RVA: 0x589676C Offset: 0x589676C VA: 0x589676C
	public void StartRecording() { }

	// RVA: 0x5893794 Offset: 0x5893794 VA: 0x5893794
	public void RefreshCameraPFVMode() { }

	// RVA: 0x5896884 Offset: 0x5896884 VA: 0x5896884
	public void .ctor() { }

	// RVA: 0x589696C Offset: 0x589696C VA: 0x589696C Slot: 14
	public void Load(AEDLBHLOOGD asset, CGIAJEFBIAM timelineData) { }

	// RVA: 0x5896FB0 Offset: 0x5896FB0 VA: 0x5896FB0 Slot: 15
	public void UnLoad() { }

	// RVA: 0x5896D10 Offset: 0x5896D10 VA: 0x5896D10
	public FKJIPCNKEHP GetRuntimeTrackData(int trackId) { }

	// RVA: 0x5897064 Offset: 0x5897064 VA: 0x5897064 Slot: 12
	public bool Serialized() { }

	// RVA: 0x58972E8 Offset: 0x58972E8 VA: 0x58972E8 Slot: 13
	public void Deserialize() { }

	// RVA: 0x5897344 Offset: 0x5897344 VA: 0x5897344 Slot: 16
	public void Destroy() { }

	// RVA: 0x5897470 Offset: 0x5897470 VA: 0x5897470 Slot: 17
	public void Play() { }

	// RVA: 0x5897510 Offset: 0x5897510 VA: 0x5897510 Slot: 19
	public void Stop() { }

	// RVA: 0x589756C Offset: 0x589756C VA: 0x589756C Slot: 20
	public void Pause() { }

	// RVA: 0x589760C Offset: 0x589760C VA: 0x589760C
	public void Update() { }

	[IDTag(1)]
	// RVA: 0x588C010 Offset: 0x588C010 VA: 0x588C010
	public void RefreshPreview() { }

	[IDTag(0)]
	// RVA: 0x588CF08 Offset: 0x588CF08 VA: 0x588CF08
	public void RefreshPreview(IUGCTimelineEditorTrackBaseWarp track) { }

	// RVA: 0x58976DC Offset: 0x58976DC VA: 0x58976DC Slot: 18
	public void SlowGoToTime(float newTime) { }

	[IDTag(1)]
	// RVA: 0x589778C Offset: 0x589778C VA: 0x589778C
	public bool HasTrack(string entityID, GAEAOKPPCHL trackType) { }

	[IDTag(0)]
	// RVA: 0x58979D4 Offset: 0x58979D4 VA: 0x58979D4 Slot: 21
	public bool HasTrack(string entityID) { }

	[IDTag(2)]
	// RVA: 0x5897B58 Offset: 0x5897B58 VA: 0x5897B58
	public bool HasTrack(GAEAOKPPCHL trackType) { }

	// RVA: 0x58904E4 Offset: 0x58904E4 VA: 0x58904E4
	public bool TryGetTrack(string entityID, out IUGCTimelineEditorTrackBaseWarp trackWarp) { }

	// RVA: 0x5890B34 Offset: 0x5890B34 VA: 0x5890B34
	public int GetTrackUniqueID() { }

	// RVA: 0x58906B8 Offset: 0x58906B8 VA: 0x58906B8
	public bool CheckActorSlotNameValid(string slotName) { }

	// RVA: 0x58907F0 Offset: 0x58907F0 VA: 0x58907F0
	public string GetValidSlotName(string name) { }

	// RVA: 0x5891CB8 Offset: 0x5891CB8 VA: 0x5891CB8
	public string GetValidTrackName(GAEAOKPPCHL trackType, string name) { }

	// RVA: 0x5891098 Offset: 0x5891098 VA: 0x5891098
	public void AddTrack(IUGCTimelineEditorTrackBaseWarp trackWarp, IUGCTimelineEditorTrack trackData) { }

	// RVA: 0x58957C4 Offset: 0x58957C4 VA: 0x58957C4
	public void RemoveChildTrack(IUGCTimelineEditorTrackBaseWarp childTrackWarp) { }

	// RVA: 0x5895B14 Offset: 0x5895B14 VA: 0x5895B14
	public void RemoveTrack(IUGCTimelineEditorTrack trackData) { }

	// RVA: 0x588A5FC Offset: 0x588A5FC VA: 0x588A5FC
	public void AddEntitySlotData(string entityID, string actorSlotName) { }

	// RVA: 0x5881128 Offset: 0x5881128 VA: 0x5881128
	public string GetEntityIDFromEntitySlots(string actorSlotName) { }

	// RVA: 0x5880054 Offset: 0x5880054 VA: 0x5880054
	public string GetSceneEditNameFromActorName(string actorSlotName) { }

	[IDTag(1)]
	// RVA: 0x5880D90 Offset: 0x5880D90 VA: 0x5880D90
	public void RemoveEntitySlotData(string actorSlotName) { }

	[IDTag(0)]
	// RVA: 0x588B30C Offset: 0x588B30C VA: 0x588B30C
	public void RemoveEntitySlotData(string entityID, string actorSlotName) { }

	// RVA: 0x5897D30 Offset: 0x5897D30 VA: 0x5897D30
	public void UpdateKeyFrameTime(UGCTimelineEditorKeyBase keyFrameData, float time, bool dispatch = true) { }

	// RVA: 0x5897FBC Offset: 0x5897FBC VA: 0x5897FBC
	public void UpdateKeyFrameDuration(UGCTimelineEditorKeyClip keyFrameData, float duration, bool dispatch = true) { }

	// RVA: 0x588BE54 Offset: 0x588BE54 VA: 0x588BE54
	public void RefreshDuration() { }

	// RVA: 0x5898244 Offset: 0x5898244 VA: 0x5898244
	private float GetTrackDuration(IUGCTimelineEditorTrackBaseWarp track) { }

	// RVA: 0x5898558 Offset: 0x5898558 VA: 0x5898558
	public bool CheckShowInInspector(int propID) { }

	// RVA: 0x5898650 Offset: 0x5898650 VA: 0x5898650
	public List<UGCTimelineEditRule> GetTimelineRuleTips() { }

	// RVA: 0x5898768 Offset: 0x5898768 VA: 0x5898768
	public void SetAdjuestButtonHandler(TimelineModeButtonHandler handler) { }

	// RVA: 0x58987D8 Offset: 0x58987D8 VA: 0x58987D8
	public void RefreshAdjuestButton() { }

	// RVA: 0x58966F8 Offset: 0x58966F8 VA: 0x58966F8
	public void RefreshTransformToolsState() { }

	// RVA: 0x58988C8 Offset: 0x58988C8 VA: 0x58988C8
	public void SetTimelineSettingIcon(bool highlight) { }

	// RVA: 0x5898948 Offset: 0x5898948 VA: 0x5898948
	public void SetAddSutTrackIcon(bool highlight) { }

	// RVA: 0x58989C8 Offset: 0x58989C8 VA: 0x58989C8
	public void SetAdjuestExpand(bool expand) { }

	// RVA: 0x5898A48 Offset: 0x5898A48 VA: 0x5898A48
	public SceneEditItemAdjust.ButtonState GetAdjuestShowState() { }

	// RVA: 0x58990A8 Offset: 0x58990A8 VA: 0x58990A8
	private SceneEditItemAdjust.ButtonState ShowPropertyTrackAdjustState() { }

	// RVA: 0x5898D04 Offset: 0x5898D04 VA: 0x5898D04
	private SceneEditItemAdjust.ButtonState ShowEntityTrackAdjustState() { }

	// RVA: 0x5899878 Offset: 0x5899878 VA: 0x5899878
	private SceneEditItemAdjust.ButtonState ShowEventTrackAdjustState() { }

	// RVA: 0x5899570 Offset: 0x5899570 VA: 0x5899570
	private SceneEditItemAdjust.ButtonState ShowCameraTrackAdjustState() { }

	// RVA: 0x58993B0 Offset: 0x58993B0 VA: 0x58993B0
	private SceneEditItemAdjust.ButtonState ShowNPCTrackAdjustState() { }

	// RVA: 0x5899804 Offset: 0x5899804 VA: 0x5899804
	private SceneEditItemAdjust.ButtonState ShowSubTrackAdjustState() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TimelineState // TypeDefIndex: 33136
{

	// Fields
	public int value__; // 0x0
	public const UGCTimelineEditorContext.TimelineState None = 0;
	public const UGCTimelineEditorContext.TimelineState Pause = 1;
	public const UGCTimelineEditorContext.TimelineState Play = 2;
	public const UGCTimelineEditorContext.TimelineState Stop = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 33137
{

	// Fields
	public UGCTimelineEditorContext <>4__this; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x5895240 Offset: 0x5895240 VA: 0x5895240
	public void .ctor() { }

	// RVA: 0x5899A38 Offset: 0x5899A38 VA: 0x5899A38
	internal void <AddEditKeyClipAtCurrentTime>b__0(bool value, UGCTimelineEditorKeyBase frameData) { }
}
