// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCTimelineEditorTrack : IUGCTimelineEditorTrack // TypeDefIndex: 33128
{

	// Fields
	[CompilerGenerated]
	private FKJIPCNKEHP <RuntimeData>k__BackingField; // 0x10
	[CompilerGenerated]
	private KMNBHOAMJJM <EditorData>k__BackingField; // 0x18
	[CompilerGenerated]
	private List<IUGCTimelineEditorTrack> <ChildTracks>k__BackingField; // 0x20
	[CompilerGenerated]
	private UGCTimelineEditTracksConfig <TrackConfig>k__BackingField; // 0x28
	[CompilerGenerated]
	private long <ErrorCode>k__BackingField; // 0x30
	protected UGCVarValueDataV2 m_ActorSlotName; // 0x38
	private List<UGCTimelineEditorKeyBase> m_Keyframes; // 0x40

	// Properties
	public FKJIPCNKEHP RuntimeData { get; set; }
	public KMNBHOAMJJM EditorData { get; set; }
	public List<IUGCTimelineEditorTrack> ChildTracks { get; set; }
	protected UGCTimelineEditTracksConfig TrackConfig { get; set; }
	public string TrackName { get; set; }
	public int TrackID { get; }
	public long ErrorCode { get; set; }
	public UGCTimelineEditorDefine.KeyFrameType KeyFrameType { get; }
	public UGCTimelineEditorDefine.RelationType RelationType { get; }
	public string EntityID { get; set; }
	public virtual string ActorSlotName { get; set; }
	public GAEAOKPPCHL TrackType { get; set; }
	public float StartTime { get; set; }
	public float EndTime { get; set; }
	public OOAEJJAGBLC EditMapValue { get; }
	public List<UGCTimelineEditorKeyBase> Keyframes { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x58871E8 Offset: 0x58871E8 VA: 0x58871E8 Slot: 4
	public FKJIPCNKEHP get_RuntimeData() { }

	[CompilerGenerated]
	// RVA: 0x58871F0 Offset: 0x58871F0 VA: 0x58871F0
	protected void set_RuntimeData(FKJIPCNKEHP value) { }

	[CompilerGenerated]
	// RVA: 0x58871F8 Offset: 0x58871F8 VA: 0x58871F8 Slot: 5
	public KMNBHOAMJJM get_EditorData() { }

	[CompilerGenerated]
	// RVA: 0x5887200 Offset: 0x5887200 VA: 0x5887200
	private void set_EditorData(KMNBHOAMJJM value) { }

	[CompilerGenerated]
	// RVA: 0x5887208 Offset: 0x5887208 VA: 0x5887208 Slot: 7
	public List<IUGCTimelineEditorTrack> get_ChildTracks() { }

	[CompilerGenerated]
	// RVA: 0x5887210 Offset: 0x5887210 VA: 0x5887210
	private void set_ChildTracks(List<IUGCTimelineEditorTrack> value) { }

	[CompilerGenerated]
	// RVA: 0x5887218 Offset: 0x5887218 VA: 0x5887218
	protected UGCTimelineEditTracksConfig get_TrackConfig() { }

	[CompilerGenerated]
	// RVA: 0x5887220 Offset: 0x5887220 VA: 0x5887220
	private void set_TrackConfig(UGCTimelineEditTracksConfig value) { }

	// RVA: 0x5887228 Offset: 0x5887228 VA: 0x5887228 Slot: 8
	public string get_TrackName() { }

	// RVA: 0x5887290 Offset: 0x5887290 VA: 0x5887290 Slot: 9
	public void set_TrackName(string value) { }

	// RVA: 0x5887304 Offset: 0x5887304 VA: 0x5887304 Slot: 10
	public int get_TrackID() { }

	[CompilerGenerated]
	// RVA: 0x588736C Offset: 0x588736C VA: 0x588736C Slot: 23
	public long get_ErrorCode() { }

	[CompilerGenerated]
	// RVA: 0x5887374 Offset: 0x5887374 VA: 0x5887374
	protected void set_ErrorCode(long value) { }

	// RVA: 0x588737C Offset: 0x588737C VA: 0x588737C Slot: 15
	public UGCTimelineEditorDefine.KeyFrameType get_KeyFrameType() { }

	// RVA: 0x58873E4 Offset: 0x58873E4 VA: 0x58873E4 Slot: 16
	public UGCTimelineEditorDefine.RelationType get_RelationType() { }

	// RVA: 0x588744C Offset: 0x588744C VA: 0x588744C Slot: 13
	public string get_EntityID() { }

	// RVA: 0x58874B4 Offset: 0x58874B4 VA: 0x58874B4 Slot: 14
	public void set_EntityID(string value) { }

	// RVA: 0x5887528 Offset: 0x5887528 VA: 0x5887528 Slot: 41
	public virtual string get_ActorSlotName() { }

	// RVA: 0x58875D0 Offset: 0x58875D0 VA: 0x58875D0 Slot: 42
	public virtual void set_ActorSlotName(string value) { }

	// RVA: 0x5886A08 Offset: 0x5886A08 VA: 0x5886A08 Slot: 17
	public GAEAOKPPCHL get_TrackType() { }

	// RVA: 0x5887650 Offset: 0x5887650 VA: 0x5887650 Slot: 18
	public void set_TrackType(GAEAOKPPCHL value) { }

	// RVA: 0x58876C0 Offset: 0x58876C0 VA: 0x58876C0 Slot: 19
	public float get_StartTime() { }

	// RVA: 0x5885B4C Offset: 0x5885B4C VA: 0x5885B4C Slot: 20
	public void set_StartTime(float value) { }

	// RVA: 0x5887728 Offset: 0x5887728 VA: 0x5887728 Slot: 21
	public float get_EndTime() { }

	// RVA: 0x5885BC8 Offset: 0x5885BC8 VA: 0x5885BC8 Slot: 22
	public void set_EndTime(float value) { }

	// RVA: 0x5885234 Offset: 0x5885234 VA: 0x5885234
	public OOAEJJAGBLC get_EditMapValue() { }

	// RVA: 0x5884E90 Offset: 0x5884E90 VA: 0x5884E90 Slot: 6
	public List<UGCTimelineEditorKeyBase> get_Keyframes() { }

	// RVA: 0x5887790 Offset: 0x5887790 VA: 0x5887790 Slot: 43
	public virtual string GetTrackTitle() { }

	// RVA: 0x5887824 Offset: 0x5887824 VA: 0x5887824 Slot: 44
	public virtual bool SetTrackTitle(string name) { }

	// RVA: 0x5883FB4 Offset: 0x5883FB4 VA: 0x5883FB4 Slot: 45
	public virtual void Create(GAEAOKPPCHL trackType, string TrackName, int TrackID) { }

	[IDTag(1)]
	// RVA: 0x58878F8 Offset: 0x58878F8 VA: 0x58878F8
	public void Deserialize(FKJIPCNKEHP runtimeData, KMNBHOAMJJM editorData) { }

	[IDTag(0)]
	// RVA: 0x5886520 Offset: 0x5886520 VA: 0x5886520 Slot: 46
	public virtual void Deserialize() { }

	// RVA: 0x5887A8C Offset: 0x5887A8C VA: 0x5887A8C Slot: 47
	public virtual void Serialized() { }

	// RVA: 0x5887B80 Offset: 0x5887B80 VA: 0x5887B80 Slot: 28
	public void AddChildTrack(IUGCTimelineEditorTrack track) { }

	// RVA: 0x5887ECC Offset: 0x5887ECC VA: 0x5887ECC Slot: 29
	public void RemoveChildTrack(IUGCTimelineEditorTrack track) { }

	// RVA: 0x58880EC Offset: 0x58880EC VA: 0x58880EC Slot: 30
	public bool HasKeyFrame(float time) { }

	// RVA: 0x5888278 Offset: 0x5888278 VA: 0x5888278 Slot: 31
	public bool TryGetKeyFrame(float time, out UGCTimelineEditorKeyBase keyframe) { }

	// RVA: 0x5888438 Offset: 0x5888438 VA: 0x5888438 Slot: 35
	public bool TryGetAllChildKeyFrame(float time, ref List<UGCTimelineEditorKeyBase> list) { }

	// RVA: 0x58886BC Offset: 0x58886BC VA: 0x58886BC Slot: 48
	public virtual void AddKeyFrame(UGCTimelineEditorKeyBase keyframe) { }

	[IDTag(0)]
	// RVA: 0x5888BF4 Offset: 0x5888BF4 VA: 0x5888BF4 Slot: 34
	public void RemoveKeyFrame(UGCTimelineEditorKeyBase keyframe) { }

	[IDTag(1)]
	// RVA: 0x5888E64 Offset: 0x5888E64 VA: 0x5888E64 Slot: 49
	public virtual void RemoveKeyFrame(float time) { }

	// RVA: 0x588934C Offset: 0x588934C VA: 0x588934C Slot: 36
	public bool RefreshKeyFrame() { }

	// RVA: 0x5886468 Offset: 0x5886468 VA: 0x5886468 Slot: 50
	public virtual void RefreshTrackTime() { }

	// RVA: 0x5889C18 Offset: 0x5889C18 VA: 0x5889C18 Slot: 38
	public string GetValue(string key) { }

	// RVA: 0x5889D58 Offset: 0x5889D58 VA: 0x5889D58 Slot: 39
	public void SetValue(string key, string value) { }

	// RVA: 0x58852B4 Offset: 0x58852B4 VA: 0x58852B4
	protected UGCVarValueDataV2 GetMapValue(OOAEJJAGBLC mapValue, string key) { }

	// RVA: 0x5885508 Offset: 0x5885508 VA: 0x5885508
	protected UGCVarValueDataV2 GetOrCreateMapValue(OOAEJJAGBLC mapValue, string key) { }

	// RVA: 0x5884F0C Offset: 0x5884F0C VA: 0x5884F0C Slot: 51
	public virtual long CheckValidateTrack() { }

	// RVA: 0x5884DE8 Offset: 0x5884DE8 VA: 0x5884DE8
	protected void SetErrorCode(UGCTimelineEditorErrorCode type, bool value) { }

	// RVA: 0x5886404 Offset: 0x5886404 VA: 0x5886404
	protected void .ctor() { }
}
