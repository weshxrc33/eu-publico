// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
public struct AsyncTaskMethodBuilder<TResult> // TypeDefIndex: 40926
{

	// Fields
	internal static readonly Task<TResult> s_defaultResultTask; // 0x0
	private AsyncMethodBuilderCore m_coreState; // 0x0
	private Task<TResult> m_task; // 0x0

	// Properties
	public Task<TResult> Task { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static AsyncTaskMethodBuilder<TResult> Create() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A2370 Offset: 0x81A2370 VA: 0x81A2370
	|-AsyncTaskMethodBuilder<bool>.Create
	|
	|-RVA: 0x81A3DDC Offset: 0x81A3DDC VA: 0x81A3DDC
	|-AsyncTaskMethodBuilder<int>.Create
	|
	|-RVA: 0x81A5848 Offset: 0x81A5848 VA: 0x81A5848
	|-AsyncTaskMethodBuilder<object>.Create
	|
	|-RVA: 0x81A6428 Offset: 0x81A6428 VA: 0x81A6428
	|-AsyncTaskMethodBuilder<VoidTaskResult>.Create
	|
	|-RVA: 0x81A7E98 Offset: 0x81A7E98 VA: 0x81A7E98
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.Create
	*/

	[DebuggerStepThrough]
	// RVA: -1 Offset: -1
	public void Start<TStateMachine>(ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7845360 Offset: 0x7845360 VA: 0x7845360
	|-AsyncTaskMethodBuilder<bool>.Start<SemaphoreSlim.<WaitUntilCountOrTimeoutAsync>d__32>
	|
	|-RVA: 0x7846A94 Offset: 0x7846A94 VA: 0x7846A94
	|-AsyncTaskMethodBuilder<int>.Start<object>
	|
	|-RVA: 0x7846C50 Offset: 0x7846C50 VA: 0x7846C50
	|-AsyncTaskMethodBuilder<int>.Start<CryptoStream.<ReadAsyncCore>d__42>
	|
	|-RVA: 0x7846D5C Offset: 0x7846D5C VA: 0x7846D5C
	|-AsyncTaskMethodBuilder<int>.Start<CryptoStream.<ReadAsyncInternal>d__37>
	|
	|-RVA: 0x7846E68 Offset: 0x7846E68 VA: 0x7846E68
	|-AsyncTaskMethodBuilder<int>.Start<DownloadMgr.<MergeChunksAsync>d__91>
	|
	|-RVA: 0x7846F74 Offset: 0x7846F74 VA: 0x7846F74
	|-AsyncTaskMethodBuilder<int>.Start<Stream.<<ReadAsync>g__FinishReadAsync|44_0>d>
	|
	|-RVA: 0x7848010 Offset: 0x7848010 VA: 0x7848010
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.Start<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A237C Offset: 0x81A237C VA: 0x81A237C
	|-AsyncTaskMethodBuilder<bool>.SetStateMachine
	|
	|-RVA: 0x81A3DE8 Offset: 0x81A3DE8 VA: 0x81A3DE8
	|-AsyncTaskMethodBuilder<int>.SetStateMachine
	|
	|-RVA: 0x81A5854 Offset: 0x81A5854 VA: 0x81A5854
	|-AsyncTaskMethodBuilder<object>.SetStateMachine
	|
	|-RVA: 0x81A6434 Offset: 0x81A6434 VA: 0x81A6434
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetStateMachine
	|
	|-RVA: 0x81A7EA4 Offset: 0x81A7EA4 VA: 0x81A7EA4
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.SetStateMachine
	*/

	// RVA: -1 Offset: -1
	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7844D7C Offset: 0x7844D7C VA: 0x7844D7C
	|-AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>, SemaphoreSlim.<WaitUntilCountOrTimeoutAsync>d__32>
	|
	|-RVA: 0x7845094 Offset: 0x7845094 VA: 0x7845094
	|-AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, SemaphoreSlim.<WaitUntilCountOrTimeoutAsync>d__32>
	|
	|-RVA: 0x78454A4 Offset: 0x78454A4 VA: 0x78454A4
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, object>
	|
	|-RVA: 0x7845724 Offset: 0x7845724 VA: 0x7845724
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, DownloadMgr.<MergeChunksAsync>d__91>
	|
	|-RVA: 0x7845A00 Offset: 0x7845A00 VA: 0x7845A00
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, Stream.<<ReadAsync>g__FinishReadAsync|44_0>d>
	|
	|-RVA: 0x7845CCC Offset: 0x7845CCC VA: 0x7845CCC
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<TaskAwaiter<int>, CryptoStream.<ReadAsyncInternal>d__37>
	|
	|-RVA: 0x7845F98 Offset: 0x7845F98 VA: 0x7845F98
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ValueTaskAwaiter<int>, CryptoStream.<ReadAsyncCore>d__42>
	|
	|-RVA: 0x784626C Offset: 0x784626C VA: 0x784626C
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ForceAsyncAwaiter, CryptoStream.<ReadAsyncInternal>d__37>
	|
	|-RVA: 0x7846538 Offset: 0x7846538 VA: 0x7846538
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, object>
	|
	|-RVA: 0x78467B8 Offset: 0x78467B8 VA: 0x78467B8
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, DownloadMgr.<MergeChunksAsync>d__91>
	|
	|-RVA: 0x7847080 Offset: 0x7847080 VA: 0x7847080
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ForceAsyncAwaiter, CryptoStream.<WriteAsyncInternal>d__46>
	|
	|-RVA: 0x784734C Offset: 0x784734C VA: 0x784734C
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<TaskAwaiter, CryptoStream.<WriteAsyncInternal>d__46>
	|
	|-RVA: 0x7847618 Offset: 0x7847618 VA: 0x7847618
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ValueTaskAwaiter, CryptoStream.<WriteAsyncCore>d__49>
	|
	|-RVA: 0x7847918 Offset: 0x7847918 VA: 0x7847918
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, Stream.<FinishWriteAsync>d__57>
	|
	|-RVA: 0x7847BD4 Offset: 0x7847BD4 VA: 0x7847BD4
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> get_Task() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A2390 Offset: 0x81A2390 VA: 0x81A2390
	|-AsyncTaskMethodBuilder<bool>.get_Task
	|
	|-RVA: 0x81A3DFC Offset: 0x81A3DFC VA: 0x81A3DFC
	|-AsyncTaskMethodBuilder<int>.get_Task
	|
	|-RVA: 0x81A5868 Offset: 0x81A5868 VA: 0x81A5868
	|-AsyncTaskMethodBuilder<object>.get_Task
	|
	|-RVA: 0x81A6448 Offset: 0x81A6448 VA: 0x81A6448
	|-AsyncTaskMethodBuilder<VoidTaskResult>.get_Task
	|
	|-RVA: 0x81A7EB8 Offset: 0x81A7EB8 VA: 0x81A7EB8
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.get_Task
	*/

	// RVA: -1 Offset: -1
	public void SetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A24AC Offset: 0x81A24AC VA: 0x81A24AC
	|-AsyncTaskMethodBuilder<bool>.SetResult
	|
	|-RVA: 0x81A3F18 Offset: 0x81A3F18 VA: 0x81A3F18
	|-AsyncTaskMethodBuilder<int>.SetResult
	|
	|-RVA: 0x81A5984 Offset: 0x81A5984 VA: 0x81A5984
	|-AsyncTaskMethodBuilder<object>.SetResult
	|
	|-RVA: 0x81A6564 Offset: 0x81A6564 VA: 0x81A6564
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetResult
	|
	|-RVA: 0x81A8024 Offset: 0x81A8024 VA: 0x81A8024
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.SetResult
	*/

	// RVA: -1 Offset: -1
	internal void SetResult(Task<TResult> completedTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A2734 Offset: 0x81A2734 VA: 0x81A2734
	|-AsyncTaskMethodBuilder<bool>.SetResult
	|
	|-RVA: 0x81A41A0 Offset: 0x81A41A0 VA: 0x81A41A0
	|-AsyncTaskMethodBuilder<int>.SetResult
	|
	|-RVA: 0x81A5C0C Offset: 0x81A5C0C VA: 0x81A5C0C
	|-AsyncTaskMethodBuilder<object>.SetResult
	|
	|-RVA: 0x81A67F0 Offset: 0x81A67F0 VA: 0x81A67F0
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetResult
	|
	|-RVA: 0x81A858C Offset: 0x81A858C VA: 0x81A858C
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.SetResult
	*/

	// RVA: -1 Offset: -1
	public void SetException(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A2854 Offset: 0x81A2854 VA: 0x81A2854
	|-AsyncTaskMethodBuilder<bool>.SetException
	|
	|-RVA: 0x81A42C0 Offset: 0x81A42C0 VA: 0x81A42C0
	|-AsyncTaskMethodBuilder<int>.SetException
	|
	|-RVA: 0x81A5D2C Offset: 0x81A5D2C VA: 0x81A5D2C
	|-AsyncTaskMethodBuilder<object>.SetException
	|
	|-RVA: 0x81A6910 Offset: 0x81A6910 VA: 0x81A6910
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetException
	|
	|-RVA: 0x81A8818 Offset: 0x81A8818 VA: 0x81A8818
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.SetException
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> GetTaskForResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A2A7C Offset: 0x81A2A7C VA: 0x81A2A7C
	|-AsyncTaskMethodBuilder<bool>.GetTaskForResult
	|
	|-RVA: 0x81A44E8 Offset: 0x81A44E8 VA: 0x81A44E8
	|-AsyncTaskMethodBuilder<int>.GetTaskForResult
	|
	|-RVA: 0x81A5F54 Offset: 0x81A5F54 VA: 0x81A5F54
	|-AsyncTaskMethodBuilder<object>.GetTaskForResult
	|
	|-RVA: 0x81A6B38 Offset: 0x81A6B38 VA: 0x81A6B38
	|-AsyncTaskMethodBuilder<VoidTaskResult>.GetTaskForResult
	|
	|-RVA: 0x81A8A90 Offset: 0x81A8A90 VA: 0x81A8A90
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.GetTaskForResult
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A3C2C Offset: 0x81A3C2C VA: 0x81A3C2C
	|-AsyncTaskMethodBuilder<bool>..cctor
	|
	|-RVA: 0x81A5698 Offset: 0x81A5698 VA: 0x81A5698
	|-AsyncTaskMethodBuilder<int>..cctor
	|
	|-RVA: 0x81A6278 Offset: 0x81A6278 VA: 0x81A6278
	|-AsyncTaskMethodBuilder<object>..cctor
	|
	|-RVA: 0x81A7CE8 Offset: 0x81A7CE8 VA: 0x81A7CE8
	|-AsyncTaskMethodBuilder<VoidTaskResult>..cctor
	|
	|-RVA: 0x81AA1C8 Offset: 0x81AA1C8 VA: 0x81AA1C8
	|-AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>..cctor
	*/
}
