// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class ContinuationResultTaskFromTask<TResult> : Task<TResult> // TypeDefIndex: 40370
{

	// Fields
	private Task m_antecedent; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8736424 Offset: 0x8736424 VA: 0x8736424
	|-ContinuationResultTaskFromTask<object>..ctor
	|
	|-RVA: 0x87366D0 Offset: 0x87366D0 VA: 0x87366D0
	|-ContinuationResultTaskFromTask<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8736518 Offset: 0x8736518 VA: 0x8736518
	|-ContinuationResultTaskFromTask<object>.InnerInvoke
	|
	|-RVA: 0x8736834 Offset: 0x8736834 VA: 0x8736834
	|-ContinuationResultTaskFromTask<__Il2CppFullySharedGenericType>.InnerInvoke
	*/
}
