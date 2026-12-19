// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class CompiledSerializer : IProtoTypeSerializer, IProtoSerializer // TypeDefIndex: 43496
{

	// Fields
	private readonly IProtoTypeSerializer head; // 0x10
	private readonly ProtoSerializer serializer; // 0x18
	private readonly ProtoDeserializer deserializer; // 0x20

	// Properties
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }
	private Type ProtoBuf.Serializers.IProtoSerializer.ExpectedType { get; }

	// Methods

	// RVA: 0x8C262F0 Offset: 0x8C262F0 VA: 0x8C262F0 Slot: 4
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.HasCallbacks(TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C263B0 Offset: 0x8C263B0 VA: 0x8C263B0 Slot: 5
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.CanCreateInstance() { }

	// RVA: 0x8C26480 Offset: 0x8C26480 VA: 0x8C26480 Slot: 6
	private object ProtoBuf.Serializers.IProtoTypeSerializer.CreateInstance(ProtoReader source) { }

	// RVA: 0x8C26544 Offset: 0x8C26544 VA: 0x8C26544 Slot: 7
	public void Callback(object value, TypeModel.CallbackType callbackType, SerializationContext context) { }

	// RVA: 0x8C26620 Offset: 0x8C26620 VA: 0x8C26620
	public static CompiledSerializer Wrap(IProtoTypeSerializer head, TypeModel model) { }

	// RVA: 0x8C2684C Offset: 0x8C2684C VA: 0x8C2684C
	private void .ctor(IProtoTypeSerializer head, TypeModel model) { }

	// RVA: 0x8C268CC Offset: 0x8C268CC VA: 0x8C268CC Slot: 13
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C2699C Offset: 0x8C2699C VA: 0x8C2699C Slot: 14
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C26A6C Offset: 0x8C26A6C VA: 0x8C26A6C Slot: 10
	private Type ProtoBuf.Serializers.IProtoSerializer.get_ExpectedType() { }

	// RVA: 0x8C26B38 Offset: 0x8C26B38 VA: 0x8C26B38 Slot: 11
	private void ProtoBuf.Serializers.IProtoSerializer.Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C26B5C Offset: 0x8C26B5C VA: 0x8C26B5C Slot: 12
	private object ProtoBuf.Serializers.IProtoSerializer.Read(object value, ProtoReader source) { }

	// RVA: 0x8C26B80 Offset: 0x8C26B80 VA: 0x8C26B80 Slot: 15
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C26C54 Offset: 0x8C26C54 VA: 0x8C26C54 Slot: 16
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C26D28 Offset: 0x8C26D28 VA: 0x8C26D28 Slot: 8
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCallback(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C26E04 Offset: 0x8C26E04 VA: 0x8C26E04 Slot: 9
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCreateInstance(CompilerContext ctx) { }
}
