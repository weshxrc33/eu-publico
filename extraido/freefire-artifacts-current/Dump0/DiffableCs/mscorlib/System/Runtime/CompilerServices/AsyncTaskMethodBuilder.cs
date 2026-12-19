// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
public struct AsyncTaskMethodBuilder // TypeDefIndex: 40925
{

	// Fields
	private static readonly Task<VoidTaskResult> s_cachedCompleted; // 0x0
	private AsyncTaskMethodBuilder<VoidTaskResult> m_builder; // 0x0

	// Properties
	public Task Task { get; }

	// Methods

	// RVA: 0x8A5CC28 Offset: 0x8A5CC28 VA: 0x8A5CC28
	public static AsyncTaskMethodBuilder Create() { }

	[DebuggerStepThrough]
	// RVA: -1 Offset: -1
	public void Start<TStateMachine>(ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CFD3C Offset: 0x78CFD3C VA: 0x78CFD3C
	|-AsyncTaskMethodBuilder.Start<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x78CFFE0 Offset: 0x78CFFE0 VA: 0x78CFFE0
	|-AsyncTaskMethodBuilder.Start<CryptoStream.<WriteAsyncCore>d__49>
	|
	|-RVA: 0x78D00EC Offset: 0x78D00EC VA: 0x78D00EC
	|-AsyncTaskMethodBuilder.Start<CryptoStream.<WriteAsyncInternal>d__46>
	|
	|-RVA: 0x78D01F8 Offset: 0x78D01F8 VA: 0x78D01F8
	|-AsyncTaskMethodBuilder.Start<Stream.<FinishWriteAsync>d__57>
	*/

	// RVA: 0x8A5CC34 Offset: 0x8A5CC34 VA: 0x8A5CC34
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	// RVA: -1 Offset: -1
	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CF6AC Offset: 0x78CF6AC VA: 0x78CF6AC
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ForceAsyncAwaiter, CryptoStream.<WriteAsyncInternal>d__46>
	|
	|-RVA: 0x78CF814 Offset: 0x78CF814 VA: 0x78CF814
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, CryptoStream.<WriteAsyncInternal>d__46>
	|
	|-RVA: 0x78CF97C Offset: 0x78CF97C VA: 0x78CF97C
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ValueTaskAwaiter, CryptoStream.<WriteAsyncCore>d__49>
	|
	|-RVA: 0x78CFAE4 Offset: 0x78CFAE4 VA: 0x78CFAE4
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	|
	|-RVA: 0x78CFBD4 Offset: 0x78CFBD4 VA: 0x78CFBD4
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, Stream.<FinishWriteAsync>d__57>
	*/

	// RVA: 0x8A5CD34 Offset: 0x8A5CD34 VA: 0x8A5CD34
	public Task get_Task() { }

	// RVA: 0x8A5CE7C Offset: 0x8A5CE7C VA: 0x8A5CE7C
	public void SetResult() { }

	// RVA: 0x8A5CF30 Offset: 0x8A5CF30 VA: 0x8A5CF30
	public void SetException(Exception exception) { }

	// RVA: 0x8A5D030 Offset: 0x8A5D030 VA: 0x8A5D030
	private static void .cctor() { }
}
