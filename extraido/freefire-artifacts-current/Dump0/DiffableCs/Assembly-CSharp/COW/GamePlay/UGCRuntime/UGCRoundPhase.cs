// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCRoundPhase : UGCBasePhase // TypeDefIndex: 38509
{

	// Fields
	private int m_NormalPhaseIndex; // 0x40
	private int m_OverflowPhaseIndex; // 0x44
	private int m_RoundNumMax; // 0x48
	private int m_CurRoundCount; // 0x4C
	private bool m_ForceDelete; // 0x50
	private List<IOnRoundStartEventHandler> m_OnRoundStartHandlers; // 0x58
	private List<IOnRoundEndEventHandler> m_OnRoundEndHandlers; // 0x60

	// Methods

	// RVA: 0x7011710 Offset: 0x7011710 VA: 0x7011710
	public UGCRoundPhase Create(UGCRuntime ugcRuntime, int index, int roundMax, int normalPhase, int overflowPhase) { }

	// RVA: 0x7011900 Offset: 0x7011900 VA: 0x7011900 Slot: 18
	public override void OnStartPhase(int curTimeMs) { }

	// RVA: 0x7011C70 Offset: 0x7011C70 VA: 0x7011C70 Slot: 19
	public override void OnTick(int curTimeMs, out int switchPhaseIndex, out bool isKeepRun) { }

	// RVA: 0x7011D88 Offset: 0x7011D88 VA: 0x7011D88 Slot: 20
	public override void OnEndPhase(int curTimeMs) { }

	// RVA: 0x7012010 Offset: 0x7012010 VA: 0x7012010 Slot: 22
	public override int GetNextPhaseIndex() { }

	// RVA: 0x7012070 Offset: 0x7012070 VA: 0x7012070
	public void AddRoundStartHandler(IOnRoundStartEventHandler handler) { }

	// RVA: 0x7012194 Offset: 0x7012194 VA: 0x7012194
	public void AddRoundEndHandler(IOnRoundEndEventHandler handler) { }

	// RVA: 0x70122B8 Offset: 0x70122B8 VA: 0x70122B8
	public void .ctor() { }

	// RVA: 0x70122C0 Offset: 0x70122C0 VA: 0x70122C0
	public void <>iFixBaseProxy_OnStartPhase(int P0) { }

	// RVA: 0x70122C4 Offset: 0x70122C4 VA: 0x70122C4
	public void <>iFixBaseProxy_OnTick(int P0, out int P1, out bool P2) { }

	// RVA: 0x701236C Offset: 0x701236C VA: 0x701236C
	public void <>iFixBaseProxy_OnEndPhase(int P0) { }

	// RVA: 0x7012370 Offset: 0x7012370 VA: 0x7012370
	public int <>iFixBaseProxy_GetNextPhaseIndex() { }
}
