// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class DefaultValueDecorator : ProtoDecoratorBase // TypeDefIndex: 43499
{

	// Fields
	private readonly object defaultValue; // 0x18

	// Properties
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }

	// Methods

	// RVA: 0x8C27AD0 Offset: 0x8C27AD0 VA: 0x8C27AD0 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C27B9C Offset: 0x8C27B9C VA: 0x8C27B9C Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C27C6C Offset: 0x8C27C6C VA: 0x8C27C6C Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C27D3C Offset: 0x8C27D3C VA: 0x8C27D3C
	public void .ctor(TypeModel model, object defaultValue, IProtoSerializer tail) { }

	// RVA: 0x8C27F08 Offset: 0x8C27F08 VA: 0x8C27F08 Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C28004 Offset: 0x8C28004 VA: 0x8C28004 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C280D8 Offset: 0x8C280D8 VA: 0x8C280D8 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C28BEC Offset: 0x8C28BEC VA: 0x8C28BEC
	private void EmitBeq(CompilerContext ctx, CodeLabel label, Type type) { }

	// RVA: 0x8C282C8 Offset: 0x8C282C8 VA: 0x8C282C8
	private void EmitBranchIfDefaultValue(CompilerContext ctx, CodeLabel label) { }

	// RVA: 0x8C28EAC Offset: 0x8C28EAC VA: 0x8C28EAC Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }
}
