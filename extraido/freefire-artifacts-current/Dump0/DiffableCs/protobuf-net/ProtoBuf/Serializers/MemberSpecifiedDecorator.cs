// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class MemberSpecifiedDecorator : ProtoDecoratorBase // TypeDefIndex: 43514
{

	// Fields
	private readonly MethodInfo getSpecified; // 0x18
	private readonly MethodInfo setSpecified; // 0x20

	// Properties
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }

	// Methods

	// RVA: 0x8C33684 Offset: 0x8C33684 VA: 0x8C33684 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C33750 Offset: 0x8C33750 VA: 0x8C33750 Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C33820 Offset: 0x8C33820 VA: 0x8C33820 Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C338F0 Offset: 0x8C338F0 VA: 0x8C338F0
	public void .ctor(MethodInfo getSpecified, MethodInfo setSpecified, IProtoSerializer tail) { }

	// RVA: 0x8C33990 Offset: 0x8C33990 VA: 0x8C33990 Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C33AD0 Offset: 0x8C33AD0 VA: 0x8C33AD0 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C33C68 Offset: 0x8C33C68 VA: 0x8C33C68 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C33F90 Offset: 0x8C33F90 VA: 0x8C33F90 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }
}
