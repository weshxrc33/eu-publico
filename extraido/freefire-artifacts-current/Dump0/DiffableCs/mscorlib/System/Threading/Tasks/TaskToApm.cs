// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal static class TaskToApm // TypeDefIndex: 40342
{

	// Methods

	// RVA: 0x8BFC9E4 Offset: 0x8BFC9E4 VA: 0x8BFC9E4
	public static IAsyncResult Begin(Task task, AsyncCallback callback, object state) { }

	// RVA: 0x8BFCD6C Offset: 0x8BFCD6C VA: 0x8BFCD6C
	public static void End(IAsyncResult asyncResult) { }

	// RVA: -1 Offset: -1
	public static TResult End<TResult>(IAsyncResult asyncResult) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BA968 Offset: 0x79BA968 VA: 0x79BA968
	|-TaskToApm.End<int>
	|
	|-RVA: 0x79BAAD0 Offset: 0x79BAAD0 VA: 0x79BAAD0
	|-TaskToApm.End<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8BFCC54 Offset: 0x8BFCC54 VA: 0x8BFCC54
	private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class TaskWrapperAsyncResult : IAsyncResult // TypeDefIndex: 40340
{

	// Fields
	internal readonly Task Task; // 0x10
	private readonly object _state; // 0x18
	private readonly bool _completedSynchronously; // 0x20

	// Properties
	private object System.IAsyncResult.AsyncState { get; }
	private bool System.IAsyncResult.CompletedSynchronously { get; }
	private WaitHandle System.IAsyncResult.AsyncWaitHandle { get; }

	// Methods

	// RVA: 0x8BFCBF8 Offset: 0x8BFCBF8 VA: 0x8BFCBF8
	internal void .ctor(Task task, object state, bool completedSynchronously) { }

	// RVA: 0x8BFCED0 Offset: 0x8BFCED0 VA: 0x8BFCED0 Slot: 5
	private object System.IAsyncResult.get_AsyncState() { }

	// RVA: 0x8BFCED8 Offset: 0x8BFCED8 VA: 0x8BFCED8 Slot: 6
	private bool System.IAsyncResult.get_CompletedSynchronously() { }

	// RVA: 0x8BFCEE0 Offset: 0x8BFCEE0 VA: 0x8BFCEE0 Slot: 4
	private WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 40341
{

	// Fields
	public AsyncCallback callback; // 0x10
	public IAsyncResult asyncResult; // 0x18

	// Methods

	// RVA: 0x8BFCE94 Offset: 0x8BFCE94 VA: 0x8BFCE94
	public void .ctor() { }

	// RVA: 0x8BFCFAC Offset: 0x8BFCFAC VA: 0x8BFCFAC
	internal void <InvokeCallbackWhenTaskCompletes>b__0() { }
}
