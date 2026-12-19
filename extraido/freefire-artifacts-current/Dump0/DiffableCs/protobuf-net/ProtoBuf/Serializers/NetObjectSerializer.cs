// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class NetObjectSerializer : IProtoSerializer // TypeDefIndex: 43515
{

	// Fields
	private readonly int key; // 0x10
	private readonly Type type; // 0x18
	private readonly BclHelpers.NetObjectOptions options; // 0x20

	// Properties
	public Type ExpectedType { get; }
	public bool ReturnsValue { get; }
	public bool RequiresOldValue { get; }

	// Methods

	// RVA: 0x8C3428C Offset: 0x8C3428C VA: 0x8C3428C
	public void .ctor(TypeModel model, Type type, int key, BclHelpers.NetObjectOptions options) { }

	// RVA: 0x8C34374 Offset: 0x8C34374 VA: 0x8C34374 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C3437C Offset: 0x8C3437C VA: 0x8C3437C Slot: 8
	public bool get_ReturnsValue() { }

	// RVA: 0x8C34384 Offset: 0x8C34384 VA: 0x8C34384 Slot: 7
	public bool get_RequiresOldValue() { }

	// RVA: 0x8C3438C Offset: 0x8C3438C VA: 0x8C3438C Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C34490 Offset: 0x8C34490 VA: 0x8C34490 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C34518 Offset: 0x8C34518 VA: 0x8C34518 Slot: 10
	public void EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C346CC Offset: 0x8C346CC VA: 0x8C346CC Slot: 9
	public void EmitWrite(CompilerContext ctx, Local valueFrom) { }
}
