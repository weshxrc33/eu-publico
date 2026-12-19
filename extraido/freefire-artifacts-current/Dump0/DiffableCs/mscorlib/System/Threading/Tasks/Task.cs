// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[DebuggerDisplay("Id = {Id}, Status = {Status}, Method = {DebuggerDisplayMethodDescription}")]
[DebuggerTypeProxy]
public class Task : IThreadPoolWorkItem, IAsyncResult, IDisposable // TypeDefIndex: 40358
{

	// Fields
	internal static int s_taskIdCounter; // 0x0
	private int m_taskId; // 0x10
	internal Delegate m_action; // 0x18
	internal object m_stateObject; // 0x20
	internal TaskScheduler m_taskScheduler; // 0x28
	internal readonly Task m_parent; // 0x30
	internal int m_stateFlags; // 0x38
	private const int OptionsMask = 65535;
	internal const int TASK_STATE_STARTED = 65536;
	internal const int TASK_STATE_DELEGATE_INVOKED = 131072;
	internal const int TASK_STATE_DISPOSED = 262144;
	internal const int TASK_STATE_EXCEPTIONOBSERVEDBYPARENT = 524288;
	internal const int TASK_STATE_CANCELLATIONACKNOWLEDGED = 1048576;
	internal const int TASK_STATE_FAULTED = 2097152;
	internal const int TASK_STATE_CANCELED = 4194304;
	internal const int TASK_STATE_WAITING_ON_CHILDREN = 8388608;
	internal const int TASK_STATE_RAN_TO_COMPLETION = 16777216;
	internal const int TASK_STATE_WAITINGFORACTIVATION = 33554432;
	internal const int TASK_STATE_COMPLETION_RESERVED = 67108864;
	internal const int TASK_STATE_THREAD_WAS_ABORTED = 134217728;
	internal const int TASK_STATE_WAIT_COMPLETION_NOTIFICATION = 134217728;
	private const int TASK_STATE_COMPLETED_MASK = 23068672;
	private const int CANCELLATION_REQUESTED = 1;
	private object m_continuationObject; // 0x40
	private static readonly object s_taskCompletionSentinel; // 0x8
	internal static bool s_asyncDebuggingEnabled; // 0x10
	internal Task.ContingentProperties m_contingentProperties; // 0x48
	private static readonly Action<object> s_taskCancelCallback; // 0x18
	[ThreadStatic]
	internal static Task t_currentTask; // 0x0
	[ThreadStatic]
	private static StackGuard t_stackGuard; // 0x8
	private static readonly Func<Task.ContingentProperties> s_createContingentProperties; // 0x20
	[CompilerGenerated]
	private static readonly TaskFactory <Factory>k__BackingField; // 0x28
	[CompilerGenerated]
	private static readonly Task <CompletedTask>k__BackingField; // 0x30
	private static readonly Predicate<Task> s_IsExceptionObservedByParentPredicate; // 0x38
	private static ContextCallback s_ecCallback; // 0x40
	private static readonly Predicate<object> s_IsTaskContinuationNullPredicate; // 0x48
	private static readonly Dictionary<int, Task> s_currentActiveTasks; // 0x50
	private static readonly object s_activeTasksLock; // 0x58

	// Properties
	internal TaskCreationOptions Options { get; }
	internal bool IsWaitNotificationEnabledOrNotRanToCompletion { get; }
	internal virtual bool ShouldNotifyDebuggerOfWaitCompletion { get; }
	internal bool IsWaitNotificationEnabled { get; }
	public int Id { get; }
	internal static Task InternalCurrent { get; }
	internal static StackGuard CurrentStackGuard { get; }
	public AggregateException Exception { get; }
	public TaskStatus Status { get; }
	public bool IsCanceled { get; }
	internal bool IsCancellationRequested { get; }
	internal CancellationToken CancellationToken { get; }
	internal bool IsCancellationAcknowledged { get; }
	public bool IsCompleted { get; }
	public bool IsCompletedSuccessfully { get; }
	public TaskCreationOptions CreationOptions { get; }
	private WaitHandle System.IAsyncResult.AsyncWaitHandle { get; }
	public object AsyncState { get; }
	private bool System.IAsyncResult.CompletedSynchronously { get; }
	internal TaskScheduler ExecutingTaskScheduler { get; }
	public static TaskFactory Factory { get; }
	public static Task CompletedTask { get; }
	internal ManualResetEventSlim CompletedEvent { get; }
	internal bool ExceptionRecorded { get; }
	public bool IsFaulted { get; }
	internal ExecutionContext CapturedContext { get; set; }
	internal bool IsExceptionObservedByParent { get; }
	internal bool IsDelegateInvoked { get; }

	// Methods

	// RVA: 0x8BFE030 Offset: 0x8BFE030 VA: 0x8BFE030
	internal void .ctor(bool canceled, TaskCreationOptions creationOptions, CancellationToken ct) { }

	// RVA: 0x8BFE14C Offset: 0x8BFE14C VA: 0x8BFE14C
	internal void .ctor() { }

	// RVA: 0x8BFE180 Offset: 0x8BFE180 VA: 0x8BFE180
	internal void .ctor(object state, TaskCreationOptions creationOptions, bool promiseStyle) { }

	// RVA: 0x8BFE590 Offset: 0x8BFE590 VA: 0x8BFE590
	internal void .ctor(Delegate action, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	// RVA: 0x8BFE34C Offset: 0x8BFE34C VA: 0x8BFE34C
	internal void TaskConstructorCore(Delegate action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	// RVA: 0x8BFE7E0 Offset: 0x8BFE7E0 VA: 0x8BFE7E0
	private void AssignCancellationToken(CancellationToken cancellationToken, Task antecedent, TaskContinuation continuation) { }

	// RVA: 0x8BFEF40 Offset: 0x8BFEF40 VA: 0x8BFEF40
	private static void TaskCancelCallback(object o) { }

	// RVA: 0x8BFF2C0 Offset: 0x8BFF2C0 VA: 0x8BFF2C0
	internal bool TrySetCanceled(CancellationToken tokenToRecord) { }

	// RVA: 0x8BFF314 Offset: 0x8BFF314 VA: 0x8BFF314
	internal bool TrySetCanceled(CancellationToken tokenToRecord, object cancellationException) { }

	// RVA: 0x8BFF5FC Offset: 0x8BFF5FC VA: 0x8BFF5FC
	internal bool TrySetException(object exceptionObject) { }

	// RVA: 0x8BFEC1C Offset: 0x8BFEC1C VA: 0x8BFEC1C
	internal TaskCreationOptions get_Options() { }

	// RVA: 0x8BFF900 Offset: 0x8BFF900 VA: 0x8BFF900
	internal static TaskCreationOptions OptionsMethod(int flags) { }

	// RVA: 0x8BFF380 Offset: 0x8BFF380 VA: 0x8BFF380
	internal bool AtomicStateUpdate(int newBits, int illegalBits) { }

	// RVA: 0x8BFF908 Offset: 0x8BFF908 VA: 0x8BFF908
	internal bool AtomicStateUpdate(int newBits, int illegalBits, ref int oldFlags) { }

	// RVA: 0x8BFF9E8 Offset: 0x8BFF9E8 VA: 0x8BFF9E8
	internal void SetNotificationForWaitCompletion(bool enabled) { }

	// RVA: 0x8BFFAD4 Offset: 0x8BFFAD4 VA: 0x8BFFAD4
	internal bool NotifyDebuggerOfWaitCompletionIfNecessary() { }

	// RVA: 0x8BFFB88 Offset: 0x8BFFB88 VA: 0x8BFFB88
	internal static bool AnyTaskRequiresNotifyDebuggerOfWaitCompletion(Task[] tasks) { }

	// RVA: 0x8BFFC30 Offset: 0x8BFFC30 VA: 0x8BFFC30
	internal bool get_IsWaitNotificationEnabledOrNotRanToCompletion() { }

	// RVA: 0x8BFFC64 Offset: 0x8BFFC64 VA: 0x8BFFC64 Slot: 10
	internal virtual bool get_ShouldNotifyDebuggerOfWaitCompletion() { }

	// RVA: 0x8BFFB38 Offset: 0x8BFFB38 VA: 0x8BFFB38
	internal bool get_IsWaitNotificationEnabled() { }

	// RVA: 0x8BFFB5C Offset: 0x8BFFB5C VA: 0x8BFFB5C
	private void NotifyDebuggerOfWaitCompletion() { }

	// RVA: 0x8BFFC88 Offset: 0x8BFFC88 VA: 0x8BFFC88
	internal bool MarkStarted() { }

	// RVA: 0x8BFE6F4 Offset: 0x8BFE6F4 VA: 0x8BFE6F4
	internal void AddNewChild() { }

	// RVA: 0x8BFEE88 Offset: 0x8BFEE88 VA: 0x8BFEE88
	internal void DisregardChild() { }

	// RVA: 0x8BFFC94 Offset: 0x8BFFC94 VA: 0x8BFFC94
	internal static Task InternalStartNew(Task creatingTask, Delegate action, object state, CancellationToken cancellationToken, TaskScheduler scheduler, TaskCreationOptions options, InternalTaskOptions internalOptions) { }

	// RVA: 0x8BFDC50 Offset: 0x8BFDC50 VA: 0x8BFDC50
	public int get_Id() { }

	// RVA: 0x8C0002C Offset: 0x8C0002C VA: 0x8C0002C
	internal static Task get_InternalCurrent() { }

	// RVA: 0x8C000A8 Offset: 0x8C000A8 VA: 0x8C000A8
	internal static Task InternalCurrentIfAttached(TaskCreationOptions creationOptions) { }

	// RVA: 0x8C00178 Offset: 0x8C00178 VA: 0x8C00178
	internal static StackGuard get_CurrentStackGuard() { }

	// RVA: 0x8C00264 Offset: 0x8C00264 VA: 0x8C00264
	public AggregateException get_Exception() { }

	// RVA: 0x8C004B4 Offset: 0x8C004B4 VA: 0x8C004B4
	public TaskStatus get_Status() { }

	// RVA: 0x8C00530 Offset: 0x8C00530 VA: 0x8C00530
	public bool get_IsCanceled() { }

	// RVA: 0x8C0055C Offset: 0x8C0055C VA: 0x8C0055C
	internal bool get_IsCancellationRequested() { }

	// RVA: 0x8BFEBCC Offset: 0x8BFEBCC VA: 0x8BFEBCC
	internal Task.ContingentProperties EnsureContingentPropertiesInitialized(bool needsProtection) { }

	// RVA: 0x8C00608 Offset: 0x8C00608 VA: 0x8C00608
	private Task.ContingentProperties EnsureContingentPropertiesInitializedCore(bool needsProtection) { }

	// RVA: 0x8BFC820 Offset: 0x8BFC820 VA: 0x8BFC820
	internal CancellationToken get_CancellationToken() { }

	// RVA: 0x8C006F8 Offset: 0x8C006F8 VA: 0x8C006F8
	internal bool get_IsCancellationAcknowledged() { }

	// RVA: 0x8BFCB88 Offset: 0x8BFCB88 VA: 0x8BFCB88 Slot: 11
	public bool get_IsCompleted() { }

	// RVA: 0x8C0071C Offset: 0x8C0071C VA: 0x8C0071C
	private static bool IsCompletedMethod(int flags) { }

	// RVA: 0x8C0072C Offset: 0x8C0072C VA: 0x8C0072C
	public bool get_IsCompletedSuccessfully() { }

	// RVA: 0x8BFE664 Offset: 0x8BFE664 VA: 0x8BFE664
	public TaskCreationOptions get_CreationOptions() { }

	// RVA: 0x8C00760 Offset: 0x8C00760 VA: 0x8C00760 Slot: 6
	private WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }

	// RVA: 0x8C009F4 Offset: 0x8C009F4 VA: 0x8C009F4 Slot: 7
	public object get_AsyncState() { }

	// RVA: 0x8C009FC Offset: 0x8C009FC VA: 0x8C009FC Slot: 8
	private bool System.IAsyncResult.get_CompletedSynchronously() { }

	// RVA: 0x8C00A04 Offset: 0x8C00A04 VA: 0x8C00A04
	internal TaskScheduler get_ExecutingTaskScheduler() { }

	[CompilerGenerated]
	// RVA: 0x8C00A0C Offset: 0x8C00A0C VA: 0x8C00A0C
	public static TaskFactory get_Factory() { }

	[CompilerGenerated]
	// RVA: 0x8C00A88 Offset: 0x8C00A88 VA: 0x8C00A88
	public static Task get_CompletedTask() { }

	// RVA: 0x8C007E8 Offset: 0x8C007E8 VA: 0x8C007E8
	internal ManualResetEventSlim get_CompletedEvent() { }

	// RVA: 0x8C00B04 Offset: 0x8C00B04 VA: 0x8C00B04
	internal bool get_ExceptionRecorded() { }

	// RVA: 0x8C002A4 Offset: 0x8C002A4 VA: 0x8C002A4
	public bool get_IsFaulted() { }

	// RVA: 0x8C00B8C Offset: 0x8C00B8C VA: 0x8C00B8C
	internal ExecutionContext get_CapturedContext() { }

	// RVA: 0x8BFEB00 Offset: 0x8BFEB00 VA: 0x8BFEB00
	internal void set_CapturedContext(ExecutionContext value) { }

	// RVA: 0x8C00C20 Offset: 0x8C00C20 VA: 0x8C00C20 Slot: 9
	public void Dispose() { }

	// RVA: 0x8C00CB8 Offset: 0x8C00CB8 VA: 0x8C00CB8 Slot: 12
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8BFFDA0 Offset: 0x8BFFDA0 VA: 0x8BFFDA0
	internal void ScheduleAndStart(bool needsProtection) { }

	// RVA: 0x8BFF738 Offset: 0x8BFF738 VA: 0x8BFF738
	internal void AddException(object exceptionObject) { }

	// RVA: 0x8C00F08 Offset: 0x8C00F08 VA: 0x8C00F08
	internal void AddException(object exceptionObject, bool representsCancellation) { }

	// RVA: 0x8C002C8 Offset: 0x8C002C8 VA: 0x8C002C8
	private AggregateException GetExceptions(bool includeTaskCanceledExceptions) { }

	// RVA: 0x8C01428 Offset: 0x8C01428 VA: 0x8C01428
	internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos() { }

	// RVA: 0x8C01618 Offset: 0x8C01618 VA: 0x8C01618
	internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo() { }

	// RVA: 0x8C0165C Offset: 0x8C0165C VA: 0x8C0165C
	internal void ThrowIfExceptional(bool includeTaskCanceledExceptions) { }

	// RVA: 0x8C016A4 Offset: 0x8C016A4 VA: 0x8C016A4
	internal void UpdateExceptionObservedStatus() { }

	// RVA: 0x8C01858 Offset: 0x8C01858 VA: 0x8C01858
	internal bool get_IsExceptionObservedByParent() { }

	// RVA: 0x8C0187C Offset: 0x8C0187C VA: 0x8C0187C
	internal bool get_IsDelegateInvoked() { }

	// RVA: 0x8BFF740 Offset: 0x8BFF740 VA: 0x8BFF740
	internal void Finish(bool bUserDelegateExecuted) { }

	// RVA: 0x8C018A0 Offset: 0x8C018A0 VA: 0x8C018A0
	internal void FinishStageTwo() { }

	// RVA: 0x8C021E8 Offset: 0x8C021E8 VA: 0x8C021E8
	internal void FinishStageThree() { }

	// RVA: 0x8C022BC Offset: 0x8C022BC VA: 0x8C022BC
	internal void ProcessChildCompletion(Task childTask) { }

	// RVA: 0x8C01C20 Offset: 0x8C01C20 VA: 0x8C01C20
	internal void AddExceptionsFromChildren() { }

	// RVA: 0x8C02BD0 Offset: 0x8C02BD0 VA: 0x8C02BD0
	private void Execute() { }

	// RVA: 0x8C02E00 Offset: 0x8C02E00 VA: 0x8C02E00 Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x8C02E08 Offset: 0x8C02E08 VA: 0x8C02E08
	internal bool ExecuteEntry(bool bPreventDoubleExecution) { }

	// RVA: 0x8C0321C Offset: 0x8C0321C VA: 0x8C0321C
	private static void ExecutionContextCallback(object obj) { }

	// RVA: 0x8C0329C Offset: 0x8C0329C VA: 0x8C0329C Slot: 13
	internal virtual void InnerInvoke() { }

	// RVA: 0x8C02C90 Offset: 0x8C02C90 VA: 0x8C02C90
	private void HandleException(Exception unhandledException) { }

	// RVA: 0x8BFCE68 Offset: 0x8BFCE68 VA: 0x8BFCE68
	public TaskAwaiter GetAwaiter() { }

	// RVA: 0x8BFCE9C Offset: 0x8BFCE9C VA: 0x8BFCE9C
	public ConfiguredTaskAwaitable ConfigureAwait(bool continueOnCapturedContext) { }

	// RVA: 0x8C03384 Offset: 0x8C03384 VA: 0x8C03384
	internal void SetContinuationForAwait(Action continuationAction, bool continueOnCapturedContext, bool flowExecutionContext) { }

	// RVA: 0x8C03B40 Offset: 0x8C03B40 VA: 0x8C03B40
	public void Wait() { }

	// RVA: 0x8C03B4C Offset: 0x8C03B4C VA: 0x8C03B4C
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x8C042B8 Offset: 0x8C042B8 VA: 0x8C042B8
	private bool WrappedTryRunInline() { }

	// RVA: 0x8C03D04 Offset: 0x8C03D04 VA: 0x8C03D04
	internal bool InternalWait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x8C04680 Offset: 0x8C04680 VA: 0x8C04680
	private bool SpinThenBlockingWait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x8C04910 Offset: 0x8C04910 VA: 0x8C04910
	private bool SpinWait(int millisecondsTimeout) { }

	// RVA: 0x8BFECAC Offset: 0x8BFECAC VA: 0x8BFECAC
	internal bool InternalCancel(bool bCancelNonExecutingOnly) { }

	// RVA: 0x8C04CE8 Offset: 0x8C04CE8 VA: 0x8C04CE8
	internal void RecordInternalCancellationRequest() { }

	// RVA: 0x8C04DA4 Offset: 0x8C04DA4 VA: 0x8C04DA4
	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord) { }

	// RVA: 0x8BFF450 Offset: 0x8BFF450 VA: 0x8BFF450
	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord, object cancellationException) { }

	// RVA: 0x8BFF490 Offset: 0x8BFF490 VA: 0x8BFF490
	internal void CancellationCleanupLogic() { }

	// RVA: 0x8C03354 Offset: 0x8C03354 VA: 0x8C03354
	private void SetCancellationAcknowledged() { }

	// RVA: 0x8C024B8 Offset: 0x8C024B8 VA: 0x8C024B8
	internal void FinishContinuations() { }

	// RVA: 0x8C050BC Offset: 0x8C050BC VA: 0x8C050BC
	private void LogFinishCompletionNotification() { }

	// RVA: 0x8C05114 Offset: 0x8C05114 VA: 0x8C05114
	public Task ContinueWith(Action<Task> continuationAction) { }

	// RVA: 0x8C0527C Offset: 0x8C0527C VA: 0x8C0527C
	private Task ContinueWith(Action<Task> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	// RVA: 0x8C058BC Offset: 0x8C058BC VA: 0x8C058BC
	public Task ContinueWith(Action<Task, object> continuationAction, object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	// RVA: 0x8C058D0 Offset: 0x8C058D0 VA: 0x8C058D0
	private Task ContinueWith(Action<Task, object> continuationAction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	// RVA: -1 Offset: -1
	public Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B7E24 Offset: 0x79B7E24 VA: 0x79B7E24
	|-Task.ContinueWith<object>
	|
	|-RVA: 0x79B7EF4 Offset: 0x79B7EF4 VA: 0x79B7EF4
	|-Task.ContinueWith<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B7FF8 Offset: 0x79B7FF8 VA: 0x79B7FF8
	|-Task.ContinueWith<object>
	|
	|-RVA: 0x79B81B8 Offset: 0x79B81B8 VA: 0x79B81B8
	|-Task.ContinueWith<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8C053DC Offset: 0x8C053DC VA: 0x8C053DC
	internal static void CreationOptionsFromContinuationOptions(TaskContinuationOptions continuationOptions, out TaskCreationOptions creationOptions, out InternalTaskOptions internalOptions) { }

	// RVA: 0x8C05678 Offset: 0x8C05678 VA: 0x8C05678
	internal void ContinueWithCore(Task continuationTask, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions options) { }

	// RVA: 0x8C05BE4 Offset: 0x8C05BE4 VA: 0x8C05BE4
	internal void AddCompletionAction(ITaskCompletionAction action) { }

	// RVA: 0x8C04B44 Offset: 0x8C04B44 VA: 0x8C04B44
	private void AddCompletionAction(ITaskCompletionAction action, bool addBeforeOthers) { }

	// RVA: 0x8C05BEC Offset: 0x8C05BEC VA: 0x8C05BEC
	private bool AddTaskContinuationComplex(object tc, bool addBeforeOthers) { }

	// RVA: 0x8C03910 Offset: 0x8C03910 VA: 0x8C03910
	private bool AddTaskContinuation(object tc, bool addBeforeOthers) { }

	// RVA: 0x8BFF034 Offset: 0x8BFF034 VA: 0x8BFF034
	internal void RemoveContinuation(object continuationObject) { }

	// RVA: -1 Offset: -1
	public static Task<TResult> FromResult<TResult>(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B9494 Offset: 0x79B9494 VA: 0x79B9494
	|-Task.FromResult<bool>
	|
	|-RVA: 0x79B9554 Offset: 0x79B9554 VA: 0x79B9554
	|-Task.FromResult<int>
	|
	|-RVA: 0x79B9614 Offset: 0x79B9614 VA: 0x79B9614
	|-Task.FromResult<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8C05F48 Offset: 0x8C05F48 VA: 0x8C05F48
	public static Task FromException(Exception exception) { }

	// RVA: -1 Offset: -1
	public static Task<TResult> FromException<TResult>(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B913C Offset: 0x79B913C VA: 0x79B913C
	|-Task.FromException<int>
	|
	|-RVA: 0x79B9250 Offset: 0x79B9250 VA: 0x79B9250
	|-Task.FromException<VoidTaskResult>
	|
	|-RVA: 0x79B9364 Offset: 0x79B9364 VA: 0x79B9364
	|-Task.FromException<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8C05FEC Offset: 0x8C05FEC VA: 0x8C05FEC
	internal static Task FromCancellation(CancellationToken cancellationToken) { }

	// RVA: 0x8BFD790 Offset: 0x8BFD790 VA: 0x8BFD790
	public static Task FromCanceled(CancellationToken cancellationToken) { }

	// RVA: -1 Offset: -1
	internal static Task<TResult> FromCancellation<TResult>(CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B8770 Offset: 0x79B8770 VA: 0x79B8770
	|-Task.FromCancellation<bool>
	|
	|-RVA: 0x79B88D0 Offset: 0x79B88D0 VA: 0x79B88D0
	|-Task.FromCancellation<int>
	|
	|-RVA: 0x79B8B48 Offset: 0x79B8B48 VA: 0x79B8B48
	|-Task.FromCancellation<Int32Enum>
	|
	|-RVA: 0x79B8DC0 Offset: 0x79B8DC0 VA: 0x79B8DC0
	|-Task.FromCancellation<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> FromCanceled<TResult>(CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B8550 Offset: 0x79B8550 VA: 0x79B8550
	|-Task.FromCanceled<int>
	|
	|-RVA: 0x79B85F8 Offset: 0x79B85F8 VA: 0x79B85F8
	|-Task.FromCanceled<Int32Enum>
	|
	|-RVA: 0x79B86A0 Offset: 0x79B86A0 VA: 0x79B86A0
	|-Task.FromCanceled<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> FromCancellation<TResult>(OperationCanceledException exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B8A30 Offset: 0x79B8A30 VA: 0x79B8A30
	|-Task.FromCancellation<int>
	|
	|-RVA: 0x79B8CA8 Offset: 0x79B8CA8 VA: 0x79B8CA8
	|-Task.FromCancellation<VoidTaskResult>
	|
	|-RVA: 0x79B9008 Offset: 0x79B9008 VA: 0x79B9008
	|-Task.FromCancellation<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8C060F4 Offset: 0x8C060F4 VA: 0x8C060F4
	public static Task Run(Action action) { }

	// RVA: -1 Offset: -1
	public static Task<TResult> Run<TResult>(Func<TResult> function) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B980C Offset: 0x79B980C VA: 0x79B980C
	|-Task.Run<int>
	|
	|-RVA: 0x79B99D0 Offset: 0x79B99D0 VA: 0x79B99D0
	|-Task.Run<Int32Enum>
	|
	|-RVA: 0x79B9AE4 Offset: 0x79B9AE4 VA: 0x79B9AE4
	|-Task.Run<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> Run<TResult>(Func<Task<TResult>> function) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B9920 Offset: 0x79B9920 VA: 0x79B9920
	|-Task.Run<int>
	|
	|-RVA: 0x79B9C2C Offset: 0x79B9C2C VA: 0x79B9C2C
	|-Task.Run<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> Run<TResult>(Func<Task<TResult>> function, CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B9D00 Offset: 0x79B9D00 VA: 0x79B9D00
	|-Task.Run<int>
	|
	|-RVA: 0x79B9FF8 Offset: 0x79B9FF8 VA: 0x79B9FF8
	|-Task.Run<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8C06210 Offset: 0x8C06210 VA: 0x8C06210
	public static Task Delay(int millisecondsDelay, CancellationToken cancellationToken) { }

	// RVA: 0x8C067B4 Offset: 0x8C067B4 VA: 0x8C067B4
	public static Task WhenAll(IEnumerable<Task> tasks) { }

	// RVA: 0x8C0706C Offset: 0x8C0706C VA: 0x8C0706C
	public static Task WhenAll(Task[] tasks) { }

	// RVA: 0x8C07264 Offset: 0x8C07264 VA: 0x8C07264
	private static Task InternalWhenAll(Task[] tasks) { }

	// RVA: 0x8C075B0 Offset: 0x8C075B0 VA: 0x8C075B0
	public static Task<Task> WhenAny(Task[] tasks) { }

	// RVA: -1 Offset: -1
	public static Task<TResult> CreateUnwrapPromise<TResult>(Task outerTask, bool lookForOce) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B839C Offset: 0x79B839C VA: 0x79B839C
	|-Task.CreateUnwrapPromise<Int32Enum>
	|
	|-RVA: 0x79B8464 Offset: 0x79B8464 VA: 0x79B8464
	|-Task.CreateUnwrapPromise<__Il2CppFullySharedGenericType>
	*/

	[FriendAccessAllowed]
	// RVA: 0x8C07B84 Offset: 0x8C07B84 VA: 0x8C07B84
	internal static bool AddToActiveTasks(Task task) { }

	[FriendAccessAllowed]
	// RVA: 0x8C07D08 Offset: 0x8C07D08 VA: 0x8C07D08
	internal static void RemoveFromActiveTasks(int taskId) { }

	// RVA: 0x8C07E68 Offset: 0x8C07E68 VA: 0x8C07E68 Slot: 5
	public void MarkAborted(ThreadAbortException e) { }

	// RVA: 0x8C02FBC Offset: 0x8C02FBC VA: 0x8C02FBC
	private void ExecuteWithThreadLocal(ref Task currentTaskSlot) { }

	// RVA: 0x8C07EB8 Offset: 0x8C07EB8 VA: 0x8C07EB8
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class ContingentProperties // TypeDefIndex: 40353
{

	// Fields
	internal ExecutionContext m_capturedContext; // 0x10
	internal ManualResetEventSlim m_completionEvent; // 0x18
	internal TaskExceptionHolder m_exceptionsHolder; // 0x20
	internal CancellationToken m_cancellationToken; // 0x28
	internal object m_cancellationRegistration; // 0x30
	internal int m_internalCancellationRequested; // 0x38
	internal int m_completionCountdown; // 0x3C
	internal LowLevelListWithIList<Task> m_exceptionalChildren; // 0x40

	// Methods

	// RVA: 0x8C02090 Offset: 0x8C02090 VA: 0x8C02090
	internal void SetCompleted() { }

	// RVA: 0x8C020C8 Offset: 0x8C020C8 VA: 0x8C020C8
	internal void UnregisterCancellationCallback() { }

	// RVA: 0x8BFE11C Offset: 0x8BFE11C VA: 0x8BFE11C
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class SetOnInvokeMres : ManualResetEventSlim, ITaskCompletionAction // TypeDefIndex: 40354
{

	// Properties
	public bool InvokeMayRunArbitraryCode { get; }

	// Methods

	// RVA: 0x8C04AD8 Offset: 0x8C04AD8 VA: 0x8C04AD8
	internal void .ctor() { }

	// RVA: 0x8C08274 Offset: 0x8C08274 VA: 0x8C08274 Slot: 6
	public void Invoke(Task completingTask) { }

	// RVA: 0x8C0827C Offset: 0x8C0827C VA: 0x8C0827C Slot: 7
	public bool get_InvokeMayRunArbitraryCode() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class DelayPromise : Task<VoidTaskResult> // TypeDefIndex: 40355
{

	// Fields
	internal readonly CancellationToken Token; // 0x58
	internal CancellationTokenRegistration Registration; // 0x60
	internal Timer Timer; // 0x78

	// Methods

	// RVA: 0x8C06638 Offset: 0x8C06638 VA: 0x8C06638
	internal void .ctor(CancellationToken token) { }

	// RVA: 0x8C08284 Offset: 0x8C08284 VA: 0x8C08284
	internal void Complete() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class WhenAllPromise : Task<VoidTaskResult>, ITaskCompletionAction // TypeDefIndex: 40356
{

	// Fields
	private readonly Task[] m_tasks; // 0x58
	private int m_count; // 0x60

	// Properties
	internal override bool ShouldNotifyDebuggerOfWaitCompletion { get; }
	public bool InvokeMayRunArbitraryCode { get; }

	// Methods

	// RVA: 0x8C07370 Offset: 0x8C07370 VA: 0x8C07370
	internal void .ctor(Task[] tasks) { }

	// RVA: 0x8C08464 Offset: 0x8C08464 VA: 0x8C08464 Slot: 14
	public void Invoke(Task ignored) { }

	// RVA: 0x8C08810 Offset: 0x8C08810 VA: 0x8C08810 Slot: 10
	internal override bool get_ShouldNotifyDebuggerOfWaitCompletion() { }

	// RVA: 0x8C08900 Offset: 0x8C08900 VA: 0x8C08900 Slot: 15
	public bool get_InvokeMayRunArbitraryCode() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40357
{

	// Fields
	public static readonly Task.<>c <>9; // 0x0
	public static Action<object> <>9__247_0; // 0x8
	public static TimerCallback <>9__247_1; // 0x10

	// Methods

	// RVA: 0x8C08908 Offset: 0x8C08908 VA: 0x8C08908
	private static void .cctor() { }

	// RVA: 0x8C0896C Offset: 0x8C0896C VA: 0x8C0896C
	public void .ctor() { }

	// RVA: 0x8C08974 Offset: 0x8C08974 VA: 0x8C08974
	internal void <Delay>b__247_0(object state) { }

	// RVA: 0x8C089D8 Offset: 0x8C089D8 VA: 0x8C089D8
	internal void <Delay>b__247_1(object state) { }

	// RVA: 0x8C08A3C Offset: 0x8C08A3C VA: 0x8C08A3C
	internal Task.ContingentProperties <.cctor>b__271_0() { }

	// RVA: 0x8C08AA4 Offset: 0x8C08AA4 VA: 0x8C08AA4
	internal bool <.cctor>b__271_1(Task t) { }

	// RVA: 0x8C08AD0 Offset: 0x8C08AD0 VA: 0x8C08AD0
	internal bool <.cctor>b__271_2(object tc) { }
}
