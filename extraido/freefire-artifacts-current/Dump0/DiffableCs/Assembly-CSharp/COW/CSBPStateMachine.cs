// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSBPStateMachine // TypeDefIndex: 16313
{

	// Fields
	private Dictionary<int, CSBPStateBase> m_States; // 0x10
	private CSBPStateBase m_CurrentState; // 0x18
	private CSBPContext m_Context; // 0x20

	// Properties
	public ECSBPPhase CurrentPhase { get; }

	// Methods

	// RVA: 0x1D191FC Offset: 0x1D191FC VA: 0x1D191FC
	public ECSBPPhase get_CurrentPhase() { }

	// RVA: 0x1D196CC Offset: 0x1D196CC VA: 0x1D196CC
	public void .ctor(CSBPContext context) { }

	// RVA: 0x1D1E38C Offset: 0x1D1E38C VA: 0x1D1E38C
	private void InitStates() { }

	// RVA: 0x1D1E688 Offset: 0x1D1E688 VA: 0x1D1E688
	private void AddState(CSBPStateBase state) { }

	// RVA: 0x1D1C4C0 Offset: 0x1D1C4C0 VA: 0x1D1C4C0
	public void TransitionTo(ECSBPPhase newPhase, ulong phaseEndServerTime) { }

	// RVA: 0x1D1E74C Offset: 0x1D1E74C VA: 0x1D1E74C
	public void Update(float deltaTime) { }

	// RVA: 0x1D199A8 Offset: 0x1D199A8 VA: 0x1D199A8
	public void Reset() { }

	// RVA: 0x1D1C844 Offset: 0x1D1C844 VA: 0x1D1C844
	public bool CanPerformAction() { }

	// RVA: 0x1D1C13C Offset: 0x1D1C13C VA: 0x1D1C13C
	public bool NeedShowPhaseChangeUI() { }

	// RVA: 0x1D1C258 Offset: 0x1D1C258 VA: 0x1D1C258
	public string GetPhaseNameLabel() { }

	// RVA: 0x1D1C3B0 Offset: 0x1D1C3B0 VA: 0x1D1C3B0
	public bool NeedShowMiddleSkillList() { }
}
