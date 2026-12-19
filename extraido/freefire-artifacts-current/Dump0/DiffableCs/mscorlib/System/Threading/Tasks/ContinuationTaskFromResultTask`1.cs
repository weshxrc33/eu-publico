// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class ContinuationTaskFromResultTask<TAntecedentResult> : Task // TypeDefIndex: 40371
{

	// Fields
	private Task<TAntecedentResult> m_antecedent; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task<TAntecedentResult> antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8736B28 Offset: 0x8736B28 VA: 0x8736B28
	|-ContinuationTaskFromResultTask<bool>..ctor
	|
	|-RVA: 0x8736DA4 Offset: 0x8736DA4 VA: 0x8736DA4
	|-ContinuationTaskFromResultTask<int>..ctor
	|
	|-RVA: 0x8737020 Offset: 0x8737020 VA: 0x8737020
	|-ContinuationTaskFromResultTask<Int32Enum>..ctor
	|
	|-RVA: 0x873729C Offset: 0x873729C VA: 0x873729C
	|-ContinuationTaskFromResultTask<object>..ctor
	|
	|-RVA: 0x8737518 Offset: 0x8737518 VA: 0x8737518
	|-ContinuationTaskFromResultTask<VoidTaskResult>..ctor
	|
	|-RVA: 0x8737794 Offset: 0x8737794 VA: 0x8737794
	|-ContinuationTaskFromResultTask<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8736BF0 Offset: 0x8736BF0 VA: 0x8736BF0
	|-ContinuationTaskFromResultTask<bool>.InnerInvoke
	|
	|-RVA: 0x8736E6C Offset: 0x8736E6C VA: 0x8736E6C
	|-ContinuationTaskFromResultTask<int>.InnerInvoke
	|
	|-RVA: 0x87370E8 Offset: 0x87370E8 VA: 0x87370E8
	|-ContinuationTaskFromResultTask<Int32Enum>.InnerInvoke
	|
	|-RVA: 0x8737364 Offset: 0x8737364 VA: 0x8737364
	|-ContinuationTaskFromResultTask<object>.InnerInvoke
	|
	|-RVA: 0x87375E0 Offset: 0x87375E0 VA: 0x87375E0
	|-ContinuationTaskFromResultTask<VoidTaskResult>.InnerInvoke
	|
	|-RVA: 0x873785C Offset: 0x873785C VA: 0x873785C
	|-ContinuationTaskFromResultTask<__Il2CppFullySharedGenericType>.InnerInvoke
	*/
}
