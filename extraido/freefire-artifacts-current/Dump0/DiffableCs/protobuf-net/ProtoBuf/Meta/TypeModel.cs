// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
public abstract class TypeModel // TypeDefIndex: 43560
{

	// Fields
	private static readonly Type ilist; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private TypeFormatEventHandler DynamicTypeFormatting; // 0x10
	private bool forwardsOnly; // 0x18

	// Properties
	public bool ForwardsOnly { get; }

	// Methods

	// RVA: 0x8C55BC8 Offset: 0x8C55BC8 VA: 0x8C55BC8 Slot: 4
	protected internal virtual bool SerializeDateTimeKind() { }

	// RVA: 0x8C53C68 Offset: 0x8C53C68 VA: 0x8C53C68
	protected internal Type MapType(Type type) { }

	// RVA: 0x8C55BD0 Offset: 0x8C55BD0 VA: 0x8C55BD0 Slot: 5
	protected internal virtual Type MapType(Type type, bool demand) { }

	// RVA: 0x8C55BD8 Offset: 0x8C55BD8 VA: 0x8C55BD8
	private WireType GetWireType(ProtoTypeCode code, DataFormat format, ref Type type, out int modelKey) { }

	// RVA: 0x8C55ECC Offset: 0x8C55ECC VA: 0x8C55ECC
	internal bool TrySerializeAuxiliaryType(ProtoWriter writer, Type type, DataFormat format, int tag, object value, bool isInsideList, object parentList) { }

	// RVA: 0x8C56B68 Offset: 0x8C56B68 VA: 0x8C56B68
	private void SerializeCore(ProtoWriter writer, object value) { }

	// RVA: 0x8C56CB0 Offset: 0x8C56CB0 VA: 0x8C56CB0
	public void Serialize(Stream dest, object value) { }

	// RVA: 0x8C56CB8 Offset: 0x8C56CB8 VA: 0x8C56CB8
	public void Serialize(Stream dest, object value, SerializationContext context) { }

	// RVA: 0x8C56E74 Offset: 0x8C56E74 VA: 0x8C56E74
	public object DeserializeWithLengthPrefix(Stream source, object value, Type type, PrefixStyle style, int fieldNumber) { }

	// RVA: 0x8C56EA4 Offset: 0x8C56EA4 VA: 0x8C56EA4
	public object DeserializeWithLengthPrefix(Stream source, object value, Type type, PrefixStyle style, int expectedField, Serializer.TypeResolver resolver, out long bytesRead) { }

	// RVA: 0x8C56EC8 Offset: 0x8C56EC8 VA: 0x8C56EC8
	private object DeserializeWithLengthPrefix(Stream source, object value, Type type, PrefixStyle style, int expectedField, Serializer.TypeResolver resolver, out long bytesRead, out bool haveObject, SerializationContext context) { }

	// RVA: 0x8C57E64 Offset: 0x8C57E64 VA: 0x8C57E64
	public object Deserialize(Stream source, object value, Type type) { }

	// RVA: 0x8C58018 Offset: 0x8C58018 VA: 0x8C58018
	public object DeserializeIMessage(Stream source, object value, Type type) { }

	// RVA: 0x8C57E6C Offset: 0x8C57E6C VA: 0x8C57E6C
	public object Deserialize(Stream source, object value, Type type, SerializationContext context) { }

	// RVA: 0x8C58388 Offset: 0x8C58388 VA: 0x8C58388
	private bool PrepareDeserialize(object value, ref Type type) { }

	// RVA: 0x8C584DC Offset: 0x8C584DC VA: 0x8C584DC
	private object DeserializeCore(ProtoReader reader, Type type, object value, bool noAutoCreate) { }

	// RVA: 0x8C58600 Offset: 0x8C58600 VA: 0x8C58600
	internal static MethodInfo ResolveListAdd(TypeModel model, Type listType, Type itemType, out bool isList) { }

	// RVA: 0x8C53CA4 Offset: 0x8C53CA4 VA: 0x8C53CA4
	internal static Type GetListItemType(TypeModel model, Type listType) { }

	// RVA: 0x8C58C68 Offset: 0x8C58C68 VA: 0x8C58C68
	private static void TestEnumerableListPatterns(TypeModel model, BasicList candidates, Type iType) { }

	// RVA: 0x8C58E84 Offset: 0x8C58E84 VA: 0x8C58E84
	private static bool CheckDictionaryAccessors(TypeModel model, Type pair, Type value) { }

	// RVA: 0x8C58FE0 Offset: 0x8C58FE0 VA: 0x8C58FE0
	private bool TryDeserializeList(TypeModel model, ProtoReader reader, DataFormat format, int tag, Type listType, Type itemType, ref object value) { }

	// RVA: 0x8C5944C Offset: 0x8C5944C VA: 0x8C5944C
	private static object CreateListInstance(Type listType, Type itemType) { }

	// RVA: 0x8C573B4 Offset: 0x8C573B4 VA: 0x8C573B4
	internal bool TryDeserializeAuxiliaryType(ProtoReader reader, DataFormat format, int tag, Type type, ref object value, bool skipOtherFields, bool asListItem, bool autoCreate, bool insideList, object parentListOrType) { }

	// RVA: 0x8C50ECC Offset: 0x8C50ECC VA: 0x8C50ECC
	protected internal static Type ResolveProxies(Type type) { }

	// RVA: 0x8C55DDC Offset: 0x8C55DDC VA: 0x8C55DDC
	protected internal int GetKey(ref Type type) { }

	//  Slot: 6
	protected abstract int GetKeyImpl(Type type);

	//  Slot: 7
	protected internal abstract void Serialize(int key, object value, ProtoWriter dest);

	//  Slot: 8
	protected internal abstract object Deserialize(int key, object value, ProtoReader source);

	// RVA: 0x8C597F0 Offset: 0x8C597F0 VA: 0x8C597F0
	public object DeepClone(object value) { }

	// RVA: 0x8C5A1F8 Offset: 0x8C5A1F8 VA: 0x8C5A1F8
	protected internal static void ThrowUnexpectedSubtype(Type expected, Type actual) { }

	// RVA: 0x8C52108 Offset: 0x8C52108 VA: 0x8C52108
	protected internal static void ThrowUnexpectedType(Type type) { }

	// RVA: 0x8C54594 Offset: 0x8C54594 VA: 0x8C54594
	internal static Exception CreateNestedListsNotSupported(Type type) { }

	// RVA: 0x8C5A2F0 Offset: 0x8C5A2F0 VA: 0x8C5A2F0
	public static void ThrowCannotCreateInstance(Type type) { }

	// RVA: 0x8C5A390 Offset: 0x8C5A390 VA: 0x8C5A390
	internal static string SerializeType(TypeModel model, Type type) { }

	// RVA: 0x8C5A498 Offset: 0x8C5A498 VA: 0x8C5A498
	internal static Type DeserializeType(TypeModel model, string value) { }

	// RVA: 0x8C5A598 Offset: 0x8C5A598 VA: 0x8C5A598
	public bool get_ForwardsOnly() { }

	// RVA: 0x8C5A5A0 Offset: 0x8C5A5A0 VA: 0x8C5A5A0 Slot: 9
	internal virtual Type GetType(string fullName, Assembly context) { }

	// RVA: 0x8C5A62C Offset: 0x8C5A62C VA: 0x8C5A62C
	internal static Type ResolveKnownType(string name, TypeModel model, Assembly assembly) { }

	// RVA: 0x8C5008C Offset: 0x8C5008C VA: 0x8C5008C
	protected void .ctor() { }

	// RVA: 0x8C5A8D8 Offset: 0x8C5A8D8 VA: 0x8C5A8D8
	private static void .cctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
protected internal enum CallbackType // TypeDefIndex: 43559
{

	// Fields
	public int value__; // 0x0
	public const TypeModel.CallbackType BeforeSerialize = 0;
	public const TypeModel.CallbackType AfterSerialize = 1;
	public const TypeModel.CallbackType BeforeDeserialize = 2;
	public const TypeModel.CallbackType AfterDeserialize = 3;
}
