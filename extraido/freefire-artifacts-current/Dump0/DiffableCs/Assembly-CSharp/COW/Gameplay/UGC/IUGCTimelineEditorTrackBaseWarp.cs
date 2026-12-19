// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCTimelineEditorTrackBaseWarp // TypeDefIndex: 33156
{

	// Properties
	public abstract IUGCTimelineEditorTrack TrackData { get; }
	public abstract string ActorSlotName { get; }
	public abstract string TrackValue { get; }
	public abstract string EntityID { get; }
	public abstract int PropID { get; }
	public abstract GAEAOKPPCHL TrackType { get; }
	public abstract float StartTime { get; }
	public abstract float EndTime { get; }
	public abstract UGCTimelineEditorDefine.KeyFrameType KeyFrameType { get; }
	public abstract string TrackName { get; }
	public abstract int TrackID { get; }
	public abstract IUGCTimelineEditorTrackBaseWarp ParentTrack { get; }
	public abstract List<IUGCTimelineEditorTrackBaseWarp> ChildTracks { get; }

	// Methods

	//  Slot: 0
	public abstract IUGCTimelineEditorTrack get_TrackData();

	//  Slot: 1
	public abstract string get_ActorSlotName();

	//  Slot: 2
	public abstract string get_TrackValue();

	//  Slot: 3
	public abstract string get_EntityID();

	//  Slot: 4
	public abstract int get_PropID();

	//  Slot: 5
	public abstract GAEAOKPPCHL get_TrackType();

	//  Slot: 6
	public abstract float get_StartTime();

	//  Slot: 7
	public abstract float get_EndTime();

	//  Slot: 8
	public abstract UGCTimelineEditorDefine.KeyFrameType get_KeyFrameType();

	//  Slot: 9
	public abstract string get_TrackName();

	//  Slot: 10
	public abstract int get_TrackID();

	//  Slot: 11
	public abstract string GetTrackTitle();

	//  Slot: 12
	public abstract bool SetTrackTitle(string name);

	//  Slot: 13
	public abstract IUGCTimelineEditorTrackBaseWarp get_ParentTrack();

	//  Slot: 14
	public abstract List<IUGCTimelineEditorTrackBaseWarp> get_ChildTracks();

	//  Slot: 15
	public abstract void Create(IUGCTimelineEditorTrack data, UGCTimelineEditorContext Mgr);

	//  Slot: 16
	public abstract void OnPreviewInitialized();

	//  Slot: 17
	public abstract void OnRuntimeTrackCreated();

	//  Slot: 18
	public abstract void Update(float deltaTime);

	//  Slot: 19
	public abstract void Destroy();

	//  Slot: 20
	public abstract void Serialized();

	//  Slot: 21
	public abstract void Deserialize();

	//  Slot: 22
	public abstract void AddChildTrack(IUGCTimelineEditorTrackBaseWarp track);

	//  Slot: 23
	public abstract void RemoveChildTrack(IUGCTimelineEditorTrackBaseWarp track);

	//  Slot: 24
	public abstract bool HasChildTrack(int PropID);

	//  Slot: 25
	public abstract void AddEditKeyFrame(UGCTimelineEditorKeyBase keyframe);

	//  Slot: 26
	public abstract void RemoveEditKeyFrame(UGCTimelineEditorKeyBase keyframe);

	//  Slot: 27
	public abstract void RemoveChildrenKeyFrame(float time);

	//  Slot: 28
	public abstract bool HasKeyFrame(float time);

	//  Slot: 29
	public abstract bool TryGetScopeKeyFrame(float time, float scope, out UGCTimelineEditorKeyBase keyFrameData);

	//  Slot: 30
	public abstract bool TryGetKeyFrame(float time, out UGCTimelineEditorKeyBase keyFrameData);

	//  Slot: 31
	public abstract long CheckValidateTrack();
}
