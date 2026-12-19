// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class ParseableSerializer : IProtoSerializer // TypeDefIndex: 43517
{

	// Fields
	private readonly MethodInfo parse; // 0x10

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C35F78 Offset: 0x8C35F78 VA: 0x8C35F78
	public static ParseableSerializer TryCreate(Type type, TypeModel model) { }

	// RVA: 0x8C362D0 Offset: 0x8C362D0 VA: 0x8C362D0
	private static MethodInfo GetCustomToString(Type type) { }

	// RVA: 0x8C3637C Offset: 0x8C3637C VA: 0x8C3637C
	private void .ctor(MethodInfo parse) { }

	// RVA: 0x8C363B0 Offset: 0x8C363B0 VA: 0x8C363B0 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C363EC Offset: 0x8C363EC VA: 0x8C363EC Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C363F4 Offset: 0x8C363F4 VA: 0x8C363F4 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C363FC Offset: 0x8C363FC VA: 0x8C363FC Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C36510 Offset: 0x8C36510 VA: 0x8C36510 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C365BC Offset: 0x8C365BC VA: 0x8C365BC Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C368FC Offset: 0x8C368FC VA: 0x8C368FC Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }
}
