// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class BooleanSerializer : IProtoSerializer // TypeDefIndex: 43493
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C256C4 Offset: 0x8C256C4 VA: 0x8C256C4
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C256CC Offset: 0x8C256CC VA: 0x8C256CC Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C25748 Offset: 0x8C25748 VA: 0x8C25748 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C25858 Offset: 0x8C25858 VA: 0x8C25858 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C2593C Offset: 0x8C2593C VA: 0x8C2593C Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C25944 Offset: 0x8C25944 VA: 0x8C25944 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C2594C Offset: 0x8C2594C VA: 0x8C2594C Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C259B4 Offset: 0x8C259B4 VA: 0x8C259B4 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C25A7C Offset: 0x8C25A7C VA: 0x8C25A7C
	private static void .cctor() { }
}
