// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWL26SYSBoardGridDataReward : IWL26SYSBoardGridData // TypeDefIndex: 15525
{

	// Properties
	public abstract AwardDesc awardDesc { get; }
	public abstract bool isCollapsed { get; }

	// Methods

	//  Slot: 0
	public abstract AwardDesc get_awardDesc();

	//  Slot: 1
	public abstract bool get_isCollapsed();

	//  Slot: 2
	public abstract bool SetCollapseStatus();
}
