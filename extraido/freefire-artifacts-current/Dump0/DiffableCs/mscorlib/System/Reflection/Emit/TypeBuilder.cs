// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public sealed class TypeBuilder : TypeInfo // TypeDefIndex: 41118
{

	// Fields
	public const int UnspecifiedTypeSize = 0;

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

	// RVA: 0x8A94C44 Offset: 0x8A94C44 VA: 0x8A94C44 Slot: 54
	public override Assembly get_Assembly() { }

	// RVA: 0x8A94C84 Offset: 0x8A94C84 VA: 0x8A94C84 Slot: 52
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x8A94CC4 Offset: 0x8A94CC4 VA: 0x8A94CC4 Slot: 166
	public override Type get_BaseType() { }

	// RVA: 0x8A94D04 Offset: 0x8A94D04 VA: 0x8A94D04 Slot: 53
	public override string get_FullName() { }

	// RVA: 0x8A94D44 Offset: 0x8A94D44 VA: 0x8A94D44 Slot: 165
	public override Guid get_GUID() { }

	// RVA: 0x8A94D84 Offset: 0x8A94D84 VA: 0x8A94D84 Slot: 55
	public override Module get_Module() { }

	// RVA: 0x8A94DC4 Offset: 0x8A94DC4 VA: 0x8A94DC4 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A94E04 Offset: 0x8A94E04 VA: 0x8A94E04 Slot: 51
	public override string get_Namespace() { }

	// RVA: 0x8A94E44 Offset: 0x8A94E44 VA: 0x8A94E44 Slot: 57
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x8A94E84 Offset: 0x8A94E84 VA: 0x8A94E84 Slot: 85
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x8A94EC4 Offset: 0x8A94EC4 VA: 0x8A94EC4 Slot: 126
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(true)]
	// RVA: 0x8A94F04 Offset: 0x8A94F04 VA: 0x8A94F04 Slot: 128
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x8A94F44 Offset: 0x8A94F44 VA: 0x8A94F44 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A94F84 Offset: 0x8A94F84 VA: 0x8A94F84 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A94FC4 Offset: 0x8A94FC4 VA: 0x8A94FC4 Slot: 76
	public override Type GetElementType() { }

	// RVA: 0x8A95004 Offset: 0x8A95004 VA: 0x8A95004 Slot: 130
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A95044 Offset: 0x8A95044 VA: 0x8A95044 Slot: 132
	public override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	// RVA: 0x8A95084 Offset: 0x8A95084 VA: 0x8A95084 Slot: 134
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A950C4 Offset: 0x8A950C4 VA: 0x8A950C4 Slot: 136
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x8A95104 Offset: 0x8A95104 VA: 0x8A95104 Slot: 171
	public override Type GetInterface(string name, bool ignoreCase) { }

	// RVA: 0x8A95144 Offset: 0x8A95144 VA: 0x8A95144 Slot: 172
	public override Type[] GetInterfaces() { }

	// RVA: 0x8A95184 Offset: 0x8A95184 VA: 0x8A95184 Slot: 141
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x8A951C4 Offset: 0x8A951C4 VA: 0x8A951C4 Slot: 146
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A95204 Offset: 0x8A95204 VA: 0x8A95204 Slot: 149
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x8A95244 Offset: 0x8A95244 VA: 0x8A95244 Slot: 151
	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A95284 Offset: 0x8A95284 VA: 0x8A95284 Slot: 153
	public override Type[] GetNestedTypes(BindingFlags bindingAttr) { }

	// RVA: 0x8A952C4 Offset: 0x8A952C4 VA: 0x8A952C4 Slot: 161
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x8A95304 Offset: 0x8A95304 VA: 0x8A95304 Slot: 159
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A95344 Offset: 0x8A95344 VA: 0x8A95344 Slot: 75
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x8A95384 Offset: 0x8A95384 VA: 0x8A95384 Slot: 169
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x8A953C4 Offset: 0x8A953C4 VA: 0x8A953C4 Slot: 60
	protected override bool IsArrayImpl() { }

	// RVA: 0x8A95404 Offset: 0x8A95404 VA: 0x8A95404 Slot: 62
	protected override bool IsByRefImpl() { }

	// RVA: 0x8A95444 Offset: 0x8A95444 VA: 0x8A95444 Slot: 106
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x8A95484 Offset: 0x8A95484 VA: 0x8A95484 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A954C4 Offset: 0x8A954C4 VA: 0x8A954C4 Slot: 64
	protected override bool IsPointerImpl() { }

	// RVA: 0x8A95504 Offset: 0x8A95504 VA: 0x8A95504 Slot: 114
	protected override bool IsPrimitiveImpl() { }
}
