// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DefaultMember("Item")]
public class IntervalTreeDic<T> // TypeDefIndex: 38879
{

	// Fields
	public IntervalTree m_Tree; // 0x0
	public List<T> m_Data; // 0x0

	// Properties
	public int Count { get; }
	public IEnumerable<T> Values { get; }
	public T Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816C960 Offset: 0x816C960 VA: 0x816C960
	|-IntervalTreeDic<object>.get_Count
	|
	|-RVA: 0x816CE90 Offset: 0x816CE90 VA: 0x816CE90
	|-IntervalTreeDic<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public IEnumerable<T> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816C9AC Offset: 0x816C9AC VA: 0x816C9AC
	|-IntervalTreeDic<object>.get_Values
	|
	|-RVA: 0x816CF24 Offset: 0x816CF24 VA: 0x816CF24
	|-IntervalTreeDic<__Il2CppFullySharedGenericType>.get_Values
	*/

	// RVA: -1 Offset: -1
	public T get_Item(uint id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816C9B4 Offset: 0x816C9B4 VA: 0x816C9B4
	|-IntervalTreeDic<object>.get_Item
	|
	|-RVA: 0x816CF2C Offset: 0x816CF2C VA: 0x816CF2C
	|-IntervalTreeDic<__Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(uint id, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816CA38 Offset: 0x816CA38 VA: 0x816CA38
	|-IntervalTreeDic<object>.set_Item
	|
	|-RVA: 0x816D0AC Offset: 0x816D0AC VA: 0x816D0AC
	|-IntervalTreeDic<__Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1
	public bool TryGetValue(uint id, out T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816CB94 Offset: 0x816CB94 VA: 0x816CB94
	|-IntervalTreeDic<object>.TryGetValue
	|
	|-RVA: 0x816D3DC Offset: 0x816D3DC VA: 0x816D3DC
	|-IntervalTreeDic<__Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816CE88 Offset: 0x816CE88 VA: 0x816CE88
	|-IntervalTreeDic<object>..ctor
	|
	|-RVA: 0x816D81C Offset: 0x816D81C VA: 0x816D81C
	|-IntervalTreeDic<__Il2CppFullySharedGenericType>..ctor
	*/
}
