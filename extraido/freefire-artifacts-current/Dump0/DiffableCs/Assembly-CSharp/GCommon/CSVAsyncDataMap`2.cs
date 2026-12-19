// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DefaultMember("Item")]
public class CSVAsyncDataMap<TKey, TVal> : ICSVDataMap<TKey, TVal>, ICSVDataMap, IEnumerable // TypeDefIndex: 38990
{

	// Fields
	private object m_lockParse; // 0x0
	private bool m_BytesLoaded; // 0x0
	private bool m_Parsed; // 0x0
	private bool m_AfterParse; // 0x0
	private ResourceID m_ResourceID; // 0x0
	private TextReader m_SyncLoadCsvText; // 0x0
	private TextReader m_AsyncLoadCsvText; // 0x0
	private byte[] m_CSVBytes; // 0x0
	protected Dictionary<TKey, CSVBaseData> m_Map; // 0x0
	public int Capacity; // 0x0
	public Func<TVal, TKey> KeySelector; // 0x0

	// Properties
	public bool BytesLoaded { get; set; }
	protected bool Parsed { get; set; }
	public ResourceID ResourceID { get; set; }
	public int Count { get; }
	public TVal Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public bool get_BytesLoaded() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351A88 Offset: 0x8351A88 VA: 0x8351A88
	|-CSVAsyncDataMap<Pair<uint, object>, object>.get_BytesLoaded
	|
	|-RVA: 0x8354E9C Offset: 0x8354E9C VA: 0x8354E9C
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.get_BytesLoaded
	|
	|-RVA: 0x8358248 Offset: 0x8358248 VA: 0x8358248
	|-CSVAsyncDataMap<int, object>.get_BytesLoaded
	|
	|-RVA: 0x835B5F4 Offset: 0x835B5F4 VA: 0x835B5F4
	|-CSVAsyncDataMap<object, object>.get_BytesLoaded
	|
	|-RVA: 0x835E9A0 Offset: 0x835E9A0 VA: 0x835E9A0
	|-CSVAsyncDataMap<uint, object>.get_BytesLoaded
	|
	|-RVA: 0x8361D4C Offset: 0x8361D4C VA: 0x8361D4C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.get_BytesLoaded
	*/

	// RVA: -1 Offset: -1
	public void set_BytesLoaded(bool value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351A90 Offset: 0x8351A90 VA: 0x8351A90
	|-CSVAsyncDataMap<Pair<uint, object>, object>.set_BytesLoaded
	|
	|-RVA: 0x8354EA4 Offset: 0x8354EA4 VA: 0x8354EA4
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.set_BytesLoaded
	|
	|-RVA: 0x8358250 Offset: 0x8358250 VA: 0x8358250
	|-CSVAsyncDataMap<int, object>.set_BytesLoaded
	|
	|-RVA: 0x835B5FC Offset: 0x835B5FC VA: 0x835B5FC
	|-CSVAsyncDataMap<object, object>.set_BytesLoaded
	|
	|-RVA: 0x835E9A8 Offset: 0x835E9A8 VA: 0x835E9A8
	|-CSVAsyncDataMap<uint, object>.set_BytesLoaded
	|
	|-RVA: 0x8361D54 Offset: 0x8361D54 VA: 0x8361D54
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.set_BytesLoaded
	*/

	// RVA: -1 Offset: -1
	protected bool get_Parsed() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351A98 Offset: 0x8351A98 VA: 0x8351A98
	|-CSVAsyncDataMap<Pair<uint, object>, object>.get_Parsed
	|
	|-RVA: 0x8354EAC Offset: 0x8354EAC VA: 0x8354EAC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.get_Parsed
	|
	|-RVA: 0x8358258 Offset: 0x8358258 VA: 0x8358258
	|-CSVAsyncDataMap<int, object>.get_Parsed
	|
	|-RVA: 0x835B604 Offset: 0x835B604 VA: 0x835B604
	|-CSVAsyncDataMap<object, object>.get_Parsed
	|
	|-RVA: 0x835E9B0 Offset: 0x835E9B0 VA: 0x835E9B0
	|-CSVAsyncDataMap<uint, object>.get_Parsed
	|
	|-RVA: 0x8361D5C Offset: 0x8361D5C VA: 0x8361D5C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.get_Parsed
	*/

	// RVA: -1 Offset: -1
	protected void set_Parsed(bool value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351AA0 Offset: 0x8351AA0 VA: 0x8351AA0
	|-CSVAsyncDataMap<Pair<uint, object>, object>.set_Parsed
	|
	|-RVA: 0x8354EB4 Offset: 0x8354EB4 VA: 0x8354EB4
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.set_Parsed
	|
	|-RVA: 0x8358260 Offset: 0x8358260 VA: 0x8358260
	|-CSVAsyncDataMap<int, object>.set_Parsed
	|
	|-RVA: 0x835B60C Offset: 0x835B60C VA: 0x835B60C
	|-CSVAsyncDataMap<object, object>.set_Parsed
	|
	|-RVA: 0x835E9B8 Offset: 0x835E9B8 VA: 0x835E9B8
	|-CSVAsyncDataMap<uint, object>.set_Parsed
	|
	|-RVA: 0x8361D64 Offset: 0x8361D64 VA: 0x8361D64
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.set_Parsed
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public ResourceID get_ResourceID() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351AA8 Offset: 0x8351AA8 VA: 0x8351AA8
	|-CSVAsyncDataMap<Pair<uint, object>, object>.get_ResourceID
	|
	|-RVA: 0x8354EBC Offset: 0x8354EBC VA: 0x8354EBC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.get_ResourceID
	|
	|-RVA: 0x8358268 Offset: 0x8358268 VA: 0x8358268
	|-CSVAsyncDataMap<int, object>.get_ResourceID
	|
	|-RVA: 0x835B614 Offset: 0x835B614 VA: 0x835B614
	|-CSVAsyncDataMap<object, object>.get_ResourceID
	|
	|-RVA: 0x835E9C0 Offset: 0x835E9C0 VA: 0x835E9C0
	|-CSVAsyncDataMap<uint, object>.get_ResourceID
	|
	|-RVA: 0x8361D6C Offset: 0x8361D6C VA: 0x8361D6C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.get_ResourceID
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void set_ResourceID(ResourceID value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351AB0 Offset: 0x8351AB0 VA: 0x8351AB0
	|-CSVAsyncDataMap<Pair<uint, object>, object>.set_ResourceID
	|
	|-RVA: 0x8354EC4 Offset: 0x8354EC4 VA: 0x8354EC4
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.set_ResourceID
	|
	|-RVA: 0x8358270 Offset: 0x8358270 VA: 0x8358270
	|-CSVAsyncDataMap<int, object>.set_ResourceID
	|
	|-RVA: 0x835B61C Offset: 0x835B61C VA: 0x835B61C
	|-CSVAsyncDataMap<object, object>.set_ResourceID
	|
	|-RVA: 0x835E9C8 Offset: 0x835E9C8 VA: 0x835E9C8
	|-CSVAsyncDataMap<uint, object>.set_ResourceID
	|
	|-RVA: 0x8361D74 Offset: 0x8361D74 VA: 0x8361D74
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.set_ResourceID
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351AB8 Offset: 0x8351AB8 VA: 0x8351AB8
	|-CSVAsyncDataMap<Pair<uint, object>, object>.get_Count
	|
	|-RVA: 0x8354ECC Offset: 0x8354ECC VA: 0x8354ECC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.get_Count
	|
	|-RVA: 0x8358278 Offset: 0x8358278 VA: 0x8358278
	|-CSVAsyncDataMap<int, object>.get_Count
	|
	|-RVA: 0x835B624 Offset: 0x835B624 VA: 0x835B624
	|-CSVAsyncDataMap<object, object>.get_Count
	|
	|-RVA: 0x835E9D0 Offset: 0x835E9D0 VA: 0x835E9D0
	|-CSVAsyncDataMap<uint, object>.get_Count
	|
	|-RVA: 0x8361D7C Offset: 0x8361D7C VA: 0x8361D7C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TVal get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351AFC Offset: 0x8351AFC VA: 0x8351AFC
	|-CSVAsyncDataMap<Pair<uint, object>, object>.get_Item
	|
	|-RVA: 0x8354F10 Offset: 0x8354F10 VA: 0x8354F10
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.get_Item
	|
	|-RVA: 0x83582BC Offset: 0x83582BC VA: 0x83582BC
	|-CSVAsyncDataMap<int, object>.get_Item
	|
	|-RVA: 0x835B668 Offset: 0x835B668 VA: 0x835B668
	|-CSVAsyncDataMap<object, object>.get_Item
	|
	|-RVA: 0x835EA14 Offset: 0x835EA14 VA: 0x835EA14
	|-CSVAsyncDataMap<uint, object>.get_Item
	|
	|-RVA: 0x8361E00 Offset: 0x8361E00 VA: 0x8361E00
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TVal value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351C24 Offset: 0x8351C24 VA: 0x8351C24
	|-CSVAsyncDataMap<Pair<uint, object>, object>.set_Item
	|
	|-RVA: 0x8355030 Offset: 0x8355030 VA: 0x8355030
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.set_Item
	|
	|-RVA: 0x83583DC Offset: 0x83583DC VA: 0x83583DC
	|-CSVAsyncDataMap<int, object>.set_Item
	|
	|-RVA: 0x835B788 Offset: 0x835B788 VA: 0x835B788
	|-CSVAsyncDataMap<object, object>.set_Item
	|
	|-RVA: 0x835EB34 Offset: 0x835EB34 VA: 0x835EB34
	|-CSVAsyncDataMap<uint, object>.set_Item
	|
	|-RVA: 0x836207C Offset: 0x836207C VA: 0x836207C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool Add(TKey key, TVal val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351C88 Offset: 0x8351C88 VA: 0x8351C88
	|-CSVAsyncDataMap<Pair<uint, object>, object>.Add
	|
	|-RVA: 0x835508C Offset: 0x835508C VA: 0x835508C
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.Add
	|
	|-RVA: 0x8358438 Offset: 0x8358438 VA: 0x8358438
	|-CSVAsyncDataMap<int, object>.Add
	|
	|-RVA: 0x835B7E4 Offset: 0x835B7E4 VA: 0x835B7E4
	|-CSVAsyncDataMap<object, object>.Add
	|
	|-RVA: 0x835EB90 Offset: 0x835EB90 VA: 0x835EB90
	|-CSVAsyncDataMap<uint, object>.Add
	|
	|-RVA: 0x8362238 Offset: 0x8362238 VA: 0x8362238
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351DF0 Offset: 0x8351DF0 VA: 0x8351DF0
	|-CSVAsyncDataMap<Pair<uint, object>, object>.Clear
	|
	|-RVA: 0x83551E8 Offset: 0x83551E8 VA: 0x83551E8
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.Clear
	|
	|-RVA: 0x8358594 Offset: 0x8358594 VA: 0x8358594
	|-CSVAsyncDataMap<int, object>.Clear
	|
	|-RVA: 0x835B940 Offset: 0x835B940 VA: 0x835B940
	|-CSVAsyncDataMap<object, object>.Clear
	|
	|-RVA: 0x835ECEC Offset: 0x835ECEC VA: 0x835ECEC
	|-CSVAsyncDataMap<uint, object>.Clear
	|
	|-RVA: 0x83625D0 Offset: 0x83625D0 VA: 0x83625D0
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.Clear
	*/

	// RVA: -1 Offset: -1
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351ED4 Offset: 0x8351ED4 VA: 0x8351ED4
	|-CSVAsyncDataMap<Pair<uint, object>, object>.ContainsKey
	|
	|-RVA: 0x83552CC Offset: 0x83552CC VA: 0x83552CC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.ContainsKey
	|
	|-RVA: 0x8358678 Offset: 0x8358678 VA: 0x8358678
	|-CSVAsyncDataMap<int, object>.ContainsKey
	|
	|-RVA: 0x835BA24 Offset: 0x835BA24 VA: 0x835BA24
	|-CSVAsyncDataMap<object, object>.ContainsKey
	|
	|-RVA: 0x835EDD0 Offset: 0x835EDD0 VA: 0x835EDD0
	|-CSVAsyncDataMap<uint, object>.ContainsKey
	|
	|-RVA: 0x83626B4 Offset: 0x83626B4 VA: 0x83626B4
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.ContainsKey
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public bool TryGetValue(TKey key, out TVal val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8351F30 Offset: 0x8351F30 VA: 0x8351F30
	|-CSVAsyncDataMap<Pair<uint, object>, object>.TryGetValue
	|
	|-RVA: 0x8355318 Offset: 0x8355318 VA: 0x8355318
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.TryGetValue
	|
	|-RVA: 0x83586C4 Offset: 0x83586C4 VA: 0x83586C4
	|-CSVAsyncDataMap<int, object>.TryGetValue
	|
	|-RVA: 0x835BA70 Offset: 0x835BA70 VA: 0x835BA70
	|-CSVAsyncDataMap<object, object>.TryGetValue
	|
	|-RVA: 0x835EE1C Offset: 0x835EE1C VA: 0x835EE1C
	|-CSVAsyncDataMap<uint, object>.TryGetValue
	|
	|-RVA: 0x8362868 Offset: 0x8362868 VA: 0x8362868
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public bool TryGetValue(TKey key, out object val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x835220C Offset: 0x835220C VA: 0x835220C
	|-CSVAsyncDataMap<Pair<uint, object>, object>.TryGetValue
	|
	|-RVA: 0x83555EC Offset: 0x83555EC VA: 0x83555EC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.TryGetValue
	|
	|-RVA: 0x8358998 Offset: 0x8358998 VA: 0x8358998
	|-CSVAsyncDataMap<int, object>.TryGetValue
	|
	|-RVA: 0x835BD44 Offset: 0x835BD44 VA: 0x835BD44
	|-CSVAsyncDataMap<object, object>.TryGetValue
	|
	|-RVA: 0x835F0F0 Offset: 0x835F0F0 VA: 0x835F0F0
	|-CSVAsyncDataMap<uint, object>.TryGetValue
	|
	|-RVA: 0x8362CB4 Offset: 0x8362CB4 VA: 0x8362CB4
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public CSVAsyncDataMap.Enumerator<TKey, TVal> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352360 Offset: 0x8352360 VA: 0x8352360
	|-CSVAsyncDataMap<Pair<uint, object>, object>.GetEnumerator
	|
	|-RVA: 0x8355730 Offset: 0x8355730 VA: 0x8355730
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.GetEnumerator
	|
	|-RVA: 0x8358ADC Offset: 0x8358ADC VA: 0x8358ADC
	|-CSVAsyncDataMap<int, object>.GetEnumerator
	|
	|-RVA: 0x835BE88 Offset: 0x835BE88 VA: 0x835BE88
	|-CSVAsyncDataMap<object, object>.GetEnumerator
	|
	|-RVA: 0x835F234 Offset: 0x835F234 VA: 0x835F234
	|-CSVAsyncDataMap<uint, object>.GetEnumerator
	|
	|-RVA: 0x8362F7C Offset: 0x8362F7C VA: 0x8362F7C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private IEnumerator<KeyValuePair<TKey, TVal>> GCommon.ICSVDataMap<TKey,TVal>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352460 Offset: 0x8352460 VA: 0x8352460
	|-CSVAsyncDataMap<Pair<uint, object>, object>.GCommon.ICSVDataMap<TKey,TVal>.GetEnumerator
	|
	|-RVA: 0x8355830 Offset: 0x8355830 VA: 0x8355830
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.GCommon.ICSVDataMap<TKey,TVal>.GetEnumerator
	|
	|-RVA: 0x8358BDC Offset: 0x8358BDC VA: 0x8358BDC
	|-CSVAsyncDataMap<int, object>.GCommon.ICSVDataMap<TKey,TVal>.GetEnumerator
	|
	|-RVA: 0x835BF88 Offset: 0x835BF88 VA: 0x835BF88
	|-CSVAsyncDataMap<object, object>.GCommon.ICSVDataMap<TKey,TVal>.GetEnumerator
	|
	|-RVA: 0x835F334 Offset: 0x835F334 VA: 0x835F334
	|-CSVAsyncDataMap<uint, object>.GCommon.ICSVDataMap<TKey,TVal>.GetEnumerator
	|
	|-RVA: 0x836316C Offset: 0x836316C VA: 0x836316C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.GCommon.ICSVDataMap<TKey,TVal>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83524EC Offset: 0x83524EC VA: 0x83524EC
	|-CSVAsyncDataMap<Pair<uint, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83558C0 Offset: 0x83558C0 VA: 0x83558C0
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8358C6C Offset: 0x8358C6C VA: 0x8358C6C
	|-CSVAsyncDataMap<int, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x835C018 Offset: 0x835C018 VA: 0x835C018
	|-CSVAsyncDataMap<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x835F3C4 Offset: 0x835F3C4 VA: 0x835F3C4
	|-CSVAsyncDataMap<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x836328C Offset: 0x836328C VA: 0x836328C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352578 Offset: 0x8352578 VA: 0x8352578
	|-CSVAsyncDataMap<Pair<uint, object>, object>.Remove
	|
	|-RVA: 0x8355950 Offset: 0x8355950 VA: 0x8355950
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.Remove
	|
	|-RVA: 0x8358CFC Offset: 0x8358CFC VA: 0x8358CFC
	|-CSVAsyncDataMap<int, object>.Remove
	|
	|-RVA: 0x835C0A8 Offset: 0x835C0A8 VA: 0x835C0A8
	|-CSVAsyncDataMap<object, object>.Remove
	|
	|-RVA: 0x835F454 Offset: 0x835F454 VA: 0x835F454
	|-CSVAsyncDataMap<uint, object>.Remove
	|
	|-RVA: 0x83633AC Offset: 0x83633AC VA: 0x83633AC
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 18
	public virtual TKey Select(TVal record) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83525D4 Offset: 0x83525D4 VA: 0x83525D4
	|-CSVAsyncDataMap<Pair<uint, object>, object>.Select
	|
	|-RVA: 0x835599C Offset: 0x835599C VA: 0x835599C
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.Select
	|
	|-RVA: 0x8358D48 Offset: 0x8358D48 VA: 0x8358D48
	|-CSVAsyncDataMap<int, object>.Select
	|
	|-RVA: 0x835C0F4 Offset: 0x835C0F4 VA: 0x835C0F4
	|-CSVAsyncDataMap<object, object>.Select
	|
	|-RVA: 0x835F4A0 Offset: 0x835F4A0 VA: 0x835F4A0
	|-CSVAsyncDataMap<uint, object>.Select
	|
	|-RVA: 0x8363560 Offset: 0x8363560 VA: 0x8363560
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.Select
	*/

	// RVA: -1 Offset: -1 Slot: 19
	protected virtual TVal GetInstacne() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352624 Offset: 0x8352624 VA: 0x8352624
	|-CSVAsyncDataMap<Pair<uint, object>, object>.GetInstacne
	|
	|-RVA: 0x83559EC Offset: 0x83559EC VA: 0x83559EC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.GetInstacne
	|
	|-RVA: 0x8358D98 Offset: 0x8358D98 VA: 0x8358D98
	|-CSVAsyncDataMap<int, object>.GetInstacne
	|
	|-RVA: 0x835C144 Offset: 0x835C144 VA: 0x835C144
	|-CSVAsyncDataMap<object, object>.GetInstacne
	|
	|-RVA: 0x835F4F0 Offset: 0x835F4F0 VA: 0x835F4F0
	|-CSVAsyncDataMap<uint, object>.GetInstacne
	|
	|-RVA: 0x8363684 Offset: 0x8363684 VA: 0x8363684
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.GetInstacne
	*/

	// RVA: -1 Offset: -1 Slot: 20
	protected virtual Type GetDataType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352760 Offset: 0x8352760 VA: 0x8352760
	|-CSVAsyncDataMap<Pair<uint, object>, object>.GetDataType
	|
	|-RVA: 0x8355B28 Offset: 0x8355B28 VA: 0x8355B28
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.GetDataType
	|
	|-RVA: 0x8358ED4 Offset: 0x8358ED4 VA: 0x8358ED4
	|-CSVAsyncDataMap<int, object>.GetDataType
	|
	|-RVA: 0x835C280 Offset: 0x835C280 VA: 0x835C280
	|-CSVAsyncDataMap<object, object>.GetDataType
	|
	|-RVA: 0x835F62C Offset: 0x835F62C VA: 0x835F62C
	|-CSVAsyncDataMap<uint, object>.GetDataType
	|
	|-RVA: 0x83637C0 Offset: 0x83637C0 VA: 0x83637C0
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.GetDataType
	*/

	// RVA: -1 Offset: -1 Slot: 21
	protected virtual void OnClear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352814 Offset: 0x8352814 VA: 0x8352814
	|-CSVAsyncDataMap<Pair<uint, object>, object>.OnClear
	|
	|-RVA: 0x8355BDC Offset: 0x8355BDC VA: 0x8355BDC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.OnClear
	|
	|-RVA: 0x8358F88 Offset: 0x8358F88 VA: 0x8358F88
	|-CSVAsyncDataMap<int, object>.OnClear
	|
	|-RVA: 0x835C334 Offset: 0x835C334 VA: 0x835C334
	|-CSVAsyncDataMap<object, object>.OnClear
	|
	|-RVA: 0x835F6E0 Offset: 0x835F6E0 VA: 0x835F6E0
	|-CSVAsyncDataMap<uint, object>.OnClear
	|
	|-RVA: 0x8363874 Offset: 0x8363874 VA: 0x8363874
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.OnClear
	*/

	// RVA: -1 Offset: -1
	private void SyncLoadImp() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352928 Offset: 0x8352928 VA: 0x8352928
	|-CSVAsyncDataMap<Pair<uint, object>, object>.SyncLoadImp
	|
	|-RVA: 0x8355CF0 Offset: 0x8355CF0 VA: 0x8355CF0
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.SyncLoadImp
	|
	|-RVA: 0x835909C Offset: 0x835909C VA: 0x835909C
	|-CSVAsyncDataMap<int, object>.SyncLoadImp
	|
	|-RVA: 0x835C448 Offset: 0x835C448 VA: 0x835C448
	|-CSVAsyncDataMap<object, object>.SyncLoadImp
	|
	|-RVA: 0x835F7F4 Offset: 0x835F7F4 VA: 0x835F7F4
	|-CSVAsyncDataMap<uint, object>.SyncLoadImp
	|
	|-RVA: 0x8363A0C Offset: 0x8363A0C VA: 0x8363A0C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.SyncLoadImp
	*/

	// RVA: -1 Offset: -1
	private void AsyncLoadImp() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352B24 Offset: 0x8352B24 VA: 0x8352B24
	|-CSVAsyncDataMap<Pair<uint, object>, object>.AsyncLoadImp
	|
	|-RVA: 0x8355EEC Offset: 0x8355EEC VA: 0x8355EEC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.AsyncLoadImp
	|
	|-RVA: 0x8359298 Offset: 0x8359298 VA: 0x8359298
	|-CSVAsyncDataMap<int, object>.AsyncLoadImp
	|
	|-RVA: 0x835C644 Offset: 0x835C644 VA: 0x835C644
	|-CSVAsyncDataMap<object, object>.AsyncLoadImp
	|
	|-RVA: 0x835F9F0 Offset: 0x835F9F0 VA: 0x835F9F0
	|-CSVAsyncDataMap<uint, object>.AsyncLoadImp
	|
	|-RVA: 0x8363C8C Offset: 0x8363C8C VA: 0x8363C8C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.AsyncLoadImp
	*/

	// RVA: -1 Offset: -1
	private void Load() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352C80 Offset: 0x8352C80 VA: 0x8352C80
	|-CSVAsyncDataMap<Pair<uint, object>, object>.Load
	|
	|-RVA: 0x8356048 Offset: 0x8356048 VA: 0x8356048
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.Load
	|
	|-RVA: 0x83593F4 Offset: 0x83593F4 VA: 0x83593F4
	|-CSVAsyncDataMap<int, object>.Load
	|
	|-RVA: 0x835C7A0 Offset: 0x835C7A0 VA: 0x835C7A0
	|-CSVAsyncDataMap<object, object>.Load
	|
	|-RVA: 0x835FB4C Offset: 0x835FB4C VA: 0x835FB4C
	|-CSVAsyncDataMap<uint, object>.Load
	|
	|-RVA: 0x8363E38 Offset: 0x8363E38 VA: 0x8363E38
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.Load
	*/

	// RVA: -1 Offset: -1
	private void Parse(object _param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8352E40 Offset: 0x8352E40 VA: 0x8352E40
	|-CSVAsyncDataMap<Pair<uint, object>, object>.Parse
	|
	|-RVA: 0x8356208 Offset: 0x8356208 VA: 0x8356208
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.Parse
	|
	|-RVA: 0x83595B4 Offset: 0x83595B4 VA: 0x83595B4
	|-CSVAsyncDataMap<int, object>.Parse
	|
	|-RVA: 0x835C960 Offset: 0x835C960 VA: 0x835C960
	|-CSVAsyncDataMap<object, object>.Parse
	|
	|-RVA: 0x835FD0C Offset: 0x835FD0C VA: 0x835FD0C
	|-CSVAsyncDataMap<uint, object>.Parse
	|
	|-RVA: 0x8364044 Offset: 0x8364044 VA: 0x8364044
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.Parse
	*/

	// RVA: -1 Offset: -1
	private void SerializeBinary(StreamReader reader) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8353620 Offset: 0x8353620 VA: 0x8353620
	|-CSVAsyncDataMap<Pair<uint, object>, object>.SerializeBinary
	|
	|-RVA: 0x83569E8 Offset: 0x83569E8 VA: 0x83569E8
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.SerializeBinary
	|
	|-RVA: 0x8359D94 Offset: 0x8359D94 VA: 0x8359D94
	|-CSVAsyncDataMap<int, object>.SerializeBinary
	|
	|-RVA: 0x835D140 Offset: 0x835D140 VA: 0x835D140
	|-CSVAsyncDataMap<object, object>.SerializeBinary
	|
	|-RVA: 0x83604EC Offset: 0x83604EC VA: 0x83604EC
	|-CSVAsyncDataMap<uint, object>.SerializeBinary
	|
	|-RVA: 0x8364984 Offset: 0x8364984 VA: 0x8364984
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.SerializeBinary
	*/

	// RVA: -1 Offset: -1
	private void ParseCSV(TextReader reader) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83539B4 Offset: 0x83539B4 VA: 0x83539B4
	|-CSVAsyncDataMap<Pair<uint, object>, object>.ParseCSV
	|
	|-RVA: 0x8356D74 Offset: 0x8356D74 VA: 0x8356D74
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.ParseCSV
	|
	|-RVA: 0x835A120 Offset: 0x835A120 VA: 0x835A120
	|-CSVAsyncDataMap<int, object>.ParseCSV
	|
	|-RVA: 0x835D4CC Offset: 0x835D4CC VA: 0x835D4CC
	|-CSVAsyncDataMap<object, object>.ParseCSV
	|
	|-RVA: 0x8360878 Offset: 0x8360878 VA: 0x8360878
	|-CSVAsyncDataMap<uint, object>.ParseCSV
	|
	|-RVA: 0x8364E80 Offset: 0x8364E80 VA: 0x8364E80
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.ParseCSV
	*/

	// RVA: -1 Offset: -1
	protected void LoopCallAfterParseData(ICSVDataMap<TKey, TVal> dataMap) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83543D0 Offset: 0x83543D0 VA: 0x83543D0
	|-CSVAsyncDataMap<Pair<uint, object>, object>.LoopCallAfterParseData
	|
	|-RVA: 0x8357788 Offset: 0x8357788 VA: 0x8357788
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.LoopCallAfterParseData
	|
	|-RVA: 0x835AB34 Offset: 0x835AB34 VA: 0x835AB34
	|-CSVAsyncDataMap<int, object>.LoopCallAfterParseData
	|
	|-RVA: 0x835DEE0 Offset: 0x835DEE0 VA: 0x835DEE0
	|-CSVAsyncDataMap<object, object>.LoopCallAfterParseData
	|
	|-RVA: 0x836128C Offset: 0x836128C VA: 0x836128C
	|-CSVAsyncDataMap<uint, object>.LoopCallAfterParseData
	|
	|-RVA: 0x8365A60 Offset: 0x8365A60 VA: 0x8365A60
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.LoopCallAfterParseData
	*/

	// RVA: -1 Offset: -1
	private void LoadAsync() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83546B0 Offset: 0x83546B0 VA: 0x83546B0
	|-CSVAsyncDataMap<Pair<uint, object>, object>.LoadAsync
	|
	|-RVA: 0x8357A5C Offset: 0x8357A5C VA: 0x8357A5C
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.LoadAsync
	|
	|-RVA: 0x835AE08 Offset: 0x835AE08 VA: 0x835AE08
	|-CSVAsyncDataMap<int, object>.LoadAsync
	|
	|-RVA: 0x835E1B4 Offset: 0x835E1B4 VA: 0x835E1B4
	|-CSVAsyncDataMap<object, object>.LoadAsync
	|
	|-RVA: 0x8361560 Offset: 0x8361560 VA: 0x8361560
	|-CSVAsyncDataMap<uint, object>.LoadAsync
	|
	|-RVA: 0x8365E28 Offset: 0x8365E28 VA: 0x8365E28
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.LoadAsync
	*/

	// RVA: -1 Offset: -1
	private void OnCSVLoaded(uint ticket, bool succeeded, Object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x835488C Offset: 0x835488C VA: 0x835488C
	|-CSVAsyncDataMap<Pair<uint, object>, object>.OnCSVLoaded
	|
	|-RVA: 0x8357C38 Offset: 0x8357C38 VA: 0x8357C38
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.OnCSVLoaded
	|
	|-RVA: 0x835AFE4 Offset: 0x835AFE4 VA: 0x835AFE4
	|-CSVAsyncDataMap<int, object>.OnCSVLoaded
	|
	|-RVA: 0x835E390 Offset: 0x835E390 VA: 0x835E390
	|-CSVAsyncDataMap<object, object>.OnCSVLoaded
	|
	|-RVA: 0x836173C Offset: 0x836173C VA: 0x836173C
	|-CSVAsyncDataMap<uint, object>.OnCSVLoaded
	|
	|-RVA: 0x8366038 Offset: 0x8366038 VA: 0x8366038
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.OnCSVLoaded
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void SyncLoad() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8354C94 Offset: 0x8354C94 VA: 0x8354C94
	|-CSVAsyncDataMap<Pair<uint, object>, object>.SyncLoad
	|
	|-RVA: 0x8358040 Offset: 0x8358040 VA: 0x8358040
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.SyncLoad
	|
	|-RVA: 0x835B3EC Offset: 0x835B3EC VA: 0x835B3EC
	|-CSVAsyncDataMap<int, object>.SyncLoad
	|
	|-RVA: 0x835E798 Offset: 0x835E798 VA: 0x835E798
	|-CSVAsyncDataMap<object, object>.SyncLoad
	|
	|-RVA: 0x8361B44 Offset: 0x8361B44 VA: 0x8361B44
	|-CSVAsyncDataMap<uint, object>.SyncLoad
	|
	|-RVA: 0x8366544 Offset: 0x8366544 VA: 0x8366544
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.SyncLoad
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public void AsyncLoad() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8354CD4 Offset: 0x8354CD4 VA: 0x8354CD4
	|-CSVAsyncDataMap<Pair<uint, object>, object>.AsyncLoad
	|
	|-RVA: 0x8358080 Offset: 0x8358080 VA: 0x8358080
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.AsyncLoad
	|
	|-RVA: 0x835B42C Offset: 0x835B42C VA: 0x835B42C
	|-CSVAsyncDataMap<int, object>.AsyncLoad
	|
	|-RVA: 0x835E7D8 Offset: 0x835E7D8 VA: 0x835E7D8
	|-CSVAsyncDataMap<object, object>.AsyncLoad
	|
	|-RVA: 0x8361B84 Offset: 0x8361B84 VA: 0x8361B84
	|-CSVAsyncDataMap<uint, object>.AsyncLoad
	|
	|-RVA: 0x83665C0 Offset: 0x83665C0 VA: 0x83665C0
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.AsyncLoad
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public void UnLoad() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8354D14 Offset: 0x8354D14 VA: 0x8354D14
	|-CSVAsyncDataMap<Pair<uint, object>, object>.UnLoad
	|
	|-RVA: 0x83580C0 Offset: 0x83580C0 VA: 0x83580C0
	|-CSVAsyncDataMap<Pair<uint, uint>, object>.UnLoad
	|
	|-RVA: 0x835B46C Offset: 0x835B46C VA: 0x835B46C
	|-CSVAsyncDataMap<int, object>.UnLoad
	|
	|-RVA: 0x835E818 Offset: 0x835E818 VA: 0x835E818
	|-CSVAsyncDataMap<object, object>.UnLoad
	|
	|-RVA: 0x8361BC4 Offset: 0x8361BC4 VA: 0x8361BC4
	|-CSVAsyncDataMap<uint, object>.UnLoad
	|
	|-RVA: 0x836663C Offset: 0x836663C VA: 0x836663C
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>.UnLoad
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8354D50 Offset: 0x8354D50 VA: 0x8354D50
	|-CSVAsyncDataMap<Pair<uint, object>, object>..ctor
	|
	|-RVA: 0x83580FC Offset: 0x83580FC VA: 0x83580FC
	|-CSVAsyncDataMap<Pair<uint, uint>, object>..ctor
	|
	|-RVA: 0x835B4A8 Offset: 0x835B4A8 VA: 0x835B4A8
	|-CSVAsyncDataMap<int, object>..ctor
	|
	|-RVA: 0x835E854 Offset: 0x835E854 VA: 0x835E854
	|-CSVAsyncDataMap<object, object>..ctor
	|
	|-RVA: 0x8361C00 Offset: 0x8361C00 VA: 0x8361C00
	|-CSVAsyncDataMap<uint, object>..ctor
	|
	|-RVA: 0x83666B8 Offset: 0x83666B8 VA: 0x83666B8
	|-CSVAsyncDataMap<__Il2CppFullySharedGenericType, object>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct Enumerator<TKey, TVal> : IEnumerator<KeyValuePair<TKey, TVal>>, IEnumerator, IDisposable // TypeDefIndex: 38989
{

	// Fields
	private Dictionary.Enumerator<TKey, CSVBaseData> m_Inner; // 0x0

	// Properties
	public KeyValuePair<TKey, TVal> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Dictionary<TKey, CSVBaseData> dict) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F185C4 Offset: 0x7F185C4 VA: 0x7F185C4
	|-CSVAsyncDataMap.Enumerator<Pair<uint, object>, object>..ctor
	|
	|-RVA: 0x7F19B54 Offset: 0x7F19B54 VA: 0x7F19B54
	|-CSVAsyncDataMap.Enumerator<Pair<uint, uint>, object>..ctor
	|
	|-RVA: 0x7F39480 Offset: 0x7F39480 VA: 0x7F39480
	|-CSVAsyncDataMap.Enumerator<int, object>..ctor
	|
	|-RVA: 0x7F59AB4 Offset: 0x7F59AB4 VA: 0x7F59AB4
	|-CSVAsyncDataMap.Enumerator<object, object>..ctor
	|
	|-RVA: 0x7F82B18 Offset: 0x7F82B18 VA: 0x7F82B18
	|-CSVAsyncDataMap.Enumerator<uint, object>..ctor
	|
	|-RVA: 0x7F9E328 Offset: 0x7F9E328 VA: 0x7F9E328
	|-CSVAsyncDataMap.Enumerator<__Il2CppFullySharedGenericType, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public KeyValuePair<TKey, TVal> get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F186CC Offset: 0x7F186CC VA: 0x7F186CC
	|-CSVAsyncDataMap.Enumerator<Pair<uint, object>, object>.get_Current
	|
	|-RVA: 0x7F19C64 Offset: 0x7F19C64 VA: 0x7F19C64
	|-CSVAsyncDataMap.Enumerator<Pair<uint, uint>, object>.get_Current
	|
	|-RVA: 0x7F39590 Offset: 0x7F39590 VA: 0x7F39590
	|-CSVAsyncDataMap.Enumerator<int, object>.get_Current
	|
	|-RVA: 0x7F59BC4 Offset: 0x7F59BC4 VA: 0x7F59BC4
	|-CSVAsyncDataMap.Enumerator<object, object>.get_Current
	|
	|-RVA: 0x7F82C28 Offset: 0x7F82C28 VA: 0x7F82C28
	|-CSVAsyncDataMap.Enumerator<uint, object>.get_Current
	|
	|-RVA: 0x7F9E4D4 Offset: 0x7F9E4D4 VA: 0x7F9E4D4
	|-CSVAsyncDataMap.Enumerator<__Il2CppFullySharedGenericType, object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F1898C Offset: 0x7F1898C VA: 0x7F1898C
	|-CSVAsyncDataMap.Enumerator<Pair<uint, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F19F14 Offset: 0x7F19F14 VA: 0x7F19F14
	|-CSVAsyncDataMap.Enumerator<Pair<uint, uint>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F39840 Offset: 0x7F39840 VA: 0x7F39840
	|-CSVAsyncDataMap.Enumerator<int, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F59E74 Offset: 0x7F59E74 VA: 0x7F59E74
	|-CSVAsyncDataMap.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F82ED8 Offset: 0x7F82ED8 VA: 0x7F82ED8
	|-CSVAsyncDataMap.Enumerator<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F9EC28 Offset: 0x7F9EC28 VA: 0x7F9EC28
	|-CSVAsyncDataMap.Enumerator<__Il2CppFullySharedGenericType, object>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F18A5C Offset: 0x7F18A5C VA: 0x7F18A5C
	|-CSVAsyncDataMap.Enumerator<Pair<uint, object>, object>.Dispose
	|
	|-RVA: 0x7F19FF8 Offset: 0x7F19FF8 VA: 0x7F19FF8
	|-CSVAsyncDataMap.Enumerator<Pair<uint, uint>, object>.Dispose
	|
	|-RVA: 0x7F39924 Offset: 0x7F39924 VA: 0x7F39924
	|-CSVAsyncDataMap.Enumerator<int, object>.Dispose
	|
	|-RVA: 0x7F59F58 Offset: 0x7F59F58 VA: 0x7F59F58
	|-CSVAsyncDataMap.Enumerator<object, object>.Dispose
	|
	|-RVA: 0x7F82FBC Offset: 0x7F82FBC VA: 0x7F82FBC
	|-CSVAsyncDataMap.Enumerator<uint, object>.Dispose
	|
	|-RVA: 0x7F9EDB4 Offset: 0x7F9EDB4 VA: 0x7F9EDB4
	|-CSVAsyncDataMap.Enumerator<__Il2CppFullySharedGenericType, object>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F18AD4 Offset: 0x7F18AD4 VA: 0x7F18AD4
	|-CSVAsyncDataMap.Enumerator<Pair<uint, object>, object>.MoveNext
	|
	|-RVA: 0x7F1A070 Offset: 0x7F1A070 VA: 0x7F1A070
	|-CSVAsyncDataMap.Enumerator<Pair<uint, uint>, object>.MoveNext
	|
	|-RVA: 0x7F3999C Offset: 0x7F3999C VA: 0x7F3999C
	|-CSVAsyncDataMap.Enumerator<int, object>.MoveNext
	|
	|-RVA: 0x7F59FD0 Offset: 0x7F59FD0 VA: 0x7F59FD0
	|-CSVAsyncDataMap.Enumerator<object, object>.MoveNext
	|
	|-RVA: 0x7F83034 Offset: 0x7F83034 VA: 0x7F83034
	|-CSVAsyncDataMap.Enumerator<uint, object>.MoveNext
	|
	|-RVA: 0x7F9EEC8 Offset: 0x7F9EEC8 VA: 0x7F9EEC8
	|-CSVAsyncDataMap.Enumerator<__Il2CppFullySharedGenericType, object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F18BA4 Offset: 0x7F18BA4 VA: 0x7F18BA4
	|-CSVAsyncDataMap.Enumerator<Pair<uint, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F1A140 Offset: 0x7F1A140 VA: 0x7F1A140
	|-CSVAsyncDataMap.Enumerator<Pair<uint, uint>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F39A6C Offset: 0x7F39A6C VA: 0x7F39A6C
	|-CSVAsyncDataMap.Enumerator<int, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F5A0A0 Offset: 0x7F5A0A0 VA: 0x7F5A0A0
	|-CSVAsyncDataMap.Enumerator<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F83104 Offset: 0x7F83104 VA: 0x7F83104
	|-CSVAsyncDataMap.Enumerator<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F9EFDC Offset: 0x7F9EFDC VA: 0x7F9EFDC
	|-CSVAsyncDataMap.Enumerator<__Il2CppFullySharedGenericType, object>.System.Collections.IEnumerator.Reset
	*/
}
