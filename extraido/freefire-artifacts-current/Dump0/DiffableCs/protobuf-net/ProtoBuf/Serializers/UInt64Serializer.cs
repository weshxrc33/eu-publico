// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class UInt64Serializer : IProtoSerializer // TypeDefIndex: 43532
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C44D28 Offset: 0x8C44D28 VA: 0x8C44D28
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C44D30 Offset: 0x8C44D30 VA: 0x8C44D30 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C44DAC Offset: 0x8C44DAC VA: 0x8C44DAC Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C44DB4 Offset: 0x8C44DB4 VA: 0x8C44DB4 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C44DBC Offset: 0x8C44DBC VA: 0x8C44DBC Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C44E8C Offset: 0x8C44E8C VA: 0x8C44E8C Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C44F48 Offset: 0x8C44F48 VA: 0x8C44F48 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C44FB0 Offset: 0x8C44FB0 VA: 0x8C44FB0 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C45078 Offset: 0x8C45078 VA: 0x8C45078
	private static void .cctor() { }
}
