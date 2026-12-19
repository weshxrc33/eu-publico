// Dll : IFix.Core.dll
// Namespace: IFix.Core
internal class GenericDelegate // TypeDefIndex: 43928
{

	// Fields
	private VirtualMachine virtualMachine; // 0x10
	private int methodId; // 0x18
	private object anonObj; // 0x20
	private bool pushSelf; // 0x28
	private int extraArgNum; // 0x2C

	// Methods

	// RVA: 0x87E9A20 Offset: 0x87E9A20 VA: 0x87E9A20
	internal void .ctor(VirtualMachine virtualMachine, int methodId, object anonObj) { }

	// RVA: 0x87E9A8C Offset: 0x87E9A8C VA: 0x87E9A8C
	public void Action() { }

	// RVA: -1 Offset: -1
	public void Action<T1>(T1 p1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952BAC Offset: 0x7952BAC VA: 0x7952BAC
	|-GenericDelegate.Action<object>
	*/

	// RVA: -1 Offset: -1
	public void Action<T1, T2>(T1 p1, T2 p2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952C40 Offset: 0x7952C40 VA: 0x7952C40
	|-GenericDelegate.Action<object, object>
	*/

	// RVA: -1 Offset: -1
	public void Action<T1, T2, T3>(T1 p1, T2 p2, T3 p3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952CF0 Offset: 0x7952CF0 VA: 0x7952CF0
	|-GenericDelegate.Action<object, object, object>
	*/

	// RVA: -1 Offset: -1
	public void Action<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952DB4 Offset: 0x7952DB4 VA: 0x7952DB4
	|-GenericDelegate.Action<object, object, object, object>
	*/

	// RVA: -1 Offset: -1
	public TResult Func<TResult>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952E94 Offset: 0x7952E94 VA: 0x7952E94
	|-GenericDelegate.Func<object>
	*/

	// RVA: -1 Offset: -1
	public TResult Func<T1, TResult>(T1 p1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952FBC Offset: 0x7952FBC VA: 0x7952FBC
	|-GenericDelegate.Func<object, object>
	*/

	// RVA: -1 Offset: -1
	public TResult Func<T1, T2, TResult>(T1 p1, T2 p2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79530FC Offset: 0x79530FC VA: 0x79530FC
	|-GenericDelegate.Func<object, object, object>
	*/

	// RVA: -1 Offset: -1
	public TResult Func<T1, T2, T3, TResult>(T1 p1, T2 p2, T3 p3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7953250 Offset: 0x7953250 VA: 0x7953250
	|-GenericDelegate.Func<object, object, object, object>
	*/

	// RVA: -1 Offset: -1
	public TResult Func<T1, T2, T3, T4, TResult>(T1 p1, T2 p2, T3 p3, T4 p4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79533C4 Offset: 0x79533C4 VA: 0x79533C4
	|-GenericDelegate.Func<object, object, object, object, object>
	*/
}
