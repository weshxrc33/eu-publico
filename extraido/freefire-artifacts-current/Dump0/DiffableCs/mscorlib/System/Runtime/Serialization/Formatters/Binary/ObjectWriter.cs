// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class ObjectWriter // TypeDefIndex: 40815
{

	// Fields
	private Queue m_objectQueue; // 0x10
	private ObjectIDGenerator m_idGenerator; // 0x18
	private int m_currentId; // 0x20
	private ISurrogateSelector m_surrogates; // 0x28
	private StreamingContext m_context; // 0x30
	private __BinaryWriter serWriter; // 0x40
	private SerializationObjectManager m_objectManager; // 0x48
	private long topId; // 0x50
	private string topName; // 0x58
	private Header[] headers; // 0x60
	private InternalFE formatterEnums; // 0x68
	private SerializationBinder m_binder; // 0x70
	private SerObjectInfoInit serObjectInfoInit; // 0x78
	private IFormatterConverter m_formatterConverter; // 0x80
	internal object[] crossAppDomainArray; // 0x88
	private object previousObj; // 0x90
	private long previousId; // 0x98
	private Type previousType; // 0xA0
	private InternalPrimitiveTypeE previousCode; // 0xA8
	private Hashtable assemblyToIdTable; // 0xB0
	private SerStack niPool; // 0xB8

	// Properties
	internal SerializationObjectManager ObjectManager { get; }

	// Methods

	// RVA: 0x8A4C3A8 Offset: 0x8A4C3A8 VA: 0x8A4C3A8
	internal void .ctor(ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder) { }

	// RVA: 0x8A4C5DC Offset: 0x8A4C5DC VA: 0x8A4C5DC
	internal void Serialize(object graph, Header[] inHeaders, __BinaryWriter serWriter, bool fCheck) { }

	// RVA: 0x8A4D688 Offset: 0x8A4D688 VA: 0x8A4D688
	internal SerializationObjectManager get_ObjectManager() { }

	// RVA: 0x8A4D040 Offset: 0x8A4D040 VA: 0x8A4D040
	private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x8A4DF94 Offset: 0x8A4DF94 VA: 0x8A4DF94
	private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string[] memberNames, Type[] memberTypes, object[] memberData, WriteObjectInfo[] memberObjectInfos) { }

	// RVA: 0x8A4E2B0 Offset: 0x8A4E2B0 VA: 0x8A4E2B0
	private void WriteMemberSetup(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string memberName, Type memberType, object memberData, WriteObjectInfo memberObjectInfo) { }

	// RVA: 0x8A4E488 Offset: 0x8A4E488 VA: 0x8A4E488
	private void WriteMembers(NameInfo memberNameInfo, NameInfo memberTypeNameInfo, object memberData, WriteObjectInfo objectInfo, NameInfo typeNameInfo, WriteObjectInfo memberObjectInfo) { }

	// RVA: 0x8A4D690 Offset: 0x8A4D690 VA: 0x8A4D690
	private void WriteArray(WriteObjectInfo objectInfo, NameInfo memberNameInfo, WriteObjectInfo memberObjectInfo) { }

	// RVA: 0x8A4EDE0 Offset: 0x8A4EDE0 VA: 0x8A4EDE0
	private void WriteArrayMember(WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, object data) { }

	// RVA: 0x8A4F110 Offset: 0x8A4F110 VA: 0x8A4F110
	private void WriteRectangle(WriteObjectInfo objectInfo, int rank, int[] maxA, Array array, NameInfo arrayElemNameTypeInfo, int[] lowerBoundA) { }

	// RVA: 0x8A4D4D0 Offset: 0x8A4D4D0 VA: 0x8A4D4D0
	private object GetNext(out long objID) { }

	// RVA: 0x8A4CB18 Offset: 0x8A4CB18 VA: 0x8A4CB18
	private long InternalGetId(object obj, bool assignUniqueIdToValueType, Type type, out bool isNew) { }

	// RVA: 0x8A4F7E4 Offset: 0x8A4F7E4 VA: 0x8A4F7E4
	private long Schedule(object obj, bool assignUniqueIdToValueType, Type type) { }

	// RVA: 0x8A4EBD0 Offset: 0x8A4EBD0 VA: 0x8A4EBD0
	private long Schedule(object obj, bool assignUniqueIdToValueType, Type type, WriteObjectInfo objectInfo) { }

	// RVA: 0x8A4EC98 Offset: 0x8A4EC98 VA: 0x8A4EC98
	private bool WriteKnownValueClass(NameInfo memberNameInfo, NameInfo typeNameInfo, object data) { }

	// RVA: 0x8A4EC7C Offset: 0x8A4EC7C VA: 0x8A4EC7C
	private void WriteObjectRef(NameInfo nameInfo, long objectId) { }

	// RVA: 0x8A4F880 Offset: 0x8A4F880 VA: 0x8A4F880
	private void WriteString(NameInfo memberNameInfo, NameInfo typeNameInfo, object stringObject) { }

	// RVA: 0x8A4E8E4 Offset: 0x8A4E8E4 VA: 0x8A4E8E4
	private bool CheckForNull(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, object data) { }

	// RVA: 0x8A4CAF4 Offset: 0x8A4CAF4 VA: 0x8A4CAF4
	private void WriteSerializedStreamHeader(long topId, long headerId) { }

	// RVA: 0x8A4F9F8 Offset: 0x8A4F9F8 VA: 0x8A4F9F8
	private NameInfo TypeToNameInfo(Type type, WriteObjectInfo objectInfo, InternalPrimitiveTypeE code, NameInfo nameInfo) { }

	// RVA: 0x8A4E3B8 Offset: 0x8A4E3B8 VA: 0x8A4E3B8
	private NameInfo TypeToNameInfo(Type type) { }

	// RVA: 0x8A4CF04 Offset: 0x8A4CF04 VA: 0x8A4CF04
	private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo) { }

	// RVA: 0x8A4EB04 Offset: 0x8A4EB04 VA: 0x8A4EB04
	private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo, NameInfo nameInfo) { }

	// RVA: 0x8A4E9F0 Offset: 0x8A4E9F0 VA: 0x8A4E9F0
	private void TypeToNameInfo(Type type, NameInfo nameInfo) { }

	// RVA: 0x8A4E26C Offset: 0x8A4E26C VA: 0x8A4E26C
	private NameInfo MemberToNameInfo(string name) { }

	// RVA: 0x8A4DEE4 Offset: 0x8A4DEE4 VA: 0x8A4DEE4
	internal InternalPrimitiveTypeE ToCode(Type type) { }

	// RVA: 0x8A4CC30 Offset: 0x8A4CC30 VA: 0x8A4CC30
	private long GetAssemblyId(WriteObjectInfo objectInfo) { }

	// RVA: 0x8A4DEC8 Offset: 0x8A4DEC8 VA: 0x8A4DEC8
	private Type GetType(object obj) { }

	// RVA: 0x8A4FAD8 Offset: 0x8A4FAD8 VA: 0x8A4FAD8
	private NameInfo GetNameInfo() { }

	// RVA: 0x8A4DEBC Offset: 0x8A4DEBC VA: 0x8A4DEBC
	private bool CheckTypeFormat(FormatterTypeStyle test, FormatterTypeStyle want) { }

	// RVA: 0x8A4D4B8 Offset: 0x8A4D4B8 VA: 0x8A4D4B8
	private void PutNameInfo(NameInfo nameInfo) { }
}
