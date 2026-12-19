// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class ObjectReader // TypeDefIndex: 40814
{

	// Fields
	internal Stream m_stream; // 0x10
	internal ISurrogateSelector m_surrogates; // 0x18
	internal StreamingContext m_context; // 0x20
	internal ObjectManager m_objectManager; // 0x30
	internal InternalFE formatterEnums; // 0x38
	internal SerializationBinder m_binder; // 0x40
	internal long topId; // 0x48
	internal bool bSimpleAssembly; // 0x50
	internal object handlerObject; // 0x58
	internal object m_topObject; // 0x60
	internal Header[] headers; // 0x68
	internal HeaderHandler handler; // 0x70
	internal SerObjectInfoInit serObjectInfoInit; // 0x78
	internal IFormatterConverter m_formatterConverter; // 0x80
	internal SerStack stack; // 0x88
	private SerStack valueFixupStack; // 0x90
	internal object[] crossAppDomainArray; // 0x98
	private bool bFullDeserialization; // 0xA0
	private bool bOldFormatDetected; // 0xA1
	private IntSizedArray valTypeObjectIdTable; // 0xA8
	private NameCache typeCache; // 0xB0
	private string previousAssemblyString; // 0xB8
	private string previousName; // 0xC0
	private Type previousType; // 0xC8

	// Properties
	private SerStack ValueFixupStack { get; }
	internal object TopObject { get; set; }

	// Methods

	// RVA: 0x8A48EBC Offset: 0x8A48EBC VA: 0x8A48EBC
	private SerStack get_ValueFixupStack() { }

	// RVA: 0x8A48F5C Offset: 0x8A48F5C VA: 0x8A48F5C
	internal object get_TopObject() { }

	// RVA: 0x8A48F64 Offset: 0x8A48F64 VA: 0x8A48F64
	internal void set_TopObject(object value) { }

	// RVA: 0x8A431E4 Offset: 0x8A431E4 VA: 0x8A431E4
	internal void .ctor(Stream stream, ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder) { }

	// RVA: 0x8A43348 Offset: 0x8A43348 VA: 0x8A43348
	internal object Deserialize(HeaderHandler handler, __BinaryParser serParser, bool fCheck) { }

	// RVA: 0x8A48FAC Offset: 0x8A48FAC VA: 0x8A48FAC
	private bool HasSurrogate(Type t) { }

	// RVA: 0x8A490B4 Offset: 0x8A490B4 VA: 0x8A490B4
	private void CheckSerializable(Type t) { }

	// RVA: 0x8A491DC Offset: 0x8A491DC VA: 0x8A491DC
	private void InitFullDeserialization() { }

	// RVA: 0x8A4937C Offset: 0x8A4937C VA: 0x8A4937C
	internal object CrossAppDomainArray(int index) { }

	// RVA: 0x8A3FFF4 Offset: 0x8A3FFF4 VA: 0x8A3FFF4
	internal ReadObjectInfo CreateReadObjectInfo(Type objectType) { }

	// RVA: 0x8A40928 Offset: 0x8A40928 VA: 0x8A40928
	internal ReadObjectInfo CreateReadObjectInfo(Type objectType, string[] memberNames, Type[] memberTypes) { }

	// RVA: 0x8A493B0 Offset: 0x8A493B0 VA: 0x8A493B0
	internal void Parse(ParseRecord pr) { }

	// RVA: 0x8A4A430 Offset: 0x8A4A430 VA: 0x8A4A430
	private void ParseError(ParseRecord processing, ParseRecord onStack) { }

	// RVA: 0x8A49520 Offset: 0x8A49520 VA: 0x8A49520
	private void ParseSerializedStreamHeader(ParseRecord pr) { }

	// RVA: 0x8A4953C Offset: 0x8A4953C VA: 0x8A4953C
	private void ParseSerializedStreamHeaderEnd(ParseRecord pr) { }

	// RVA: 0x8A49558 Offset: 0x8A49558 VA: 0x8A49558
	private void ParseObject(ParseRecord pr) { }

	// RVA: 0x8A49920 Offset: 0x8A49920 VA: 0x8A49920
	private void ParseObjectEnd(ParseRecord pr) { }

	// RVA: 0x8A4A6AC Offset: 0x8A4A6AC VA: 0x8A4A6AC
	private void ParseArray(ParseRecord pr) { }

	// RVA: 0x8A4AE94 Offset: 0x8A4AE94 VA: 0x8A4AE94
	private void NextRectangleMap(ParseRecord pr) { }

	// RVA: 0x8A4AF64 Offset: 0x8A4AF64 VA: 0x8A4AF64
	private void ParseArrayMember(ParseRecord pr) { }

	// RVA: 0x8A4B830 Offset: 0x8A4B830 VA: 0x8A4B830
	private void ParseArrayMemberEnd(ParseRecord pr) { }

	// RVA: 0x8A49CA8 Offset: 0x8A49CA8 VA: 0x8A49CA8
	private void ParseMember(ParseRecord pr) { }

	// RVA: 0x8A4A358 Offset: 0x8A4A358 VA: 0x8A4A358
	private void ParseMemberEnd(ParseRecord pr) { }

	// RVA: 0x8A4B7F4 Offset: 0x8A4B7F4 VA: 0x8A4B7F4
	private void ParseString(ParseRecord pr, ParseRecord parentPr) { }

	// RVA: 0x8A4AE8C Offset: 0x8A4AE8C VA: 0x8A4AE8C
	private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr) { }

	// RVA: 0x8A4B854 Offset: 0x8A4B854 VA: 0x8A4B854
	private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr, bool bIsString) { }

	// RVA: 0x8A4B998 Offset: 0x8A4B998 VA: 0x8A4B998
	internal long GetId(long objectId) { }

	// RVA: 0x8A4BADC Offset: 0x8A4BADC VA: 0x8A4BADC
	internal Type Bind(string assemblyString, string typeString) { }

	// RVA: 0x8A4BB50 Offset: 0x8A4BB50 VA: 0x8A4BB50
	internal Type FastBindToType(string assemblyName, string typeName) { }

	// RVA: 0x8A4BEB0 Offset: 0x8A4BEB0 VA: 0x8A4BEB0
	private static Assembly ResolveSimpleAssemblyName(AssemblyName assemblyName) { }

	// RVA: 0x8A4BF1C Offset: 0x8A4BF1C VA: 0x8A4BF1C
	private static void GetSimplyNamedTypeFromAssembly(Assembly assm, string typeName, ref Type type) { }

	// RVA: 0x8A3CD5C Offset: 0x8A3CD5C VA: 0x8A3CD5C
	internal Type GetType(BinaryAssemblyInfo assemblyInfo, string name) { }

	// RVA: 0x8A4C18C Offset: 0x8A4C18C VA: 0x8A4C18C
	private static void CheckTypeForwardedTo(Assembly sourceAssembly, Assembly destAssembly, Type resolvedType) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class TypeNAssembly // TypeDefIndex: 40812
{

	// Fields
	public Type type; // 0x10
	public string assemblyName; // 0x18

	// Methods

	// RVA: 0x8A4C2F8 Offset: 0x8A4C2F8 VA: 0x8A4C2F8
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class TopLevelAssemblyTypeResolver // TypeDefIndex: 40813
{

	// Fields
	private Assembly m_topLevelAssembly; // 0x10

	// Methods

	// RVA: 0x8A4C300 Offset: 0x8A4C300 VA: 0x8A4C300
	public void .ctor(Assembly topLevelAssembly) { }

	// RVA: 0x8A4C334 Offset: 0x8A4C334 VA: 0x8A4C334
	public Type ResolveType(Assembly assembly, string simpleTypeName, bool ignoreCase) { }
}
