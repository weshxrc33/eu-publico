// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCTimelineEditorTrack // TypeDefIndex: 33155
{

	// Properties
	public abstract FKJIPCNKEHP RuntimeData { get; }
	public abstract KMNBHOAMJJM EditorData { get; }
	public abstract List<UGCTimelineEditorKeyBase> Keyframes { get; }
	public abstract List<IUGCTimelineEditorTrack> ChildTracks { get; }
	public abstract string TrackName { get; set; }
	public abstract int TrackID { get; }
	public abstract string ActorSlotName { get; set; }
	public abstract string EntityID { get; set; }
	public abstract UGCTimelineEditorDefine.KeyFrameType KeyFrameType { get; }
	public abstract UGCTimelineEditorDefine.RelationType RelationType { get; }
	public abstract GAEAOKPPCHL TrackType { get; set; }
	public abstract float StartTime { get; set; }
	public abstract float EndTime { get; set; }
	public abstract long ErrorCode { get; }

	// Methods

	//  Slot: 0
	public abstract FKJIPCNKEHP get_RuntimeData();

	//  Slot: 1
	public abstract KMNBHOAMJJM get_EditorData();

	//  Slot: 2
	public abstract List<UGCTimelineEditorKeyBase> get_Keyframes();

	//  Slot: 3
	public abstract List<IUGCTimelineEditorTrack> get_ChildTracks();

	//  Slot: 4
	public abstract string get_TrackName();

	//  Slot: 5
	public abstract void set_TrackName(string value);

	//  Slot: 6
	public abstract int get_TrackID();

	//  Slot: 7
	public abstract string get_ActorSlotName();

	//  Slot: 8
	public abstract void set_ActorSlotName(string value);

	//  Slot: 9
	public abstract string get_EntityID();

	//  Slot: 10
	public abstract void set_EntityID(string value);

	//  Slot: 11
	public abstract UGCTimelineEditorDefine.KeyFrameType get_KeyFrameType();

	//  Slot: 12
	public abstract UGCTimelineEditorDefine.RelationType get_RelationType();

	//  Slot: 13
	public abstract GAEAOKPPCHL get_TrackType();

	//  Slot: 14
	public abstract void set_TrackType(GAEAOKPPCHL value);

	//  Slot: 15
	public abstract float get_StartTime();

	//  Slot: 16
	public abstract void set_StartTime(float value);

	//  Slot: 17
	public abstract float get_EndTime();

	//  Slot: 18
	public abstract void set_EndTime(float value);

	//  Slot: 19
	public abstract long get_ErrorCode();

	//  Slot: 20
	public abstract string GetTrackTitle();

	//  Slot: 21
	public abstract bool SetTrackTitle(string name);

	//  Slot: 22
	public abstract void Serialized();

	//  Slot: 23
	public abstract void Deserialize();

	//  Slot: 24
	public abstract void AddChildTrack(IUGCTimelineEditorTrack track);

	//  Slot: 25
	public abstract void RemoveChildTrack(IUGCTimelineEditorTrack track);

	//  Slot: 26
	public abstract bool HasKeyFrame(float time);

	//  Slot: 27
	public abstract bool TryGetKeyFrame(float time, out UGCTimelineEditorKeyBase keyframe);

	//  Slot: 28
	public abstract void AddKeyFrame(UGCTimelineEditorKeyBase keyframe);

	//  Slot: 29
	public abstract void RemoveKeyFrame(float keyframeTime);

	//  Slot: 30
	public abstract void RemoveKeyFrame(UGCTimelineEditorKeyBase keyframe);

	//  Slot: 31
	public abstract bool TryGetAllChildKeyFrame(float time, ref List<UGCTimelineEditorKeyBase> keyframe);

	//  Slot: 32
	public abstract bool RefreshKeyFrame();

	//  Slot: 33
	public abstract void RefreshTrackTime();

	//  Slot: 34
	public abstract string GetValue(string key);

	//  Slot: 35
	public abstract void SetValue(string key, string value);

	//  Slot: 36
	public abstract long CheckValidateTrack();
}
