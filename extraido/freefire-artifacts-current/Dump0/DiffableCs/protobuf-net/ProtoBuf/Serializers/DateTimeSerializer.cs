// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class DateTimeSerializer : IProtoSerializer // TypeDefIndex: 43497
{

	// Fields
	private static readonly Type expectedType; // 0x0
	private readonly bool includeKind; // 0x10
	private readonly bool wellKnown; // 0x11

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C26EC8 Offset: 0x8C26EC8 VA: 0x8C26EC8 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C26F44 Offset: 0x8C26F44 VA: 0x8C26F44 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C26F4C Offset: 0x8C26F4C VA: 0x8C26F4C Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C26F54 Offset: 0x8C26F54 VA: 0x8C26F54
	public void .ctor(DataFormat dataFormat, TypeModel model) { }

	// RVA: 0x8C26FCC Offset: 0x8C26FCC VA: 0x8C26FCC Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C270BC Offset: 0x8C270BC VA: 0x8C270BC Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C27294 Offset: 0x8C27294 VA: 0x8C27294 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C273C4 Offset: 0x8C273C4 VA: 0x8C273C4 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C27524 Offset: 0x8C27524 VA: 0x8C27524
	private static void .cctor() { }
}
