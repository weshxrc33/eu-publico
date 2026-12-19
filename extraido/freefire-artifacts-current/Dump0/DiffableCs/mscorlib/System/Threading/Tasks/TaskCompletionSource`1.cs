// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
public class TaskCompletionSource<TResult> // TypeDefIndex: 40338
{

	// Fields
	private readonly Task<TResult> _task; // 0x0

	// Properties
	public Task<TResult> Task { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860C770 Offset: 0x860C770 VA: 0x860C770
	|-TaskCompletionSource<bool>..ctor
	|
	|-RVA: 0x860CE3C Offset: 0x860CE3C VA: 0x860CE3C
	|-TaskCompletionSource<int>..ctor
	|
	|-RVA: 0x860D508 Offset: 0x860D508 VA: 0x860D508
	|-TaskCompletionSource<object>..ctor
	|
	|-RVA: 0x860DBD4 Offset: 0x860DBD4 VA: 0x860DBD4
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> get_Task() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860C888 Offset: 0x860C888 VA: 0x860C888
	|-TaskCompletionSource<bool>.get_Task
	|
	|-RVA: 0x860CF54 Offset: 0x860CF54 VA: 0x860CF54
	|-TaskCompletionSource<int>.get_Task
	|
	|-RVA: 0x860D620 Offset: 0x860D620 VA: 0x860D620
	|-TaskCompletionSource<object>.get_Task
	|
	|-RVA: 0x860DCBC Offset: 0x860DCBC VA: 0x860DCBC
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task
	*/

	// RVA: -1 Offset: -1
	private void SpinUntilCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860C890 Offset: 0x860C890 VA: 0x860C890
	|-TaskCompletionSource<bool>.SpinUntilCompleted
	|
	|-RVA: 0x860CF5C Offset: 0x860CF5C VA: 0x860CF5C
	|-TaskCompletionSource<int>.SpinUntilCompleted
	|
	|-RVA: 0x860D628 Offset: 0x860D628 VA: 0x860D628
	|-TaskCompletionSource<object>.SpinUntilCompleted
	|
	|-RVA: 0x860DCC4 Offset: 0x860DCC4 VA: 0x860DCC4
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.SpinUntilCompleted
	*/

	// RVA: -1 Offset: -1
	public bool TrySetException(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860C924 Offset: 0x860C924 VA: 0x860C924
	|-TaskCompletionSource<bool>.TrySetException
	|
	|-RVA: 0x860CFF0 Offset: 0x860CFF0 VA: 0x860CFF0
	|-TaskCompletionSource<int>.TrySetException
	|
	|-RVA: 0x860D6BC Offset: 0x860D6BC VA: 0x860D6BC
	|-TaskCompletionSource<object>.TrySetException
	|
	|-RVA: 0x860DD58 Offset: 0x860DD58 VA: 0x860DD58
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.TrySetException
	*/

	// RVA: -1 Offset: -1
	public void SetException(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860CA44 Offset: 0x860CA44 VA: 0x860CA44
	|-TaskCompletionSource<bool>.SetException
	|
	|-RVA: 0x860D110 Offset: 0x860D110 VA: 0x860D110
	|-TaskCompletionSource<int>.SetException
	|
	|-RVA: 0x860D7DC Offset: 0x860D7DC VA: 0x860D7DC
	|-TaskCompletionSource<object>.SetException
	|
	|-RVA: 0x860DE20 Offset: 0x860DE20 VA: 0x860DE20
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.SetException
	*/

	// RVA: -1 Offset: -1
	public bool TrySetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860CAE0 Offset: 0x860CAE0 VA: 0x860CAE0
	|-TaskCompletionSource<bool>.TrySetResult
	|
	|-RVA: 0x860D1AC Offset: 0x860D1AC VA: 0x860D1AC
	|-TaskCompletionSource<int>.TrySetResult
	|
	|-RVA: 0x860D878 Offset: 0x860D878 VA: 0x860D878
	|-TaskCompletionSource<object>.TrySetResult
	|
	|-RVA: 0x860DED8 Offset: 0x860DED8 VA: 0x860DED8
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.TrySetResult
	*/

	// RVA: -1 Offset: -1
	public void SetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860CBF0 Offset: 0x860CBF0 VA: 0x860CBF0
	|-TaskCompletionSource<bool>.SetResult
	|
	|-RVA: 0x860D2BC Offset: 0x860D2BC VA: 0x860D2BC
	|-TaskCompletionSource<int>.SetResult
	|
	|-RVA: 0x860D988 Offset: 0x860D988 VA: 0x860D988
	|-TaskCompletionSource<object>.SetResult
	|
	|-RVA: 0x860E0EC Offset: 0x860E0EC VA: 0x860E0EC
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.SetResult
	*/

	// RVA: -1 Offset: -1
	public bool TrySetCanceled() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860CC54 Offset: 0x860CC54 VA: 0x860CC54
	|-TaskCompletionSource<bool>.TrySetCanceled
	|
	|-RVA: 0x860D320 Offset: 0x860D320 VA: 0x860D320
	|-TaskCompletionSource<int>.TrySetCanceled
	|
	|-RVA: 0x860D9EC Offset: 0x860D9EC VA: 0x860D9EC
	|-TaskCompletionSource<object>.TrySetCanceled
	|
	|-RVA: 0x860E2A0 Offset: 0x860E2A0 VA: 0x860E2A0
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.TrySetCanceled
	*/

	// RVA: -1 Offset: -1
	public bool TrySetCanceled(CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860CC98 Offset: 0x860CC98 VA: 0x860CC98
	|-TaskCompletionSource<bool>.TrySetCanceled
	|
	|-RVA: 0x860D364 Offset: 0x860D364 VA: 0x860D364
	|-TaskCompletionSource<int>.TrySetCanceled
	|
	|-RVA: 0x860DA30 Offset: 0x860DA30 VA: 0x860DA30
	|-TaskCompletionSource<object>.TrySetCanceled
	|
	|-RVA: 0x860E320 Offset: 0x860E320 VA: 0x860E320
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.TrySetCanceled
	*/

	// RVA: -1 Offset: -1
	public void SetCanceled() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860CDA4 Offset: 0x860CDA4 VA: 0x860CDA4
	|-TaskCompletionSource<bool>.SetCanceled
	|
	|-RVA: 0x860D470 Offset: 0x860D470 VA: 0x860D470
	|-TaskCompletionSource<int>.SetCanceled
	|
	|-RVA: 0x860DB3C Offset: 0x860DB3C VA: 0x860DB3C
	|-TaskCompletionSource<object>.SetCanceled
	|
	|-RVA: 0x860E3D4 Offset: 0x860E3D4 VA: 0x860E3D4
	|-TaskCompletionSource<__Il2CppFullySharedGenericType>.SetCanceled
	*/
}
