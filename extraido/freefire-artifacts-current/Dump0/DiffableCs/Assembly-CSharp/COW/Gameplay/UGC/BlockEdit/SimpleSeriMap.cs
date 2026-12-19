// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
[DefaultMember("Item")]
public class SimpleSeriMap // TypeDefIndex: 33657
{

	// Fields
	private List<KeyValuePair<string, ISerializableValue>> values; // 0x10

	// Properties
	public int Count { get; }
	public KeyValuePair<string, ISerializableValue> Item { get; set; }

	// Methods

	// RVA: 0x5A15068 Offset: 0x5A15068 VA: 0x5A15068
	public void .ctor() { }

	// RVA: 0x5A14740 Offset: 0x5A14740 VA: 0x5A14740
	public int get_Count() { }

	// RVA: 0x5A147C0 Offset: 0x5A147C0 VA: 0x5A147C0
	public KeyValuePair<string, ISerializableValue> get_Item(int index) { }

	// RVA: 0x5A165FC Offset: 0x5A165FC VA: 0x5A165FC
	public void set_Item(int index, KeyValuePair<string, ISerializableValue> value) { }

	// RVA: 0x5A1296C Offset: 0x5A1296C VA: 0x5A1296C
	public void Set(string key, ISerializableValue value) { }

	// RVA: 0x5A122DC Offset: 0x5A122DC VA: 0x5A122DC
	public void Add(string key, ISerializableValue value) { }

	// RVA: 0x5A167F8 Offset: 0x5A167F8 VA: 0x5A167F8
	public bool Remove(string key) { }

	// RVA: 0x5A166C0 Offset: 0x5A166C0 VA: 0x5A166C0
	public int IndexOf(string key) { }

	// RVA: 0x5A169BC Offset: 0x5A169BC VA: 0x5A169BC
	public bool ContainsKey(string key) { }

	// RVA: 0x5A16BFC Offset: 0x5A16BFC VA: 0x5A16BFC
	public ISerializableValue Get(string key) { }

	// RVA: 0x5A13510 Offset: 0x5A13510 VA: 0x5A13510
	public bool TryGetValue(string key, out ISerializableValue value) { }

	// RVA: 0x5A16E64 Offset: 0x5A16E64 VA: 0x5A16E64
	public void Clear() { }

	// RVA: 0x5A13C08 Offset: 0x5A13C08 VA: 0x5A13C08
	public string ToJson() { }
}
