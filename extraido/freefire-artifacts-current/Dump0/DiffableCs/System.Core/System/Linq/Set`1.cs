// Dll : System.Core.dll
// Namespace: System.Linq
internal class Set<TElement> // TypeDefIndex: 43890
{

	// Fields
	private int[] buckets; // 0x0
	private Set.Slot<TElement>[] slots; // 0x0
	private int count; // 0x0
	private int freeList; // 0x0
	private IEqualityComparer<TElement> comparer; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<TElement> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C4C18 Offset: 0x85C4C18 VA: 0x85C4C18
	|-Set<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x85C55C4 Offset: 0x85C55C4 VA: 0x85C55C4
	|-Set<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x85C5F4C Offset: 0x85C5F4C VA: 0x85C5F4C
	|-Set<long>..ctor
	|
	|-RVA: 0x85C68C0 Offset: 0x85C68C0 VA: 0x85C68C0
	|-Set<object>..ctor
	|
	|-RVA: 0x85C727C Offset: 0x85C727C VA: 0x85C727C
	|-Set<uint>..ctor
	|
	|-RVA: 0x85C7BEC Offset: 0x85C7BEC VA: 0x85C7BEC
	|-Set<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool Add(TElement value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C4D1C Offset: 0x85C4D1C VA: 0x85C4D1C
	|-Set<KeyValuePair<object, bool>>.Add
	|
	|-RVA: 0x85C56C8 Offset: 0x85C56C8 VA: 0x85C56C8
	|-Set<KeyValuePair<object, object>>.Add
	|
	|-RVA: 0x85C6050 Offset: 0x85C6050 VA: 0x85C6050
	|-Set<long>.Add
	|
	|-RVA: 0x85C69C4 Offset: 0x85C69C4 VA: 0x85C69C4
	|-Set<object>.Add
	|
	|-RVA: 0x85C7380 Offset: 0x85C7380 VA: 0x85C7380
	|-Set<uint>.Add
	|
	|-RVA: 0x85C7D20 Offset: 0x85C7D20 VA: 0x85C7D20
	|-Set<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public bool Remove(TElement value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C4D80 Offset: 0x85C4D80 VA: 0x85C4D80
	|-Set<KeyValuePair<object, bool>>.Remove
	|
	|-RVA: 0x85C572C Offset: 0x85C572C VA: 0x85C572C
	|-Set<KeyValuePair<object, object>>.Remove
	|
	|-RVA: 0x85C60A4 Offset: 0x85C60A4 VA: 0x85C60A4
	|-Set<long>.Remove
	|
	|-RVA: 0x85C6A18 Offset: 0x85C6A18 VA: 0x85C6A18
	|-Set<object>.Remove
	|
	|-RVA: 0x85C73D4 Offset: 0x85C73D4 VA: 0x85C73D4
	|-Set<uint>.Remove
	|
	|-RVA: 0x85C7ED4 Offset: 0x85C7ED4 VA: 0x85C7ED4
	|-Set<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1
	private bool Find(TElement value, bool add) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C5050 Offset: 0x85C5050 VA: 0x85C5050
	|-Set<KeyValuePair<object, bool>>.Find
	|
	|-RVA: 0x85C59D8 Offset: 0x85C59D8 VA: 0x85C59D8
	|-Set<KeyValuePair<object, object>>.Find
	|
	|-RVA: 0x85C6370 Offset: 0x85C6370 VA: 0x85C6370
	|-Set<long>.Find
	|
	|-RVA: 0x85C6CE4 Offset: 0x85C6CE4 VA: 0x85C6CE4
	|-Set<object>.Find
	|
	|-RVA: 0x85C76A0 Offset: 0x85C76A0 VA: 0x85C76A0
	|-Set<uint>.Find
	|
	|-RVA: 0x85C866C Offset: 0x85C866C VA: 0x85C866C
	|-Set<__Il2CppFullySharedGenericType>.Find
	*/

	// RVA: -1 Offset: -1
	private void Resize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C5348 Offset: 0x85C5348 VA: 0x85C5348
	|-Set<KeyValuePair<object, bool>>.Resize
	|
	|-RVA: 0x85C5CD0 Offset: 0x85C5CD0 VA: 0x85C5CD0
	|-Set<KeyValuePair<object, object>>.Resize
	|
	|-RVA: 0x85C6654 Offset: 0x85C6654 VA: 0x85C6654
	|-Set<long>.Resize
	|
	|-RVA: 0x85C6FF8 Offset: 0x85C6FF8 VA: 0x85C6FF8
	|-Set<object>.Resize
	|
	|-RVA: 0x85C7980 Offset: 0x85C7980 VA: 0x85C7980
	|-Set<uint>.Resize
	|
	|-RVA: 0x85C8E08 Offset: 0x85C8E08 VA: 0x85C8E08
	|-Set<__Il2CppFullySharedGenericType>.Resize
	*/

	// RVA: -1 Offset: -1
	internal int InternalGetHashCode(TElement value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C54BC Offset: 0x85C54BC VA: 0x85C54BC
	|-Set<KeyValuePair<object, bool>>.InternalGetHashCode
	|
	|-RVA: 0x85C5E44 Offset: 0x85C5E44 VA: 0x85C5E44
	|-Set<KeyValuePair<object, object>>.InternalGetHashCode
	|
	|-RVA: 0x85C67C8 Offset: 0x85C67C8 VA: 0x85C67C8
	|-Set<long>.InternalGetHashCode
	|
	|-RVA: 0x85C716C Offset: 0x85C716C VA: 0x85C716C
	|-Set<object>.InternalGetHashCode
	|
	|-RVA: 0x85C7AF4 Offset: 0x85C7AF4 VA: 0x85C7AF4
	|-Set<uint>.InternalGetHashCode
	|
	|-RVA: 0x85C9084 Offset: 0x85C9084 VA: 0x85C9084
	|-Set<__Il2CppFullySharedGenericType>.InternalGetHashCode
	*/
}

// Dll : System.Core.dll
// Namespace: 
internal struct Slot<TElement> // TypeDefIndex: 43889
{

	// Fields
	internal int hashCode; // 0x0
	internal TElement value; // 0x0
	internal int next; // 0x0
}
