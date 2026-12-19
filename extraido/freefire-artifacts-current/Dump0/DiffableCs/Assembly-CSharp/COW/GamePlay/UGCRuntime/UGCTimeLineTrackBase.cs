// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineTrackBase : IUGCTimelineTrack // TypeDefIndex: 38499
{

	// Fields
	protected IUGCTimeLine m_TimeLine; // 0x10
	protected FKJIPCNKEHP m_Res; // 0x18
	protected GAEAOKPPCHL m_TrackType; // 0x20
	protected int m_UpdateOrder; // 0x24
	protected int m_TrackId; // 0x28
	protected IUGCTimelineTrack m_ParentTrack; // 0x30
	protected List<IUGCTimelineTrack> m_ChildTracks; // 0x38
	protected int m_LastEnterKeyFrameIndex; // 0x40
	protected bool m_IsActive; // 0x44
	protected KIBACJOLFED m_CurActiveKeyFrame; // 0x48
	private bool m_IsDisable; // 0x50

	// Properties
	public int LastEnterKeyFrameIndex { get; }
	public virtual bool IsDisable { get; set; }

	// Methods

	// RVA: 0x700444C Offset: 0x700444C VA: 0x700444C Slot: 7
	public int GetTrackId() { }

	// RVA: 0x700F528 Offset: 0x700F528 VA: 0x700F528
	public int get_LastEnterKeyFrameIndex() { }

	// RVA: 0x700CD14 Offset: 0x700CD14 VA: 0x700CD14 Slot: 25
	public virtual bool get_IsDisable() { }

	// RVA: 0x700CDF8 Offset: 0x700CDF8 VA: 0x700CDF8 Slot: 26
	public virtual void set_IsDisable(bool value) { }

	// RVA: 0x7005B40 Offset: 0x7005B40 VA: 0x7005B40 Slot: 27
	public virtual bool Init(IUGCTimeLine timeLine, FKJIPCNKEHP res) { }

	// RVA: 0x700F588 Offset: 0x700F588 VA: 0x700F588
	public KIBACJOLFED GetKeyFrameData(int index) { }

	// RVA: 0x7005E3C Offset: 0x7005E3C VA: 0x7005E3C Slot: 28
	public virtual void Destroy() { }

	// RVA: 0x700F668 Offset: 0x700F668 VA: 0x700F668 Slot: 29
	public virtual GAEAOKPPCHL GetUGCTimelineTrackType() { }

	// RVA: 0x700F6E0 Offset: 0x700F6E0 VA: 0x700F6E0 Slot: 30
	public virtual int GetUpdateOrder() { }

	// RVA: 0x700F740 Offset: 0x700F740 VA: 0x700F740 Slot: 31
	public virtual List<IUGCTimelineTrack> GetChildTracks() { }

	// RVA: 0x700F7A0 Offset: 0x700F7A0 VA: 0x700F7A0 Slot: 32
	public virtual void AddChildTrack(IUGCTimelineTrack track) { }

	// RVA: 0x700F92C Offset: 0x700F92C VA: 0x700F92C Slot: 33
	public virtual void RevmeChildTrack(IUGCTimelineTrack track) { }

	// RVA: 0x700FA58 Offset: 0x700FA58 VA: 0x700FA58 Slot: 34
	public virtual void SetParentTrack(IUGCTimelineTrack track) { }

	// RVA: 0x700FAC8 Offset: 0x700FAC8 VA: 0x700FAC8 Slot: 35
	public virtual IUGCTimelineTrack GetParentTrack() { }

	// RVA: 0x700FB28 Offset: 0x700FB28 VA: 0x700FB28 Slot: 36
	public virtual float GetStartTime() { }

	// RVA: 0x700832C Offset: 0x700832C VA: 0x700832C Slot: 37
	public virtual float GetEndTime() { }

	// RVA: 0x7008198 Offset: 0x7008198 VA: 0x7008198 Slot: 38
	public virtual void OnStart() { }

	// RVA: 0x700840C Offset: 0x700840C VA: 0x700840C Slot: 39
	public virtual void OnEnd() { }

	// RVA: 0x700FBA0 Offset: 0x700FBA0 VA: 0x700FBA0 Slot: 40
	public virtual bool IsActive() { }

	// RVA: 0x7006F94 Offset: 0x7006F94 VA: 0x7006F94 Slot: 41
	public virtual void Update() { }

	// RVA: 0x7006874 Offset: 0x7006874 VA: 0x7006874 Slot: 42
	protected virtual void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7006D78 Offset: 0x7006D78 VA: 0x7006D78 Slot: 43
	protected virtual void OnKeyFrameLeave(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700D7F0 Offset: 0x700D7F0 VA: 0x700D7F0
	public static bool IsInterpolatableType(DCJIINBALOC propType) { }

	// RVA: 0x700DE2C Offset: 0x700DE2C VA: 0x700DE2C Slot: 44
	protected virtual bool LinearInterpolation(KIBACJOLFED curKeyFrame, KIBACJOLFED nextKeyFrame, DCJIINBALOC propType, float playProgress, ref IUGCValue ugcValue) { }

	// RVA: 0x7009060 Offset: 0x7009060 VA: 0x7009060 Slot: 45
	public virtual void UpdateCurKeyFrame() { }

	// RVA: 0x7007754 Offset: 0x7007754 VA: 0x7007754 Slot: 46
	public virtual void OnPlay() { }

	// RVA: 0x7007858 Offset: 0x7007858 VA: 0x7007858 Slot: 47
	public virtual void OnPause() { }

	// RVA: 0x70058A8 Offset: 0x70058A8 VA: 0x70058A8
	public void .ctor() { }
}
