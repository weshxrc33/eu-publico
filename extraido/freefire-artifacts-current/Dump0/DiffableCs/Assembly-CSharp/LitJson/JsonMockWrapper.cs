// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public class JsonMockWrapper : IJsonWrapper, IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary // TypeDefIndex: 1327
{

	// Properties
	public bool IsArray { get; }
	public bool IsBoolean { get; }
	public bool IsDouble { get; }
	public bool IsInt { get; }
	public bool IsLong { get; }
	public bool IsObject { get; }
	public bool IsString { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private object System.Collections.IList.Item { get; set; }
	private int System.Collections.ICollection.Count { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private bool System.Collections.IDictionary.IsFixedSize { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private object System.Collections.IDictionary.Item { get; set; }
	private object System.Collections.Specialized.IOrderedDictionary.Item { get; set; }

	// Methods

	// RVA: 0x1EC1DCC Offset: 0x1EC1DCC VA: 0x1EC1DCC Slot: 4
	public bool get_IsArray() { }

	// RVA: 0x1EC1DD4 Offset: 0x1EC1DD4 VA: 0x1EC1DD4 Slot: 5
	public bool get_IsBoolean() { }

	// RVA: 0x1EC1DDC Offset: 0x1EC1DDC VA: 0x1EC1DDC Slot: 6
	public bool get_IsDouble() { }

	// RVA: 0x1EC1DE4 Offset: 0x1EC1DE4 VA: 0x1EC1DE4 Slot: 7
	public bool get_IsInt() { }

	// RVA: 0x1EC1DEC Offset: 0x1EC1DEC VA: 0x1EC1DEC Slot: 8
	public bool get_IsLong() { }

	// RVA: 0x1EC1DF4 Offset: 0x1EC1DF4 VA: 0x1EC1DF4 Slot: 9
	public bool get_IsObject() { }

	// RVA: 0x1EC1DFC Offset: 0x1EC1DFC VA: 0x1EC1DFC Slot: 10
	public bool get_IsString() { }

	// RVA: 0x1EC1E04 Offset: 0x1EC1E04 VA: 0x1EC1E04 Slot: 11
	public bool GetBoolean() { }

	// RVA: 0x1EC1E0C Offset: 0x1EC1E0C VA: 0x1EC1E0C Slot: 12
	public double GetDouble() { }

	// RVA: 0x1EC1E14 Offset: 0x1EC1E14 VA: 0x1EC1E14 Slot: 13
	public int GetInt() { }

	// RVA: 0x1EC1E1C Offset: 0x1EC1E1C VA: 0x1EC1E1C Slot: 14
	public JsonType GetJsonType() { }

	// RVA: 0x1EC1E24 Offset: 0x1EC1E24 VA: 0x1EC1E24 Slot: 15
	public long GetLong() { }

	// RVA: 0x1EC1E2C Offset: 0x1EC1E2C VA: 0x1EC1E2C Slot: 16
	public string GetString() { }

	// RVA: 0x1EC1E70 Offset: 0x1EC1E70 VA: 0x1EC1E70 Slot: 17
	public void SetBoolean(bool val) { }

	// RVA: 0x1EC1E74 Offset: 0x1EC1E74 VA: 0x1EC1E74 Slot: 18
	public void SetDouble(double val) { }

	// RVA: 0x1EC1E78 Offset: 0x1EC1E78 VA: 0x1EC1E78 Slot: 19
	public void SetInt(int val) { }

	// RVA: 0x1EC1E7C Offset: 0x1EC1E7C VA: 0x1EC1E7C Slot: 20
	public void SetJsonType(JsonType type) { }

	// RVA: 0x1EC1E80 Offset: 0x1EC1E80 VA: 0x1EC1E80 Slot: 21
	public void SetLong(long val) { }

	// RVA: 0x1EC1E84 Offset: 0x1EC1E84 VA: 0x1EC1E84 Slot: 22
	public void SetString(string val) { }

	// RVA: 0x1EC1E88 Offset: 0x1EC1E88 VA: 0x1EC1E88 Slot: 23
	public string ToJson() { }

	// RVA: 0x1EC1ECC Offset: 0x1EC1ECC VA: 0x1EC1ECC Slot: 24
	public void ToJson(JsonWriter writer) { }

	// RVA: 0x1EC1ED0 Offset: 0x1EC1ED0 VA: 0x1EC1ED0 Slot: 31
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x1EC1ED8 Offset: 0x1EC1ED8 VA: 0x1EC1ED8 Slot: 30
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x1EC1EE0 Offset: 0x1EC1EE0 VA: 0x1EC1EE0 Slot: 25
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x1EC1EE8 Offset: 0x1EC1EE8 VA: 0x1EC1EE8 Slot: 26
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x1EC1EEC Offset: 0x1EC1EEC VA: 0x1EC1EEC Slot: 27
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x1EC1EF4 Offset: 0x1EC1EF4 VA: 0x1EC1EF4 Slot: 29
	private void System.Collections.IList.Clear() { }

	// RVA: 0x1EC1EF8 Offset: 0x1EC1EF8 VA: 0x1EC1EF8 Slot: 28
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x1EC1F00 Offset: 0x1EC1F00 VA: 0x1EC1F00 Slot: 32
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x1EC1F08 Offset: 0x1EC1F08 VA: 0x1EC1F08 Slot: 33
	private void System.Collections.IList.Insert(int i, object v) { }

	// RVA: 0x1EC1F0C Offset: 0x1EC1F0C VA: 0x1EC1F0C Slot: 34
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x1EC1F10 Offset: 0x1EC1F10 VA: 0x1EC1F10 Slot: 35
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x1EC1F14 Offset: 0x1EC1F14 VA: 0x1EC1F14 Slot: 37
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x1EC1F1C Offset: 0x1EC1F1C VA: 0x1EC1F1C Slot: 39
	private bool System.Collections.ICollection.get_IsSynchronized() { }

	// RVA: 0x1EC1F24 Offset: 0x1EC1F24 VA: 0x1EC1F24 Slot: 38
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x1EC1F2C Offset: 0x1EC1F2C VA: 0x1EC1F2C Slot: 36
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x1EC1F30 Offset: 0x1EC1F30 VA: 0x1EC1F30 Slot: 40
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1EC1F38 Offset: 0x1EC1F38 VA: 0x1EC1F38 Slot: 54
	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	// RVA: 0x1EC1F40 Offset: 0x1EC1F40 VA: 0x1EC1F40 Slot: 53
	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	// RVA: 0x1EC1F48 Offset: 0x1EC1F48 VA: 0x1EC1F48 Slot: 48
	private ICollection System.Collections.IDictionary.get_Keys() { }

	// RVA: 0x1EC1F50 Offset: 0x1EC1F50 VA: 0x1EC1F50 Slot: 49
	private ICollection System.Collections.IDictionary.get_Values() { }

	// RVA: 0x1EC1F58 Offset: 0x1EC1F58 VA: 0x1EC1F58 Slot: 46
	private object System.Collections.IDictionary.get_Item(object key) { }

	// RVA: 0x1EC1F60 Offset: 0x1EC1F60 VA: 0x1EC1F60 Slot: 47
	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	// RVA: 0x1EC1F64 Offset: 0x1EC1F64 VA: 0x1EC1F64 Slot: 51
	private void System.Collections.IDictionary.Add(object k, object v) { }

	// RVA: 0x1EC1F68 Offset: 0x1EC1F68 VA: 0x1EC1F68 Slot: 52
	private void System.Collections.IDictionary.Clear() { }

	// RVA: 0x1EC1F6C Offset: 0x1EC1F6C VA: 0x1EC1F6C Slot: 50
	private bool System.Collections.IDictionary.Contains(object key) { }

	// RVA: 0x1EC1F74 Offset: 0x1EC1F74 VA: 0x1EC1F74 Slot: 56
	private void System.Collections.IDictionary.Remove(object key) { }

	// RVA: 0x1EC1F78 Offset: 0x1EC1F78 VA: 0x1EC1F78 Slot: 55
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	// RVA: 0x1EC1F80 Offset: 0x1EC1F80 VA: 0x1EC1F80 Slot: 41
	private object System.Collections.Specialized.IOrderedDictionary.get_Item(int idx) { }

	// RVA: 0x1EC1F88 Offset: 0x1EC1F88 VA: 0x1EC1F88 Slot: 42
	private void System.Collections.Specialized.IOrderedDictionary.set_Item(int idx, object value) { }

	// RVA: 0x1EC1F8C Offset: 0x1EC1F8C VA: 0x1EC1F8C Slot: 43
	private IDictionaryEnumerator System.Collections.Specialized.IOrderedDictionary.GetEnumerator() { }

	// RVA: 0x1EC1F94 Offset: 0x1EC1F94 VA: 0x1EC1F94 Slot: 44
	private void System.Collections.Specialized.IOrderedDictionary.Insert(int i, object k, object v) { }

	// RVA: 0x1EC1F98 Offset: 0x1EC1F98 VA: 0x1EC1F98 Slot: 45
	private void System.Collections.Specialized.IOrderedDictionary.RemoveAt(int i) { }

	// RVA: 0x1EC04F8 Offset: 0x1EC04F8 VA: 0x1EC04F8
	public void .ctor() { }
}
