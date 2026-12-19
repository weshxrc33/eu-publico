// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class UInt32Serializer : IProtoSerializer // TypeDefIndex: 43531
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C44924 Offset: 0x8C44924 VA: 0x8C44924
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C4492C Offset: 0x8C4492C VA: 0x8C4492C Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C449A8 Offset: 0x8C449A8 VA: 0x8C449A8 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C449B0 Offset: 0x8C449B0 VA: 0x8C449B0 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C449B8 Offset: 0x8C449B8 VA: 0x8C449B8 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C44A88 Offset: 0x8C44A88 VA: 0x8C44A88 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C44B44 Offset: 0x8C44B44 VA: 0x8C44B44 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C44BAC Offset: 0x8C44BAC VA: 0x8C44BAC Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C44C88 Offset: 0x8C44C88 VA: 0x8C44C88
	private static void .cctor() { }
}
