// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal class UInt16Serializer : IProtoSerializer // TypeDefIndex: 43530
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public virtual Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C44520 Offset: 0x8C44520 VA: 0x8C44520
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C44528 Offset: 0x8C44528 VA: 0x8C44528 Slot: 11
	public virtual Type get_ExpectedType() { }

	// RVA: 0x8C445A4 Offset: 0x8C445A4 VA: 0x8C445A4 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C445AC Offset: 0x8C445AC VA: 0x8C445AC Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C445B4 Offset: 0x8C445B4 VA: 0x8C445B4 Slot: 12
	public virtual object Read(object value, ProtoReader source) { }

	// RVA: 0x8C44684 Offset: 0x8C44684 VA: 0x8C44684 Slot: 13
	public virtual void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C44740 Offset: 0x8C44740 VA: 0x8C44740 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C447A8 Offset: 0x8C447A8 VA: 0x8C447A8 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C44884 Offset: 0x8C44884 VA: 0x8C44884
	private static void .cctor() { }
}
