// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
public class TaskFactory<TResult> // TypeDefIndex: 40351
{

	// Fields
	private CancellationToken m_defaultCancellationToken; // 0x0
	private TaskScheduler m_defaultScheduler; // 0x0
	private TaskCreationOptions m_defaultCreationOptions; // 0x0
	private TaskContinuationOptions m_defaultContinuationOptions; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal static Task<TResult> FromAsyncTrim<TInstance, TArgs>(TInstance thisRef, TArgs args, Func<TInstance, TArgs, AsyncCallback, object, IAsyncResult> beginMethod, Func<TInstance, IAsyncResult, TResult> endMethod) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784CB7C Offset: 0x784CB7C VA: 0x784CB7C
	|-TaskFactory<int>.FromAsyncTrim<object, Stream.ReadWriteParameters>
	|
	|-RVA: 0x784CE14 Offset: 0x784CE14 VA: 0x784CE14
	|-TaskFactory<VoidTaskResult>.FromAsyncTrim<object, Stream.ReadWriteParameters>
	|
	|-RVA: 0x784D0AC Offset: 0x784D0AC VA: 0x784D0AC
	|-TaskFactory<__Il2CppFullySharedGenericType>.FromAsyncTrim<object, __Il2CppFullySharedGenericType>
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class FromAsyncTrimPromise<TResult, TInstance> : Task<TResult> // TypeDefIndex: 40350
{

	// Fields
	internal static readonly AsyncCallback s_completeFromAsyncResult; // 0x0
	private TInstance m_thisRef; // 0x0
	private Func<TInstance, IAsyncResult, TResult> m_endMethod; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A7918 Offset: 0x80A7918 VA: 0x80A7918
	|-TaskFactory.FromAsyncTrimPromise<int, object>..ctor
	|
	|-RVA: 0x80A7FAC Offset: 0x80A7FAC VA: 0x80A7FAC
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>..ctor
	|
	|-RVA: 0x80A8640 Offset: 0x80A8640 VA: 0x80A8640
	|-TaskFactory.FromAsyncTrimPromise<__Il2CppFullySharedGenericType, object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal static void CompleteFromAsyncResult(IAsyncResult asyncResult) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A7984 Offset: 0x80A7984 VA: 0x80A7984
	|-TaskFactory.FromAsyncTrimPromise<int, object>.CompleteFromAsyncResult
	|
	|-RVA: 0x80A8018 Offset: 0x80A8018 VA: 0x80A8018
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>.CompleteFromAsyncResult
	|
	|-RVA: 0x80A8764 Offset: 0x80A8764 VA: 0x80A8764
	|-TaskFactory.FromAsyncTrimPromise<__Il2CppFullySharedGenericType, object>.CompleteFromAsyncResult
	*/

	// RVA: -1 Offset: -1
	internal void Complete(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod, IAsyncResult asyncResult, bool requiresSynchronization) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A7C3C Offset: 0x80A7C3C VA: 0x80A7C3C
	|-TaskFactory.FromAsyncTrimPromise<int, object>.Complete
	|
	|-RVA: 0x80A82D0 Offset: 0x80A82D0 VA: 0x80A82D0
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>.Complete
	|
	|-RVA: 0x80A8BA8 Offset: 0x80A8BA8 VA: 0x80A8BA8
	|-TaskFactory.FromAsyncTrimPromise<__Il2CppFullySharedGenericType, object>.Complete
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A7E28 Offset: 0x80A7E28 VA: 0x80A7E28
	|-TaskFactory.FromAsyncTrimPromise<int, object>..cctor
	|
	|-RVA: 0x80A84BC Offset: 0x80A84BC VA: 0x80A84BC
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>..cctor
	|
	|-RVA: 0x80A8F3C Offset: 0x80A8F3C VA: 0x80A8F3C
	|-TaskFactory.FromAsyncTrimPromise<__Il2CppFullySharedGenericType, object>..cctor
	*/
}
