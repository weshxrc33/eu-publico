// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWL26SYSBoardFlowData // TypeDefIndex: 15506
{

	// Properties
	public abstract EWL26SYSBoardFlowType FlowType { get; }
	public abstract bool IsStarted { get; }
	public abstract bool IsFinished { get; }

	// Methods

	//  Slot: 0
	public abstract EWL26SYSBoardFlowType get_FlowType();

	//  Slot: 1
	public abstract bool get_IsStarted();

	//  Slot: 2
	public abstract bool get_IsFinished();

	//  Slot: 3
	public abstract void Start(UIModelWL26SYS.IWL26SYSContext context);

	//  Slot: 4
	public abstract void Complete(UIModelWL26SYS.IWL26SYSContext context, EWL26SYSBoardFlowFinishReason reason);
}
