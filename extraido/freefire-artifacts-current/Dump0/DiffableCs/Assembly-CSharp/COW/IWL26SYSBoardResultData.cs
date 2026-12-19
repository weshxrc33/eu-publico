// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWL26SYSBoardResultData // TypeDefIndex: 15536
{

	// Properties
	public abstract IWL26SYSBoardResultData.EBoardResultType resultType { get; }
	public abstract int index { get; }

	// Methods

	//  Slot: 0
	public abstract IWL26SYSBoardResultData.EBoardResultType get_resultType();

	//  Slot: 1
	public abstract int get_index();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBoardResultType // TypeDefIndex: 15535
{

	// Fields
	public int value__; // 0x0
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_UNKNOWN = 0;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_START_POINT = 1;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_REWARD = 2;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_EMPTY = 3;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_FRIEND = 4;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_WIND_JUMP = 5;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_SUPER_DICE = 6;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_LUCKY_COMBO = 7;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_POINT_MUTIPLIER = 8;
	public const IWL26SYSBoardResultData.EBoardResultType TYPE_AURORA = 9;
}
