// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public sealed class FieldBuilder : FieldInfo // TypeDefIndex: 41105
{

	// Properties
	public override FieldAttributes Attributes { get; }
	public override Type DeclaringType { get; }
	public override RuntimeFieldHandle FieldHandle { get; }
	public override Type FieldType { get; }
	public override string Name { get; }
	public override Type ReflectedType { get; }

	// Methods

	// RVA: 0x8A8F5A8 Offset: 0x8A8F5A8 VA: 0x8A8F5A8 Slot: 30
	public override FieldAttributes get_Attributes() { }

	// RVA: 0x8A8F5B4 Offset: 0x8A8F5B4 VA: 0x8A8F5B4 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A8F5C0 Offset: 0x8A8F5C0 VA: 0x8A8F5C0 Slot: 47
	public override RuntimeFieldHandle get_FieldHandle() { }

	// RVA: 0x8A8F5CC Offset: 0x8A8F5CC VA: 0x8A8F5CC Slot: 31
	public override Type get_FieldType() { }

	// RVA: 0x8A8F5D8 Offset: 0x8A8F5D8 VA: 0x8A8F5D8 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A8F5E4 Offset: 0x8A8F5E4 VA: 0x8A8F5E4 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A8F5F0 Offset: 0x8A8F5F0 VA: 0x8A8F5F0 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A8F5FC Offset: 0x8A8F5FC VA: 0x8A8F5FC Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A8F608 Offset: 0x8A8F608 VA: 0x8A8F608 Slot: 48
	public override object GetValue(object obj) { }

	// RVA: 0x8A8F614 Offset: 0x8A8F614 VA: 0x8A8F614 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A8F620 Offset: 0x8A8F620 VA: 0x8A8F620 Slot: 50
	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }
}
