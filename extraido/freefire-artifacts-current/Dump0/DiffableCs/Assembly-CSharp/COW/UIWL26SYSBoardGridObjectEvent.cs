// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIWL26SYSBoardGridObjectEvent : UIWL26SYSBoardGridObject // TypeDefIndex: 15562
{

	// Fields
	private IWL26SYSBoardGridDataEvent m_Data; // 0x68
	private readonly float WindJumpDuration; // 0x70
	private readonly float AuroraDuration; // 0x74
	private ResourceID m_LoopUIFXResId; // 0x78

	// Methods

	// RVA: 0x1A02458 Offset: 0x1A02458 VA: 0x1A02458
	public void .ctor(GameObject gameObject, WL26SYSBoardGridView view, UIModelWL26SYS.IWL26SYSContext context) { }

	// RVA: 0x1A024F4 Offset: 0x1A024F4 VA: 0x1A024F4 Slot: 6
	public override void Init(IWL26SYSBoardGridData data) { }

	// RVA: 0x1A026F8 Offset: 0x1A026F8 VA: 0x1A026F8 Slot: 7
	public override void Reset(IWL26SYSBoardGridData data) { }

	// RVA: 0x1A025C4 Offset: 0x1A025C4 VA: 0x1A025C4
	private void PlayLoopEffect() { }

	// RVA: 0x1A027C8 Offset: 0x1A027C8 VA: 0x1A027C8
	private ResourceID GetLoopUIFXResId() { }

	// RVA: 0x1A029A0 Offset: 0x1A029A0 VA: 0x1A029A0 Slot: 13
	protected override void OnClick() { }

	// RVA: 0x1A02DD4 Offset: 0x1A02DD4 VA: 0x1A02DD4 Slot: 12
	public override float PlayFlow(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x1A02F20 Offset: 0x1A02F20 VA: 0x1A02F20
	private float OnWindJump(WL26SYSChessmanReachEventFlowData flow) { }

	// RVA: 0x1A03180 Offset: 0x1A03180 VA: 0x1A03180
	private float OnLuckyCombo(WL26SYSChessmanReachEventFlowData flow) { }

	// RVA: 0x1A0359C Offset: 0x1A0359C VA: 0x1A0359C
	private string GetAuroraAnimationName(uint val) { }

	// RVA: 0x1A033BC Offset: 0x1A033BC VA: 0x1A033BC
	private float OnAurora(WL26SYSChessmanReachEventFlowData flow) { }

	// RVA: 0x1A03690 Offset: 0x1A03690 VA: 0x1A03690
	public void <>iFixBaseProxy_Init(IWL26SYSBoardGridData P0) { }

	// RVA: 0x1A03698 Offset: 0x1A03698 VA: 0x1A03698
	public void <>iFixBaseProxy_Reset(IWL26SYSBoardGridData P0) { }

	// RVA: 0x1A036A0 Offset: 0x1A036A0 VA: 0x1A036A0
	public void <>iFixBaseProxy_OnClick() { }

	// RVA: 0x1A036A8 Offset: 0x1A036A8 VA: 0x1A036A8
	public float <>iFixBaseProxy_PlayFlow(IWL26SYSBoardFlowData P0) { }
}
