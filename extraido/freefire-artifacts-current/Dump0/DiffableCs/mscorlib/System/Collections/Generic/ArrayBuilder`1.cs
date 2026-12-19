// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
internal struct ArrayBuilder<T> // TypeDefIndex: 41377
{

	// Fields
	private T[] _array; // 0x0
	private int _count; // 0x0

	// Properties
	public int Capacity { get; }
	public int Count { get; }
	public T Item { get; }

	// Methods

	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7AE3C Offset: 0x7B7AE3C VA: 0x7B7AE3C
	|-ArrayBuilder<object>.get_Capacity
	|
	|-RVA: 0x7B7B2B0 Offset: 0x7B7B2B0 VA: 0x7B7B2B0
	|-ArrayBuilder<__Il2CppFullySharedGenericType>.get_Capacity
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7AE6C Offset: 0x7B7AE6C VA: 0x7B7AE6C
	|-ArrayBuilder<object>.get_Count
	|
	|-RVA: 0x7B7B2E0 Offset: 0x7B7B2E0 VA: 0x7B7B2E0
	|-ArrayBuilder<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7AE7C Offset: 0x7B7AE7C VA: 0x7B7AE7C
	|-ArrayBuilder<object>.get_Item
	|
	|-RVA: 0x7B7B2F0 Offset: 0x7B7B2F0 VA: 0x7B7B2F0
	|-ArrayBuilder<__Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7AEE4 Offset: 0x7B7AEE4 VA: 0x7B7AEE4
	|-ArrayBuilder<object>.Add
	|
	|-RVA: 0x7B7B440 Offset: 0x7B7B440 VA: 0x7B7B440
	|-ArrayBuilder<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public void UncheckedAdd(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7B034 Offset: 0x7B7B034 VA: 0x7B7B034
	|-ArrayBuilder<object>.UncheckedAdd
	|
	|-RVA: 0x7B7B7C0 Offset: 0x7B7B7C0 VA: 0x7B7B7C0
	|-ArrayBuilder<__Il2CppFullySharedGenericType>.UncheckedAdd
	*/

	// RVA: -1 Offset: -1
	private void EnsureCapacity(int minimum) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7B0B4 Offset: 0x7B7B0B4 VA: 0x7B7B0B4
	|-ArrayBuilder<object>.EnsureCapacity
	|
	|-RVA: 0x7B7B994 Offset: 0x7B7B994 VA: 0x7B7B994
	|-ArrayBuilder<__Il2CppFullySharedGenericType>.EnsureCapacity
	*/
}
