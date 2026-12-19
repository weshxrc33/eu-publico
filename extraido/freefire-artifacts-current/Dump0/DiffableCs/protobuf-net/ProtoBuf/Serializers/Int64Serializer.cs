// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class Int64Serializer : IProtoSerializer // TypeDefIndex: 43508
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C2FDF4 Offset: 0x8C2FDF4 VA: 0x8C2FDF4
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C2FDFC Offset: 0x8C2FDFC VA: 0x8C2FDFC Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C2FE78 Offset: 0x8C2FE78 VA: 0x8C2FE78 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C2FE80 Offset: 0x8C2FE80 VA: 0x8C2FE80 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C2FE88 Offset: 0x8C2FE88 VA: 0x8C2FE88 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C2FF58 Offset: 0x8C2FF58 VA: 0x8C2FF58 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C30014 Offset: 0x8C30014 VA: 0x8C30014 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3007C Offset: 0x8C3007C VA: 0x8C3007C Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C30144 Offset: 0x8C30144 VA: 0x8C30144
	private static void .cctor() { }
}
