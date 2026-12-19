// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class TupleSerializer : IProtoTypeSerializer, IProtoSerializer // TypeDefIndex: 43528
{

	// Fields
	private readonly MemberInfo[] members; // 0x10
	private readonly ConstructorInfo ctor; // 0x18
	private IProtoSerializer[] tails; // 0x20

	// Properties
	public Type ExpectedType { get; }
	public bool RequiresOldValue { get; }
	public bool ReturnsValue { get; }

	// Methods

	// RVA: 0x8C3CA98 Offset: 0x8C3CA98 VA: 0x8C3CA98
	public void .ctor(RuntimeTypeModel model, ConstructorInfo ctor, MemberInfo[] members) { }

	// RVA: 0x8C3D530 Offset: 0x8C3D530 VA: 0x8C3D530 Slot: 4
	public bool HasCallbacks(TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C3D538 Offset: 0x8C3D538 VA: 0x8C3D538 Slot: 8
	public void EmitCallback(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C3D53C Offset: 0x8C3D53C VA: 0x8C3D53C Slot: 10
	public Type get_ExpectedType() { }

	// RVA: 0x8C3D578 Offset: 0x8C3D578 VA: 0x8C3D578 Slot: 7
	private void ProtoBuf.Serializers.IProtoTypeSerializer.Callback(object value, TypeModel.CallbackType callbackType, SerializationContext context) { }

	// RVA: 0x8C3D57C Offset: 0x8C3D57C VA: 0x8C3D57C Slot: 6
	private object ProtoBuf.Serializers.IProtoTypeSerializer.CreateInstance(ProtoReader source) { }

	// RVA: 0x8C3D5BC Offset: 0x8C3D5BC VA: 0x8C3D5BC
	private object GetValue(object obj, int index) { }

	// RVA: 0x8C3D814 Offset: 0x8C3D814 VA: 0x8C3D814 Slot: 12
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C3DB38 Offset: 0x8C3DB38 VA: 0x8C3DB38 Slot: 11
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C3DC80 Offset: 0x8C3DC80 VA: 0x8C3DC80 Slot: 13
	public bool get_RequiresOldValue() { }

	// RVA: 0x8C3DC88 Offset: 0x8C3DC88 VA: 0x8C3DC88 Slot: 14
	public bool get_ReturnsValue() { }

	// RVA: 0x8C3DC90 Offset: 0x8C3DC90 VA: 0x8C3DC90
	private Type GetMemberType(int index) { }

	// RVA: 0x8C3DD58 Offset: 0x8C3DD58 VA: 0x8C3DD58 Slot: 5
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.CanCreateInstance() { }

	// RVA: 0x8C3DD60 Offset: 0x8C3DD60 VA: 0x8C3DD60 Slot: 15
	public void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3E08C Offset: 0x8C3E08C VA: 0x8C3E08C Slot: 9
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCreateInstance(CompilerContext ctx) { }

	// RVA: 0x8C3E0CC Offset: 0x8C3E0CC VA: 0x8C3E0CC Slot: 16
	public void EmitRead(CompilerContext ctx, Local incoming) { }
}
