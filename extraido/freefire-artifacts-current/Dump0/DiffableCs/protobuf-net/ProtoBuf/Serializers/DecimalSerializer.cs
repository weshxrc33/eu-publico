// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class DecimalSerializer : IProtoSerializer // TypeDefIndex: 43498
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C275C4 Offset: 0x8C275C4 VA: 0x8C275C4
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C275CC Offset: 0x8C275CC VA: 0x8C275CC Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C27648 Offset: 0x8C27648 VA: 0x8C27648 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C27650 Offset: 0x8C27650 VA: 0x8C27650 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C27658 Offset: 0x8C27658 VA: 0x8C27658 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C27764 Offset: 0x8C27764 VA: 0x8C27764 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C27820 Offset: 0x8C27820 VA: 0x8C27820 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2790C Offset: 0x8C2790C VA: 0x8C2790C Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C27A30 Offset: 0x8C27A30 VA: 0x8C27A30
	private static void .cctor() { }
}
