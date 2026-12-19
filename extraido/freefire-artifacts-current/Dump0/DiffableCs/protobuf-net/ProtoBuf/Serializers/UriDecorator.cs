// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class UriDecorator : ProtoDecoratorBase // TypeDefIndex: 43533
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }

	// Methods

	// RVA: 0x8C45118 Offset: 0x8C45118 VA: 0x8C45118
	public void .ctor(TypeModel model, IProtoSerializer tail) { }

	// RVA: 0x8C4514C Offset: 0x8C4514C VA: 0x8C4514C Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C451C8 Offset: 0x8C451C8 VA: 0x8C451C8 Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C451D0 Offset: 0x8C451D0 VA: 0x8C451D0 Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C451D8 Offset: 0x8C451D8 VA: 0x8C451D8 Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C45308 Offset: 0x8C45308 VA: 0x8C45308 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C454DC Offset: 0x8C454DC VA: 0x8C454DC Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C45648 Offset: 0x8C45648 VA: 0x8C45648 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C45988 Offset: 0x8C45988 VA: 0x8C45988
	private static void .cctor() { }
}
