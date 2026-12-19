// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class ByteSerializer : IProtoSerializer // TypeDefIndex: 43494
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C25B1C Offset: 0x8C25B1C VA: 0x8C25B1C Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C25B98 Offset: 0x8C25B98 VA: 0x8C25B98
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C25BA0 Offset: 0x8C25BA0 VA: 0x8C25BA0 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C25BA8 Offset: 0x8C25BA8 VA: 0x8C25BA8 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C25BB0 Offset: 0x8C25BB0 VA: 0x8C25BB0 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C25CC0 Offset: 0x8C25CC0 VA: 0x8C25CC0 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C25DA4 Offset: 0x8C25DA4 VA: 0x8C25DA4 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C25E0C Offset: 0x8C25E0C VA: 0x8C25E0C Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C25ED4 Offset: 0x8C25ED4 VA: 0x8C25ED4
	private static void .cctor() { }
}
