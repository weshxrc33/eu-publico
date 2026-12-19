// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
[DefaultMember("Item")]
public class MetaType : ISerializerProxy // TypeDefIndex: 43546
{

	// Fields
	private MetaType baseType; // 0x10
	private BasicList subTypes; // 0x18
	internal static readonly Type ienumerable; // 0x0
	private CallbackSet callbacks; // 0x20
	private string name; // 0x28
	private MethodInfo factory; // 0x30
	private readonly RuntimeTypeModel model; // 0x38
	private readonly Type type; // 0x40
	private IProtoTypeSerializer serializer; // 0x48
	private Type constructType; // 0x50
	private Type surrogate; // 0x58
	private readonly BasicList fields; // 0x60
	private ushort flags; // 0x68

	// Properties
	private IProtoSerializer ProtoBuf.Serializers.ISerializerProxy.Serializer { get; }
	public MetaType BaseType { get; }
	internal TypeModel Model { get; }
	public bool AsReferenceDefault { get; set; }
	public bool HasCallbacks { get; }
	public CallbackSet Callbacks { get; }
	public string Name { set; }
	public Type Type { get; }
	internal IProtoTypeSerializer Serializer { get; }
	public bool UseConstructor { get; set; }
	public bool EnumPassthru { get; set; }
	public bool IgnoreListHandling { get; set; }
	internal bool Pending { get; set; }
	internal bool IsAutoTuple { get; }
	public bool IsGroup { get; set; }

	// Methods

	// RVA: 0x8C48388 Offset: 0x8C48388 VA: 0x8C48388 Slot: 3
	public override string ToString() { }

	// RVA: 0x8C483C0 Offset: 0x8C483C0 VA: 0x8C483C0 Slot: 4
	private IProtoSerializer ProtoBuf.Serializers.ISerializerProxy.get_Serializer() { }

	// RVA: 0x8C4854C Offset: 0x8C4854C VA: 0x8C4854C
	public MetaType get_BaseType() { }

	// RVA: 0x8C48274 Offset: 0x8C48274 VA: 0x8C48274
	internal TypeModel get_Model() { }

	// RVA: 0x8C3D50C Offset: 0x8C3D50C VA: 0x8C3D50C
	public bool get_AsReferenceDefault() { }

	// RVA: 0x8C48580 Offset: 0x8C48580 VA: 0x8C48580
	public void set_AsReferenceDefault(bool value) { }

	// RVA: 0x8C4865C Offset: 0x8C4865C VA: 0x8C4865C
	private bool IsValidSubType(Type subType) { }

	// RVA: 0x8C486A0 Offset: 0x8C486A0 VA: 0x8C486A0
	public MetaType AddSubType(int fieldNumber, Type derivedType, DataFormat dataFormat) { }

	// RVA: 0x8C48A18 Offset: 0x8C48A18 VA: 0x8C48A18
	private void SetBaseType(MetaType baseType) { }

	// RVA: 0x8C48B98 Offset: 0x8C48B98 VA: 0x8C48B98
	public bool get_HasCallbacks() { }

	// RVA: 0x8C48BE8 Offset: 0x8C48BE8 VA: 0x8C48BE8
	public CallbackSet get_Callbacks() { }

	// RVA: 0x8C48C84 Offset: 0x8C48C84 VA: 0x8C48C84
	public MetaType SetCallbacks(MethodInfo beforeSerialize, MethodInfo afterSerialize, MethodInfo beforeDeserialize, MethodInfo afterDeserialize) { }

	// RVA: 0x8C48DEC Offset: 0x8C48DEC VA: 0x8C48DEC
	public void set_Name(string value) { }

	// RVA: 0x8C48E1C Offset: 0x8C48E1C VA: 0x8C48E1C
	internal static Exception InbuiltType(Type type) { }

	// RVA: 0x8C48ED0 Offset: 0x8C48ED0 VA: 0x8C48ED0
	internal void .ctor(RuntimeTypeModel model, Type type, MethodInfo factory) { }

	// RVA: 0x8C48198 Offset: 0x8C48198 VA: 0x8C48198
	protected internal void ThrowIfFrozen() { }

	// RVA: 0x8C48B90 Offset: 0x8C48B90 VA: 0x8C48B90
	public Type get_Type() { }

	// RVA: 0x8C483C4 Offset: 0x8C483C4 VA: 0x8C483C4
	internal IProtoTypeSerializer get_Serializer() { }

	// RVA: 0x8C4926C Offset: 0x8C4926C VA: 0x8C4926C
	private IProtoTypeSerializer BuildSerializer() { }

	// RVA: 0x8C4A7A0 Offset: 0x8C4A7A0 VA: 0x8C4A7A0
	private static Type GetBaseType(MetaType type) { }

	// RVA: 0x8C4A7E0 Offset: 0x8C4A7E0 VA: 0x8C4A7E0
	internal static bool GetAsReferenceDefault(RuntimeTypeModel model, Type type) { }

	// RVA: 0x8C4AA24 Offset: 0x8C4AA24 VA: 0x8C4AA24
	internal void ApplyDefaultBehaviour() { }

	// RVA: 0x8C4CA80 Offset: 0x8C4CA80 VA: 0x8C4CA80
	private static void ApplyDefaultBehaviour_AddMembers(TypeModel model, MetaType.AttributeFamily family, bool isEnum, BasicList partialMembers, int dataMemberOffset, bool inferTagByName, ImplicitFields implicitMode, BasicList members, MemberInfo member, ref bool forced, bool isPublic, bool isField, ref Type effectiveType, ref bool hasConflictingEnumValue, MemberInfo backingMember) { }

	// RVA: 0x8C4D9A4 Offset: 0x8C4D9A4 VA: 0x8C4D9A4
	private static MethodInfo Coalesce(MethodInfo[] arr, int x, int y) { }

	// RVA: 0x8C4C5E4 Offset: 0x8C4C5E4 VA: 0x8C4C5E4
	internal static MetaType.AttributeFamily GetContractFamily(RuntimeTypeModel model, Type type, AttributeMap[] attributes) { }

	// RVA: 0x8C4A078 Offset: 0x8C4A078 VA: 0x8C4A078
	internal static ConstructorInfo ResolveTupleConstructor(Type type, out MemberInfo[] mappedMembers) { }

	// RVA: 0x8C4CC5C Offset: 0x8C4CC5C VA: 0x8C4CC5C
	private static void CheckForCallback(MethodInfo method, AttributeMap[] attributes, string callbackTypeName, ref MethodInfo[] callbacks, int index) { }

	// RVA: 0x8C4F568 Offset: 0x8C4F568 VA: 0x8C4F568
	private static bool HasFamily(MetaType.AttributeFamily value, MetaType.AttributeFamily required) { }

	// RVA: 0x8C4D9EC Offset: 0x8C4D9EC VA: 0x8C4D9EC
	private static ProtoMemberAttribute NormalizeProtoMember(TypeModel model, MemberInfo member, MetaType.AttributeFamily family, bool forced, bool isEnum, BasicList partialMembers, int dataMemberOffset, bool inferByTagName, ref bool hasConflictingEnumValue, MemberInfo backingMember) { }

	// RVA: 0x8C4CE84 Offset: 0x8C4CE84 VA: 0x8C4CE84
	private ValueMember ApplyDefaultBehaviour(bool isEnum, ProtoMemberAttribute normalizedAttribute) { }

	// RVA: 0x8C4F8D8 Offset: 0x8C4F8D8 VA: 0x8C4F8D8
	private static void GetDataFormat(ref DataFormat value, AttributeMap attrib, string memberName) { }

	// RVA: 0x8C4F760 Offset: 0x8C4F760 VA: 0x8C4F760
	private static void GetIgnore(ref bool ignore, AttributeMap attrib, AttributeMap[] attribs, string fullName) { }

	// RVA: 0x8C4F4EC Offset: 0x8C4F4EC VA: 0x8C4F4EC
	private static void GetFieldBoolean(ref bool value, AttributeMap attrib, string memberName) { }

	// RVA: 0x8C4F9B8 Offset: 0x8C4F9B8 VA: 0x8C4F9B8
	private static bool GetFieldBoolean(ref bool value, AttributeMap attrib, string memberName, bool publicOnly) { }

	// RVA: 0x8C4F7F4 Offset: 0x8C4F7F4 VA: 0x8C4F7F4
	private static void GetFieldNumber(ref int value, AttributeMap attrib, string memberName) { }

	// RVA: 0x8C4F638 Offset: 0x8C4F638 VA: 0x8C4F638
	private static void GetFieldName(ref string name, AttributeMap attrib, string memberName) { }

	// RVA: 0x8C4F574 Offset: 0x8C4F574 VA: 0x8C4F574
	private static AttributeMap GetAttribute(AttributeMap[] attribs, string fullName) { }

	// RVA: 0x8C4A778 Offset: 0x8C4A778 VA: 0x8C4A778
	public bool get_UseConstructor() { }

	// RVA: 0x8C4C940 Offset: 0x8C4C940 VA: 0x8C4C940
	public void set_UseConstructor(bool value) { }

	// RVA: 0x8C3CF54 Offset: 0x8C3CF54 VA: 0x8C3CF54
	internal static void ResolveListTypes(TypeModel model, Type type, ref Type itemType, ref Type defaultType) { }

	// RVA: 0x8C4D87C Offset: 0x8C4D87C VA: 0x8C4D87C
	private void Add(ValueMember member) { }

	// RVA: 0x8C49E08 Offset: 0x8C49E08 VA: 0x8C49E08
	public void CompileInPlace() { }

	// RVA: 0x8C4FAB0 Offset: 0x8C4FAB0 VA: 0x8C4FAB0
	internal int GetKey(bool demand, bool getBaseKey) { }

	// RVA: 0x8C49E90 Offset: 0x8C49E90 VA: 0x8C49E90
	internal EnumSerializer.EnumPair[] GetEnumMap() { }

	// RVA: 0x8C4C91C Offset: 0x8C4C91C VA: 0x8C4C91C
	public bool get_EnumPassthru() { }

	// RVA: 0x8C49200 Offset: 0x8C49200 VA: 0x8C49200
	public void set_EnumPassthru(bool value) { }

	// RVA: 0x8C4A030 Offset: 0x8C4A030 VA: 0x8C4A030
	public bool get_IgnoreListHandling() { }

	// RVA: 0x8C4C9A8 Offset: 0x8C4C9A8 VA: 0x8C4C9A8
	public void set_IgnoreListHandling(bool value) { }

	// RVA: 0x8C4FADC Offset: 0x8C4FADC VA: 0x8C4FADC
	internal bool get_Pending() { }

	// RVA: 0x8C4FB00 Offset: 0x8C4FB00 VA: 0x8C4FB00
	internal void set_Pending(bool value) { }

	// RVA: 0x8C48554 Offset: 0x8C48554 VA: 0x8C48554
	private bool HasFlag(ushort flag) { }

	// RVA: 0x8C485EC Offset: 0x8C485EC VA: 0x8C485EC
	private void SetFlag(ushort flag, bool value, bool throwIfFrozen) { }

	// RVA: 0x8C4FB40 Offset: 0x8C4FB40 VA: 0x8C4FB40
	internal static MetaType GetRootType(MetaType source) { }

	// RVA: 0x8C4A054 Offset: 0x8C4A054 VA: 0x8C4A054
	internal bool get_IsAutoTuple() { }

	// RVA: 0x8C4FC94 Offset: 0x8C4FC94 VA: 0x8C4FC94
	public bool get_IsGroup() { }

	// RVA: 0x8C4CA14 Offset: 0x8C4CA14 VA: 0x8C4CA14
	public void set_IsGroup(bool value) { }

	// RVA: 0x8C4FCB8 Offset: 0x8C4FCB8 VA: 0x8C4FCB8
	private static void .cctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
[Flags]
internal enum AttributeFamily // TypeDefIndex: 43545
{

	// Fields
	public int value__; // 0x0
	public const MetaType.AttributeFamily None = 0;
	public const MetaType.AttributeFamily ProtoBuf = 1;
	public const MetaType.AttributeFamily DataContractSerialier = 2;
	public const MetaType.AttributeFamily XmlSerializer = 4;
	public const MetaType.AttributeFamily AutoTuple = 8;
}
