// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class WL26SYSBoardFlowData : IWL26SYSBoardFlowData // TypeDefIndex: 15507
{

	// Fields
	[CompilerGenerated]
	private bool <IsStarted>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <IsFinished>k__BackingField; // 0x11

	// Properties
	public abstract EWL26SYSBoardFlowType FlowType { get; }
	public bool IsStarted { get; set; }
	public bool IsFinished { get; set; }

	// Methods

	//  Slot: 9
	public abstract EWL26SYSBoardFlowType get_FlowType();

	[CompilerGenerated]
	// RVA: 0x19F4668 Offset: 0x19F4668 VA: 0x19F4668 Slot: 5
	public bool get_IsStarted() { }

	[CompilerGenerated]
	// RVA: 0x19F4670 Offset: 0x19F4670 VA: 0x19F4670
	private void set_IsStarted(bool value) { }

	[CompilerGenerated]
	// RVA: 0x19F4678 Offset: 0x19F4678 VA: 0x19F4678 Slot: 6
	public bool get_IsFinished() { }

	[CompilerGenerated]
	// RVA: 0x19F4680 Offset: 0x19F4680 VA: 0x19F4680
	private void set_IsFinished(bool value) { }

	// RVA: 0x19F4688 Offset: 0x19F4688 VA: 0x19F4688 Slot: 7
	public void Start(UIModelWL26SYS.IWL26SYSContext context) { }

	// RVA: 0x19F47AC Offset: 0x19F47AC VA: 0x19F47AC Slot: 8
	public void Complete(UIModelWL26SYS.IWL26SYSContext context, EWL26SYSBoardFlowFinishReason reason) { }

	// RVA: 0x19F48E4 Offset: 0x19F48E4 VA: 0x19F48E4
	protected void .ctor() { }
}
