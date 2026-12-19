// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWL26SYSBoardGridDataEvent : IWL26SYSBoardGridData // TypeDefIndex: 15526
{

	// Properties
	public abstract ELimitedEvent.WL26SysEventType EventType { get; }
	public abstract uint EventValue { get; }

	// Methods

	//  Slot: 0
	public abstract ELimitedEvent.WL26SysEventType get_EventType();

	//  Slot: 1
	public abstract uint get_EventValue();
}
