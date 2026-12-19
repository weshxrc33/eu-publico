// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class GuidSerializer : IProtoSerializer // TypeDefIndex: 43504
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C2C1CC Offset: 0x8C2C1CC VA: 0x8C2C1CC
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C2C1D4 Offset: 0x8C2C1D4 VA: 0x8C2C1D4 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C2C250 Offset: 0x8C2C250 VA: 0x8C2C250 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C2C258 Offset: 0x8C2C258 VA: 0x8C2C258 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C2C260 Offset: 0x8C2C260 VA: 0x8C2C260 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C2C320 Offset: 0x8C2C320 VA: 0x8C2C320 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C2C3EC Offset: 0x8C2C3EC VA: 0x8C2C3EC Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2C4D8 Offset: 0x8C2C4D8 VA: 0x8C2C4D8 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2C5FC Offset: 0x8C2C5FC VA: 0x8C2C5FC
	private static void .cctor() { }
}
