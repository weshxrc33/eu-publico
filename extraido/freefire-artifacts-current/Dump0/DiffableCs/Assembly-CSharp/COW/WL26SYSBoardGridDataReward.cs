// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSBoardGridDataReward : WL26SYSBoardGridDataEvent, IWL26SYSBoardGridDataReward, IWL26SYSBoardGridData // TypeDefIndex: 15534
{

	// Fields
	[CompilerGenerated]
	private AwardDesc <awardDesc>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <isCollapsed>k__BackingField; // 0x40

	// Properties
	public AwardDesc awardDesc { get; set; }
	public bool isCollapsed { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19F6EB8 Offset: 0x19F6EB8 VA: 0x19F6EB8 Slot: 16
	public AwardDesc get_awardDesc() { }

	[CompilerGenerated]
	// RVA: 0x19F6EC0 Offset: 0x19F6EC0 VA: 0x19F6EC0
	protected void set_awardDesc(AwardDesc value) { }

	[CompilerGenerated]
	// RVA: 0x19F6EC8 Offset: 0x19F6EC8 VA: 0x19F6EC8 Slot: 17
	public bool get_isCollapsed() { }

	[CompilerGenerated]
	// RVA: 0x19F6ED0 Offset: 0x19F6ED0 VA: 0x19F6ED0
	protected void set_isCollapsed(bool value) { }

	// RVA: 0x19F6ED8 Offset: 0x19F6ED8 VA: 0x19F6ED8
	public void .ctor(int index, int subIndex, WL26SysBoardDesc desc) { }

	// RVA: 0x19F6F50 Offset: 0x19F6F50 VA: 0x19F6F50 Slot: 12
	public override IWL26SYSBoardResultData OnReach(WL26SysRollResult result) { }

	// RVA: 0x19F7090 Offset: 0x19F7090 VA: 0x19F7090 Slot: 18
	public bool SetCollapseStatus() { }

	// RVA: 0x19F7104 Offset: 0x19F7104 VA: 0x19F7104
	public IWL26SYSBoardResultData <>iFixBaseProxy_OnReach(WL26SysRollResult P0) { }
}
