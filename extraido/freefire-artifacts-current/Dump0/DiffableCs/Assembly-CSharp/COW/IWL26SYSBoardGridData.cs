// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWL26SYSBoardGridData // TypeDefIndex: 15523
{

	// Properties
	public abstract int index { get; }
	public abstract int subIndex { get; }
	public abstract uint BoardId { get; }
	public abstract string spriteName { get; }
	public abstract uint cdnId { get; }
	public abstract ELimitedEvent.WL26SysTileType GridType { get; }

	// Methods

	//  Slot: 0
	public abstract int get_index();

	//  Slot: 1
	public abstract int get_subIndex();

	//  Slot: 2
	public abstract uint get_BoardId();

	//  Slot: 3
	public abstract string get_spriteName();

	//  Slot: 4
	public abstract uint get_cdnId();

	//  Slot: 5
	public abstract ELimitedEvent.WL26SysTileType get_GridType();

	//  Slot: 6
	public abstract IWL26SYSBoardResultData OnReach(WL26SysRollResult result);

	//  Slot: 7
	public abstract void Reset();
}
