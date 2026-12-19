// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class SurrogateSerializer : IProtoTypeSerializer, IProtoSerializer // TypeDefIndex: 43524
{

	// Fields
	private readonly Type forType; // 0x10
	private readonly Type declaredType; // 0x18
	private readonly MethodInfo toTail; // 0x20
	private readonly MethodInfo fromTail; // 0x28
	private IProtoTypeSerializer rootTail; // 0x30

	// Properties
	public bool ReturnsValue { get; }
	public bool RequiresOldValue { get; }
	public Type ExpectedType { get; }

	// Methods

	// RVA: 0x8C3A2AC Offset: 0x8C3A2AC VA: 0x8C3A2AC Slot: 4
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.HasCallbacks(TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C3A2B4 Offset: 0x8C3A2B4 VA: 0x8C3A2B4 Slot: 8
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCallback(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C3A2B8 Offset: 0x8C3A2B8 VA: 0x8C3A2B8 Slot: 9
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCreateInstance(CompilerContext ctx) { }

	// RVA: 0x8C3A2F8 Offset: 0x8C3A2F8 VA: 0x8C3A2F8 Slot: 5
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.CanCreateInstance() { }

	// RVA: 0x8C3A300 Offset: 0x8C3A300 VA: 0x8C3A300 Slot: 6
	private object ProtoBuf.Serializers.IProtoTypeSerializer.CreateInstance(ProtoReader source) { }

	// RVA: 0x8C3A340 Offset: 0x8C3A340 VA: 0x8C3A340 Slot: 7
	private void ProtoBuf.Serializers.IProtoTypeSerializer.Callback(object value, TypeModel.CallbackType callbackType, SerializationContext context) { }

	// RVA: 0x8C3A344 Offset: 0x8C3A344 VA: 0x8C3A344 Slot: 14
	public bool get_ReturnsValue() { }

	// RVA: 0x8C3A34C Offset: 0x8C3A34C VA: 0x8C3A34C Slot: 13
	public bool get_RequiresOldValue() { }

	// RVA: 0x8C3A354 Offset: 0x8C3A354 VA: 0x8C3A354 Slot: 10
	public Type get_ExpectedType() { }

	// RVA: 0x8C3A35C Offset: 0x8C3A35C VA: 0x8C3A35C
	public void .ctor(TypeModel model, Type forType, Type declaredType, IProtoTypeSerializer rootTail) { }

	// RVA: 0x8C3A870 Offset: 0x8C3A870 VA: 0x8C3A870
	private static bool HasCast(TypeModel model, Type type, Type from, Type to, out MethodInfo op) { }

	// RVA: 0x8C3A73C Offset: 0x8C3A73C VA: 0x8C3A73C
	public MethodInfo GetConversion(TypeModel model, bool toTail) { }

	// RVA: 0x8C3ABBC Offset: 0x8C3ABBC VA: 0x8C3ABBC Slot: 11
	public void Write(object value, ProtoWriter writer) { }

	// RVA: 0x8C3AD18 Offset: 0x8C3AD18 VA: 0x8C3AD18 Slot: 12
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C3AEC8 Offset: 0x8C3AEC8 VA: 0x8C3AEC8 Slot: 16
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3B18C Offset: 0x8C3B18C VA: 0x8C3B18C Slot: 15
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }
}
