// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class SubItemSerializer : IProtoTypeSerializer, IProtoSerializer // TypeDefIndex: 43523
{

	// Fields
	private readonly int key; // 0x10
	private readonly Type type; // 0x18
	private readonly ISerializerProxy proxy; // 0x20
	private readonly bool recursionCheck; // 0x28

	// Properties
	private Type ProtoBuf.Serializers.IProtoSerializer.ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C38AE8 Offset: 0x8C38AE8 VA: 0x8C38AE8 Slot: 4
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.HasCallbacks(TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C38C70 Offset: 0x8C38C70 VA: 0x8C38C70 Slot: 5
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.CanCreateInstance() { }

	// RVA: 0x8C38E08 Offset: 0x8C38E08 VA: 0x8C38E08 Slot: 8
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCallback(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C38FAC Offset: 0x8C38FAC VA: 0x8C38FAC Slot: 9
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCreateInstance(CompilerContext ctx) { }

	// RVA: 0x8C39138 Offset: 0x8C39138 VA: 0x8C39138 Slot: 7
	private void ProtoBuf.Serializers.IProtoTypeSerializer.Callback(object value, TypeModel.CallbackType callbackType, SerializationContext context) { }

	// RVA: 0x8C392DC Offset: 0x8C392DC VA: 0x8C392DC Slot: 6
	private object ProtoBuf.Serializers.IProtoTypeSerializer.CreateInstance(ProtoReader source) { }

	// RVA: 0x8C39468 Offset: 0x8C39468 VA: 0x8C39468
	public void .ctor(Type type, int key, ISerializerProxy proxy, bool recursionCheck) { }

	// RVA: 0x8C39544 Offset: 0x8C39544 VA: 0x8C39544 Slot: 10
	private Type ProtoBuf.Serializers.IProtoSerializer.get_ExpectedType() { }

	// RVA: 0x8C3954C Offset: 0x8C3954C VA: 0x8C3954C Slot: 13
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C39554 Offset: 0x8C39554 VA: 0x8C39554 Slot: 14
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C3955C Offset: 0x8C3955C VA: 0x8C3955C Slot: 11
	private void ProtoBuf.Serializers.IProtoSerializer.Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C39614 Offset: 0x8C39614 VA: 0x8C39614 Slot: 12
	private object ProtoBuf.Serializers.IProtoSerializer.Read(object value, ProtoReader source) { }

	// RVA: 0x8C39694 Offset: 0x8C39694 VA: 0x8C39694
	private bool EmitDedicatedMethod(CompilerContext ctx, Local valueFrom, bool read) { }

	// RVA: 0x8C39DA4 Offset: 0x8C39DA4 VA: 0x8C39DA4 Slot: 15
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3A0F4 Offset: 0x8C3A0F4 VA: 0x8C3A0F4 Slot: 16
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }
}
