// Dll : mscorlib.dll
// Namespace: System
[Serializable]
internal class RuntimeType : TypeInfo, ISerializable, ICloneable // TypeDefIndex: 40155
{

	// Fields
	internal static readonly RuntimeType ValueType; // 0x0
	internal static readonly RuntimeType EnumType; // 0x8
	private static readonly RuntimeType ObjectType; // 0x10
	private static readonly RuntimeType StringType; // 0x18
	private static readonly RuntimeType DelegateType; // 0x20
	private static Type[] s_SICtorParamTypes; // 0x28
	internal static Func<Type, Type[], Type> MakeTypeBuilderInstantiation; // 0x30
	private const BindingFlags MemberBindingMask = 255;
	private const BindingFlags InvocationMask = 65280;
	private const BindingFlags BinderNonCreateInstance = 15616;
	private const BindingFlags BinderGetSetProperty = 12288;
	private const BindingFlags BinderSetInvokeProperty = 8448;
	private const BindingFlags BinderGetSetField = 3072;
	private const BindingFlags BinderSetInvokeField = 2304;
	private const BindingFlags BinderNonFieldGetSet = 16773888;
	private const BindingFlags ClassicBindingMask = 61696;
	private static RuntimeType s_typedRef; // 0x38
	private MonoTypeInfo type_info; // 0x18
	internal object GenericCache; // 0x20
	private RuntimeConstructorInfo m_serializationCtor; // 0x28
	private const int GenericParameterCountAny = -1;

	// Properties
	public override Module Module { get; }
	public override Assembly Assembly { get; }
	public override RuntimeTypeHandle TypeHandle { get; }
	public override Type BaseType { get; }
	public override Type UnderlyingSystemType { get; }
	public override bool IsEnum { get; }
	public override GenericParameterAttributes GenericParameterAttributes { get; }
	internal override bool IsSzArray { get; }
	public override bool IsGenericTypeDefinition { get; }
	public override bool IsGenericParameter { get; }
	public override int GenericParameterPosition { get; }
	public override bool IsGenericType { get; }
	public override bool IsConstructedGenericType { get; }
	public override MemberTypes MemberType { get; }
	public override Type ReflectedType { get; }
	public override int MetadataToken { get; }
	public override StructLayoutAttribute StructLayoutAttribute { get; }
	public override bool ContainsGenericParameters { get; }
	public override Guid GUID { get; }
	public override MethodBase DeclaringMethod { get; }
	public override string AssemblyQualifiedName { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override string Namespace { get; }
	public override string FullName { get; }
	public override bool IsSZArray { get; }
	internal override bool IsUserType { get; }
	public override bool IsByRefLike { get; }
	public override bool IsTypeDefinition { get; }

	// Methods

	// RVA: 0x8BB1C20 Offset: 0x8BB1C20 VA: 0x8BB1C20
	internal static RuntimeType GetType(string typeName, bool throwOnError, bool ignoreCase, bool reflectionOnly, ref StackCrawlMark stackMark) { }

	// RVA: 0x8BB1C84 Offset: 0x8BB1C84 VA: 0x8BB1C84
	private static void ThrowIfTypeNeverValidGenericArgument(RuntimeType type) { }

	// RVA: 0x8BB1DE8 Offset: 0x8BB1DE8 VA: 0x8BB1DE8
	internal static void SanityCheckGenericArguments(RuntimeType[] genericArguments, RuntimeType[] genericParamters) { }

	// RVA: 0x8BB2008 Offset: 0x8BB2008 VA: 0x8BB2008
	private static void SplitName(string fullname, out string name, out string ns) { }

	// RVA: 0x8BB215C Offset: 0x8BB215C VA: 0x8BB215C
	internal static BindingFlags FilterPreCalculate(bool isPublic, bool isInherited, bool isStatic) { }

	// RVA: 0x8BB2198 Offset: 0x8BB2198 VA: 0x8BB2198
	private static void FilterHelper(BindingFlags bindingFlags, ref string name, bool allowPrefixLookup, out bool prefixLookup, out bool ignoreCase, out RuntimeType.MemberListType listType) { }

	// RVA: 0x8BB22F8 Offset: 0x8BB22F8 VA: 0x8BB22F8
	private static void FilterHelper(BindingFlags bindingFlags, ref string name, out bool ignoreCase, out RuntimeType.MemberListType listType) { }

	// RVA: 0x8BB238C Offset: 0x8BB238C VA: 0x8BB238C
	private static bool FilterApplyPrefixLookup(MemberInfo memberInfo, string name, bool ignoreCase) { }

	// RVA: 0x8BB2444 Offset: 0x8BB2444 VA: 0x8BB2444
	private static bool FilterApplyBase(MemberInfo memberInfo, BindingFlags bindingFlags, bool isPublic, bool isNonProtectedInternal, bool isStatic, string name, bool prefixLookup) { }

	// RVA: 0x8BB268C Offset: 0x8BB268C VA: 0x8BB268C
	private static bool FilterApplyType(Type type, BindingFlags bindingFlags, string name, bool prefixLookup, string ns) { }

	// RVA: 0x8BB27C0 Offset: 0x8BB27C0 VA: 0x8BB27C0
	private static bool FilterApplyMethodInfo(RuntimeMethodInfo method, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	// RVA: 0x8BB2A88 Offset: 0x8BB2A88 VA: 0x8BB2A88
	private static bool FilterApplyConstructorInfo(RuntimeConstructorInfo constructor, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	// RVA: 0x8BB2844 Offset: 0x8BB2844 VA: 0x8BB2844
	private static bool FilterApplyMethodBase(MethodBase methodBase, BindingFlags methodFlags, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	// RVA: 0x8BB2B0C Offset: 0x8BB2B0C VA: 0x8BB2B0C
	internal void .ctor() { }

	// RVA: 0x8BB2B54 Offset: 0x8BB2B54 VA: 0x8BB2B54
	private RuntimeType.ListBuilder<MethodInfo> GetMethodCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, int genericParamCount, bool allowPrefixLookup) { }

	// RVA: 0x8BB311C Offset: 0x8BB311C VA: 0x8BB311C
	private RuntimeType.ListBuilder<ConstructorInfo> GetConstructorCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup) { }

	// RVA: 0x8BB376C Offset: 0x8BB376C VA: 0x8BB376C
	private RuntimeType.ListBuilder<PropertyInfo> GetPropertyCandidates(string name, BindingFlags bindingAttr, Type[] types, bool allowPrefixLookup) { }

	// RVA: 0x8BB3E20 Offset: 0x8BB3E20 VA: 0x8BB3E20
	private RuntimeType.ListBuilder<EventInfo> GetEventCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	// RVA: 0x8BB42FC Offset: 0x8BB42FC VA: 0x8BB42FC
	private RuntimeType.ListBuilder<FieldInfo> GetFieldCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	// RVA: 0x8BB4840 Offset: 0x8BB4840 VA: 0x8BB4840
	private RuntimeType.ListBuilder<Type> GetNestedTypeCandidates(string fullname, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	// RVA: 0x8BB4DC4 Offset: 0x8BB4DC4 VA: 0x8BB4DC4 Slot: 149
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[ComVisible(true)]
	// RVA: 0x8BB4E54 Offset: 0x8BB4E54 VA: 0x8BB4E54 Slot: 128
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x8BB4EE8 Offset: 0x8BB4EE8 VA: 0x8BB4EE8 Slot: 161
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x8BB4F74 Offset: 0x8BB4F74 VA: 0x8BB4F74 Slot: 132
	public override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	// RVA: 0x8BB4FFC Offset: 0x8BB4FFC VA: 0x8BB4FFC Slot: 136
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x8BB5084 Offset: 0x8BB5084 VA: 0x8BB5084 Slot: 153
	public override Type[] GetNestedTypes(BindingFlags bindingAttr) { }

	// RVA: 0x8BB510C Offset: 0x8BB510C VA: 0x8BB510C Slot: 141
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x8BB53E8 Offset: 0x8BB53E8 VA: 0x8BB53E8 Slot: 126
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BB5680 Offset: 0x8BB5680 VA: 0x8BB5680 Slot: 159
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BB594C Offset: 0x8BB594C VA: 0x8BB594C Slot: 130
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8BB5BCC Offset: 0x8BB5BCC VA: 0x8BB5BCC Slot: 134
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8BB5FE4 Offset: 0x8BB5FE4 VA: 0x8BB5FE4 Slot: 171
	public override Type GetInterface(string fullname, bool ignoreCase) { }

	// RVA: 0x8BB6424 Offset: 0x8BB6424 VA: 0x8BB6424 Slot: 151
	public override Type GetNestedType(string fullname, BindingFlags bindingAttr) { }

	// RVA: 0x8BB66E8 Offset: 0x8BB66E8 VA: 0x8BB66E8 Slot: 139
	public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	// RVA: 0x8BB6B60 Offset: 0x8BB6B60 VA: 0x8BB6B60 Slot: 55
	public override Module get_Module() { }

	// RVA: 0x8BB6B68 Offset: 0x8BB6B68 VA: 0x8BB6B68
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x8BB6B70 Offset: 0x8BB6B70 VA: 0x8BB6B70 Slot: 54
	public override Assembly get_Assembly() { }

	// RVA: 0x8BB6B78 Offset: 0x8BB6B78 VA: 0x8BB6B78
	internal RuntimeAssembly GetRuntimeAssembly() { }

	// RVA: 0x8BB6B80 Offset: 0x8BB6B80 VA: 0x8BB6B80 Slot: 163
	public override RuntimeTypeHandle get_TypeHandle() { }

	[ReliabilityContract]
	// RVA: 0x8BB6BB0 Offset: 0x8BB6BB0 VA: 0x8BB6BB0 Slot: 190
	internal sealed override RuntimeTypeHandle GetTypeHandleInternal() { }

	// RVA: 0x8BB6BE0 Offset: 0x8BB6BE0 VA: 0x8BB6BE0 Slot: 174
	public override bool IsInstanceOfType(object o) { }

	// RVA: 0x8BB6BE8 Offset: 0x8BB6BE8 VA: 0x8BB6BE8 Slot: 213
	public override bool IsAssignableFrom(TypeInfo typeInfo) { }

	// RVA: 0x8BB6CD4 Offset: 0x8BB6CD4 VA: 0x8BB6CD4 Slot: 49
	public override bool IsAssignableFrom(Type c) { }

	// RVA: 0x8BB6DD4 Offset: 0x8BB6DD4 VA: 0x8BB6DD4 Slot: 175
	public override bool IsEquivalentTo(Type other) { }

	// RVA: 0x8BB6E9C Offset: 0x8BB6E9C VA: 0x8BB6E9C Slot: 166
	public override Type get_BaseType() { }

	// RVA: 0x8BB6EA0 Offset: 0x8BB6EA0 VA: 0x8BB6EA0
	private RuntimeType GetBaseType() { }

	// RVA: 0x8BB70BC Offset: 0x8BB70BC VA: 0x8BB70BC Slot: 57
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x8BB70C0 Offset: 0x8BB70C0 VA: 0x8BB70C0 Slot: 85
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x8BB70C8 Offset: 0x8BB70C8 VA: 0x8BB70C8 Slot: 108
	protected override bool IsContextfulImpl() { }

	// RVA: 0x8BB70D0 Offset: 0x8BB70D0 VA: 0x8BB70D0 Slot: 62
	protected override bool IsByRefImpl() { }

	// RVA: 0x8BB70D8 Offset: 0x8BB70D8 VA: 0x8BB70D8 Slot: 114
	protected override bool IsPrimitiveImpl() { }

	// RVA: 0x8BB70E0 Offset: 0x8BB70E0 VA: 0x8BB70E0 Slot: 64
	protected override bool IsPointerImpl() { }

	// RVA: 0x8BB70E8 Offset: 0x8BB70E8 VA: 0x8BB70E8 Slot: 106
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x8BB70F4 Offset: 0x8BB70F4 VA: 0x8BB70F4 Slot: 191
	internal override bool HasProxyAttributeImpl() { }

	// RVA: 0x8BB70FC Offset: 0x8BB70FC VA: 0x8BB70FC Slot: 116
	protected override bool IsValueTypeImpl() { }

	// RVA: 0x8BB722C Offset: 0x8BB722C VA: 0x8BB722C Slot: 110
	public override bool get_IsEnum() { }

	// RVA: 0x8BB72AC Offset: 0x8BB72AC VA: 0x8BB72AC Slot: 75
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x8BB72B4 Offset: 0x8BB72B4 VA: 0x8BB72B4 Slot: 82
	public override GenericParameterAttributes get_GenericParameterAttributes() { }

	// RVA: 0x8BB73C4 Offset: 0x8BB73C4 VA: 0x8BB73C4 Slot: 192
	internal override bool get_IsSzArray() { }

	// RVA: 0x8BB73CC Offset: 0x8BB73CC VA: 0x8BB73CC Slot: 60
	protected override bool IsArrayImpl() { }

	// RVA: 0x8BB73D4 Offset: 0x8BB73D4 VA: 0x8BB73D4 Slot: 77
	public override int GetArrayRank() { }

	// RVA: 0x8BB7468 Offset: 0x8BB7468 VA: 0x8BB7468 Slot: 76
	public override Type GetElementType() { }

	// RVA: 0x8BB7470 Offset: 0x8BB7470 VA: 0x8BB7470 Slot: 43
	public override string[] GetEnumNames() { }

	// RVA: 0x8BB7604 Offset: 0x8BB7604 VA: 0x8BB7604 Slot: 177
	public override Array GetEnumValues() { }

	// RVA: 0x8BB780C Offset: 0x8BB780C VA: 0x8BB780C Slot: 176
	public override Type GetEnumUnderlyingType() { }

	// RVA: 0x8BB78F8 Offset: 0x8BB78F8 VA: 0x8BB78F8 Slot: 41
	public override bool IsEnumDefined(object value) { }

	// RVA: 0x8BB7F34 Offset: 0x8BB7F34 VA: 0x8BB7F34 Slot: 42
	public override string GetEnumName(object value) { }

	// RVA: 0x8BB8210 Offset: 0x8BB8210 VA: 0x8BB8210
	internal RuntimeType[] GetGenericArgumentsInternal() { }

	// RVA: 0x8BB828C Offset: 0x8BB828C VA: 0x8BB828C Slot: 80
	public override Type[] GetGenericArguments() { }

	// RVA: 0x8BB82F4 Offset: 0x8BB82F4 VA: 0x8BB82F4 Slot: 181
	public override Type MakeGenericType(Type[] instantiation) { }

	// RVA: 0x8BB8954 Offset: 0x8BB8954 VA: 0x8BB8954 Slot: 70
	public override bool get_IsGenericTypeDefinition() { }

	// RVA: 0x8BB895C Offset: 0x8BB895C VA: 0x8BB895C Slot: 66
	public override bool get_IsGenericParameter() { }

	// RVA: 0x8BB8964 Offset: 0x8BB8964 VA: 0x8BB8964 Slot: 81
	public override int get_GenericParameterPosition() { }

	// RVA: 0x8BB89F8 Offset: 0x8BB89F8 VA: 0x8BB89F8 Slot: 78
	public override Type GetGenericTypeDefinition() { }

	// RVA: 0x8BB8A8C Offset: 0x8BB8A8C VA: 0x8BB8A8C Slot: 69
	public override bool get_IsGenericType() { }

	// RVA: 0x8BB8A94 Offset: 0x8BB8A94 VA: 0x8BB8A94 Slot: 65
	public override bool get_IsConstructedGenericType() { }

	// RVA: 0x8BB8AF0 Offset: 0x8BB8AF0 VA: 0x8BB8AF0 Slot: 162
	public override MemberInfo[] GetDefaultMembers() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8BB8C6C Offset: 0x8BB8C6C VA: 0x8BB8C6C Slot: 169
	public override object InvokeMember(string name, BindingFlags bindingFlags, Binder binder, object target, object[] providedArgs, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParams) { }

	// RVA: 0x8BBA074 Offset: 0x8BBA074 VA: 0x8BBA074 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B9F470 Offset: 0x8B9F470 VA: 0x8B9F470
	public static bool op_Equality(RuntimeType left, RuntimeType right) { }

	// RVA: 0x8BA2FF8 Offset: 0x8BA2FF8 VA: 0x8BA2FF8
	public static bool op_Inequality(RuntimeType left, RuntimeType right) { }

	// RVA: 0x8BBA080 Offset: 0x8BBA080 VA: 0x8BBA080 Slot: 215
	public object Clone() { }

	// RVA: 0x8BBA084 Offset: 0x8BBA084 VA: 0x8BBA084 Slot: 214
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BBA0F0 Offset: 0x8BBA0F0 VA: 0x8BBA0F0 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8BBA1BC Offset: 0x8BBA1BC VA: 0x8BBA1BC Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8BBA364 Offset: 0x8BBA364 VA: 0x8BBA364 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8BBA50C Offset: 0x8BBA50C VA: 0x8BBA50C Slot: 22
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8BBA514 Offset: 0x8BBA514 VA: 0x8BBA514 Slot: 193
	internal override string FormatTypeName(bool serialization) { }

	// RVA: 0x8BBA73C Offset: 0x8BBA73C VA: 0x8BBA73C Slot: 12
	public override MemberTypes get_MemberType() { }

	// RVA: 0x8BBA784 Offset: 0x8BBA784 VA: 0x8BBA784 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8BBA7B8 Offset: 0x8BBA7B8 VA: 0x8BBA7B8 Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8BBA7C0 Offset: 0x8BBA7C0 VA: 0x8BBA7C0
	private void CreateInstanceCheckThis() { }

	// RVA: 0x8B9F47C Offset: 0x8B9F47C VA: 0x8B9F47C
	internal object CreateInstanceImpl(BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes, ref StackCrawlMark stackMark) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8BA0080 Offset: 0x8BA0080 VA: 0x8BA0080
	internal object CreateInstanceDefaultCtor(bool publicOnly, bool skipCheckThis, bool fillCache, bool wrapExceptions, ref StackCrawlMark stackMark) { }

	// RVA: 0x8BBAA40 Offset: 0x8BBAA40 VA: 0x8BBAA40
	internal RuntimeConstructorInfo GetDefaultConstructor() { }

	// RVA: 0x8BBAC2C Offset: 0x8BBAC2C VA: 0x8BBAC2C
	private MethodInfo GetCorrespondingInflatedMethod(MethodInfo generic) { }

	// RVA: 0x8BBAC30 Offset: 0x8BBAC30 VA: 0x8BBAC30
	private ConstructorInfo GetCorrespondingInflatedConstructor(ConstructorInfo generic) { }

	// RVA: 0x8BBAC34 Offset: 0x8BBAC34 VA: 0x8BBAC34 Slot: 187
	internal override MethodInfo GetMethod(MethodInfo fromNoninstanciated) { }

	// RVA: 0x8BBACB8 Offset: 0x8BBACB8 VA: 0x8BBACB8 Slot: 188
	internal override ConstructorInfo GetConstructor(ConstructorInfo fromNoninstanciated) { }

	// RVA: 0x8BBAD9C Offset: 0x8BBAD9C VA: 0x8BBAD9C Slot: 189
	internal override FieldInfo GetField(FieldInfo fromNoninstanciated) { }

	// RVA: 0x8BB8B64 Offset: 0x8BB8B64 VA: 0x8BB8B64
	private string GetDefaultMemberName() { }

	// RVA: 0x8BBAE44 Offset: 0x8BBAE44 VA: 0x8BBAE44
	internal RuntimeConstructorInfo GetSerializationCtor() { }

	// RVA: 0x8BBAA00 Offset: 0x8BBAA00 VA: 0x8BBAA00
	internal object CreateInstanceSlow(bool publicOnly, bool wrapExceptions, bool skipCheckThis, bool fillCache) { }

	// RVA: 0x8BBB0D8 Offset: 0x8BBB0D8 VA: 0x8BBB0D8
	private object CreateInstanceMono(bool nonPublic, bool wrapExceptions) { }

	// RVA: 0x8BBB418 Offset: 0x8BBB418 VA: 0x8BBB418
	internal object CheckValue(object value, Binder binder, CultureInfo culture, BindingFlags invokeAttr) { }

	// RVA: 0x8BBB5A0 Offset: 0x8BBB5A0 VA: 0x8BBB5A0
	private object TryConvertToType(object value, ref bool failed) { }

	// RVA: 0x8BBB84C Offset: 0x8BBB84C VA: 0x8BBB84C
	private static object IsConvertibleToPrimitiveType(object value, Type targetType) { }

	// RVA: 0x8BBA6CC Offset: 0x8BBA6CC VA: 0x8BBA6CC
	private string GetCachedName(TypeNameKind kind) { }

	// RVA: 0x8BBC194 Offset: 0x8BBC194 VA: 0x8BBC194
	private Type make_array_type(int rank) { }

	// RVA: 0x8BBC198 Offset: 0x8BBC198 VA: 0x8BBC198 Slot: 178
	public override Type MakeArrayType() { }

	// RVA: 0x8BBC1A0 Offset: 0x8BBC1A0 VA: 0x8BBC1A0 Slot: 179
	public override Type MakeArrayType(int rank) { }

	// RVA: 0x8BBC1F0 Offset: 0x8BBC1F0 VA: 0x8BBC1F0
	private Type make_byref_type() { }

	// RVA: 0x8BBC1F4 Offset: 0x8BBC1F4 VA: 0x8BBC1F4 Slot: 180
	public override Type MakeByRefType() { }

	// RVA: 0x8BBC268 Offset: 0x8BBC268 VA: 0x8BBC268
	private static Type MakePointerType(Type type) { }

	// RVA: 0x8BBC26C Offset: 0x8BBC26C VA: 0x8BBC26C Slot: 182
	public override Type MakePointerType() { }

	// RVA: 0x8BBC35C Offset: 0x8BBC35C VA: 0x8BBC35C Slot: 121
	public override StructLayoutAttribute get_StructLayoutAttribute() { }

	// RVA: 0x8BBC364 Offset: 0x8BBC364 VA: 0x8BBC364 Slot: 45
	public override bool get_ContainsGenericParameters() { }

	// RVA: 0x8BBC4B0 Offset: 0x8BBC4B0 VA: 0x8BBC4B0 Slot: 83
	public override Type[] GetGenericParameterConstraints() { }

	// RVA: 0x8BBC5E0 Offset: 0x8BBC5E0 VA: 0x8BBC5E0
	internal static object CreateInstanceForAnotherGenericParameter(Type genericType, RuntimeType genericArgument) { }

	// RVA: 0x8BB8950 Offset: 0x8BB8950 VA: 0x8BB8950
	private static Type MakeGenericType(Type gt, Type[] types) { }

	// RVA: 0x8BBC704 Offset: 0x8BBC704 VA: 0x8BBC704
	internal IntPtr GetMethodsByName_native(IntPtr namePtr, BindingFlags bindingAttr, RuntimeType.MemberListType listType) { }

	// RVA: 0x8BB2E1C Offset: 0x8BB2E1C VA: 0x8BB2E1C
	internal RuntimeMethodInfo[] GetMethodsByName(string name, BindingFlags bindingAttr, RuntimeType.MemberListType listType, RuntimeType reflectedType) { }

	// RVA: 0x8BBC708 Offset: 0x8BBC708 VA: 0x8BBC708
	private IntPtr GetPropertiesByName_native(IntPtr name, BindingFlags bindingAttr, RuntimeType.MemberListType listType) { }

	// RVA: 0x8BBC70C Offset: 0x8BBC70C VA: 0x8BBC70C
	private IntPtr GetConstructors_native(BindingFlags bindingAttr) { }

	// RVA: 0x8BB34F8 Offset: 0x8BB34F8 VA: 0x8BB34F8
	private RuntimeConstructorInfo[] GetConstructors_internal(BindingFlags bindingAttr, RuntimeType reflectedType) { }

	// RVA: 0x8BB3B20 Offset: 0x8BB3B20 VA: 0x8BB3B20
	private RuntimePropertyInfo[] GetPropertiesByName(string name, BindingFlags bindingAttr, RuntimeType.MemberListType listType, RuntimeType reflectedType) { }

	// RVA: 0x8BBC710 Offset: 0x8BBC710 VA: 0x8BBC710 Slot: 173
	public override InterfaceMapping GetInterfaceMap(Type ifaceType) { }

	// RVA: 0x8BBCA18 Offset: 0x8BBCA18 VA: 0x8BBCA18
	private static void GetInterfaceMapData(Type t, Type iface, out MethodInfo[] targets, out MethodInfo[] methods) { }

	// RVA: 0x8BBCA1C Offset: 0x8BBCA1C VA: 0x8BBCA1C
	private static void GetGUID(Type type, byte[] guid) { }

	// RVA: 0x8BBCA20 Offset: 0x8BBCA20 VA: 0x8BBCA20 Slot: 165
	public override Guid get_GUID() { }

	// RVA: 0x8BBCACC Offset: 0x8BBCACC VA: 0x8BBCACC
	internal void GetPacking(out int packing, out int size) { }

	// RVA: 0x8BBCAD0 Offset: 0x8BBCAD0 VA: 0x8BBCAD0
	internal static Type GetTypeFromCLSIDImpl(Guid clsid, string server, bool throwOnError) { }

	// RVA: 0x8BBCB24 Offset: 0x8BBCB24 VA: 0x8BBCB24 Slot: 164
	protected override TypeCode GetTypeCodeImpl() { }

	// RVA: 0x8BBCBA4 Offset: 0x8BBCBA4 VA: 0x8BBCBA4
	private static TypeCode GetTypeCodeImplInternal(Type type) { }

	// RVA: 0x8BBCBA8 Offset: 0x8BBCBA8 VA: 0x8BBCBA8
	internal static Type GetTypeFromProgIDImpl(string progID, string server, bool throwOnError) { }

	// RVA: 0x8BBCBFC Offset: 0x8BBCBFC VA: 0x8BBCBFC Slot: 3
	public override string ToString() { }

	// RVA: 0x8BBA9F8 Offset: 0x8BBA9F8 VA: 0x8BBA9F8
	private bool IsGenericCOMObjectImpl() { }

	// RVA: 0x8BBB414 Offset: 0x8BBB414 VA: 0x8BBB414
	private static object CreateInstanceInternal(Type type) { }

	// RVA: 0x8BBCC0C Offset: 0x8BBCC0C VA: 0x8BBCC0C Slot: 56
	public override MethodBase get_DeclaringMethod() { }

	// RVA: 0x8BBCC08 Offset: 0x8BBCC08 VA: 0x8BBCC08
	internal string getFullName(bool full_name, bool assembly_qualified) { }

	// RVA: 0x8BB8288 Offset: 0x8BB8288 VA: 0x8BB8288
	private Type[] GetGenericArgumentsInternal(bool runtimeArray) { }

	// RVA: 0x8BB737C Offset: 0x8BB737C VA: 0x8BB737C
	private GenericParameterAttributes GetGenericParameterAttributes() { }

	// RVA: 0x8BB89F4 Offset: 0x8BB89F4 VA: 0x8BB89F4
	private int GetGenericParameterPosition() { }

	// RVA: 0x8BBCC10 Offset: 0x8BBCC10 VA: 0x8BBCC10
	private IntPtr GetEvents_native(IntPtr name, RuntimeType.MemberListType listType) { }

	// RVA: 0x8BBCC14 Offset: 0x8BBCC14 VA: 0x8BBCC14
	private IntPtr GetFields_native(IntPtr name, BindingFlags bindingAttr, RuntimeType.MemberListType listType) { }

	// RVA: 0x8BB4540 Offset: 0x8BB4540 VA: 0x8BB4540
	private RuntimeFieldInfo[] GetFields_internal(string name, BindingFlags bindingAttr, RuntimeType.MemberListType listType, RuntimeType reflectedType) { }

	// RVA: 0x8BB4060 Offset: 0x8BB4060 VA: 0x8BB4060
	private RuntimeEventInfo[] GetEvents_internal(string name, BindingFlags bindingAttr, RuntimeType.MemberListType listType, RuntimeType reflectedType) { }

	// RVA: 0x8BBCC18 Offset: 0x8BBCC18 VA: 0x8BBCC18 Slot: 172
	public override Type[] GetInterfaces() { }

	// RVA: 0x8BBCC1C Offset: 0x8BBCC1C VA: 0x8BBCC1C
	private IntPtr GetNestedTypes_native(IntPtr name, BindingFlags bindingAttr, RuntimeType.MemberListType listType) { }

	// RVA: 0x8BB49EC Offset: 0x8BB49EC VA: 0x8BB49EC
	private RuntimeType[] GetNestedTypes_internal(string displayName, BindingFlags bindingAttr, RuntimeType.MemberListType listType) { }

	// RVA: 0x8BBCC20 Offset: 0x8BBCC20 VA: 0x8BBCC20 Slot: 52
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x8BBCC2C Offset: 0x8BBCC2C VA: 0x8BBCC2C Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8BBCC30 Offset: 0x8BBCC30 VA: 0x8BBCC30 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8BBCC34 Offset: 0x8BBCC34 VA: 0x8BBCC34 Slot: 51
	public override string get_Namespace() { }

	// RVA: 0x8BBCC38 Offset: 0x8BBCC38 VA: 0x8BBCC38 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BBCD4C Offset: 0x8BBCD4C VA: 0x8BBCD4C Slot: 53
	public override string get_FullName() { }

	// RVA: 0x8BBCE80 Offset: 0x8BBCE80 VA: 0x8BBCE80 Slot: 17
	public sealed override bool HasSameMetadataDefinitionAs(MemberInfo other) { }

	// RVA: 0x8BBCEE0 Offset: 0x8BBCEE0 VA: 0x8BBCEE0 Slot: 71
	public override bool get_IsSZArray() { }

	// RVA: 0x8BBCF58 Offset: 0x8BBCF58 VA: 0x8BBCF58 Slot: 186
	internal override bool get_IsUserType() { }

	[ComVisible(true)]
	// RVA: 0x8BBCF60 Offset: 0x8BBCF60 VA: 0x8BBCF60 Slot: 48
	public override bool IsSubclassOf(Type type) { }

	// RVA: 0x8BBD06C Offset: 0x8BBD06C VA: 0x8BBD06C Slot: 73
	public override bool get_IsByRefLike() { }

	// RVA: 0x8BBD074 Offset: 0x8BBD074 VA: 0x8BBD074 Slot: 58
	public override bool get_IsTypeDefinition() { }

	// RVA: 0x8BBD07C Offset: 0x8BBD07C VA: 0x8BBD07C Slot: 146
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConv, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BBD38C Offset: 0x8BBD38C VA: 0x8BBD38C Slot: 147
	protected override MethodInfo GetMethodImpl(string name, int genericParameterCount, BindingFlags bindingAttr, Binder binder, CallingConventions callConv, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BBD0B0 Offset: 0x8BBD0B0 VA: 0x8BBD0B0
	private MethodInfo GetMethodImplCommon(string name, int genericParameterCount, BindingFlags bindingAttr, Binder binder, CallingConventions callConv, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BBD390 Offset: 0x8BBD390 VA: 0x8BBD390
	private RuntimeType.ListBuilder<MethodInfo> GetMethodCandidates(string name, int genericParameterCount, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup) { }

	// RVA: 0x8BBD62C Offset: 0x8BBD62C VA: 0x8BBD62C
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum MemberListType // TypeDefIndex: 40153
{

	// Fields
	public int value__; // 0x0
	public const RuntimeType.MemberListType All = 0;
	public const RuntimeType.MemberListType CaseSensitive = 1;
	public const RuntimeType.MemberListType CaseInsensitive = 2;
	public const RuntimeType.MemberListType HandleToInfo = 3;
}

// Dll : mscorlib.dll
// Namespace: 
[DefaultMember("Item")]
private struct ListBuilder<T> // TypeDefIndex: 40154
{

	// Fields
	private T[] _items; // 0x0
	private T _item; // 0x0
	private int _count; // 0x0
	private int _capacity; // 0x0

	// Properties
	public T Item { get; }
	public int Count { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82257A4 Offset: 0x82257A4 VA: 0x82257A4
	|-RuntimeType.ListBuilder<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225810 Offset: 0x8225810 VA: 0x8225810
	|-RuntimeType.ListBuilder<object>.get_Item
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225880 Offset: 0x8225880 VA: 0x8225880
	|-RuntimeType.ListBuilder<object>.ToArray
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(object[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82259D8 Offset: 0x82259D8 VA: 0x82259D8
	|-RuntimeType.ListBuilder<object>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225A98 Offset: 0x8225A98 VA: 0x8225A98
	|-RuntimeType.ListBuilder<object>.get_Count
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8225AA8 Offset: 0x8225AA8 VA: 0x8225AA8
	|-RuntimeType.ListBuilder<object>.Add
	*/
}
