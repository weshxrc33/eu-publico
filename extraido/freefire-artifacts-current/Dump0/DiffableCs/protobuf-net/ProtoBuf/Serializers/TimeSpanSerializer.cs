// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class TimeSpanSerializer : IProtoSerializer // TypeDefIndex: 43527
{

	// Fields
	private static readonly Type expectedType; // 0x0
	private readonly bool wellKnown; // 0x10

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C3C4B0 Offset: 0x8C3C4B0 VA: 0x8C3C4B0
	public void .ctor(DataFormat dataFormat, TypeModel model) { }

	// RVA: 0x8C3C4E4 Offset: 0x8C3C4E4 VA: 0x8C3C4E4 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C3C560 Offset: 0x8C3C560 VA: 0x8C3C560 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C3C568 Offset: 0x8C3C568 VA: 0x8C3C568 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C3C570 Offset: 0x8C3C570 VA: 0x8C3C570 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C3C674 Offset: 0x8C3C674 VA: 0x8C3C674 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C3C788 Offset: 0x8C3C788 VA: 0x8C3C788 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3C898 Offset: 0x8C3C898 VA: 0x8C3C898 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3C9F8 Offset: 0x8C3C9F8 VA: 0x8C3C9F8
	private static void .cctor() { }
}
