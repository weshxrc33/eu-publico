// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineEvetTrack : UGCTimelineEntityTrack // TypeDefIndex: 38495
{

	// Fields
	private string m_TraceActorUGCEntityID; // 0x60

	// Methods

	// RVA: 0x700AE2C Offset: 0x700AE2C VA: 0x700AE2C
	public void .ctor() { }

	// RVA: 0x700AF04 Offset: 0x700AF04 VA: 0x700AF04 Slot: 27
	public override bool Init(IUGCTimeLine timeLine, FKJIPCNKEHP res) { }

	// RVA: 0x700AF88 Offset: 0x700AF88 VA: 0x700AF88 Slot: 28
	public override void Destroy() { }

	// RVA: 0x700AFE8 Offset: 0x700AFE8 VA: 0x700AFE8 Slot: 38
	public override void OnStart() { }

	// RVA: 0x700B0C8 Offset: 0x700B0C8 VA: 0x700B0C8
	private UGCLogicEntity ResolveTraceActor() { }

	// RVA: 0x700B1A4 Offset: 0x700B1A4 VA: 0x700B1A4
	private UGCLogicEntity GetTraceActorForDispatch(UGCRuntime ugcRuntime) { }

	// RVA: 0x700B2D0 Offset: 0x700B2D0 VA: 0x700B2D0 Slot: 39
	public override void OnEnd() { }

	// RVA: 0x700B368 Offset: 0x700B368 VA: 0x700B368 Slot: 42
	protected override void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700B564 Offset: 0x700B564 VA: 0x700B564
	private void DispatchEvent(UGCVarValueDataV2 eventKeyFrameData) { }

	// RVA: 0x700B808 Offset: 0x700B808 VA: 0x700B808
	private bool GetEventParams(UGCVarValueDataV2 eventKeyFrameData, ref UGCLogicEntity receiverEntity, ref int eventType, ref int targetSide, ref List<object> arg) { }

	// RVA: 0x700C2FC Offset: 0x700C2FC VA: 0x700C2FC
	public bool <>iFixBaseProxy_Init(IUGCTimeLine P0, FKJIPCNKEHP P1) { }

	// RVA: 0x700C300 Offset: 0x700C300 VA: 0x700C300
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x700C304 Offset: 0x700C304 VA: 0x700C304
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x700C374 Offset: 0x700C374 VA: 0x700C374
	public void <>iFixBaseProxy_OnEnd() { }

	// RVA: 0x700C378 Offset: 0x700C378 VA: 0x700C378
	public void <>iFixBaseProxy_OnKeyFrameEnter(KIBACJOLFED P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EParamsExtendType // TypeDefIndex: 38494
{

	// Fields
	public int value__; // 0x0
	public const UGCTimeLineEvetTrack.EParamsExtendType EParamsExtendType_None = 0;
	public const UGCTimeLineEvetTrack.EParamsExtendType EParamsExtendType_TrackID = 1;
}
