// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class SystemTypeSerializer : IProtoSerializer // TypeDefIndex: 43525
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C3B27C Offset: 0x8C3B27C VA: 0x8C3B27C
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C3B284 Offset: 0x8C3B284 VA: 0x8C3B284 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C3B300 Offset: 0x8C3B300 VA: 0x8C3B300 Slot: 5
	private void ProtoBuf.Serializers.IProtoSerializer.Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C3B3CC Offset: 0x8C3B3CC VA: 0x8C3B3CC Slot: 6
	private object ProtoBuf.Serializers.IProtoSerializer.Read(object value, ProtoReader source) { }

	// RVA: 0x8C3B46C Offset: 0x8C3B46C VA: 0x8C3B46C Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C3B474 Offset: 0x8C3B474 VA: 0x8C3B474 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C3B47C Offset: 0x8C3B47C VA: 0x8C3B47C Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3B4E4 Offset: 0x8C3B4E4 VA: 0x8C3B4E4 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3B5AC Offset: 0x8C3B5AC VA: 0x8C3B5AC
	private static void .cctor() { }
}
