// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public sealed class PropertyBuilder : PropertyInfo // TypeDefIndex: 41116
{

	// Properties
	public override PropertyAttributes Attributes { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override Type PropertyType { get; }
	public override Type ReflectedType { get; }

	// Methods

	// RVA: 0x8A94844 Offset: 0x8A94844 VA: 0x8A94844 Slot: 32
	public override PropertyAttributes get_Attributes() { }

	// RVA: 0x8A94884 Offset: 0x8A94884 VA: 0x8A94884 Slot: 34
	public override bool get_CanRead() { }

	// RVA: 0x8A948C4 Offset: 0x8A948C4 VA: 0x8A948C4 Slot: 35
	public override bool get_CanWrite() { }

	// RVA: 0x8A94904 Offset: 0x8A94904 VA: 0x8A94904 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A94944 Offset: 0x8A94944 VA: 0x8A94944 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A94984 Offset: 0x8A94984 VA: 0x8A94984 Slot: 30
	public override Type get_PropertyType() { }

	// RVA: 0x8A949C4 Offset: 0x8A949C4 VA: 0x8A949C4 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A94A04 Offset: 0x8A94A04 VA: 0x8A94A04 Slot: 37
	public override MethodInfo[] GetAccessors(bool nonPublic) { }

	// RVA: 0x8A94A44 Offset: 0x8A94A44 VA: 0x8A94A44 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A94A84 Offset: 0x8A94A84 VA: 0x8A94A84 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A94AC4 Offset: 0x8A94AC4 VA: 0x8A94AC4 Slot: 40
	public override MethodInfo GetGetMethod(bool nonPublic) { }

	// RVA: 0x8A94B04 Offset: 0x8A94B04 VA: 0x8A94B04 Slot: 31
	public override ParameterInfo[] GetIndexParameters() { }

	// RVA: 0x8A94B44 Offset: 0x8A94B44 VA: 0x8A94B44 Slot: 43
	public override MethodInfo GetSetMethod(bool nonPublic) { }

	// RVA: 0x8A94B84 Offset: 0x8A94B84 VA: 0x8A94B84 Slot: 47
	public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	// RVA: 0x8A94BC4 Offset: 0x8A94BC4 VA: 0x8A94BC4 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A94C04 Offset: 0x8A94C04 VA: 0x8A94C04 Slot: 51
	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }
}
