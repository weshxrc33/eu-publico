// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class DoubleSerializer : IProtoSerializer // TypeDefIndex: 43500
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C28F80 Offset: 0x8C28F80 VA: 0x8C28F80
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C28F88 Offset: 0x8C28F88 VA: 0x8C28F88 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C29004 Offset: 0x8C29004 VA: 0x8C29004 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C2900C Offset: 0x8C2900C VA: 0x8C2900C Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C29014 Offset: 0x8C29014 VA: 0x8C29014 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C29100 Offset: 0x8C29100 VA: 0x8C29100 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C291B8 Offset: 0x8C291B8 VA: 0x8C291B8 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C29220 Offset: 0x8C29220 VA: 0x8C29220 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C292E8 Offset: 0x8C292E8 VA: 0x8C292E8
	private static void .cctor() { }
}
