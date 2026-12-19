// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class TypeSerializer : IProtoTypeSerializer, IProtoSerializer // TypeDefIndex: 43529
{

	// Fields
	private readonly Type forType; // 0x10
	private readonly Type constructType; // 0x18
	private readonly IProtoSerializer[] serializers; // 0x20
	private readonly int[] fieldNumbers; // 0x28
	private readonly bool isRootType; // 0x30
	private readonly bool useConstructor; // 0x31
	private readonly bool isExtensible; // 0x32
	private readonly bool hasConstructor; // 0x33
	private readonly CallbackSet callbacks; // 0x38
	private readonly MethodInfo[] baseCtorCallbacks; // 0x40
	private readonly MethodInfo factory; // 0x48
	private static readonly Type iextensible; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool CanHaveInheritance { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C3F3A8 Offset: 0x8C3F3A8 VA: 0x8C3F3A8 Slot: 4
	public bool HasCallbacks(TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C3F6BC Offset: 0x8C3F6BC VA: 0x8C3F6BC Slot: 10
	public Type get_ExpectedType() { }

	// RVA: 0x8C3F6C4 Offset: 0x8C3F6C4 VA: 0x8C3F6C4
	public void .ctor(TypeModel model, Type forType, int[] fieldNumbers, IProtoSerializer[] serializers, MethodInfo[] baseCtorCallbacks, bool isRootType, bool useConstructor, CallbackSet callbacks, Type constructType, MethodInfo factory) { }

	// RVA: 0x8C3FD18 Offset: 0x8C3FD18 VA: 0x8C3FD18
	private bool get_CanHaveInheritance() { }

	// RVA: 0x8C3FD74 Offset: 0x8C3FD74 VA: 0x8C3FD74 Slot: 5
	private bool ProtoBuf.Serializers.IProtoTypeSerializer.CanCreateInstance() { }

	// RVA: 0x8C3FD7C Offset: 0x8C3FD7C VA: 0x8C3FD7C Slot: 6
	private object ProtoBuf.Serializers.IProtoTypeSerializer.CreateInstance(ProtoReader source) { }

	// RVA: 0x8C3FF94 Offset: 0x8C3FF94 VA: 0x8C3FF94 Slot: 7
	public void Callback(object value, TypeModel.CallbackType callbackType, SerializationContext context) { }

	// RVA: 0x8C40420 Offset: 0x8C40420 VA: 0x8C40420
	private IProtoSerializer GetMoreSpecificSerializer(object value) { }

	// RVA: 0x8C406A8 Offset: 0x8C406A8 VA: 0x8C406A8 Slot: 11
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C409B4 Offset: 0x8C409B4 VA: 0x8C409B4 Slot: 12
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C400DC Offset: 0x8C400DC VA: 0x8C400DC
	private object InvokeCallback(MethodInfo method, object obj, SerializationContext context) { }

	// RVA: 0x8C3FD84 Offset: 0x8C3FD84 VA: 0x8C3FD84
	private object CreateInstance(ProtoReader source, bool includeLocalCallback) { }

	// RVA: 0x8C4117C Offset: 0x8C4117C VA: 0x8C4117C Slot: 13
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C41184 Offset: 0x8C41184 VA: 0x8C41184 Slot: 14
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C4118C Offset: 0x8C4118C VA: 0x8C4118C Slot: 15
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C41E20 Offset: 0x8C41E20 VA: 0x8C41E20
	private static void EmitInvokeCallback(CompilerContext ctx, MethodInfo method, bool copyValue, Type constructType, Type type) { }

	// RVA: 0x8C41C74 Offset: 0x8C41C74 VA: 0x8C41C74
	private void EmitCallbackIfNeeded(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C422D8 Offset: 0x8C422D8 VA: 0x8C422D8 Slot: 8
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCallback(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C4299C Offset: 0x8C4299C VA: 0x8C4299C Slot: 16
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C43964 Offset: 0x8C43964 VA: 0x8C43964
	private void WriteFieldHandler(CompilerContext ctx, Type expected, Local loc, CodeLabel handler, CodeLabel continue, IProtoSerializer serializer) { }

	// RVA: 0x8C44110 Offset: 0x8C44110 VA: 0x8C44110 Slot: 9
	private void ProtoBuf.Serializers.IProtoTypeSerializer.EmitCreateInstance(CompilerContext ctx) { }

	// RVA: 0x8C43F34 Offset: 0x8C43F34 VA: 0x8C43F34
	private void EmitCreateIfNull(CompilerContext ctx, Local storage) { }

	// RVA: 0x8C44480 Offset: 0x8C44480 VA: 0x8C44480
	private static void .cctor() { }
}
