// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class StackDictionary<TKey, TValue> // TypeDefIndex: 38986
{

	// Fields
	private Dictionary<TKey, TValue> m_Dictionary; // 0x0
	private List<TKey> m_KeyStack; // 0x0

	// Properties
	public int Count { get; }
	public bool IsEmpty { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void Push(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8604C5C Offset: 0x8604C5C VA: 0x8604C5C
	|-StackDictionary<int, int>.Push
	|
	|-RVA: 0x86053F8 Offset: 0x86053F8 VA: 0x86053F8
	|-StackDictionary<uint, object>.Push
	|
	|-RVA: 0x8605B94 Offset: 0x8605B94 VA: 0x8605B94
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Push
	*/

	// RVA: -1 Offset: -1
	public TValue Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8604DC0 Offset: 0x8604DC0 VA: 0x8604DC0
	|-StackDictionary<int, int>.Pop
	|
	|-RVA: 0x860555C Offset: 0x860555C VA: 0x860555C
	|-StackDictionary<uint, object>.Pop
	|
	|-RVA: 0x86060C0 Offset: 0x86060C0 VA: 0x86060C0
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Pop
	*/

	// RVA: -1 Offset: -1
	public TValue Peek() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8604F88 Offset: 0x8604F88 VA: 0x8604F88
	|-StackDictionary<int, int>.Peek
	|
	|-RVA: 0x8605724 Offset: 0x8605724 VA: 0x8605724
	|-StackDictionary<uint, object>.Peek
	|
	|-RVA: 0x8606594 Offset: 0x8606594 VA: 0x8606594
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Peek
	*/

	// RVA: -1 Offset: -1
	public void RemoveByKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86050B8 Offset: 0x86050B8 VA: 0x86050B8
	|-StackDictionary<int, int>.RemoveByKey
	|
	|-RVA: 0x8605854 Offset: 0x8605854 VA: 0x8605854
	|-StackDictionary<uint, object>.RemoveByKey
	|
	|-RVA: 0x860689C Offset: 0x860689C VA: 0x860689C
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveByKey
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8605188 Offset: 0x8605188 VA: 0x8605188
	|-StackDictionary<int, int>.Clear
	|
	|-RVA: 0x8605924 Offset: 0x8605924 VA: 0x8605924
	|-StackDictionary<uint, object>.Clear
	|
	|-RVA: 0x8606C9C Offset: 0x8606C9C VA: 0x8606C9C
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860520C Offset: 0x860520C VA: 0x860520C
	|-StackDictionary<int, int>.get_Count
	|
	|-RVA: 0x86059A8 Offset: 0x86059A8 VA: 0x86059A8
	|-StackDictionary<uint, object>.get_Count
	|
	|-RVA: 0x8606D84 Offset: 0x8606D84 VA: 0x8606D84
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public bool get_IsEmpty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8605250 Offset: 0x8605250 VA: 0x8605250
	|-StackDictionary<int, int>.get_IsEmpty
	|
	|-RVA: 0x86059EC Offset: 0x86059EC VA: 0x86059EC
	|-StackDictionary<uint, object>.get_IsEmpty
	|
	|-RVA: 0x8606E08 Offset: 0x8606E08 VA: 0x8606E08
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_IsEmpty
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86052A0 Offset: 0x86052A0 VA: 0x86052A0
	|-StackDictionary<int, int>..ctor
	|
	|-RVA: 0x8605A3C Offset: 0x8605A3C VA: 0x8605A3C
	|-StackDictionary<uint, object>..ctor
	|
	|-RVA: 0x8606E88 Offset: 0x8606E88 VA: 0x8606E88
	|-StackDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/
}
