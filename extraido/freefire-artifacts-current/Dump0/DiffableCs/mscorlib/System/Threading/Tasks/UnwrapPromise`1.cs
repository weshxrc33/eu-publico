// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class UnwrapPromise<TResult> : Task<TResult>, ITaskCompletionAction // TypeDefIndex: 40368
{

	// Fields
	private byte _state; // 0x0
	private readonly bool _lookForOce; // 0x0

	// Properties
	public bool InvokeMayRunArbitraryCode { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task outerTask, bool lookForOce) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866CF58 Offset: 0x866CF58 VA: 0x866CF58
	|-UnwrapPromise<int>..ctor
	|
	|-RVA: 0x866DE28 Offset: 0x866DE28 VA: 0x866DE28
	|-UnwrapPromise<Int32Enum>..ctor
	|
	|-RVA: 0x866ECB4 Offset: 0x866ECB4 VA: 0x866ECB4
	|-UnwrapPromise<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void Invoke(Task completingTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866D18C Offset: 0x866D18C VA: 0x866D18C
	|-UnwrapPromise<int>.Invoke
	|
	|-RVA: 0x866E05C Offset: 0x866E05C VA: 0x866E05C
	|-UnwrapPromise<Int32Enum>.Invoke
	|
	|-RVA: 0x866EFEC Offset: 0x866EFEC VA: 0x866EFEC
	|-UnwrapPromise<__Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1
	private void InvokeCore(Task completingTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866D3C8 Offset: 0x866D3C8 VA: 0x866D3C8
	|-UnwrapPromise<int>.InvokeCore
	|
	|-RVA: 0x866E254 Offset: 0x866E254 VA: 0x866E254
	|-UnwrapPromise<Int32Enum>.InvokeCore
	|
	|-RVA: 0x866F1C4 Offset: 0x866F1C4 VA: 0x866F1C4
	|-UnwrapPromise<__Il2CppFullySharedGenericType>.InvokeCore
	*/

	// RVA: -1 Offset: -1
	private void InvokeCoreAsync(Task completingTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866D460 Offset: 0x866D460 VA: 0x866D460
	|-UnwrapPromise<int>.InvokeCoreAsync
	|
	|-RVA: 0x866E2EC Offset: 0x866E2EC VA: 0x866E2EC
	|-UnwrapPromise<Int32Enum>.InvokeCoreAsync
	|
	|-RVA: 0x866F35C Offset: 0x866F35C VA: 0x866F35C
	|-UnwrapPromise<__Il2CppFullySharedGenericType>.InvokeCoreAsync
	*/

	// RVA: -1 Offset: -1
	private void ProcessCompletedOuterTask(Task task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866D754 Offset: 0x866D754 VA: 0x866D754
	|-UnwrapPromise<int>.ProcessCompletedOuterTask
	|
	|-RVA: 0x866E5E0 Offset: 0x866E5E0 VA: 0x866E5E0
	|-UnwrapPromise<Int32Enum>.ProcessCompletedOuterTask
	|
	|-RVA: 0x866F6C0 Offset: 0x866F6C0 VA: 0x866F6C0
	|-UnwrapPromise<__Il2CppFullySharedGenericType>.ProcessCompletedOuterTask
	*/

	// RVA: -1 Offset: -1
	private bool TrySetFromTask(Task task, bool lookForOce) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866D934 Offset: 0x866D934 VA: 0x866D934
	|-UnwrapPromise<int>.TrySetFromTask
	|
	|-RVA: 0x866E7C0 Offset: 0x866E7C0 VA: 0x866E7C0
	|-UnwrapPromise<Int32Enum>.TrySetFromTask
	|
	|-RVA: 0x866F9D4 Offset: 0x866F9D4 VA: 0x866F9D4
	|-UnwrapPromise<__Il2CppFullySharedGenericType>.TrySetFromTask
	*/

	// RVA: -1 Offset: -1
	private void ProcessInnerTask(Task task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866DD60 Offset: 0x866DD60 VA: 0x866DD60
	|-UnwrapPromise<int>.ProcessInnerTask
	|
	|-RVA: 0x866EBEC Offset: 0x866EBEC VA: 0x866EBEC
	|-UnwrapPromise<Int32Enum>.ProcessInnerTask
	|
	|-RVA: 0x866FFAC Offset: 0x866FFAC VA: 0x866FFAC
	|-UnwrapPromise<__Il2CppFullySharedGenericType>.ProcessInnerTask
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool get_InvokeMayRunArbitraryCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866DE20 Offset: 0x866DE20 VA: 0x866DE20
	|-UnwrapPromise<int>.get_InvokeMayRunArbitraryCode
	|
	|-RVA: 0x866ECAC Offset: 0x866ECAC VA: 0x866ECAC
	|-UnwrapPromise<Int32Enum>.get_InvokeMayRunArbitraryCode
	|
	|-RVA: 0x86700DC Offset: 0x86700DC VA: 0x86700DC
	|-UnwrapPromise<__Il2CppFullySharedGenericType>.get_InvokeMayRunArbitraryCode
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c<TResult> // TypeDefIndex: 40367
{

	// Fields
	public static readonly UnwrapPromise.<>c<TResult> <>9; // 0x0
	public static WaitCallback <>9__8_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2DEEC Offset: 0x7B2DEEC VA: 0x7B2DEEC
	|-UnwrapPromise.<>c<int>..cctor
	|
	|-RVA: 0x7B2E1E0 Offset: 0x7B2E1E0 VA: 0x7B2E1E0
	|-UnwrapPromise.<>c<Int32Enum>..cctor
	|
	|-RVA: 0x7B2FD04 Offset: 0x7B2FD04 VA: 0x7B2FD04
	|-UnwrapPromise.<>c<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2E0BC Offset: 0x7B2E0BC VA: 0x7B2E0BC
	|-UnwrapPromise.<>c<int>..ctor
	|
	|-RVA: 0x7B2E3B0 Offset: 0x7B2E3B0 VA: 0x7B2E3B0
	|-UnwrapPromise.<>c<Int32Enum>..ctor
	|
	|-RVA: 0x7B2FF38 Offset: 0x7B2FF38 VA: 0x7B2FF38
	|-UnwrapPromise.<>c<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <InvokeCoreAsync>b__8_0(object state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2E0C4 Offset: 0x7B2E0C4 VA: 0x7B2E0C4
	|-UnwrapPromise.<>c<int>.<InvokeCoreAsync>b__8_0
	|
	|-RVA: 0x7B2E3B8 Offset: 0x7B2E3B8 VA: 0x7B2E3B8
	|-UnwrapPromise.<>c<Int32Enum>.<InvokeCoreAsync>b__8_0
	|
	|-RVA: 0x7B2FF40 Offset: 0x7B2FF40 VA: 0x7B2FF40
	|-UnwrapPromise.<>c<__Il2CppFullySharedGenericType>.<InvokeCoreAsync>b__8_0
	*/
}
