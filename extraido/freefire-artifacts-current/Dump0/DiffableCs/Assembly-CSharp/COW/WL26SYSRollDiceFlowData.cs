// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class WL26SYSRollDiceFlowData : WL26SYSBoardFlowData // TypeDefIndex: 15509
{

	// Fields
	public readonly uint RollPoint; // 0x14
	public readonly EWL26SYSBoardDiceType DiceType; // 0x18
	public readonly uint DiceMultiplier; // 0x1C
	public readonly int SerialIndex; // 0x20
	public readonly uint LuckyComboIndex; // 0x24

	// Properties
	public override EWL26SYSBoardFlowType FlowType { get; }

	// Methods

	// RVA: 0x19F494C Offset: 0x19F494C VA: 0x19F494C Slot: 9
	public override EWL26SYSBoardFlowType get_FlowType() { }

	// RVA: 0x19F49A4 Offset: 0x19F49A4 VA: 0x19F49A4
	public void .ctor(uint rollPoint, EWL26SYSBoardDiceType diceType, uint diceMultiplier = 1, int serialIndex = 0, uint luckyComboIndex = 0) { }
}
