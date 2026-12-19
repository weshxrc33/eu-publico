// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
[DefaultMember("Item")]
public sealed class RuntimeTypeModel : TypeModel // TypeDefIndex: 43553
{

	// Fields
	private ushort options; // 0x1A
	private static readonly RuntimeTypeModel.MatchPredicate MetaTypeFinder; // 0x0
	private static readonly RuntimeTypeModel.MatchPredicate BasicTypeFinder; // 0x8
	private BasicList basicTypes; // 0x20
	private static readonly object attributeMemberCacheSync; // 0x10
	private Dictionary<Type, MemberInfo[][]> attributeMemberCache; // 0x28
	private bool cacheAttributeMembers; // 0x30
	private bool m_UseBasicDictForTypes; // 0x31
	private RuntimeTypeModel.OutputLogDelegate m_logDelegate; // 0x38
	private RuntimeTypeModel.EnumerateMutex mutex; // 0x40
	private FastAccessContainer types; // 0x48
	private int metadataTimeoutMilliseconds; // 0x50
	private int lockCount; // 0x54
	private int contentionCounter; // 0x58
	[DebuggerBrowsable]
	[CompilerGenerated]
	private LockContentedEventHandler LockContended; // 0x60
	private MethodInfo defaultFactory; // 0x68

	// Properties
	public bool InferTagFromNameDefault { get; }
	public bool AutoAddProtoContractTypesOnly { get; }
	public bool UseImplicitZeroDefaults { get; set; }
	public bool AllowParseableTypes { get; }
	public bool InternStrings { get; set; }
	public static RuntimeTypeModel Default { get; }
	public MetaType Item { get; }
	public bool AutoCompile { get; set; }
	public bool AutoAddMissingTypes { get; set; }
	public bool CacheAttributeMembers { set; }
	public bool UseBasicDictForTypes { set; }

	// Methods

	// RVA: 0x8C4FD58 Offset: 0x8C4FD58 VA: 0x8C4FD58
	private bool GetOption(ushort option) { }

	// RVA: 0x8C4FD68 Offset: 0x8C4FD68 VA: 0x8C4FD68
	private void SetOption(ushort option, bool value) { }

	// RVA: 0x8C4FD84 Offset: 0x8C4FD84 VA: 0x8C4FD84
	public bool get_InferTagFromNameDefault() { }

	// RVA: 0x8C4FD90 Offset: 0x8C4FD90 VA: 0x8C4FD90
	public bool get_AutoAddProtoContractTypesOnly() { }

	// RVA: 0x8C4FD9C Offset: 0x8C4FD9C VA: 0x8C4FD9C
	public bool get_UseImplicitZeroDefaults() { }

	// RVA: 0x8C4FDA8 Offset: 0x8C4FDA8 VA: 0x8C4FDA8
	public void set_UseImplicitZeroDefaults(bool value) { }

	// RVA: 0x8C4FE30 Offset: 0x8C4FE30 VA: 0x8C4FE30
	public bool get_AllowParseableTypes() { }

	// RVA: 0x8C4FE3C Offset: 0x8C4FE3C VA: 0x8C4FE3C
	public bool get_InternStrings() { }

	// RVA: 0x8C4FE4C Offset: 0x8C4FE4C VA: 0x8C4FE4C
	public void set_InternStrings(bool value) { }

	// RVA: 0x8C4FE6C Offset: 0x8C4FE6C VA: 0x8C4FE6C Slot: 4
	protected internal override bool SerializeDateTimeKind() { }

	// RVA: 0x8C4FE78 Offset: 0x8C4FE78 VA: 0x8C4FE78
	public static RuntimeTypeModel get_Default() { }

	// RVA: 0x8C4FEF4 Offset: 0x8C4FEF4 VA: 0x8C4FEF4
	internal void .ctor(bool isDefault) { }

	// RVA: 0x8C50160 Offset: 0x8C50160 VA: 0x8C50160
	public MetaType get_Item(Type type) { }

	// RVA: 0x8C50968 Offset: 0x8C50968 VA: 0x8C50968
	internal MetaType FindWithoutAdd(Type type) { }

	// RVA: 0x8C51118 Offset: 0x8C51118 VA: 0x8C51118
	private static bool MetaTypeFinderImpl(object value, object ctx) { }

	// RVA: 0x8C51204 Offset: 0x8C51204 VA: 0x8C51204
	private static bool BasicTypeFinderImpl(object value, object ctx) { }

	// RVA: 0x8C50E1C Offset: 0x8C50E1C VA: 0x8C50E1C
	private void WaitOnLock(MetaType type) { }

	// RVA: 0x8C513BC Offset: 0x8C513BC VA: 0x8C513BC
	internal IProtoSerializer TryGetBasicTypeSerializer(Type type) { }

	// RVA: 0x8C502A0 Offset: 0x8C502A0 VA: 0x8C502A0
	internal int FindOrAddAuto(Type type, bool demand, bool addWithContractOnly, bool addEvenIfAutoDisabled) { }

	// RVA: 0x8C52100 Offset: 0x8C52100 VA: 0x8C52100
	private MetaType RecogniseCommonTypes(Type type) { }

	// RVA: 0x8C5227C Offset: 0x8C5227C VA: 0x8C5227C
	private MetaType Create(Type type) { }

	// RVA: 0x8C523A4 Offset: 0x8C523A4 VA: 0x8C523A4
	public bool get_AutoCompile() { }

	// RVA: 0x8C523B0 Offset: 0x8C523B0 VA: 0x8C523B0
	public void set_AutoCompile(bool value) { }

	// RVA: 0x8C520F4 Offset: 0x8C520F4 VA: 0x8C520F4
	public bool get_AutoAddMissingTypes() { }

	// RVA: 0x8C50094 Offset: 0x8C50094 VA: 0x8C50094
	public void set_AutoAddMissingTypes(bool value) { }

	// RVA: 0x8C52344 Offset: 0x8C52344 VA: 0x8C52344
	private void ThrowIfFrozen() { }

	// RVA: 0x8C523D0 Offset: 0x8C523D0 VA: 0x8C523D0
	public void set_CacheAttributeMembers(bool value) { }

	// RVA: 0x8C524EC Offset: 0x8C524EC VA: 0x8C524EC
	internal MemberInfo[] GetAttributeMembers(Type type, bool publicOnly) { }

	// RVA: 0x8C5283C Offset: 0x8C5283C VA: 0x8C5283C
	public void set_UseBasicDictForTypes(bool value) { }

	// RVA: 0x8C5295C Offset: 0x8C5295C VA: 0x8C5295C
	private void OutputLog(object log) { }

	// RVA: 0x8C52978 Offset: 0x8C52978 VA: 0x8C52978 Slot: 6
	protected override int GetKeyImpl(Type type) { }

	// RVA: 0x8C52984 Offset: 0x8C52984 VA: 0x8C52984
	internal int GetKey(Type type, bool demand, bool getBaseKey) { }

	// RVA: 0x8C52D24 Offset: 0x8C52D24 VA: 0x8C52D24 Slot: 7
	protected internal override void Serialize(int key, object value, ProtoWriter dest) { }

	// RVA: 0x8C52EE4 Offset: 0x8C52EE4 VA: 0x8C52EE4 Slot: 8
	protected internal override object Deserialize(int key, object value, ProtoReader source) { }

	// RVA: 0x8C5329C Offset: 0x8C5329C VA: 0x8C5329C
	internal EnumSerializer.EnumPair[] GetEnumMap(Type type) { }

	// RVA: 0x8C512D4 Offset: 0x8C512D4 VA: 0x8C512D4
	internal void TakeLock(ref int opaqueToken) { }

	// RVA: 0x8C533F0 Offset: 0x8C533F0 VA: 0x8C533F0
	private int GetContention() { }

	// RVA: 0x8C53404 Offset: 0x8C53404 VA: 0x8C53404
	private void AddContention() { }

	// RVA: 0x8C53410 Offset: 0x8C53410 VA: 0x8C53410
	internal void ReleaseLock(int opaqueToken) { }

	// RVA: 0x8C53628 Offset: 0x8C53628 VA: 0x8C53628
	internal void ResolveListTypes(Type type, ref Type itemType, ref Type defaultType) { }

	// RVA: 0x8C5466C Offset: 0x8C5466C VA: 0x8C5466C
	private static void .cctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
private sealed class Singleton // TypeDefIndex: 43547
{

	// Fields
	internal static readonly RuntimeTypeModel Value; // 0x0

	// Methods

	// RVA: 0x8C5489C Offset: 0x8C5489C VA: 0x8C5489C
	private static void .cctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
public sealed class MatchPredicate : MulticastDelegate // TypeDefIndex: 43548
{

	// Methods

	// RVA: 0x8C54788 Offset: 0x8C54788 VA: 0x8C54788
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8C54BDC Offset: 0x8C54BDC VA: 0x8C54BDC Slot: 13
	public virtual bool Invoke(object value, object ctx);
}

// Dll : protobuf-net.dll
// Namespace: 
private sealed class BasicType // TypeDefIndex: 43549
{

	// Fields
	private readonly Type type; // 0x10
	private readonly IProtoSerializer serializer; // 0x18

	// Properties
	public Type Type { get; }
	public IProtoSerializer Serializer { get; }

	// Methods

	// RVA: 0x8C512CC Offset: 0x8C512CC VA: 0x8C512CC
	public Type get_Type() { }

	// RVA: 0x8C516B4 Offset: 0x8C516B4 VA: 0x8C516B4
	public IProtoSerializer get_Serializer() { }

	// RVA: 0x8C520A4 Offset: 0x8C520A4 VA: 0x8C520A4
	public void .ctor(Type type, IProtoSerializer serializer) { }
}

// Dll : protobuf-net.dll
// Namespace: 
public sealed class OutputLogDelegate : MulticastDelegate // TypeDefIndex: 43550
{

	// Methods

	// RVA: 0x8C54E68 Offset: 0x8C54E68 VA: 0x8C54E68
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8C54F8C Offset: 0x8C54F8C VA: 0x8C54F8C Slot: 13
	public virtual void Invoke(object log);
}

// Dll : protobuf-net.dll
// Namespace: 
public class EnumerateMutex // TypeDefIndex: 43551
{

	// Methods

	// RVA: 0x8C50084 Offset: 0x8C50084 VA: 0x8C50084
	public void .ctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
internal sealed class SerializerPair // TypeDefIndex: 43552
{

	// Fields
	public readonly int MetaKey; // 0x10
	public readonly MethodBuilder Serialize; // 0x18
	public readonly MethodBuilder Deserialize; // 0x20
}
