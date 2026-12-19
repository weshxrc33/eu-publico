// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public class JsonMapper // TypeDefIndex: 1401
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

	// RVA: 0x1ED7DFC Offset: 0x1ED7DFC VA: 0x1ED7DFC
	private static void .cctor() { }

	// RVA: 0x1ED9DEC Offset: 0x1ED9DEC VA: 0x1ED9DEC
	private static void AddArrayMetadata(Type type) { }

	// RVA: 0x1EDA30C Offset: 0x1EDA30C VA: 0x1EDA30C
	private static void AddObjectMetadata(Type type) { }

	// RVA: 0x1EDAB0C Offset: 0x1EDAB0C VA: 0x1EDAB0C
	private static void AddTypeProperties(Type type) { }

	// RVA: 0x1EDB0E4 Offset: 0x1EDB0E4 VA: 0x1EDB0E4
	private static MethodInfo GetConvOp(Type t1, Type t2) { }

	// RVA: 0x1EDB9B4 Offset: 0x1EDB9B4 VA: 0x1EDB9B4
	private static object ReadValue(Type inst_type, JsonReader reader) { }

	// RVA: 0x1EDCC70 Offset: 0x1EDCC70 VA: 0x1EDCC70
	private static IJsonWrapper ReadValue(WrapperFactory factory, JsonReader reader) { }

	// RVA: 0x1EDCA7C Offset: 0x1EDCA7C VA: 0x1EDCA7C
	private static void ReadSkip(JsonReader reader) { }

	// RVA: 0x1ED81F8 Offset: 0x1ED81F8 VA: 0x1ED81F8
	private static void RegisterBaseExporters() { }

	// RVA: 0x1ED9044 Offset: 0x1ED9044 VA: 0x1ED9044
	private static void RegisterBaseImporters() { }

	// RVA: 0x1EDD2D4 Offset: 0x1EDD2D4 VA: 0x1EDD2D4
	private static void RegisterImporter(IDictionary<Type, IDictionary<Type, ImporterFunc>> table, Type json_type, Type value_type, ImporterFunc importer) { }

	// RVA: 0x1EDD58C Offset: 0x1EDD58C VA: 0x1EDD58C
	private static void WriteValue(object obj, JsonWriter writer, bool writer_is_private, int depth) { }

	// RVA: 0x1EDE554 Offset: 0x1EDE554 VA: 0x1EDE554
	public static string ToJson(object obj) { }

	// RVA: 0x1EDE700 Offset: 0x1EDE700 VA: 0x1EDE700
	public static void ToJson(object obj, JsonWriter writer) { }

	// RVA: 0x1EDE770 Offset: 0x1EDE770 VA: 0x1EDE770
	public static JsonData ToObject(JsonReader reader) { }

	// RVA: 0x1EDE9C0 Offset: 0x1EDE9C0 VA: 0x1EDE9C0
	public static JsonData ToObject(TextReader reader) { }

	// RVA: 0x1ECC920 Offset: 0x1ECC920 VA: 0x1ECC920
	public static JsonData ToObject(string json) { }

	// RVA: -1 Offset: -1
	public static T ToObject<T>(JsonReader reader) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7960988 Offset: 0x7960988 VA: 0x7960988
	|-JsonMapper.ToObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T ToObject<T>(TextReader reader) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7960CF4 Offset: 0x7960CF4 VA: 0x7960CF4
	|-JsonMapper.ToObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T ToObject<T>(string json) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7960814 Offset: 0x7960814 VA: 0x7960814
	|-JsonMapper.ToObject<object>
	|
	|-RVA: 0x7960B28 Offset: 0x7960B28 VA: 0x7960B28
	|-JsonMapper.ToObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1EDD248 Offset: 0x1EDD248 VA: 0x1EDD248
	public static IJsonWrapper ToWrapper(WrapperFactory factory, JsonReader reader) { }

	// RVA: 0x1EDEC30 Offset: 0x1EDEC30 VA: 0x1EDEC30
	public static IJsonWrapper ToWrapper(WrapperFactory factory, string json) { }

	// RVA: -1 Offset: -1
	public static void RegisterExporter<T>(ExporterFunc<T> exporter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796034C Offset: 0x796034C VA: 0x796034C
	|-JsonMapper.RegisterExporter<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> importer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79605D4 Offset: 0x79605D4 VA: 0x79605D4
	|-JsonMapper.RegisterImporter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1EDECCC Offset: 0x1EDECCC VA: 0x1EDECCC
	public static void UnregisterExporters() { }

	// RVA: 0x1EDEDDC Offset: 0x1EDEDDC VA: 0x1EDEDDC
	public static void UnregisterImporters() { }

	// RVA: 0x1EDEEEC Offset: 0x1EDEEEC VA: 0x1EDEEEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 1398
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
	public static ImporterFunc <>9__25_0; // 0x58
	public static ImporterFunc <>9__25_1; // 0x60
	public static ImporterFunc <>9__25_2; // 0x68
	public static ImporterFunc <>9__25_3; // 0x70
	public static ImporterFunc <>9__25_4; // 0x78
	public static ImporterFunc <>9__25_5; // 0x80
	public static ImporterFunc <>9__25_6; // 0x88
	public static ImporterFunc <>9__25_7; // 0x90
	public static ImporterFunc <>9__25_8; // 0x98
	public static ImporterFunc <>9__25_9; // 0xA0
	public static ImporterFunc <>9__25_10; // 0xA8
	public static ImporterFunc <>9__25_11; // 0xB0
	public static WrapperFactory <>9__30_0; // 0xB8
	public static WrapperFactory <>9__31_0; // 0xC0
	public static WrapperFactory <>9__32_0; // 0xC8

	// Methods

	// RVA: 0x1FED17C Offset: 0x1FED17C VA: 0x1FED17C
	private static void .cctor() { }

	// RVA: 0x1FED1E0 Offset: 0x1FED1E0 VA: 0x1FED1E0
	public void .ctor() { }

	// RVA: 0x1FED1E8 Offset: 0x1FED1E8 VA: 0x1FED1E8
	internal IJsonWrapper <ReadSkip>b__23_0() { }

	// RVA: 0x1FED248 Offset: 0x1FED248 VA: 0x1FED248
	internal void <RegisterBaseExporters>b__24_0(object obj, JsonWriter writer) { }

	// RVA: 0x1FED400 Offset: 0x1FED400 VA: 0x1FED400
	internal void <RegisterBaseExporters>b__24_1(object obj, JsonWriter writer) { }

	// RVA: 0x1FED568 Offset: 0x1FED568 VA: 0x1FED568
	internal void <RegisterBaseExporters>b__24_2(object obj, JsonWriter writer) { }

	// RVA: 0x1FED684 Offset: 0x1FED684 VA: 0x1FED684
	internal void <RegisterBaseExporters>b__24_3(object obj, JsonWriter writer) { }

	// RVA: 0x1FED808 Offset: 0x1FED808 VA: 0x1FED808
	internal void <RegisterBaseExporters>b__24_4(object obj, JsonWriter writer) { }

	// RVA: 0x1FED8D4 Offset: 0x1FED8D4 VA: 0x1FED8D4
	internal void <RegisterBaseExporters>b__24_5(object obj, JsonWriter writer) { }

	// RVA: 0x1FED9A0 Offset: 0x1FED9A0 VA: 0x1FED9A0
	internal void <RegisterBaseExporters>b__24_6(object obj, JsonWriter writer) { }

	// RVA: 0x1FEDA6C Offset: 0x1FEDA6C VA: 0x1FEDA6C
	internal void <RegisterBaseExporters>b__24_7(object obj, JsonWriter writer) { }

	// RVA: 0x1FEDC24 Offset: 0x1FEDC24 VA: 0x1FEDC24
	internal void <RegisterBaseExporters>b__24_8(object obj, JsonWriter writer) { }

	// RVA: 0x1FEDCAC Offset: 0x1FEDCAC VA: 0x1FEDCAC
	internal object <RegisterBaseImporters>b__25_0(object input) { }

	// RVA: 0x1FEDD94 Offset: 0x1FEDD94 VA: 0x1FEDD94
	internal object <RegisterBaseImporters>b__25_1(object input) { }

	// RVA: 0x1FEDE7C Offset: 0x1FEDE7C VA: 0x1FEDE7C
	internal object <RegisterBaseImporters>b__25_2(object input) { }

	// RVA: 0x1FEDF64 Offset: 0x1FEDF64 VA: 0x1FEDF64
	internal object <RegisterBaseImporters>b__25_3(object input) { }

	// RVA: 0x1FEE04C Offset: 0x1FEE04C VA: 0x1FEE04C
	internal object <RegisterBaseImporters>b__25_4(object input) { }

	// RVA: 0x1FEE134 Offset: 0x1FEE134 VA: 0x1FEE134
	internal object <RegisterBaseImporters>b__25_5(object input) { }

	// RVA: 0x1FEE21C Offset: 0x1FEE21C VA: 0x1FEE21C
	internal object <RegisterBaseImporters>b__25_6(object input) { }

	// RVA: 0x1FEE304 Offset: 0x1FEE304 VA: 0x1FEE304
	internal object <RegisterBaseImporters>b__25_7(object input) { }

	// RVA: 0x1FEE3EC Offset: 0x1FEE3EC VA: 0x1FEE3EC
	internal object <RegisterBaseImporters>b__25_8(object input) { }

	// RVA: 0x1FEE500 Offset: 0x1FEE500 VA: 0x1FEE500
	internal object <RegisterBaseImporters>b__25_9(object input) { }

	// RVA: 0x1FEE5E8 Offset: 0x1FEE5E8 VA: 0x1FEE5E8
	internal object <RegisterBaseImporters>b__25_10(object input) { }

	// RVA: 0x1FEE6C0 Offset: 0x1FEE6C0 VA: 0x1FEE6C0
	internal object <RegisterBaseImporters>b__25_11(object input) { }

	// RVA: 0x1FEE7E8 Offset: 0x1FEE7E8 VA: 0x1FEE7E8
	internal IJsonWrapper <ToObject>b__30_0() { }

	// RVA: 0x1FEE840 Offset: 0x1FEE840 VA: 0x1FEE840
	internal IJsonWrapper <ToObject>b__31_0() { }

	// RVA: 0x1FEE898 Offset: 0x1FEE898 VA: 0x1FEE898
	internal IJsonWrapper <ToObject>b__32_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0<T> // TypeDefIndex: 1399
{

	// Fields
	public ExporterFunc<T> exporter; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35020 Offset: 0x7B35020 VA: 0x7B35020
	|-JsonMapper.<>c__DisplayClass38_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <RegisterExporter>b__0(object obj, JsonWriter writer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35028 Offset: 0x7B35028 VA: 0x7B35028
	|-JsonMapper.<>c__DisplayClass38_0<__Il2CppFullySharedGenericType>.<RegisterExporter>b__0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0<TJson, TValue> // TypeDefIndex: 1400
{

	// Fields
	public ImporterFunc<TJson, TValue> importer; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35208 Offset: 0x7B35208 VA: 0x7B35208
	|-JsonMapper.<>c__DisplayClass39_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal object <RegisterImporter>b__0(object input) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35210 Offset: 0x7B35210 VA: 0x7B35210
	|-JsonMapper.<>c__DisplayClass39_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<RegisterImporter>b__0
	*/
}
