// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class FieldDecorator : ProtoDecoratorBase // TypeDefIndex: 43503
{

	// Fields
	private readonly FieldInfo field; // 0x18
	private readonly Type forType; // 0x20

	// Properties
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }

	// Methods

	// RVA: 0x8C2B568 Offset: 0x8C2B568 VA: 0x8C2B568 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C2B570 Offset: 0x8C2B570 VA: 0x8C2B570 Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C2B578 Offset: 0x8C2B578 VA: 0x8C2B578 Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C2B580 Offset: 0x8C2B580 VA: 0x8C2B580
	public void .ctor(Type forType, FieldInfo field, IProtoSerializer tail) { }

	// RVA: 0x8C2B67C Offset: 0x8C2B67C VA: 0x8C2B67C Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C2B7F0 Offset: 0x8C2B7F0 VA: 0x8C2B7F0 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C2BA28 Offset: 0x8C2BA28 VA: 0x8C2BA28 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2BAD4 Offset: 0x8C2BAD4 VA: 0x8C2BAD4 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }
}
