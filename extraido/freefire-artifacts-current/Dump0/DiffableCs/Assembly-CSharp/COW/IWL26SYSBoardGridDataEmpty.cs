// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWL26SYSBoardGridDataEmpty : IWL26SYSBoardGridData // TypeDefIndex: 15527
{

	// Properties
	public abstract WL26SysBoardDice diceData { get; }

	// Methods

	//  Slot: 0
	public abstract WL26SysBoardDice get_diceData();

	//  Slot: 1
	public abstract bool AddBoardDice(WL26SysBoardDice dice);
}
