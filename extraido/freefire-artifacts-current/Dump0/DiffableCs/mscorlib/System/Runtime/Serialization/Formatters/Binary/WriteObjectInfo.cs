// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class WriteObjectInfo // TypeDefIndex: 40807
{

	// Fields
	internal int objectInfoId; // 0x10
	internal object obj; // 0x18
	internal Type objectType; // 0x20
	internal bool isSi; // 0x28
	internal bool isNamed; // 0x29
	internal bool isTyped; // 0x2A
	internal bool isArray; // 0x2B
	internal SerializationInfo si; // 0x30
	internal SerObjectInfoCache cache; // 0x38
	internal object[] memberData; // 0x40
	internal ISerializationSurrogate serializationSurrogate; // 0x48
	internal StreamingContext context; // 0x50
	internal SerObjectInfoInit serObjectInfoInit; // 0x60
	internal long objectId; // 0x68
	internal long assemId; // 0x70
	private string binderTypeName; // 0x78
	private string binderAssemblyString; // 0x80

	// Methods

	// RVA: 0x8A46000 Offset: 0x8A46000 VA: 0x8A46000
	internal void .ctor() { }

	// RVA: 0x8A46008 Offset: 0x8A46008 VA: 0x8A46008
	internal void ObjectEnd() { }

	// RVA: 0x8A46058 Offset: 0x8A46058 VA: 0x8A46058
	private void InternalInit() { }

	// RVA: 0x8A460E4 Offset: 0x8A460E4 VA: 0x8A460E4
	internal static WriteObjectInfo Serialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder) { }

	// RVA: 0x8A462C4 Offset: 0x8A462C4 VA: 0x8A462C4
	internal void InitSerialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder) { }

	// RVA: 0x8A472C4 Offset: 0x8A472C4 VA: 0x8A472C4
	internal static WriteObjectInfo Serialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder) { }

	// RVA: 0x8A47350 Offset: 0x8A47350 VA: 0x8A47350
	internal void InitSerialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder) { }

	// RVA: 0x8A46A00 Offset: 0x8A46A00 VA: 0x8A46A00
	private void InitSiWrite() { }

	// RVA: 0x8A46DE8 Offset: 0x8A46DE8 VA: 0x8A46DE8
	private static void CheckTypeForwardedFrom(SerObjectInfoCache cache, Type objectType, string binderAssemblyString) { }

	// RVA: 0x8A46850 Offset: 0x8A46850 VA: 0x8A46850
	private void InitNoMembers() { }

	// RVA: 0x8A46F60 Offset: 0x8A46F60 VA: 0x8A46F60
	private void InitMemberInfo() { }

	// RVA: 0x8A3BC98 Offset: 0x8A3BC98 VA: 0x8A3BC98
	internal string GetTypeFullName() { }

	// RVA: 0x8A3BC6C Offset: 0x8A3BC6C VA: 0x8A3BC6C
	internal string GetAssemblyString() { }

	// RVA: 0x8A469A8 Offset: 0x8A469A8 VA: 0x8A469A8
	private void InvokeSerializationBinder(SerializationBinder binder) { }

	// RVA: 0x8A477EC Offset: 0x8A477EC VA: 0x8A477EC
	internal Type GetMemberType(MemberInfo objMember) { }

	// RVA: 0x8A47970 Offset: 0x8A47970 VA: 0x8A47970
	internal void GetMemberInfo(out string[] outMemberNames, out Type[] outMemberTypes, out object[] outMemberData) { }

	// RVA: 0x8A46178 Offset: 0x8A46178 VA: 0x8A46178
	private static WriteObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit) { }

	// RVA: 0x8A46034 Offset: 0x8A46034 VA: 0x8A46034
	private static void PutObjectInfo(SerObjectInfoInit serObjectInfoInit, WriteObjectInfo objectInfo) { }
}
