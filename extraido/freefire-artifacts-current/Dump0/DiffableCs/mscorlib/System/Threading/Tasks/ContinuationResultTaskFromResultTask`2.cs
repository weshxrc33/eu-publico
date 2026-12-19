// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class ContinuationResultTaskFromResultTask<TAntecedentResult, TResult> : Task<TResult> // TypeDefIndex: 40372
{

	// Fields
	private Task<TAntecedentResult> m_antecedent; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task<TAntecedentResult> antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8735D20 Offset: 0x8735D20 VA: 0x8735D20
	|-ContinuationResultTaskFromResultTask<Int32Enum, object>..ctor
	|
	|-RVA: 0x8735FCC Offset: 0x8735FCC VA: 0x8735FCC
	|-ContinuationResultTaskFromResultTask<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8735E14 Offset: 0x8735E14 VA: 0x8735E14
	|-ContinuationResultTaskFromResultTask<Int32Enum, object>.InnerInvoke
	|
	|-RVA: 0x8736130 Offset: 0x8736130 VA: 0x8736130
	|-ContinuationResultTaskFromResultTask<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.InnerInvoke
	*/
}
