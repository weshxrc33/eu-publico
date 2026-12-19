// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class ReadObjectInfo // TypeDefIndex: 40808
{

	// Fields
	internal int objectInfoId; // 0x10
	internal static int readObjectInfoCounter; // 0x0
	internal Type objectType; // 0x18
	internal ObjectManager objectManager; // 0x20
	internal int count; // 0x28
	internal bool isSi; // 0x2C
	internal bool isNamed; // 0x2D
	internal bool isTyped; // 0x2E
	internal bool bSimpleAssembly; // 0x2F
	internal SerObjectInfoCache cache; // 0x30
	internal string[] wireMemberNames; // 0x38
	internal Type[] wireMemberTypes; // 0x40
	private int lastPosition; // 0x48
	internal ISerializationSurrogate serializationSurrogate; // 0x50
	internal StreamingContext context; // 0x58
	internal List<Type> memberTypesList; // 0x68
	internal SerObjectInfoInit serObjectInfoInit; // 0x70
	internal IFormatterConverter formatterConverter; // 0x78

	// Methods

	// RVA: 0x8A47A48 Offset: 0x8A47A48 VA: 0x8A47A48
	internal void .ctor() { }

	// RVA: 0x8A47A50 Offset: 0x8A47A50 VA: 0x8A47A50
	internal void ObjectEnd() { }

	// RVA: 0x8A40B64 Offset: 0x8A40B64 VA: 0x8A40B64
	internal void PrepareForReuse() { }

	// RVA: 0x8A47A54 Offset: 0x8A47A54 VA: 0x8A47A54
	internal static ReadObjectInfo Create(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x8A47BEC Offset: 0x8A47BEC VA: 0x8A47BEC
	internal void Init(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x8A47F3C Offset: 0x8A47F3C VA: 0x8A47F3C
	internal static ReadObjectInfo Create(Type objectType, string[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x8A4802C Offset: 0x8A4802C VA: 0x8A4802C
	internal void Init(Type objectType, string[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x8A47CAC Offset: 0x8A47CAC VA: 0x8A47CAC
	private void InitReadConstructor(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context) { }

	// RVA: 0x8A481C8 Offset: 0x8A481C8 VA: 0x8A481C8
	private void InitSiRead() { }

	// RVA: 0x8A48158 Offset: 0x8A48158 VA: 0x8A48158
	private void InitNoMembers() { }

	// RVA: 0x8A48264 Offset: 0x8A48264 VA: 0x8A48264
	private void InitMemberInfo() { }

	// RVA: 0x8A4864C Offset: 0x8A4864C VA: 0x8A4864C
	internal MemberInfo GetMemberInfo(string name) { }

	// RVA: 0x8A489DC Offset: 0x8A489DC VA: 0x8A489DC
	internal Type GetType(string name) { }

	// RVA: 0x8A48B88 Offset: 0x8A48B88 VA: 0x8A48B88
	internal void AddValue(string name, object value, ref SerializationInfo si, ref object[] memberData) { }

	// RVA: 0x8A40A64 Offset: 0x8A40A64 VA: 0x8A40A64
	internal void InitDataStore(ref SerializationInfo si, ref object[] memberData) { }

	// RVA: 0x8A48C44 Offset: 0x8A48C44 VA: 0x8A48C44
	internal void RecordFixup(long objectId, string name, long idRef) { }

	// RVA: 0x8A48D14 Offset: 0x8A48D14 VA: 0x8A48D14
	internal void PopulateObjectMembers(object obj, object[] memberData) { }

	// RVA: 0x8A4887C Offset: 0x8A4887C VA: 0x8A4887C
	private int Position(string name) { }

	// RVA: 0x8A40028 Offset: 0x8A40028 VA: 0x8A40028
	internal Type[] GetMemberTypes(string[] inMemberNames, Type objectType) { }

	// RVA: 0x8A484C8 Offset: 0x8A484C8 VA: 0x8A484C8
	internal Type GetMemberType(MemberInfo objMember) { }

	// RVA: 0x8A47B78 Offset: 0x8A47B78 VA: 0x8A47B78
	private static ReadObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit) { }
}
