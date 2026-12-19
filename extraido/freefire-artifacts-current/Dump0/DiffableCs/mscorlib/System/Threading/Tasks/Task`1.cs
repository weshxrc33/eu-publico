// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[DebuggerTypeProxy]
[DebuggerDisplay("Id = {Id}, Status = {Status}, Method = {DebuggerDisplayMethodDescription}, Result = {DebuggerDisplayResultDescription}")]
public class Task<TResult> : Task // TypeDefIndex: 40348
{

	// Fields
	internal TResult m_result; // 0x0
	private static TaskFactory<TResult> s_defaultFactory; // 0x0

	// Properties
	[DebuggerBrowsable]
	public TResult Result { get; }
	internal TResult ResultOnSuccess { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860E8D8 Offset: 0x860E8D8 VA: 0x860E8D8
	|-Task<bool>..ctor
	|
	|-RVA: 0x860F6CC Offset: 0x860F6CC VA: 0x860F6CC
	|-Task<int>..ctor
	|
	|-RVA: 0x86104C0 Offset: 0x86104C0 VA: 0x86104C0
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x86112B4 Offset: 0x86112B4 VA: 0x86112B4
	|-Task<object>..ctor
	|
	|-RVA: 0x86120D8 Offset: 0x86120D8 VA: 0x86120D8
	|-Task<VoidTaskResult>..ctor
	|
	|-RVA: 0x8612ED0 Offset: 0x8612ED0 VA: 0x8612ED0
	|-Task<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(object state, TaskCreationOptions options) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860E960 Offset: 0x860E960 VA: 0x860E960
	|-Task<bool>..ctor
	|
	|-RVA: 0x860F754 Offset: 0x860F754 VA: 0x860F754
	|-Task<int>..ctor
	|
	|-RVA: 0x8610548 Offset: 0x8610548 VA: 0x8610548
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x861133C Offset: 0x861133C VA: 0x861133C
	|-Task<object>..ctor
	|
	|-RVA: 0x8612160 Offset: 0x8612160 VA: 0x8612160
	|-Task<VoidTaskResult>..ctor
	|
	|-RVA: 0x8612F58 Offset: 0x8612F58 VA: 0x8612F58
	|-Task<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860E9E0 Offset: 0x860E9E0 VA: 0x860E9E0
	|-Task<bool>..ctor
	|
	|-RVA: 0x860F7D4 Offset: 0x860F7D4 VA: 0x860F7D4
	|-Task<int>..ctor
	|
	|-RVA: 0x86105C8 Offset: 0x86105C8 VA: 0x86105C8
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x86113BC Offset: 0x86113BC VA: 0x86113BC
	|-Task<object>..ctor
	|
	|-RVA: 0x86121E0 Offset: 0x86121E0 VA: 0x86121E0
	|-Task<VoidTaskResult>..ctor
	|
	|-RVA: 0x8612FD8 Offset: 0x8612FD8 VA: 0x8612FD8
	|-Task<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(bool canceled, TResult result, TaskCreationOptions creationOptions, CancellationToken ct) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860EA5C Offset: 0x860EA5C VA: 0x860EA5C
	|-Task<bool>..ctor
	|
	|-RVA: 0x860F850 Offset: 0x860F850 VA: 0x860F850
	|-Task<int>..ctor
	|
	|-RVA: 0x8610644 Offset: 0x8610644 VA: 0x8610644
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x8611440 Offset: 0x8611440 VA: 0x8611440
	|-Task<object>..ctor
	|
	|-RVA: 0x861225C Offset: 0x861225C VA: 0x861225C
	|-Task<VoidTaskResult>..ctor
	|
	|-RVA: 0x861313C Offset: 0x861313C VA: 0x861313C
	|-Task<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860EAF8 Offset: 0x860EAF8 VA: 0x860EAF8
	|-Task<bool>..ctor
	|
	|-RVA: 0x860F8EC Offset: 0x860F8EC VA: 0x860F8EC
	|-Task<int>..ctor
	|
	|-RVA: 0x86106E0 Offset: 0x86106E0 VA: 0x86106E0
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x86114FC Offset: 0x86114FC VA: 0x86114FC
	|-Task<object>..ctor
	|
	|-RVA: 0x86122F8 Offset: 0x86122F8 VA: 0x86122F8
	|-Task<VoidTaskResult>..ctor
	|
	|-RVA: 0x86132C0 Offset: 0x86132C0 VA: 0x86132C0
	|-Task<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860EC1C Offset: 0x860EC1C VA: 0x860EC1C
	|-Task<bool>..ctor
	|
	|-RVA: 0x860FA10 Offset: 0x860FA10 VA: 0x860FA10
	|-Task<int>..ctor
	|
	|-RVA: 0x8610804 Offset: 0x8610804 VA: 0x8610804
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x8611620 Offset: 0x8611620 VA: 0x8611620
	|-Task<object>..ctor
	|
	|-RVA: 0x861241C Offset: 0x861241C VA: 0x861241C
	|-Task<VoidTaskResult>..ctor
	|
	|-RVA: 0x86133CC Offset: 0x86133CC VA: 0x86133CC
	|-Task<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(Delegate valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860ECD8 Offset: 0x860ECD8 VA: 0x860ECD8
	|-Task<bool>..ctor
	|
	|-RVA: 0x860FACC Offset: 0x860FACC VA: 0x860FACC
	|-Task<int>..ctor
	|
	|-RVA: 0x86108C0 Offset: 0x86108C0 VA: 0x86108C0
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x86116DC Offset: 0x86116DC VA: 0x86116DC
	|-Task<object>..ctor
	|
	|-RVA: 0x86124D8 Offset: 0x86124D8 VA: 0x86124D8
	|-Task<VoidTaskResult>..ctor
	|
	|-RVA: 0x8613488 Offset: 0x8613488 VA: 0x8613488
	|-Task<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> StartNew(Task parent, Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860ED8C Offset: 0x860ED8C VA: 0x860ED8C
	|-Task<bool>.StartNew
	|
	|-RVA: 0x860FB80 Offset: 0x860FB80 VA: 0x860FB80
	|-Task<int>.StartNew
	|
	|-RVA: 0x8610974 Offset: 0x8610974 VA: 0x8610974
	|-Task<Int32Enum>.StartNew
	|
	|-RVA: 0x8611790 Offset: 0x8611790 VA: 0x8611790
	|-Task<object>.StartNew
	|
	|-RVA: 0x861258C Offset: 0x861258C VA: 0x861258C
	|-Task<VoidTaskResult>.StartNew
	|
	|-RVA: 0x861353C Offset: 0x861353C VA: 0x861353C
	|-Task<__Il2CppFullySharedGenericType>.StartNew
	*/

	// RVA: -1 Offset: -1
	internal bool TrySetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860EF98 Offset: 0x860EF98 VA: 0x860EF98
	|-Task<bool>.TrySetResult
	|
	|-RVA: 0x860FD8C Offset: 0x860FD8C VA: 0x860FD8C
	|-Task<int>.TrySetResult
	|
	|-RVA: 0x8610B80 Offset: 0x8610B80 VA: 0x8610B80
	|-Task<Int32Enum>.TrySetResult
	|
	|-RVA: 0x861199C Offset: 0x861199C VA: 0x861199C
	|-Task<object>.TrySetResult
	|
	|-RVA: 0x8612798 Offset: 0x8612798 VA: 0x8612798
	|-Task<VoidTaskResult>.TrySetResult
	|
	|-RVA: 0x8613734 Offset: 0x8613734 VA: 0x8613734
	|-Task<__Il2CppFullySharedGenericType>.TrySetResult
	*/

	// RVA: -1 Offset: -1
	internal void DangerousSetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F04C Offset: 0x860F04C VA: 0x860F04C
	|-Task<bool>.DangerousSetResult
	|
	|-RVA: 0x860FE40 Offset: 0x860FE40 VA: 0x860FE40
	|-Task<int>.DangerousSetResult
	|
	|-RVA: 0x8610C34 Offset: 0x8610C34 VA: 0x8610C34
	|-Task<Int32Enum>.DangerousSetResult
	|
	|-RVA: 0x8611A5C Offset: 0x8611A5C VA: 0x8611A5C
	|-Task<object>.DangerousSetResult
	|
	|-RVA: 0x861284C Offset: 0x861284C VA: 0x861284C
	|-Task<VoidTaskResult>.DangerousSetResult
	|
	|-RVA: 0x86138C8 Offset: 0x86138C8 VA: 0x86138C8
	|-Task<__Il2CppFullySharedGenericType>.DangerousSetResult
	*/

	// RVA: -1 Offset: -1
	public TResult get_Result() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F0C0 Offset: 0x860F0C0 VA: 0x860F0C0
	|-Task<bool>.get_Result
	|
	|-RVA: 0x860FEB4 Offset: 0x860FEB4 VA: 0x860FEB4
	|-Task<int>.get_Result
	|
	|-RVA: 0x8610CA8 Offset: 0x8610CA8 VA: 0x8610CA8
	|-Task<Int32Enum>.get_Result
	|
	|-RVA: 0x8611AD4 Offset: 0x8611AD4 VA: 0x8611AD4
	|-Task<object>.get_Result
	|
	|-RVA: 0x86128C4 Offset: 0x86128C4 VA: 0x86128C4
	|-Task<VoidTaskResult>.get_Result
	|
	|-RVA: 0x8613AD4 Offset: 0x8613AD4 VA: 0x8613AD4
	|-Task<__Il2CppFullySharedGenericType>.get_Result
	*/

	// RVA: -1 Offset: -1
	internal TResult get_ResultOnSuccess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F178 Offset: 0x860F178 VA: 0x860F178
	|-Task<bool>.get_ResultOnSuccess
	|
	|-RVA: 0x860FF6C Offset: 0x860FF6C VA: 0x860FF6C
	|-Task<int>.get_ResultOnSuccess
	|
	|-RVA: 0x8610D60 Offset: 0x8610D60 VA: 0x8610D60
	|-Task<Int32Enum>.get_ResultOnSuccess
	|
	|-RVA: 0x8611B8C Offset: 0x8611B8C VA: 0x8611B8C
	|-Task<object>.get_ResultOnSuccess
	|
	|-RVA: 0x861297C Offset: 0x861297C VA: 0x861297C
	|-Task<VoidTaskResult>.get_ResultOnSuccess
	|
	|-RVA: 0x8613C78 Offset: 0x8613C78 VA: 0x8613C78
	|-Task<__Il2CppFullySharedGenericType>.get_ResultOnSuccess
	*/

	// RVA: -1 Offset: -1
	internal TResult GetResultCore(bool waitCompletionNotification) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F180 Offset: 0x860F180 VA: 0x860F180
	|-Task<bool>.GetResultCore
	|
	|-RVA: 0x860FF74 Offset: 0x860FF74 VA: 0x860FF74
	|-Task<int>.GetResultCore
	|
	|-RVA: 0x8610D68 Offset: 0x8610D68 VA: 0x8610D68
	|-Task<Int32Enum>.GetResultCore
	|
	|-RVA: 0x8611B94 Offset: 0x8611B94 VA: 0x8611B94
	|-Task<object>.GetResultCore
	|
	|-RVA: 0x8612984 Offset: 0x8612984 VA: 0x8612984
	|-Task<VoidTaskResult>.GetResultCore
	|
	|-RVA: 0x8613D00 Offset: 0x8613D00 VA: 0x8613D00
	|-Task<__Il2CppFullySharedGenericType>.GetResultCore
	*/

	// RVA: -1 Offset: -1 Slot: 13
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F220 Offset: 0x860F220 VA: 0x860F220
	|-Task<bool>.InnerInvoke
	|
	|-RVA: 0x8610014 Offset: 0x8610014 VA: 0x8610014
	|-Task<int>.InnerInvoke
	|
	|-RVA: 0x8610E08 Offset: 0x8610E08 VA: 0x8610E08
	|-Task<Int32Enum>.InnerInvoke
	|
	|-RVA: 0x8611C34 Offset: 0x8611C34 VA: 0x8611C34
	|-Task<object>.InnerInvoke
	|
	|-RVA: 0x8612A24 Offset: 0x8612A24 VA: 0x8612A24
	|-Task<VoidTaskResult>.InnerInvoke
	|
	|-RVA: 0x8613E18 Offset: 0x8613E18 VA: 0x8613E18
	|-Task<__Il2CppFullySharedGenericType>.InnerInvoke
	*/

	// RVA: -1 Offset: -1
	public TaskAwaiter<TResult> GetAwaiter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F3A8 Offset: 0x860F3A8 VA: 0x860F3A8
	|-Task<bool>.GetAwaiter
	|
	|-RVA: 0x861019C Offset: 0x861019C VA: 0x861019C
	|-Task<int>.GetAwaiter
	|
	|-RVA: 0x8610F90 Offset: 0x8610F90 VA: 0x8610F90
	|-Task<Int32Enum>.GetAwaiter
	|
	|-RVA: 0x8611DB4 Offset: 0x8611DB4 VA: 0x8611DB4
	|-Task<object>.GetAwaiter
	|
	|-RVA: 0x8612BAC Offset: 0x8612BAC VA: 0x8612BAC
	|-Task<VoidTaskResult>.GetAwaiter
	|
	|-RVA: 0x8614074 Offset: 0x8614074 VA: 0x8614074
	|-Task<__Il2CppFullySharedGenericType>.GetAwaiter
	*/

	// RVA: -1 Offset: -1
	public ConfiguredTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F3F8 Offset: 0x860F3F8 VA: 0x860F3F8
	|-Task<bool>.ConfigureAwait
	|
	|-RVA: 0x86101EC Offset: 0x86101EC VA: 0x86101EC
	|-Task<int>.ConfigureAwait
	|
	|-RVA: 0x8610FE0 Offset: 0x8610FE0 VA: 0x8610FE0
	|-Task<Int32Enum>.ConfigureAwait
	|
	|-RVA: 0x8611E04 Offset: 0x8611E04 VA: 0x8611E04
	|-Task<object>.ConfigureAwait
	|
	|-RVA: 0x8612BFC Offset: 0x8612BFC VA: 0x8612BFC
	|-Task<VoidTaskResult>.ConfigureAwait
	|
	|-RVA: 0x86140C4 Offset: 0x86140C4 VA: 0x86140C4
	|-Task<__Il2CppFullySharedGenericType>.ConfigureAwait
	*/

	// RVA: -1 Offset: -1
	public Task ContinueWith(Action<Task<TResult>> continuationAction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F454 Offset: 0x860F454 VA: 0x860F454
	|-Task<bool>.ContinueWith
	|
	|-RVA: 0x8610248 Offset: 0x8610248 VA: 0x8610248
	|-Task<int>.ContinueWith
	|
	|-RVA: 0x861103C Offset: 0x861103C VA: 0x861103C
	|-Task<Int32Enum>.ContinueWith
	|
	|-RVA: 0x8611E60 Offset: 0x8611E60 VA: 0x8611E60
	|-Task<object>.ContinueWith
	|
	|-RVA: 0x8612C58 Offset: 0x8612C58 VA: 0x8612C58
	|-Task<VoidTaskResult>.ContinueWith
	|
	|-RVA: 0x8614120 Offset: 0x8614120 VA: 0x8614120
	|-Task<__Il2CppFullySharedGenericType>.ContinueWith
	*/

	// RVA: -1 Offset: -1
	internal Task ContinueWith(Action<Task<TResult>> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860F4FC Offset: 0x860F4FC VA: 0x860F4FC
	|-Task<bool>.ContinueWith
	|
	|-RVA: 0x86102F0 Offset: 0x86102F0 VA: 0x86102F0
	|-Task<int>.ContinueWith
	|
	|-RVA: 0x86110E4 Offset: 0x86110E4 VA: 0x86110E4
	|-Task<Int32Enum>.ContinueWith
	|
	|-RVA: 0x8611F08 Offset: 0x8611F08 VA: 0x8611F08
	|-Task<object>.ContinueWith
	|
	|-RVA: 0x8612D00 Offset: 0x8612D00 VA: 0x8612D00
	|-Task<VoidTaskResult>.ContinueWith
	|
	|-RVA: 0x8614204 Offset: 0x8614204 VA: 0x8614204
	|-Task<__Il2CppFullySharedGenericType>.ContinueWith
	*/

	// RVA: -1 Offset: -1
	public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784D49C Offset: 0x784D49C VA: 0x784D49C
	|-Task<Int32Enum>.ContinueWith<object>
	|
	|-RVA: 0x784D734 Offset: 0x784D734 VA: 0x784D734
	|-Task<__Il2CppFullySharedGenericType>.ContinueWith<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	internal Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784D56C Offset: 0x784D56C VA: 0x784D56C
	|-Task<Int32Enum>.ContinueWith<object>
	|
	|-RVA: 0x784D838 Offset: 0x784D838 VA: 0x784D838
	|-Task<__Il2CppFullySharedGenericType>.ContinueWith<__Il2CppFullySharedGenericType>
	*/
}
