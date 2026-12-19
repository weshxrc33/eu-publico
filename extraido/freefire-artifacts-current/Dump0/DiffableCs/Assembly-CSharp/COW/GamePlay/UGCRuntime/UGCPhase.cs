// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCPhase : UGCBasePhase // TypeDefIndex: 38508
{

	// Fields
	private int m_StartTimeMs; // 0x40
	private int m_DurationMs; // 0x44
	private int m_TimeoutPhaseIndex; // 0x48
	private List<IOnPhaseStartEventHandler> m_OnStartPhaseHandlers; // 0x50
	private List<IOnPhaseEndEventHandler> m_OnEndPhaseHandlers; // 0x58
	private List<IOnTimeoutEventHandler> m_OnTimeoutHandlers; // 0x60

	// Methods

	// RVA: 0x70104C8 Offset: 0x70104C8 VA: 0x70104C8
	public UGCPhase Create(UGCRuntime runtime, int index, int timeoutPhaseIndex) { }

	// RVA: 0x70106EC Offset: 0x70106EC VA: 0x70106EC Slot: 18
	public override void OnStartPhase(int curTimeMs) { }

	// RVA: 0x7010AE8 Offset: 0x7010AE8 VA: 0x7010AE8 Slot: 20
	public override void OnEndPhase(int curTimeMs) { }

	// RVA: 0x7010E40 Offset: 0x7010E40 VA: 0x7010E40 Slot: 19
	public override void OnTick(int curTimeMs, out int switchPhaseIndex, out bool isKeepRun) { }

	// RVA: 0x7011140 Offset: 0x7011140 VA: 0x7011140 Slot: 22
	public override int GetNextPhaseIndex() { }

	// RVA: 0x70111A0 Offset: 0x70111A0 VA: 0x70111A0 Slot: 15
	public override IUGCValue BridgingPropGetter(long bridgingProp) { }

	// RVA: 0x70112E0 Offset: 0x70112E0 VA: 0x70112E0
	public void SetDurationMs(int durationMs) { }

	// RVA: 0x7011348 Offset: 0x7011348 VA: 0x7011348
	public void AddPhaseStartHandler(IOnPhaseStartEventHandler handler) { }

	// RVA: 0x701146C Offset: 0x701146C VA: 0x701146C
	public void AddPhaseEndHandler(IOnPhaseEndEventHandler handler) { }

	// RVA: 0x7011590 Offset: 0x7011590 VA: 0x7011590
	public void .ctor() { }

	// RVA: 0x7011598 Offset: 0x7011598 VA: 0x7011598
	public void <>iFixBaseProxy_OnStartPhase(int P0) { }

	// RVA: 0x701159C Offset: 0x701159C VA: 0x701159C
	public void <>iFixBaseProxy_OnEndPhase(int P0) { }

	// RVA: 0x70115A0 Offset: 0x70115A0 VA: 0x70115A0
	public void <>iFixBaseProxy_OnTick(int P0, out int P1, out bool P2) { }

	// RVA: 0x7011648 Offset: 0x7011648 VA: 0x7011648
	public int <>iFixBaseProxy_GetNextPhaseIndex() { }

	// RVA: 0x70116A8 Offset: 0x70116A8 VA: 0x70116A8
	public IUGCValue <>iFixBaseProxy_BridgingPropGetter(long P0) { }
}
