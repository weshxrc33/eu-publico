// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public sealed class MethodBuilder : MethodInfo // TypeDefIndex: 41110
{

	// Properties
	public override MethodAttributes Attributes { get; }
	public override Type DeclaringType { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override string Name { get; }
	public override Type ReflectedType { get; }
	public override ICustomAttributeProvider ReturnTypeCustomAttributes { get; }

	// Methods

	// RVA: 0x8A90658 Offset: 0x8A90658 VA: 0x8A90658 Slot: 31
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x8A90698 Offset: 0x8A90698 VA: 0x8A90698 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A906D8 Offset: 0x8A906D8 VA: 0x8A906D8 Slot: 56
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x8A90718 Offset: 0x8A90718 VA: 0x8A90718 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A90758 Offset: 0x8A90758 VA: 0x8A90758 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A90798 Offset: 0x8A90798 VA: 0x8A90798 Slot: 77
	public override ICustomAttributeProvider get_ReturnTypeCustomAttributes() { }

	// RVA: 0x8A907D8 Offset: 0x8A907D8 VA: 0x8A907D8 Slot: 76
	public override MethodInfo GetBaseDefinition() { }

	// RVA: 0x8A90818 Offset: 0x8A90818 VA: 0x8A90818 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A90858 Offset: 0x8A90858 VA: 0x8A90858 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A90898 Offset: 0x8A90898 VA: 0x8A90898 Slot: 33
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x8A908D8 Offset: 0x8A908D8 VA: 0x8A908D8 Slot: 30
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x8A90918 Offset: 0x8A90918 VA: 0x8A90918 Slot: 55
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A90958 Offset: 0x8A90958 VA: 0x8A90958 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }
}
