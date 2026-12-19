// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class SingleSerializer : IProtoSerializer // TypeDefIndex: 43521
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C38344 Offset: 0x8C38344 VA: 0x8C38344 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C383C0 Offset: 0x8C383C0 VA: 0x8C383C0
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C383C8 Offset: 0x8C383C8 VA: 0x8C383C8 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C383D0 Offset: 0x8C383D0 VA: 0x8C383D0 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C383D8 Offset: 0x8C383D8 VA: 0x8C383D8 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C384A8 Offset: 0x8C384A8 VA: 0x8C384A8 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C38564 Offset: 0x8C38564 VA: 0x8C38564 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C385CC Offset: 0x8C385CC VA: 0x8C385CC Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C38694 Offset: 0x8C38694 VA: 0x8C38694
	private static void .cctor() { }
}
