// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCTimelineEditorTrackBaseWarp : IUGCTimelineEditorTrackBaseWarp, IEventContext // TypeDefIndex: 33132
{

	// Fields
	protected UGCTimelineEditorContext m_TimelineEditorContext; // 0x10
	[CompilerGenerated]
	private IUGCTimelineEditorTrack <TrackData>k__BackingField; // 0x18
	protected List<IUGCTimelineEditorTrackBaseWarp> m_ChildTracks; // 0x20
	[CompilerGenerated]
	private IUGCTimelineEditorTrackBaseWarp <ParentTrack>k__BackingField; // 0x28

	// Properties
	public IUGCTimelineEditorTrack TrackData { get; set; }
	public UGCTimelineEditorDefine.KeyFrameType KeyFrameType { get; }
	public string ActorSlotName { get; }
	public string TrackName { get; set; }
	public int TrackID { get; }
	public string EntityID { get; set; }
	public GAEAOKPPCHL TrackType { get; }
	public float StartTime { get; }
	public float EndTime { get; }
	public long ErrorCode { get; }
	public List<IUGCTimelineEditorTrackBaseWarp> ChildTracks { get; }
	public virtual IUGCTimelineEditorTrackBaseWarp ParentTrack { get; set; }
	public virtual string TrackValue { get; }
	public int PropID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x588D728 Offset: 0x588D728 VA: 0x588D728 Slot: 4
	public IUGCTimelineEditorTrack get_TrackData() { }

	[CompilerGenerated]
	// RVA: 0x588D730 Offset: 0x588D730 VA: 0x588D730
	protected void set_TrackData(IUGCTimelineEditorTrack value) { }

	// RVA: 0x588D738 Offset: 0x588D738 VA: 0x588D738 Slot: 12
	public UGCTimelineEditorDefine.KeyFrameType get_KeyFrameType() { }

	// RVA: 0x588D848 Offset: 0x588D848 VA: 0x588D848 Slot: 5
	public string get_ActorSlotName() { }

	// RVA: 0x588D958 Offset: 0x588D958 VA: 0x588D958 Slot: 13
	public string get_TrackName() { }

	// RVA: 0x588DA68 Offset: 0x588DA68 VA: 0x588DA68
	public void set_TrackName(string value) { }

	// RVA: 0x588DB70 Offset: 0x588DB70 VA: 0x588DB70 Slot: 14
	public int get_TrackID() { }

	// RVA: 0x588D144 Offset: 0x588D144 VA: 0x588D144 Slot: 7
	public string get_EntityID() { }

	// RVA: 0x588DC80 Offset: 0x588DC80 VA: 0x588DC80
	public void set_EntityID(string value) { }

	// RVA: 0x588D034 Offset: 0x588D034 VA: 0x588D034 Slot: 9
	public GAEAOKPPCHL get_TrackType() { }

	// RVA: 0x588D254 Offset: 0x588D254 VA: 0x588D254 Slot: 10
	public float get_StartTime() { }

	// RVA: 0x588D364 Offset: 0x588D364 VA: 0x588D364 Slot: 11
	public float get_EndTime() { }

	// RVA: 0x588DD88 Offset: 0x588DD88 VA: 0x588DD88
	public long get_ErrorCode() { }

	// RVA: 0x588CEA8 Offset: 0x588CEA8 VA: 0x588CEA8 Slot: 18
	public List<IUGCTimelineEditorTrackBaseWarp> get_ChildTracks() { }

	[CompilerGenerated]
	// RVA: 0x588DE98 Offset: 0x588DE98 VA: 0x588DE98 Slot: 36
	public virtual IUGCTimelineEditorTrackBaseWarp get_ParentTrack() { }

	[CompilerGenerated]
	// RVA: 0x588DEA0 Offset: 0x588DEA0 VA: 0x588DEA0 Slot: 37
	public virtual void set_ParentTrack(IUGCTimelineEditorTrackBaseWarp value) { }

	// RVA: 0x588DEA8 Offset: 0x588DEA8 VA: 0x588DEA8 Slot: 38
	public virtual string get_TrackValue() { }

	// RVA: 0x588DFC0 Offset: 0x588DFC0 VA: 0x588DFC0 Slot: 8
	public int get_PropID() { }

	// RVA: 0x588E0BC Offset: 0x588E0BC VA: 0x588E0BC
	public void set_PropID(int value) { }

	// RVA: 0x588E1D0 Offset: 0x588E1D0 VA: 0x588E1D0 Slot: 15
	public string GetTrackTitle() { }

	// RVA: 0x588E2E0 Offset: 0x588E2E0 VA: 0x588E2E0 Slot: 16
	public bool SetTrackTitle(string name) { }

	// RVA: 0x588A568 Offset: 0x588A568 VA: 0x588A568 Slot: 39
	public virtual void Create(IUGCTimelineEditorTrack data, UGCTimelineEditorContext Mgr) { }

	// RVA: 0x588B0A8 Offset: 0x588B0A8 VA: 0x588B0A8 Slot: 40
	public virtual void Load(IUGCTimelineEditorTrack data, UGCTimelineEditorContext Mgr) { }

	// RVA: 0x588E3E8 Offset: 0x588E3E8 VA: 0x588E3E8 Slot: 41
	public virtual void OnPreviewInitialized() { }

	// RVA: 0x588E444 Offset: 0x588E444 VA: 0x588E444 Slot: 42
	public virtual void OnRuntimeTrackCreated() { }

	// RVA: 0x588E4A0 Offset: 0x588E4A0 VA: 0x588E4A0 Slot: 43
	public virtual void Update(float deltaTime) { }

	// RVA: 0x588B4C4 Offset: 0x588B4C4 VA: 0x588B4C4 Slot: 44
	public virtual void Destroy() { }

	// RVA: 0x588E510 Offset: 0x588E510 VA: 0x588E510 Slot: 45
	public virtual void Serialized() { }

	// RVA: 0x588E72C Offset: 0x588E72C VA: 0x588E72C Slot: 46
	public virtual void Deserialize() { }

	// RVA: 0x588E788 Offset: 0x588E788 VA: 0x588E788 Slot: 47
	public virtual void AddChildTrack(IUGCTimelineEditorTrackBaseWarp track) { }

	// RVA: 0x588ED5C Offset: 0x588ED5C VA: 0x588ED5C Slot: 48
	public virtual void RemoveChildTrack(IUGCTimelineEditorTrackBaseWarp track) { }

	// RVA: 0x588F32C Offset: 0x588F32C VA: 0x588F32C Slot: 49
	public virtual bool HasChildTrack(int PropID) { }

	// RVA: 0x588F4C4 Offset: 0x588F4C4 VA: 0x588F4C4 Slot: 50
	public virtual void SetParentTrack(IUGCTimelineEditorTrackBaseWarp track) { }

	// RVA: 0x588F544 Offset: 0x588F544 VA: 0x588F544 Slot: 51
	public virtual void AddEditKeyFrame(UGCTimelineEditorKeyBase keyframe) { }

	// RVA: 0x588F7BC Offset: 0x588F7BC VA: 0x588F7BC Slot: 52
	public virtual void RemoveEditKeyFrame(UGCTimelineEditorKeyBase keyframe) { }

	// RVA: 0x588FD20 Offset: 0x588FD20 VA: 0x588FD20 Slot: 53
	public virtual void RemoveChildrenKeyFrame(float time) { }

	// RVA: 0x588FE34 Offset: 0x588FE34 VA: 0x588FE34 Slot: 54
	public virtual bool HasKeyFrame(float time) { }

	//  Slot: 55
	public abstract bool TryGetScopeKeyFrame(float time, float scope, out UGCTimelineEditorKeyBase keyFrameData);

	//  Slot: 56
	public abstract bool TryGetKeyFrame(float time, out UGCTimelineEditorKeyBase keyFrameData);

	// RVA: 0x588FFE4 Offset: 0x588FFE4 VA: 0x588FFE4 Slot: 35
	public long CheckValidateTrack() { }

	// RVA: 0x588C0C4 Offset: 0x588C0C4 VA: 0x588C0C4
	protected void .ctor() { }
}
