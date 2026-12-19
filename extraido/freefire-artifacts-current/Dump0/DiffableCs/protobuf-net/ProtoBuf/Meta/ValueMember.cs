// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
public class ValueMember // TypeDefIndex: 43561
{

	// Fields
	private readonly int fieldNumber; // 0x10
	private readonly MemberInfo originalMember; // 0x18
	private MemberInfo backingMember; // 0x20
	private readonly Type parentType; // 0x28
	private readonly Type itemType; // 0x30
	private readonly Type defaultType; // 0x38
	private readonly Type memberType; // 0x40
	private object defaultValue; // 0x48
	private readonly RuntimeTypeModel model; // 0x50
	private IProtoSerializer serializer; // 0x58
	private DataFormat dataFormat; // 0x60
	private DataFormat mapKeyFormat; // 0x64
	private DataFormat mapValueFormat; // 0x68
	private MethodInfo getSpecified; // 0x70
	private MethodInfo setSpecified; // 0x78
	private string name; // 0x80
	private byte flags; // 0x88

	// Properties
	public int FieldNumber { get; }
	public MemberInfo BackingMember { set; }
	public Type MemberType { get; }
	internal IProtoSerializer Serializer { get; }
	public DataFormat DataFormat { get; }
	public bool IsStrict { get; }
	public bool IsPacked { get; set; }
	public bool OverwriteList { get; set; }
	public bool IsRequired { get; set; }
	public bool AsReference { get; set; }
	public bool DynamicType { get; set; }
	public bool IsMap { get; set; }
	public DataFormat MapKeyFormat { get; set; }
	public DataFormat MapValueFormat { get; set; }
	public bool SupportNull { get; }

	// Methods

	// RVA: 0x8C5A978 Offset: 0x8C5A978 VA: 0x8C5A978
	public int get_FieldNumber() { }

	// RVA: 0x8C5A980 Offset: 0x8C5A980 VA: 0x8C5A980
	public void set_BackingMember(MemberInfo value) { }

	// RVA: 0x8C5AA58 Offset: 0x8C5AA58 VA: 0x8C5AA58
	public Type get_MemberType() { }

	// RVA: 0x8C5AA60 Offset: 0x8C5AA60 VA: 0x8C5AA60
	public void .ctor(RuntimeTypeModel model, Type parentType, int fieldNumber, MemberInfo member, Type memberType, Type itemType, Type defaultType, DataFormat dataFormat, object defaultValue) { }

	// RVA: 0x8C5AD14 Offset: 0x8C5AD14 VA: 0x8C5AD14
	internal void .ctor(RuntimeTypeModel model, int fieldNumber, Type memberType, Type itemType, Type defaultType, DataFormat dataFormat) { }

	// RVA: 0x8C5B6DC Offset: 0x8C5B6DC VA: 0x8C5B6DC
	internal object GetRawEnumValue() { }

	// RVA: 0x8C5AE20 Offset: 0x8C5AE20 VA: 0x8C5AE20
	private static object ParseDefaultValue(Type type, object value) { }

	// RVA: 0x8C5B774 Offset: 0x8C5B774 VA: 0x8C5B774
	internal IProtoSerializer get_Serializer() { }

	// RVA: 0x8C5CBF4 Offset: 0x8C5CBF4 VA: 0x8C5CBF4
	public DataFormat get_DataFormat() { }

	// RVA: 0x8C5CBFC Offset: 0x8C5CBFC VA: 0x8C5CBFC
	public bool get_IsStrict() { }

	// RVA: 0x8C5CC18 Offset: 0x8C5CC18 VA: 0x8C5CC18
	public bool get_IsPacked() { }

	// RVA: 0x8C5CC24 Offset: 0x8C5CC24 VA: 0x8C5CC24
	public void set_IsPacked(bool value) { }

	// RVA: 0x8C5CD40 Offset: 0x8C5CD40 VA: 0x8C5CD40
	public bool get_OverwriteList() { }

	// RVA: 0x8C5CD4C Offset: 0x8C5CD4C VA: 0x8C5CD4C
	public void set_OverwriteList(bool value) { }

	// RVA: 0x8C5CDD8 Offset: 0x8C5CDD8 VA: 0x8C5CDD8
	public bool get_IsRequired() { }

	// RVA: 0x8C5CDE4 Offset: 0x8C5CDE4 VA: 0x8C5CDE4
	public void set_IsRequired(bool value) { }

	// RVA: 0x8C5CE70 Offset: 0x8C5CE70 VA: 0x8C5CE70
	public bool get_AsReference() { }

	// RVA: 0x8C5B650 Offset: 0x8C5B650 VA: 0x8C5B650
	public void set_AsReference(bool value) { }

	// RVA: 0x8C5CE7C Offset: 0x8C5CE7C VA: 0x8C5CE7C
	public bool get_DynamicType() { }

	// RVA: 0x8C5CE88 Offset: 0x8C5CE88 VA: 0x8C5CE88
	public void set_DynamicType(bool value) { }

	// RVA: 0x8C5CF10 Offset: 0x8C5CF10 VA: 0x8C5CF10
	public bool get_IsMap() { }

	// RVA: 0x8C5CF1C Offset: 0x8C5CF1C VA: 0x8C5CF1C
	public void set_IsMap(bool value) { }

	// RVA: 0x8C5CFA8 Offset: 0x8C5CFA8 VA: 0x8C5CFA8
	public DataFormat get_MapKeyFormat() { }

	// RVA: 0x8C5CFB0 Offset: 0x8C5CFB0 VA: 0x8C5CFB0
	public void set_MapKeyFormat(DataFormat value) { }

	// RVA: 0x8C5D020 Offset: 0x8C5D020 VA: 0x8C5D020
	public DataFormat get_MapValueFormat() { }

	// RVA: 0x8C5D028 Offset: 0x8C5D028 VA: 0x8C5D028
	public void set_MapValueFormat(DataFormat value) { }

	// RVA: 0x8C5D098 Offset: 0x8C5D098 VA: 0x8C5D098
	public void SetSpecified(MethodInfo getSpecified, MethodInfo setSpecified) { }

	// RVA: 0x8C5A9F8 Offset: 0x8C5A9F8 VA: 0x8C5A9F8
	private void ThrowIfFrozen() { }

	// RVA: 0x8C5D450 Offset: 0x8C5D450 VA: 0x8C5D450
	internal bool ResolveMapTypes(out Type dictionaryType, out Type keyType, out Type valueType) { }

	// RVA: 0x8C5DADC Offset: 0x8C5DADC VA: 0x8C5DADC
	private static bool IsValidMapKeyType(Type type) { }

	// RVA: 0x8C5B7C4 Offset: 0x8C5B7C4 VA: 0x8C5B7C4
	private IProtoSerializer BuildSerializer() { }

	// RVA: 0x8C5DBE8 Offset: 0x8C5DBE8 VA: 0x8C5DBE8
	public static WireType GetIntWireType(DataFormat format, int width) { }

	// RVA: 0x8C5DC6C Offset: 0x8C5DC6C VA: 0x8C5DC6C
	public static WireType GetDateTimeWireType(DataFormat format) { }

	// RVA: 0x8C516BC Offset: 0x8C516BC VA: 0x8C516BC
	internal static IProtoSerializer TryGetCoreSerializer(RuntimeTypeModel model, DataFormat dataFormat, Type type, out WireType defaultWireType, bool asReference, bool dynamicType, bool overwriteList, bool allowComplexTypes) { }

	// RVA: 0x8C5DCD0 Offset: 0x8C5DCD0 VA: 0x8C5DCD0
	internal void SetName(string name) { }

	// RVA: 0x8C5CC08 Offset: 0x8C5CC08 VA: 0x8C5CC08
	private bool HasFlag(byte flag) { }

	// RVA: 0x8C5CCB0 Offset: 0x8C5CCB0 VA: 0x8C5CCB0
	private void SetFlag(byte flag, bool value, bool throwIfFrozen) { }

	// RVA: 0x8C5DB90 Offset: 0x8C5DB90 VA: 0x8C5DB90
	public bool get_SupportNull() { }
}
