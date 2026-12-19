// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class StringSerializer : IProtoSerializer // TypeDefIndex: 43522
{

	// Fields
	private static readonly Type expectedType; // 0x0

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C38734 Offset: 0x8C38734 VA: 0x8C38734
	public void .ctor(TypeModel model) { }

	// RVA: 0x8C3873C Offset: 0x8C3873C VA: 0x8C3873C Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C387B8 Offset: 0x8C387B8 VA: 0x8C387B8 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C38868 Offset: 0x8C38868 VA: 0x8C38868 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C38870 Offset: 0x8C38870 VA: 0x8C38870 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C38878 Offset: 0x8C38878 VA: 0x8C38878 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C38918 Offset: 0x8C38918 VA: 0x8C38918 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C38980 Offset: 0x8C38980 VA: 0x8C38980 Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C38A48 Offset: 0x8C38A48 VA: 0x8C38A48
	private static void .cctor() { }
}
