// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class CSBPStateBase // TypeDefIndex: 16312
{

	// Fields
	protected CSBPStateMachine m_StateMachine; // 0x10
	protected CSBPContext m_Context; // 0x18

	// Properties
	public abstract ECSBPPhase PhaseType { get; }

	// Methods

	//  Slot: 4
	public abstract ECSBPPhase get_PhaseType();

	// RVA: 0x1D1CC48 Offset: 0x1D1CC48 VA: 0x1D1CC48
	public void .ctor(CSBPStateMachine stateMachine, CSBPContext context) { }

	// RVA: 0x1D1CDB4 Offset: 0x1D1CDB4 VA: 0x1D1CDB4 Slot: 5
	public virtual void OnEnter() { }

	// RVA: 0x1D1E2D0 Offset: 0x1D1E2D0 VA: 0x1D1E2D0 Slot: 6
	public virtual void OnExit() { }

	// RVA: 0x1D1E324 Offset: 0x1D1E324 VA: 0x1D1E324 Slot: 7
	public virtual void OnUpdate(float deltaTime) { }

	// RVA: 0x1D1D894 Offset: 0x1D1D894 VA: 0x1D1D894 Slot: 8
	public virtual bool CanPerformAction() { }

	// RVA: 0x1D1D004 Offset: 0x1D1D004 VA: 0x1D1D004 Slot: 9
	public virtual bool NeedShowPhaseChangeUI() { }

	// RVA: 0x1D1D0E0 Offset: 0x1D1D0E0 VA: 0x1D1D0E0 Slot: 10
	public virtual string GetPhaseNameLabel() { }

	// RVA: 0x1D1D1BC Offset: 0x1D1D1BC VA: 0x1D1D1BC Slot: 11
	public virtual bool NeedShowMiddleSkillList() { }
}
