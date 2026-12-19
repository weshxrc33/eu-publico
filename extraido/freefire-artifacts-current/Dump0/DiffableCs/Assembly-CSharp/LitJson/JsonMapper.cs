// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public class JsonMapper // TypeDefIndex: 1326
{

	// Fields
	private static int max_nesting_depth; // 0x0
	private static IFormatProvider datetime_format; // 0x8
	private static IDictionary<Type, ExporterFunc> base_exporters_table; // 0x10
	private static IDictionary<Type, ExporterFunc> custom_exporters_table; // 0x18
	private static IDictionary<Type, IDictionary<Type, ImporterFunc>> base_importers_table; // 0x20
	private static IDictionary<Type, IDictionary<Type, ImporterFunc>> custom_importers_table; // 0x28
	private static IDictionary<Type, ArrayMetadata> array_metadata; // 0x30
	private static readonly object array_metadata_lock; // 0x38
	private static IDictionary<Type, IDictionary<Type, MethodInfo>> conv_ops; // 0x40
	private static readonly object conv_ops_lock; // 0x48
	private static IDictionary<Type, ObjectMetadata> object_metadata; // 0x50
	private static readonly object object_metadata_lock; // 0x58
	private static IDictionary<Type, IList<PropertyMetadata>> type_properties; // 0x60
	private static readonly object type_properties_lock; // 0x68
	private static JsonWriter static_writer; // 0x70
	private static readonly object static_writer_lock; // 0x78

	// Methods

	// RVA: 0x1EB7318 Offset: 0x1EB7318 VA: 0x1EB7318
	private static void .cctor() { }

	// RVA: 0x1EB98A0 Offset: 0x1EB98A0 VA: 0x1EB98A0
	private static void AddArrayMetadata(Type type) { }

	// RVA: 0x1EB9DC0 Offset: 0x1EB9DC0 VA: 0x1EB9DC0
	private static void AddObjectMetadata(Type type) { }

	// RVA: 0x1EBA5C0 Offset: 0x1EBA5C0 VA: 0x1EBA5C0
	private static void AddTypeProperties(Type type) { }

	// RVA: 0x1EBAB98 Offset: 0x1EBAB98 VA: 0x1EBAB98
	private static MethodInfo GetConvOp(Type t1, Type t2) { }

	// RVA: 0x1EBB468 Offset: 0x1EBB468 VA: 0x1EBB468
	private static object ReadValue(Type inst_type, JsonReader reader) { }

	// RVA: 0x1EBC590 Offset: 0x1EBC590 VA: 0x1EBC590
	private static IJsonWrapper ReadValue(WrapperFactory factory, JsonReader reader) { }

	// RVA: 0x1EBD1A8 Offset: 0x1EBD1A8 VA: 0x1EBD1A8
	private static void ReadSkip(JsonReader reader) { }

	// RVA: 0x1EB77D4 Offset: 0x1EB77D4 VA: 0x1EB77D4
	private static void RegisterBaseExporters() { }

	// RVA: 0x1EB87B4 Offset: 0x1EB87B4 VA: 0x1EB87B4
	private static void RegisterBaseImporters() { }

	// RVA: 0x1EBD428 Offset: 0x1EBD428 VA: 0x1EBD428
	private static void RegisterImporter(IDictionary<Type, IDictionary<Type, ImporterFunc>> table, Type json_type, Type value_type, ImporterFunc importer) { }

	// RVA: 0x1EBD6E0 Offset: 0x1EBD6E0 VA: 0x1EBD6E0
	private static void WriteValue(object obj, JsonWriter writer, bool writer_is_private, int depth) { }

	// RVA: 0x1EBF3FC Offset: 0x1EBF3FC VA: 0x1EBF3FC
	private static bool CheckObjectIsDefaultValue(object value) { }

	// RVA: 0x1EBF6D4 Offset: 0x1EBF6D4 VA: 0x1EBF6D4
	public static string ToJson(object obj) { }

	// RVA: 0x1EBF978 Offset: 0x1EBF978 VA: 0x1EBF978
	public static void ToJson(object obj, JsonWriter writer) { }

	// RVA: 0x1EBF9E8 Offset: 0x1EBF9E8 VA: 0x1EBF9E8
	public static JsonData ToObject(JsonReader reader) { }

	// RVA: 0x1EBFC38 Offset: 0x1EBFC38 VA: 0x1EBFC38
	public static JsonData ToObject(TextReader reader) { }

	// RVA: 0x1EBFEB0 Offset: 0x1EBFEB0 VA: 0x1EBFEB0
	public static JsonData ToObject(string json) { }

	// RVA: 0x1EBCFEC Offset: 0x1EBCFEC VA: 0x1EBCFEC
	public static object ToObject(string json, Type inst_type) { }

	// RVA: -1 Offset: -1
	public static T ToObject<T>(JsonReader reader) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79619F4 Offset: 0x79619F4 VA: 0x79619F4
	|-JsonMapper.ToObject<object>
	|
	|-RVA: 0x7961E28 Offset: 0x7961E28 VA: 0x7961E28
	|-JsonMapper.ToObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T ToObject<T>(TextReader reader) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7962194 Offset: 0x7962194 VA: 0x7962194
	|-JsonMapper.ToObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T ToObject<T>(string json) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7961B48 Offset: 0x7961B48 VA: 0x7961B48
	|-JsonMapper.ToObject<object>
	|
	|-RVA: 0x7961CBC Offset: 0x7961CBC VA: 0x7961CBC
	|-JsonMapper.ToObject<ulong>
	|
	|-RVA: 0x7961FC8 Offset: 0x7961FC8 VA: 0x7961FC8
	|-JsonMapper.ToObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1EBD39C Offset: 0x1EBD39C VA: 0x1EBD39C
	public static IJsonWrapper ToWrapper(WrapperFactory factory, JsonReader reader) { }

	// RVA: 0x1EC00B8 Offset: 0x1EC00B8 VA: 0x1EC00B8
	public static IJsonWrapper ToWrapper(WrapperFactory factory, string json) { }

	// RVA: -1 Offset: -1
	public static void RegisterExporter<T>(ExporterFunc<T> exporter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7960EC0 Offset: 0x7960EC0 VA: 0x7960EC0
	|-JsonMapper.RegisterExporter<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> importer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7961148 Offset: 0x7961148 VA: 0x7961148
	|-JsonMapper.RegisterImporter<double, float>
	|
	|-RVA: 0x796136C Offset: 0x796136C VA: 0x796136C
	|-JsonMapper.RegisterImporter<object, object>
	|
	|-RVA: 0x7961590 Offset: 0x7961590 VA: 0x7961590
	|-JsonMapper.RegisterImporter<object, Vector3>
	|
	|-RVA: 0x79617B4 Offset: 0x79617B4 VA: 0x79617B4
	|-JsonMapper.RegisterImporter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1EC020C Offset: 0x1EC020C VA: 0x1EC020C
	public static void UnregisterExporters() { }

	// RVA: 0x1EC031C Offset: 0x1EC031C VA: 0x1EC031C
	public static void UnregisterImporters() { }

	// RVA: 0x1EC042C Offset: 0x1EC042C VA: 0x1EC042C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 1322
{

	// Fields
	public static readonly JsonMapper.<>c <>9; // 0x0
	public static WrapperFactory <>9__23_0; // 0x8
	public static ExporterFunc <>9__24_0; // 0x10
	public static ExporterFunc <>9__24_1; // 0x18
	public static ExporterFunc <>9__24_2; // 0x20
	public static ExporterFunc <>9__24_3; // 0x28
	public static ExporterFunc <>9__24_4; // 0x30
	public static ExporterFunc <>9__24_5; // 0x38
	public static ExporterFunc <>9__24_6; // 0x40
	public static ExporterFunc <>9__24_7; // 0x48
	public static ExporterFunc <>9__24_8; // 0x50
	public static ExporterFunc <>9__24_9; // 0x58
	public static ImporterFunc <>9__25_0; // 0x60
	public static ImporterFunc <>9__25_1; // 0x68
	public static ImporterFunc <>9__25_2; // 0x70
	public static ImporterFunc <>9__25_3; // 0x78
	public static ImporterFunc <>9__25_4; // 0x80
	public static ImporterFunc <>9__25_5; // 0x88
	public static ImporterFunc <>9__25_6; // 0x90
	public static ImporterFunc <>9__25_7; // 0x98
	public static ImporterFunc <>9__25_8; // 0xA0
	public static ImporterFunc <>9__25_9; // 0xA8
	public static ImporterFunc <>9__25_10; // 0xB0
	public static ImporterFunc <>9__25_11; // 0xB8
	public static ImporterFunc <>9__25_12; // 0xC0
	public static ImporterFunc <>9__25_13; // 0xC8
	public static ImporterFunc <>9__25_14; // 0xD0
	public static WrapperFactory <>9__31_0; // 0xD8
	public static WrapperFactory <>9__32_0; // 0xE0
	public static WrapperFactory <>9__33_0; // 0xE8

	// Methods

	// RVA: 0x1EC0434 Offset: 0x1EC0434 VA: 0x1EC0434
	private static void .cctor() { }

	// RVA: 0x1EC0498 Offset: 0x1EC0498 VA: 0x1EC0498
	public void .ctor() { }

	// RVA: 0x1EC04A0 Offset: 0x1EC04A0 VA: 0x1EC04A0
	internal IJsonWrapper <ReadSkip>b__23_0() { }

	// RVA: 0x1EC0500 Offset: 0x1EC0500 VA: 0x1EC0500
	internal void <RegisterBaseExporters>b__24_0(object obj, JsonWriter writer) { }

	// RVA: 0x1EC05CC Offset: 0x1EC05CC VA: 0x1EC05CC
	internal void <RegisterBaseExporters>b__24_1(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0698 Offset: 0x1EC0698 VA: 0x1EC0698
	internal void <RegisterBaseExporters>b__24_2(object obj, JsonWriter writer) { }

	// RVA: 0x1EC07B4 Offset: 0x1EC07B4 VA: 0x1EC07B4
	internal void <RegisterBaseExporters>b__24_3(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0938 Offset: 0x1EC0938 VA: 0x1EC0938
	internal void <RegisterBaseExporters>b__24_4(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0A04 Offset: 0x1EC0A04 VA: 0x1EC0A04
	internal void <RegisterBaseExporters>b__24_5(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0AD0 Offset: 0x1EC0AD0 VA: 0x1EC0AD0
	internal void <RegisterBaseExporters>b__24_6(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0B9C Offset: 0x1EC0B9C VA: 0x1EC0B9C
	internal void <RegisterBaseExporters>b__24_7(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0C68 Offset: 0x1EC0C68 VA: 0x1EC0C68
	internal void <RegisterBaseExporters>b__24_8(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0CF0 Offset: 0x1EC0CF0 VA: 0x1EC0CF0
	internal void <RegisterBaseExporters>b__24_9(object obj, JsonWriter writer) { }

	// RVA: 0x1EC0DB8 Offset: 0x1EC0DB8 VA: 0x1EC0DB8
	internal object <RegisterBaseImporters>b__25_0(object input) { }

	// RVA: 0x1EC0EA0 Offset: 0x1EC0EA0 VA: 0x1EC0EA0
	internal object <RegisterBaseImporters>b__25_1(object input) { }

	// RVA: 0x1EC0F88 Offset: 0x1EC0F88 VA: 0x1EC0F88
	internal object <RegisterBaseImporters>b__25_2(object input) { }

	// RVA: 0x1EC1070 Offset: 0x1EC1070 VA: 0x1EC1070
	internal object <RegisterBaseImporters>b__25_3(object input) { }

	// RVA: 0x1EC1158 Offset: 0x1EC1158 VA: 0x1EC1158
	internal object <RegisterBaseImporters>b__25_4(object input) { }

	// RVA: 0x1EC1240 Offset: 0x1EC1240 VA: 0x1EC1240
	internal object <RegisterBaseImporters>b__25_5(object input) { }

	// RVA: 0x1EC1328 Offset: 0x1EC1328 VA: 0x1EC1328
	internal object <RegisterBaseImporters>b__25_6(object input) { }

	// RVA: 0x1EC1410 Offset: 0x1EC1410 VA: 0x1EC1410
	internal object <RegisterBaseImporters>b__25_7(object input) { }

	// RVA: 0x1EC14F8 Offset: 0x1EC14F8 VA: 0x1EC14F8
	internal object <RegisterBaseImporters>b__25_8(object input) { }

	// RVA: 0x1EC15E0 Offset: 0x1EC15E0 VA: 0x1EC15E0
	internal object <RegisterBaseImporters>b__25_9(object input) { }

	// RVA: 0x1EC16F4 Offset: 0x1EC16F4 VA: 0x1EC16F4
	internal object <RegisterBaseImporters>b__25_10(object input) { }

	// RVA: 0x1EC17DC Offset: 0x1EC17DC VA: 0x1EC17DC
	internal object <RegisterBaseImporters>b__25_11(object input) { }

	// RVA: 0x1EC18C4 Offset: 0x1EC18C4 VA: 0x1EC18C4
	internal object <RegisterBaseImporters>b__25_12(object input) { }

	// RVA: 0x1EC19AC Offset: 0x1EC19AC VA: 0x1EC19AC
	internal object <RegisterBaseImporters>b__25_13(object input) { }

	// RVA: 0x1EC1A84 Offset: 0x1EC1A84 VA: 0x1EC1A84
	internal object <RegisterBaseImporters>b__25_14(object input) { }

	// RVA: 0x1EC1BAC Offset: 0x1EC1BAC VA: 0x1EC1BAC
	internal IJsonWrapper <ToObject>b__31_0() { }

	// RVA: 0x1EC1C04 Offset: 0x1EC1C04 VA: 0x1EC1C04
	internal IJsonWrapper <ToObject>b__32_0() { }

	// RVA: 0x1EC1C5C Offset: 0x1EC1C5C VA: 0x1EC1C5C
	internal IJsonWrapper <ToObject>b__33_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 1323
{

	// Fields
	public Type inst_type; // 0x10

	// Methods

	// RVA: 0x1EBC588 Offset: 0x1EBC588 VA: 0x1EBC588
	public void .ctor() { }

	// RVA: 0x1EC1CB4 Offset: 0x1EC1CB4 VA: 0x1EC1CB4
	internal IJsonWrapper <ReadValue>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0<T> // TypeDefIndex: 1324
{

	// Fields
	public ExporterFunc<T> exporter; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35428 Offset: 0x7B35428 VA: 0x7B35428
	|-JsonMapper.<>c__DisplayClass40_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <RegisterExporter>b__0(object obj, JsonWriter writer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35430 Offset: 0x7B35430 VA: 0x7B35430
	|-JsonMapper.<>c__DisplayClass40_0<__Il2CppFullySharedGenericType>.<RegisterExporter>b__0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0<TJson, TValue> // TypeDefIndex: 1325
{

	// Fields
	public ImporterFunc<TJson, TValue> importer; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35A58 Offset: 0x7B35A58 VA: 0x7B35A58
	|-JsonMapper.<>c__DisplayClass41_0<double, float>..ctor
	|
	|-RVA: 0x7B35B6C Offset: 0x7B35B6C VA: 0x7B35B6C
	|-JsonMapper.<>c__DisplayClass41_0<object, object>..ctor
	|
	|-RVA: 0x7B35C5C Offset: 0x7B35C5C VA: 0x7B35C5C
	|-JsonMapper.<>c__DisplayClass41_0<object, Vector3>..ctor
	|
	|-RVA: 0x7B35D88 Offset: 0x7B35D88 VA: 0x7B35D88
	|-JsonMapper.<>c__DisplayClass41_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal object <RegisterImporter>b__0(object input) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35A60 Offset: 0x7B35A60 VA: 0x7B35A60
	|-JsonMapper.<>c__DisplayClass41_0<double, float>.<RegisterImporter>b__0
	|
	|-RVA: 0x7B35B74 Offset: 0x7B35B74 VA: 0x7B35B74
	|-JsonMapper.<>c__DisplayClass41_0<object, object>.<RegisterImporter>b__0
	|
	|-RVA: 0x7B35C64 Offset: 0x7B35C64 VA: 0x7B35C64
	|-JsonMapper.<>c__DisplayClass41_0<object, Vector3>.<RegisterImporter>b__0
	|
	|-RVA: 0x7B35D90 Offset: 0x7B35D90 VA: 0x7B35D90
	|-JsonMapper.<>c__DisplayClass41_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<RegisterImporter>b__0
	*/
}
