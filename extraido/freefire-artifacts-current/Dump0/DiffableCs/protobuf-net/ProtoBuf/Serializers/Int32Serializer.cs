// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class Int32Serializer : IProtoSerializer // TypeDefIndex: 43507
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C2FA04 Offset: 0x8C2FA04 VA: 0x8C2FA04
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C2FA0C Offset: 0x8C2FA0C VA: 0x8C2FA0C Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C2FA88 Offset: 0x8C2FA88 VA: 0x8C2FA88 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C2FA90 Offset: 0x8C2FA90 VA: 0x8C2FA90 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C2FA98 Offset: 0x8C2FA98 VA: 0x8C2FA98 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C2FB68 Offset: 0x8C2FB68 VA: 0x8C2FB68 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C2FC24 Offset: 0x8C2FC24 VA: 0x8C2FC24 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2FC8C Offset: 0x8C2FC8C VA: 0x8C2FC8C Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2FD54 Offset: 0x8C2FD54 VA: 0x8C2FD54
	private static void .cctor() { }
}
