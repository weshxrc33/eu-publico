// Dll : mscorlib.dll
// Namespace: System.Reflection
public class TypeDelegator : TypeInfo // TypeDefIndex: 41045
{

	// Fields
	protected Type typeImpl; // 0x18

	// Properties
	public override Guid GUID { get; }
	public override int MetadataToken { get; }
	public override Module Module { get; }
	public override Assembly Assembly { get; }
	public override RuntimeTypeHandle TypeHandle { get; }
	public override string Name { get; }
	public override string FullName { get; }
	public override string Namespace { get; }
	public override string AssemblyQualifiedName { get; }
	public override Type BaseType { get; }
	public override bool IsTypeDefinition { get; }
	public override bool IsSZArray { get; }
	public override bool IsGenericTypeParameter { get; }
	public override bool IsGenericMethodParameter { get; }
	public override bool IsByRefLike { get; }
	public override bool IsConstructedGenericType { get; }
	public override bool IsCollectible { get; }
	public override Type UnderlyingSystemType { get; }

	// Methods

	// RVA: 0x8A733F8 Offset: 0x8A733F8 VA: 0x8A733F8 Slot: 213
	public override bool IsAssignableFrom(TypeInfo typeInfo) { }

	// RVA: 0x8A734E4 Offset: 0x8A734E4 VA: 0x8A734E4
	protected void .ctor() { }

	// RVA: 0x8A69BB4 Offset: 0x8A69BB4 VA: 0x8A69BB4
	public void .ctor(Type delegatingType) { }

	// RVA: 0x8A735F4 Offset: 0x8A735F4 VA: 0x8A735F4 Slot: 165
	public override Guid get_GUID() { }

	// RVA: 0x8A73630 Offset: 0x8A73630 VA: 0x8A73630 Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8A7366C Offset: 0x8A7366C VA: 0x8A7366C Slot: 169
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x8A73708 Offset: 0x8A73708 VA: 0x8A73708 Slot: 55
	public override Module get_Module() { }

	// RVA: 0x8A73744 Offset: 0x8A73744 VA: 0x8A73744 Slot: 54
	public override Assembly get_Assembly() { }

	// RVA: 0x8A73780 Offset: 0x8A73780 VA: 0x8A73780 Slot: 163
	public override RuntimeTypeHandle get_TypeHandle() { }

	// RVA: 0x8A737BC Offset: 0x8A737BC VA: 0x8A737BC Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A737F8 Offset: 0x8A737F8 VA: 0x8A737F8 Slot: 53
	public override string get_FullName() { }

	// RVA: 0x8A73834 Offset: 0x8A73834 VA: 0x8A73834 Slot: 51
	public override string get_Namespace() { }

	// RVA: 0x8A73870 Offset: 0x8A73870 VA: 0x8A73870 Slot: 52
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x8A738AC Offset: 0x8A738AC VA: 0x8A738AC Slot: 166
	public override Type get_BaseType() { }

	// RVA: 0x8A738E8 Offset: 0x8A738E8 VA: 0x8A738E8 Slot: 126
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(true)]
	// RVA: 0x8A73904 Offset: 0x8A73904 VA: 0x8A73904 Slot: 128
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x8A73948 Offset: 0x8A73948 VA: 0x8A73948 Slot: 146
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A7397C Offset: 0x8A7397C VA: 0x8A7397C Slot: 149
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x8A739C0 Offset: 0x8A739C0 VA: 0x8A739C0 Slot: 134
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A73A14 Offset: 0x8A73A14 VA: 0x8A73A14 Slot: 136
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x8A73A58 Offset: 0x8A73A58 VA: 0x8A73A58 Slot: 171
	public override Type GetInterface(string name, bool ignoreCase) { }

	// RVA: 0x8A73AAC Offset: 0x8A73AAC VA: 0x8A73AAC Slot: 172
	public override Type[] GetInterfaces() { }

	// RVA: 0x8A73AE8 Offset: 0x8A73AE8 VA: 0x8A73AE8 Slot: 130
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A73B3C Offset: 0x8A73B3C VA: 0x8A73B3C Slot: 131
	public override EventInfo[] GetEvents() { }

	// RVA: 0x8A73B78 Offset: 0x8A73B78 VA: 0x8A73B78 Slot: 159
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A73C74 Offset: 0x8A73C74 VA: 0x8A73C74 Slot: 161
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x8A73CB8 Offset: 0x8A73CB8 VA: 0x8A73CB8 Slot: 132
	public override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	// RVA: 0x8A73CFC Offset: 0x8A73CFC VA: 0x8A73CFC Slot: 153
	public override Type[] GetNestedTypes(BindingFlags bindingAttr) { }

	// RVA: 0x8A73D40 Offset: 0x8A73D40 VA: 0x8A73D40 Slot: 151
	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A73D94 Offset: 0x8A73D94 VA: 0x8A73D94 Slot: 139
	public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	// RVA: 0x8A73DF0 Offset: 0x8A73DF0 VA: 0x8A73DF0 Slot: 141
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x8A73E34 Offset: 0x8A73E34 VA: 0x8A73E34 Slot: 85
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x8A73E50 Offset: 0x8A73E50 VA: 0x8A73E50 Slot: 58
	public override bool get_IsTypeDefinition() { }

	// RVA: 0x8A73E8C Offset: 0x8A73E8C VA: 0x8A73E8C Slot: 71
	public override bool get_IsSZArray() { }

	// RVA: 0x8A73EC8 Offset: 0x8A73EC8 VA: 0x8A73EC8 Slot: 60
	protected override bool IsArrayImpl() { }

	// RVA: 0x8A73EE4 Offset: 0x8A73EE4 VA: 0x8A73EE4 Slot: 114
	protected override bool IsPrimitiveImpl() { }

	// RVA: 0x8A73F00 Offset: 0x8A73F00 VA: 0x8A73F00 Slot: 62
	protected override bool IsByRefImpl() { }

	// RVA: 0x8A73F1C Offset: 0x8A73F1C VA: 0x8A73F1C Slot: 67
	public override bool get_IsGenericTypeParameter() { }

	// RVA: 0x8A73F58 Offset: 0x8A73F58 VA: 0x8A73F58 Slot: 68
	public override bool get_IsGenericMethodParameter() { }

	// RVA: 0x8A73F94 Offset: 0x8A73F94 VA: 0x8A73F94 Slot: 64
	protected override bool IsPointerImpl() { }

	// RVA: 0x8A73FB0 Offset: 0x8A73FB0 VA: 0x8A73FB0 Slot: 116
	protected override bool IsValueTypeImpl() { }

	// RVA: 0x8A73FCC Offset: 0x8A73FCC VA: 0x8A73FCC Slot: 106
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x8A73FE8 Offset: 0x8A73FE8 VA: 0x8A73FE8 Slot: 73
	public override bool get_IsByRefLike() { }

	// RVA: 0x8A74024 Offset: 0x8A74024 VA: 0x8A74024 Slot: 65
	public override bool get_IsConstructedGenericType() { }

	// RVA: 0x8A74060 Offset: 0x8A74060 VA: 0x8A74060 Slot: 109
	public override bool get_IsCollectible() { }

	// RVA: 0x8A7409C Offset: 0x8A7409C VA: 0x8A7409C Slot: 76
	public override Type GetElementType() { }

	// RVA: 0x8A740D8 Offset: 0x8A740D8 VA: 0x8A740D8 Slot: 75
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x8A740F4 Offset: 0x8A740F4 VA: 0x8A740F4 Slot: 57
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x8A74130 Offset: 0x8A74130 VA: 0x8A74130 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A74174 Offset: 0x8A74174 VA: 0x8A74174 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A741C8 Offset: 0x8A741C8 VA: 0x8A741C8 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	[ComVisible(true)]
	// RVA: 0x8A7421C Offset: 0x8A7421C VA: 0x8A7421C Slot: 173
	public override InterfaceMapping GetInterfaceMap(Type interfaceType) { }
}
