// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal interface IProtoTypeSerializer : IProtoSerializer // TypeDefIndex: 43510
{

	// Methods

	//  Slot: 0
	public abstract bool HasCallbacks(TypeModel.CallbackType callbackType);

	//  Slot: 1
	public abstract bool CanCreateInstance();

	//  Slot: 2
	public abstract object CreateInstance(ProtoReader source);

	//  Slot: 3
	public abstract void Callback(object value, TypeModel.CallbackType callbackType, SerializationContext context);

	//  Slot: 4
	public abstract void EmitCallback(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType);

	//  Slot: 5
	public abstract void EmitCreateInstance(CompilerContext ctx);
}
