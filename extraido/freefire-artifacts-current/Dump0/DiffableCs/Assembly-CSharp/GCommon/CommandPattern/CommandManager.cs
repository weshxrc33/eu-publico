// Dll : Assembly-CSharp.dll
// Namespace: GCommon.CommandPattern
public class CommandManager // TypeDefIndex: 39499
{

	// Fields
	private readonly CommandManager.RingStack<Command> m_ExecuteStack; // 0x10
	private readonly CommandManager.RingStack<Command> m_UnExecuteStack; // 0x18

	// Methods

	// RVA: 0x731B600 Offset: 0x731B600 VA: 0x731B600
	public void .ctor(int cacheCount) { }

	// RVA: 0x731B78C Offset: 0x731B78C VA: 0x731B78C
	public bool CanUndo() { }

	// RVA: 0x731B7EC Offset: 0x731B7EC VA: 0x731B7EC
	public bool CanRedo() { }

	// RVA: 0x731B84C Offset: 0x731B84C VA: 0x731B84C Slot: 4
	public virtual void ExecuteCommand(Command command) { }

	// RVA: 0x731BC70 Offset: 0x731BC70 VA: 0x731BC70
	public void PushCommand(Command command) { }

	// RVA: 0x731BD98 Offset: 0x731BD98 VA: 0x731BD98
	public void Clear() { }

	// RVA: 0x731BE98 Offset: 0x731BE98 VA: 0x731BE98
	public void Undo() { }

	// RVA: 0x731C000 Offset: 0x731C000 VA: 0x731C000
	public void Redo() { }

	// RVA: 0x731BA3C Offset: 0x731BA3C VA: 0x731BA3C
	private void ClearStack(CommandManager.RingStack<Command> stack) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal class RingStack<T> // TypeDefIndex: 39498
{

	// Fields
	protected T[] m_Datas; // 0x0
	protected int m_Capacity; // 0x0
	protected bool m_AllowOverflow; // 0x0
	protected int m_Size; // 0x0
	protected int m_Head; // 0x0
	protected int m_Tail; // 0x0

	// Properties
	public int Count { get; }
	public bool AllowOverflow { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int capacity, bool allowOverflow) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C0FE8 Offset: 0x85C0FE8 VA: 0x85C0FE8
	|-CommandManager.RingStack<object>..ctor
	|
	|-RVA: 0x85C1354 Offset: 0x85C1354 VA: 0x85C1354
	|-CommandManager.RingStack<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C1070 Offset: 0x85C1070 VA: 0x85C1070
	|-CommandManager.RingStack<object>.get_Count
	|
	|-RVA: 0x85C13DC Offset: 0x85C13DC VA: 0x85C13DC
	|-CommandManager.RingStack<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public bool get_AllowOverflow() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C1078 Offset: 0x85C1078 VA: 0x85C1078
	|-CommandManager.RingStack<object>.get_AllowOverflow
	|
	|-RVA: 0x85C13E4 Offset: 0x85C13E4 VA: 0x85C13E4
	|-CommandManager.RingStack<__Il2CppFullySharedGenericType>.get_AllowOverflow
	*/

	// RVA: -1 Offset: -1
	public T Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C1080 Offset: 0x85C1080 VA: 0x85C1080
	|-CommandManager.RingStack<object>.Pop
	|
	|-RVA: 0x85C13EC Offset: 0x85C13EC VA: 0x85C13EC
	|-CommandManager.RingStack<__Il2CppFullySharedGenericType>.Pop
	*/

	// RVA: -1 Offset: -1
	public void Push(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C112C Offset: 0x85C112C VA: 0x85C112C
	|-CommandManager.RingStack<object>.Push
	|
	|-RVA: 0x85C153C Offset: 0x85C153C VA: 0x85C153C
	|-CommandManager.RingStack<__Il2CppFullySharedGenericType>.Push
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C125C Offset: 0x85C125C VA: 0x85C125C
	|-CommandManager.RingStack<object>.Clear
	|
	|-RVA: 0x85C17F0 Offset: 0x85C17F0 VA: 0x85C17F0
	|-CommandManager.RingStack<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1
	protected void Add(T item, bool overflow) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C12DC Offset: 0x85C12DC VA: 0x85C12DC
	|-CommandManager.RingStack<object>.Add
	|
	|-RVA: 0x85C1968 Offset: 0x85C1968 VA: 0x85C1968
	|-CommandManager.RingStack<__Il2CppFullySharedGenericType>.Add
	*/
}
