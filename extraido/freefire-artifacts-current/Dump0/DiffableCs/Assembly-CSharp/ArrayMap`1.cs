// Dll : Assembly-CSharp.dll
// Namespace: 
[DefaultMember("Item")]
public class ArrayMap<TVal> // TypeDefIndex: 734
{

	// Fields
	private bool m_FallBackToDic; // 0x0
	private Dictionary<int, object> m_FallBackDic; // 0x0
	private object[] m_ArrayMap; // 0x0
	private static readonly object m_InvalidValue; // 0x0

	// Properties
	public int Count { get; }
	public TVal Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7BBEC Offset: 0x7B7BBEC VA: 0x7B7BBEC
	|-ArrayMap<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7BE48 Offset: 0x7B7BE48 VA: 0x7B7BE48
	|-ArrayMap<object>.get_Count
	*/

	// RVA: -1 Offset: -1
	public TVal get_Item(int key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7BFB8 Offset: 0x7B7BFB8 VA: 0x7B7BFB8
	|-ArrayMap<object>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(int key, TVal value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7C2BC Offset: 0x7B7C2BC VA: 0x7B7C2BC
	|-ArrayMap<object>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void Add(int key, TVal val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7C3AC Offset: 0x7B7C3AC VA: 0x7B7C3AC
	|-ArrayMap<object>.Add
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7C624 Offset: 0x7B7C624 VA: 0x7B7C624
	|-ArrayMap<object>.Clear
	*/

	// RVA: -1 Offset: -1
	public bool ContainsKey(int key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7C7CC Offset: 0x7B7C7CC VA: 0x7B7C7CC
	|-ArrayMap<object>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public bool TryGetValue(int key, out TVal val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7C934 Offset: 0x7B7C934 VA: 0x7B7C934
	|-ArrayMap<object>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public bool Remove(int key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7CDD4 Offset: 0x7B7CDD4 VA: 0x7B7CDD4
	|-ArrayMap<object>.Remove
	*/

	// RVA: -1 Offset: -1
	public ArrayMap.Enumerator<TVal> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7D054 Offset: 0x7B7D054 VA: 0x7B7D054
	|-ArrayMap<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7D0F8 Offset: 0x7B7D0F8 VA: 0x7B7D0F8
	|-ArrayMap<object>..cctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct Enumerator<TVal> : IEnumerator<KeyValuePair<int, TVal>>, IEnumerator, IDisposable // TypeDefIndex: 733
{

	// Fields
	private bool m_FallBackToDic; // 0x0
	private int m_Index; // 0x0
	private int m_Length; // 0x0
	private object m_Current; // 0x0
	private IList m_InnerList; // 0x0
	private IDictionary m_InnerDic; // 0x0
	private Dictionary.Enumerator<int, object> enumDic; // 0x0
	private object m_InvalidValue; // 0x0

	// Properties
	public KeyValuePair<int, TVal> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(bool fallBackToDic, object[] array, Dictionary<int, object> dic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEC4EC Offset: 0x7EEC4EC VA: 0x7EEC4EC
	|-ArrayMap.Enumerator<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public KeyValuePair<int, TVal> get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEC7A8 Offset: 0x7EEC7A8 VA: 0x7EEC7A8
	|-ArrayMap.Enumerator<object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EECA60 Offset: 0x7EECA60 VA: 0x7EECA60
	|-ArrayMap.Enumerator<object>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EECB44 Offset: 0x7EECB44 VA: 0x7EECB44
	|-ArrayMap.Enumerator<object>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EECB4C Offset: 0x7EECB4C VA: 0x7EECB4C
	|-ArrayMap.Enumerator<object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EECD20 Offset: 0x7EECD20 VA: 0x7EECD20
	|-ArrayMap.Enumerator<object>.System.Collections.IEnumerator.Reset
	*/
}
