// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class BlobSerializer : IProtoSerializer // TypeDefIndex: 43492
{

	// Fields
	private static readonly Type expectedType; // 0x0
	private readonly bool overwriteList; // 0x10

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C2524C Offset: 0x8C2524C VA: 0x8C2524C Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C252C8 Offset: 0x8C252C8 VA: 0x8C252C8
	public void .ctor(TypeModel model, bool overwriteList) { }

	// RVA: 0x8C252F4 Offset: 0x8C252F4 VA: 0x8C252F4 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C253D4 Offset: 0x8C253D4 VA: 0x8C253D4 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C25498 Offset: 0x8C25498 VA: 0x8C25498 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C254A8 Offset: 0x8C254A8 VA: 0x8C254A8 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C254B0 Offset: 0x8C254B0 VA: 0x8C254B0 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C25518 Offset: 0x8C25518 VA: 0x8C25518 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C25624 Offset: 0x8C25624 VA: 0x8C25624
	private static void .cctor() { }
}
