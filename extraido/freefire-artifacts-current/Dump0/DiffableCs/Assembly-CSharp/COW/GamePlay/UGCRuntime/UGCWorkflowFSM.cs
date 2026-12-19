// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCWorkflowFSM : IOnRoundStartEventHandler, IOnRoundEndEventHandler, IOnPhaseStartEventHandler, IOnPhaseEndEventHandler // TypeDefIndex: 38510
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private Dictionary<int, IUGCPhase> m_PhaseMap; // 0x18
	private IUGCPhase m_CurPhase; // 0x20
	private int m_FirstPhaseIndex; // 0x28
	private bool m_IsStarted; // 0x2C
	private int m_NextPhaseFlag; // 0x30
	private int m_EndPhaseFlag; // 0x34
	private int m_TryNextPhaseCmdFlag; // 0x38
	private List<IOnRoundStartEventHandler> m_OnRoundStartEventHandlers; // 0x40
	private List<IOnRoundEndEventHandler> m_OnRoundEndEventHandlers; // 0x48
	private List<IOnPhaseStartEventHandler> m_OnPhaseStartEventHandlers; // 0x50
	private List<IOnPhaseEndEventHandler> m_OnPhaseEndEventHandlers; // 0x58

	// Methods

	// RVA: 0x70123D0 Offset: 0x70123D0 VA: 0x70123D0
	public UGCWorkflowFSM Create(UGCRuntime ugcRuntime, CODKNFLIBBP workflowData, CODKNFLIBBP overrideWorkflowData) { }

	// RVA: 0x70131F4 Offset: 0x70131F4 VA: 0x70131F4
	public void Run(int curTimeMs) { }

	// RVA: 0x7013454 Offset: 0x7013454 VA: 0x7013454
	public void Stop(int curTimeMs) { }

	// RVA: 0x70135B8 Offset: 0x70135B8 VA: 0x70135B8
	public void OnTick(int curTimeMs) { }

	// RVA: 0x7013878 Offset: 0x7013878 VA: 0x7013878
	public void OnPostTick(int curTimeMs) { }

	// RVA: 0x701328C Offset: 0x701328C VA: 0x701328C
	private void SwitchPhase(int curTimeMs) { }

	// RVA: 0x701377C Offset: 0x701377C VA: 0x701377C
	private void SetNextPhaseInternal(int phaseIndex) { }

	// RVA: 0x7013B44 Offset: 0x7013B44 VA: 0x7013B44
	public void TrySetNextPhase(int phaseIndex) { }

	// RVA: 0x7013C40 Offset: 0x7013C40 VA: 0x7013C40
	public IUGCPhase GetCurPhase() { }

	// RVA: 0x7013CA0 Offset: 0x7013CA0 VA: 0x7013CA0
	public bool IsStopped() { }

	// RVA: 0x7013D08 Offset: 0x7013D08 VA: 0x7013D08
	public IUGCPhase FindPhaseEntity(string entityID) { }

	// RVA: 0x7013F90 Offset: 0x7013F90 VA: 0x7013F90
	public void AddRoundStartEventHandler(IOnRoundStartEventHandler handler) { }

	// RVA: 0x70140E0 Offset: 0x70140E0 VA: 0x70140E0
	public void AddRoundEndEventHandler(IOnRoundEndEventHandler handler) { }

	// RVA: 0x7014230 Offset: 0x7014230 VA: 0x7014230
	public void AddPhaseStartEventHandler(IOnPhaseStartEventHandler handler) { }

	// RVA: 0x7014380 Offset: 0x7014380 VA: 0x7014380
	public void AddPhaseEndEventHandler(IOnPhaseEndEventHandler handler) { }

	// RVA: 0x70144D0 Offset: 0x70144D0 VA: 0x70144D0
	public void EndCurrentPhase() { }

	// RVA: 0x7012F0C Offset: 0x7012F0C VA: 0x7012F0C
	private void AddPhase(IUGCPhase phase) { }

	// RVA: 0x701318C Offset: 0x701318C VA: 0x701318C
	private void SetFirstPhase(int phaseIndex) { }

	// RVA: 0x7012CC8 Offset: 0x7012CC8 VA: 0x7012CC8
	private LECDCNEBIMJ GetNextWorkflowSequenceItem(CODKNFLIBBP workflowData, int curSeqIndex) { }

	// RVA: 0x7012DBC Offset: 0x7012DBC VA: 0x7012DBC
	private int GetPhaseIndexByWorkflowSequenceItem(CODKNFLIBBP workflowData, LECDCNEBIMJ seqItem) { }

	// RVA: 0x7014684 Offset: 0x7014684 VA: 0x7014684 Slot: 4
	public void OnRoundStartEventHandle(IUGCPhase phase, int curTimeMs) { }

	// RVA: 0x70148A8 Offset: 0x70148A8 VA: 0x70148A8 Slot: 5
	public void OnRoundEndEventHandle(IUGCPhase phase, int curTimeMs) { }

	// RVA: 0x7014ACC Offset: 0x7014ACC VA: 0x7014ACC Slot: 6
	public void OnPhaseStartEventHandle(IUGCPhase phase) { }

	// RVA: 0x7014CD8 Offset: 0x7014CD8 VA: 0x7014CD8 Slot: 7
	public void OnPhaseEndEventHandle(IUGCPhase phase) { }

	// RVA: 0x7014EE4 Offset: 0x7014EE4 VA: 0x7014EE4
	public void .ctor() { }
}
