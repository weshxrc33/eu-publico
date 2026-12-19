// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
internal sealed class SerializationFieldInfo : FieldInfo // TypeDefIndex: 40762
{

	// Fields
	private RuntimeFieldInfo m_field; // 0x10
	private string m_serializationName; // 0x18

	// Properties
	public override Module Module { get; }
	public override int MetadataToken { get; }
	public override string Name { get; }
	public override Type DeclaringType { get; }
	public override Type ReflectedType { get; }
	public override Type FieldType { get; }
	internal RuntimeFieldInfo FieldInfo { get; }
	public override RuntimeFieldHandle FieldHandle { get; }
	public override FieldAttributes Attributes { get; }

	// Methods

	// RVA: 0x8A39494 Offset: 0x8A39494 VA: 0x8A39494 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x8A394D0 Offset: 0x8A394D0 VA: 0x8A394D0 Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8A30484 Offset: 0x8A30484 VA: 0x8A30484
	internal void .ctor(RuntimeFieldInfo field, string namePrefix) { }

	// RVA: 0x8A3950C Offset: 0x8A3950C VA: 0x8A3950C Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A39514 Offset: 0x8A39514 VA: 0x8A39514 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A39550 Offset: 0x8A39550 VA: 0x8A39550 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A3958C Offset: 0x8A3958C VA: 0x8A3958C Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A395D0 Offset: 0x8A395D0 VA: 0x8A395D0 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A39624 Offset: 0x8A39624 VA: 0x8A39624 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A39678 Offset: 0x8A39678 VA: 0x8A39678 Slot: 31
	public override Type get_FieldType() { }

	// RVA: 0x8A396B4 Offset: 0x8A396B4 VA: 0x8A396B4 Slot: 48
	public override object GetValue(object obj) { }

	// RVA: 0x8A31534 Offset: 0x8A31534 VA: 0x8A31534
	internal object InternalGetValue(object obj) { }

	// RVA: 0x8A396F8 Offset: 0x8A396F8 VA: 0x8A396F8 Slot: 50
	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	// RVA: 0x8A30D1C Offset: 0x8A30D1C VA: 0x8A30D1C
	internal void InternalSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	// RVA: 0x8A3976C Offset: 0x8A3976C VA: 0x8A3976C
	internal RuntimeFieldInfo get_FieldInfo() { }

	// RVA: 0x8A39774 Offset: 0x8A39774 VA: 0x8A39774 Slot: 47
	public override RuntimeFieldHandle get_FieldHandle() { }

	// RVA: 0x8A397B0 Offset: 0x8A397B0 VA: 0x8A397B0 Slot: 30
	public override FieldAttributes get_Attributes() { }
}
