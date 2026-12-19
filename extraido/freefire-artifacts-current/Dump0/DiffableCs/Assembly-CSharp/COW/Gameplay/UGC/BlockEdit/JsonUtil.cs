// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public static class JsonUtil // TypeDefIndex: 33708
{

	// Fields
	public static string LogTitle; // 0x0
	public static string ReadError; // 0x8
	public static string WriteError; // 0x10

	// Methods

	// RVA: 0x5A31050 Offset: 0x5A31050 VA: 0x5A31050
	public static void LogErrorMissingField(JsonData jsonData, string fieldName) { }

	// RVA: 0x5A31270 Offset: 0x5A31270 VA: 0x5A31270
	public static void LogErrorWrongType(JsonData jsonData, string fieldName, JsonType type) { }

	// RVA: 0x5A31558 Offset: 0x5A31558 VA: 0x5A31558
	public static void LogErrorDataIsNull() { }

	// RVA: 0x5A316E0 Offset: 0x5A316E0 VA: 0x5A316E0
	public static void LogErrorValueIsNull() { }

	// RVA: 0x5A31868 Offset: 0x5A31868 VA: 0x5A31868
	public static void LogErrorCastEnumFailed(JsonData jsonData, string enumName, int value) { }

	// RVA: 0x5A2E70C Offset: 0x5A2E70C VA: 0x5A2E70C
	public static JsonData CheckData(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A1DF20 Offset: 0x5A1DF20 VA: 0x5A1DF20
	public static bool BuildBool(ref bool value, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A1DDC8 Offset: 0x5A1DDC8 VA: 0x5A1DDC8
	public static bool BuildInt(ref long value, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A31ABC Offset: 0x5A31ABC VA: 0x5A31ABC
	public static bool BuildFloat(ref float value, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A1D914 Offset: 0x5A1D914 VA: 0x5A1D914
	public static string BuildString(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A2E614 Offset: 0x5A2E614 VA: 0x5A2E614
	public static JsonData BuildObject(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A1E97C Offset: 0x5A1E97C VA: 0x5A1E97C
	public static JsonData BuildArray(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A31C1C Offset: 0x5A31C1C VA: 0x5A31C1C
	public static bool BuildVector3(ref Vector3 value, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A1DA50 Offset: 0x5A1DA50 VA: 0x5A1DA50
	public static bool BuildTypeInfo(ref TypeInfo value, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A31F80 Offset: 0x5A31F80 VA: 0x5A31F80
	public static bool BuildFuncType(ref int value, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A22B08 Offset: 0x5A22B08 VA: 0x5A22B08
	public static bool BuildEventType(ref int value, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x5A320A0 Offset: 0x5A320A0 VA: 0x5A320A0
	public static bool CheckWriterAndKey(JsonWriter jsonWriter, string key) { }

	// RVA: 0x5A323A4 Offset: 0x5A323A4 VA: 0x5A323A4
	public static bool WriteBool(JsonWriter jsonWriter, string key, bool value) { }

	// RVA: 0x5A324AC Offset: 0x5A324AC VA: 0x5A324AC
	public static bool WriteInt(JsonWriter jsonWriter, string key, long value) { }

	// RVA: 0x5A325B4 Offset: 0x5A325B4 VA: 0x5A325B4
	public static bool WriteFloat(JsonWriter jsonWriter, string key, float value) { }

	// RVA: 0x5A326CC Offset: 0x5A326CC VA: 0x5A326CC
	public static bool WriteString(JsonWriter jsonWriter, string key, string value, bool ignoreIfNull = false) { }

	// RVA: 0x5A32814 Offset: 0x5A32814 VA: 0x5A32814
	public static bool WriteVector3(JsonWriter jsonWriter, string key, Vector3 value) { }

	// RVA: 0x5A32984 Offset: 0x5A32984 VA: 0x5A32984
	public static bool WriteTypeInfo(JsonWriter jsonWriter, string key, TypeInfo typeInfo) { }

	[IDTag(0)]
	// RVA: 0x5A32AAC Offset: 0x5A32AAC VA: 0x5A32AAC
	public static void ReplaceValueRecursively(JsonData sourceJsonData, string key, Action<JsonData, string> handler) { }

	[IDTag(1)]
	// RVA: 0x5A32FF8 Offset: 0x5A32FF8 VA: 0x5A32FF8
	public static void ReplaceValueRecursively(JsonData sourceJsonData, List<string> keys, Action<JsonData, string> handler) { }

	// RVA: 0x5A33654 Offset: 0x5A33654 VA: 0x5A33654
	private static void .cctor() { }
}
