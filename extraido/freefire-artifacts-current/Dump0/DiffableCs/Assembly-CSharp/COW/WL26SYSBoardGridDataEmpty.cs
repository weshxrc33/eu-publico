// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSBoardGridDataEmpty : BaseWL26SYSBoardGridData, IWL26SYSBoardGridDataEmpty, IWL26SYSBoardGridData // TypeDefIndex: 15531
{

	// Fields
	[CompilerGenerated]
	private WL26SysBoardDice <diceData>k__BackingField; // 0x30

	// Properties
	public WL26SysBoardDice diceData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19F66F4 Offset: 0x19F66F4 VA: 0x19F66F4 Slot: 14
	public WL26SysBoardDice get_diceData() { }

	[CompilerGenerated]
	// RVA: 0x19F66FC Offset: 0x19F66FC VA: 0x19F66FC
	private void set_diceData(WL26SysBoardDice value) { }

	// RVA: 0x19F6704 Offset: 0x19F6704 VA: 0x19F6704
	public void .ctor(int index, int subIndex, WL26SysBoardDesc desc) { }

	// RVA: 0x19F676C Offset: 0x19F676C VA: 0x19F676C Slot: 12
	public override IWL26SYSBoardResultData OnReach(WL26SysRollResult result) { }

	// RVA: 0x19F68C0 Offset: 0x19F68C0 VA: 0x19F68C0 Slot: 15
	public bool AddBoardDice(WL26SysBoardDice dice) { }

	// RVA: 0x19F6948 Offset: 0x19F6948 VA: 0x19F6948 Slot: 13
	public override void Reset() { }

	// RVA: 0x19F69A8 Offset: 0x19F69A8 VA: 0x19F69A8
	public void <>iFixBaseProxy_Reset() { }
}
