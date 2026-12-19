// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public sealed class GenericTypeParameterBuilder : TypeInfo // TypeDefIndex: 41106
{

	// Properties
	public override Assembly Assembly { get; }
	public override string AssemblyQualifiedName { get; }
	public override Type BaseType { get; }
	public override string FullName { get; }
	public override Guid GUID { get; }
	public override Module Module { get; }
	public override string Name { get; }
	public override string Namespace { get; }
	public override Type UnderlyingSystemType { get; }

	// Methods

	// RVA: 0x8A8F660 Offset: 0x8A8F660 VA: 0x8A8F660 Slot: 54
	public override Assembly get_Assembly() { }

	// RVA: 0x8A8F6A0 Offset: 0x8A8F6A0 VA: 0x8A8F6A0 Slot: 52
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x8A8F6E0 Offset: 0x8A8F6E0 VA: 0x8A8F6E0 Slot: 166
	public override Type get_BaseType() { }

	// RVA: 0x8A8F720 Offset: 0x8A8F720 VA: 0x8A8F720 Slot: 53
	public override string get_FullName() { }

	// RVA: 0x8A8F760 Offset: 0x8A8F760 VA: 0x8A8F760 Slot: 165
	public override Guid get_GUID() { }

	// RVA: 0x8A8F7A0 Offset: 0x8A8F7A0 VA: 0x8A8F7A0 Slot: 55
	public override Module get_Module() { }

	// RVA: 0x8A8F7E0 Offset: 0x8A8F7E0 VA: 0x8A8F7E0 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A8F820 Offset: 0x8A8F820 VA: 0x8A8F820 Slot: 51
	public override string get_Namespace() { }

	// RVA: 0x8A8F860 Offset: 0x8A8F860 VA: 0x8A8F860 Slot: 57
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x8A8F8A0 Offset: 0x8A8F8A0 VA: 0x8A8F8A0 Slot: 85
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x8A8F8E0 Offset: 0x8A8F8E0 VA: 0x8A8F8E0 Slot: 126
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(true)]
	// RVA: 0x8A8F920 Offset: 0x8A8F920 VA: 0x8A8F920 Slot: 128
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x8A8F960 Offset: 0x8A8F960 VA: 0x8A8F960 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A8F9A0 Offset: 0x8A8F9A0 VA: 0x8A8F9A0 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A8F9E0 Offset: 0x8A8F9E0 VA: 0x8A8F9E0 Slot: 76
	public override Type GetElementType() { }

	// RVA: 0x8A8FA20 Offset: 0x8A8FA20 VA: 0x8A8FA20 Slot: 130
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A8FA60 Offset: 0x8A8FA60 VA: 0x8A8FA60 Slot: 132
	public override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	// RVA: 0x8A8FAA0 Offset: 0x8A8FAA0 VA: 0x8A8FAA0 Slot: 134
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A8FAE0 Offset: 0x8A8FAE0 VA: 0x8A8FAE0 Slot: 136
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x8A8FB20 Offset: 0x8A8FB20 VA: 0x8A8FB20 Slot: 171
	public override Type GetInterface(string name, bool ignoreCase) { }

	// RVA: 0x8A8FB60 Offset: 0x8A8FB60 VA: 0x8A8FB60 Slot: 172
	public override Type[] GetInterfaces() { }

	// RVA: 0x8A8FBA0 Offset: 0x8A8FBA0 VA: 0x8A8FBA0 Slot: 141
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x8A8FBE0 Offset: 0x8A8FBE0 VA: 0x8A8FBE0 Slot: 146
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A8FC20 Offset: 0x8A8FC20 VA: 0x8A8FC20 Slot: 149
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x8A8FC60 Offset: 0x8A8FC60 VA: 0x8A8FC60 Slot: 151
	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A8FCA0 Offset: 0x8A8FCA0 VA: 0x8A8FCA0 Slot: 153
	public override Type[] GetNestedTypes(BindingFlags bindingAttr) { }

	// RVA: 0x8A8FCE0 Offset: 0x8A8FCE0 VA: 0x8A8FCE0 Slot: 161
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x8A8FD20 Offset: 0x8A8FD20 VA: 0x8A8FD20 Slot: 159
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A8FD60 Offset: 0x8A8FD60 VA: 0x8A8FD60 Slot: 75
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x8A8FDA0 Offset: 0x8A8FDA0 VA: 0x8A8FDA0 Slot: 169
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x8A8FDE0 Offset: 0x8A8FDE0 VA: 0x8A8FDE0 Slot: 60
	protected override bool IsArrayImpl() { }

	// RVA: 0x8A8FE20 Offset: 0x8A8FE20 VA: 0x8A8FE20 Slot: 62
	protected override bool IsByRefImpl() { }

	// RVA: 0x8A8FE60 Offset: 0x8A8FE60 VA: 0x8A8FE60 Slot: 106
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x8A8FEA0 Offset: 0x8A8FEA0 VA: 0x8A8FEA0 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A8FEE0 Offset: 0x8A8FEE0 VA: 0x8A8FEE0 Slot: 64
	protected override bool IsPointerImpl() { }

	// RVA: 0x8A8FF20 Offset: 0x8A8FF20 VA: 0x8A8FF20 Slot: 114
	protected override bool IsPrimitiveImpl() { }
}
