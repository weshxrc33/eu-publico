// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSBoardGridDataEvent : BaseWL26SYSBoardGridData, IWL26SYSBoardGridDataEvent, IWL26SYSBoardGridData // TypeDefIndex: 15532
{

	// Fields
	[CompilerGenerated]
	private ELimitedEvent.WL26SysEventType <EventType>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <EventValue>k__BackingField; // 0x34

	// Properties
	public ELimitedEvent.WL26SysEventType EventType { get; set; }
	public uint EventValue { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19F69FC Offset: 0x19F69FC VA: 0x19F69FC Slot: 14
	public ELimitedEvent.WL26SysEventType get_EventType() { }

	[CompilerGenerated]
	// RVA: 0x19F6A04 Offset: 0x19F6A04 VA: 0x19F6A04
	protected void set_EventType(ELimitedEvent.WL26SysEventType value) { }

	[CompilerGenerated]
	// RVA: 0x19F6A0C Offset: 0x19F6A0C VA: 0x19F6A0C Slot: 15
	public uint get_EventValue() { }

	[CompilerGenerated]
	// RVA: 0x19F6A14 Offset: 0x19F6A14 VA: 0x19F6A14
	protected void set_EventValue(uint value) { }

	// RVA: 0x19F6A1C Offset: 0x19F6A1C VA: 0x19F6A1C
	public void .ctor(int index, int subIndex, WL26SysBoardDesc desc) { }

	// RVA: 0x19F6A88 Offset: 0x19F6A88 VA: 0x19F6A88 Slot: 12
	public override IWL26SYSBoardResultData OnReach(WL26SysRollResult result) { }

	// RVA: 0x19F6BB8 Offset: 0x19F6BB8 VA: 0x19F6BB8
	public IWL26SYSBoardResultData.EBoardResultType GetResultType() { }

	// RVA: 0x19F6C60 Offset: 0x19F6C60 VA: 0x19F6C60 Slot: 13
	public override void Reset() { }

	// RVA: 0x19F6CB8 Offset: 0x19F6CB8 VA: 0x19F6CB8
	public void <>iFixBaseProxy_Reset() { }
}
