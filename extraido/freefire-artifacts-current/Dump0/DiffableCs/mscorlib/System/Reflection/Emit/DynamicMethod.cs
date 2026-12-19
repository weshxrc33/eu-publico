// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public sealed class DynamicMethod : MethodInfo // TypeDefIndex: 41102
{

	// Properties
	public override MethodAttributes Attributes { get; }
	public override CallingConventions CallingConvention { get; }
	public override Type DeclaringType { get; }
	public override Module Module { get; }
	public override string Name { get; }
	public override ParameterInfo ReturnParameter { get; }
	public override Type ReturnType { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override Type ReflectedType { get; }
	public override ICustomAttributeProvider ReturnTypeCustomAttributes { get; }

	// Methods

	// RVA: 0x8A8E720 Offset: 0x8A8E720 VA: 0x8A8E720
	public void .ctor(string name, Type returnType, Type[] parameterTypes, Type owner, bool skipVisibility) { }

	// RVA: 0x8A8E768 Offset: 0x8A8E768 VA: 0x8A8E768 Slot: 31
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x8A8E7A8 Offset: 0x8A8E7A8 VA: 0x8A8E7A8 Slot: 35
	public override CallingConventions get_CallingConvention() { }

	// RVA: 0x8A8E7E8 Offset: 0x8A8E7E8 VA: 0x8A8E7E8 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A8E828 Offset: 0x8A8E828 VA: 0x8A8E828 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x8A8E868 Offset: 0x8A8E868 VA: 0x8A8E868 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A8E8A8 Offset: 0x8A8E8A8 VA: 0x8A8E8A8 Slot: 72
	public override ParameterInfo get_ReturnParameter() { }

	// RVA: 0x8A8E8E8 Offset: 0x8A8E8E8 VA: 0x8A8E8E8 Slot: 73
	public override Type get_ReturnType() { }

	// RVA: 0x8A8E928 Offset: 0x8A8E928 VA: 0x8A8E928
	public ILGenerator GetILGenerator() { }

	// RVA: 0x8A8E968 Offset: 0x8A8E968 VA: 0x8A8E968 Slot: 30
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x8A8E9A8 Offset: 0x8A8E9A8 VA: 0x8A8E9A8 Slot: 56
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x8A8E9E8 Offset: 0x8A8E9E8 VA: 0x8A8E9E8 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A8EA28 Offset: 0x8A8EA28 VA: 0x8A8EA28 Slot: 77
	public override ICustomAttributeProvider get_ReturnTypeCustomAttributes() { }

	// RVA: 0x8A8EA68 Offset: 0x8A8EA68 VA: 0x8A8EA68 Slot: 78
	public sealed override Delegate CreateDelegate(Type delegateType) { }

	// RVA: 0x8A8EAA8 Offset: 0x8A8EAA8 VA: 0x8A8EAA8 Slot: 79
	public sealed override Delegate CreateDelegate(Type delegateType, object target) { }

	// RVA: 0x8A8EAE8 Offset: 0x8A8EAE8 VA: 0x8A8EAE8 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A8EB28 Offset: 0x8A8EB28 VA: 0x8A8EB28 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A8EB68 Offset: 0x8A8EB68 VA: 0x8A8EB68 Slot: 33
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x8A8EBA8 Offset: 0x8A8EBA8 VA: 0x8A8EBA8 Slot: 76
	public override MethodInfo GetBaseDefinition() { }

	// RVA: 0x8A8EBE8 Offset: 0x8A8EBE8 VA: 0x8A8EBE8 Slot: 55
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A8EC28 Offset: 0x8A8EC28 VA: 0x8A8EC28 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A8EC68 Offset: 0x8A8EC68 VA: 0x8A8EC68 Slot: 3
	public override string ToString() { }
}
