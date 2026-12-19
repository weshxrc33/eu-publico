// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal abstract class ProtoDecoratorBase : IProtoSerializer // TypeDefIndex: 43519
{

	// Fields
	protected readonly IProtoSerializer Tail; // 0x10

	// Properties
	public abstract Type ExpectedType { get; }
	public abstract bool ReturnsValue { get; }
	public abstract bool RequiresOldValue { get; }

	// Methods

	//  Slot: 11
	public abstract Type get_ExpectedType();

	// RVA: 0x8C2B648 Offset: 0x8C2B648 VA: 0x8C2B648
	protected void .ctor(IProtoSerializer tail) { }

	//  Slot: 12
	public abstract bool get_ReturnsValue();

	//  Slot: 13
	public abstract bool get_RequiresOldValue();

	//  Slot: 14
	public abstract void Write(object value, ProtoWriter dest);

	//  Slot: 15
	public abstract object Read(object value, ProtoReader source);

	// RVA: 0x8C37EBC Offset: 0x8C37EBC VA: 0x8C37EBC Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	//  Slot: 16
	protected abstract void EmitWrite(CompilerContext ctx, Local valueFrom);

	// RVA: 0x8C37F08 Offset: 0x8C37F08 VA: 0x8C37F08 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	//  Slot: 17
	protected abstract void EmitRead(CompilerContext ctx, Local valueFrom);
}
