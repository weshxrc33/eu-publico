// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class ListPoolWithIndexedObjects<T> // TypeDefIndex: 1174
{

	// Fields
	private List<T> m_Pool; // 0x0
	private int m_pFree; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public T Allocate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225D4C Offset: 0x8225D4C VA: 0x8225D4C
	|-ListPoolWithIndexedObjects<object>.Allocate
	|
	|-RVA: 0x82264C0 Offset: 0x82264C0 VA: 0x82264C0
	|-ListPoolWithIndexedObjects<__Il2CppFullySharedGenericType>.Allocate
	*/

	// RVA: -1 Offset: -1 Slot: 4
	protected virtual T Create() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225F58 Offset: 0x8225F58 VA: 0x8225F58
	|-ListPoolWithIndexedObjects<object>.Create
	|
	|-RVA: 0x82268EC Offset: 0x82268EC VA: 0x82268EC
	|-ListPoolWithIndexedObjects<__Il2CppFullySharedGenericType>.Create
	*/

	// RVA: -1 Offset: -1 Slot: 5
	protected virtual void OnAllocate(T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225F84 Offset: 0x8225F84 VA: 0x8225F84
	|-ListPoolWithIndexedObjects<object>.OnAllocate
	|
	|-RVA: 0x82269F4 Offset: 0x82269F4 VA: 0x82269F4
	|-ListPoolWithIndexedObjects<__Il2CppFullySharedGenericType>.OnAllocate
	*/

	// RVA: -1 Offset: -1
	public void Release(T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225F88 Offset: 0x8225F88 VA: 0x8225F88
	|-ListPoolWithIndexedObjects<object>.Release
	|
	|-RVA: 0x82269F8 Offset: 0x82269F8 VA: 0x82269F8
	|-ListPoolWithIndexedObjects<__Il2CppFullySharedGenericType>.Release
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected virtual void OnRelease(T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82263F8 Offset: 0x82263F8 VA: 0x82263F8
	|-ListPoolWithIndexedObjects<object>.OnRelease
	|
	|-RVA: 0x8227364 Offset: 0x8227364 VA: 0x8227364
	|-ListPoolWithIndexedObjects<__Il2CppFullySharedGenericType>.OnRelease
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82263FC Offset: 0x82263FC VA: 0x82263FC
	|-ListPoolWithIndexedObjects<object>..ctor
	|
	|-RVA: 0x8227368 Offset: 0x8227368 VA: 0x8227368
	|-ListPoolWithIndexedObjects<__Il2CppFullySharedGenericType>..ctor
	*/
}
