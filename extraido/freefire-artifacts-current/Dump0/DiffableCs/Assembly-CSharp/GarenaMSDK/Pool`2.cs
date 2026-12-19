// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class Pool<K, V> // TypeDefIndex: 39577
{

	// Fields
	protected K _Key; // 0x0
	protected Dictionary<K, V> _Pool; // 0x0
	protected Func<Dictionary<K, V>, K, V, K> _KeyGen; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Func<Dictionary<K, V>, K, V, K> keyGen) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B5EF0 Offset: 0x84B5EF0 VA: 0x84B5EF0
	|-Pool<long, object>..ctor
	|
	|-RVA: 0x84B67E8 Offset: 0x84B67E8 VA: 0x84B67E8
	|-Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public K Save(V value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B5FC8 Offset: 0x84B5FC8 VA: 0x84B5FC8
	|-Pool<long, object>.Save
	|
	|-RVA: 0x84B6970 Offset: 0x84B6970 VA: 0x84B6970
	|-Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Save
	*/

	// RVA: -1 Offset: -1
	public bool Has(K id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B6144 Offset: 0x84B6144 VA: 0x84B6144
	|-Pool<long, object>.Has
	|
	|-RVA: 0x84B6F0C Offset: 0x84B6F0C VA: 0x84B6F0C
	|-Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Has
	*/

	// RVA: -1 Offset: -1
	public V Get(K id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B626C Offset: 0x84B626C VA: 0x84B626C
	|-Pool<long, object>.Get
	|
	|-RVA: 0x84B71D4 Offset: 0x84B71D4 VA: 0x84B71D4
	|-Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Get
	*/

	// RVA: -1 Offset: -1
	public bool TryGet(K id, out V result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B639C Offset: 0x84B639C VA: 0x84B639C
	|-Pool<long, object>.TryGet
	|
	|-RVA: 0x84B7560 Offset: 0x84B7560 VA: 0x84B7560
	|-Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGet
	*/

	// RVA: -1 Offset: -1
	public V Take(K id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B64CC Offset: 0x84B64CC VA: 0x84B64CC
	|-Pool<long, object>.Take
	|
	|-RVA: 0x84B7838 Offset: 0x84B7838 VA: 0x84B7838
	|-Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Take
	*/

	// RVA: -1 Offset: -1
	public bool TryTake(K id, out V result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B6654 Offset: 0x84B6654 VA: 0x84B6654
	|-Pool<long, object>.TryTake
	|
	|-RVA: 0x84B7D0C Offset: 0x84B7D0C VA: 0x84B7D0C
	|-Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryTake
	*/
}
