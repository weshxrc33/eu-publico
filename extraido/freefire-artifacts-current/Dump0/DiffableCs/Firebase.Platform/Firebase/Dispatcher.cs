// Dll : Firebase.Platform.dll
// Namespace: Firebase
internal class Dispatcher // TypeDefIndex: 44325
{

	// Fields
	private int ownerThreadId; // 0x10
	private Queue<Action> queue; // 0x18

	// Methods

	// RVA: 0x783F9C4 Offset: 0x783F9C4 VA: 0x783F9C4
	public void .ctor() { }

	// RVA: -1 Offset: -1
	public TResult Run<TResult>(Func<TResult> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FB098 Offset: 0x78FB098 VA: 0x78FB098
	|-Dispatcher.Run<bool>
	|
	|-RVA: 0x78FB478 Offset: 0x78FB478 VA: 0x78FB478
	|-Dispatcher.Run<object>
	|
	|-RVA: 0x78FB858 Offset: 0x78FB858 VA: 0x78FB858
	|-Dispatcher.Run<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> RunAsync<TResult>(Func<TResult> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FBE08 Offset: 0x78FBE08 VA: 0x78FBE08
	|-Dispatcher.RunAsync<bool>
	|
	|-RVA: 0x78FC12C Offset: 0x78FC12C VA: 0x78FC12C
	|-Dispatcher.RunAsync<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> RunAsyncNow<TResult>(Func<TResult> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FC4EC Offset: 0x78FC4EC VA: 0x78FC4EC
	|-Dispatcher.RunAsyncNow<bool>
	|
	|-RVA: 0x78FC6A8 Offset: 0x78FC6A8 VA: 0x78FC6A8
	|-Dispatcher.RunAsyncNow<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x783FA70 Offset: 0x783FA70 VA: 0x783FA70
	internal bool ManagesThisThread() { }

	// RVA: 0x783FAB0 Offset: 0x783FAB0 VA: 0x783FAB0
	public void PollJobs() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
private class CallbackStorage<TResult> // TypeDefIndex: 44322
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private TResult <Result>k__BackingField; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private Exception <Exception>k__BackingField; // 0x0

	// Properties
	public TResult Result { get; set; }
	public Exception Exception { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public TResult get_Result() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368240 Offset: 0x8368240 VA: 0x8368240
	|-Dispatcher.CallbackStorage<bool>.get_Result
	|
	|-RVA: 0x8368268 Offset: 0x8368268 VA: 0x8368268
	|-Dispatcher.CallbackStorage<object>.get_Result
	|
	|-RVA: 0x8368290 Offset: 0x8368290 VA: 0x8368290
	|-Dispatcher.CallbackStorage<__Il2CppFullySharedGenericType>.get_Result
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void set_Result(TResult value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368248 Offset: 0x8368248 VA: 0x8368248
	|-Dispatcher.CallbackStorage<bool>.set_Result
	|
	|-RVA: 0x8368270 Offset: 0x8368270 VA: 0x8368270
	|-Dispatcher.CallbackStorage<object>.set_Result
	|
	|-RVA: 0x8368318 Offset: 0x8368318 VA: 0x8368318
	|-Dispatcher.CallbackStorage<__Il2CppFullySharedGenericType>.set_Result
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public Exception get_Exception() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368250 Offset: 0x8368250 VA: 0x8368250
	|-Dispatcher.CallbackStorage<bool>.get_Exception
	|
	|-RVA: 0x8368278 Offset: 0x8368278 VA: 0x8368278
	|-Dispatcher.CallbackStorage<object>.get_Exception
	|
	|-RVA: 0x8368450 Offset: 0x8368450 VA: 0x8368450
	|-Dispatcher.CallbackStorage<__Il2CppFullySharedGenericType>.get_Exception
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void set_Exception(Exception value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368258 Offset: 0x8368258 VA: 0x8368258
	|-Dispatcher.CallbackStorage<bool>.set_Exception
	|
	|-RVA: 0x8368280 Offset: 0x8368280 VA: 0x8368280
	|-Dispatcher.CallbackStorage<object>.set_Exception
	|
	|-RVA: 0x83684A0 Offset: 0x83684A0 VA: 0x83684A0
	|-Dispatcher.CallbackStorage<__Il2CppFullySharedGenericType>.set_Exception
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368260 Offset: 0x8368260 VA: 0x8368260
	|-Dispatcher.CallbackStorage<bool>..ctor
	|
	|-RVA: 0x8368288 Offset: 0x8368288 VA: 0x8368288
	|-Dispatcher.CallbackStorage<object>..ctor
	|
	|-RVA: 0x8368514 Offset: 0x8368514 VA: 0x8368514
	|-Dispatcher.CallbackStorage<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0<TResult> // TypeDefIndex: 44323
{

	// Fields
	public Dispatcher.CallbackStorage<TResult> result; // 0x0
	public Func<TResult> callback; // 0x0
	public EventWaitHandle waitHandle; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35FA8 Offset: 0x7B35FA8 VA: 0x7B35FA8
	|-Dispatcher.<>c__DisplayClass4_0<bool>..ctor
	|
	|-RVA: 0x7B361D8 Offset: 0x7B361D8 VA: 0x7B361D8
	|-Dispatcher.<>c__DisplayClass4_0<object>..ctor
	|
	|-RVA: 0x7B363CC Offset: 0x7B363CC VA: 0x7B363CC
	|-Dispatcher.<>c__DisplayClass4_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <Run>b__0() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35FB0 Offset: 0x7B35FB0 VA: 0x7B35FB0
	|-Dispatcher.<>c__DisplayClass4_0<bool>.<Run>b__0
	|
	|-RVA: 0x7B361E0 Offset: 0x7B361E0 VA: 0x7B361E0
	|-Dispatcher.<>c__DisplayClass4_0<object>.<Run>b__0
	|
	|-RVA: 0x7B363D4 Offset: 0x7B363D4 VA: 0x7B363D4
	|-Dispatcher.<>c__DisplayClass4_0<__Il2CppFullySharedGenericType>.<Run>b__0
	*/
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0<TResult> // TypeDefIndex: 44324
{

	// Fields
	public TaskCompletionSource<TResult> tcs; // 0x0
	public Func<TResult> callback; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B37B84 Offset: 0x7B37B84 VA: 0x7B37B84
	|-Dispatcher.<>c__DisplayClass5_0<bool>..ctor
	|
	|-RVA: 0x7B37CE0 Offset: 0x7B37CE0 VA: 0x7B37CE0
	|-Dispatcher.<>c__DisplayClass5_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <RunAsync>b__0() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B37B8C Offset: 0x7B37B8C VA: 0x7B37B8C
	|-Dispatcher.<>c__DisplayClass5_0<bool>.<RunAsync>b__0
	|
	|-RVA: 0x7B37CE8 Offset: 0x7B37CE8 VA: 0x7B37CE8
	|-Dispatcher.<>c__DisplayClass5_0<__Il2CppFullySharedGenericType>.<RunAsync>b__0
	*/
}
