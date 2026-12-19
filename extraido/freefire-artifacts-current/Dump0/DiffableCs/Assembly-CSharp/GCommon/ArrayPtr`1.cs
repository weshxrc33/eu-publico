// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DefaultMember("Item")]
public class ArrayPtr<T> : ObjPtrWithLength // TypeDefIndex: 39018
{

	// Fields
	protected static readonly byte OFFSET_SIZE; // 0x0

	// Properties
	public T Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7DFE0 Offset: 0x7B7DFE0 VA: 0x7B7DFE0
	|-ArrayPtr<byte>..ctor
	|
	|-RVA: 0x7B7E594 Offset: 0x7B7E594 VA: 0x7B7E594
	|-ArrayPtr<object>..ctor
	|
	|-RVA: 0x7B7EB4C Offset: 0x7B7EB4C VA: 0x7B7EB4C
	|-ArrayPtr<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int idx) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7E14C Offset: 0x7B7E14C VA: 0x7B7E14C
	|-ArrayPtr<byte>.get_Item
	|
	|-RVA: 0x7B7E700 Offset: 0x7B7E700 VA: 0x7B7E700
	|-ArrayPtr<object>.get_Item
	|
	|-RVA: 0x7B7ECB8 Offset: 0x7B7ECB8 VA: 0x7B7ECB8
	|-ArrayPtr<__Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(int idx, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7E294 Offset: 0x7B7E294 VA: 0x7B7E294
	|-ArrayPtr<byte>.set_Item
	|
	|-RVA: 0x7B7E848 Offset: 0x7B7E848 VA: 0x7B7E848
	|-ArrayPtr<object>.set_Item
	|
	|-RVA: 0x7B7EE50 Offset: 0x7B7EE50 VA: 0x7B7EE50
	|-ArrayPtr<__Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void Set(int idx, void* ptr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7E3E4 Offset: 0x7B7E3E4 VA: 0x7B7E3E4
	|-ArrayPtr<byte>.Set
	|
	|-RVA: 0x7B7E99C Offset: 0x7B7E99C VA: 0x7B7E99C
	|-ArrayPtr<object>.Set
	|
	|-RVA: 0x7B7F150 Offset: 0x7B7F150 VA: 0x7B7F150
	|-ArrayPtr<__Il2CppFullySharedGenericType>.Set
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7E490 Offset: 0x7B7E490 VA: 0x7B7E490
	|-ArrayPtr<byte>..cctor
	|
	|-RVA: 0x7B7EA48 Offset: 0x7B7EA48 VA: 0x7B7EA48
	|-ArrayPtr<object>..cctor
	|
	|-RVA: 0x7B7F1FC Offset: 0x7B7F1FC VA: 0x7B7F1FC
	|-ArrayPtr<__Il2CppFullySharedGenericType>..cctor
	*/
}
