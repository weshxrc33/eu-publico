// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCWorkflowModule : IUGCWorkflowModule, IUGCModule // TypeDefIndex: 38512
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private UGCMatchWorkflowState m_State; // 0x18
	private UGCWorkflowFSM m_WorkflowFSM; // 0x20

	// Methods

	// RVA: 0x701507C Offset: 0x701507C VA: 0x701507C
	public UGCWorkflowModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x70150F8 Offset: 0x70150F8 VA: 0x70150F8 Slot: 16
	public void Init(object[] args) { }

	// RVA: 0x701521C Offset: 0x701521C VA: 0x701521C Slot: 17
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x7015280 Offset: 0x7015280 VA: 0x7015280 Slot: 18
	public void Destroy() { }

	// RVA: 0x70152E4 Offset: 0x70152E4 VA: 0x70152E4
	public void SetWorkflowFSM(UGCWorkflowFSM fsm) { }

	// RVA: 0x7015428 Offset: 0x7015428 VA: 0x7015428 Slot: 14
	public void StartMatch(int curTimeMs) { }

	// RVA: 0x701551C Offset: 0x701551C VA: 0x701551C Slot: 15
	public void EndMatch(int curTimeMs) { }

	// RVA: 0x70155C4 Offset: 0x70155C4 VA: 0x70155C4 Slot: 4
	public void OnTickEventHandle() { }

	// RVA: 0x7015714 Offset: 0x7015714 VA: 0x7015714 Slot: 5
	public void OnPostTickEventHandle() { }

	// RVA: 0x7015864 Offset: 0x7015864 VA: 0x7015864 Slot: 6
	public void AddRoundStartEventHandler(IOnRoundStartEventHandler handler) { }

	// RVA: 0x70158E0 Offset: 0x70158E0 VA: 0x70158E0 Slot: 7
	public void AddRoundEndEventHandler(IOnRoundEndEventHandler handler) { }

	// RVA: 0x701595C Offset: 0x701595C VA: 0x701595C Slot: 8
	public void AddPhaseStartEventHandler(IOnPhaseStartEventHandler handler) { }

	// RVA: 0x70159D8 Offset: 0x70159D8 VA: 0x70159D8 Slot: 9
	public void AddPhaseEndEventHandler(IOnPhaseEndEventHandler handler) { }

	// RVA: 0x7015A54 Offset: 0x7015A54 VA: 0x7015A54 Slot: 10
	public IUGCPhase FindPhaseEntity(string entityID) { }

	// RVA: 0x7015AD0 Offset: 0x7015AD0 VA: 0x7015AD0 Slot: 11
	public int GetCurrPhaseIndex() { }

	// RVA: 0x7015C3C Offset: 0x7015C3C VA: 0x7015C3C Slot: 12
	public void EndCurrentPhase() { }

	// RVA: 0x7015CAC Offset: 0x7015CAC VA: 0x7015CAC Slot: 13
	public void SetNextPhase(int phaseIndex) { }

	// RVA: 0x7015D28 Offset: 0x7015D28 VA: 0x7015D28
	public bool IsWorkflowEnd() { }

	// RVA: 0x7015DF0 Offset: 0x7015DF0 VA: 0x7015DF0
	public void .ctor() { }
}
