// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public abstract class Type : MemberInfo, IReflect, _Type // TypeDefIndex: 40084
{

	// Fields
	private static Binder s_defaultBinder; // 0x0
	public static readonly char Delimiter; // 0x8
	public static readonly Type[] EmptyTypes; // 0x10
	public static readonly object Missing; // 0x18
	public static readonly MemberFilter FilterAttribute; // 0x20
	public static readonly MemberFilter FilterName; // 0x28
	public static readonly MemberFilter FilterNameIgnoreCase; // 0x30
	private const BindingFlags DefaultLookup = 28;
	internal RuntimeTypeHandle _impl; // 0x10
	internal const string DefaultTypeNameWhenMissingMetadata = "UnknownType";

	// Properties
	public virtual bool IsSerializable { get; }
	public virtual bool ContainsGenericParameters { get; }
	public bool IsVisible { get; }
	public override MemberTypes MemberType { get; }
	public abstract string Namespace { get; }
	public abstract string AssemblyQualifiedName { get; }
	public abstract string FullName { get; }
	public abstract Assembly Assembly { get; }
	public abstract Module Module { get; }
	public bool IsNested { get; }
	public override Type DeclaringType { get; }
	public virtual MethodBase DeclaringMethod { get; }
	public override Type ReflectedType { get; }
	public abstract Type UnderlyingSystemType { get; }
	public virtual bool IsTypeDefinition { get; }
	public bool IsArray { get; }
	public bool IsByRef { get; }
	public bool IsPointer { get; }
	public virtual bool IsConstructedGenericType { get; }
	public virtual bool IsGenericParameter { get; }
	public virtual bool IsGenericTypeParameter { get; }
	public virtual bool IsGenericMethodParameter { get; }
	public virtual bool IsGenericType { get; }
	public virtual bool IsGenericTypeDefinition { get; }
	public virtual bool IsSZArray { get; }
	public virtual bool IsVariableBoundArray { get; }
	public virtual bool IsByRefLike { get; }
	public bool HasElementType { get; }
	public virtual Type[] GenericTypeArguments { get; }
	public virtual int GenericParameterPosition { get; }
	public virtual GenericParameterAttributes GenericParameterAttributes { get; }
	public TypeAttributes Attributes { get; }
	public bool IsAbstract { get; }
	public bool IsImport { get; }
	public bool IsSealed { get; }
	public bool IsSpecialName { get; }
	public bool IsClass { get; }
	public bool IsNestedAssembly { get; }
	public bool IsNestedFamANDAssem { get; }
	public bool IsNestedFamily { get; }
	public bool IsNestedFamORAssem { get; }
	public bool IsNestedPrivate { get; }
	public bool IsNestedPublic { get; }
	public bool IsNotPublic { get; }
	public bool IsPublic { get; }
	public bool IsAutoLayout { get; }
	public bool IsExplicitLayout { get; }
	public bool IsLayoutSequential { get; }
	public bool IsAnsiClass { get; }
	public bool IsAutoClass { get; }
	public bool IsUnicodeClass { get; }
	public bool IsCOMObject { get; }
	public bool IsContextful { get; }
	public virtual bool IsCollectible { get; }
	public virtual bool IsEnum { get; }
	public bool IsMarshalByRef { get; }
	public bool IsPrimitive { get; }
	public bool IsValueType { get; }
	public virtual bool IsSignatureType { get; }
	public virtual bool IsSecurityCritical { get; }
	public virtual bool IsSecuritySafeCritical { get; }
	public virtual bool IsSecurityTransparent { get; }
	public virtual StructLayoutAttribute StructLayoutAttribute { get; }
	public ConstructorInfo TypeInitializer { get; }
	public virtual RuntimeTypeHandle TypeHandle { get; }
	public abstract Guid GUID { get; }
	public abstract Type BaseType { get; }
	public static Binder DefaultBinder { get; }
	internal virtual bool IsUserType { get; }
	internal virtual bool IsSzArray { get; }
	public bool IsInterface { get; }
	internal string FullNameOrDefault { get; }
	internal string InternalNameIfAvailable { get; }
	internal string NameOrDefault { get; }

	// Methods

	// RVA: 0x8B838A4 Offset: 0x8B838A4 VA: 0x8B838A4 Slot: 41
	public virtual bool IsEnumDefined(object value) { }

	// RVA: 0x8B843D8 Offset: 0x8B843D8 VA: 0x8B843D8 Slot: 42
	public virtual string GetEnumName(object value) { }

	// RVA: 0x8B8461C Offset: 0x8B8461C VA: 0x8B8461C Slot: 43
	public virtual string[] GetEnumNames() { }

	// RVA: 0x8B84174 Offset: 0x8B84174 VA: 0x8B84174
	private Array GetEnumRawConstantValues() { }

	// RVA: 0x8B846D4 Offset: 0x8B846D4 VA: 0x8B846D4
	private void GetEnumData(out string[] enumNames, out Array enumValues) { }

	// RVA: 0x8B841A0 Offset: 0x8B841A0 VA: 0x8B841A0
	private static int BinarySearch(Array array, object value) { }

	// RVA: 0x8B83CF8 Offset: 0x8B83CF8 VA: 0x8B83CF8
	internal static bool IsIntegerType(Type t) { }

	// RVA: 0x8B84E00 Offset: 0x8B84E00 VA: 0x8B84E00 Slot: 44
	public virtual bool get_IsSerializable() { }

	// RVA: 0x8B85128 Offset: 0x8B85128 VA: 0x8B85128 Slot: 45
	public virtual bool get_ContainsGenericParameters() { }

	// RVA: 0x8B852D4 Offset: 0x8B852D4 VA: 0x8B852D4
	internal Type GetRootElementType() { }

	// RVA: 0x8B85340 Offset: 0x8B85340 VA: 0x8B85340
	public bool get_IsVisible() { }

	// RVA: 0x8B8567C Offset: 0x8B8567C VA: 0x8B8567C Slot: 46
	public virtual Type[] FindInterfaces(TypeFilter filter, object filterCriteria) { }

	// RVA: 0x8B8594C Offset: 0x8B8594C VA: 0x8B8594C Slot: 47
	public virtual MemberInfo[] FindMembers(MemberTypes memberType, BindingFlags bindingAttr, MemberFilter filter, object filterCriteria) { }

	[ComVisible(true)]
	// RVA: 0x8B86320 Offset: 0x8B86320 VA: 0x8B86320 Slot: 48
	public virtual bool IsSubclassOf(Type c) { }

	// RVA: 0x8B86418 Offset: 0x8B86418 VA: 0x8B86418 Slot: 49
	public virtual bool IsAssignableFrom(Type c) { }

	// RVA: 0x8B86790 Offset: 0x8B86790 VA: 0x8B86790
	internal bool ImplementInterface(Type ifaceType) { }

	// RVA: 0x8B868F8 Offset: 0x8B868F8 VA: 0x8B868F8
	private static bool FilterAttributeImpl(MemberInfo m, object filterCriteria) { }

	// RVA: 0x8B86CA4 Offset: 0x8B86CA4 VA: 0x8B86CA4
	private static bool FilterNameImpl(MemberInfo m, object filterCriteria) { }

	// RVA: 0x8B86E40 Offset: 0x8B86E40 VA: 0x8B86E40
	private static bool FilterNameIgnoreCaseImpl(MemberInfo m, object filterCriteria) { }

	// RVA: 0x8B87000 Offset: 0x8B87000 VA: 0x8B87000
	protected void .ctor() { }

	// RVA: 0x8B87008 Offset: 0x8B87008 VA: 0x8B87008 Slot: 12
	public override MemberTypes get_MemberType() { }

	// RVA: 0x8B87010 Offset: 0x8B87010 VA: 0x8B87010 Slot: 50
	public Type GetType() { }

	//  Slot: 51
	public abstract string get_Namespace();

	//  Slot: 52
	public abstract string get_AssemblyQualifiedName();

	//  Slot: 53
	public abstract string get_FullName();

	//  Slot: 54
	public abstract Assembly get_Assembly();

	//  Slot: 55
	public abstract Module get_Module();

	// RVA: 0x8B8559C Offset: 0x8B8559C VA: 0x8B8559C
	public bool get_IsNested() { }

	// RVA: 0x8B87018 Offset: 0x8B87018 VA: 0x8B87018 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8B87020 Offset: 0x8B87020 VA: 0x8B87020 Slot: 56
	public virtual MethodBase get_DeclaringMethod() { }

	// RVA: 0x8B87028 Offset: 0x8B87028 VA: 0x8B87028 Slot: 15
	public override Type get_ReflectedType() { }

	//  Slot: 57
	public abstract Type get_UnderlyingSystemType();

	// RVA: 0x8B87030 Offset: 0x8B87030 VA: 0x8B87030 Slot: 58
	public virtual bool get_IsTypeDefinition() { }

	// RVA: 0x8B870B4 Offset: 0x8B870B4 VA: 0x8B870B4 Slot: 59
	public bool get_IsArray() { }

	//  Slot: 60
	protected abstract bool IsArrayImpl();

	// RVA: 0x8B870E8 Offset: 0x8B870E8 VA: 0x8B870E8 Slot: 61
	public bool get_IsByRef() { }

	//  Slot: 62
	protected abstract bool IsByRefImpl();

	// RVA: 0x8B8711C Offset: 0x8B8711C VA: 0x8B8711C Slot: 63
	public bool get_IsPointer() { }

	//  Slot: 64
	protected abstract bool IsPointerImpl();

	// RVA: 0x8B87150 Offset: 0x8B87150 VA: 0x8B87150 Slot: 65
	public virtual bool get_IsConstructedGenericType() { }

	// RVA: 0x8B8717C Offset: 0x8B8717C VA: 0x8B8717C Slot: 66
	public virtual bool get_IsGenericParameter() { }

	// RVA: 0x8B87184 Offset: 0x8B87184 VA: 0x8B87184 Slot: 67
	public virtual bool get_IsGenericTypeParameter() { }

	// RVA: 0x8B871F0 Offset: 0x8B871F0 VA: 0x8B871F0 Slot: 68
	public virtual bool get_IsGenericMethodParameter() { }

	// RVA: 0x8B8725C Offset: 0x8B8725C VA: 0x8B8725C Slot: 69
	public virtual bool get_IsGenericType() { }

	// RVA: 0x8B87264 Offset: 0x8B87264 VA: 0x8B87264 Slot: 70
	public virtual bool get_IsGenericTypeDefinition() { }

	// RVA: 0x8B8726C Offset: 0x8B8726C VA: 0x8B8726C Slot: 71
	public virtual bool get_IsSZArray() { }

	// RVA: 0x8B87298 Offset: 0x8B87298 VA: 0x8B87298 Slot: 72
	public virtual bool get_IsVariableBoundArray() { }

	// RVA: 0x8B872F4 Offset: 0x8B872F4 VA: 0x8B872F4 Slot: 73
	public virtual bool get_IsByRefLike() { }

	// RVA: 0x8B852A0 Offset: 0x8B852A0 VA: 0x8B852A0 Slot: 74
	public bool get_HasElementType() { }

	//  Slot: 75
	protected abstract bool HasElementTypeImpl();

	//  Slot: 76
	public abstract Type GetElementType();

	// RVA: 0x8B87348 Offset: 0x8B87348 VA: 0x8B87348 Slot: 77
	public virtual int GetArrayRank() { }

	// RVA: 0x8B8739C Offset: 0x8B8739C VA: 0x8B8739C Slot: 78
	public virtual Type GetGenericTypeDefinition() { }

	// RVA: 0x8B873F0 Offset: 0x8B873F0 VA: 0x8B873F0 Slot: 79
	public virtual Type[] get_GenericTypeArguments() { }

	// RVA: 0x8B8749C Offset: 0x8B8749C VA: 0x8B8749C Slot: 80
	public virtual Type[] GetGenericArguments() { }

	// RVA: 0x8B874F0 Offset: 0x8B874F0 VA: 0x8B874F0 Slot: 81
	public virtual int get_GenericParameterPosition() { }

	// RVA: 0x8B87544 Offset: 0x8B87544 VA: 0x8B87544 Slot: 82
	public virtual GenericParameterAttributes get_GenericParameterAttributes() { }

	// RVA: 0x8B87584 Offset: 0x8B87584 VA: 0x8B87584 Slot: 83
	public virtual Type[] GetGenericParameterConstraints() { }

	// RVA: 0x8B87624 Offset: 0x8B87624 VA: 0x8B87624 Slot: 84
	public TypeAttributes get_Attributes() { }

	//  Slot: 85
	protected abstract TypeAttributes GetAttributeFlagsImpl();

	// RVA: 0x8B87658 Offset: 0x8B87658 VA: 0x8B87658 Slot: 86
	public bool get_IsAbstract() { }

	// RVA: 0x8B87694 Offset: 0x8B87694 VA: 0x8B87694 Slot: 87
	public bool get_IsImport() { }

	// RVA: 0x8B876D0 Offset: 0x8B876D0 VA: 0x8B876D0 Slot: 88
	public bool get_IsSealed() { }

	// RVA: 0x8B8770C Offset: 0x8B8770C VA: 0x8B8770C Slot: 89
	public bool get_IsSpecialName() { }

	// RVA: 0x8B87748 Offset: 0x8B87748 VA: 0x8B87748 Slot: 90
	public bool get_IsClass() { }

	// RVA: 0x8B877E8 Offset: 0x8B877E8 VA: 0x8B877E8 Slot: 91
	public bool get_IsNestedAssembly() { }

	// RVA: 0x8B8782C Offset: 0x8B8782C VA: 0x8B8782C Slot: 92
	public bool get_IsNestedFamANDAssem() { }

	// RVA: 0x8B87870 Offset: 0x8B87870 VA: 0x8B87870 Slot: 93
	public bool get_IsNestedFamily() { }

	// RVA: 0x8B878B4 Offset: 0x8B878B4 VA: 0x8B878B4 Slot: 94
	public bool get_IsNestedFamORAssem() { }

	// RVA: 0x8B878F8 Offset: 0x8B878F8 VA: 0x8B878F8 Slot: 95
	public bool get_IsNestedPrivate() { }

	// RVA: 0x8B85558 Offset: 0x8B85558 VA: 0x8B85558 Slot: 96
	public bool get_IsNestedPublic() { }

	// RVA: 0x8B8793C Offset: 0x8B8793C VA: 0x8B8793C Slot: 97
	public bool get_IsNotPublic() { }

	// RVA: 0x8B85638 Offset: 0x8B85638 VA: 0x8B85638 Slot: 98
	public bool get_IsPublic() { }

	// RVA: 0x8B8797C Offset: 0x8B8797C VA: 0x8B8797C Slot: 99
	public bool get_IsAutoLayout() { }

	// RVA: 0x8B879BC Offset: 0x8B879BC VA: 0x8B879BC Slot: 100
	public bool get_IsExplicitLayout() { }

	// RVA: 0x8B87A00 Offset: 0x8B87A00 VA: 0x8B87A00 Slot: 101
	public bool get_IsLayoutSequential() { }

	// RVA: 0x8B87A44 Offset: 0x8B87A44 VA: 0x8B87A44 Slot: 102
	public bool get_IsAnsiClass() { }

	// RVA: 0x8B87A84 Offset: 0x8B87A84 VA: 0x8B87A84 Slot: 103
	public bool get_IsAutoClass() { }

	// RVA: 0x8B87AC8 Offset: 0x8B87AC8 VA: 0x8B87AC8 Slot: 104
	public bool get_IsUnicodeClass() { }

	// RVA: 0x8B87B0C Offset: 0x8B87B0C VA: 0x8B87B0C Slot: 105
	public bool get_IsCOMObject() { }

	//  Slot: 106
	protected abstract bool IsCOMObjectImpl();

	// RVA: 0x8B87B40 Offset: 0x8B87B40 VA: 0x8B87B40 Slot: 107
	public bool get_IsContextful() { }

	// RVA: 0x8B87B74 Offset: 0x8B87B74 VA: 0x8B87B74 Slot: 108
	protected virtual bool IsContextfulImpl() { }

	// RVA: 0x8B87C94 Offset: 0x8B87C94 VA: 0x8B87C94 Slot: 109
	public virtual bool get_IsCollectible() { }

	// RVA: 0x8B87C9C Offset: 0x8B87C9C VA: 0x8B87C9C Slot: 110
	public virtual bool get_IsEnum() { }

	// RVA: 0x8B87DB8 Offset: 0x8B87DB8 VA: 0x8B87DB8 Slot: 111
	public bool get_IsMarshalByRef() { }

	// RVA: 0x8B87DEC Offset: 0x8B87DEC VA: 0x8B87DEC Slot: 112
	protected virtual bool IsMarshalByRefImpl() { }

	// RVA: 0x8B87F0C Offset: 0x8B87F0C VA: 0x8B87F0C Slot: 113
	public bool get_IsPrimitive() { }

	//  Slot: 114
	protected abstract bool IsPrimitiveImpl();

	// RVA: 0x8B877B4 Offset: 0x8B877B4 VA: 0x8B877B4 Slot: 115
	public bool get_IsValueType() { }

	// RVA: 0x8B87F40 Offset: 0x8B87F40 VA: 0x8B87F40 Slot: 116
	protected virtual bool IsValueTypeImpl() { }

	// RVA: 0x8B8805C Offset: 0x8B8805C VA: 0x8B8805C Slot: 117
	public virtual bool get_IsSignatureType() { }

	// RVA: 0x8B88064 Offset: 0x8B88064 VA: 0x8B88064 Slot: 118
	public virtual bool get_IsSecurityCritical() { }

	// RVA: 0x8B88090 Offset: 0x8B88090 VA: 0x8B88090 Slot: 119
	public virtual bool get_IsSecuritySafeCritical() { }

	// RVA: 0x8B880BC Offset: 0x8B880BC VA: 0x8B880BC Slot: 120
	public virtual bool get_IsSecurityTransparent() { }

	// RVA: 0x8B880E8 Offset: 0x8B880E8 VA: 0x8B880E8 Slot: 121
	public virtual StructLayoutAttribute get_StructLayoutAttribute() { }

	// RVA: 0x8B88128 Offset: 0x8B88128 VA: 0x8B88128 Slot: 122
	public ConstructorInfo get_TypeInitializer() { }

	[ComVisible(true)]
	// RVA: 0x8B881BC Offset: 0x8B881BC VA: 0x8B881BC Slot: 123
	public ConstructorInfo GetConstructor(Type[] types) { }

	[ComVisible(true)]
	// RVA: 0x8B881D4 Offset: 0x8B881D4 VA: 0x8B881D4 Slot: 124
	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(true)]
	// RVA: 0x8B881E4 Offset: 0x8B881E4 VA: 0x8B881E4 Slot: 125
	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	//  Slot: 126
	protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	[ComVisible(true)]
	// RVA: 0x8B88338 Offset: 0x8B88338 VA: 0x8B88338 Slot: 127
	public ConstructorInfo[] GetConstructors() { }

	[ComVisible(true)]
	//  Slot: 128
	public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

	// RVA: 0x8B88370 Offset: 0x8B88370 VA: 0x8B88370 Slot: 129
	public EventInfo GetEvent(string name) { }

	//  Slot: 130
	public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr);

	// RVA: 0x8B883B0 Offset: 0x8B883B0 VA: 0x8B883B0 Slot: 131
	public virtual EventInfo[] GetEvents() { }

	//  Slot: 132
	public abstract EventInfo[] GetEvents(BindingFlags bindingAttr);

	// RVA: 0x8B883E8 Offset: 0x8B883E8 VA: 0x8B883E8 Slot: 133
	public FieldInfo GetField(string name) { }

	//  Slot: 134
	public abstract FieldInfo GetField(string name, BindingFlags bindingAttr);

	// RVA: 0x8B88428 Offset: 0x8B88428 VA: 0x8B88428 Slot: 135
	public FieldInfo[] GetFields() { }

	//  Slot: 136
	public abstract FieldInfo[] GetFields(BindingFlags bindingAttr);

	// RVA: 0x8B88460 Offset: 0x8B88460 VA: 0x8B88460 Slot: 137
	public MemberInfo[] GetMember(string name) { }

	// RVA: 0x8B884A0 Offset: 0x8B884A0 VA: 0x8B884A0 Slot: 138
	public virtual MemberInfo[] GetMember(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8B884F0 Offset: 0x8B884F0 VA: 0x8B884F0 Slot: 139
	public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	// RVA: 0x8B88544 Offset: 0x8B88544 VA: 0x8B88544 Slot: 140
	public MemberInfo[] GetMembers() { }

	//  Slot: 141
	public abstract MemberInfo[] GetMembers(BindingFlags bindingAttr);

	// RVA: 0x8B8857C Offset: 0x8B8857C VA: 0x8B8857C Slot: 142
	public MethodInfo GetMethod(string name) { }

	// RVA: 0x8B88584 Offset: 0x8B88584 VA: 0x8B88584 Slot: 26
	public MethodInfo GetMethod(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8B88630 Offset: 0x8B88630 VA: 0x8B88630 Slot: 143
	public MethodInfo GetMethod(string name, Type[] types) { }

	// RVA: 0x8B88648 Offset: 0x8B88648 VA: 0x8B88648 Slot: 144
	public MethodInfo GetMethod(string name, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8B88660 Offset: 0x8B88660 VA: 0x8B88660 Slot: 25
	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8B88670 Offset: 0x8B88670 VA: 0x8B88670 Slot: 145
	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	//  Slot: 146
	protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	// RVA: 0x8B887FC Offset: 0x8B887FC VA: 0x8B887FC
	public MethodInfo GetMethod(string name, int genericParameterCount, Type[] types) { }

	// RVA: 0x8B8882C Offset: 0x8B8882C VA: 0x8B8882C
	public MethodInfo GetMethod(string name, int genericParameterCount, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8B8885C Offset: 0x8B8885C VA: 0x8B8885C
	public MethodInfo GetMethod(string name, int genericParameterCount, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8B88884 Offset: 0x8B88884 VA: 0x8B88884
	public MethodInfo GetMethod(string name, int genericParameterCount, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8B88A80 Offset: 0x8B88A80 VA: 0x8B88A80 Slot: 147
	protected virtual MethodInfo GetMethodImpl(string name, int genericParameterCount, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8B88AC0 Offset: 0x8B88AC0 VA: 0x8B88AC0 Slot: 148
	public MethodInfo[] GetMethods() { }

	//  Slot: 149
	public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr);

	// RVA: 0x8B88AF8 Offset: 0x8B88AF8 VA: 0x8B88AF8 Slot: 150
	public Type GetNestedType(string name) { }

	//  Slot: 151
	public abstract Type GetNestedType(string name, BindingFlags bindingAttr);

	// RVA: 0x8B88B38 Offset: 0x8B88B38 VA: 0x8B88B38 Slot: 152
	public Type[] GetNestedTypes() { }

	//  Slot: 153
	public abstract Type[] GetNestedTypes(BindingFlags bindingAttr);

	// RVA: 0x8B88B70 Offset: 0x8B88B70 VA: 0x8B88B70 Slot: 154
	public PropertyInfo GetProperty(string name) { }

	// RVA: 0x8B88B78 Offset: 0x8B88B78 VA: 0x8B88B78 Slot: 30
	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8B88C24 Offset: 0x8B88C24 VA: 0x8B88C24 Slot: 155
	public PropertyInfo GetProperty(string name, Type returnType) { }

	// RVA: 0x8B88D28 Offset: 0x8B88D28 VA: 0x8B88D28 Slot: 156
	public PropertyInfo GetProperty(string name, Type[] types) { }

	// RVA: 0x8B88D40 Offset: 0x8B88D40 VA: 0x8B88D40 Slot: 157
	public PropertyInfo GetProperty(string name, Type returnType, Type[] types) { }

	// RVA: 0x8B88D58 Offset: 0x8B88D58 VA: 0x8B88D58 Slot: 158
	public PropertyInfo GetProperty(string name, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8B88D70 Offset: 0x8B88D70 VA: 0x8B88D70 Slot: 31
	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	//  Slot: 159
	protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

	// RVA: 0x8B88E60 Offset: 0x8B88E60 VA: 0x8B88E60 Slot: 160
	public PropertyInfo[] GetProperties() { }

	//  Slot: 161
	public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr);

	// RVA: 0x8B88E98 Offset: 0x8B88E98 VA: 0x8B88E98 Slot: 162
	public virtual MemberInfo[] GetDefaultMembers() { }

	// RVA: 0x8B88EC4 Offset: 0x8B88EC4 VA: 0x8B88EC4 Slot: 163
	public virtual RuntimeTypeHandle get_TypeHandle() { }

	// RVA: 0x8B88F04 Offset: 0x8B88F04 VA: 0x8B88F04
	public static RuntimeTypeHandle GetTypeHandle(object o) { }

	// RVA: 0x8B88F9C Offset: 0x8B88F9C VA: 0x8B88F9C
	public static Type[] GetTypeArray(object[] args) { }

	// RVA: 0x8B89128 Offset: 0x8B89128 VA: 0x8B89128
	public static TypeCode GetTypeCode(Type type) { }

	// RVA: 0x8B891C4 Offset: 0x8B891C4 VA: 0x8B891C4 Slot: 164
	protected virtual TypeCode GetTypeCodeImpl() { }

	//  Slot: 165
	public abstract Guid get_GUID();

	// RVA: 0x8B8935C Offset: 0x8B8935C VA: 0x8B8935C
	public static Type GetTypeFromCLSID(Guid clsid) { }

	// RVA: 0x8B894BC Offset: 0x8B894BC VA: 0x8B894BC
	public static Type GetTypeFromCLSID(Guid clsid, bool throwOnError) { }

	// RVA: 0x8B895A4 Offset: 0x8B895A4 VA: 0x8B895A4
	public static Type GetTypeFromCLSID(Guid clsid, string server) { }

	// RVA: 0x8B8968C Offset: 0x8B8968C VA: 0x8B8968C
	public static Type GetTypeFromProgID(string progID) { }

	// RVA: 0x8B897DC Offset: 0x8B897DC VA: 0x8B897DC
	public static Type GetTypeFromProgID(string progID, bool throwOnError) { }

	// RVA: 0x8B898B4 Offset: 0x8B898B4 VA: 0x8B898B4
	public static Type GetTypeFromProgID(string progID, string server) { }

	//  Slot: 166
	public abstract Type get_BaseType();

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8B8998C Offset: 0x8B8998C VA: 0x8B8998C Slot: 167
	public object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8B89A10 Offset: 0x8B89A10 VA: 0x8B89A10 Slot: 168
	public object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, CultureInfo culture) { }

	//  Slot: 169
	public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

	// RVA: 0x8B89AA0 Offset: 0x8B89AA0 VA: 0x8B89AA0 Slot: 170
	public Type GetInterface(string name) { }

	//  Slot: 171
	public abstract Type GetInterface(string name, bool ignoreCase);

	//  Slot: 172
	public abstract Type[] GetInterfaces();

	[ComVisible(true)]
	// RVA: 0x8B89AE0 Offset: 0x8B89AE0 VA: 0x8B89AE0 Slot: 173
	public virtual InterfaceMapping GetInterfaceMap(Type interfaceType) { }

	// RVA: 0x8B89B34 Offset: 0x8B89B34 VA: 0x8B89B34 Slot: 174
	public virtual bool IsInstanceOfType(object o) { }

	// RVA: 0x8B89B88 Offset: 0x8B89B88 VA: 0x8B89B88 Slot: 175
	public virtual bool IsEquivalentTo(Type other) { }

	// RVA: 0x8B89C14 Offset: 0x8B89C14 VA: 0x8B89C14 Slot: 176
	public virtual Type GetEnumUnderlyingType() { }

	// RVA: 0x8B89D20 Offset: 0x8B89D20 VA: 0x8B89D20 Slot: 177
	public virtual Array GetEnumValues() { }

	// RVA: 0x8B89DCC Offset: 0x8B89DCC VA: 0x8B89DCC Slot: 178
	public virtual Type MakeArrayType() { }

	// RVA: 0x8B89E0C Offset: 0x8B89E0C VA: 0x8B89E0C Slot: 179
	public virtual Type MakeArrayType(int rank) { }

	// RVA: 0x8B89E4C Offset: 0x8B89E4C VA: 0x8B89E4C Slot: 180
	public virtual Type MakeByRefType() { }

	// RVA: 0x8B89E8C Offset: 0x8B89E8C VA: 0x8B89E8C Slot: 181
	public virtual Type MakeGenericType(Type[] typeArguments) { }

	// RVA: 0x8B89EE0 Offset: 0x8B89EE0 VA: 0x8B89EE0 Slot: 182
	public virtual Type MakePointerType() { }

	// RVA: 0x8B89F20 Offset: 0x8B89F20 VA: 0x8B89F20
	public static Type MakeGenericSignatureType(Type genericTypeDefinition, Type[] typeArguments) { }

	// RVA: 0x8B89F90 Offset: 0x8B89F90 VA: 0x8B89F90
	public static Type MakeGenericMethodParameter(int position) { }

	// RVA: 0x8B8A050 Offset: 0x8B8A050 VA: 0x8B8A050 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B8A0C4 Offset: 0x8B8A0C4 VA: 0x8B8A0C4 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8B8A17C Offset: 0x8B8A17C VA: 0x8B8A17C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B8A1F4 Offset: 0x8B8A1F4 VA: 0x8B8A1F4 Slot: 183
	public virtual bool Equals(Type o) { }

	// RVA: 0x8B8A2C0 Offset: 0x8B8A2C0 VA: 0x8B8A2C0
	public static Binder get_DefaultBinder() { }

	// RVA: 0x8B8A3C0 Offset: 0x8B8A3C0 VA: 0x8B8A3C0 Slot: 184
	internal virtual Type InternalResolve() { }

	// RVA: 0x8B8A3F4 Offset: 0x8B8A3F4 VA: 0x8B8A3F4 Slot: 185
	internal virtual Type RuntimeResolve() { }

	// RVA: 0x8B8A434 Offset: 0x8B8A434 VA: 0x8B8A434 Slot: 186
	internal virtual bool get_IsUserType() { }

	// RVA: 0x8B8A43C Offset: 0x8B8A43C VA: 0x8B8A43C Slot: 187
	internal virtual MethodInfo GetMethod(MethodInfo fromNoninstanciated) { }

	// RVA: 0x8B8A490 Offset: 0x8B8A490 VA: 0x8B8A490 Slot: 188
	internal virtual ConstructorInfo GetConstructor(ConstructorInfo fromNoninstanciated) { }

	// RVA: 0x8B8A4E4 Offset: 0x8B8A4E4 VA: 0x8B8A4E4 Slot: 189
	internal virtual FieldInfo GetField(FieldInfo fromNoninstanciated) { }

	// RVA: 0x8B76B34 Offset: 0x8B76B34 VA: 0x8B76B34
	public static Type GetTypeFromHandle(RuntimeTypeHandle handle) { }

	// RVA: 0x8B8A538 Offset: 0x8B8A538 VA: 0x8B8A538
	private static Type internal_from_handle(IntPtr handle) { }

	// RVA: 0x8B8A53C Offset: 0x8B8A53C VA: 0x8B8A53C Slot: 190
	internal virtual RuntimeTypeHandle GetTypeHandleInternal() { }

	// RVA: 0x8B8A570 Offset: 0x8B8A570 VA: 0x8B8A570 Slot: 191
	internal virtual bool HasProxyAttributeImpl() { }

	// RVA: 0x8B8A578 Offset: 0x8B8A578 VA: 0x8B8A578 Slot: 192
	internal virtual bool get_IsSzArray() { }

	// RVA: 0x8B8A580 Offset: 0x8B8A580 VA: 0x8B8A580
	internal string FormatTypeName() { }

	// RVA: 0x8B8A5B8 Offset: 0x8B8A5B8 VA: 0x8B8A5B8 Slot: 193
	internal virtual string FormatTypeName(bool serialization) { }

	// RVA: 0x8B8669C Offset: 0x8B8669C VA: 0x8B8669C Slot: 194
	public bool get_IsInterface() { }

	// RVA: 0x8B8A5F8 Offset: 0x8B8A5F8 VA: 0x8B8A5F8
	public static Type GetType(string typeName, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x8B8A690 Offset: 0x8B8A690 VA: 0x8B8A690
	public static Type GetType(string typeName, bool throwOnError) { }

	// RVA: 0x8B8A71C Offset: 0x8B8A71C VA: 0x8B8A71C
	public static Type GetType(string typeName) { }

	// RVA: 0x8B8A7A4 Offset: 0x8B8A7A4 VA: 0x8B8A7A4
	public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver) { }

	// RVA: 0x8B8A7D8 Offset: 0x8B8A7D8 VA: 0x8B8A7D8
	public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError) { }

	// RVA: 0x8B8A808 Offset: 0x8B8A808 VA: 0x8B8A808
	public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x8B83CEC Offset: 0x8B83CEC VA: 0x8B83CEC
	public static bool op_Equality(Type left, Type right) { }

	// RVA: 0x8B8511C Offset: 0x8B8511C VA: 0x8B8511C
	public static bool op_Inequality(Type left, Type right) { }

	// RVA: 0x8B8A834 Offset: 0x8B8A834 VA: 0x8B8A834
	public static Type ReflectionOnlyGetType(string typeName, bool throwIfNotFound, bool ignoreCase) { }

	// RVA: 0x8B89438 Offset: 0x8B89438 VA: 0x8B89438
	public static Type GetTypeFromCLSID(Guid clsid, string server, bool throwOnError) { }

	// RVA: 0x8B89760 Offset: 0x8B89760 VA: 0x8B89760
	public static Type GetTypeFromProgID(string progID, string server, bool throwOnError) { }

	// RVA: 0x8B8A8CC Offset: 0x8B8A8CC VA: 0x8B8A8CC
	internal string get_FullNameOrDefault() { }

	// RVA: 0x8B8507C Offset: 0x8B8507C VA: 0x8B8507C
	internal bool IsRuntimeImplemented() { }

	// RVA: 0x8B8AA44 Offset: 0x8B8AA44 VA: 0x8B8AA44 Slot: 195
	internal virtual string InternalGetNameIfAvailable(ref Type rootCauseForFailure) { }

	// RVA: 0x8B8A9FC Offset: 0x8B8A9FC VA: 0x8B8A9FC
	internal string get_InternalNameIfAvailable() { }

	// RVA: 0x8B8AA78 Offset: 0x8B8AA78 VA: 0x8B8AA78
	internal string get_NameOrDefault() { }

	// RVA: 0x8B8AAFC Offset: 0x8B8AAFC VA: 0x8B8AAFC
	private static void .cctor() { }

	// RVA: 0x8B8ACB0 Offset: 0x8B8ACB0 VA: 0x8B8ACB0 Slot: 39
	private void System.Runtime.InteropServices._Type.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8B8ACEC Offset: 0x8B8ACEC VA: 0x8B8ACEC Slot: 38
	private void System.Runtime.InteropServices._Type.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8B8AD28 Offset: 0x8B8AD28 VA: 0x8B8AD28 Slot: 37
	private void System.Runtime.InteropServices._Type.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8B8AD64 Offset: 0x8B8AD64 VA: 0x8B8AD64 Slot: 40
	private void System.Runtime.InteropServices._Type.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
