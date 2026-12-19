// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class NullDecorator : ProtoDecoratorBase // TypeDefIndex: 43516
{

	// Fields
	private readonly Type expectedType; // 0x18

	// Properties
	public override Type ExpectedType { get; }
	public override bool ReturnsValue { get; }
	public override bool RequiresOldValue { get; }

	// Methods

	// RVA: 0x8C34800 Offset: 0x8C34800 VA: 0x8C34800
	public void .ctor(TypeModel model, IProtoSerializer tail) { }

	// RVA: 0x8C34AF4 Offset: 0x8C34AF4 VA: 0x8C34AF4 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C34AFC Offset: 0x8C34AFC VA: 0x8C34AFC Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C34B04 Offset: 0x8C34B04 VA: 0x8C34B04 Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C34B0C Offset: 0x8C34B0C VA: 0x8C34B0C Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C355D0 Offset: 0x8C355D0 VA: 0x8C355D0 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C35C50 Offset: 0x8C35C50 VA: 0x8C35C50 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C35E0C Offset: 0x8C35E0C VA: 0x8C35E0C Slot: 14
	public override void Write(object value, ProtoWriter dest) { }
}
