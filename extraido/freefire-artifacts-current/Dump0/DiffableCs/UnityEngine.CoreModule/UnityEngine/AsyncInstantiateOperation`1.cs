// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[ExcludeFromDocs]
public class AsyncInstantiateOperation<T> : CustomYieldInstruction // TypeDefIndex: 42406
{

	// Fields
	internal AsyncInstantiateOperation m_op; // 0x0

	// Properties
	public override bool keepWaiting { get; }
	public T[] Result { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(AsyncInstantiateOperation op) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A14D0 Offset: 0x81A14D0 VA: 0x81A14D0
	|-AsyncInstantiateOperation<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public override bool get_keepWaiting() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A1504 Offset: 0x81A1504 VA: 0x81A1504
	|-AsyncInstantiateOperation<object>.get_keepWaiting
	*/

	// RVA: -1 Offset: -1
	public void add_completed(Action<AsyncOperation> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A152C Offset: 0x81A152C VA: 0x81A152C
	|-AsyncInstantiateOperation<object>.add_completed
	*/

	// RVA: -1 Offset: -1
	public void remove_completed(Action<AsyncOperation> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A1548 Offset: 0x81A1548 VA: 0x81A1548
	|-AsyncInstantiateOperation<object>.remove_completed
	*/

	// RVA: -1 Offset: -1
	public T[] get_Result() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A1564 Offset: 0x81A1564 VA: 0x81A1564
	|-AsyncInstantiateOperation<object>.get_Result
	*/
}
