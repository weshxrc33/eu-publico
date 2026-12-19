// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class SByteSerializer : IProtoSerializer // TypeDefIndex: 43520
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C37F54 Offset: 0x8C37F54 VA: 0x8C37F54
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C37F5C Offset: 0x8C37F5C VA: 0x8C37F5C Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C37FD8 Offset: 0x8C37FD8 VA: 0x8C37FD8 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C37FE0 Offset: 0x8C37FE0 VA: 0x8C37FE0 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C37FE8 Offset: 0x8C37FE8 VA: 0x8C37FE8 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C380B8 Offset: 0x8C380B8 VA: 0x8C380B8 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C38174 Offset: 0x8C38174 VA: 0x8C38174 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C381DC Offset: 0x8C381DC VA: 0x8C381DC Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C382A4 Offset: 0x8C382A4 VA: 0x8C382A4
	private static void .cctor() { }
}
