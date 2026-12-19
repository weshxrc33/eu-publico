// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class ArrayDecorator : ProtoDecoratorBase // TypeDefIndex: 43491
{

	// Fields
	private readonly int fieldNumber; // 0x18
	private readonly byte options; // 0x1C
	private readonly WireType packedWireType; // 0x20
	private readonly Type arrayType; // 0x28
	private readonly Type itemType; // 0x30

	// Properties
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }
	private bool AppendToCollection { get; }
	private bool SupportNull { get; }

	// Methods

	// RVA: 0x8C22CA4 Offset: 0x8C22CA4 VA: 0x8C22CA4
	public void .ctor(TypeModel model, IProtoSerializer tail, int fieldNumber, bool writePacked, WireType packedWireType, Type arrayType, bool overwriteList, bool supportNull) { }

	// RVA: 0x8C23238 Offset: 0x8C23238 VA: 0x8C23238 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C23240 Offset: 0x8C23240 VA: 0x8C23240 Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C23260 Offset: 0x8C23260 VA: 0x8C23260 Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C23268 Offset: 0x8C23268 VA: 0x8C23268 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C239A0 Offset: 0x8C239A0 VA: 0x8C239A0
	private bool CanUsePackedPrefix() { }

	// RVA: 0x8C23BB4 Offset: 0x8C23BB4 VA: 0x8C23BB4
	internal static bool CanUsePackedPrefix(WireType packedWireType, Type itemType) { }

	// RVA: 0x8C239B0 Offset: 0x8C239B0 VA: 0x8C239B0
	private void EmitWriteArrayLoop(CompilerContext ctx, Local i, Local arr) { }

	// RVA: 0x8C23250 Offset: 0x8C23250 VA: 0x8C23250
	private bool get_AppendToCollection() { }

	// RVA: 0x8C23C70 Offset: 0x8C23C70 VA: 0x8C23C70
	private bool get_SupportNull() { }

	// RVA: 0x8C23C7C Offset: 0x8C23C7C VA: 0x8C23C7C Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C241D8 Offset: 0x8C241D8 VA: 0x8C241D8 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C24654 Offset: 0x8C24654 VA: 0x8C24654 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }
}
