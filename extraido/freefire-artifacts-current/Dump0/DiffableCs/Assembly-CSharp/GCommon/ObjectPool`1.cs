// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ObjectPool<T> // TypeDefIndex: 38699
{

	// Fields
	public readonly int InitCapacity; // 0x0
	[CompilerGenerated]
	private int <AllocCount>k__BackingField; // 0x0
	protected List<T> m_FreeObjects; // 0x0

	// Properties
	public int AllocCount { get; set; }
	public int FreeObjectCount { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public int get_AllocCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A01FC Offset: 0x84A01FC VA: 0x84A01FC
	|-ObjectPool<object>.get_AllocCount
	|
	|-RVA: 0x84A0C6C Offset: 0x84A0C6C VA: 0x84A0C6C
	|-ObjectPool<__Il2CppFullySharedGenericType>.get_AllocCount
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_AllocCount(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A0204 Offset: 0x84A0204 VA: 0x84A0204
	|-ObjectPool<object>.set_AllocCount
	|
	|-RVA: 0x84A0C74 Offset: 0x84A0C74 VA: 0x84A0C74
	|-ObjectPool<__Il2CppFullySharedGenericType>.set_AllocCount
	*/

	// RVA: -1 Offset: -1
	public int get_FreeObjectCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A020C Offset: 0x84A020C VA: 0x84A020C
	|-ObjectPool<object>.get_FreeObjectCount
	|
	|-RVA: 0x84A0C7C Offset: 0x84A0C7C VA: 0x84A0C7C
	|-ObjectPool<__Il2CppFullySharedGenericType>.get_FreeObjectCount
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A024C Offset: 0x84A024C VA: 0x84A024C
	|-ObjectPool<object>..ctor
	|
	|-RVA: 0x84A0D00 Offset: 0x84A0D00 VA: 0x84A0D00
	|-ObjectPool<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int cap) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A0314 Offset: 0x84A0314 VA: 0x84A0314
	|-ObjectPool<object>..ctor
	|
	|-RVA: 0x84A0DF0 Offset: 0x84A0DF0 VA: 0x84A0DF0
	|-ObjectPool<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public T AllocObject() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A04FC Offset: 0x84A04FC VA: 0x84A04FC
	|-ObjectPool<object>.AllocObject
	|
	|-RVA: 0x84A11BC Offset: 0x84A11BC VA: 0x84A11BC
	|-ObjectPool<__Il2CppFullySharedGenericType>.AllocObject
	*/

	// RVA: -1 Offset: -1
	public void CollectObject(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A06D8 Offset: 0x84A06D8 VA: 0x84A06D8
	|-ObjectPool<object>.CollectObject
	|
	|-RVA: 0x84A14A4 Offset: 0x84A14A4 VA: 0x84A14A4
	|-ObjectPool<__Il2CppFullySharedGenericType>.CollectObject
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public virtual void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A0968 Offset: 0x84A0968 VA: 0x84A0968
	|-ObjectPool<object>.Clear
	|
	|-RVA: 0x84A19A0 Offset: 0x84A19A0 VA: 0x84A19A0
	|-ObjectPool<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 5
	protected virtual IObjectPoolCallback AllocObjectInternal() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A09D0 Offset: 0x84A09D0 VA: 0x84A09D0
	|-ObjectPool<object>.AllocObjectInternal
	|
	|-RVA: 0x84A1A24 Offset: 0x84A1A24 VA: 0x84A1A24
	|-ObjectPool<__Il2CppFullySharedGenericType>.AllocObjectInternal
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected virtual void CollectObjectInternal(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A0BBC Offset: 0x84A0BBC VA: 0x84A0BBC
	|-ObjectPool<object>.CollectObjectInternal
	|
	|-RVA: 0x84A1E18 Offset: 0x84A1E18 VA: 0x84A1E18
	|-ObjectPool<__Il2CppFullySharedGenericType>.CollectObjectInternal
	*/
}
