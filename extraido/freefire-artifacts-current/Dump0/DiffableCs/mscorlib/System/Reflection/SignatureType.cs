// Dll : mscorlib.dll
// Namespace: System.Reflection
internal abstract class SignatureType : Type // TypeDefIndex: 41039
{

	// Properties
	public sealed override bool IsSignatureType { get; }
	public abstract override bool IsTypeDefinition { get; }
	public abstract override bool IsSZArray { get; }
	public abstract override bool IsVariableBoundArray { get; }
	public abstract override bool IsByRefLike { get; }
	public sealed override bool IsGenericType { get; }
	public abstract override bool IsGenericTypeDefinition { get; }
	public abstract override bool IsConstructedGenericType { get; }
	public abstract override bool IsGenericParameter { get; }
	public abstract override bool IsGenericTypeParameter { get; }
	public abstract override bool IsGenericMethodParameter { get; }
	public abstract override bool ContainsGenericParameters { get; }
	public sealed override MemberTypes MemberType { get; }
	public abstract override Type[] GenericTypeArguments { get; }
	public abstract override int GenericParameterPosition { get; }
	internal abstract SignatureType ElementType { get; }
	public sealed override Type UnderlyingSystemType { get; }
	public abstract override string Name { get; }
	public abstract override string Namespace { get; }
	public sealed override string FullName { get; }
	public sealed override string AssemblyQualifiedName { get; }
	public sealed override Assembly Assembly { get; }
	public sealed override Module Module { get; }
	public sealed override Type ReflectedType { get; }
	public sealed override Type BaseType { get; }
	public sealed override int MetadataToken { get; }
	public sealed override Type DeclaringType { get; }
	public sealed override MethodBase DeclaringMethod { get; }
	public sealed override GenericParameterAttributes GenericParameterAttributes { get; }
	public sealed override Guid GUID { get; }
	public sealed override IEnumerable<CustomAttributeData> CustomAttributes { get; }
	public sealed override bool IsEnum { get; }
	public sealed override bool IsSecurityCritical { get; }
	public sealed override bool IsSecuritySafeCritical { get; }
	public sealed override bool IsSecurityTransparent { get; }
	public sealed override bool IsSerializable { get; }
	public sealed override StructLayoutAttribute StructLayoutAttribute { get; }
	public sealed override RuntimeTypeHandle TypeHandle { get; }

	// Methods

	// RVA: 0x8A70B34 Offset: 0x8A70B34 VA: 0x8A70B34 Slot: 117
	public sealed override bool get_IsSignatureType() { }

	//  Slot: 58
	public abstract override bool get_IsTypeDefinition();

	//  Slot: 75
	protected abstract override bool HasElementTypeImpl();

	//  Slot: 60
	protected abstract override bool IsArrayImpl();

	//  Slot: 71
	public abstract override bool get_IsSZArray();

	//  Slot: 72
	public abstract override bool get_IsVariableBoundArray();

	//  Slot: 62
	protected abstract override bool IsByRefImpl();

	//  Slot: 73
	public abstract override bool get_IsByRefLike();

	//  Slot: 64
	protected abstract override bool IsPointerImpl();

	// RVA: 0x8A70B3C Offset: 0x8A70B3C VA: 0x8A70B3C Slot: 69
	public sealed override bool get_IsGenericType() { }

	//  Slot: 70
	public abstract override bool get_IsGenericTypeDefinition();

	//  Slot: 65
	public abstract override bool get_IsConstructedGenericType();

	//  Slot: 66
	public abstract override bool get_IsGenericParameter();

	//  Slot: 67
	public abstract override bool get_IsGenericTypeParameter();

	//  Slot: 68
	public abstract override bool get_IsGenericMethodParameter();

	//  Slot: 45
	public abstract override bool get_ContainsGenericParameters();

	// RVA: 0x8A70BA0 Offset: 0x8A70BA0 VA: 0x8A70BA0 Slot: 12
	public sealed override MemberTypes get_MemberType() { }

	// RVA: 0x8A70BA8 Offset: 0x8A70BA8 VA: 0x8A70BA8 Slot: 178
	public sealed override Type MakeArrayType() { }

	// RVA: 0x8A70C64 Offset: 0x8A70C64 VA: 0x8A70C64 Slot: 179
	public sealed override Type MakeArrayType(int rank) { }

	// RVA: 0x8A70D68 Offset: 0x8A70D68 VA: 0x8A70D68 Slot: 180
	public sealed override Type MakeByRefType() { }

	// RVA: 0x8A70E18 Offset: 0x8A70E18 VA: 0x8A70E18 Slot: 182
	public sealed override Type MakePointerType() { }

	// RVA: 0x8A70EC8 Offset: 0x8A70EC8 VA: 0x8A70EC8 Slot: 181
	public sealed override Type MakeGenericType(Type[] typeArguments) { }

	// RVA: 0x8A70F1C Offset: 0x8A70F1C VA: 0x8A70F1C Slot: 76
	public sealed override Type GetElementType() { }

	//  Slot: 77
	public abstract override int GetArrayRank();

	//  Slot: 78
	public abstract override Type GetGenericTypeDefinition();

	//  Slot: 79
	public abstract override Type[] get_GenericTypeArguments();

	//  Slot: 80
	public abstract override Type[] GetGenericArguments();

	//  Slot: 81
	public abstract override int get_GenericParameterPosition();

	//  Slot: 196
	internal abstract SignatureType get_ElementType();

	// RVA: 0x8A70F50 Offset: 0x8A70F50 VA: 0x8A70F50 Slot: 57
	public sealed override Type get_UnderlyingSystemType() { }

	//  Slot: 13
	public abstract override string get_Name();

	//  Slot: 51
	public abstract override string get_Namespace();

	// RVA: 0x8A70F54 Offset: 0x8A70F54 VA: 0x8A70F54 Slot: 53
	public sealed override string get_FullName() { }

	// RVA: 0x8A70F5C Offset: 0x8A70F5C VA: 0x8A70F5C Slot: 52
	public sealed override string get_AssemblyQualifiedName() { }

	//  Slot: 3
	public abstract override string ToString();

	// RVA: 0x8A70F64 Offset: 0x8A70F64 VA: 0x8A70F64 Slot: 54
	public sealed override Assembly get_Assembly() { }

	// RVA: 0x8A70FB8 Offset: 0x8A70FB8 VA: 0x8A70FB8 Slot: 55
	public sealed override Module get_Module() { }

	// RVA: 0x8A7100C Offset: 0x8A7100C VA: 0x8A7100C Slot: 15
	public sealed override Type get_ReflectedType() { }

	// RVA: 0x8A71060 Offset: 0x8A71060 VA: 0x8A71060 Slot: 166
	public sealed override Type get_BaseType() { }

	// RVA: 0x8A710B4 Offset: 0x8A710B4 VA: 0x8A710B4 Slot: 172
	public sealed override Type[] GetInterfaces() { }

	// RVA: 0x8A71108 Offset: 0x8A71108 VA: 0x8A71108 Slot: 49
	public sealed override bool IsAssignableFrom(Type c) { }

	// RVA: 0x8A7115C Offset: 0x8A7115C VA: 0x8A7115C Slot: 23
	public sealed override int get_MetadataToken() { }

	// RVA: 0x8A711B0 Offset: 0x8A711B0 VA: 0x8A711B0 Slot: 17
	public sealed override bool HasSameMetadataDefinitionAs(MemberInfo other) { }

	// RVA: 0x8A71204 Offset: 0x8A71204 VA: 0x8A71204 Slot: 14
	public sealed override Type get_DeclaringType() { }

	// RVA: 0x8A71258 Offset: 0x8A71258 VA: 0x8A71258 Slot: 56
	public sealed override MethodBase get_DeclaringMethod() { }

	// RVA: 0x8A712AC Offset: 0x8A712AC VA: 0x8A712AC Slot: 83
	public sealed override Type[] GetGenericParameterConstraints() { }

	// RVA: 0x8A71300 Offset: 0x8A71300 VA: 0x8A71300 Slot: 82
	public sealed override GenericParameterAttributes get_GenericParameterAttributes() { }

	// RVA: 0x8A71354 Offset: 0x8A71354 VA: 0x8A71354 Slot: 41
	public sealed override bool IsEnumDefined(object value) { }

	// RVA: 0x8A713A8 Offset: 0x8A713A8 VA: 0x8A713A8 Slot: 42
	public sealed override string GetEnumName(object value) { }

	// RVA: 0x8A713FC Offset: 0x8A713FC VA: 0x8A713FC Slot: 43
	public sealed override string[] GetEnumNames() { }

	// RVA: 0x8A71450 Offset: 0x8A71450 VA: 0x8A71450 Slot: 176
	public sealed override Type GetEnumUnderlyingType() { }

	// RVA: 0x8A714A4 Offset: 0x8A714A4 VA: 0x8A714A4 Slot: 177
	public sealed override Array GetEnumValues() { }

	// RVA: 0x8A714F8 Offset: 0x8A714F8 VA: 0x8A714F8 Slot: 165
	public sealed override Guid get_GUID() { }

	// RVA: 0x8A7154C Offset: 0x8A7154C VA: 0x8A7154C Slot: 164
	protected sealed override TypeCode GetTypeCodeImpl() { }

	// RVA: 0x8A715A0 Offset: 0x8A715A0 VA: 0x8A715A0 Slot: 85
	protected sealed override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x8A715F4 Offset: 0x8A715F4 VA: 0x8A715F4 Slot: 128
	public sealed override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x8A71648 Offset: 0x8A71648 VA: 0x8A71648 Slot: 130
	public sealed override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A7169C Offset: 0x8A7169C VA: 0x8A7169C Slot: 132
	public sealed override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	// RVA: 0x8A716F0 Offset: 0x8A716F0 VA: 0x8A716F0 Slot: 134
	public sealed override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A71744 Offset: 0x8A71744 VA: 0x8A71744 Slot: 136
	public sealed override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x8A71798 Offset: 0x8A71798 VA: 0x8A71798 Slot: 141
	public sealed override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x8A717EC Offset: 0x8A717EC VA: 0x8A717EC Slot: 149
	public sealed override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x8A71840 Offset: 0x8A71840 VA: 0x8A71840 Slot: 151
	public sealed override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A71894 Offset: 0x8A71894 VA: 0x8A71894 Slot: 153
	public sealed override Type[] GetNestedTypes(BindingFlags bindingAttr) { }

	// RVA: 0x8A718E8 Offset: 0x8A718E8 VA: 0x8A718E8 Slot: 161
	public sealed override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x8A7193C Offset: 0x8A7193C VA: 0x8A7193C Slot: 169
	public sealed override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x8A71990 Offset: 0x8A71990 VA: 0x8A71990 Slot: 146
	protected sealed override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A719E4 Offset: 0x8A719E4 VA: 0x8A719E4 Slot: 147
	protected sealed override MethodInfo GetMethodImpl(string name, int genericParameterCount, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A71A38 Offset: 0x8A71A38 VA: 0x8A71A38 Slot: 159
	protected sealed override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A71A8C Offset: 0x8A71A8C VA: 0x8A71A8C Slot: 47
	public sealed override MemberInfo[] FindMembers(MemberTypes memberType, BindingFlags bindingAttr, MemberFilter filter, object filterCriteria) { }

	// RVA: 0x8A71AE0 Offset: 0x8A71AE0 VA: 0x8A71AE0 Slot: 138
	public sealed override MemberInfo[] GetMember(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A71B34 Offset: 0x8A71B34 VA: 0x8A71B34 Slot: 139
	public sealed override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	// RVA: 0x8A71B88 Offset: 0x8A71B88 VA: 0x8A71B88 Slot: 162
	public sealed override MemberInfo[] GetDefaultMembers() { }

	// RVA: 0x8A71BDC Offset: 0x8A71BDC VA: 0x8A71BDC Slot: 131
	public sealed override EventInfo[] GetEvents() { }

	// RVA: 0x8A71C30 Offset: 0x8A71C30 VA: 0x8A71C30 Slot: 19
	public sealed override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A71C84 Offset: 0x8A71C84 VA: 0x8A71C84 Slot: 20
	public sealed override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A71CD8 Offset: 0x8A71CD8 VA: 0x8A71CD8 Slot: 18
	public sealed override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A71D2C Offset: 0x8A71D2C VA: 0x8A71D2C Slot: 22
	public sealed override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A71D80 Offset: 0x8A71D80 VA: 0x8A71D80 Slot: 171
	public sealed override Type GetInterface(string name, bool ignoreCase) { }

	// RVA: 0x8A71DD4 Offset: 0x8A71DD4 VA: 0x8A71DD4 Slot: 126
	protected sealed override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A71E28 Offset: 0x8A71E28 VA: 0x8A71E28 Slot: 106
	protected sealed override bool IsCOMObjectImpl() { }

	// RVA: 0x8A71E7C Offset: 0x8A71E7C VA: 0x8A71E7C Slot: 114
	protected sealed override bool IsPrimitiveImpl() { }

	// RVA: 0x8A71ED0 Offset: 0x8A71ED0 VA: 0x8A71ED0 Slot: 21
	public sealed override IEnumerable<CustomAttributeData> get_CustomAttributes() { }

	// RVA: 0x8A71F24 Offset: 0x8A71F24 VA: 0x8A71F24 Slot: 46
	public sealed override Type[] FindInterfaces(TypeFilter filter, object filterCriteria) { }

	// RVA: 0x8A71F78 Offset: 0x8A71F78 VA: 0x8A71F78 Slot: 173
	public sealed override InterfaceMapping GetInterfaceMap(Type interfaceType) { }

	// RVA: 0x8A71FCC Offset: 0x8A71FCC VA: 0x8A71FCC Slot: 108
	protected sealed override bool IsContextfulImpl() { }

	// RVA: 0x8A72020 Offset: 0x8A72020 VA: 0x8A72020 Slot: 110
	public sealed override bool get_IsEnum() { }

	// RVA: 0x8A72074 Offset: 0x8A72074 VA: 0x8A72074 Slot: 175
	public sealed override bool IsEquivalentTo(Type other) { }

	// RVA: 0x8A720C8 Offset: 0x8A720C8 VA: 0x8A720C8 Slot: 174
	public sealed override bool IsInstanceOfType(object o) { }

	// RVA: 0x8A7211C Offset: 0x8A7211C VA: 0x8A7211C Slot: 112
	protected sealed override bool IsMarshalByRefImpl() { }

	// RVA: 0x8A72170 Offset: 0x8A72170 VA: 0x8A72170 Slot: 118
	public sealed override bool get_IsSecurityCritical() { }

	// RVA: 0x8A721C4 Offset: 0x8A721C4 VA: 0x8A721C4 Slot: 119
	public sealed override bool get_IsSecuritySafeCritical() { }

	// RVA: 0x8A72218 Offset: 0x8A72218 VA: 0x8A72218 Slot: 120
	public sealed override bool get_IsSecurityTransparent() { }

	// RVA: 0x8A7226C Offset: 0x8A7226C VA: 0x8A7226C Slot: 44
	public sealed override bool get_IsSerializable() { }

	// RVA: 0x8A722C0 Offset: 0x8A722C0 VA: 0x8A722C0 Slot: 48
	public sealed override bool IsSubclassOf(Type c) { }

	// RVA: 0x8A72314 Offset: 0x8A72314 VA: 0x8A72314 Slot: 116
	protected sealed override bool IsValueTypeImpl() { }

	// RVA: 0x8A72368 Offset: 0x8A72368 VA: 0x8A72368 Slot: 121
	public sealed override StructLayoutAttribute get_StructLayoutAttribute() { }

	// RVA: 0x8A723BC Offset: 0x8A723BC VA: 0x8A723BC Slot: 163
	public sealed override RuntimeTypeHandle get_TypeHandle() { }

	// RVA: 0x8A6FEC0 Offset: 0x8A6FEC0 VA: 0x8A6FEC0
	protected void .ctor() { }
}
