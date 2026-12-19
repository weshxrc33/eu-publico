// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal interface IProtoSerializer // TypeDefIndex: 43509
{

	// Properties
	public abstract Type ExpectedType { get; }
	public abstract bool RequiresOldValue { get; }
	public abstract bool ReturnsValue { get; }

	// Methods

	//  Slot: 0
	public abstract Type get_ExpectedType();

	//  Slot: 1
	public abstract void Write(object value, ProtoWriter dest);

	//  Slot: 2
	public abstract object Read(object value, ProtoReader source);

	//  Slot: 3
	public abstract bool get_RequiresOldValue();

	//  Slot: 4
	public abstract bool get_ReturnsValue();

	//  Slot: 5
	public abstract void EmitWrite(CompilerContext ctx, Local valueFrom);

	//  Slot: 6
	public abstract void EmitRead(CompilerContext ctx, Local entity);
}
