// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineAlongPathTrack : UGCTimeLineTrackBase // TypeDefIndex: 38485
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x58
	private UGCEntityDataStore m_EntityDataStore; // 0x60
	private UGCPlayableModule m_PlayableModule; // 0x68
	private UGCLogicEntity m_AlongPathEntity; // 0x70
	private DMPPBGFECPJ m_AlongPathPlayable; // 0x78
	private UGCLogicEntity m_Path; // 0x80
	private float m_Speed; // 0x88
	private bool m_TangentFacing; // 0x8C
	private int m_Style; // 0x90
	private bool m_CurIsPlayMode; // 0x94

	// Methods

	// RVA: 0x7005808 Offset: 0x7005808 VA: 0x7005808
	public void .ctor() { }

	// RVA: 0x700593C Offset: 0x700593C VA: 0x700593C Slot: 27
	public override bool Init(IUGCTimeLine timeLine, FKJIPCNKEHP res) { }

	// RVA: 0x7005D60 Offset: 0x7005D60 VA: 0x7005D60 Slot: 28
	public override void Destroy() { }

	// RVA: 0x70060CC Offset: 0x70060CC VA: 0x70060CC
	private void ReadKeyFrameDataParameter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7006430 Offset: 0x7006430 VA: 0x7006430 Slot: 42
	protected override void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7006B8C Offset: 0x7006B8C VA: 0x7006B8C Slot: 43
	protected override void OnKeyFrameLeave(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7006DDC Offset: 0x7006DDC VA: 0x7006DDC Slot: 41
	public override void Update() { }

	// RVA: 0x70069FC Offset: 0x70069FC VA: 0x70069FC
	private void UpdateElapsedPercentage() { }

	// RVA: 0x70076AC Offset: 0x70076AC VA: 0x70076AC Slot: 46
	public override void OnPlay() { }

	// RVA: 0x70077B0 Offset: 0x70077B0 VA: 0x70077B0 Slot: 47
	public override void OnPause() { }

	// RVA: 0x70078B4 Offset: 0x70078B4 VA: 0x70078B4
	public bool <>iFixBaseProxy_Init(IUGCTimeLine P0, FKJIPCNKEHP P1) { }

	// RVA: 0x70078B8 Offset: 0x70078B8 VA: 0x70078B8
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x70078BC Offset: 0x70078BC VA: 0x70078BC
	public void <>iFixBaseProxy_OnKeyFrameEnter(KIBACJOLFED P0) { }

	// RVA: 0x7007920 Offset: 0x7007920 VA: 0x7007920
	public void <>iFixBaseProxy_OnKeyFrameLeave(KIBACJOLFED P0) { }

	// RVA: 0x7007984 Offset: 0x7007984 VA: 0x7007984
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x7007988 Offset: 0x7007988 VA: 0x7007988
	public void <>iFixBaseProxy_OnPlay() { }

	// RVA: 0x70079E4 Offset: 0x70079E4 VA: 0x70079E4
	public void <>iFixBaseProxy_OnPause() { }
}
