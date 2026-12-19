// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
[DefaultMember("Item")]
public class JsonData : IJsonWrapper, IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary, IEquatable<JsonData> // TypeDefIndex: 1387
{

	// Fields
	private IList<JsonData> inst_array; // 0x10
	private bool inst_boolean; // 0x18
	private double inst_double; // 0x20
	private int inst_int; // 0x28
	private long inst_long; // 0x30
	private IDictionary<string, JsonData> inst_object; // 0x38
	private string inst_string; // 0x40
	private string json; // 0x48
	private JsonType type; // 0x50
	private IList<KeyValuePair<string, JsonData>> object_list; // 0x58

	// Properties
	public int Count { get; }
	public bool IsArray { get; }
	public bool IsBoolean { get; }
	public bool IsDouble { get; }
	public bool IsInt { get; }
	public bool IsLong { get; }
	public bool IsObject { get; }
	public bool IsString { get; }
	public ICollection<string> Keys { get; }
	private int System.Collections.ICollection.Count { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private bool System.Collections.IDictionary.IsFixedSize { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private bool FFVoice.IJsonWrapper.IsArray { get; }
	private bool FFVoice.IJsonWrapper.IsBoolean { get; }
	private bool FFVoice.IJsonWrapper.IsDouble { get; }
	private bool FFVoice.IJsonWrapper.IsInt { get; }
	private bool FFVoice.IJsonWrapper.IsLong { get; }
	private bool FFVoice.IJsonWrapper.IsObject { get; }
	private bool FFVoice.IJsonWrapper.IsString { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private object System.Collections.IDictionary.Item { get; set; }
	private object System.Collections.Specialized.IOrderedDictionary.Item { get; set; }
	private object System.Collections.IList.Item { get; set; }
	public JsonData Item { get; set; }
	public JsonData Item { get; set; }

	// Methods

	// RVA: 0x1ED1440 Offset: 0x1ED1440 VA: 0x1ED1440
	public int get_Count() { }

	// RVA: 0x1ED15FC Offset: 0x1ED15FC VA: 0x1ED15FC
	public bool get_IsArray() { }

	// RVA: 0x1ED160C Offset: 0x1ED160C VA: 0x1ED160C
	public bool get_IsBoolean() { }

	// RVA: 0x1ED161C Offset: 0x1ED161C VA: 0x1ED161C
	public bool get_IsDouble() { }

	// RVA: 0x1ED162C Offset: 0x1ED162C VA: 0x1ED162C
	public bool get_IsInt() { }

	// RVA: 0x1ED163C Offset: 0x1ED163C VA: 0x1ED163C
	public bool get_IsLong() { }

	// RVA: 0x1ED164C Offset: 0x1ED164C VA: 0x1ED164C
	public bool get_IsObject() { }

	// RVA: 0x1ED165C Offset: 0x1ED165C VA: 0x1ED165C
	public bool get_IsString() { }

	// RVA: 0x1ED166C Offset: 0x1ED166C VA: 0x1ED166C
	public ICollection<string> get_Keys() { }

	// RVA: 0x1ED18D0 Offset: 0x1ED18D0 VA: 0x1ED18D0 Slot: 37
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x1ED18D4 Offset: 0x1ED18D4 VA: 0x1ED18D4 Slot: 39
	private bool System.Collections.ICollection.get_IsSynchronized() { }

	// RVA: 0x1ED19B0 Offset: 0x1ED19B0 VA: 0x1ED19B0 Slot: 38
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x1ED1A8C Offset: 0x1ED1A8C VA: 0x1ED1A8C Slot: 54
	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	// RVA: 0x1ED1B68 Offset: 0x1ED1B68 VA: 0x1ED1B68 Slot: 53
	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	// RVA: 0x1ED1C44 Offset: 0x1ED1C44 VA: 0x1ED1C44 Slot: 48
	private ICollection System.Collections.IDictionary.get_Keys() { }

	// RVA: 0x1ED2050 Offset: 0x1ED2050 VA: 0x1ED2050 Slot: 49
	private ICollection System.Collections.IDictionary.get_Values() { }

	// RVA: 0x1ED245C Offset: 0x1ED245C VA: 0x1ED245C Slot: 4
	private bool FFVoice.IJsonWrapper.get_IsArray() { }

	// RVA: 0x1ED246C Offset: 0x1ED246C VA: 0x1ED246C Slot: 5
	private bool FFVoice.IJsonWrapper.get_IsBoolean() { }

	// RVA: 0x1ED247C Offset: 0x1ED247C VA: 0x1ED247C Slot: 6
	private bool FFVoice.IJsonWrapper.get_IsDouble() { }

	// RVA: 0x1ED248C Offset: 0x1ED248C VA: 0x1ED248C Slot: 7
	private bool FFVoice.IJsonWrapper.get_IsInt() { }

	// RVA: 0x1ED249C Offset: 0x1ED249C VA: 0x1ED249C Slot: 8
	private bool FFVoice.IJsonWrapper.get_IsLong() { }

	// RVA: 0x1ED24AC Offset: 0x1ED24AC VA: 0x1ED24AC Slot: 9
	private bool FFVoice.IJsonWrapper.get_IsObject() { }

	// RVA: 0x1ED24BC Offset: 0x1ED24BC VA: 0x1ED24BC Slot: 10
	private bool FFVoice.IJsonWrapper.get_IsString() { }

	// RVA: 0x1ED24CC Offset: 0x1ED24CC VA: 0x1ED24CC Slot: 31
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x1ED26D8 Offset: 0x1ED26D8 VA: 0x1ED26D8 Slot: 30
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x1ED27B4 Offset: 0x1ED27B4 VA: 0x1ED27B4 Slot: 46
	private object System.Collections.IDictionary.get_Item(object key) { }

	// RVA: 0x1ED2880 Offset: 0x1ED2880 VA: 0x1ED2880 Slot: 47
	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	// RVA: 0x1ED2E6C Offset: 0x1ED2E6C VA: 0x1ED2E6C Slot: 41
	private object System.Collections.Specialized.IOrderedDictionary.get_Item(int idx) { }

	// RVA: 0x1ED2F48 Offset: 0x1ED2F48 VA: 0x1ED2F48 Slot: 42
	private void System.Collections.Specialized.IOrderedDictionary.set_Item(int idx, object value) { }

	// RVA: 0x1ED3224 Offset: 0x1ED3224 VA: 0x1ED3224 Slot: 25
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x1ED32F0 Offset: 0x1ED32F0 VA: 0x1ED32F0 Slot: 26
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x1ECCB9C Offset: 0x1ECCB9C VA: 0x1ECCB9C
	public JsonData get_Item(string prop_name) { }

	// RVA: 0x1ED2A54 Offset: 0x1ED2A54 VA: 0x1ED2A54
	public void set_Item(string prop_name, JsonData value) { }

	// RVA: 0x1ED367C Offset: 0x1ED367C VA: 0x1ED367C
	public JsonData get_Item(int index) { }

	// RVA: 0x1ED3398 Offset: 0x1ED3398 VA: 0x1ED3398
	public void set_Item(int index, JsonData value) { }

	// RVA: 0x1ED37F4 Offset: 0x1ED37F4 VA: 0x1ED37F4
	public void .ctor() { }

	// RVA: 0x1ED37FC Offset: 0x1ED37FC VA: 0x1ED37FC
	public void .ctor(bool boolean) { }

	// RVA: 0x1ED3830 Offset: 0x1ED3830 VA: 0x1ED3830
	public void .ctor(double number) { }

	// RVA: 0x1ED386C Offset: 0x1ED386C VA: 0x1ED386C
	public void .ctor(int number) { }

	// RVA: 0x1ED38A0 Offset: 0x1ED38A0 VA: 0x1ED38A0
	public void .ctor(long number) { }

	// RVA: 0x1ED38D4 Offset: 0x1ED38D4 VA: 0x1ED38D4
	public void .ctor(object obj) { }

	// RVA: 0x1ED3B30 Offset: 0x1ED3B30 VA: 0x1ED3B30
	public void .ctor(string str) { }

	// RVA: 0x1ED3B6C Offset: 0x1ED3B6C VA: 0x1ED3B6C
	public static JsonData op_Implicit(bool data) { }

	// RVA: 0x1ED3BDC Offset: 0x1ED3BDC VA: 0x1ED3BDC
	public static JsonData op_Implicit(double data) { }

	// RVA: 0x1ED3C4C Offset: 0x1ED3C4C VA: 0x1ED3C4C
	public static JsonData op_Implicit(int data) { }

	// RVA: 0x1ED3CBC Offset: 0x1ED3CBC VA: 0x1ED3CBC
	public static JsonData op_Implicit(long data) { }

	// RVA: 0x1ED3D2C Offset: 0x1ED3D2C VA: 0x1ED3D2C
	public static JsonData op_Implicit(string data) { }

	// RVA: 0x1ED3DA8 Offset: 0x1ED3DA8 VA: 0x1ED3DA8
	public static bool op_Explicit(JsonData data) { }

	// RVA: 0x1ED3E20 Offset: 0x1ED3E20 VA: 0x1ED3E20
	public static double op_Explicit(JsonData data) { }

	// RVA: 0x1ECCC64 Offset: 0x1ECCC64 VA: 0x1ECCC64
	public static int op_Explicit(JsonData data) { }

	// RVA: 0x1ED3E98 Offset: 0x1ED3E98 VA: 0x1ED3E98
	public static long op_Explicit(JsonData data) { }

	// RVA: 0x1ECCCDC Offset: 0x1ECCCDC VA: 0x1ECCCDC
	public static string op_Explicit(JsonData data) { }

	// RVA: 0x1ED3F10 Offset: 0x1ED3F10 VA: 0x1ED3F10 Slot: 36
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x1ED3FEC Offset: 0x1ED3FEC VA: 0x1ED3FEC Slot: 51
	private void System.Collections.IDictionary.Add(object key, object value) { }

	// RVA: 0x1ED426C Offset: 0x1ED426C VA: 0x1ED426C Slot: 52
	private void System.Collections.IDictionary.Clear() { }

	// RVA: 0x1ED43D4 Offset: 0x1ED43D4 VA: 0x1ED43D4 Slot: 50
	private bool System.Collections.IDictionary.Contains(object key) { }

	// RVA: 0x1ED44A4 Offset: 0x1ED44A4 VA: 0x1ED44A4 Slot: 55
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	// RVA: 0x1ED4568 Offset: 0x1ED4568 VA: 0x1ED4568 Slot: 56
	private void System.Collections.IDictionary.Remove(object key) { }

	// RVA: 0x1ED4878 Offset: 0x1ED4878 VA: 0x1ED4878 Slot: 40
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1ED4950 Offset: 0x1ED4950 VA: 0x1ED4950 Slot: 11
	private bool FFVoice.IJsonWrapper.GetBoolean() { }

	// RVA: 0x1ED49B8 Offset: 0x1ED49B8 VA: 0x1ED49B8 Slot: 12
	private double FFVoice.IJsonWrapper.GetDouble() { }

	// RVA: 0x1ED4A20 Offset: 0x1ED4A20 VA: 0x1ED4A20 Slot: 13
	private int FFVoice.IJsonWrapper.GetInt() { }

	// RVA: 0x1ED4A88 Offset: 0x1ED4A88 VA: 0x1ED4A88 Slot: 15
	private long FFVoice.IJsonWrapper.GetLong() { }

	// RVA: 0x1ED4AF0 Offset: 0x1ED4AF0 VA: 0x1ED4AF0 Slot: 16
	private string FFVoice.IJsonWrapper.GetString() { }

	// RVA: 0x1ED4B58 Offset: 0x1ED4B58 VA: 0x1ED4B58 Slot: 17
	private void FFVoice.IJsonWrapper.SetBoolean(bool val) { }

	// RVA: 0x1ED4B70 Offset: 0x1ED4B70 VA: 0x1ED4B70 Slot: 18
	private void FFVoice.IJsonWrapper.SetDouble(double val) { }

	// RVA: 0x1ED4B88 Offset: 0x1ED4B88 VA: 0x1ED4B88 Slot: 19
	private void FFVoice.IJsonWrapper.SetInt(int val) { }

	// RVA: 0x1ED4BA0 Offset: 0x1ED4BA0 VA: 0x1ED4BA0 Slot: 21
	private void FFVoice.IJsonWrapper.SetLong(long val) { }

	// RVA: 0x1ED4BB8 Offset: 0x1ED4BB8 VA: 0x1ED4BB8 Slot: 22
	private void FFVoice.IJsonWrapper.SetString(string val) { }

	// RVA: 0x1ED4BF0 Offset: 0x1ED4BF0 VA: 0x1ED4BF0 Slot: 23
	private string FFVoice.IJsonWrapper.ToJson() { }

	// RVA: 0x1ED4CE4 Offset: 0x1ED4CE4 VA: 0x1ED4CE4 Slot: 24
	private void FFVoice.IJsonWrapper.ToJson(JsonWriter writer) { }

	// RVA: 0x1ED4D4C Offset: 0x1ED4D4C VA: 0x1ED4D4C Slot: 27
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x1ED4EAC Offset: 0x1ED4EAC VA: 0x1ED4EAC Slot: 29
	private void System.Collections.IList.Clear() { }

	// RVA: 0x1ED4F80 Offset: 0x1ED4F80 VA: 0x1ED4F80 Slot: 28
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x1ED5050 Offset: 0x1ED5050 VA: 0x1ED5050 Slot: 32
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x1ED5120 Offset: 0x1ED5120 VA: 0x1ED5120 Slot: 33
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x1ED520C Offset: 0x1ED520C VA: 0x1ED520C Slot: 34
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x1ED52F0 Offset: 0x1ED52F0 VA: 0x1ED52F0 Slot: 35
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x1ED53D4 Offset: 0x1ED53D4 VA: 0x1ED53D4 Slot: 43
	private IDictionaryEnumerator System.Collections.Specialized.IOrderedDictionary.GetEnumerator() { }

	// RVA: 0x1ED550C Offset: 0x1ED550C VA: 0x1ED550C Slot: 44
	private void System.Collections.Specialized.IOrderedDictionary.Insert(int idx, object key, object value) { }

	// RVA: 0x1ED56D0 Offset: 0x1ED56D0 VA: 0x1ED56D0 Slot: 45
	private void System.Collections.Specialized.IOrderedDictionary.RemoveAt(int idx) { }

	// RVA: 0x1ED151C Offset: 0x1ED151C VA: 0x1ED151C
	private ICollection EnsureCollection() { }

	// RVA: 0x1ED1744 Offset: 0x1ED1744 VA: 0x1ED1744
	private IDictionary EnsureDictionary() { }

	// RVA: 0x1ED25A8 Offset: 0x1ED25A8 VA: 0x1ED25A8
	private IList EnsureList() { }

	// RVA: 0x1ED29C8 Offset: 0x1ED29C8 VA: 0x1ED29C8
	private JsonData ToJsonData(object obj) { }

	// RVA: 0x1ED58DC Offset: 0x1ED58DC VA: 0x1ED58DC
	private static void WriteJson(IJsonWrapper obj, JsonWriter writer) { }

	// RVA: 0x1ED4D50 Offset: 0x1ED4D50 VA: 0x1ED4D50
	public int Add(object value) { }

	// RVA: 0x1ED62BC Offset: 0x1ED62BC VA: 0x1ED62BC
	public void Clear() { }

	// RVA: 0x1ED640C Offset: 0x1ED640C VA: 0x1ED640C Slot: 57
	public bool Equals(JsonData x) { }

	// RVA: 0x1ED65E4 Offset: 0x1ED65E4 VA: 0x1ED65E4 Slot: 14
	public JsonType GetJsonType() { }

	// RVA: 0x1ED65EC Offset: 0x1ED65EC VA: 0x1ED65EC Slot: 20
	public void SetJsonType(JsonType type) { }

	// RVA: 0x1ED4BF4 Offset: 0x1ED4BF4 VA: 0x1ED4BF4
	public string ToJson() { }

	// RVA: 0x1ED4D18 Offset: 0x1ED4D18 VA: 0x1ED4D18
	public void ToJson(JsonWriter writer) { }

	// RVA: 0x1ED6800 Offset: 0x1ED6800 VA: 0x1ED6800 Slot: 3
	public override string ToString() { }
}
