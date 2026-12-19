// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DefaultMember("Item")]
public interface ICSVDataMap<TKey, TVal> : ICSVDataMap // TypeDefIndex: 38997
{

	// Properties
	public abstract TVal Item { get; set; }

	// Methods

	//  Slot: 0
	public abstract TVal get_Item(TKey key);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICSVDataMap<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	//  Slot: 1
	public abstract void set_Item(TKey key, TVal value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICSVDataMap<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	//  Slot: 2
	public abstract bool Add(TKey value, TVal val);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICSVDataMap<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	//  Slot: 3
	public abstract bool TryGetValue(TKey value, out TVal val);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICSVDataMap<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	//  Slot: 4
	public abstract IEnumerator<KeyValuePair<TKey, TVal>> GetEnumerator();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICSVDataMap<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	//  Slot: 5
	public abstract bool Remove(TKey value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICSVDataMap<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/
}
