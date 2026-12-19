// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class BaseWL26SYSBoardGridData : IWL26SYSBoardGridData // TypeDefIndex: 15529
{

	// Fields
	[CompilerGenerated]
	private int <index>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <subIndex>k__BackingField; // 0x14
	[CompilerGenerated]
	private uint <BoardId>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <spriteName>k__BackingField; // 0x20
	[CompilerGenerated]
	private uint <cdnId>k__BackingField; // 0x28
	[CompilerGenerated]
	private ELimitedEvent.WL26SysTileType <GridType>k__BackingField; // 0x2C

	// Properties
	public int index { get; set; }
	public int subIndex { get; set; }
	public uint BoardId { get; set; }
	public string spriteName { get; set; }
	public uint cdnId { get; set; }
	public ELimitedEvent.WL26SysTileType GridType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19F635C Offset: 0x19F635C VA: 0x19F635C Slot: 4
	public int get_index() { }

	[CompilerGenerated]
	// RVA: 0x19F6364 Offset: 0x19F6364 VA: 0x19F6364
	private void set_index(int value) { }

	[CompilerGenerated]
	// RVA: 0x19F636C Offset: 0x19F636C VA: 0x19F636C Slot: 5
	public int get_subIndex() { }

	[CompilerGenerated]
	// RVA: 0x19F6374 Offset: 0x19F6374 VA: 0x19F6374
	private void set_subIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x19F637C Offset: 0x19F637C VA: 0x19F637C Slot: 6
	public uint get_BoardId() { }

	[CompilerGenerated]
	// RVA: 0x19F6384 Offset: 0x19F6384 VA: 0x19F6384
	private void set_BoardId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x19F638C Offset: 0x19F638C VA: 0x19F638C Slot: 7
	public string get_spriteName() { }

	[CompilerGenerated]
	// RVA: 0x19F6394 Offset: 0x19F6394 VA: 0x19F6394
	private void set_spriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x19F639C Offset: 0x19F639C VA: 0x19F639C Slot: 8
	public uint get_cdnId() { }

	[CompilerGenerated]
	// RVA: 0x19F63A4 Offset: 0x19F63A4 VA: 0x19F63A4
	private void set_cdnId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x19F63AC Offset: 0x19F63AC VA: 0x19F63AC Slot: 9
	public ELimitedEvent.WL26SysTileType get_GridType() { }

	[CompilerGenerated]
	// RVA: 0x19F63B4 Offset: 0x19F63B4 VA: 0x19F63B4
	private void set_GridType(ELimitedEvent.WL26SysTileType value) { }

	//  Slot: 12
	public abstract IWL26SYSBoardResultData OnReach(WL26SysRollResult result);

	// RVA: 0x19F63BC Offset: 0x19F63BC VA: 0x19F63BC
	public void .ctor(int index, int subIndex, WL26SysBoardDesc desc) { }

	// RVA: 0x19F6424 Offset: 0x19F6424 VA: 0x19F6424 Slot: 13
	public virtual void Reset() { }
}
