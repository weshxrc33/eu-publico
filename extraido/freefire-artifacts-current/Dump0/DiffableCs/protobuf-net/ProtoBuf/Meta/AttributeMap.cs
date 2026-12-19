// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
internal abstract class AttributeMap // TypeDefIndex: 43535
{

	// Properties
	public abstract Type AttributeType { get; }
	public abstract object Target { get; }

	// Methods

	// RVA: 0x8C45A28 Offset: 0x8C45A28 VA: 0x8C45A28 Slot: 3
	public override string ToString() { }

	//  Slot: 4
	public abstract bool TryGet(string key, bool publicOnly, out object value);

	// RVA: 0x8C45AB8 Offset: 0x8C45AB8 VA: 0x8C45AB8
	public bool TryGet(string key, out object value) { }

	//  Slot: 5
	public abstract Type get_AttributeType();

	// RVA: 0x8C45B04 Offset: 0x8C45B04 VA: 0x8C45B04
	public static AttributeMap[] Create(TypeModel model, Type type, bool inherit) { }

	// RVA: 0x8C45EA4 Offset: 0x8C45EA4 VA: 0x8C45EA4
	public static AttributeMap[] Create(TypeModel model, MemberInfo member, bool inherit) { }

	//  Slot: 6
	public abstract object get_Target();

	// RVA: 0x8C4619C Offset: 0x8C4619C VA: 0x8C4619C
	protected void .ctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
private sealed class ReflectionAttributeMap : AttributeMap // TypeDefIndex: 43534
{

	// Fields
	private readonly Attribute attribute; // 0x10
	private readonly RuntimeTypeModel model; // 0x18

	// Properties
	public override object Target { get; }
	public override Type AttributeType { get; }

	// Methods

	// RVA: 0x8C461A4 Offset: 0x8C461A4 VA: 0x8C461A4 Slot: 6
	public override object get_Target() { }

	// RVA: 0x8C461AC Offset: 0x8C461AC VA: 0x8C461AC Slot: 5
	public override Type get_AttributeType() { }

	// RVA: 0x8C461C8 Offset: 0x8C461C8 VA: 0x8C461C8 Slot: 4
	public override bool TryGet(string key, bool publicOnly, out object value) { }

	// RVA: 0x8C45DFC Offset: 0x8C45DFC VA: 0x8C45DFC
	public void .ctor(TypeModel model, Attribute attribute) { }
}
