// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchResultStateBase // TypeDefIndex: 17794
{

	// Fields
	private EUIHudMatchResultState m_State; // 0x10
	private UIHudMatchResultStateMachine m_StateMachine; // 0x18
	private bool m_IsInit; // 0x20

	// Properties
	public EUIHudMatchResultState State { get; }
	public UIHudMatchResultStateMachine StateMachine { get; }

	// Methods

	// RVA: 0x244A2F0 Offset: 0x244A2F0 VA: 0x244A2F0
	public EUIHudMatchResultState get_State() { }

	// RVA: 0x243D9BC Offset: 0x243D9BC VA: 0x243D9BC
	public UIHudMatchResultStateMachine get_StateMachine() { }

	// RVA: 0x243D720 Offset: 0x243D720 VA: 0x243D720
	public void .ctor(UIHudMatchResultStateMachine machine, EUIHudMatchResultState state) { }

	// RVA: 0x244A350 Offset: 0x244A350 VA: 0x244A350
	public void Enter() { }

	// RVA: 0x244A4C4 Offset: 0x244A4C4 VA: 0x244A4C4
	public void Exit() { }

	// RVA: 0x244A454 Offset: 0x244A454 VA: 0x244A454
	public void Finish() { }

	// RVA: 0x243E04C Offset: 0x243E04C VA: 0x243E04C Slot: 4
	protected virtual void OnInit() { }

	// RVA: 0x243E104 Offset: 0x243E104 VA: 0x243E104 Slot: 5
	protected virtual bool OnCheck() { }

	// RVA: 0x243E1BC Offset: 0x243E1BC VA: 0x243E1BC Slot: 6
	protected virtual bool OnEnter() { }

	// RVA: 0x243E274 Offset: 0x243E274 VA: 0x243E274 Slot: 7
	protected virtual void OnFinish() { }

	// RVA: 0x243E32C Offset: 0x243E32C VA: 0x243E32C Slot: 8
	protected virtual void OnExit() { }
}
