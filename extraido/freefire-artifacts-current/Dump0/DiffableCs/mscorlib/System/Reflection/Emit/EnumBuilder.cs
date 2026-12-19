// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public sealed class EnumBuilder : TypeInfo // TypeDefIndex: 41103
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

	// RVA: 0x8A8ECA8 Offset: 0x8A8ECA8 VA: 0x8A8ECA8 Slot: 54
	public override Assembly get_Assembly() { }

	// RVA: 0x8A8ECE8 Offset: 0x8A8ECE8 VA: 0x8A8ECE8 Slot: 52
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x8A8ED28 Offset: 0x8A8ED28 VA: 0x8A8ED28 Slot: 166
	public override Type get_BaseType() { }

	// RVA: 0x8A8ED68 Offset: 0x8A8ED68 VA: 0x8A8ED68 Slot: 53
	public override string get_FullName() { }

	// RVA: 0x8A8EDA8 Offset: 0x8A8EDA8 VA: 0x8A8EDA8 Slot: 165
	public override Guid get_GUID() { }

	// RVA: 0x8A8EDE8 Offset: 0x8A8EDE8 VA: 0x8A8EDE8 Slot: 55
	public override Module get_Module() { }

	// RVA: 0x8A8EE28 Offset: 0x8A8EE28 VA: 0x8A8EE28 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A8EE68 Offset: 0x8A8EE68 VA: 0x8A8EE68 Slot: 51
	public override string get_Namespace() { }

	// RVA: 0x8A8EEA8 Offset: 0x8A8EEA8 VA: 0x8A8EEA8 Slot: 57
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x8A8EEE8 Offset: 0x8A8EEE8 VA: 0x8A8EEE8 Slot: 85
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x8A8EF28 Offset: 0x8A8EF28 VA: 0x8A8EF28 Slot: 126
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(true)]
	// RVA: 0x8A8EF68 Offset: 0x8A8EF68 VA: 0x8A8EF68 Slot: 128
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x8A8EFA8 Offset: 0x8A8EFA8 VA: 0x8A8EFA8 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A8EFE8 Offset: 0x8A8EFE8 VA: 0x8A8EFE8 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A8F028 Offset: 0x8A8F028 VA: 0x8A8F028 Slot: 76
	public override Type GetElementType() { }

	// RVA: 0x8A8F068 Offset: 0x8A8F068 VA: 0x8A8F068 Slot: 130
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A8F0A8 Offset: 0x8A8F0A8 VA: 0x8A8F0A8 Slot: 132
	public override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	// RVA: 0x8A8F0E8 Offset: 0x8A8F0E8 VA: 0x8A8F0E8 Slot: 134
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A8F128 Offset: 0x8A8F128 VA: 0x8A8F128 Slot: 136
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x8A8F168 Offset: 0x8A8F168 VA: 0x8A8F168 Slot: 171
	public override Type GetInterface(string name, bool ignoreCase) { }

	// RVA: 0x8A8F1A8 Offset: 0x8A8F1A8 VA: 0x8A8F1A8 Slot: 172
	public override Type[] GetInterfaces() { }

	// RVA: 0x8A8F1E8 Offset: 0x8A8F1E8 VA: 0x8A8F1E8 Slot: 141
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x8A8F228 Offset: 0x8A8F228 VA: 0x8A8F228 Slot: 146
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A8F268 Offset: 0x8A8F268 VA: 0x8A8F268 Slot: 149
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x8A8F2A8 Offset: 0x8A8F2A8 VA: 0x8A8F2A8 Slot: 151
	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A8F2E8 Offset: 0x8A8F2E8 VA: 0x8A8F2E8 Slot: 153
	public override Type[] GetNestedTypes(BindingFlags bindingAttr) { }

	// RVA: 0x8A8F328 Offset: 0x8A8F328 VA: 0x8A8F328 Slot: 161
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x8A8F368 Offset: 0x8A8F368 VA: 0x8A8F368 Slot: 159
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A8F3A8 Offset: 0x8A8F3A8 VA: 0x8A8F3A8 Slot: 75
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x8A8F3E8 Offset: 0x8A8F3E8 VA: 0x8A8F3E8 Slot: 169
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x8A8F428 Offset: 0x8A8F428 VA: 0x8A8F428 Slot: 60
	protected override bool IsArrayImpl() { }

	// RVA: 0x8A8F468 Offset: 0x8A8F468 VA: 0x8A8F468 Slot: 62
	protected override bool IsByRefImpl() { }

	// RVA: 0x8A8F4A8 Offset: 0x8A8F4A8 VA: 0x8A8F4A8 Slot: 106
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x8A8F4E8 Offset: 0x8A8F4E8 VA: 0x8A8F4E8 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A8F528 Offset: 0x8A8F528 VA: 0x8A8F528 Slot: 64
	protected override bool IsPointerImpl() { }

	// RVA: 0x8A8F568 Offset: 0x8A8F568 VA: 0x8A8F568 Slot: 114
	protected override bool IsPrimitiveImpl() { }
}
