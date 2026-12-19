// Dll : Assembly-CSharp.dll
// Namespace: GCommon.CommandPattern
public class MacroCommand : Command // TypeDefIndex: 39502
{

	// Fields
	private List<Command> m_ChildCommands; // 0x20

	// Properties
	public int ChildCount { get; }

	// Methods

	// RVA: 0x731C420 Offset: 0x731C420 VA: 0x731C420
	public int get_ChildCount() { }

	// RVA: 0x731C46C Offset: 0x731C46C VA: 0x731C46C
	public void AddCommand(Command command) { }

	// RVA: 0x731C54C Offset: 0x731C54C VA: 0x731C54C Slot: 16
	public override void Clear() { }

	// RVA: 0x731C730 Offset: 0x731C730 VA: 0x731C730 Slot: 14
	public override void Execute() { }

	// RVA: 0x731C7E4 Offset: 0x731C7E4 VA: 0x731C7E4 Slot: 15
	public override void UnExecute() { }

	// RVA: 0x731BB04 Offset: 0x731BB04 VA: 0x731BB04
	public void ExecuteMacro() { }

	// RVA: 0x731C89C Offset: 0x731C89C VA: 0x731C89C
	public void .ctor() { }
}
