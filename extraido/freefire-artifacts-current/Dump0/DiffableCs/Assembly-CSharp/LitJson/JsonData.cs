// Dll : Assembly-CSharp.dll
// Namespace: LitJson
[DefaultMember("Item")]
public class JsonData : IJsonWrapper, IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary, IEquatable<JsonData> // TypeDefIndex: 1311
{

	// Fields
	public IList<JsonData> inst_array; // 0x10
	public bool inst_boolean; // 0x18
	public double inst_double; // 0x20
	public int inst_int; // 0x28
	public long inst_long; // 0x30
	public IDictionary<string, JsonData> inst_object; // 0x38
	public string inst_string; // 0x40
	public string json; // 0x48
	public JsonType type; // 0x50
	public IList<KeyValuePair<string, JsonData>> object_list; // 0x58

	// Properties
	public int Count { get; }
	public bool IsArray { get; }
	public bool IsBoolean { get; }
	public bool IsDouble { get; }
	public bool IsInt { get; }
	public bool IsLong { get; }
	public bool IsObject { get; }
	public bool IsString { get; }
	private int System.Collections.ICollection.Count { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private bool System.Collections.IDictionary.IsFixedSize { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private bool LitJson.IJsonWrapper.IsArray { get; }
	private bool LitJson.IJsonWrapper.IsBoolean { get; }
	private bool LitJson.IJsonWrapper.IsDouble { get; }
	private bool LitJson.IJsonWrapper.IsInt { get; }
	private bool LitJson.IJsonWrapper.IsLong { get; }
	private bool LitJson.IJsonWrapper.IsObject { get; }
	private bool LitJson.IJsonWrapper.IsString { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private object System.Collections.IDictionary.Item { get; set; }
	private object System.Collections.Specialized.IOrderedDictionary.Item { get; set; }
	private object System.Collections.IList.Item { get; set; }
	public JsonData Item { get; set; }
	public JsonData Item { get; set; }

	// Methods

	// RVA: 0x1DD7FF0 Offset: 0x1DD7FF0 VA: 0x1DD7FF0
	public int get_Count() { }

	// RVA: 0x1DD81AC Offset: 0x1DD81AC VA: 0x1DD81AC
	public bool get_IsArray() { }

	// RVA: 0x1DD81BC Offset: 0x1DD81BC VA: 0x1DD81BC
	public bool get_IsBoolean() { }

	// RVA: 0x1DD81CC Offset: 0x1DD81CC VA: 0x1DD81CC
	public bool get_IsDouble() { }

	// RVA: 0x1DD81DC Offset: 0x1DD81DC VA: 0x1DD81DC
	public bool get_IsInt() { }

	// RVA: 0x1DD81EC Offset: 0x1DD81EC VA: 0x1DD81EC
	public bool get_IsLong() { }

	// RVA: 0x1DD81FC Offset: 0x1DD81FC VA: 0x1DD81FC
	public bool get_IsObject() { }

	// RVA: 0x1DD820C Offset: 0x1DD820C VA: 0x1DD820C
	public bool get_IsString() { }

	// RVA: 0x1DD821C Offset: 0x1DD821C VA: 0x1DD821C Slot: 37
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x1DD8220 Offset: 0x1DD8220 VA: 0x1DD8220 Slot: 39
	private bool System.Collections.ICollection.get_IsSynchronized() { }

	// RVA: 0x1DD82FC Offset: 0x1DD82FC VA: 0x1DD82FC Slot: 38
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x1DD83D8 Offset: 0x1DD83D8 VA: 0x1DD83D8 Slot: 54
	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	// RVA: 0x1DD8640 Offset: 0x1DD8640 VA: 0x1DD8640 Slot: 53
	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	// RVA: 0x1DD871C Offset: 0x1DD871C VA: 0x1DD871C Slot: 48
	private ICollection System.Collections.IDictionary.get_Keys() { }

	// RVA: 0x1DD8B28 Offset: 0x1DD8B28 VA: 0x1DD8B28 Slot: 49
	private ICollection System.Collections.IDictionary.get_Values() { }

	// RVA: 0x1DD8F34 Offset: 0x1DD8F34 VA: 0x1DD8F34 Slot: 4
	private bool LitJson.IJsonWrapper.get_IsArray() { }

	// RVA: 0x1DD8F44 Offset: 0x1DD8F44 VA: 0x1DD8F44 Slot: 5
	private bool LitJson.IJsonWrapper.get_IsBoolean() { }

	// RVA: 0x1DD8F54 Offset: 0x1DD8F54 VA: 0x1DD8F54 Slot: 6
	private bool LitJson.IJsonWrapper.get_IsDouble() { }

	// RVA: 0x1DD8F64 Offset: 0x1DD8F64 VA: 0x1DD8F64 Slot: 7
	private bool LitJson.IJsonWrapper.get_IsInt() { }

	// RVA: 0x1DD8F74 Offset: 0x1DD8F74 VA: 0x1DD8F74 Slot: 8
	private bool LitJson.IJsonWrapper.get_IsLong() { }

	// RVA: 0x1DD8F84 Offset: 0x1DD8F84 VA: 0x1DD8F84 Slot: 9
	private bool LitJson.IJsonWrapper.get_IsObject() { }

	// RVA: 0x1DD8F94 Offset: 0x1DD8F94 VA: 0x1DD8F94 Slot: 10
	private bool LitJson.IJsonWrapper.get_IsString() { }

	// RVA: 0x1DD8FA4 Offset: 0x1DD8FA4 VA: 0x1DD8FA4 Slot: 31
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x1DD91B0 Offset: 0x1DD91B0 VA: 0x1DD91B0 Slot: 30
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x1DD928C Offset: 0x1DD928C VA: 0x1DD928C Slot: 46
	private object System.Collections.IDictionary.get_Item(object key) { }

	// RVA: 0x1DD9358 Offset: 0x1DD9358 VA: 0x1DD9358 Slot: 47
	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	// RVA: 0x1DD9944 Offset: 0x1DD9944 VA: 0x1DD9944 Slot: 41
	private object System.Collections.Specialized.IOrderedDictionary.get_Item(int idx) { }

	// RVA: 0x1DD9A20 Offset: 0x1DD9A20 VA: 0x1DD9A20 Slot: 42
	private void System.Collections.Specialized.IOrderedDictionary.set_Item(int idx, object value) { }

	// RVA: 0x1DD9CFC Offset: 0x1DD9CFC VA: 0x1DD9CFC Slot: 25
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x1DD9DC8 Offset: 0x1DD9DC8 VA: 0x1DD9DC8 Slot: 26
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x1DDA154 Offset: 0x1DDA154 VA: 0x1DDA154
	public bool ContainsKey(string key) { }

	// RVA: 0x1DDA220 Offset: 0x1DDA220 VA: 0x1DDA220
	public bool TryGetValue(string key, out JsonData value) { }

	// RVA: 0x1DDA2FC Offset: 0x1DDA2FC VA: 0x1DDA2FC
	public JsonData get_Item(string prop_name) { }

	// RVA: 0x1DD952C Offset: 0x1DD952C VA: 0x1DD952C
	public void set_Item(string prop_name, JsonData value) { }

	// RVA: 0x1DDA3C4 Offset: 0x1DDA3C4 VA: 0x1DDA3C4
	public JsonData get_Item(int index) { }

	// RVA: 0x1DD9E70 Offset: 0x1DD9E70 VA: 0x1DD9E70
	public void set_Item(int index, JsonData value) { }

	// RVA: 0x1DDA53C Offset: 0x1DDA53C VA: 0x1DDA53C
	public void .ctor() { }

	// RVA: 0x1DDA544 Offset: 0x1DDA544 VA: 0x1DDA544
	public void .ctor(bool boolean) { }

	// RVA: 0x1DDA578 Offset: 0x1DDA578 VA: 0x1DDA578
	public void .ctor(double number) { }

	// RVA: 0x1DDA5B4 Offset: 0x1DDA5B4 VA: 0x1DDA5B4
	public void .ctor(int number) { }

	// RVA: 0x1DDA5E8 Offset: 0x1DDA5E8 VA: 0x1DDA5E8
	public void .ctor(long number) { }

	// RVA: 0x1DDA61C Offset: 0x1DDA61C VA: 0x1DDA61C
	public void .ctor(object obj) { }

	// RVA: 0x1DDA878 Offset: 0x1DDA878 VA: 0x1DDA878
	public void .ctor(string str) { }

	// RVA: 0x1DDA8B4 Offset: 0x1DDA8B4 VA: 0x1DDA8B4
	public static JsonData op_Implicit(bool data) { }

	// RVA: 0x1DDA924 Offset: 0x1DDA924 VA: 0x1DDA924
	public static JsonData op_Implicit(double data) { }

	// RVA: 0x1DDA994 Offset: 0x1DDA994 VA: 0x1DDA994
	public static JsonData op_Implicit(int data) { }

	// RVA: 0x1DDAA04 Offset: 0x1DDAA04 VA: 0x1DDAA04
	public static JsonData op_Implicit(long data) { }

	// RVA: 0x1DDAA74 Offset: 0x1DDAA74 VA: 0x1DDAA74
	public static JsonData op_Implicit(string data) { }

	// RVA: 0x1DDAAF0 Offset: 0x1DDAAF0 VA: 0x1DDAAF0
	public static bool op_Explicit(JsonData data) { }

	// RVA: 0x1DDAB68 Offset: 0x1DDAB68 VA: 0x1DDAB68
	public static double op_Explicit(JsonData data) { }

	// RVA: 0x1DDABE0 Offset: 0x1DDABE0 VA: 0x1DDABE0
	public static int op_Explicit(JsonData data) { }

	// RVA: 0x1DDAC58 Offset: 0x1DDAC58 VA: 0x1DDAC58
	public static long op_Explicit(JsonData data) { }

	// RVA: 0x1DDACD0 Offset: 0x1DDACD0 VA: 0x1DDACD0
	public static string op_Explicit(JsonData data) { }

	// RVA: 0x1DDAD48 Offset: 0x1DDAD48 VA: 0x1DDAD48 Slot: 36
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x1DDAE24 Offset: 0x1DDAE24 VA: 0x1DDAE24 Slot: 51
	private void System.Collections.IDictionary.Add(object key, object value) { }

	// RVA: 0x1DDB0A4 Offset: 0x1DDB0A4 VA: 0x1DDB0A4 Slot: 52
	private void System.Collections.IDictionary.Clear() { }

	// RVA: 0x1DDB20C Offset: 0x1DDB20C VA: 0x1DDB20C Slot: 50
	private bool System.Collections.IDictionary.Contains(object key) { }

	// RVA: 0x1DDB2DC Offset: 0x1DDB2DC VA: 0x1DDB2DC Slot: 55
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	// RVA: 0x1DDB3A0 Offset: 0x1DDB3A0 VA: 0x1DDB3A0 Slot: 56
	private void System.Collections.IDictionary.Remove(object key) { }

	// RVA: 0x1DDB6B0 Offset: 0x1DDB6B0 VA: 0x1DDB6B0 Slot: 40
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1DDB788 Offset: 0x1DDB788 VA: 0x1DDB788 Slot: 11
	private bool LitJson.IJsonWrapper.GetBoolean() { }

	// RVA: 0x1DDB7F0 Offset: 0x1DDB7F0 VA: 0x1DDB7F0 Slot: 12
	private double LitJson.IJsonWrapper.GetDouble() { }

	// RVA: 0x1DDB858 Offset: 0x1DDB858 VA: 0x1DDB858 Slot: 13
	private int LitJson.IJsonWrapper.GetInt() { }

	// RVA: 0x1DDB8C0 Offset: 0x1DDB8C0 VA: 0x1DDB8C0 Slot: 15
	private long LitJson.IJsonWrapper.GetLong() { }

	// RVA: 0x1DDB928 Offset: 0x1DDB928 VA: 0x1DDB928 Slot: 16
	private string LitJson.IJsonWrapper.GetString() { }

	// RVA: 0x1DDB990 Offset: 0x1DDB990 VA: 0x1DDB990 Slot: 17
	private void LitJson.IJsonWrapper.SetBoolean(bool val) { }

	// RVA: 0x1DDB9A8 Offset: 0x1DDB9A8 VA: 0x1DDB9A8 Slot: 18
	private void LitJson.IJsonWrapper.SetDouble(double val) { }

	// RVA: 0x1DDB9C0 Offset: 0x1DDB9C0 VA: 0x1DDB9C0 Slot: 19
	private void LitJson.IJsonWrapper.SetInt(int val) { }

	// RVA: 0x1DDB9D8 Offset: 0x1DDB9D8 VA: 0x1DDB9D8 Slot: 21
	private void LitJson.IJsonWrapper.SetLong(long val) { }

	// RVA: 0x1DDB9F0 Offset: 0x1DDB9F0 VA: 0x1DDB9F0 Slot: 22
	private void LitJson.IJsonWrapper.SetString(string val) { }

	// RVA: 0x1DDBA28 Offset: 0x1DDBA28 VA: 0x1DDBA28 Slot: 23
	private string LitJson.IJsonWrapper.ToJson() { }

	// RVA: 0x1DDBB1C Offset: 0x1DDBB1C VA: 0x1DDBB1C Slot: 24
	private void LitJson.IJsonWrapper.ToJson(JsonWriter writer) { }

	// RVA: 0x1DDBB84 Offset: 0x1DDBB84 VA: 0x1DDBB84 Slot: 27
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x1DDBCE4 Offset: 0x1DDBCE4 VA: 0x1DDBCE4 Slot: 29
	private void System.Collections.IList.Clear() { }

	// RVA: 0x1DDBDB8 Offset: 0x1DDBDB8 VA: 0x1DDBDB8 Slot: 28
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x1DDBE88 Offset: 0x1DDBE88 VA: 0x1DDBE88 Slot: 32
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x1DDBF58 Offset: 0x1DDBF58 VA: 0x1DDBF58 Slot: 33
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x1DDC044 Offset: 0x1DDC044 VA: 0x1DDC044 Slot: 34
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x1DDC128 Offset: 0x1DDC128 VA: 0x1DDC128 Slot: 35
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x1DDC20C Offset: 0x1DDC20C VA: 0x1DDC20C Slot: 43
	private IDictionaryEnumerator System.Collections.Specialized.IOrderedDictionary.GetEnumerator() { }

	// RVA: 0x1DDC304 Offset: 0x1DDC304 VA: 0x1DDC304 Slot: 44
	private void System.Collections.Specialized.IOrderedDictionary.Insert(int idx, object key, object value) { }

	// RVA: 0x1DDC4C8 Offset: 0x1DDC4C8 VA: 0x1DDC4C8 Slot: 45
	private void System.Collections.Specialized.IOrderedDictionary.RemoveAt(int idx) { }

	// RVA: 0x1DD80CC Offset: 0x1DD80CC VA: 0x1DD80CC
	private ICollection EnsureCollection() { }

	// RVA: 0x1DD84B4 Offset: 0x1DD84B4 VA: 0x1DD84B4
	private IDictionary EnsureDictionary() { }

	// RVA: 0x1DD9080 Offset: 0x1DD9080 VA: 0x1DD9080
	private IList EnsureList() { }

	// RVA: 0x1DD94A0 Offset: 0x1DD94A0 VA: 0x1DD94A0
	private JsonData ToJsonData(object obj) { }

	// RVA: 0x1DDC6D4 Offset: 0x1DDC6D4 VA: 0x1DDC6D4
	private static void WriteJson(IJsonWrapper obj, JsonWriter writer) { }

	// RVA: 0x1DDBB88 Offset: 0x1DDBB88 VA: 0x1DDBB88
	public int Add(object value) { }

	// RVA: 0x1DDD0B4 Offset: 0x1DDD0B4 VA: 0x1DDD0B4
	public void Clear() { }

	// RVA: 0x1DDD204 Offset: 0x1DDD204 VA: 0x1DDD204 Slot: 57
	public bool Equals(JsonData x) { }

	// RVA: 0x1DDD3DC Offset: 0x1DDD3DC VA: 0x1DDD3DC Slot: 14
	public JsonType GetJsonType() { }

	// RVA: 0x1DDD3E4 Offset: 0x1DDD3E4 VA: 0x1DDD3E4 Slot: 20
	public void SetJsonType(JsonType type) { }

	// RVA: 0x1DDBA2C Offset: 0x1DDBA2C VA: 0x1DDBA2C
	public string ToJson() { }

	// RVA: 0x1DDBB50 Offset: 0x1DDBB50 VA: 0x1DDBB50
	public void ToJson(JsonWriter writer) { }

	// RVA: 0x1DDD5F8 Offset: 0x1DDD5F8 VA: 0x1DDD5F8 Slot: 3
	public override string ToString() { }
}
