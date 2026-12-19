// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class Int16Serializer : IProtoSerializer // TypeDefIndex: 43506
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C2F614 Offset: 0x8C2F614 VA: 0x8C2F614
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C2F61C Offset: 0x8C2F61C VA: 0x8C2F61C Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C2F698 Offset: 0x8C2F698 VA: 0x8C2F698 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C2F6A0 Offset: 0x8C2F6A0 VA: 0x8C2F6A0 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C2F6A8 Offset: 0x8C2F6A8 VA: 0x8C2F6A8 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C2F778 Offset: 0x8C2F778 VA: 0x8C2F778 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C2F834 Offset: 0x8C2F834 VA: 0x8C2F834 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2F89C Offset: 0x8C2F89C VA: 0x8C2F89C Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2F964 Offset: 0x8C2F964 VA: 0x8C2F964
	private static void .cctor() { }
}
