// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineAnimationTrack : UGCTimeLineTrackBase // TypeDefIndex: 38487
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x58
	private UGCEntityDataStore m_EntityDataStore; // 0x60
	private UGCAnimationModule m_AnimationModule; // 0x68
	private UGCAnimationControllerEntity m_AnimationControllerEntity; // 0x70
	private UGCAnimationControllerComplex.DynamicClipInfo m_curDynamicClipInfo; // 0x78
	private string m_CurAnimationClipResUID; // 0x80
	private TimelineClipLoopType m_ClipLoopType; // 0x88
	private UGCAnimationControllerComplex.StatePlayInfo m_CurStatePlayInfo; // 0x90
	private bool m_CurIsPlayMode; // 0x98

	// Methods

	// RVA: 0x7007A40 Offset: 0x7007A40 VA: 0x7007A40
	public void .ctor() { }

	// RVA: 0x7007B30 Offset: 0x7007B30 VA: 0x7007B30 Slot: 27
	public override bool Init(IUGCTimeLine timeLine, FKJIPCNKEHP res) { }

	// RVA: 0x7007D34 Offset: 0x7007D34 VA: 0x7007D34 Slot: 28
	public override void Destroy() { }

	// RVA: 0x7007F94 Offset: 0x7007F94 VA: 0x7007F94 Slot: 38
	public override void OnStart() { }

	// RVA: 0x7008208 Offset: 0x7008208 VA: 0x7008208 Slot: 37
	public override float GetEndTime() { }

	// RVA: 0x70083A4 Offset: 0x70083A4 VA: 0x70083A4 Slot: 39
	public override void OnEnd() { }

	// RVA: 0x70084B0 Offset: 0x70084B0 VA: 0x70084B0
	private void ReadKeyFrameDataParameter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7008838 Offset: 0x7008838 VA: 0x7008838 Slot: 42
	protected override void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7008908 Offset: 0x7008908 VA: 0x7008908
	private void CreateDynamicState() { }

	// RVA: 0x7007DEC Offset: 0x7007DEC VA: 0x7007DEC
	private void RemoveDynamicState() { }

	// RVA: 0x7008ABC Offset: 0x7008ABC VA: 0x7008ABC Slot: 43
	protected override void OnKeyFrameLeave(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7008B84 Offset: 0x7008B84 VA: 0x7008B84 Slot: 41
	public override void Update() { }

	// RVA: 0x7008E28 Offset: 0x7008E28 VA: 0x7008E28 Slot: 46
	public override void OnPlay() { }

	// RVA: 0x7008ED0 Offset: 0x7008ED0 VA: 0x7008ED0 Slot: 47
	public override void OnPause() { }

	// RVA: 0x7008F78 Offset: 0x7008F78 VA: 0x7008F78 Slot: 45
	public override void UpdateCurKeyFrame() { }

	// RVA: 0x7009100 Offset: 0x7009100 VA: 0x7009100
	public bool <>iFixBaseProxy_Init(IUGCTimeLine P0, FKJIPCNKEHP P1) { }

	// RVA: 0x7009104 Offset: 0x7009104 VA: 0x7009104
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x7009108 Offset: 0x7009108 VA: 0x7009108
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x7009178 Offset: 0x7009178 VA: 0x7009178
	public float <>iFixBaseProxy_GetEndTime() { }

	// RVA: 0x70091F0 Offset: 0x70091F0 VA: 0x70091F0
	public void <>iFixBaseProxy_OnEnd() { }

	// RVA: 0x70091F4 Offset: 0x70091F4 VA: 0x70091F4
	public void <>iFixBaseProxy_OnKeyFrameEnter(KIBACJOLFED P0) { }

	// RVA: 0x7009258 Offset: 0x7009258 VA: 0x7009258
	public void <>iFixBaseProxy_OnKeyFrameLeave(KIBACJOLFED P0) { }

	// RVA: 0x70092BC Offset: 0x70092BC VA: 0x70092BC
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x70092C0 Offset: 0x70092C0 VA: 0x70092C0
	public void <>iFixBaseProxy_OnPlay() { }

	// RVA: 0x700931C Offset: 0x700931C VA: 0x700931C
	public void <>iFixBaseProxy_OnPause() { }

	// RVA: 0x7009378 Offset: 0x7009378 VA: 0x7009378
	public void <>iFixBaseProxy_UpdateCurKeyFrame() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 38486
{

	// Fields
	public UGCTimeLineAnimationTrack <>4__this; // 0x10
	public UGCAnimationControllerComplex finalController; // 0x18

	// Methods

	// RVA: 0x7008AB4 Offset: 0x7008AB4 VA: 0x7008AB4
	public void .ctor() { }

	// RVA: 0x7009418 Offset: 0x7009418 VA: 0x7009418
	internal void <CreateDynamicState>b__0(bool succ, UGCResAnimationClip resObj) { }
}
