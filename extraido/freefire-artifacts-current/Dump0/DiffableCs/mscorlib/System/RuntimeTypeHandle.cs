// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public struct RuntimeTypeHandle : ISerializable // TypeDefIndex: 40205
{

	// Fields
	private IntPtr value; // 0x0

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0x8BCF27C Offset: 0x8BCF27C VA: 0x8BCF27C
	internal void .ctor(IntPtr val) { }

	// RVA: 0x8BCF28C Offset: 0x8BCF28C VA: 0x8BCF28C
	internal void .ctor(RuntimeType type) { }

	// RVA: 0x8BCF2C4 Offset: 0x8BCF2C4 VA: 0x8BCF2C4
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BCF480 Offset: 0x8BCF480 VA: 0x8BCF480
	public IntPtr get_Value() { }

	// RVA: 0x8BCF490 Offset: 0x8BCF490 VA: 0x8BCF490 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract]
	// RVA: 0x8BCF63C Offset: 0x8BCF63C VA: 0x8BCF63C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BCF770 Offset: 0x8BCF770 VA: 0x8BCF770 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BCF780 Offset: 0x8BCF780 VA: 0x8BCF780
	internal static TypeAttributes GetAttributes(RuntimeType type) { }

	// RVA: 0x8BCF784 Offset: 0x8BCF784 VA: 0x8BCF784
	private static int GetMetadataToken(RuntimeType type) { }

	// RVA: 0x8BCF788 Offset: 0x8BCF788 VA: 0x8BCF788
	internal static int GetToken(RuntimeType type) { }

	// RVA: 0x8BCF78C Offset: 0x8BCF78C VA: 0x8BCF78C
	private static Type GetGenericTypeDefinition_impl(RuntimeType type) { }

	// RVA: 0x8BCF790 Offset: 0x8BCF790 VA: 0x8BCF790
	internal static Type GetGenericTypeDefinition(RuntimeType type) { }

	// RVA: 0x8BCF794 Offset: 0x8BCF794 VA: 0x8BCF794
	internal static bool HasProxyAttribute(RuntimeType type) { }

	// RVA: 0x8BCF7E8 Offset: 0x8BCF7E8 VA: 0x8BCF7E8
	internal static bool IsPrimitive(RuntimeType type) { }

	// RVA: 0x8BCF814 Offset: 0x8BCF814 VA: 0x8BCF814
	internal static bool IsByRef(RuntimeType type) { }

	// RVA: 0x8BCF830 Offset: 0x8BCF830 VA: 0x8BCF830
	internal static bool IsPointer(RuntimeType type) { }

	// RVA: 0x8BCF84C Offset: 0x8BCF84C VA: 0x8BCF84C
	internal static bool IsArray(RuntimeType type) { }

	// RVA: 0x8BCF86C Offset: 0x8BCF86C VA: 0x8BCF86C
	internal static bool IsSzArray(RuntimeType type) { }

	// RVA: 0x8BCF888 Offset: 0x8BCF888 VA: 0x8BCF888
	internal static bool HasElementType(RuntimeType type) { }

	// RVA: 0x8BCF810 Offset: 0x8BCF810 VA: 0x8BCF810
	internal static CorElementType GetCorElementType(RuntimeType type) { }

	// RVA: 0x8BCF8BC Offset: 0x8BCF8BC VA: 0x8BCF8BC
	internal static bool HasInstantiation(RuntimeType type) { }

	// RVA: 0x8BCF8C0 Offset: 0x8BCF8C0 VA: 0x8BCF8C0
	internal static bool IsComObject(RuntimeType type) { }

	// RVA: 0x8BCF8C4 Offset: 0x8BCF8C4 VA: 0x8BCF8C4
	internal static bool IsInstanceOfType(RuntimeType type, object o) { }

	// RVA: 0x8BCF8C8 Offset: 0x8BCF8C8 VA: 0x8BCF8C8
	internal static bool HasReferences(RuntimeType type) { }

	// RVA: 0x8BCF8CC Offset: 0x8BCF8CC VA: 0x8BCF8CC
	internal static bool IsComObject(RuntimeType type, bool isGenericCOM) { }

	// RVA: 0x8BCF8DC Offset: 0x8BCF8DC VA: 0x8BCF8DC
	internal static bool IsContextful(RuntimeType type) { }

	// RVA: 0x8BCF9A8 Offset: 0x8BCF9A8 VA: 0x8BCF9A8
	internal static bool IsEquivalentTo(RuntimeType rtType1, RuntimeType rtType2) { }

	// RVA: 0x8BCF9B0 Offset: 0x8BCF9B0 VA: 0x8BCF9B0
	internal static bool IsInterface(RuntimeType type) { }

	// RVA: 0x8BCF9D4 Offset: 0x8BCF9D4 VA: 0x8BCF9D4
	internal static int GetArrayRank(RuntimeType type) { }

	// RVA: 0x8BCF9D8 Offset: 0x8BCF9D8 VA: 0x8BCF9D8
	internal static RuntimeAssembly GetAssembly(RuntimeType type) { }

	// RVA: 0x8BCF9DC Offset: 0x8BCF9DC VA: 0x8BCF9DC
	internal static RuntimeType GetElementType(RuntimeType type) { }

	// RVA: 0x8BCF9E0 Offset: 0x8BCF9E0 VA: 0x8BCF9E0
	internal static RuntimeModule GetModule(RuntimeType type) { }

	// RVA: 0x8BCF9E4 Offset: 0x8BCF9E4 VA: 0x8BCF9E4
	internal static bool IsGenericVariable(RuntimeType type) { }

	// RVA: 0x8BCF9E8 Offset: 0x8BCF9E8 VA: 0x8BCF9E8
	internal static RuntimeType GetBaseType(RuntimeType type) { }

	// RVA: 0x8BCF9EC Offset: 0x8BCF9EC VA: 0x8BCF9EC
	internal static bool CanCastTo(RuntimeType type, RuntimeType target) { }

	// RVA: 0x8BCF9FC Offset: 0x8BCF9FC VA: 0x8BCF9FC
	private static bool type_is_assignable_from(Type a, Type b) { }

	// RVA: 0x8BCFA00 Offset: 0x8BCFA00 VA: 0x8BCFA00
	internal static bool IsGenericTypeDefinition(RuntimeType type) { }

	// RVA: 0x8BCFA04 Offset: 0x8BCFA04 VA: 0x8BCFA04
	internal static IntPtr GetGenericParameterInfo(RuntimeType type) { }

	// RVA: 0x8BCFA08 Offset: 0x8BCFA08 VA: 0x8BCFA08
	internal static bool IsSubclassOf(RuntimeType childType, RuntimeType baseType) { }

	// RVA: 0x8BCFA2C Offset: 0x8BCFA2C VA: 0x8BCFA2C
	internal static bool is_subclass_of(IntPtr childType, IntPtr baseType) { }

	// RVA: 0x8BCFA30 Offset: 0x8BCFA30 VA: 0x8BCFA30
	internal static bool IsByRefLike(RuntimeType type) { }

	// RVA: 0x8BCFA34 Offset: 0x8BCFA34 VA: 0x8BCFA34
	internal static bool IsTypeDefinition(RuntimeType type) { }

	// RVA: 0x8BCFAC4 Offset: 0x8BCFAC4 VA: 0x8BCFAC4
	private static RuntimeType internal_from_name(string name, ref StackCrawlMark stackMark, Assembly callerAssembly, bool throwOnError, bool ignoreCase, bool reflectionOnly) { }

	// RVA: 0x8BCFAC8 Offset: 0x8BCFAC8 VA: 0x8BCFAC8
	internal static RuntimeType GetTypeByName(string typeName, bool throwOnError, bool ignoreCase, bool reflectionOnly, ref StackCrawlMark stackMark, bool loadTypeFromPartialName) { }
}
