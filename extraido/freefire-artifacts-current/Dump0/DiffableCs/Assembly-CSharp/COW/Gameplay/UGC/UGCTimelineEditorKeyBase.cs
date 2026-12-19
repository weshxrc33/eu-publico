// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCTimelineEditorKeyBase // TypeDefIndex: 33117
{

	// Fields
	public const string KEYFRAME_ERROR_KEY = "ERROR";
	protected KIBACJOLFED m_runtimKeyFrameData; // 0x10
	protected MNMHPMOMHIP m_editKeyFrameData; // 0x18
	[CompilerGenerated]
	private ulong <LastEditTime>k__BackingField; // 0x20
	protected IUGCTimelineEditorTrack m_Track; // 0x28

	// Properties
	public KIBACJOLFED RuntimeKeyframe { get; }
	public MNMHPMOMHIP EditKeyframe { get; }
	public bool IsOnlyEditKey { get; }
	public ulong LastEditTime { get; set; }
	public int UniqueId { get; }
	public IUGCTimelineEditorTrack Track { get; set; }
	public virtual float Time { get; set; }
	public virtual float Duration { get; set; }
	public virtual long ErrorCode { get; set; }
	public OOAEJJAGBLC EditMapValue { get; }

	// Methods

	// RVA: 0x5882378 Offset: 0x5882378 VA: 0x5882378
	public KIBACJOLFED get_RuntimeKeyframe() { }

	// RVA: 0x58823D8 Offset: 0x58823D8 VA: 0x58823D8
	public MNMHPMOMHIP get_EditKeyframe() { }

	// RVA: 0x5882438 Offset: 0x5882438 VA: 0x5882438
	public bool get_IsOnlyEditKey() { }

	[CompilerGenerated]
	// RVA: 0x58824A0 Offset: 0x58824A0 VA: 0x58824A0
	public ulong get_LastEditTime() { }

	[CompilerGenerated]
	// RVA: 0x58824A8 Offset: 0x58824A8 VA: 0x58824A8
	protected void set_LastEditTime(ulong value) { }

	// RVA: 0x58824B0 Offset: 0x58824B0 VA: 0x58824B0
	public int get_UniqueId() { }

	// RVA: 0x5882298 Offset: 0x5882298 VA: 0x5882298
	public IUGCTimelineEditorTrack get_Track() { }

	// RVA: 0x5882520 Offset: 0x5882520 VA: 0x5882520
	public void set_Track(IUGCTimelineEditorTrack value) { }

	// RVA: 0x5882590 Offset: 0x5882590 VA: 0x5882590 Slot: 4
	public virtual float get_Time() { }

	// RVA: 0x58825F8 Offset: 0x58825F8 VA: 0x58825F8 Slot: 5
	public virtual void set_Time(float value) { }

	// RVA: 0x58826C4 Offset: 0x58826C4 VA: 0x58826C4 Slot: 6
	public virtual float get_Duration() { }

	// RVA: 0x58804A4 Offset: 0x58804A4 VA: 0x58804A4 Slot: 7
	public virtual void set_Duration(float value) { }

	// RVA: 0x588272C Offset: 0x588272C VA: 0x588272C Slot: 8
	public virtual long get_ErrorCode() { }

	// RVA: 0x588284C Offset: 0x588284C VA: 0x588284C Slot: 9
	public virtual void set_ErrorCode(long value) { }

	// RVA: 0x58819FC Offset: 0x58819FC VA: 0x58819FC
	public OOAEJJAGBLC get_EditMapValue() { }

	[IDTag(0)]
	// RVA: 0x587F094 Offset: 0x587F094 VA: 0x587F094 Slot: 10
	public virtual void Create(float time) { }

	[IDTag(2)]
	// RVA: 0x588297C Offset: 0x588297C VA: 0x588297C Slot: 11
	public virtual void Create(MNMHPMOMHIP editKeyFrame) { }

	[IDTag(1)]
	// RVA: 0x58829EC Offset: 0x58829EC VA: 0x58829EC Slot: 12
	public virtual void Create(KIBACJOLFED keyFrameData) { }

	[IDTag(3)]
	// RVA: 0x5882B4C Offset: 0x5882B4C VA: 0x5882B4C Slot: 13
	public virtual void Create(KIBACJOLFED rKeyframe, MNMHPMOMHIP eKeyframe) { }

	// RVA: 0x587F260 Offset: 0x587F260 VA: 0x587F260 Slot: 14
	public virtual void Serialized() { }

	// RVA: 0x5880D34 Offset: 0x5880D34 VA: 0x5880D34 Slot: 15
	public virtual void Destroy() { }

	// RVA: 0x587FEA8 Offset: 0x587FEA8 VA: 0x587FEA8
	protected UGCVarValueDataV2 GetMapValue(OOAEJJAGBLC mapValue, string key) { }

	// RVA: 0x5880858 Offset: 0x5880858 VA: 0x5880858
	protected UGCVarValueDataV2 GetOrCreateMapValue(OOAEJJAGBLC mapValue, string key) { }

	// RVA: 0x587EF28 Offset: 0x587EF28 VA: 0x587EF28
	protected void SetErrorCode(UGCTimelineEditorErrorCode type, bool value) { }

	// RVA: 0x587F32C Offset: 0x587F32C VA: 0x587F32C Slot: 16
	public virtual long CheckValidateKeyFrame() { }

	// RVA: 0x5882BE0 Offset: 0x5882BE0 VA: 0x5882BE0
	protected void .ctor() { }
}
