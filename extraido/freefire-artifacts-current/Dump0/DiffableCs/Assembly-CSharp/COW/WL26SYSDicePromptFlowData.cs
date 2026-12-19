// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class WL26SYSDicePromptFlowData : WL26SYSBoardFlowData // TypeDefIndex: 15510
{

	// Fields
	public readonly uint RollPoint; // 0x14
	public readonly EWL26SYSBoardDiceType DiceType; // 0x18
	public readonly uint DiceMultiplier; // 0x1C

	// Properties
	public override EWL26SYSBoardFlowType FlowType { get; }

	// Methods

	// RVA: 0x19F49F8 Offset: 0x19F49F8 VA: 0x19F49F8 Slot: 9
	public override EWL26SYSBoardFlowType get_FlowType() { }

	// RVA: 0x19F4A50 Offset: 0x19F4A50 VA: 0x19F4A50
	public void .ctor(uint rollPoint, EWL26SYSBoardDiceType diceType, uint diceMultiplier) { }
}
