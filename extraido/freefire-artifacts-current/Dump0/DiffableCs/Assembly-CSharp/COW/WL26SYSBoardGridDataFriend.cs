// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSBoardGridDataFriend : BaseWL26SYSBoardGridData, IWL26SYSBoardGridDataFriend, IWL26SYSBoardGridData // TypeDefIndex: 15533
{

	// Fields
	[CompilerGenerated]
	private uint <FreeRollNum>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <GoldenDice>k__BackingField; // 0x34

	// Properties
	public uint FreeRollNum { get; set; }
	public uint GoldenDice { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19F6D0C Offset: 0x19F6D0C VA: 0x19F6D0C Slot: 14
	public uint get_FreeRollNum() { }

	[CompilerGenerated]
	// RVA: 0x19F6D14 Offset: 0x19F6D14 VA: 0x19F6D14
	protected void set_FreeRollNum(uint value) { }

	[CompilerGenerated]
	// RVA: 0x19F6D1C Offset: 0x19F6D1C VA: 0x19F6D1C Slot: 15
	public uint get_GoldenDice() { }

	[CompilerGenerated]
	// RVA: 0x19F6D24 Offset: 0x19F6D24 VA: 0x19F6D24
	protected void set_GoldenDice(uint value) { }

	// RVA: 0x19F6D2C Offset: 0x19F6D2C VA: 0x19F6D2C
	public void .ctor(int index, int subIndex, WL26SysBoardDesc desc) { }

	// RVA: 0x19F6D94 Offset: 0x19F6D94 VA: 0x19F6D94 Slot: 12
	public override IWL26SYSBoardResultData OnReach(WL26SysRollResult result) { }
}
